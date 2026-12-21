// Геометрия рамки с полосой и рядами при смене размера окна (T110y1, T110y2, T110y3a) —
// чистые функции от размеров и элементов (образцы: PauseBandLayout, StripMath). Вынесена
// из PreGameChrome.cs — подвид BandFrame, задача T111f8l, правило о размерах файлов
// (specs/player/trial-architecture.md, «Размеры и размещение»). Полная раскладка строк
// рамки, шапки и поля содержания осталась операцией подвида (ApplyBandFrameMetrics):
// она пишет элементы вида и зовёт геометрию карточки записи.

using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;

namespace PlayerTrial
{
    /// <summary>Геометрия рамки с полосой при смене размера (T111f8l): кнопки полосы по
    /// слотам StripMath.Slots (UpdateBandButtonsGeometry), ряд целей над карточкой записи
    /// (UpdateContentRowGeometry) и ряд карточек (UpdateCardsRowGeometry) по слотам
    /// StripMath.Row, позиция индикатора листания (ApplyPageIndicatorGeometry). Чистые
    /// функции: прежние поля вида — параметры; зовут BandFrame.ApplyBandFrameMetrics и
    /// BandFrame.SetPageIndicator.</summary>
    internal static class BandFrameGeometry
    {
        /// <summary>Геометрия ряда карточек при смене размера окна (T110y3a): те же карточки
        /// по слотам StripMath.Row(5, W, H, cardsRowPaged) заново. Зовёт
        /// ApplyBandFrameMetrics (через UpdateGridMetrics).</summary>
        internal static void UpdateCardsRowGeometry(List<FrameworkElement> cardsRowElements, bool cardsRowPaged,
            double width, double height, Grid bandPanel, Panel contentPanel)
        {
            if (cardsRowElements.Count == 0)
            {
                return;
            }

            if (width <= 0)
            {
                return;
            }

            var slots = StripMath.Row(5, width, height, cardsRowPaged);
            var rowHeight = StripMath.RowHeightFrac * height;
            var topOffset = bandPanel.Visibility == Visibility.Visible ? 0.154 * height : 0.0;
            for (var i = 0; i < cardsRowElements.Count && i < slots.Count; i++)
            {
                var card = cardsRowElements[i];
                if (card == null || !ReferenceEquals(card.Parent, contentPanel))
                {
                    continue; // карточка чужого экрана: список обновит её PlaceCardsRow
                }

                card.Width = slots[i].Width;
                card.Height = rowHeight;
                card.Margin = new Thickness(slots[i].X, StripMath.RowTopFrac * height - topOffset, 0, 0);
            }
        }

        /// <summary>Геометрия кнопок полосы от размеров площади (T110y1): слоты StripMath.Slots,
        /// ширина, высота, отступ слева и шрифт 0,028 H; зовут UpdateGridMetrics при смене размера.</summary>
        internal static void UpdateBandButtonsGeometry(IReadOnlyList<Button> bandButtons, bool bandPaged, double width, double height)
        {
            if (bandButtons.Count == 0 || height <= 0 || width <= 0)
            {
                return;
            }

            var slots = StripMath.Slots(bandButtons.Count, width, height, bandPaged);
            var font = 0.028 * height;
            for (var i = 0; i < bandButtons.Count && i < slots.Count; i++)
            {
                var button = bandButtons[i];
                button.Width = slots[i].Width;
                button.Height = StripMath.BandHeightFrac * height;
                button.HorizontalAlignment = HorizontalAlignment.Left;
                button.VerticalAlignment = VerticalAlignment.Top;
                button.Margin = new Thickness(slots[i].X, 0, 0, 0);
                if (button.Content is TextBlock label)
                {
                    label.FontSize = font;
                }
            }
        }

        /// <summary>Геометрия ряда содержания при смене размера окна (T110y2): те же элементы
        /// по слотам заново; порядок элементов в contentRowElements — порядок contentRowItems.
        /// Зовёт ApplyBandFrameMetrics (через UpdateGridMetrics).</summary>
        internal static void UpdateContentRowGeometry(List<FrameworkElement?> contentRowElements, double width, double height)
        {
            if (contentRowElements.Count == 0)
            {
                return;
            }

            if (width <= 0)
            {
                return;
            }

            var slots = StripMath.Row(5, width, height, false);
            var buttonHeight = StripMath.BandHeightFrac * height;
            // тот же ряд, что поставил PlaceContentRowItems: центр кнопок на 0,125 ниже
            // верха зоны (верх зоны 0,295 H — верх ряда карточек по «Считалке»)
            var rowCenter = (StripMath.RowTopFrac + 0.125 - 0.154) * height;
            var font = 0.028 * height;
            for (var i = 0; i < contentRowElements.Count && i < slots.Count; i++)
            {
                var element = contentRowElements[i];
                if (element == null)
                {
                    continue; // пустой слот ряда
                }

                var slot = slots[i];
                element.Width = slot.Width;
                element.Height = buttonHeight;
                element.Margin = new Thickness(slot.X, rowCenter - buttonHeight / 2.0, 0, 0);
                if (element is TextBlock label)
                {
                    label.FontSize = font;
                }
                else if (element is Button button && button.Content is TextBlock text)
                {
                    text.FontSize = font;
                }
            }
        }

        /// <summary>Геометрия индикатора листания (T110y1, S149; T110y3a): размеры и позицию
        /// ведёт PageIndicator.Layout по правилу T110y1b; на «Записях», «Истории» и «Что
        /// потренировать» кольца стоят в боковых полях ряда карточек (поле ряда с листанием
        /// 0,113 H) по центру вертикали ряда — холст индикатора стоит в строке полосы, поэтому
        /// центр считается от верха полосы; на прочих листаемых экранах боковое поле — как его
        /// поставил SetBand первому слоту (0,113 H по «Считалке»), полосы нет — 0,113 H, и
        /// центр полосы по вертикали.</summary>
        internal static void ApplyPageIndicatorGeometry(PageIndicator pageIndicator, IReadOnlyList<Button> bandButtons,
            PreGameScreen currentScreen, double width, double height)
        {
            double margin;
            double centerY;
            switch (currentScreen)
            {
                case PreGameScreen.Records:
                case PreGameScreen.History:
                case PreGameScreen.NextUp:
                    margin = 0.113 * height; // поле ряда с листанием по «Считалке»
                    centerY = (StripMath.RowTopFrac + StripMath.RowHeightFrac / 2.0 - StripMath.BandTopFrac) * height;
                    break;
                default:
                    margin = bandButtons.Count > 0
                        ? bandButtons[0].Margin.Left
                        : 0.113 * height;
                    centerY = StripMath.BandHeightFrac * height / 2.0;
                    break;
            }

            pageIndicator.Layout(width, height, margin, centerY);
        }
    }
}
