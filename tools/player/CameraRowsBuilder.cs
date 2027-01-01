// Общий построитель экранов ракурсов (S146): один источник рядов положений и ряда числа
// ракурсов для карточки записи (PreGameChrome) и меню паузы (GameChrome). Вынесен из
// PreGameChrome.cs, задача T111f8a, правило о размерах файлов
// (specs/player/architecture.md, «Размеры и размещение»).

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>
    /// Общий построитель экранов ракурсов (S146): один источник рядов положений и ряда числа
    /// ракурсов для карточки записи (PreGameChrome, T109lc/T109zc2) и меню паузы
    /// (GameChrome, T109le). Кнопки и подсветку создаёт переданный делегат (на обоих местах —
    /// TargetButtons.MakeTargetButton и TargetButtons.MarkTargetSelected); элементы строит
    /// хозяин экрана: пауза — команды таблицы (T111f5d2p), карточка — команды второго ряда,
    /// числа ракурсов и углов, положения основного ряда — действия (T111f5d2d).
    /// </summary>
    internal static class CameraRowsBuilder
    {
        /// <summary>Пять кнопок на странице полосы положений (S146, редакция 3, T110y2).</summary>
        public const int PerPage = 5;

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
                    position <= 9 ? MakePositionContent(position) : null,
                    selected),
                () => new BandItem("Ракурсы ›", CommandKind.Press, Targets.PauseViewsScreen),
                () => new BandItem("Основной ›", CommandKind.Press, Targets.PauseMainRow));
        }

        /// <summary>Ряд числа ракурсов паузы командами (T111f5d2p): «Один ракурс» и «Два
        /// ракурса» объявляют Press с целями PauseViewsCount(1/2) — те же цели, что стояли
        /// в подписке окна; «Второй ›» — PauseSecondRow.</summary>
        internal static List<BandItem> BuildPauseViewsItems(int viewCount)
        {
            return BuildViewsItems(viewCount,
                count => new BandItem(ViewModes.Label(count),
                    CommandKind.Press, Targets.PauseViewsCount(count), viewCount == count),
                () => new BandItem("Второй ›", CommandKind.Press, Targets.PauseSecondRow));
        }

        /// <summary>Ядро страницы положений (T111f5d2p): листание и угловая кнопка — одно
        /// для карточки записи и паузы; элементы положений и угловые строит хозяин
        /// (карточка — команды второго ряда и углов, действия основного ряда, T111f5d2d;
        /// пауза — с командами).</summary>
        internal static (List<BandItem> Items, int CornerIndex) BuildBandItems(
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
        /// карточки записи и паузы; элементы строит хозяин (оба места — команды,
        /// T111f5d2p и T111f5d2d; «Второй ›» карточки — действие).</summary>
        internal static List<BandItem> BuildViewsItems(
            int viewCount, Func<int, BandItem> makeCountItem, Func<BandItem> makeSecondItem)
        {
            var items = new List<BandItem>();
            foreach (var mode in ViewModes.All)
            {
                items.Add(makeCountItem(mode));
            }
            if (viewCount == ViewModes.Max)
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
        /// «Справа», «Сзади справа», «Сзади», «Сзади слева», «Слева», «Спереди слева»;
        /// у 9 направления нет, подпись «Ракурс 9» вместо пустого места (ux-scene,
        /// замечание 7, T112z-e3-b).</summary>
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
                case 9: return "Ракурс 9";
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
            for (var position = 1; position <= 9; position++)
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
        /// (14); у положения 9 вторая строка «Ракурс 9» (ux-scene, замечание 7, T112z-e3-b).</summary>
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
