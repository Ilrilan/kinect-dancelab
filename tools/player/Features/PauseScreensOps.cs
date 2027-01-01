// Features/PauseScreensOps.cs — операции экранов паузы и ракурсов (T111f8sl15, задача T111f8
// «Размеры файлов», specs/player/architecture.md, правило о размерах файлов): группа
// RefreshPauseCameraScreens … TurnPauseCameraPage с условиями GameUi и CameraScreensOnPlay
// вынесена из Features/AttemptFeature.cs слово в слово (имя PauseCameraScreens занято видом
// экранов, поэтому Ops — по образцу CarrierOps). Фича — владелец связей: входы с прежними
// именами зовут пересылки; паузу идущего трека для «экрана положений» группа получает
// действием (у фичи это playback.Pause). Показ — через IAttemptPauseView, данные ракурсов —
// IViewsActions, состояние носителей — CarrierState, ступени окна — делегаты (правило 9).
using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>Операции экранов паузы и ракурсов (T111f8sl15): обновление состояния экранов
    /// ракурсов паузы, открытие/закрытие экрана положений и «Ракурсов эталона», ряды второго
    /// и основного ракурса, листание страниц и условия строк «экран положений»; тела прежних
    /// методов фичи попытки слово в слово.</summary>
    internal sealed class PauseScreensOps
    {
        private readonly IAttemptPauseView game;
        private readonly Func<IViewsActions> viewsProvider;
        private readonly Func<UiMode> uiModeProvider;
        private readonly Func<Stage> stageProvider;
        private readonly CarrierState carrierState;
        private readonly Action pauseAction; // пауза идущего трека: playback.Pause фичи (владелец связей — фича)

        /// <summary>Конструктор запоминает переданное (шаблон выноса, п. 2).</summary>
        internal PauseScreensOps(IAttemptPauseView game, Func<IViewsActions> viewsProvider,
            Func<UiMode> uiModeProvider, Func<Stage> stageProvider, CarrierState carrierState,
            Action pauseAction)
        {
            this.game = game;
            this.viewsProvider = viewsProvider;
            this.uiModeProvider = uiModeProvider;
            this.stageProvider = stageProvider;
            this.carrierState = carrierState;
            this.pauseAction = pauseAction;
        }

        // --- члены прежнего окружения фичи, чтение через переданные поверхности ---
        private IViewsActions Views => viewsProvider();
        private List<int> CardViewCameras() => Views.CardViewCameras();
        private int CameraNumber(string? camera) => Views.CameraNumber(camera);
        private string? currentCamera => Views.CurrentCamera;
        private int viewCount => Views.ViewCount;
        private string secondViewCamera => Views.SecondViewCamera;
        private UiMode uiMode => uiModeProvider();
        private Stage stage => stageProvider();
        private bool mediaOk => carrierState.MediaOk;
        private void Pause() => pauseAction();

        /// <summary>Обновить состояние экранов ракурсов паузы (T109le): подсветка, «Второй ›»,
        /// ряды после смены второго ракурса или числа ракурсов при открытом экране.</summary>
        internal void RefreshPauseCameraScreens()
        {
            if (game.PauseCameraOpen || game.PauseViewsOpen)
            {
                game.SetPauseCameraScreens(CardViewCameras(), CameraNumber(currentCamera), viewCount, CameraNumber(secondViewCamera));
            }
        }


        /// <summary>Закрыть экраны ракурсов паузы (S148, T109le): возврат в меню паузы,
        /// если оно было открыто; зовут выбор положения, «нет» головой, уход из записи, отказ
        /// носителя и смена оформления. Шаг не пишет (B7c): на ступени Play его пишет автомат
        /// по строке (Cancel, Press PauseScreensClose, выбор ракурса) либо по событию
        /// PauseScreensClosed, когда экраны закрывает само окно; вне ступени Play записи шага нет.</summary>
        internal void ClosePauseCameraScreens()
        {
            ClosePauseCameraScreensCore();
        }

        /// <summary>Ядро закрытия экранов ракурсов паузы (T111f3c1a): прежнее тело без
        /// перехода; зовут вход и чужие группы (постановка и снятие паузы, рестарт,
        /// старт попытки, конец носителя, уход из записи).</summary>
        internal void ClosePauseCameraScreensCore()
        {
            game.ClosePauseCameraScreens();
        }

        /// <summary>Ядро открытия экрана положений (B5): прежние строки входа слово в слово;
        /// зовут совместимый вход и действия по эффекту. Шаг не пишет: его пишет автомат.</summary>
        internal void OpenPauseCameraCore()
        {
            game.SetPauseCameraScreens(CardViewCameras(), CameraNumber(currentCamera), viewCount, CameraNumber(secondViewCamera));
            game.OpenPauseCamera();
        }

        /// <summary>Действие строки «PauseCameraOpen» на паузе (B5): экран положений открывается
        /// на уже стоящей паузе. Шаг не пишет: его пишет автомат по строке.</summary>
        internal void PauseCameraOpen()
        {
            OpenPauseCameraCore();
        }

        /// <summary>Действие строки «экран положений» на идущем треке (B5): пауза с меню и экран
        /// положений, тем же порядком, что «◉» (S103, T109le3). Шаг не пишет: его пишет автомат.</summary>
        internal void PauseAndOpenPauseCamera()
        {
            Pause(); // прежнее playback.Pause(): паузу ставит фича-владелец связей (T111f8sl15)
            OpenPauseCameraCore();
        }

        /// <summary>Действие строки «PauseCameraClose» (B5): закрыть экраны ракурсов паузы,
        /// возврат в меню паузы. Шаг не пишет: его пишет автомат по строке.</summary>
        internal void PauseCameraClose()
        {
            ClosePauseCameraScreensCore();
        }

        /// <summary>Условия строк «экран положений» (B5): только читают.</summary>
        internal bool GameUi() => uiMode == UiMode.Game;

        internal bool CameraScreensOnPlay() => uiMode == UiMode.Game && stage == Stage.Play && mediaOk;


        // --- Тонкие методы экранов паузы (T111f3b3, спека play-states.md, «Действия»):
        // шаг уже решён таблицей, никаких проверок состояния — только операция вида. ---

        /// <summary>Действие PauseViewsOpen (S146, S148): экран «Ракурсы эталона» поверх экрана
        /// положений — операция вида OpenPauseViews. С задачи B5 шаг пишет автомат по строке,
        /// метод шага не пишет.</summary>
        internal void OpenPauseViewsScreen()
        {
            game.OpenPauseViews();
        }

        /// <summary>Действия PauseViewsClose и Cancel шага PauseViews (S146, T111f3b3):
        /// возврат с «Ракурсов эталона» на экран положений — операция вида. С задачи B5
        /// шаг пишет автомат по строке, метод шага не пишет.</summary>
        internal void ClosePauseViewsToCamera()
        {
            game.ClosePauseViewsToCamera();
        }

        /// <summary>Действие PauseSecondRowOpen (S146, T111f3b3): ряд второго ракурса —
        /// операция вида OpenPauseSecondRow.</summary>
        internal void OpenPauseSecondRow() => game.OpenPauseSecondRow();

        /// <summary>Действие PauseMainRow (S146, T111f3b3): возврат в основной ряд —
        /// операция вида OpenPauseMainRow.</summary>
        internal void OpenPauseMainRow() => game.OpenPauseMainRow();

        /// <summary>Действие PauseCameraPage (S146, T110y2, T111f3b3): листание экрана
        /// положений, шаг +1 (PageNext) или −1 (PagePrev) — операция вида.</summary>
        internal void TurnPauseCameraPage(int step) => game.TurnPauseCameraPage(step);
    }
}
