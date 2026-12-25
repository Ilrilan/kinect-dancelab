// T111f8tf2: помощники ProfilesLibraryTests вынесены из ProfilesLibraryTests.cs, файл
// перерос норму 200 строк кода. Тела слово в слово, класс объявлен partial, как у
// LoginFeatureTests.Helpers.cs.

using System;
using System.Collections.Generic;
using System.Globalization;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;
using DanceLab.Player;

namespace DanceLab.View.Tests
{
    public partial class ProfilesLibraryTests
    {
        /// <summary>Запись вызовов рамки класса-держателя: перестройки, шапка, показ экрана.</summary>
        private sealed class Recorder
        {
            public int PlateCalls, ProfilesCalls, ProfileCalls, HistoryCalls, RecordCalls, NextUpCalls, BreadcrumbsCalls;
            public PreGameScreen Screen = PreGameScreen.Profiles;
            public readonly List<PreGameScreen> Shown = new List<PreGameScreen>();
        }

        private static ProfilesLibrary MakeLibrary(Recorder rec,
            Func<string, UserProfile?>? profileById = null,
            Action? rebuildProfiles = null,
            Action? rebuildHistory = null,
            Action? rebuildNextUp = null,
            Func<ProfilesListScreen>? profilesList = null,
            Func<HistoryScreen>? historyList = null,
            Func<NextUpScreen>? nextUpList = null)
        {
            return new ProfilesLibrary(
                () => rec.Screen,
                screen => rec.Shown.Add(screen),
                () => rec.PlateCalls++,
                rebuildProfiles ?? (() => rec.ProfilesCalls++),
                () => rec.ProfileCalls++,
                () => { },
                () => { },
                () => { },
                rebuildHistory ?? (() => rec.HistoryCalls++),
                () => rec.RecordCalls++,
                rebuildNextUp ?? (() => rec.NextUpCalls++),
                () => rec.BreadcrumbsCalls++,
                profileById ?? (_ => null),
                profilesList ?? (() => throw new NotSupportedException()),
                historyList ?? (() => throw new NotSupportedException()),
                nextUpList ?? (() => throw new NotSupportedException()));
        }

        private static ProfileStoreState Profiles(int count, int current = 0)
        {
            var profiles = new List<UserProfile>();
            for (var i = 0; i < count; i++)
            {
                profiles.Add(UserProfile.Create("Игрок " + i.ToString(CultureInfo.InvariantCulture), "#7FD3FF",
                    new DateTime(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc).AddMinutes(i)));
            }

            return new ProfileStoreState(profiles, profiles[current].Id);
        }

        private static AttemptRecord Attempt(int seq)
        {
            return new AttemptRecord(new DateTime(2026, 12, 1, 10, 0, 0).AddMinutes(seq),
                "s" + seq.ToString(CultureInfo.InvariantCulture), "Локинг", "базовая связка", "3",
                "Локинг · базовая связка 3", 0.72, 4, 0.86, 95.0, 1.2, done: true);
        }

        private static List<AttemptRecord> Attempts(int count, int firstSeq)
        {
            var attempts = new List<AttemptRecord>();
            for (var i = 0; i < count; i++)
            {
                attempts.Add(Attempt(firstSeq + i));
            }

            return attempts;
        }

        private static Recommendation Pick(int index)
        {
            return new Recommendation("p" + index.ToString(CultureInfo.InvariantCulture),
                RecommendationReason.NextStep, 0.5, 3);
        }

        private static List<Recommendation> Picks(int count)
        {
            var picks = new List<Recommendation>();
            for (var i = 0; i < count; i++)
            {
                picks.Add(Pick(i));
            }

            return picks;
        }

        private static List<DanceRef> Catalog(int count)
        {
            var dances = new List<DanceRef>();
            for (var i = 0; i < count; i++)
            {
                dances.Add(new DanceRef("p" + i.ToString(CultureInfo.InvariantCulture), "lock", "Локинг",
                    advanced: false, full: false, "3", 95.0, "Локинг · базовая связка 3"));
            }

            return dances;
        }

        private static UserProfile? FindIn(ProfileStoreState state, string id)
        {
            foreach (var profile in state.Profiles)
            {
                if (profile.Id == id)
                {
                    return profile;
                }
            }

            return null;
        }
    }
}
