// Ключи --journal / --no-journal / --journal-print: отладочная запись. Вынесено из
// OptionsParser.Parse слово в слово (T111f7f-a, шаг дробления OptionsParser.Parse);
// o.ParseError + return o заменены на return false, а OptionsParser.Parse при false
// возвращает o — очерёдность ошибок ParseError та же.
using System;

namespace DanceLab.Player
{
    /// <summary>Ключи --journal / --no-journal / --journal-print (specs/player/debug-journal.md,
    /// S9-S10, T110ad1): Apply возвращает false и заполняет Options.ParseError при ошибке
    /// запуска.</summary>
    internal static class OptionsJournal
    {
        /// <summary>Включить или выключить отладочную запись (оба вместе — ошибка запуска,
        /// как у прочих несовместимых пар) и печать журнала в консоль без окна.</summary>
        internal static bool Apply(string[] args, Options o)
        {
            // --journal / --no-journal (specs/player/debug-journal.md, S9, T110ad1): включить
            // или выключить отладочную запись; оба вместе — ошибка запуска, как у прочих несовместимых пар
            o.Journal = Array.IndexOf(args, "--journal") >= 0;
            o.NoJournal = Array.IndexOf(args, "--no-journal") >= 0;
            if (o.Journal && o.NoJournal)
            {
                o.ParseError = "--journal не работает вместе с --no-journal";
                return false;
            }

            // --journal-print <путь> (specs/player/debug-journal.md, S10, T110ad1): печать
            // журнала в консоль без окна; путь обязателен (как у --replay), относительный считается
            // от корня репозитория
            var journalPrintAt = Array.IndexOf(args, "--journal-print");
            if (journalPrintAt >= 0)
            {
                if (journalPrintAt + 1 >= args.Length || args[journalPrintAt + 1].StartsWith("--", StringComparison.Ordinal))
                {
                    o.ParseError = "--journal-print: не указан путь к журналу journal.jsonl";
                    return false;
                }

                o.JournalPrint = args[journalPrintAt + 1];
            }

            return true;
        }
    }
}
