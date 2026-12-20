using System;
using System.Windows;
using DanceLab.Core.Canonical;
using DanceLab.Core.Profiles;
using DanceLab.Core.Settings;
using PlayerTrial;
using Xunit;
using Xunit.Abstractions;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконные тесты сброса якоря призрака игрока после перерыва (S123, T110j, specs/player/trial-pre-game.md):
    /// якорь равен первому непустому кадру после ResetFrame и после перерыва, когда кадра игрока не было
    /// дольше UserAnchorResetSec (0,5 с); краткие пропадания трекинга (короче 0,5 с) якорь не трогают.
    /// Время подставляется через GhostCanvas.AnchorUtcNow, якорь проверяется акцессором GhostCanvas.UserAnchor,
    /// положение нарисованной фигуры — GhostCanvas.UserBounds. Всё в StaRunner: WPF-элементы требуют STA,
    /// окно не создаётся и не показывается.
    /// </summary>
    public class GhostCanvasAnchorResetTests
    {
        private const double ScalePxPerM = (520 * 0.84) / 1.9;
        private const double FloorScreenY = 520 * 0.92;
        private const double CenterScreenX = 210;
        private const double Leg = 0.85; // FromLeg(0.85): RootForward/RootSide кадра — в долях длины ноги

        private readonly ITestOutputHelper output;

        public GhostCanvasAnchorResetTests(ITestOutputHelper output)
        {
            this.output = output;
        }

        /// <summary>Подставляемые часы: тест двигает время между кадрами SetUser.</summary>
        private sealed class FakeClock
        {
            public DateTime Utc { get; private set; } = new DateTime(2026, 12, 19, 12, 0, 0, DateTimeKind.Utc);

            public DateTime Now() => Utc;

            public void AdvanceSec(double seconds) => Utc = Utc.AddSeconds(seconds);
        }

        /// <summary>Сцена входа (specs/player/trial-pre-game.md): холст 420 на 520, статичный вид сцены,
        /// длины костей FromLeg(0.85), эталон new RitualLeader(TuningSettings.DefaultHoldSec).PoseAt(0), часы подставлены.</summary>
        private static GhostCanvas BuildCanvas(CanonicalFrame reference, bool userAtReferenceRoot, FakeClock clock)
        {
            var canvas = new GhostCanvas
            {
                Width = 420,
                Height = 520,
                ShowLabels = false,
                ShowFloor = false,
                ShowDirectionArrow = false,
                CameraYawRad = 0,
                UserAtReferenceRoot = userAtReferenceRoot
            };
            canvas.AnchorUtcNow = clock.Now;
            canvas.SetLengths(GhostLengths.FromLeg(0.85));
            canvas.SetGroundShift(0);
            canvas.SetReference(reference);
            canvas.SetStaticView(ScalePxPerM, FloorScreenY, CenterScreenX);
            canvas.Measure(new Size(420, 520));
            canvas.Arrange(new Rect(0, 0, 420, 520));
            return canvas;
        }

        /// <summary>Копия кадра с заменённым корнем: открытым конструктором CanonicalFrame, остальное как в исходном кадре.</summary>
        private static CanonicalFrame ReRoot(CanonicalFrame frame, double rootForward, double rootSide)
        {
            return new CanonicalFrame(frame.TSec, frame.Bones, frame.BoneValid, frame.TorsoLeanRad, frame.TorsoTurnRad, frame.HeadTiltRad,
                    rootForward, rootSide, frame.RootHeight, frame.HeadingRad, frame.TorsoRollRad, frame.TorsoBasis);
        }

        private static Point Center(Rect r)
        {
            return new Point((r.Left + r.Right) / 2, (r.Top + r.Bottom) / 2);
        }

        private static void Within(Rect expected, Rect actual, double tolerancePx)
        {
            Assert.True(Math.Abs(expected.Left - actual.Left) <= tolerancePx, $"left: {expected.Left} vs {actual.Left}");
            Assert.True(Math.Abs(expected.Top - actual.Top) <= tolerancePx, $"top: {expected.Top} vs {actual.Top}");
            Assert.True(Math.Abs(expected.Right - actual.Right) <= tolerancePx, $"right: {expected.Right} vs {actual.Right}");
            Assert.True(Math.Abs(expected.Bottom - actual.Bottom) <= tolerancePx, $"bottom: {expected.Bottom} vs {actual.Bottom}");
        }

        /// <summary>Перерыв 0,3 с (короче 0,5): якорь прежний — фигура рисуется со сдвигом от эталона на весь
        /// путь игрока от якоря (0,4 метра в сторону), как было бы без перерыва.</summary>
        [Fact]
        public void ShortBreak_03s_KeepsAnchor_FigureShiftedFromReferenceBy04m()
        {
            var clock = new FakeClock();
            CanonicalFrame reference = new RitualLeader(TuningSettings.DefaultHoldSec).PoseAt(0);
            CanonicalFrame anchor = ReRoot(reference, -2.78, -0.04);
            CanonicalFrame returned = ReRoot(reference, -2.78, -0.04 + (0.4 / Leg)); // игрок встал на 0,4 м в сторону
            Rect? userBounds = null;
            Rect? directBounds = null;
            Rect referenceBounds = Rect.Empty;
            CanonicalFrame? anchorSeen = null;
            StaRunner.Run(() =>
            {
                var canvas = BuildCanvas(reference, userAtReferenceRoot: true, clock);
                canvas.SetUser(anchor, null); // первый непустой кадр — якорь
                clock.AdvanceSec(0.3);        // перерыв 0,3 с
                canvas.SetUser(returned, null);
                anchorSeen = canvas.UserAnchor;
                referenceBounds = canvas.ReferenceBounds();
                userBounds = canvas.UserBounds();

                // как без перерыва: нарисованный корень = reference + (returned − anchor) = (0; 0,4 м/Leg)
                var direct = BuildCanvas(reference, userAtReferenceRoot: false, clock);
                direct.SetUser(ReRoot(reference, 0.0, 0.4 / Leg), null);
                directBounds = direct.UserBounds();
            });

            Assert.Same(anchor, anchorSeen);
            Assert.True(userBounds.HasValue);
            Assert.True(directBounds.HasValue);
            Within(directBounds.Value, userBounds.Value, 2.0);
            var dc = Center(referenceBounds);
            var du = Center(userBounds.Value);
            output.WriteLine($"reference bounds: {referenceBounds}");
            output.WriteLine($"user bounds:      {userBounds.Value}");
            output.WriteLine($"center shift: dx={du.X - dc.X:0.0} px, dy={du.Y - dc.Y:0.0} px (0,4 м = {0.4 * ScalePxPerM:0.0} px)");
            Assert.True(Math.Abs(Math.Abs(du.X - dc.X) - (0.4 * ScalePxPerM)) <= 2.0, $"dx: {du.X - dc.X:0.0} vs {0.4 * ScalePxPerM:0.0}");
            Assert.True(Math.Abs(du.Y - dc.Y) <= 2.0, $"dy: {du.Y - dc.Y:0.0}");
        }

        /// <summary>Перерыв 0,7 с (дольше 0,5): якорь новый — кадр после перерыва, фигура рисуется у корня эталона.</summary>
        [Fact]
        public void LongBreak_07s_ResetsAnchor_FigureAtReferenceRoot()
        {
            var clock = new FakeClock();
            CanonicalFrame reference = new RitualLeader(TuningSettings.DefaultHoldSec).PoseAt(0);
            CanonicalFrame anchor = ReRoot(reference, -2.78, -0.04);
            CanonicalFrame returned = ReRoot(reference, -2.78, -0.04 + (0.4 / Leg));
            Rect? userBounds = null;
            Rect referenceBounds = Rect.Empty;
            CanonicalFrame? anchorSeen = null;
            StaRunner.Run(() =>
            {
                var canvas = BuildCanvas(reference, userAtReferenceRoot: true, clock);
                canvas.SetUser(anchor, null);
                clock.AdvanceSec(0.7); // перерыв дольше UserAnchorResetSec
                canvas.SetUser(returned, null);
                anchorSeen = canvas.UserAnchor;
                referenceBounds = canvas.ReferenceBounds();
                userBounds = canvas.UserBounds();
            });

            Assert.Same(returned, anchorSeen);
            Assert.True(userBounds.HasValue);
            Within(referenceBounds, userBounds.Value, 2.0);
        }

        /// <summary>Граница порога: ровно 0,5 с — перерыва ещё нет, якорь прежний; 0,51 с — уже есть, якорь новый.</summary>
        [Fact]
        public void Boundary_Exactly05s_KeepsAnchor_Then051s_Resets()
        {
            var clock = new FakeClock();
            CanonicalFrame reference = new RitualLeader(TuningSettings.DefaultHoldSec).PoseAt(0);
            CanonicalFrame anchor = ReRoot(reference, -2.78, -0.04);
            CanonicalFrame moved = ReRoot(reference, -2.28, 0.10);
            CanonicalFrame? afterExact = null;
            CanonicalFrame? after051 = null;
            StaRunner.Run(() =>
            {
                // ровно 0,5 с от непустого кадра: перерыва ещё нет
                var exact = BuildCanvas(reference, userAtReferenceRoot: true, clock);
                exact.SetUser(anchor, null);
                clock.AdvanceSec(0.5);
                exact.SetUser(moved, null);
                afterExact = exact.UserAnchor;

                // 0,51 с от непустого кадра: перерыв уже есть (отсчёт ведёт последний непустой кадр)
                var over = BuildCanvas(reference, userAtReferenceRoot: true, clock);
                over.SetUser(anchor, null);
                clock.AdvanceSec(0.51);
                over.SetUser(moved, null);
                after051 = over.UserAnchor;
            });

            Assert.Same(anchor, afterExact);
            Assert.Same(moved, after051);
        }

        /// <summary>После ResetFrame якорь ставится заново следующим кадром независимо от времени (5 с назад).</summary>
        [Fact]
        public void ResetFrame_NewAnchor_RegardlessOfTime()
        {
            var clock = new FakeClock();
            CanonicalFrame reference = new RitualLeader(TuningSettings.DefaultHoldSec).PoseAt(0);
            CanonicalFrame anchor = ReRoot(reference, -2.78, -0.04);
            CanonicalFrame returned = ReRoot(reference, -2.28, 0.10);
            Rect? userBounds = null;
            Rect referenceBounds = Rect.Empty;
            CanonicalFrame? anchorSeen = null;
            StaRunner.Run(() =>
            {
                var canvas = BuildCanvas(reference, userAtReferenceRoot: true, clock);
                canvas.SetUser(anchor, null);
                clock.AdvanceSec(5.0);
                canvas.ResetFrame(); // сброс обнуляет и отсчёт времени перерыва
                canvas.SetUser(returned, null);
                anchorSeen = canvas.UserAnchor;
                referenceBounds = canvas.ReferenceBounds();
                userBounds = canvas.UserBounds();
            });

            Assert.Same(returned, anchorSeen);
            Assert.True(userBounds.HasValue);
            Within(referenceBounds, userBounds.Value, 2.0);
        }

        /// <summary>Переключатель выключен: перерыв ничего не меняет — фигура рисуется как прежде, по реальному
        /// корню кадра (равна холсту с тем же кадром без перерыва, с эталоном не совпадает).</summary>
        [Fact]
        public void SwitchOff_BreakChangesNothing_FigureAsBefore()
        {
            var clock = new FakeClock();
            CanonicalFrame reference = new RitualLeader(TuningSettings.DefaultHoldSec).PoseAt(0);
            CanonicalFrame anchor = ReRoot(reference, -2.78, -0.04);
            CanonicalFrame returned = ReRoot(reference, -2.78, -0.04 + (0.4 / Leg));
            Rect? userBounds = null;
            Rect? directBounds = null;
            Rect referenceBounds = Rect.Empty;
            StaRunner.Run(() =>
            {
                var canvas = BuildCanvas(reference, userAtReferenceRoot: false, clock);
                canvas.SetUser(anchor, null);
                clock.AdvanceSec(0.7);
                canvas.SetUser(returned, null);
                referenceBounds = canvas.ReferenceBounds();
                userBounds = canvas.UserBounds();

                var direct = BuildCanvas(reference, userAtReferenceRoot: false, clock);
                direct.SetUser(returned, null);
                directBounds = direct.UserBounds();
            });

            Assert.True(userBounds.HasValue);
            Assert.True(directBounds.HasValue);
            Within(directBounds.Value, userBounds.Value, 2.0);
            var b = userBounds.Value;
            Assert.True(Math.Abs(referenceBounds.Left - b.Left) > 2, $"left: {referenceBounds.Left} vs {b.Left}");
            Assert.True(Math.Abs(referenceBounds.Top - b.Top) > 2, $"top: {referenceBounds.Top} vs {b.Top}");
            Assert.True(Math.Abs(referenceBounds.Right - b.Right) > 2, $"right: {referenceBounds.Right} vs {b.Right}");
            Assert.True(Math.Abs(referenceBounds.Bottom - b.Bottom) > 2, $"bottom: {referenceBounds.Bottom} vs {b.Bottom}");
        }

        /// <summary>Чередование: null, кадр, null (0,2 с), кадр в другом месте — с последнего непустого кадра
        /// прошло 0,4 с (короче 0,5), якорь прежний, фигура со сдвигом от эталона (0; +0,4 м).</summary>
        [Fact]
        public void Alternation_NullThenFrameThenNull_GapCountedFromLastNonNull()
        {
            var clock = new FakeClock();
            CanonicalFrame reference = new RitualLeader(TuningSettings.DefaultHoldSec).PoseAt(0);
            CanonicalFrame anchor = ReRoot(reference, -2.78, -0.04);
            CanonicalFrame returned = ReRoot(reference, -2.78, -0.04 + (0.4 / Leg));
            Rect? userBounds = null;
            Rect? directBounds = null;
            CanonicalFrame? anchorSeen = null;
            StaRunner.Run(() =>
            {
                var canvas = BuildCanvas(reference, userAtReferenceRoot: true, clock);
                canvas.SetUser(null, null);   // пустой кадр до первого непустого
                canvas.SetUser(anchor, null); // первый непустой кадр — якорь
                clock.AdvanceSec(0.2);
                canvas.SetUser(null, null);   // пропадание 0,2 с: якорь и отсчёт не трогает
                clock.AdvanceSec(0.2);        // суммарно 0,4 с от последнего непустого кадра
                canvas.SetUser(returned, null);
                anchorSeen = canvas.UserAnchor;
                userBounds = canvas.UserBounds();

                var direct = BuildCanvas(reference, userAtReferenceRoot: false, clock);
                direct.SetUser(ReRoot(reference, 0.0, 0.4 / Leg), null);
                directBounds = direct.UserBounds();
            });

            Assert.Same(anchor, anchorSeen);
            Assert.True(userBounds.HasValue);
            Assert.True(directBounds.HasValue);
            Within(directBounds.Value, userBounds.Value, 2.0);
        }
    }
}
