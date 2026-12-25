// RecordInfoCard.cs — карточка сведений записи в поле содержания и её геометрия:
// название, сложность, число камер, исполнение и ракурс; верх при ряде целей или низ поля.
// Вынесено из PreGameChrome.Card.cs (T111f8sl26): код перенесён слово в слово; состояние
// класса (высота площади, счёт ряда, верх поля содержания) пришло параметрами метода.

using System;
using System.Windows;
using System.Windows.Controls;

namespace DanceLab.Player
{
    /// <summary>
    /// Карточка сведений записи (S145, T110y2) и её геометрия (правка первого контура
    /// T110y3f). Код перенесён из PreGameChrome.Card.cs без изменений (T111f8sl26).
    /// </summary>
    internal static class RecordInfoCard
    {
        /// <summary>Карточка записи в поле содержания (S145, T110y2): название, сложность по
        /// показателям, число камер, выбранное исполнение (акцентом) и ракурс — те же сведения,
        /// что прежде читала строка состояния. Не цель жеста; стоит под рядом целей.</summary>
        internal static Border Card(RecordEntry entry, string title, string difficulty, string cameraText, string takeText, double height)
        {
            var cameras = entry.VideoCameras().Count;
            var column = new StackPanel { Orientation = Orientation.Vertical };
            var heading = GameStyle.MakeText(title, 0.032 * height, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
            heading.TextAlignment = TextAlignment.Center;
            heading.TextWrapping = TextWrapping.Wrap;
            column.Children.Add(heading);
            var line = GameStyle.MakeText(
                entry.GenreName + " · " + difficulty + " · Камер: "
                + cameras.ToString(System.Globalization.CultureInfo.InvariantCulture)
                + " · " + cameraText,
                0.023 * height, GameStyle.Solid(GameStyle.DimColor));
            line.Margin = new Thickness(0, 0.012 * height, 0, 0);
            line.TextAlignment = TextAlignment.Center;
            line.TextWrapping = TextWrapping.Wrap;
            column.Children.Add(line);
            if (takeText.Length > 0)
            {
                var take = GameStyle.MakeText("Исполнение: " + takeText, 0.023 * height, GameStyle.Solid(GameStyle.AccentColor));
                take.Margin = new Thickness(0, 0.008 * height, 0, 0);
                take.TextAlignment = TextAlignment.Center;
                take.TextWrapping = TextWrapping.Wrap;
                column.Children.Add(take);
            }

            var card = GameStyle.MakePlate();
            card.Padding = new Thickness(24);
            card.HorizontalAlignment = HorizontalAlignment.Center;
            card.MaxWidth = 1.02 * height; // не шире 0,62 отношения площади к высоте
            card.Child = column;
            return card;
        }
        /// <summary>Геометрия карточки записи (S145, правка первого контура T110y3f): при ряде
        /// целей карточка стоит с верхом 0,518 H в координатах площади — отступ считается от
        /// фактического верха поля содержания, а не от доли 0,154 H, и пересчитывается при
        /// смене размера окна (прежде отступ 0,364 H ставился один раз при построении и после
        /// смены размера низ карточки обрезался краем поля, снимки record-card). Зазор от ряда
        /// (низ кнопок 0,502 H) не меньше 0,016 H. Без ряда карточка внизу поля, как раньше.</summary>
        internal static void UpdateGeometry(Border? recordCard, double height, int contentRowCount, double contentFieldTop)
        {
            if (recordCard == null)
            {
                return;
            }

            if (contentRowCount > 0)
            {
                recordCard.VerticalAlignment = VerticalAlignment.Top;
                recordCard.Margin = new Thickness(0, Math.Max(0.0, 0.518 * height - contentFieldTop), 0, 0);
            }
            else
            {
                // ряда нет (одно исполнение, не duo): карточка внизу поля содержания, как раньше
                recordCard.VerticalAlignment = VerticalAlignment.Bottom;
                recordCard.Margin = new Thickness(0, 0, 0, 0.03 * height);
            }
        }
    }
}
