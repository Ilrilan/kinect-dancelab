// RecordCardTitleLookupTests.cs (T111f8sl23): безоконная проверка записи для заголовка
// трека (RecordCardTitleLookup, вынесен из RecordCardFeature.TitleEntry, T98c): каталог
// окна, затем каталог игры (specs/player/game-catalog*.txt, читается один раз), иначе null.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class RecordCardTitleLookupTests
    {
        private static RecordEntry Entry(string seq) =>
            new RecordEntry(seq, "LO", advanced: false, "mLO5", "smpl", full: false, dancer: "");

        /// <summary>Корень репозитория: подъём от папки тестов до папки со specs/player.</summary>
        private static string RepoRoot()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, "specs", "player")))
            {
                dir = dir.Parent;
            }

            if (dir == null)
            {
                throw new InvalidOperationException("repo root with specs/player not found");
            }

            return dir.FullName;
        }

        [Fact]
        public void TitleEntry_FindsInWindowCatalog()
        {
            var entry = Entry("gLO_sBM_cAll_d14_mLO5_ch02");
            var rootCalls = 0;
            var lookup = new RecordCardTitleLookup(
                () => new List<RecordEntry> { entry },
                () => { rootCalls++; return "unused"; });
            Assert.Same(entry, lookup.TitleEntry("gLO_sBM_cAll_d14_mLO5_ch02"));
            Assert.Equal(0, rootCalls); // каталог игры не читается, пока запись есть в каталоге окна
        }

        [Fact]
        public void TitleEntry_FallsBackToGameCatalog()
        {
            var root = RepoRoot();
            var expected = RecordCatalog.LoadGame(Path.Combine(root, "specs", "player"))?.FirstOrDefault();
            Assert.NotNull(expected);
            var lookup = new RecordCardTitleLookup(() => new List<RecordEntry>(), () => root);
            var got = lookup.TitleEntry(expected!.Seq);
            Assert.NotNull(got);
            Assert.Equal(expected.Seq, got!.Seq);
            Assert.Equal(expected.Title, got.Title);
        }

        [Fact]
        public void TitleEntry_LoadsGameCatalogOnce()
        {
            var root = RepoRoot();
            var rootCalls = 0;
            var lookup = new RecordCardTitleLookup(
                () => new List<RecordEntry>(),
                () => { rootCalls++; return root; });
            Assert.Null(lookup.TitleEntry("zzz_unknown_seq_9"));
            Assert.Null(lookup.TitleEntry("zzz_unknown_seq_9"));
            Assert.Equal(1, rootCalls); // каталог игры читается один раз
        }

        [Fact]
        public void TitleEntry_WindowCatalogHasPriority()
        {
            var root = RepoRoot();
            var expected = RecordCatalog.LoadGame(Path.Combine(root, "specs", "player"))?.FirstOrDefault();
            Assert.NotNull(expected);
            var windowEntry = Entry(expected!.Seq); // тот же Seq, другой объект
            var lookup = new RecordCardTitleLookup(() => new List<RecordEntry> { windowEntry }, () => root);
            Assert.Same(windowEntry, lookup.TitleEntry(expected.Seq));
        }
    }
}
