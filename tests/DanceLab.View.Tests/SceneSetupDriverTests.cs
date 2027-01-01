// T111f8aj (T111f8, шаг С-3): безоконная проверка водителей снимков SceneSetupDriver.
// Тела перенесены из SceneSetupFeature слово в слово, состояние шага и элемент вида —
// записывающая заглушка ISceneSetupDriverHost. Окно и элементы не создаются: заглушка
// отдаёт числа ShellWidth/ShellHeight и считает вызовы UpdateShellLayout (T112s-c6f);
// тест идёт в STA-потоке (StaRunner), геометрия и число тиков от чисел не зависят.

using System.Collections.Generic;
using System.Windows.Controls;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Водители снимков настройки сцены (S128, T110af3c): демо-сдвиг в зону,
    /// ожидание шага места, проход показов — число тиков, установка и снятие демо-позы.</summary>
    public class SceneSetupDriverTests
    {
        [Fact]
        public void DemoShiftM_TwentyCmPastZone()
        {
            Assert.Equal(SceneSetupZoneRule.SetupPlaceShiftM + 0.20, SceneSetupDriver.DemoShiftM(SceneSetupPlace.Left), 9);
            Assert.Equal(-(SceneSetupZoneRule.SetupPlaceShiftM + 0.20), SceneSetupDriver.DemoShiftM(SceneSetupPlace.Right), 9);
            Assert.Equal(0.0, SceneSetupDriver.DemoShiftM(SceneSetupPlace.Center), 9);
        }

        [Fact]
        public void DrivePlaceWait_OutsidePlaceStep_DoesNotTickOrPose()
        {
            StaRunner.Run(() =>
            {
                var host = new FakeDriverHost { Stage = SceneSetupStage.Points };

                SceneSetupDriver.DrivePlaceWait(host);

                Assert.Equal(0, host.StepCalls);
                Assert.Null(host.GestureDemoPose);
            });
        }

        [Fact]
        public void DrivePlaceWait_OnPlaceStep_SetsPoseAndTicks33()
        {
            StaRunner.Run(() =>
            {
                var host = new FakeDriverHost { Stage = SceneSetupStage.Place };

                SceneSetupDriver.DrivePlaceWait(host);

                Assert.NotNull(host.GestureDemoPose);
                Assert.Equal(33, host.StepCalls);
            });
        }

        [Fact]
        public void DrivePass_OutsidePointsStep_DoesNotTick()
        {
            StaRunner.Run(() =>
            {
                var host = new FakeDriverHost { Stage = SceneSetupStage.Place };

                SceneSetupDriver.DrivePass(host, 12.0, 0.6);

                Assert.Equal(0, host.StepCalls);
                Assert.Null(host.GestureDemoPose);
            });
        }

        [Fact]
        public void DrivePass_OnPointsStep_OneTarget_Ticks181AndClearsPose()
        {
            StaRunner.Run(() =>
            {
                var host = new FakeDriverHost
                {
                    Stage = SceneSetupStage.Points,
                    Targets = new (double U, double V)[] { (0.5, 0.5) },
                };

                SceneSetupDriver.DrivePass(host, 0.0, 0.0);

                Assert.Equal(180 + 1, host.StepCalls); // 180 тиков на точку плюс один после снятия позы
                Assert.Equal(2, host.PoseSetCalls);    // поза поставлена и снята
                Assert.Equal(1, host.UpdateShellLayoutCalls); // компоновка оболочки — операция владельца (T112s-c6f)
                Assert.Null(host.GestureDemoPose);     // в конце прохода позы нет
            });
        }

        /// <summary>Записывающая заглушка владельца: состояние шага — свойства с установкой,
        /// Step считает тики.</summary>
        private sealed class FakeDriverHost : ISceneSetupDriverHost
        {
            public double ShellWidth { get; set; } = 800.0; // числа игровой площади вместо элемента (T112s-c6f)
            public double ShellHeight { get; set; } = 600.0;
            public int UpdateShellLayoutCalls;
            public void UpdateShellLayout() => UpdateShellLayoutCalls++;
            public SceneSetupStage Stage { get; set; }
            public int Point { get; set; }
            public List<ScreenAim> PassAims { get; } = new List<ScreenAim>();
            public SceneSetupPlace Place { get; set; } = SceneSetupPlace.Center;
            public double PauseUntil { get; set; } = -1.0;
            public int MaxRounds { get; set; } = 2;
            public (double U, double V)[] Targets { get; set; } = new (double U, double V)[]
            {
                (0.5, 0.5), (0.15, 0.85), (0.85, 0.85), (0.85, 0.15), (0.15, 0.15)
            };

            public int StepCalls;

            public int PoseSetCalls;

            private ReconstructedPose? gestureDemoPose;

            public ReconstructedPose? GestureDemoPose
            {
                get => gestureDemoPose;
                set
                {
                    gestureDemoPose = value;
                    PoseSetCalls++;
                }
            }

            public void Step(double dt)
            {
                StepCalls++;
            }
        }
    }
}
