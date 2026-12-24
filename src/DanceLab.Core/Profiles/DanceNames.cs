namespace DanceLab.Core.Profiles
{
    /// <summary>
    /// Полные названия танцев для экранов истории и советов (specs/player/trial-labels.md,
    /// раздел 3; specs/player/trial-history.md, раздел 5, Revision 3). Одна форма названия
    /// для всех экранов; окна название из частей сами не составляют. Вынесено из
    /// AdvisorPrompts как отдельная сущность (T111f8sa5).
    /// </summary>
    internal static class DanceNames
    {
        /// <summary>
        /// Полное название танца для экранов истории и советов (specs/player/trial-labels.md,
        /// раздел 3; specs/player/trial-history.md, раздел 5, Revision 3): стиль первым, та же
        /// форма, что заголовок игрового экрана. У связок «{стиль} · {ступень} связка {номер}» —
        /// «Локинг · базовая связка 5», «Локинг · продвинутая связка 3»; у полного танца
        /// с названием «{стиль} · {название}» — «Брейк · AlphaTeam», без названия
        /// «{стиль} · Танец {номер}» — «Локинг · Танец 3», без номера «{стиль} · Танец».
        /// </summary>
        public static string RecommendationName(DanceRef dance)
        {
            return RecommendationName(dance.GenreName, dance.Advanced, dance.Full, dance.TypeNo, dance.Title);
        }

        /// <summary>То же название по частям попытки или записи: название стиля, признаки
        /// «продвинутая» и «полный танец», номер связки, название полного танца. Пустая ссылка
        /// вместо номера или названия читается как пустая строка, исключения нет; у связки
        /// без номера названия «{стиль} · {ступень} связка» пробела на конце нет. Одну форму
        /// для всех экранов истории и советов строит только эта функция; окно название
        /// из частей само не составляет.</summary>
        public static string RecommendationName(string genreName, bool advanced, bool full,
            string? typeNo, string? title)
        {
            typeNo ??= "";
            title ??= "";
            if (full)
            {
                if (title.Length > 0)
                {
                    return genreName + " · " + title;
                }

                return typeNo.Length > 0 ? genreName + " · Танец " + typeNo : genreName + " · Танец";
            }

            var kind = advanced ? "продвинутая связка" : "базовая связка";
            return typeNo.Length > 0 ? genreName + " · " + kind + " " + typeNo : genreName + " · " + kind;
        }
    }
}
