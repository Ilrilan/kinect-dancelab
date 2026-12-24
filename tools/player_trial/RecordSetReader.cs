// T111f8sd2: разбор файла набора вынесен из RecordCatalog.cs в свой файл (правило размеров
// файлов); сортировку порядка каталога делает RecordCatalog.Load через RecordOrder.Compare.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace PlayerTrial
{
    /// <summary>
    /// Читает файл набора (строки: имя, жанр, уровень basic/advanced/full, номер типа m0, источник
    /// smpl/coco; пустые и с # пропускаются; после источника — токен music=&lt;путь&gt; и название песни,
    /// specs/player/trial-catalog.md, раздел 1) и возвращает записи в порядке файла, без сортировки:
    /// порядок каталога наводит RecordCatalog.Load. Файла нет — FileNotFoundException вызывающему.
    /// </summary>
    internal static class RecordSetReader
    {
        internal static List<RecordEntry> Read(string setPath)
        {
            if (!File.Exists(setPath))
            {
                throw new FileNotFoundException("Нет файла списка набора.", setPath);
            }

            var entries = new List<RecordEntry>();
            foreach (var line in File.ReadAllLines(setPath))
            {
                var trimmed = line.Trim();
                if (trimmed.Length == 0 || trimmed.StartsWith("#", StringComparison.Ordinal))
                {
                    continue;
                }

                // Недостающие поля: пустые строки, уровень не advanced/full.
                var tokens = trimmed.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                var genre = tokens.Length > 1 ? tokens[1] : string.Empty;
                var advanced = tokens.Length > 2 && tokens[2] == "advanced";
                var full = tokens.Length > 2 && tokens[2] == "full";
                var typeNo = tokens.Length > 3 ? tokens[3] : string.Empty;
                if (typeNo.StartsWith("m", StringComparison.Ordinal))
                {
                    typeNo = typeNo.Substring(1);
                }

                var source = tokens.Length > 4 ? tokens[4] : string.Empty;

                // Хвост строки: музыка из токена music=, остальное — название песни (раздел 1, T98);
                // прочерк «-» — названия нет (T98, раздел 12)
                string music = string.Empty;
                var titleWords = new List<string>();
                for (var i = 5; i < tokens.Length; i++)
                {
                    if (tokens[i].StartsWith("music=", StringComparison.Ordinal))
                    {
                        music = tokens[i].Substring("music=".Length);
                    }
                    else if (tokens[i] != "-")
                    {
                        titleWords.Add(tokens[i]);
                    }
                }

                entries.Add(new RecordEntry(tokens[0], genre, advanced, typeNo, source, full,
                    Dancer(tokens[0]), string.Join(" ", titleWords), music));
            }

            return entries;
        }

        /// <summary>Номер танцора из имени записи: цифры после _d до следующего _; чужой формат — пустая строка.</summary>
        private static string Dancer(string seq)
        {
            var m = Regex.Match(seq, "(?:^|_)d(\\d+)(?:_|$)");
            return m.Success ? m.Groups[1].Value : string.Empty;
        }
    }
}
