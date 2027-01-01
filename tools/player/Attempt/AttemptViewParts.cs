// T112s-b10-a (T112s, specs/player/architecture.md:97): поверхности попытки по частям экрана.
// T112s-b10-b: поля и параметры потребителей типизированы узкими поверхностями ровно из
// вызываемых членов (поля: IAttemptPlaybackView, IAttemptHudOpsView, IAttemptFlowCommandsView,
// IStartGateShowView, IGhostUserView; параметры HudTexts.ShowHud и ShowChrome: IShowHudView,
// IShowChromeView). Совпадающие у нескольких потребителей члены вынесены в общие меньшие
// поверхности IHudStateView и ICountdownShowView, узкие поверхности наследуют их. Части экрана
// остались объединениями для корня сборки, GameChrome, заглушки тестов и потребителей, зовущих
// их целиком; каждый их член зовётся кем-то из потребителей. Сигнатуры из IAttemptView.cs
// слово в слово. IAttemptView (IAttemptView.cs) наследует все части и узкие поверхности.
// Реализация всех членов: GameChrome (GameChrome.Attempt.cs).

using System.Collections.Generic;
using DanceLab.Core.Canonical;

namespace DanceLab.Player
{
    /// <summary>Ворота начальной позы: SetStartGateHint, ShowStartGate (наследован из
    /// IStartGateShowView), SetStartGateProgress. Потребитель целиком: AttemptStartGateOps;
    /// AttemptRestart зовёт ShowStartGate через узкую IStartGateShowView.</summary>
    internal interface IAttemptGateView : IStartGateShowView
    {
        /// <summary>Подсказка ожидания начальной позы (S105).</summary>
        void SetStartGateHint(string hint);

        /// <summary>Полоса удержания начальной позы (T110v).</summary>
        void SetStartGateProgress(double fraction01);
    }

    /// <summary>HUD и табло: объединение IShowHudView (SetHud, SetPauseHud), IShowChromeView
    /// (SetTime, SetScore, SetSpeed, плюс SetPlaying и SetPaused из IHudStateView) и
    /// IAttemptPlaybackView (SetPlayButton); своих объявлений нет.</summary>
    internal interface IAttemptHudView : IAttemptPlaybackView, IShowHudView, IShowChromeView
    {
    }

    /// <summary>Отсчёт попытки (потребители целиком: PrepareCountdown, AttemptRestart;
    /// AttemptHudOps и AttemptFlowCommands зовут часть членов через узкие поверхности).</summary>
    internal interface IAttemptCountdownView
    {
        /// <summary>Отсчёт попытки: число секунд или null (S14).</summary>
        void ShowCountdown(int? seconds);

        /// <summary>Плашка «Приготовиться» или null (S102).</summary>
        void ShowPrepare(string? text);

        /// <summary>Отсчёт попытки в отладке: число секунд (S14).</summary>
        void SetCountdown(int seconds);

        /// <summary>Оверлей отсчёта в отладке: виден вне игрового оформления (в игре рисует игровой слой).</summary>
        void SetCountdownOverlay(bool visible);
    }

    /// <summary>Меню паузы: подсказка и переключение (T112s-b10-b: выделено из IAttemptPauseView
    /// по потребителю; потребитель: AttemptPlayback).</summary>
    internal interface IAttemptPlayMenuView
    {
        /// <summary>Строка подсказки меню паузы: свой текст паузы, без «и назад» (S148, T110y1b).</summary>
        void SetPauseMenuHint(string text);

        /// <summary>Меню паузы: открыть или закрыть (S103).</summary>
        void SetPauseMenu(bool open);
    }

    /// <summary>Экраны ракурсов паузы (T112s-b10-b: меню паузы выделено в IAttemptPlayMenuView;
    /// потребитель: PauseScreensOps).</summary>
    internal interface IAttemptPauseView
    {
        /// <summary>Экраны ракурсов паузы: доступные положения, выбранный ракурс, число ракурсов, второй (S146).</summary>
        void SetPauseCameraScreens(IReadOnlyList<int> positions, int currentCamera, int viewCount, int secondCamera);

        /// <summary>Открыть экран положений паузы (S146).</summary>
        void OpenPauseCamera();

        /// <summary>Закрыть экраны ракурсов паузы (S148).</summary>
        void ClosePauseCameraScreens();

        /// <summary>Экран «Ракурсы эталона» паузы поверх экрана положений (S146, S148, T111f3b3).</summary>
        void OpenPauseViews();

        /// <summary>С экрана «Ракурсы эталона» на экран положений (S146, T109le, T111f3b3).</summary>
        void ClosePauseViewsToCamera();

        /// <summary>«Второй ›»: ряд второго ракурса экрана «Ракурсы эталона» (S146, T111f3b3).</summary>
        void OpenPauseSecondRow();

        /// <summary>«Основной ›»: возврат в основной ряд экрана положений (S146, T111f3b3).</summary>
        void OpenPauseMainRow();

        /// <summary>Листание экрана положений паузы: шаг −1 или +1 (S146, T110y2, T111f3b3).</summary>
        void TurnPauseCameraPage(int delta);

        /// <summary>Экран положений паузы открыт (S148).</summary>
        bool PauseCameraOpen { get; }

        /// <summary>Экран второго ракурса открыт (S148).</summary>
        bool PauseViewsOpen { get; }
    }

    /// <summary>Итоговый экран и отладочная карточка итога (потребитель: FinalOverlay).</summary>
    internal interface IAttemptFinalView
    {
        /// <summary>Итоговый экран (T20): титул, итог, статистика, размер итога.</summary>
        void ShowFinal(string? title, string? bigText, string? stats, double bigFontSize = 88);

        /// <summary>Итог игры вдвоём: две колонки и длительность (duel, T107d).</summary>
        void ShowFinalDuo(IReadOnlyList<GameChrome.DuoFinalColumn> columns, string duration);

        /// <summary>Отладочная карточка итога (T20): титул, итог, статистика, размер итога.</summary>
        void SetFinalCard(string title, string total, string stats, double totalFontSize);

        /// <summary>Отладочная карточка итога вдвоём (duel, T107d): те же две колонки и длительность.</summary>
        void SetFinalDuoCard(IReadOnlyList<GameChrome.DuoFinalColumn> columns, string duration);

        /// <summary>Раскладка отладочного итога: вариант вдвоём или соло (T107d).</summary>
        void SetFinalLayout(bool duo);

        /// <summary>Отладочная карточка итога: видна вне игрового оформления (в игре рисует игровой слой).</summary>
        void SetFinalCardVisible(bool visible);
    }

    /// <summary>Режим показа (потребитель: AttemptFlowCommands через узкую
    /// IAttemptFlowCommandsView).</summary>
    internal interface IAttemptPreviewView
    {
        /// <summary>Режим показа (S106, T109o2): надпись «Показ» и кнопка «Остановить показ».
        /// Член вида носителей (IMediaView.SetPreview) ведёт в ту же операцию GameChrome.SetPreview.</summary>
        void SetPreview(bool on);
    }

    /// <summary>Видео и призрак (T112s-b10-b: выделено из IAttemptStageView по потребителю;
    /// потребитель: VideoFrameStep).</summary>
    internal interface IVideoFrameView
    {
        /// <summary>Зум кадра видео (S21): масштаб по обеим осям.</summary>
        void SetVideoZoom(double zoom);

        /// <summary>Панорама кадра видео (S21, T12): сдвиг по осям.</summary>
        void SetVideoPan(double x, double y);

        /// <summary>Кадр сцены у призрака (S26, S44-S47): рамка танцора и текущего кадра в пикселях
        /// сцены; ширину и высоту панели призрака вид подставляет сам.</summary>
        void SetGhostFrame(bool hasBox, double topPx, double bottomPx, double leftPx, double rightPx,
            double feetYPx, double rootXpx, double curTopPx, double curBottomPx, double curFeetYPx,
            double curLeftPx, double curRightPx, double sliderZoom);

        /// <summary>Высота панели видео (S21): вход следящего кадра.</summary>
        double VideoPanelHeight { get; }

        /// <summary>Ширина призрака в пикселях сцены (S26): вход пересчёта рамки.</summary>
        double GhostWidth { get; }

        /// <summary>Высота призрака в пикселях сцены (S26): вход пересчёта рамки.</summary>
        double GhostHeight { get; }
    }

    /// <summary>Фигура пользователя у призрака: SetGhostUser (наследован из IGhostUserView) и
    /// SetGhostLengths. Потребитель целиком: UserBodyDisplay; AttemptLiveRun зовёт SetGhostUser
    /// через узкую IGhostUserView.</summary>
    internal interface IUserBodyView : IGhostUserView
    {
        /// <summary>Пропорции призрака (S123, T110g).</summary>
        void SetGhostLengths(GhostLengths lengths);
    }

    /// <summary>Поза остановки (T112s-b10-b: выделено из IAttemptStageView по потребителю;
    /// потребитель: AttemptStopPoseOps).</summary>
    internal interface IAttemptStopPoseView
    {
        /// <summary>Индикатор позы остановки: видимость и число секунд до паузы (S107, T110p).</summary>
        void SetStopPoseHold(bool visible, int secondsLeft);
    }

    // --- T112s-b10-b (правка по ревью): общие меньшие и узкие поверхности потребителей ---

    /// <summary>Признаки «играет» и «пауза» игрового экрана (общая меньшая поверхность: зовут
    /// AttemptPlayback и HudTexts.ShowChrome).</summary>
    internal interface IHudStateView
    {
        /// <summary>Игровой экран: признак «трек играет».</summary>
        void SetPlaying(bool playing);

        /// <summary>Игровой экран: признак паузы.</summary>
        void SetPaused(bool paused);
    }

    /// <summary>Число отсчёта попытки (общая меньшая поверхность: зовут AttemptHudOps,
    /// AttemptFlowCommands, AttemptRestart, PrepareCountdown).</summary>
    internal interface ICountdownShowView
    {
        /// <summary>Отсчёт попытки: число секунд или null (S14).</summary>
        void ShowCountdown(int? seconds);
    }

    /// <summary>Строки табло отладки и паузы (узкая поверхность параметра HudTexts.ShowHud:
    /// SetHud, SetPauseHud).</summary>
    internal interface IShowHudView
    {
        /// <summary>HUD отладки: строка состояния (S15, T18).</summary>
        void SetHud(string text);

        /// <summary>HUD отладки на паузе (S22): строки, первая — крупная «поза: NN%».</summary>
        void SetPauseHud(string poseLine, string totalLine, string errorsLine, string timeLine,
            string floorLine, string? legLine);
    }

    /// <summary>Числа игрового экрана (узкая поверхность параметра HudTexts.ShowChrome:
    /// SetTime, SetScore, SetSpeed плюс признаки хода из IHudStateView).</summary>
    internal interface IShowChromeView : IHudStateView
    {
        /// <summary>Игровой экран: время трека и длительность (S53, S54).</summary>
        void SetTime(double tSec, double durationSec);

        /// <summary>Игровой экран: оценка (S53).</summary>
        void SetScore(bool hasScore, double running01, double total01, int errors);

        /// <summary>Игровой экран: скорость.</summary>
        void SetSpeed(double speed);
    }

    /// <summary>Узкая поверхность AttemptHudOps: объект передаётся в HudTexts.ShowHud и
    /// ShowChrome и зовёт ShowCountdown; своих членов нет.</summary>
    internal interface IAttemptHudOpsView : IShowHudView, IShowChromeView, ICountdownShowView
    {
    }

    /// <summary>Узкая поверхность AttemptPlayback: SetPlayButton плюс признаки хода из
    /// IHudStateView.</summary>
    internal interface IAttemptPlaybackView : IHudStateView
    {
        /// <summary>Кнопка «Плей/Пауза» отладки (S102).</summary>
        void SetPlayButton(bool paused);
    }

    /// <summary>Узкая поверхность AttemptFlowCommands: ShowCountdown из ICountdownShowView,
    /// плюс ShowPrepare, SetCountdownOverlay и SetPreview.</summary>
    internal interface IAttemptFlowCommandsView : ICountdownShowView
    {
        /// <summary>Плашка «Приготовиться» или null (S102).</summary>
        void ShowPrepare(string? text);

        /// <summary>Оверлей отсчёта в отладке: виден вне игрового оформления (в игре рисует игровой слой).</summary>
        void SetCountdownOverlay(bool visible);

        /// <summary>Режим показа (S106, T109o2): надпись «Показ» и кнопка «Остановить показ».</summary>
        void SetPreview(bool on);
    }

    /// <summary>Узкая поверхность AttemptRestart для ворот: ShowStartGate; остальные члены
    /// ворот (SetStartGateHint, SetStartGateProgress) класс не зовёт.</summary>
    internal interface IStartGateShowView
    {
        /// <summary>Надпись и подсказка ожидания начальной позы (S104).</summary>
        void ShowStartGate(bool open);
    }

    /// <summary>Узкая поверхность AttemptLiveRun: SetGhostUser; SetGhostLengths класс не зовёт
    /// (его зовёт UserBodyDisplay, потребитель IUserBodyView).</summary>
    internal interface IGhostUserView
    {
        /// <summary>Фигура пользователя у призрака: кадр и отклонения костей для краски (T14).</summary>
        void SetGhostUser(CanonicalFrame? frame, double[]? deviationRad);
    }
}
