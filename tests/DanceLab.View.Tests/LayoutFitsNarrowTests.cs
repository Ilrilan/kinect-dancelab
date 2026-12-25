using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.Player;
using DanceLab.Core.Flow;
using Xunit;
using static DanceLab.View.Tests.LayoutFitsScreen;
using static DanceLab.View.Tests.LayoutFitsTargets;
using static DanceLab.View.Tests.LayoutFitsAsserts;
using static DanceLab.View.Tests.LayoutFitsProfilesData;
using static DanceLab.View.Tests.LayoutFitsCatalogData;
using static DanceLab.View.Tests.LayoutFitsPages;

namespace DanceLab.View.Tests
{
    /// <summary>Узкое окно 990 на 780 (T109lf): правило сетки на всех экранах.</summary>
    public class LayoutFitsNarrowTests
    {
        // ------------------------------------------------------------------
        // Узкое окно 990 на 780 (T109lf): окно уже 1,65 к 1, игровая площадь
        // 990 на 600 по центру по вертикали; экраны строятся через ту же
        // обёртку площади, что окно (PlayArea.Layout).
        // ------------------------------------------------------------------

        /// <summary>Правило сетки на узком окне 990 на 780 (T109lf, «Считалка»): площадь 990
        /// на 600 (сдвиг сверху 90), на всех экранах одна цель в ячейке, Fits основного поля
        /// истинно, целей не больше 12, плашки шапки проходят по размерам площади. Прежний
        /// факт (Skip до T109lf: четыре колонки, пересечения на 12 экранах из 26) перевёрнут:
        /// ветка четырёх колонок удалена, ряд всегда из пяти. С T109t4 в перечне все состояния
        /// экранов сцены: шаги полной настройки, «3D сцена», «Проверка сцены», «Параметры
        /// сцены» со сценой и без (36 состояний).</summary>
        [Fact]
        public void NarrowRoot990_PlayAreaRule()
        {
            // расчёт площади общий с окном: 990 на 780 -> площадь 990 на 600, сдвиг 90;
            // окно не уже 1,65 к 1 (1320 на 780) -> площадь равна окну
            Assert.Equal((990.0, 600.0, 90.0), PlayArea.Layout(NarrowRootWidth, RootHeight));
            Assert.Equal((RootWidth, RootHeight, 0.0), PlayArea.Layout(RootWidth, RootHeight));

            var lines = new List<string>();
            foreach (var (label, feed, interact) in NarrowScreens())
            {
                var layout = BuildScreen(NarrowRootWidth, feed, interact);
                var problems = new List<string>();
                AppendFieldCollisionProblems(layout, problems);
                if (!layout.FieldFits)
                {
                    problems.Add("поле не помещается: самая сжатая зона поля " + layout.TightestField);
                }

                if (layout.TotalCount > GestureTargetsMath.MaxTargets)
                {
                    problems.Add("целей на экране " + layout.TotalCount + " больше " + GestureTargetsMath.MaxTargets);
                }

                if (layout.TotalCount > 0)
                {
                    // на шаге показов полной настройки целей нет (плашки шапки вне целей,
                    // T110y3b) — правило плашек неприменимо
                    AppendPlateRuleProblems(layout, problems);
                }
                lines.Add(label + ": целей поле=" + layout.FieldCount + ", всего=" + layout.TotalCount
                    + (problems.Count == 0 ? ", правило проходит" : ", нарушения: " + string.Join("; ", problems)));
            }

            Assert.True(lines.All(line => line.Contains("правило проходит")),
                "Узкое окно 990 на 780 (площадь 990 на 600), правило сетки (S141, T109lf): "
                + Environment.NewLine + string.Join(Environment.NewLine, lines));
        }
    }
}
