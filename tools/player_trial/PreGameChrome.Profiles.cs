// PreGameChrome.Profiles.cs — профили: список, карточки, редактор, цвета, удаление, история, следующие, замеры.
// Редактор («Изменить», «Цвета») и экран «Удалить» вынесены в ProfileEditorView и ProfileDeleteView
// (T111f8pr1, правило размеров файлов): здесь переходники, BuildEditorContent и ленивые
// свойства profileEditor/profileDelete.
// Вынесено из PreGameChrome.cs (T111f5d1, specs/player/trial-architecture.md): чистый перенос
// методов, свойств с телами и вложенных типов группы «Profiles» в partial-класс, без изменения кода.
// Экраны «Кто играет», «История», «Что потренировать» и «Мерки» вынесены в типы ProfilesListScreen,
// HistoryScreen, NextUpScreen, MeasuresScreen (T111f8sl25, правило размеров файлов): элементы и
// состояние рамки передаются параметрами конструктора и методов, публичная и внутренняя
// поверхность класса прежние.
// Библиотека профилей (состояние списков, страницы, входы SetProfiles/SetHistory/
// SetRecommendations/SetAdvice, листание и проверки регрессии) вынесена в ProfilesLibrary
// (T111f8pr2): класс держит ленивый экземпляр, переходники с прежними именами, сигнатурами
// и доступностью, а к полям группы, которые ещё читает или пишет класс и листание, — свойства.

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;

namespace PlayerTrial
{
    /// <summary>
    /// Часть класса PreGameChrome: профили: список, карточки, редактор, цвета, удаление, история, следующие, замеры (specs/player/trial-pre-game.md,
    /// specs/player/trial-layout-gesture.md). Код перенесён из PreGameChrome.cs без изменений.
    /// Вид реализует поверхность показа фичи профилей (T111f5b, Features/ProfilesFeature.cs).
    /// </summary>
    internal sealed partial class PreGameChrome : IProfilesView, IHistoryView
    {
        /// <summary>Обновляет плашку профиля и видимый экран профилей (S67, T68, T71; S147, T109ld) —
        /// тело в ProfilesLibrary (T111f8pr2).</summary>
        public void SetProfiles(ProfileStoreState state) => profilesLibrary.SetProfiles(state);
        /// <summary>Принимает историю попыток профиля от окна (trial-history, раздел 6, T103d2a) —
        /// тело в ProfilesLibrary (T111f8pr2).</summary>
        public void SetHistory(IReadOnlyList<TrialAttempt> attempts) => profilesLibrary.SetHistory(attempts);
        /// <summary>Принимает варианты «Что потренировать дальше» от окна (trial-history, раздел 6,
        /// T103d2b) — тело в ProfilesLibrary (T111f8pr2).</summary>
        public void SetRecommendations(IReadOnlyList<Recommendation> picks, IReadOnlyList<DanceRef> catalogRef) => profilesLibrary.SetRecommendations(picks, catalogRef);
        /// <summary>Пояснение под вариантами (trial-history, разделы 5-6, T103d2b) —
        /// тело в ProfilesLibrary (T111f8pr2).</summary>
        public void SetAdvice(string main, string? note) => profilesLibrary.SetAdvice(main, note);
        /// <summary>Показан ли сейчас экран «Что потренировать» с вариантами (S147, T109ld) —
        /// тело в ProfilesLibrary (T111f8pr2).</summary>
        public bool RecommendVisible => profilesLibrary.RecommendVisible;
        /// <summary>Тексты строк-карточек «Что потренировать» последней сборки — живёт в ProfilesLibrary (T111f8pr2).</summary>
        public IReadOnlyList<string> RecommendRowTexts => profilesLibrary.RecommendRowTexts;
        /// <summary>Кнопки-строки «Что потренировать» показанной страницы (S147) — живёт в ProfilesLibrary (T111f8pr2).</summary>
        public IReadOnlyList<Button> NextUpRowButtons => profilesLibrary.NextUpRowButtons;
        /// <summary>Тексты строк-карточек «Истории» показанной страницы (S147) — живёт в ProfilesLibrary (T111f8pr2).</summary>
        public IReadOnlyList<string> HistoryRowTexts => profilesLibrary.HistoryRowTexts;
        /// <summary>Показанная страница «Истории» с нуля (S147; T110y3a) — живёт в ProfilesLibrary (T111f8pr2).</summary>
        public int HistoryPage => profilesLibrary.HistoryPage;
        /// <summary>Кнопки-строки «Истории» показанной страницы (S147) — живёт в ProfilesLibrary (T111f8pr2).</summary>
        public IReadOnlyList<Button> HistoryRowButtons => profilesLibrary.HistoryRowButtons;
        /// <summary>Имена карточек игроков показанной страницы «Кто играет» (S147) — живёт в ProfilesLibrary (T111f8pr2).</summary>
        public IReadOnlyList<string> ProfileCardNames => profilesLibrary.ProfileCardNames;
        /// <summary>Имя отмеченной карточки текущего игрока (S147) — живёт в ProfilesLibrary (T111f8pr2).</summary>
        public string? MarkedProfileCard => profilesLibrary.MarkedProfileCard;
        /// <summary>Сводка игрока в строке состояния «Профиля» (S147) — живёт в ProfilesLibrary (T111f8pr2).</summary>
        public string ProfileStatusText => profilesLibrary.ProfileStatusText;
        /// <summary>Кнопка-карточка игрока с таким именем на «Кто играет» (S147) —
        /// тело в ProfilesLibrary (T111f8pr2).</summary>
        public Button? ProfileCardButton(string name) => profilesLibrary.ProfileCardButton(name);
        /// <summary>Кнопка «Отмена» экрана «Изменить» — для проверок регрессии (trial-duel, раздел 4, T107c3).</summary>
        public FrameworkElement? ProfileCancelButtonElement => profileCancelButton;
        /// <summary>«Новый профиль» на входе и под строкой места входа вдвоём (S63, T72a;
        /// trial-duel, раздел 4, T107c2): экран «Изменить» в режиме создания; «Отмена» и
        /// «‹ Назад» закрывают экраны профилей (окно ведёт на вход), событие наружу не уходит (S67, T71).</summary>
        public void OpenNewProfileScreen()
        {
            OpenProfileEditor(null, PreGameScreen.Profile, closes: true);
            Show(PreGameScreen.ProfileEdit);
        }
        /// <summary>Профильные экраны поддерева (S147, T109ld): «Кто играет», «Профиль», «Изменить»,
        /// «Цвет», «Удалить», «История», «Что потренировать», «Мерки» — тело в ProfilesLibrary (T111f8pr2).</summary>
        public static bool IsProfileScreen(PreGameScreen screen) => ProfilesLibrary.IsProfileScreen(screen);
        /// <summary>Число страниц «Кто играет» (S147, T110y2): карточки игроков и «Новый
        /// профиль» последняя — страницами по пять — тело в ProfilesLibrary (T111f8pr2).</summary>
        private int CountProfilesPages() => profilesLibrary.CountProfilesPages();
        /// <summary>Открывает экран «Изменить» для профиля id; null — режим создания нового профиля
        /// (S67, T71). back — куда ведёт «‹ Назад» и «Отмена» (S147, T109ld): «Профиль» у правки,
        /// «Кто играет» у создания со списка; closes — закрытие экранов профилей (создание со входа).</summary>
        private void OpenProfileEditor(string? id, PreGameScreen back, bool closes)
        {
            editingProfileId = id;
            profileEditor.editBack = back;
            profileEditor.editBackCloses = closes;
            var profile = id == null ? null : ProfileById(id);
            editorName = profile == null ? string.Empty : profile.Name;
            // цвет профиля, если он есть в палитре, иначе первый (S67, T71)
            profileEditor.editorColorIndex = profile != null && Array.IndexOf(ProfilePalette, profile.ColorHex) >= 0
                ? Array.IndexOf(ProfilePalette, profile.ColorHex)
                : 0;
        }
        /// <summary>Шаг редактора для читателя шага таблицы (T111f4, specs/player/
        /// trial-pregame-states.md, «Профили и редактор»): карточка места входа вдвоём —
        /// DuoNew, правка существующего — Edit, создание со входа — New (editBackCloses),
        /// иначе создание из списка — NewFromList.</summary>
        internal string EditorStep()
        {
            if (loginDuoCreateMode)
            {
                return "DuoNew";
            }

            if (editingProfileId != null)
            {
                return "Edit";
            }

            return editBackCloses ? "New" : "NewFromList";
        }
        /// <summary>«Изменить» на «Профиле» (S147, T109ld): правка выбранного игрока, «‹ Назад» на «Профиль».
        /// Для состояний снимков (S57, T109ld).</summary>
        public void OpenProfileEdit()
        {
            OpenProfileEditor(selectedProfileId, PreGameScreen.Profile, closes: false);
            Show(PreGameScreen.ProfileEdit);
        }
        /// <summary>«Новый профиль» списка «Кто играет» как действие таблицы (T111f5d2z1):
        /// прежнее тело кнопки — редактор в режиме создания с возвратом на список.</summary>
        internal void OpenNewProfileFromList()
        {
            OpenProfileEditor(null, PreGameScreen.Profiles, closes: false);
            Show(PreGameScreen.ProfileEdit);
        }
        /// <summary>«Цвет ›» на «Изменить» (S147, T109ld): экран шести пятен палитры. Для состояний снимков.</summary>
        public void OpenProfileColours()
        {
            Show(PreGameScreen.ProfileColours);
        }
        /// <summary>«Удалить» на «Профиле» (S147, T109ld): подтверждение удаления выбранного. Для состояний снимков.</summary>
        public void OpenProfileDelete()
        {
            if (selectedProfileId != null)
            {
                profileDelete.deleteProfileId = selectedProfileId;
            }

            Show(PreGameScreen.ProfileDelete);
        }
        /// <summary>Клик по карточке игрока на «Кто играет» (S147, T109ld): выбор открывает «Профиль» —
        /// тело в ProfilesLibrary (T111f8pr2).</summary>
        internal void SelectProfileRow(string id) => profilesLibrary.SelectProfileRow(id);
        /// <summary>Экран «Кто играет» (S147, T109ld; рамка редакции 3, T110y2): полоса
        /// страницами по пять — карточки игроков (имя и цвет, текущий отмечен) и последней
        /// кнопкой «Новый профиль»; кнопок страниц нет — листание у края (S149); выбор карточки
        /// открывает «Профиль». Тело в ProfilesListScreen (T111f8sl25).</summary>
        private void RebuildProfiles()
        {
            profilesPage = ProfilesList.Rebuild(profileState, profilesPage, ProfilesPerPage);
        }
        /// <summary>Листание страницы «Кто играет» (S147, T109ld): шаг −1 или +1, за границей — ничего —
        /// тело в ProfilesLibrary (T111f8pr2).</summary>
        public void TurnProfilesPage(int step) => profilesLibrary.TurnProfilesPage(step);
        /// <summary>Экран «Профиль» (S147, T109ld; рамка редакции 3, T110y2): полоса из шести
        /// «Танцевать», «Изменить», «Удалить», «История», «Что потренировать», «Мерки»; сводка
        /// игрока — карточкой в поле содержания. Игрок не выбран — целей нет, строка подсказки
        /// зовёт выбрать.</summary>
        private void RebuildProfile()
        {
            contentPanel.Children.Clear();
            contentRowElements.Clear();
            contentRowButtons.Clear();
            contentRowLabel = null;
            var selected = selectedProfileId == null ? null : ProfileById(selectedProfileId);
            if (selected == null)
            {
                profileStatusText = "Выберите профиль или создайте новый";
                SetStatusLine(profileStatusText);
                SetBand(false);
                return;
            }

            var profile = selected;
            // Полоса «Профиля» с командами (T111f5d2f): мышь и жест ведёт таблица переходов
            // по объявленным целям, своих обработчиков нет — иначе действие выполнилось бы
            // дважды; ввидовые переходы показывает зарегистрированное действие окна
            // («Изменить» и «Удалить» ставят состояние редактора и подтверждения).
            SetBand(false,
                new BandItem("Танцевать", CommandKind.Press, Targets.ProfileSelect(profile.Id), selected: true),
                new BandItem("Изменить", CommandKind.Press, Targets.ProfileEdit),
                new BandItem("Удалить", CommandKind.Press, Targets.ProfileDeleteScreen),
                new BandItem("История", CommandKind.Press, Targets.ProfileHistory),
                new BandItem("Что потренировать", CommandKind.Press, Targets.ProfileNextUp),
                new BandItem("Мерки", CommandKind.Press, Targets.ProfileMeasures));
            profileStatusText = profile.Name + " · " + ProfileTexts.MeasuresText(profile); // сводка игрока (S147)
            SetStatusLine(string.Empty); // строка подсказки остаётся для подсказки жестов
            BuildProfileCard(profile); // сводка — карточкой в поле содержания (S147, T110y2)
        }
        /// <summary>Карточка игрока «Профиля» в поле содержания (S147, T110y2): имя с цветом
        /// и сводка мерок; не цель жеста.</summary>
        private void BuildProfileCard(UserProfile profile)
        {
            if (profileCard != null)
            {
                contentPanel.Children.Remove(profileCard);
                profileCard = null;
            }

            var height = LayoutHeight;
            var column = new StackPanel { Orientation = Orientation.Vertical };
            var name = GameStyle.MakeText(profile.Name, 0.032 * height, ColorBrush(profile.ColorHex), semiBold: true);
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
            contentPanel.Children.Add(profileCard);
        }
        /// <summary>Профиль по идентификатору из текущего состояния или null (S67, T71).</summary>
        private UserProfile? ProfileById(string id)
        {
            foreach (var profile in profileState.Profiles)
            {
                if (profile.Id == id)
                {
                    return profile;
                }
            }

            return null;
        }
        /// <summary>Экран «История» (S147, T109ld; рамка редакции 3, T110y3a): полосы нет,
        /// в поле содержания ряд карточек попыток страницами по пять по StripMath.Row(5, W, H,
        /// paged), листание у края (S149) с индикатором на высоте ряда; новые попытки сверху;
        /// строка-карточка — цель жеста и клик мышью, открывает карточку записи попытки.
        /// Тело в HistoryScreen (T111f8sl25).</summary>
        private void RebuildHistory()
        {
            historyPage = HistoryList.Rebuild(history, historyPage, ListRowsPerPage);
        }
        /// <summary>Листание страницы «Истории» (S147, T109ld): шаг −1 или +1, за границей — ничего —
        /// тело в ProfilesLibrary (T111f8pr2).</summary>
        private void TurnHistoryPage(int step) => profilesLibrary.TurnHistoryPage(step);
        /// <summary>Экран «Что потренировать» (S147, T109ld; рамка редакции 3, T110y3a):
        /// полосы нет, в поле содержания ряд карточек вариантов страницами по пять по
        /// StripMath.Row(5, W, H, paged), листание у края (S149) с индикатором на высоте
        /// ряда; строка-карточка — цель жеста и клик мышью, открывает карточку записи
        /// варианта. Вариантов нет — целей нет, совет модели или «Пока нечего посоветовать»
        /// читает строка состояния. Тело в NextUpScreen (T111f8sl25).</summary>
        private void RebuildNextUp()
        {
            nextUpPage = NextUpList.Rebuild(recommendations, recommendCatalog, nextUpPage, ListRowsPerPage);
        }
        /// <summary>Листание страницы «Что потренировать» (S147, T109ld): шаг −1 или +1, за границей — ничего —
        /// тело в ProfilesLibrary (T111f8pr2).</summary>
        private void TurnNextUpPage(int step) => profilesLibrary.TurnNextUpPage(step);
        /// <summary>Строка-карточка списка (S147, T109ld; T110y3a): текст меньшим шрифтом
        /// с переносом. Геометрию слота ряда ставит PlaceCardsRow.</summary>
        private Button MakeRowCard(string text, string tooltip)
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
        private Button MakeRowCard(string text, string tooltip, string target)
        {
            var button = MakeRowCard(text, tooltip);
            FlowDecl.SetKind(button, CommandKind.Press);
            FlowDecl.SetTarget(button, target);
            return button;
        }
        /// <summary>Экран «Мерки» (S147, T109ld; рамка редакции 3, T110y3a): полосы нет,
        /// таблица мерок выбранного игрока в поле содержания, целей нет, кроме шапки;
        /// мерок нет — как они измеряются. Тело в MeasuresScreen (T111f8sl25).</summary>
        private void RebuildMeasures()
        {
            MeasuresTable.Rebuild(selectedProfileId);
        }
        /// <summary>Экран «Изменить» (S147, T109ld; рамка редакции 3, T110y2): тело в
        /// ProfileEditorView (T111f8pr1).</summary>
        private void RebuildProfileEdit() => profileEditor.RebuildProfileEdit();
        /// <summary>Содержание «Изменить» (S147, T110y2): поле имени (мышь и клавиатура) и
        /// строка мерок профиля — в поле содержания, вне целей жеста.</summary>
        private void BuildEditorContent(UserProfile? profile)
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
                Child = editorNameField, // переезжает из строки состояния в поле содержания (T110y2)
            };
            column.Children.Add(field);
            var measuresText = profile == null ? "Мерок появятся после входа" : ProfileTexts.MeasuresText(profile);
            var measures = GameStyle.MakeText(measuresText, 0.023 * height, GameStyle.Solid(GameStyle.DimColor));
            measures.Margin = new Thickness(0, 0.012 * height, 0, 0);
            measures.TextWrapping = TextWrapping.Wrap;
            column.Children.Add(measures);
            contentPanel.Children.Add(column);
        }
        /// <summary>Экран «Цвет» (S147, T109ld; рамка редакции 3, T110y2): тело в
        /// ProfileEditorView (T111f8pr1).</summary>
        private void RebuildProfileColours() => profileEditor.RebuildProfileColours();
        /// <summary>Экран «Удалить» (S147, T109ld; рамка редакции 3, T110y2): тело в
        /// ProfileDeleteView (T111f8pr1).</summary>
        private void RebuildProfileDelete() => profileDelete.RebuildProfileDelete();
        /// <summary>«Удалить» подтверждения как действие таблицы (T111f5d2f): тело в
        /// ProfileDeleteView (T111f8pr1).</summary>
        internal void ConfirmProfileDelete() => profileDelete.ConfirmProfileDelete();
        /// <summary>«Отмена» подтверждения как действие таблицы (T111f5d2f): тело в
        /// ProfileDeleteView (T111f8pr1).</summary>
        internal void CancelProfileDelete() => profileDelete.CancelProfileDelete();
        /// <summary>«Сохранить» редактора как действие таблицы (T111f5d2f): тело в
        /// ProfileEditorView (T111f8pr1).</summary>
        internal void SaveEditorFromBand() => profileEditor.SaveEditorFromBand();
        /// <summary>Пятно палитры экрана «Цвет» как действие таблицы (T111f5d2z1): тело в
        /// ProfileEditorView (T111f8pr1).</summary>
        internal void PickEditorColour(int index) => profileEditor.PickEditorColour(index);
        /// <summary>«Отмена» и «‹ Назад» экрана «Изменить» (S147, T109ld): тело в
        /// ProfileEditorView (T111f8pr1).</summary>
        internal void CancelEditor() => profileEditor.CancelEditor();
        /// <summary>Полное название танца каталога (trial-history, раздел 6, T103d2e): форму со
        /// стилем первым («Локинг · базовая связка 3», «Брейк · AlphaTeam») даёт одна функция
        /// ядра AdvisorPrompts.RecommendationName, как в списке истории и образце модели.</summary>
        internal static string DanceRefTitle(DanceRef dance)
        {
            return HistoryTexts.DanceRefTitle(dance); // текст собирает HistoryTexts (T111f8sl21)
        }
        /// <summary>«Сохранить» доступна, пока имя не пустое и не из одних пробелов (S67, T71):
        /// тело в ProfileEditorView (T111f8pr1).</summary>
        private void UpdateSaveAvailability() => profileEditor.UpdateSaveAvailability();
        /// <summary>Кисть цвета профиля из строки «#7FD3FF» (S67, T68).</summary>
        private static Brush ColorBrush(string colorHex)
        {
            return PlayerCardFactory.ColorBrush(colorHex); // тело в PlayerCardFactory (T111f8sl21)
        }

        // --- T111f8sl25: экраны профилей вынесены в типы ProfilesListScreen, HistoryScreen,
        // NextUpScreen, MeasuresScreen (правило размеров файлов); элементы и состояние рамки
        // остаются здесь и передаются параметрами конструктора; типы строятся лениво, потому
        // что члены класса доступны только после конструктора ---
        private ProfilesListScreen? profilesListScreen;
        private HistoryScreen? historyScreen;
        private NextUpScreen? nextUpScreen;
        private MeasuresScreen? measuresScreenBuilder;

        /// <summary>Экран «Кто играет» (T111f8sl25): строится лениво; списки карточек и отметка
        /// живут в ProfilesLibrary (T111f8pr2).</summary>
        private ProfilesListScreen ProfilesList => profilesListScreen ??= new ProfilesListScreen(
            contentPanel,
            contentRowElements,
            contentRowButtons,
            value => contentRowLabel = value,
            SetBand,
            SetPageIndicator,
            SetStatusLine,
            () => bandTitles,
            () => bandButtons,
            profilesLibrary.profileCardNames,
            profilesLibrary.profileCardButtons,
            value => profilesLibrary.markedProfileCard = value);

        /// <summary>Экран «История» (T111f8sl25): строится лениво; списки строк живут в
        /// ProfilesLibrary (T111f8pr2).</summary>
        private HistoryScreen HistoryList => historyScreen ??= new HistoryScreen(
            contentPanel,
            contentRowElements,
            contentRowButtons,
            value => contentRowLabel = value,
            SetBand,
            PlaceCardsRow,
            SetPageIndicator,
            SetStatusLine,
            MakeRowCard,
            profilesLibrary.historyRowTexts,
            profilesLibrary.historyRowButtons);

        /// <summary>Экран «Что потренировать» (T111f8sl25): строится лениво; списки строк и
        /// обновление строки состояния живут в ProfilesLibrary (T111f8pr2).</summary>
        private NextUpScreen NextUpList => nextUpScreen ??= new NextUpScreen(
            contentPanel,
            contentRowElements,
            contentRowButtons,
            value => contentRowLabel = value,
            SetBand,
            PlaceCardsRow,
            SetPageIndicator,
            SetStatusLine,
            MakeRowCard,
            profilesLibrary.nextUpRowButtons,
            profilesLibrary.recommendRowTexts,
            () => RecommendSectionShown?.Invoke(),
            profilesLibrary.UpdateNextUpStatusLine);

        /// <summary>Экран «Мерки» (T111f8sl25): строится лениво.</summary>
        private MeasuresScreen MeasuresTable => measuresScreenBuilder ??= new MeasuresScreen(
            contentPanel,
            contentRowElements,
            contentRowButtons,
            value => contentRowLabel = value,
            SetBand,
            cardsRowElements,
            measuresScreen,
            ProfileById);

        // --- T111f8pr1: редактор профиля («Изменить», «Цвета») и экран «Удалить» вынесены в
        // ProfileEditorView и ProfileDeleteView (правило размеров файлов); элементы и состояние
        // рамки остаются здесь и передаются параметрами конструктора; содержание «Изменить»
        // строит BuildEditorContent, оставшийся в классе; типы строятся лениво, потому что
        // члены класса доступны только после конструктора ---
        private ProfileEditorView? profileEditorView;
        private ProfileDeleteView? profileDeleteView;

        /// <summary>Шаги «Изменить» и «Цвета» и их действия (T111f8pr1): строятся лениво.</summary>
        private ProfileEditorView profileEditor => profileEditorView ??= new ProfileEditorView(
            contentPanel,
            contentRowElements,
            contentRowButtons,
            value => contentRowLabel = value,
            SetBand,
            SetStatusLine,
            () => bandButtons,
            () => LayoutHeight,
            () => sensorRunning,
            ProfileById,
            ProfilePalette,
            ColorBrush,
            () => editorNameField,
            () => editorName,
            BuildEditorContent,
            value => profileCancelButton = value,
            () => editingProfileId,
            value => editingProfileId = value,
            () => loginDuoCreateMode,
            screen => Show(screen),
            (name, colorHex) => ProfileCreated?.Invoke(name, colorHex),
            (id, name, colorHex) => ProfileEdited?.Invoke(id, name, colorHex),
            () => ProfileClosed?.Invoke());

        /// <summary>Экран «Удалить» и его действия (T111f8pr1): строятся лениво.</summary>
        private ProfileDeleteView profileDelete => profileDeleteView ??= new ProfileDeleteView(
            contentPanel,
            contentRowElements,
            contentRowButtons,
            value => contentRowLabel = value,
            SetBand,
            () => bandButtons,
            () => LayoutHeight,
            ProfileById,
            screen => Show(screen),
            id => ProfileDeleted?.Invoke(id));

        // --- T111f8pg: члены перенесены сюда из PreGameChrome.cs по основному месту использования, текст без изменений ---
        /// <summary>Кнопки полосы в порядке SetBand (T110y1) (подвид `BandFrame`, T111f8l).</summary>
        private List<Button> bandButtons => band.BandButtons;
        /// <summary>Надписи кнопок полосы в порядке (T110y1); перестраивает SetBand
        /// (подвид `BandFrame`, T111f8l).</summary>
        private IReadOnlyList<string> bandTitles => band.BandTitles;
        /// <summary>Экран «Мерки» (S147, T109ld): таблица мерок выбранного игрока, целей нет,
        /// кроме шапки; содержимое перестраивает RebuildMeasures.</summary>
        private readonly Grid measuresScreen = new Grid { Visibility = Visibility.Collapsed };
        /// <summary>Профиль в режиме правки; null — создаётся новый профиль (S67, T71).</summary>
        private string? editingProfileId;
        /// <summary>Куда ведёт «‹ Назад» с экрана «Изменить» (S147, T109ld): хранит
        /// ProfileEditorView, читают BackButtonLabels и EditorStep (T111f8pr1).</summary>
        private PreGameScreen editBack => profileEditor.editBack;
        /// <summary>Правка открыта со входа или карточки места входа вдвоём (T107c3): хранит
        /// ProfileEditorView, читает EditorStep (T111f8pr1).</summary>
        private bool editBackCloses => profileEditor.editBackCloses;
        /// <summary>Ряд целей над карточкой записи (S145, T110y2): кнопки «Один», «Вдвоём»,
        /// «‹»/«›» исполнений (подвид `BandFrame`, T111f8l); партиалы вида читают напрямую.</summary>
        private List<Button> contentRowButtons => band.ContentRowButtons;
        /// <summary>Элементы ряда содержания в порядке слотов (кнопки, подпись-не-цель,
        /// пустые слоты — null) (подвид `BandFrame`, T111f8l).</summary>
        private List<FrameworkElement?> contentRowElements => band.ContentRowElements;
        private Button? profileCancelButton;
        /// <summary>Поле имени в панели правки; доступность «Сохранить» ведётся по его тексту (S67, T71).</summary>
        private TextBox? editorNameField;
        /// <summary>Карточка игрока «Профиля» в поле содержания (S147, T110y2): строит
        /// BuildProfileCard.</summary>
        private Border? profileCard;

        // --- T111f8pr2: состояние и входы библиотеки профилей вынесены в ProfilesLibrary
        // (правило размеров файлов); состояние группы живёт в типе, операции класса
        // (перестройки экранов, показ экрана, строка состояния) приходят делегатами; тип
        // строится лениво, потому что члены класса доступны только после конструктора ---
        private ProfilesLibrary? profilesLibraryField;

        /// <summary>Библиотека профилей (T111f8pr2): строится лениво.</summary>
        private ProfilesLibrary profilesLibrary => profilesLibraryField ??= new ProfilesLibrary(
            () => CurrentScreen,
            screen => Show(screen),
            RebuildProfilePlate,
            RebuildProfiles,
            RebuildProfile,
            RebuildProfileEdit,
            RebuildProfileColours,
            RebuildProfileDelete,
            RebuildHistory,
            RebuildRecord,
            RebuildNextUp,
            SetBreadcrumbs,
            ProfileById,
            () => ProfilesList,
            () => HistoryList,
            () => NextUpList);
        /// <summary>Хранилище профилей из последнего SetProfiles — живёт в ProfilesLibrary (T111f8pr2).</summary>
        private ProfileStoreState profileState => profilesLibrary.profileState;
        /// <summary>Выбранный игрок экранов профилей — живёт в ProfilesLibrary (T111f8pr2); пишет Show.</summary>
        private string? selectedProfileId { get => profilesLibrary.selectedProfileId; set => profilesLibrary.selectedProfileId = value; }
        /// <summary>Показанная страница «Кто играет» — живёт в ProfilesLibrary (T111f8pr2); пишут Show и RebuildProfiles.</summary>
        private int profilesPage { get => profilesLibrary.profilesPage; set => profilesLibrary.profilesPage = value; }
        /// <summary>Показанная страница «Истории» — живёт в ProfilesLibrary (T111f8pr2); пишут Show и RebuildHistory.</summary>
        private int historyPage { get => profilesLibrary.historyPage; set => profilesLibrary.historyPage = value; }
        /// <summary>Показанная страница «Что потренировать» — живёт в ProfilesLibrary (T111f8pr2); пишут Show и RebuildNextUp.</summary>
        private int nextUpPage { get => profilesLibrary.nextUpPage; set => profilesLibrary.nextUpPage = value; }
        /// <summary>История попыток из последнего SetHistory — живёт в ProfilesLibrary (T111f8pr2).</summary>
        private IReadOnlyList<TrialAttempt> history => profilesLibrary.history;
        /// <summary>Варианты «Что потренировать» из последнего SetRecommendations — живёт в ProfilesLibrary (T111f8pr2).</summary>
        private IReadOnlyList<Recommendation> recommendations => profilesLibrary.recommendations;
        /// <summary>Каталог танцев для названий строк — живёт в ProfilesLibrary (T111f8pr2).</summary>
        private List<DanceRef> recommendCatalog => profilesLibrary.recommendCatalog;
        /// <summary>Сводка игрока в строке состояния «Профиля» — живёт в ProfilesLibrary (T111f8pr2); пишет RebuildProfile.</summary>
        private string profileStatusText { get => profilesLibrary.profileStatusText; set => profilesLibrary.profileStatusText = value; }
        /// <summary>Кнопок на странице полосы «Кто играет» — констант живёт в ProfilesLibrary (T111f8pr2).</summary>
        private static int ProfilesPerPage => ProfilesLibrary.ProfilesPerPage;
        /// <summary>Строк-карточек на странице «Истории» и «Что потренировать» — констант живёт в ProfilesLibrary (T111f8pr2).</summary>
        private static int ListRowsPerPage => ProfilesLibrary.ListRowsPerPage;
    }
}
