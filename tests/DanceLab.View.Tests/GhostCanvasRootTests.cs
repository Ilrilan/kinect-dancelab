using System;
using System.Windows;
using DanceLab.Core.Canonical;
using DanceLab.Core.Profiles;
using DanceLab.Core.Settings;
using DanceLab.Player;
using Xunit;
using Xunit.Abstractions;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконные тесты корня фигуры игрока у корня эталона (S123, T110f, specs/player/pre-game.md):
    /// DisplayRoot числами, поведение при выключенном переключателе (первый тест до включения), габарит
    /// нарисованной фигуры при включённом, якорь от первого кадра игрока и сброс ResetFrame.
    /// Мера рендера — геометрический помощник GhostCanvas.UserBounds (S123, T110f): та же проекция,
    /// что ReferenceBounds; пиксельный разбор не используется — капсулы фигур рисуются цветами сторон
    /// (ghost-sides S1), точные 0xB39DDB/0xE0E0E0 покрывают только торс и центр. Всё в StaRunner:
    /// WPF-элементы требуют STA, окно не создаётся и не показывается.
    /// </summary>
    public class GhostCanvasRootTests
    {
        private const double ScalePxPerM = (520 * 0.84) / 1.9;
        private const double FloorScreenY = 520 * 0.92;
        private const double CenterScreenX = 210;

        /// <summary>Фиксированные часы якоря для BuildScene (приём GhostCanvasAnchorResetTests): зазор
        /// между кадрами SetUser всегда 0, подмену якоря по перерыву UserAnchorResetSec (0,5 с) реальные
        /// часы под нагрузкой исключают — иначе второй SetUser теста мог молча сменить якорь первого кадра.</summary>
        private static readonly DateTime FixedUtcNow = new DateTime(2026, 12, 21, 12, 0, 0, DateTimeKind.Utc);

        private readonly ITestOutputHelper output;

        public GhostCanvasRootTests(ITestOutputHelper output)
        {
            this.output = output;
        }

        /// <summary>Сцена входа (specs/player/pre-game.md): холст 420 на 520, статичный вид сцены,
        /// длины костей FromLeg(0.85), эталон new RitualLeader(TuningSettings.DefaultHoldSec).PoseAt(0), игрок та же поза с реальным корнем.
        /// Часы якоря подставлены фиксированные: якорь первого кадра игрока при построении сцены детерминирован.
        /// Раскладка запрошена явно (Measure, Arrange, UpdateLayout) до чтения границ.</summary>
        private static GhostCanvas BuildScene(CanonicalFrame referenceFrame, CanonicalFrame? userFrame, bool userAtReferenceRoot)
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
            canvas.AnchorClock = new FakeClock(FixedUtcNow); // часы якоря теперь IClock (T112s-a9)
            canvas.SetLengths(GhostLengths.FromLeg(0.85));
            canvas.SetGroundShift(0);
            canvas.SetReference(referenceFrame);
            if (userFrame != null)
            {
                canvas.SetUser(userFrame, null);
            }

            canvas.SetStaticView(ScalePxPerM, FloorScreenY, CenterScreenX);
            canvas.Measure(new Size(420, 520));
            canvas.Arrange(new Rect(0, 0, 420, 520));
            canvas.UpdateLayout();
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

        [Fact]
        public void DisplayRoot_AddsUserMovementFromAnchorToReferenceRoot()
        {
            var reference = ReRoot(new RitualLeader(TuningSettings.DefaultHoldSec).PoseAt(0), 0.3, -0.2);
            var user = ReRoot(new RitualLeader(TuningSettings.DefaultHoldSec).PoseAt(0), -2.78, 0.06);
            var anchor = ReRoot(new RitualLeader(TuningSettings.DefaultHoldSec).PoseAt(0), -2.60, 0.10);

            var (fwd, side) = GhostCanvas.DisplayRoot(user, reference, anchor);

            Assert.Equal(0.12, fwd, 6);
            Assert.Equal(-0.24, side, 6);
        }

        /// <summary>Первый тест до включения: при выключенном переключателе поведение прежнее — корень фигуры
        /// игрока там, куда говорит поза кадра (реальное положение в комнате), фигура не совпадает с эталоном.</summary>
        [Fact]
        public void UserAtReferenceRootOff_KeepsRealRootBehavior()
        {
            CanonicalFrame reference = new RitualLeader(TuningSettings.DefaultHoldSec).PoseAt(0);
            CanonicalFrame user = ReRoot(reference, -2.78, -0.04);
            Rect? userBounds = null;
            Rect referenceBounds = Rect.Empty;
            StaRunner.Run(() =>
            {
                var canvas = BuildScene(reference, user, userAtReferenceRoot: false);
                referenceBounds = canvas.ReferenceBounds();
                userBounds = canvas.UserBounds();
            });

            Assert.True(userBounds.HasValue);
            output.WriteLine($"reference bounds: {referenceBounds}");
            output.WriteLine($"user bounds:      {userBounds.Value}");
            var dc = Center(referenceBounds);
            var du = Center(userBounds.Value);
            output.WriteLine($"center distance: dx={Math.Abs(dc.X - du.X):0.0} px, dy={Math.Abs(dc.Y - du.Y):0.0} px");
            var b = userBounds.Value;
            // прежнее поведение: фигура игрока стоит в стороне и мельче — ни одна сторона не совпадает с эталоном
            Assert.True(Math.Abs(referenceBounds.Left - b.Left) > 2, $"left: {referenceBounds.Left} vs {b.Left}");
            Assert.True(Math.Abs(referenceBounds.Top - b.Top) > 2, $"top: {referenceBounds.Top} vs {b.Top}");
            Assert.True(Math.Abs(referenceBounds.Right - b.Right) > 2, $"right: {referenceBounds.Right} vs {b.Right}");
            Assert.True(Math.Abs(referenceBounds.Bottom - b.Bottom) > 2, $"bottom: {referenceBounds.Bottom} vs {b.Bottom}");
        }

        /// <summary>При включённом переключателе фигура игрока (якорь — её первый кадр) рисуется у корня эталона:
        /// габарит совпадает с габаритом эталона в пределах 2 пикселей по всем сторонам (S123).</summary>
        [Fact]
        public void UserAtReferenceRootOn_DrawsUserAtReferenceBounds()
        {
            CanonicalFrame reference = new RitualLeader(TuningSettings.DefaultHoldSec).PoseAt(0);
            CanonicalFrame user = ReRoot(reference, -2.78, -0.04);
            Rect? userBounds = null;
            Rect referenceBounds = Rect.Empty;
            StaRunner.Run(() =>
            {
                var canvas = BuildScene(reference, user, userAtReferenceRoot: true);
                referenceBounds = canvas.ReferenceBounds();
                userBounds = canvas.UserBounds();
            });

            Assert.True(userBounds.HasValue);
            Within(referenceBounds, userBounds.Value, 2.0);
        }

        /// <summary>Якорь — первый показанный кадр: после сдвига игрока на 0,5 длины ноги вперёд нарисованный
        /// корень равен корню эталона плюс 0,5 длины ноги — числа DisplayRoot и одинаковый габарит с холстом,
        /// которому корень (0,5; 0) задан напрямую.</summary>
        [Fact]
        public void Anchor_FirstUserFrame_ThenRootFollowsMovement()
        {
            CanonicalFrame reference = new RitualLeader(TuningSettings.DefaultHoldSec).PoseAt(0);
            CanonicalFrame anchor = ReRoot(reference, -2.78, -0.04);
            CanonicalFrame moved = ReRoot(reference, -2.28, -0.04); // +0,5 длины ноги вперёд
            Rect? movedBounds = null;
            Rect? directBounds = null;
            StaRunner.Run(() =>
            {
                var (fwd, side) = GhostCanvas.DisplayRoot(moved, reference, anchor);
                Assert.Equal(0.5, fwd, 6);
                Assert.Equal(0.0, side, 6);

                var canvas = BuildScene(reference, anchor, userAtReferenceRoot: true);
                canvas.SetUser(moved, null); // якорь остаётся первым кадром
                movedBounds = canvas.UserBounds();

                // сравнение: тот же корень (0,5; 0) без подстановки — переключатель выключен, кадр рисуется как есть
                var direct = BuildScene(reference, ReRoot(reference, 0.5, 0.0), userAtReferenceRoot: false);
                directBounds = direct.UserBounds();
            });

            Assert.True(movedBounds.HasValue);
            Assert.True(directBounds.HasValue);
            Within(directBounds.Value, movedBounds.Value, 2.0);
        }

        /// <summary>ResetFrame сбрасывает якорь: следующий кадр игрока снова задаёт якорь — после сброса
        /// сдвинутый кадр рисуется у корня эталона, как при первом показе.</summary>
        [Fact]
        public void ResetFrame_ClearsAnchor_NextUserFrameAnchorsAgain()
        {
            CanonicalFrame reference = new RitualLeader(TuningSettings.DefaultHoldSec).PoseAt(0);
            CanonicalFrame first = ReRoot(reference, -2.78, -0.04);
            CanonicalFrame second = ReRoot(reference, -2.28, -0.04);
            Rect? userBounds = null;
            Rect referenceBounds = Rect.Empty;
            StaRunner.Run(() =>
            {
                var canvas = BuildScene(reference, first, userAtReferenceRoot: true);
                canvas.ResetFrame();
                canvas.SetUser(second, null); // без сброса якоря корень был бы reference + (second - first)
                referenceBounds = canvas.ReferenceBounds();
                userBounds = canvas.UserBounds();
            });

            Assert.True(userBounds.HasValue);
            Within(referenceBounds, userBounds.Value, 2.0);
        }
    }
}
