using System.Collections.Generic;

namespace DanceLab.Core.Profiles
{
    /// <summary>Поиск танца каталога по идентификатору; общий для сборки пользовательского
    /// образца и шаблонной фразы. Вынесено из AdvisorPrompts (T111f8sa5).</summary>
    internal static class DanceCatalog
    {
        /// <summary>Танец каталога с заданным seq; нет — null.</summary>
        public static DanceRef? Find(List<DanceRef> dances, string seq)
        {
            foreach (var dance in dances)
            {
                if (dance.Seq == seq)
                {
                    return dance;
                }
            }

            return null;
        }
    }
}
