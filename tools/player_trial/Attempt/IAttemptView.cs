// T111f8p (T111f8, specs/player/trial-architecture.md): контракт IAttemptView фичи попытки — вынесен из AttemptFeature.cs слово в слово.

using System.Collections.Generic;
using DanceLab.Core.Canonical;

namespace PlayerTrial
{
    /// <summary>Поверхность показа хода танца (принцип 5): ровно те члены вида, которые перенесённый код
    /// зовёт сегодня. Реализует GameChrome (объявление — в GameChrome.Attempt.cs; члены вида публичные).</summary>
    internal interface IAttemptView
    {
        /// <summary>Строка подсказки меню паузы: свой текст паузы, без «и назад» (S148, T110y1b).</summary>
        void SetPauseMenuHint(string text);

        /// <summary>Меню паузы: открыть или закрыть (S103).</summary>
        void SetPauseMenu(bool open);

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

        /// <summary>Игровой экран: время трека и длительность (S53, S54).</summary>
        void SetTime(double tSec, double durationSec);

        /// <summary>Игровой экран: оценка (S53).</summary>
        void SetScore(bool hasScore, double running01, double total01, int errors);

        /// <summary>Игровой экран: признак «трек играет».</summary>
        void SetPlaying(bool playing);

        /// <summary>Игровой экран: признак паузы.</summary>
        void SetPaused(bool paused);

        /// <summary>Игровой экран: скорость.</summary>
        void SetSpeed(double speed);

        /// <summary>Игровой экран: зум.</summary>
        void SetZoom(double zoom);

        /// <summary>Отсчёт попытки: число секунд или null (S14).</summary>
        void ShowCountdown(int? seconds);

        /// <summary>Плашка «Приготовиться» или null (S102).</summary>
        void ShowPrepare(string? text);

        /// <summary>Режим показа (S106, T109o2): надпись «Показ» и кнопка «Остановить показ».
        /// Член вида носителей (IMediaView.SetPreview) ведёт в ту же операцию GameChrome.SetPreview.</summary>
        void SetPreview(bool on);

        /// <summary>Итоговый экран (T20): титул, итог, статистика, размер итога.</summary>
        void ShowFinal(string? title, string? bigText, string? stats, double bigFontSize = 88);

        /// <summary>Итог игры вдвоём: две колонки и длительность (trial-duel, T107d).</summary>
        void ShowFinalDuo(IReadOnlyList<GameChrome.DuoFinalColumn> columns, string duration);

        /// <summary>Индикатор позы остановки: видимость и число секунд до паузы (S107, T110p).</summary>
        void SetStopPoseHold(bool visible, int secondsLeft);

        /// <summary>Подсказка ожидания начальной позы (S105).</summary>
        void SetStartGateHint(string hint);

        /// <summary>Надпись и подсказка ожидания начальной позы (S104).</summary>
        void ShowStartGate(bool open);

        /// <summary>Полоса удержания начальной позы (T110v).</summary>
        void SetStartGateProgress(double fraction01);

        // --- отладочный слой окна и призрак (T111f5e): операции показа, прежде шедшие мимо
        // поверхности через поля-контролы фичи. Элементы отладочного слоя, призрак и
        // видео-трансформы окно передаёт виду один раз при создании фичи
        // (GameChrome.UseAttemptElements); тела операций — прежние обращения к контролам
        // слово в слово. Имена — в стиле соседних членов. ---

        /// <summary>HUD отладки: строка состояния (S15, T18).</summary>
        void SetHud(string text);

        /// <summary>HUD отладки на паузе (S22): строки, первая — крупная «поза: NN%».</summary>
        void SetPauseHud(string poseLine, string totalLine, string errorsLine, string timeLine,
            string floorLine, string? legLine);

        /// <summary>Отсчёт попытки в отладке: число секунд (S14).</summary>
        void SetCountdown(int seconds);

        /// <summary>Оверлей отсчёта в отладке: виден вне игрового оформления (в игре рисует игровой слой).</summary>
        void SetCountdownOverlay(bool visible);

        /// <summary>Кнопка «Плей/Пауза» отладки (S102).</summary>
        void SetPlayButton(bool paused);

        /// <summary>Отладочная карточка итога (T20): титул, итог, статистика, размер итога.</summary>
        void SetFinalCard(string title, string total, string stats, double totalFontSize);

        /// <summary>Отладочная карточка итога вдвоём (trial-duel, T107d): те же две колонки и длительность.</summary>
        void SetFinalDuoCard(IReadOnlyList<GameChrome.DuoFinalColumn> columns, string duration);

        /// <summary>Раскладка отладочного итога: вариант вдвоём или соло (T107d).</summary>
        void SetFinalLayout(bool duo);

        /// <summary>Отладочная карточка итога: видна вне игрового оформления (в игре рисует игровой слой).</summary>
        void SetFinalCardVisible(bool visible);

        /// <summary>Зум кадра видео (S21): масштаб по обеим осям.</summary>
        void SetVideoZoom(double zoom);

        /// <summary>Панорама кадра видео (S21, T12): сдвиг по осям.</summary>
        void SetVideoPan(double x, double y);

        /// <summary>Кадр сцены у призрака (S26, S44-S47): рамка танцора и текущего кадра в пикселях
        /// сцены; ширину и высоту панели призрака вид подставляет сам.</summary>
        void SetGhostFrame(bool hasBox, double topPx, double bottomPx, double leftPx, double rightPx,
            double feetYPx, double rootXpx, double curTopPx, double curBottomPx, double curFeetYPx,
            double curLeftPx, double curRightPx, double sliderZoom);

        /// <summary>Фигура пользователя у призрака: кадр и отклонения костей для краски (T14).</summary>
        void SetGhostUser(CanonicalFrame? frame, double[]? deviationRad);

        /// <summary>Пропорции призрака (S123, T110g).</summary>
        void SetGhostLengths(GhostLengths lengths);

        /// <summary>Значение слайдера зума (S21): вход следящего кадра и игрового зума.</summary>
        double ZoomValue { get; }

        /// <summary>Высота панели видео (S21): вход следящего кадра.</summary>
        double VideoPanelHeight { get; }

        /// <summary>Ширина призрака в пикселях сцены (S26): вход пересчёта рамки.</summary>
        double GhostWidth { get; }

        /// <summary>Высота призрака в пикселях сцены (S26): вход пересчёта рамки.</summary>
        double GhostHeight { get; }
    }
}
