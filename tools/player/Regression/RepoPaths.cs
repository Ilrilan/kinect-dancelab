// Regression/RepoPaths.cs — пути внутри репозитория (T111f8sd9, выделено из
// Regression/Drivers.cs): полный путь с корнем репозитория и созданием каталога
// (лог и скриншот регресса). Окна не читает: корень передаёт вызывающий.
using System;
using System.IO;

namespace DanceLab.Player
{
    /// <summary>Пути внутри репозитория с созданием каталога (лог и скриншот регресса).</summary>
    internal static class RepoPaths
    {
        /// <summary>Путь внутри репозитория с созданием каталога (лог и скриншот регресса);
        /// корень репозитория передаёт вызывающий.</summary>
        internal static string Resolve(string repoRoot, string rel)
        {
            var full = Path.IsPathRooted(rel) ? rel : Path.Combine(repoRoot, rel);
            var dir = Path.GetDirectoryName(full);
            if (!string.IsNullOrEmpty(dir))
            {
                Directory.CreateDirectory(dir);
            }

            return full;
        }
    }
}
