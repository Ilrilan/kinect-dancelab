// T111f8sl16: безоконные проверки подвида ожидания начальной позы StartGate
// (specs/player/trial-architecture.md, задача T111f8 «Размеры файлов»): построение
// даёт скрытый планшет с заголовком «Встаньте, как призрак»; SetProgress ограничивает
// долю заполнения от 0 до 1; Layout ставит минимальную ширину планшета и шрифты от
// игровой площади, нулевой размер ничего не меняет. Поток STA (StaRunner), окно
// не создаётся — как в ProgressTrackTests.

using System;
using System.Windows;
using System.Windows.Controls;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Подвид ожидания начальной позы (T111f8sl16): построение, SetProgress, Layout.</summary>
    public class StartGateTests
    {
        /// <summary>Подвид строится в одном STA-потоке (владение WPF), окно не создаётся.</summary>
        private static void Run(Action<StartGate> body)
        {
            StaRunner.Run(() =>
            {
                var gate = new StartGate();
                gate.Build();
                body(gate);
            });
        }

        /// <summary>(а) Построение даёт скрытый планшет (S104) с заголовком
        /// «Встаньте, как призрак».</summary>
        [Fact]
        public void Build_GivesCollapsedRoot_WithGhostTitle()
        {
            Run((gate) =>
            {
                Assert.Equal(Visibility.Collapsed, gate.Root.Visibility);
                Assert.Equal("Встаньте, как призрак", gate.TitleText.Text);
            });
        }

        /// <summary>(б) SetProgress ведёт долю столбцов сетки (T110v): доля 0,25 —
        /// заполнение 0,25, тусклый фон 0,75.</summary>
        [Fact]
        public void SetProgress_SplitsColumns()
        {
            Run((gate) =>
            {
                gate.SetProgress(0.25);
                Assert.Equal(0.25, gate.FillColumn.Width.Value, 5);
                var columns = ((Grid)gate.ProgressRoot).ColumnDefinitions;
                Assert.Equal(0.75, columns[1].Width.Value, 5);
            });
        }

        /// <summary>(в) SetProgress ограничивает долю от 0 до 1 (T110v): NaN и отрицательная
        /// — ноль заполнения, больше единицы — полное заполнение.</summary>
        [Fact]
        public void SetProgress_ClampsFraction()
        {
            Run((gate) =>
            {
                gate.SetProgress(double.NaN);
                Assert.Equal(0.0, gate.FillColumn.Width.Value, 5);
                gate.SetProgress(-0.5);
                Assert.Equal(0.0, gate.FillColumn.Width.Value, 5);
                gate.SetProgress(1.5);
                Assert.Equal(1.0, gate.FillColumn.Width.Value, 5);
            });
        }

        /// <summary>(г) Нулевой размер окно ещё не передавало — раскладки нет.</summary>
        [Fact]
        public void Layout_WithZeroSize_DoesNothing()
        {
            Run((gate) =>
            {
                gate.Layout(0, 780);
                Assert.Equal(0.0, gate.Plate.MinWidth, 5);
            });
        }

        /// <summary>(д) Layout от игровой площади (S104, T109t5): ширина планшета не меньше
        /// половины ширины площади, заголовок 0,04 H, подсказка 0,028 H, полоса удержания
        /// 0,012 H.</summary>
        [Fact]
        public void Layout_SizesPlateFonts_AndHoldBar()
        {
            Run((gate) =>
            {
                gate.Layout(1000, 780);

                Assert.Equal(500, gate.Plate.MinWidth, 5);
                Assert.Equal(0.04 * 780, gate.TitleText.FontSize, 5);
                Assert.Equal(0.028 * 780, gate.Hint.FontSize, 5);
                Assert.Equal(0.012 * 780, gate.ProgressRoot.Height, 5);
            });
        }
    }
}
