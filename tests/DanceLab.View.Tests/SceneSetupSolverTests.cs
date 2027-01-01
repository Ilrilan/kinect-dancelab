// SceneSetupSolverTests — факты решателя полной настройки сцены на заглушке хоста (T111f8sv1):
// тело решателя переехало в Features/SceneSetupSolver.cs; показы строит GestureMath.FromScreen
// по эталонному экрану, как в тестах решателя ядра SceneTests.ScreenSolver (S113).
using System;
using System.Collections.Generic;
using DanceLab.Core.Gestures;
using DanceLab.Core.Scene;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class SceneSetupSolverTests
    {
        private const double DiagonalIn = 65.0;

        /// <summary>Плечо игрока, как в тестах решателя ядра (S112).</summary>
        private static readonly Vec3 Shoulder = new Vec3(0.1, 1.35, 2.7);

        /// <summary>Пять точек калибровки в порядке показа (S112).</summary>
        private static readonly (double U, double V)[] Targets =
        {
            (0.5, 0.5), (0.15, 0.85), (0.85, 0.85), (0.85, 0.15), (0.15, 0.15)
        };

        /// <summary>Заглушка хоста окна: исходы копятся, данные решателя записываются в поля.</summary>
        private sealed class StubHost : ISceneSetupSolverHost
        {
            public double? SceneSetupDiagonal { get; set; } = DiagonalIn;
            public List<ScreenAim> SceneSetupAims { get; } = new();
            public List<ScreenAim> SceneSetupPassAims { get; } = new();
            public SceneSetupPlace SceneSetupPlace { get; set; } = SceneSetupPlace.Center;
            public ScreenPlane? SceneSetupActing { get; set; }
            public int SceneSetupRound { get; set; } = 1;
            public List<(double X, double Z)> SceneSetupCenterSamples { get; } = new();
            public ScreenPlane? SolvedValue { get; private set; }
            public ScreenPlane? SceneSetupSolved { set => SolvedValue = value; }
            public double LastMeanValue { get; private set; } = double.NaN;
            public double SceneSetupLastMeanM { set => LastMeanValue = value; }
            public double CenterXValue { get; private set; } = double.NaN;
            public double SceneSetupCenterX { set => CenterXValue = value; }
            public double CenterZValue { get; private set; } = double.NaN;
            public double SceneSetupCenterZ { set => CenterZValue = value; }
            public SceneSettings Scene { get; set; } = SceneSettings.Empty;
            public string SceneSetupPlaceName(SceneSetupPlace place) => "место";
            public (double X, double Z, double LeftX, double LeftZ)? SceneSetupPlayerPosition() => null;
            public void Note(string kind, string details)
            {
            }

            public void SayDebug(string line)
            {
            }

            public double SceneCheckTolM { get; } = 0.10;
            public int SetupMaxRounds { get; } = 2;
            public bool SceneSaved { get; private set; }
            public void SaveScene() => SceneSaved = true;
            public List<string> Outcomes { get; } = new();
            public void EmitSceneSolved(string outcome) => Outcomes.Add(outcome);
        }

        /// <summary>Эталонный экран 65 дюймов (S112): центр, азимут и наклон из тестов решателя ядра.</summary>
        private static ScreenPlane Truth()
        {
            var diagonalM = DiagonalIn * 0.0254;
            var heightM = diagonalM / Math.Sqrt((ScreenSolver.Aspect * ScreenSolver.Aspect) + 1.0);
            var widthM = ScreenSolver.Aspect * heightM;
            return new ScreenPlane(new Vec3(-0.4, 1.1, 0.2), 10.0, 3.0, widthM, heightM);
        }

        /// <summary>Показ из плеча в точку экрана (u, v) — через GestureMath.FromScreen.</summary>
        private static ScreenAim Aim(ScreenPlane screen, double u, double v)
        {
            return new ScreenAim(u, v, GestureMath.FromScreen(u, v, screen, Shoulder));
        }

        /// <summary>Сошедшиеся показы места: пять точек в показы всех мест и текущего места.</summary>
        private static void AddConvergingAims(StubHost host, ScreenPlane screen)
        {
            foreach (var (u, v) in Targets)
            {
                host.SceneSetupAims.Add(Aim(screen, u, v));
                host.SceneSetupPassAims.Add(Aim(screen, u, v));
            }
        }

        /// <summary>Сошёлся на середине круга (место не последнее): исход Place, решённый экран
        /// действует дальше, среднее в допуске.</summary>
        [Fact]
        public void MidCircleConverged_PlaceOutcome_ActingUpdated()
        {
            var host = new StubHost { SceneSetupPlace = SceneSetupPlace.Left };
            AddConvergingAims(host, Truth());
            var solver = new SceneSetupSolver();

            solver.Solve(host);

            Assert.Equal(new[] { SceneSetupFeature.SolvedPlace }, host.Outcomes);
            Assert.NotNull(host.SolvedValue);
            Assert.Same(host.SolvedValue, host.SceneSetupActing);
            Assert.True(host.LastMeanValue <= host.SceneCheckTolM, "среднее " + host.LastMeanValue);
        }

        /// <summary>Не сошёлся (меньше пяти показов): исход Retry, отклонение — среднее по
        /// показам места на экране, действовавшем в месте (решатель без экрана даёт NaN).</summary>
        [Fact]
        public void NotConverged_RetryOutcome_DeviationFromActingPlane()
        {
            var truth = Truth();
            var host = new StubHost { SceneSetupActing = truth };
            var stray = new ScreenAim(0.5, 0.5, new AimRay(Shoulder, new Vec3(0.0, -1.0, 0.0).Normalized()));
            host.SceneSetupAims.Add(stray);
            host.SceneSetupPassAims.Add(stray);
            var solver = new SceneSetupSolver();

            solver.Solve(host);

            Assert.Equal(new[] { SceneSetupFeature.SolvedRetry }, host.Outcomes);
            Assert.Equal(ScreenSolver.ResidualM(truth, stray), solver.LastDeviationM, 9);
        }

        /// <summary>Не сошёлся: показы места сняты (показы прежних мест остаются), показы места
        /// и пробы центра сброшены (S113).</summary>
        [Fact]
        public void NotConverged_PlaceShowsAndCenterSamplesCleared()
        {
            var truth = Truth();
            var host = new StubHost { SceneSetupActing = truth };
            var stray = new ScreenAim(0.5, 0.5, new AimRay(Shoulder, new Vec3(0.0, -1.0, 0.0).Normalized()));
            host.SceneSetupAims.Add(Aim(truth, 0.5, 0.5)); // показ прежнего места остаётся
            host.SceneSetupAims.Add(stray);
            host.SceneSetupPassAims.Add(stray);
            host.SceneSetupCenterSamples.Add((0.2, 2.3));

            new SceneSetupSolver().Solve(host);

            Assert.Single(host.SceneSetupAims);
            Assert.Empty(host.SceneSetupPassAims);
            Assert.Empty(host.SceneSetupCenterSamples);
        }

        /// <summary>Конец круга в допуске (место Right): сцена записана с решённым экраном и
        /// проверкой, исход Saved.</summary>
        [Fact]
        public void EndOfRoundWithinTolerance_SceneWritten_SavedOutcome()
        {
            var host = new StubHost { SceneSetupPlace = SceneSetupPlace.Right };
            AddConvergingAims(host, Truth());

            new SceneSetupSolver().Solve(host);

            Assert.Equal(new[] { SceneSetupFeature.SolvedSaved }, host.Outcomes);
            Assert.True(host.SceneSaved);
            Assert.NotNull(host.Scene.Screen);
            Assert.Equal(DiagonalIn, host.Scene.DiagonalIn, 3);
            Assert.True(host.Scene.CheckErrorM <= host.SceneCheckTolM, "проверка " + host.Scene.CheckErrorM);
        }

        /// <summary>Факт: штампы сохранённой сцены берутся с часов решателя (T112s-a9):
        /// WithScreen и WithCheck получают показание подставных часов, а не системное сейчас.</summary>
        [Fact]
        public void EndOfRoundWithinTolerance_FakeClock_SceneStampsFromClock()
        {
            var host = new StubHost { SceneSetupPlace = SceneSetupPlace.Right };
            AddConvergingAims(host, Truth());
            var clock = new FakeClock(new DateTime(2027, 1, 1, 12, 0, 0, DateTimeKind.Utc));

            new SceneSetupSolver { Clock = clock }.Solve(host);

            Assert.Equal(new[] { SceneSetupFeature.SolvedSaved }, host.Outcomes);
            Assert.Equal(clock.UtcNow, host.Scene!.CheckedUtc);
        }
    }
}
