using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Плашка профиля в шапке без окна (T111f8sl12, S67, T68; T107c): duo-имена,
    /// приглашение без профиля, монограмма с кистью цвета профиля и имя. Окно не создаётся,
    /// WPF-элементы — в STA-потоке (StaRunner).</summary>
    public class ProfilePlateContentTests
    {
        [Fact]
        public void DuoOn_ReturnsDuoTextPlate()
        {
            StaRunner.Run(() =>
            {
                var plate = ProfilePlateContent.Build(true, "Аня и Михаил", null, _ => Brushes.Gray);

                var text = Assert.IsType<TextBlock>(plate.Content);
                Assert.Equal("Аня и Михаил", text.Text);
                Assert.Equal("Аня и Михаил", plate.Text);
            });
        }

        [Fact]
        public void NoProfile_ReturnsPickPrompt()
        {
            StaRunner.Run(() =>
            {
                var plate = ProfilePlateContent.Build(false, string.Empty, null, _ => Brushes.Gray);

                var text = Assert.IsType<TextBlock>(plate.Content);
                Assert.Equal("Выбрать профиль", text.Text);
                Assert.Equal("Выбрать профиль", plate.Text);
            });
        }

        [Fact]
        public void CurrentProfile_ReturnsMonogramAndName()
        {
            StaRunner.Run(() =>
            {
                Brush? circleBrush = null;
                var profile = UserProfile.Create("Михаил", "#102030", DateTime.UtcNow);

                var plate = ProfilePlateContent.Build(false, string.Empty, profile, hex =>
                {
                    circleBrush = new SolidColorBrush(Colors.Red);
                    return circleBrush;
                });

                Assert.Equal("Михаил", plate.Text);
                var stack = Assert.IsType<StackPanel>(plate.Content);
                Assert.Equal(2, stack.Children.Count);
                var circle = Assert.IsType<Border>(stack.Children[0]);
                Assert.Equal(26.0, circle.Width, 5);
                Assert.Equal(26.0, circle.Height, 5);
                Assert.Equal(new CornerRadius(13), circle.CornerRadius);
                Assert.True(ReferenceEquals(circleBrush, circle.Background), "круг монограммы покрашен кистью colorBrush");
                var name = Assert.IsType<TextBlock>(stack.Children[1]);
                Assert.Equal("Михаил", name.Text);
            });
        }

        [Fact]
        public void Monogram_UsesFirstLetter_OrQuestionForEmptyName()
        {
            StaRunner.Run(() =>
            {
                var anna = UserProfile.Create("Анна", "#102030", DateTime.UtcNow);
                var plate = ProfilePlateContent.Build(false, string.Empty, anna, _ => Brushes.Gray);
                var circle = Assert.IsType<Border>(((StackPanel)plate.Content).Children[0]);
                Assert.Equal("А", Assert.IsType<TextBlock>(circle.Child).Text);

                var empty = UserProfile.Create(string.Empty, "#102030", DateTime.UtcNow);
                var emptyPlate = ProfilePlateContent.Build(false, string.Empty, empty, _ => Brushes.Gray);
                var emptyCircle = Assert.IsType<Border>(((StackPanel)emptyPlate.Content).Children[0]);
                Assert.Equal("?", Assert.IsType<TextBlock>(emptyCircle.Child).Text);
            });
        }
    }
}
