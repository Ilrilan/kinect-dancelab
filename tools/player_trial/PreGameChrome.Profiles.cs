// PreGameChrome.Profiles.cs — профили: список, карточки, редактор, цвета, удаление, история, следующие, замеры.
// Редактор («Изменить», «Цвета») и экран «Удалить» вынесены в ProfileEditorView и ProfileDeleteView
// (T111f8pr1, правило размеров файлов): здесь переходники и ленивые свойства
// profileEditor/profileDelete. Построение содержания экранов профилей вынесено в
// ProfileContentBuilder (T111f8pr3): здесь переходники и явная реализация IProfileContentHost.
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
// Открытие экранов редактора («Новый профиль» входа и списка, «Изменить», «Цвет», «Удалить»,
// шаг редактора) вынесено в ProfileEditorEntry (T111f8pr4): класс держит ленивый экземпляр,
// переходники с прежними именами, сигнатурами и доступностью, а к полям группы, которые ещё
// читает класс и ленивые виды, — свойства (явная реализация IProfileEditorEntryHost).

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
    internal sealed partial class PreGameChrome : IProfilesView, IHistoryView, IProfileContentHost, IProfileEditorEntryHost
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
        /// trial-duel, раздел 4, T107c2) — тело в ProfileEditorEntry (T111f8pr4).</summary>
        public void OpenNewProfileScreen() => profileEditorEntry.OpenNewProfileScreen();
        /// <summary>Профильные экраны поддерева (S147, T109ld): «Кто играет», «Профиль», «Изменить»,
        /// «Цвет», «Удалить», «История», «Что потренировать», «Мерки» — тело в ProfilesLibrary (T111f8pr2).</summary>
        public static bool IsProfileScreen(PreGameScreen screen) => ProfilesLibrary.IsProfileScreen(screen);
        /// <summary>Число страниц «Кто играет» (S147, T110y2): карточки игроков и «Новый
        /// профиль» последняя — страницами по пять — тело в ProfilesLibrary (T111f8pr2).</summary>
        private int CountProfilesPages() => profilesLibrary.CountProfilesPages();
        /// <summary>Шаг редактора для читателя шага таблицы (T111f4, specs/player/
        /// trial-pregame-states.md, «Профили и редактор») — тело в ProfileEditorEntry (T111f8pr4).</summary>
        internal string EditorStep() => profileEditorEntry.EditorStep();
        /// <summary>«Изменить» на «Профиле» (S147, T109ld) — тело в ProfileEditorEntry (T111f8pr4).</summary>
        public void OpenProfileEdit() => profileEditorEntry.OpenProfileEdit();
        /// <summary>«Новый профиль» списка «Кто играет» как действие таблицы (T111f5d2z1) —
        /// тело в ProfileEditorEntry (T111f8pr4).</summary>
        internal void OpenNewProfileFromList() => profileEditorEntry.OpenNewProfileFromList();
        /// <summary>«Цвет ›» на «Изменить» (S147, T109ld) — тело в ProfileEditorEntry (T111f8pr4).</summary>
        public void OpenProfileColours() => profileEditorEntry.OpenProfileColours();
        /// <summary>«Удалить» на «Профиле» (S147, T109ld) — тело в ProfileEditorEntry (T111f8pr4).</summary>
        public void OpenProfileDelete() => profileEditorEntry.OpenProfileDelete();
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
        /// зовёт выбрать. T111f8pr3: тело в ProfileContentBuilder.</summary>
        private void RebuildProfile() => profileContent.RebuildProfile();
        /// <summary>Профиль по идентификатору из текущего состояния или null (S67, T71).
        /// T111f8pr3: тело в ProfileContentBuilder.</summary>
        private UserProfile? ProfileById(string id) => profileContent.ProfileById(id);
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
        /// с переносом. Геометрию слота ряда ставит PlaceCardsRow. T111f8pr3: тело в
        /// ProfileContentBuilder.</summary>
        private Button MakeRowCard(string text, string tooltip) => profileContent.MakeRowCard(text, tooltip);
        /// <summary>Строка-карточка с командой (T111f5d2f, T111f5d2z1): мышь и жест ведёт
        /// таблица переходов по объявленной цели, своего обработчика нет — иначе действие
        /// выполнилось бы дважды. История и строки рекомендаций. T111f8pr3: тело в
        /// ProfileContentBuilder.</summary>
        private Button MakeRowCard(string text, string tooltip, string target) => profileContent.MakeRowCard(text, tooltip, target);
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
        /// строка мерок профиля — в поле содержания, вне целей жеста. T111f8pr3: тело в
        /// ProfileContentBuilder.</summary>
        private void BuildEditorContent(UserProfile? profile) => profileContent.BuildEditorContent(profile);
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
        /// <summary>Профиль в режиме правки; null — создаётся новый профиль (S67, T71) —
        /// живёт в ProfileEditorEntry (T111f8pr4); пишет открытие редактора, читают ленивый
        /// вид редактора и EditingProfileId (PreGameChrome.Login.cs).</summary>
        private string? editingProfileId { get => profileEditorEntry.EditingProfileId; set => profileEditorEntry.EditingProfileId = value; }
        /// <summary>Куда ведёт «‹ Назад» с экрана «Изменить» (S147, T109ld): хранит
        /// ProfileEditorView, читают BackButtonLabels и ProfileEditorEntry через
        /// поверхность (T111f8pr1, T111f8pr4).</summary>
        private PreGameScreen editBack => profileEditor.editBack;
        /// <summary>Правка открыта со входа или карточки места входа вдвоём (T107c3): хранит
        /// ProfileEditorView, читают BackButtonLabels и ProfileEditorEntry через
        /// поверхность (T111f8pr1, T111f8pr4).</summary>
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
        // --- T111f8pr3: построение содержания экранов профилей («Профиль», карточка игрока,
        // содержание «Изменить», строки-карточки списков) вынесено в ProfileContentBuilder
        // (правило размеров файлов); состояние группы (карточка игрока) живёт в типе, чужие
        // поля и операции окна приходят поверхностью IProfileContentHost, которую класс
        // реализует явно ниже; тип строится лениво, потому что члены класса доступны только
        // после конструктора ---
        private ProfileContentBuilder? profileContentField;

        /// <summary>Построение содержания экранов профилей (T111f8pr3): строится лениво.</summary>
        private ProfileContentBuilder profileContent => profileContentField ??= new ProfileContentBuilder(this);

        // --- IProfileContentHost: чужие члены окна, которые зовёт ProfileContentBuilder (T111f8pr3) ---
        Panel IProfileContentHost.ContentPanel => contentPanel;
        List<FrameworkElement?> IProfileContentHost.ContentRowElements => contentRowElements;
        List<Button> IProfileContentHost.ContentRowButtons => contentRowButtons;
        TextBlock? IProfileContentHost.ContentRowLabel { set => contentRowLabel = value; }
        string? IProfileContentHost.SelectedProfileId => selectedProfileId;
        ProfileStoreState IProfileContentHost.ProfileState => profileState;
        string IProfileContentHost.ProfileStatusText { get => profileStatusText; set => profileStatusText = value; }
        void IProfileContentHost.SetStatusLine(string text) => SetStatusLine(text);
        void IProfileContentHost.SetBand(bool paged, params BandItem[] items) => SetBand(paged, items);
        double IProfileContentHost.LayoutHeight => LayoutHeight;
        TextBox? IProfileContentHost.EditorNameField => editorNameField;
        Brush IProfileContentHost.ColorBrush(string colorHex) => ColorBrush(colorHex);

        // --- T111f8pr4: открытие экранов редактора профилей («Новый профиль» входа и списка,
        // «Изменить», «Цвет», «Удалить», шаг редактора) вынесено в ProfileEditorEntry (правило
        // размеров файлов); состояние группы (editingProfileId) живёт в типе, чужие поля и
        // операции окна приходят поверхностью IProfileEditorEntryHost, которую класс реализует
        // явно ниже; тип строится лениво, потому что члены класса доступны только после
        // конструктора ---
        private ProfileEditorEntry? profileEditorEntryField;

        /// <summary>Открытие экранов редактора профилей (T111f8pr4): строится лениво.</summary>
        private ProfileEditorEntry profileEditorEntry => profileEditorEntryField ??= new ProfileEditorEntry(this);

        // --- IProfileEditorEntryHost: чужие члены окна, которые зовёт ProfileEditorEntry (T111f8pr4) ---
        string IProfileEditorEntryHost.EditorName { set => editorName = value; }
        bool IProfileEditorEntryHost.LoginDuoCreateMode => loginDuoCreateMode;
        string? IProfileEditorEntryHost.SelectedProfileId => selectedProfileId;
        UserProfile? IProfileEditorEntryHost.ProfileById(string id) => ProfileById(id);
        void IProfileEditorEntryHost.Show(PreGameScreen screen) => Show(screen);
        string[] IProfileEditorEntryHost.ProfilePalette => ProfilePalette;
        PreGameScreen IProfileEditorEntryHost.EditBack { set => profileEditor.editBack = value; }
        bool IProfileEditorEntryHost.EditBackCloses { get => profileEditor.editBackCloses; set => profileEditor.editBackCloses = value; }
        int IProfileEditorEntryHost.EditorColorIndex { set => profileEditor.editorColorIndex = value; }
        string? IProfileEditorEntryHost.DeleteProfileId { set => profileDelete.deleteProfileId = value; }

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
