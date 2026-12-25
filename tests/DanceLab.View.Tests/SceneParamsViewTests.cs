// T111f8pg3: безоконные проверки подвида таблицы «Параметры сцены» (S117, T109t1): девять
// колонок, чередование звёздных и нулевых с первой звёздной. Поток STA (StaRunner), окно
// не создаётся — как в TutorialViewTests.

using System;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Подвид таблицы «Параметры сцены» (T111f8pg3): построение колонок.</summary>
    public class SceneParamsViewTests
    {
        /// <summary>Подвид строится в одном STA-потоке (владение WPF); таблица приходит
        /// параметром.</summary>
        private static void Run(Action<Grid> body)
        {
            StaRunner.Run(() =>
            {
                var table = new Grid();
                _ = new SceneParamsView(table);
                body(table);
            });
        }

        /// <summary>(а) У таблицы девять колонок: пять слотов и четыре зазора (S117, T109t1).</summary>
        [Fact]
        public void Build_TableHasNineColumns()
        {
            Run(table => Assert.Equal(9, table.ColumnDefinitions.Count));
        }

        /// <summary>(б) Звёздные и нулевые чередуются, начиная со звёздной.</summary>
        [Fact]
        public void Build_StarAndZeroColumnsAlternateStartingWithStar()
        {
            Run(table =>
            {
                Assert.Equal(GridUnitType.Star, table.ColumnDefinitions[0].Width.GridUnitType);
                for (var i = 0; i < table.ColumnDefinitions.Count; i++)
                {
                    var expected = i % 2 == 0 ? GridUnitType.Star : GridUnitType.Pixel;
                    Assert.Equal(expected, table.ColumnDefinitions[i].Width.GridUnitType);
                }
            });
        }
    }
}
