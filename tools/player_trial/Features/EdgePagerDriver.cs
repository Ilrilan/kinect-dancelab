// Features/EdgePagerDriver.cs — листание у края листаемых экранов до игры и экрана положений
// на паузе: каждый тик жестов подаёт EdgePager курсор в долях ширины игровой площади, покой
// руки и доступность страниц; событие переворота зовёт TurnPage (preGame на экранах до игры,
// gestureInput на паузе). Сущность вынесена из MainWindow.Input.cs слово в слово (T111f8in1,
// specs/player/trial-architecture.md, принцип 11); состояние окна сущность читает через узкую
// поверхность IEdgePagerHost, экземпляр EdgePager передаётся конструктором (его владелец —
// окно: поле читают Settings и регрессии), гистерезис экрана положений _pauseCameraList живёт
// здесь.
using System;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;

namespace PlayerTrial
{
    /// <summary>Узкая поверхность окна для листания у края (T111f8in1): только члены,
    /// которые читают перенесённые тела (разведка facts-input-members, G2).</summary>
    internal interface IEdgePagerHost
    {
        /// <summary>Ступень окна: на Play листается экран положений паузы.</summary>
        Stage Stage { get; }
        /// <summary>Курсор жестов виден (основной контроллер жестов).</summary>
        bool CursorVisible { get; }
        /// <summary>Последняя указывающая цель кадра; покой руки — PointingState.Still.</summary>
        PointingState? LastPointing { get; }
        /// <summary>Счётчик шагов контроллера жестов: время подачи EdgePager, секунды.</summary>
        int StepCount { get; }
        /// <summary>Координата X курсора в пикселях игровой площади.</summary>
        double CursorX { get; }
        /// <summary>Ширина корня игровой площади (shell.ActualWidth).</summary>
        double ShellWidth { get; }
        /// <summary>Экраны до игры: можно перевернуть вперёд.</summary>
        bool CanTurnForward { get; }
        /// <summary>Экраны до игры: можно перевернуть назад.</summary>
        bool CanTurnBackward { get; }
        /// <summary>Переворот страницы экранов до игры (preGame.TurnPage).</summary>
        void TurnPage(int delta);
        /// <summary>Индикатор листания экранов до игры (PreGameChrome).</summary>
        void SetPageIndicator(bool showForward, bool showBackward, double forwardProgress, double backwardProgress);
        /// <summary>Открыт экран положений паузы.</summary>
        bool PauseCameraOpen { get; }
        /// <summary>Открыт экран «Ракурсы эталона» паузы.</summary>
        bool PauseViewsOpen { get; }
        /// <summary>Страница экрана положений паузы.</summary>
        int PauseCameraPage { get; }
        /// <summary>Число страниц экрана положений паузы.</summary>
        int PauseCameraPagesCount();
        /// <summary>Индикатор страницы экрана положений (GameChrome).</summary>
        void SetPausePageIndicator(bool showForward, bool showBackward, double forwardProgress, double backwardProgress);
        /// <summary>Переворот жестом на паузе (gestureInput.TurnPage: команда через общий вход, T111f3b3).</summary>
        void TurnPausePage(int delta);
    }

    /// <summary>Листание у края (specs/player/trial-layout-gesture.md, S148, S149, T110y2;
    /// T110y3a): подача EdgePager на каждом тике жестов для листаемых экранов до игры и для
    /// экрана положений на паузе. Владелец экземпляра EdgePager — окно; гистерезис экрана
    /// положений (_pauseCameraList, правка T110y2f) живёт здесь.</summary>
    internal sealed class EdgePagerDriver
    {
        private readonly IEdgePagerHost host;
        private readonly EdgePager pager;

        /// <summary>Экран положений паузы был листаемым на прошлом тике (правка T110y2f):
        /// смена входа-выхода сбрасывает EdgePager, прогресс у края не переносится.</summary>
        private bool _pauseCameraList;

        /// <summary>Конструктор только запоминает переданное (шаблон выноса, п. 2).</summary>
        public EdgePagerDriver(IEdgePagerHost host, EdgePager pager)
        {
            this.host = host;
            this.pager = pager;
        }

        /// <summary>
        /// Листание у края листаемых экранов (specs/player/trial-layout-gesture.md, S149, T110y2;
        /// T110y3a): каждый тик обновления жестов подаёт EdgePager курсор в долях ширины игровой
        /// площади (курсор ограничен пределами −0,1..1,1 ширины — для зоны от 1,03 этого хватает),
        /// покой руки (Pointing.Still последнего кадра основного контроллера жестов) и
        /// доступность страниц; событие переворота зовёт preGame.TurnPage. На «Стиле», «Ракурсе»,
        /// «Кто играет» индикатор — в PreGameChrome на высоте полосы; на «Записях», «Истории» и
        /// «Что потренировать» — на высоте ряда карточек (T110y3a); на паузе, когда открыт экран
        /// положений (не «Ракурсы эталона»), — GameChrome.SetPausePageIndicator, событие зовёт
        /// gestureInput.TurnPage (команда через общий вход, T111f3b3). На прочих экранах
        /// индикатор скрыт.
        /// </summary>
        internal void UpdateEdgePager(PreGameScreen? screen)
        {
            if (host.Stage == Stage.Play)
            {
                UpdatePauseEdgePager(); // экран положений на паузе листается у края (S148, T110y2)
                return;
            }

            if (screen != PreGameScreen.Styles && screen != PreGameScreen.Camera
                && screen != PreGameScreen.Profiles
                && screen != PreGameScreen.Records
                && screen != PreGameScreen.History
                && screen != PreGameScreen.NextUp)
            {
                host.SetPageIndicator(false, false, 0.0, 0.0); // вне листаемых экранов индикатор скрыт (S149)
                return;
            }

            if (!host.CursorVisible)
            {
                return; // указывающей руки нет: листание стоит, индикатор держит последний показ
            }

            var pointing = host.LastPointing;
            var still = pointing != null && pointing.Hand != PointingHand.None && pointing.Still;
            var pageEvent = pager.Feed(
                host.StepCount / 30.0,
                host.CursorX / Math.Max(1.0, host.ShellWidth),
                still,
                host.CanTurnForward,
                host.CanTurnBackward);
            if (pageEvent == EdgePageEvent.Forward)
            {
                host.TurnPage(1);
            }
            else if (pageEvent == EdgePageEvent.Backward)
            {
                host.TurnPage(-1);
            }

            host.SetPageIndicator(host.CanTurnForward, host.CanTurnBackward,
                pager.ForwardProgress, pager.BackwardProgress);
        }


        /// <summary>Листание у края на паузе (S148, S149, T110y2): экран положений открыт —
        /// EdgePager кормит gestureInput.TurnPage (команды PageNext/PagePrev через общий
        /// вход, T111f3b3) и индикатор GameChrome; «Ракурсы эталона» и прочие экраны паузы
        /// не листаются. Чтение страницы и индикатора после листания — сразу в потоке
        /// интерфейса: команда исполняется синхронно.</summary>
        internal void UpdatePauseEdgePager()
        {
            var pauseCameraList = host.PauseCameraOpen && !host.PauseViewsOpen;
            if (pauseCameraList != _pauseCameraList)
            {
                _pauseCameraList = pauseCameraList;
                pager.Reset(); // вход и выход с экрана: недодержанный прогресс у края не переносится (T110y2f)
            }

            if (!pauseCameraList)
            {
                host.SetPausePageIndicator(false, false, 0.0, 0.0); // вне листаемого экрана индикатор скрыт
                return;
            }

            if (!host.CursorVisible)
            {
                return; // указывающей руки нет: листание стоит, индикатор держит последний показ
            }

            var pointing = host.LastPointing;
            var still = pointing != null && pointing.Hand != PointingHand.None && pointing.Still;
            var canForward = host.PauseCameraPage < host.PauseCameraPagesCount() - 1;
            var canBackward = host.PauseCameraPage > 0;
            var pageEvent = pager.Feed(
                host.StepCount / 30.0,
                host.CursorX / Math.Max(1.0, host.ShellWidth),
                still,
                canForward,
                canBackward);
            if (pageEvent == EdgePageEvent.Forward)
            {
                host.TurnPausePage(1); // команда PageNext через общий вход (T111f3b3)
            }
            else if (pageEvent == EdgePageEvent.Backward)
            {
                host.TurnPausePage(-1); // команда PagePrev через общий вход (T111f3b3)
            }

            host.SetPausePageIndicator(
                host.PauseCameraPage < host.PauseCameraPagesCount() - 1,
                host.PauseCameraPage > 0,
                pager.ForwardProgress, pager.BackwardProgress);
        }
    }
}
