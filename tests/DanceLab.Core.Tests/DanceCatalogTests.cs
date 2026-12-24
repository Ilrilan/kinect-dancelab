using System.Collections.Generic;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Поиск танца каталога по seq (T111f8sa5): найден, не найден, первый из одинаковых.</summary>
    public class DanceCatalogTests
    {
        private static List<DanceRef> Catalog()
        {
            return new List<DanceRef>
            {
                new DanceRef("b3", "LO", "Локинг", false, false, "3", 154.5, "Metallic Funk"),
                new DanceRef("c1", "CH", "Чарльстон", false, false, "1", 148.0, "Charleston Bounce")
            };
        }

        [Fact]
        public void Find_BySeq_ReturnsDance()
        {
            Assert.Equal("Чарльстон", DanceCatalog.Find(Catalog(), "c1")?.GenreName);
        }

        [Fact]
        public void Find_MissingSeq_ReturnsNull()
        {
            Assert.Null(DanceCatalog.Find(Catalog(), "zz"));
        }

        [Fact]
        public void Find_DuplicateSeq_ReturnsFirst()
        {
            var catalog = new List<DanceRef>
            {
                new DanceRef("x", "LO", "Локинг", false, false, "1", 120.0, "First"),
                new DanceRef("x", "JB", "Джаз", false, false, "2", 120.0, "Second")
            };

            Assert.Equal("Локинг", DanceCatalog.Find(catalog, "x")?.GenreName);
        }
    }
}
