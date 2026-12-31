// SecondViewLayoutTests.cs — чистые функции окна второго вида (T109ze-a2, T112a8-a):
// числа правила S5 и видимость слоёв игроков второй сцены (UserLayersVisible, S6, S7)
// без окна и без STA. Базовый размер при одной и двух частях, ужатие по высоте панели
// сцены, граница парной игры при нулевой панели сцены, нули на плохом входе и при
// пределе высоты ниже рамки, видимость при четырёх сочетаниях показа сцены и парной
// игры. Окно не создаётся, носители не создаются.
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class SecondViewLayoutTests
    {
        [Fact]
        public void Panel800x600_TwoParts_Width256_Part141_75_Window287_5()
        {
            var layout = SecondViewLayout.Compute(800, 600, 2, 0);

            Assert.Equal(256.0, layout.Width, 3); // 32 процента ширины панели сцены (S5)
            Assert.Equal(141.75, layout.PartHeight, 3); // часть — 16:9 от содержимого: (256 − 4) × 9 / 16 (S5)
            Assert.Equal(287.5, layout.PartHeight * 2 + SecondViewLayout.FrameBorderPx, 3); // окно из двух частей с рамкой (S1)
        }

        [Fact]
        public void Panel800x600_OnePart_Window145_75()
        {
            var layout = SecondViewLayout.Compute(800, 600, 1, 0);

            Assert.Equal(256.0, layout.Width, 3);
            Assert.Equal(141.75, layout.PartHeight, 3);
            Assert.Equal(145.75, layout.PartHeight + SecondViewLayout.FrameBorderPx, 3); // окно из одной части с рамкой
        }

        [Fact]
        public void Panel400x150_TwoParts_WindowNotAbove135_WidthShrinks()
        {
            var layout = SecondViewLayout.Compute(400, 150, 2, 0);

            var window = layout.PartHeight * 2 + SecondViewLayout.FrameBorderPx;
            Assert.True(layout.Width < 128.0, "ширина не ужалась: " + layout.Width); // граница 90 процентов панели (135) ужает 128 до 120,444
            Assert.True(window <= 135.0, "окно выше 135: " + window); // окно не выше 90 процентов высоты панели сцены (S5)
        }

        [Fact]
        public void Duo_Panel600x0_Center300_WidthPositive_WindowNotAbove200()
        {
            var layout = SecondViewLayout.Compute(600, 0, 2, 300);

            var window = layout.PartHeight * 2 + SecondViewLayout.FrameBorderPx;
            Assert.True(layout.Width > 0, "ширина нулевая при нуле высоты панели сцены"); // правило duo работает и без высоты панели (S5)
            Assert.True(window <= 200.0, "окно выше 200: " + window); // не выше двух третей средней колонки (S5, T109zg)
        }

        [Fact]
        public void PanelWidth_ZeroOrNaN_AllOutputsZero()
        {
            var zero = SecondViewLayout.Compute(0, 600, 2, 0);
            var notNumber = SecondViewLayout.Compute(double.NaN, 600, 2, 0);

            Assert.Equal(0.0, zero.Width, 3); // панели нет: размеры не назначаем
            Assert.Equal(0.0, zero.PartHeight, 3);
            Assert.Equal(0.0, notNumber.Width, 3); // ширина не число: то же правило
            Assert.Equal(0.0, notNumber.PartHeight, 3);
        }

        /// <summary>Предел высоты ниже рамки 4 пикселя (T109ze-a6, SecondViewLayout.cs:56-64):
        /// обратная формула от предела даёт неположительную часть, выход нули. Два источника
        /// предела: 90 процентов положительной высоты панели сцены (панель высотой 3 пикселя
        /// даёт предел 2,7) и две трети средней колонки парной игры (duoCenter 3 пикселя
        /// дают предел 2).</summary>
        [Fact]
        public void HeightLimit_BelowFrame_AllOutputsZero()
        {
            var panel = SecondViewLayout.Compute(800, 3, 2, 0); // предел 0,9 высоты панели: 2,7 ниже рамки 4
            var duo = SecondViewLayout.Compute(800, 0, 2, 3); // предел две трети duoCenter: 2 ниже рамки 4

            Assert.Equal(0.0, panel.Width, 3); // граница ниже рамки: окна нет
            Assert.Equal(0.0, panel.PartHeight, 3);
            Assert.Equal(0.0, duo.Width, 3); // тот же выход при пределе парной игры
            Assert.Equal(0.0, duo.PartHeight, 3);
        }

        /// <summary>Видимость слоёв игроков второй сцены, сочетания входов (S6, S7,
        /// T109ze-a7, T112a8-a): слои видимы, только когда вторая сцена показана, идёт
        /// парная игра и у игрока есть кадр (T112z-e5-b; ревью T112z-e5-c — трёхвходовая
        /// перегрузка одна, двухвходовой больше нет). Решение зовёт ShowSecondSceneLayers.</summary>
        [Fact]
        public void UserLayersVisible_Combinations_SceneDuoFrame()
        {
            Assert.False(SecondViewLayout.UserLayersVisible(secondSceneShown: false, duoAttemptOn: false, playerHasFrame: true));
            Assert.False(SecondViewLayout.UserLayersVisible(secondSceneShown: false, duoAttemptOn: true, playerHasFrame: true)); // сцена свёрнута: слои скрыты (T112a8-a)
            Assert.False(SecondViewLayout.UserLayersVisible(secondSceneShown: true, duoAttemptOn: false, playerHasFrame: true)); // соло: слои скрыты (S7)
            Assert.True(SecondViewLayout.UserLayersVisible(secondSceneShown: true, duoAttemptOn: true, playerHasFrame: true)); // вдвоём, кадр есть: слои видимы (S6)
            Assert.False(SecondViewLayout.UserLayersVisible(secondSceneShown: true, duoAttemptOn: true, playerHasFrame: false)); // без кадра: слой скрыт (ux-game-duo, замечание 3)
        }
    }
}
