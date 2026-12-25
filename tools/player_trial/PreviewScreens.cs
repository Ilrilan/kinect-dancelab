// PreviewScreens.cs — экраны показа: предложение («Посмотреть показ?») и «Показ закончен».
// Вынесено из PreGameChrome.Card.cs (T111f8sl26): код перенесён слово в слово; состояние
// класса (поле содержания, ряды рамки, высота площади) пришло параметрами метода.

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;

namespace PlayerTrial
{
    /// <summary>Тип обёртки SetBand для строителей экранов (T111f8sl26): params — как у метода
    /// PreGameChrome.SetBand, вызовы переносятся слово в слово.</summary>
    internal delegate void SetBandItems(bool paged, params BandItem[] items);

    /// <summary>
    /// Экраны показа (S106, trial-dance-flow.md, T109o2; рамка редакции 3, T110y3a):
    /// предложение показа и его итог. Код перенесён из PreGameChrome.Card.cs без изменений
    /// (T111f8sl26).
    /// </summary>
    internal static class PreviewScreens
    {
        /// <summary>Экран предложения показа (S106, trial-dance-flow.md, T109o2; рамка
        /// редакции 3, T110y3a): шапка экранов показа («‹ Назад» ведёт на карточку, T109lm),
        /// вопрос «Этот танец вы танцуете впервые. Посмотреть показ?» по центру поля
        /// содержания, полоса из двух кнопок — «Посмотреть» (подсвечена) и «Сразу танцевать»,
        /// обе — цели жеста.</summary>
        internal static void BuildOffer(Panel contentPanel, List<FrameworkElement?> contentRowElements,
            List<Button> contentRowButtons, List<FrameworkElement> cardsRowElements,
            Action<TextBlock?> setContentRowLabel, SetBandItems setBand, double layoutHeight)
        {
            contentPanel.Children.Clear();
            contentRowElements.Clear();
            contentRowButtons.Clear();
            setContentRowLabel(null);
            cardsRowElements.Clear();
            // Кнопки показа — команды таблицы (T111f5d2d): показ и попытку исполняют
            // зарегистрированные действия окна (MainWindow.Flow.Record.cs)
            setBand(false,
                new BandItem("Посмотреть", CommandKind.Press, Targets.PreviewWatch, selected: true),
                new BandItem("Сразу танцевать", CommandKind.Press, Targets.PreviewDance));
            var question = GameStyle.MakeText(
                "Этот танец вы танцуете впервые. Посмотреть показ?",
                0.026 * layoutHeight,
                GameStyle.Solid(GameStyle.TextColor),
                semiBold: true);
            question.TextAlignment = TextAlignment.Center;
            question.TextWrapping = TextWrapping.Wrap;
            question.Margin = new Thickness(0.05 * layoutHeight, 0, 0.05 * layoutHeight, 0);
            question.VerticalAlignment = VerticalAlignment.Center;
            question.HorizontalAlignment = HorizontalAlignment.Center;
            contentPanel.Children.Add(question);
        }
        /// <summary>Экран «Показ закончен» (S106, trial-dance-flow.md, T109o2; рамка редакции 3,
        /// T110y3a): карточка «Показ закончен» в поле содержания, полоса из двух кнопок —
        /// «Танцевать» (подсвечена; попытка через ожидание начальной позы) и «К трекам»
        /// (в главное меню).</summary>
        internal static void BuildDone(Panel contentPanel, List<FrameworkElement?> contentRowElements,
            List<Button> contentRowButtons, List<FrameworkElement> cardsRowElements,
            Action<TextBlock?> setContentRowLabel, SetBandItems setBand, double layoutHeight)
        {
            contentPanel.Children.Clear();
            contentRowElements.Clear();
            contentRowButtons.Clear();
            setContentRowLabel(null);
            cardsRowElements.Clear();
            setBand(false,
                new BandItem("Танцевать", CommandKind.Press, Targets.PreviewDoneDance, selected: true),
                new BandItem("К трекам", CommandKind.Press, Targets.PreviewDoneLibrary));
            var title = GameStyle.MakeText(
                "Показ закончен",
                0.03 * layoutHeight,
                GameStyle.Solid(GameStyle.TextColor),
                semiBold: true);
            title.TextAlignment = TextAlignment.Center;
            var card = new Border
            {
                Background = GameStyle.Solid(GameStyle.PanelColor),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(GameStyle.Radius),
                Padding = new Thickness(0.05 * layoutHeight, 0.05 * layoutHeight, 0.05 * layoutHeight, 0.05 * layoutHeight),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Child = title,
                IsHitTestVisible = false, // карточка текстовая: цели жеста не даёт (S106)
            };
            contentPanel.Children.Add(card);
        }
    }
}
