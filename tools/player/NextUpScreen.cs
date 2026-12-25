// NextUpScreen.cs — экран «Что потренировать»: ряд карточек рекомендаций страницами
// по пять и строка состояния с советом модели. Вынесено из PreGameChrome.Profiles.cs
// (T111f8sl25, правило размеров файлов): код перенесён без изменений; состояние
// (рекомендации, каталог, совет модели, страница) и общие элементы рамки остаются
// в PreGameChrome и передаются параметрами конструктора и методов.

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>
    /// Экран «Что потренировать» (S147, T109ld; рамка редакции 3, T110y3a): полосы нет,
    /// в поле содержания ряд карточек вариантов страницами по пять; строка-карточка —
    /// цель жеста и клик мышью; вариантов нет — совет модели или «Пока нечего
    /// посоветовать» читает строка состояния. Состояние (рекомендации, каталог, совет
    /// модели, страница, тексты и кнопки строк) принадлежит PreGameChrome: его читает
    /// навигация и регрессия — оно передаётся параметрами (T111f8sl25).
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
        private readonly Func<string, string, string, Button> makeRowCard;
        private readonly List<Button> nextUpRowButtons;
        private readonly List<string> recommendRowTexts;
        private readonly Action? onSectionShown;
        private readonly Action updateStatus;

        public NextUpScreen(
            Panel contentPanel,
            List<FrameworkElement?> contentRowElements,
            List<Button> contentRowButtons,
            Action<TextBlock?> setContentRowLabel,
            Action<bool, BandItem[]> setBand,
            Action<IReadOnlyList<FrameworkElement>, bool> placeCardsRow,
            Action<bool, bool, double, double> setPageIndicator,
            Action<string> setStatusLine,
            Func<string, string, string, Button> makeRowCard,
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
            this.makeRowCard = makeRowCard;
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

        /// <summary>Строка состояния «Что потренировать» (trial-history, разделы 5-6, T103d2b):
        /// совет модели или шаблонная фраза, под ним строка-примечание; вариантов нет —
        /// «Пока нечего посоветовать: станцуйте любой танец». Проверку экрана ведёт
        /// PreGameChrome (T111f8sl25).</summary>
        public void UpdateStatusLine(IReadOnlyList<Recommendation> recommendations, string adviceMain, string? adviceNote)
        {
            if (recommendations.Count == 0)
            {
                setStatusLine("Пока нечего посоветовать: станцуйте любой танец");
                return;
            }

            setStatusLine(adviceMain + (string.IsNullOrEmpty(adviceNote) ? string.Empty : " · " + adviceNote));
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
