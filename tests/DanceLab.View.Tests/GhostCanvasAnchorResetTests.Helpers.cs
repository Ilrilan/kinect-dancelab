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
    public partial class GhostCanvasAnchorResetTests
    {
        private const double FloorScreenY = 520 * 0.92;
        private const double CenterScreenX = 210;
        private const double Leg = 0.85; // FromLeg(0.85): RootForward/RootSide кадра — в долях длины ноги

        private readonly ITestOutputHelper output;

        public GhostCanvasAnchorResetTests(ITestOutputHelper output)
        {
            this.output = output;
        }

        /// <summary>Сцена входа (specs/player/trial-pre-game.md): холст 420 на 520, статичный вид сцены,
        /// длины костей FromLeg(0.85), эталон new RitualLeader(TuningSettings.DefaultHoldSec).PoseAt(0), часы подставлены.</summary>
        internal static GhostCanvas BuildCanvas(CanonicalFrame reference, bool userAtReferenceRoot, FakeClock clock)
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
        internal static CanonicalFrame ReRoot(CanonicalFrame frame, double rootForward, double rootSide)
        {
            return new CanonicalFrame(frame.TSec, frame.Bones, frame.BoneValid, frame.TorsoLeanRad, frame.TorsoTurnRad, frame.HeadTiltRad,
                    rootForward, rootSide, frame.RootHeight, frame.HeadingRad, frame.TorsoRollRad, frame.TorsoBasis);
        }
        internal static void Within(Rect expected, Rect actual, double tolerancePx)
        {
            Assert.True(Math.Abs(expected.Left - actual.Left) <= tolerancePx, $"left: {expected.Left} vs {actual.Left}");
            Assert.True(Math.Abs(expected.Top - actual.Top) <= tolerancePx, $"top: {expected.Top} vs {actual.Top}");
            Assert.True(Math.Abs(expected.Right - actual.Right) <= tolerancePx, $"right: {expected.Right} vs {actual.Right}");
            Assert.True(Math.Abs(expected.Bottom - actual.Bottom) <= tolerancePx, $"bottom: {expected.Bottom} vs {actual.Bottom}");
        }
    }

    /// <summary>Подставляемые часы: тест двигает время между кадрами SetUser.</summary>
    internal sealed class FakeClock
    {
        public DateTime Utc { get; private set; } = new DateTime(2026, 12, 19, 12, 0, 0, DateTimeKind.Utc);

        public DateTime Now() => Utc;

        public void AdvanceSec(double seconds) => Utc = Utc.AddSeconds(seconds);
    }
}