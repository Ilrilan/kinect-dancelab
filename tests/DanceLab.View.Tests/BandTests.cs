// T111f8l, второй круг: безоконные проверки полосы кнопок Band — сущности подвида
// BandFrame (specs/player/trial-architecture.md, T111f8 «Размеры файлов»): число кнопок
// равно переданным SetBand, слоты при смене размера (SetBand строит слоты
// StripMath.Slots от размеров корня заново). Поток STA (StaRunner), окно не создаётся —
// как в LayoutBandTests.

using System;
using System.Windows;
using System.Windows.Controls;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Полоса кнопок (T111f8l, второй круг): по факту на операцию — число кнопок
    /// и надписи в порядке SetBand, пересчёт слотов при смене размера.</summary>
    public class BandTests
    {
        /// <summary>Размеры площади тестов («Считалка», как в LayoutBandTests).</summary>
        private const double RootWidth = 1320.0;
        private const double RootHeight = 780.0;

        /// <summary>Счётчик связи с рамкой: пересчёт метрик после операций полосы.</summary>
        private sealed class Counters
        {
            public int Metrics;
        }

        /// <summary>Полоса строится и вызывается в одном STA-потоке (владение WPF): корень со
        /// строками рамки («Считалка», звёздные, как в конструкторе вида), измерен и разложен
        /// под заданный размер, связь с рамкой — счётчик метрик.</summary>
        private static (Band Band, RootGrid Root, Counters Counters) Build(double width, double height)
        {
            var counters = new Counters();
            var root = new RootGrid();
            foreach (var weight in new[] { 733, 33, 8, 164, 62 })
            {
                root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(weight, GridUnitType.Star) });
            }

            root.Measure(new Size(width, height));
            root.Arrange(new Rect(0, 0, width, height));
            var band = new Band(root, () => counters.Metrics++);
            return (band, root, counters);
        }

        /// <summary>(а) Число кнопок полосы равно числу переданных, надписи в порядке
        /// SetBand; пустая полоса кнопок не строит и сворачивается; пересчёт метрик зван.</summary>
        [Fact]
        public void SetBand_CreatesButtons_ForPassedItems()
        {
            StaRunner.Run(() =>
            {
                var (band, root, counters) = Build(RootWidth, RootHeight);
                band.SetBand(false,
                    new BandItem("Стиль", null),
                    new BandItem("Записи", null),
                    new BandItem("Настройки", null));
                Assert.Equal(3, band.BandCount);
                Assert.Equal(3, band.BandButtons.Count);
                Assert.Equal(3, band.BandPanel.Children.Count);
                Assert.Equal(new[] { "Стиль", "Записи", "Настройки" }, band.BandTitles);
                Assert.True(band.BandButtons[0].Width > 0);
                Assert.Equal(1, counters.Metrics);

                band.SetBand(false); // пустая полоса: кнопок нет, строка свёрнута
                Assert.Equal(0, band.BandCount);
                Assert.Empty(band.BandPanel.Children);
                Assert.Equal(Visibility.Collapsed, band.BandPanel.Visibility);
                Assert.Equal(2, counters.Metrics);
            });
        }

        /// <summary>(в) Слоты при смене размера: SetBand по перемеренному корню строит слоты
        /// заново — ширина первого слота другая (две кнопки: при 1320 слот шире 0,5 H и ряд
        /// центрируется со слотом 0,5 H, при 800 — слот от бокового поля). Позицию слота
        /// (Margin.Left) ставит геометрия рамки — её проверяет композиция BandFrame.</summary>
        [Fact]
        public void Resize_RebuildsSlots()
        {
            StaRunner.Run(() =>
            {
                var (band, root, counters) = Build(RootWidth, RootHeight);
                band.SetBand(false,
                    new BandItem("Стиль", null),
                    new BandItem("Записи", null));
                var widthBefore = band.BandButtons[0].Width;
                Assert.Equal(0.5 * RootHeight, widthBefore); // слот шире 0,5 H — приравнен к 0,5 H (SlotCapFrac)

                root.Measure(new Size(800, RootHeight));
                root.Arrange(new Rect(0, 0, 800, RootHeight));
                band.SetBand(false,
                    new BandItem("Стиль", null),
                    new BandItem("Записи", null));

                Assert.NotEqual(widthBefore, band.BandButtons[0].Width);
            });
        }
    }
}
