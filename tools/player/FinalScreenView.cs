// T111f8vw1: финальный экран итогов трека (T20, аудит P1.9) — подвид окна: карточка
// по центру сцены призраков (расположение как countdownText, панель шире), появляется
// при MediaEnded: с оценкой — «Трек пройден» и итог; без оценки (lastScore null:
// --no-sensor, сенсор не видел танцора) — карточка «Трек закончен» с подсказкой, что
// делать дальше (S28; specs/player/labels.md, раздел 5), конец трека не должен
// выглядеть как пауза. «Старт» = попытка (отсчёт, рестарт с нуля), «К трекам» уводит
// в библиотеку. Соло — прежний стек (FinalSoloStack), вдвоём — две колонки FinalDuoGrid
// (T107d, duel, раздел 4 «Итог»): имя, титул, процент и статистика каждого
// игрока, длительность общая; шрифты и отступы те же. Подвид также собирает сетку
// views (видео слева, сцена призраков справа) — бывший хвост секции построения окна.
// Видимость карточки и тексты ведут окно и GameChrome через открытые элементы;
// подписки на кнопки остаются в окне.

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>
    /// Финальный экран итогов трека (T20) — подвид окна (T111f8vw1): построение карточки,
    /// соло-стека, дуальной сетки кнопок и сборка views. Состояние (тексты, видимость)
    /// ведёт окно через открытые элементы подвида.
    /// </summary>
    internal sealed class FinalScreenView
    {
        private static readonly Brush FinalCardBrush = new SolidColorBrush(Color.FromArgb(0xF0, 0x1b, 0x1c, 0x22));

        private readonly Border _card = null!;
        private readonly TextBlock _title = null!;
        private readonly TextBlock _total = null!;
        private readonly TextBlock _stats = null!;
        private readonly Button _retryButton = null!;
        private readonly Button _closeButton = null!;
        private readonly StackPanel _soloStack = null!;
        private readonly Grid _duoGrid = null!;
        private readonly TextBlock[] _duoNames = null!;
        private readonly TextBlock[] _duoTitles = null!;
        private readonly TextBlock[] _duoBigs = null!;
        private readonly TextBlock[] _duoStats = null!;
        private readonly TextBlock _duoDuration = null!;

        public FinalScreenView(Brush text, Brush ringIdle, Grid views, Grid videoPanel, Grid ghostPanel)
        {
            _card = new Border
            {
                Background = FinalCardBrush,
                BorderBrush = ringIdle,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(36, 26, 36, 26),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Visibility = Visibility.Collapsed,
            };
            _title = new TextBlock { Foreground = text, Text = "Трек пройден", FontSize = 26, FontWeight = FontWeights.SemiBold, TextAlignment = TextAlignment.Center, Margin = new Thickness(0, 0, 0, 8) };
            _total = new TextBlock
            {
                Foreground = text,
                FontSize = 72,
                FontWeight = FontWeights.Bold,
                TextAlignment = TextAlignment.Center,
                Margin = new Thickness(0, 0, 0, 12),
            };
            _stats = new TextBlock
            {
                Foreground = text,
                FontSize = 18,
                TextAlignment = TextAlignment.Center,
                Margin = new Thickness(0, 0, 0, 18),
            };
            _retryButton = new Button { Content = CommandLabels.Start, Width = 130, Height = 32, Margin = new Thickness(0, 0, 12, 0), Background = ringIdle, Foreground = text };
            _closeButton = new Button { Content = "К трекам", Width = 130, Height = 32, Background = ringIdle, Foreground = text };

            // Отладочная карточка итога игры вдвоём (duel, раздел 4 «Итог», T107d):
            // две колонки — имя, титул, процент и статистика каждого игрока, длительность
            // общая; соло показывает прежний стек (FinalSoloStack)
            _soloStack = new StackPanel();
            _duoGrid = new Grid { Visibility = Visibility.Collapsed };
            _duoNames = new TextBlock[]
            {
                new TextBlock { Foreground = text, FontSize = 20, FontWeight = FontWeights.SemiBold, TextAlignment = TextAlignment.Center, Margin = new Thickness(0, 0, 0, 8) },
                new TextBlock { Foreground = text, FontSize = 20, FontWeight = FontWeights.SemiBold, TextAlignment = TextAlignment.Center, Margin = new Thickness(0, 0, 0, 8) },
            };
            _duoTitles = new TextBlock[]
            {
                new TextBlock { Foreground = text, FontSize = 26, FontWeight = FontWeights.SemiBold, TextAlignment = TextAlignment.Center, Margin = new Thickness(0, 0, 0, 8) },
                new TextBlock { Foreground = text, FontSize = 26, FontWeight = FontWeights.SemiBold, TextAlignment = TextAlignment.Center, Margin = new Thickness(0, 0, 0, 8) },
            };
            _duoBigs = new TextBlock[]
            {
                new TextBlock { Foreground = text, FontSize = 72, FontWeight = FontWeights.Bold, TextAlignment = TextAlignment.Center, Margin = new Thickness(0, 0, 0, 12) },
                new TextBlock { Foreground = text, FontSize = 72, FontWeight = FontWeights.Bold, TextAlignment = TextAlignment.Center, Margin = new Thickness(0, 0, 0, 12) },
            };
            _duoStats = new TextBlock[]
            {
                new TextBlock { Foreground = text, FontSize = 18, TextAlignment = TextAlignment.Center },
                new TextBlock { Foreground = text, FontSize = 18, TextAlignment = TextAlignment.Center },
            };
            _duoDuration = new TextBlock { Foreground = text, FontSize = 18, TextAlignment = TextAlignment.Center, Margin = new Thickness(0, 18, 0, 0) };

            BuildContent(views, videoPanel, ghostPanel);
        }

        /// <summary>Карточка итогов — элемент сцены призраков.</summary>
        public Border FinalCard => _card;
        public TextBlock FinalTitle => _title;
        public TextBlock FinalTotal => _total;
        public TextBlock FinalStats => _stats;
        public Button FinalRetryButton => _retryButton;
        public Button FinalCloseButton => _closeButton;
        /// <summary>Дуальная карточка итога игры вдвоём (duel, раздел 4 «Итог», T107d):
        /// соло показывает этот стек, вдвоём — FinalDuoGrid.</summary>
        public StackPanel FinalSoloStack => _soloStack;
        /// <summary>Дуальная карточка итога игры вдвоём (duel, раздел 4 «Итог», T107d):
        /// вдвоём — эти две колонки, соло — FinalSoloStack.</summary>
        public Grid FinalDuoGrid => _duoGrid;
        public TextBlock[] FinalDuoNames => _duoNames;
        public TextBlock[] FinalDuoTitles => _duoTitles;
        public TextBlock[] FinalDuoBigs => _duoBigs;
        public TextBlock[] FinalDuoStats => _duoStats;
        public TextBlock FinalDuoDuration => _duoDuration;

        // Код построения перенесён из конструктора окна слово в слово: кнопки, соло-стек,
        // две дуальные колонки, карточка в центре ghostPanel и сборка views.
        private void BuildContent(Grid views, Grid videoPanel, Grid ghostPanel)
        {
            var finalButtons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };
            finalButtons.Children.Add(_retryButton);
            finalButtons.Children.Add(_closeButton);
            _soloStack.Children.Add(_title);
            _soloStack.Children.Add(_total);
            _soloStack.Children.Add(_stats);
            for (var i = 0; i < 2; i++)
            {
                _duoNames[i].Text = string.Empty;
                _duoTitles[i].Text = string.Empty;
                _duoBigs[i].Text = string.Empty;
                _duoStats[i].Text = string.Empty;
            }

            _duoGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            _duoGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            for (var i = 0; i < 2; i++)
            {
                var column = new StackPanel { Margin = new Thickness(28, 0, 28, 0) };
                column.Children.Add(_duoNames[i]);
                column.Children.Add(_duoTitles[i]);
                column.Children.Add(_duoBigs[i]);
                column.Children.Add(_duoStats[i]);
                Grid.SetColumn(column, i);
                _duoGrid.Children.Add(column);
            }

            Grid.SetRow(_duoGrid, 0);
            Grid.SetRow(_duoDuration, 1);
            Grid.SetColumnSpan(_duoDuration, 2);
            var finalDuoRoot = new Grid();
            finalDuoRoot.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            finalDuoRoot.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            finalDuoRoot.Children.Add(_duoGrid);
            finalDuoRoot.Children.Add(_duoDuration);
            var finalContent = new Grid();
            finalContent.Children.Add(_soloStack);
            finalContent.Children.Add(finalDuoRoot);
            var finalStack = new StackPanel();
            finalStack.Children.Add(finalContent);
            finalStack.Children.Add(finalButtons);
            _card.Child = finalStack;
            ghostPanel.Children.Add(_card);

            views.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            views.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Grid.SetColumn(videoPanel, 0);
            Grid.SetColumn(ghostPanel, 1);
            views.Children.Add(videoPanel);
            views.Children.Add(ghostPanel);
        }
    }
}
