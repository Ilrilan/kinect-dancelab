// Shots/GameScreenShots.cs — прогон снимка --shot и состояния игрового экрана --game-state
// (T111f8sl35, нарезка Shots/GameShots.cs, specs/player/architecture.md). Код перенесён
// слово в слово из Shots/GameShots.cs: обращение к членам окна — через window (тип
// верхнего уровня, не вложенный в окно, T111f8sl35b), состояние игры — через IGameChecks.
// ApplyGameStateForShot (110 строк кода) разбита на методы-случаи по правилу метода
// не длиннее 80 строк: тела случаев перенесены слово в слово, поведение не меняется.
using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
        /// <summary>Прогон снимка --shot и состояния игрового экрана --game-state (S57, T111f8sl35):
        /// пауза, отсчёт, карточка результатов, меню ракурса и прочие состояния на снимке.</summary>
    internal sealed partial class GameScreenShots
    {
        // запись и ракурс без второго видео для снимка two-views-no-video (T109ze-a2):
        // gMH_sBM_cAll_d22_mMH2_ch01 — единственная последовательность, у которой нет
        // одного из девяти файлов ракурсов (c09, docs/aist-inventory.md)
        private const string NoVideoSeq = "gMH_sBM_cAll_d22_mMH2_ch01";
        private const string NoVideoCamera = "c09";

        private readonly MainWindow window;

        public GameScreenShots(MainWindow window)
        {
            this.window = window;
        }


        /// <summary>Визуальная приёмка: --shot файл.png [--shot-after сек], после снимка окно закрывается.</summary>
        public async Task ShotIfRequested()
        {
            var shot = window.opts.ShotPath;
            if (shot == null)
            {
                return;
            }

            await Task.Delay(TimeSpan.FromSeconds(window.opts.ShotAfterSec));
            var full = Path.IsPathRooted(shot) ? shot : Path.Combine(MainWindow.RepoRoot(), shot);
            await WaitCarrierRunningForShot(); // носитель открыт и идёт перед состояниями паузы (T112z-e2)
            ApplyGameStateForShot();
            ShowLoginTimeoutForShot(); // таймауты входа: блок ставится в фазу TimedOut явно (T112z-e2)
            // слой должен успеть разложиться и доиграть анимацию, иначе на снимке его нет (S57)
            await Task.Delay(TimeSpan.FromMilliseconds(600));
            window.SavePng(full);
            window.Close();
        }


        /// <summary>Состояние игрового экрана на снимке (S57, --game-state): пауза, отсчёт, карточка результатов или меню ракурса.</summary>
        public void ApplyGameStateForShot()
        {
            switch (window.opts.GameState)
            {
                case "pause":
                case "pause-menu":
                    PauseForShot();
                    break;
                case "camera-view-pause":
                case "camera":
                    CameraViewPauseForShot();
                    break;
                case "two-views":
                    TwoViewsForShot();
                    break;
                case "two-views-no-video":
                    TwoViewsNoVideoForShot();
                    break;
                case "two-views-duo":
                    TwoViewsDuoForShot();
                    break;
                case "pause-duo":
                    PauseForShot(); // пауза вдвоём: duo-игра идёт с лестницы, меню ставится к снимку (T112z-e2)
                    break;
                case "final-duo":
                    FinalForShot(); // итог вдвоём: раскладку двух колонок ведёт DuoAttemptOn (T112z-e2)
                    break;
                case "game-duo-lost":
                    GameDuoLostForShot(); // потеря игрока: носитель идёт, цифры нет, подсказки зон остаются (T112z-e2-c)
                    break;
                case "countdown":
                    CountdownForShot();
                    break;
                case "final":
                    FinalForShot();
                    break;
                case "gesture-pause":
                    GesturePauseForShot();
                    break;
                case "stop-pose":
                    StopPoseForShot();
                    break;
                case "start-gate":
                    StartGateForShot();
                    break;
                case "preview":
                    PreviewForShot();
                    break;
                case "settings-methods":
                    SettingsMethodsForShot();
                    break;
            }

            window.UpdateGameChrome(window.ClockSeconds());
        }


        /// <summary>Пауза с меню паузы на снимке: случаи pause и pause-menu (S103, T109le),
        /// планшет с четырьмя кнопками.</summary>
        private void PauseForShot()
        {
            // пауза открывает меню паузы (S103, T109le): планшет с четырьмя кнопками
            if (window.carrierState.MediaOk && !window.paused)
            {
                window.Checks.StagePlay(PlaySteps.PauseMenu); // шаг меню паузы: признак «меню открыто» выводится из шага (C1c-1)
                window.media.Pause();
            }

            window.UpdatePlayButton();
            window.SetPauseMenu(true);
        }


        /// <summary>Экран положений на паузе (S148, T109le; прежнее имя camera — экран
        /// положений вместо кольца): пауза с меню и поверх — экран «Ракурс».</summary>
        private void CameraViewPauseForShot()
        {
            PauseForShot();
            window.attemptFeature.PauseCameraOpen(); // снимок: экран положений на стоящей паузе (B7c: совместимый вход снят, шаг автомата ставит следующая строка, C1c-1)
            window.Checks.StagePlay(PlaySteps.PauseCamera); // шаг экрана «Ракурс» над меню: признак меню выводится из шага (C1c-1)
        }


        /// <summary>Запись без второго видео для снимка two-views-no-video (S133, T109ze-a2):
        /// единственная последовательность датасета с недостающим ракурсом — у неё нет файла
        /// c09 (docs/aist-inventory.md), ракурс второго вида ставится на c09 без записи
        /// в хранилище, запись грузится заново; дальше как two-views: ApplySecondViewSource
        /// сам оставляет одну вторую сцену, носитель на паузе для снимка.</summary>
        private void TwoViewsNoVideoForShot()
        {
            window.viewsFeature.SecondViewCamera = NoVideoCamera;
            window.LoadRecord(NoVideoSeq);
            TwoViewsForShot();
        }


        /// <summary>Два ракурса эталона на снимке (S131-S133, T109zb): панель показывается даже
        /// без --views 2; носитель на паузе для снимка.</summary>
        private void TwoViewsForShot()
        {
            window.SetViewCount(2);
            if (window.carrierState.MediaOk && !window.paused)
            {
                window.Checks.StagePlay(PlaySteps.Paused);
                window.media.Pause();
            }

            window.UpdatePlayButton();
        }


        /// <summary>Парная игра с двумя ракурсами на снимке (S6, T109ze-b): второй ракурс c09.
        /// Игру вдвоём и попытку запускает лестница старта (StartupRecordShots, по шагам
        /// регрессии duo), здесь остаётся второй ракурс поверх идущей попытки; носитель не
        /// трогается: демо-игроки движутся, слои второй сцены кормятся зонами.</summary>
        private void TwoViewsDuoForShot()
        {
            window.viewsFeature.SecondViewCamera = NoVideoCamera;
            window.viewsFeature.ApplySecondViewSource(); // источник заново под c09: media2 по файлу второй камеры (S132)
        }


        /// <summary>Отсчёт попытки на снимке (S57; T112z-e2-c): цифра на стоящем носителе.
        /// Старт попытки останавливает носитель безусловно (C1c-2), поэтому правило
        /// «цифра отсчёта на идущем треке не рисуется» (Features/AttemptHudOps.cs:111-116,
        /// T112z-e5) цифру не прячет; тики отсчёта остановлены — остаток задан явно и не
        /// зависит от скорости машины и момента снимка.</summary>
        private void CountdownForShot()
        {
            window.StartAttempt();
            window.Checks.StagePlay(PlaySteps.Countdown);
            window.countdownTimer.Stop(); // тики отсчёта остановлены: цифра не уползёт к снимку (T112z-e2-c)
            window.debugPanel.CountdownText.Text = "3";
            window.game.ShowCountdown(3);
        }


        /// <summary>Потеря игрока вдвоём на снимке (duel S8, T107f; T112z-e2-c): носитель
        /// идёт — носитель при потере игрок продукт не останавливает (Features/DuoAttemptRunner.cs:214
        /// ведёт только LostSinceSec), поэтому правило «цифра отсчёта на идущем треке не
        /// рисуется» (Features/AttemptHudOps.cs:111-116, T112z-e5) прячет цифру во всех
        /// сочетаниях; тики отсчёта остановлены и цифра убрана явно тем же входом
        /// ShowCountdown(null), «Приготовиться» не начнётся; подсказки зон «игрока не видно»
        /// ведёт рендерер зон (Features/DuoZoneRenderer.cs:157), их не трогаем. Состояние
        /// задано явно, одинаково во всех четырёх сочетаниях вдвоём.</summary>
        private void GameDuoLostForShot()
        {
            var pausedByStep = window.paused; // признак паузы до смены шага: пауза выводится из шага (C1c-1)
            window.Checks.StagePlay(PlaySteps.Playing); // шаг идущего танца: носитель идёт, меню закрыто (C1c-1)
            if (window.carrierState.MediaOk && pausedByStep)
            {
                window.media.Play(); // отсчёт доигрывает со стоящим носителем: к снимку носитель идёт
            }

            window.countdownTimer.Stop(); // тики отсчёта остановлены: «Приготовиться» не начнётся (T112z-e2-c)
            window.game.ShowCountdown(null); // цифра убрана тем же входом, что у AttemptHudOps (T112z-e5)
            window.UpdatePlayButton();
        }


        /// <summary>Карточка результатов на снимке: носитель на паузе, итог показан.</summary>
        private void FinalForShot()
        {
            if (window.carrierState.MediaOk && !window.paused)
            {
                window.Checks.StagePlay(PlaySteps.Paused);
                window.media.Pause();
            }

            window.ShowFinalOverlay();
            window.Checks.StagePlay(PlaySteps.Final); // шаг итога ставит проверка после ShowFinalOverlay (B7c, C0)
        }


        /// <summary>Снимок жеста на паузе (S83, редакция 2; T109le): курсор под рукой на
        /// «К трекам» меню паузы, ореолы целей показаны, часы жестов потом стоят.</summary>
        private void GesturePauseForShot()
        {
            if (window.carrierState.MediaOk && !window.paused)
            {
                window.Checks.StagePlay(PlaySteps.PauseMenu); // шаг меню паузы: признак «меню открыто» выводится из шага (C1c-1)
                window.media.Pause();
            }

            window.UpdatePlayButton();
            window.SetPauseMenu(true);
            window.shell.UpdateLayout();
            var tracks = MainWindow.FindButtonByText(window.game.PauseMenuRoot!, "К трекам");
            if (tracks != null)
            {
                var aim = window.GestureAimAt(tracks);
                window.DriveGestures(window.GesturePointAt(aim.X, aim.Y), 9);
                window.Checks.SetGesturesFrozen(true);
            }
        }


        /// <summary>Поза остановки на снимке (S107, T109le; T112z-e2-c): выдержка на идущем
        /// танце — носитель идёт (паузу сняло ожидание WaitCarrierRunningForShot,
        /// GameScreenShotsCarrier.cs), шаг Playing снимает признак паузы и открытого меню
        /// (оба выводятся из шага, C1c-1), меню паузы закрыто, индикатор показан. Состояние
        /// задаётся явно, не гонкой с HoldSec: сброс трекеров начинает удержание заново,
        /// сработавшая к снимку поза не ставит паузу повторно (S101); закрытое меню снимает
        /// подавление индикатора (GameChrome.SetStopPoseHold, S107, T112z-e5).</summary>
        private void StopPoseForShot()
        {
            window.ResetStopPoseTrackers(); // удержание заново: пауза по позе к снимку не приходит (S101)
            window.SetPauseMenu(false); // меню паузы закрыто: индикатор не подавлен (S107, T112z-e5)
            window.Checks.StagePlay(PlaySteps.Playing); // шаг идущего танца: признаки паузы и меню выводятся из шага (C1c-1)
            window.UpdatePlayButton();
        }


        /// <summary>Ожидание начальной позы (S104, T109n; T109lm по снимку): суррогат сессии
        /// и кадр эталона из середины танца как кадр игрока — тот же приём, что в
        /// блоке ожидания RunUiRegression и правка T109lk: стойка StopPoseDemo
        /// проходит правило «встал» по среднему отклонению и закрывала ожидание
        /// отсчётом. Ожидание открыто, носитель на нуле и стоит, отсчёта нет,
        /// подсказку называет несовпадающие конечности на каждом тике
        /// UpdateStartGateTick.</summary>
        private void StartGateForShot()
        {
            window.startGateSessionDemo = true;
            window.startGateDemoFrame = window.track!.Sample(window.TrackDurationSec() * 0.5);
            window.RestartFromZero(viaStartGate: true);
            window.Checks.StagePlay(PlaySteps.WaitStartPose); // шаг ожидания: признак ожидания выводится из шага (C1c-1)
            window.UpdateStartGateTick();
            window.UpdatePlayButton();
        }


        /// <summary>Режим показа (S106, T109o2): носитель уже играет с нуля (прямой пуск без
        /// состояния — запись грузится при старте окна), надпись «Показ» и кнопка
        /// «Остановить показ»; оценка не считается (сенсора на снимке нет).</summary>
        private void PreviewForShot()
        {
            window.Checks.StagePlay(PlaySteps.Preview);
            window.game.SetPreview(true);
        }


        /// <summary>Снимок страницы «Способы подтверждения» настроек (S156, S157, T157):
        /// экран открывается программно, без жеста, затем — вторая страница кнопкой «›» полосы.</summary>
        private void SettingsMethodsForShot()
        {
            window.preGame.Show(PreGameScreen.Settings);
            window.preGame.SettingsMethodsForwardButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        }
    }
}
