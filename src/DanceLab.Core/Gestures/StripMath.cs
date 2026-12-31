using System;
using System.Collections.Generic;

namespace DanceLab.Core.Gestures
{
    /// <summary>
    /// Слоты полосы кнопок и ряда карточек (specs/player/layout-gesture.md, «Считалка»;
    /// specs/player/gesture-targets.md, S100; задача T110y0). Кнопка заполняет свой слот;
    /// слоты одной полосы или ряда отличаются только X. Поля и зазоры — доли высоты площади H,
    /// поэтому сантиметры одинаковы на любом телевизоре.
    /// </summary>
    public static class StripMath
    {
        /// <summary>Верх полосы кнопок, доля H (0,774 · 780 = 604 пикселя в окне по умолчанию).</summary>
        public const double BandTopFrac = 0.774;

        /// <summary>Высота кнопки полосы, доля H (0,164 · 780 = 128 пикселей).</summary>
        public const double BandHeightFrac = 0.164;

        /// <summary>Зазор над полосой, доля H (S148, ревью T112z-e5-c): меню паузы,
        /// полоса итогов и экраны ракурсов паузы. Ореол кнопки полосы выше кнопки на (MinZoneFrac − BandHeightFrac)/2 H
        /// (S96, S100), плюс запас 0,008 H: строка подсказки целиком выше ореолов полосы
        /// (снимок gesture-pause, T112z-e5-b).</summary>
        public static double BandGapFrac => (GestureTargetsMath.MinZoneFrac - BandHeightFrac) / 2.0 + 0.008;

        /// <summary>Верх ряда карточек, доля H (0,295 · 780 = 230 пикселей).</summary>
        public const double RowTopFrac = 0.295;

        /// <summary>Верх поля содержания под шапкой рамки, доля H: с него стоит пояснение
        /// «Что потренировать», предел высоты пояснения — до RowTopFrac (S147, T112z-e3-d).</summary>
        public const double ExplainTopFrac = 0.165;

        /// <summary>Высота карточки ряда, доля H (0,308 · 780 = 240 пикселей).</summary>
        public const double RowHeightFrac = 0.308;

        /// <summary>Наибольшее число кнопок в полосе (S141: полоса не больше шести).</summary>
        public const int MaxSlots = 6;

        /// <summary>Боковое поле полосы с листанием, доля H: место индикатора листания у края.</summary>
        private const double PagedMarginFrac = 0.113;

        /// <summary>Боковое поле полосы до пяти кнопок без листания, доля H (48 пикселей).</summary>
        private const double PlainMarginFrac = 0.062;

        /// <summary>Боковое поле полосы из шести кнопок без листания, доля H (36 пикселей).</summary>
        private const double SixMarginFrac = 0.046;

        /// <summary>Зазор между кнопками, доля H (24 пикселя).</summary>
        private const double WideGapFrac = 0.031;

        /// <summary>Зазор шести кнопок без листания по общей формуле, доля H (15 пикселей).</summary>
        private const double SixGapFrac = 0.019;

        /// <summary>Наибольшая ширина слота, доля H (кнопки трёх слотов и меньше не шире половины высоты).</summary>
        private const double SlotCapFrac = 0.50;

        /// <summary>
        /// Прямоугольники кнопок полосы по счёту (specs/player/layout-gesture.md, «Считалка»):
        /// paged — с листанием, боковые поля 0,113 H под индикатор листания у края; иначе до пяти
        /// кнопок — поля 0,062 H, шесть — 0,046 H и зазор 0,019 H. Слот не уже минимальной зоны
        /// (для шести недостающее берётся из зазоров, но не меньше StripGapFrac · height) и не шире
        /// 0,50 H (тогда ряд центрируется с тем же зазором). Вне 1..MaxSlots — исключение.
        /// </summary>
        public static IReadOnlyList<Zone> Slots(int count, double width, double height, bool paged)
        {
            if (count < 1 || count > MaxSlots)
            {
                throw new ArgumentOutOfRangeException(nameof(count), count, "Полоса вмещает от одной до шести кнопок (S141).");
            }

            // Поля и зазоры по веткам счёта «Считалки».
            double margin;
            double gap;
            if (paged)
            {
                margin = PagedMarginFrac * height;
                gap = WideGapFrac * height;
            }
            else if (count <= 5)
            {
                margin = PlainMarginFrac * height;
                gap = WideGapFrac * height;
            }
            else
            {
                margin = SixMarginFrac * height;
                gap = SixGapFrac * height;
            }

            var slot = (width - 2.0 * margin - (count - 1) * gap) / count;

            // Шесть слотов без листания: кнопка не уже минимальной зоны, недостающее берётся из
            // зазоров (g = (W − 2m − 6 · слот) / 5, не меньше StripGapFrac · height). Ветка только
            // здесь: с листанием страницами ходят по пять кнопок (S143-S147).
            if (count == 6 && !paged && slot < GestureTargetsMath.MinZoneFrac * height)
            {
                slot = GestureTargetsMath.MinZoneFrac * height;
                gap = Math.Max((width - 2.0 * margin - 6.0 * slot) / 5.0, GestureTargetsMath.StripGapFrac * height);
            }

            // Слот шире 0,50 H — приравнивается к 0,50 H, ряд центрируется с зазором g.
            var start = margin;
            var cap = SlotCapFrac * height;
            if (slot > cap)
            {
                slot = cap;
                start = (width - (count * slot + (count - 1) * gap)) / 2.0;
            }

            var slots = new Zone[count];
            var y = BandTopFrac * height;
            var bandHeight = BandHeightFrac * height;
            for (var i = 0; i < count; i++)
            {
                slots[i] = new Zone(start + i * (slot + gap), y, slot, bandHeight);
            }

            return slots;
        }

        /// <summary>
        /// Ряд карточек в поле содержания: те же X и ширины, что у <see cref="Slots"/>,
        /// верх карточки RowTopFrac · H, высота RowHeightFrac · H (S100).
        /// </summary>
        public static IReadOnlyList<Zone> Row(int count, double width, double height, bool paged)
        {
            var slots = Slots(count, width, height, paged);
            var row = new Zone[slots.Count];
            var y = RowTopFrac * height;
            var rowHeight = RowHeightFrac * height;
            for (var i = 0; i < slots.Count; i++)
            {
                row[i] = new Zone(slots[i].X, y, slots[i].Width, rowHeight);
            }

            return row;
        }
    }
}
