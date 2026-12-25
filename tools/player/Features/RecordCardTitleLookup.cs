// RecordCardTitleLookup.cs — запись для заголовка трека (T111f8sl23, правило размеров
// файлов): метод TitleEntry и поле gameCatalog переехали из RecordCardFeature.cs слово в
// слово, поведение не меняется. RecordCardFeature.TitleEntry остаётся обёрткой с прежним
// именем и сигнатурой — её зовут чужие фичи через IRecordCardActions и таблица переходов.
// Каталог окна и корень репозитория приходят Func-ом (узкая поверхность вместо host,
// как у RecordCardTakes).

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace DanceLab.Player
{

    /// <summary>Запись для заголовка трека (T98c, вынесено из RecordCardFeature, T111f8sl23):
    /// сначала каталог окна, нет — каталог игры (specs/player/game-catalog*.txt), читаемый
    /// один раз; ни там, ни там — null.</summary>
    internal sealed class RecordCardTitleLookup
    {
        private readonly Func<List<RecordEntry>> catalog; // каталог окна: читается в момент вызова
        private readonly Func<string> repoRoot;           // корень репозитория: каталог игры лежит в specs/player
        private List<RecordEntry>? gameCatalog; // каталог игры для заголовков записей мимо библиотеки (T98c): снимки --game-state, отладка

        /// <summary>Конструктор только запоминает переданное (шаблон выноса фичи).</summary>
        public RecordCardTitleLookup(Func<List<RecordEntry>> catalog, Func<string> repoRoot)
        {
            this.catalog = catalog;
            this.repoRoot = repoRoot;
        }

        /// <summary>Запись для заголовка трека (T98c): в текущем каталоге окна; нет — в каталоге игры
        /// (specs/player/game-catalog*.txt), читаемом один раз: полный танец открывают и мимо библиотеки
        /// (снимки --game-state, отладка --seq), а заголовок строится по записи каталога. Ни там, ни там —
        /// null: заголовок по имени, как раньше.</summary>
        internal RecordEntry? TitleEntry(string seq)
        {
            var entry = catalog().FirstOrDefault(e => e.Seq == seq);
            if (entry != null)
            {
                return entry;
            }

            if (gameCatalog == null)
            {
                gameCatalog = RecordCatalog.LoadGame(Path.Combine(repoRoot(), "specs", "player"));
            }

            return gameCatalog.FirstOrDefault(e => e.Seq == seq);
        }
    }
}
