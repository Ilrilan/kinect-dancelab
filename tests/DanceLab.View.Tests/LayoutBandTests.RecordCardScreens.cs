using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class LayoutBandTests
    {
        // T110y2: карточка записи, «Ракурс», «Ракурсы эталона», «Кто играет»,
        // «Профиль», «Изменить», «Цвет», «Удалить», экран положений на паузе.
        // ------------------------------------------------------------------

        /// <summary>Карточка записи (S145, T110y2): полоса из шести «0,5×», «1×», «1,5×», «2×»,
        /// «Ракурс ›», «Старт»; слоты StripMath.Slots(6, W, H, false), кнопка не уже 195 (0,25 H);
        /// вне duo и с одним исполнением ряда нет, целей восемь с шапкой.</summary>
        [Fact]
        public void RecordScreen_SixBandButtons_NoRow()
        {
            var layout = BuildScreen(RootWidth, chrome => RecordCardInto(chrome, duo: false, multipleTakes: false));

            Assert.True(layout.Chrome.IsBandFrame, "карточка записи в новой рамке");
            Assert.Equal(6, layout.BandBounds.Count);
            var slots = StripMath.Slots(6, layout.Width, layout.Height, false);
            for (var i = 0; i < layout.BandBounds.Count; i++)
            {
                Assert.True(Math.Abs(layout.BandBounds[i].X - slots[i].X) <= Px,
                    "кнопка " + i + " карточки: X не из StripMath.Slots(6)");
                Assert.True(Math.Abs(layout.BandBounds[i].Width - slots[i].Width) <= Px,
                    "кнопка " + i + " карточки: ширина " + layout.BandBounds[i].Width.ToString("0.00", CultureInfo.InvariantCulture));
                Assert.True(layout.BandBounds[i].Width >= 0.25 * layout.Height - Px,
                    "кнопка карточки уже 195 (0,25 H): " + layout.BandBounds[i].Width.ToString("0.00", CultureInfo.InvariantCulture));
            }

            Assert.Empty(layout.RowBounds); // вне duo и с одним исполнением ряда нет (S145)
            Assert.True(layout.StripFits, "полоса карточки записи не проходит Fits по BuildStrip");
            Assert.Equal(9, layout.AllBounds.Count); // две плашки шапки и шесть кнопок полосы
        }

        /// <summary>Ряд целей над карточкой записи в парном запуске с несколькими исполнениями
        /// (S145, T110y2; правка T110y2f): «Один» и «Вдвоём» в слотах 1-2, «‹» в слоте 3 и «›»
        /// в слоте 5 вокруг подписи-не-цели «Исполнение N из M»; кнопки ряда высотой 0,164 H
        /// с верхом 0,338 H (верх зоны жеста 0,25 H — 0,295 H по «Считалке»); карточка записи
        /// ниже ряда, зазор не меньше 0,016 H.</summary>
        [Fact]
        public void RecordScreen_DuoRow_ByStripMathRow()
        {
            var layout = BuildScreen(RootWidth, chrome => RecordCardInto(chrome, duo: true, multipleTakes: true));

            Assert.Equal(4, layout.RowBounds.Count); // «Один», «Вдвоём», «‹», «›»; подпись не цель
            Assert.Equal(new[] { "Один", "Вдвоём", "‹ Предыдущее", "Следующее ›" }, layout.RowNames);
            var slots = StripMath.Row(5, layout.Width, layout.Height, false);
            // duo с несколькими исполнениями (S145, T110y2): «Один» и «Вдвоём» в слотах 1-2,
            // «‹» в слоте 3, подпись-не-цель в слоте 4, «›» в слоте 5
            var expectedSlots = new[] { 0, 1, 2, 4 };
            var buttonHeight = StripMath.BandHeightFrac * layout.Height;
            var rowTop = 0.338 * layout.Height; // правка T110y2f: верх зоны 0,295 H, кнопка ниже на (0,25−0,164)/2
            for (var i = 0; i < layout.RowBounds.Count; i++)
            {
                var bound = layout.RowBounds[i];
                var slot = slots[expectedSlots[i]];
                Assert.True(Math.Abs(bound.X - slot.X) <= Px,
                    "кнопка ряда " + i + ": X " + bound.X.ToString("0.00", CultureInfo.InvariantCulture)
                    + ", ожидался слот " + slot.X.ToString("0.00", CultureInfo.InvariantCulture));
                Assert.True(Math.Abs(bound.Width - slot.Width) <= Px,
                    "кнопка ряда " + i + ": ширина не из StripMath.Row(5)");
                Assert.True(Math.Abs(bound.Height - buttonHeight) <= Px,
                    "кнопка ряда " + i + ": высота не 0,164 H");
                Assert.True(Math.Abs(bound.Y - rowTop) <= Px,
                    "кнопка ряда " + i + ": верх " + bound.Y.ToString("0.00", CultureInfo.InvariantCulture)
                    + ", ожидался 0,338 H");
            }

            // карточка записи ниже ряда (S145, правка T110y2f): верх не выше 0,518 H,
            // зазор от ряда (низ 0,502 H) не меньше 0,016 H
            Assert.True(layout.CardRect != Rect.Empty, "карточка записи не найдена в поле содержания");
            Assert.True(layout.CardRect.Top >= 0.518 * layout.Height - Px,
                "карточка записи выше 0,518 H: верх " + layout.CardRect.Top.ToString("0.00", CultureInfo.InvariantCulture));
            Assert.True(layout.CardRect.Top >= rowTop + buttonHeight + 0.016 * layout.Height - Px,
                "карточка записи наезжает на ряд целей");
            Assert.True(layout.RowFits, "ряд карточки записи не проходит Fits по BuildStrip");
            Assert.True(layout.StripFits, "полоса карточки записи не проходит Fits по BuildStrip");
        }

        /// <summary>«Ракурсы эталона» (S146, T110y2): полоса из трёх «Один ракурс», «Два ракурса»,
        /// «Второй ›» — кнопки 390 по центру (слот шире 0,50 H приравнивается, ряд центрируется).</summary>
        [Fact]
        public void ViewsScreen_ThreeBandButtons_Centered390()
        {
            var layout = BuildScreen(RootWidth, chrome => ViewsScreenInto(chrome, viewCount: 2));

            Assert.True(layout.Chrome.IsBandFrame, "«Ракурсы эталона» в новой рамке");
            Assert.Equal(3, layout.BandBounds.Count);
            foreach (var bound in layout.BandBounds)
            {
                Assert.True(Math.Abs(bound.Width - 390.0) <= Px,
                    "кнопка «Ракурсов эталона» шириной " + bound.Width.ToString("0.00", CultureInfo.InvariantCulture)
                    + ", ожидалось 390");
            }

            // ряд по центру: левый отступ равен правому
            var leftMargin = layout.BandBounds[0].X;
            var rightMargin = layout.Width - (layout.BandBounds[2].X + layout.BandBounds[2].Width);
            Assert.True(Math.Abs(leftMargin - rightMargin) <= Px,
                "полоса из трёх не по центру: слева " + leftMargin.ToString("0.00", CultureInfo.InvariantCulture)
                + ", справа " + rightMargin.ToString("0.00", CultureInfo.InvariantCulture));
            Assert.True(layout.StripFits, "полоса «Ракурсов эталона» не проходит Fits по BuildStrip");
        }

        /// <summary>«Ракурс» (S146, T110y2) на узкой площади 1287 на 780: страница 1 — пять
        /// положений, Fits истинно, кнопки не уже 0,25 H; страниц две.</summary>
        [Fact]
        public void CameraScreen_Page1_NarrowArea_Fits()
        {
            var layout = BuildScreen(NarrowRootWidth, chrome =>
            {
                CameraScreenInto(chrome, AllNinePositions());
            });

            Assert.True(layout.Chrome.IsBandFrame, "«Ракурс» в новой рамке");
            Assert.Equal(5, layout.BandBounds.Count);
            Assert.Equal(9, layout.Chrome.CameraButtonCount); // девять положений доступно, страниц две
            Assert.True(layout.StripFits, "полоса «Ракурса» на площади 1,65 к 1 не проходит Fits");
            var minSide = GestureTargetsMath.MinZoneFrac * layout.Height;
            foreach (var bound in layout.BandBounds)
            {
                Assert.True(bound.Width >= minSide - Px,
                    "кнопка положения уже 0,25 H: " + bound.Width.ToString("0.00", CultureInfo.InvariantCulture));
            }
        }

        /// <summary>Карточка записи в состояниях (S145): как в LayoutFitsTests.RecordCardInto —
        /// несколько исполнений LO advanced m0 (три) или одно исполнение (полный танец).</summary>
        private static void RecordCardInto(PreGameChrome chrome, bool duo, bool multipleTakes)
        {
            DemoProfilesInto(chrome);
            var catalog = RecordCatalog.LoadGame(System.IO.Path.Combine(RecordCatalog.RepoRoot(), "specs", "player"),
                System.IO.Path.Combine(System.IO.Path.GetTempPath(), "dancelab-tests-no-data"));
            chrome.SetRecords(catalog, "LO");
            RecordEntry current;
            List<RecordEntry> takes;
            if (multipleTakes)
            {
                var entry = catalog.First(e => e.Seq == "gLO_sFM_cAll_d13_mLO0_ch01");
                takes = CatalogTakes(catalog, entry);
                current = takes.Count > 2 ? takes[1] : entry;
            }
            else
            {
                current = catalog.FirstOrDefault(e => e.Full && e.GenreCode == "LO") ?? catalog.First(e => e.Full);
                takes = CatalogTakes(catalog, current);
            }

            chrome.SetRecord(current);
            chrome.SetTakes(takes, current);
            chrome.SetDuoHeader(duo, duo ? "Аня и Михаил" : string.Empty);
            chrome.SetPlayersSwitch(duo, duo ? 2 : 1);
            chrome.Show(PreGameScreen.Record);
            chrome.SetSpeed(1.0);
            chrome.SetCameraPositions(AllNinePositions());
            chrome.SetViewCamera("c01", 9, true);
        }

        /// <summary>Экран «Ракурс» (S146): путь окна — карточка, «Ракурс ›»; список положений
        /// окно передаёт SetCameraPositions (CardViewCameras).</summary>
        private static void CameraScreenInto(PreGameChrome chrome, List<int> positions)
        {
            RecordCardInto(chrome, duo: false, multipleTakes: false);
            chrome.SetCameraPositions(positions);
            chrome.SetViewCamera("c01", Math.Max(positions.Count, 1), true);
            chrome.Show(PreGameScreen.Camera);
        }

        /// <summary>Экран «Ракурсы эталона» (S146): путь окна — карточка, «Ракурс ›»,
        /// «Ракурсы ›»; состояние числа ракурсов — SetViewsState.</summary>
        private static void ViewsScreenInto(PreGameChrome chrome, int viewCount)
        {
            RecordCardInto(chrome, duo: false, multipleTakes: false);
            chrome.SetViewsState(viewCount, "c03");
            chrome.Show(PreGameScreen.Views);
        }

        /// <summary>Девять положений ракурса 1-9 (без видео, S146).</summary>
        private static List<int> AllNinePositions()
        {
            var list = new List<int>();
            for (var i = 1; i <= 9; i++)
            {
                list.Add(i);
            }

            return list;
        }

        /// <summary>Исполнения связки (дубль окна): тот же стиль, класс и номер.</summary>
        private static List<RecordEntry> CatalogTakes(List<RecordEntry> catalog, RecordEntry entry)
        {
            if (entry.Full)
            {
                return new List<RecordEntry> { entry };
            }

            var takes = catalog.Where(e => !e.Full
                && e.GenreCode == entry.GenreCode
                && e.Advanced == entry.Advanced
                && e.TypeNo == entry.TypeNo).ToList();
            takes.Sort(PreGameChrome.CompareTakes);
            return takes;
        }
    }
}
