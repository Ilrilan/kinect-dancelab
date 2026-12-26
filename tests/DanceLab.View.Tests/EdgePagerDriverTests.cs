// Тесты сущности EdgePagerDriver (T111f8in1, T111f11b): подача EdgePager у края листаемых
// экранов до игры и экрана положений на паузе — курсор, удержанный у края листаемого экрана,
// переворачивает страницу, у нелистаемого не трогает, недоступная страница не листается,
// гистерезис экрана положений снимает недодержанный прогресс один раз при входе и выходе.
// Листание — одна операция TurnPage: до игры и на паузе переворот идёт командой через общий
// вход и попадает в записи одного члена заглушки. Хост — записывающая заглушка
// IEdgePagerHost, окно не создаётся.

using System.Collections.Generic;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Листание у края (T111f8in1): решения EdgePagerDriver по данным хоста.</summary>
    public class EdgePagerDriverTests
    {
        /// <summary>Записывающая заглушка поверхности окна: ровно то, что читает драйвер.</summary>
        private sealed class HostStub : IEdgePagerHost
        {
            public Stage CurrentStage = Stage.PreGame;
            public bool CursorVisible = true;
            public PointingState? Pointing = Still(PointingHand.Right);
            public int Steps;
            public double CursorX;
            public double ShellWidth = 1000.0;
            public bool ForwardAllowed = true;
            public bool BackwardAllowed = true;
            public bool CameraOpen;
            public bool ViewsOpen;
            public int CameraPage = 0;
            public int CameraPages = 3;
            public readonly List<int> Turned = new List<int>();       // TurnPage: до игры и на паузе листание — одна операция (T111f11b)
            public (bool Forward, bool Backward, double ForwardProgress, double BackwardProgress)? Indicator;
            public (bool Forward, bool Backward, double ForwardProgress, double BackwardProgress)? PauseIndicator;

            Stage IEdgePagerHost.Stage => CurrentStage;
            bool IEdgePagerHost.CursorVisible => CursorVisible;
            PointingState? IEdgePagerHost.LastPointing => Pointing;
            int IEdgePagerHost.StepCount => Steps;
            double IEdgePagerHost.CursorX => CursorX;
            double IEdgePagerHost.ShellWidth => ShellWidth;
            bool IEdgePagerHost.CanTurnForward => ForwardAllowed;
            bool IEdgePagerHost.CanTurnBackward => BackwardAllowed;
            void IEdgePagerHost.TurnPage(int delta) => Turned.Add(delta);
            void IEdgePagerHost.SetPageIndicator(bool forward, bool backward, double forwardProgress, double backwardProgress)
                => Indicator = (forward, backward, forwardProgress, backwardProgress);
            bool IEdgePagerHost.PauseCameraOpen => CameraOpen;
            bool IEdgePagerHost.PauseViewsOpen => ViewsOpen;
            int IEdgePagerHost.PauseCameraPage => CameraPage;
            int IEdgePagerHost.PauseCameraPagesCount() => CameraPages;
            void IEdgePagerHost.SetPausePageIndicator(bool forward, bool backward, double forwardProgress, double backwardProgress)
                => PauseIndicator = (forward, backward, forwardProgress, backwardProgress);

            /// <summary>Указывающая рука в покое (PointingState.Still), как последний кадр контроллера.</summary>
            internal static PointingState Still(PointingHand hand) =>
                new PointingState(hand, 0.0, 0.0, true, default, default, true, default, default);
        }

        private static (HostStub Host, EdgePagerDriver Driver) Create(double holdSec, double edgeZone)
        {
            var host = new HostStub();
            return (host, new EdgePagerDriver(host, new EdgePager(holdSec, edgeZone)));
        }

        /// <summary>Тик листания экранов до игры: счётчик шагов растёт, курсор подан драйверу.</summary>
        private static void TickPreGame(HostStub host, EdgePagerDriver driver)
        {
            host.Steps++;
            driver.UpdateEdgePager(PreGameScreen.Styles);
        }

        /// <summary>Тик листания паузы: счётчик шагов растёт, экран положений открыт.</summary>
        private static void TickPause(HostStub host, EdgePagerDriver driver)
        {
            host.Steps++;
            driver.UpdatePauseEdgePager();
        }

        /// <summary>Курсор, удержанный у правого края листаемого экрана (S149), переворачивает
        /// страницу: событие Forward зовёт preGame.TurnPage один раз после полного удержания.</summary>
        [Fact]
        public void CursorHeldAtRightEdge_TurnsForward()
        {
            var (host, driver) = Create(holdSec: 0.4, edgeZone: 0.03);
            host.CursorX = 1050.0; // доля 1.05: в зоне за правым краем (> 1.03)
            for (var i = 0; i < 12; i++)
            {
                TickPreGame(host, driver);
            }

            Assert.Empty(host.Turned); // 11/30 меньше 0.4: удержание не дошло до конца
            TickPreGame(host, driver); // 12/30 == 0.4: страница перевернута
            Assert.Equal(new[] { 1 }, host.Turned);
        }

        /// <summary>У края нелистаемого экрана индикатор скрыт, переворотов нет — сколько бы
        /// тиков курсор ни стоял в зоне.</summary>
        [Fact]
        public void NonPagedScreen_HidesIndicator_WithoutTurning()
        {
            var (host, driver) = Create(holdSec: 0.4, edgeZone: 0.03);
            host.CursorX = 1050.0;
            for (var i = 0; i < 15; i++)
            {
                host.Steps++;
                driver.UpdateEdgePager(PreGameScreen.Menu); // вне листаемых экранов
            }

            Assert.Empty(host.Turned);
            Assert.NotNull(host.Indicator); // последний показ: индикатор скрыт
            Assert.Equal((false, false, 0.0, 0.0), host.Indicator!.Value);
        }

        /// <summary>Курсор в зоне, но страницы впереди нет (CanTurnForward): Feed не даёт
        /// события, переворотов нет.</summary>
        [Fact]
        public void EdgeHold_WithoutForwardAvailability_DoesNotTurn()
        {
            var (host, driver) = Create(holdSec: 0.4, edgeZone: 0.03);
            host.CursorX = 1050.0;
            host.ForwardAllowed = false;
            for (var i = 0; i < 15; i++)
            {
                TickPreGame(host, driver);
            }

            Assert.Empty(host.Turned);
            Assert.NotNull(host.Indicator); // индикатор держит показ листаемого экрана
            Assert.False(host.Indicator!.Value.Forward);
        }

        /// <summary>На экране положений паузы (S148) курсор у правого края переворачивает
        /// страницу жестом: событие зовёт тот же член TurnPage, что и до игры — листание
        /// одна операция, команда через общий вход (T111f11b).</summary>
        [Fact]
        public void PauseCameraList_CursorAtRightEdge_TurnsPage()
        {
            var (host, driver) = Create(holdSec: 0.5, edgeZone: 0.03);
            host.CameraOpen = true;
            host.ViewsOpen = false;
            host.CursorX = 1050.0;
            for (var i = 0; i < 16; i++)
            {
                TickPause(host, driver);
            }

            Assert.Equal(new[] { 1 }, host.Turned); // на паузе переворот в тех же записях члена
        }

        /// <summary>Листание назад (T111f11b): курсор у левого края на экране до игры и на
        /// экране положений паузы даёт −1 в записях того же члена TurnPage.</summary>
        [Fact]
        public void CursorHeldAtLeftEdge_TurnsBackward_OnPreGameAndPause()
        {
            var (host, driver) = Create(holdSec: 0.4, edgeZone: 0.03);
            host.CursorX = -50.0; // доля −0.05: в зоне за левым краем (< −0.03)
            for (var i = 0; i < 12; i++)
            {
                TickPreGame(host, driver);
            }

            Assert.Empty(host.Turned); // 11/30 меньше 0.4: удержание не дошло до конца
            TickPreGame(host, driver);
            Assert.Equal(new[] { -1 }, host.Turned); // экран до игры: переворот назад

            host.Turned.Clear();
            host.CameraOpen = true;
            host.ViewsOpen = false;
            host.CameraPage = 1; // страница не первая: назад листать можно
            for (var i = 0; i < 16; i++)
            {
                TickPause(host, driver);
            }

            Assert.Equal(new[] { -1 }, host.Turned); // экран положений паузы: тот же член, знак −1
        }

        /// <summary>Гистерезис экрана положений (T110y2f): вход и выход со экрана снимают
        /// недодержанный прогресс, по одному разу на смену; в устойчивом состоянии прогресс
        /// накапливается — сброса на каждом тике нет.</summary>
        [Fact]
        public void PauseScreenEntryAndExit_ResetsPager_OncePerFlip()
        {
            var (host, driver) = Create(holdSec: 0.5, edgeZone: 0.03);
            host.CameraOpen = true;
            host.CursorX = 1050.0;
            TickPause(host, driver); // вход на экран положений: гистерезис, сброс, первый тик удержания
            Assert.NotNull(host.PauseIndicator);
            Assert.Equal((true, false, 0.0, 0.0), host.PauseIndicator!.Value);
            TickPause(host, driver);
            Assert.Equal(1.0 / 30.0 / 0.5, host.PauseIndicator!.Value.ForwardProgress, 6);
            TickPause(host, driver);
            Assert.Equal(2.0 / 30.0 / 0.5, host.PauseIndicator!.Value.ForwardProgress, 6); // прогресс растёт: сброс был только при входе
            host.CameraOpen = false;
            TickPause(host, driver); // выход с экрана: индикатор скрыт, недодержанный прогресс снят
            Assert.Equal((false, false, 0.0, 0.0), host.PauseIndicator!.Value);
            host.CameraOpen = true;
            TickPause(host, driver); // повторный вход: удержание началось заново
            Assert.Equal(0.0, host.PauseIndicator!.Value.ForwardProgress);
            TickPause(host, driver);
            Assert.Equal(1.0 / 30.0 / 0.5, host.PauseIndicator!.Value.ForwardProgress, 6);
        }
    }
}
