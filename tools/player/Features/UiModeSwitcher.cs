// Features/UiModeSwitcher.cs — переключение оформления «Игра»/«Отладка» (S50, S51): видимость
// полос HUD, табло, корней экранов, поля панелей, подписи кольца ракурсов и заголовка трека,
// закрытие экранов ракурсов, сбросы следящего кадра и призрака. Сущность вынесена из
// MainWindow.Input.cs слово в слово (T111f8in2, specs/player/architecture.md, принцип 11);
// состояние окна сущность читает через узкую поверхность IUiModeSwitchHost; запись фона самого
// окна остаётся в окне одной строкой после вызова типа.
namespace DanceLab.Player
{
    /// <summary>Узкая поверхность окна для переключения оформления (T111f7h): только значения
    /// и операции; тела операций живут в окне (MainWindow.ModeView.cs), порядок операций —
    /// в переключателе.</summary>
    internal interface IUiModeSwitchHost
    {
        /// <summary>Режим оформления окна: единственный писатель — переключение (К3, T111f2b2).</summary>
        UiMode UiMode { get; set; }
        /// <summary>Режим «Сцена» (игровое оформление только в «Пробе», S16).</summary>
        bool ModeScene { get; }
        /// <summary>Экраны ракурсов и видов паузы открыты (T109le).</summary>
        bool PauseScreensOpen { get; }
        /// <summary>Режим оформления — включатель источников: меняет только окно (К3, T111f2b2).</summary>
        void ApplyInputMode();
        /// <summary>Корни экранов по оформлению (S69, T68): в игре применяется ступень,
        /// в отладке экраны до трека скрыты, корень игры показан.</summary>
        void ShowShell(bool isGame);
        /// <summary>Сброс списка режимов: игровое оформление только в «Пробе» (S16).</summary>
        void ResetModeBox();
        /// <summary>Видимость полос, панелей и подписей сцены по оформлению (S50, S51).</summary>
        void ApplyModeLayout(bool isGame);
        /// <summary>Закрытие экранов ракурсов паузы (T109le, B7c).</summary>
        void ClosePauseCameraScreens();
        /// <summary>Шаг после закрытия экранов окном (B7c).</summary>
        void PauseScreensClosedByWindow();
        /// <summary>Закрытие всех надложений игрового экрана (в отладочном оформлении).</summary>
        void HideOverlays();
        /// <summary>Заголовок трека в форме текущего оформления (specs/player/labels.md, раздел 3).</summary>
        void SetTrackTitle(bool isGame);
        /// <summary>Ракурс в форме текущего оформления (specs/player/labels.md, раздел 3).</summary>
        void SetCameraForm(bool isGame);
        /// <summary>Подписи кольца ракурсов по оформлению.</summary>
        void RelabelRingButtons();
        /// <summary>Формы по оформлению: скорость, ракурс карточки, масштаб, кнопка хода,
        /// следящий кадр, кадр сцены и строка состояния.</summary>
        void RefreshModeForms(bool isGame);
    }

    /// <summary>Переключение оформления (S50, S51): «Игре» — полосы HUD и табло скрыты, панели
    /// в полях игрового экрана, кольцо камер в меню ракурса, «Проба»; «Отладке» — всё обратно.
    /// Видео, сенсор и состояние воспроизведения не трогаются; следящий кадр и кадр сцены
    /// сбрасываются под новые размеры панелей. Фон самого окна пишет окно (T111f8in2).</summary>
    internal sealed class UiModeSwitcher
    {
        private readonly IUiModeSwitchHost host;

        /// <summary>Конструктор только запоминает переданное (шаблон выноса, п. 2).</summary>
        public UiModeSwitcher(IUiModeSwitchHost host)
        {
            this.host = host;
        }

        /// <summary>
        /// Переключение оформления (S50, S51). В «Игре» скрыты панели отладки и подложка HUD, показаны полосы HUD,
        /// у панелей видео и сцены поля игрового экрана, кольцо камер перенесено в меню ракурса,
        /// подписи сцены отключены, открыта только «Проба». Заголовок трека, ракурс и подписи кольца
        /// ставятся в форму текущего оформления (specs/player/labels.md, раздел 3).
        /// В «Отладке» всё возвращается. Видео, сенсор и состояние
        /// воспроизведения не трогаются; следящий кадр и кадр сцены сбрасываются под новые размеры панелей.
        /// Скругление маской не применяется: видео MediaElement аппаратное и маску не уважает.
        /// </summary>
        internal void SetUiMode(UiMode ui)
        {
            if (ui == host.UiMode)
            {
                return;
            }

            host.UiMode = ui;
            host.ApplyInputMode(); // режим оформления — включатель источников: меняет только окно (К3, T111f2b2)
            var isGame = ui == UiMode.Game;
            host.ShowShell(isGame);
            if (isGame && host.ModeScene)
            {
                host.ResetModeBox(); // игровое оформление только в «Пробе» (S16)
            }

            host.ApplyModeLayout(isGame);
            // кольцо камер осталось в отладочном оформлении (T109le): в игре ракурс меняют
            // экраны крупных кнопок меню паузы и кнопки «◉» (S148); смена оформления закрывает
            // экраны ракурсов: на ступени Play шаг после закрытия пишет автомат (B7c)
            var pauseScreensWereOpen = host.PauseScreensOpen;
            host.ClosePauseCameraScreens();
            if (pauseScreensWereOpen)
            {
                host.PauseScreensClosedByWindow();
            }
            if (!isGame)
            {
                host.HideOverlays();
            }

            host.SetTrackTitle(isGame); // заголовок и ракурс в двух формах (specs/player/labels.md, раздел 3)
            host.SetCameraForm(isGame);
            host.RelabelRingButtons();
            host.RefreshModeForms(isGame);
        }
    }
}
