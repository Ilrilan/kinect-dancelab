using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Gestures;
using DanceLab.Player;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class LayoutBandFixTests
    {
        /// <summary>Карточка записи под рядом целей (S145, правка первого контура T110y3f):
        /// верх карточки 0,518 H в координатах окна — от 0,518 H до 0,525 H, низ не выходит за
        /// низ поля содержания (0,733 H). Сценарии брифа: ряд с «Один»/«Вдвоём» (три
        /// исполнения, парный режим) и ряд без них (два исполнения, вне парного режима).
        /// Проверка на двух размерах окна — 1320 на 780 и 1264 на 713 (снимки record-card):
        /// прежде отступ 0,364 H ставился при построении от запасной высоты 780, и на окне
        /// 1264 на 713 верх карточки вставал на 0,552 H — низ обрезался краем поля.</summary>
        [Fact]
        public void RecordCard_UnderContentRow_FitsField_AtWindowSizes()
        {
            (string, Rect)? result = null;
            var failures = new List<string>();
            StaRunner.Run(() =>
            {
                try
                {
                    foreach (var scenario in new (string Label, bool Duo)[]
                    {
                        ("три исполнения, парный режим", true),
                        ("два исполнения, вне парного режима", false),
                    })
                    {
                        // каждый размер окна — свежий экран, как в NarrowScreens (LayoutFitsTests):
                        // построение идёт до первой разметки, точную геометрию ставит раскладка
                        foreach (var (width, height) in new (double, double)[]
                        {
                            (RootWidth, RootHeight), // окно по умолчанию 1320 на 780
                            (1264.0, 713.0), // окно снимков record-card
                        })
                        {
                            var chrome = new PreGameChrome();
                            var window = new Grid { Width = width, Height = height };
                            var area = new Grid();
                            window.Children.Add(area);
                            area.Children.Add(chrome.Root);
                            RecordCardInto(chrome, scenario.Duo, takeCount: scenario.Duo ? 3 : 2);
                            ArrangeAt(window, area, width, height);
                            var card = Descendants(chrome.ContentPanel)
                                .OfType<Border>()
                                .FirstOrDefault(border => border.Child is StackPanel); // карточка — единственная панель-плашка
                            Assert.True(card != null,
                                scenario.Label + " при " + width.ToString("0", CultureInfo.InvariantCulture)
                                + "x" + height.ToString("0", CultureInfo.InvariantCulture)
                                + ": карточка записи не найдена в поле содержания");
                            AssertCardInField(scenario.Label, card!, window, width, height);
                        }
                    }

                    result = ("record-card-under-row", Rect.Empty);
                }
                catch (Exception ex)
                {
                    failures.Add(ex.GetType().Name + ": " + ex.Message);
                }
            });
            Assert.True(failures.Count == 0, "карточка записи под рядом не проверена: " + string.Join("; ", failures));
            Assert.True(result != null, "карточка записи под рядом не проверена");
        }

        /// <summary>Границы карточки против поля содержания (T110y3f): верх 0,518-0,525 H,
        /// низ не ниже 0,733 H.</summary>
        private static void AssertCardInField(string label, FrameworkElement card, Grid window, double width, double height)
        {
            var rect = card.TransformToAncestor(window).TransformBounds(new Rect(card.RenderSize));
            Assert.True(rect.Top >= (0.518 * height) - Px && rect.Top <= (0.525 * height) + Px,
                label + " при " + width.ToString("0", CultureInfo.InvariantCulture) + "x"
                + height.ToString("0", CultureInfo.InvariantCulture) + ": верх карточки "
                + rect.Top.ToString("0.0", CultureInfo.InvariantCulture) + ", ожидается "
                + (0.518 * height).ToString("0.0", CultureInfo.InvariantCulture) + ".."
                + (0.525 * height).ToString("0.0", CultureInfo.InvariantCulture));
            Assert.True(rect.Bottom <= (0.733 * height) + Px,
                label + " при " + width.ToString("0", CultureInfo.InvariantCulture) + "x"
                + height.ToString("0", CultureInfo.InvariantCulture) + ": низ карточки "
                + rect.Bottom.ToString("0.0", CultureInfo.InvariantCulture)
                + " выходит за низ поля содержания " + (0.733 * height).ToString("0.0", CultureInfo.InvariantCulture));
        }

        /// <summary>Карточка записи с рядом целей (S145, дубль пути окна из LayoutFitsTests):
        /// связка LO advanced m0, takeCount исполнений; duo — «Один»/«Вдвоём», как окно в
        /// парном режиме. Завершает SetSpeed, SetCameraPositions (без видео — все девять
        /// положений) и SetViewCamera.</summary>
        private static void RecordCardInto(PreGameChrome chrome, bool duo, int takeCount)
        {
            DemoProfilesInto(chrome);
            var catalog = RecordCatalog.LoadGame(
                System.IO.Path.Combine(RecordCatalog.RepoRoot(), "specs", "player"),
                System.IO.Path.Combine(System.IO.Path.GetTempPath(), "dancelab-tests-no-data"));
            chrome.SetRecords(catalog, "LO");
            var entry = catalog.First(e => e.Seq == "gLO_sFM_cAll_d13_mLO0_ch01");
            var takes = TakesOf(catalog, entry).Take(takeCount).ToList();
            chrome.SetRecord(takes[0]);
            chrome.SetTakes(takes, takes[0]);
            chrome.SetDuoHeader(duo, duo ? "Аня и Михаил" : string.Empty);
            chrome.SetPlayersSwitch(duo, duo ? 2 : 1);
            chrome.Show(PreGameScreen.Record);
            chrome.SetSpeed(1.0);
            chrome.SetCameraPositions(Enumerable.Range(1, 9).ToList()); // без видео: CardViewCameras даёт 1-9
            chrome.SetViewCamera("c01", 9, true);
        }

        /// <summary>Дубль TakesOf окна (MainWindow.cs): исполнения связки записи — тот же
        /// стиль, класс и номер; полный танец — единственное исполнение сам.</summary>
        private static List<RecordEntry> TakesOf(List<RecordEntry> catalog, RecordEntry entry)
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
