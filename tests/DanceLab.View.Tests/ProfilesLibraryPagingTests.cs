// T111f8tf2: выделено из ProfilesLibraryTests.cs, файл перерос норму 200 строк кода:
// страницы списков «Кто играет» и IsProfileScreen. Тела слово в слово. Помощники
// Recorder, MakeLibrary и Profiles продублированы закрытыми копиями (образец:
// PlayerFlowPreGameLoginConfirmRowsTests.cs, в исходном файле ими пользуются другие
// факты); общий partial-файл помощников не спасёт: partial-классы не делят закрытые
// члены, копии нужны в любом случае, и файл с двумя копиями превысил бы норму.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Библиотека профилей (T111f8pr2): страницы списков «Кто играет»
    /// и определение поддерева экранов профилей.</summary>
    public class ProfilesLibraryPagingTests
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

        /// <summary>Число страниц «Кто играет» растёт с числом профилей; листание не
        /// выходит за границы списка.</summary>
        [Fact]
        public void CountProfilesPages_GrowsWithProfilesAndTurnsStayInBounds()
        {
            StaRunner.Run(() =>
            {
                var rec = new Recorder();
                ProfilesLibrary lib = null!;
                ProfilesListScreen screen = null!;
                lib = MakeLibrary(rec, profilesList: () => screen);
                screen = new ProfilesListScreen(
                    new Grid(),
                    new List<FrameworkElement?>(),
                    new List<Button>(),
                    _ => { },
                    (_, _) => { },
                    (_, _, _, _) => { },
                    _ => { },
                    () => Array.Empty<string>(),
                    () => new List<Button>(),
                    lib.profileCardNames,
                    lib.profileCardButtons,
                    _ => { });
                lib.SetProfiles(Profiles(1));
                Assert.Equal(1, lib.CountProfilesPages());
                lib.SetProfiles(Profiles(5));
                Assert.Equal(2, lib.CountProfilesPages());
                lib.TurnProfilesPage(-1);
                Assert.Equal(0, lib.profilesPage); // за левым краем
                lib.TurnProfilesPage(1);
                Assert.Equal(1, lib.profilesPage);
                lib.TurnProfilesPage(1);
                Assert.Equal(1, lib.profilesPage); // за правым краем
            });
        }

        /// <summary>IsProfileScreen истинно на восьми экранах поддерева профилей
        /// и ложно на остальных.</summary>
        [Fact]
        public void IsProfileScreen_CoversProfileSubtree()
        {
            var profileScreens = new[]
            {
                PreGameScreen.Profiles, PreGameScreen.Profile, PreGameScreen.ProfileEdit,
                PreGameScreen.ProfileColours, PreGameScreen.ProfileDelete, PreGameScreen.History,
                PreGameScreen.NextUp, PreGameScreen.Measures,
            };
            foreach (var screen in profileScreens)
            {
                Assert.True(ProfilesLibrary.IsProfileScreen(screen));
            }

            Assert.False(ProfilesLibrary.IsProfileScreen(PreGameScreen.Record));
            Assert.False(ProfilesLibrary.IsProfileScreen(PreGameScreen.SceneSetup));
        }
    }
}
