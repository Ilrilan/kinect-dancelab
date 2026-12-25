// T111f8pr1: проверка вынесенного экрана «Удалить» (ProfileDeleteView) без окна:
// полоса с кнопками «Удалить» и «Отмена», текст подтверждения в поле содержания,
// подтверждение зовёт событие удаления профиля с идентификатором, отмена возвращает
// на «Профиль» без события. Поток STA (StaRunner), как в MeasuresScreenTests.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Экран «Удалить» (T111f8pr1): полоса подтверждения, текст в поле
    /// содержания, действия «Удалить» и «Отмена».</summary>
    public class ProfileDeleteViewTests
    {
        /// <summary>Запись вызовов рамки и делегатов класса.</summary>
        private sealed class Recorder
        {
            public BandItem[] BandItems = Array.Empty<BandItem>();
            public readonly List<PreGameScreen> Shown = new List<PreGameScreen>();
            public string? DeletedId;
        }

        private static UserProfile OneProfile()
        {
            return UserProfile.Create("Аня", "#7FD3FF",
                new DateTime(2026, 12, 15, 10, 40, 0, DateTimeKind.Utc));
        }

        private static ProfileDeleteView Make(
            ProfileStoreState state,
            string? deleteProfileId,
            Recorder rec,
            out Grid contentPanel,
            out List<Button> bandButtons)
        {
            var buttons = new List<Button>();
            bandButtons = buttons;
            var panel = new Grid();
            contentPanel = panel;
            var screen = new ProfileDeleteView(
                panel,
                new List<FrameworkElement?>(),
                new List<Button>(),
                _ => { },
                (_, items) =>
                {
                    rec.BandItems = items;
                    buttons.Clear();
                    foreach (var item in items)
                    {
                        buttons.Add(new Button { Content = new TextBlock { Text = item.Text } });
                    }
                },
                () => buttons,
                () => 780.0,
                id => state.Profiles.FirstOrDefault(p => p.Id == id),
                target => rec.Shown.Add(target),
                id => rec.DeletedId = id);
            screen.deleteProfileId = deleteProfileId;
            return screen;
        }

        /// <summary>Экран «Удалить»: полоса из двух «Удалить», «Отмена» с целями таблицы,
        /// текст подтверждения с именем профиля в поле содержания (S147, T110y2).</summary>
        [Fact]
        public void RebuildDelete_BuildsBandAndConfirmationText()
        {
            StaRunner.Run(() =>
            {
                var profile = OneProfile();
                var state = new ProfileStoreState(new[] { profile }, profile.Id);
                var rec = new Recorder();
                var screen = Make(state, profile.Id, rec, out var contentPanel, out var bandButtons);
                screen.RebuildProfileDelete();
                Assert.Equal(2, rec.BandItems.Length);
                Assert.Equal("Удалить", rec.BandItems[0].Text);
                Assert.Equal(Targets.ProfileDelete, rec.BandItems[0].Target);
                Assert.Equal("Отмена", rec.BandItems[1].Text);
                Assert.Equal(Targets.ProfileDeleteCancel, rec.BandItems[1].Target);
                var text = Assert.IsType<TextBlock>(Assert.Single(contentPanel.Children));
                Assert.StartsWith("Удалить профиль Аня?", text.Text);
                Assert.Equal(2, bandButtons.Count);
            });
        }

        /// <summary>«Удалить» зовёт событие удаления профиля с идентификатором, сбрасывает
        /// выбор и ведёт на список «Кто играет» (trial-history, S4).</summary>
        [Fact]
        public void ConfirmDelete_InvokesDeletedWithId()
        {
            StaRunner.Run(() =>
            {
                var profile = OneProfile();
                var state = new ProfileStoreState(new[] { profile }, profile.Id);
                var rec = new Recorder();
                var screen = Make(state, profile.Id, rec, out _, out _);
                screen.ConfirmProfileDelete();
                Assert.Equal(profile.Id, rec.DeletedId);
                Assert.Null(screen.deleteProfileId);
                Assert.Equal(new[] { PreGameScreen.Profiles }, rec.Shown);
            });
        }

        /// <summary>«Отмена» сбрасывает выбор и ведёт на «Профиль» без события удаления
        /// (S147, T109ld).</summary>
        [Fact]
        public void CancelDelete_ReturnsToProfileWithoutEvent()
        {
            StaRunner.Run(() =>
            {
                var profile = OneProfile();
                var state = new ProfileStoreState(new[] { profile }, profile.Id);
                var rec = new Recorder();
                var screen = Make(state, profile.Id, rec, out _, out _);
                screen.CancelProfileDelete();
                Assert.Null(rec.DeletedId);
                Assert.Null(screen.deleteProfileId);
                Assert.Equal(new[] { PreGameScreen.Profile }, rec.Shown);
            });
        }
    }
}
