// MainWindow.Capture.cs — сенсор: трекер, запись, воспроизведение, сторож сессии.
// Механический перенос из MainWindow.cs (T111f5a1, specs/player/trial-architecture.md,
// принципы 6 и 11): класс стал partial, члены переехали слово в слово, порядок сохранён.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.View;
using DanceLab.Voice;
using DuoSlotButtons = PlayerTrial.PreGameChrome.DuoSlotButtons;

namespace PlayerTrial
{
    internal sealed partial class MainWindow : Window
    {

        /// <summary>Переключение режима мгновенное (S16): сессия сенсора не трогается, видео продолжает играть.</summary>
        private void OnModeChanged()
        {
            var scene = modeBox.SelectedIndex == 1;
            if (scene == (mode == AppMode.Scene))
            {
                return;
            }

            mode = scene ? AppMode.Scene : AppMode.Probe;
            views.Visibility = scene ? Visibility.Collapsed : Visibility.Visible;
            sceneView.Visibility = scene ? Visibility.Visible : Visibility.Collapsed;
            SetStatus(scene
                ? "Режим сцены сенсора: скелеты всех людей, вид спереди и сверху."
                : "Режим пробы: " + opts.Seq + ".");
        }


        private static int NearestUserId(SkeletonFrame frame, string trackerId)
        {
            var root = Topology.Root(trackerId);
            var best = -1;
            var bestZ = double.MaxValue;
            foreach (var u in frame.Users)
            {
                foreach (var j in u.Joints)
                {
                    if (j.Name == root && Math.Abs(j.Z) < bestZ)
                    {
                        bestZ = Math.Abs(j.Z);
                        best = u.Id;
                    }
                }
            }

            return best;
        }


        /// <summary>Значения параметра --tracker: kinect, nuitrack-native, nuitrack-ai (nuitrack то же, что nuitrack-ai).</summary>
        private static int IndexOfTracker(string name) => name == "nuitrack-native" ? 1 : name == "nuitrack" || name == "nuitrack-ai" ? 2 : 0;


        private async Task OnTrackerChanged()
        {
            if (busy || !wantRunning)
            {
                return;
            }

            trialRestarts = 0; // смена трекера — новый отсчёт сторожа триала (T19)
            trialRestartLimitHit = false;
            trialDeadSince = null;
            await StopAsync();
            ResetBodyCalibration(); // калибровка ноги и пол сбрасываются только при смене трекера (T19)
            await StartAsync();
        }


        private async Task OnSensorButton()
        {
            if (busy)
            {
                return;
            }

            // ручной Стоп/Старт сбрасывает сторож триала (T19): счётчик перезапусков, лимит, окно смерти
            trialRestarts = 0;
            trialRestartLimitHit = false;
            trialDeadSince = null;
            if (wantRunning)
            {
                wantRunning = false;
                await StopAsync();
            }
            else
            {
                wantRunning = true;
                await StartAsync();
            }
        }


        /// <summary>Запись сессии по кнопке (контракт trial, Integration): data/captures/&lt;время&gt;_&lt;трекер&gt;_trial_&lt;секвенция&gt;.</summary>
        private void ToggleRecord()
        {
            if (recorder == null)
            {
                var s = session;
                if (s == null)
                {
                    SetStatus("Запись невозможна: сенсор не запущен.");
                    return;
                }

                var dir = Path.Combine(RepoRoot(), "data", "captures", DateTime.Now.ToString("yyyyMMdd-HHmmss") + "_" + s.Key + "_trial_" + opts.Seq);
                recorder = LiveRecorder.Start(s.Source, dir, "trial_" + opts.Seq, s.Version, s.Key == "nuitrack-ai" ? "CNN_HPE" : null);
                recordButton.Content = "Стоп записи";
                SetStatus("Запись: " + recorder.Path);
                return;
            }

            var frames = StopRecorder();
            SetStatus("Запись остановлена: " + frames + " кадров.");
        }


        private int StopRecorder()
        {
            var r = recorder;
            recorder = null;
            recordButton.Content = "Запись";
            try
            {
                return r?.Stop() ?? 0;
            }
            catch (Exception)
            {
                return 0;
            }
        }


        /// <summary>
        /// Сторож сессии Nuitrack-триала (T19): триальная лицензия убивает сессию каждые 3 минуты —
        /// скелетный поток замирает, призрак пользователя стоит. Только для nuitrack-трекеров
        /// (SelectedKey содержит «nuitrack»): сессия запущена (wantRunning && session != null) и
        /// SkeletonFps &lt; 0.5 дольше 5 с при Elapsed &gt; 20 с (грейс: нейросеть nuitrack-ai грузится
        /// несколько секунд без кадров — старт смертью не считать). Kinect не трогается. Рестарт —
        /// однократный цикл Stop-&gt;Start с паузой 1 с, не более 10 подряд (T19); калибровка ноги и пол
        /// не сбрасываются, видео/оценка/эталон-призрак продолжают жить.
        /// </summary>
        private void WatchTrialSession()
        {
            if (trialRestarting || trialRestartLimitHit || busy || !wantRunning || session == null ||
                    opts.Replay != null || // конец записи (--replay, T111b) — не смерть сенсора, без рестарта
                    SelectedKey.IndexOf("nuitrack", StringComparison.Ordinal) < 0)
            {
                trialDeadSince = null;
                return;
            }

            var s = session;
            if (s.SkeletonFps >= TrialDeadFps || s.Elapsed.TotalSeconds <= TrialStartupGraceSec)
            {
                trialDeadSince = null; // поток жив либо ещё идёт стартовый грейс
                return;
            }

            trialDeadSince ??= DateTime.UtcNow;
            if ((DateTime.UtcNow - trialDeadSince.Value).TotalSeconds < TrialDeadSeconds)
            {
                return;
            }

            trialDeadSince = null;
            trialRestarting = true;
            trialRestarts++;
            _ = RestartTrialSessionAsync(trialRestarts);
        }


        /// <summary>Авто-рестарт умершей сессии триала (T19): пауза 1 с, Stop-&gt;Start. Счётчик за запуск
        /// окна; после лимита — сенсор остановлен и статус с приглашением включить вручную (ручной
        /// Стоп/Старт сбрасывает счётчик и лимит). Калибровку ноги и пол цикл не трогает.</summary>
        private async Task RestartTrialSessionAsync(int attempt)
        {
            try
            {
                if (busy || !wantRunning)
                {
                    return;
                }

                if (attempt > TrialRestartLimit)
                {
                    trialRestartLimitHit = true;
                    wantRunning = false;
                    await StopAsync();
                    SetStatus("Nuitrack-триал: лимит перезапусков, включите сенсор вручную.");
                    return;
                }

                SetStatus("Nuitrack-триал: перезапуск сессии (" + attempt.ToString(CultureInfo.InvariantCulture) + ")");
                await Task.Delay(TimeSpan.FromSeconds(1));
                if (busy || !wantRunning)
                {
                    return; // за паузу вмешался ручной Стоп/Старт или смена трекера — не мешаем
                }
                await StopAsync();
                await StartAsync();
                if (session != null)
                {
                    SetStatus("Nuitrack-триал: перезапуск сессии (" + attempt.ToString(CultureInfo.InvariantCulture) + ") выполнен.");
                }
            }
            catch (Exception ex)
            {
                SetStatus("Nuitrack-триал: ошибка перезапуска: " + ex.Message);
            }
            finally
            {
                trialRestarting = false;
            }
        }


        private void TrackReplayFrame(SkeletonFrame frame)
        {
            lock (replayClockSync)
            {
                if (double.IsNaN(replayFirstUs) || frame.DeviceTimeUs < replayFirstUs)
                {
                    replayFirstUs = frame.DeviceTimeUs;
                }

                replayLastUs = frame.DeviceTimeUs;
            }

            if (opts.Regress == "capture")
            {
                TrackCaptureGestures(); // протокол --regress capture (T111c): кадр записи в отдельный трекер жестов
            }
        }


        /// <summary>Секунда записи по последнему пришедшему кадру (T111b, T111c):
        /// (replayLastUs − replayFirstUs) / 1e6; кадра ещё не было — 0.</summary>
        private double ReplaySec()
        {
            lock (replayClockSync)
            {
                return double.IsNaN(replayFirstUs) || double.IsNaN(replayLastUs)
                    ? 0.0
                    : (replayLastUs - replayFirstUs) / 1e6;
            }
        }


        /// <summary>Строка отладки игры по записи (T111b): «запись: &lt;имя файла&gt; · &lt;секунда&gt; с
        /// из &lt;длительность&gt; · людей в кадре: N» в статусной строке — там же, где окно показывает
        /// прочие отладочные сведения (SayDebug/SetStatus), не чаще 4 раз в секунду. Без --replay
        /// и без запущенной сессии статусную строку не трогает.</summary>
        private void UpdateReplayDebug()
        {
            var s = session;
            var nowTicks = DateTime.UtcNow.Ticks;
            if (s == null || opts.Replay == null || lastReplayDebugTicks + 2_500_000 > nowTicks)
            {
                return;
            }

            double sec = ReplaySec(); // секунда записи по последнему кадру (T111b, T111c)

            var duration = s.Source is ReplayPoseSource replay ? replay.DurationSec : 0;
            var people = s.Latest?.Users.Count ?? 0;
            var inv = CultureInfo.InvariantCulture;
            SetStatus("запись: " + Path.GetFileName(opts.Replay)
                + " · " + sec.ToString("0.0", inv) + " с из " + duration.ToString("0.0", inv)
                + " · людей в кадре: " + people.ToString(inv));
            lastReplayDebugTicks = nowTicks;
        }


        private async Task StartAsync()
        {
            busy = true;
            trackerBox.IsEnabled = false;
            sensorButton.IsEnabled = false;
            var key = SelectedKey;
            SetStatus(key == "nuitrack-ai" ? "Запускаю Nuitrack AI (загрузка нейросети, несколько секунд)..." : key == "nuitrack-native" ? "Запускаю Nuitrack нативный..." : "Запускаю Kinect SDK...");
            PlayerSession? created = null;
            string? error = null;
            await Task.Run(() =>
            {
                try
                {
                    // --replay (specs/player/trial-replay.md, раздел «Игра», T111b): источник кадров —
                    // запись, не сенсор; ошибка чтения записи показывается здесь же, как ошибка сенсора
                    created = opts.Replay != null
                        ? PlayerSession.CreateReplay(opts.Replay, opts.ReplaySpeed, opts.ReplayLoop)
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
                wantRunning = false;
                session = null;
                preGame.SetSensor(false); // «Перезаписать мерки» недоступна (S67, T71)
                SetStatus("Сенсор не запустился: " + (error ?? "неизвестная ошибка") + " (видео и эталон-призрак продолжают идти)");
                sensorButton.Content = "Старт сенсора";
            }
            else
            {
                session = created;
                created.Source.FrameReceived += TrackFloorY; // T17: FloorY с сырых кадров сенсора
                created.Source.FrameReceived += TrackReplayFrame; // строка отладки --replay (T111b)
                created.Source.FrameReceived += t => lastSensorFrameUtc = DateTime.UtcNow; // время кадра для строки gap (S5, T110ad2)
                if (journal != null && opts.Replay == null && !opts.NoSensor)
                {
                    // запись скелета сеанса (S2, T110ad2): тот же писатель, что кнопка «Запись»
                    // (ToggleRecord), каталог — папка сеанса, сценарий «session»; рестарт сенсора
                    // (T19) продолжает запись новой сессией в ту же папку
                    StopSessionRecorder();
                    sessionRecorder = LiveRecorder.Start(created.Source, journal.SessionDir, "session",
                        created.Version, created.Key == "nuitrack-ai" ? "CNN_HPE" : null);
                }
                lock (replayClockSync)
                {
                    replayFirstUs = double.NaN; // новый запуск записи — секунда с первого кадра
                    replayLastUs = double.NaN;
                }
                preGame.SetSensor(true); // «Перезаписать мерки» доступна (S67, T71)
                sensorButton.Content = "Стоп сенсора";
                // S29: статус описывает текущий режим окна, а не всегда «пробу»
                SetStatus(mode == AppMode.Scene
                    ? "Сцена сенсора: трекер " + key + ". Скелеты всех людей, виды спереди и сверху."
                    : "Идёт проба: " + opts.Seq + ", трекер " + key + ".");
            }

            busy = false;
            trackerBox.IsEnabled = true;
            sensorButton.IsEnabled = true;
        }


        private async Task StopAsync()
        {
            busy = true;
            trackerBox.IsEnabled = false;
            sensorButton.IsEnabled = false;
            SetStatus("Останавливаю сенсор...");
            StopRecorder();
            var old = session;
            session = null;
            preGame.SetSensor(false); // «Перезаписать мерки» недоступна (S67, T71)
            if (old != null)
            {
                old.Source.FrameReceived -= TrackFloorY;
            }

            lock (floorYSync)
            {
                rawFloorY = null; // сенсор остановлен — пол снова от лодыжек или «оцениваю»
            }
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
            ghost.SetUser(null, null);
            sensorButton.Content = "Старт сенсора";
            if (!wantRunning)
            {
                SetStatus("Сенсор остановлен.");
            }

            busy = false;
            trackerBox.IsEnabled = true;
            sensorButton.IsEnabled = true;
        }


        private void StopNow()
        {
            AppendAttemptsForAll(done: false, sec: ClockSeconds()); // прерванная попытка до остановки сенсора (trial-history, раздел 2; вдвоём — по записи игроку каждому, T107d)
            timer.Stop();
            countdownTimer.Stop();
            RemoveSpeedSound(); // закрытие окна: второй элемент останавливается и закрывается (T106b)
            media2.Close(); // закрытие окна: носитель второго вида тоже закрывается (T109zb)
            StopRecorder();
            advisor?.StopNow(); // модель останавливается с окном (trial-history, раздел 5, T103d2b)
            advisor?.Dispose();
            var old = session;
            if (old != null)
            {
                old.Source.FrameReceived -= TrackFloorY;
            }

            try
            {
                old?.Dispose();
            }
            catch (Exception)
            {
                // закрытие окна
            }

            session = null;
            preGame.SetSensor(false); // окно закрыто, «Перезаписать мерки» недоступна (S67, T71)
            lock (floorYSync)
            {
                rawFloorY = null;
            }

            StopSessionRecorder(); // запись скелета останавливается раньше журнала (T110ad2, контракт «Закрытие»)
            journal?.Note("event", "запись скелета: " + sessionSkeletonFrames.ToString(CultureInfo.InvariantCulture)
                + " кадров"); // кадры скелета — в итог закрытия (S2; сигнатура Dispose из T110ad1 не меняется)
            journal?.Dispose(); // строка exit — в конце StopNow (T110ad2, контракт «Закрытие»)
        }
    }
}
