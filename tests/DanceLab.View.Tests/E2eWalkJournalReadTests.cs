// T112z-b1-e-i-d, пункт 3: тест помощника чтения журнала регрессии ReadJournalLines
// (E2eWalkVoice.Journal.cs, internal через InternalsVisibleTo): файл, открытый писателем
// с FileShare.ReadWrite (журнал пишется продуктом во время записи e2e), читается без
// исключения; при отказе чтения (писатель без совместного доступа) возвращается null,
// исключения нет.

using System.IO;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Чтение журнала регрессии с совместным доступом (ReadJournalLines),
    /// без окна.</summary>
    public class E2eWalkJournalReadTests
    {
        [Fact]
        public void ReadJournalLines_ReadsFileOpenForReadWrite()
        {
            var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            try
            {
                using (var writer = new StreamWriter(new FileStream(path, FileMode.Create,
                    FileAccess.Write, FileShare.ReadWrite)))
                {
                    writer.WriteLine("first");
                    writer.Flush();

                    var lines = E2eWalk.ReadJournalLines(path);

                    Assert.NotNull(lines);
                    Assert.Equal(new[] { "first" }, lines);
                }
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public void ReadJournalLines_ReadFailureReturnsNullWithoutThrow()
        {
            var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            try
            {
                File.WriteAllText(path, "first");
                using (new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                {
                    var lines = E2eWalk.ReadJournalLines(path);

                    Assert.Null(lines);
                }
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
