// PlayerKnownBuilds — известные сложения пикеру (T111f8sl5): чистая сборка списка мерок
// из профилей. Изолированная часть логики MainWindow.Capture.cs (KnownBuilds), тело перенесено
// слово в слово; MainWindow.KnownBuilds остаётся форвардером (его зовут ApplyKnownBuilds и тесты).
using System.Collections.Generic;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Чистая сборка списка сложений (без окна) (T111f8sl5).</summary>
    internal static class PlayerKnownBuilds
    {
        /// <summary>Играют вдвоём (оба места закрепили профили) — мерки каждого профиля с валидным
        /// Reference; иначе соло — мерки текущего профиля, если валидны; действительных нет —
        /// пустой список (правило входа).</summary>
        public static List<BodyMeasures> Collect(UserProfile?[] duoSlotProfiles, UserProfile? current)
        {
            var builds = new List<BodyMeasures>(2);
            if (duoSlotProfiles != null && duoSlotProfiles.Length >= 2
                    && duoSlotProfiles[0] != null && duoSlotProfiles[1] != null)
            {
                for (var i = 0; i < 2; i++)
                {
                    if (duoSlotProfiles[i]!.Reference.IsValid)
                    {
                        builds.Add(duoSlotProfiles[i]!.Reference);
                    }
                }
            }
            else if (current != null && current.Reference.IsValid)
            {
                builds.Add(current.Reference);
            }

            return builds;
        }
    }
}
