// T111f8sl7: проверка размеров и шрифтов полной настройки от игровой площади
// (SceneSetupMetrics, тело UpdateSceneSetupMetrics, вынесено из PreGameChrome.SceneSetup.cs):
// макет 16:9 и 0,20 высоты, колонка не меньше 0,34 ширины, шрифты строк, отступы верхней
// полосы. Без окна, WPF-элементы в STA-потоке.

using System.Windows;
using System.Windows.Controls;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Размеры полной настройки (S112, T109t4, T110s2, T111f8sl7): правила
    /// долей площади для макета, колонки, шрифтов и верхней полосы.</summary>
    public class SceneSetupMetricsTests
    {
        private static (Canvas view, Border frame, StackPanel texts, TextBlock hint, TextBlock counter,
            TextBlock passLine, TextBlock pointLine, TextBlock result, TextBlock placeTitle,
            TextBlock placeRemaining, TextBlock[] lowLines, StackPanel topStrip) MakeControls()
        {
            var view = new Canvas();
            var frame = new Border();
            var texts = new StackPanel();
            var hint = new TextBlock();
            var counter = new TextBlock();
            var passLine = new TextBlock();
            var pointLine = new TextBlock();
            var result = new TextBlock();
            var placeTitle = new TextBlock();
            var placeRemaining = new TextBlock();
            var lowLines = new[] { new TextBlock(), new TextBlock(), new TextBlock() };
            var topStrip = new StackPanel();
            return (view, frame, texts, hint, counter, passLine, pointLine, result,
                placeTitle, placeRemaining, lowLines, topStrip);
        }

        private static void Apply(double width, double height, ref (Canvas view, Border frame, StackPanel texts,
            TextBlock hint, TextBlock counter, TextBlock passLine, TextBlock pointLine, TextBlock result,
            TextBlock placeTitle, TextBlock placeRemaining, TextBlock[] lowLines, StackPanel topStrip) controls)
        {
            SceneSetupMetrics.Apply(width, height, controls.view, controls.frame, controls.texts, controls.hint,
                controls.counter, controls.passLine, controls.pointLine, controls.result, controls.placeTitle,
                controls.placeRemaining, controls.lowLines, controls.topStrip);
        }

        /// <summary>Макет телевизора: высота 0,20 площади, ширина 16:9 (S112, T109t4).</summary>
        [Fact]
        public void Apply_SizesMockAsSixteenNinthOfFifthHeight()
        {
            StaRunner.Run(() =>
            {
                var controls = MakeControls();
                Apply(500, 200, ref controls);
                Assert.Equal(0.20 * 200, controls.view.Height, 6);
                Assert.Equal(0.20 * 200 * 16.0 / 9.0, controls.view.Width, 6);
            });
        }

        /// <summary>Колонка текста шириной не меньше 0,34 ширины площади (T109t4).</summary>
        [Fact]
        public void Apply_SetsColumnMinimumWidth()
        {
            StaRunner.Run(() =>
            {
                var controls = MakeControls();
                Apply(500, 200, ref controls);
                Assert.Equal(0.34 * 500, controls.texts.MinWidth, 6);
            });
        }

        /// <summary>Шрифты: подсказка 0,03 H полужирным, счётчик и строки 0,023 H,
        /// результат 0,03 H (S112, T109t4; ux-scene 1, T112z-e3-b).</summary>
        [Fact]
        public void Apply_SetsHintCounterAndResultFonts()
        {
            StaRunner.Run(() =>
            {
                var controls = MakeControls();
                Apply(500, 200, ref controls);
                Assert.Equal(0.03 * 200, controls.hint.FontSize, 6);
                Assert.Equal(FontWeights.SemiBold, controls.hint.FontWeight);
                Assert.Equal(0.023 * 200, controls.counter.FontSize, 6);
                Assert.Equal(0.023 * 200, controls.passLine.FontSize, 6);
                Assert.Equal(0.023 * 200, controls.pointLine.FontSize, 6);
                Assert.Equal(0.03 * 200, controls.result.FontSize, 6); // результат крупнее инструкции (ux-scene 1, T112z-e3-b)
            });
        }

        /// <summary>Шаг места: заголовок 0,03 H полужирным, вторая строка 0,026 H с
        /// промежутком 0,012 H (S128, T110af3a).</summary>
        [Fact]
        public void Apply_SetsPlaceHintFonts()
        {
            StaRunner.Run(() =>
            {
                var controls = MakeControls();
                Apply(500, 200, ref controls);
                Assert.Equal(0.03 * 200, controls.placeTitle.FontSize, 6);
                Assert.Equal(FontWeights.SemiBold, controls.placeTitle.FontWeight);
                Assert.Equal(0.026 * 200, controls.placeRemaining.FontSize, 6);
                Assert.Equal(0.012 * 200, controls.placeRemaining.Margin.Top, 6);
            });
        }

        /// <summary>Инструкция «Точность низка»: три строки 0,026 H, первая с промежутком
        /// 0,012 H, дальше 0,006 H (S130, T110af3a).</summary>
        [Fact]
        public void Apply_SetsLowInstructionLineFonts()
        {
            StaRunner.Run(() =>
            {
                var controls = MakeControls();
                Apply(500, 200, ref controls);
                Assert.Equal(0.026 * 200, controls.lowLines[0].FontSize, 6);
                Assert.Equal(0.012 * 200, controls.lowLines[0].Margin.Top, 6);
                Assert.Equal(0.006 * 200, controls.lowLines[1].Margin.Top, 6);
                Assert.Equal(0.006 * 200, controls.lowLines[2].Margin.Top, 6);
            });
        }

        /// <summary>Верхняя полоса шага показов: 0,12 высоты, отступ 0,02 ширины слева и
        /// справа, 0,154 высоты сверху; строки колонки с промежутком 0,012 H (T110y3b).</summary>
        [Fact]
        public void Apply_SetsTopStripGeometryAndRowGaps()
        {
            StaRunner.Run(() =>
            {
                var controls = MakeControls();
                Apply(500, 200, ref controls);
                Assert.Equal(0.12 * 200, controls.topStrip.Height, 6);
                Assert.Equal(0.02 * 500, controls.topStrip.Margin.Left, 6);
                Assert.Equal(0.154 * 200, controls.topStrip.Margin.Top, 6);
                Assert.Equal(VerticalAlignment.Top, controls.topStrip.VerticalAlignment);
                Assert.Equal(0.012 * 200, controls.passLine.Margin.Top, 6);
                Assert.Equal(0.012 * 200, controls.pointLine.Margin.Top, 6);
                Assert.Equal(0.012 * 200, controls.result.Margin.Top, 6);
            });
        }
    }
}
