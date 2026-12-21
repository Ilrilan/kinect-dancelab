// T111f8l, второй круг: безоконные проверки композиции рамки BandFrame — подвида
// PreGameChrome (specs/player/trial-architecture.md, T111f8 «Размеры файлов»): порядок
// Attach в корневой сетке, UseBandFrame (выход из рамки с очисткой полосы и рядов и
// сбросом строки состояния), индикатор листания по наличию страниц, устойчивость метрик
// при нулевом размере. Полоса и ряды — сущности Band и ContentRows, их проверки —
// BandTests и ContentRowsTests, текст строки состояния — StatusTextsTests. Поток STA
// (StaRunner), окно не создаётся — как в LayoutBandTests.

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Композиция рамки (T111f8l, второй круг): по факту на операцию — порядок
    /// элементов в каркасе, сброс UseBandFrame, показ индикатора по страницам, устойчивость
    /// метрик к нулевому размеру.</summary>
    public class BandFrameTests
    {
        /// <summary>Размеры площади тестов («Считалка», как в LayoutBandTests).</summary>
        private const double RootWidth = 1320.0;
        private const double RootHeight = 780.0;

        /// <summary>Счётчики связей с видом: строка состояния, общий пересчёт размеров,
        /// геометрия карточки записи; текущий экран и наличие листаемого списка.</summary>
        private sealed class Counters
        {
            public int StatusLines;
            public int GridMetrics;
            public int RecordCards;
            public PreGameScreen Screen = PreGameScreen.Menu;
            public bool HasPages = true;
        }

        /// <summary>Рамка строится и вызывается в одном STA-потоке (владение WPF): корень со
        /// строками рамки («Считалка», звёздные, как в конструкторе вида), измерение и
        /// раскладка под заданный размер, Attach; полоса и ряды — Band и ContentRows.</summary>
        private static (BandFrame Frame, RootGrid Root, Grid Content, Counters Counters) Build(double width, double height)
        {
            var counters = new Counters();
            var root = new RootGrid();
            foreach (var weight in new[] { 733, 33, 8, 164, 62 })
            {
                root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(weight, GridUnitType.Star) });
            }

            root.Measure(new Size(width, height));
            root.Arrange(new Rect(0, 0, width, height));

            var content = new Grid();
            var frame = new BandFrame(
                root,
                new Grid(),
                new TextBlock(),
                content,
                text => counters.StatusLines++,
                () => counters.GridMetrics++,
                () => counters.RecordCards++,
                () => counters.Screen,
                () => counters.HasPages);
            frame.Attach();
            return (frame, root, content, counters);
        }

        /// <summary>(а) После Attach элементы рамки в каркасе в прежнем порядке (поле
        /// содержания, полоса, холст индикатора) — порядок построения вида сохранён.</summary>
        [Fact]
        public void Attach_AddsFrameElements_InFormerOrder()
        {
            StaRunner.Run(() =>
            {
                var (frame, root, content, _) = Build(RootWidth, RootHeight);
                Assert.Equal(3, root.Children.Count);
                Assert.Same(content, root.Children[0]);
                Assert.Same(frame.BandPanel, root.Children[1]);
                Assert.IsType<Canvas>(root.Children[2]);
            });
        }

        /// <summary>UseBandFrame(false) после полосы и ряда карточек: рамка погасла, полоса
        /// и ряды очищены, поле содержания пусто и свёрнуто, строка состояния сброшена
        /// (T110y1b).</summary>
        [Fact]
        public void UseBandFrameOff_ClearsBandAndRows_AndResetsStatusLine()
        {
            StaRunner.Run(() =>
            {
                var (frame, root, content, counters) = Build(RootWidth, RootHeight);
                frame.UseBandFrame(true);
                frame.SetBand(false, new BandItem("Стиль", null), new BandItem("Записи", null));
                frame.PlaceCardsRow(new List<FrameworkElement> { new Border() }, paged: false);
                Assert.True(frame.IsBandFrame);
                Assert.NotEmpty(frame.BandPanel.Children);

                frame.UseBandFrame(false);
                Assert.False(frame.IsBandFrame);
                Assert.Empty(frame.BandPanel.Children);
                Assert.Equal(Visibility.Collapsed, frame.BandPanel.Visibility);
                Assert.Empty(frame.CardsRowElements);
                Assert.Empty(content.Children);
                Assert.Equal(Visibility.Collapsed, content.Visibility);
                Assert.Equal(1, counters.StatusLines); // строка состояния сброшена пустой
            });
        }

        /// <summary>(б) SetPageIndicator показывает индикатор, когда есть листаемый список
        /// и страница вперёд, прячет без страниц и без листаемого списка.</summary>
        [Fact]
        public void SetPageIndicator_ShowsAndHides_ByPages()
        {
            StaRunner.Run(() =>
            {
                var (frame, root, content, counters) = Build(RootWidth, RootHeight);
                frame.UseBandFrame(true);
                Assert.False(frame.PageIndicatorVisible);

                counters.HasPages = true;
                frame.SetPageIndicator(true, false, 0.5, 0.0);
                Assert.True(frame.PageIndicatorVisible);

                frame.SetPageIndicator(false, false, 0.0, 0.0);
                Assert.False(frame.PageIndicatorVisible);

                counters.HasPages = false;
                frame.SetPageIndicator(true, false, 0.5, 0.0);
                Assert.False(frame.PageIndicatorVisible);
            });
        }

        /// <summary>(г) Метрики при нулевом размере: ApplyBandFrameMetrics без разметки окна
        /// оставляет звёздные строки и не бросает; геометрии BandFrameGeometry при нулевой
        /// ширине кнопку, подпись ряда и карточку не трогают; вызовы с пустыми списками —
        /// без действий и без исключений.</summary>
        [Fact]
        public void ZeroSize_MetricsStayStable()
        {
            StaRunner.Run(() =>
            {
                var (emptyFrame, emptyRoot, _, _) = Build(0.0, 0.0);
                emptyFrame.UseBandFrame(true);
                Assert.True(emptyRoot.RowDefinitions[0].Height.IsStar);

                var (frame, root, content, _) = Build(RootWidth, RootHeight);
                frame.UseBandFrame(true);
                frame.SetBand(false, new BandItem("Стиль", null), new BandItem("Записи", null));
                var card = new Border();
                frame.PlaceCardsRow(new List<FrameworkElement> { card }, paged: false);
                var buttonWidth = frame.BandButtons[0].Width;
                var buttonLeft = frame.BandButtons[0].Margin.Left;
                var cardWidth = card.Width;
                var cardTop = card.Margin.Top;

                BandFrameGeometry.UpdateBandButtonsGeometry(frame.BandButtons, false, 0, RootHeight);
                BandFrameGeometry.UpdateContentRowGeometry(frame.ContentRowElements, 0, RootHeight);
                BandFrameGeometry.UpdateCardsRowGeometry(frame.CardsRowElements, false, 0, RootHeight, frame.BandPanel, content);
                Assert.Equal(buttonWidth, frame.BandButtons[0].Width);
                Assert.Equal(buttonLeft, frame.BandButtons[0].Margin.Left);
                Assert.Equal(cardWidth, card.Width);
                Assert.Equal(cardTop, card.Margin.Top);

                // пустые списки: выход без действий, исключений нет
                BandFrameGeometry.UpdateBandButtonsGeometry(new List<Button>(), false, RootWidth, RootHeight);
                BandFrameGeometry.UpdateContentRowGeometry(new List<FrameworkElement?>(), RootWidth, RootHeight);
                BandFrameGeometry.UpdateCardsRowGeometry(new List<FrameworkElement>(), false, RootWidth, RootHeight, frame.BandPanel, content);
            });
        }
    }
}
