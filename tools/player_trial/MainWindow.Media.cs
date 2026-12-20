// MainWindow.Media.cs — носители и музыка: поиск, открытие, показ, звук скорости.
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

        /// <summary>
        /// Раскладка игровой сцены по наличию видео (T96, specs/player/trial-catalog.md, раздел 8):
        /// есть видео — видео в колонке 0, призрак в колонке 1, обе панели видимы; нет видео — призрак
        /// занимает обе колонки views (колонка 0, протяжение 2), панель видео скрыта. Кнопка ракурса
        /// и подпись «Ракурс» видны у любой записи (T108b, раздел 13).
        /// </summary>
        private void ApplyVideoLayout()
        {
            if (videoOk)
            {
                Grid.SetColumn(videoPanel, 0);
                Grid.SetColumnSpan(videoPanel, 1);
                Grid.SetColumn(ghostPanel, 1);
                Grid.SetColumnSpan(ghostPanel, 1);
                videoPanel.Visibility = Visibility.Visible;
                ghostPanel.Visibility = Visibility.Visible;
            }
            else
            {
                Grid.SetColumn(videoPanel, 0);
                Grid.SetColumnSpan(videoPanel, 1);
                Grid.SetColumn(ghostPanel, 0);
                Grid.SetColumnSpan(ghostPanel, 2);
                videoPanel.Visibility = Visibility.Collapsed;
                ghostPanel.Visibility = Visibility.Visible;
            }

            // панель второго вида (S136): видна только при двух ракурсах, у любой записи —
            // с видео (окно носителя) и без (второй призрак); в парной игре лежит в средней
            // колонке вместе с перенесённым ghostPanel (UpdateDuoLayout)
            secondViewPanel.Visibility = viewCount == 2 ? Visibility.Visible : Visibility.Collapsed;
        }


        /// <summary>
        /// Сторож открытия музыки (specs/player/trial-sound.md, T91): MediaElement на файлах без видео
        /// изредка зависает на открытии — метаданные читаются (HasAudio, NaturalDuration), события
        /// MediaOpened и MediaFailed не приходят, позиция не идёт (замер минимальным пробником
        /// 2026-12-16: около половины запусков); повторное открытие надёжно исправляет. До 5 попыток
        /// с шагом 3 с; сдаётся, если запись сменилась или носитель открылся. Видео не касается.
        /// </summary>
        private async Task EnsureMusicOpenedAsync(int generation, string musicPath)
        {
            for (var attempt = 2; attempt <= 5 && generation == mediaGeneration; attempt++)
            {
                await Task.Delay(TimeSpan.FromSeconds(3));
                if (mediaOk || generation != mediaGeneration)
                {
                    return;
                }

                media.Close();
                media.Source = new Uri(musicPath);
                media.Play();
                SetStatus(uiMode == UiMode.Game
                    ? "Музыка не открылась, открываю заново."
                    : "Музыка не открылась за 3 с (была попытка " + (attempt - 1) + "), открываю заново: " + musicPath);
            }

            // после пятого повторного открытия даём ещё 3 с; носитель не открылся и запись не сменилась —
            // сообщаем, попытка пойдёт без музыки
            await Task.Delay(TimeSpan.FromSeconds(3));
            if (mediaOk || generation != mediaGeneration)
            {
                return;
            }

            SetStatus(uiMode == UiMode.Game
                ? "Музыка не открылась. Попытка пойдёт без звука."
                : "Музыка не открылась за 15 с, пять попыток: " + musicPath);
        }


        /// <summary>
        /// Режим показа (S106): «Посмотреть» открывает ступень Play без отсчёта и без ожидания
        /// начальной позы — носитель идёт с нуля (RestartFromZero), оценка, подсчёт и призрак
        /// игрока отключены (UpdateLive/UpdateLiveDuo с score: false), курсор жеста не
        /// показывается (трек идёт, целей нет), на игровом экране надпись «Показ» и кнопка
        /// «Остановить показ». Распознаётся только поза остановки. Конец показа — поза, кнопка
        /// или конец носителя: EndPreview с экраном «Показ закончен» и строкой истории preview.
        /// </summary>
        private void StartPreview()
        {
            HideFinalOverlay();
            SetPauseMenu(false);
            stopPoseRollback = false;
            resumeCountdown = false; // показ перебивает отсчёт «Приготовиться», если шёл
            countdownTimer.Stop();
            countdownRemaining = 0;
            countdownText.Visibility = Visibility.Collapsed;
            game.ShowCountdown(null);
            game.ShowPrepare(null);
            ResetStopPoseTrackers();
            RestartFromZero(); // носитель с нуля и играет; счётчик и оценка сброшены, «Сначала» в показе не работает
            previewMode = true;
            game.SetPreview(true);
            ShowPreGame(false);
        }


        /// <summary>Кнопка «Остановить показ» (S106): тот же конец показа, что поза остановки.</summary>
        private void StopPreviewByButton()
        {
            if (previewMode)
            {
                EndPreview(done: false, sec: ClockSeconds());
            }
        }


        /// <summary>
        /// Конец показа (S106): носитель ставится на паузу, пишется строка истории с Preview true
        /// и итогом 0 (просмотренный и прерванный показ попыткой не считаются), открывается экран
        /// «Показ закончен» — «Танцевать» начинает попытку через ожидание начальной позы,
        /// «К трекам» ведёт в главное меню.
        /// </summary>
        private void EndPreview(bool done, double sec)
        {
            previewMode = false;
            game.SetPreview(false);
            WritePreviewRows(sec, done);
            if (mediaOk && !paused)
            {
                media.Pause();
                paused = true;
            }

            if (viewCount == 2 && media2Ok)
            {
                media2.Pause(); // конец показа: носитель стоит — второй вид на паузе (S131)
            }

            if (speedSoundFile != null)
            {
                speedMedia.Pause(); // конец показа: и второй стоит (T106b)
            }

            if (musicEnded)
            {
                musicTailClock.SetRate(0); // часы после конца файла музыки останавливаются (S4, T98c)
            }

            UpdatePlayButton();
            game.HideAllOverlays();
            ShowPreGame(true);
            preGame.Show(PreGameScreen.PreviewDone);
        }


        /// <summary>Запись показа в историю (S106, T109o2): строка попытки с Preview true и
        /// итогом 0; в показатели танца и сводки она не входит (ядро T109o1), но отмечает запись
        /// показанной — предложение показа для этой записи больше не открывается. Вдвоём — по
        /// строке каждому игроку, как попытки (trial-duel, T107d). Состояния снимков с
        /// демо-историей файл не пишут.</summary>
        private void WritePreviewRows(double sec, bool done)
        {
            if (demoHistory)
            {
                return; // состояния снимков: демо-история в памяти, файл не читается и не меняется (S12)
            }

            if (DuoAttemptOn())
            {
                foreach (var run in duoPlayers)
                {
                    WritePreviewRow(run.ProfileId, sec, done);
                }

                return;
            }

            WritePreviewRow(profiles.CurrentId, sec, done);
        }


        /// <summary>Строка показа одного профиля (S106, T109o2): тот же разбор полей, что у
        /// попытки (CatalogHistoryFields), итог 0, попытка в ходу не поднимается. Ошибка записи
        /// (диск, права) игру не прерывает — отладочная печать, как у попытки.</summary>
        private void WritePreviewRow(string? profileId, double sec, bool done)
        {
            if (demoHistory || string.IsNullOrEmpty(profileId))
            {
                return;
            }

            var owner = profileId!; // не пусто: проверено выше, как в AppendAttemptCore
            try
            {
                CatalogHistoryFields(out var style, out var level, out var typeNo, out var title);
                var attempt = new TrialAttempt(
                    DateTime.UtcNow, opts.Seq, style, level, typeNo, title,
                    0.0, 0, 0.0, sec, speedFactor, done, preview: true);
                TrialHistory.Append(HistoryPath(owner), attempt);
                // строка дописывается и в список в памяти окна (trial-history, раздел 6):
                // карточка записи и предложение показа видят её без перечитывания файла
                if (historyOwner == owner)
                {
                    var updated = new List<TrialAttempt>(history) { attempt };
                    history = updated;
                    preGame.SetHistory(history);
                }
            }
            catch (Exception ex)
            {
                SayDebug(uiMode == UiMode.Game
                    ? "История показа не сохранилась."
                    : "История показа не сохранилась. " + ex.Message);
            }
        }


        /// <summary>Применить или снять подготовленный звук — один метод на признак и все переходы,
        /// чтобы состояния не разошлись (T106b). Подготовленный звук активен, когда скорость равна
        /// игровой ступени не 1 (в пределах 0,001 против GameChrome.SpeedSteps) и файл вариантов
        /// существует: носитель беззвучен (IsMuted), speedMedia открывает файл вариантов со
        /// скоростью 1. Ступень 1 или скорость вне ступеней, файла нет, запись сменилась, второй
        /// элемент не открылся (MediaFailed или таймаут) — второй останавливается и закрывается,
        /// носитель снова звучит (S10, S12). Повторный вызов с той же целью (та же запись и та же
        /// ступень) ничего не переоткрывает, поэтому безопасен на каждом тике.</summary>
        private void ApplySpeedSound()
        {
            var step = SpeedSoundStep();
            string? file = null;
            if (step.HasValue)
            {
                var name = SpeedSoundName();
                if (name != null)
                {
                    var candidate = Path.Combine(RepoRoot(), "data", "derived", "music-speed",
                        SpeedStepDir(step.Value), name + ".wav");
                    if (File.Exists(candidate))
                    {
                        file = candidate;
                    }
                }
            }

            var applied = speedSoundFile != null && file != null
                && speedSoundFile == file
                && Math.Abs(speedSoundStep - step!.Value) <= 0.001;
            var failedTarget = file != null && speedSoundFailedFile == file
                && Math.Abs(speedSoundFailedStep - step!.Value) <= 0.001;
            if (file == null || failedTarget)
            {
                RemoveSpeedSound(); // не ступень, нет файла, запись сменилась, не открылся (S10, S12)
                return;
            }

            if (!applied)
            {
                // новая цель (запись, ступень или файл вариантов): открыть заново со скоростью 1
                // (скорость не трогаем: у нового элемента она и так 1, а установка до открытия
                // уводит загрузку в MediaFailed — найдено прогоном T106b 18.12.2026)
                speedSoundRetries = 0;
                speedSoundOpened = false;
                speedSoundAppliedUtc = DateTime.UtcNow;
                speedSoundFailMessage = null;
                speedSoundFile = file;
                speedSoundStep = step!.Value;
                // Close сейчас, Source — на следующем тике: смена носителя без паузы не открывает
                // файл (квирк MediaElement, находка T106b 18.12.2026); тик доведёт открытие
                speedMedia.Close();
                speedSoundPendingSource = file;
            }
            else if (!speedSoundOpened
                && (DateTime.UtcNow - speedSoundAppliedUtc).TotalSeconds > SpeedSoundOpenTimeoutSec)
            {
                if (speedSoundRetries < SpeedSoundOpenRetries)
                {
                    // события открытия нет — переоткрываем, как сторож музыки (T91): Close,
                    // Source следующим тиком; после лимита цель помечается неудачей
                    speedSoundRetries++;
                    speedSoundAppliedUtc = DateTime.UtcNow;
                    speedSoundFailMessage = "нет события открытия за 3 с, переоткрываю " + speedSoundRetries.ToString(CultureInfo.InvariantCulture);
                    speedMedia.Close();
                    speedSoundPendingSource = file;
                }
                else
                {
                    // открытие не случилось за таймаут и лимит: носитель звучит (S10),
                    // та же цель больше не переоткрывается, чтобы не зациклить тик
                    speedSoundFailedFile = file;
                    speedSoundFailedStep = step!.Value;
                    speedSoundFailMessage = "нет события открытия за 3 с ×" + SpeedSoundOpenRetries.ToString(CultureInfo.InvariantCulture);
                    RemoveSpeedSound();
                    return;
                }
            }

            media.IsMuted = true; // носитель беззвучен, звучит подготовленный файл (S9)
            UpdateSoundStatusLine();
        }


        /// <summary>Снять подготовленный звук (T106b, S10, S12): второй элемент останавливается
        /// и закрывается, носитель снова звучит. Идемпотентен: без активного подготовленного
        /// звука ничего не трогает.</summary>
        private void RemoveSpeedSound()
        {
            if (speedSoundFile == null && speedMedia.Source == null && !media.IsMuted)
            {
                UpdateSoundStatusLine();
                return;
            }

            speedSoundFile = null;
            speedSoundStep = 1.0;
            speedSoundOpened = false;
            speedSoundRetries = 0;
            speedSoundPendingSource = null;
            speedMedia.Stop();
            speedMedia.Close();
            speedMedia.Source = null;
            media.IsMuted = false; // носитель снова звучит
            UpdateSoundStatusLine();
        }


        /// <summary>Тик ведения подготовленного звука (T106b, S9): сначала ApplySpeedSound —
        /// признак и переходы одним методом (запись сменилась, ступень сменилась, файл исчез);
        /// дальше второй элемент следует за временем трека. Его позиция равна времени трека,
        /// делённому на ступень: файл вариантов ступени s растянут 1/s (длится srcDur/s), его
        /// позиция v содержит исходник в точке v·s, поэтому слышимый момент совпадает с треком
        /// при v = t/s; расхождение больше 0,1 секунды — позиция устанавливается. Носитель
        /// играет, а второй стоит — второй запускается; носитель стоит (пауза, конец, ветка
        /// хвоста часов после MediaEnded музыки, носитель не открылся) — второй на паузе.
        /// Программные установки позиции носителя (тур, состояния снимков) подхватываются тем
        /// же исправлением на тике.</summary>
        private void TrackSpeedSound()
        {
            // отложенное открытие (квирк смены носителя) — до ApplySpeedSound: Source ставится
            // тиком, следующим за закрытием, чтобы конвейер успел освободиться
            if (speedSoundPendingSource != null)
            {
                var pending = speedSoundPendingSource;
                speedSoundPendingSource = null;
                speedMedia.Source = new Uri(pending);
                speedMedia.Play();
                RestartDiag("тик-пуск-второго", "файл=" + Path.GetFileName(pending));
            }

            ApplySpeedSound();
            if (speedSoundFile == null || !speedSoundOpened)
            {
                return; // не активен или ещё открывается
            }

            if (!mediaOk || paused || musicEnded)
            {
                RestartDiag("тик-пауза-второго", string.Empty);
                speedMedia.Pause(); // носитель стоит — второй стоит (у хвоста часов файл уже закончился)
                return;
            }

            var expected = ClockSeconds() / speedSoundStep;
            if (Math.Abs(speedMedia.Position.TotalSeconds - expected) > 0.1)
            {
                var wasPos = speedMedia.Position.TotalSeconds;
                RestartDiag("тик-поправка", "clock=" + ClockSeconds().ToString("0.000", CultureInfo.InvariantCulture)
                    + " ожидаемая=" + expected.ToString("0.000", CultureInfo.InvariantCulture)
                    + " была=" + wasPos.ToString("0.000", CultureInfo.InvariantCulture)
                    + " станет=" + Math.Max(0.0, expected).ToString("0.000", CultureInfo.InvariantCulture));
                speedMedia.Position = TimeSpan.FromSeconds(Math.Max(0.0, expected));
            }

            // носитель играет: второй играет тоже; у конца своего файла стоит (дальше тишина, S4)
            if (!MediaQuirks.IsAtEnd(speedMedia.Position, speedMedia.NaturalDuration))
            {
                speedMedia.Play();
            }
        }


        /// <summary>Игровая ступень текущей скорости (T106b): совпадение с GameChrome.SpeedSteps
        /// в пределах 0,001; ступень 1 и скорости отладочного ползунка вне ступеней — null
        /// (подготовленный звук не активен, звук носителя с изменением тона, S10).</summary>
        private double? SpeedSoundStep()
        {
            foreach (var (_, step) in GameChrome.SpeedSteps)
            {
                if (Math.Abs(speedFactor - step) <= 0.001)
                {
                    return Math.Abs(step - 1.0) <= 0.001 ? null : step;
                }
            }

            return null;
        }


        /// <summary>Каталог ступени (T106b): имена каталогов с точкой (0.5), инвариантно к
        /// культуре и без хвостового нуля: 0.5 -> «0.5», 1.5 -> «1.5», 2 -> «2».</summary>
        private static string SpeedStepDir(double step) => step.ToString("0.##", CultureInfo.InvariantCulture);


        /// <summary>Имя файла вариантов записи (T106b, контракт 1): запись с музыкой файлом —
        /// имя файла музыки без каталога и расширения; запись с видео — имя пьесы mXXN из имени
        /// записи тем же регулярным выражением, что в FindMusic. Имени нет — null.</summary>
        private string? SpeedSoundName()
        {
            if (currentMusicFile != null)
            {
                return Path.GetFileNameWithoutExtension(currentMusicFile);
            }

            var m = Regex.Match(opts.Seq, "(?:^|_)(m[A-Z]{2}\\d)(?:_|$)");
            return m.Success ? m.Groups[1].Value : null;
        }


        /// <summary>Подпись звука в отладочной полосе (T106b, S10): «Звук: подготовленный файл,
        /// 0,5×» при активном подготовленном звуке, «Звук носителя, тон изменён» на скорости
        /// не 1 без файла, на ступени 1 подписи нет.</summary>
        private void UpdateSoundStatusLine()
        {
            string text;
            if (speedSoundFile != null)
            {
                text = "Звук: подготовленный файл, " + SpeedStepDir(speedSoundStep).Replace('.', ',') + "×";
            }
            else if (Math.Abs(speedFactor - 1.0) > 0.001)
            {
                text = "Звук носителя, тон изменён";
            }
            else
            {
                text = string.Empty; // ступень 1: подписи нет
            }

            if (soundValue.Text != text)
            {
                soundValue.Text = text;
            }
        }


        private string? FindVideo(string? fileName)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                return null;
            }

            var root = RepoRoot();
            var direct = Path.Combine(root, "data", "aist", "video", "10M", fileName);
            if (File.Exists(direct))
            {
                return direct;
            }

            var dir = Path.Combine(root, "data", "aist", "video");
            if (Directory.Exists(dir))
            {
                foreach (var f in Directory.EnumerateFiles(dir, fileName, SearchOption.AllDirectories))
                {
                    return f;
                }
            }

            return null;
        }


        /// <summary>Музыка записи (specs/player/trial-sound.md, раздел 1, T91): часть имени записи
        /// вида mXXN (например, mLO1) даёт файл data/aist/audio/wav/mXXN.wav от корня репозитория;
        /// токена в имени или файла нет — null.</summary>
        private static string? FindMusic(string seq)
        {
            var m = Regex.Match(seq, "(?:^|_)(m[A-Z]{2}\\d)(?:_|$)");
            if (!m.Success)
            {
                return null;
            }

            var path = Path.Combine(RepoRoot(), "data", "aist", "audio", "wav", m.Groups[1].Value + ".wav");
            return File.Exists(path) ? path : null;
        }


        /// <summary>Музыка записи из строки каталога игры (specs/player/trial-catalog.md, раздел 1,
        /// токен music=): путь от корня репозитория у записи с этим именем, когда файл существует;
        /// записи нет в каталоге, токена нет или файла нет — null.</summary>
        private string? MusicFromCatalog(string seq)
        {
            var entry = catalog.FirstOrDefault(e => e.Seq == seq);
            if (entry == null || string.IsNullOrEmpty(entry.Music))
            {
                return null;
            }

            var path = Path.Combine(RepoRoot(), entry.Music);
            return File.Exists(path) ? path : null;
        }


        /// <summary>Позиция видео в секундах для лога.</summary>
        private string Pos() => media.Position.TotalSeconds.ToString("0.000", CultureInfo.InvariantCulture);


        /// <summary>Длительность трека (NaturalDuration) для лога; без TimeSpan — «нет».</summary>
        private string Dur() => media.NaturalDuration.HasTimeSpan
            ? media.NaturalDuration.TimeSpan.TotalSeconds.ToString("0.00", CultureInfo.InvariantCulture)
            : "нет";
    }
}
