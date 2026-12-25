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
using static DanceLab.View.Tests.LayoutFitsProfilesData;
using static DanceLab.View.Tests.LayoutFitsFormat;

namespace DanceLab.View.Tests
{
    /// <summary>Проверки (T109lt2-T109lt4): правило сетки поля, плашки шапки, кнопка «Нет», масштаб 3D сцены, шаги обучения.</summary>
    internal static class LayoutFitsAsserts
    {
        /// <summary>Допуск сравнений в пикселях: ширина/зазор сравниваются с запасом на double.</summary>
        internal const double Eps = 1e-6;

        /// <summary>Правило масштаба 3D сцены (T109t4): габарит рисунка не меньше 0,7 меньшей
        /// стороны холста и не больше меньшей стороны (рисунок масштабируется под холст).</summary>
        internal static void AssertScaleRule(LayoutFitsLayout layout, string label)
        {
            var minSide = Math.Min(layout.Scene3dCanvasSize.Width, layout.Scene3dCanvasSize.Height);
            var bounds = layout.Scene3dBounds;
            var largest = bounds.IsEmpty ? 0.0 : Math.Max(bounds.Width, bounds.Height);
            Assert.True(!bounds.IsEmpty && largest >= (0.7 * minSide) - 0.5,
                "«" + label + "»: габарит рисунка " + largest.ToString("0", CultureInfo.InvariantCulture)
                + " меньше 0,7 меньшей стороны холста " + minSide.ToString("0", CultureInfo.InvariantCulture)
                + " (габарит " + bounds.ToString() + ")");
            Assert.True(largest <= minSide + 1.0,
                "«" + label + "»: рисунок больше меньшей стороны холста: " + largest.ToString("0", CultureInfo.InvariantCulture));
        }

        /// <summary>Общий прогон шага обучения по правилу сетки: Fits поля, до 12 целей,
        /// одна цель в ячейке, плашки шапки; заголовок шапки «Обучение» (S142).</summary>
        internal static LayoutFitsLayout AssertTutorialStepFits(TutorialStep step)
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Tutorial);
                chrome.SetTutorialSpeaker(true);
                ShowTutorialStep(chrome, step);
            });

            var label = "Обучение: " + GestureLeader.Title(step);
            AssertFieldFits(layout, label);
            AssertPlates(layout, label);
            Assert.Equal("Обучение", layout.HeaderText);
            Assert.Equal(step == TutorialStep.Nod ? 5 : 4, layout.TotalCount);
            return layout;
        }

        /// <summary>Показ шага обучения, как у окна (MainWindow.ShowTutorialStep): на шаге
        /// «Остановка танца» наставник стоит в позе остановки StopPoseDemo.Pose().</summary>
        internal static void ShowTutorialStep(PreGameChrome chrome, TutorialStep step)
        {
            var shift = GestureLeader.HeadShift(step, 0.3);
            var leader = step == TutorialStep.Stop
                ? DanceLab.Core.Canonical.StopPoseDemo.Pose()
                : GestureLeader.PoseAt(step, 0.3);
            chrome.ShowTutorial(step, leader, null, shift.XM, shift.YM, 0.3);
        }

        /// <summary>Пункт 1 брифов: Fits по зонам основного поля истинно, целей на экране
        /// не больше 12, в одной ячейке сетки не больше одной цели (прямоугольники целей
        /// основного поля не пересекаются, S141); число целей, самая сжатая зона и
        /// пересечения — в сообщении.</summary>
        internal static void AssertFieldFits(LayoutFitsLayout layout, string screen)
        {
            Assert.True(layout.FieldFits, "«" + screen + "»: поле не помещается по правилу сетки: целей поле="
                + layout.FieldCount + ", всего=" + layout.TotalCount + ", самая сжатая зона поля " + layout.TightestField);
            Assert.True(layout.TotalCount <= GestureTargetsMath.MaxTargets,
                "«" + screen + "»: целей на экране " + layout.TotalCount + " больше " + GestureTargetsMath.MaxTargets);
            var collisions = new List<string>();
            AppendFieldCollisionProblems(layout, collisions);
            Assert.True(collisions.Count == 0, "«" + screen + "»: в одной ячейке сетки больше одной цели ("
                + layout.FieldCount + " целей поля, " + layout.TotalCount + " всего): " + string.Join("; ", collisions));
        }

        /// <summary>Пересечения прямоугольников целей основного поля (S141: в одной ячейке
        /// сетки не больше одной цели): пары целей строк 2 и 4 корневой сетки, чьи
        /// прямоугольники перекрываются (разнос отрицателен).</summary>
        internal static void AppendFieldCollisionProblems(LayoutFitsLayout layout, List<string> problems)
        {
            var field = layout.Targets.Where(t => t.Row == 2 || t.Row == 4).ToList();
            for (var i = 0; i < field.Count; i++)
            {
                for (var j = i + 1; j < field.Count; j++)
                {
                    if (Separation(field[i].Bound, field[j].Bound) < 0)
                    {
                        problems.Add(DescribeTarget(field[i]) + " × " + DescribeTarget(field[j])
                            + ": прямоугольники пересекаются (" + Format(field[i].Bound) + " и "
                            + Format(field[j].Bound) + ")");
                    }
                }
            }
        }

        /// <summary>Пункт 2 брифа: у каждой плашки шапки ширина зоны не меньше 0,25 H (или
        /// ширины кнопки, если кнопка шире), зазор между зоной плашки и любой зоной ряда 1
        /// не меньше 0,10 H; плюс правило T109lb2 — центр плашки не ближе 0,125 H к боковому
        /// краю площади; высота зоны плашки меньше 0,25 H — допустимо (обрезка верхним
        /// краем), нарушение фиксируется в сообщении. Все нарушения собираются разом, чтобы
        /// в отказе были числа по всем плашкам. Размеры берутся от игровой площади (T109lf).</summary>
        internal static void AssertPlates(LayoutFitsLayout layout, string screen)
        {
            var problems = new List<string>();
            AppendPlateRuleProblems(layout, problems);
            Assert.True(problems.Count == 0, "«" + screen + "»: плашки шапки не проходят правило сетки ("
                + layout.TotalCount + " целей на экране): " + string.Join("; ", problems));
        }

        /// <summary>Нарушения правила плашек шапки по размерам игровой площади (T109lf):
        /// плашек нет; ширина зоны меньше 0,25 высоты площади (или ширины кнопки); зазор до
        /// зон ряда 1 меньше 0,10 высоты; центр ближе 0,125 высоты к боковому краю площади
        /// (T109lb2: расстояние по кнопке, зона строится центрированием на кнопке). Обрезка
        /// верхним краем площади остаётся допустимой.</summary>
        internal static void AppendPlateRuleProblems(LayoutFitsLayout layout, List<string> problems)
        {
            var minSide = GestureTargetsMath.MinZoneFrac * layout.Height;
            var gap = GestureTargetsMath.GapFrac * layout.Height;
            var plates = layout.Targets.Where(t => t.Row == 0).ToList();
            var row1 = layout.Targets.Where(t => t.Row == 2).ToList();
            if (plates.Count == 0)
            {
                problems.Add("плашек шапки не найдено (целей всего " + layout.TotalCount + ")");
                return;
            }

            AppendPlateCenterProblems(layout, problems);
            AppendNoButtonProblems(layout, problems);
            foreach (var plate in plates)
            {
                if (plate.Name.Contains("Нет"))
                {
                    continue; // «Нет» в углу по S155: правило зоны 0,25 H к ней не применяется, её правило — AppendNoButtonProblems
                }

                var name = plate.Name;
                var requiredWidth = Math.Max(minSide, plate.Bound.Width);
                if (plate.Zone.Width < requiredWidth - Eps)
                {
                    problems.Add("плашка " + name + " сжата по ширине: зона " + Format(plate.Zone)
                        + ", кнопка " + Format(plate.Bound) + ", требуется ширина " + FormatNumber(requiredWidth));
                }

                if (plate.Zone.Height >= minSide + Eps)
                {
                    problems.Add("плашка " + name + " не обрезана верхним краем: зона " + Format(plate.Zone)
                        + " (ожидалась высота меньше " + FormatNumber(minSide) + ")");
                }

                foreach (var target in row1)
                {
                    var separation = Separation(plate.Zone, target.Zone);
                    if (separation < gap - Eps)
                    {
                        problems.Add("плашка " + name + " (зона " + Format(plate.Zone) + ", кнопка "
                            + Format(plate.Bound) + "): зазор до зоны ряда 1 (" + Format(target.Zone)
                            + ") равен " + FormatNumber(separation) + ", меньше " + FormatNumber(gap));
                    }
                }
            }
        }

        /// <summary>Правило T109lb2 на всех экранах с шапкой: центр плашки не ближе 0,125
        /// высоты площади к боковому краю — зона шириной 0,25 H целиком в площади, боком не
        /// обрезана. Расстояние считается по кнопке: зона строится центрированием на кнопке,
        /// поэтому центр кнопки равен центру необрезанной зоны. Обрезка верхним краем
        /// остаётся допустимой и здесь не проверяется.</summary>
        internal static void AssertPlateCenters(LayoutFitsLayout layout, string screen)
        {
            var problems = new List<string>();
            AppendPlateCenterProblems(layout, problems);
            Assert.True(problems.Count == 0, "«" + screen + "»: центр плашки шапки ближе 0,125 высоты площади к боковому краю ("
                + layout.TotalCount + " целей на экране): " + string.Join("; ", problems));
        }

        /// <summary>Нарушения правила T109lb2 по всем плашкам строки 0: у каждой расстояние
        /// центра кнопки до ближайшего бокового края площади не меньше 0,125 высоты площади.
        /// Кнопка «Нет» (S155, T155) — исключение по решению владельца: первое место слева,
        /// в углу (отступ 8), место делегировано («Где именно, продумай сам»); её собственное
        /// правило проверяет AppendNoButtonProblems.</summary>
        internal static void AppendPlateCenterProblems(LayoutFitsLayout layout, List<string> problems)
        {
            var minCenter = GestureTargetsMath.MinZoneFrac / 2.0 * layout.Height;
            foreach (var plate in layout.Targets.Where(t => t.Row == 0))
            {
                if (plate.Name.Contains("Нет"))
                {
                    continue; // «Нет» в углу по S155: общее правило центра к ней не применяется
                }

                var left = plate.Bound.CenterX;
                var right = layout.Width - left;
                if (Math.Min(left, right) < minCenter - Eps)
                {
                    problems.Add("плашка " + plate.Name + ": центр в " + FormatNumber(left)
                        + " от левого края и в " + FormatNumber(right) + " от правого, нужно не меньше "
                        + FormatNumber(minCenter));
                }
            }
        }

        /// <summary>Правило кнопки «Нет» (S155, T155): на экране с «Нет» она стоит в левом
        /// верхнем углу шапки (отступ 8) и левее всех прочих плашек строки 0; нарушения
        /// добавляются в problems. «Нет» на экране нет — ничего не проверяется.</summary>
        internal static void AppendNoButtonProblems(LayoutFitsLayout layout, List<string> problems)
        {
            var noButton = layout.Targets.Where(t => t.Row == 0 && t.Name.Contains("Нет")).ToList();
            if (noButton.Count == 0)
            {
                return;
            }

            if (noButton.Count > 1)
            {
                problems.Add("кнопок Нет в шапке больше одной: " + noButton.Count);
                return;
            }

            var plate = noButton[0];
            if (Math.Abs(plate.Bound.X - 8.0) > 2.0)
            {
                problems.Add("кнопка «Нет» не в углу шапки: отступ " + FormatNumber(plate.Bound.X) + ", нужно 8");
            }

            var otherLeft = layout.Targets.Where(t => t.Row == 0 && t.Name != "Нет")
                .Select(t => t.Bound.X).DefaultIfEmpty(layout.Width).Min();
            if (plate.Bound.X > otherLeft + Eps)
            {
                problems.Add("кнопка «Нет» не первое место слева: левее стоит плашка с отступом "
                    + FormatNumber(otherLeft));
            }
        }
    }
}
