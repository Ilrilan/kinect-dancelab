// RecordCardStartTests.cs — поверхность сущности «старт попытки и предложение показа»
// (T111f8sl3): действия строк «Старта» OfferPreview и StartRecord и условие строки
// PreviewOfferWanted переехали из RecordCardFeature.cs слово в слово, поведение не меняется;
// путь вне таблицы StartFromCard снят (T111f4k3b): строки зовут два действия, условие
// строки проверяется отдельно. Фича с подставными поверхностями: запись грузится колбэком
// (журнал Loaded), окно и чужие фичи — заглушки SplitHost/SplitAttempt/SplitHistory/
// SplitLogin/SplitView (RecordCardStartTests.Fakes.cs); STA, как в RecordCardFeatureTests.

using System;
using System.Collections.Generic;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class RecordCardStartTests
    {
        /// <summary>Стенд: заглушки окна и чужих фич, сущность старта над ними.</summary>
        private sealed class Rig
        {
            public readonly SplitView View = new SplitView();
            public readonly SplitHost Host = new SplitHost();
            public readonly SplitAttempt Attempt = new SplitAttempt();
            public readonly SplitHistory History = new SplitHistory();
            public readonly SplitLogin Login = new SplitLogin();
            public readonly List<string> Loaded = new List<string>();
            public readonly RecordCardStart Start;

            public Rig()
            {
                Start = new RecordCardStart(Host, View, () => Attempt, () => History, () => Login,
                    seq => Loaded.Add(seq));
            }
        }

        private static T InSta<T>(Func<Rig, T> action)
        {
            T result = default!;
            StaRunner.Run(() => { result = action(new Rig()); });
            return result;
        }

        private static AttemptRecord RowWithSeq(string seq)
        {
            return new AttemptRecord(DateTime.UtcNow, seq, "LO", "basic", "mLO5", "title",
                total01: 0.5, errors: 0, coverage01: 0.5, sec: 10, speed: 1.0, done: true);
        }

        /// <summary>Действия строк «Старта» на пустой карточке (T111f4h): запись не грузится,
        /// ничего не открывается — «окно осталось».</summary>
        [Fact]
        public void RowActions_EmptyCardSeq_DoNothing()
        {
            var state = InSta(rig =>
            {
                rig.Start.OfferPreview(); // действие строки «Старт» под условием предложения
                rig.Start.StartRecord(); // действие строк «Старта» без условия
                return (rig.View.Log.ToArray(), rig.Attempt.Log.ToArray(), rig.Loaded.ToArray(),
                    rig.Login.Log.ToArray());
            });
            Assert.Empty(state.Item1);
            Assert.Empty(state.Item2);
            Assert.Empty(state.Item3);
            Assert.Empty(state.Item4);
        }

        /// <summary>Строка «Старт» под условием предложения (T111f4k3b): когда предложение
        /// показа нужно, строка зовёт OfferPreview — экран предложения и запись карточки.</summary>
        [Fact]
        public void OfferPreview_FirstRun_OpensPreviewOffer_AndLoadsRecord()
        {
            var state = InSta(rig =>
            {
                rig.Host.CardSeqValue = "mLO5";
                rig.Start.OfferPreview();
                return (rig.View.Log.ToArray(), rig.Attempt.Log.ToArray(), rig.Loaded.ToArray(),
                    rig.Host.PreviewOfferShownSeqValue, rig.Host.OptsValue.Seq);
            });
            Assert.Contains("Show PreviewOffer", state.Item1);
            Assert.DoesNotContain("StartAttempt", state.Item2);
            Assert.Contains("UpdatePlayButton", state.Item2);
            Assert.Equal(new[] { "mLO5" }, state.Item3);
            Assert.Equal("mLO5", state.Item4);
            Assert.Equal("mLO5", state.Item5);
        }

        /// <summary>Строка «Старт» без условия (T111f4k3b): когда предложения больше нет,
        /// строка зовёт StartRecord — попытка из окна.</summary>
        [Fact]
        public void StartRecord_AfterOfferShown_StartsAttempt()
        {
            var state = InSta(rig =>
            {
                rig.Host.CardSeqValue = "mLO5";
                rig.Host.PreviewOfferShownSeqValue = "mLO5";
                rig.Start.StartRecord();
                return (rig.View.Log.ToArray(), rig.Attempt.Log.ToArray(), rig.Login.Log.ToArray());
            });
            Assert.DoesNotContain("Show PreviewOffer", state.Item1);
            Assert.Contains("StartAttempt", state.Item2);
            Assert.Contains("ShowPreGame False", state.Item3);
        }

        /// <summary>Условие строки «Старта» (T111f4k3b, отдельно от действий): строка
        /// попытки с этой записью в истории — предложение не нужно.</summary>
        [Fact]
        public void PreviewOfferWanted_HistoryHasRowWithSeq_False()
        {
            var wanted = InSta(rig =>
            {
                rig.Host.CardSeqValue = "mLO5";
                rig.Host.HistoryValue = new[] { RowWithSeq("mLO5") };
                return rig.Start.PreviewOfferWanted("mLO5");
            });
            Assert.False(wanted);
        }

        /// <summary>OfferPreview ставит носитель на паузу и держит попытку (S106, T109o2).</summary>
        [Fact]
        public void OfferPreview_PausesRunningCarrier_AndHoldsAttempt()
        {
            var state = InSta(rig =>
            {
                rig.Host.CardSeqValue = "mLO5";
                rig.Host.MediaOkValue = true;
                rig.Start.OfferPreview();
                return (rig.Attempt.Log.ToArray(), rig.Attempt.PausedState, rig.View.Log.ToArray());
            });
            Assert.Contains("Hold", state.Item1);
            Assert.True(state.Item2);
            Assert.Contains("Show PreviewOffer", state.Item3);
        }

        [Fact]
        public void PreviewOfferWanted_Duo_PlayersWithoutRows_True()
        {
            var wanted = InSta(rig =>
            {
                rig.Host.DuoAttemptOnValue = true;
                rig.Host.DuoPlayersValue = new IRecordCardDuoRun[]
                {
                    new SplitDuoRun { ProfileId = "p1" },
                    new SplitDuoRun { ProfileId = "p2" },
                };
                return rig.Start.PreviewOfferWanted("mLO5");
            });
            Assert.True(wanted);
        }

        [Fact]
        public void PreviewOfferWanted_AlreadyShown_False()
        {
            var wanted = InSta(rig =>
            {
                rig.Host.PreviewOfferShownSeqValue = "mLO5";
                return rig.Start.PreviewOfferWanted("mLO5");
            });
            Assert.False(wanted);
        }
    }
}
