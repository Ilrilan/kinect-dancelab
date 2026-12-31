// NextUpScreen.cs — экран «Что потренировать»: ряд карточек рекомендаций страницами
// по пять; совет модели — в поле содержания над рядом (T112z-e3-c), строка состояния —
// подсказке жеста и голоса. Вынесено из PreGameChrome.Profiles.cs
// (T111f8sl25, правило размеров файлов): код перенесён без изменений; состояние
// (рекомендации, каталог, совет модели, страница) и общие элементы рамки остаются
// в PreGameChrome и передаются параметрами конструктора и методов.

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>
    /// Экран «Что потренировать» (S147, T109ld; рамка редакции 3, T110y3a): полосы нет,
    /// в поле содержания пояснение и ряд карточек вариантов страницами по пять; строка-
    /// карточка — цель жеста и клик мышью; совет модели или «Пока нечего посоветовать»
    /// стоит в поле содержания над рядом (T112z-e3-c), строка состояния — подсказке
    /// жеста и голоса. Состояние (рекомендации, каталог, совет модели, страница, тексты
    /// и кнопки строк) принадлежит PreGameChrome: его читает навигация и регрессия —
    /// оно передаётся параметрами (T111f8sl25).
    /// </summary>
    internal sealed class NextUpScreen
    {
        private readonly Panel contentPanel;
        private readonly List<FrameworkElement?> contentRowElements;
        private readonly List<Button> contentRowButtons;
        private readonly Action<TextBlock?> setContentRowLabel;
        private readonly Action<bool, BandItem[]> setBand;
        private readonly Action<IReadOnlyList<FrameworkElement>, bool> placeCardsRow;
        private readonly Action<bool, bool, double, double> setPageIndicator;
        private readonly Action<string> setStatusLine;
        private readonly Func<string> statusHint;
        private readonly Func<string, string, string, Button> makeRowCard;
        private readonly Func<double> layoutHeight;
        private readonly List<Button> nextUpRowButtons;
        private readonly List<string> recommendRowTexts;
        private readonly Action? onSectionShown;
        private readonly Action updateStatus;

        /// <summary>Пояснение над рядом карточек из последней сборки (T112z-e3-c): совет
        /// модели или «Пока нечего посоветовать»; ответ модели приходит позже сборки и
        /// обновляет текст на месте (UpdateStatusLine).</summary>
        private TextBlock? explanation;

        public NextUpScreen(
            Panel contentPanel,
            List<FrameworkElement?> contentRowElements,
            List<Button> contentRowButtons,
            Action<TextBlock?> setContentRowLabel,
            Action<bool, BandItem[]> setBand,
            Action<IReadOnlyList<FrameworkElement>, bool> placeCardsRow,
            Action<bool, bool, double, double> setPageIndicator,
            Action<string> setStatusLine,
            Func<string> statusHint,
            Func<string, string, string, Button> makeRowCard,
            Func<double> layoutHeight,
            List<Button> nextUpRowButtons,
            List<string> recommendRowTexts,
            Action? onSectionShown,
            Action updateStatus)
        {
            this.contentPanel = contentPanel;
            this.contentRowElements = contentRowElements;
            this.contentRowButtons = contentRowButtons;
            this.setContentRowLabel = setContentRowLabel;
            this.setBand = setBand;
            this.placeCardsRow = placeCardsRow;
            this.setPageIndicator = setPageIndicator;
            this.setStatusLine = setStatusLine;
            this.statusHint = statusHint;
            this.makeRowCard = makeRowCard;
            this.layoutHeight = layoutHeight;
            this.nextUpRowButtons = nextUpRowButtons;
            this.recommendRowTexts = recommendRowTexts;
            this.onSectionShown = onSectionShown;
            this.updateStatus = updateStatus;
        }

        /// <summary>Экран «Что потренировать» (S147, T109ld; рамка редакции 3, T110y3a):
        /// тело RebuildNextUp из PreGameChrome.Profiles.cs без изменений; возвращает
        /// страницу с поправкой на выход за конец списка (T111f8sl25). catalogRef — те же
        /// танцы каталога, по которым считались правила, для названий строк.</summary>
        public int Rebuild(IReadOnlyList<Recommendation> recommendations, IReadOnlyList<DanceRef> catalogRef,
            int page, int rowsPerPage)
        {
            contentPanel.Children.Clear();
            contentRowElements.Clear();
            contentRowButtons.Clear();
            setContentRowLabel(null);
            setBand(false, Array.Empty<BandItem>()); // полосы нет: поле содержания растянуто (T110y3a)
            nextUpRowButtons.Clear();
            recommendRowTexts.Clear();
            PlaceExplanation(); // пояснение над рядом, в пределах места до ряда (ux-profiles 2, T112z-e3-c-b)
            var pageCount = (recommendations.Count + rowsPerPage - 1) / rowsPerPage;
            if (page >= pageCount)
            {
                page = Math.Max(0, pageCount - 1);
            }

            var start = page * rowsPerPage;
            var end = Math.Min(recommendations.Count, start + rowsPerPage);
            var cards = new List<FrameworkElement>();
            for (var i = start; i < end; i++)
            {
                var pick = recommendations[i];
                var rowText = HistoryTexts.RecommendRowText(pick, FindDanceRef(catalogRef, pick.Seq));
                var card = makeRowCard(rowText, "Открыть карточку записи танца", Targets.RecommendOpen(pick.Seq));
                cards.Add(card);
                recommendRowTexts.Add(rowText);
                nextUpRowButtons.Add(card);
            }

            placeCardsRow(cards, pageCount > 1);
            setPageIndicator(page < pageCount - 1, page > 0, 0.0, 0.0);
            if (recommendations.Count > 0)
            {
                onSectionShown?.Invoke(); // окно ведёт модель: запуск и ответ на советы (раздел 5, T103d2b)
            }

            updateStatus();
            return page;
        }

        /// <summary>Листание страницы «Что потренировать» (S147, T109ld): шаг −1 или +1,
        /// за границей — ничего. Возвращает страницу после шага, перестройку ведёт Rebuild.</summary>
        public int Turn(IReadOnlyList<Recommendation> recommendations, IReadOnlyList<DanceRef> catalogRef,
            int page, int step, int rowsPerPage)
        {
            var next = page + step;
            if (next < 0 || next >= (recommendations.Count + rowsPerPage - 1) / rowsPerPage)
            {
                return page;
            }

            return Rebuild(recommendations, catalogRef, next, rowsPerPage);
        }

        /// <summary>Пояснение «Что потренировать» и строка состояния (ux-profiles 2,
        /// T112z-e3-c): пояснение — совет модели с примечанием или, без вариантов,
        /// «Пока нечего посоветовать: станцуйте любой танец» — стоит в поле содержания
        /// над рядом карточек, с переносом строк, в пределах свободного места над рядом
        /// (строка состояния однострочная, T112z-e3-a-b); длиннее — обрезка с многоточием
        /// в последней видимой строке (довесок T112z-e3-c-b); строка состояния показывает
        /// подсказку жеста и голоса по общему правилу (GestureHints.HintTextFor, шлюз
        /// голоса S84). Проверку экрана ведёт PreGameChrome (T111f8sl25).</summary>
        public void UpdateStatusLine(IReadOnlyList<Recommendation> recommendations, string adviceMain, string? adviceNote)
        {
            if (explanation != null)
            {
                explanation.Text = recommendations.Count == 0
                    ? "Пока нечего посоветовать: станцуйте любой танец"
                    : adviceMain + (string.IsNullOrEmpty(adviceNote) ? string.Empty : " · " + adviceNote);
            }

            setStatusLine(statusHint());
        }

        /// <summary>Пояснение в поле содержания над рядом карточек (T112z-e3-c): текст
        /// с переносом строк; верх — под шапкой рамки (0,165 H), ряд карточек начинается
        /// с 0,295 H («Считалка», ContentRows.PlaceCardsRow) — свободное место между ними
        /// и есть предел высоты (довесок T112z-e3-c-b): длиннее — многоточие в последней
        /// видимой строке, ряд карточек не сдвигается и не перекрывается. Ответ модели
        /// обновляет текст на месте, без перестройки панели.</summary>
        private void PlaceExplanation()
        {
            var height = layoutHeight();
            explanation = new TextBlock
            {
                FontSize = 0.026 * height,
                Foreground = GameStyle.Solid(GameStyle.TextColor),
                TextWrapping = TextWrapping.Wrap,
                TextTrimming = TextTrimming.CharacterEllipsis, // длиннее предела — многоточие в последней видимой строке (T112z-e3-c-b)
                MaxHeight = (StripMath.RowTopFrac - StripMath.ExplainTopFrac) * height, // свободное место до ряда карточек (T112z-e3-c-b)
                Margin = new Thickness(0.02 * height, StripMath.ExplainTopFrac * height, 0.02 * height, 0),
                VerticalAlignment = VerticalAlignment.Top,
                HorizontalAlignment = HorizontalAlignment.Left,
            };
            contentPanel.Children.Add(explanation);
        }

        /// <summary>Танец каталога рекомендаций с заданным seq; нет — null.</summary>
        private DanceRef? FindDanceRef(IReadOnlyList<DanceRef> catalogRef, string seq)
        {
            foreach (var dance in catalogRef)
            {
                if (dance.Seq == seq)
                {
                    return dance;
                }
            }

            return null;
        }
    }
}
