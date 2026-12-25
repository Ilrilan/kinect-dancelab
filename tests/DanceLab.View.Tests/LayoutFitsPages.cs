using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.Player;
using DanceLab.Core.Flow;
using Xunit;
using static DanceLab.View.Tests.LayoutFitsScreen;

namespace DanceLab.View.Tests
{
    /// <summary>Взаимодействие (T109lt3): листание «Стиля» и рядов карточек кликом кнопки без окна и мыши.</summary>
    internal static class LayoutFitsPages
    {
        // ------------------------------------------------------------------
        // Взаимодействие: листание «Стиля» кликом кнопки ряда 2 (TurnStylesPage
        // у окна закрыт; Click — маршрутизируемое событие, обработчик клика
        // срабатывает без окна и мыши).
        // ------------------------------------------------------------------

        internal static void TurnStylesForward(PreGameChrome chrome, Grid chromeRoot)
        {
            chrome.TurnStylesPage(1); // тот же переворот, что у листания у края (S143, T110y1)
        }

        internal static void TurnStylesForwardTwice(PreGameChrome chrome, Grid chromeRoot)
        {
            chrome.TurnStylesPage(1);
            chrome.TurnStylesPage(1);
        }

        /// <summary>Листание вперёд кликом «›» ряда 2 на профильных экранах: «Кто играет»
        /// (TurnProfilesPage), «История» (TurnHistoryPage), «Что потренировать»
        /// (TurnNextUpPage) — обработчики клика те же, что у окна.</summary>
        /// <summary>Листание ряда карточек («История», «Что потренировать»; рамка T110y3a):
        /// кнопок «›»/«‹» больше нет, страницы ведёт TurnPage — тот же вызов, что листание
        /// у края (S149).</summary>
        internal static void TurnRowForward(PreGameChrome chrome, Grid chromeRoot)
        {
            chrome.TurnPage(1);
        }

        internal static void TurnRowForwardTwice(PreGameChrome chrome, Grid chromeRoot)
        {
            TurnRowForward(chrome, chromeRoot);
            TurnRowForward(chrome, chromeRoot);
        }

        internal static void ClickRowButton(Grid chromeRoot, int row, string glyph, string what)
        {
            var button = FindRowButton(chromeRoot, row, glyph);
            Assert.True(button != null, what + " не найдена на строке " + row + " корневой сетки");
            button!.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        }

        /// <summary>Включённая кнопка ряда с текстом-глифом («‹» или «›») в поддереве строки
        /// корневой сетки: у кнопки листания содержимое — TextBlock с глифом.</summary>
        internal static Button? FindRowButton(Grid chromeRoot, int row, string glyph)
        {
            foreach (var element in Descendants(chromeRoot))
            {
                if (element is Button button && button.IsEnabled
                    && button.Content is TextBlock label && label.Text == glyph
                    && RootRowOf(button, chromeRoot) == row)
                {
                    return button;
                }
            }

            return null;
        }
    }
}
