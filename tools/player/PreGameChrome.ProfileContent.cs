// PreGameChrome.ProfileContent.cs — операции окна для IProfileContentHost (T112s-c6h):
// сборка карточки игрока и редактора имени переехала сюда из ProfileContentBuilder дословно,
// чтобы типы элементов окна не утекали в интерфейс фичи. Вынесено в отдельный partial-файл
// по правилу размеров файлов (PreGameChrome.Profiles.cs у границы 200 строк кода).

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace DanceLab.Player
{
    internal sealed partial class PreGameChrome
    {
        /// <summary>Карточка игрока «Профиля» в поле содержания (S147, T110y2): строит
        /// ShowProfileCard; переехала из ProfileContentBuilder (T112s-c6h).</summary>
        private Border? profileCard;

        /// <summary>Очистка поля содержания, элементов и кнопок ряда содержания и подписи ряда
        /// (T112s-c6h; порядок прежнего ProfileContentBuilder.RebuildProfile).</summary>
        internal void ClearContent()
        {
            contentPanel.Children.Clear();
            contentRowElements.Clear();
            contentRowButtons.Clear();
            contentRowLabel = null;
        }

        /// <summary>Карточка игрока «Профиля» в поле содержания (S147, T110y2; T112s-c6h):
        /// имя с цветом и сводка мерок; не цель жеста.</summary>
        internal void ShowProfileCard(string name, string colorHex, string summary)
        {
            if (profileCard != null)
            {
                contentPanel.Children.Remove(profileCard);
                profileCard = null;
            }

            var height = LayoutHeight;
            var column = new StackPanel { Orientation = Orientation.Vertical };
            var nameLabel = GameStyle.MakeText(name, 0.032 * height, ColorBrush(colorHex), semiBold: true);
            nameLabel.TextAlignment = TextAlignment.Center;
            column.Children.Add(nameLabel);
            var summaryBlock = GameStyle.MakeText(summary, 0.023 * height, GameStyle.Solid(GameStyle.DimColor));
            summaryBlock.Margin = new Thickness(0, 0.012 * height, 0, 0);
            summaryBlock.TextAlignment = TextAlignment.Center;
            summaryBlock.TextWrapping = TextWrapping.Wrap;
            column.Children.Add(summaryBlock);
            profileCard = GameStyle.MakePlate();
            profileCard.Padding = new Thickness(24);
            profileCard.HorizontalAlignment = HorizontalAlignment.Center;
            profileCard.VerticalAlignment = VerticalAlignment.Center;
            profileCard.Child = column;
            contentPanel.Children.Add(profileCard);
        }

        /// <summary>Содержание «Изменить» (S147, T110y2; T112s-c6h): поле имени (мышь и
        /// клавиатура) и строка мерок профиля — в поле содержания, вне целей жеста.</summary>
        internal void ShowNameEditor(string measuresText)
        {
            if (editorNameField == null)
            {
                return;
            }

            var height = LayoutHeight;
            var column = new StackPanel
            {
                Orientation = Orientation.Vertical,
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center,
                MaxWidth = 1.1 * height,
            };
            // поле имени переезжает из строки состояния прежней рамки в поле содержания: старый
            // логический хозяин отпускает его первым действием — хозяином бывает панель, Border
            // (поле содержания «Изменить») или ContentControl; после первого построения хозяином
            // остаётся Border прошлой колонки, иначе второй вход бросает «уже является логическим
            // дочерним» (S147, T110y2, правка T110y2f)
            if (VisualTreeHelper.GetParent(editorNameField) is Panel oldPanel)
            {
                oldPanel.Children.Remove(editorNameField);
            }
            else if (VisualTreeHelper.GetParent(editorNameField) is Border oldBorder)
            {
                oldBorder.Child = null;
            }
            else if (VisualTreeHelper.GetParent(editorNameField) is ContentControl oldContent)
            {
                oldContent.Content = null;
            }

            editorNameField.MinWidth = 0.6 * height;
            editorNameField.HorizontalAlignment = HorizontalAlignment.Stretch;
            var nameLabel = GameStyle.MakeText("Имя профиля", 0.028 * height, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
            column.Children.Add(nameLabel);
            var field = new Border
            {
                Background = GameStyle.Solid(GameStyle.ButtonColor),
                BorderBrush = GameStyle.Solid(GameStyle.PanelBorder),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(12, 8, 12, 8),
                Margin = new Thickness(0, 0.012 * height, 0, 0),
                Child = editorNameField,
            };
            column.Children.Add(field);
            var measures = GameStyle.MakeText(measuresText, 0.023 * height, GameStyle.Solid(GameStyle.DimColor));
            measures.Margin = new Thickness(0, 0.012 * height, 0, 0);
            measures.TextWrapping = TextWrapping.Wrap;
            column.Children.Add(measures);
            contentPanel.Children.Add(column);
        }
    }
}
