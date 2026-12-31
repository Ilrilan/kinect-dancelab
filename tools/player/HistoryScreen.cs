// HistoryScreen.cs — экран «История»: ряд карточек попыток страницами по пять, новые
// сверху, листание у края. Вынесено из PreGameChrome.Profiles.cs (T111f8sl25, правило
// размеров файлов): код перенесён без изменений; состояние попыток, страница и общие
// элементы рамки остаются в PreGameChrome и передаются параметрами конструктора и методов.

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>
    /// Экран «История» (S147, T109ld; рамка редакции 3, T110y3a): полосы нет, в поле
    /// содержания ряд карточек попыток страницами по пять, новые сверху; строка-карточка —
    /// цель жеста и клик мышью, открывает карточку записи попытки. Состояние (список
    /// попыток, страница, тексты и кнопки строк) принадлежит PreGameChrome: его читает
    /// навигация и регрессия — оно передаётся параметрами (T111f8sl25).
    /// </summary>
    internal sealed class HistoryScreen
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
        private readonly List<string> historyRowTexts;
        private readonly List<Button> historyRowButtons;

        public HistoryScreen(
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
            List<string> historyRowTexts,
            List<Button> historyRowButtons)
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
            this.historyRowTexts = historyRowTexts;
            this.historyRowButtons = historyRowButtons;
        }

        /// <summary>Экран «История» (S147, T109ld; рамка редакции 3, T110y3a): тело
        /// RebuildHistory из PreGameChrome.Profiles.cs без изменений; возвращает страницу
        /// с поправкой на выход за конец списка (T111f8sl25).</summary>
        public int Rebuild(IReadOnlyList<AttemptRecord> history, int page, int rowsPerPage)
        {
            contentPanel.Children.Clear();
            contentRowElements.Clear();
            contentRowButtons.Clear();
            setContentRowLabel(null);
            setBand(false, Array.Empty<BandItem>()); // полосы нет: поле содержания растянуто (T110y3a)
            historyRowTexts.Clear();
            historyRowButtons.Clear();
            var rows = new List<AttemptRecord>(history);
            rows.Sort((left, right) => right.T.CompareTo(left.T)); // новые сверху (S5, T103d2b)
            var pageCount = (rows.Count + rowsPerPage - 1) / rowsPerPage;
            if (page >= pageCount)
            {
                page = Math.Max(0, pageCount - 1);
            }

            var start = page * rowsPerPage;
            var end = Math.Min(rows.Count, start + rowsPerPage);
            var cards = new List<FrameworkElement>();
            for (var i = start; i < end; i++)
            {
                var attempt = rows[i];
                var text = HistoryTexts.HistoryRowText(attempt);
                var card = makeRowCard(text, "Открыть карточку записи попытки", Targets.RecordOpen(attempt.Seq)); // команда вместо события (T111f5d2f)
                cards.Add(card);
                historyRowTexts.Add(text);
                historyRowButtons.Add(card);
            }

            placeCardsRow(cards, pageCount > 1);
            setPageIndicator(page < pageCount - 1, page > 0, 0.0, 0.0);
            setStatusLine(PageHint(page, pageCount));
            return page;
        }

        /// <summary>Строка состояния «Истории» (ux-profiles 2, T112z-e3-c): подсказка жеста
        /// и голоса по общему правилу (GestureHints.HintTextFor, шлюз голоса S84), как на
        /// остальных экранах с рядом карточек; страниц больше одной — перед ней индикатор
        /// «P из T», как у «Записей» (ux-menu 2, T112z-e3-b). Счёт попыток переехал в
        /// заголовок экрана «История: попыток N» (ScreenTitles).</summary>
        private string PageHint(int page, int pageCount)
        {
            var indicator = pageCount > 1
                ? (page + 1).ToString(System.Globalization.CultureInfo.InvariantCulture)
                    + " из " + pageCount.ToString(System.Globalization.CultureInfo.InvariantCulture) + " · "
                : string.Empty;
            return indicator + statusHint();
        }

        /// <summary>Листание страницы «Истории» (S147, T109ld): шаг −1 или +1, за
        /// границей — ничего. Возвращает страницу после шага, перестройку ведёт Rebuild.</summary>
        public int Turn(IReadOnlyList<AttemptRecord> history, int page, int step, int rowsPerPage)
        {
            var next = page + step;
            if (next < 0 || next >= (history.Count + rowsPerPage - 1) / rowsPerPage)
            {
                return page;
            }

            return Rebuild(history, next, rowsPerPage);
        }
    }
}
