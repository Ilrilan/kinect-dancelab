// T112z-e3-a: новые тексты экранов до игры по замечаниям критиков (ux-profiles 2 и 4,
// ux-login 2, 3, 5 и 7): неразрывный пробел перед «%», подсказка на «Историях» и
// «Что потренировать» в две строки, подсказка «Мерок» без слова про кнопку, пояснение
// известного профиля и перезаписи мерок, слово про голос, заголовок входа вдвоём.
// Новый файл задачи (правило параллельных задач). Без окна и без STA — чистые функции.

using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class PreGameTextsT112ze3Tests
    {
        /// <summary>Проценты карточек истории: пробел перед «%» неразрывный (ux-profiles 4).</summary>
        [Fact]
        public void Pct_KeepsPercentWithNumber()
        {
            Assert.Equal("72\u00A0%", HistoryTexts.Pct(0.72));
            Assert.Equal("100\u00A0%", HistoryTexts.Pct(1.0));
        }

        /// <summary>«Истории» и «Что потренировать»: подпись и подсказка ввода в двух строках (ux-profiles 2).</summary>
        [Fact]
        public void HistoryAndNextUp_CaptionAndHintOnTwoLines()
        {
            Assert.Equal("Попыток 22\n" + GestureHints.HintTextFor(PreGameScreen.History, ConfirmMethods.All),
                StatusTexts.Resolve("Попыток 22", PreGameScreen.History, SceneSetupStep.Diagonal, true, ConfirmMethods.All));
            Assert.Equal("совет модели\n" + GestureHints.HintTextFor(PreGameScreen.NextUp, ConfirmMethods.All),
                StatusTexts.Resolve("совет модели", PreGameScreen.NextUp, SceneSetupStep.Diagonal, true, ConfirmMethods.All));
        }

        /// <summary>«Мерки»: слова про кнопку и кивок нет, остаётся покачивание (ux-profiles 2, S147).</summary>
        [Fact]
        public void MeasuresHint_ShakeOnly()
        {
            Assert.Equal("Покачивание: нет и назад",
                StatusTexts.Resolve(string.Empty, PreGameScreen.Measures, SceneSetupStep.Diagonal, true, ConfirmMethods.All));
            Assert.Equal(string.Empty,
                StatusTexts.Resolve(string.Empty, PreGameScreen.Measures, SceneSetupStep.Diagonal, true,
                    new ConfirmMethods { Nod = true, Shake = false, SideArm = true, Foot = true, CursorHold = true }));
        }

        /// <summary>Пояснения входа: известный профиль (ux-login 3) и перезапись мерок (ux-login 2).</summary>
        [Fact]
        public void LoginNotes_KnownProfileAndRemeasure()
        {
            Assert.Equal("Вход выполнится сам. Кивок по «Это я»: да", LoginBlockUpdater.KnownNote);
            Assert.Equal("Повторите движение за призраком", LoginBlockUpdater.RemeasureNote);
        }

        /// <summary>Слово про голос в строке подсказок: есть на экранах, где голос слушает
        /// (S84), нет в главном меню и на обучении (ux-login 7).</summary>
        [Fact]
        public void HintLine_NamesVoiceWhereVoiceListens()
        {
            Assert.Contains("Голос: назовите команду", GestureHints.GestureHintBand);
            Assert.Contains("Голос: назовите команду", GestureHints.GestureHintFinal);
            Assert.Contains("Голос: назовите команду",
                GestureHints.HintTextFor(PreGameScreen.History, ConfirmMethods.All));
            Assert.DoesNotContain("Голос", GestureHints.GestureHintMenu);
            Assert.DoesNotContain("Голос", GestureHints.HintTextFor(PreGameScreen.Menu, ConfirmMethods.All));
            Assert.DoesNotContain("Голос", GestureHints.HintTextFor(PreGameScreen.Tutorial, ConfirmMethods.All));
        }

        /// <summary>Заголовок входа вдвоём: пробел перед «оба» неразрывный (ux-login 5);
        /// после счёта обоих мест заголовок итоговый по фазе.</summary>
        [Fact]
        public void DuoHeading_NonBreakingWordAndFinalByPhase()
        {
            Assert.Equal("Вход вдвоём: повторяйте за призраком\u00A0оба", DuoLoginText.DuoHeading);
            Assert.Equal(DuoLoginText.DuoHeading,
                DuoLoginText.DuoFinalHeading(false, RitualPhase.Settle, false, RitualPhase.ArmsOut));
            Assert.Equal("Счёт окончен",
                DuoLoginText.DuoFinalHeading(true, RitualPhase.Done, true, RitualPhase.Done));
            Assert.Equal("Не получилось, повторим",
                DuoLoginText.DuoFinalHeading(true, RitualPhase.TimedOut, true, RitualPhase.Done));
        }
    }
}
