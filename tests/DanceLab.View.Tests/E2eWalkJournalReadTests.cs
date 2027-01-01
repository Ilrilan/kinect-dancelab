// T112z-b1-e-i-d, пункт 3: тест помощника чтения журнала регрессии ReadJournalLines
// (E2eWalkVoice.Journal.cs, internal через InternalsVisibleTo): файл, открытый писателем
// с FileShare.ReadWrite (журнал пишется продуктом во время записи e2e), читается без
// исключения; при отказе чтения (писатель без совместного доступа) возвращается null,
// исключения нет.

using System.IO;
using System.Threading.Tasks;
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

        /// <summary>Строка input голосовой команды в формате журнала (ключи по
        /// контракту, JournalLine.Parse): фраза «старт» в details.</summary>
        private const string VoiceLineJson =
            "{\"seq\":1,\"t\":1.5,\"kind\":\"input\",\"what\":\"voice\",\"from\":\"\","
            + "\"to\":\"\",\"reason\":\"\",\"details\":\"старт\"}";

        /// <summary>Отказ первого чтения журнала (T112z-r6, пункт 2, ревью 2): отметка
        /// берётся через JournalMark, а не руками; ожидание идёт через цикл AwaitApplied:
        /// старая строка, лежавшая до отметки, «дошедшей» не считается, новая строка
        /// после восстановления чтения считается.</summary>
        [Fact]
        public async Task JournalMark_AwaitApplied_FirstReadFailed_OldLineSkipped_NewLineApplied()
        {
            var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            try
            {
                // старая строка поданной команды уже в журнале (строки журнала
                // завершаются переводом строки, как пишет продукт)
                File.WriteAllText(path, VoiceLineJson + "\n");
                using (var blocker = new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                {
                    // первое чтение не удалось: отметки нет
                    var mark = E2eWalk.JournalMark(path);
                    Assert.Equal(-1, mark);

                    // цикл ожидания повторяет неудачные чтения, ответа пока нет
                    var applied = E2eWalk.AwaitApplied(path, mark, "старт");
                    Assert.False(applied.IsCompleted);

                    blocker.Dispose(); // чтение восстановилось
                    // старая строка, лежавшая до отметки, «дошедшей» не считается
                    Assert.NotSame(applied, await Task.WhenAny(applied, Task.Delay(1000)));

                    // новая строка, появившаяся после отметки, считается дошедшей
                    File.AppendAllText(path, VoiceLineJson + "\n");
                    Assert.Same(applied, await Task.WhenAny(applied, Task.Delay(6000)));
                    Assert.True(await applied);
                }
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
