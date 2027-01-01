// ProfileContentBuilder.cs — построение содержания экранов профилей («Профиль», карточка
// игрока, содержание «Изменить», строки-карточки списков) (T111f8pr3, правило размеров
// файлов): вынесено из PreGameChrome.Profiles.cs слово в слово; чужие поля и операции окна
// тип получает поверхностью IProfileContentHost, которую PreGameChrome реализует явно
// (образец IPreGameCardHost, T111f8pgc1).

using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Поверхность окна для построения содержания экранов профилей (T111f8pr3): поле
    /// содержания, ряды целей и подпись ряда, выбранный игрок и состояние профилей, сводка
    /// профиля в строке состояния, строка состояния и полоса, высота раскладки, поле имени
    /// редактора и кисть цвета. PreGameChrome реализует её явно; сужается с шагами дробления.</summary>
    internal interface IProfileContentHost
    {
        /// <summary>Поле содержания под рамкой (S147, T110y2): карточка игрока и колонки экранов.</summary>
        Panel ContentPanel { get; }
        /// <summary>Элементы ряда содержания в порядке слотов (кнопки, подпись-не-цель, пустые слоты — null).</summary>
        List<FrameworkElement?> ContentRowElements { get; }
        /// <summary>Ряд целей над карточкой (S145, T110y2): кнопки «Один», «Вдвоём», «‹»/«›».</summary>
        List<Button> ContentRowButtons { get; }
        /// <summary>Подпись ряда «Исполнение N из M» (S145): не цель жеста; перестройки сбрасывают её.</summary>
        TextBlock? ContentRowLabel { set; }
        /// <summary>Выбранный игрок экранов профилей (S147, T109ld); null — не выбран.</summary>
        string? SelectedProfileId { get; }
        /// <summary>Хранилище профилей из последнего SetProfiles (S67, T71).</summary>
        ProfileStoreState ProfileState { get; }
        /// <summary>Сводка игрока в строке состояния «Профиля» (S147): пишет RebuildProfile.</summary>
        string ProfileStatusText { get; set; }
        /// <summary>Строка состояния рамки (T110y1b): подсказка жестов.</summary>
        void SetStatusLine(string text);
        /// <summary>Полоса окна (T110y1): перестройка целями или скрытие.</summary>
        void SetBand(bool paged, params BandItem[] items);
        /// <summary>Высота раскладки (T110y2): метрики текстов карточек и колонок.</summary>
        double LayoutHeight { get; }
        /// <summary>Поле имени в панели правки; доступность «Сохранить» ведётся по его тексту (S67, T71).</summary>
        TextBox? EditorNameField { get; }
        /// <summary>Кисть цвета профиля из строки «#7FD3FF» (S67, T68) — помощник класса.</summary>
        Brush ColorBrush(string colorHex);
    }

    /// <summary>
    /// Построение содержания экранов профилей (T111f8pr3): экран «Профиль», карточка игрока,
    /// содержание «Изменить», строки-карточки списков (specs/player/pre-game.md).
    /// Код перенесён из PreGameChrome.Profiles.cs без изменений.
    /// </summary>
    internal sealed class ProfileContentBuilder
    {
        private readonly IProfileContentHost host;
        /// <summary>Карточка игрока «Профиля» в поле содержания (S147, T110y2): строит
        /// BuildProfileCard.</summary>
        private Border? profileCard;

        public ProfileContentBuilder(IProfileContentHost host)
        {
            this.host = host;
        }

        /// <summary>Экран «Профиль» (S147, T109ld; рамка редакции 3, T110y2): полоса из шести
        /// «Танцевать», «Изменить», «Удалить», «История», «Что потренировать», «Мерки»; сводка
        /// игрока — карточкой в поле содержания. Игрок не выбран — целей нет, строка подсказки
        /// зовёт выбрать.</summary>
        public void RebuildProfile()
        {
            host.ContentPanel.Children.Clear();
            host.ContentRowElements.Clear();
            host.ContentRowButtons.Clear();
            host.ContentRowLabel = null;
            var selected = host.SelectedProfileId == null ? null : ProfileById(host.SelectedProfileId);
            if (selected == null)
            {
                host.ProfileStatusText = "Выберите профиль или создайте новый";
                host.SetStatusLine(host.ProfileStatusText);
                host.SetBand(false);
                return;
            }

            var profile = selected;
            // Полоса «Профиля» с командами (T111f5d2f): мышь и жест ведёт таблица переходов
            // по объявленным целям, своих обработчиков нет — иначе действие выполнилось бы
            // дважды; ввидовые переходы показывает зарегистрированное действие окна
            // («Изменить» и «Удалить» ставят состояние редактора и подтверждения).
            host.SetBand(false,
                new BandItem(CommandLabels.Dance, CommandKind.Press, Targets.ProfileSelect(profile.Id), selected: true),
                new BandItem("Изменить", CommandKind.Press, Targets.ProfileEdit),
                new BandItem("Удалить", CommandKind.Press, Targets.ProfileDeleteScreen),
                new BandItem("История", CommandKind.Press, Targets.ProfileHistory),
                new BandItem("Что потренировать", CommandKind.Press, Targets.ProfileNextUp),
                new BandItem("Мерки", CommandKind.Press, Targets.ProfileMeasures));
            host.ProfileStatusText = profile.Name + " · " + ProfileTexts.MeasuresText(profile); // сводка игрока (S147)
            host.SetStatusLine(string.Empty); // строка подсказки остаётся для подсказки жестов
            BuildProfileCard(profile); // сводка — карточкой в поле содержания (S147, T110y2)
        }
        /// <summary>Карточка игрока «Профиля» в поле содержания (S147, T110y2): имя с цветом
        /// и сводка мерок; не цель жеста.</summary>
        private void BuildProfileCard(UserProfile profile)
        {
            if (profileCard != null)
            {
                host.ContentPanel.Children.Remove(profileCard);
                profileCard = null;
            }

            var height = host.LayoutHeight;
            var column = new StackPanel { Orientation = Orientation.Vertical };
            var name = GameStyle.MakeText(profile.Name, 0.032 * height, host.ColorBrush(profile.ColorHex), semiBold: true);
            name.TextAlignment = TextAlignment.Center;
            column.Children.Add(name);
            var summary = GameStyle.MakeText(ProfileTexts.MeasuresText(profile), 0.023 * height, GameStyle.Solid(GameStyle.DimColor));
            summary.Margin = new Thickness(0, 0.012 * height, 0, 0);
            summary.TextAlignment = TextAlignment.Center;
            summary.TextWrapping = TextWrapping.Wrap;
            column.Children.Add(summary);
            profileCard = GameStyle.MakePlate();
            profileCard.Padding = new Thickness(24);
            profileCard.HorizontalAlignment = HorizontalAlignment.Center;
            profileCard.VerticalAlignment = VerticalAlignment.Center;
            profileCard.Child = column;
            host.ContentPanel.Children.Add(profileCard);
        }
        /// <summary>Профиль по идентификатору из текущего состояния или null (S67, T71).</summary>
        public UserProfile? ProfileById(string id)
        {
            foreach (var profile in host.ProfileState.Profiles)
            {
                if (profile.Id == id)
                {
                    return profile;
                }
            }

            return null;
        }
        /// <summary>Строка-карточка списка (S147, T109ld; T110y3a): текст меньшим шрифтом
        /// с переносом. Геометрию слота ряда ставит PlaceCardsRow.</summary>
        public Button MakeRowCard(string text, string tooltip)
        {
            var button = TargetButtons.MakeTemplatedButton(10.0, new Thickness(10), true);
            button.HorizontalAlignment = HorizontalAlignment.Stretch;
            button.VerticalAlignment = VerticalAlignment.Stretch;
            button.ToolTip = tooltip + ": " + text;
            var label = GameStyle.MakeText(text, 15, GameStyle.Solid(GameStyle.TextColor));
            label.TextWrapping = TextWrapping.Wrap;
            label.TextAlignment = TextAlignment.Left;
            label.VerticalAlignment = VerticalAlignment.Center;
            button.Content = label;
            return button;
        }
        /// <summary>Строка-карточка с командой (T111f5d2f, T111f5d2z1): мышь и жест ведёт
        /// таблица переходов по объявленной цели, своего обработчика нет — иначе действие
        /// выполнилось бы дважды. История и строки рекомендаций.</summary>
        public Button MakeRowCard(string text, string tooltip, string target)
        {
            var button = MakeRowCard(text, tooltip);
            FlowDecl.SetKind(button, CommandKind.Press);
            FlowDecl.SetTarget(button, target);
            return button;
        }
        /// <summary>Содержание «Изменить» (S147, T110y2): поле имени (мышь и клавиатура) и
        /// строка мерок профиля — в поле содержания, вне целей жеста.</summary>
        public void BuildEditorContent(UserProfile? profile)
        {
            if (host.EditorNameField == null)
            {
                return;
            }

            var height = host.LayoutHeight;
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
            if (VisualTreeHelper.GetParent(host.EditorNameField) is Panel oldPanel)
            {
                oldPanel.Children.Remove(host.EditorNameField);
            }
            else if (VisualTreeHelper.GetParent(host.EditorNameField) is Border oldBorder)
            {
                oldBorder.Child = null;
            }
            else if (VisualTreeHelper.GetParent(host.EditorNameField) is ContentControl oldContent)
            {
                oldContent.Content = null;
            }
            host.EditorNameField.MinWidth = 0.6 * height;
            host.EditorNameField.HorizontalAlignment = HorizontalAlignment.Stretch;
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
                Child = host.EditorNameField, // переезжает из строки состояния в поле содержания (T110y2)
            };
            column.Children.Add(field);
            var measuresText = profile == null ? "Мерок появятся после входа" : ProfileTexts.MeasuresText(profile);
            var measures = GameStyle.MakeText(measuresText, 0.023 * height, GameStyle.Solid(GameStyle.DimColor));
            measures.Margin = new Thickness(0, 0.012 * height, 0, 0);
            measures.TextWrapping = TextWrapping.Wrap;
            column.Children.Add(measures);
            host.ContentPanel.Children.Add(column);
        }
    }
}
