// PlayerCardFactoryTests.cs — проверки карточки игрока «Кто играет» (T111f8sl21): состав
// карточки, имя и «заходил», отметка текущего игрока, аватар. WPF-элементы строятся в StaRunner.

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public sealed class PlayerCardFactoryTests
    {
        private static UserProfile Profile(DateTime? lastUsed = null)
        {
            var created = new DateTime(2026, 1, 1, 9, 0, 0, DateTimeKind.Utc);
            var profile = UserProfile.Create("Маша", "#7FD3FF", created);
            return lastUsed == null ? profile : profile.WithLastUsed(lastUsed.Value);
        }

        [Fact]
        public void CardContent_places_avatar_and_text_column()
        {
            StaRunner.Run(() =>
            {
                var card = Assert.IsType<Grid>(PlayerCardFactory.PlayerCardContent(Profile(), false));
                Assert.Equal(2, card.ColumnDefinitions.Count);
                var avatar = Assert.IsType<Border>(card.Children[0]);
                Assert.Equal(44, avatar.Width);
                Assert.Equal(0, Grid.GetColumn(avatar));
                var column = Assert.IsType<StackPanel>(card.Children[1]);
                Assert.Equal(1, Grid.GetColumn(column));
                Assert.Equal(2, column.Children.Count);
            });
        }

        [Fact]
        public void CardContent_shows_name_trimmed_and_last_used_moscow()
        {
            StaRunner.Run(() =>
            {
                var card = (Grid)PlayerCardFactory.PlayerCardContent(
                    Profile(new DateTime(2026, 1, 15, 10, 0, 0, DateTimeKind.Utc)), false);
                var column = (StackPanel)card.Children[1];
                var name = Assert.IsType<TextBlock>(column.Children[0]);
                Assert.Equal("Маша", name.Text);
                Assert.Equal(TextTrimming.CharacterEllipsis, name.TextTrimming);
                var used = Assert.IsType<TextBlock>(column.Children[1]);
                Assert.Equal("заходил 15.01 13:00", used.Text);
            });
        }

        [Fact]
        public void CardContent_marks_current_player_with_accent_name()
        {
            StaRunner.Run(() =>
            {
                var card = (Grid)PlayerCardFactory.PlayerCardContent(Profile(), true);
                var name = (TextBlock)((StackPanel)card.Children[1]).Children[0];
                var accent = ((SolidColorBrush)GameStyle.Solid(GameStyle.AccentTextColor)).Color;
                Assert.Equal(accent, ((SolidColorBrush)name.Foreground).Color);
            });
        }

        [Fact]
        public void MakeAvatar_shows_first_letter_in_sized_circle()
        {
            StaRunner.Run(() =>
            {
                var avatar = Assert.IsType<Border>(PlayerCardFactory.MakeAvatar(Profile(), 40));
                Assert.Equal(40, avatar.Width);
                Assert.Equal(new CornerRadius(20), avatar.CornerRadius);
                var letter = Assert.IsType<TextBlock>(avatar.Child);
                Assert.Equal("М", letter.Text);
                var empty = Assert.IsType<Border>(
                    PlayerCardFactory.MakeAvatar(UserProfile.Create(string.Empty, "#7FD3FF", DateTime.UtcNow), 40));
                Assert.Equal("?", ((TextBlock)empty.Child).Text);
            });
        }
    }
}
