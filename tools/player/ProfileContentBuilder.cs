// ProfileContentBuilder.cs — построение содержания экранов профилей («Профиль», карточка
// игрока, содержание «Изменить», строки-карточки списков) (T111f8pr3, правило размеров
// файлов): вынесено из PreGameChrome.Profiles.cs слово в слово; чужие поля и операции окна
// тип получает поверхностью IProfileContentHost, которую PreGameChrome реализует явно
// (образец IPreGameCardHost, T111f8pgc1).

using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Поверхность окна для построения содержания экранов профилей (T111f8pr3; T112s-c6h):
    /// операции очистки и показа карточки игрока и редактора имени, выбранный игрок и состояние
    /// профилей, сводка профиля в строке состояния, строка состояния и полоса. Элементы окна
    /// остаются у PreGameChrome, который реализует поверхность явно.</summary>
    internal interface IProfileContentHost
    {
        /// <summary>Очистка поля содержания, элементов и кнопок ряда содержания и подписи ряда.</summary>
        void ClearContent();
        /// <summary>Показать карточку игрока в поле содержания (S147, T110y2; T112s-c6h).</summary>
        void ShowProfileCard(string name, string colorHex, string summary);
        /// <summary>Показать редактор имени и строку мерок в поле содержания (S147, T110y2; T112s-c6h).</summary>
        void ShowNameEditor(string measuresText);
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
    }

    /// <summary>
    /// Построение содержания экранов профилей (T111f8pr3): экран «Профиль», карточка игрока,
    /// содержание «Изменить», строки-карточки списков (specs/player/pre-game.md).
    /// Сборка элементов карточки и редактора живёт у окна (PreGameChrome.ProfileContent.cs, T112s-c6h).
    /// </summary>
    internal sealed class ProfileContentBuilder
    {
        private readonly IProfileContentHost host;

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
            host.ClearContent();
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
            var summary = ProfileTexts.MeasuresText(profile);
            host.ProfileStatusText = profile.Name + " · " + summary; // сводка игрока (S147)
            host.SetStatusLine(string.Empty); // строка подсказки остаётся для подсказки жестов
            host.ShowProfileCard(profile.Name, profile.ColorHex, summary); // сводка — карточкой в поле содержания (S147, T110y2)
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
        /// <summary>Содержание «Изменить» (S147, T110y2): передаёт текст мерок окну — сборку
        /// поля имени и рамки ведёт PreGameChrome.ShowNameEditor (T112s-c6h).</summary>
        public void BuildEditorContent(UserProfile? profile)
        {
            var measuresText = profile == null ? "Мерок появятся после входа" : ProfileTexts.MeasuresText(profile);
            host.ShowNameEditor(measuresText);
        }
    }
}
