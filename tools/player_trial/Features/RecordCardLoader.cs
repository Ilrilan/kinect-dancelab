// RecordCardLoader.cs — чтение записи (T111f8sl3, правило размеров файлов): метод LoadRecord
// переехал из RecordCardFeature.cs слово в слово, поведение не меняется. Запись для заголовка
// трека приходит колбэком titleEntry (она остаётся в RecordCardFeature); состояние окна фича
// меняет через host, команды чужих фич — через их поверхности, как раньше. Обёртка LoadRecord
// с прежней сигнатурой осталась в RecordCardFeature.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Controls;
using DanceLab.Core.Canonical;
using DanceLab.Core.Play;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.View;

namespace PlayerTrial
{
    /// <summary>Чтение записи (вынесено из RecordCardFeature, T111f8sl3): загрузка эталона,
    /// камер и видео после сброса состояния прежней записи (specs/player/trial-pre-game.md,
    /// S66, T70).</summary>
    internal sealed class RecordCardLoader
    {
        private readonly IRecordCardHost host;
        private readonly IRecordCardGameView game;
        private readonly Func<IAttemptActions> attemptFactory;
        private readonly Func<IMediaActions> mediaFactory;
        private readonly Func<IViewsActions> viewsFactory;
        private readonly Func<string, RecordEntry?> titleEntry; // запись для заголовка трека — RecordCardFeature

        private IAttemptActions Attempt => attemptFactory();
        private IMediaActions Media => mediaFactory();
        private IViewsActions Views => viewsFactory();

        public RecordCardLoader(IRecordCardHost host, IRecordCardGameView game,
            Func<IAttemptActions> attempt, Func<IMediaActions> media, Func<IViewsActions> views,
            Func<string, RecordEntry?> titleEntry)
        {
            this.host = host;
            this.game = game;
            this.attemptFactory = attempt;
            this.mediaFactory = media;
            this.viewsFactory = views;
            this.titleEntry = titleEntry;
        }

        // --- члены окна вне области, чьи имена зовёт перенесённый код (через host) ---
        private TextBlock status => host.Status;
        private Options opts { get => host.Opts; set => host.Opts = value; }
        private TrialScorer? scorer { get => host.Scorer; set => host.Scorer = value; }
        private TrialScore? lastScore { get => host.LastScore; set => host.LastScore = value; }
        private bool attemptOpen { get => host.AttemptOpen; set => host.AttemptOpen = value; }
        private double coverageSum { get => host.CoverageSum; set => host.CoverageSum = value; }
        private int coverageCount { get => host.CoverageCount; set => host.CoverageCount = value; }
        private double lastScoredT { get => host.LastScoredT; set => host.LastScoredT = value; }
        private GhostLengths ghostLen { get => host.GhostLen; set => host.GhostLen = value; }
        private IRecordCardClock fallbackClock => host.FallbackClock;
        private int secondViewCorrections { get => host.SecondViewCorrections; set => host.SecondViewCorrections = value; }
        private string? currentVideoFile2 { get => host.CurrentVideoFile2; set => host.CurrentVideoFile2 = value; }
        private string? currentVideoFile { get => host.CurrentVideoFile; set => host.CurrentVideoFile = value; }
        private double referenceGroundShift { get => host.ReferenceGroundShift; set => host.ReferenceGroundShift = value; }
        private CanonicalTrack? track { get => host.Track; set => host.Track = value; }
        private Dictionary<string, CamTrack> camTracks { get => host.CamTracks; set => host.CamTracks = value; }
        private FrameFollower follower { get => host.Follower; set => host.Follower = value; }
        private TrialParams trialParams => host.TrialParams;
        private string? currentMusicFile { get => host.CurrentMusicFile; set => host.CurrentMusicFile = value; }
        private bool musicEnded { get => host.MusicEnded; set => host.MusicEnded = value; }
        private int mediaGeneration { get => host.MediaGeneration; set => host.MediaGeneration = value; }
        private double lastVideoSeconds { get => host.LastVideoSeconds; set => host.LastVideoSeconds = value; }
        private MediaElement media => host.Media;
        private MediaElement media2 => host.Media2;
        private GhostCanvas ghost => host.Ghost;
        private GhostCanvas secondGhost => host.SecondGhost;
        private GhostCanvas zoneGhostLeft => host.ZoneGhostLeft;
        private GhostCanvas zoneGhostRight => host.ZoneGhostRight;
        private bool mediaOk { get => host.MediaOk; set => host.MediaOk = value; }
        private bool videoOk { get => host.VideoOk; set => host.VideoOk = value; }
        private bool media2Ok { get => host.Media2Ok; set => host.Media2Ok = value; }
        private string? currentCamera { get => host.CurrentCamera; set => host.CurrentCamera = value; }
        private string? viewCamera => host.ViewCamera;
        private UiMode uiMode => host.UiMode;

        // --- методы окна и чужих фич, чьи имена зовёт перенесённый код ---
        private void HideFinalOverlay() => Attempt.HideFinalOverlay();
        private void RecomputeStopPoseIntervals() => Attempt.RecomputeStopPoseIntervals();
        private void ApplySecondViewSource() => Views.ApplySecondViewSource();
        private void PopulateAngles(string? videoPath) => Views.PopulateAngles(videoPath);
        private void RestartFromZero() => Attempt.RestartFromZero();
        private Task EnsureMusicOpenedAsync(int generation, string musicPath) => Media.EnsureMusicOpenedAsync(generation, musicPath);
        private void ApplySpeedSound() => Media.ApplySpeedSound();
        private void RemoveSpeedSound() => Media.RemoveSpeedSound();
        private string? FindVideo(string? fileName) => Media.FindVideo(fileName);
        private string? FindMusic(string seq) => Media.FindMusic(seq);
        private string? MusicFromCatalog(string seq) => Media.MusicFromCatalog(seq);
        /// <summary>Строка состояния (S25): как в RecordCardFeature.SetStatus, своей копией —
        /// свойство status здесь своё.</summary>
        private void SetStatus(string text)
        {
            status.Text = text;
            status.ToolTip = text;
        }

        /// <summary>Загрузка записи: эталон, камеры, видео (specs/player/trial-pre-game.md, S66, T70).
        /// Общий путь старта отладки и «Старта» из карточки; смена записи перезагружает эталон, видео,
        /// камеры и оценку, сенсор не трогается (S66).</summary>
        internal void LoadRecord(string seq)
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
            Attempt.ResetForNewRecord(); // новая запись: пауза снята, меню, отметка отката и отсчёт сброшены (T111f3-lite)
            ghost.SetUser(null, null);
            ghost.ResetFrame();
            HideFinalOverlay();
            game.HideAllOverlays(); // меню паузы и экраны ракурсов закрыты (S103, S148, T109le)

            game.SetTrack(RecordCardTitles.GameTrackTitle(seq, uiMode == UiMode.Game, titleEntry(seq))); // форма текущего оформления (specs/player/trial-labels.md, раздел 3)
            var canonicalPath = Path.Combine(host.RepoRoot(), "data", "derived", "trial", seq + ".canonical.json");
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
            camTracks = host.LoadCamRoot(Path.Combine(Path.GetDirectoryName(canonicalPath)!, seq + ".cams.json"));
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
            Media.ApplyVideoLayout();
            RestartFromZero();
            // путь музыки и сторож — после RestartFromZero (T91b): при загрузке currentMusicFile ещё
            // null, ветка else рестарта не считает свежую запись «музыка так и не открылась»
            currentMusicFile = musicPath;
            if (musicPath != null)
            {
                _ = EnsureMusicOpenedAsync(mediaGeneration, musicPath);
            }

            ApplySpeedSound(); // подготовленный звук новой записи: имя считает уже по её музыке (T106b)
            Attempt.UpdatePlayButton();
        }
    }
}
