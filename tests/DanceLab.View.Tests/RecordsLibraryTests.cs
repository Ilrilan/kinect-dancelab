// RecordsLibraryTests.cs — проверки типа библиотеки записей (T111f8pgy1): запоминание записей
// и стиля, выбор класса по жанру (продвинутый, полный), вкладка класса, поиск связки
// и её чувствительность к открытой вкладке. Без окна: поверхность окна — заглушка
// IRecordsLibraryHost; счётчик карточек считается тем же RecordCardsBuilder, что и в окне.

using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public sealed class RecordsLibraryTests
    {
        /// <summary>Заглушка окна: открытый экран и счётчики перестроок (T111f8pgy1).</summary>
        private sealed class HostStub : IRecordsLibraryHost
        {
            public PreGameScreen CurrentScreen { get; set; } = PreGameScreen.Login;
            public int PageSet { get; private set; } = -1;
            public int RebuildRecordsCalls { get; private set; }
            public int SetBreadcrumbsCalls { get; private set; }
            public List<PreGameScreen> Shown { get; } = new List<PreGameScreen>();

            public int RecordsPage { set => PageSet = value; }
            public void RebuildRecords() => RebuildRecordsCalls++;
            public void SetBreadcrumbs() => SetBreadcrumbsCalls++;
            public void Show(PreGameScreen screen) => Shown.Add(screen);
        }

        private static RecordEntry Entry(string seq, string genreCode, bool advanced, string typeNo, bool full = false)
        {
            return new RecordEntry(seq, genreCode, advanced, typeNo, "smpl", full);
        }

        /// <summary>Тип с настоящим подсчётом карточек: группировка та же, что в окне
        /// (класс считает BuildCards поверх RecordCardsBuilder).</summary>
        private static RecordsLibrary Library(HostStub host, List<RecordEntry> records)
        {
            var builder = new RecordCardsBuilder((a, b) => string.CompareOrdinal(a.Seq, b.Seq));
            return new RecordsLibrary(host, (genre, advanced, full) => builder.Build(records, genre, advanced, full).Count);
        }

        [Fact]
        public void SetRecords_stores_entries_and_current_genre()
        {
            var host = new HostStub();
            var records = new List<RecordEntry> { Entry("gLO_sBM_cAll_d14_mLO5_ch01", "LO", false, "5") };
            var library = Library(host, records);

            library.SetRecords(records, "PP");

            Assert.Equal("PP", library.CurrentGenre);
            Assert.Single(library.Records);
            Assert.Same(records[0], library.Records[0]);
            Assert.Equal(0, host.PageSet);                 // страница открыта первая (S144)
            Assert.Empty(host.Shown);                      // экран не «Записи» — открытий нет
        }

        [Fact]
        public void SetGenre_keeps_basic_class_and_shows_records_screen()
        {
            var host = new HostStub();
            var records = new List<RecordEntry> { Entry("gLO_sBM_cAll_d14_mLO5_ch01", "LO", false, "5") };
            var library = Library(host, records);
            library.SetRecords(records, "LO");

            library.SetGenre("LO");

            Assert.False(library.ClassAdvanced);           // связки базовые есть — класс сохранён
            Assert.False(library.ClassFull);
            Assert.Equal(PreGameScreen.Records, Assert.Single(host.Shown));
        }

        [Fact]
        public void SetGenre_falls_back_to_advanced_when_no_basic_combos()
        {
            var host = new HostStub();
            var records = new List<RecordEntry> { Entry("gLO_sFM_cAll_d14_mLO5_ch01", "LO", true, "5") };
            var library = Library(host, records);
            library.SetRecords(records, "LO");             // при входе открыты базовые (S3)

            library.SetGenre("LO");

            Assert.True(library.ClassAdvanced);            // первый класс со связками — продвинутые
            Assert.False(library.ClassFull);
        }

        [Fact]
        public void SetGenre_falls_back_to_full_when_no_combos_at_all()
        {
            var host = new HostStub();
            var records = new List<RecordEntry> { Entry("gPP_sBM_cAll_d14_mPP5_ch01", "PP", false, "5") };
            var library = Library(host, records);
            library.SetRecords(records, "LO");

            library.SetGenre("LO");

            Assert.False(library.ClassAdvanced);           // связок нет ни в базовом, ни в продвинутом
            Assert.True(library.ClassFull);
            Assert.Equal(PreGameScreen.Records, Assert.Single(host.Shown));
        }

        [Fact]
        public void SetClass_switches_class_and_opens_first_page()
        {
            var host = new HostStub();
            var records = new List<RecordEntry> { Entry("gLO_sBM_cAll_d14_mLO5_ch01", "LO", false, "5") };
            var library = Library(host, records);
            library.SetRecords(records, "LO");

            library.SetClass(true);

            Assert.True(library.ClassAdvanced);
            Assert.False(library.ClassFull);
            Assert.Equal(0, host.PageSet);
            Assert.Equal(0, host.RebuildRecordsCalls);     // экран не «Записи» — перестройки нет

            host.CurrentScreen = PreGameScreen.Records;
            library.SetClass(false, true);

            Assert.False(library.ClassAdvanced);
            Assert.True(library.ClassFull);
            Assert.Equal(1, host.RebuildRecordsCalls);
        }

        [Fact]
        public void RecordOfType_returns_first_take_of_combo_or_null()
        {
            var host = new HostStub();
            var first = Entry("gLO_sBM_cAll_d14_mLO5_ch01", "LO", false, "5");
            var second = Entry("gLO_sBM_cAll_d14_mLO5_ch02", "LO", false, "5");
            var records = new List<RecordEntry> { first, second };
            var library = Library(host, records);
            library.SetRecords(records, "LO");

            Assert.Same(first, library.RecordOfType(5));   // сортировка по Seq: ch01 раньше ch02
            Assert.Null(library.RecordOfType(7));
        }

        [Fact]
        public void RecordOfType_follows_open_class_tab()
        {
            var host = new HostStub();
            var basic = Entry("gLO_sBM_cAll_d14_mLO5_ch01", "LO", false, "5");
            var advanced = Entry("gLO_sFM_cAll_d14_mLO5_ch01", "LO", true, "5");
            var records = new List<RecordEntry> { basic, advanced };
            var library = Library(host, records);
            library.SetRecords(records, "LO");

            Assert.Same(basic, library.RecordOfType(5));   // открыты базовые (S3)

            library.SetClass(true);

            Assert.Same(advanced, library.RecordOfType(5));
        }
    }
}
