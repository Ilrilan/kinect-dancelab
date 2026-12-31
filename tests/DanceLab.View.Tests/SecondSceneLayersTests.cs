// Проверки правила слоёв игроков второй сцены окна (T112z-e5, ux-game-duo замечание 3):
// слой игрока без кадра скрыт — пустой GhostCanvas закрашивает вторую сцену непрозрачным
// фоном, и после потери игрока (game-duo-lost, duel S8) обе части окна второго вида
// рисуются, как в game-duo. Окно в тестовом хосте без Show, поток STA (StaRunner),
// коллекция MainWindowSerial — как в FlowCameraStepsTests.

using System;
using System.Windows;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    [Collection("MainWindowSerial")]
    public class SecondSceneLayersTests
    {
        /// <summary>Окно без Show; режим пары ставится поверхностью входа (IDuoEntryHost).</summary>
        private static MainWindow CreateWindow()
        {
            var window = new MainWindow(new Options());
            return window;
        }

        /// <summary>Канонический кадр-пустышка в момент tSec: кости без валидных значений.</summary>
        private static CanonicalFrame Frame(double tSec) => new CanonicalFrame(tSec,
            new double[CanonicalFrame.BoneCount * 3], new bool[CanonicalFrame.BoneCount],
            0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0);

        /// <summary>Игра вдвоём, вторая сцена показана; кадры игроков — вход правила.</summary>
        private static MainWindow CreateDuoWindow(CanonicalFrame? left, CanonicalFrame? right)
        {
            var window = CreateWindow();
            ((IDuoEntryHost)window).Duo = true;
            window.playersCount = 2;
            window.secondGhost.Visibility = Visibility.Visible;
            window.duoPlayers[0].LastFrame = left;
            window.duoPlayers[1].LastFrame = right;
            return window;
        }

        /// <summary>Оба игрока в кадре: оба слоя видны, как в game-duo (S6, T109ze-b).</summary>
        [Fact]
        public void DuoPlayersWithBodies_BothLayersVisible()
        {
            StaRunner.Run(() =>
            {
                var window = CreateDuoWindow(Frame(1.0), Frame(1.0));

                window.ShowSecondSceneLayers();

                Assert.Equal(Visibility.Visible, window.secondUserLeft.Visibility);
                Assert.Equal(Visibility.Visible, window.secondUserRight.Visibility);
            });
        }

        /// <summary>Правый игрок потерян (game-duo-lost, S8): его слой скрыт — пустой слой
        /// закрашивал вторую сцену непрозрачным фоном (T112z-e5); слой левого на месте.</summary>
        [Fact]
        public void DuoPlayerWithoutBody_HisLayerHidden_PartnerLayerVisible()
        {
            StaRunner.Run(() =>
            {
                var window = CreateDuoWindow(Frame(1.0), null);

                window.ShowSecondSceneLayers();

                Assert.Equal(Visibility.Visible, window.secondUserLeft.Visibility);
                Assert.Equal(Visibility.Collapsed, window.secondUserRight.Visibility);
            });
        }

        /// <summary>Вне парной игры слоёв нет (S6, S7, T109ze-a5): правило одиночной игры
        /// прежнее, оба слоя скрыты, в том числе при подставленном кадре.</summary>
        [Fact]
        public void SoloAttempt_BothLayersCollapsed()
        {
            StaRunner.Run(() =>
            {
                var window = CreateWindow();
                window.secondGhost.Visibility = Visibility.Visible;
                window.duoPlayers[0].LastFrame = Frame(1.0);

                window.ShowSecondSceneLayers();

                Assert.Equal(Visibility.Collapsed, window.secondUserLeft.Visibility);
                Assert.Equal(Visibility.Collapsed, window.secondUserRight.Visibility);
            });
        }
    }
}
