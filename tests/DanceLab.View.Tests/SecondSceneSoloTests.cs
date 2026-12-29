// SecondSceneSoloTests.cs — вторая сцена второго вида в одиночной игре на настоящем окне
// (S2, S7, T109ze-a5): без сенсора и без настоящих данных, на заглушках, как в
// SecondSceneDuoTests. Регрессия пустого рисунка второй сцены: слои игроков парной игры
// лежат в строке 1 secondViewHost поверх secondGhost (WindowViewParts) и показываются
// вместе со второй сценой, но в одиночной игре не кормятся кадрами (кормит зоны только
// вдвоём, DuoZoneRenderer), а пустой GhostCanvas рисует непрозрачный фон на весь холст
// прежде порога 50 пикселей — два пустых слоя закрашивали вторую сцену, и фигур не было
// видно. Слои пусты и не показываются: secondGhost виден, эталон получен и кадр сцены
// посчитан (габарит эталона непуст, как читает UiStartGateRegression), слои свёрнуты.
// Оба пути одиночной игры: обычный тик со вторым видом и отказ файла второй камеры
// (Media2Failed). WPF-элементы требуют STA, факт идёт через StaRunner.
using System.Windows;
using DanceLab.Core.Canonical;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class SecondSceneSoloTests
    {
        /// <summary>Тик одиночной игры на настоящем окне (S2, S7, T109ze-a5): secondGhost
        /// виден, эталон получен и кадр сцены посчитан (габарит эталона непуст), пустые слои
        /// игроков парной игры свёрнуты и не закрывают вторую сцену своим фоном.</summary>
        [Fact]
        public void SoloTick_SecondSceneVisible_ReferenceReceived_EmptyLayersHidden()
        {
            StaRunner.Run(() =>
            {
                var window = new MainWindow(new Options()); // без Show: второй вид собран в конструкторе
                _ = window.attemptFeature; // сборка игрового экрана: SetGhostUser тика не падает (T109ze-b2)
                window.track = Track(); // заглушка эталона вместо записи: данных в репозитории нет
                window.viewsFeature.SetViewCount(2); // второй вид включён: вторая сцена показана (S1)
                Arrange(window.secondGhost, 256, 141); // размеры холстов без окна: компоновка не идёт
                Arrange(window.secondUserLeft, 256, 141);
                Arrange(window.secondUserRight, 256, 141);

                window.OnTick(); // тик второй сцены: эталон и кадр (UpdateSecondSceneView)

                Assert.Equal(Visibility.Visible, window.secondGhost.Visibility); // холст виден
                Assert.False(window.secondGhost.ReferenceBounds().IsEmpty,
                    "эталон второй сцены не получен или кадр не посчитан");
                Assert.Equal(Visibility.Collapsed, window.secondUserLeft.Visibility);
                Assert.Equal(Visibility.Collapsed, window.secondUserRight.Visibility);
            });
        }

        /// <summary>Отказ файла второй камеры в одиночной игре (S1, S133, T109ze-a5): после
        /// Media2Failed пустые слои игроков парной игры не показываются и не закрывают вторую
        /// сцену, secondGhost виден, после тика получил эталон и кадр (габарит непуст).</summary>
        [Fact]
        public void Media2Failed_Solo_EmptyLayersHidden_SecondSceneKeepsReference()
        {
            StaRunner.Run(() =>
            {
                var window = new MainWindow(new Options()); // без Show: обработчики носителей собраны
                _ = window.attemptFeature; // сборка игрового экрана: SetGhostUser тика не падает (T109ze-b2)
                window.track = Track(); // заглушка эталона вместо записи: данных в репозитории нет
                window.viewsFeature.SetViewCount(2); // второй вид включён: вторая сцена показана (S1)
                Arrange(window.secondGhost, 256, 141); // размеры холстов без окна: компоновка не идёт
                Arrange(window.secondUserLeft, 256, 141);
                Arrange(window.secondUserRight, 256, 141);

                window.carrierEvents.Media2Failed("нет файла второй камеры"); // отказ носителя второго вида

                Assert.Equal(Visibility.Collapsed, window.secondUserLeft.Visibility);
                Assert.Equal(Visibility.Collapsed, window.secondUserRight.Visibility);
                Assert.Equal(Visibility.Visible, window.secondGhost.Visibility);

                window.OnTick(); // тик второй сцены: эталон и кадр приходят secondGhost

                Assert.False(window.secondGhost.ReferenceBounds().IsEmpty,
                    "эталон второй сцены не получен или кадр не посчитан");
            });
        }

        private static void Arrange(FrameworkElement element, double width, double height)
        {
            element.Measure(new Size(width, height));
            element.Arrange(new Rect(0, 0, width, height));
        }

        /// <summary>Кадр эталона в момент tSec: все кости валидны, двойник
        /// SecondSceneDuoTests.</summary>
        private static CanonicalFrame Frame(double tSec, double rootHeight = 1.5)
        {
            var bones = new double[CanonicalFrame.BoneCount * 3];
            var valid = new bool[CanonicalFrame.BoneCount];
            for (var i = 0; i < valid.Length; i++)
            {
                valid[i] = true;
            }

            return new CanonicalFrame(tSec, bones, valid, 0.0, 0.0, 0.0, 0.0, 0.0, rootHeight, 0.0);
        }

        /// <summary>Эталон из двух кадров стойки на 0 и 1 с: сэмплер зажимает на крайний кадр.</summary>
        private static CanonicalTrack Track()
        {
            return new CanonicalTrack(25.0, 0.8, new[] { Frame(0.0), Frame(1.0) });
        }
    }
}
