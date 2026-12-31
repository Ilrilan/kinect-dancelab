// ProfilesLibrary.cs — библиотека профилей экранов до игры: хранилище профилей и выбранный
// игрок, история попыток и варианты «Что потренировать», совет модели, страницы списков,
// входы окна (SetProfiles, SetHistory, SetRecommendations, SetAdvice), листание и проверки
// регрессии. Вынесено из PreGameChrome.Profiles.cs (T111f8pr2, specs/player/architecture.md):
// тела перенесены слово в слово; состояние группы живёт в типе; экран, перестройки экранов
// и строка состояния окна приходят делегатами. Поля, которые ещё читает или пишет
// класс-держатель и листание, помечены internal.

using System;
using System.Collections.Generic;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>
    /// Библиотека профилей (S67, T71; S147, T109ld; history, разделы 5-6): хранилище
    /// профилей, выбранный игрок, история попыток, варианты «Что потренировать», страницы
    /// списков и отметка карточки. Вынесено из PreGameChrome.Profiles.cs (T111f8pr2):
    /// поведение прежнее; перестройки экранов, показ экрана и строка состояния остаются
    /// в PreGameChrome и приходят делегатами при создании.
    /// </summary>
    internal sealed class ProfilesLibrary
    {
        /// <summary>Текущий экран окна — PreGameChrome.CurrentScreen, читается при вызове.</summary>
        private readonly Func<PreGameScreen> currentScreen;
        /// <summary>Показ экрана до игры (PreGameChrome.Show).</summary>
        private readonly Action<PreGameScreen> show;
        /// <summary>Перестройка плашки профиля в шапке (PreGameChrome.RebuildProfilePlate).</summary>
        private readonly Action rebuildProfilePlate;
        /// <summary>Экран «Кто играет» (обёртка RebuildProfiles класса).</summary>
        private readonly Action rebuildProfiles;
        /// <summary>Экран «Профиль» (обёртка RebuildProfile класса).</summary>
        private readonly Action rebuildProfile;
        /// <summary>Экран «Изменить» (обёртка RebuildProfileEdit класса).</summary>
        private readonly Action rebuildProfileEdit;
        /// <summary>Экран «Цвет» (обёртка RebuildProfileColours класса).</summary>
        private readonly Action rebuildProfileColours;
        /// <summary>Экран «Удалить» (обёртка RebuildProfileDelete класса).</summary>
        private readonly Action rebuildProfileDelete;
        /// <summary>Экран «История» (обёртка RebuildHistory класса).</summary>
        private readonly Action rebuildHistory;
        /// <summary>Карточка записи попытки (обёртка RebuildRecord класса).</summary>
        private readonly Action rebuildRecord;
        /// <summary>Экран «Что потренировать» (обёртка RebuildNextUp класса).</summary>
        private readonly Action rebuildNextUp;
        /// <summary>Шапка по текущему экрану (PreGameChrome.SetBreadcrumbs).</summary>
        private readonly Action setBreadcrumbs;
        /// <summary>Профиль по идентификатору из текущего состояния (PreGameChrome.ProfileById).</summary>
        private readonly Func<string, UserProfile?> profileById;
        /// <summary>Экран «Кто играет» — ленивый ProfilesListScreen класса, читается при вызове.</summary>
        private readonly Func<ProfilesListScreen> profilesList;
        /// <summary>Экран «История» — ленивый HistoryScreen класса, читается при вызове.</summary>
        private readonly Func<HistoryScreen> historyList;
        /// <summary>Экран «Что потренировать» — ленивый NextUpScreen класса, читается при вызове.</summary>
        private readonly Func<NextUpScreen> nextUpList;
        /// <summary>Хранилище профилей из последнего SetProfiles (S67, T71); читают Show,
        /// CanTurn* и RebuildProfile класса.</summary>
        internal ProfileStoreState profileState = ProfileStoreState.Empty;
        /// <summary>Выбранный игрок экранов профилей; хранится, пока такой профиль есть (S67, T71);
        /// пишет Show класса.</summary>
        internal string? selectedProfileId;
        /// <summary>Показанная страница «Кто играет» с нуля (S147): входу на экран открывает первую;
        /// пишут Show и RebuildProfiles класса.</summary>
        internal int profilesPage;
        /// <summary>Показанная страница «Истории» с нуля (S147): входу на экран открывает первую;
        /// пишут Show и RebuildHistory класса.</summary>
        internal int historyPage;
        /// <summary>Показанная страница «Что потренировать» с нуля (S147): входу на экран
        /// открывает первую; пишут Show и RebuildNextUp класса.</summary>
        internal int nextUpPage;
        /// <summary>Имена карточек игроков показанной страницы в порядке показа (S147);
        /// перестраивает ProfilesListScreen.Rebuild.</summary>
        internal readonly List<string> profileCardNames = new List<string>();
        /// <summary>Кнопки-карточки игроков показанной страницы по имени профиля (S147); для регрессии.</summary>
        internal readonly Dictionary<string, Button> profileCardButtons = new Dictionary<string, Button>();
        /// <summary>Имя карточки текущего игрока из последней сборки «Кто играет» (S147):
        /// текущий отмечен; нет — null.</summary>
        internal string? markedProfileCard;
        /// <summary>Сводка игрока в строке состояния «Профиля» из последней RebuildProfile (S147);
        /// пишет RebuildProfile класса.</summary>
        internal string profileStatusText = string.Empty;
        /// <summary>Тексты строк-карточек «Истории» показанной страницы в порядке показа (S147);
        /// перестраивает HistoryScreen.Rebuild.</summary>
        internal readonly List<string> historyRowTexts = new List<string>();
        /// <summary>Кнопки-строки «Истории» показанной страницы в порядке показа (S147); для регрессии.</summary>
        internal readonly List<Button> historyRowButtons = new List<Button>();
        /// <summary>Кнопки-строки «Что потренировать» показанной страницы в порядке показа (S147);
        /// для регрессии.</summary>
        internal readonly List<Button> nextUpRowButtons = new List<Button>();
        /// <summary>История попыток профиля из последнего SetHistory (history, раздел 6, T103d2a):
        /// экран «История» и строка карточки записи; порядок времени — как прислало окно.</summary>
        internal IReadOnlyList<AttemptRecord> history = Array.Empty<AttemptRecord>();
        /// <summary>Варианты «Что потренировать дальше» из последнего SetRecommendations (history,
        /// раздел 6, T103d2b) и каталог танцев для названий строк.</summary>
        internal IReadOnlyList<Recommendation> recommendations = Array.Empty<Recommendation>();
        internal readonly List<DanceRef> recommendCatalog = new List<DanceRef>();
        /// <summary>Пояснение над рядом карточек (history, разделы 5-6, T103d2b): шаблонная фраза или
        /// текст модели и строка-примечание («Модель загружается…»); держится между сборками экрана,
        /// чтобы ответ модели пережил перестройку; показывается в поле содержания над рядом
        /// карточек, примечание — в той же строке через « · », строка состояния показывает
        /// подсказку (NextUpScreen.UpdateStatusLine).</summary>
        private string adviceMain = string.Empty;
        private string? adviceNote;
        /// <summary>Тексты строк-карточек «Что потренировать» последней сборки; проверка регрессии (T103d2b).</summary>
        internal readonly List<string> recommendRowTexts = new List<string>();
        /// <summary>Кнопок на странице полосы «Кто играет» (S147, редакция 3, T110y2):
        /// карточки игроков и последней кнопкой «Новый профиль», страницы по пять.</summary>
        public const int ProfilesPerPage = 5;
        /// <summary>Строк-карточек на странице «Истории» и «Что потренировать» (S147; рамка
        /// редакции 3, T110y3a): пять в ряду поля содержания, листание у края (S149).</summary>
        public const int ListRowsPerPage = 5;

        public ProfilesLibrary(Func<PreGameScreen> currentScreen, Action<PreGameScreen> show,
            Action rebuildProfilePlate, Action rebuildProfiles, Action rebuildProfile,
            Action rebuildProfileEdit, Action rebuildProfileColours, Action rebuildProfileDelete,
            Action rebuildHistory, Action rebuildRecord, Action rebuildNextUp, Action setBreadcrumbs,
            Func<string, UserProfile?> profileById, Func<ProfilesListScreen> profilesList,
            Func<HistoryScreen> historyList, Func<NextUpScreen> nextUpList)
        {
            this.currentScreen = currentScreen;
            this.show = show;
            this.rebuildProfilePlate = rebuildProfilePlate;
            this.rebuildProfiles = rebuildProfiles;
            this.rebuildProfile = rebuildProfile;
            this.rebuildProfileEdit = rebuildProfileEdit;
            this.rebuildProfileColours = rebuildProfileColours;
            this.rebuildProfileDelete = rebuildProfileDelete;
            this.rebuildHistory = rebuildHistory;
            this.rebuildRecord = rebuildRecord;
            this.rebuildNextUp = rebuildNextUp;
            this.setBreadcrumbs = setBreadcrumbs;
            this.profileById = profileById;
            this.profilesList = profilesList;
            this.historyList = historyList;
            this.nextUpList = nextUpList;
        }

        /// <summary>Обновляет плашку профиля и видимый экран профилей (S67, T68, T71; S147, T109ld).</summary>
        public void SetProfiles(ProfileStoreState state)
        {
            profileState = state;
            if (selectedProfileId == null || profileById(selectedProfileId) == null)
            {
                // выбор сохраняется, пока такой профиль есть; иначе — текущий профиль (S67, T71)
                selectedProfileId = state.CurrentId;
            }

            rebuildProfilePlate();
            switch (currentScreen())
            {
                case PreGameScreen.Profiles:
                    rebuildProfiles();
                    break;
                case PreGameScreen.Profile:
                    rebuildProfile();
                    break;
                case PreGameScreen.ProfileEdit:
                    rebuildProfileEdit();
                    break;
                case PreGameScreen.ProfileColours:
                    rebuildProfileColours();
                    break;
                case PreGameScreen.ProfileDelete:
                    rebuildProfileDelete();
                    break;
            }

            setBreadcrumbs();
        }
        /// <summary>Принимает историю попыток профиля от окна (history, раздел 6, T103d2a):
        /// экран «История» и карточка записи перестраиваются по новому списку. Окно присылает
        /// список при первом показе экрана профиля или карточки, после каждой записанной
        /// попытки и при смене профиля.</summary>
        public void SetHistory(IReadOnlyList<AttemptRecord> attempts)
        {
            history = attempts;
            if (currentScreen() == PreGameScreen.History)
            {
                rebuildHistory();
            }

            if (currentScreen() == PreGameScreen.Record)
            {
                rebuildRecord();
            }
        }
        /// <summary>Принимает варианты «Что потренировать дальше» от окна (history, раздел 6,
        /// T103d2b): правила ядра посчитаны по истории окна; раздел перестраивается по новому списку.
        /// catalogRef — те же танцы каталога, по которым считались правила, для названий строк.</summary>
        public void SetRecommendations(IReadOnlyList<Recommendation> picks, IReadOnlyList<DanceRef> catalogRef)
        {
            recommendations = picks ?? Array.Empty<Recommendation>();
            recommendCatalog.Clear();
            if (catalogRef != null)
            {
                foreach (var dance in catalogRef)
                {
                    if (dance != null)
                    {
                        recommendCatalog.Add(dance);
                    }
                }
            }

            if (currentScreen() == PreGameScreen.NextUp)
            {
                rebuildNextUp();
            }
        }
        /// <summary>Пояснение над рядом карточек (history, разделы 5-6, T103d2b): main — шаблонная
        /// фраза или текст модели, note — примечание в той же строке через « · »
        /// («Модель загружается…», «Модель не установлена…») или null. Текст обновляется на месте: ответ модели приходит позже сборки
        /// раздела и заменяет шаблонную фразу без перестройки панели.</summary>
        public void SetAdvice(string main, string? note)
        {
            adviceMain = main ?? string.Empty;
            adviceNote = note;
            if (currentScreen() == PreGameScreen.NextUp)
            {
                UpdateNextUpStatusLine();
            }
        }
        /// <summary>Показан ли сейчас экран «Что потренировать» с вариантами (S147, T109ld):
        /// по нему окно применяет ответ модели и решает, запускать ли её (T103d2b).</summary>
        public bool RecommendVisible => currentScreen() == PreGameScreen.NextUp
            && recommendations.Count > 0;
        /// <summary>Тексты строк-карточек «Что потренировать» последней сборки; проверка регрессии (T103d2b).</summary>
        public IReadOnlyList<string> RecommendRowTexts => recommendRowTexts;
        /// <summary>Кнопки-строки «Что потренировать» показанной страницы в порядке показа (S147); для регрессии.</summary>
        public IReadOnlyList<Button> NextUpRowButtons => nextUpRowButtons;
        /// <summary>Тексты строк-карточек «Истории» показанной страницы в порядке показа, новые сверху (S147); для регрессии.</summary>
        public IReadOnlyList<string> HistoryRowTexts => historyRowTexts;
        /// <summary>Показанная страница «Истории» с нуля (S147; T110y3a): для журнала регрессии.</summary>
        public int HistoryPage => historyPage;
        /// <summary>Кнопки-строки «Истории» показанной страницы в порядке показа (S147); для регрессии.</summary>
        public IReadOnlyList<Button> HistoryRowButtons => historyRowButtons;
        /// <summary>Имена карточек игроков показанной страницы «Кто играет» в порядке показа (S147); для регрессии.</summary>
        public IReadOnlyList<string> ProfileCardNames => profileCardNames;
        /// <summary>Имя отмеченной карточки текущего игрока из последней сборки «Кто играет» (S147); нет — null.</summary>
        public string? MarkedProfileCard => markedProfileCard;
        /// <summary>Сводка игрока в строке состояния «Профиля» из последней RebuildProfile (S147); для регрессии.</summary>
        public string ProfileStatusText => profileStatusText;
        /// <summary>Кнопка-карточка игрока с таким именем на «Кто играет» (S147); нет — null.</summary>
        public Button? ProfileCardButton(string name)
        {
            return profileCardButtons.TryGetValue(name, out var button) ? button : null;
        }
        /// <summary>Профильные экраны поддерева (S147, T109ld): «Кто играет», «Профиль», «Изменить»,
        /// «Цвет», «Удалить», «История», «Что потренировать», «Мерки».</summary>
        public static bool IsProfileScreen(PreGameScreen screen)
        {
            switch (screen)
            {
                case PreGameScreen.Profiles:
                case PreGameScreen.Profile:
                case PreGameScreen.ProfileEdit:
                case PreGameScreen.ProfileColours:
                case PreGameScreen.ProfileDelete:
                case PreGameScreen.History:
                case PreGameScreen.NextUp:
                case PreGameScreen.Measures:
                    return true;
                default:
                    return false;
            }
        }
        /// <summary>Число страниц «Кто играет» (S147, T110y2): карточки игроков и «Новый
        /// профиль» последняя — страницами по пять.</summary>
        internal int CountProfilesPages()
        {
            return profilesList().CountPages(profileState, ProfilesPerPage);
        }
        /// <summary>Клик по карточке игрока на «Кто играет» (S147, T109ld): выбор открывает «Профиль».</summary>
        internal void SelectProfileRow(string id)
        {
            selectedProfileId = id;
            show(PreGameScreen.Profile);
        }
        /// <summary>Листание страницы «Кто играет» (S147, T109ld): шаг −1 или +1, за границей — ничего.</summary>
        public void TurnProfilesPage(int step)
        {
            profilesPage = profilesList().Turn(profileState, profilesPage, step, ProfilesPerPage);
        }
        /// <summary>Листание страницы «Истории» (S147, T109ld): шаг −1 или +1, за границей — ничего.</summary>
        internal void TurnHistoryPage(int step)
        {
            historyPage = historyList().Turn(history, historyPage, step, ListRowsPerPage);
        }
        /// <summary>Листание страницы «Что потренировать» (S147, T109ld): шаг −1 или +1, за границей — ничего.</summary>
        internal void TurnNextUpPage(int step)
        {
            nextUpPage = nextUpList().Turn(recommendations, recommendCatalog, nextUpPage, step, ListRowsPerPage);
        }
        /// <summary>Строка состояния «Что потренировать» (history, разделы 5-6, T103d2b):
        /// совет модели или шаблонная фраза, под ним строка-примечание; вариантов нет —
        /// «Пока нечего посоветовать: станцуйте любой танец». Проверка экрана здесь, текст
        /// строки строит NextUpScreen (T111f8sl25).</summary>
        internal void UpdateNextUpStatusLine()
        {
            if (currentScreen() != PreGameScreen.NextUp)
            {
                return;
            }

            nextUpList().UpdateStatusLine(recommendations, adviceMain, adviceNote);
        }
    }
}
