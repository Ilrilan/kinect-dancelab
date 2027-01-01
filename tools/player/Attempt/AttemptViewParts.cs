// T112s-b10-a (T112s, specs/player/architecture.md:97): поверхности попытки по частям экрана.
// T112s-b10-b: каждая поверхность содержит только те члены, которые зовёт её потребитель;
// поверхность с несколькими потребителями делится по потребителям. Сигнатуры из IAttemptView.cs
// слово в слово. IAttemptView (IAttemptView.cs) наследует все части и остаётся объединением для
// корня сборки и заглушки тестов. Реализация всех членов: GameChrome (GameChrome.Attempt.cs).

using System.Collections.Generic;
using DanceLab.Core.Canonical;

namespace DanceLab.Player
{
    /// <summary>Ворота начальной позы (потребители: AttemptStartGateOps, AttemptRestart).</summary>
    internal interface IAttemptGateView
    {
        /// <summary>Подсказка ожидания начальной позы (S105).</summary>
        void SetStartGateHint(string hint);

        /// <summary>Надпись и подсказка ожидания начальной позы (S104).</summary>
        void ShowStartGate(bool open);

        /// <summary>Полоса удержания начальной позы (T110v).</summary>
        void SetStartGateProgress(double fraction01);
    }

    /// <summary>HUD и табло (потребители: HudTexts, AttemptHudOps, AttemptPlayback).</summary>
    internal interface IAttemptHudView
    {
        /// <summary>HUD отладки: строка состояния (S15, T18).</summary>
        void SetHud(string text);

        /// <summary>HUD отладки на паузе (S22): строки, первая — крупная «поза: NN%».</summary>
        void SetPauseHud(string poseLine, string totalLine, string errorsLine, string timeLine,
            string floorLine, string? legLine);

        /// <summary>Игровой экран: время трека и длительность (S53, S54).</summary>
        void SetTime(double tSec, double durationSec);

        /// <summary>Игровой экран: оценка (S53).</summary>
        void SetScore(bool hasScore, double running01, double total01, int errors);

        /// <summary>Игровой экран: скорость.</summary>
        void SetSpeed(double speed);

        /// <summary>Игровой экран: признак «трек играет».</summary>
        void SetPlaying(bool playing);

        /// <summary>Игровой экран: признак паузы.</summary>
        void SetPaused(bool paused);

        /// <summary>Кнопка «Плей/Пауза» отладки (S102).</summary>
        void SetPlayButton(bool paused);
    }

    /// <summary>Отсчёт попытки (потребители: PrepareCountdown, AttemptRestart, AttemptHudOps,
    /// AttemptFlowCommands).</summary>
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

    /// <summary>Режим показа (потребитель: AttemptFlowCommands).</summary>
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

    /// <summary>Фигура пользователя у призрака (T112s-b10-b: выделено из IAttemptStageView
    /// по потребителям; потребители: AttemptLiveRun, UserBodyDisplay).</summary>
    internal interface IUserBodyView
    {
        /// <summary>Фигура пользователя у призрака: кадр и отклонения костей для краски (T14).</summary>
        void SetGhostUser(CanonicalFrame? frame, double[]? deviationRad);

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
}
