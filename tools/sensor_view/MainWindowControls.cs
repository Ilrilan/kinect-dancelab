// T111f8sh1: построение панели окна просмотрщика сенсора (элементы управления и их
// компоновка), вынесено из MainWindow.cs слово в слово. Окно получает контролы и
// готовый корень через поля, подписки на события остаются в окне. Поведение прежнее.

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.View;

namespace SensorView
{
    /// <summary>Создаёт элементы управления окна и собирает компоновку панели.</summary>
    internal sealed class MainWindowControls
    {
        private static readonly Brush Panel = new SolidColorBrush(Color.FromRgb(0x1b, 0x1c, 0x22));
        private static readonly Brush Text = new SolidColorBrush(Color.FromRgb(0xe6, 0xe6, 0xea));

        public readonly ComboBox TrackerBox = new ComboBox { Width = 150, Margin = new Thickness(0, 0, 8, 0) };
        public readonly Button StartButton = new Button { Content = "Старт", Width = 90, Margin = new Thickness(0, 0, 8, 0) };
        public readonly CheckBox DepthBox = new CheckBox { Content = "Глубина", Foreground = Text, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 12, 0) };
        public readonly CheckBox ReconBox = new CheckBox { Content = "Достройка", IsChecked = true, Foreground = Text, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 12, 0) };
        public readonly CheckBox GhostBox = new CheckBox { Content = "Призрак", IsChecked = true, Foreground = Text, VerticalAlignment = VerticalAlignment.Center };
        public readonly TextBox LimitBox = new TextBox { Text = "3", Width = 36, Margin = new Thickness(6, 0, 12, 0) };
        public readonly TextBox RecSecondsBox = new TextBox { Text = "30", Width = 40 };
        public readonly TextBox RecNameBox = new TextBox { Text = "viewer", Width = 130 };
        public readonly Button RecButton = new Button { Content = "Старт записи", Width = 140 };
        public readonly TextBlock Status = new TextBlock { Foreground = Text, VerticalAlignment = VerticalAlignment.Center };
        public readonly TextBlock Stats = new TextBlock { Foreground = Text, FontFamily = new FontFamily("Consolas"), FontSize = 13, Margin = new Thickness(10), TextWrapping = TextWrapping.Wrap };
        public readonly Image DepthImage = new Image { Stretch = Stretch.Uniform, Margin = new Thickness(10) };
        public readonly SkeletonCanvas Front = new SkeletonCanvas(ViewKind.Front, "Вид спереди (x, y)");
        public readonly SkeletonCanvas Top = new SkeletonCanvas(ViewKind.Top, "Вид сверху (x, z)");

        /// <summary>Готовый корневой элемент компоновки окна.</summary>
        public readonly DockPanel Root;

        public MainWindowControls()
        {
            var bar = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0), Background = Panel };
            bar.Margin = new Thickness(0, 0, 0, 10);
            foreach (var el in new FrameworkElement[] { TrackerBox, StartButton, DepthBox, LimitBox })
            {
                el.Margin = new Thickness(10, 8, 0, 8);
            }

            Status.Margin = new Thickness(12, 0, 0, 0);
            bar.Children.Add(TrackerBox);
            bar.Children.Add(StartButton);
            bar.Children.Add(DepthBox);
            bar.Children.Add(ReconBox);
            GhostBox.Margin = new Thickness(0, 0, 12, 0);
            bar.Children.Add(GhostBox);
            bar.Children.Add(new TextBlock { Text = "Автостоп, мин:", Foreground = Text, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 0, 0, 0) });
            bar.Children.Add(LimitBox);
            bar.Children.Add(new TextBlock { Text = "Запись, с:", Foreground = Text, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(16, 0, 0, 0) });
            RecSecondsBox.Margin = new Thickness(6, 8, 0, 8);
            bar.Children.Add(RecSecondsBox);
            bar.Children.Add(new TextBlock { Text = "название:", Foreground = Text, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 0, 0, 0) });
            RecNameBox.Margin = new Thickness(6, 8, 0, 8);
            bar.Children.Add(RecNameBox);
            RecButton.Margin = new Thickness(10, 8, 0, 8);
            bar.Children.Add(RecButton);
            bar.Children.Add(Status);

            var right = new DockPanel { Background = Panel };
            DockPanel.SetDock(DepthImage, Dock.Bottom);
            DepthImage.Height = 260;
            right.Children.Add(DepthImage);
            right.Children.Add(new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Content = Stats });

            var views = new Grid();
            views.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            views.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            views.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(400) });
            Grid.SetColumn(Front, 0);
            Grid.SetColumn(Top, 1);
            Grid.SetColumn(right, 2);
            Front.Margin = new Thickness(10, 0, 5, 10);
            Top.Margin = new Thickness(5, 0, 5, 10);
            right.Margin = new Thickness(5, 0, 10, 10);
            views.Children.Add(Front);
            views.Children.Add(Top);
            views.Children.Add(right);

            var root = new DockPanel();
            DockPanel.SetDock(bar, Dock.Top);
            root.Children.Add(bar);
            root.Children.Add(views);
            Root = root;
        }
    }
}
