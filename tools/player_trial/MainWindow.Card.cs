// MainWindow.Card.cs — карточка записи, каталог, носитель записи, скорость, статусная строка.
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
        /// Строка состояния (S25): длинные сообщения обрезаются многоточием (MaxWidth 640),
        /// полный текст живёт в подсказке.
        /// </summary>
        private void SetStatus(string text)
        {
            status.Text = text;
            status.ToolTip = text;
        }


        /// <summary>Карточка записи по Seq из каталога: полоса поз, ряд исполнений связки и экран
        /// карточки (specs/player/trial-pre-game.md, S65, T69; T95, разделы 5, 7). Связка — записи
        /// того же стиля, класса и номера; выбор запоминается на время запуска окна.</summary>
        private void OpenRecord(string seq)
        {
            EnsureHistory(); // история читается при первом показе карточки записи (trial-history, раздел 6)
            var entry = catalog.FirstOrDefault(e => e.Seq == seq);
            if (entry == null)
            {
                return;
            }

            cardSeq = seq; // «Старт» карточки грузит эту запись (S66, T70)
            takeSelection[TakeKey(entry)] = seq;
            preGame.SetRecord(entry);
            preGame.SetTakes(TakesOf(entry), entry);
            preGame.Show(PreGameScreen.Record);
            preGame.SetSpeed(speedFactor); // подсветка ряда «Скорость» на карточке (S92, T93)
            UpdateCardViewCamera(); // строка «Ракурс» карточки по исполнению cardSeq (раздел 13, T108c); смена исполнения (TakeSelected) идёт тем же путём
        }


        /// <summary>Исполнения связки записи (T95, раздел 5): тот же стиль, класс и номер,
        /// порядок CompareTakes — с видео сначала, затем по номеру танцора, затем по имени.
        /// Полный танец — единственное исполнение сам, а не связки того же номера
        /// (specs/player/trial-catalog.md, раздел 12, поправка первого контура T98a).</summary>
        private List<RecordEntry> TakesOf(RecordEntry entry)
        {
            if (entry.Full)
            {
                return new List<RecordEntry> { entry };
            }

            var takes = catalog.Where(e => !e.Full
                && e.GenreCode == entry.GenreCode
                && e.Advanced == entry.Advanced
                && e.TypeNo == entry.TypeNo).ToList();
            takes.Sort(PreGameChrome.CompareTakes);
            return takes;
        }


        /// <summary>Ключ связки в takeSelection (T95, раздел 9): стиль, класс, номер.</summary>
        private static string TakeKey(RecordEntry entry)
        {
            return entry.GenreCode + "|" + (entry.Full ? "full" : entry.Advanced ? "advanced" : "basic")
                + "|" + entry.TypeNo;
        }


        /// <summary>Открытие связки из библиотеки (T95, раздел 5): запомненное исполнение,
        /// если оно есть, иначе первое — Seq события RecordOpened.</summary>
        private string ResolveTake(string seq)
        {
            var entry = catalog.FirstOrDefault(e => e.Seq == seq);
            if (entry != null && takeSelection.TryGetValue(TakeKey(entry), out var remembered))
            {
                return remembered;
            }

            return seq;
        }


        /// <summary>«Старт» на карточке записи (S66): грузится запись карточки; при первом
        /// прохождении (S106, T109o2) открывается предложение показа, иначе игровой экран
        /// с отсчётом попытки.</summary>
        private void StartFromCard()
        {
            if (cardSeq.Length == 0) { return; }
            opts = opts.WithSeq(cardSeq);
            LoadRecord(opts.Seq);
            if (PreviewOfferWanted())
            {
                // Предложение показа (S106, T109o2): экран предложения вместо попытки; носитель,
                // открывшийся за экраном, ставится на нуль и стоит (ветка MediaOpened держит и
                // более позднее открытие). Предложение один раз на запись за запуск окна.
                previewOfferShownSeq = opts.Seq;
                if (mediaOk && !paused) { media.Pause(); paused = true; }
                if (viewCount == 2 && media2Ok) { media2.Pause(); }
                if (speedSoundFile != null) { speedMedia.Pause(); }
                UpdatePlayButton();
                preGame.Show(PreGameScreen.PreviewOffer);
                return;
            }

            ShowPreGame(false);
            StartAttempt();
        }


        /// <summary>Предложение показа (S106, trial-dance-flow.md, T109o2): в истории профиля нет
        /// ни строки попытки, ни показа с этой записью; предложение за запуск окна для записи
        /// показывают один раз (уход с экрана или «Сразу танцевать» его больше не открывают).
        /// Вдвоём — у обоих игроков.</summary>
        private bool PreviewOfferWanted()
        {
            if (previewOfferShownSeq == opts.Seq)
            {
                return false;
            }

            if (DuoAttemptOn())
            {
                foreach (var run in duoPlayers)
                {
                    var profileId = run.ProfileId;
                    if (string.IsNullOrEmpty(profileId)
                        || TrialHistory.HasRowWithSeq(TrialHistory.Load(HistoryPath(profileId!)), opts.Seq))
                    {
                        return false; // пусто или строка с этим seq есть: предложение не нужно
                    }
                }

                return true;
            }

            return !TrialHistory.HasRowWithSeq(history, opts.Seq);
        }


        /// <summary>«К трекам» (S66, S140): носитель на паузу и назад в главное меню (T109lb);
        /// сенсор не трогается. Уход прерывает попытку: неоконченная пишется в историю, если
        /// протанцована треть танца (trial-history, раздел 2).</summary>
        private void BackToLibrary()
        {
            AppendAttemptsForAll(done: false, sec: ClockSeconds()); // вдвоём — по записи игроку каждому (trial-duel, T107d)
            startGate = false; // «К трекам» — выход из ожидания начальной позы (S104)
            ResetStartGateHold();
            previewMode = false; // «К трекам» закрывает и режим показа (S106, T109o2)
            game.SetPreview(false);
            SetPauseMenu(false); // уход в библиотеку закрывает меню паузы (S103)
            ClosePauseCameraScreens(); // и экраны ракурсов паузы (T109le)
            stopPoseRollback = false;
            resumeCountdown = false;
            countdownTimer.Stop(); // уход во время отсчёта «Приготовиться»: его конец не должен пустить трек в библиотеке (S102)
            if (mediaOk && !paused) { media.Pause(); paused = true; }
            if (viewCount == 2 && media2Ok) { media2.Pause(); } // уход во время игры: оба вида стоят (S131)
            if (speedSoundFile != null) { speedMedia.Pause(); } // носитель стоит — и второй стоит (T106b)
            // сторож музыки останавливается, музыка не должна заиграть после ухода с карточки записи
            mediaGeneration++;
            game.HideAllOverlays();
            UpdatePlayButton();
            preGame.Show(PreGameScreen.Menu); // «К трекам» открывает главное меню (S140, T109lb)
            ShowPreGame(true);
        }


        /// <summary>Загрузка записи: эталон, камеры, видео (specs/player/trial-pre-game.md, S66, T70).
        /// Общий путь старта отладки и «Старта» из карточки; смена записи перезагружает эталон, видео,
        /// камеры и оценку, сенсор не трогается (S66).</summary>
        private void LoadRecord(string seq)
        {
            // сброс состояния прежней записи (S66): часы, оценка, следящий кадр и оверлеи — с чистого листа
            media.Close();
            RemoveSpeedSound(); // запись сменилась: второй элемент останавливается и закрывается (T106b)
            media2Ok = false; // носитель второго вида: источник выбирает ApplySecondViewSource ниже (T109zb)
            currentVideoFile2 = null;
            secondViewCorrections = 0;
            media2.Stop();
            media2.Close();
            media2.Source = null;
            mediaOk = false;
            videoOk = false;
            musicEnded = false; // новая запись: часы трека от носителя, а не от конца прежней музыки (S4, T98c)
            currentMusicFile = null;
            mediaGeneration++;
            track = null;
            scorer = null;
            camTracks = new Dictionary<string, CamTrack>();
            follower = new FrameFollower(camTracks);
            lastScore = null;
            lastScoredT = double.NaN;
            attemptOpen = false; // новая запись — прежняя попытка не в ходу (trial-history, раздел 2)
            coverageSum = 0;
            coverageCount = 0;
            fallbackClock.Restart();
            lastVideoSeconds = 0;
            paused = false;
            SetPauseMenu(false); // новая запись: меню паузы закрыто, отметка отката и отсчёт сброшены (S103)
            stopPoseRollback = false;
            resumeCountdown = false;
            countdownTimer.Stop(); // загрузка во время отсчёта «Приготовиться»: его конец не должен запустить трек (S102)
            ResetStopPoseTrackers();
            ghost.SetUser(null, null);
            ghost.ResetFrame();
            HideFinalOverlay();
            game.HideAllOverlays(); // меню паузы и экраны ракурсов закрыты (S103, S148, T109le)

            game.SetTrack(GameTrackTitle(seq, uiMode == UiMode.Game, TitleEntry(seq))); // форма текущего оформления (specs/player/trial-labels.md, раздел 3)
            var canonicalPath = Path.Combine(RepoRoot(), "data", "derived", "trial", seq + ".canonical.json");
            try
            {
                track = CanonicalTrack.Load(canonicalPath);
                scorer = new TrialScorer(track, trialParams);
                ghostLen = GhostLengths.FromLeg(track.LegLengthM);
                ghost.SetLengths(ghostLen);
                secondGhost.SetLengths(ghostLen); // призрак второго вида тех же пропорций (T109zb)
                // поправка высоты корня эталона (S32): в долях длины ноги — остаётся верной при калибровке костей;
                // та же поправка зонам, чтобы бледный эталон стоял на той же высоте ног, что в центре (T107e)
                var groundShift = GhostCanvas.ComputeGroundShift(track);
                referenceGroundShift = groundShift; // демонстрационным кадрам игроков (DemoFrameOnFloor, T107f2)
                ghost.SetGroundShift(groundShift);
                secondGhost.SetGroundShift(groundShift);
                zoneGhostLeft.SetGroundShift(groundShift);
                zoneGhostRight.SetGroundShift(groundShift);
            }
            catch (Exception ex)
            {
                SetStatus("Эталон не загрузился (" + canonicalPath + "): " + ex.Message);
            }

            // следящий кадр (S21, T12): пиксели корня танцора по камерам, рядом с canonical.json;
            // словарь хранится отдельно — тур (S34) берёт из него рамки cur* и длительность
            camTracks = LoadCamRoot(Path.Combine(Path.GetDirectoryName(canonicalPath)!, seq + ".cams.json"));
            follower = new FrameFollower(camTracks);

            // Интервалы эталона, где позу остановки держит сам танцор записи (контракт «Замер
            // по каталогу», trial-dance-flow.md): на них распознавание у игрока не работает
            RecomputeStopPoseIntervals();

            var videoPath = FindVideo(track?.Video);
            var wanted = viewCamera ?? opts.Camera; // выбор игрока сильнее --camera (раздел 13, T108b)
            if (videoPath != null && wanted != null)
            {
                // стартовый ракурс (--camera cXX, S13; выбор игрока, раздел 13): сразу нужный файл,
                // кольцо и сцена стартуют согласованно
                var name = Path.GetFileName(videoPath);
                var m = Regex.Match(name, "c\\d\\d");
                if (m.Success && m.Value != wanted)
                {
                    var candidate = Path.Combine(Path.GetDirectoryName(videoPath)!, name.Remove(m.Index, m.Length).Insert(m.Index, wanted));
                    if (File.Exists(candidate))
                    {
                        videoPath = candidate;
                    }
                }
            }

            string? musicPath = null;
            if (videoPath != null)
            {
                videoOk = true;
                currentVideoFile = videoPath;
                PopulateAngles(videoPath);
                media.Source = new Uri(videoPath);
                media.Play();
            }
            else
            {
                videoOk = false;
                currentCamera = wanted ?? "c01"; // ракурс записи без видео: выбор игрока, --camera или умолчание «актёр лицом в камеру» c01 (раздел 13, T108b, T109b)
                PopulateAngles(null);
                fallbackClock.Restart();
                // музыка записи без видео (specs/player/trial-sound.md, раздел 1, T91): часть имени
                // вида mXXN даёт data/aist/audio/wav/mXXN.wav от корня репозитория; файла нет —
                // музыка из строки каталога игры (specs/player/trial-catalog.md, раздел 1, токен music=);
                // и там нет — резервные часы, как раньше
                musicPath = FindMusic(seq) ?? MusicFromCatalog(seq);
                if (musicPath != null)
                {
                    media.Source = new Uri(musicPath);
                    media.Play();
                    // в игре путь не служебный (specs/player/trial-labels.md, раздел 5), в отладке с путём к музыке
                    SetStatus(uiMode == UiMode.Game
                        ? "Видео танцора недоступно: показан только призрак, музыка идёт файлом."
                        : "Видео танцора недоступно: показан только призрак, музыка идёт файлом. " + musicPath);
                }
                else
                {
                    // в игре путь и причина не служебные (specs/player/trial-labels.md, раздел 5), в отладке с путём
                    SetStatus(uiMode == UiMode.Game
                        ? "Видео танцора недоступно: показан только призрак, без музыки."
                        : "Видео " + (track?.Video ?? "?") + " не найдено в data/aist/video: призраки идут по реальным часам, без звука.");
                }
            }

            // RestartFromZero подходит для свежей записи: носитель не ставит на паузу (mediaOk ещё false,
            // ветка fallback-часов), сенсор не трогает, скорер пересоздаёт заново
            ApplySecondViewSource(); // источник второго вида новой записи: файл камеры или призрак (S132, S133)
            ApplyVideoLayout();
            RestartFromZero();
            // путь музыки и сторож — после RestartFromZero (T91b): при загрузке currentMusicFile ещё
            // null, ветка else рестарта не считает свежую запись «музыка так и не открылась»
            currentMusicFile = musicPath;
            if (musicPath != null)
            {
                _ = EnsureMusicOpenedAsync(mediaGeneration, musicPath);
            }

            ApplySpeedSound(); // подготовленный звук новой записи: имя считает уже по её музыке (T106b)
            UpdatePlayButton();
        }


        /// <summary>Запись для заголовка трека (T98c): в текущем каталоге окна; нет — в каталоге игры
        /// (specs/player/game-catalog*.txt), читаемом один раз: полный танец открывают и мимо библиотеки
        /// (снимки --game-state, отладка --seq), а заголовок строится по записи каталога. Ни там, ни там —
        /// null: заголовок по имени, как раньше.</summary>
        private RecordEntry? TitleEntry(string seq)
        {
            var entry = catalog.FirstOrDefault(e => e.Seq == seq);
            if (entry != null)
            {
                return entry;
            }

            if (gameCatalog == null)
            {
                gameCatalog = RecordCatalog.LoadGame(Path.Combine(RepoRoot(), "specs", "player"));
            }

            return gameCatalog.FirstOrDefault(e => e.Seq == seq);
        }


        /// <summary>
        /// Название трека для игрового экрана (specs/player/trial-labels.md, раздел 3): у полного
        /// танца из каталога игры — «Брейк · AlphaTeam» (стиль и песня), без песни «Локинг · Танец 3»
        /// (T98c, specs/player/trial-catalog.md, раздел 12); форма оформления не важна — в отладке
        /// то же. У связок в игре «Локинг · базовая связка 5» — название стиля через
        /// RecordCatalog.GenreName по коду из имени записи (gLO…), класс «базовая связка» (sBM) или
        /// «продвинутая связка» (sFM), номер связки — цифры части mXXN (mLO5 даёт 5); чужой формат
        /// имени остаётся как есть. В отладке «LO · базовый · mLO5» по имени
        /// gLO_sBM_cAll_d14_mLO5_ch02 (S52).
        /// </summary>
        private static string GameTrackTitle(string seq, bool gameForm, RecordEntry? entry)
        {
            // полный танец, открытый из каталога: заголовок по записи, а не по имени файла (T98c)
            if (entry is { Full: true })
            {
                var dance = entry.Title.Length > 0
                    ? entry.Title
                    : "Танец " + entry.TypeNo.TrimStart('m'); // номер танца в стиле, без буквы m
                return entry.GenreName + " · " + dance;
            }

            var parts = seq.Split('_');
            if (parts.Length < 5)
            {
                return seq;
            }

            if (!gameForm)
            {
                var level = parts[1] == "sBM" ? "базовый" : "продвинутый";
                return parts[0].TrimStart('g') + " · " + level + " · " + parts[4];
            }

            // другой класс или номер без цифр — чужое имя, остаётся как есть
            if (parts[1] != "sBM" && parts[1] != "sFM")
            {
                return seq;
            }

            var number = Regex.Match(parts[4], @"\d+");
            if (!number.Success)
            {
                return seq;
            }

            return RecordCatalog.GenreName(parts[0].TrimStart('g')) + " · "
                + (parts[1] == "sBM" ? "базовая связка " : "продвинутая связка ") + number.Value;
        }


        /// <summary>Скорость (S17): SpeedRatio видео и коэффициент резервных часов, действует и во время воспроизведения.</summary>
        private void OnSpeedChanged()
        {
            var v = Math.Round(speedSlider.Value, 1);
            if (v < 0.2)
            {
                v = 0.2;
            }

            if (v > 2.0)
            {
                v = 2.0;
            }

            speedFactor = v;
            speedValue.Text = "x" + v.ToString("0.0", CultureInfo.InvariantCulture);
            game.SetSpeed(v);
            preGame.SetSpeed(v); // подсветка ряда «Скорость» на карточке записи следует за любой сменой (S92, T93)
            if (mediaOk)
            {
                media.SpeedRatio = v;
                if (viewCount == 2 && media2Ok)
                {
                    media2.SpeedRatio = v; // скорость действует на оба вида сразу (S131, T109zb)
                }
            }

            fallbackClock.SetRate(v);
            if (musicEnded)
            {
                // часы после конца файла: скорость действует и на них (S4, T98c); на паузе часы стоят
                musicTailClock.SetRate(paused ? 0 : v);
            }

            restartClockGuardUtc = DateTime.MinValue; // T106h2: линия защиты часов считается с новой скоростью
                               // за всё время от нуля и ложно вернула бы позицию назад при уменьшении
                               // скорости; скачок переоткрытия живёт в первых долях секунды, поэтому
                               // окно после смены скорости не нужно
            RecomputeStopPoseIntervals(); // порог интервалов позы масштабируется скоростью (контракт «Замер по каталогу»)
            ApplySpeedSound(); // смена скорости: применить или снять подготовленный звук (T106b);
                               // при смене ступени файл вариантов открывается заново, его позиция
                               // ставится на время трека с новой ступенью в MediaOpened и тиком
        }
    }
}
