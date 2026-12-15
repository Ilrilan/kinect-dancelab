using System;
using System.Collections.Generic;

namespace DanceLab.Core.Profiles
{
    /// <summary>
    /// Состояние хранилища профилей (specs/player/trial-pre-game.md, S68, T67): список профилей и
    /// идентификатор текущего. Неизменяемый: With-методы возвращают копию.
    /// </summary>
    public sealed class ProfileStoreState
    {
        /// <summary>Копия списка: внешний список можно менять, состояние остаётся прежним.</summary>
        public IReadOnlyList<UserProfile> Profiles { get; }

        /// <summary>Идентификатор текущего профиля; null или id без профиля дают null.</summary>
        public string? CurrentId { get; }

        /// <summary>Профиль с Id равным CurrentId или null.</summary>
        public UserProfile? Current { get; }

        public ProfileStoreState(IReadOnlyList<UserProfile> profiles, string? currentId)
        {
            if (profiles == null)
            {
                throw new ArgumentNullException(nameof(profiles));
            }

            Profiles = new List<UserProfile>(profiles);
            CurrentId = NormalizeCurrentId(Profiles, currentId);
            Current = ProfileById(Profiles, CurrentId);
        }

        /// <summary>Тот же CurrentId, если профиль с ним ещё есть, иначе null.</summary>
        public ProfileStoreState WithProfiles(IReadOnlyList<UserProfile> profiles)
        {
            return new ProfileStoreState(profiles, CurrentId);
        }

        /// <summary>null или неизвестный id дают CurrentId null.</summary>
        public ProfileStoreState WithCurrent(string? id)
        {
            return new ProfileStoreState(Profiles, id);
        }

        /// <summary>Пустой список без текущего профиля.</summary>
        public static ProfileStoreState Empty { get; } = new ProfileStoreState(new UserProfile[0], null);

        /// <summary>currentId, если в списке есть профиль с таким Id, иначе null.</summary>
        private static string? NormalizeCurrentId(IReadOnlyList<UserProfile> profiles, string? currentId)
        {
            if (currentId == null || ProfileById(profiles, currentId) == null)
            {
                return null;
            }

            return currentId;
        }

        private static UserProfile? ProfileById(IReadOnlyList<UserProfile> profiles, string? id)
        {
            if (id == null)
            {
                return null;
            }

            for (var i = 0; i < profiles.Count; i++)
            {
                if (profiles[i].Id == id)
                {
                    return profiles[i];
                }
            }

            return null;
        }
    }
}
