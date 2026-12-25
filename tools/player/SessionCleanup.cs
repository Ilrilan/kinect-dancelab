using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using IoPath = System.IO.Path;

namespace DanceLab.Player
{
    /// <summary>
    /// Чистка хранения сеансов (S7, T111f8sk2, вынесено из SessionJournal слово в слово):
    /// её зовёт SessionJournal.Start после старта записи.
    /// </summary>
    internal static class SessionCleanup
    {
        // имя папки сеанса: 8 цифр, дефис, 6 цифр; чужие имена и файлы при чистке не трогаются
        private static readonly Regex SessionDirName = new Regex(@"^\d{8}-\d{6}$", RegexOptions.CultureInvariant);

        /// <summary>
        /// Чистка хранения сеансов (S7): в корне остаются последние SessionJournal.KeepSessions
        /// папки с именем «8 цифр, дефис, 6 цифр»; папки с другими именами и файлы не трогаются;
        /// ошибка удаления не мешает старту. Имена — метки времени, порядок по имени = порядок
        /// по возрасту.
        /// </summary>
        internal static void Run(string sessionsRoot)
        {
            try
            {
                var dirs = new List<string>();
                foreach (var entry in Directory.EnumerateDirectories(sessionsRoot))
                {
                    var name = new DirectoryInfo(entry).Name;
                    if (SessionDirName.IsMatch(name))
                    {
                        dirs.Add(name);
                    }
                }

                dirs.Sort(StringComparer.Ordinal);
                var extra = dirs.Count - SessionJournal.KeepSessions;
                for (var i = 0; i < extra; i++)
                {
                    try
                    {
                        Directory.Delete(IoPath.Combine(sessionsRoot, dirs[i]), recursive: true);
                    }
                    catch (Exception)
                    {
                        // ошибка удаления не мешает старту (контракт «Журнал»)
                    }
                }
            }
            catch (Exception)
            {
                // корень не читается — чистка пропускается, запись продолжается
            }
        }
    }
}
