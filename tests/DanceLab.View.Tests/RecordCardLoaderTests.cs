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
            var state = InSta(rig =>
            {
                rig.Host.MediaOkValue = true;
                rig.Host.Media2OkValue = true;
                rig.Host.VideoOkValue = true;
                rig.Host.MusicEndedValue = true;
                rig.Host.AttemptOpenValue = true;
                rig.Host.CoverageSumValue = 5;
                rig.Host.CoverageCountValue = 3;
                rig.Host.LastScoredTValue = 0.5;
                rig.Host.MediaGenerationValue = 2;
                rig.Host.CurrentMusicFileValue = "old";
                rig.Loader.LoadRecord("zz");
                return (rig.Host.Media2Value.Source, rig.Host, rig.Attempt.Log.ToArray(),
                    rig.Media.Log.ToArray(), rig.Views.Log.ToArray(), rig.Game.Log.ToArray(),
                    rig.Host.Fallback.Log.ToArray());
            });
            var host = state.Item2;
            Assert.Null(state.Item1);
            Assert.False(host.MediaOkValue);
            Assert.False(host.Media2OkValue);
            Assert.False(host.VideoOkValue);
            Assert.False(host.MusicEndedValue);
            Assert.False(host.AttemptOpenValue);
            Assert.Equal(0, host.CoverageSumValue);
            Assert.Equal(0, host.CoverageCountValue);
            Assert.True(double.IsNaN(host.LastScoredTValue));
            Assert.Equal(3, host.MediaGenerationValue);
            Assert.Null(host.CurrentMusicFileValue);
            Assert.Contains("ResetForNewRecord", state.Item3);
            Assert.Contains("RestartFromZero", state.Item3);
            Assert.Contains("HideFinalOverlay", state.Item3);
            Assert.Contains("RecomputeStopPoseIntervals", state.Item3);
            Assert.Contains("UpdatePlayButton", state.Item3);
            Assert.Contains("RemoveSpeedSound", state.Item4);
            Assert.Contains("ApplyVideoLayout", state.Item4);
            Assert.Contains("ApplySpeedSound", state.Item4);
            Assert.Contains("ApplySecondViewSource", state.Item5);
            Assert.Contains("PopulateAngles null", state.Item5);
            Assert.Contains("HideAllOverlays", state.Item6);
            Assert.Contains("Restart", state.Item7);
        }

        [Fact]
        public void LoadRecord_MissingCanonical_TrackStaysNull_VideoNotFoundStatus()
        {
            var state = InSta(rig =>
            {
                rig.Loader.LoadRecord("zz");
                return (rig.Host.TrackValue, rig.Host.StatusBlock.Text);
            });
            Assert.Null(state.Item1);
            Assert.StartsWith("Видео ? не найдено в data/aist/video", state.Item2);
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
                    rig.Media.Log.ToArray(), rig.Host.MediaValue.Source);
            });
            Assert.Equal(musicPath, state.Item1);
            Assert.Contains("музыка идёт файлом", state.Item2);
            Assert.Contains("EnsureMusicOpenedAsync 1", state.Item3);
            Assert.NotNull(state.Item4);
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
