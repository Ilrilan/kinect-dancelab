// T112z-r6, пункт 4: сценарий отметки журнала при отказе первого чтения
// (E2eWalkVoice.Journal.cs, AppliedAfterMark internal через InternalsVisibleTo):
// старая строка поданной команды, уже лежавшая в журнале, не считается «дошла»,
// новая строка после восстановления чтения считается.

using System.IO;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Отметка журнала при отказе первого чтения (AppliedAfterMark), без окна.</summary>
    public class E2eWalkJournalAwaitTests
    {
        /// <summary>Строка input голосовой команды в формате журнала (ключи по контракту,
        /// JournalLine.Parse): фраза «старт» в details.</summary>
        private const string VoiceLineJson =
            "{\"seq\":1,\"t\":1.5,\"kind\":\"input\",\"what\":\"voice\",\"from\":\"\","
            + "\"to\":\"\",\"reason\":\"\",\"details\":\"старт\"}";

        [Fact]
        public void Mark_FirstReadFailed_OldLineNotApplied_NewLineAppliedAfterRecovery()
        {
            var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            try
            {
                // старая строка поданной команды уже в журнале до подачи команды
                File.WriteAllText(path, VoiceLineJson);
                var mark = -1; // первое чтение не удалось: отметки нет (JournalMark, T112z-r6)

                // чтение при писателе без совместного доступа не удалось: строк нет
                using (new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                {
                    Assert.Null(E2eWalk.ReadJournalLines(path));
                }

                // восстановление: отметка от первой успешной позиции, старая строка
                // за отметкой «дошедшей» не считается
                var lines = E2eWalk.ReadJournalLines(path);
                Assert.NotNull(lines);
                Assert.False(E2eWalk.AppliedAfterMark(ref mark, lines!, "старт"));
                Assert.Equal(1, mark);

                // новая строка, появившаяся после отметки, считается дошедшей
                File.AppendAllText(path, VoiceLineJson);
                lines = E2eWalk.ReadJournalLines(path);
                Assert.NotNull(lines);
                Assert.True(E2eWalk.AppliedAfterMark(ref mark, lines!, "старт"));
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
