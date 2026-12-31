// T111f8pg6: размеры по окну экрана до трека вынесены из PreGameChrome.cs (правило
// размеров, T111f8): два метода раскладки, которые только читают класс и зовут его
// методы. Состояние размеров остаётся полями PreGameChrome; тип пишет и читает
// их через параметр chrome, код перенесён слово в слово.

using System;
using System.Windows;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>
    /// Раскладка экрана до трека по размеру окна (T111f8pg6): плашки шапки, шрифты
    /// экранов сцены и входа, колонки экранов сцены, панель наставника и верх поля
    /// содержания. Вызвавшие части класса зовут переходники PreGameChrome.
    /// </summary>
    internal static class ChromeGridMetrics
    {
        /// <summary>Размеры по окну: плашки шапки не ниже 0,05 H (растут, если содержимое
        /// выше, T109lm), шрифты экранов сцены и входа; в рамке строки, шапка и полоса
        /// ведутся ApplyBandFrameMetrics. Сдвиг плашек от краёв ведёт UpdatePlateOffsets
        /// (T109lb2).</summary>
        internal static void Update(PreGameChrome chrome)
        {
            var area = chrome.band.FrameAreaSize(); // от площади: ActualHeight корня может остаться прежним (T110y3d)
            var height = area.Height;
            var width = area.Width;
            if (height <= 0 || width <= 0)
            {
                return; // окно ещё не разметлено
            }

            var plateHeight = 0.05 * height;
            chrome.headerView.BackButton.MinHeight = plateHeight;
            chrome.headerView.ProfileButton.MinHeight = plateHeight;
            chrome.UpdatePlateOffsets();
            if (chrome.band.IsBandFrame)
            {
                chrome.band.ApplyBandFrameMetrics(); // строки рамки, шапка 0,154 H, полоса и индикатор (T110y1)
            }

            // подсказка входа стоит под заголовками блока с промежутком не меньше 0,012 высоты
            // площади («Экраны сцены в сетке», 19.12.2026; T109lm)
            chrome.loginNote.Margin = new Thickness(0, 0.012 * height, 0, 0);
            // экраны сцены в рамке с полосой (T110y3b): колонки макета проверки и блоков
            // таблицы параметров стоят по слотам ряда содержания StripMath.Row(5)
            chrome.ApplySceneFieldColumns(chrome.sceneCheckScreen, 3);
            chrome.ApplySceneFieldColumns(chrome.sceneParamsTable, 2);
            // экраны сцены в сетке (T109t4): зазоры таблицы параметров и макета проверки,
            // шрифты текстов, подсказка вращения 3D сцены и размеры полной настройки
            chrome.sceneCheckHintPx = 0.03 * height;
            chrome.sceneCheckInfoPx = 0.023 * height;
            chrome.sceneParamsFontPx = 0.028 * height; // таблица крупнее (ux-scene, замечание 2, T112z-e3-b); минимум подбора прежний, 0.02 H
            chrome.sceneParamsEmptyPx = 0.032 * height; // «Сцена не настроена» заголовком (ux-scene, замечание 3, T112z-e3-b)
            chrome.UpdateSceneCheckMockSize();
            chrome.scene3dCanvas.HintFontSize = 0.02 * height;
            // подписи рисунка 3D сцены («Телевизор N″», «Сенсор») — 0,02 высоты площади
            // («Размеры шрифтов», 19.12.2026: 11 пикселей мелко для телевизора)
            chrome.scene3dCanvas.LabelFontSize = 0.02 * height;
            // экран «Ракурс»: направление положения (вторая строка подписи) — 0,025 высоты
            // площади, номер остаётся («Размеры шрифтов», 19.12.2026); полоса положений
            // стоит в band.BandPanel (T110y2)
            CameraRowsBuilder.ApplyDirectionFonts(chrome.band.BandPanel, chrome.band.BandPanel, 0.025 * height);
            // блок входа: заголовок («Привет, …») 0,04 высоты площади, подсказка
            // «Встаньте в кадр и повторите» 0,028 («Размеры шрифтов», 19.12.2026)
            chrome.loginHeading.FontSize = 0.04 * height;
            chrome.loginNote.FontSize = 0.028 * height;
            chrome.UpdateSceneSetupMetrics();
            // панель наставника обучения (раскладка «Обучение», T109ze; рамка редакции 3,
            // T110y3a: панель в поле содержания): два слота ряда содержания (T110y3i), высота —
            // фактическая панель (поле содержания 0,579 H с полосой), в старой рамке 0,60
            // высоты; сцена 420x520 вписывается в панель целым масштабом, поля рамки 12 и
            // линия 1 учтены
            var (mentorLeft, mentorWidth) = chrome.MentorPanelGeometry(width, height);
            chrome.tutorialView.MentorPanel.Width = mentorWidth;
            // левый край панели — левый край первого слота ряда содержания без листания
            // (T110y3g): пересчёт при смене размера окна вместе с остальной геометрией; правое
            // и вертикальное поля — 12
            chrome.tutorialView.MentorPanel.Margin = new Thickness(mentorLeft, 12, 12, 12);
            chrome.PlaceTutorialColumn(); // колонка текста шага справа от панели (T110y3e)
            var innerW = Math.Max(1.0, mentorWidth - 26.0);
            var panelHeight = chrome.tutorialView.MentorPanel.ActualHeight > 0 ? chrome.tutorialView.MentorPanel.ActualHeight : 0.60 * height;
            var innerH = Math.Max(1.0, panelHeight - 26.0);
            var stageScale = Math.Min(innerW / 420.0, innerH / 520.0);
            chrome.tutorialView.StageScale.ScaleX = stageScale;
            chrome.tutorialView.StageScale.ScaleY = stageScale;
            // экраны сцены строят тексты от размеров окна: шрифты показанного экрана
            // обновляются на месте — текст и выбор ступени не сбрасываются (T109t4)
            if (chrome.CurrentScreen == PreGameScreen.SceneParams)
            {
                chrome.FitSceneParamsFonts(); // базовый шрифт и подбор по ширине блока (S140, T109t5b)
                if (chrome.sceneParamsEmptyText != null)
                {
                    chrome.sceneParamsEmptyText.FontSize = chrome.sceneParamsEmptyPx;
                }
            }
            else if (chrome.CurrentScreen == PreGameScreen.SceneCheck)
            {
                chrome.sceneCheckHint.FontSize = chrome.sceneCheckHintPx;
                chrome.sceneCheckCounter.FontSize = chrome.sceneCheckInfoPx;
                chrome.sceneCheckResult.FontSize = chrome.sceneCheckInfoPx;
            }
        }

        /// <summary>Фактический верх поля содержания в координатах корня (T110y3f): поле стоит
        /// прижатым к низу строки 0, поэтому верх — фактическая строка 0 минус фактическая
        /// высота поля (значения ставит ApplyBandFrameMetrics); до первой разметки — доли
        /// рамки 0,733 − 0,579 = 0,154 H. Чтение позиций дерева здесь не годится: смену
        /// размера окна SizeChanged ловит посреди прохода разметки, когда поле ещё стоит
        /// по старым строкам.</summary>
        internal static double ContentFieldTop(PreGameChrome chrome)
        {
            var height = chrome.LayoutHeight;
            if (chrome.root.ActualHeight > 0 && chrome.root.RowDefinitions.Count > 0
                && chrome.root.RowDefinitions[0].Height.IsAbsolute)
            {
                var row0 = chrome.root.RowDefinitions[0].Height.Value;
                var panelHeight = double.IsNaN(chrome.contentPanel.Height) ? row0 : chrome.contentPanel.Height;
                return Math.Max(0.0, row0 - panelHeight);
            }

            return 0.154 * height;
        }
    }
}
