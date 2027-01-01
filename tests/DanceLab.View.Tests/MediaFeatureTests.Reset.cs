// T112s-c3 (+ правки по ревью): безоконная проверка операции сброса носителей при загрузке записи
// (правило 10 эталона) в двух телах, на заглушках вида StubCarrierView (T112s-c6d). Одно тело
// ловит Stop и Close носителя второго вида по журналу заглушки, второе — снятие источника
// (Open null) и поля состояния на чистом листе. Окно не создаётся.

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
        /// <summary>Тело с часами: Stop и Close вызваны — оба сбрасывают Clock; по журналу
        /// заглушки носителя второго вида (T112s-c6d).</summary>
        [Fact]
        public void ResetForNewRecord_WithClockOnSecondCarrier_ResetsItByStopAndClose()
        {
            Run((feature, _, host, _) =>
            {
                host.OptsValue = new Options();
                host.Media2OkValue = true;

                feature.ResetForNewRecord();

                Assert.Contains("Stop", host.Media2Value.Calls); // Stop и Close вызваны (совместно сбрасывают Clock)
                Assert.Contains("Close", host.Media2Value.Calls);
            });
        }

        /// <summary>Тело с источником и полями: источник снят, флаги и слот прежней записи на
        /// чистом листе, поколение сдвинуто, звук скорости снят.</summary>
        [Fact]
        public void ResetForNewRecord_ClearsCarrierState_AndRemovesSecondCarrierSource()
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
                host.Media2Value.SourceValue = new Uri("file:///second.mp4"); // источник прежнего вида: снятие может упасть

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
