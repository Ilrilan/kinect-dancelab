// T112s-c3: безоконная проверка операции сброса носителей при загрузке записи (правило 10
// эталона): MediaFeature.ResetForNewRecord на заглушке окна — флаги носителей и слот
// восстановления прежней записи на чистом листе, носитель второго вида остановлен, закрыт
// и без источника, звук скорости снят. У реального MediaElement без окна Stop и Close дают
// один наблюдаемый эффект — сброс Clock; он и проверяется, источник снимается отдельно.
// Окно не создаётся, STA-поток тот же, что у соседних проверок фичи носителей.

using System;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Сброс носителей при загрузке записи (T112s-c3): прямая проверка операции
    /// владельца MediaFeature.ResetForNewRecord на заглушке носителя.</summary>
    public partial class MediaFeatureTests
    {
        [Fact]
        public void ResetForNewRecord_ClearsCarrierState_StopsAndClosesSecondCarrier()
        {
            Run((feature, _, host, _) =>
            {
                // состояние прежней записи: всё ненулевое
                host.OptsValue = new Options();
                host.MediaOkValue = true;
                host.VideoOkValue = true;
                host.Media2OkValue = true;
                host.MusicEndedValue = true;
                host.CurrentMusicFileValue = "old.mp3";
                host.MediaGenerationValue = 5;
                host.PendingRestoreValue = TimeSpan.FromSeconds(3);
                host.PendingResumeValue = true;
                host.SpeedSoundFileValue = "speed.wav"; // звук скорости прежней записи снят операцией (T106b)
                host.Media2Value.Clock = (MediaClock)new MediaTimeline(new Uri("file:///second.mp4")).CreateClock(false); // часы носителя: Stop и Close сбрасывают их

                feature.ResetForNewRecord();

                Assert.Null(host.Media2Value.Clock); // Stop и Close вызваны (без окна это их наблюдаемый эффект)
                Assert.Null(host.Media2Value.Source); // источник носителя снят
                Assert.False(host.MediaOkValue);
                Assert.False(host.VideoOkValue);
                Assert.False(host.Media2OkValue);
                Assert.False(host.MusicEndedValue);
                Assert.Null(host.CurrentMusicFileValue);
                Assert.Equal(6, host.MediaGenerationValue);
                Assert.Null(host.PendingRestoreValue);
                Assert.False(host.PendingResumeValue);
                Assert.Null(host.SpeedSoundFileValue); // звук скорости снят
            });
        }
    }
}
