// GameChrome.Layout.cs — часть GameChrome: размер окна и скрытие наложений (T111f8sl38,
// перенос из GameChrome.cs слово в слово): передача размеров окна подвидам раскладки
// и общая операция скрытия всех оверлеев.
// Спека: specs/player/trial.md, раздел «Игровой экран (S50-S57)».

namespace PlayerTrial
{
    internal sealed partial class GameChrome
    {
        /// <summary>Размер окна для расчёта меню паузы (S148, T109m5): окно передаёт по своему
        /// SizeChanged, как PreGameChrome.UpdateGridMetrics, — оверлей лежит между полосами HUD
        /// и по высоте окну не равен (592 из 780 при высоте окна 780).</summary>
        private double _windowWidth;
        private double _windowHeight;

        /// <summary>Размер окна для расчёта меню паузы (S148, T109m5) и экранов ракурсов
        /// паузы (T109le): тот же путь, что PreGameChrome.UpdateGridMetrics — окно сообщает
        /// свои размеры по SizeChanged. Оверлей меню лежит между полосами HUD и по высоте
        /// окну не равен, поэтому мерить кнопки по нему нельзя (дефект T109m-critic п.13).</summary>
        public void SetWindowSize(double width, double height)
        {
            _windowWidth = width;
            _windowHeight = height;
            pauseMenu.Layout(width, height); // размеры и раскладку ведёт подвид (T111f8sl16)
            finalOverlay.Layout(width, height); // размеры и раскладку полосы итогов ведёт подвид (T111f8sl16)
            screens.Layout(width, height); // размеры и раскладку ведёт подвид (T111f8j)
            startGate.Layout(width, height);
        }

        /// <summary>Скрыть все оверлеи: пауза снята, отсчёт скрыт, карточка скрыта, меню паузы,
        /// экраны ракурсов паузы и ожидание начальной позы закрыты, режим показа выключен.</summary>
        public void HideAllOverlays()
        {
            SetPaused(false);
            ShowCountdown(null);
            ShowPrepare(null);
            ShowFinal(null, null, null);
            SetStopPoseHold(false, 0); // индикатор позы не остаётся над меню паузы и итогом (S107, T110p)
            SetPauseMenu(false);
            ShowStartGate(false);
            ClosePauseCameraScreens();
            SetPreview(false);
        }
    }
}
