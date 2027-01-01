// Regression/E2eWalkVoice.Journal.cs - чтение журнала регрессии для голосовых шагов e2e
// (T112z-b1-e-i-d, пункт 1): помощники чтения журнала ReadJournalLines и JournalMark
// и связанное с ними (предел ожидания VoiceAppliedLimit, ожидание факта AwaitApplied)
// вынесены из E2eWalkVoice.cs, чтобы оба файла держались в пределах 200 строк кода;
// вызовы не менялись. Отказ чтения даёт «нет отметки» (T112z-r6, пункт 2); ядро
// JournalMark и цикл AwaitApplied подняты до internal static по пути файла для тестов
// (ревью 2 T112z-r6).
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

        /// <summary>Отметка журнала перед подачей команды: число строк файла журнала
        /// регрессии; журнала нет или файла ещё нет: 0, строк нет вовсе. Чтение не
        /// удалось: -1, отметки нет (T112z-r6, пункт 2): при отказе первого чтения
        /// ноль означал бы «весь файл новый», и ожидание приняло бы старую строку за
        /// «дошла». Ожидание повторяет чтение в пределах VoiceAppliedLimit и принимает
        /// только строку, появившуюся после успешной отметки.</summary>
        private int JournalMark()
        {
            var journal = window.journal;
            return journal == null ? 0 : JournalMark(journal.Path);
        }

        /// <summary>Ядро отметки по пути файла журнала (internal для тестов, ревью 2
        /// T112z-r6, InternalsVisibleTo): файла ещё нет: 0, строк нет вовсе; чтение
        /// не удалось: -1, отметки нет (T112z-r6, пункт 2); иначе число строк файла.
        /// Чтение с совместным доступом (ReadJournalLines): журнал пишется продуктом
        /// во время записи.</summary>
        internal static int JournalMark(string path)
        {
            if (!File.Exists(path))
            {
                return 0;
            }

            var lines = ReadJournalLines(path);
            if (lines == null)
            {
                return -1; // отказ чтения: отметки нет, ожидание повторяет чтение (T112z-r6)
            }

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

        /// <summary>Шаг ожидания по успешно прочитанным строкам (T112z-r6, пункт 2):
        /// отметки не было (отказ чтения перед командой, mark меньше нуля): отметкой
        /// становится текущее число строк, старые строки «дошедшими» не считаются;
        /// отметка есть: строка input голосовой команды с фразой ищется строго после
        /// отметки. Отметка обновляется для следующих чтений.</summary>
        internal static bool AppliedAfterMark(ref int mark, string[] lines, string phrase)
        {
            if (mark < 0)
            {
                mark = lines.Length;
            }

            for (var i = mark; i < lines.Length; i++)
            {
                var line = JournalLine.Parse(lines[i]);
                if (line.Kind == "input" && line.What == "voice"
                    && line.Details.IndexOf(phrase, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>Ожидание факта поданной команды в журнале текущего окна: путь файла
        /// даёт window.journal; журнала нет: ложь. Смотрите перегрузку по пути файла.</summary>
        private async Task<bool> AwaitApplied(int mark, string phrase)
        {
            var journal = window.journal;
            return journal != null && await AwaitApplied(journal.Path, mark, phrase);
        }

        /// <summary>Цикл ожидания по пути файла журнала (T112z-b1-e-i-b, пункт 1;
        /// internal для тестов, ревью 2 T112z-r6): от отметки JournalMark ждёт новую
        /// строку input голосовой команды с фразой с пределом времени VoiceAppliedLimit;
        /// строка не пришла: ложь. Отметки не было (JournalMark вернул -1 при отказе
        /// чтения): отметка берётся от первого успешного чтения, старые строки не
        /// пересматриваются (T112z-r6, пункт 2). Файл читается с совместным доступом
        /// (ReadJournalLines); не читалось: повтор на следующей уступке в пределах
        /// того же предела.</summary>
        internal static async Task<bool> AwaitApplied(string path, int mark, string phrase)
        {
            var deadline = DateTime.UtcNow + VoiceAppliedLimit;
            while (DateTime.UtcNow < deadline)
            {
                var lines = ReadJournalLines(path);
                if (lines != null && AppliedAfterMark(ref mark, lines, phrase))
                {
                    return true;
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
