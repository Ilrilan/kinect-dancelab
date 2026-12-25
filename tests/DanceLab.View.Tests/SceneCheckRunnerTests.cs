// T111f8sl29: тесты сущности запуска и тика быстрой проверки сцены (SceneCheckRunner):
// старт, шаг линзы, пропуск, приём точки, открытие после входа. Приём показа рукой
// (трекер, звук, макет) без окна не проверяется, как и в SceneCheckFeatureTests.Open.cs.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using DanceLab.Capture;
using DanceLab.Core.Flow;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Вид с валидным макетом проверки: тик до приёма показа (T111f8sl29).</summary>
    internal sealed class RectSceneCheckView : ISceneCheckView
    {
        public List<string> Calls { get; } = new List<string>();
        public PreGameScreen CurrentScreenValue = PreGameScreen.Menu;
        public Rect RectValue = new Rect(0, 0, 300, 400);

        public PreGameScreen CurrentScreen => CurrentScreenValue;
        public double? SelectedDiagonalStep => null;
        public double? SelectedSensorHeightStep => null;
        public bool SelectedSensorHeightBySensor => false;

        public void Show(PreGameScreen screen, string? remeasureProfileId = null) => Calls.Add("Show " + screen);
        public void SetSceneCheckNoScreen(bool noScreen = true) => Calls.Add("SetSceneCheckNoScreen " + noScreen);
        public void SetSceneCheckOverTolerance(bool overTolerance = true) => Calls.Add("SetSceneCheckOverTolerance " + overTolerance);
        public void SetSceneCheckHold(double progress) => Calls.Add("SetSceneCheckHold " + progress.ToString(CultureInfo.InvariantCulture));
        public Rect SceneCheckViewRect() => RectValue;
        public void SetSceneCheck(int shown, int total, string result) => Calls.Add("SetSceneCheck " + shown + " " + total + " " + result);
        public void SetSceneCheckPoint(double u, double v) => Calls.Add("SetSceneCheckPoint " + u.ToString(CultureInfo.InvariantCulture) + " " + v.ToString(CultureInfo.InvariantCulture));
        public void SetMeasuredSensorHeight(double measuredM) => Calls.Add("SetMeasuredSensorHeight " + measuredM.ToString(CultureInfo.InvariantCulture));
        public void SetScene(SceneSettings scene) => Calls.Add("SetScene");
    }

    /// <summary>Тесты SceneCheckRunner (T111f8sl29): запуск и тик проверки на заглушках
    /// окна и вида; состояние — отдельная сущность SceneCheckState.</summary>
    public class SceneCheckRunnerTests
    {
        /// <summary>Заглушки и runner в одном сборе (T111f8sl29).</summary>
        private static (SceneCheckRunner Runner, SceneCheckState State, StubSceneCheckView View, StubSceneCheckHost Host, RecordingPreGameFlow Flow) MakeRunner()
        {
            var host = new StubSceneCheckHost();
            var view = new StubSceneCheckView();
            var state = new SceneCheckState();
            var flow = new RecordingPreGameFlow();
            var runner = new SceneCheckRunner(host, view, state, new SceneSetupShowAccept(1.0, 3.0), flow, null);
            return (runner, state, view, host, flow);
        }

        /// <summary>Сессия на фейковом источнике: сенсор не нужен (как в SceneCheckFeatureTests).</summary>
        private static PlayerSession MakeSession()
        {
            return new PlayerSession("kinect", new FakeSource(), () => null, () => "test");
        }

        /// <summary>Фейковый источник позы: кадры не подаются, сенсор не нужен.</summary>
        private sealed class FakeSource : IPoseSource
        {
            public string TrackerId => "kinect-sdk-2";
            public SensorInfo Sensor { get; } = new SensorInfo("fake", null, null, null);
            public bool IsAvailable => true;
#pragma warning disable CS0067
            public event Action<SkeletonFrame>? FrameReceived;
#pragma warning restore CS0067
            public void Start() { }

            public void Stop() { }

            public void Dispose() { }
        }

        /// <summary>Раковина событий, которая в момент подачи читает шаг линзы (T111f4n):
        /// как RecordingPreGameFlow, но с ссылкой на runner, ставится после его создания.</summary>
        private sealed class StepReadingFlow : IPreGameFlow
        {
            internal SceneCheckRunner? Runner; // ставится после создания runner

            /// <summary>Записанные события в порядке подачи: пары (вид, цель).</summary>
            internal List<(CommandKind Kind, string? TargetId)> Events { get; } = new();

            /// <summary>Шаг линзы, прочитанный в момент каждой подачи.</summary>
            internal List<string> StepsAtEmit { get; } = new();

            public void Emit(CommandKind kind, string? targetId)
            {
                Events.Add((kind, targetId));
                StepsAtEmit.Add(Runner?.Step() ?? string.Empty);
            }
        }

        /// <summary>Факт: старт сбрасывает состояние (номер точки, ошибки, признак «выше
        /// допуска») и показывает первую точку с счётчиком «1 из 3» (S114, T109s).</summary>
        [Fact]
        public void StartSceneCheck_ResetsState_AndShowsFirstPoint()
        {
            StaRunner.Run(() =>
            {
                var (runner, state, view, host, flow) = MakeRunner();
                state.sceneCheckIndex = 2;
                state.sceneCheckErrors[0] = 0.5;
                runner.StartSceneCheck();
                Assert.True(state.sceneCheckActive);
                Assert.Equal(0, state.sceneCheckIndex);
                Assert.False(state.sceneCheckFailed);
                Assert.Equal(0.0, state.sceneCheckErrors[0], 9);
                Assert.Equal(new[]
                {
                    "SetSceneCheckNoScreen False",
                    "SetSceneCheckOverTolerance False",
                    "SetSceneCheckHold 0",
                    "Show SceneCheck",
                    "SetSceneCheckPoint 0.25 0.75",
                    "SetSceneCheck 1 3 ",
                }, view.Calls);
                Assert.Empty(flow.Events);
            });
        }

        /// <summary>Факт: «Позже» на экране проверки выключает проверку и возвращает меню (S114, T109s).</summary>
        [Fact]
        public void SkipSceneCheck_OnCheckScreen_ClearsAndShowsMenu()
        {
            StaRunner.Run(() =>
            {
                var (runner, state, view, host, flow) = MakeRunner();
                state.sceneCheckActive = true;
                view.CurrentScreenValue = PreGameScreen.SceneCheck;
                runner.SkipSceneCheck();
                Assert.False(state.sceneCheckActive);
                Assert.False(state.sceneCheckFailed);
                Assert.Contains("SetSceneCheckOverTolerance False", view.Calls);
                Assert.Contains("Show Menu", view.Calls);
            });
        }

        /// <summary>Факт: «Позже» вне экрана проверки не переходит в меню (S114, T109s).</summary>
        [Fact]
        public void SkipSceneCheck_OnOtherScreen_DoesNotShowMenu()
        {
            StaRunner.Run(() =>
            {
                var (runner, state, view, host, flow) = MakeRunner();
                state.sceneCheckActive = true;
                view.CurrentScreenValue = PreGameScreen.Menu;
                runner.SkipSceneCheck();
                Assert.False(state.sceneCheckActive);
                Assert.DoesNotContain(view.Calls, c => c.StartsWith("Show"));
            });
        }

        /// <summary>Факт: шаг линзы по состоянию — Done при сроке итога, NoScreen без экрана
        /// сцены, Failed выше допуска, Point2 на второй точке (T111f4, часть e).</summary>
        [Fact]
        public void Step_ReturnsRow_ByState()
        {
            StaRunner.Run(() =>
            {
                var (runner, state, view, host, flow) = MakeRunner();
                state.sceneCheckDoneUntil = 1.0;
                Assert.Equal("Done", runner.Step());
                state.sceneCheckDoneUntil = -1.0;
                host.SceneValue = SceneSettings.Empty; // экрана сцены нет
                Assert.Equal("NoScreen", runner.Step());
                host.SceneValue = SceneCheckFeature.DemoSceneParams(); // экран записан
                state.sceneCheckFailed = true;
                Assert.Equal("Failed", runner.Step());
                state.sceneCheckFailed = false;
                state.sceneCheckActive = true;
                state.sceneCheckIndex = 1;
                Assert.Equal("Point2", runner.Step());
            });
        }

        /// <summary>Факт: итог выше допуска читается раньше «экрана сцены нет» (T111f4n):
        /// при Failed и отсутствии экрана сцены линза даёт Failed, а не NoScreen.</summary>
        [Fact]
        public void Step_Failed_WithoutSceneScreen_ReturnsFailed()
        {
            StaRunner.Run(() =>
            {
                var (runner, state, _, host, _) = MakeRunner();
                host.SceneValue = SceneSettings.Empty; // экрана сцены нет
                state.sceneCheckFailed = true;
                Assert.Equal("Failed", runner.Step());
            });
        }

        /// <summary>Факт: автоуход итога подаёт событие первым, сброс срока вторым (T111f4n):
        /// в момент подачи Elapsed линза ещё читает шаг Done, после тика срок сброшен.</summary>
        [Fact]
        public void StepSceneCheck_DoneDeadline_EmitsElapsedBeforeReset()
        {
            StaRunner.Run(() =>
            {
                var host = new StubSceneCheckHost();
                var view = new StubSceneCheckView();
                var state = new SceneCheckState();
                var flow = new StepReadingFlow();
                var runner = new SceneCheckRunner(host, view, state, new SceneSetupShowAccept(1.0, 3.0), flow, null);
                flow.Runner = runner; // ссылка на runner ставится после его создания
                state.sceneCheckDoneUntil = 0.5;
                view.CurrentScreenValue = PreGameScreen.SceneCheck;
                host.SceneValue = SceneSettings.Empty; // экрана сцены нет: сброшенный срок линза читала бы как NoScreen
                runner.StepSceneCheck(0.6);
                var elapsed = Assert.Single(flow.Events);
                Assert.Equal(CommandKind.Elapsed, elapsed.Kind);
                Assert.Equal(new[] { "Done" }, flow.StepsAtEmit);
                Assert.Equal(-1.0, state.sceneCheckDoneUntil, 9);
            });
        }

        /// <summary>Факт: тик без остановленной руки копит часы и ведёт кольцо удержания,
        /// событие точки не подаётся (S114, T110s3); приём рукой без окна не проверяется.</summary>
        [Fact]
        public void StepSceneCheck_AdvancesClock_UpdatesHold_NoPointEvent()
        {
            StaRunner.Run(() =>
            {
                var host = new StubSceneCheckHost();
                var view = new RectSceneCheckView();
                var state = new SceneCheckState();
                var flow = new RecordingPreGameFlow();
                var runner = new SceneCheckRunner(host, view, state, new SceneSetupShowAccept(1.0, 3.0), flow, null);
                state.sceneCheckActive = true;
                view.CurrentScreenValue = PreGameScreen.SceneCheck;
                runner.StepSceneCheck(0.5);
                runner.StepSceneCheck(0.5);
                Assert.Equal(1.0, state.sceneCheckClock, 9);
                Assert.Equal(2, view.Calls.Count(c => c.StartsWith("SetSceneCheckHold")));
                Assert.Empty(flow.Events);
            });
        }

        /// <summary>Факт: без сенсорной сессии открытие после входа ничего не делает (S114, S105).</summary>
        [Fact]
        public void OpenSceneCheckAfterLogin_WithoutSession_DoesNothing()
        {
            StaRunner.Run(() =>
            {
                var (runner, state, view, host, flow) = MakeRunner();
                runner.OpenSceneCheckAfterLogin();
                Assert.Empty(view.Calls);
            });
        }

        /// <summary>Факт: экрана сцены нет — предложение настройки вместо проверки (S114, T110b).</summary>
        [Fact]
        public void OpenSceneCheckAfterLogin_NoScreen_SuggestsSetup()
        {
            StaRunner.Run(() =>
            {
                var (runner, state, view, host, flow) = MakeRunner();
                host.SessionValue = MakeSession();
                host.SceneValue = SceneSettings.Empty; // Screen == null
                runner.OpenSceneCheckAfterLogin();
                Assert.Equal(new[] { "Show SceneCheck", "SetSceneCheckNoScreen True" }, view.Calls);
            });
        }

        /// <summary>Факт: экран сцены записан — проверка стартует с первой точки (S114, T109s).</summary>
        [Fact]
        public void OpenSceneCheckAfterLogin_WithScreen_StartsCheck()
        {
            StaRunner.Run(() =>
            {
                var (runner, state, view, host, flow) = MakeRunner();
                host.SessionValue = MakeSession();
                host.SceneValue = SceneCheckFeature.DemoSceneParams(); // экран записан
                runner.OpenSceneCheckAfterLogin();
                Assert.True(state.sceneCheckActive);
                Assert.Equal(new[]
                {
                    "SetSceneCheckNoScreen False",
                    "SetSceneCheckOverTolerance False",
                    "SetSceneCheckHold 0",
                    "Show SceneCheck",
                    "SetSceneCheckPoint 0.25 0.75",
                    "SetSceneCheck 1 3 ",
                }, view.Calls);
            });
        }
    }
}
