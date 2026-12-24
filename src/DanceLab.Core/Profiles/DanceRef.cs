// T111f8sb3 (дробление Recommendations.cs): данные танца каталога вынесены из
// Recommendations.cs в отдельный файл, код перенесён слово в слово.
namespace DanceLab.Core.Profiles
{
    /// <summary>
    /// Танец каталога для правил рекомендаций (specs/player/trial-history.md, раздел 4). Окно
    /// строит список из RecordEntry; порядок списка — порядок каталога, по нему перебирают
    /// танцы все правила. Уровень танца — два флага: Full — полный танец, Advanced —
    /// продвинутая связка, оба false — базовая связка.
    /// </summary>
    public sealed class DanceRef
    {
        /// <summary>Идентификатор записи каталога; по нему попытки истории относятся к танцу.</summary>
        public string Seq { get; }

        /// <summary>Код стиля (LO, JB, …).</summary>
        public string GenreCode { get; }

        /// <summary>Русское название стиля.</summary>
        public string GenreName { get; }

        /// <summary>Продвинутая связка.</summary>
        public bool Advanced { get; }

        /// <summary>Полный танец.</summary>
        public bool Full { get; }

        /// <summary>Номер связки; у полного танца пустая строка.</summary>
        public string TypeNo { get; }

        /// <summary>Длительность танца, секунды.</summary>
        public double DurationSec { get; }

        /// <summary>Название, каким его показывает карточка записи.</summary>
        public string Title { get; }

        public DanceRef(string seq, string genreCode, string genreName, bool advanced, bool full,
            string typeNo, double durationSec, string title)
        {
            Seq = seq ?? "";
            GenreCode = genreCode ?? "";
            GenreName = genreName ?? "";
            Advanced = advanced;
            Full = full;
            TypeNo = typeNo ?? "";
            DurationSec = durationSec;
            Title = title ?? "";
        }
    }
}
