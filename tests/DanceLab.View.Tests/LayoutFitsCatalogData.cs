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
using static DanceLab.View.Tests.LayoutFitsProfilesData;
using static DanceLab.View.Tests.LayoutFitsPages;

namespace DanceLab.View.Tests
{
    /// <summary>Данные-фабрики, часть 1 (T112z-e4-c-c, разбивка по замечанию 5 первого
    /// контура): каталог игры, карточка записи, «Ракурс», «Ракурсы эталона», сценарии
    /// сцены и вход на экраны каталога. Перечни экранов — часть 2, файл
    /// LayoutFitsCatalogData.Screens.cs.</summary>
    internal static partial class LayoutFitsCatalogData
    {
        /// <summary>Карточка записи с несколькими исполнениями (S145): LO advanced m0 в каталоге
        /// игры — три исполнения, текущее среднее, листание «‹»/«›» включено.</summary>
        internal const string CardSeq = "gLO_sFM_cAll_d13_mLO0_ch01";

        /// <summary>Карточка записи в состояниях брифа T109lt3 (S145): несколько исполнений —
        /// LO advanced m0 (три, текущее среднее, листание включено) или одно исполнение
        /// (полный танец); duo — как окно в парном режиме: SetDuoHeader + SetPlayersSwitch.
        /// Завершает как окно при открытии карточки: SetSpeed, SetCameraPositions (без видео —
        /// все девять положений) и SetViewCamera.</summary>
        internal static void RecordCardInto(PreGameChrome chrome, bool duo, bool multipleTakes)
        {
            var catalog = GameCatalogInto(chrome);
            chrome.SetHistory(DemoHistory.Build()); // EnsureHistory у окна: демо-история снимков
            RecordEntry current;
            List<RecordEntry> takes;
            if (multipleTakes)
            {
                var entry = catalog.First(e => e.Seq == CardSeq);
                takes = TakesOf(catalog, entry);
                current = takes.Count > 2 ? takes[1] : entry; // среднее: включены «‹» и «›»
            }
            else
            {
                current = catalog.FirstOrDefault(e => e.Full && e.GenreCode == "LO") ?? catalog.First(e => e.Full);
                takes = TakesOf(catalog, current);
            }

            chrome.SetRecord(current);
            chrome.SetTakes(takes, current);
            if (duo)
            {
                chrome.SetDuoHeader(true, "Аня и Михаил"); // как окно в парной записи (duel)
                chrome.SetPlayersSwitch(true, 2);
            }
            else
            {
                chrome.SetDuoHeader(false, string.Empty);
                chrome.SetPlayersSwitch(false, 1);
            }

            chrome.Show(PreGameScreen.Record);
            chrome.SetSpeed(1.0);
            chrome.SetCameraPositions(AllNinePositions()); // без видео: CardViewCameras даёт 1-9
            chrome.SetViewCamera("c01", 9, true);
        }

        /// <summary>Экран «Ракурс» в состояниях брифа T109lt3 (S146): путь окна — карточка,
        /// затем «Ракурс ›»; список положений окно передаёт SetCameraPositions (CardViewCameras:
        /// с видео только положения с файлом). Пустой список chrome заменяет на все девять.</summary>
        internal static void CameraScreenInto(PreGameChrome chrome, List<int> positions)
        {
            var catalog = GameCatalogInto(chrome);
            chrome.SetHistory(DemoHistory.Build());
            var entry = catalog.FirstOrDefault(e => e.Full && e.GenreCode == "LO") ?? catalog.First(e => e.Full);
            chrome.SetRecord(entry);
            chrome.SetTakes(TakesOf(catalog, entry), entry);
            chrome.Show(PreGameScreen.Record);
            chrome.SetSpeed(1.0);
            chrome.SetCameraPositions(positions);
            chrome.SetViewCamera("c01", Math.Max(positions.Count, 1), true);
            chrome.Show(PreGameScreen.Camera);
        }

        /// <summary>Экран «Ракурсы эталона» (S146, T109zc2): путь окна — карточка, «Ракурс ›»,
        /// затем «Ракурсы ›»; число ракурсов окно задаёт SetViewsState.</summary>
        internal static void ViewsScreenInto(PreGameChrome chrome, int viewCount)
        {
            CameraScreenInto(chrome, AllNinePositions());
            chrome.SetViewsState(viewCount, "c03");
            chrome.Show(PreGameScreen.Views);
        }

        /// <summary>Девять положений ракурса 1-9 (без видео, S146).</summary>
        internal static List<int> AllNinePositions()
        {
            var list = new List<int>();
            for (var i = 1; i <= 9; i++)
            {
                list.Add(i);
            }

            return list;
        }

        /// <summary>Каталог игры по specs/player (RecordCatalog.LoadGame, как у снимков и обычного
        /// запуска), открыт стиль LO; корень данных — временный каталог без data (каталог не
        /// создаётся): эталоны и видео не читаются, записи без Stats и без видео.</summary>
        internal static List<RecordEntry> GameCatalogInto(PreGameChrome chrome)
        {
            DemoProfilesInto(chrome);
            var catalog = RecordCatalog.LoadGame(Path.Combine(RecordCatalog.RepoRoot(), "specs", "player"),
                Path.Combine(Path.GetTempPath(), "dancelab-tests-no-data"));
            chrome.SetRecords(catalog, "LO");
            return catalog;
        }

        /// <summary>Известная сцена для экранов сцены (T109t4): демо-экран 65″ (GestureDemo.Scene),
        /// пол 1,2 метра, направление 0, точка игрока (0; 0,95; 0), проверка 0,05 метра —
        /// как DemoSceneParams окна (MainWindow.cs).</summary>
        internal static SceneSettings DemoScene() => SceneSettings.Empty
            .WithScreen(GestureDemo.Scene, DateTime.UtcNow)
            .WithFloor(new FloorInfo(1.2, 0.0, 0.0))
            .WithFacing(0.0, new Vec3(0.0, 0.95, 0.0))
            .WithCheck(0.05, DateTime.UtcNow);

        /// <summary>Каталог и экран «Стиль» (S143): страница 1, стиль LO выбран.</summary>
        internal static void CatalogIntoStyles(PreGameChrome chrome)
        {
            GameCatalogInto(chrome);
            chrome.Show(PreGameScreen.Styles);
        }

        /// <summary>Каталог и экран «Записи» (S144): вкладка базовых, страница 1.</summary>
        internal static void CatalogIntoRecords(PreGameChrome chrome)
        {
            GameCatalogInto(chrome);
            chrome.Show(PreGameScreen.Records);
        }

        /// <summary>Дубль TakesOf окна (MainWindow.cs): исполнения связки записи — тот же стиль,
        /// класс и номер; полный танец — единственное исполнение сам.</summary>
        internal static List<RecordEntry> TakesOf(List<RecordEntry> catalog, RecordEntry entry)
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
