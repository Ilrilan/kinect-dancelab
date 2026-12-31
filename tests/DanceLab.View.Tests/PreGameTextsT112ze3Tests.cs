// T112z-e3-a: новые тексты экранов до игры по замечаниям критиков (ux-profiles 2 и 4,
// ux-login 2, 3, 5 и 7): неразрывный пробел перед «%», строка состояния на «Историях» и
// «Что потренировать» одной строкой (довесок T112z-e3-a-b: двух строк не помещается),
// подсказка «Мерок» без слова про кнопку, пояснение известного профиля и перезаписи
// мерок, слово про голос, заголовок входа вдвоём.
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

        /// <summary>«Истории» и «Что потренировать»: сообщение строки возвращается как есть,
        /// подсказка жестов показывается только при пустой строке (T112z-e3-a-b: двух строк
        /// в строке состояния нет — строка рамки рассчитана на одну строку текста).</summary>
        [Fact]
        public void HistoryAndNextUp_MessageStaysSingleLine()
        {
            Assert.Equal("Попыток 22",
                StatusTexts.Resolve("Попыток 22", PreGameScreen.History, SceneSetupStep.Diagonal, true, ConfirmMethods.All));
            Assert.Equal("совет модели",
                StatusTexts.Resolve("совет модели", PreGameScreen.NextUp, SceneSetupStep.Diagonal, true, ConfirmMethods.All));
            Assert.Equal(GestureHints.HintTextFor(PreGameScreen.History, ConfirmMethods.All),
                StatusTexts.Resolve(string.Empty, PreGameScreen.History, SceneSetupStep.Diagonal, true, ConfirmMethods.All));
        }

        /// <summary>Шаг места полной настройки: слова про руку со словом про голос —
        /// микрофон на шаге места слушает (S84, T112z-e3-a-b).</summary>
        [Fact]
        public void SceneSetupPlace_HintNamesVoice()
        {
            Assert.Equal("Рука: наведите на кнопку · Голос: назовите команду",
                StatusTexts.Resolve(string.Empty, PreGameScreen.SceneSetup, SceneSetupStep.Place, true, ConfirmMethods.All));
        }

        /// <summary>«Мерки»: слова про кнопку и кивок нет, остаётся покачивание; голос на
        /// «Мерках» слушает (S84) — слово про голос в обеих ветках (ux-profiles 2, S147,
        /// T112z-e3-c-b); покачивание выключено — строка из одного слова про голос.</summary>
        [Fact]
        public void MeasuresHint_ShakeOnly()
        {
            Assert.Equal("Покачивание: нет и назад · Голос: назовите команду",
                StatusTexts.Resolve(string.Empty, PreGameScreen.Measures, SceneSetupStep.Diagonal, true, ConfirmMethods.All));
            Assert.Equal("Голос: назовите команду",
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
