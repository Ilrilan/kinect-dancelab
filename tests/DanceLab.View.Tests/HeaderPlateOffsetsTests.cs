using System.Windows;
using System.Windows.Controls;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Раскладка плашек шапки без окна (T111f8sl12, T109lb2, S155, T155a): перенос
    /// «‹ Назад» в правую группу при видимой «Нет», отступы от краёв, идемпотентность
    /// повторных проходов. Окно не создаётся, размеры задаются Measure/Arrange в STA-потоке.</summary>
    public class HeaderPlateOffsetsTests
    {
        /// <summary>Размеры окна тестов: как в раскладке (окно по умолчанию 1320 на 780).</summary>
        private const double RootWidth = 1320.0;

        private const double RootHeight = 780.0;

        [Fact]
        public void NoVisible_BackJoinsRightGroup_ZonesSeparated()
        {
            StaRunner.Run(() =>
            {
                var tree = MakeHeaderTree();
                Arrange(tree.Root);

                HeaderPlateOffsets.Apply(tree.Root, tree.No, tree.Back, tree.Profile, tree.Gear, tree.Right, tree.Header);

                Assert.True(ReferenceEquals(tree.Back.Parent, tree.Right), "«‹ Назад» в правой группе шапки (S155)");
                // зона 0,25 H + 0,10 H = 273; Назад 100 (полширины 50), профиль 120 (полширины 60),
                // середина: шестерёнка 40 + поля 12 + 12 = 64 → 273 - 50 - 60 - 64 = 99
                Assert.Equal(99.0, tree.Back.Margin.Right, 5);
                // 97,5 - 60 - 52 < 16 → правый ряд держит прежний отступ 16
                Assert.Equal(16.0, tree.Right.Margin.Right, 5);
                // «Нет» — первое место слева, центр в центре зоны: 0,125 H - полширины 30 (T112z-e4-a)
                Assert.Equal(67.5, tree.No.Margin.Left, 5);
            });
        }

        [Fact]
        public void NoCollapsed_BackStaysInHeaderLeft()
        {
            StaRunner.Run(() =>
            {
                var tree = MakeHeaderTree();
                tree.No.Visibility = Visibility.Collapsed;
                Arrange(tree.Root);

                HeaderPlateOffsets.Apply(tree.Root, tree.No, tree.Back, tree.Profile, tree.Gear, tree.Right, tree.Header);

                Assert.True(ReferenceEquals(tree.Back.Parent, tree.Header), "без «Нет» «‹ Назад» стоит слева, в шапке");
                Assert.True(tree.Header.Children.IndexOf(tree.No) >= 0, "«Нет» остаётся в шапке");
                Assert.True(tree.Header.Children.IndexOf(tree.Back) >= 0, "«‹ Назад» вернулся в шапку");
                // 0,125 H = 97,5 минус полширины «Назад» 50
                Assert.Equal(47.5, tree.Back.Margin.Left, 5);
                Assert.Equal(16.0, tree.Right.Margin.Right, 5);
            });
        }

        [Fact]
        public void ApplyTwice_NoDuplicateChildren_BackMarginStable()
        {
            StaRunner.Run(() =>
            {
                var tree = MakeHeaderTree();
                Arrange(tree.Root);
                HeaderPlateOffsets.Apply(tree.Root, tree.No, tree.Back, tree.Profile, tree.Gear, tree.Right, tree.Header);
                HeaderPlateOffsets.Apply(tree.Root, tree.No, tree.Back, tree.Profile, tree.Gear, tree.Right, tree.Header);

                Assert.Equal(3, tree.Right.Children.Count);
                Assert.Single(tree.Header.Children);
                Assert.True(ReferenceEquals(tree.Back.Parent, tree.Right), "повторный проход не меняет раскладку");
                Assert.Equal(99.0, tree.Back.Margin.Right, 5);
            });
        }

        [Fact]
        public void MidWidth_CountsVisibleMargins_SkipsHiddenButtons()
        {
            StaRunner.Run(() =>
            {
                var tree = MakeHeaderTree();
                Arrange(tree.Root);
                HeaderPlateOffsets.Apply(tree.Root, tree.No, tree.Back, tree.Profile, tree.Gear, tree.Right, tree.Header);

                Assert.Equal(64.0, HeaderPlateOffsets.MidWidthBetweenBackAndProfile(tree.Right, tree.Back, tree.Profile), 5);

                tree.Gear.Visibility = Visibility.Collapsed;
                Assert.Equal(0.0, HeaderPlateOffsets.MidWidthBetweenBackAndProfile(tree.Right, tree.Back, tree.Profile), 5);
            });
        }

        /// <summary>Дерево шапки: сетка корня, шапка слева («Нет», «‹ Назад»), правая группа
        /// (шестерёнка с полями 12, плашка профиля). Ширины заданы явно: измерение не зависит
        /// от шаблона кнопки.</summary>
        private static (Grid Root, Grid Header, StackPanel Right, Button No, Button Back, Button Gear, Button Profile) MakeHeaderTree()
        {
            var root = new Grid { Width = RootWidth, Height = RootHeight };
            var header = new Grid();
            var right = new StackPanel { Orientation = Orientation.Horizontal };
            var no = new Button { Width = 60, Height = 30 };
            var back = new Button { Width = 100, Height = 30 };
            var gear = new Button { Width = 40, Height = 30, Margin = new Thickness(12, 0, 12, 0) };
            var profile = new Button { Width = 120, Height = 30 };
            header.Children.Add(no);
            header.Children.Add(back);
            right.Children.Add(gear);
            right.Children.Add(profile);
            root.Children.Add(header);
            root.Children.Add(right);
            return (root, header, right, no, back, gear, profile);
        }

        private static void Arrange(Grid root)
        {
            root.Measure(new Size(RootWidth, RootHeight));
            root.Arrange(new Rect(0, 0, RootWidth, RootHeight));
            root.UpdateLayout();
        }
    }
}
