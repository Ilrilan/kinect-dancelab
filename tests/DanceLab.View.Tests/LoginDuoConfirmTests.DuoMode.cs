using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Profiles;
using DanceLab.Core.Settings;
using DanceLab.Player;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class LoginDuoConfirmTests
    {
        /// <summary>Кнопки с таким текстом содержимого в поддереве (строка или TextBlock).</summary>
        private static List<Button> ButtonsOf(DependencyObject node, string text)
        {
            var found = new List<Button>();
            foreach (var element in Descendants(node))
            {
                if (element is Button button && ContentText(button) == text)
                {
                    found.Add(button);
                }
            }

            return found;
        }

        /// <summary>Виден ли элемент по свойству Visibility вдоль предков до корня: у элемента
        /// без показанного окна IsVisible может быть ложью (правило LayoutFitsTests).</summary>
        private static bool VisibleAlongTree(DependencyObject node, DependencyObject root)
        {
            while (true)
            {
                if (node is FrameworkElement element && element.Visibility != Visibility.Visible)
                {
                    return false;
                }

                if (ReferenceEquals(node, root))
                {
                    return true;
                }

                DependencyObject? parent = VisualTreeHelper.GetParent(node);
                if (parent == null)
                {
                    parent = LogicalTreeHelper.GetParent(node);
                }

                if (parent == null)
                {
                    return false;
                }

                node = parent;
            }
        }

        /// <summary>В режиме вдвоём (T110z1) кнопки вопроса в ряд кнопок одиночного входа
        /// не попадают.</summary>
        [Fact]
        public void DuoMode_QuestionButtonsNotInSoloRow()
        {
            bool duoMode = false;
            Button? confirm = null, decline = null;
            var visibleQuestionButtons = -1;
            LoginBuild.Build(chrome =>
            {
                chrome.SetDuoConfirmOffer(true); // вопрос показан на одиночном входе
                chrome.SetLoginDuo(true); // вход переключён вдвоём: вопрос не рисуется (T110z1)
            }, (chrome, chromeRoot) =>
            {
                duoMode = chrome.LoginDuoMode;
                confirm = chrome.LoginDuoConfirmButton;
                decline = chrome.LoginDuoDeclineButton;
                visibleQuestionButtons =
                    ButtonsOf(chromeRoot, "Да, вдвоём").Count(b => VisibleAlongTree(b, chromeRoot))
                    + ButtonsOf(chromeRoot, "Нет, один").Count(b => VisibleAlongTree(b, chromeRoot));
            });

            Assert.True(duoMode, "режим входа вдвоём не включён");
            Assert.Null(confirm);
            Assert.Null(decline);
            Assert.Equal(0, visibleQuestionButtons);
        }
    }
}
