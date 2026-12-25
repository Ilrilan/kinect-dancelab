// T111f8sl25: проверка вынесенного экрана «Мерки» (MeasuresScreen) без окна: подсказка
// без выбора, подсказка про измерение у нового профиля, шесть строк у измеренного,
// перенос сетки в поле содержания. Поток STA (StaRunner).

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Экран «Мерки» (T111f8sl25): таблица мерок выбранного игрока, подсказки,
    /// перенос сетки в поле содержания.</summary>
    public class MeasuresScreenTests
    {
        private static (MeasuresScreen Screen, Grid ContentPanel, Grid MeasuresGrid, List<FrameworkElement> CardsRow) Make(
            ProfileStoreState state)
        {
            var contentPanel = new Grid();
            var measuresGrid = new Grid { Visibility = Visibility.Collapsed };
            var cardsRow = new List<FrameworkElement>();
            var screen = new MeasuresScreen(
                contentPanel,
                new List<FrameworkElement?>(),
                new List<Button>(),
                _ => { },
                (_, _) => { },
                cardsRow,
                measuresGrid,
                id => state.Profiles.FirstOrDefault(p => p.Id == id));
            return (screen, contentPanel, measuresGrid, cardsRow);
        }

        /// <summary>Без выбранного игрока показана подсказка выбрать, сетка перенесена
        /// в поле содержания.</summary>
        [Fact]
        public void Rebuild_WithoutSelectionShowsHint()
        {
            StaRunner.Run(() =>
            {
                var (screen, contentPanel, measuresGrid, _) = Make(ProfileStoreState.Empty);
                screen.Rebuild(null);
                Assert.Single(measuresGrid.Children);
                var hint = Assert.IsType<TextBlock>(measuresGrid.Children[0]);
                Assert.Equal("Выберите профиль или создайте новый", hint.Text);
                Assert.True(contentPanel.Children.Contains(measuresGrid), "сетка мерок должна быть перенесена в поле содержания");
            });
        }

        /// <summary>У профиля без мерок показано, как они измеряются.</summary>
        [Fact]
        public void Rebuild_NewProfileShowsMeasuresHint()
        {
            StaRunner.Run(() =>
            {
                var profile = UserProfile.Create("Аня", "#7FD3FF",
                    new DateTime(2026, 12, 15, 10, 40, 0, DateTimeKind.Utc));
                var state = new ProfileStoreState(new[] { profile }, profile.Id);
                var (screen, _, measuresGrid, _) = Make(state);
                screen.Rebuild(profile.Id);
                var table = Assert.IsType<StackPanel>(Assert.Single(measuresGrid.Children));
                Assert.Single(table.Children);
                var hint = Assert.IsType<TextBlock>(table.Children[0]);
                Assert.StartsWith("Мерки измеряются при входе", hint.Text);
            });
        }

        /// <summary>У измеренного профиля таблица из шести строк мерок.</summary>
        [Fact]
        public void Rebuild_MeasuredProfileShowsSixRows()
        {
            StaRunner.Run(() =>
            {
                var measures = new BodyMeasures(1.72, 0.40, 0.35, 0.55, 0.90, 0.55, 10.0);
                var profile = UserProfile.Restore("id-1", "Аня", "#7FD3FF",
                    new DateTime(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc),
                    new DateTime(2026, 12, 20, 9, 0, 0, DateTimeKind.Utc),
                    new[] { measures });
                Assert.True(profile.Reference.IsValid); // страховка фикстуры
                var state = new ProfileStoreState(new[] { profile }, profile.Id);
                var (screen, _, measuresGrid, _) = Make(state);
                screen.Rebuild(profile.Id);
                var table = Assert.IsType<StackPanel>(Assert.Single(measuresGrid.Children));
                Assert.Equal(6, table.Children.Count);
            });
        }

        /// <summary>Повторная перестройка заменяет содержание, а не дописывает его.</summary>
        [Fact]
        public void Rebuild_ReplacesPreviousContent()
        {
            StaRunner.Run(() =>
            {
                var (screen, _, measuresGrid, _) = Make(ProfileStoreState.Empty);
                screen.Rebuild(null);
                screen.Rebuild(null);
                Assert.Single(measuresGrid.Children);
            });
        }

        /// <summary>Ряд карточек записи очищается при перестройке мерок.</summary>
        [Fact]
        public void Rebuild_ClearsCardsRow()
        {
            StaRunner.Run(() =>
            {
                var (screen, _, _, cardsRow) = Make(ProfileStoreState.Empty);
                cardsRow.Add(new Button());
                screen.Rebuild(null);
                Assert.Empty(cardsRow);
            });
        }
    }
}
