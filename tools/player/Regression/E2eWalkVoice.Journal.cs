// Regression/E2eWalkVoice.Journal.cs - чтение журнала регрессии для голосовых шагов e2e
// (T112z-b1-e-i-d, пункт 1): помощники чтения журнала ReadJournalLines и JournalMark
// и связанное с ними (предел ожидания VoiceAppliedLimit, ожидание факта AwaitApplied)
// вынесены из E2eWalkVoice.cs, чтобы оба файла держались в пределах 200 строк кода;
// вызовы не менялись. Отметка при неудачном чтении не сбрасывается в ноль (пункт 2).
using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Threading;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>Голосовая часть шагомера e2e: чтение журнала регрессии и ожидание
    /// факта поданной команды (вторая часть partial класса E2eWalk).</summary>
    internal sealed partial class E2eWalk
    {
        /// <summary>Предел ожидания строки поданной команды в журнале регрессии (T112z-b1-e-i-b,
        /// пункт 1): синтез распознаётся до ~1,8 с после подачи (журнал прогона 253,
        /// data/preview/sessions/20270101-052659); фиксированные паузы запрещены (решение
        /// T112z-y-a2): шаг ждёт факт, а не время.</summary>
        private static readonly TimeSpan VoiceAppliedLimit = TimeSpan.FromSeconds(5.0);

        /// <summary>Последняя успешно прочитанная длина файла журнала регрессии
        /// (T112z-b1-e-i-d, пункт 2): неудачное чтение не возвращает отметку в ноль,
        /// берётся последняя успешная позиция, старые строки при ожидании
        /// не пересматриваются.</summary>
        private int LastJournalLength;

        /// <summary>Отметка журнала перед подачей команды: число строк файла журнала
        /// регрессии; журнала нет или файла ещё нет: 0, строк нет вовсе. Чтение не удалось:
        /// последняя успешно прочитанная позиция (LastJournalLength), а не ноль, старые
        /// строки AwaitApplied не пересматривает, ложного «дошла» на старой строке нет
        /// (T112z-b1-e-i-d, пункт 2). Чтение с совместным доступом (ReadJournalLines):
        /// журнал пишется продуктом во время записи.</summary>
        private int JournalMark()
        {
            var journal = window.journal;
            if (journal == null || !File.Exists(journal.Path))
            {
                return 0;
            }

            var lines = ReadJournalLines(journal.Path);
            if (lines == null)
            {
                return LastJournalLength;
            }

            LastJournalLength = lines.Length;
            return lines.Length;
        }

        /// <summary>Чтение строк журнала регрессии без спора с писателем: файл открыт
        /// продуктом на запись, File.ReadAllLines ловил IOException и ронял прогон e2e
        /// 254 во всех восьми сочетаниях (T112z-b1-e-i-c, пункт 1); читается потоком
        /// с FileShare.ReadWrite и FileShare.Delete; не открылось: null, вызывающий
        /// повторяет в пределах своего предела ожидания. Хвоста строк, события добавления
        /// строки или метода чтения у писателя нет (SessionJournal, JournalFile): чтение
        /// файла с совместным доступом остаётся способом получить строки.</summary>
        internal static string[]? ReadJournalLines(string path)
        {
            try
            {
                using var stream = new FileStream(path, FileMode.Open, FileAccess.Read,
                    FileShare.ReadWrite | FileShare.Delete);
                using var reader = new StreamReader(stream);
                return reader.ReadToEnd().Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            }
            catch (IOException)
            {
                return null;
            }
        }

        /// <summary>Ожидание факта поданной команды (T112z-b1-e-i-b, пункт 1; условие
        /// приведено к фактической строке T112z-b1-e-i-c, пункт 2): журнал регрессии
        /// получает строку input голосовой команды (what voice, в details каноническая
        /// фраза и действие, VoiceInput.cs:61; Parse возвращает команду с Text равным
        /// основной фразе, варианты в details не попадают, VoicePhraseTable.cs:289).
        /// От отметки JournalMark шаг ждёт новую строку с пределом времени
        /// VoiceAppliedLimit; строка не пришла: ложь, отказ печатает, чего ждали.
        /// Файл читается с совместным доступом (ReadJournalLines); не читалось: повтор
        /// на следующей уступке в пределах того же предела.</summary>
        private async Task<bool> AwaitApplied(int mark, string phrase)
        {
            var journal = window.journal;
            if (journal == null)
            {
                return false;
            }

            var deadline = DateTime.UtcNow + VoiceAppliedLimit;
            while (DateTime.UtcNow < deadline)
            {
                var lines = ReadJournalLines(journal.Path);
                if (lines != null)
                {
                    LastJournalLength = lines.Length;
                    for (var i = mark; i < lines.Length; i++)
                    {
                        var line = JournalLine.Parse(lines[i]);
                        if (line.Kind == "input" && line.What == "voice"
                            && line.Details.IndexOf(phrase, StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            return true;
                        }
                    }
                }

                await Task.Delay(30);
            }

            return false;
        }

        /// <summary>Ожидание применения поданной команды и одна уступка диспетчера
        /// (T112z-r3, прогон 255): AwaitApplied ждёт строку поданной команды в журнале,
        /// после факта очередь диспетчера окна разбирается одной уступкой (no-op в
        /// очереди на приоритете ниже ввода), и только после этого шаг подаёт следующую
        /// фикстуру. Фиксированных пауз нет: уступка — элемент очереди, не время.
        /// Команда не дошла: ложь, вызывающий печатает отказ.</summary>
        internal async Task<bool> AwaitAppliedAndYield(int mark, string phrase)
        {
            if (!await AwaitApplied(mark, phrase))
            {
                return false;
            }

            await window.Dispatcher.InvokeAsync(() => { }, DispatcherPriority.Background);
            return true;
        }
    }
}
