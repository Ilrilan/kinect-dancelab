// Группа «Start» файла RecordCardFeatureTests.cs (разборка T111f8u21):
// сценарий исходного файла — см. шапку RecordCardFeatureTests.Helpers.cs.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using System.Windows.Controls;
using DanceLab.Core.Canonical;
using DanceLab.Core.Profiles;
using DanceLab.Core.Flow;
using DanceLab.View;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class RecordCardFeatureTests
    {
        /// <summary>Строка «Старт» под условием предложения (T111f4k3b): когда предложение
        /// показа нужно, строка зовёт OfferPreview — экран предложения, попытка не стартует.</summary>
        [Fact]
        public void OfferPreview_FirstStart_ShowsPreviewOffer_AndRecordsIt()
        {
            var (viewLog, gameLog, optsSeq, attemptLog, mediaLog, viewsLog, loginLog) = InSta((feature, view, game, host, attempt, media, history, views, login) =>
            {
                host.CatalogValue.Add(Entry("gLO_sBM_cAll_d04_mLO5_ch02", "LO", false, "5"));
                host.MediaOkValue = true; // носитель открыт до загрузки: сброс носителей фичи Media (T112s-c3) закрывает его, и предложение показа паузу не ставит
                feature.OpenRecord("gLO_sBM_cAll_d04_mLO5_ch02");
                host.Log.Clear();
                view.Log.Clear();
                game.Log.Clear();
                attempt.Log.Clear();
                media.Log.Clear();
                views.Log.Clear();
                login.Log.Clear();
                feature.OfferPreview();
                return (view.Log.ToArray(), game.Log.ToArray(), host.OptsValue.Seq, attempt.Log.ToArray(), media.Log.ToArray(), views.Log.ToArray(), login.Log.ToArray());
            });
            // предложение показа (S106, T109o2): история пуста — запись ещё не протанцована
            Assert.Contains("Show PreviewOffer", viewLog);
            Assert.DoesNotContain("StartAttempt", attemptLog); // «Старт» попытки — поверхность хода танца (T111f5b3-2)
            Assert.DoesNotContain("ShowPreGame False", loginLog); // показ — поверхность входа (T111f5b3-2)
            Assert.Contains("UpdatePlayButton", attemptLog); // кнопка «Плей/Пауза» — поверхность хода танца, прежнее место (T111f3-lite)
            // «Старт» карточки грузит запись карточки (S66): opts.Seq = cardSeq
            Assert.Equal("gLO_sBM_cAll_d04_mLO5_ch02", optsSeq);
            Assert.Contains("SetTrack LO · базовый · mLO5", gameLog); // заголовок в отладке по имени (S52)
            Assert.Contains("RemoveSpeedSound", mediaLog); // запись сменилась: второй элемент закрыт (T106b, поверхность носителей)
            Assert.Contains("RestartFromZero", attemptLog); // рестарт с нуля — поверхность хода танца
            Assert.Contains(viewsLog, c => c.StartsWith("PopulateAngles")); // ряд ракурсов — поверхность ракурсов
            // команды хода на прежнем месте (T111f3-lite): загрузка записи — ResetForNewRecord;
            // в ветке предложения показа Hold не звенит: LoadRecord закрыл носитель (mediaOk=false,
            // MediaOpened асинхронный и в тесте не приходит) — как и в прежнем коде окна
            Assert.Contains("ResetForNewRecord", attemptLog);
            Assert.DoesNotContain("Hold", attemptLog);
        }

        /// <summary>Два действия строк «Старта» (T111f4k3b): первый «Старт» — строка под
        /// условием зовёт OfferPreview (предложение показа), второй — строка без условия
        /// зовёт StartRecord (предложения больше нет).</summary>
        [Fact]
        public void StartRecord_SecondStart_GoesToAttempt_NotPreviewAgain()
        {
            var (viewLog, attemptLog, loginLog) = InSta((feature, view, game, host, attempt, media, history, views, login) =>
            {
                host.CatalogValue.Add(Entry("gLO_sBM_cAll_d04_mLO5_ch02", "LO", false, "5"));
                feature.OpenRecord("gLO_sBM_cAll_d04_mLO5_ch02");
                feature.OfferPreview(); // первый «Старт» — предложение показа
                attempt.Log.Clear();
                login.Log.Clear();
                view.Log.Clear();
                feature.StartRecord(); // второй — предложения больше нет
                return (view.Log.ToArray(), attempt.Log.ToArray(), login.Log.ToArray());
            });
            Assert.DoesNotContain("Show PreviewOffer", viewLog); // один раз на запись за запуск окна (S106)
            Assert.Contains("ShowPreGame False", loginLog); // показ — поверхность входа (T111f5b3-2)
            Assert.Contains("StartAttempt", attemptLog); // старт попытки — поверхность хода танца (T111f5b3-2)
        }
    }
}
