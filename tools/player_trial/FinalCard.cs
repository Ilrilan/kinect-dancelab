// T111f8sl16: карточка результатов игрового экрана — подвид вида GameChrome
// (specs/player/trial-architecture.md, задача T111f8 «Размеры файлов»): заголовок,
// число и статистика одиночной игры и две колонки с общей длительностью в игре
// вдвоём (trial-duel, раздел 4 «Итог»). Построение (бывший кусок GameChrome.BuildOverlay)
// и заполнение (бывшие тела ShowFinal и ShowFinalDuo) — здесь; показ и скрытие планшета,
// полоса итогов и правило паузы остаются за видом.

using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace PlayerTrial
{
    /// <summary>Карточка результатов (S55; T111f8sl16): заголовок, число и статистика;
    /// вариант вдвоём (trial-duel, раздел 4 «Итог», T107d) — две колонки: имя игрока,
    /// «Трек пройден»/«Трек закончен», итог и статистика каждого, длительность общая.
    /// Кнопок на карточке нет: «Старт» и «К трекам» стоят полосой внизу (S151).</summary>
    internal sealed class FinalCard
    {
        private Border _finalCard = null!;
        private TextBlock _finalTitle = null!;
        private TextBlock _finalBig = null!;
        private TextBlock _finalStats = null!;
        private StackPanel _finalSingleStack = null!;
        private Grid _finalDuoRoot = null!;
        private readonly TextBlock[] _duoNames = new TextBlock[2];
        private readonly TextBlock[] _duoTitles = new TextBlock[2];
        private readonly TextBlock[] _duoBigs = new TextBlock[2];
        private readonly TextBlock[] _duoStats = new TextBlock[2];
        private TextBlock _duoDuration = null!;

        /// <summary>Планшет карточки — для безоконных тестов подвида; видимость ведёт вид.</summary>
        internal Border Plate => _finalCard;

        /// <summary>Одиночный вариант — для безоконных тестов подвида.</summary>
        internal TextBlock SingleTitle => _finalTitle;
        internal TextBlock SingleBig => _finalBig;
        internal TextBlock SingleStats => _finalStats;
        internal FrameworkElement SingleStack => _finalSingleStack;

        /// <summary>Вариант вдвоём — для безоконных тестов подвида.</summary>
        internal FrameworkElement DuoRoot => _finalDuoRoot;
        internal TextBlock DuoDurationText => _duoDuration;

        /// <summary>Построение карточки (бывший кусок GameChrome.BuildOverlay).</summary>
        public Border Build()
        {
            // Карточка результатов по центру: заголовок, число, статистика. Кнопок на карточке
            // больше нет: «Старт» и «К трекам» стоят полосой внизу экрана (S151, редакция 3,
            // T110y4) — прежние кнопки 180 на 44 убраны.
            _finalTitle = GameStyle.MakeText(string.Empty, 32, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
            _finalTitle.HorizontalAlignment = HorizontalAlignment.Center;
            _finalBig = GameStyle.MakeText(string.Empty, 88, GameStyle.Solid(GameStyle.ScoreColor));
            _finalBig.FontWeight = FontWeights.Bold;
            _finalBig.HorizontalAlignment = HorizontalAlignment.Center;
            _finalStats = GameStyle.MakeText(string.Empty, 18, GameStyle.Solid(GameStyle.TextColor));
            _finalStats.HorizontalAlignment = HorizontalAlignment.Center;

            _finalSingleStack = new StackPanel();
            _finalSingleStack.Children.Add(_finalTitle);
            _finalSingleStack.Children.Add(_finalBig);
            _finalSingleStack.Children.Add(_finalStats);

            // Итог игры вдвоём (trial-duel, раздел 4 «Итог», T107d): две колонки — имя игрока,
            // «Трек пройден»/«Трек закончен», процент и статистика каждого; длительность общая.
            // Колонки равной ширины (звёзды) — не налезают друг на друга; шрифты и отступы —
            // те же, что у карточки итога одиночной игры.
            var duoColumns = new Grid();
            duoColumns.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            duoColumns.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            for (var i = 0; i < 2; i++)
            {
                var name = GameStyle.MakeText(string.Empty, 20, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
                name.HorizontalAlignment = HorizontalAlignment.Center;
                name.Margin = new Thickness(0, 0, 0, 8);
                var title = GameStyle.MakeText(string.Empty, 32, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
                title.HorizontalAlignment = HorizontalAlignment.Center;
                title.Margin = new Thickness(0, 0, 0, 8);
                var big = GameStyle.MakeText(string.Empty, 72, GameStyle.Solid(GameStyle.ScoreColor));
                big.FontWeight = FontWeights.Bold;
                big.HorizontalAlignment = HorizontalAlignment.Center;
                big.Margin = new Thickness(0, 0, 0, 12);
                var stats = GameStyle.MakeText(string.Empty, 18, GameStyle.Solid(GameStyle.TextColor));
                stats.HorizontalAlignment = HorizontalAlignment.Center;

                var column = new StackPanel { Margin = new Thickness(28, 0, 28, 0) };
                column.Children.Add(name);
                column.Children.Add(title);
                column.Children.Add(big);
                column.Children.Add(stats);
                Grid.SetColumn(column, i);
                duoColumns.Children.Add(column);

                _duoNames[i] = name;
                _duoTitles[i] = title;
                _duoBigs[i] = big;
                _duoStats[i] = stats;
            }

            _duoDuration = GameStyle.MakeText(string.Empty, 18, GameStyle.Solid(GameStyle.DimColor));
            _duoDuration.HorizontalAlignment = HorizontalAlignment.Center;
            _duoDuration.Margin = new Thickness(0, 18, 0, 0);

            _finalDuoRoot = new Grid();
            _finalDuoRoot.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            _finalDuoRoot.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            Grid.SetRow(duoColumns, 0);
            Grid.SetRow(_duoDuration, 1);
            Grid.SetColumnSpan(_duoDuration, 2);
            _finalDuoRoot.Children.Add(duoColumns);
            _finalDuoRoot.Children.Add(_duoDuration);

            var finalContent = new Grid();
            finalContent.Children.Add(_finalSingleStack);
            finalContent.Children.Add(_finalDuoRoot); // по умолчанию свёрнут, показывает ShowFinalDuo

            _finalCard = GameStyle.MakePlate();
            _finalCard.Padding = new Thickness(40);
            _finalCard.HorizontalAlignment = HorizontalAlignment.Center;
            _finalCard.VerticalAlignment = VerticalAlignment.Center;
            _finalCard.Child = finalContent;
            _finalCard.Visibility = Visibility.Collapsed;
            return _finalCard;
        }

        /// <summary>Заполнение одиночного варианта (бывшее тело ShowFinal, S55).</summary>
        public void SetSingle(string title, string? bigText, string? stats, double bigFontSize)
        {
            _finalSingleStack.Visibility = Visibility.Visible; // вариант вдвоём убирается (T107d)
            _finalDuoRoot.Visibility = Visibility.Collapsed;
            _finalTitle.Text = title;
            _finalBig.Text = bigText ?? string.Empty;
            _finalBig.FontSize = bigFontSize;
            _finalStats.Text = stats ?? string.Empty;
        }

        /// <summary>Заполнение варианта вдвоём (бывшее тело ShowFinalDuo, T107d):
        /// колонок меньше двух — пустые строки в остальных.</summary>
        public void SetDuo(IReadOnlyList<GameChrome.DuoFinalColumn> columns, string duration)
        {
            _finalSingleStack.Visibility = Visibility.Collapsed;
            _finalDuoRoot.Visibility = Visibility.Visible;
            for (var i = 0; i < _duoNames.Length; i++)
            {
                var column = i < columns.Count ? columns[i] : null;
                _duoNames[i].Text = column?.Name ?? string.Empty;
                _duoTitles[i].Text = column?.Title ?? string.Empty;
                _duoBigs[i].Text = column?.Big ?? string.Empty;
                _duoStats[i].Text = column?.Stats ?? string.Empty;
            }

            _duoDuration.Text = duration ?? string.Empty;
        }

        /// <summary>Имя игрока в колонке итога вдвоём — для проверок регрессии (T107d).</summary>
        public string ColumnName(int index) => _duoNames[index].Text;

        /// <summary>Итог игрока в колонке («NN%») — для проверок регрессии (T107d).</summary>
        public string ColumnBig(int index) => _duoBigs[index].Text;
    }
}
