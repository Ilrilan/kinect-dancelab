// T111f8sl16: ожидание начальной позы — подвид вида GameChrome
// (specs/player/trial-architecture.md, задача T111f8 «Размеры файлов»): планшет
// «Встаньте, как призрак» с подсказкой по костям и полосой удержания (S104, S105,
// T110v). Построение (бывший кусок GameChrome.BuildOverlay), раскладка от игровой
// площади (бывший GameChrome.UpdateStartGateLayout) и доля заполнения (бывшее тело
// GameChrome.SetStartGateProgress) — здесь; открытие и закрытие экрана остаётся за видом.

using System;
using System.Windows;
using System.Windows.Controls;

namespace PlayerTrial
{
    /// <summary>Ожидание начальной позы (S104, trial-dance-flow.md): планшет по центру с
    /// надписью «Встаньте, как призрак» и подсказкой «что не совпадает» костью за костью
    /// (S105); полоса удержания (S104, T110v) — тусклый фон с заполнением цвета акцента.
    /// Без кнопок: выход из ожидания — «К трекам» (кнопка шапки, голос).</summary>
    internal sealed class StartGate
    {
        private TextBlock _startGateTitle = null!;
        private TextBlock _startGateHint = null!;
        private FrameworkElement _startGatePlate = null!;
        private Grid _startGateProgress = null!;
        private ColumnDefinition _startGateFillColumn = null!;
        private ColumnDefinition _startGateTrackColumn = null!;
        private Border _startGateFill = null!;

        /// <summary>Корень ожидания начальной позы: открытие и закрытие ведёт вид.</summary>
        public Grid Root { get; private set; } = null!;

        /// <summary>Строка подсказки ожидания: текст ставит вид на каждом тике (S105).</summary>
        public TextBlock Hint => _startGateHint;

        /// <summary>Полоса удержания и её заполнение — для безоконных тестов (T110v):
        /// размеры и видимость измеряют по этим элементам.</summary>
        public FrameworkElement ProgressRoot => _startGateProgress;
        public FrameworkElement ProgressFill => _startGateFill;

        /// <summary>Столбец заполнения полосы удержания: доля столбцов сетки (T110v).</summary>
        public ColumnDefinition FillColumn => _startGateFillColumn;

        /// <summary>Планшет ожидания — для безоконных тестов раскладки (T109t5).</summary>
        internal FrameworkElement Plate => _startGatePlate;

        /// <summary>Заголовок «Встаньте, как призрак» — для безоконных тестов.</summary>
        internal TextBlock TitleText => _startGateTitle;

        /// <summary>Построение планшета ожидания (бывший кусок GameChrome.BuildOverlay).</summary>
        public FrameworkElement Build()
        {
            var gateStack = new StackPanel();
            _startGateTitle = GameStyle.MakeText("Встаньте, как призрак", 20, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
            _startGateTitle.HorizontalAlignment = HorizontalAlignment.Center;
            gateStack.Children.Add(_startGateTitle);
            _startGateHint = GameStyle.MakeText(string.Empty, 18, GameStyle.Solid(GameStyle.DimColor));
            _startGateHint.HorizontalAlignment = HorizontalAlignment.Center;
            _startGateHint.Margin = new Thickness(0, 12, 0, 0);
            gateStack.Children.Add(_startGateHint);

            // Полоса удержания (S104, T110v): под надписью и подсказкой, шириной с текстовый
            // блок (растяжение в StackPanel даёт ширину самого широкого текста планшета);
            // заполнение идёт слева, долю столбцов ставит SetStartGateProgress.
            _startGateFill = new Border { Background = GameStyle.Solid(GameStyle.AccentColor) };
            var progressTrack = new Border { Background = GameStyle.Solid(GameStyle.DimColor) };
            _startGateProgress = new Grid();
            _startGateFillColumn = new ColumnDefinition { Width = new GridLength(0.0, GridUnitType.Star) };
            _startGateTrackColumn = new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) };
            _startGateProgress.ColumnDefinitions.Add(_startGateFillColumn);
            _startGateProgress.ColumnDefinitions.Add(_startGateTrackColumn);
            Grid.SetColumn(_startGateFill, 0);
            Grid.SetColumn(progressTrack, 1);
            _startGateProgress.Children.Add(_startGateFill);
            _startGateProgress.Children.Add(progressTrack);
            _startGateProgress.Margin = new Thickness(0, 12, 0, 0);
            gateStack.Children.Add(_startGateProgress);

            var gatePlate = GameStyle.MakePlate();
            gatePlate.Padding = new Thickness(24);
            gatePlate.HorizontalAlignment = HorizontalAlignment.Center;
            gatePlate.VerticalAlignment = VerticalAlignment.Center;
            gatePlate.Child = gateStack;
            _startGatePlate = gatePlate;

            var startGate = new Grid();
            startGate.Children.Add(gatePlate);
            startGate.Visibility = Visibility.Collapsed;
            Root = startGate;
            return startGate;
        }

        /// <summary>Доля заполнения полосы удержания (S104, T110v; бывшее тело
        /// SetStartGateProgress): fraction01 — время удержания в долях времени удержания
        /// из настроек (T110ae2); доля ограничена от 0 до 1, при 0 заполнения не видно.</summary>
        public void SetProgress(double fraction01)
        {
            var fraction = double.IsNaN(fraction01) ? 0.0 : Math.Max(0.0, Math.Min(1.0, fraction01));
            _startGateFillColumn.Width = new GridLength(fraction, GridUnitType.Star);
            _startGateTrackColumn.Width = new GridLength(1.0 - fraction, GridUnitType.Star);
        }

        /// <summary>Плашка ожидания от игровой площади (S104, «Размеры шрифтов»
        /// trial-layout-gesture.md, T109t5; бывший GameChrome.UpdateStartGateLayout):
        /// ширина планшета не меньше половины ширины площади, заголовок «Встаньте,
        /// как призрак» 0,04 высоты площади, подсказка 0,028 высоты, полоса удержания
        /// 0,012 высоты.</summary>
        public void Layout(double width, double height)
        {
            if (width <= 0 || height <= 0)
            {
                return; // окно ещё не передало размер
            }

            _startGatePlate.MinWidth = 0.5 * width;
            _startGateTitle.FontSize = 0.04 * height;
            _startGateHint.FontSize = 0.028 * height;
            _startGateProgress.Height = 0.012 * height; // полоса удержания (S104, T110v)
        }
    }
}
