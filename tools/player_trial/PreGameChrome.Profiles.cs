// PreGameChrome.Profiles.cs — профили: список, карточки, редактор, цвета, удаление, история, следующие, замеры.
// Вынесено из PreGameChrome.cs (T111f5d1, specs/player/trial-architecture.md): чистый перенос
// методов, свойств с телами и вложенных типов группы «Profiles» в partial-класс, без изменения кода.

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
        /// <summary>Обновляет плашку профиля и видимый экран профилей (S67, T68, T71; S147, T109ld).</summary>
        public void SetProfiles(ProfileStoreState state)
        {
            profileState = state;
            if (selectedProfileId == null || ProfileById(selectedProfileId) == null)
            {
                // выбор сохраняется, пока такой профиль есть; иначе — текущий профиль (S67, T71)
                selectedProfileId = state.CurrentId;
            }

            RebuildProfilePlate();
            switch (CurrentScreen)
            {
                case PreGameScreen.Profiles:
                    RebuildProfiles();
                    break;
                case PreGameScreen.Profile:
                    RebuildProfile();
                    break;
                case PreGameScreen.ProfileEdit:
                    RebuildProfileEdit();
                    break;
                case PreGameScreen.ProfileColours:
                    RebuildProfileColours();
                    break;
                case PreGameScreen.ProfileDelete:
                    RebuildProfileDelete();
                    break;
            }

            SetBreadcrumbs();
        }
        /// <summary>Принимает историю попыток профиля от окна (trial-history, раздел 6, T103d2a):
        /// экран «История» и карточка записи перестраиваются по новому списку. Окно присылает
        /// список при первом показе экрана профиля или карточки, после каждой записанной
        /// попытки и при смене профиля.</summary>
        public void SetHistory(IReadOnlyList<TrialAttempt> attempts)
        {
            history = attempts;
            if (CurrentScreen == PreGameScreen.History)
            {
                RebuildHistory();
            }

            if (CurrentScreen == PreGameScreen.Record)
            {
                RebuildRecord();
            }
        }
        /// <summary>Принимает варианты «Что потренировать дальше» от окна (trial-history, раздел 6,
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

            if (CurrentScreen == PreGameScreen.NextUp)
            {
                RebuildNextUp();
            }
        }
        /// <summary>Пояснение под вариантами (trial-history, разделы 5-6, T103d2b): main — шаблонная
        /// фраза или текст модели, note — строка под ним («Модель загружается…», «Модель не
        /// установлена…») или null. Текст обновляется на месте: ответ модели приходит позже сборки
        /// раздела и заменяет шаблонную фразу без перестройки панели.</summary>
        public void SetAdvice(string main, string? note)
        {
            adviceMain = main ?? string.Empty;
            adviceNote = note;
            if (CurrentScreen == PreGameScreen.NextUp)
            {
                UpdateNextUpStatusLine();
            }
        }
        /// <summary>Показан ли сейчас экран «Что потренировать» с вариантами (S147, T109ld):
        /// по нему окно применяет ответ модели и решает, запускать ли её (T103d2b).</summary>
        public bool RecommendVisible => CurrentScreen == PreGameScreen.NextUp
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
        /// <summary>Имя отмеченной карточки текущего игрока из последнего RebuildProfiles (S147); нет — null.</summary>
        public string? MarkedProfileCard => markedProfileCard;
        /// <summary>Сводка игрока в строке состояния «Профиля» из последнего RebuildProfile (S147); для регрессии.</summary>
        public string ProfileStatusText => profileStatusText;
        /// <summary>Кнопка-карточка игрока с таким именем на «Кто играет» (S147); нет — null.</summary>
        public Button? ProfileCardButton(string name)
        {
            return profileCardButtons.TryGetValue(name, out var button) ? button : null;
        }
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
        /// профиль» последней — страницами по пять.</summary>
        private int CountProfilesPages()
        {
            return (profileState.Profiles.Count + 1 + ProfilesPerPage - 1) / ProfilesPerPage;
        }
        /// <summary>Открывает экран «Изменить» для профиля id; null — режим создания нового профиля
        /// (S67, T71). back — куда ведёт «‹ Назад» и «Отмена» (S147, T109ld): «Профиль» у правки,
        /// «Кто играет» у создания со списка; closes — закрытие экранов профилей (создание со входа).</summary>
        private void OpenProfileEditor(string? id, PreGameScreen back, bool closes)
        {
            editingProfileId = id;
            editBack = back;
            editBackCloses = closes;
            var profile = id == null ? null : ProfileById(id);
            editorName = profile == null ? string.Empty : profile.Name;
            // цвет профиля, если он есть в палитре, иначе первый (S67, T71)
            editorColorIndex = profile != null && Array.IndexOf(ProfilePalette, profile.ColorHex) >= 0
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
                deleteProfileId = selectedProfileId;
            }

            Show(PreGameScreen.ProfileDelete);
        }
        /// <summary>Клик по карточке игрока на «Кто играет» (S147, T109ld): выбор открывает «Профиль».</summary>
        internal void SelectProfileRow(string id)
        {
            selectedProfileId = id;
            Show(PreGameScreen.Profile);
        }
        /// <summary>Экран «Кто играет» (S147, T109ld; рамка редакции 3, T110y2): полоса
        /// страницами по пять — карточки игроков (имя и цвет, текущий отмечен) и последней
        /// кнопкой «Новый профиль»; кнопок страниц нет — листание у края (S149); выбор карточки
        /// открывает «Профиль».</summary>
        private void RebuildProfiles()
        {
            contentPanel.Children.Clear();
            contentRowElements.Clear();
            contentRowButtons.Clear();
            contentRowLabel = null;
            profileCardNames.Clear();
            profileCardButtons.Clear();
            markedProfileCard = null;
            var all = profileState.Profiles;
            var totalItems = all.Count + 1; // карточки игроков и «Новый профиль» последней (S147)
            var pageCount = (totalItems + ProfilesPerPage - 1) / ProfilesPerPage;
            if (profilesPage >= pageCount)
            {
                profilesPage = Math.Max(0, pageCount - 1);
            }

            var start = profilesPage * ProfilesPerPage;
            var end = Math.Min(totalItems, start + ProfilesPerPage);
            var items = new List<BandItem>();
            for (var i = start; i < Math.Min(end, all.Count); i++)
            {
                var profile = all[i];
                var selected = profile.Id == profileState.CurrentId;
                items.Add(PlayerCardItem(profile, selected));
                profileCardNames.Add(profile.Name);
                if (selected)
                {
                    markedProfileCard = profile.Name;
                }
            }

            if (end == totalItems)
            {
                items.Add(new BandItem("Новый профиль", CommandKind.Press, Targets.ProfileNew));
            }

            SetBand(pageCount > 1, items.ToArray());
            // индикатор (S149): «›» — есть следующая страница, «‹» — есть предыдущая;
            // прогресс колец ведёт окно листанием у края
            SetPageIndicator(profilesPage < pageCount - 1, profilesPage > 0, 0.0, 0.0);
            for (var i = 0; i < bandTitles.Count && i < bandButtons.Count; i++)
            {
                foreach (var name in profileCardNames)
                {
                    if (name == bandTitles[i])
                    {
                        profileCardButtons[name] = bandButtons[i];
                        break;
                    }
                }
            }

            SetStatusLine("Игроков " + all.Count.ToString(System.Globalization.CultureInfo.InvariantCulture)
                + (profileState.Current != null ? " · текущий: " + profileState.Current.Name : string.Empty));
        }
        /// <summary>Листание страницы «Кто играет» (S147, T109ld): шаг −1 или +1, за границей — ничего.</summary>
        public void TurnProfilesPage(int step)
        {
            var totalItems = profileState.Profiles.Count + 1;
            var pageCount = (totalItems + ProfilesPerPage - 1) / ProfilesPerPage;
            var page = profilesPage + step;
            if (page < 0 || page >= pageCount)
            {
                return;
            }

            profilesPage = page;
            RebuildProfiles();
        }
        /// <summary>Карточка игрока в полосе «Кто играет» (S147, T109ld; T110y2): BandItem с
        /// содержимым карточки; команду Profile.Card ведёт таблица переходов, своего
        /// обработчика нет; текущий игрок отмечен.</summary>
        private BandItem PlayerCardItem(UserProfile profile, bool isCurrent)
        {
            return new BandItem(profile.Name, CommandKind.Press, Targets.ProfileCard(profile.Id),
                PlayerCardContent(profile, isCurrent), isCurrent);
        }
        /// <summary>Содержимое карточки игрока (S147, T109ld): круг аватара, имя и «заходил …»
        /// по времени Москвы; имя текущего игрока акцентом. С отступом внутри карточки (T109lm);
        /// при нехватке ширины текст усекается многоточием, а не вылезает.</summary>
        private FrameworkElement PlayerCardContent(UserProfile profile, bool isCurrent)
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

            var used = GameStyle.MakeText("заходил " + FormatLastUsed(profile.LastUsedUtc), 13, GameStyle.Solid(GameStyle.DimColor));
            used.Margin = new Thickness(0, 2, 0, 0);
            used.TextTrimming = TextTrimming.CharacterEllipsis;
            column.Children.Add(used);
            Grid.SetColumn(column, 1);
            row.Children.Add(column);
            return row;
        }
        /// <summary>Круг аватара профиля с первой буквой имени (S67, T71).</summary>
        private static FrameworkElement MakeAvatar(UserProfile profile, double size)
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
        /// <summary>«15.12 13:40» по времени Москвы; любой сбой — время UTC с пометкой (S67, T71).</summary>
        private static string FormatLastUsed(DateTime utc)
        {
            try
            {
                var moscow = TimeZoneInfo.FindSystemTimeZoneById("Russian Standard Time");
                return TimeZoneInfo.ConvertTimeFromUtc(utc, moscow).ToString("dd.MM HH:mm");
            }
            catch (Exception)
            {
                return utc.ToString("dd.MM HH:mm", System.Globalization.CultureInfo.InvariantCulture) + " UTC";
            }
        }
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
            profileStatusText = profile.Name + " · " + MeasuresText(profile); // сводка игрока (S147)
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
            var summary = GameStyle.MakeText(MeasuresText(profile), 0.023 * height, GameStyle.Solid(GameStyle.DimColor));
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
        /// <summary>Строка мерок профиля (S67, T71; specs/player/trial-labels.md, раздел 5): метры в
        /// сантиметры с округлением до целого, без числа образцов (оно в файле профиля); мерок нет —
        /// как они измеряются.</summary>
        private static string MeasuresText(UserProfile profile)
        {
            if (!profile.Reference.IsValid)
            {
                return "Мерки измеряются при входе: встаньте перед сенсором и повторите три движения за призраком";
            }

            var reference = profile.Reference;
            return "Рост " + Cm(reference.HeightM)
                + " см · плечи " + Cm(reference.ShoulderM)
                + " см · таз " + Cm(reference.HipM)
                + " см · руки " + Cm(reference.ArmM)
                + " см · ноги " + Cm(reference.LegM)
                + " см · торс " + Cm(reference.TorsoM) + " см";
        }
        /// <summary>Метры в сантиметрах с округлением до целого (S67, T71).</summary>
        private static string Cm(double meters)
        {
            return Math.Round(meters * 100).ToString("0", System.Globalization.CultureInfo.InvariantCulture);
        }
        /// <summary>Экран «История» (S147, T109ld; рамка редакции 3, T110y3a): полосы нет,
        /// в поле содержания ряд карточек попыток страницами по пять по StripMath.Row(5, W, H,
        /// paged), листание у края (S149) с индикатором на высоте ряда; новые попытки сверху;
        /// строка-карточка — цель жеста и клик мышью, открывает карточку записи попытки.</summary>
        private void RebuildHistory()
        {
            contentPanel.Children.Clear();
            contentRowElements.Clear();
            contentRowButtons.Clear();
            contentRowLabel = null;
            SetBand(false); // полосы нет: поле содержания растянуто (T110y3a)
            historyRowTexts.Clear();
            historyRowButtons.Clear();
            var rows = new List<TrialAttempt>(history);
            rows.Sort((left, right) => right.T.CompareTo(left.T)); // новые сверху (S5, T103d2b)
            var pageCount = (rows.Count + ListRowsPerPage - 1) / ListRowsPerPage;
            if (historyPage >= pageCount)
            {
                historyPage = Math.Max(0, pageCount - 1);
            }

            var start = historyPage * ListRowsPerPage;
            var end = Math.Min(rows.Count, start + ListRowsPerPage);
            var cards = new List<FrameworkElement>();
            for (var i = start; i < end; i++)
            {
                var attempt = rows[i];
                var text = HistoryRowText(attempt);
                var card = MakeRowCard(text, "Открыть карточку записи попытки", Targets.RecordOpen(attempt.Seq)); // команда вместо события (T111f5d2f)
                cards.Add(card);
                historyRowTexts.Add(text);
                historyRowButtons.Add(card);
            }

            PlaceCardsRow(cards, paged: pageCount > 1);
            SetPageIndicator(historyPage < pageCount - 1, historyPage > 0, 0.0, 0.0);
            SetStatusLine("Попыток " + history.Count.ToString(System.Globalization.CultureInfo.InvariantCulture)
                + (pageCount > 1 ? " · страница " + (historyPage + 1).ToString(System.Globalization.CultureInfo.InvariantCulture)
                    + " из " + pageCount.ToString(System.Globalization.CultureInfo.InvariantCulture) : string.Empty));
        }
        /// <summary>Текст строки-карточки попытки (trial-history, раздел 6, T103d2e): время, название
        /// со стилем первым, итог и грубые ошибки; неоконченная — «не окончена».</summary>
        private static string HistoryRowText(TrialAttempt attempt)
        {
            var result = attempt.Done ? Pct(attempt.Total01) : "не окончена";
            return attempt.T.ToLocalTime().ToString("dd.MM HH:mm", System.Globalization.CultureInfo.InvariantCulture)
                + " · " + DanceLabel(attempt)
                + " · " + result
                + " · грубых ошибок " + attempt.Errors.ToString("0", System.Globalization.CultureInfo.InvariantCulture);
        }
        /// <summary>Листание страницы «Истории» (S147, T109ld): шаг −1 или +1, за границей — ничего.</summary>
        private void TurnHistoryPage(int step)
        {
            var page = historyPage + step;
            if (page < 0 || page >= (history.Count + ListRowsPerPage - 1) / ListRowsPerPage)
            {
                return;
            }

            historyPage = page;
            RebuildHistory();
        }
        /// <summary>Экран «Что потренировать» (S147, T109ld; рамка редакции 3, T110y3a):
        /// полосы нет, в поле содержания ряд карточек вариантов страницами по пять по
        /// StripMath.Row(5, W, H, paged), листание у края (S149) с индикатором на высоте
        /// ряда; строка-карточка — цель жеста и клик мышью, открывает карточку записи
        /// варианта. Вариантов нет — целей нет, совет модели или «Пока нечего посоветовать»
        /// читает строка состояния.</summary>
        private void RebuildNextUp()
        {
            contentPanel.Children.Clear();
            contentRowElements.Clear();
            contentRowButtons.Clear();
            contentRowLabel = null;
            SetBand(false); // полосы нет: поле содержания растянуто (T110y3a)
            nextUpRowButtons.Clear();
            recommendRowTexts.Clear();
            var pageCount = (recommendations.Count + ListRowsPerPage - 1) / ListRowsPerPage;
            if (nextUpPage >= pageCount)
            {
                nextUpPage = Math.Max(0, pageCount - 1);
            }

            var start = nextUpPage * ListRowsPerPage;
            var end = Math.Min(recommendations.Count, start + ListRowsPerPage);
            var cards = new List<FrameworkElement>();
            for (var i = start; i < end; i++)
            {
                var pick = recommendations[i];
                var rowText = RecommendRowText(pick);
                var card = MakeRowCard(rowText, "Открыть карточку записи танца", Targets.RecommendOpen(pick.Seq));
                cards.Add(card);
                recommendRowTexts.Add(rowText);
                nextUpRowButtons.Add(card);
            }

            PlaceCardsRow(cards, paged: pageCount > 1);
            SetPageIndicator(nextUpPage < pageCount - 1, nextUpPage > 0, 0.0, 0.0);
            if (recommendations.Count > 0)
            {
                RecommendSectionShown?.Invoke(); // окно ведёт модель: запуск и ответ на советы (раздел 5, T103d2b)
            }

            UpdateNextUpStatusLine();
        }
        /// <summary>Листание страницы «Что потренировать» (S147, T109ld): шаг −1 или +1, за границей — ничего.</summary>
        private void TurnNextUpPage(int step)
        {
            var page = nextUpPage + step;
            if (page < 0 || page >= (recommendations.Count + ListRowsPerPage - 1) / ListRowsPerPage)
            {
                return;
            }

            nextUpPage = page;
            RebuildNextUp();
        }
        /// <summary>Строка состояния «Что потренировать» (trial-history, разделы 5-6, T103d2b):
        /// совет модели или шаблонная фраза, под ним строка-примечание; вариантов нет —
        /// «Пока нечего посоветовать: станцуйте любой танец».</summary>
        private void UpdateNextUpStatusLine()
        {
            if (CurrentScreen != PreGameScreen.NextUp)
            {
                return;
            }

            if (recommendations.Count == 0)
            {
                SetStatusLine("Пока нечего посоветовать: станцуйте любой танец");
                return;
            }

            SetStatusLine(adviceMain + (string.IsNullOrEmpty(adviceNote) ? string.Empty : " · " + adviceNote));
        }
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
        /// <summary>Полное название танца по попытке (trial-history, раздел 6, T103d2e): форму
        /// («Локинг · базовая связка 5», «Брейк · AlphaTeam») даёт одна функция ядра
        /// AdvisorPrompts.RecommendationName — окно название из частей само не составляет.</summary>
        private static string DanceLabel(TrialAttempt attempt)
        {
            return AdvisorPrompts.RecommendationName(
                RecordCatalog.GenreName(attempt.Style),
                attempt.Level == "advanced",
                attempt.Level == "full",
                attempt.TypeNo,
                attempt.Title);
        }
        /// <summary>Доля итога в целых процентах, как в карточке результата («72 %»).</summary>
        private static string Pct(double total01)
        {
            return (total01 * 100.0).ToString("0", System.Globalization.CultureInfo.InvariantCulture) + " %";
        }
        /// <summary>Экран «Мерки» (S147, T109ld; рамка редакции 3, T110y3a): полосы нет,
        /// таблица мерок выбранного игрока в поле содержания, целей нет, кроме шапки;
        /// мерок нет — как они измеряются.</summary>
        private void RebuildMeasures()
        {
            contentPanel.Children.Clear();
            contentRowElements.Clear();
            contentRowButtons.Clear();
            contentRowLabel = null;
            cardsRowElements.Clear();
            SetBand(false); // полосы нет: поле содержания растянуто (T110y3a)
            // таблица стоит в поле содержания: экран мерок переносят из корня прежней рамки
            // (правило перевоза: отвязать от прежнего хозяина перед добавлением)
            TargetButtons.DetachFromParent(measuresScreen);
            contentPanel.Children.Add(measuresScreen);
            measuresScreen.Children.Clear();
            var selected = selectedProfileId == null ? null : ProfileById(selectedProfileId);
            if (selected == null)
            {
                measuresScreen.Children.Add(CenteredText("Выберите профиль или создайте новый", GameStyle.DimColor));
                return;
            }

            var table = new StackPanel
            {
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center,
                Width = 420,
            };
            if (selected.Reference.IsValid)
            {
                var reference = selected.Reference;
                AddMeasureRow(table, "Рост", Cm(reference.HeightM));
                AddMeasureRow(table, "Плечи", Cm(reference.ShoulderM));
                AddMeasureRow(table, "Таз", Cm(reference.HipM));
                AddMeasureRow(table, "Руки", Cm(reference.ArmM));
                AddMeasureRow(table, "Ноги", Cm(reference.LegM));
                AddMeasureRow(table, "Торс", Cm(reference.TorsoM));
            }
            else
            {
                var empty = CenteredText(
                    "Мерки измеряются при входе: встаньте перед сенсором и повторите три движения за призраком",
                    GameStyle.DimColor);
                empty.HorizontalAlignment = HorizontalAlignment.Center;
                table.Children.Add(empty);
            }

            measuresScreen.Children.Add(table);
        }
        /// <summary>Строка таблицы мерок (S147, T109ld): название и значение в сантиметрах.</summary>
        private static void AddMeasureRow(StackPanel table, string label, string cmValue)
        {
            var row = new Grid { Margin = new Thickness(0, 6, 0, 0) };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var name = GameStyle.MakeText(label, 17, GameStyle.Solid(GameStyle.TextColor));
            Grid.SetColumn(name, 0);
            row.Children.Add(name);
            var value = GameStyle.MakeText(cmValue + " см", 17, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
            Grid.SetColumn(value, 1);
            row.Children.Add(value);
            table.Children.Add(row);
        }
        /// <summary>Текст по центру строки (S147, T109ld).</summary>
        private static TextBlock CenteredText(string text, Color color)
        {
            var label = GameStyle.MakeText(text, 15, GameStyle.Solid(color));
            label.TextWrapping = TextWrapping.Wrap;
            label.HorizontalAlignment = HorizontalAlignment.Center;
            label.VerticalAlignment = VerticalAlignment.Center;
            return label;
        }
        /// <summary>Экран «Изменить» (S147, T109ld; рамка редакции 3, T110y2): поле имени
        /// (мышь и клавиатура, S100) в поле содержания, полоса из четырёх «Цвет ›»,
        /// «Перезаписать мерки», «Сохранить», «Отмена». «Сохранить» доступна, пока имя
        /// не пустое (S67, T71).</summary>
        private void RebuildProfileEdit()
        {
            contentPanel.Children.Clear();
            contentRowElements.Clear();
            contentRowButtons.Clear();
            contentRowLabel = null;
            var profile = editingProfileId == null ? null : ProfileById(editingProfileId);

            // Полоса «Изменить» с командами (T111f5d2f, T111f5d2z1): мышь и жест ведёт таблица
            // переходов, своих обработчиков нет; «Сохранить» одна на ProfileCreated и
            // ProfileEdited — путь решает действие окна; «Перезаписать мерки» зовёт
            // Ritual.RemeasureMeasures, «Отмена» — мост Profile.EditCancel: закрывает
            // профиль или ведёт назад, путь решает действие окна.
            SetBand(false,
                new BandItem("Цвет ›", CommandKind.Press, Targets.ProfileColours),
                new BandItem("Перезаписать мерки", CommandKind.Press, Targets.RemeasureMeasures),
                new BandItem("Сохранить", CommandKind.Press, Targets.ProfileSave),
                new BandItem("Отмена", CommandKind.Press, Targets.ProfileEditCancel));
            editorSaveButton = bandButtons.Count > 2 ? bandButtons[2] : null; // доступность ведёт имя (S67)
            profileCancelButton = bandButtons.Count > 3 ? bandButtons[3] : null; // проверка регрессии «отмена карточки места» (T107c3)
            if (bandButtons.Count > 1)
            {
                // «Перезаписать мерки» доступна при работающем сенсоре (S67, T71)
                bandButtons[1].IsEnabled = profile != null && sensorRunning;
                bandButtons[1].Opacity = bandButtons[1].IsEnabled ? 1.0 : 0.4;
            }

            BuildEditorContent(profile); // поле имени и строка мерок в поле содержания (S147)

            // поле имени: текст из правки переживает перестройки
            if (editorNameField != null)
            {
                editorNameField.Text = editorName;
            }

            UpdateSaveAvailability();
        }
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
            var measuresText = profile == null ? "Мерок появятся после входа" : MeasuresText(profile);
            var measures = GameStyle.MakeText(measuresText, 0.023 * height, GameStyle.Solid(GameStyle.DimColor));
            measures.Margin = new Thickness(0, 0.012 * height, 0, 0);
            measures.TextWrapping = TextWrapping.Wrap;
            column.Children.Add(measures);
            contentPanel.Children.Add(column);
        }
        /// <summary>Экран «Цвет» (S147, T109ld; рамка редакции 3, T110y2): полоса из шести
        /// пятен палитры (заливка цветом, выбранное с рамкой акцента); выбор возвращает
        /// на «Изменить» (S147).</summary>
        private void RebuildProfileColours()
        {
            contentPanel.Children.Clear();
            contentRowElements.Clear();
            contentRowButtons.Clear();
            contentRowLabel = null;
            var items = new List<BandItem>();
            for (var i = 0; i < ProfilePalette.Length; i++)
            {
                var index = i;
                // пятна полосы: содержимое-View у каждого (пустое), у выбранного надпись
                // «Выбран» — путь регрессии и голоса; рамку акцента ставит разметка ниже
                items.Add(new BandItem(string.Empty, CommandKind.Press, Targets.ProfileColour(index),
                    index == editorColorIndex ? SelectedSpotLabel() : new Grid(), index == editorColorIndex));
            }

            SetBand(false, items.ToArray());
            for (var i = 0; i < bandButtons.Count && i < ProfilePalette.Length; i++)
            {
                bandButtons[i].Background = ColorBrush(ProfilePalette[i]); // заливка цветом (T110y2)
                if (i == editorColorIndex)
                {
                    bandButtons[i].BorderBrush = GameStyle.Solid(GameStyle.AccentColor); // рамка акцента
                    bandButtons[i].BorderThickness = new Thickness(3);
                }
            }

            var profile = editingProfileId == null ? null : ProfileById(editingProfileId);
            SetStatusLine(profile == null ? "Цвет профиля" : "Цвет профиля " + profile.Name);
        }
        /// <summary>Надпись «Выбран» на выбранном пятне «Цвета» (S147, T110y2): по центру кнопки.</summary>
        private static TextBlock SelectedSpotLabel()
        {
            var label = GameStyle.MakeText("Выбран", 18, GameStyle.Solid(GameStyle.AccentTextColor), semiBold: true);
            label.TextAlignment = TextAlignment.Center;
            label.VerticalAlignment = VerticalAlignment.Center;
            label.HorizontalAlignment = HorizontalAlignment.Center;
            return label;
        }
        /// <summary>Экран «Удалить» (S147, T109ld; рамка редакции 3, T110y2): текст подтверждения
        /// в поле содержания, полоса из двух «Удалить», «Отмена» (trial-history, S4).</summary>
        private void RebuildProfileDelete()
        {
            contentPanel.Children.Clear();
            contentRowElements.Clear();
            contentRowButtons.Clear();
            contentRowLabel = null;
            var profile = deleteProfileId == null ? null : ProfileById(deleteProfileId);

            // «Удалить» и «Отмена» с командами (T111f5d2f): мышь и жест ведёт таблица
            // переходов, своих обработчиков нет; прежние действия кнопок —
            // ConfirmProfileDelete и CancelProfileDelete, зовёт действие окна.
            SetBand(false,
                new BandItem("Удалить", CommandKind.Press, Targets.ProfileDelete),
                new BandItem("Отмена", CommandKind.Press, Targets.ProfileDeleteCancel));
            if (bandButtons.Count > 0 && bandButtons[0].Content is TextBlock deleteLabel)
            {
                deleteLabel.Foreground = GameStyle.Solid(Color.FromRgb(0xE5, 0x39, 0x35)); // красная кнопка, как прежде (S67, T71)
            }

            // текст подтверждения в поле содержания (S147, T110y2)
            var height = LayoutHeight;
            var text = GameStyle.MakeText(
                "Удалить профиль " + (profile == null ? string.Empty : profile.Name)
                + "? История попыток профиля будет удалена.",
                0.028 * height, GameStyle.Solid(GameStyle.TextColor));
            text.TextAlignment = TextAlignment.Center;
            text.TextWrapping = TextWrapping.Wrap;
            text.VerticalAlignment = VerticalAlignment.Center;
            text.HorizontalAlignment = HorizontalAlignment.Center;
            text.Margin = new Thickness(0.12 * height, 0, 0.12 * height, 0);
            contentPanel.Children.Add(text);
        }
        /// <summary>«Удалить» подтверждения как действие таблицы (T111f5d2f): прежнее действие
        /// кнопки — наружу идентификатор удаляемого профиля (окно удаляет профиль и историю),
        /// затем список «Кто играет».</summary>
        internal void ConfirmProfileDelete()
        {
            if (deleteProfileId != null)
            {
                ProfileDeleted?.Invoke(deleteProfileId); // окно удаляет профиль и его историю (trial-history, S4)
            }

            deleteProfileId = null;
            Show(PreGameScreen.Profiles); // список перестроен SetProfiles: профиль удалён
        }
        /// <summary>«Отмена» подтверждения как действие таблицы (T111f5d2f): прежнее действие
        /// кнопки — сброс выбранного на удаление и возврат на «Профиль».</summary>
        internal void CancelProfileDelete()
        {
            deleteProfileId = null;
            Show(PreGameScreen.Profile);
        }
        /// <summary>«Сохранить» редактора как действие таблицы (T111f5d2f): прежнее действие
        /// кнопки — SaveEditor с профилем правки; профиль вычисляется здесь, у шага его нет.</summary>
        internal void SaveEditorFromBand()
        {
            SaveEditor(editingProfileId == null ? null : ProfileById(editingProfileId));
        }
        /// <summary>Пятно палитры экрана «Цвет» как действие таблицы (T111f5d2z1): прежнее
        /// тело кнопки — запомнить цвет и вернуться на «Изменить».</summary>
        internal void PickEditorColour(int index)
        {
            editorColorIndex = index;
            Show(PreGameScreen.ProfileEdit); // выбор возвращает на «Изменить» (S147)
        }
        /// <summary>«Отмена» и «‹ Назад» экрана «Изменить» (S147, T109ld): правка и создание со
        /// списка возвращают на свой уровень, создание со входа закрывает экраны профилей,
        /// карточка места входа вдвоём ведёт на вход вдвоём (trial-duel, раздел 4, T107c3).</summary>
        internal void CancelEditor()
        {
            if (editBackCloses || loginDuoCreateMode)
            {
                ProfileClosed?.Invoke(); // окно ведёт на вход или вход вдвоём (S67, T107c3)
                return;
            }

            editingProfileId = null;
            Show(editBack);
        }
        /// <summary>Строка варианта (trial-history, раздел 6, T103d2b, T103d2e): «Локинг · базовая
        /// связка 3: есть прогресс, стоит закрепить. Последняя оценка 64 %, попыток 5»; у варианта
        /// без попыток вместо второго предложения «ещё не танцевали».</summary>
        private string RecommendRowText(Recommendation pick)
        {
            var dance = FindDanceRef(pick.Seq);
            var title = dance != null ? DanceRefTitle(dance) : pick.Seq;
            var reason = Recommendations.RecommendationReasonText(pick.Reason);
            var numbers = pick.Attempts > 0 && !double.IsNaN(pick.LastTotal01)
                ? "Последняя оценка " + Pct(pick.LastTotal01) + ", попыток "
                    + pick.Attempts.ToString("0", System.Globalization.CultureInfo.InvariantCulture)
                : "ещё не танцевали";
            return title + ": " + reason + ". " + numbers;
        }
        /// <summary>Полное название танца каталога (trial-history, раздел 6, T103d2e): форму со
        /// стилем первым («Локинг · базовая связка 3», «Брейк · AlphaTeam») даёт одна функция
        /// ядра AdvisorPrompts.RecommendationName, как в списке истории и образце модели.</summary>
        internal static string DanceRefTitle(DanceRef dance)
        {
            return AdvisorPrompts.RecommendationName(dance);
        }
        /// <summary>Танец каталога рекомендаций с заданным seq; нет — null.</summary>
        private DanceRef? FindDanceRef(string seq)
        {
            foreach (var dance in recommendCatalog)
            {
                if (dance.Seq == seq)
                {
                    return dance;
                }
            }

            return null;
        }
        /// <summary>«Сохранить» экрана «Изменить» (S67, T71; S147, T109ld): наружу уходят имя с
        /// обрезанными краями и выбранный цвет. У правки окно возвращает на «Профиль»; новый
        /// профиль окно ведёт само — после входа главное меню или обучение, карточка места
        /// входа вдвоём возвращает на вход вдвоём (T107c3).</summary>
        private void SaveEditor(UserProfile? profile)
        {
            var name = editorNameField == null ? string.Empty : editorNameField.Text.Trim();
            if (name.Length == 0)
            {
                return;
            }

            var colorHex = ProfilePalette[editorColorIndex];
            editingProfileId = null;
            if (profile != null)
            {
                ProfileEdited?.Invoke(profile.Id, name, colorHex);
                Show(PreGameScreen.Profile); // правка сохранена, сводка обновлена (S147, T109ld)
            }
            else
            {
                ProfileCreated?.Invoke(name, colorHex); // экран ведёт окно: меню, обучение или вход вдвоём
            }
        }
        /// <summary>«Сохранить» доступна, пока имя не пустое и не из одних пробелов (S67, T71).</summary>
        private void UpdateSaveAvailability()
        {
            if (editorSaveButton != null)
            {
                var name = editorNameField == null ? string.Empty : editorNameField.Text;
                editorSaveButton.IsEnabled = name.Trim().Length > 0;
            }
        }
        /// <summary>Кисть цвета профиля из строки «#7FD3FF» (S67, T68).</summary>
        private static Brush ColorBrush(string colorHex)
        {
            return GameStyle.Solid((Color)ColorConverter.ConvertFromString(colorHex));
        }

        // --- T111f8pg: члены перенесены сюда из PreGameChrome.cs по основному месту использования, текст без изменений ---
        /// <summary>Кнопки полосы в порядке SetBand (T110y1) (подвид `BandFrame`, T111f8l).</summary>
        private List<Button> bandButtons => band.BandButtons;
        /// <summary>Надписи кнопок полосы в порядке (T110y1); перестраивает SetBand
        /// (подвид `BandFrame`, T111f8l).</summary>
        private IReadOnlyList<string> bandTitles => band.BandTitles;
        /// <summary>Экран «Мерки» (S147, T109ld): таблица мерок выбранного игрока, целей нет,
        /// кроме шапки; содержимое перестраивает RebuildMeasures.</summary>
        private readonly Grid measuresScreen = new Grid { Visibility = Visibility.Collapsed };
        /// <summary>Хранилище профилей из последнего SetProfiles (S67, T71).</summary>
        private ProfileStoreState profileState = ProfileStoreState.Empty;
        /// <summary>Выбранный игрок экранов профилей; хранится, пока такой профиль есть (S67, T71).</summary>
        private string? selectedProfileId;
        /// <summary>Профиль в режиме правки; null — создаётся новый профиль (S67, T71).</summary>
        private string? editingProfileId;
        /// <summary>Профиль, для которого открыто подтверждение удаления (S67, T71).</summary>
        private string? deleteProfileId;
        /// <summary>Цвет в правке: индекс палитры ProfilePalette (S67, T71).</summary>
        private int editorColorIndex;
        /// <summary>Куда ведёт «‹ Назад» с экрана «Изменить» (S147, T109ld): «Профиль» у правки
        /// существующего, «Кто играет» у создания со списка, у создания со входа закрытие экрана.</summary>
        private PreGameScreen editBack = PreGameScreen.Profile;
        /// <summary>Правка открыта со входа или карточки места входа вдвоём (T107c3): «Отмена» и
        /// «‹ Назад» закрывают экраны профилей, куда ведёт окно (ProfileClosed).</summary>
        private bool editBackCloses;
        /// <summary>Кнопок на странице полосы «Кто играет» (S147, редакция 3, T110y2):
        /// карточки игроков и последней кнопкой «Новый профиль», страницы по пять.</summary>
        private const int ProfilesPerPage = 5;
        /// <summary>Показанная страница «Кто играет» с нуля (S147): входу на экран открывает первую.</summary>
        private int profilesPage;
        /// <summary>Показанная страница «Истории» с нуля (S147): входу на экран открывает первую.</summary>
        private int historyPage;
        /// <summary>Показанная страница «Что потренировать» с нуля (S147): входу на экран открывает первую.</summary>
        private int nextUpPage;
        /// <summary>Строк-карточек на странице «Истории» и «Что потренировать» (S147; рамка
        /// редакции 3, T110y3a): пять в ряду поля содержания, листание у края (S149).</summary>
        private const int ListRowsPerPage = 5;
        /// <summary>Имена карточек игроков показанной страницы в порядке показа (S147); перестраивает RebuildProfiles.</summary>
        private readonly List<string> profileCardNames = new List<string>();
        /// <summary>Кнопки-карточки игроков показанной страницы по имени профиля (S147); для регрессии.</summary>
        private readonly Dictionary<string, Button> profileCardButtons = new Dictionary<string, Button>();
        /// <summary>Имя карточки текущего игрока из последнего RebuildProfiles (S147): текущий отмечен; нет — null.</summary>
        private string? markedProfileCard;
        /// <summary>Сводка игрока в строке состояния «Профиля» из последнего RebuildProfile (S147).</summary>
        private string profileStatusText = string.Empty;
        /// <summary>Тексты строк-карточек «Истории» показанной страницы в порядке показа (S147);
        /// перестраивает RebuildHistory.</summary>
        private readonly List<string> historyRowTexts = new List<string>();
        /// <summary>Кнопки-строки «Истории» показанной страницы в порядке показа (S147); для регрессии.</summary>
        private readonly List<Button> historyRowButtons = new List<Button>();
        /// <summary>Кнопки-строки «Что потренировать» показанной страницы в порядке показа (S147); для регрессии.</summary>
        private readonly List<Button> nextUpRowButtons = new List<Button>();
        /// <summary>История попыток профиля из последнего SetHistory (trial-history, раздел 6, T103d2a):
        /// экран «История» и строка карточки записи; порядок времени — как прислало окно.</summary>
        private IReadOnlyList<TrialAttempt> history = Array.Empty<TrialAttempt>();
        /// <summary>Варианты «Что потренировать дальше» из последнего SetRecommendations (trial-history,
        /// раздел 6, T103d2b) и каталог танцев для названий строк.</summary>
        private IReadOnlyList<Recommendation> recommendations = Array.Empty<Recommendation>();
        private readonly List<DanceRef> recommendCatalog = new List<DanceRef>();
        /// <summary>Пояснение под вариантами (trial-history, разделы 5-6, T103d2b): шаблонная фраза или
        /// текст модели и строка-примечание («Модель загружается…»); держится между сборками экрана,
        /// чтобы ответ модели пережил перестройку; читает строка состояния «Что потренировать».</summary>
        private string adviceMain = string.Empty;
        private string? adviceNote;
        /// <summary>Тексты строк-карточек «Что потренировать» последней сборки; проверка регрессии (T103d2b).</summary>
        private readonly List<string> recommendRowTexts = new List<string>();
        private Button? profileCancelButton;
        /// <summary>Поле имени в панели правки; доступность «Сохранить» ведётся по его тексту (S67, T71).</summary>
        private TextBox? editorNameField;
        /// <summary>Кнопка «Сохранить» в панели правки (S67, T71).</summary>
        private Button? editorSaveButton;
        /// <summary>Ряд целей над карточкой записи (S145, T110y2): кнопки «Один», «Вдвоём»,
        /// «‹»/«›» исполнений (подвид `BandFrame`, T111f8l); партиалы вида читают напрямую.</summary>
        private List<Button> contentRowButtons => band.ContentRowButtons;
        /// <summary>Элементы ряда содержания в порядке слотов (кнопки, подпись-не-цель,
        /// пустые слоты — null) (подвид `BandFrame`, T111f8l).</summary>
        private List<FrameworkElement?> contentRowElements => band.ContentRowElements;
        /// <summary>Карточка игрока «Профиля» в поле содержания (S147, T110y2): строит
        /// BuildProfileCard.</summary>
        private Border? profileCard;
    }
}
