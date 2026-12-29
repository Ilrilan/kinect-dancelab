// SensorSessionControllerTests.cs — безоконная проверка остановки сеанса сенсора (T109ze-a4,
// specs/player/reference-views.md, раздел «Игра: второй вид», S135): после StopAsync хост получает пустой кадр человека
// через тот же канал SetGhostUser, каким фича попытки кормит холсты (SensorSessionController.cs,
// вызов при остановке). Заглушка ISensorSessionHost: живые элементы WPF (STA, StaRunner),
// PreGameChrome без окна, SceneFeature над заглушками StubSceneHost/StubSceneView из
// SceneFeatureTests.cs. Сессии нет: StartAsync требует PlayerSession с устройством сенсора и
// без окна не проверяется. Окно не создаётся, сенсор не запускается.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Windows.Controls;
using System.Windows.Threading;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Заглушка хоста сеанса сенсора (T109ze-a4): элементы окна создаются в STA
    /// (SetupWpf), команды окна и чужих фич ведут журнал строк.</summary>
    internal sealed class StubSensorSessionHost : ISensorSessionHost
    {
        public readonly List<string> Log = new List<string>();

        public ComboBox ModeBoxValue = null!;  // элементы и фичи создаёт SetupWpf (STA)
        public ComboBox TrackerBoxValue = null!;
        public Button SensorButtonValue = null!;
        public Grid ViewsValue = null!;
        public Grid SceneViewValue = null!;
        public PreGameChrome PreGameValue = null!;
        public SceneFeature SceneValue = null!;

        public void SetupWpf()
        {
            ModeBoxValue = new ComboBox();
            TrackerBoxValue = new ComboBox();
            SensorButtonValue = new Button();
            ViewsValue = new Grid();
            SceneViewValue = new Grid();
            PreGameValue = new PreGameChrome();
            var view = new StubSceneView();
            view.SetupWpf();
            SceneValue = new SceneFeature(new StubSceneHost(), view);
        }

        public ComboBox modeBox => ModeBoxValue;
        public ComboBox trackerBox => TrackerBoxValue;
        public Button sensorButton => SensorButtonValue;
        public Grid views => ViewsValue;
        public Grid sceneView => SceneViewValue;

        public bool sceneMode { get; set; }
        public PlayerSession? session { get; set; } // сессии нет: сенсор не запускается
        public string SelectedKey => "kinect-sdk";
        public Options opts => Options.Parse(Array.Empty<string>());
        public SessionJournal? journal => null;
        public LiveRecorder? sessionRecorder { set { } }
        public DateTime lastSensorFrameUtc { set { } }

        public void SetStatus(string text) { Log.Add("SetStatus"); }
        public void ResetBodyCalibration() { Log.Add("ResetBodyCalibration"); }
        public void ResetReplayClock() { Log.Add("ResetReplayClock"); }
        public void TrackFloorY(SkeletonFrame frame) { Log.Add("TrackFloorY"); }
        public void TrackReplayFrame(SkeletonFrame frame) { Log.Add("TrackReplayFrame"); }
        public void StopSessionRecorder() { Log.Add("StopSessionRecorder"); }
        public int StopRecorder() { Log.Add("StopRecorder"); return 0; }
        public PreGameChrome preGame => PreGameValue;
        public SceneFeature sceneFeature => SceneValue;
        public void SetGhostUser(CanonicalFrame? frame, double[]? deviationRad)
        {
            Log.Add("SetGhostUser " + (frame == null ? "кадр пуст" : "кадр есть") + ", отклонения " + (deviationRad == null ? "пусты" : "есть"));
        }
    }

    public class SensorSessionControllerTests
    {
        /// <summary>Сущность с заглушкой хоста создаётся и вызывается в одном STA-потоке
        /// (владение WPF). Контекст синхронизации диспетчера, как у UI-потока окна:
        /// продолжения await StopAsync возвращаются на STA-поток; очередь диспетчера качаем
        /// вручную с границей 10 секунд: дольше задача не завершится и тест отказывает,
        /// а не зависает (ревью T109ze-a4).</summary>
        private static void Run(Action<SensorSessionController, StubSensorSessionHost> body)
        {
            StaRunner.Run(() =>
            {
                var host = new StubSensorSessionHost();
                host.SetupWpf();
                var controller = new SensorSessionController();
                SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext(Dispatcher.CurrentDispatcher));
                var task = controller.StopAsync(host); // сессии нет: сброс состояния и пустой кадр человека
                var stopwatch = Stopwatch.StartNew();
                while (!task.IsCompleted && stopwatch.Elapsed < TimeSpan.FromSeconds(10))
                {
                    Dispatcher.CurrentDispatcher.Invoke(DispatcherPriority.Background, new Action(() => { }));
                    Thread.Sleep(1);
                }

                Assert.True(task.IsCompleted,
                    "StopAsync не завершилась за 10 секунд: продолжение не вернулось на диспетчер STA-потока"); // граница ожидания: отказ с сообщением, а не зависание
                task.GetAwaiter().GetResult(); // исключение задачи пробрасывается в тест
                body(controller, host);
            });
        }

        [Fact]
        public void StopAsync_SendsEmptyUserFrame_ToHost()
        {
            Run((controller, host) =>
            {
                Assert.Contains("SetGhostUser кадр пуст, отклонения пусты", host.Log); // человек уходит и из второй сцены (S135, T109ze-a4)
            });
        }
    }
}
