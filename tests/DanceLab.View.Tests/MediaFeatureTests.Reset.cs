// T112s-c3 (+ правка по ревью): безоконная проверка операции сброса носителей при загрузке записи
// (правило 10 эталона): MediaFeature.ResetForNewRecord на заглушке окна — флаги носителей и слот
// восстановления прежней записи на чистом листе, носитель второго вида остановлен, закрыт и без
// источника, звук скорости снят. Источник в предсостоянии задан, чтобы проверка снятия могла
// падать; Stop и Close у реального MediaElement без окна по отдельности не наблюдаемы (Clock
// с Source взаимоисключаются), операция проверяется по состоянию после вызова. Окно не создаётся.

using System;
using System.Windows.Controls;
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
                host.SpeedSoundFileValue = "speed.wav"; // непустое: иначе снятие звука скорости выйдет рано (SpeedSoundController.cs:130-136)
                host.Media2Value.Source = new Uri("file:///second.mp4"); // источник прежнего вида: снятие может упасть

                feature.ResetForNewRecord();

                Assert.Null(host.Media2Value.Source); // источник носителя снят (предсостояние ненулевое)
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
