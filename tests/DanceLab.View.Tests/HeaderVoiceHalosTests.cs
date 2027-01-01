// T112z-e4-a: регрессия шапки экранов до игры — значок микрофона и подпись состояния
// голоса вне ореолов плашек (S95, элемент Б контракта): ореол цели не накрывает другую
// цель и не вложен в другой ореол, подпись микрофона не пересекает ореолы. Экран строится
// без окна (как LayoutFitsScreen), зоны — тот же источник HaloLayout.Build, что у слоя
// жестов и оверлея. Голос подаётся SetVoice: подпись «нет микрофона» видна на экранах
// до игры, кроме входа и главного меню (S86, S88, T111f11c; источник продукта —
// tools/player/PreGameChrome.Navigation.cs:237). Перечень экранов и узкое окно 990 на
// 780 — общий помощник регрессии раскладки NarrowScreens плюс VoiceScreensExtra для
// экранов вне каталога (T112z-e4-c, T112z-e4-c-b). T112z-e4-c-c: проверка разбита на
// помощники (замечание 6) и добавлен контроль повторов меток каталога (замечание 3).

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Player;
using Xunit;
using static DanceLab.View.Tests.LayoutFitsScreen;

namespace DanceLab.View.Tests
{
    public class HeaderVoiceHalosTests
    {
        /// <summary>Экраны голоса (T112z-e4-c, T112z-e4-c-b): перечень общего помощника
        /// NarrowScreens регрессии раскладки, кроме главного меню, плюс VoiceScreensExtra —
        /// четыре экрана вне каталога: «Ракурсы эталона», предложение показа, «Показ
        /// закончен», обучение (вход и меню без блока голоса — S86, S88, T111f11c,
        /// tools/player/PreGameChrome.Navigation.cs:237); две ширины окна — обычная 1320
        /// и узкая 990 на 780 (T109lf).</summary>
        public static IEnumerable<object[]> VoiceScreens()
        {
            foreach (var (label, _, _) in LayoutFitsCatalogData.NarrowScreens()
                .Concat(LayoutFitsCatalogData.VoiceScreensExtra()))
            {
                if (label == "Главное меню")
                {
                    continue;
                }

                yield return new object[] { label, false };
                yield return new object[] { label, true };
            }
        }

        /// <summary>Экраны перечня без плашек шапки, поимённо (T112z-e4-c): «Полная
        /// настройка» в шаге «показы точек» прячет плашки шапки — кнопки получают
        /// Tag «no-gesture» (tools/player/PreGameChrome.Header.cs:74, T110y3b; шаг строит
        /// слой точек — tools/player/PreGameChrome.SceneSetup.cs:60-63; регрессия раскладки
        /// пропускает правило плашек при нуле целей — LayoutFitsNarrowTests.cs:66-71).
        /// Блок голоса на этом шаге остаётся: микрофон и подпись проверяются наравне,
        /// вместо ореолов — явное ожидание нуля плашек шапки. Каждый прочий экран
        /// каталога обязан иметь хотя бы одну плашку шапки — проверка требует не меньше
        /// двух (сильнее), отказ с именем экрана (замечание 2 первого контура).</summary>
        private static readonly string[] NoHeaderPlateScreens =
        {
            "Полная настройка: показы точек",
        };

        /// <summary>Метки экранов каталога без повторов (T112z-e4-c, замечание 3 первого
        /// контура): объединение NarrowScreens и VoiceScreensExtra — множество без
        /// повторов; повтор даёт отказ с именем экрана.</summary>
        [Fact]
        public void VoiceScreenCatalog_Labels_WithoutDuplicates()
        {
            var duplicates = LayoutFitsCatalogData.NarrowScreens()
                .Concat(LayoutFitsCatalogData.VoiceScreensExtra())
                .GroupBy(s => s.Label)
                .Where(g => g.Count() > 1)
                .Select(g => "«" + g.Key + "» × " + g.Count())
                .ToList();
            Assert.True(duplicates.Count == 0, "повторы меток экранов каталога NarrowScreens/VoiceScreensExtra: "
                + string.Join(", ", duplicates));
        }

        /// <summary>На экранах голоса (все до игры, кроме входа и меню, S156): значок
        /// микрофона вне ореола «‹ Главное» и прочих ореолов шапки, подпись «нет микрофона»
        /// не пересекает ореолы, ореолы шапки попарно не пересекаются, центры плашек —
        /// в центрах зон (допуск 2 пикселя).</summary>
        [Theory]
        [MemberData(nameof(VoiceScreens))]
        public void VoiceScreen_MicAndCaption_OutsideHeaderHalos(string label, bool narrow)
        {
            var width = narrow ? NarrowRootWidth : RootWidth;
            var capture = new VoiceCapture();
            BuildVoiceScreen(label, width, capture);
            AssertMicAndCaptionFound(label, capture);
            AssertHeaderPlateCount(label, capture);
            AssertMicAndCaptionOutsideHalos(label, capture);
            AssertHalosDoNotOverlap(label, capture);
            AssertPlateCentersMatchZones(label, capture);
        }

        /// <summary>Экран голоса строится без окна (как LayoutFitsScreen): подача голоса
        /// SetVoice, второй проход раскладки (отступы от SizeChanged) и сбор зон в capture.</summary>
        private static void BuildVoiceScreen(string label, double width, VoiceCapture capture)
        {
            var source = LayoutFitsCatalogData.NarrowScreens().Concat(LayoutFitsCatalogData.VoiceScreensExtra())
                .First(s => s.Label == label);
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                var (areaWidth, areaHeight, top) = PlayArea.Layout(width, RootHeight);
                var window = new Grid { Width = width, Height = RootHeight };
                var area = new Grid();
                window.Children.Add(area);
                area.Children.Add(chrome.Root);
                area.Width = areaWidth;
                area.Height = areaHeight;
                area.VerticalAlignment = VerticalAlignment.Top;
                area.Margin = new Thickness(0, top, 0, 0);
                source.Feed(chrome);
                chrome.SetVoice(VoiceStatus.NoDevice, 0.0, string.Empty);
                Arrange(window, width, RootHeight);
                source.Interact?.Invoke(chrome, (Grid)chrome.Root);
                Arrange(window, width, RootHeight); // второй проход: отступы от SizeChanged
                capture.Load(chrome, area, areaWidth, areaHeight);
            });
        }

        /// <summary>Микрофон и подпись найдены на экране (отказ с именем экрана).</summary>
        private static void AssertMicAndCaptionFound(string label, VoiceCapture capture)
        {
            Assert.True(capture.MicRect != Rect.Empty, "«" + label + "»: значок микрофона не найден");
            Assert.True(capture.CaptionRect != Rect.Empty, "«" + label + "»: подпись микрофона не найдена");
        }

        /// <summary>Число целей шапки (T112z-e4-c): экраны из NoHeaderPlateScreens —
        /// ровно ноль плашек; прочие экраны каталога обязаны иметь хотя бы одну плашку
        /// шапки — проверка требует не меньше двух (сильнее), отказ с именем экрана.</summary>
        private static void AssertHeaderPlateCount(string label, VoiceCapture capture)
        {
            var halos = capture.HeaderZones;
            if (NoHeaderPlateScreens.Contains(label))
            {
                Assert.True(halos.Count == 0, "«" + label + "»: ожидался экран без плашек шапки (целей шапки 0), найдено "
                    + halos.Count + " (T110y3b, PreGameChrome.Header.cs:74)");
            }
            else
            {
                Assert.True(halos.Count >= 2, "«" + label + "»: целей шапки меньше двух: " + halos.Count);
            }
        }

        /// <summary>Ореолы шапки не накрывают значок микрофона и не пересекают его
        /// подпись (S95, T112z-e4-a).</summary>
        private static void AssertMicAndCaptionOutsideHalos(string label, VoiceCapture capture)
        {
            foreach (var halo in capture.HeaderZones)
            {
                Assert.True(!Intersects(halo, capture.MicRect), "«" + label + "»: ореол шапки " + Describe(halo)
                    + " накрывает значок микрофона " + Describe(capture.MicRect) + " (S95, T112z-e4-a)");
                Assert.True(!Intersects(halo, capture.CaptionRect), "«" + label + "»: ореол шапки " + Describe(halo)
                    + " пересекает подпись микрофона " + Describe(capture.CaptionRect) + " (T112z-e4-a)");
            }
        }

        /// <summary>Ореолы шапки попарно не пересекаются (S95, T112z-e4-a).</summary>
        private static void AssertHalosDoNotOverlap(string label, VoiceCapture capture)
        {
            var halos = capture.HeaderZones;
            for (var i = 0; i < halos.Count; i++)
            {
                for (var j = i + 1; j < halos.Count; j++)
                {
                    Assert.False(Intersects(halos[i], halos[j]), "«" + label + "»: ореолы шапки пересекаются: "
                        + Describe(halos[i]) + " и " + Describe(halos[j]) + " (S95, T112z-e4-a)");
                }
            }
        }

        /// <summary>Центры плашек — в центрах их зон, допуск 2 пикселя (T112z-e4-a).</summary>
        private static void AssertPlateCentersMatchZones(string label, VoiceCapture capture)
        {
            foreach (var plate in capture.Plates)
            {
                Assert.True(Math.Abs(plate.Bound.CenterX - plate.Zone.CenterX) <= 2.0
                    && Math.Abs(plate.Bound.CenterY - plate.Zone.CenterY) <= 2.0,
                    "«" + label + "»: центр плашки " + plate.Name + " вне центра зоны (T112z-e4-a): кнопка "
                    + Describe(plate.Bound) + ", зона " + Describe(plate.Zone));
            }
        }

        private sealed class VoiceCapture
        {
            public Rect MicRect;
            public Rect CaptionRect;
            public readonly List<Zone> HeaderZones = new List<Zone>();
            public readonly List<(string Name, Zone Bound, Zone Zone)> Plates = new List<(string, Zone, Zone)>();

            /// <summary>Сбор внутри STA: зоны целей шапки — тот же HaloLayout.Build, что у
            /// слоя жестов; прямоугольники микрофона и подписи — в координатах площади.</summary>
            public void Load(PreGameChrome chrome, Grid area, double width, double height)
            {
                var targets = new List<(FrameworkElement Element, Zone Bound)>();
                foreach (var element in Descendants(chrome.GestureRoot!))
                {
                    if (element is Button button && VisibleToRoot(button, area) && button.IsEnabled
                        && (button.Tag as string) != "no-gesture")
                    {
                        var rect = button.TransformToAncestor(area).TransformBounds(new Rect(button.RenderSize));
                        if (rect.Width > 0 && rect.Height > 0)
                        {
                            targets.Add((button, new Zone(rect.Left, rect.Top, rect.Width, rect.Height)));
                        }
                    }
                }

                var zones = HaloLayout.Build(targets
                    .Select(t => new GestureTarget(t.Element, new Rect(t.Bound.X, t.Bound.Y, t.Bound.Width, t.Bound.Height)))
                    .ToList(), width, height);
                for (var i = 0; i < targets.Count; i++)
                {
                    if (FlowDecl.GetHeaderPlate(targets[i].Element))
                    {
                        HeaderZones.Add(zones[i]);
                        Plates.Add((targets[i].Element.ToString() ?? "плашка", targets[i].Bound, zones[i]));
                    }
                }

                var mic = Descendants(chrome.GestureRoot!).OfType<Button>()
                    .FirstOrDefault(b => (b.ToolTip as string) == "Голосовые команды (V)");
                MicRect = mic != null && VisibleToRoot(mic, area)
                    ? mic.TransformToAncestor(area).TransformBounds(new Rect(mic.RenderSize))
                    : Rect.Empty;
                var caption = Descendants(chrome.GestureRoot!).OfType<TextBlock>()
                    .FirstOrDefault(t => t.Text == "нет микрофона");
                CaptionRect = caption != null && VisibleToRoot(caption, area)
                    ? caption.TransformToAncestor(area).TransformBounds(new Rect(caption.RenderSize))
                    : Rect.Empty;
            }
        }

        private static bool Intersects(Zone zone, Rect rect)
        {
            var halo = new Rect(zone.X, zone.Y, zone.Width, zone.Height);
            return !Rect.Intersect(halo, rect).IsEmpty;
        }

        private static bool Intersects(Zone a, Zone b)
        {
            return Intersects(a, new Rect(b.X, b.Y, b.Width, b.Height));
        }

        private static string Describe(Zone zone)
        {
            return "(" + zone.X.ToString("0", CultureInfo.InvariantCulture) + ", " + zone.Y.ToString("0", CultureInfo.InvariantCulture)
                + ") " + zone.Width.ToString("0", CultureInfo.InvariantCulture) + "x" + zone.Height.ToString("0", CultureInfo.InvariantCulture);
        }

        private static string Describe(Rect rect)
        {
            return "(" + rect.Left.ToString("0", CultureInfo.InvariantCulture) + ", " + rect.Top.ToString("0", CultureInfo.InvariantCulture)
                + ") " + rect.Width.ToString("0", CultureInfo.InvariantCulture) + "x" + rect.Height.ToString("0", CultureInfo.InvariantCulture);
        }
    }
}
