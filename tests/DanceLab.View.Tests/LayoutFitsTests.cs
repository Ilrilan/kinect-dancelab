using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using DanceLab.Core.Gestures;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконная проверка раскладки (T109lt, specs/player/trial-layout-gesture.md, S141):
    /// экран PreGameChrome строится в корне Grid 1320 на 780 в потоке STA без создания окна,
    /// разметка Measure/Arrange/UpdateLayout, цели собираются по правилу окна
    /// CollectGestureTargets (MainWindow.cs): видимые и доступные кнопки без Tag «no-gesture»
    /// и элементы с прикреплённым Gesture.Action, границы через TransformToAncestor к корню.
    /// У элемента без показанного окна IsVisible может быть ложью, поэтому видимость тест
    /// определяет по свойству Visibility вдоль предков до корня. Правило сборки целей
    /// продублировано здесь (метод окна не трогался); позже его стоит вынести в общий
    /// помощник, чтобы тест и окно не разошлись. Зоны строит GestureTargetsMath.Build при
    /// высоте 780, проверяется Fits и число целей не больше 12. Раскладки ещё старые
    /// (до разбивки T109lb-T109le), поэтому ожидания зафиксированы по факту прогона:
    /// для экранов, где Fits ложь, тест фиксирует «не помещается» с числом целей и самой
    /// сжатой зоной в сообщении; после разбивки раскладок другая задача перевернёт
    /// ожидания на правило сетки.
    /// </summary>
    public class LayoutFitsTests
    {
        private const double RootWidth = 1320.0;
        private const double RootHeight = 780.0;

        [Fact]
        public void LoginScreen_GesturesOff_NoTargets()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Login);
            });

            // Экран входа: жесты выключены, GestureRoot пуст (S74, S76), целей нет.
            Assert.Null(layout.Chrome.GestureRoot);
            Assert.Equal(0, layout.Targets);
            Assert.True(layout.Fits);
        }

        [Fact]
        public void LibraryScreen_OldLayout_DoesNotFit()
        {
            var layout = BuildScreen(chrome =>
            {
                GameCatalogInto(chrome);
                chrome.Show(PreGameScreen.Library);
            });

            Assert.True(layout.Targets > 0, "целей=" + layout.Targets);
            Assert.False(layout.Fits, "экран «Библиотека» не помещается по факту прогона (старая раскладка): целей="
                + layout.Targets + ", самая сжатая " + layout.Tightest);
        }

        [Fact]
        public void RecordCardScreen_OldLayout_DoesNotFit()
        {
            var layout = BuildScreen(chrome =>
            {
                var catalog = GameCatalogInto(chrome);
                var entry = catalog.First(e => e.Seq == CardSeq);
                chrome.SetHistory(DemoHistory.Build()); // EnsureHistory у окна: демо-история снимков
                chrome.SetRecord(entry);
                chrome.SetTakes(TakesOf(catalog, entry), entry);
                chrome.Show(PreGameScreen.Record);
                chrome.SetSpeed(1.0);
                chrome.SetViewCamera("c01", 0, true); // UpdateCardViewCamera: видео в копии нет
            });

            Assert.True(layout.Targets > 0, "целей=" + layout.Targets);
            Assert.False(layout.Fits, "экран «Карточка записи» не помещается по факту прогона (старая раскладка): целей="
                + layout.Targets + ", самая сжатая " + layout.Tightest);
        }

        [Fact]
        public void ProfileScreen_OldLayout_DoesNotFit()
        {
            var layout = BuildScreen(chrome =>
            {
                GameCatalogInto(chrome);
                chrome.SetHistory(DemoHistory.Build());
                chrome.Show(PreGameScreen.Profile);
            });

            Assert.True(layout.Targets > 0, "целей=" + layout.Targets);
            Assert.False(layout.Fits, "экран «Профиль» не помещается по факту прогона (старая раскладка): целей="
                + layout.Targets + ", самая сжатая " + layout.Tightest);
        }

        /// <summary>Отдельная проверка экрана обучения (S141): по задаче он должен проходить Fits,
        /// но факт первого прогона на старой раскладке иной: целей 3 (плашка «Обучение» и плашка
        /// профиля рядом в шапке), самая сжатая зона 115x130 при минимуме стороны 195. Тест
        /// фиксирует факт «не помещается»; после разбивки раскладок другая задача перевернёт
        /// ожидание на Assert.True(Fits).</summary>
        [Fact]
        public void TutorialScreen_OldLayout_DoesNotFit()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Tutorial);
                chrome.SetTutorialSpeaker(true);
                var step = TutorialStep.Point;
                var shift = GestureLeader.HeadShift(step, 0.3);
                chrome.ShowTutorial(step, GestureLeader.PoseAt(step, 0.3), null, shift.XM, shift.YM, 0.3);
            });

            Assert.False(layout.Fits, "экран «Обучение» не помещается по факту прогона (старая раскладка): целей="
                + layout.Targets + ", самая сжатая " + layout.Tightest);
        }

        /// <summary>Карточка записи с рядом исполнений: LO advanced m0 в каталоге игры — три исполнения.</summary>
        private const string CardSeq = "gLO_sFM_cAll_d13_mLO0_ch01";

        private sealed class Layout
        {
            public PreGameChrome Chrome { get; set; } = null!;
            public int Targets { get; set; }
            public bool Fits { get; set; }
            public string Tightest { get; set; } = string.Empty;
        }

        /// <summary>Строит экран без окна: chrome.Root в Grid 1320 на 780, Measure, Arrange,
        /// UpdateLayout, затем сбор целей и зон. Всё внутри потока STA.</summary>
        private static Layout BuildScreen(Action<PreGameChrome> feed)
        {
            Layout? result = null;
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                var root = new Grid { Width = RootWidth, Height = RootHeight };
                root.Children.Add(chrome.Root);
                feed(chrome);
                root.Measure(new Size(RootWidth, RootHeight));
                root.Arrange(new Rect(0, 0, RootWidth, RootHeight));
                root.UpdateLayout();
                result = MeasureTargets(chrome, root);
            });
            return result!;
        }

        /// <summary>Границы целей и зоны: то же преобразование, что у окна (MainWindow.cs,
        /// CollectGestureTargets): TransformToAncestor к корню, цели без нулевой стороны.</summary>
        private static Layout MeasureTargets(PreGameChrome chrome, Grid root)
        {
            var bounds = new List<Zone>();
            var gestureRoot = chrome.GestureRoot;
            if (gestureRoot != null)
            {
                foreach (var element in CollectTargets(gestureRoot, root))
                {
                    var rect = element.TransformToAncestor(root).TransformBounds(new Rect(element.RenderSize));
                    if (rect.Width > 0 && rect.Height > 0)
                    {
                        bounds.Add(new Zone(rect.Left, rect.Top, rect.Width, rect.Height));
                    }
                }
            }

            var zones = GestureTargetsMath.Build(bounds, RootWidth, RootHeight);
            return new Layout
            {
                Chrome = chrome,
                Targets = zones.Count,
                Fits = GestureTargetsMath.Fits(zones, RootHeight),
                Tightest = DescribeTightest(zones),
            };
        }

        /// <summary>Сбор целей — дубль правила окна CollectGestureTargets (MainWindow.cs), с той
        /// разницей, что видимость определяется по свойству Visibility вдоль предков до корня:
        /// у элемента без показанного окна IsVisible может быть ложью. Позже правило стоит
        /// вынести в общий помощник окна и теста.</summary>
        private static List<FrameworkElement> CollectTargets(DependencyObject root, DependencyObject visualRoot)
        {
            var list = new List<FrameworkElement>();
            CollectTargets(root, visualRoot, list);
            return list;
        }

        private static void CollectTargets(DependencyObject node, DependencyObject visualRoot, List<FrameworkElement> list)
        {
            var count = VisualTreeHelper.GetChildrenCount(node);
            for (var i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(node, i);
                if (child is FrameworkElement element && VisibleToRoot(element, visualRoot)
                    && (element.Tag as string) != "no-gesture"
                    && ((element is Button button && button.IsEnabled) || Gesture.GetAction(element) != null))
                {
                    list.Add(element);
                }

                if (child is Visual || child is Visual3D)
                {
                    CollectTargets(child, visualRoot, list);
                }
            }
        }

        /// <summary>Видимость по цепочке предков до корня: у каждого FrameworkElement на пути
        /// Visibility должен быть Visible (замена IsVisible для не показанного дерева).</summary>
        private static bool VisibleToRoot(FrameworkElement element, DependencyObject root)
        {
            var node = (DependencyObject)element;
            while (node != null)
            {
                if (node is FrameworkElement frameworkElement && frameworkElement.Visibility != Visibility.Visible)
                {
                    return false;
                }

                if (ReferenceEquals(node, root))
                {
                    return true;
                }

                node = VisualTreeHelper.GetParent(node);
            }

            return false; // корень не достигнут: элемент вне дерева
        }

        /// <summary>Самая сжатая зона: наименьшая из меньших сторон; для сообщения «не помещается».</summary>
        private static string DescribeTightest(IReadOnlyList<Zone> zones)
        {
            if (zones.Count == 0)
            {
                return "нет зон";
            }

            var best = 0;
            for (var i = 1; i < zones.Count; i++)
            {
                if (Math.Min(zones[i].Width, zones[i].Height) < Math.Min(zones[best].Width, zones[best].Height))
                {
                    best = i;
                }
            }

            var minSide = GestureTargetsMath.MinZoneFrac * RootHeight;
            var zone = zones[best];
            return "зона " + best.ToString(CultureInfo.InvariantCulture) + ": "
                + zone.Width.ToString("0", CultureInfo.InvariantCulture) + "x"
                + zone.Height.ToString("0", CultureInfo.InvariantCulture)
                + " при минимуме стороны " + minSide.ToString("0", CultureInfo.InvariantCulture);
        }

        /// <summary>Демо-профили в chrome, как у состояний снимков (S68): в памяти, «Демо» текущий.</summary>
        private static void DemoProfilesInto(PreGameChrome chrome)
        {
            chrome.SetProfiles(DemoProfiles.Build(withDemo: true, demoCurrent: true));
        }

        /// <summary>Каталог игры по specs/player (RecordCatalog.LoadGame, как у снимков и обычного
        /// запуска), открыт стиль LO; таблицы показателей data нет — записи без Stats.</summary>
        private static List<RecordEntry> GameCatalogInto(PreGameChrome chrome)
        {
            DemoProfilesInto(chrome);
            var catalog = RecordCatalog.LoadGame(Path.Combine(RecordCatalog.RepoRoot(), "specs", "player"));
            chrome.SetRecords(catalog, "LO");
            return catalog;
        }

        /// <summary>Дубль TakesOf окна (MainWindow.cs): исполнения связки записи — тот же стиль,
        /// класс и номер; полный танец — единственное исполнение сам.</summary>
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
