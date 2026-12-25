// ProfilePlateContent.cs — содержимое и подпись плашки профиля в шапке PreGameChrome:
// duo-режим («Аня и Михаил»), приглашение выбрать профиль, монограмма и имя текущего профиля
// (S67, T68; T107c, specs/player/trial-pre-game.md). Вынесено из PreGameChrome.Header.cs
// (T111f8sl12): чистый перенос кода без изменения поведения.

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Profiles;

namespace PlayerTrial
{
    /// <summary>
    /// Содержимое плашки профиля в шапке PreGameChrome (S67, T68; T107c): при duo — имена обоих
    /// игроков, иначе имя текущего профиля или приглашение выбрать. Вынесено из
    /// PreGameChrome.Header.cs (T111f8sl12) без изменения поведения.
    /// </summary>
    internal static class ProfilePlateContent
    {
        /// <summary>Содержимое и подпись плашки профиля: duo-текст, приглашение или монограмма
        /// с именем; colorBrush отдаёт кисть по HEX-цвету профиля (ColorBrush PreGameChrome).</summary>
        public static (object Content, string Text) Build(bool duoOn, string duoText, UserProfile? current, Func<string, Brush> colorBrush)
        {
            if (duoOn)
            {
                return (GameStyle.MakeText(duoText, 15, GameStyle.Solid(GameStyle.TextColor)), duoText);
            }

            if (current == null)
            {
                return (GameStyle.MakeText("Выбрать профиль", 15, GameStyle.Solid(GameStyle.DimColor)), "Выбрать профиль");
            }

            var circle = new Border
            {
                Width = 26,
                Height = 26,
                CornerRadius = new CornerRadius(13),
                Background = colorBrush(current.ColorHex),
            };
            var letter = GameStyle.MakeText(
                    current.Name.Length > 0 ? current.Name.Substring(0, 1) : "?",
                    13,
                    GameStyle.Solid(GameStyle.AccentTextColor));
            letter.HorizontalAlignment = HorizontalAlignment.Center;
            letter.VerticalAlignment = VerticalAlignment.Center;
            circle.Child = letter;

            var plate = new StackPanel { Orientation = Orientation.Horizontal };
            plate.Children.Add(circle);
            var name = GameStyle.MakeText(current.Name, 15, GameStyle.Solid(GameStyle.TextColor));
            name.Margin = new Thickness(8, 0, 0, 0);
            name.VerticalAlignment = VerticalAlignment.Center;
            plate.Children.Add(name);
            return (plate, current.Name);
        }
    }
}
