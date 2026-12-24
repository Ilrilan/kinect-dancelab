// Печать журнала сеанса (--journal-print, specs/player/trial-debug-journal.md S10, T110ad1):
// без окна и сенсора. Вынесено из Program.RunJournalPrint слово в слово (T111f8sg3, шаг
// дробления Program.cs); поведение и коды возврата не менялись, вместо Program.RepoRoot()
// корень передаётся параметром.
using System;
using System.IO;

namespace PlayerTrial
{
    internal static class JournalPrint
    {
        /// <summary>
        /// Печать журнала сеанса в консоль (--journal-print, specs/player/trial-debug-journal.md
        /// S10, T110ad1): без окна и сенсора; путь из аргумента, относительный — от корня
        /// репозитория. Файла нет — сообщение и код выхода 1; есть — читаемый текст (SessionJournal.Print)
        /// и итог по необъяснённым сменам, код 0.
        /// </summary>
        internal static int Run(string root, string journalPrint)
        {
            try
            {
                Console.OutputEncoding = System.Text.Encoding.UTF8; // кириллица в перенаправленный вывод
            }
            catch (IOException)
            {
                // нет консольного дескриптора (вывод перенаправлен): назначение кодировки бросает
                // IOException, и без явного UTF-8 stdout кириллица и «−» уходят в кодировке
                // консоли по умолчанию (T110ad4) — stdout переводится на UTF-8 напрямую
                Console.SetOut(new System.IO.StreamWriter(
                    Console.OpenStandardOutput(), new System.Text.UTF8Encoding(false)) { AutoFlush = true });
            }

            var raw = journalPrint;
            var path = Path.IsPathRooted(raw) ? raw : Path.Combine(root, raw);
            if (!File.Exists(path))
            {
                Console.WriteLine("journal: файла нет: " + path);
                return 1;
            }

            Console.WriteLine(SessionJournal.Print(File.ReadAllLines(path)));
            return 0;
        }
    }
}
