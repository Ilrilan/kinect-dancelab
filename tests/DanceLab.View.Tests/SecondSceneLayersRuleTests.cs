// SecondSceneLayersRuleTests.cs — правило окна слоёв игроков второй сцены на настоящем
// окне (S6, S7, T109ze-a7, T112a8-a): слои видимы, только когда вторая сцена показана
// и идёт парная игра. Входы правила читает само окно: secondGhost.Visibility и
// DuoAttemptOn (duo и playersCount, T107d). Показ и сворачивание второй сцены расставляет
// viewsFeature (SetViewCount, ApplySecondViewSource), как в фактах SecondSceneSoloTests
// (SoloTick_SecondSceneVisible_ReferenceReceived_EmptyLayersHidden,
// Media2Failed_Solo_EmptyLayersHidden_SecondSceneKeepsReference); окно без Show.
// WPF-элементы требуют STA, факт идёт через StaRunner.
using System.Windows;
using DanceLab.Core.Canonical;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class SecondSceneLayersRuleTests
    {
        /// <summary>Канонический кадр-пустышка в момент tSec: кости без валидных значений (T112z-e5).</summary>
        private static CanonicalFrame Frame(double tSec) => new CanonicalFrame(tSec,
            new double[CanonicalFrame.BoneCount * 3], new bool[CanonicalFrame.BoneCount],
            0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0);

        /// <summary>Показанная вторая сцена, одиночная игра (S7, T112a8-a): правило окна
        /// держит оба слоя игроков свёрнутыми, даже если они остались видимыми с прошлой
        /// парной игры — пустой слой закрашивает призрак эталона.</summary>
        [Fact]
        public void ShownSecondScene_Solo_LayersCollapsed()
        {
            StaRunner.Run(() =>
            {
                var window = new MainWindow(new Options()); // без Show: второй вид собран в конструкторе
                window.timer.Stop(); // конструктор запустил таймер тика: тик не должен менять входы правила (ревью T112a8-a)
                window.viewsFeature.SetViewCount(2); // вторая сцена показана (S1)
                window.secondUserLeft.Visibility = Visibility.Visible; // остаток прошлой парной игры
                window.secondUserRight.Visibility = Visibility.Visible;
                Assert.Equal(Visibility.Visible, window.secondGhost.Visibility);

                window.ShowSecondSceneLayers(); // правило окна: сцена показана, соло

                Assert.Equal(Visibility.Collapsed, window.secondUserLeft.Visibility);
                Assert.Equal(Visibility.Collapsed, window.secondUserRight.Visibility);
            });
        }

        /// <summary>Показанная вторая сцена, парная игра (S6, T112a8-a): контроллер второго
        /// вида сам зовёт правило окна при смене показа, без ручного вызова слои игроков
        /// видимы. T112z-e5: правило уточнено — слой игрока видим при кадре его тела
        /// (пустой слой закрашивал вторую сцену), поэтому факт подаёт кадры обоих игроков;
        /// ожидания прежние.</summary>
        [Fact]
        public void ShownSecondScene_Duo_PlayersWithBodies_LayersVisible()
        {
            StaRunner.Run(() =>
            {
                var window = new MainWindow(new Options()); // без Show: второй вид собран в конструкторе
                window.timer.Stop(); // конструктор запустил таймер тика: тик не должен менять входы правила (ревью T112a8-a)
                window.duo = true; // игра вдвоём (MainWindow.Startup.cs:231)
                window.playersCount = 2; // выбраны два игрока (MainWindow.Duo.cs:147)
                window.duoPlayers[0].LastFrame = Frame(1.0); // оба тела в кадре: слои кормятся (S6, T112z-e5)
                window.duoPlayers[1].LastFrame = Frame(1.0);
                Assert.Equal(Visibility.Collapsed, window.secondUserLeft.Visibility); // исходное состояние, на которое опирается факт (правило зовётся сменой показа, а не самим фактом)
                Assert.Equal(Visibility.Collapsed, window.secondUserRight.Visibility);
                window.viewsFeature.SetViewCount(2); // вторая сцена показана (S1): контроллер сам зовёт правило окна
                Assert.Equal(Visibility.Visible, window.secondGhost.Visibility);
                Assert.Equal(Visibility.Visible, window.secondUserLeft.Visibility); // правило вызвано сменой показа, не фактом
                Assert.Equal(Visibility.Visible, window.secondUserRight.Visibility);
            });
        }

        /// <summary>Свёрнутая вторая сцена, парная игра (S136, T112a8-a): контроллер второго
        /// вида сам зовёт правило окна при смене показа, над свёрнутой сценой слоёв не
        /// остаётся.</summary>
        [Fact]
        public void CollapsedSecondScene_Duo_LayersCollapsed()
        {
            StaRunner.Run(() =>
            {
                var window = new MainWindow(new Options()); // без Show: второй вид собран в конструкторе
                window.timer.Stop(); // конструктор запустил таймер тика: тик не должен менять входы правила (ревью T112a8-a)
                window.duo = true; // игра вдвоём (MainWindow.Startup.cs:231)
                window.playersCount = 2; // выбраны два игрока (MainWindow.Duo.cs:147)
                window.duoPlayers[0].LastFrame = Frame(1.0); // тела в кадре: слои видимы после показа (T112z-e5)
                window.duoPlayers[1].LastFrame = Frame(1.0);
                window.viewsFeature.SetViewCount(2); // показ: сцена видна
                window.viewsFeature.SetViewCount(1); // один ракурс: панель скрыта, показ сцены ещё прежний
                Assert.Equal(Visibility.Visible, window.secondGhost.Visibility); // промежуточное состояние, на которое опирается следующий шаг: вторая сцена ещё показана
                // перед сворачиванием: после показа второй сцены слои игроков видимы
                Assert.Equal(Visibility.Visible, window.secondUserLeft.Visibility);
                Assert.Equal(Visibility.Visible, window.secondUserRight.Visibility);
                window.viewsFeature.ApplySecondViewSource(); // сворачивает вторую сцену (S136): контроллер сам зовёт правило окна
                Assert.Equal(Visibility.Collapsed, window.secondGhost.Visibility);
                Assert.Equal(Visibility.Collapsed, window.secondUserLeft.Visibility); // правило вызвано сменой показа, не фактом
                Assert.Equal(Visibility.Collapsed, window.secondUserRight.Visibility);
            });
        }
    }
}
