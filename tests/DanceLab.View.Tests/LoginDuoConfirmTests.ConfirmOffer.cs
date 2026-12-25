using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Profiles;
using DanceLab.Core.Settings;
using PlayerTrial;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконная проверка вопроса «Играем вдвоём?» на экране входа (trial-duel-change, T110z1):
    /// экран PreGameChrome строится в корне Grid 1320 на 780 в потоке STA без создания окна,
    /// как в LoginLayoutTests; экран показан до подачи (Show(Login) — единый вход смены экрана,
    /// после него вопрос включается UpdateLoginState'ом). Факты из спеки:
    /// - вопрос включён (SetDuoConfirmOffer(true)): свойство вопроса истина, ответ «да» и «нет»
    ///   заданы (HeadAnswer), в ряду кнопок входа две кнопки «Да, вдвоём» и «Нет, один», цифра
    ///   счёта с подписью скрыты (SetRitualScene со счётом 3 цифру не рисует);
    /// - вопрос выключен (SetDuoConfirmOffer(false)): свойство ложно, ответ головой не задан,
    ///   кнопок вопроса нет;
    /// - в режиме вдвоём (SetLoginDuo(true)) кнопки вопроса в ряд кнопок одиночного входа
    ///   не попадают.
    /// </summary>
    public partial class LoginDuoConfirmTests
    {
        /// <summary>TextBlock с точным текстом в поддереве; текста нет — null.</summary>
        private static TextBlock? TextOf(DependencyObject node, string text)
        {
            foreach (var element in Descendants(node))
            {
                if (element is TextBlock block && block.Text == text)
                {
                    return block;
                }
            }

            return null;
        }

        /// <summary>Вопрос включён (S1, T110z1): свойство вопроса истина, ответ «да» и «нет»
        /// заданы, в ряду кнопок входа две кнопки «Да, вдвоём» и «Нет, один», цифра счёта
        /// с подписью скрыты.</summary>
        [Fact]
        public void ConfirmOfferOn_ShowsQuestionButtons_HidesDigit()
        {
            bool offer = false, hasYes = false, hasNo = false, confirmSeen = false, declineSeen = false;
            string heading = string.Empty, note = string.Empty, confirmText = string.Empty, declineText = string.Empty;
            int rowButtons = -1;
            bool digitHidden = true, captionHidden = true;
            BuildLogin(chrome =>
            {
                chrome.SetRitualScene(new RitualLeader(TuningSettings.DefaultHoldSec).PoseAt(0), null, 3, "Три"); // счёт 3: цифра и подпись
                chrome.SetRitual(new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false),
                    new ProfileMatch(null, 0.0), string.Empty);
                chrome.SetDuoConfirmOffer(true);
            }, (chrome, chromeRoot) =>
            {
                offer = chrome.LoginDuoConfirmOffer;
                heading = chrome.LoginDuoConfirmHeading;
                note = chrome.LoginDuoConfirmNote;
                hasYes = chrome.HeadAnswer.Yes != null;
                hasNo = chrome.HeadAnswer.No != null;
                var confirm = chrome.LoginDuoConfirmButton;
                var decline = chrome.LoginDuoDeclineButton;
                confirmSeen = confirm != null;
                declineSeen = decline != null;
                confirmText = confirm == null ? string.Empty : ContentText(confirm);
                declineText = decline == null ? string.Empty : ContentText(decline);
                rowButtons = (confirm!.Parent as Panel)?.Children.Count ?? -1;
                digitHidden = TextOf(chromeRoot, "3") == null;
                captionHidden = TextOf(chromeRoot, "Три") == null;
            });

            Assert.True(offer, "свойство вопроса ложно при SetDuoConfirmOffer(true)");
            Assert.Equal("В кадре двое. Играем вдвоём?", heading);
            Assert.Equal("Кивните — да, покачайте головой — нет. Поодиношке — пусть второй выйдет из кадра", note);
            Assert.True(hasYes && hasNo, "ответ головой «да» и «нет» не задан");
            Assert.True(confirmSeen && declineSeen, "кнопок вопроса нет");
            Assert.Equal("Да, вдвоём", confirmText);
            Assert.Equal("Нет, один", declineText);
            Assert.Equal(2, rowButtons); // других кнопок входа нет (T110z1)
            Assert.True(digitHidden); // цифра счёта скрыта (T110z1)
            Assert.True(captionHidden); // подпись счёта скрыта (T110z1)
        }

        /// <summary>Вопрос выключен (T110z1): свойство ложно, ответ головой не задан, кнопок
        /// вопроса нет.</summary>
        [Fact]
        public void ConfirmOfferOff_NoQuestion_NoHeadAnswer()
        {
            bool offer = true, hasHead = true;
            Button? confirm = null, decline = null;
            bool questionButtonsInTree = true;
            BuildLogin(chrome =>
            {
                chrome.SetDuoConfirmOffer(true);
                chrome.SetDuoConfirmOffer(false);
            }, (chrome, chromeRoot) =>
            {
                offer = chrome.LoginDuoConfirmOffer;
                hasHead = chrome.HasHeadAnswer;
                confirm = chrome.LoginDuoConfirmButton;
                decline = chrome.LoginDuoDeclineButton;
                questionButtonsInTree = TextOf(chromeRoot, "Да, вдвоём") != null
                    || TextOf(chromeRoot, "Нет, один") != null;
            });

            Assert.False(offer, "свойство вопроса истинно при SetDuoConfirmOffer(false)");
            Assert.False(hasHead, "ответ головой задан без вопроса");
            Assert.Null(confirm);
            Assert.Null(decline);
            Assert.False(questionButtonsInTree, "кнопки вопроса остались на экране");
        }
    }
}
