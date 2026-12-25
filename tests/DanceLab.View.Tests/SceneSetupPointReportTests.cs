// T111f8sl2: безоконная проверка SceneSetupPointReport — направления луча и строки
// отладки и журнала принятой точки показов (вынесено из SceneSetupFeature:
// StepSceneSetupPoints). Окно не создаётся.

using DanceLab.Core.Scene;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>SceneSetupPointReport: азимут и возвышение луча, тексты отладки и журнала.</summary>
    public class SceneSetupPointReportTests
    {
        [Fact]
        public void DebugLine_ContainsRoundPlacePointAndDirection()
        {
            var (debug, _) = SceneSetupPointReport.Lines(new Vec3(0, 0, 1), 2, SceneSetupPlace.Left, 3, 5, double.NaN);

            Assert.StartsWith("Настройка сцены: круг 2", debug);
            Assert.Contains(", место лево", debug);
            Assert.Contains(", точка 4 из 5 принята", debug);
            // луч (0,0,1): азимут 180, возвышение 0
            Assert.EndsWith("направление 180.0 0.0 градусов", debug);
        }

        [Fact]
        public void JournalLine_ContainsRoundPlacePointAndRay()
        {
            var (_, journal) = SceneSetupPointReport.Lines(new Vec3(1, 0, 0), 1, SceneSetupPlace.Right, 0, 5, double.NaN);

            Assert.StartsWith("точка принята: круг 1", journal);
            Assert.Contains(", место право", journal);
            Assert.Contains(", точка 1", journal);
            // луч (1,0,0): азимут 90, возвышение 0
            Assert.Contains("луч 90.0° 0.0°", journal);
        }

        [Fact]
        public void JournalLine_NanOffset_ShowsNoOffset()
        {
            var (_, journal) = SceneSetupPointReport.Lines(new Vec3(0, 0, -1), 1, SceneSetupPlace.Center, 2, 5, double.NaN);

            Assert.EndsWith("смещение нет", journal);
        }

        [Fact]
        public void JournalLine_OffsetShownInCentimeters()
        {
            var (_, journal) = SceneSetupPointReport.Lines(new Vec3(0, 0, -1), 1, SceneSetupPlace.Center, 2, 5, 0.1234);

            Assert.EndsWith("смещение 12.3 см", journal);
        }

        [Fact]
        public void Direction_UpwardAndForward_ShowsElevation()
        {
            // луч (0,1,1): азимут 180 (луч в плоскости Z), возвышение 45
            var (_, journal) = SceneSetupPointReport.Lines(new Vec3(0, 1, 1), 1, SceneSetupPlace.Center, 0, 5, double.NaN);

            Assert.Contains("луч 180.0° 45.0°", journal);
        }

        [Fact]
        public void Direction_TowardSensor_ZeroAzimuthAndElevation()
        {
            var (debug, _) = SceneSetupPointReport.Lines(new Vec3(0, 0, -1), 1, SceneSetupPlace.Center, 0, 5, double.NaN);

            Assert.EndsWith("направление 0.0 0.0 градусов", debug);
        }
    }
}
