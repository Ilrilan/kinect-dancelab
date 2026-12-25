
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{

    /// <summary>Кнопка «Нет» в шапке без окна: первое место слева, левее «‹ Назад», с двумя
    /// проходами разметки (как в LoginLayoutTests: ширины плашек и отступы от SizeChanged).</summary>
    public partial class NoButtonHeaderLayoutTests
    {
        /// <summary>Размеры окна тестов: как в раскладке (окно по умолчанию 1320 на 780).</summary>
        private const double RootWidth = 1320.0;

        private const double RootHeight = 780.0;

        /// <summary>На «Стилях» «Нет» видна, стоит в левом верхнем углу шапки, «‹ Назад» —
        /// правее неё с отступом не меньше ширины «Нет» и зазора (S155, T155). Замер в том же
        /// STA-потоке: свойства WPF чужого потока читать нельзя (как в LoginLayoutTests).</summary>
        [Fact]
        public void Styles_NoButtonFirstAtLeft_BackToItsRight()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                var (areaWidth, areaHeight, top) = PlayArea.Layout(RootWidth, RootHeight);
                var window = new Grid { Width = RootWidth, Height = RootHeight };
                var area = new Grid();
                window.Children.Add(area);
                area.Children.Add(chrome.Root);
                area.Width = areaWidth;
                area.Height = areaHeight;
                area.VerticalAlignment = VerticalAlignment.Top;
                area.Margin = new Thickness(0, top, 0, 0);
                chrome.Show(PreGameScreen.Styles);
                Arrange(window, RootWidth, RootHeight);
                Arrange(window, RootWidth, RootHeight); // второй проход: ширины плашек от SizeChanged

                var noButton = chrome.NoButton;
                Assert.Equal(Visibility.Visible, noButton.Visibility);
                var noText = noButton.Content as TextBlock;
                Assert.True(noText != null && noText.Text == "Нет", "подпись кнопки — «Нет»");

                var back = FindBack(chrome.Root);
                Assert.True(back != null, "«‹ Назад» на «Стилях» есть");
                var noCenter = noButton.Margin.Left + (noButton.ActualWidth / 2.0);
                Assert.True(noCenter < RootWidth / 2.0, "«Нет» у левого края шапки (S155)");

                // «‹ Назад» при видимой «Нет» — в правой группе, левее плашки профиля; зоны
                // «‹ Назад» и профиля разводятся на 0,25 H + 0,10 H между центрами (правило
                // плашек, T109lb2). Координаты — в системе корня chrome
                Assert.True(back!.Parent is StackPanel,
                    "«‹ Назад» в правой группе шапки (S155): родитель=" + back.Parent.GetType().Name
                    + ", отступ=" + back.Margin.Left.ToString(System.Globalization.CultureInfo.InvariantCulture)
                    + ", Нет-отступ=" + noButton.Margin.Left.ToString(System.Globalization.CultureInfo.InvariantCulture));
                var visualRoot = (System.Windows.Media.Visual)chrome.Root;
                var profile = chrome.HeaderPlates().OfType<Button>().LastOrDefault(b => !ReferenceEquals(b, back));
                Assert.True(profile != null, "плашка профиля в шапке найдена");
                var backCenter = back.TransformToAncestor(visualRoot)
                    .Transform(new Point(back.ActualWidth / 2.0, back.ActualHeight / 2.0)).X;
                var profileCenter = profile!.TransformToAncestor(visualRoot)
                    .Transform(new Point(profile.ActualWidth / 2.0, profile.ActualHeight / 2.0)).X;
                var zoneSpan = (0.25 * chrome.Root.ActualHeight) + (0.10 * chrome.Root.ActualHeight);
                var dist = Math.Abs(profileCenter - backCenter);
                Assert.True(dist >= zoneSpan - 1.0,
                    "зоны «‹ Назад» и профиля не сжаты (T109lb2): расстояние центров="
                    + dist.ToString(System.Globalization.CultureInfo.InvariantCulture)
                    + ", требуется " + zoneSpan.ToString(System.Globalization.CultureInfo.InvariantCulture)
                    + " (корень " + chrome.Root.ActualHeight.ToString(System.Globalization.CultureInfo.InvariantCulture)
                    + ", Назад центр " + backCenter.ToString(System.Globalization.CultureInfo.InvariantCulture)
                    + ", профиль центр " + profileCenter.ToString(System.Globalization.CultureInfo.InvariantCulture)
                    + ", Назад-отступ " + back.Margin.Left.ToString(System.Globalization.CultureInfo.InvariantCulture) + ")");
            });
        }

        private static void Arrange(Grid root, double width, double height)
        {
            root.Measure(new Size(width, height));
            root.Arrange(new Rect(0, 0, width, height));
            root.UpdateLayout();
        }

        private static Button? FindBack(DependencyObject root)
        {
            var count = System.Windows.Media.VisualTreeHelper.GetChildrenCount(root);
            for (var i = 0; i < count; i++)
            {
                var child = System.Windows.Media.VisualTreeHelper.GetChild(root, i);
                if (child is Button button && FlowDecl.GetKind(button) == CommandKind.Back)
                {
                    return button;
                }

                var nested = FindBack(child);
                if (nested != null)
                {
                    return nested;
                }
            }

            return null;
        }
    }
}
