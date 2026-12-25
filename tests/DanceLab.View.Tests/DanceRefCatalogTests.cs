// T111f8sd7: безоконная проверка кеша танцев каталога (DanceRefCatalog; тело EnsureDanceRefs
// переехало из HistoryFeature слово в слово). Подставных типов не нужно: записи каталога
// строятся конструктором.

using System.Collections.Generic;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Кеш списка DanceRef по каталогу без окна: порядок каталога, кеш по
    /// экземпляру списка, поиск по seq.</summary>
    public class DanceRefCatalogTests
    {
        private static List<RecordEntry> Catalog() => new List<RecordEntry>
        {
            new RecordEntry("gLO_sBM_cAll_d14", "LO", advanced: false, typeNo: "14", source: "smpl"),
            new RecordEntry("gZZ_sFM_cAll_d14", "ZZ", advanced: true, typeNo: "14", source: "smpl"),
        };

        /// <summary>Факт: список строится по записям каталога в порядке каталога
        /// (trial-history, раздел 4, T103d2b).</summary>
        [Fact]
        public void Ensure_BuildsInCatalogOrder()
        {
            var refs = new DanceRefCatalog().Ensure(Catalog());

            Assert.Equal(2, refs.Count);
            Assert.Equal("gLO_sBM_cAll_d14", refs[0].Seq);
            Assert.Equal("gZZ_sFM_cAll_d14", refs[1].Seq);
        }

        /// <summary>Факт: повторный вызов с тем же экземпляром каталога — тот же список
        /// (строится один раз на каталог окна).</summary>
        [Fact]
        public void Ensure_SameCatalogInstance_IsCached()
        {
            var catalogRef = new DanceRefCatalog();
            var catalog = Catalog();

            var first = catalogRef.Ensure(catalog);

            Assert.Same(first, catalogRef.Ensure(catalog));
        }

        /// <summary>Факт: новый экземпляр списка каталога — список перестраивается.</summary>
        [Fact]
        public void Ensure_NewCatalogList_Rebuilds()
        {
            var catalogRef = new DanceRefCatalog();
            var first = catalogRef.Ensure(Catalog());
            var changed = Catalog();
            changed.RemoveAt(1);

            var second = catalogRef.Ensure(changed);

            Assert.NotSame(first, second);
            Assert.Single(second);
        }

        /// <summary>Факт: танец каталога с заданным seq находится.</summary>
        [Fact]
        public void Find_KnownSeq_ReturnsDance()
        {
            var catalogRef = new DanceRefCatalog();
            catalogRef.Ensure(Catalog());

            Assert.Equal("gZZ_sFM_cAll_d14", catalogRef.Find("gZZ_sFM_cAll_d14")!.Seq);
        }

        /// <summary>Факт: танца с заданным seq нет — null.</summary>
        [Fact]
        public void Find_UnknownSeq_ReturnsNull()
        {
            var catalogRef = new DanceRefCatalog();
            catalogRef.Ensure(Catalog());

            Assert.Null(catalogRef.Find("gXX_sBM_cAll_d01"));
        }

        /// <summary>Факт: до первого Ensure списка нет — null.</summary>
        [Fact]
        public void Find_BeforeEnsure_ReturnsNull()
        {
            Assert.Null(new DanceRefCatalog().Find("gLO_sBM_cAll_d14"));
        }
    }
}
