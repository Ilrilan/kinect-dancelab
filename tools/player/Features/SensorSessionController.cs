// Контроллер сеанса сенсора — вынесен из MainWindow.Capture.cs при дроблении по правилу
// размеров владельца (T111f8cv1, один тип в файле). Тела OnModeChanged, OnTrackerChanged,
// OnSensorButton, StartAsync, StopAsync и RestartAttemptSessionAsync перенесены слово в слово;
// личные данные сеанса (session, busy, wantRunning) живут здесь. Нужное от окна приходит
// через ISensorSessionHost, хост подаётся параметром метода (как solver.Solve(this)).
// Сторож Nuitrack-триала (T19) — отдельный тип AttemptSessionWatchdog, рестарт контроллер
// даёт ему делегатом.
using System;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Capture;

namespace DanceLab.Player
{
    /// <summary>Жизненный цикл сеанса сенсора и воспроизведения (B3): старт и остановка
    /// PlayerSession, кнопка сенсора, смена трекера, режим сцены (S16). Состояние сеанса
    /// (session, busy, wantRunning) здесь; окно отдаёт его своим частям через переходники
    /// с прежними именами (session, wantRunning).</summary>
    internal sealed class SensorSessionController
    {
        /// <summary>Цикл Start/Stop идёт.</summary>
        internal bool Busy { get; private set; }

        /// <summary>Сенсор должен идти; ручной Стоп/Старт и прямой старт игры пишут через окно.</summary>
        internal bool WantRunning { get; set; }

        private readonly AttemptSessionWatchdog watchdog;

        internal SensorSessionController()
        {
            watchdog = new AttemptSessionWatchdog(this, RestartAttemptSessionAsync);
        }

        /// <summary>Переключение режима мгновенное (S16): сессия сенсора не трогается, видео продолжает играть.</summary>
        internal void OnModeChanged(ISensorSessionHost host)
        {
            var scene = host.modeBox.SelectedIndex == 1;
            if (scene == host.sceneMode)
            {
                return;
            }

            host.sceneMode = scene;
            host.views.Visibility = scene ? Visibility.Collapsed : Visibility.Visible;
            host.sceneView.Visibility = scene ? Visibility.Visible : Visibility.Collapsed;
            host.SetStatus(scene
                ? "Режим сцены сенсора: скелеты всех людей, вид спереди и сверху."
                : "Режим игры: " + host.opts.Seq + ".");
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
                if (host.session != null)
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
            host.trackerBox.IsEnabled = false;
            host.sensorButton.IsEnabled = false;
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
                    created = host.opts.Replay != null
                        ? PlayerSession.CreateReplay(host.opts.Replay, host.opts.ReplaySpeed, host.opts.ReplayLoop)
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
                host.session = null;
                host.SetSensorIndicator(false); // «Перезаписать мерки» недоступна (S67, T71)
                host.SetStatus("Сенсор не запустился: " + (error ?? "неизвестная ошибка") + " (видео и эталон-призрак продолжают идти)");
                host.sensorButton.Content = "Старт сенсора";
            }
            else
            {
                host.session = created;
                created.Source.FrameReceived += host.TrackFloorY; // T17: FloorY с сырых кадров сенсора
                created.Source.FrameReceived += host.TrackReplayFrame; // строка отладки --replay (T111b)
                created.Source.FrameReceived += t => host.lastSensorFrameUtc = DateTime.UtcNow; // время кадра для строки gap (S5, T110ad2)
                if (host.journal != null && host.opts.Replay == null && !host.opts.NoSensor)
                {
                    // запись скелета сеанса (S2, T110ad2): тот же писатель, что кнопка «Запись»
                    // (ToggleRecord), каталог — папка сеанса, сценарий «session»; рестарт сенсора
                    // (T19) продолжает запись новой сессией в ту же папку
                    host.StopSessionRecorder();
                    host.sessionRecorder = LiveRecorder.Start(created.Source, host.journal.SessionDir, "session",
                        created.Version, created.Key == "nuitrack-ai" ? "CNN_HPE" : null);
                }
                host.ResetReplayClock(); // новый запуск записи — секунда с первого кадра
                host.SetSensorIndicator(true); // «Перезаписать мерки» доступна (S67, T71)
                host.sensorButton.Content = "Стоп сенсора";
                // S29: статус описывает текущий режим окна, а не всегда «игру»
                host.SetStatus(host.sceneMode
                    ? "Сцена сенсора: трекер " + key + ". Скелеты всех людей, виды спереди и сверху."
                    : "Идёт игра: " + host.opts.Seq + ", трекер " + key + ".");
            }

            Busy = false;
            host.trackerBox.IsEnabled = true;
            host.sensorButton.IsEnabled = true;
        }

        internal async Task StopAsync(ISensorSessionHost host)
        {
            Busy = true;
            host.trackerBox.IsEnabled = false;
            host.sensorButton.IsEnabled = false;
            host.SetStatus("Останавливаю сенсор...");
            host.StopRecorder();
            var old = host.session;
            host.session = null;
            host.SetSensorIndicator(false); // «Перезаписать мерки» недоступна (S67, T71)
            if (old != null)
            {
                old.Source.FrameReceived -= host.TrackFloorY;
            }

            host.sceneActions.ClearRawFloor(); // сенсор остановлен — пол снова от лодыжек или «оцениваю»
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
            host.sensorButton.Content = "Старт сенсора";
            if (!WantRunning)
            {
                host.SetStatus("Сенсор остановлен.");
            }

            Busy = false;
            host.trackerBox.IsEnabled = true;
            host.sensorButton.IsEnabled = true;
        }
    }
}
