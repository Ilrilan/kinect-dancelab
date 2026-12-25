// T111f8sl17: тесты чтения поля source из canonical.json (DanceLab.Player.CanonicalSourceReader).
// Файлы во временном каталоге, окно не нужно.

using System;
using System.IO;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class CanonicalSourceReaderTests
    {
        private static string TempFile(string content)
        {
            var path = Path.Combine(Path.GetTempPath(), "T111f8sl17-" + Guid.NewGuid().ToString("N") + ".json");
            File.WriteAllText(path, content);
            return path;
        }

        [Fact]
        public void ReadsStringSourceField()
        {
            var path = TempFile("{\"source\":\"aist:c001\"}");
            try
            {
                Assert.Equal("aist:c001", CanonicalSourceReader.ReadCanonicalSource(path));
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public void MissingSourceField_ReturnsEmpty()
        {
            var path = TempFile("{\"seq\":\"s1\"}");
            try
            {
                Assert.Equal(string.Empty, CanonicalSourceReader.ReadCanonicalSource(path));
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public void NonStringSourceField_ReturnsEmpty()
        {
            var path = TempFile("{\"source\":7}");
            try
            {
                Assert.Equal(string.Empty, CanonicalSourceReader.ReadCanonicalSource(path));
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public void BrokenJson_ReturnsEmpty()
        {
            var path = TempFile("{not json");
            try
            {
                Assert.Equal(string.Empty, CanonicalSourceReader.ReadCanonicalSource(path));
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public void MissingFile_ReturnsEmpty()
        {
            Assert.Equal(string.Empty, CanonicalSourceReader.ReadCanonicalSource(
                Path.Combine(Path.GetTempPath(), "T111f8sl17-missing-" + Guid.NewGuid().ToString("N") + ".json")));
        }
    }
}
