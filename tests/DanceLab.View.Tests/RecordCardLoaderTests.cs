// RecordCardLoaderTests.cs — поверхность сущности «чтение записи» (T111f8sl3): LoadRecord
// переехал из RecordCardFeature.cs слово в слово, поведение не меняется. Проверка без окна:
// эталона в подставном корне нет (ветвь «видео не найдено»), видео нет (ветвь призрака и
// музыки); окно и чужие фичи — заглушки SplitHost/SplitAttempt/SplitMedia/SplitViews/
// SplitGameView; STA, как в RecordCardFeatureTests. Показания элементов WPF снимаются
// внутри STA-действия.

using System;
using System.IO;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class RecordCardLoaderTests
    {
        /// <summary>Стенд: заглушки окна и чужих фич, сущность чтения записи над ними;
        /// запись для заголовка трека не находится (null), как вне каталога.</summary>
        private sealed class Rig
        {
            public readonly SplitHost Host = new SplitHost();
            public readonly SplitAttempt Attempt = new SplitAttempt();
            public readonly SplitMedia Media = new SplitMedia();
            public readonly SplitViews Views = new SplitViews();
            public readonly SplitGameView Game = new SplitGameView();
            public readonly RecordCardLoader Loader;

            public Rig()
            {
                Media.Host = Host; // сброс носителей — операция заглушки фичи носителей, состояние окна пишет она (T112s-c3)
                Loader = new RecordCardLoader(Host, Game, () => Attempt, () => Media, () => Views, seq => null);
            }
        }

        private static T InSta<T>(Func<Rig, T> action)
        {
            T result = default!;
            StaRunner.Run(() => { result = action(new Rig()); });
            return result;
        }

        [Fact]
        public void LoadRecord_ResetsCarrierAndState_ForNewRecord()
        {
            // каноническая фикстура: эталон загружается, оценщик и длины призрака ставит операция
            // SetAttemptTrack фичи попытки (T112a4-a), как в факте Х3 (RecordCardLoaderSecondSceneTests)
            var root = Path.Combine(Path.GetTempPath(), "record-card-loader-t112a4a-" + Guid.NewGuid().ToString("N"));
            var dir = Path.Combine(root, "data", "derived", "trial");
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir, "zz.canonical.json"), CanonicalJson);
            try
            {
                var state = InSta(rig =>
                {
                    rig.Host.RepoRootValue = root;
                    rig.Host.MediaOkValue = true;
                    rig.Host.Media2OkValue = true;
                    rig.Host.VideoOkValue = true;
                    rig.Host.MusicEndedValue = true;
                    rig.Host.MediaGenerationValue = 2;
                    rig.Host.CurrentMusicFileValue = "old";
                    rig.Loader.LoadRecord("zz");
                    return (Media2Calls: rig.Host.Media2Value.Calls.ToArray(), MediaCalls: rig.Host.MediaValue.Calls.ToArray(),
                        Host: rig.Host, AttemptLog: rig.Attempt.Log.ToArray(),
                        MediaLog: rig.Media.Log.ToArray(), ViewsLog: rig.Views.Log.ToArray(), GameLog: rig.Game.Log.ToArray(),
                        FallbackLog: rig.Host.Fallback.Log.ToArray());
                });
                var host = state.Host;
                // сброс прежнего второго носителя — операциями вида на заглушке (T112s-c3, T112s-c6a)
                Assert.Contains("Stop", state.Media2Calls);
                Assert.Contains("Close", state.Media2Calls);
                Assert.Contains("Close", state.MediaCalls); // прежний носитель закрыт операцией вида (T112s-c6a)
                Assert.False(host.MediaOkValue);
                Assert.False(host.Media2OkValue);
                Assert.False(host.VideoOkValue);
                Assert.False(host.MusicEndedValue);
                Assert.Equal(3, host.MediaGenerationValue);
                Assert.Null(host.CurrentMusicFileValue);
                // сброс прежней оценки и оценщик новой записи — операции фичи попытки (T112a4-a)
                var attemptLog = state.AttemptLog;
                Assert.Contains("ResetAttemptState", attemptLog);
                Assert.Contains("SetAttemptTrack", attemptLog);
                Assert.True(Array.IndexOf(attemptLog, "ResetAttemptState") < Array.IndexOf(attemptLog, "ResetForNewRecord")); // сброс до команды хода
                Assert.True(Array.IndexOf(attemptLog, "SetAttemptTrack") > Array.IndexOf(attemptLog, "ResetForNewRecord")); // оценщик после сброса
                Assert.True(Array.IndexOf(attemptLog, "SetAttemptTrack") < Array.IndexOf(attemptLog, "RecomputeStopPoseIntervals")); // и до пересчёта интервалов
                Assert.Contains("ResetForNewRecord", attemptLog);
                Assert.Contains("RestartFromZero", attemptLog);
                Assert.Contains("HideFinalOverlay", attemptLog);
                Assert.Contains("RecomputeStopPoseIntervals", attemptLog);
                Assert.Contains("UpdatePlayButton", attemptLog);
                Assert.Contains("RemoveSpeedSound", state.MediaLog);
                Assert.Contains("ApplyVideoLayout", state.MediaLog);
                Assert.Contains("ApplySpeedSound", state.MediaLog);
                Assert.Contains("ApplySecondViewSource", state.ViewsLog);
                Assert.Contains("PopulateAngles null", state.ViewsLog);
                Assert.Contains("HideAllOverlays", state.GameLog);
                Assert.Contains("Restart", state.FallbackLog);
            }
            finally
            {
                Directory.Delete(root, recursive: true);
            }
        }

        /// <summary>Загрузка записи очищает слот восстановления и намерение прежней записи
        /// (T112y-b2-b): устаревший слот не восстановил бы позицию прежней записи на новой.</summary>
        [Fact]
        public void LoadRecord_ClearsPendingRestoreAndResume_ForNewRecord()
        {
            var state = InSta(rig =>
            {
                rig.Host.PendingRestoreValue = TimeSpan.FromSeconds(3.5);
                rig.Host.PendingResumeValue = true;
                rig.Loader.LoadRecord("zz");
                return (rig.Host.PendingRestoreValue, rig.Host.PendingResumeValue);
            });
            Assert.Null(state.Item1);
            Assert.False(state.Item2);
        }

        /// <summary>Каноническая фикстура факта (та же, что в факте Х3): нога 71,3 см.</summary>
        private const string CanonicalJson = @"{
  ""formatVersion"": 2,
  ""sequence"": ""zz"",
  ""video"": ""v.mp4"",
  ""fps"": 60,
  ""frameCount"": 1,
  ""legLengthCm"": 71.3,
  ""frames"": [
    { ""t"": 0.0,
      ""bones"": { ""uArmL"": [0,0,1], ""uArmR"": [0,0,1], ""lArmL"": [0,0,1], ""lArmR"": [0,0,1], ""thighL"": [0,1,0], ""thighR"": [0,1,0], ""shinL"": [0,1,0], ""shinR"": [0,1,0] },
      ""torso"": { ""lean"": 0.0, ""turn"": 0.0, ""roll"": 0, ""basis"": [1,0,0, 0,1,0, 0,0,1] }, ""head"": { ""tilt"": 0.0 },
      ""root"": { ""forward"": 0.0, ""side"": 0.0, ""height"": 0.9, ""heading"": 0.0 } }
  ]
}";

        /// <summary>Сброс и сдвиг пола призраков при чтении записи (ревью T112s-c7): загрузчик
        /// зовёт ResetFrame у призрака и SetGroundShift у призрака и обеих зон со сдвигом
        /// эталона фикстуры. Записывающие заглушки GhostStub/ZoneGhost*Stub; носители Media
        /// остаются в поверхности окна (задача c6a) — на сбойной среде тест падает вместе с
        /// классом на создании MediaElement, на здоровой машине зелёный.</summary>
        [Fact]
        public void LoadRecord_ResetsGhost_AndAppliesGroundShift_ToZoneGhosts()
        {
            var root = Path.Combine(Path.GetTempPath(), "record-card-loader-ghost-" + Guid.NewGuid().ToString("N"));
            var dir = Path.Combine(root, "data", "derived", "trial");
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir, "zz.canonical.json"), CanonicalJson);
            try
            {
                var host = InSta(rig =>
                {
                    rig.Host.RepoRootValue = root;
                    rig.Loader.LoadRecord("zz");
                    return rig.Host;
                });
                Assert.Equal(1, host.GhostStub.ResetFrameCalls); // сброс кадра призрака (RecordCardLoader.ResetPreviousRecord)
                Assert.NotEqual(0, host.GhostStub.LastGroundShift, 10); // сдвиг пола фикстуры отличим от нуля
                Assert.Equal(1, host.ZoneGhostLeftStub.SetGroundShiftCalls); // та же поправка зонам (T107e)
                Assert.Equal(1, host.ZoneGhostRightStub.SetGroundShiftCalls);
            }
            finally
            {
                Directory.Delete(root, recursive: true);
            }
        }

        [Fact]
        public void LoadRecord_MissingCanonical_TrackStaysNull_VideoNotFoundStatus()
        {
            var state = InSta(rig =>
            {
                rig.Loader.LoadRecord("zz");
                return (rig.Host.TrackValue, rig.Host.StatusBlock.Text, rig.Attempt.Log.ToArray());
            });
            Assert.Null(state.Item1);
            Assert.StartsWith("Видео ? не найдено в data/aist/video", state.Item2);
            Assert.DoesNotContain("SetAttemptTrack", state.Item3); // эталон не загрузился: оценщик и длины не создаются (К2, T112a4-a)
        }

        [Fact]
        public void LoadRecord_NoVideoNoMusic_DefaultCamera_AndNoMusicOpened()
        {
            var state = InSta(rig =>
            {
                rig.Loader.LoadRecord("zz");
                return (rig.Host.CurrentCameraValue, rig.Host.StatusBlock.Text,
                    rig.Host.CurrentMusicFileValue, rig.Media.Log.ToArray());
            });
            Assert.Equal("c01", state.Item1);
            Assert.Contains("призраки идут по реальным часам", state.Item2);
            Assert.Null(state.Item3);
            Assert.DoesNotContain(state.Item4, e => e.StartsWith("EnsureMusicOpenedAsync"));
        }

        [Fact]
        public void LoadRecord_NoVideo_WithMusic_OpensMusicFile()
        {
            var musicPath = Path.Combine(Path.GetTempPath(), "record-card-split-music-mLO5.wav");
            var state = InSta(rig =>
            {
                rig.Media.MusicResult = seq => musicPath;
                rig.Loader.LoadRecord("zz");
                return (rig.Host.CurrentMusicFileValue, rig.Host.StatusBlock.Text,
                    rig.Media.Log.ToArray(), rig.Host.MediaValue.Calls.ToArray());
            });
            Assert.Equal(musicPath, state.Item1);
            Assert.Contains("музыка идёт файлом", state.Item2);
            Assert.Contains("EnsureMusicOpenedAsync 1", state.Item3);
            Assert.Contains("Open " + musicPath, state.Item4); // источник открыт операцией вида (T112s-c6a)
            Assert.Contains("Play", state.Item4); // воспроизведение запущено операцией вида (T112s-c6a)
        }

        [Fact]
        public void LoadRecord_SetsGameTrackTitle_FromName()
        {
            var gameLog = InSta(rig =>
            {
                rig.Loader.LoadRecord("abc");
                return rig.Game.Log.ToArray();
            });
            Assert.Contains("SetTrack abc", gameLog);
        }

        [Fact]
        public void LoadRecord_SendsEmptyUserFrame_ToGameView()
        {
            // после загрузки записи игровой экран получает пустой кадр человека (S135, T109ze-a2):
            // канал фичи попытки убирает фигуру и из второй сцены
            var gameLog = InSta(rig =>
            {
                rig.Loader.LoadRecord("zz");
                return rig.Game.Log.ToArray();
            });
            Assert.Contains("SetGhostUser кадр пуст, отклонения пусты", gameLog); // точные пустые аргументы вызова (T109ze-a4)
        }
    }
}
