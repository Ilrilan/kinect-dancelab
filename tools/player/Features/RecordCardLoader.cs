// RecordCardLoader.cs — чтение записи (T111f8sl3, правило размеров файлов): метод LoadRecord
// переехал из RecordCardFeature.cs слово в слово, поведение не меняется. Запись для заголовка
// трека приходит колбэком titleEntry (она остаётся в RecordCardFeature); состояние окна фича
// меняет через host, команды чужих фич — через их поверхности, как раньше. Обёртка LoadRecord
// с прежней сигнатурой осталась в RecordCardFeature.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using DanceLab.Core.Canonical;
using DanceLab.Core.Play;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.View;

namespace DanceLab.Player
{
    /// <summary>Чтение записи (вынесено из RecordCardFeature, T111f8sl3): загрузка эталона,
    /// камер и видео после сброса состояния прежней записи (specs/player/pre-game.md,
    /// S66, T70).</summary>
    internal sealed class RecordCardLoader : RecordCardHostBridge
    {
        private readonly IRecordCardGameView game;
        private readonly Func<string, RecordEntry?> titleEntry; // запись для заголовка трека — RecordCardFeature

        public RecordCardLoader(IRecordCardHost host, IRecordCardGameView game,
            Func<IAttemptActions> attempt, Func<IMediaActions> media, Func<IViewsActions> views,
            Func<string, RecordEntry?> titleEntry)
            : base(host, attempt, media, views)
        {
            this.game = game;
            this.titleEntry = titleEntry;
        }

        /// <summary>Загрузка записи: эталон, камеры, видео (specs/player/pre-game.md, S66, T70).
        /// Общий путь старта отладки и «Старта» из карточки; смена записи перезагружает эталон, видео,
        /// камеры и оценку, сенсор не трогается (S66).</summary>
        internal void LoadRecord(string seq)
        {
            ResetPreviousRecord();
            LoadReference(seq);
            var musicPath = ChooseMedia(seq);
            StartMedia(musicPath);
        }

        private void ResetPreviousRecord()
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
            attemptOpen = false; // новая запись — прежняя попытка не в ходу (history, раздел 2)
            coverageSum = 0;
            coverageCount = 0;
            fallbackClock.Restart();
            lastVideoSeconds = 0;
            Attempt.ResetForNewRecord(); // новая запись: пауза снята, меню, отметка отката и отсчёт сброшены (T111f3-lite)
            game.SetGhostUser(null, null); // канал фичи попытки: человек уходит и из второй сцены (S135, T109ze-a2)
            ghost.ResetFrame();
            HideFinalOverlay();
            game.HideAllOverlays(); // меню паузы и экраны ракурсов закрыты (S103, S148, T109le)
        }

        private void LoadReference(string seq)
        {
            game.SetTrack(RecordCardTitles.GameTrackTitle(seq, uiMode == UiMode.Game, titleEntry(seq))); // форма текущего оформления (specs/player/labels.md, раздел 3)
            var canonicalPath = Path.Combine(host.RepoRoot(), "data", "derived", "trial", seq + ".canonical.json");
            try
            {
                track = CanonicalTrack.Load(canonicalPath);
                scorer = new AttemptScorer(track, attemptParams);
                ghostLen = GhostLengths.FromLeg(track.LegLengthM);
                ghost.SetLengths(ghostLen);
                // призрак второго вида и слои игроков второй сцены тех же пропорций (T109zb, T109ze-b)
                foreach (var canvas in SecondSceneCanvases())
                {
                    canvas.SetLengths(ghostLen);
                }

                // поправка высоты корня эталона (S32): в долях длины ноги — остаётся верной при калибровке костей;
                // та же поправка зонам, чтобы бледный эталон стоял на той же высоте ног, что в центре (T107e)
                var groundShift = GhostCanvas.ComputeGroundShift(track);
                referenceGroundShift = groundShift; // демонстрационным кадрам игроков (DemoFrameOnFloor, T107f2)
                ghost.SetGroundShift(groundShift);
                foreach (var canvas in SecondSceneCanvases())
                {
                    canvas.SetGroundShift(groundShift);
                }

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
            // по каталогу», dance-flow.md): на них распознавание у игрока не работает
            RecomputeStopPoseIntervals();
        }

        /// <summary>Холсты второй сцены второго вида (S6, T109ze-b): призрак эталона и слои
        /// игроков парной игры получают одни и те же настройки показа — списком, без повторов
        /// строк по три раза.</summary>
        private IEnumerable<GhostCanvas> SecondSceneCanvases()
        {
            yield return secondGhost;
            yield return secondUserLeft;
            yield return secondUserRight;
        }

        private string? ChooseMedia(string seq)
        {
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
                // музыка записи без видео (specs/player/sound.md, раздел 1, T91): часть имени
                // вида mXXN даёт data/aist/audio/wav/mXXN.wav от корня репозитория; файла нет —
                // музыка из строки каталога игры (specs/player/catalog.md, раздел 1, токен music=);
                // и там нет — резервные часы, как раньше
                musicPath = FindMusic(seq) ?? MusicFromCatalog(seq);
                if (musicPath != null)
                {
                    media.Source = new Uri(musicPath);
                    media.Play();
                    // в игре путь не служебный (specs/player/labels.md, раздел 5), в отладке с путём к музыке
                    SetStatus(uiMode == UiMode.Game
                        ? "Видео танцора недоступно: показан только призрак, музыка идёт файлом."
                        : "Видео танцора недоступно: показан только призрак, музыка идёт файлом. " + musicPath);
                }
                else
                {
                    // в игре путь и причина не служебные (specs/player/labels.md, раздел 5), в отладке с путём
                    SetStatus(uiMode == UiMode.Game
                        ? "Видео танцора недоступно: показан только призрак, без музыки."
                        : "Видео " + (track?.Video ?? "?") + " не найдено в data/aist/video: призраки идут по реальным часам, без звука.");
                }
            }
            return musicPath;
        }

        private void StartMedia(string? musicPath)
        {
            // RestartFromZero подходит для свежей записи: носитель не ставит на паузу (mediaOk ещё false,
            // ветка fallback-часов), сенсор не трогает, скорер пересоздаёт заново
            ApplySecondViewSource(); // вторая сцена новой записи, сверху файл второй камеры, если он есть (S132, S133, S1)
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
