// Контроллер сеанса сенсора — вынесен из MainWindow.Capture.cs при дроблении по правилу
// размеров владельца (T111f8cv1, один тип в файле). Тела OnModeChanged, OnTrackerChanged,
// OnSensorButton, StartAsync, StopAsync и RestartAttemptSessionAsync перенесены слово в слово;
// личные данные сеанса (Session, busy, wantRunning) живут здесь. Нужное от окна приходит
// через ISensorSessionHost, хост подаётся параметром метода (как solver.Solve(this)); показ
// панелей видов и сцены — через ISensorSessionView из конструктора (T112s-c8a).
// Сторож Nuitrack-триала (T19) — отдельный тип AttemptSessionWatchdog, рестарт контроллер
// даёт ему делегатом.
using System;
using System.Globalization;
using System.Threading.Tasks;
using DanceLab.Capture;

namespace DanceLab.Player
{
    /// <summary>Жизненный цикл сеанса сенсора и воспроизведения (B3): старт и остановка
    /// PlayerSession, кнопка сенсора, смена трекера, режим сцены (S16). Состояние сеанса
    /// (Session, busy, wantRunning) здесь; окно отдаёт его своим частям через переходники
    /// с прежними именами (session, wantRunning).</summary>
    internal sealed class SensorSessionController
    {
        /// <summary>Цикл Start/Stop идёт.</summary>
        internal bool Busy { get; private set; }

        /// <summary>Сенсор должен идти; ручной Стоп/Старт и прямой старт игры пишут через окно.</summary>
        internal bool WantRunning { get; set; }

        private readonly AttemptSessionWatchdog watchdog;
        private readonly ISensorSessionView views; // показ панелей видов и сцены: операция вида, элементы у окна (T112s-c8a)

        /// <summary>Часы контроллера сеанса (T112s-a6): единый источник времени; тесты подставляют свои.</summary>
        internal IClock Clock { get; set; } = SystemClock.Instance;

        internal SensorSessionController(ISensorSessionView views, IClock? clock = null)
        {
            this.views = views;
            Clock = clock ?? SystemClock.Instance; // часы окна (T112s-a9)
            watchdog = new AttemptSessionWatchdog(this, RestartAttemptSessionAsync) { Clock = Clock }; // сторож на тех же часах (T112s-a9)
        }

        /// <summary>Переключение режима мгновенное (S16): сессия сенсора не трогается, видео продолжает играть.</summary>
        internal void OnModeChanged(ISensorSessionHost host)
        {
            var scene = host.SensorSceneModeSelected; // условие «выбран индекс 1» отдаёт окно (T112s-c6g)
            if (scene == host.SceneMode)
            {
                return;
            }

            host.SceneMode = scene;
            views.ShowViews(!scene);
            views.ShowSceneView(scene);
            host.SetStatus(scene
                ? "Режим сцены сенсора: скелеты всех людей, вид спереди и сверху."
                : "Режим игры: " + host.Opts.Seq + ".");
        }

        internal async Task OnTrackerChanged(ISensorSessionHost host)
        {
            if (Busy || !WantRunning)
            {
                return;
            }

            watchdog.Reset(); // смена трекера — новый отсчёт сторожа триала (T19)
            await StopAsync(host);
            host.ResetBodyCalibration(); // калибровка ноги и пол сбрасываются только при смене трекера (T19)
            await StartAsync(host);
        }

        internal async Task OnSensorButton(ISensorSessionHost host)
        {
            if (Busy)
            {
                return;
            }

            // ручной Стоп/Старт сбрасывает сторож триала (T19): счётчик перезапусков, лимит, окно смерти
            watchdog.Reset();
            if (WantRunning)
            {
                WantRunning = false;
                await StopAsync(host);
            }
            else
            {
                WantRunning = true;
                await StartAsync(host);
            }
        }

        /// <summary>Сторож сессии Nuitrack-триала (T19): окно зовёт на каждом тике, тело в AttemptSessionWatchdog.</summary>
        internal void WatchAttemptSession(ISensorSessionHost host) => watchdog.Watch(host);

        /// <summary>Авто-рестарт умершей сессии триала (T19): пауза 1 с, Stop-&gt;Start. Счётчик за запуск
        /// окна; после лимита — сенсор остановлен и статус с приглашением включить вручную (ручной
        /// Стоп/Старт сбрасывает счётчик и лимит). Калибровку ноги и пол цикл не трогает.</summary>
        private async Task RestartAttemptSessionAsync(ISensorSessionHost host, int attempt)
        {
            try
            {
                if (Busy || !WantRunning)
                {
                    return;
                }

                if (attempt > AttemptSessionWatchdog.AttemptRestartLimit)
                {
                    watchdog.LimitHit = true;
                    WantRunning = false;
                    await StopAsync(host);
                    host.SetStatus("Nuitrack-триал: лимит перезапусков, включите сенсор вручную.");
                    return;
                }

                host.SetStatus("Nuitrack-триал: перезапуск сессии (" + attempt.ToString(CultureInfo.InvariantCulture) + ")");
                await Task.Delay(TimeSpan.FromSeconds(1));
                if (Busy || !WantRunning)
                {
                    return; // за паузу вмешался ручной Стоп/Старт или смена трекера — не мешаем
                }
                await StopAsync(host);
                await StartAsync(host);
                if (host.Session != null)
                {
                    host.SetStatus("Nuitrack-триал: перезапуск сессии (" + attempt.ToString(CultureInfo.InvariantCulture) + ") выполнен.");
                }
            }
            catch (Exception ex)
            {
                host.SetStatus("Nuitrack-триал: ошибка перезапуска: " + ex.Message);
            }
            finally
            {
                watchdog.Restarting = false;
            }
        }

        internal async Task StartAsync(ISensorSessionHost host)
        {
            Busy = true;
            host.SetTrackerBoxEnabled(false);
            host.SetSensorButtonEnabled(false);
            var key = host.SelectedKey;
            host.SetStatus(key == "nuitrack-ai" ? "Запускаю Nuitrack AI (загрузка нейросети, несколько секунд)..." : key == "nuitrack-native" ? "Запускаю Nuitrack нативный..." : "Запускаю Kinect SDK...");
            PlayerSession? created = null;
            string? error = null;
            await Task.Run(() =>
            {
                try
                {
                    // --replay (specs/player/replay.md, раздел «Игра», T111b): источник кадров —
                    // запись, не сенсор; ошибка чтения записи показывается здесь же, как ошибка сенсора
                    created = host.Opts.Replay != null
                        ? PlayerSession.CreateReplay(host.Opts.Replay, host.Opts.ReplaySpeed, host.Opts.ReplayLoop)
                        : PlayerSession.Create(key);
                    created.Start();
                }
                catch (Exception ex)
                {
                    error = ex.Message;
                    try
                    {
                        created?.Dispose();
                    }
                    catch (Exception)
                    {
                        // освобождение после неудачного старта, ошибка уже сохранена
                    }

                    created = null;
                }
            });
            if (error != null || created == null)
            {
                WantRunning = false;
                host.Session = null;
                host.SetSensorIndicator(false); // «Перезаписать мерки» недоступна (S67, T71)
                host.SetStatus("Сенсор не запустился: " + (error ?? "неизвестная ошибка") + " (видео и эталон-призрак продолжают идти)");
                host.SetSensorButtonText("Старт сенсора");
            }
            else
            {
                host.Session = created;
                created.Source.FrameReceived += host.TrackFloorY; // T17: FloorY с сырых кадров сенсора
                created.Source.FrameReceived += host.TrackReplayFrame; // строка отладки --replay (T111b)
                created.Source.FrameReceived += t => host.LastSensorFrameUtc = Clock.UtcNow; // время кадра для строки gap (S5, T110ad2)
                if (host.Journal != null && host.Opts.Replay == null && !host.Opts.NoSensor)
                {
                    // запись скелета сеанса (S2, T110ad2): тот же писатель, что кнопка «Запись»
                    // (ToggleRecord), каталог — папка сеанса, сценарий «session»; рестарт сенсора
                    // (T19) продолжает запись новой сессией в ту же папку
                    host.StopSessionRecorder();
                    host.SessionRecorder = LiveRecorder.Start(created.Source, host.Journal.SessionDir, "session",
                        created.Version, created.Key == "nuitrack-ai" ? "CNN_HPE" : null);
                }
                host.ResetReplayClock(); // новый запуск записи — секунда с первого кадра
                host.SetSensorIndicator(true); // «Перезаписать мерки» доступна (S67, T71)
                host.SetSensorButtonText("Стоп сенсора");
                // S29: статус описывает текущий режим окна, а не всегда «игру»
                host.SetStatus(host.SceneMode
                    ? "Сцена сенсора: трекер " + key + ". Скелеты всех людей, виды спереди и сверху."
                    : "Идёт игра: " + host.Opts.Seq + ", трекер " + key + ".");
            }

            Busy = false;
            host.SetTrackerBoxEnabled(true);
            host.SetSensorButtonEnabled(true);
        }

        internal async Task StopAsync(ISensorSessionHost host)
        {
            Busy = true;
            host.SetTrackerBoxEnabled(false);
            host.SetSensorButtonEnabled(false);
            host.SetStatus("Останавливаю сенсор...");
            host.StopRecorder();
            var old = host.Session;
            host.Session = null;
            host.SetSensorIndicator(false); // «Перезаписать мерки» недоступна (S67, T71)
            if (old != null)
            {
                old.Source.FrameReceived -= host.TrackFloorY;
            }

            host.SceneActions.ClearRawFloor(); // сенсор остановлен — пол снова от лодыжек или «оцениваю»
            await Task.Run(() =>
            {
                try
                {
                    old?.Dispose();
                }
                catch (Exception)
                {
                    // сенсор уже освобождён или недоступен
                }
            });
            host.SetGhostUser(null, null); // канал фичи попытки: человек уходит и из второй сцены (S135, T109ze-a2)
            host.SetSensorButtonText("Старт сенсора");
            if (!WantRunning)
            {
                host.SetStatus("Сенсор остановлен.");
            }

            Busy = false;
            host.SetTrackerBoxEnabled(true);
            host.SetSensorButtonEnabled(true);
        }
    }
}
