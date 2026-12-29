// SecondSceneLayersRuleTests.cs — правило окна слоёв игроков второй сцены на настоящем
// окне (S6, S7, T109ze-a7, T112a8-a): слои видимы, только когда вторая сцена показана
// и идёт парная игра. Входы правила читает само окно: secondGhost.Visibility и
// DuoAttemptOn (duo и playersCount, T107d). Показ и сворачивание второй сцены расставляет
// viewsFeature (SetViewCount, ApplySecondViewSource), как в SecondSceneSoloTests (строки
// 32 и 58); окно без Show. WPF-элементы требуют STA, факт идёт через StaRunner.
using System.Windows;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class SecondSceneLayersRuleTests
    {
        /// <summary>Показанная вторая сцена, одиночная игра (S7, T112a8-a): правило окна
        /// держит оба слоя игроков свёрнутыми, даже если они остались видимыми с прошлой
        /// парной игры — пустой слой закрашивает призрак эталона.</summary>
        [Fact]
        public void ShownSecondScene_Solo_LayersCollapsed()
        {
            StaRunner.Run(() =>
            {
                var window = new MainWindow(new Options()); // без Show: второй вид собран в конструкторе
                window.viewsFeature.SetViewCount(2); // вторая сцена показана (S1)
                window.secondUserLeft.Visibility = Visibility.Visible; // остаток прошлой парной игры
                window.secondUserRight.Visibility = Visibility.Visible;
                Assert.Equal(Visibility.Visible, window.secondGhost.Visibility);

                window.ShowSecondSceneLayers(); // правило окна: сцена показана, соло

                Assert.Equal(Visibility.Collapsed, window.secondUserLeft.Visibility);
                Assert.Equal(Visibility.Collapsed, window.secondUserRight.Visibility);
            });
        }

        /// <summary>Показанная вторая сцена, парная игра (S6, T112a8-a): правило окна
        /// показывает оба слоя игроков.</summary>
        [Fact]
        public void ShownSecondScene_Duo_LayersVisible()
        {
            StaRunner.Run(() =>
            {
                var window = new MainWindow(new Options()); // без Show: второй вид собран в конструкторе
                window.duo = true; // игра вдвоём (MainWindow.Startup.cs:228)
                window.playersCount = 2; // выбраны два игрока (MainWindow.Duo.cs:147)
                window.viewsFeature.SetViewCount(2); // вторая сцена показана (S1)
                Assert.Equal(Visibility.Visible, window.secondGhost.Visibility);

                window.ShowSecondSceneLayers(); // правило окна: сцена показана, вдвоём

                Assert.Equal(Visibility.Visible, window.secondUserLeft.Visibility);
                Assert.Equal(Visibility.Visible, window.secondUserRight.Visibility);
            });
        }

        /// <summary>Свёрнутая вторая сцена, парная игра (S136, T112a8-a): правило окна
        /// держит слои свёрнутыми — над свёрнутой сценой слоёв не остаётся.</summary>
        [Fact]
        public void CollapsedSecondScene_Duo_LayersCollapsed()
        {
            StaRunner.Run(() =>
            {
                var window = new MainWindow(new Options()); // без Show: второй вид собран в конструкторе
                window.duo = true; // игра вдвоём (MainWindow.Startup.cs:228)
                window.playersCount = 2; // выбраны два игрока (MainWindow.Duo.cs:147)
                window.viewsFeature.SetViewCount(2); // показ: сцена видна
                window.viewsFeature.SetViewCount(1); // один ракурс: панель скрыта
                window.viewsFeature.ApplySecondViewSource(); // сворачивает вторую сцену (S136)
                Assert.Equal(Visibility.Collapsed, window.secondGhost.Visibility);

                window.ShowSecondSceneLayers(); // правило окна: сцена свёрнута, слои скрыты

                Assert.Equal(Visibility.Collapsed, window.secondUserLeft.Visibility);
                Assert.Equal(Visibility.Collapsed, window.secondUserRight.Visibility);
            });
        }
    }
}
