// PlayerCardFactory.cs — карточка игрока «Кто играет»: содержимое карточки, круг аватара,
// кисть цвета профиля из HEX-строки. Вынесено из PreGameChrome.Profiles.cs (T111f8sl21,
// правило размеров файлов): код перенесён слово в слово, поведение не меняется.

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>
    /// Аватар и содержимое карточки игрока в списке «Кто играет» (S147, T109ld; T110y2) и кисть
    /// цвета профиля (S67, T68). Вынесено из PreGameChrome.Profiles.cs без изменения кода
    /// (T111f8sl21).
    /// </summary>
    internal static class PlayerCardFactory
    {
        /// <summary>Содержимое карточки игрока (S147, T109ld): круг аватара, имя и «заходил …»
        /// по времени Москвы; имя текущего игрока акцентом. С отступом внутри карточки (T109lm);
        /// при нехватке ширины текст усекается многоточием, а не вылезает.</summary>
        internal static FrameworkElement PlayerCardContent(UserProfile profile, bool isCurrent)
        {
            var row = new Grid
            {
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Stretch,
            };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var avatar = MakeAvatar(profile, 44);
            Grid.SetColumn(avatar, 0);
            row.Children.Add(avatar);
            var column = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(12, 0, 0, 0) };
            var name = GameStyle.MakeText(profile.Name, 18, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
            name.TextAlignment = TextAlignment.Left;
            name.TextTrimming = TextTrimming.CharacterEllipsis; // нехватка ширины: усечение, не вылезание (T109lm)
            column.Children.Add(name);
            if (isCurrent)
            {
                name.Foreground = GameStyle.Solid(GameStyle.AccentTextColor); // имя читается на акценте
            }

            var used = GameStyle.MakeText("заходил " + ProfileTexts.FormatLastUsed(profile.LastUsedUtc), 13,
                GameStyle.Solid(isCurrent ? GameStyle.AccentTextColor : GameStyle.DimColor)); // тёмный текст на светлой заливке (ux-profiles, замечание 3, T112z-e3-b)
            used.Margin = new Thickness(0, 2, 0, 0);
            used.TextTrimming = TextTrimming.CharacterEllipsis;
            column.Children.Add(used);
            Grid.SetColumn(column, 1);
            row.Children.Add(column);
            return row;
        }
        /// <summary>Круг аватара профиля с первой буквой имени (S67, T71).</summary>
        internal static FrameworkElement MakeAvatar(UserProfile profile, double size)
        {
            var circle = new Border
            {
                Width = size,
                Height = size,
                CornerRadius = new CornerRadius(size / 2),
                Background = ColorBrush(profile.ColorHex),
            };
            var letter = GameStyle.MakeText(
                profile.Name.Length > 0 ? profile.Name.Substring(0, 1) : "?",
                16,
                GameStyle.Solid(GameStyle.AccentTextColor));
            letter.HorizontalAlignment = HorizontalAlignment.Center;
            letter.VerticalAlignment = VerticalAlignment.Center;
            circle.Child = letter;
            return circle;
        }
        /// <summary>Кисть цвета профиля из строки «#7FD3FF» (S67, T68).</summary>
        internal static Brush ColorBrush(string colorHex)
        {
            return GameStyle.Solid((Color)ColorConverter.ConvertFromString(colorHex));
        }
    }
}
