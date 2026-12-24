// Общий построитель экранов ракурсов (S146): один источник рядов положений и ряда числа
// ракурсов для карточки записи (PreGameChrome) и меню паузы (GameChrome). Вынесен из
// PreGameChrome.cs, задача T111f8a, правило о размерах файлов
// (specs/player/trial-architecture.md, «Размеры и размещение»).

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;

namespace PlayerTrial
{
    /// <summary>
    /// Общий построитель экранов ракурсов (S146): один источник рядов положений и ряда числа
    /// ракурсов для карточки записи (PreGameChrome, T109lc/T109zc2) и меню паузы
    /// (GameChrome, T109le). Кнопки и подсветку создаёт переданный делегат (на обоих местах —
    /// TargetButtons.MakeTargetButton и TargetButtons.MarkTargetSelected), действия выбора отдаёт хозяину
    /// экрана: карточка закрывает экран на карточку записи, пауза возвращает в меню паузы.
    /// </summary>
    internal static class CameraRowsBuilder
    {
        /// <summary>Пять кнопок на странице полосы положений (S146, редакция 3, T110y2).</summary>
        public const int PerPage = 5;

        /// <summary>
        /// Страницы полосы положений по пять (S146, редакция 3, T110y2): возвращает элементы
        /// BandItem показанной страницы — до пяти положений, на последней странице угловая
        /// кнопка: «Ракурсы ›» в основном ряду (открывает экран «Ракурсы эталона») или
        /// «Основной ›» в ряду второго ракурса (возврат в основной ряд). С видео только
        /// положения с файлом (список positions), выбранное (current) подсвечено. Кнопки из
        /// элементов строит хозяин экрана — TargetButtons.MakeBandButton и TargetButtons.MarkTargetSelected;
        /// вместе со страницей возвращается индекс угловой кнопки в списке (−1 — страницы
        /// последней нет): ссылку хозяин берёт у созданной кнопки по этому индексу, текст
        /// подписи значением не служит (T111f2c3). Элементы идут в порядке слотов полосы.
        /// </summary>
        internal static (List<BandItem> Items, int CornerIndex) BuildBandItems(
            IReadOnlyList<int> positions, int current, bool secondRow, int page,
            Action<int> pickMain, Action<int> pickSecond,
            Action openViews, Action backToMain)
        {
            return BuildBandItems(positions, current, secondRow, page,
                (position, selected) => new BandItem(
                    PositionLabel(position), (Action)(() =>
                    {
                        if (secondRow)
                        {
                            pickSecond(position); // второй ракурс, экран остаётся открытым (S146)
                        }
                        else
                        {
                            pickMain(position); // выбор закрывает экран (S146)
                        }
                    }),
                    position <= 8 ? MakePositionContent(position) : null,
                    selected),
                () => new BandItem("Ракурсы ›", (Action)openViews),
                () => new BandItem("Основной ›", (Action)backToMain));
        }

        /// <summary>Ряды положений паузы командами (T111f5d2p): положения и угловые кнопки
        /// объявляют Press с целями Targets — мышь и жест ведёт таблица переходов. Аргументы
        /// целей считает здесь, как стояло в подписках окна: положение основного ряда —
        /// PauseCamera("c" + NN) по номеру "00", второго ряда — PauseSecond(n), угловые —
        /// PauseViewsScreen и PauseMainRow.</summary>
        internal static (List<BandItem> Items, int CornerIndex) BuildPauseBandItems(
            IReadOnlyList<int> positions, int current, bool secondRow, int page)
        {
            return BuildBandItems(positions, current, secondRow, page,
                (position, selected) => new BandItem(
                    PositionLabel(position), CommandKind.Press,
                    secondRow
                        ? Targets.PauseSecond(position) // второй ракурс, экран остаётся открытым (S146)
                        : Targets.PauseCamera("c" + position.ToString("00",
                            System.Globalization.CultureInfo.InvariantCulture)), // NN по "00", как в подписке окна
                    position <= 8 ? MakePositionContent(position) : null,
                    selected),
                () => new BandItem("Ракурсы ›", CommandKind.Press, Targets.PauseViewsScreen),
                () => new BandItem("Основной ›", CommandKind.Press, Targets.PauseMainRow));
        }

        /// <summary>
        /// Полоса экрана «Ракурсы эталона» (S146): «Один ракурс» и «Два ракурса» (выбранное
        /// число viewCount подсвечено, выбор сразу через pickCount), при двух ракурсах —
        /// «Второй ›» (открывает ряд второго ракурса через openSecond).
        /// </summary>
        internal static List<BandItem> BuildViewsItems(
            int viewCount, Action<int> pickCount, Action openSecond)
        {
            return BuildViewsItems(viewCount,
                count => new BandItem(count == 1 ? "Один ракурс" : "Два ракурса",
                    (Action)(() => pickCount(count)), viewCount == count),
                () => new BandItem("Второй ›", (Action)openSecond));
        }

        /// <summary>Ряд числа ракурсов паузы командами (T111f5d2p): «Один ракурс» и «Два
        /// ракурса» объявляют Press с целями PauseViewsCount(1/2) — те же цели, что стояли
        /// в подписке окна; «Второй ›» — PauseSecondRow.</summary>
        internal static List<BandItem> BuildPauseViewsItems(int viewCount)
        {
            return BuildViewsItems(viewCount,
                count => new BandItem(count == 1 ? "Один ракурс" : "Два ракурса",
                    CommandKind.Press, Targets.PauseViewsCount(count), viewCount == count),
                () => new BandItem("Второй ›", CommandKind.Press, Targets.PauseSecondRow));
        }

        /// <summary>Ядро страницы положений (T111f5d2p): листание и угловая кнопка — одно
        /// для карточки записи и паузы; элементы положений и угловые строит хозяин
        /// (карточка — с действиями, пауза — с командами).</summary>
        private static (List<BandItem> Items, int CornerIndex) BuildBandItems(
            IReadOnlyList<int> positions, int current, bool secondRow, int page,
            Func<int, bool, BandItem> makePosition, Func<BandItem> makeViewsCorner,
            Func<BandItem> makeMainCorner)
        {
            var total = positions.Count + 1;
            var pageCount = (total + PerPage - 1) / PerPage;
            page = Math.Max(0, Math.Min(page, pageCount - 1));
            var lastPage = pageCount - 1;
            var start = page * PerPage;
            var end = Math.Min(positions.Count, start + (page < lastPage ? PerPage : PerPage - 1));
            var items = new List<BandItem>();
            for (var i = start; i < end; i++)
            {
                var position = positions[i];
                if (position < 1 || position > 9)
                {
                    continue;
                }

                items.Add(makePosition(position, position == current));
            }

            var cornerIndex = -1; // страницы последней нет — угловой кнопки нет (T111f2c3)
            if (page == lastPage)
            {
                items.Add(secondRow ? makeMainCorner() : makeViewsCorner());
                cornerIndex = items.Count - 1; // угловая кнопка добавлена последней
            }

            return (items, cornerIndex);
        }

        /// <summary>Ядро ряда числа ракурсов (T111f5d2p): состав и подсветка — одни для
        /// карточки записи и паузы; элементы строит хозяин.</summary>
        private static List<BandItem> BuildViewsItems(
            int viewCount, Func<int, BandItem> makeCountItem, Func<BandItem> makeSecondItem)
        {
            var items = new List<BandItem>
            {
                makeCountItem(1),
                makeCountItem(2),
            };
            if (viewCount == 2)
            {
                items.Add(makeSecondItem());
            }

            return items;
        }

        /// <summary>Подпись кнопки положения (S146): «1 Спереди», «3 Справа», «5 Сзади», «7 Слева»,
        /// остальные номером. Направление для двух строк берёт MakePositionContent.</summary>
        internal static string PositionLabel(int position)
        {
            switch (position)
            {
                case 1: return "1 Спереди";
                case 3: return "3 Справа";
                case 5: return "5 Сзади";
                case 7: return "7 Слева";
                default: return position.ToString(System.Globalization.CultureInfo.InvariantCulture);
            }
        }

        /// <summary>Направление положения (S146, редакция 19.12.2026): «Спереди», «Спереди справа»,
        /// «Справа», «Сзади справа», «Сзади», «Сзади слева», «Слева», «Спереди слева»; у 9 направления нет.</summary>
        internal static string PositionDirection(int position)
        {
            switch (position)
            {
                case 1: return "Спереди";
                case 2: return "Спереди справа";
                case 3: return "Справа";
                case 4: return "Сзади справа";
                case 5: return "Сзади";
                case 6: return "Сзади слева";
                case 7: return "Слева";
                case 8: return "Спереди слева";
                default: return string.Empty;
            }
        }

        /// <summary>Шрифт направлений положений в построенных рядах («Размеры шрифтов»,
        /// 19.12.2026: направление — 0,025 высоты площади, номер остаётся): ряды уже стоят
        /// в колонках сетки, пересчёт при смене размера окна. Зовут PreGameChrome и
        /// GameChrome после построения рядов и в пересчёте размеров. Размер не задан
        /// (окно ещё не разметлено) — подписи остаются при построителе.</summary>
        internal static void ApplyDirectionFonts(Grid row1, Grid row2, double fontSize)
        {
            if (fontSize <= 0)
            {
                return;
            }

            ApplyDirectionFonts(row1, fontSize);
            ApplyDirectionFonts(row2, fontSize);
        }

        /// <summary>Шрифт направлений в одном ряду: у кнопки содержимое двумя строками,
        /// направление — TextBlock с текстом из PositionDirection.</summary>
        private static void ApplyDirectionFonts(Grid row, double fontSize)
        {
            var directions = new HashSet<string>();
            for (var position = 1; position <= 8; position++)
            {
                directions.Add(PositionDirection(position));
            }

            foreach (var child in row.Children)
            {
                if (child is Button button && button.Content is StackPanel column)
                {
                    foreach (var element in column.Children)
                    {
                        if (element is TextBlock label && directions.Contains(label.Text))
                        {
                            label.FontSize = fontSize;
                        }
                    }
                }
            }
        }

        /// <summary>Содержимое кнопки положения двумя строками (S146, T109lm): номер крупно
        /// (26, как заголовок шапки; «Считалка» размер не задаёт) и направление строкой ниже
        /// (14); положение 9 остаётся номером и приходит обычным makeButton.</summary>
        internal static FrameworkElement MakePositionContent(int position)
        {
            var column = new StackPanel
            {
                Orientation = Orientation.Vertical,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
            };
            var number = GameStyle.MakeText(
                position.ToString(System.Globalization.CultureInfo.InvariantCulture),
                26, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
            number.HorizontalAlignment = HorizontalAlignment.Center;
            column.Children.Add(number);
            var direction = PositionDirection(position);
            if (direction.Length > 0)
            {
                var label = GameStyle.MakeText(direction, 14, GameStyle.Solid(GameStyle.TextColor));
                label.HorizontalAlignment = HorizontalAlignment.Center;
                label.TextWrapping = TextWrapping.Wrap;
                label.TextAlignment = TextAlignment.Center;
                column.Children.Add(label);
            }

            return column;
        }
    }
}
