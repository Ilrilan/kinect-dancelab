// Рамка с полосой и рядами экранов до трека (T110y1, «Считалка» редакции 3) — подвид вида
// PreGameChrome (T111f8l, specs/player/architecture.md, задача T111f8 «Размеры
// файлов»); второй круг по решению ведущего — композиция сущностей: полоса кнопок (Band)
// и ряды содержания (ContentRows), здесь признак рамки, индикатор листания, пересчёт
// геометрии при смене размера и обновление после показа корня. Тела перенесены слово в
// слово; элементы в каркас добавляет Attach, связь с видом — действия конструктора;
// доступы партиалов вида к полосе и рядам — прежние свойства рамки пересылками.

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;

namespace DanceLab.Player
{
    /// <summary>Рамка с полосой и рядами экранов до трека (T110y1, «Считалка» редакции 3;
    /// T111f8l, второй круг): признак рамки (UseBandFrame), индикатор листания
    /// (SetPageIndicator), пересчёт геометрии при смене размера (ApplyBandFrameMetrics,
    /// BandFrameGeometry), обновление после показа корня (RefreshBandFrame); полоса кнопок —
    /// Band, ряды содержания — ContentRows. Связь с видом — действия конструктора (строка
    /// состояния, общий пересчёт размеров, геометрия карточки записи, текущий экран, наличие
    /// листаемого списка) и Attach в корневую сетку.</summary>
    internal sealed class BandFrame
    {
        /// <summary>Связь с видом (T111f8l): корневая сетка экранов (строки, размеры, родитель
        /// для FrameAreaSize), шапка и строка подсказки (высоту и шрифт ведёт геометрия рамки),
        /// поле содержания (ряды рамки кладут в него элементы), строка состояния, общий
        /// пересчёт размеров вида, геометрия карточки записи, текущий экран, наличие
        /// листаемого списка.</summary>
        private readonly RootGrid root;
        private readonly FrameworkElement header;
        private readonly TextBlock statusHint;
        private readonly Panel contentPanel;
        private readonly Action<string> setStatusLine;
        private readonly Action updateGridMetrics;
        private readonly Action updateRecordCardGeometry;
        private readonly Func<PreGameScreen> currentScreen;
        private readonly Func<bool> hasPages;

        /// <summary>Полоса кнопок рамки (T110y1; второй круг): панель, кнопки и надписи,
        /// состояние последнего SetBand; метрики рамки — её связь конструктора.</summary>
        private readonly Band band;

        /// <summary>Ряды содержания рамки (S145, T110y2, T110y3a; второй круг): ряд целей
        /// над карточкой записи и ряд карточек в поле содержания.</summary>
        private readonly ContentRows rows;

        /// <summary>Индикатор листания в боковых полях полосы (T110y1, S149; правка первого
        /// контура T110y2f): один класс PageIndicator для экранов до трека и экранов паузы;
        /// целей жеста не даёт.</summary>
        private readonly PageIndicator pageIndicator = new PageIndicator();

        /// <summary>Рамка с полосой (T110y1) показана: истина на экранах с жестами, ложь на
        /// входе — там пустая строка подсказки остаётся пустой (T110y1b); ведёт UseBandFrame.
        /// Прежней сетки «ряд 1 / ряд 2» больше нет (T110y3c).</summary>
        private bool bandFrame;

        public BandFrame(RootGrid root, FrameworkElement header, TextBlock statusHint, Panel contentPanel,
            Action<string> setStatusLine, Action updateGridMetrics, Action updateRecordCardGeometry,
            Func<PreGameScreen> currentScreen, Func<bool> hasPages)
        {
            this.root = root;
            this.header = header;
            this.statusHint = statusHint;
            this.contentPanel = contentPanel;
            this.setStatusLine = setStatusLine;
            this.updateGridMetrics = updateGridMetrics;
            this.updateRecordCardGeometry = updateRecordCardGeometry;
            this.currentScreen = currentScreen;
            this.hasPages = hasPages;
            band = new Band(root, ApplyBandFrameMetrics); // метрики рамки — пересчёт полосы (T111f8l)
            rows = new ContentRows(root, contentPanel, () => LayoutHeight,
                () => band.BandPanel.Visibility == Visibility.Visible); // верх ряда карточек от видимости полосы
        }

        /// <summary>Элементы рамки в каркас на прежнем месте построения (T111f8l): поле
        /// содержания в строке 0 под шапкой (0,154-0,690 H), полоса и холст индикатора в
        /// строке 3 (0,774-0,938 H); зовёт конструктор вида — порядок добавления тот же.</summary>
        public void Attach()
        {
            Grid.SetRow(contentPanel, 0);
            root.Children.Add(contentPanel);
            Grid.SetRow(band.BandPanel, 3);
            root.Children.Add(band.BandPanel);
            Grid.SetRow(pageIndicator.Canvas, 3);
            root.Children.Add(pageIndicator.Canvas);
        }

        /// <summary>Полоса кнопок новой рамки: панель и её кнопки — партиалы вида и общая
        /// раскладка читают напрямую (подвид `BandFrame`, T111f8l).</summary>
        internal Grid BandPanel => band.BandPanel;

        internal List<Button> BandButtons => band.BandButtons;

        /// <summary>Надписи кнопок полосы в порядке (T110y1); полосы нет — пусто.</summary>
        internal IReadOnlyList<string> BandTitles => band.BandTitles;

        /// <summary>Число кнопок полосы (T110y1).</summary>
        internal int BandCount => band.BandCount;

        /// <summary>Ряд целей над карточкой записи: кнопки и элементы ряда — партиалы вида
        /// читают напрямую (подвид `BandFrame`, T111f8l).</summary>
        internal List<Button> ContentRowButtons => rows.ContentRowButtons;

        internal List<FrameworkElement?> ContentRowElements => rows.ContentRowElements;

        internal TextBlock? ContentRowLabel { get => rows.ContentRowLabel; set => rows.ContentRowLabel = value; }

        /// <summary>Карточки ряда содержания (T110y3a) — партиалы вида читают напрямую.</summary>
        internal List<FrameworkElement> CardsRowElements => rows.CardsRowElements;

        /// <summary>Новая ли рамка показана (T110y1): выбирает UseBandFrame.</summary>
        internal bool IsBandFrame => bandFrame;

        /// <summary>Индикатор листания показан (T110y1, S149): есть стрелка вперёд или назад.</summary>
        internal bool PageIndicatorVisible => pageIndicator.IsVisible;

        /// <summary>Кольца индикатора листания — для безоконных проверок раскладки (T110y1b):
        /// размеры и позицию ведёт PageIndicator.Layout.</summary>
        internal FrameworkElement PageRingForwardElement => pageIndicator.RingForwardElement;

        internal FrameworkElement PageRingBackwardElement => pageIndicator.RingBackwardElement;

        /// <summary>Высота площади для строителей рядов (T110y2): до первой разметки окна
        /// ActualHeight равен нулю — берётся высота окна по умолчанию 780 («Считалка»); то же
        /// выражение, что у вида (T111f8l: корень передан конструктором).</summary>
        private double LayoutHeight => root.ActualHeight > 0 ? root.ActualHeight : 780.0;

        /// <summary>
        /// Переключает признак рамки с полосой (T110y1, «Считалка» редакции 3): истина на
        /// экранах с жестами, ложь на входе (S142). Строки 690/33/51/164/62 строит конструктор —
        /// прежней сетки «ряд 1 / ряд 2» больше нет (T110y3c); при уходе с рамки содержание
        /// и полоса чистятся, строка подсказки сбрасывается. Очистки полосы и рядов — их
        /// Clear теми же строками прежнего тела (T111f8l, второй круг).
        /// </summary>
        internal void UseBandFrame(bool on)
        {
            if (bandFrame == on)
            {
                return;
            }

            bandFrame = on;
            if (!on)
            {
                // экран без рамки (вход): содержание и полоса чистятся, чтобы не просвечивали
                // сквозь панель входа; строка подсказки пустая, как раньше (T110y1b)
                contentPanel.Children.Clear();
                contentPanel.Visibility = Visibility.Collapsed;
                band.Clear(); // очистка полосы прежнего UseBandFrame (T111f8l)
                rows.Clear(); // очистка рядов содержания прежнего UseBandFrame (T111f8l)
                SetPageIndicator(false, false, 0.0, 0.0);
                setStatusLine(string.Empty);
            }

            ApplyBandFrameMetrics();
        }

        /// <summary>Точные размеры новой рамки от игровой площади (T110y1, T112z-e4-b): с полосой
        /// строки 0,690/0,033/0,051/0,164/0,062 H (зазор StripMath.BandGapFrac), без полосы
        /// 0,733/0,033/0,008 H (строка 3 свёрнута, поле содержания до строки подсказки),
        /// шапка 0,154 H, поле содержания 0,536 H под ней, шрифт подсказки 0,023 H,
        /// геометрия кнопок полосы и индикатора листания. Осталась операцией рамки (T111f8l):
        /// пишет строки корня, высоту шапки и шрифт подсказки — элементы вида, и зовёт
        /// геометрию карточки записи вида; чистой функцией потребовала бы около шестнадцати
        /// параметров на пяти местах вызова.</summary>
        internal void ApplyBandFrameMetrics()
        {
            if (!bandFrame)
            {
                return;
            }

            var area = FrameAreaSize(); // от площади: ActualHeight корня может остаться прежним (T110y3d)
            var height = area.Height;
            var width = area.Width;
            var hasBand = band.BandCount > 0;
            if (height <= 0 || width <= 0)
            {
                return; // окно ещё не разметлено: остаются звёздные строки
            }

            // строки рамки до трека закреплены S148; с полосой строка подсказки стоит над полной
            // зоной полосы, как на паузе и итогах (S148): зазор StripMath.BandGapFrac, главное поле — остаток
            var mainField = hasBand ? 1.0 - (0.033 + StripMath.BandGapFrac + StripMath.BandHeightFrac + 0.062) : 0.733; // 0,690 H
            var heights = new[] { mainField, 0.033, hasBand ? StripMath.BandGapFrac : 0.008, hasBand ? StripMath.BandHeightFrac : 0.0, 0.062 }; // прежний локал rows (T111f8l: поле rows — ряды содержания)
            for (var i = 0; i < heights.Length && i < root.RowDefinitions.Count; i++)
            {
                root.RowDefinitions[i].Height = new GridLength(heights[i] * height);
            }

            header.Height = 0.154 * height;
            statusHint.FontSize = 0.023 * height;
            contentPanel.Visibility = Visibility.Visible;
            band.BandPanel.Visibility = hasBand ? Visibility.Visible : Visibility.Collapsed;
            if (hasBand)
            {
                contentPanel.Height = (mainField - 0.154) * height; // 0,154-0,690 H
                contentPanel.VerticalAlignment = VerticalAlignment.Bottom;
            }
            else
            {
                contentPanel.Height = double.NaN; // полосы нет: содержание до строки подсказки
                contentPanel.VerticalAlignment = VerticalAlignment.Stretch;
            }

            BandFrameGeometry.UpdateBandButtonsGeometry(band.BandButtons, band.IsPaged, width, height);
            BandFrameGeometry.UpdateContentRowGeometry(rows.ContentRowElements, root.ActualWidth, LayoutHeight); // ряд целей над карточкой записи (S145, T110y2)
            BandFrameGeometry.UpdateCardsRowGeometry(rows.CardsRowElements, rows.CardsRowPaged, root.ActualWidth, LayoutHeight, band.BandPanel, contentPanel); // ряд карточек «Записей», «Истории», «Что потренировать» (T110y3a)
            updateRecordCardGeometry(); // карточка записи: верх 0,518 H от фактического верха поля (T110y3f)
            BandFrameGeometry.ApplyPageIndicatorGeometry(pageIndicator, band.BandButtons, currentScreen(), width, height);
        }

        /// <summary>Полоса кнопок (T110y1, контракт «Окно») — пересылка к полосе
        /// (второй круг: тело в `Band`).</summary>
        internal void SetBand(bool paged, params BandItem[] items)
        {
            band.SetBand(paged, items);
        }

        /// <summary>Полоса из готовых кнопок (T110y3a, обучение) — пересылка к полосе
        /// (второй круг: тело в `Band`).</summary>
        internal void SetBandButtons(params Button[] buttons)
        {
            band.SetBandButtons(buttons);
        }

        /// <summary>Кнопка полосы по надписи из последнего SetBand; нет — null (T110y3b) —
        /// пересылка к полосе (второй круг: тело в `Band`).</summary>
        internal Button? FindBandButton(string title)
        {
            return band.FindBandButton(title);
        }

        /// <summary>Ряд целей в поле содержания над карточкой записи (S145, T110y2) —
        /// пересылка к рядам (второй круг: тело в `ContentRows`).</summary>
        internal void SetContentRow(params BandItem[] items)
        {
            rows.SetContentRow(items);
        }

        /// <summary>Раскладка ряда содержания (S145, T110y2) — пересылка к рядам
        /// (второй круг: тело в `ContentRows`).</summary>
        internal void PlaceContentRowItems()
        {
            rows.PlaceContentRowItems();
        }

        /// <summary>Ряд карточек в поле содержания (T110y3a) — пересылка к рядам
        /// (второй круг: тело в `ContentRows`).</summary>
        internal void PlaceCardsRow(IReadOnlyList<FrameworkElement> cards, bool paged)
        {
            rows.PlaceCardsRow(cards, paged);
        }

        /// <summary>Индикатор листания у края (T110y1, S149): «›» показывается, когда есть
        /// следующая страница, «‹» — когда есть предыдущая; кольца заполняются по прогрессу
        /// 0..1. Показ в новой рамке на листаемом экране: с видимой полосой (T110y2) и на
        /// свёрнутой полосе — «История» и «Что потренировать» (T110y3a). Целью жеста не
        /// является.</summary>
        public void SetPageIndicator(bool showForward, bool showBackward, double forwardProgress, double backwardProgress)
        {
            if (bandFrame && hasPages() && (showForward || showBackward))
            {
                pageIndicator.Set(showForward, showBackward, forwardProgress, backwardProgress);
            }
            else
            {
                pageIndicator.Set(false, false, 0.0, 0.0);
            }

            BandFrameGeometry.ApplyPageIndicatorGeometry(pageIndicator, band.BandButtons, currentScreen(), root.ActualWidth, root.ActualHeight);
        }

        /// <summary>Пересчитать геометрию рамки от площади после показа корня (T110y3d): пока
        /// корень свёрнут (игра, отладка), SizeChanged у него не приходит, и строки остаются
        /// посчитанными от прежней высоты окна; после показа размер корня может не измениться
        /// (он остаётся прежним, события нет), поэтому пересчёт меряет родителя корня — игровую
        /// площадь. Зовёт окно при возврате на ступень PreGame (ApplyStage).</summary>
        public void RefreshBandFrame()
        {
            updateGridMetrics();
        }

        /// <summary>Размер площади для расчётов рамки (T110y3d): родитель корня — игровая
        /// площадь (shell у окна); после показа свёрнутого корня ActualHeight корня может
        /// остаться от прежнего размера окна, а событие SizeChanged у свёрнутого корня не
        /// приходит. Корень вне дерева — размеры самого корня (безоконные проверки).</summary>
        internal Size FrameAreaSize()
        {
            return VisualTreeHelper.GetParent(root) is FrameworkElement parent
                    && parent.ActualWidth > 0 && parent.ActualHeight > 0
                ? new Size(parent.ActualWidth, parent.ActualHeight)
                : new Size(root.ActualWidth, root.ActualHeight);
        }
    }
}
