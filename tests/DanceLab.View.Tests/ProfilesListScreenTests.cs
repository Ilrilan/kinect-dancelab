// T111f8sl25: проверка вынесенного экрана «Кто играет» (ProfilesListScreen) без окна:
// страницы по пять, карточки игроков и «Новый профиль», зажим страницы, листание за
// границей. Поток STA (StaRunner), как в FlowProfilesButtonsTests.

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
    /// <summary>Экран «Кто играет» (T111f8sl25): построение страниц списка профилей,
    /// карточки игроков и «Новый профиль», зажим и листание страницы.</summary>
    public class ProfilesListScreenTests
    {
        /// <summary>Запись вызовов рамки: полоса, строка состояния, индикатор, карточки.</summary>
        private sealed class Recorder
        {
            public int BandCalls;
            public bool BandPaged;
            public BandItem[] BandItems = Array.Empty<BandItem>();
            public int StatusCalls;
            public string StatusText = string.Empty;
            public bool IndicatorForward;
            public readonly List<string> CardNames = new List<string>();
            public readonly Dictionary<string, Button> CardButtons = new Dictionary<string, Button>();
            public string? Marked;
        }

        private static ProfilesListScreen MakeScreen(Recorder rec, IReadOnlyList<string> titles, List<Button> buttons)
        {
            return new ProfilesListScreen(
                new Grid(),
                new List<FrameworkElement?>(),
                new List<Button>(),
                _ => { },
                (paged, items) => { rec.BandCalls++; rec.BandPaged = paged; rec.BandItems = items; },
                (forward, _, _, _) => rec.IndicatorForward = forward,
                text => { rec.StatusCalls++; rec.StatusText = text; },
                () => titles,
                () => buttons,
                rec.CardNames,
                rec.CardButtons,
                value => rec.Marked = value);
        }

        private static ProfileStoreState TwoProfiles()
        {
            return Profiles(2);
        }

        private static ProfileStoreState Profiles(int count)
        {
            var profiles = new List<UserProfile>();
            for (var i = 0; i < count; i++)
            {
                profiles.Add(UserProfile.Create("Игрок " + i.ToString(CultureInfo.InvariantCulture), "#7FD3FF",
                    new DateTime(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc).AddMinutes(i)));
            }

            return new ProfileStoreState(profiles, count > 0 ? profiles[0].Id : null);
        }

        /// <summary>Страница 0: карточки игроков в порядке, текущий отмечен, «Новый профиль»
        /// последней кнопкой, строка состояния считает игроков.</summary>
        [Fact]
        public void Rebuild_FillsCardsAndMarksCurrent()
        {
            StaRunner.Run(() =>
            {
                var rec = new Recorder();
                var page = MakeScreen(rec, Array.Empty<string>(), new List<Button>()).Rebuild(TwoProfiles(), 0, 5);
                Assert.Equal(0, page);
                Assert.Equal(new[] { "Игрок 0", "Игрок 1" }, rec.CardNames);
                Assert.Equal("Игрок 0", rec.Marked);
                Assert.False(rec.BandPaged);
                Assert.Equal(3, rec.BandItems.Length);
                Assert.Equal("Новый профиль", rec.BandItems[2].Text);
                Assert.Equal(Targets.ProfileNew, rec.BandItems[2].Target);
                Assert.Equal("Игроков 2 · текущий: Игрок 0", rec.StatusText);
                Assert.False(rec.IndicatorForward);
            });
        }

        /// <summary>«Новый профиль» стоит только на последней странице.</summary>
        [Fact]
        public void Rebuild_AddsNewProfileOnlyOnLastPage()
        {
            StaRunner.Run(() =>
            {
                var state = TwoProfiles();
                var first = new Recorder();
                MakeScreen(first, Array.Empty<string>(), new List<Button>()).Rebuild(state, 0, 2);
                Assert.Equal(2, first.BandItems.Length); // страница 0: только карточки игроков
                var last = new Recorder();
                var page = MakeScreen(last, Array.Empty<string>(), new List<Button>()).Rebuild(state, 1, 2);
                Assert.Equal(1, page);
                Assert.Single(last.BandItems);
                Assert.Equal("Новый профиль", last.BandItems[0].Text);
                Assert.Equal(Targets.ProfileNew, last.BandItems[0].Target);
            });
        }

        /// <summary>Страница за концом списка зажимается на последнюю.</summary>
        [Fact]
        public void Rebuild_ClampsPageBeyondEnd()
        {
            StaRunner.Run(() =>
            {
                var rec = new Recorder();
                var page = MakeScreen(rec, Array.Empty<string>(), new List<Button>()).Rebuild(TwoProfiles(), 5, 2);
                Assert.Equal(1, page);
                Assert.Single(rec.BandItems); // последняя страница: «Новый профиль»
            });
        }

        /// <summary>Число страниц: карточки игроков и «Новый профиль» последняя — страницами по пять.</summary>
        [Fact]
        public void CountPages_Formula()
        {
            StaRunner.Run(() =>
            {
                var screen = MakeScreen(new Recorder(), Array.Empty<string>(), new List<Button>());
                Assert.Equal(1, screen.CountPages(Profiles(4), 5));
                Assert.Equal(2, screen.CountPages(Profiles(5), 5));
                Assert.Equal(2, screen.CountPages(Profiles(9), 5));
                Assert.Equal(3, screen.CountPages(Profiles(10), 5));
            });
        }

        /// <summary>Шаг за границей списка не перестраивает экран.</summary>
        [Fact]
        public void Turn_OutOfBoundsKeepsPage()
        {
            StaRunner.Run(() =>
            {
                var rec = new Recorder();
                var screen = MakeScreen(rec, Array.Empty<string>(), new List<Button>());
                Assert.Equal(1, screen.Turn(TwoProfiles(), 1, 1, 2));
                Assert.Equal(0, screen.Turn(TwoProfiles(), 0, -1, 2));
                Assert.Equal(0, rec.StatusCalls); // перестройки не было
            });
        }

        /// <summary>Шаг внутри списка перестраивает экран.</summary>
        [Fact]
        public void Turn_WithinBoundsRebuilds()
        {
            StaRunner.Run(() =>
            {
                var rec = new Recorder();
                var screen = MakeScreen(rec, Array.Empty<string>(), new List<Button>());
                Assert.Equal(1, screen.Turn(TwoProfiles(), 0, 1, 2));
                Assert.Equal(1, rec.StatusCalls);
                Assert.Equal("Игроков 2 · текущий: Игрок 0", rec.StatusText);
            });
        }

        /// <summary>Кнопки-карточки ставятся по совпадению надписей полосы с именами карточек.</summary>
        [Fact]
        public void Rebuild_MapsCardButtonsByBandTitles()
        {
            StaRunner.Run(() =>
            {
                var rec = new Recorder();
                var first = new Button();
                var second = new Button();
                var screen = MakeScreen(rec, new[] { "Игрок 0", "Игрок 1" }, new List<Button> { first, second });
                screen.Rebuild(TwoProfiles(), 0, 5);
                Assert.Same(first, rec.CardButtons["Игрок 0"]);
                Assert.Same(second, rec.CardButtons["Игрок 1"]);
            });
        }
    }
}
