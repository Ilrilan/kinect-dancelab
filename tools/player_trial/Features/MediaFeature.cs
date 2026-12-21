// MediaFeature — фича «носители» (видео, музыка, скорость) и показ (specs/player/trial-architecture.md,
// раздел «Фичи», T111f5b): методы области переехали из MainWindow.Media.cs слово в слово
// (принципы 1, 2, 4, 5, 7, 11). Состояния у фичи нет: поля области остаются в окне (дополнение
// к задаче — у каждого поля есть потребители вне области), фича читает и пишет их через узкую
// поверхность IMediaHost; показ — через IMediaView (реализует GameChrome, GameChrome.Media.cs).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;

namespace PlayerTrial
{
    /// <summary>Поверхность показа фичи «носители»: ровно те члены вида, которые переносимый код
    /// зовёт сегодня (шаблон выноса, шаг 3; принцип 5). Реализует GameChrome.</summary>
    internal interface IMediaView
    {
        void ShowCountdown(int? seconds);
        void ShowPrepare(string? text);
        void SetPreview(bool on);
        void HideAllOverlays();
    }

    /// <summary>Поверхность окна на время переноса: члены окна вне области, которые переносимый
    /// код зовёт сегодня (шаблон выноса, шаг 3; дополнение к T111f5b — и поля области, оставшиеся
    /// в окне); сужается с каждым шагом, к T111f7 — пустая. Реализует MainWindow явными
    /// реализациями (одноимённые члены окна private в файлах других областей).</summary>
    internal interface IMediaHost
    {
        void SetStatus(string text);
        void HideFinalOverlay();
        void SetPauseMenu(bool open);
        void ResetStopPoseTrackers();
        void RestartFromZero();
        void ShowPreGame(bool on);
        double ClockSeconds();
        void UpdatePlayButton();
        bool DuoAttemptOn();
        void CatalogHistoryFields(out string style, out string level, out string typeNo, out string title);
        string HistoryPath(string profileId);
        void SayDebug(string line);
        string RepoRoot();
        void RestartDiag(string who, string extra);
        void ShowPreviewDoneScreen(); // preGame.Show(PreGameScreen.PreviewDone)
        void PreviewHistoryUpdated(IReadOnlyList<TrialAttempt> attempts); // preGame.SetHistory
        void SetTailClockRate(double rate); // musicTailClock.SetRate
        IEnumerable<string?> DuoProfileIds(); // ProfileId игроков вдвоём (duoPlayers)

        // --- Общее состояние приложения (живёт в окне) ---
        Options Opts { get; }
        UiMode UiMode { get; }
        ProfileStoreState Profiles { get; }
        IReadOnlyList<RecordEntry> Catalog { get; }
        IReadOnlyList<TrialAttempt> History { get; set; }
        string HistoryOwner { get; }
        bool DemoHistory { get; }

        // --- Флаги хода танца (живут в окне; их заберёт фича «ход танца») ---
        bool Paused { get; set; }
        bool PreviewMode { get; set; }
        bool ResumeCountdown { get; set; }
        bool StopPoseRollback { get; set; }
        int CountdownRemaining { get; set; }

        // --- Состояние носителей, скорости и раскладки (живёт в окне) ---
        bool MediaOk { get; }
        bool VideoOk { get; }
        bool MusicEnded { get; }
        bool Media2Ok { get; }
        int ViewCount { get; }
        string? CurrentMusicFile { get; }
        int MediaGeneration { get; }
        double SpeedFactor { get; }
        DispatcherTimer CountdownTimer { get; }
        MediaElement Media2 { get; }
        MediaElement SpeedMedia { get; }
        Grid VideoPanel { get; }
        Grid GhostPanel { get; }
        Grid SecondViewPanel { get; }
        string? SpeedSoundFile { get; set; }
        double SpeedSoundStep { get; set; }
        bool SpeedSoundOpened { get; set; }
        string? SpeedSoundFailedFile { get; set; }
        double SpeedSoundFailedStep { get; set; }
        string? SpeedSoundFailMessage { set; }
        DateTime SpeedSoundAppliedUtc { get; set; }
        string? SpeedSoundPendingSource { get; set; }
        int SpeedSoundRetries { get; set; }
    }

    /// <summary>Фича «носители»: поиск и открытие видео и музыки, сторож музыки, показ записи,
    /// подготовленный звук ступеней скорости, раскладка по наличию видео. Поведение не менялось:
    /// методы перенесены слово в слово, состояние — через IMediaHost.</summary>
    internal sealed class MediaFeature
    {
        private const double SpeedSoundOpenTimeoutSec = 3.0; // как шаг сторожа музыки
        private const int SpeedSoundOpenRetries = 5;         // как лимит сторожа музыки

        private readonly IMediaHost host;
        private readonly IMediaView game;
        private readonly MediaElement media;      // носитель: поле окна, передано в конструктор
        private readonly TextBlock soundValue;    // подпись звука: поле окна (инициализатор зовёт Text окна)
        private readonly TextBlock countdownText; // отсчёт: поле окна (инициализатор зовёт Text окна)

        internal MediaFeature(IMediaHost host, IMediaView game, MediaElement media, TextBlock soundValue, TextBlock countdownText)
        {
            this.host = host;
            this.game = game;
            this.media = media;
            this.soundValue = soundValue;
            this.countdownText = countdownText;
        }

        /// <summary>
        /// Раскладка игровой сцены по наличию видео (T96, specs/player/trial-catalog.md, раздел 8):
        /// есть видео — видео в колонке 0, призрак в колонке 1, обе панели видимы; нет видео — призрак
        /// занимает обе колонки views (колонка 0, протяжение 2), панель видео скрыта. Кнопка ракурса
        /// и подпись «Ракурс» видны у любой записи (T108b, раздел 13).
        /// </summary>
        internal void ApplyVideoLayout()
        {
            if (host.VideoOk)
            {
                Grid.SetColumn(host.VideoPanel, 0);
                Grid.SetColumnSpan(host.VideoPanel, 1);
                Grid.SetColumn(host.GhostPanel, 1);
                Grid.SetColumnSpan(host.GhostPanel, 1);
                host.VideoPanel.Visibility = Visibility.Visible;
                host.GhostPanel.Visibility = Visibility.Visible;
            }
            else
            {
                Grid.SetColumn(host.VideoPanel, 0);
                Grid.SetColumnSpan(host.VideoPanel, 1);
                Grid.SetColumn(host.GhostPanel, 0);
                Grid.SetColumnSpan(host.GhostPanel, 2);
                host.VideoPanel.Visibility = Visibility.Collapsed;
                host.GhostPanel.Visibility = Visibility.Visible;
            }

            // панель второго вида (S136): видна только при двух ракурсах, у любой записи —
            // с видео (окно носителя) и без (второй призрак); в парной игре лежит в средней
            // колонке вместе с перенесённым host.GhostPanel (UpdateDuoLayout)
            host.SecondViewPanel.Visibility = host.ViewCount == 2 ? Visibility.Visible : Visibility.Collapsed;
        }




        /// <summary>
        /// Сторож открытия музыки (specs/player/trial-sound.md, T91): MediaElement на файлах без видео
        /// изредка зависает на открытии — метаданные читаются (HasAudio, NaturalDuration), события
        /// MediaOpened и MediaFailed не приходят, позиция не идёт (замер минимальным пробником
        /// 2026-12-16: около половины запусков); повторное открытие надёжно исправляет. До 5 попыток
        /// с шагом 3 с; сдаётся, если запись сменилась или носитель открылся. Видео не касается.
        /// </summary>
        internal async Task EnsureMusicOpenedAsync(int generation, string musicPath)
        {
            for (var attempt = 2; attempt <= 5 && generation == host.MediaGeneration; attempt++)
            {
                await Task.Delay(TimeSpan.FromSeconds(3));
                if (host.MediaOk || generation != host.MediaGeneration)
                {
                    return;
                }

                media.Close();
                media.Source = new Uri(musicPath);
                media.Play();
                host.SetStatus(host.UiMode == UiMode.Game
                    ? "Музыка не открылась, открываю заново."
                    : "Музыка не открылась за 3 с (была попытка " + (attempt - 1) + "), открываю заново: " + musicPath);
            }

            // после пятого повторного открытия даём ещё 3 с; носитель не открылся и запись не сменилась —
            // сообщаем, попытка пойдёт без музыки
            await Task.Delay(TimeSpan.FromSeconds(3));
            if (host.MediaOk || generation != host.MediaGeneration)
            {
                return;
            }

            host.SetStatus(host.UiMode == UiMode.Game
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
        internal void StartPreview()
        {
            host.HideFinalOverlay();
            host.SetPauseMenu(false);
            host.StopPoseRollback = false;
            host.ResumeCountdown = false; // показ перебивает отсчёт «Приготовиться», если шёл
            host.CountdownTimer.Stop();
            host.CountdownRemaining = 0;
            countdownText.Visibility = Visibility.Collapsed;
            game.ShowCountdown(null);
            game.ShowPrepare(null);
            host.ResetStopPoseTrackers();
            host.RestartFromZero(); // носитель с нуля и играет; счётчик и оценка сброшены, «Сначала» в показе не работает
            host.PreviewMode = true;
            game.SetPreview(true);
            host.ShowPreGame(false);
        }




        /// <summary>Кнопка «Остановить показ» (S106): тот же конец показа, что поза остановки.</summary>
        internal void StopPreviewByButton()
        {
            if (host.PreviewMode)
            {
                EndPreview(done: false, sec: host.ClockSeconds());
            }
        }




        /// <summary>
        /// Конец показа (S106): носитель ставится на паузу, пишется строка истории с Preview true
        /// и итогом 0 (просмотренный и прерванный показ попыткой не считаются), открывается экран
        /// «Показ закончен» — «Танцевать» начинает попытку через ожидание начальной позы,
        /// «К трекам» ведёт в главное меню.
        /// </summary>
        internal void EndPreview(bool done, double sec)
        {
            host.PreviewMode = false;
            game.SetPreview(false);
            WritePreviewRows(sec, done);
            if (host.MediaOk && !host.Paused)
            {
                media.Pause();
                host.Paused = true;
            }

            if (host.ViewCount == 2 && host.Media2Ok)
            {
                host.Media2.Pause(); // конец показа: носитель стоит — второй вид на паузе (S131)
            }

            if (host.SpeedSoundFile != null)
            {
                host.SpeedMedia.Pause(); // конец показа: и второй стоит (T106b)
            }

            if (host.MusicEnded)
            {
                host.SetTailClockRate(0); // часы после конца файла музыки останавливаются (S4, T98c)
            }

            host.UpdatePlayButton();
            game.HideAllOverlays();
            host.ShowPreGame(true);
            host.ShowPreviewDoneScreen();
        }




        /// <summary>Запись показа в историю (S106, T109o2): строка попытки с Preview true и
        /// итогом 0; в показатели танца и сводки она не входит (ядро T109o1), но отмечает запись
        /// показанной — предложение показа для этой записи больше не открывается. Вдвоём — по
        /// строке каждому игроку, как попытки (trial-duel, T107d). Состояния снимков с
        /// демо-историей файл не пишут.</summary>
        internal void WritePreviewRows(double sec, bool done)
        {
            if (host.DemoHistory)
            {
                return; // состояния снимков: демо-история в памяти, файл не читается и не меняется (S12)
            }

            if (host.DuoAttemptOn())
            {
                foreach (var profileId in host.DuoProfileIds())
                {
                    WritePreviewRow(profileId, sec, done);
                }

                return;
            }

            WritePreviewRow(host.Profiles.CurrentId, sec, done);
        }




        /// <summary>Строка показа одного профиля (S106, T109o2): тот же разбор полей, что у
        /// попытки (CatalogHistoryFields), итог 0, попытка в ходу не поднимается. Ошибка записи
        /// (диск, права) игру не прерывает — отладочная печать, как у попытки.</summary>
        internal void WritePreviewRow(string? profileId, double sec, bool done)
        {
            if (host.DemoHistory || string.IsNullOrEmpty(profileId))
            {
                return;
            }

            var owner = profileId!; // не пусто: проверено выше, как в AppendAttemptCore
            try
            {
                host.CatalogHistoryFields(out var style, out var level, out var typeNo, out var title);
                var attempt = new TrialAttempt(
                    DateTime.UtcNow, host.Opts.Seq, style, level, typeNo, title,
                    0.0, 0, 0.0, sec, host.SpeedFactor, done, preview: true);
                TrialHistory.Append(host.HistoryPath(owner), attempt);
                // строка дописывается и в список в памяти окна ([trial-history.md](trial-history.md), раздел 6):
                // карточка записи и предложение показа видят её без перечитывания файла
                if (host.HistoryOwner == owner)
                {
                    var updated = new List<TrialAttempt>(host.History) { attempt };
                    host.History = updated;
                    host.PreviewHistoryUpdated(host.History);
                }
            }
            catch (Exception ex)
            {
                host.SayDebug(host.UiMode == UiMode.Game
                    ? "История показа не сохранилась."
                    : "История показа не сохранилась. " + ex.Message);
            }
        }




        /// <summary>Применить или снять подготовленный звук — один метод на признак и все переходы,
        /// чтобы состояния не разошлись (T106b). Подготовленный звук активен, когда скорость равна
        /// игровой ступени не 1 (в пределах 0,001 против GameChrome.SpeedSteps) и файл вариантов
        /// существует: носитель беззвучен (IsMuted), host.SpeedMedia открывает файл вариантов со
        /// скоростью 1. Ступень 1 или скорость вне ступеней, файла нет, запись сменилась, второй
        /// элемент не открылся (MediaFailed или таймаут) — второй останавливается и закрывается,
        /// носитель снова звучит (S10, S12). Повторный вызов с той же целью (та же запись и та же
        /// ступень) ничего не переоткрывает, поэтому безопасен на каждом тике.</summary>
        internal void ApplySpeedSound()
        {
            var step = SpeedSoundStep();
            string? file = null;
            if (step.HasValue)
            {
                var name = SpeedSoundName();
                if (name != null)
                {
                    var candidate = Path.Combine(host.RepoRoot(), "data", "derived", "music-speed",
                        SpeedStepDir(step.Value), name + ".wav");
                    if (File.Exists(candidate))
                    {
                        file = candidate;
                    }
                }
            }

            var applied = host.SpeedSoundFile != null && file != null
                && host.SpeedSoundFile == file
                && Math.Abs(host.SpeedSoundStep - step!.Value) <= 0.001;
            var failedTarget = file != null && host.SpeedSoundFailedFile == file
                && Math.Abs(host.SpeedSoundFailedStep - step!.Value) <= 0.001;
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
                host.SpeedSoundRetries = 0;
                host.SpeedSoundOpened = false;
                host.SpeedSoundAppliedUtc = DateTime.UtcNow;
                host.SpeedSoundFailMessage = null;
                host.SpeedSoundFile = file;
                host.SpeedSoundStep = step!.Value;
                // Close сейчас, Source — на следующем тике: смена носителя без паузы не открывает
                // файл (квирк MediaElement, находка T106b 18.12.2026); тик доведёт открытие
                host.SpeedMedia.Close();
                host.SpeedSoundPendingSource = file;
            }
            else if (!host.SpeedSoundOpened
                && (DateTime.UtcNow - host.SpeedSoundAppliedUtc).TotalSeconds > SpeedSoundOpenTimeoutSec)
            {
                if (host.SpeedSoundRetries < SpeedSoundOpenRetries)
                {
                    // события открытия нет — переоткрываем, как сторож музыки (T91): Close,
                    // Source следующим тиком; после лимита цель помечается неудачей
                    host.SpeedSoundRetries++;
                    host.SpeedSoundAppliedUtc = DateTime.UtcNow;
                    host.SpeedSoundFailMessage = "нет события открытия за 3 с, переоткрываю " + host.SpeedSoundRetries.ToString(CultureInfo.InvariantCulture);
                    host.SpeedMedia.Close();
                    host.SpeedSoundPendingSource = file;
                }
                else
                {
                    // открытие не случилось за таймаут и лимит: носитель звучит (S10),
                    // та же цель больше не переоткрывается, чтобы не зациклить тик
                    host.SpeedSoundFailedFile = file;
                    host.SpeedSoundFailedStep = step!.Value;
                    host.SpeedSoundFailMessage = "нет события открытия за 3 с ×" + SpeedSoundOpenRetries.ToString(CultureInfo.InvariantCulture);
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
        internal void RemoveSpeedSound()
        {
            if (host.SpeedSoundFile == null && host.SpeedMedia.Source == null && !media.IsMuted)
            {
                UpdateSoundStatusLine();
                return;
            }

            host.SpeedSoundFile = null;
            host.SpeedSoundStep = 1.0;
            host.SpeedSoundOpened = false;
            host.SpeedSoundRetries = 0;
            host.SpeedSoundPendingSource = null;
            host.SpeedMedia.Stop();
            host.SpeedMedia.Close();
            host.SpeedMedia.Source = null;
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
        internal void TrackSpeedSound()
        {
            // отложенное открытие (квирк смены носителя) — до ApplySpeedSound: Source ставится
            // тиком, следующим за закрытием, чтобы конвейер успел освободиться
            if (host.SpeedSoundPendingSource != null)
            {
                var pending = host.SpeedSoundPendingSource;
                host.SpeedSoundPendingSource = null;
                host.SpeedMedia.Source = new Uri(pending);
                host.SpeedMedia.Play();
                host.RestartDiag("тик-пуск-второго", "файл=" + Path.GetFileName(pending));
            }

            ApplySpeedSound();
            if (host.SpeedSoundFile == null || !host.SpeedSoundOpened)
            {
                return; // не активен или ещё открывается
            }

            if (!host.MediaOk || host.Paused || host.MusicEnded)
            {
                host.RestartDiag("тик-пауза-второго", string.Empty);
                host.SpeedMedia.Pause(); // носитель стоит — второй стоит (у хвоста часов файл уже закончился)
                return;
            }

            var expected = host.ClockSeconds() / host.SpeedSoundStep;
            if (Math.Abs(host.SpeedMedia.Position.TotalSeconds - expected) > 0.1)
            {
                var wasPos = host.SpeedMedia.Position.TotalSeconds;
                host.RestartDiag("тик-поправка", "clock=" + host.ClockSeconds().ToString("0.000", CultureInfo.InvariantCulture)
                    + " ожидаемая=" + expected.ToString("0.000", CultureInfo.InvariantCulture)
                    + " была=" + wasPos.ToString("0.000", CultureInfo.InvariantCulture)
                    + " станет=" + Math.Max(0.0, expected).ToString("0.000", CultureInfo.InvariantCulture));
                host.SpeedMedia.Position = TimeSpan.FromSeconds(Math.Max(0.0, expected));
            }

            // носитель играет: второй играет тоже; у конца своего файла стоит (дальше тишина, S4)
            if (!MediaQuirks.IsAtEnd(host.SpeedMedia.Position, host.SpeedMedia.NaturalDuration))
            {
                host.SpeedMedia.Play();
            }
        }




        /// <summary>Игровая ступень текущей скорости (T106b): совпадение с GameChrome.SpeedSteps
        /// в пределах 0,001; ступень 1 и скорости отладочного ползунка вне ступеней — null
        /// (подготовленный звук не активен, звук носителя с изменением тона, S10).</summary>
        internal double? SpeedSoundStep()
        {
            foreach (var (_, step) in GameChrome.SpeedSteps)
            {
                if (Math.Abs(host.SpeedFactor - step) <= 0.001)
                {
                    return Math.Abs(step - 1.0) <= 0.001 ? null : step;
                }
            }

            return null;
        }




        /// <summary>Каталог ступени (T106b): имена каталогов с точкой (0.5), инвариантно к
        /// культуре и без хвостового нуля: 0.5 -> «0.5», 1.5 -> «1.5», 2 -> «2».</summary>
        internal static string SpeedStepDir(double step) => step.ToString("0.##", CultureInfo.InvariantCulture);




        /// <summary>Имя файла вариантов записи (T106b, контракт 1): запись с музыкой файлом —
        /// имя файла музыки без каталога и расширения; запись с видео — имя пьесы mXXN из имени
        /// записи тем же регулярным выражением, что в FindMusic. Имени нет — null.</summary>
        internal string? SpeedSoundName()
        {
            if (host.CurrentMusicFile != null)
            {
                return Path.GetFileNameWithoutExtension(host.CurrentMusicFile);
            }

            var m = Regex.Match(host.Opts.Seq, "(?:^|_)(m[A-Z]{2}\\d)(?:_|$)");
            return m.Success ? m.Groups[1].Value : null;
        }




        /// <summary>Подпись звука в отладочной полосе (T106b, S10): «Звук: подготовленный файл,
        /// 0,5×» при активном подготовленном звуке, «Звук носителя, тон изменён» на скорости
        /// не 1 без файла, на ступени 1 подписи нет.</summary>
        internal void UpdateSoundStatusLine()
        {
            string text;
            if (host.SpeedSoundFile != null)
            {
                text = "Звук: подготовленный файл, " + SpeedStepDir(host.SpeedSoundStep).Replace('.', ',') + "×";
            }
            else if (Math.Abs(host.SpeedFactor - 1.0) > 0.001)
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




        internal string? FindVideo(string? fileName)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                return null;
            }

            var root = host.RepoRoot();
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
        internal string? FindMusic(string seq)
        {
            var m = Regex.Match(seq, "(?:^|_)(m[A-Z]{2}\\d)(?:_|$)");
            if (!m.Success)
            {
                return null;
            }

            var path = Path.Combine(host.RepoRoot(), "data", "aist", "audio", "wav", m.Groups[1].Value + ".wav");
            return File.Exists(path) ? path : null;
        }




        /// <summary>Музыка записи из строки каталога игры (specs/player/trial-catalog.md, раздел 1,
        /// токен music=): путь от корня репозитория у записи с этим именем, когда файл существует;
        /// записи нет в каталоге, токена нет или файла нет — null.</summary>
        internal string? MusicFromCatalog(string seq)
        {
            var entry = host.Catalog.FirstOrDefault(e => e.Seq == seq);
            if (entry == null || string.IsNullOrEmpty(entry.Music))
            {
                return null;
            }

            var path = Path.Combine(host.RepoRoot(), entry.Music);
            return File.Exists(path) ? path : null;
        }




        /// <summary>Позиция видео в секундах для лога.</summary>
        internal string Pos() => media.Position.TotalSeconds.ToString("0.000", CultureInfo.InvariantCulture);




        /// <summary>Длительность трека (NaturalDuration) для лога; без TimeSpan — «нет».</summary>
        internal string Dur() => media.NaturalDuration.HasTimeSpan
            ? media.NaturalDuration.TimeSpan.TotalSeconds.ToString("0.00", CultureInfo.InvariantCulture)
            : "нет";
    }
}
