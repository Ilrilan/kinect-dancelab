// SensorSessionControllerTests.cs — безоконная проверка сеанса сенсора (T109ze-a4, T112a2-a,
// specs/player/arch-critic-t109-change.md, сценарии У1-У3): индикатор сенсора идёт операцией
// хоста SetSensorIndicator (класс вида PreGameChrome контроллеру не отдаётся), сырой пол
// сбрасывается через узкую поверхность ISceneActions. Заглушка ISensorSessionHost: элементы
// окна заменены записываемыми значениями и операциями (T112a2-a, T112s-c6f, T112s-c6g),
// сборка SceneFeature идёт в STA (StaRunner); операции показа панелей видов и сцены — в
// заглушке вида ISensorSessionView (T112s-c8a); SceneFeature над заглушками
// StubSceneHost/StubSceneView из SceneFeatureTests.cs, обёрнутая в записывающий декоратор
// CountingSceneActions. Сенсор не запускается: удачный и неудачный старт идут по --replay;
// запись синтетическая, пишется библиотекой захвата во временный каталог (как в
// ReplayControllerTests), настоящие записи не используются; неудачный старт — путь записи,
// которого нет. Окно не создаётся.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Threading;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Reconstruction;
using DanceLab.Player;
using DanceLab.View;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Записывающий декоратор ISceneActions (T112a2-a): считает вызовы ClearRawFloor,
    /// остальные члены передаёт фиче сцены дальше.</summary>
    internal sealed class CountingSceneActions : ISceneActions
    {
        public int ClearRawFloorCalls;
        private readonly ISceneActions inner;
        public CountingSceneActions(ISceneActions inner) { this.inner = inner; }
        public void ClearRawFloor() { ClearRawFloorCalls++; inner.ClearRawFloor(); }
        public void CollectFloorSample(ReconstructedPose pose, long deviceTimeUs) => inner.CollectFloorSample(pose, deviceTimeUs);
        public string FloorHudLine(CultureInfo inv) => inner.FloorHudLine(inv);
        public double FloorYm => inner.FloorYm;
        public void ResetFloor() => inner.ResetFloor();
    }

    /// <summary>Заглушка вида панелей (T112s-c8a): операции показа панелей видов и сцены
    /// пишут списки значений.</summary>
    internal sealed class StubSensorSessionView : ISensorSessionView
    {
        public readonly List<bool> ViewsShownCalls = new List<bool>(); // операции показа панелей (T112s-c7)
        public readonly List<bool> SceneViewShownCalls = new List<bool>();
        public void ShowViews(bool visible) { ViewsShownCalls.Add(visible); }
        public void ShowSceneView(bool visible) { SceneViewShownCalls.Add(visible); }
    }

    /// <summary>Заглушка хоста сеанса сенсора (T109ze-a4): элементы окна заменены записываемыми
    /// значениями и операциями (T112a2-a, T112s-c6f, T112s-c6g), команды окна и чужих фич ведут
    /// журнал строк; SceneFeature над заглушками собирается в STA (SetupWpf).</summary>
    internal sealed class StubSensorSessionHost : ISensorSessionHost
    {
        public readonly List<string> Log = new List<string>();
        public readonly List<bool> SensorIndicatorCalls = new List<bool>();

        public bool SensorButtonEnabledValue = true; // кнопка сенсора: значения операций вместо элемента (T112s-c6f)
        public string SensorButtonTextValue = "";
        public bool SensorSceneModeSelected { get; set; } // режим «Сцена сенсора»: записываемое значение вместо списка окна (T112s-c6g)
        public readonly List<bool> TrackerBoxEnabledCalls = new List<bool>(); // доступность списка трекера: значения операций вместо элемента (T112s-c6g)
        public SceneFeature SceneValue = null!;
        public CountingSceneActions SceneActionsValue = null!;
        public Options OptsValue = Options.Parse(Array.Empty<string>());

        public void SetupWpf()
        {
            var view = new StubSceneView();
            SceneValue = new SceneFeature(new StubSceneHost(), view);
            SceneActionsValue = new CountingSceneActions((ISceneActions)SceneValue);
        }

        public void SetTrackerBoxEnabled(bool enabled) => TrackerBoxEnabledCalls.Add(enabled);
        public void SetSensorButtonEnabled(bool enabled) => SensorButtonEnabledValue = enabled;
        public void SetSensorButtonText(string text) => SensorButtonTextValue = text;

        public bool SceneMode { get; set; }
        public PlayerSession? Session { get; set; }
        public string SelectedKey => "kinect-sdk";
        public Options Opts => OptsValue;
        public SessionJournal? Journal => null;
        public LiveRecorder? SessionRecorder { set { } }
        public DateTime LastSensorFrameUtc { set { } }

        public void SetStatus(string text) { Log.Add("SetStatus"); }
        public void ResetBodyCalibration() { Log.Add("ResetBodyCalibration"); }
        public void ResetReplayClock() { Log.Add("ResetReplayClock"); }
        public void TrackFloorY(SkeletonFrame frame) { } // кадры приходят с потока перекачки записи: в журнал не пишем (T112a2-a)
        public void TrackReplayFrame(SkeletonFrame frame) { } // тот же поток: в журнал не пишем (T112a2-a)
        public void StopSessionRecorder() { Log.Add("StopSessionRecorder"); }
        public int StopRecorder() { Log.Add("StopRecorder"); return 0; }
        public void SetSensorIndicator(bool running) { SensorIndicatorCalls.Add(running); }
        public ISceneActions SceneActions => SceneActionsValue;
        public void SetGhostUser(CanonicalFrame? frame, double[]? deviationRad)
        {
            Log.Add("SetGhostUser " + (frame == null ? "кадр пуст" : "кадр есть") + ", отклонения " + (deviationRad == null ? "пусты" : "есть"));
        }
    }

    public class SensorSessionControllerTests
    {
        /// <summary>Сущность с заглушками хоста и вида создаётся и вызывается в одном
        /// STA-потоке (владение WPF). Контекст синхронизации диспетчера, как у UI-потока окна:
        /// продолжения await возвращаются на STA-поток; очередь диспетчера качаем
        /// вручную с границей 10 секунд: дольше задача не завершится и тест отказывает,
        /// а не зависает (ревью T109ze-a4).</summary>
        private static void Run(Func<SensorSessionController, StubSensorSessionHost, Task> call, Action<SensorSessionController, StubSensorSessionHost, StubSensorSessionView> body)
        {
            StaRunner.Run(() =>
            {
                var host = new StubSensorSessionHost();
                host.SetupWpf();
                var view = new StubSensorSessionView();
                var controller = new SensorSessionController(view);
                SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext(Dispatcher.CurrentDispatcher));
                var task = call(controller, host);
                var stopwatch = Stopwatch.StartNew();
                while (!task.IsCompleted && stopwatch.Elapsed < TimeSpan.FromSeconds(10))
                {
                    Dispatcher.CurrentDispatcher.Invoke(DispatcherPriority.Background, new Action(() => { }));
                    Thread.Sleep(1);
                }

                Assert.True(task.IsCompleted,
                    "Операция не завершилась за 10 секунд: продолжение не вернулось на диспетчер STA-потока"); // граница ожидания: отказ с сообщением, а не зависание
                task.GetAwaiter().GetResult(); // исключение задачи пробрасывается в тест
                body(controller, host, view);
            });
        }

        /// <summary>Синтетическая запись из двух кадров во временном каталоге (T112a2-a):
        /// удачный StartAsync идёт по --replay без настоящего сенсора.</summary>
        private static string WriteRecord()
        {
            var path = Path.Combine(Path.GetTempPath(), "sensor-session-" + Guid.NewGuid().ToString("N") + ".jsonl");
            var header = new RunHeader(Topology.Kinect, "test", null, new SensorInfo("sensor-1", null, null, null), new DateTimeOffset(2026, 12, 24, 12, 0, 0, TimeSpan.Zero), "static-front", null);
            var user = new[] { new TrackedUser(7, new[] { new RawJoint("Head", 0.1, 1.7, 2.5, 0.9, "tracked") }) };
            using (var fs = File.Create(path))
            using (var w = new SkeletonRecordWriter(fs, header))
            {
                w.Write(new SkeletonFrame(0L, 637000000000000000L, user, null));
                w.Write(new SkeletonFrame(1_000_000L, 637000000000000001L, user, null));
                w.Complete();
            }

            return path;
        }

        /// <summary>У1 (T112a2-a): удачный StartAsync включает индикатор, когда сенсор работает.
        /// Явного «выключен» контроллер при старте не даёт: индикатор гасится только при неудачном
        /// старте и в StopAsync, поэтому последовательность — один вызов true (расхождение со
        /// сценарием У1 спеки записано в отчёте T112a2-a).</summary>
        [Fact]
        public void SensorIndicator_StartAsyncSuccess_EnablesIndicatorWhenRunning()
        {
            var path = WriteRecord();
            try
            {
                Run((c, h) =>
                {
                    h.OptsValue.Replay = path;
                    return c.StartAsync(h);
                }, (c, host, view) =>
                {
                    try
                    {
                        var call = Assert.Single(host.SensorIndicatorCalls);
                        Assert.True(call);
                        Assert.Equal("Стоп сенсора", host.SensorButtonTextValue); // текст кнопки после удачного старта (T112s-c6f)
                        Assert.True(host.SensorButtonEnabledValue); // кнопка снова доступна (T112s-c6f)
                        Assert.Equal(new[] { false, true }, host.TrackerBoxEnabledCalls); // список трекера: недоступен на время старта, доступен после (T112s-c6g)
                    }
                    finally
                    {
                        host.Session?.Dispose(); // источник записи останавливается: перекачка не переживёт тест
                    }
                });
            }
            finally
            {
                File.Delete(path);
            }
        }

        /// <summary>У2 (T112a2-a): StopAsync — индикатор выключается, сырой пол сбрасывается
        /// ровно один раз через ISceneActions; SceneFeature контроллеру не отдаётся.</summary>
        [Fact]
        public void SensorIndicator_StopAsync_TurnsOffAndClearsRawFloorOnce()
        {
            Run((c, h) => c.StopAsync(h), (c, host, view) =>
            {
                var call = Assert.Single(host.SensorIndicatorCalls);
                Assert.False(call);
                Assert.Equal(1, host.SceneActionsValue.ClearRawFloorCalls);
                Assert.Equal("Старт сенсора", host.SensorButtonTextValue); // текст кнопки после остановки (T112s-c6f)
                Assert.True(host.SensorButtonEnabledValue);
                Assert.Equal(new[] { false, true }, host.TrackerBoxEnabledCalls); // список трекера: недоступен на время остановки, доступен после (T112s-c6g)
            });
        }

        /// <summary>У3 (T112a2-a): запуск обрывается до того, как сенсор заработал (записи по
        /// пути нет: InvalidOperationException из ReplayPoseSource); контроллер гасит индикатор,
        /// и он остаётся выключенным.</summary>
        [Fact]
        public void SensorIndicator_StartAsyncFailure_LeavesIndicatorOff()
        {
            Run((c, h) =>
            {
                h.OptsValue.Replay = Path.Combine(Path.GetTempPath(), "sensor-session-missing-" + Guid.NewGuid().ToString("N") + ".jsonl");
                return c.StartAsync(h);
            }, (c, host, view) =>
            {
                var call = Assert.Single(host.SensorIndicatorCalls);
                Assert.False(call);
                Assert.Null(host.Session);
            });
        }

        /// <summary>Смена режима (S16, T112s-c7): OnModeChanged показывает и скрывает панели
        /// видов и сцены двумя операциями вида — записи в заглушке вида (T112s-c8a).</summary>
        [Fact]
        public void OnModeChanged_ShowsSceneView_AndHidesViews()
        {
            Run((c, h) =>
            {
                h.SensorSceneModeSelected = true; // окно выбрало «Сцену сенсора» в своём списке (T112s-c6g)
                c.OnModeChanged(h);
                return Task.CompletedTask;
            }, (c, host, view) =>
            {
                Assert.Equal(new[] { false }, view.ViewsShownCalls);    // виды скрыты (S16)
                Assert.Equal(new[] { true }, view.SceneViewShownCalls); // сцена показана
                Assert.Contains("SetStatus", host.Log);
            });
        }

        /// <summary>Безоконная проверка остановки сеанса сенсора (T109ze-a4, specs/player/reference-views.md,
        /// раздел «Игра: второй вид», S135): после StopAsync хост получает пустой кадр человека
        /// через тот же канал SetGhostUser, каким фича попытки кормит холсты.</summary>
        [Fact]
        public void StopAsync_SendsEmptyUserFrame_ToHost()
        {
            Run((c, h) => c.StopAsync(h), (controller, host, view) =>
            {
                Assert.Contains("SetGhostUser кадр пуст, отклонения пусты", host.Log); // человек уходит и из второй сцены (S135, T109ze-a4)
            });
        }
    }
}
