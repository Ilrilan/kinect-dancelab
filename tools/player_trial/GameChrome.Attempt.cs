// GameChrome.Attempt.cs — частица вида игры для фичи «ход танца» (T111f5b, specs/player/trial-architecture.md,
// шаблон выноса фичи, п. 3): общий файл вида GameChrome.cs не трогается, класс уже partial.
// Поверхность показа IAttemptView объявлена в Features/AttemptFeature.cs; члены игрового слоя
// (SetTime, ShowCountdown, ShowFinal и другие) — публичные методы GameChrome.
//
// T111f5e: операции показа отладочного слоя окна и призрака переведены на ту же поверхность.
// Отладочные элементы (HUD, кнопка пуска, оверлей отсчёта, карточка итога), призрак и
// видео-трансформы принадлежат окну; окно передаёт их виду один раз при создании фичи
// (UseAttemptElements, вызов в MainWindow.Play.cs, принцип 10 «окно собирает части»), и фича
// показывает только через IAttemptView — контролы ей не передаются (правило 9 шаблона).
// Тела операций — прежние обращения фичи к контролам, перенесённые слово в слово.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using DanceLab.Core.Canonical;

namespace PlayerTrial
{
    internal sealed partial class GameChrome : IAttemptView
    {
        // --- элементы отладочного слоя окна, призрак и видео-трансформы (T111f5e); имена с
        // префиксом attempt — у вида есть собственные элементы игрового слоя (_playButton,
        // _countdownText, _finalCard) ---
        private TextBlock attemptHud = null!;
        private TextBlock attemptCountdownText = null!;
        private Button attemptPlayButton = null!;
        private Border attemptFinalCard = null!;
        private TextBlock attemptFinalTitle = null!;
        private TextBlock attemptFinalTotal = null!;
        private TextBlock attemptFinalStats = null!;
        private StackPanel attemptFinalSoloStack = null!;
        private Grid attemptFinalDuoGrid = null!;
        private TextBlock[] attemptFinalDuoNames = null!;
        private TextBlock[] attemptFinalDuoTitles = null!;
        private TextBlock[] attemptFinalDuoBigs = null!;
        private TextBlock[] attemptFinalDuoStats = null!;
        private TextBlock attemptFinalDuoDuration = null!;
        private GhostCanvas attemptGhost = null!;
        private Slider attemptZoomSlider = null!;
        private Grid attemptVideoPanel = null!;
        private ScaleTransform attemptVideoZoom = null!;
        private TranslateTransform attemptVideoPan = null!;

        /// <summary>Соединение вида с элементами отладочного слоя окна, призраком и
        /// видео-трансформами: один вызов окна при создании фичи, до первого тика (T111f5e).</summary>
        public void UseAttemptElements(TextBlock hud, TextBlock countdownText, Button playButton,
            Border finalCard, TextBlock finalTitle, TextBlock finalTotal, TextBlock finalStats,
            StackPanel finalSoloStack, Grid finalDuoGrid, TextBlock[] finalDuoNames,
            TextBlock[] finalDuoTitles, TextBlock[] finalDuoBigs, TextBlock[] finalDuoStats,
            TextBlock finalDuoDuration, GhostCanvas ghost, Slider zoomSlider, Grid videoPanel,
            ScaleTransform videoZoom, TranslateTransform videoPan)
        {
            attemptHud = hud;
            attemptCountdownText = countdownText;
            attemptPlayButton = playButton;
            attemptFinalCard = finalCard;
            attemptFinalTitle = finalTitle;
            attemptFinalTotal = finalTotal;
            attemptFinalStats = finalStats;
            attemptFinalSoloStack = finalSoloStack;
            attemptFinalDuoGrid = finalDuoGrid;
            attemptFinalDuoNames = finalDuoNames;
            attemptFinalDuoTitles = finalDuoTitles;
            attemptFinalDuoBigs = finalDuoBigs;
            attemptFinalDuoStats = finalDuoStats;
            attemptFinalDuoDuration = finalDuoDuration;
            attemptGhost = ghost;
            attemptZoomSlider = zoomSlider;
            attemptVideoPanel = videoPanel;
            attemptVideoZoom = videoZoom;
            attemptVideoPan = videoPan;
        }

        // строка «поза: NN%» в HUD паузы (S22): на 6 пунктов крупнее обычных строк (базовый FontSize 15)
        private const double PoseLineFontSize = 21.0;

        /// <summary>HUD отладки: строка состояния (S15, T18). Прежнее обращение фичи: hud.Text = text.</summary>
        public void SetHud(string text)
        {
            attemptHud.Text = text;
        }

        /// <summary>HUD отладки на паузе (S22): прежний блок Inlines фичи слово в слово.</summary>
        public void SetPauseHud(string poseLine, string totalLine, string errorsLine, string timeLine,
            string floorLine, string? legLine)
        {
            attemptHud.Inlines.Clear();
            attemptHud.Inlines.Add(new Run(poseLine) { FontSize = PoseLineFontSize });
            attemptHud.Inlines.Add(new Run(totalLine));
            attemptHud.Inlines.Add(new Run(errorsLine));
            attemptHud.Inlines.Add(new Run(timeLine));
            attemptHud.Inlines.Add(new Run(floorLine));
            if (legLine != null)
            {
                attemptHud.Inlines.Add(new Run(Environment.NewLine + legLine));
            }
        }

        /// <summary>Отсчёт попытки в отладке (S14): прежнее обращение countdownText.Text.</summary>
        public void SetCountdown(int seconds)
        {
            attemptCountdownText.Text = seconds.ToString(CultureInfo.InvariantCulture);
        }

        /// <summary>Оверлей отсчёта в отладке: в игре виден игровой слой, оверлей скрыт.</summary>
        public void SetCountdownOverlay(bool visible)
        {
            attemptCountdownText.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>Кнопка «Плей/Пауза» отладки (S102): прежнее обращение playButton.Content.</summary>
        public void SetPlayButton(bool paused)
        {
            attemptPlayButton.Content = paused ? "▶ Плей" : "⏸ Пауза";
        }

        /// <summary>Отладочная карточка итога (T20): титул, итог, статистика, размер итога.</summary>
        public void SetFinalCard(string title, string total, string stats, double totalFontSize)
        {
            attemptFinalTitle.Text = title;
            attemptFinalTotal.Text = total;
            attemptFinalTotal.FontSize = totalFontSize;
            attemptFinalStats.Text = stats;
        }

        /// <summary>Отладочная карточка итога вдвоём (trial-duel, T107d): те же две колонки и длительность.</summary>
        public void SetFinalDuoCard(IReadOnlyList<DuoFinalColumn> columns, string duration)
        {
            for (var i = 0; i < columns.Count && i < attemptFinalDuoNames.Length; i++)
            {
                attemptFinalDuoNames[i].Text = columns[i].Name;
                attemptFinalDuoTitles[i].Text = columns[i].Title;
                attemptFinalDuoBigs[i].Text = columns[i].Big;
                attemptFinalDuoStats[i].Text = columns[i].Stats;
            }

            attemptFinalDuoDuration.Text = duration;
        }

        /// <summary>Раскладка отладочного итога: вариант вдвоём или соло (T107d).</summary>
        public void SetFinalLayout(bool duo)
        {
            attemptFinalSoloStack.Visibility = duo ? Visibility.Collapsed : Visibility.Visible;
            attemptFinalDuoGrid.Visibility = duo ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>Отладочная карточка итога: видна вне игрового оформления (в игре рисует игровой слой).</summary>
        public void SetFinalCardVisible(bool visible)
        {
            attemptFinalCard.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>Зум кадра видео (S21): прежнее обращение videoZoom.ScaleX/ScaleY.</summary>
        public void SetVideoZoom(double zoom)
        {
            attemptVideoZoom.ScaleX = zoom;
            attemptVideoZoom.ScaleY = zoom;
        }

        /// <summary>Панорама кадра видео (S21, T12): прежнее обращение videoPan.X/Y.</summary>
        public void SetVideoPan(double x, double y)
        {
            attemptVideoPan.X = x;
            attemptVideoPan.Y = y;
        }

        /// <summary>Кадр сцены у призрака (S26, S44-S47): прежнее обращение ghost.SetFrame; ширину и
        /// высоту панели призрака вид подставляет сам (ghost.ActualWidth/Height).</summary>
        public void SetGhostFrame(bool hasBox, double topPx, double bottomPx, double leftPx, double rightPx,
            double feetYPx, double rootXpx, double curTopPx, double curBottomPx, double curFeetYPx,
            double curLeftPx, double curRightPx, double sliderZoom)
        {
            attemptGhost.SetFrame(hasBox, topPx, bottomPx, leftPx, rightPx,
                feetYPx, rootXpx, curTopPx, curBottomPx, curFeetYPx,
                curLeftPx, curRightPx, attemptGhost.ActualWidth, attemptGhost.ActualHeight, sliderZoom);
        }

        /// <summary>Фигура пользователя у призрака (T14): прежнее обращение ghost.SetUser.</summary>
        public void SetGhostUser(CanonicalFrame? frame, double[]? deviationRad)
        {
            attemptGhost.SetUser(frame, deviationRad);
        }

        /// <summary>Пропорции призрака (S123, T110g): прежнее обращение ghost.SetLengths.</summary>
        public void SetGhostLengths(GhostLengths lengths)
        {
            attemptGhost.SetLengths(lengths);
        }

        /// <summary>Значение слайдера зума (S21): вход следящего кадра и игрового зума.</summary>
        public double ZoomValue => attemptZoomSlider.Value;

        /// <summary>Высота панели видео (S21): вход следящего кадра.</summary>
        public double VideoPanelHeight => attemptVideoPanel.ActualHeight;

        /// <summary>Ширина призрака в пикселях сцены (S26): вход пересчёта рамки.</summary>
        public double GhostWidth => attemptGhost.ActualWidth;

        /// <summary>Высота призрака в пикселях сцены (S26): вход пересчёта рамки.</summary>
        public double GhostHeight => attemptGhost.ActualHeight;
    }
}
