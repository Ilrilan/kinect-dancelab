// T68: экраны до трека в игровом оформлении — шапка и экран библиотеки.
// T69: карточка записи с полосой поз, показателями и кнопками «Назад»/«Старт».
// T71: экран профиля — список, создание, правка, удаление.
// T72a: экран входа — сцена с призраком-руководителем и блок состояния ритуала.
// T109lb: сетка под жесты («Считалка» specs/player/trial-layout-gesture.md), шапка с «‹ Назад»
// и плашкой профиля, главное меню, экраны «Стиль» и «Записи» с листанием; «Библиотека» разделена.
// T109lb2: плашки шапки сдвинуты от боковых краёв окна — центр зоны плашки не ближе
// 0,125 высоты окна к краю, зоны не обрезаны боками (обрезка верхним краем осталась).
// Спека: specs/player/trial-pre-game.md (S58, S59, S63, S64, S65, S67, S70),
// specs/player/trial-layout-gesture.md (S140-S144, «Считалка», контракт «Проба: экраны»).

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
using DanceLab.Core.Gestures;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;

namespace PlayerTrial
{
    /// <summary>
    /// Экраны до трека (S64, S140): вход, главное меню, стиль, записи стиля, карточка записи,
    /// профиль, обучение; заглушки экранов сцены из главного меню.
    /// </summary>
    internal enum PreGameScreen
    {
        Login,
        /// <summary>Главное меню (S140, T109lb): пять кнопок в ряд 1.</summary>
        Menu,
        /// <summary>Стиль (S143, T109lb): все стили страницами по восемь.</summary>
        Styles,
        /// <summary>Записи стиля (S144, T109lb): вкладки класса и пять карточек; место «Библиотеки».</summary>
        Records,
        Record,
        Profile,
        /// <summary>Обучение жестам (specs/player/trial-gesture-menu.md, S80).</summary>
        Tutorial,
        /// <summary>Заглушка экранов сцены («В разработке»); наполнит блок сцены (trial-scene.md).</summary>
        Stub,
    }

    /// <summary>
    /// Экраны до трека в игровом оформлении (specs/player/trial-pre-game.md, S64, S65, S67, S70, T68-T71;
    /// specs/player/trial-layout-gesture.md, «Считалка», контракт, T109lb): корневая сетка строк
    /// 17/10/25/10/25/13, шапка с «‹ Назад» и плашкой профиля, главное меню, экраны «Стиль» и
    /// «Записи» с крупными целями и листанием, карточка записи с полосой поз, рядом исполнений
    /// и показателями, экран профиля — список, создание, правка и удаление.
    /// Кодом, без XAML, в стиле GameStyle.
    /// </summary>
    internal sealed class PreGameChrome
    {
        /// <summary>Корень экранов до трека: сетка строк 17/10/25/10/25/13 (шапка, зазор, ряд 1,
        /// зазор, ряд 2, строка состояния), «Считалка» specs/player/trial-layout-gesture.md.</summary>
        private readonly Grid root = new Grid { Background = GameStyle.StageBrush() };

        /// <summary>Содержание окна прежних экранов: карточка записи, профиль, обучение;
        /// строится в строках 2-5 (ниже шапки).</summary>
        private readonly Grid content = new Grid();

        /// <summary>Ряд 1 сетки (0,27-0,52 H): цели главного меню, стилей и вкладок записей.</summary>
        private readonly Grid row1Grid;

        /// <summary>Ряд 2 сетки (0,62-0,87 H): цели стилей, карточки записей.</summary>
        private readonly Grid row2Grid;

        /// <summary>Строка состояния под рядами (ниже 0,87 H целей нет, «Считалка»); подсказки окна.</summary>
        private readonly TextBlock statusHint = GameStyle.MakeText(string.Empty, 15, GameStyle.Solid(GameStyle.DimColor));

        /// <summary>Заглушка экранов сцены из главного меню: «В разработке», целей нет, кроме шапки.</summary>
        private readonly Grid stubScreen = new Grid { Visibility = Visibility.Collapsed };

        /// <summary>Заголовок заглушки: пункт главного меню, которым она открыта.</summary>
        private string stubTitle = string.Empty;

        /// <summary>Число колонок в ряду сетки: пять, или четыре, если колонка вышла меньше 0,25 H
        /// (окно уже, чем 1,65 к 1, «Считалка»); пересчитывает UpdateGridMetrics.</summary>
        private int gridColumns = 5;

        /// <summary>«‹ Назад» шапки (S142): плашка с текстом уровня; на входе и в главном меню скрыта.</summary>
        private readonly Button backButton = MakePlateButton();

        /// <summary>Экран карточки записи: панель строит SetRecord (S65, T69); раскладку под сетку
        /// делает T109lc.</summary>
        private readonly Grid recordScreen = new Grid { Visibility = Visibility.Collapsed };

        /// <summary>Экран входа (S58, S63, T72a): слева сцена с призраком-руководителем, справа блок состояния;
        /// занимает всё окно, шапки на входе нет.</summary>
        private readonly Grid loginScreen = new Grid { Visibility = Visibility.Collapsed };

        /// <summary>Экран профиля (S67, T71): слева столбец списка 440, справа панель 640, внизу справа «Назад»;
        /// раскладку под сетку делает T109ld.</summary>
        private readonly Grid profileScreen = new Grid { Visibility = Visibility.Collapsed };

        /// <summary>Список профилей слева: строки перестраивает SetProfiles (S67, T71).</summary>
        private readonly StackPanel profileListPanel = new StackPanel();

        /// <summary>Панель справа: содержимое перестраивает RebuildProfilePanel (S67, T71).</summary>
        private readonly Border profilePanel = GameStyle.MakePlate();

        /// <summary>Кнопка «Перезаписать мерки» в панели правки; доступность ведёт SetSensor (S67, T71).</summary>
        private Button? remeasureButton;

        /// <summary>Заголовок экрана в центре шапки (S142): между «‹ Назад» и плашкой профиля.</summary>
        private readonly TextBlock breadcrumbs = new TextBlock
        {
            FontSize = 26,
            Foreground = GameStyle.Solid(GameStyle.TextColor),
            FontWeight = FontWeights.SemiBold,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
        };

        /// <summary>Плашка профиля в шапке; содержимое строит SetProfiles (S64).</summary>
        private readonly Button profileButton = MakePlateButton();

        /// <summary>Правый ряд шапки: голос, звук обучения, плашка профиля, отладка; отступ
        /// от правого края ведёт UpdatePlateOffsets (T109lb2).</summary>
        private readonly StackPanel headerRightPanel;

        /// <summary>Кнопка отладки «⚙» шапки: стоит правее плашки профиля, её ширина и отступ
        /// входят в подсчёт отступа плашки от края (T109lb2).</summary>
        private readonly Button headerGearButton;

        /// <summary>Записи каталога из последнего SetRecords (S64).</summary>
        private List<RecordEntry> records = new List<RecordEntry>();

        /// <summary>Выбранный стиль из последнего SetRecords/SetGenre (S64).</summary>
        private string genreCode = "LO";

        /// <summary>Выбранная вкладка класса (T95, раздел 6): true — «Продвинутые», false — «Базовые»;
        /// SetGenre выбор класса сохраняет (раздел 3).</summary>
        private bool classAdvanced;

        /// <summary>Выбран класс «Полные» (T95, SetClass; T98, раздел 12): вкладка показывает
        /// карточки танцев — по одной на запись Full.</summary>
        private bool classFull;

        /// <summary>Число карточек записей на странице (S144): пять в ряду 2.</summary>
        private const int CardsPerPage = 5;

        /// <summary>Стилей на странице экрана «Стиль» (S143): ряд 1 пять, ряд 2 три.</summary>
        private const int StylesPerPage = 8;

        /// <summary>Показанная страница стилей с нуля (S143): входу на экран открывает первую.</summary>
        private int stylesPage;

        /// <summary>Показанная страница карточек записей с нуля (S144, T98): входу на экран,
        /// смене стиля и класса открывает первую страницу.</summary>
        private int recordsPage;

        /// <summary>Заголовки карточек показанной страницы в порядке показа (S144; T98, пункт 10).</summary>
        private readonly List<string> cardTitles = new List<string>();

        /// <summary>Текст «Страница k из m» карточек записей из последнего RebuildRecords;
        /// для журнала регрессии, на экране не показывается.</summary>
        private string pageText = string.Empty;

        /// <summary>Кнопка «‹» листания карточек записей (S144); одной страницы нет — null.</summary>
        private Button? pagePrevButton;

        /// <summary>Кнопка «›» листания карточек записей (S144); одной страницы нет — null.</summary>
        private Button? pageNextButton;

        /// <summary>Кнопка «‹» листания стилей (S143); одной страницы нет — null.</summary>
        private Button? stylesPrevButton;

        /// <summary>Кнопка «›» листания стилей (S143); одной страницы нет — null.</summary>
        private Button? stylesNextButton;

        /// <summary>Названия кнопок стилей показанной страницы в порядке (S143); перестраивает RebuildStyles.</summary>
        private readonly List<string> styleButtonTitles = new List<string>();

        /// <summary>Название выбранной кнопки стиля из последнего RebuildStyles (S143); нет — null.</summary>
        private string? selectedStyleButtonTitle;

        /// <summary>Текущий экран из последнего Show (S64, T72a): нужен тику окна.</summary>
        public PreGameScreen CurrentScreen { get; private set; } = PreGameScreen.Login;

        /// <summary>Код выбранного стиля библиотеки (S64, T76).</summary>
        public string CurrentGenre => genreCode;

        /// <summary>Экран, с которого открыты профили: «Назад» возвращает на него (S67, T72a).</summary>
        public PreGameScreen ProfileReturnScreen { get; private set; } = PreGameScreen.Records;

        /// <summary>Запись из последнего SetRecord; нет — карточка пуста (S65, T69).</summary>
        private RecordEntry? currentRecord;

        /// <summary>Исполнения связки из последнего SetTakes (T95, раздел 7); пусто — ряда нет.</summary>
        private IReadOnlyList<RecordEntry> takes = new List<RecordEntry>();

        /// <summary>Текущее исполнение из последнего SetTakes: подсветка ряда (T95, раздел 7).</summary>
        private RecordEntry? takeCurrent;

        /// <summary>Подписи кнопок ряда «Исполнение» из последнего RebuildTakesRow (T96).</summary>
        private readonly List<string> takeButtonTitles = new List<string>();

        /// <summary>Ряд «Исполнение» карточки записи (T95, раздел 7): панель строит RebuildRecord,
        /// содержимое перестраивает RebuildTakesRow; одно исполнение — ряд скрыт.</summary>
        private StackPanel? takesRow;

        /// <summary>Ряд «Скорость» карточки записи (S92, T93): панель строит RebuildRecord заново
        /// при каждой сборке карточки, содержимое перестраивает RebuildSpeedRow.</summary>
        private StackPanel? speedRow;

        /// <summary>Ряд «Скорость» одной строкой — подпись и ступени вместе (S92, T93b): панель
        /// строит RebuildRecord заново при каждой сборке карточки; для проверки регрессии.</summary>
        private StackPanel? speedLine;

        /// <summary>Строка «Сложность» карточки записи (S65, T93b): панель строит RebuildRecord
        /// заново при каждой сборке карточки; для проверки регрессии.</summary>
        private StackPanel? difficultyRow;

        /// <summary>Скорость из последнего SetSpeed; вне ступеней — null, ни одна кнопка не подсвечена (S92, T93).</summary>
        private double? shownSpeed;

        /// <summary>Хранилище профилей из последнего SetProfiles (S67, T71).</summary>
        private ProfileStoreState profileState = ProfileStoreState.Empty;

        /// <summary>Выбранная в списке строка профиля; хранится, пока такой профиль есть (S67, T71).</summary>
        private string? selectedProfileId;

        /// <summary>Вид правой панели экрана профиля (S67, T71).</summary>
        private ProfilePanelMode profilePanelMode = ProfilePanelMode.Nothing;

        /// <summary>Профиль в режиме правки; null — создаётся новый профиль (S67, T71).</summary>
        private string? editingProfileId;

        /// <summary>Профиль, для которого открыто подтверждение удаления (S67, T71).</summary>
        private string? deleteProfileId;

        /// <summary>Имя в поле правки: переживает перестроение панели при выборе цвета (S67, T71).</summary>
        private string editorName = string.Empty;

        /// <summary>Цвет в панели правки: индекс палитры ProfilePalette (S67, T71).</summary>
        private int editorColorIndex;

        /// <summary>Сенсор запущен из последнего SetSensor: доступна кнопка «Перезаписать мерки» (S67, T71).</summary>
        private bool sensorRunning;

        /// <summary>История попыток профиля из последнего SetHistory (trial-history, раздел 6, T103d2a):
        /// раздел «История» и строка карточки записи; порядок времени — как прислало окно.</summary>
        private IReadOnlyList<TrialAttempt> history = Array.Empty<TrialAttempt>();

        /// <summary>Выбранный в разделе «История» танец; null — «Все танцы» (trial-history, раздел 6).</summary>
        private string? historyDanceKey;

        /// <summary>Варианты «Что потренировать дальше» из последнего SetRecommendations (trial-history,
        /// раздел 6, T103d2b) и каталог танцев для названий строк.</summary>
        private IReadOnlyList<Recommendation> recommendations = Array.Empty<Recommendation>();

        private readonly List<DanceRef> recommendCatalog = new List<DanceRef>();

        /// <summary>Пояснение под вариантами (trial-history, разделы 5-6, T103d2b): шаблонная фраза или
        /// текст модели и строка-примечание («Модель загружается…»); держится между сборками панели,
        /// чтобы ответ модели пережил перестройку раздела.</summary>
        private string adviceMain = string.Empty;

        private string? adviceNote;

        private TextBlock? adviceMainText;

        private TextBlock? adviceNoteText;

        /// <summary>Заголовок раздела рекомендаций последней сборки: по нему RecommendIntoView
        /// показывает раздел на снимке profile-recommend (trial-history, раздел 7).</summary>
        private FrameworkElement? recommendSectionHead;

        /// <summary>Строка роста выбранного танца последней сборки: верх блока роста на снимке
        /// profile-history (trial-history, раздел 7, T103d2c); для регрессии прокрутки (T103d2d).</summary>
        private FrameworkElement? historyGrowthHead;

        /// <summary>Рисунок итогов выбранного танца последней сборки: последний элемент блока
        /// роста, по нему HistoryGrowthIntoView прокручивает панель (trial-history, раздел 7, T103d2d).</summary>
        private FrameworkElement? historyGrowthTail;

        /// <summary>Тексты строк рекомендаций последней сборки раздела; проверка регрессии (T103d2b).</summary>
        private readonly List<string> recommendRowTexts = new List<string>();

        /// <summary>Названия кнопок выбора танцев раздела «История» в порядке показа; проверка
        /// регрессии «первый танец самый недавно танцеванный» (T103d2b).</summary>
        private readonly List<string> historyDanceOrder = new List<string>();

        /// <summary>Кнопки выбора танцев раздела «История» последней сборки («Все танцы» и танцы):
        /// по ним регрессия проверяет, что название не обрезано шириной кнопки (T103d2c).</summary>
        private readonly List<Button> historyDanceButtons = new List<Button>();

        /// <summary>Прокручиваемый контейнер панели сведений: высоту ограничивает SizeChanged
        /// экрана профиля, чтобы низ панели был выше кнопки «Назад» (trial-history, раздел 6, T103d2b).</summary>
        private ScrollViewer? detailsScroll;

        /// <summary>Кнопка «Назад» экрана профиля; проверка регрессии «панель выше кнопки» (T103d2b).</summary>
        private Button? profileBackButton;

        private Button? profileCancelButton;

        /// <summary>Поле имени в панели правки; доступность «Сохранить» ведётся по его тексту (S67, T71).</summary>
        private TextBox? editorNameField;

        /// <summary>Кнопка «Сохранить» в панели правки (S67, T71).</summary>
        private Button? editorSaveButton;

        /// <summary>Сцена входа (S63, T72a): призрак-руководитель и силуэт человека одним GhostCanvas.</summary>
        private readonly GhostCanvas loginScene;

        /// <summary>Заголовок блока состояния входа (S63, T72a).</summary>
        private readonly TextBlock loginHeading;

        /// <summary>Строка пояснения под заголовком входа (S63, T72a).</summary>
        private readonly TextBlock loginNote;

        /// <summary>Цифра счёта руководителя (S63, T72a).</summary>
        private readonly TextBlock loginDigit;

        /// <summary>Подпись счёта рядом с цифрой (S63, T72a).</summary>
        private readonly TextBlock loginDigitCaption;

        /// <summary>Полоса прогресса человека: заполнение меняет UpdateLoginState (S63, T72a).</summary>
        private readonly Border loginProgress;

        /// <summary>Ряд кнопок входа: перестраивает UpdateLoginState (S63, T72a).</summary>
        private readonly StackPanel loginButtons;

        // Вход вдвоём (specs/player/trial-duel.md, раздел 4, T107c): вторая сцена — человек слева,
        // призрак-руководитель в центре, человек справа; блок состояния на две строки «Слева/Справа»,
        // полосы прогресса мест и кнопки «Играть вдвоём»/«Войти одному».
        private readonly Border loginSceneFrame;

        private readonly Border loginDuoSceneFrame;

        private readonly GhostCanvas loginDuoLeft;

        private readonly GhostCanvas loginDuoCenter;

        private readonly GhostCanvas loginDuoRight;

        private readonly StackPanel loginDuoPanel = new StackPanel { Visibility = Visibility.Collapsed };

        private readonly TextBlock duoLeftLine = GameStyle.MakeText(string.Empty, 18, GameStyle.Solid(GameStyle.TextColor));

        private readonly TextBlock duoRightLine = GameStyle.MakeText(string.Empty, 18, GameStyle.Solid(GameStyle.TextColor));

        private readonly Border duoLeftBar;

        private readonly Border duoRightBar;

        private readonly Button duoPlayButton;

        private readonly Button duoLeftSoloButton;

        private readonly Button duoRightSoloButton;

        /// <summary>Ряд строки места: строка «Слева/Справа» и «Войти одному» (T107c2); перестраивает UpdateLoginDuo.</summary>
        private readonly StackPanel duoLeftRow = new StackPanel { Orientation = Orientation.Horizontal };

        private readonly StackPanel duoRightRow = new StackPanel { Orientation = Orientation.Horizontal };

        /// <summary>Ряд кнопок результата места под строкой: «Это я», «Выбрать профиль», «Новый профиль» (T107c2).</summary>
        private readonly StackPanel duoLeftExtra = new StackPanel { Orientation = Orientation.Horizontal };

        private readonly StackPanel duoRightExtra = new StackPanel { Orientation = Orientation.Horizontal };

        /// <summary>Кнопки места (trial-duel, раздел 4, T107c2): None — счёт идёт, Solo — «Войти одному»,
        /// Confirm — «Это я» и «Выбрать профиль», Choose — «Выбрать профиль» и «Новый профиль».</summary>
        public enum DuoSlotButtons
        {
            None,

            Solo,

            Confirm,

            Choose,
        }

        /// <summary>Вход вдвоём показан: сцена и блок состояния на две строки.</summary>
        private bool duoLoginOn;

        private string duoHeading = string.Empty;

        private string duoNote = string.Empty;

        private string duoLeftLineText = string.Empty;

        private string duoRightLineText = string.Empty;

        private double duoLeftProgress01;

        private double duoRightProgress01;

        private DuoSlotButtons duoLeftButtons = DuoSlotButtons.None;

        private DuoSlotButtons duoRightButtons = DuoSlotButtons.None;

        /// <summary>«Играть вдвоём» показана: за обоими местами закреплены профили (T107c2).</summary>
        private bool duoPlayVisible;

        /// <summary>«Войти вдвоём» на одиночном входе: счёт окончен, в кадре два человека и больше (T107c2).</summary>
        private bool duoJoinOffer;

        /// <summary>Карточка создания профиля открыта для места входа вдвоём (trial-duel, раздел 4,
        /// T107c3): «Отмена» карточки ведёт на вход вдвоём, экран возврата решает окно.</summary>
        private bool loginDuoCreateMode;

        // Переключатель числа игроков на карточке записи (specs/player/trial-duel.md, раздел 4, T107c;
        // specs/player/trial-catalog.md, раздел 13, T108c): «Игроки: 1 · 2» при duo, затем строка
        // «Ракурс»; ряд общий и виден всегда, выбор действуют на запуск попытки.
        private bool duoCardOn;

        private int playersCountShown = 2;

        private StackPanel? playersRow;

        private Button? playersOneButton;

        private Button? playersTwoButton;

        // Строка «Ракурс» карточки записи (specs/player/trial-catalog.md, раздел 13, T108c):
        // подпись положения и кнопки «‹»/«›»; панель строит RebuildRecord, состояние ведёт SetViewCamera.
        private TextBlock? viewLabel;

        private Button? viewPrevButton;

        private Button? viewNextButton;

        /// <summary>Положение ракурса из последнего SetViewCamera (раздел 13, T108c); применяет
        /// RebuildRecord, как shownSpeed у ряда «Скорость».</summary>
        private string shownViewCamera = "c01"; // умолчание «актёр лицом в камеру» (раздел 13, T109b)

        /// <summary>Число доступных положений из последнего SetViewCamera (T108c): меньше двух —
        /// обе кнопки выключены.</summary>
        private int shownViewAvailable = 9;

        /// <summary>Оформление из последнего SetViewCamera (T108c): игра — «Ракурс 5», отладка —
        /// «Ракурс c05».</summary>
        private bool shownViewGameForm;

        // Шапка называет обоих игроков (specs/player/trial-duel.md, S2, T107c): текст плашки
        // профиля — «Аня и Михаил» вместо имени текущего профиля.
        private bool duoHeaderOn;

        private string duoHeaderText = string.Empty;

        private string profilePlateText = string.Empty;

        /// <summary>Состояние ритуала из последнего SetRitual (S63, T72a).</summary>
        private RitualState ritualState = new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false);

        /// <summary>Совпадение мерок с профилями из последнего SetRitual (S63, T72a).</summary>
        private ProfileMatch ritualMatch = new ProfileMatch(null, 0.0);

        /// <summary>Подсказка окна из последнего SetRitual: показывается вместо приглашения (S63, T72a).</summary>
        private string ritualHint = string.Empty;

        /// <summary>Счёт руководителя из последнего SetRitualScene (S63, T72a).</summary>
        private int leaderCount;

        /// <summary>Подпись счёта руководителя из последнего SetRitualScene (S63, T72a).</summary>
        private string leaderCaption = string.Empty;

        /// <summary>Режим перезаписи мерок: вход открыт с экрана профиля (S67, T72a).</summary>
        private bool remeasureMode;

        /// <summary>Имя профиля перезаписи для заголовка входа (S67); пусто, если профиль не найден.</summary>
        private string remeasureName = string.Empty;

        /// <summary>Вид правой панели экрана профиля (S67, T71).</summary>
        private enum ProfilePanelMode
        {
            Nothing,
            Details,
            Edit,
            Delete,
        }

        /// <summary>Палитра цветов профиля (S67, T71).</summary>
        private static readonly string[] ProfilePalette = { "#7FD3FF", "#FFC24A", "#9BDA8A", "#F28BB4", "#C6A9F5", "#F2F3F5" };

        /// <summary>Карточка библиотеки — связка (T95, раздел 5): записи одного стиля, класса и номера
        /// типа; Takes отсортированы CompareTakes — с видео сначала, затем по номеру танцора, затем по имени.</summary>
        private sealed class RecordCard
        {
            public string GenreCode = string.Empty;
            public bool Full;
            public bool Advanced;
            public string TypeNo = string.Empty;
            public List<RecordEntry> Takes = new List<RecordEntry>();
        }

        /// <summary>Клик по карточке записи: Seq (S66, T68).</summary>
        public event Action<string>? RecordOpened;

        /// <summary>Кнопка ряда «Исполнение» на карточке записи: Seq выбранного исполнения (T95, раздел 7).</summary>
        public event Action<string>? TakeSelected;

        /// <summary>«Старт» на карточке записи (S66, T69).</summary>
        public event Action? StartRequested;

        /// <summary>Кнопка ступени ряда «Скорость» на карточке записи (S92, T93): значение ступени.</summary>
        public event Action<double>? SpeedSelected;

        /// <summary>«Назад» с карточки записи (S66, T69).</summary>
        public event Action? LibraryRequested;

        /// <summary>Клик по плашке профиля в шапке (S67, T68).</summary>
        public event Action? ProfileOpened;

        /// <summary>«Назад» на экране профиля (S67, T71).</summary>
        public event Action? ProfileClosed;

        /// <summary>«Перезаписать мерки» на экране профиля: идентификатор профиля (S67, T71).</summary>
        public event Action<string?>? RitualRequested;

        /// <summary>«Это я» на входе: профиль из последнего SetRitual (S58, T72a).</summary>
        public event Action? LoginAccepted;

        /// <summary>«Сохранить» в режиме создания профиля: имя, цвет (S67, T71).</summary>
        public event Action<string, string>? ProfileCreated;

        /// <summary>«Сохранить» в режиме правки профиля: идентификатор, имя, цвет (S67, T71).</summary>
        public event Action<string, string, string>? ProfileEdited;

        /// <summary>«Выбрать» в сведениях профиля: идентификатор (S67, T71).</summary>
        public event Action<string>? ProfileSelected;

        /// <summary>«Удалить» после подтверждения: идентификатор профиля (S67, T71).</summary>
        public event Action<string>? ProfileDeleted;

        /// <summary>Клик по шестерёнке в шапке: отладка (S69, T68).</summary>
        public event Action? DebugRequested;

        /// <summary>«Открыть» в разделе «Что потренировать дальше»: Seq танца варианта
        /// (trial-history, раздел 6, T103d2b).</summary>
        public event Action<string>? RecommendationOpened;

        /// <summary>Раздел «Что потренировать дальше» построен с вариантами: окно в этот момент
        /// запускает модель и спрашивает совет (trial-history, раздел 5, T103d2b).</summary>
        public event Action? RecommendSectionShown;

        /// <summary>Показан экран до трека: окно ведёт модель — запуск при показе профиля,
        /// отложенная выгрузка при уходе с него (trial-history, раздел 5, T103d2b).</summary>
        public event Action<PreGameScreen>? ScreenShown;

        /// <summary>«Играть вдвоём» на входе (trial-duel, раздел 4, T107c): входит с обоими профилями.</summary>
        public event Action? DuoPlayRequested;

        /// <summary>«Войти одному» под именем места (trial-duel, раздел 4, T107c): сторона места.</summary>
        public event Action<PlayerSide>? DuoSoloRequested;

        /// <summary>«Это я» под строкой места (trial-duel, раздел 4, T107c2): предложенный профиль
        /// закрепляется за местом; сторона места.</summary>
        public event Action<PlayerSide>? DuoSlotAccepted;

        /// <summary>«Выбрать профиль» под строкой места (trial-duel, раздел 4, T107c2): экран
        /// профилей, выбранный профиль закрепляется за местом; сторона места.</summary>
        public event Action<PlayerSide>? DuoSlotProfile;

        /// <summary>«Новый профиль» под строкой места (trial-duel, раздел 4, T107c2): карточка
        /// создания профиля, сохранённый профиль закрепляется за местом; сторона места.</summary>
        public event Action<PlayerSide>? DuoSlotNewProfile;

        /// <summary>«Войти вдвоём» на одиночном входе (trial-duel, раздел 4, T107c2): счёт
        /// окончен, в кадре два человека и больше; вход вдвоём начинается с начала счёта.</summary>
        public event Action? DuoJoinRequested;

        /// <summary>Кнопка переключателя игроков на карточке записи (trial-duel, раздел 4, T107c): 1 или 2.</summary>
        public event Action<int>? PlayersCountSelected;

        /// <summary>Кнопки «‹»/«›» строки «Ракурс» на карточке записи (specs/player/trial-catalog.md,
        /// раздел 13, T108c): +1 — «›» (следующее), −1 — «‹» (предыдущее); направление шага по кругу
        /// доступных положений считает окно (CameraRing.Step).</summary>
        public event Action<int>? ViewStepSelected;

        /// <summary>Экран обучения жестам (S80-S82, T78): слева сцена с наставником, справа шаг.</summary>
        private readonly Grid tutorialScreen = new Grid { Visibility = Visibility.Collapsed };

        /// <summary>Сцена обучения (S81): призрак-наставник и силуэт человека, как на входе.</summary>
        private readonly GhostCanvas tutorialScene;

        /// <summary>Слой учебного курсора над сценой (S81): кольцо и пунктир от центра.</summary>
        private readonly Canvas tutorialCursorLayer = new Canvas
        {
            Width = 420,
            Height = 520,
            IsHitTestVisible = false,
        };

        private readonly Ellipse tutorialCursorRing = new Ellipse
        {
            Width = 24,
            Height = 24,
            StrokeThickness = 2,
            Stroke = GameStyle.Solid(GameStyle.AccentColor),
        };

        private readonly Line tutorialCursorLine = new Line
        {
            StrokeThickness = 2,
            Stroke = new SolidColorBrush(Color.FromArgb(0x99, 0x7F, 0xD3, 0xFF)), // акцент 60 процентов: линия видна на тёмной сцене
            StrokeDashArray = new DoubleCollection { 4.0, 4.0 },
        };

        /// <summary>Текущий шаг обучения: панель шага перестраивается только при смене шага; null: панель ещё не построена.</summary>
        private TutorialStep? tutorialStep;

        /// <summary>Шаги обучения по порядку (S80, редакция 2): Point, Nod, Shake; шага задержки больше нет.
        /// Номера значений перечисления больше не идут подряд: позиции шагов берутся из этого списка.</summary>
        private static readonly TutorialStep[] TutorialOrder =
        {
            TutorialStep.Point,
            TutorialStep.Nod,
            TutorialStep.Shake,
        };

        private readonly TextBlock tutorialTitle = GameStyle.MakeText(string.Empty, 28, GameStyle.Solid(GameStyle.TextColor), semiBold: true);

        private readonly TextBlock tutorialCaption = GameStyle.MakeText(string.Empty, 18, GameStyle.Solid(GameStyle.TextColor));

        /// <summary>Точки шагов (S80): пройденные, текущая, будущие; по числу шагов TutorialOrder.</summary>
        private readonly Ellipse[] tutorialDots = new Ellipse[3];

        private readonly Button tutorialSoundButton = GameStyle.MakeRoundButton("🔊", 40);

        private Button? tutorialSkipButton;

        private Button? tutorialPracticeButton;

        /// <summary>Кнопка микрофона в шапке (specs/player/trial-voice-menu.md, S86, S90, T82): голос включается и выключается.</summary>
        private readonly Button voiceButton = GameStyle.MakeRoundButton("🎤", 40);

        /// <summary>Текст состояния голоса рядом с кнопкой: причина, последняя фраза или «слушаю».</summary>
        private readonly TextBlock voiceText = GameStyle.MakeText(string.Empty, 15, GameStyle.Solid(GameStyle.DimColor));

        /// <summary>Полоса уровня звука 60 на 4 под текстом (S88).</summary>
        private readonly Border voiceLevelTrack = new Border
        {
            Width = 60,
            Height = 4,
            Margin = new Thickness(0, 4, 0, 0),
            HorizontalAlignment = HorizontalAlignment.Left,
            CornerRadius = new CornerRadius(2),
            Background = GameStyle.Solid(GameStyle.TrackColor),
        };

        private readonly Border voiceLevelFill = new Border
        {
            Height = 4,
            HorizontalAlignment = HorizontalAlignment.Left,
            CornerRadius = new CornerRadius(2),
            Background = GameStyle.Solid(GameStyle.AccentColor),
        };

        private readonly StackPanel voiceBox = new StackPanel
        {
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(8, 0, 12, 0),
            Visibility = Visibility.Collapsed,
        };

        /// <summary>Кнопка микрофона в шапке: голос включается и выключается (S90, T82).</summary>
        public event Action? VoiceToggled;

        /// <summary>Кнопка «Обучение» в шапке: библиотека, карточка записи, профиль (specs/player/trial-gesture-menu.md, S80, T78).</summary>
        public event Action? TutorialRequested;

        /// <summary>«Пропустить» на экране обучения (S80, T78).</summary>
        public event Action? TutorialSkipRequested;

        /// <summary>Кнопка звука на экране обучения (S81, T78).</summary>
        public event Action? TutorialSpeakerToggled;

        /// <summary>Учебная кнопка «Нажмите жестом» (S82): окно сверяет с ней нажатия жестом.</summary>
        public Button TutorialPracticeButton => tutorialPracticeButton!;

        /// <summary>Текущий шаг обучения из последнего ShowTutorial (S80).</summary>
        public TutorialStep CurrentTutorialStep => tutorialStep ?? TutorialStep.Point;

        /// <summary>Видимость слоя учебного курсора обучения (S81): показан на шагах Point и Nod,
        /// скрыт на Shake — для проверок регрессии (редакция 2).</summary>
        public Visibility TutorialCursorVisibility => tutorialCursorLayer.Visibility;

        /// <summary>Заголовок шага обучения — для проверок регрессии (S80, редакция 2).</summary>
        public string TutorialTitleText => tutorialTitle.Text;

        /// <summary>Корень жестов: шапка с кнопками и видимый экран до трека; вход: null (S72, S74, S80, T76, T78).</summary>
        public FrameworkElement? GestureRoot => CurrentScreen == PreGameScreen.Login ? null : root;

        /// <summary>Текст пояснения блока состояния входа — для проверок регрессии (T89b).</summary>
        public string LoginNoteText => loginNote.Text;

        /// <summary>Названия кнопок стилей показанной страницы в порядке — для проверок регрессии
        /// (S143); перестраивает RebuildStyles.</summary>
        public IReadOnlyList<string> StyleButtonTitles => styleButtonTitles;

        /// <summary>Название выбранной кнопки стиля — для проверок регрессии (S143); нет — null.</summary>
        public string? SelectedStyleButtonTitle => selectedStyleButtonTitle;

        /// <summary>Кнопка «‹» листания стилей (S143); одной страницы нет — null.</summary>
        public Button? StylesPrevButton => stylesPrevButton;

        /// <summary>Кнопка «›» листания стилей (S143); одной страницы нет — null.</summary>
        public Button? StylesNextButton => stylesNextButton;

        /// <summary>Текст шапки (заголовок экрана) — для проверок регрессии (S142, T96).</summary>
        public string HeaderText => breadcrumbs.Text;

        /// <summary>Подписи кнопок ряда «Исполнение» в порядке — для проверок регрессии (T96);
        /// перестраивает RebuildTakesRow.</summary>
        public IReadOnlyList<string> TakeButtonTitles => takeButtonTitles;

        /// <summary>Ряд «Скорость» карточки записи одной строкой — для проверок регрессии (T93b);
        /// карточки нет — null.</summary>
        public FrameworkElement? SpeedLineElement => speedLine;

        /// <summary>Строка «Сложность» карточки записи — для проверок регрессии (T93b);
        /// карточки нет — null.</summary>
        public FrameworkElement? DifficultyRowElement => difficultyRow;

        /// <summary>Заголовки карточек показанной страницы в порядке — для проверок регрессии
        /// (T98, пункт 10); перестраивает RebuildRecords.</summary>
        public IReadOnlyList<string> CardTitles => cardTitles;

        /// <summary>Текст надписи «Страница k из m» — для проверок регрессии (T98, пункт 10);
        /// ряда листания нет — пусто.</summary>
        public string PageText => pageText;

        /// <summary>Кнопка «‹» ряда листания (T98, пункт 10); ряда листания нет — null.</summary>
        public Button? PagePrevButton => pagePrevButton;

        /// <summary>Кнопка «›» ряда листания (T98, пункт 10); ряда листания нет — null.</summary>
        public Button? PageNextButton => pageNextButton;

        /// <summary>Строка «Слева: …» входа вдвоём — для проверок регрессии (T107c); входа вдвоём нет — пусто.</summary>
        public string LoginDuoLeftLine => duoLeftLine.Text;

        /// <summary>Строка «Справа: …» входа вдвоём — для проверок регрессии (T107c).</summary>
        public string LoginDuoRightLine => duoRightLine.Text;

        /// <summary>Кнопка «Играть вдвоём» входа вдвоём; не показана — null (T107c).</summary>
        public Button? LoginDuoPlayButton => duoLoginOn && duoPlayButton.Visibility == Visibility.Visible ? duoPlayButton : null;

        /// <summary>Кнопка «Войти одному» левого места; входа вдвоём нет — null (T107c).</summary>
        public Button? LoginDuoLeftSoloButton => duoLoginOn ? duoLeftSoloButton : null;

        /// <summary>Режим входа вдвоём: сцена и блок состояния на две строки (trial-duel, раздел 4, T107c2).</summary>
        public bool LoginDuoMode => duoLoginOn;

        /// <summary>Карточка создания открыта для места входа вдвоём (trial-duel, раздел 4, T107c3).</summary>
        public bool LoginDuoCreateMode => loginDuoCreateMode;

        /// <summary>Ставит флаг «карточка создания для места входа вдвоём» (trial-duel, раздел 4,
        /// T107c3); окно снимает его вместе с duoSlotCreating.</summary>
        public void SetLoginDuoCreateMode(bool on)
        {
            loginDuoCreateMode = on;
        }

        /// <summary>
        /// Видимая кнопка места входа вдвоём с таким текстом (trial-duel, раздел 4, T107c2):
        /// в ряду строки или под ним; side 0 — левое место, 1 — правое; кнопки нет — null.
        /// </summary>
        public Button? LoginDuoSideButton(int side, string text)
        {
            return FindDuoButton(side == 0 ? duoLeftRow : duoRightRow, text)
                ?? FindDuoButton(side == 0 ? duoLeftExtra : duoRightExtra, text);
        }

        private static Button? FindDuoButton(StackPanel panel, string text)
        {
            foreach (var child in panel.Children)
            {
                if (child is Button button && button.Visibility == Visibility.Visible
                    && (button.Content as string ?? (button.Content as TextBlock)?.Text) == text)
                {
                    return button;
                }
            }

            return null;
        }

        /// <summary>Рамка сцены входа вдвоём в координатах корня экранов до трека — для проверки
        /// «рамка внутри колонки» (trial-duel, раздел 4, T107c2); рамки нет — пустой прямоугольник.</summary>
        public Rect LoginDuoSceneFrameBounds
        {
            get
            {
                if (!duoLoginOn)
                {
                    return Rect.Empty;
                }

                try
                {
                    return loginDuoSceneFrame.TransformToAncestor(root).TransformBounds(
                        new Rect(0, 0, loginDuoSceneFrame.ActualWidth, loginDuoSceneFrame.ActualHeight));
                }
                catch (InvalidOperationException)
                {
                    // рамка ещё не в дереве (старт окна): границ нет
                    return Rect.Empty;
                }
            }
        }

        /// <summary>Ширина колонки сцены входа (экран входа делится пополам) — для проверки
        /// «рамка внутри колонки» (trial-duel, раздел 4, T107c2).</summary>
        public double LoginSceneColumnWidth => loginScreen.ActualWidth / 2.0;

        /// <summary>Кнопка «1» переключателя игроков карточки записи (T107c); карточки нет — null.</summary>
        public Button? PlayersOneButton => playersOneButton;

        /// <summary>Кнопка «2» переключателя игроков карточки записи (T107c); карточки нет — null.</summary>
        public Button? PlayersTwoButton => playersTwoButton;

        /// <summary>Видимость ряда переключателя игроков на карточке записи (T107c); карточки нет — Collapsed.</summary>
        public Visibility PlayersRowVisibility => playersRow?.Visibility ?? Visibility.Collapsed;

        /// <summary>Ряд «Игроки и ракурс» карточки записи (раздел 13, T108c) — для проверок
        /// регрессии; карточки нет — null.</summary>
        public FrameworkElement? ViewRowElement => playersRow;

        /// <summary>Подпись положения в строке «Ракурс» (T108c) — для проверок регрессии;
        /// карточки нет — null.</summary>
        public FrameworkElement? ViewLabelElement => viewLabel;

        /// <summary>Кнопка «‹» строки «Ракурс» (T108c); карточки нет — null.</summary>
        public Button? ViewPrevElement => viewPrevButton;

        /// <summary>Кнопка «›» строки «Ракурс» (T108c); карточки нет — null.</summary>
        public Button? ViewNextElement => viewNextButton;

        /// <summary>Текст плашки профиля в шапке (T107c): при duo — имена обоих, иначе имя текущего профиля.</summary>
        public string ProfilePlateText => profilePlateText;

        public PreGameChrome()
        {
            // корневая сетка строк («Считалка», specs/player/trial-layout-gesture.md, контракт):
            // шапка 17, зазор 10, ряд 1 25, зазор 10, ряд 2 25, строка состояния 13
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(17, GridUnitType.Star) });
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(10, GridUnitType.Star) });
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(25, GridUnitType.Star) });
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(10, GridUnitType.Star) });
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(25, GridUnitType.Star) });
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(13, GridUnitType.Star) });

            row1Grid = MakeTargetGrid(5);
            row2Grid = MakeTargetGrid(5);
            Grid.SetRow(row1Grid, 2);
            root.Children.Add(row1Grid);
            Grid.SetRow(row2Grid, 4);
            root.Children.Add(row2Grid);

            // строка состояния («Считалка»): ниже 0,87 H целей жеста нет; подсказки окна
            statusHint.Margin = new Thickness(16, 8, 16, 8);
            Grid.SetRow(statusHint, 5);
            root.Children.Add(statusHint);

            // шапка (S142): слева «‹ Назад» (текст по уровню), по центру заголовок экрана, справа
            // индикатор голоса, кнопка звука обучения и плашка профиля; плашки-цели стоят наверху:
            // их зоны жестов обрезаны верхним краем окна (до 0,17 H, «Считалка»)
            var header = new Grid();
            backButton.HorizontalAlignment = HorizontalAlignment.Left;
            backButton.VerticalAlignment = VerticalAlignment.Top;
            backButton.Margin = new Thickness(8, 4, 0, 0);
            backButton.Click += (s, e) => GoBack();
            // сдвиг «‹ …» от левого края зависит от ширины плашки, а она своя на каждом
            // экране (текст уровня); SizeChanged переигрывает UpdatePlateOffsets (T109lb2)
            backButton.SizeChanged += (s, e) => UpdatePlateOffsets();
            header.Children.Add(backButton);
            header.Children.Add(breadcrumbs);

            var right = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(0, 4, 16, 0),
            };
            headerRightPanel = right;
            // индикатор голоса в шапке (specs/player/trial-voice-menu.md, S86, S88, S90, T82): кнопка микрофона,
            // текст состояния и полоса уровня слева от плашки профиля
            voiceButton.Tag = "no-gesture";
            voiceButton.ToolTip = "Голосовые команды (V)";
            voiceButton.Visibility = Visibility.Collapsed; // до первого Show экранов
            voiceButton.Click += (s, e) => VoiceToggled?.Invoke();
            right.Children.Add(voiceButton);
            voiceLevelTrack.Child = voiceLevelFill;
            voiceBox.Children.Add(voiceText);
            voiceBox.Children.Add(voiceLevelTrack);
            right.Children.Add(voiceBox);
            // кнопка звука обучения (specs/player/trial-gesture-menu.md, S81, T78): видна только на
            // обучении и не цель жеста; плашки «Обучение» в шапке больше нет (S142, B1)
            tutorialSoundButton.Tag = "no-gesture";
            tutorialSoundButton.Margin = new Thickness(12, 0, 0, 0);
            tutorialSoundButton.Visibility = Visibility.Collapsed;
            tutorialSoundButton.Click += (s, e) => TutorialSpeakerToggled?.Invoke();
            right.Children.Add(tutorialSoundButton);
            right.Children.Add(profileButton);
            profileButton.Click += (s, e) => ProfileOpened?.Invoke();
            // ширина плашки профиля меняется с содержимым (имя профиля, «Выбрать профиль»,
            // имена вдвоём); SizeChanged переигрывает UpdatePlateOffsets (T109lb2)
            profileButton.SizeChanged += (s, e) => UpdatePlateOffsets();
            headerGearButton = GameStyle.MakeRoundButton("⚙", 40);
            headerGearButton.Tag = "no-gesture"; // отладка жестом не открывается (S78)
            headerGearButton.Margin = new Thickness(12, 0, 0, 0);
            headerGearButton.Click += (s, e) => DebugRequested?.Invoke();
            right.Children.Add(headerGearButton);
            header.Children.Add(right);

            Grid.SetRow(header, 0);
            root.Children.Add(header);

            // заглушка экранов сцены (S140): пункт меню, «В разработке», целей нет, кроме шапки;
            // наполнит блок сцены (trial-scene.md)
            var stubText = GameStyle.MakeText("В разработке", 28, GameStyle.Solid(GameStyle.DimColor));
            stubText.HorizontalAlignment = HorizontalAlignment.Center;
            stubText.VerticalAlignment = VerticalAlignment.Center;
            stubScreen.Children.Add(stubText);
            Grid.SetRow(stubScreen, 2);
            Grid.SetRowSpan(stubScreen, 3);
            root.Children.Add(stubScreen);

            // размеры плашек шапки, колонок сетки и высоты целей ведёт размер окна
            root.SizeChanged += (s, e) => UpdateGridMetrics();

            // экран карточки записи (S65, T69): содержимое строит SetRecord
            content.Children.Add(recordScreen);

            // экран профиля (S67, T71): слева столбец списка 440, справа панель 640 в трёх видах
            profileScreen.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(440) });
            profileScreen.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            var profileLeft = new StackPanel { Margin = new Thickness(16) };
            var profileHead = GameStyle.MakeText("Профили", 24, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
            profileHead.Margin = new Thickness(0, 0, 0, 12);
            profileLeft.Children.Add(profileHead);
            profileLeft.Children.Add(profileListPanel);
            var newProfileButton = GameStyle.MakeSecondaryButton("Новый профиль", 200);
            newProfileButton.Margin = new Thickness(0, 12, 0, 0);
            newProfileButton.HorizontalAlignment = HorizontalAlignment.Left; // по левому краю столбца (S67, T72a)
            newProfileButton.Click += (s, e) => OpenProfileEditor(null); // режим создания, событие наружу не идёт (S67)
            profileLeft.Children.Add(newProfileButton);
            Grid.SetColumn(profileLeft, 0);
            profileScreen.Children.Add(profileLeft);

            profilePanel.Width = 640;
            profilePanel.Margin = new Thickness(16);
            profilePanel.Padding = new Thickness(24);
            profilePanel.HorizontalAlignment = HorizontalAlignment.Center;
            profilePanel.VerticalAlignment = VerticalAlignment.Center;
            profilePanel.Child = GameStyle.MakeText("Выберите профиль или создайте новый", 15, GameStyle.Solid(GameStyle.DimColor));
            Grid.SetColumn(profilePanel, 1);
            profileScreen.Children.Add(profilePanel);

            var profileBodyBackButton = GameStyle.MakePrimaryButton("Назад", 180);
            profileBodyBackButton.Margin = new Thickness(24);
            profileBodyBackButton.HorizontalAlignment = HorizontalAlignment.Right;
            profileBodyBackButton.VerticalAlignment = VerticalAlignment.Bottom;
            profileBodyBackButton.Click += (s, e) => ProfileClosed?.Invoke();
            Grid.SetColumn(profileBodyBackButton, 1);
            profileScreen.Children.Add(profileBodyBackButton);
            profileBackButton = profileBodyBackButton; // проверка регрессии «панель выше кнопки» (T103d2b)

            // высота прокручиваемой части панели сведений ограничена высотой окна (trial-history,
            // раздел 6, T103d2b): низ панели выше кнопки «Назад» — при высоте окна 720 низ панели
            // не ниже 640 пикселей от верха окна, на большом окне панель выше
            profileScreen.SizeChanged += (s, e) =>
            {
                if (detailsScroll != null)
                {
                    detailsScroll.MaxHeight = Math.Max(320, profileScreen.ActualHeight - 208);
                }
            };

            content.Children.Add(profileScreen);

            // экран входа (specs/player/trial-pre-game.md, S58, S59, S63, T72a): слева сцена 420 на 520,
            // справа блок состояния — заголовок, пояснение, цифра счёта, полоса прогресса и кнопки
            loginScreen.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            loginScreen.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            // сцена входа (S63, T72a): один GhostCanvas без пола, сетки, подписей и стрелки
            // направления; вид задаёт SetRitualScene; сцена 420 на 520 внутри рамки
            loginScene = new GhostCanvas
            {
                Width = 420,
                Height = 520,
                ShowLabels = false,
                ShowFloor = false,
                ShowDirectionArrow = false,
                CameraYawRad = 0,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(24),
            };
            loginScene.SetLengths(GhostLengths.FromLeg(0.85));
            loginScene.SetGroundShift(0);
            loginSceneFrame = new Border
            {
                // рамка по размеру сцены, а не на всю высоту колонки (T72b): слева, по центру высоты
                BorderBrush = GameStyle.Solid(GameStyle.PanelBorder),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(14),
                Margin = new Thickness(12),
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Left,
                Child = loginScene,
            };
            Grid.SetColumn(loginSceneFrame, 0);
            loginScreen.Children.Add(loginSceneFrame);

            // сцена входа вдвоём (specs/player/trial-duel.md, раздел 4, T107c): силуэт человека слева,
            // призрак-руководитель в центре, силуэт человека справа; вид задаёт SetRitualSceneDuo.
            // Ширины 180/240/180 (итог 600 с полями 12 — внутри колонки сцены при окне 1265,
            // T107c2): рамка и все три фигуры целиком в левой колонке
            loginDuoLeft = new GhostCanvas
            {
                Width = 180,
                Height = 520,
                ShowLabels = false,
                ShowFloor = false,
                ShowDirectionArrow = false,
                CameraYawRad = 0,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
            };
            loginDuoCenter = new GhostCanvas
            {
                Width = 240,
                Height = 520,
                ShowLabels = false,
                ShowFloor = false,
                ShowDirectionArrow = false,
                CameraYawRad = 0,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
            };
            loginDuoRight = new GhostCanvas
            {
                Width = 180,
                Height = 520,
                ShowLabels = false,
                ShowFloor = false,
                ShowDirectionArrow = false,
                CameraYawRad = 0,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
            };
            loginDuoLeft.SetLengths(GhostLengths.FromLeg(0.85));
            loginDuoLeft.SetGroundShift(0);
            loginDuoCenter.SetLengths(GhostLengths.FromLeg(0.85));
            loginDuoCenter.SetGroundShift(0);
            loginDuoRight.SetLengths(GhostLengths.FromLeg(0.85));
            loginDuoRight.SetGroundShift(0);
            var duoSceneRow = new Grid { Width = 600, Height = 520 };
            duoSceneRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(180) });
            duoSceneRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(240) });
            duoSceneRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(180) });
            Grid.SetColumn(loginDuoLeft, 0);
            duoSceneRow.Children.Add(loginDuoLeft);
            Grid.SetColumn(loginDuoCenter, 1);
            duoSceneRow.Children.Add(loginDuoCenter);
            Grid.SetColumn(loginDuoRight, 2);
            duoSceneRow.Children.Add(loginDuoRight);
            loginDuoSceneFrame = new Border
            {
                BorderBrush = GameStyle.Solid(GameStyle.PanelBorder),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(14),
                Margin = new Thickness(12),
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Left,
                Child = duoSceneRow,
                Visibility = Visibility.Collapsed,
            };
            Grid.SetColumn(loginDuoSceneFrame, 0);
            loginScreen.Children.Add(loginDuoSceneFrame);

            var loginState = new StackPanel { Margin = new Thickness(24) };
            loginHeading = GameStyle.MakeText(string.Empty, 24, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
            loginHeading.TextWrapping = TextWrapping.Wrap;
            loginState.Children.Add(loginHeading);
            loginNote = GameStyle.MakeText(string.Empty, 15, GameStyle.Solid(GameStyle.DimColor));
            loginNote.TextWrapping = TextWrapping.Wrap;
            loginNote.Margin = new Thickness(0, 8, 0, 0);
            loginState.Children.Add(loginNote);

            // место цифры счёта высотой 140 (S63, T72a): цифра 96 с подписью рядом, вне счёта пусто
            var digitPlace = new StackPanel { Orientation = Orientation.Horizontal, Height = 140 };
            loginDigit = GameStyle.MakeText(string.Empty, 96, GameStyle.Solid(GameStyle.AccentColor), semiBold: true);
            loginDigit.VerticalAlignment = VerticalAlignment.Center;
            digitPlace.Children.Add(loginDigit);
            loginDigitCaption = GameStyle.MakeText(string.Empty, 22, GameStyle.Solid(GameStyle.DimColor));
            loginDigitCaption.VerticalAlignment = VerticalAlignment.Center;
            loginDigitCaption.Margin = new Thickness(16, 0, 0, 0);
            digitPlace.Children.Add(loginDigitCaption);
            loginState.Children.Add(digitPlace);

            // полоса прогресса (S63, T72a): дорожка 320 на 8, заполнение слева градиентом акцент → оценка
            var progressFill = new LinearGradientBrush(GameStyle.AccentColor, GameStyle.ScoreColor, 0.0);
            progressFill.Freeze();
            loginProgress = new Border
            {
                Width = 320,
                Height = 8,
                Margin = new Thickness(0, 24, 0, 24),
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center,
                CornerRadius = new CornerRadius(4),
                Background = GameStyle.Solid(GameStyle.TrackColor),
                Child = new Border
                {
                    CornerRadius = new CornerRadius(4),
                    HorizontalAlignment = HorizontalAlignment.Left,
                    Background = progressFill,
                },
            };
            loginState.Children.Add(loginProgress);

            loginButtons = new StackPanel { Orientation = Orientation.Horizontal };
            loginState.Children.Add(loginButtons);

            // блок входа вдвоём (trial-duel, раздел 4, T107c): строки «Слева/Справа» с полосами
            // прогресса мест; у места, закончившего счёт, — «Войти одному» в ряду строки, под
            // строкой кнопки результата («Это я», «Выбрать профиль», «Новый профиль», T107c2);
            // ниже «Играть вдвоём» — только когда за обоими местами закреплены профили;
            // панель показывается в UpdateLoginDuo
            duoLeftSoloButton = GameStyle.MakeSecondaryButton("Войти одному", 150);
            duoLeftSoloButton.Click += (s, e) => DuoSoloRequested?.Invoke(PlayerSide.Left);
            duoRightSoloButton = GameStyle.MakeSecondaryButton("Войти одному", 150);
            duoRightSoloButton.Click += (s, e) => DuoSoloRequested?.Invoke(PlayerSide.Right);
            duoPlayButton = GameStyle.MakePrimaryButton("Играть вдвоём", 240);
            duoPlayButton.Margin = new Thickness(0, 16, 0, 0);
            duoPlayButton.Click += (s, e) => DuoPlayRequested?.Invoke();
            duoLeftBar = MakeDuoBar();
            duoRightBar = MakeDuoBar();
            BuildDuoSideRow(duoLeftRow, duoLeftLine, duoLeftSoloButton);
            BuildDuoSideRow(duoRightRow, duoRightLine, duoRightSoloButton);
            loginDuoPanel.Children.Add(duoLeftRow);
            loginDuoPanel.Children.Add(duoLeftBar);
            loginDuoPanel.Children.Add(duoLeftExtra);
            loginDuoPanel.Children.Add(duoRightRow);
            loginDuoPanel.Children.Add(duoRightBar);
            loginDuoPanel.Children.Add(duoRightExtra);
            loginDuoPanel.Children.Add(duoPlayButton);
            loginState.Children.Add(loginDuoPanel);
            Grid.SetColumn(loginState, 1);
            loginScreen.Children.Add(loginState);

            // экран обучения жестам (specs/player/trial-gesture-menu.md, S80-S82, T78): слева та же сцена,
            // что на входе, с учебным курсором над ней; справа заголовок шага, пояснение, точки шагов и кнопки
            tutorialScreen.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            tutorialScreen.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            tutorialScene = new GhostCanvas
            {
                Width = 420,
                Height = 520,
                ShowLabels = false,
                ShowFloor = false,
                ShowDirectionArrow = false,
                CameraYawRad = 0,
            };
            tutorialScene.SetLengths(GhostLengths.FromLeg(0.85));
            tutorialScene.SetGroundShift(0);
            var tutorialStage = new Grid { Width = 420, Height = 520 };
            tutorialStage.Children.Add(tutorialScene);
            tutorialCursorLayer.Children.Add(tutorialCursorLine);
            tutorialCursorLayer.Children.Add(tutorialCursorRing);
            tutorialStage.Children.Add(tutorialCursorLayer);
            var tutorialFrame = new Border
            {
                BorderBrush = GameStyle.Solid(GameStyle.PanelBorder),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(14),
                Margin = new Thickness(12),
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Left,
                Child = tutorialStage,
            };
            Grid.SetColumn(tutorialFrame, 0);
            tutorialScreen.Children.Add(tutorialFrame);

            // правая колонка от 656 пикселя шириной 584
            var tutorialPanel = new StackPanel
            {
                Width = 584,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(212, 24, 0, 24),
            };
            tutorialPanel.Children.Add(tutorialTitle);
            tutorialCaption.TextWrapping = TextWrapping.Wrap;
            tutorialCaption.Width = 540;
            tutorialCaption.Margin = new Thickness(0, 16, 0, 0);
            tutorialPanel.Children.Add(tutorialCaption);

            var dots = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 32, 0, 0) };
            for (var i = 0; i < tutorialDots.Length; i++)
            {
                var dot = new Ellipse { Width = 10, Height = 10, Margin = new Thickness(4) };
                tutorialDots[i] = dot;
                dots.Children.Add(dot);
            }

            tutorialPanel.Children.Add(dots);

            var tutorialButtons = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 32, 0, 0) };
            var skip = GameStyle.MakeSecondaryButton("Пропустить", 180);
            skip.Margin = new Thickness(0, 0, 12, 0);
            skip.Click += (s, e) => TutorialSkipRequested?.Invoke();
            tutorialButtons.Children.Add(skip);
            tutorialSkipButton = skip;
            var practice = GameStyle.MakePrimaryButton("Нажмите жестом", 280);
            tutorialButtons.Children.Add(practice);
            tutorialPracticeButton = practice;
            practice.Visibility = Visibility.Collapsed; // до первой перестройки панели шага
            tutorialPanel.Children.Add(tutorialButtons);
            Grid.SetColumn(tutorialPanel, 1);
            tutorialScreen.Children.Add(tutorialPanel);

            content.Children.Add(tutorialScreen);

            // прежние экраны (карточка, профиль, обучение) строятся ниже шапки: в строках 2-5
            Grid.SetRow(content, 2);
            Grid.SetRowSpan(content, 4);
            root.Children.Add(content);

            // экран входа строится поверх всей сетки (строки 0-5): шапки на входе нет (S142)
            Grid.SetRow(loginScreen, 0);
            Grid.SetRowSpan(loginScreen, 6);
            root.Children.Add(loginScreen);
        }

        /// <summary>Корень экранов до трека: окно показывает его вместо игрового экрана (S69, T68).</summary>
        public FrameworkElement Root => root;

        /// <summary>Обновляет плашку профиля, хлебные крошки и экран профиля: список и панель (S67, T68, T71).</summary>
        public void SetProfiles(ProfileStoreState state)
        {
            profileState = state;
            if (selectedProfileId == null || ProfileById(selectedProfileId) == null)
            {
                // выбор сохраняется, пока такой профиль есть; иначе — текущий профиль (S67, T71)
                selectedProfileId = state.CurrentId;
            }

            RebuildProfileList();
            RebuildProfilePanel();
            RebuildProfilePlate();
            SetBreadcrumbs();
        }

        /// <summary>Плашка профиля в шапке (S67, T68; T107c): при duo — имена обоих игроков
        /// («Аня и Михаил»), иначе имя текущего профиля или приглашение выбрать.</summary>
        private void RebuildProfilePlate()
        {
            if (duoHeaderOn)
            {
                profileButton.Content = GameStyle.MakeText(duoHeaderText, 15, GameStyle.Solid(GameStyle.TextColor));
                profilePlateText = duoHeaderText;
                return;
            }

            var current = profileState.Current;
            if (current == null)
            {
                profileButton.Content = GameStyle.MakeText("Выбрать профиль", 15, GameStyle.Solid(GameStyle.DimColor));
                profilePlateText = "Выбрать профиль";
                return;
            }

            var circle = new Border
            {
                Width = 26,
                Height = 26,
                CornerRadius = new CornerRadius(13),
                Background = ColorBrush(current.ColorHex),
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
            profileButton.Content = plate;
            profilePlateText = current.Name;
        }

        /// <summary>Шапка называет обоих игроков (trial-duel, S2, T107c): плашка профиля показывает
        /// «Аня и Михаил»; выключение возвращает имя текущего профиля.</summary>
        public void SetDuoHeader(bool on, string text)
        {
            duoHeaderOn = on;
            duoHeaderText = text;
            RebuildProfilePlate();
        }

        /// <summary>Число игроков для запуска попытки (trial-duel, раздел 4, T107c): ряд
        /// «Игроки: 1 · 2» на карточке записи виден только при duo; карточка перестраивается.</summary>
        public void SetPlayersSwitch(bool duo, int playersCount)
        {
            duoCardOn = duo;
            playersCountShown = playersCount == 2 ? 2 : 1;
            if (CurrentScreen == PreGameScreen.Record)
            {
                RebuildRecord();
            }
        }

        /// <summary>Принимает историю попыток профиля от окна (trial-history, раздел 6, T103d2a):
        /// экран профиля в режиме сведений и карточка записи перестраиваются по новому списку.
        /// Окно присылает список при первом показе экрана профиля или карточки, после каждой
        /// записанной попытки и при смене профиля.</summary>
        public void SetHistory(IReadOnlyList<TrialAttempt> attempts)
        {
            history = attempts;
            // сведения профиля перестраиваются и при скрытом экране: Show(Profile) не перестраивает
            // панель в режиме Details, и без этого раздел остался бы со старым списком (нашлось
            // шагом регрессии 9g, T103d2a)
            if (profilePanelMode == ProfilePanelMode.Details)
            {
                RebuildProfilePanel();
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

            if (profilePanelMode == ProfilePanelMode.Details)
            {
                RebuildProfilePanel();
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
            if (adviceMainText != null)
            {
                adviceMainText.Text = adviceMain;
            }

            if (adviceNoteText != null)
            {
                adviceNoteText.Text = adviceNote ?? string.Empty;
                adviceNoteText.Visibility = string.IsNullOrEmpty(adviceNote)
                    ? Visibility.Collapsed
                    : Visibility.Visible;
            }
        }

        /// <summary>Показан ли сейчас раздел «Что потренировать дальше» (экран профиля, сведения,
        /// варианты есть): по нему окно применяет ответ модели и решает, запускать ли её (T103d2b).</summary>
        public bool RecommendVisible => CurrentScreen == PreGameScreen.Profile
            && profilePanelMode == ProfilePanelMode.Details
            && recommendations.Count > 0;

        /// <summary>Последний видимый элемент раздела рекомендаций последней сборки
        /// (trial-history, раздел 7, T103d2d): строка-примечание, когда она показана, иначе
        /// текст пояснения; раздел без вариантов — null.</summary>
        private FrameworkElement? RecommendTail => adviceNoteText != null
                && adviceNoteText.Visibility == Visibility.Visible
            ? adviceNoteText
            : adviceMainText;

        /// <summary>Показывает раздел «Что потренировать дальше» в панели сведений (снимок
        /// profile-recommend, trial-history, раздел 7, T103d2d): прокручивает контейнер так, чтобы
        /// низ последнего элемента раздела (примечание, иначе текст пояснения) совпал с низом
        /// видимой части — раздел ниже видимой части, поэтому вместе с ним в кадре заголовок,
        /// строки вариантов и пояснение. Вызывать после окончательной раскладки (диспетчер
        /// с приоритетом Loaded или перед снимком): раньше панель сведений ещё не имела
        /// окончательной высоты и прокрутка не доезжала (T103d2c).</summary>
        public void RecommendIntoView()
        {
            ScrollBottomIntoView(RecommendTail);
        }

        /// <summary>Показывает рост выбранного танца и рисунок итогов (снимок profile-history,
        /// trial-history, раздел 7, T103d2d): прокручивает контейнер по рисунку итогов — последнему
        /// элементу блока роста, чтобы строка роста и рисунок были целиком в видимой части.
        /// Рисунка нет — прокрутка к строке роста, как в T103d2c. Вызывать после окончательной
        /// раскладки, как RecommendIntoView.</summary>
        public void HistoryGrowthIntoView()
        {
            ScrollBottomIntoView(historyGrowthTail ?? historyGrowthHead);
        }

        /// <summary>Прокручивает панель сведений к низу элемента (trial-history, раздел 7, T103d2d):
        /// смещение считается через TransformToAncestor от элемента к содержимому контейнера,
        /// после прокрутки низ элемента совпадает с низом видимой части (контейнер целиком вмещает
        /// содержимое — смещение ноль). Элемент из другой сборки панели или скрыт — прокрутки нет.
        /// Смещение применяется раскладкой: после вызова нужен проход разметки (UpdateLayout).</summary>
        private void ScrollBottomIntoView(FrameworkElement? element)
        {
            if (detailsScroll == null || element == null || element.Visibility != Visibility.Visible
                || !(detailsScroll.Content is FrameworkElement scrollContent)
                || !element.IsDescendantOf(scrollContent))
            {
                return;
            }

            var bottom = element.TransformToAncestor(scrollContent)
                .TransformBounds(new Rect(element.RenderSize)).Bottom;
            detailsScroll.ScrollToVerticalOffset(Math.Max(0, bottom - detailsScroll.ViewportHeight));
        }

        /// <summary>Тексты строк рекомендаций последней сборки раздела; проверка регрессии (T103d2b).</summary>
        public IReadOnlyList<string> RecommendRowTexts => recommendRowTexts;

        /// <summary>Названия кнопок выбора танцев раздела «История» в порядке показа (новые сверху);
        /// проверка регрессии порядка по времени (T103d2b).</summary>
        public IReadOnlyList<string> HistoryDanceOrder => historyDanceOrder;

        /// <summary>Кнопки выбора танцев раздела «История» последней сборки («Все танцы» и танцы);
        /// проверка регрессии «название не обрезано шириной кнопки» (T103d2c).</summary>
        public IReadOnlyList<Button> HistoryDanceButtons => historyDanceButtons;

        /// <summary>Панель сведений экрана профиля; проверка регрессии «панель выше кнопки» (T103d2b).</summary>
        public FrameworkElement? ProfilePanelElement => profilePanel;

        /// <summary>Кнопка «Назад» экрана профиля; проверка регрессии «панель выше кнопки» (T103d2b).</summary>
        public FrameworkElement? ProfileBackButtonElement => profileBackButton;

        /// <summary>Кнопка «Отмена» панели правки профиля — для проверок регрессии (trial-duel, раздел 4, T107c3).</summary>
        public FrameworkElement? ProfileCancelButtonElement => profileCancelButton;

        /// <summary>Прокручиваемый контейнер панели сведений; проверка регрессии «разделы целиком
        /// в видимой части» (trial-history, раздел 7, T103d2d).</summary>
        public FrameworkElement? DetailsScrollElement => detailsScroll;

        /// <summary>Строка роста выбранного танца; проверка регрессии прокрутки снимков (T103d2d).</summary>
        public FrameworkElement? HistoryGrowthElement => historyGrowthHead;

        /// <summary>Рисунок итогов выбранного танца; проверка регрессии прокрутки снимков (T103d2d).</summary>
        public FrameworkElement? HistoryChartElement => historyGrowthTail;

        /// <summary>Заголовок раздела рекомендаций; проверка регрессии прокрутки снимков (T103d2d).</summary>
        public FrameworkElement? RecommendHeadElement => recommendSectionHead;

        /// <summary>Последний видимый элемент раздела рекомендаций — тот же, по которому
        /// прокручивает RecommendIntoView; проверка регрессии прокрутки снимков (T103d2d).</summary>
        public FrameworkElement? RecommendTailElement => RecommendTail;

        /// <summary>Выбирает в разделе «История» первый танец со словом роста «растёт» — танцы идут
        /// от свежих попыток, поэтому это растущий танец с самой свежей попыткой (снимок
        /// profile-history, trial-history, раздел 7, поправка T103d2b); подходящего танца нет —
        /// остаётся «Все танцы».</summary>
        public void SelectGrowingHistoryDance()
        {
            foreach (var dance in HistoryDances())
            {
                if (TrialHistory.DanceMetrics(dance.Attempts).TrendWord == "растёт")
                {
                    historyDanceKey = dance.Key;
                    if (CurrentScreen == PreGameScreen.Profile && profilePanelMode == ProfilePanelMode.Details)
                    {
                        RebuildProfilePanel();
                    }

                    return;
                }
            }
        }

        /// <summary>Запоминает записи, стиль и вкладку класса, перестраивает записи (S144, T68;
        /// T95, разделы 3, 6): при входе открыты базовые — от простого к сложному (S3).</summary>
        public void SetRecords(List<RecordEntry> entries, string genreCode, bool advanced = false)
        {
            records = entries;
            this.genreCode = genreCode;
            classAdvanced = advanced;
            classFull = false;
            recordsPage = 0;
            if (CurrentScreen == PreGameScreen.Records)
            {
                RebuildRecords();
                SetBreadcrumbs();
            }
        }

        /// <summary>Меняет выбранный стиль и открывает его записи (S143, S144; T95, раздел 3):
        /// выбор класса сохраняется; в новом стиле связок этого класса нет — открывается первый
        /// класс, в котором у стиля есть связки (порядок: базовые, продвинутые, полные).</summary>
        public void SetGenre(string genreCode)
        {
            this.genreCode = genreCode;
            recordsPage = 0;                        // смена стиля — первая страница (S144)
            if (BuildCards(genreCode, classAdvanced, classFull).Count == 0)
            {
                if (BuildCards(genreCode, false, false).Count > 0)
                {
                    classAdvanced = false;
                    classFull = false;
                }
                else if (BuildCards(genreCode, true, false).Count > 0)
                {
                    classAdvanced = true;
                    classFull = false;
                }
                else
                {
                    classAdvanced = false;
                    classFull = true;   // связок нет ни в базовом, ни в продвинутом: полные или пусто
                }
            }

            if (CurrentScreen == PreGameScreen.Records)
            {
                RebuildRecords();
                SetBreadcrumbs();
            }
            else
            {
                Show(PreGameScreen.Records); // выбор стиля и голос «локинг» открывают записи (S143)
            }
        }

        /// <summary>Готовит карточку записи: полосу поз строит сам по кадрам трека, показатели из Stats (S65, T69b).</summary>
        public void SetRecord(RecordEntry entry)
        {
            currentRecord = entry;
            RebuildRecord();
            SetBreadcrumbs();
        }

        /// <summary>Ряд «Исполнение» карточки записи (T95, раздел 7): запоминает исполнения связки
        /// и текущее, перестраивает ряд; одно исполнение — ряд скрыт. Зовётся после SetRecord.</summary>
        public void SetTakes(IReadOnlyList<RecordEntry> takes, RecordEntry current)
        {
            this.takes = takes;
            takeCurrent = current;
            RebuildTakesRow();
        }

        /// <summary>Подсветка ряда «Скорость» (S92, T93): окно зовёт при построении карточки записи
        /// и при любой смене скорости — кнопка ряда, голос, ползунок отладки. Карточки нет — только
        /// запоминает скорость для следующей сборки.</summary>
        public void SetSpeed(double speed)
        {
            shownSpeed = speed;
            RebuildSpeedRow();
        }

        /// <summary>Кнопки ступеней ряда «Скорость» из GameChrome.SpeedSteps (specs/player/trial-labels.md,
        /// раздел 1): текущая ступень — вид главной кнопки (фон акцента), остальные второстепенные;
        /// скорость вне ступеней — не подсвечена ни одна. Кнопки доступны жесту.</summary>
        private void RebuildSpeedRow()
        {
            if (speedRow == null)
            {
                return;
            }

            speedRow.Children.Clear();
            foreach (var (text, stepSpeed) in GameChrome.SpeedSteps)
            {
                var selected = shownSpeed != null && Math.Abs(stepSpeed - shownSpeed.Value) <= 0.01;
                var button = MakeSpeedSegment(text, selected);
                double segmentSpeed = stepSpeed;
                void Pick()
                {
                    SpeedSelected?.Invoke(segmentSpeed);
                }

                button.Click += (s, e) => Pick();
                Gesture.SetAction(button, Pick); // цель жеста (S74, T76)
                speedRow.Children.Add(button);
            }
        }

        /// <summary>Кнопка ступени ряда «Скорость»: высота 32, радиус 16, боковые поля 6; выбранная
        /// на акценте, как главная кнопка, остальные второстепенные (S92, T93b).</summary>
        private static Button MakeSpeedSegment(string title, bool selected)
        {
            var button = MakeTemplatedButton(16.0, new Thickness(6, 0, 6, 0), true);
            button.Height = 32;
            button.Margin = new Thickness(0, 0, 4, 0);
            button.Background = GameStyle.Solid(selected ? GameStyle.AccentColor : GameStyle.ButtonColor);
            button.BorderBrush = GameStyle.Solid(GameStyle.PanelBorder);
            button.Content = GameStyle.MakeText(title, 13, GameStyle.Solid(selected ? GameStyle.AccentTextColor : GameStyle.TextColor));
            return button;
        }

        /// <summary>Кнопка числа игроков (trial-duel, раздел 4, T107c): вид ступени ряда
        /// «Скорость», выбранная на акценте; клик и жест зовут PlayersCountSelected.</summary>
        private Button MakePlayersSegment(string title, bool selected, int count)
        {
            var button = MakeSpeedSegment(title, selected);
            void Pick()
            {
                PlayersCountSelected?.Invoke(count);
            }

            button.Click += (s, e) => Pick();
            Gesture.SetAction(button, Pick); // цель жеста (S74, T76), как у соседних кнопок
            return button;
        }

        /// <summary>Кнопка «‹»/«›» строки «Ракурс» (specs/player/trial-catalog.md, раздел 13, T108c):
        /// вид невыбранной ступени ряда «Скорость», подсказка «Предыдущий/Следующий ракурс»; клик
        /// и жест зовут ViewStepSelected с направлением.</summary>
        private Button MakeViewStepButton(string title, string tooltip, int direction)
        {
            var button = MakeSpeedSegment(title, selected: false);
            button.ToolTip = tooltip;
            void Step()
            {
                ViewStepSelected?.Invoke(direction);
            }

            button.Click += (s, e) => Step();
            Gesture.SetAction(button, Step); // цель жеста (S74, T76), как у ступеней скорости
            return button;
        }

        /// <summary>Строка «Ракурс» карточки записи (раздел 13, T108c): окно зовёт при открытии
        /// карточки, смене исполнения, кнопках «‹»/«›», голосе и смене оформления; карточки нет —
        /// только запоминает значения для следующей сборки, как SetSpeed. Меньше двух доступных
        /// положений — обе кнопки выключены.</summary>
        public void SetViewCamera(string camera, int availableCount, bool gameForm)
        {
            shownViewCamera = camera;
            shownViewAvailable = availableCount;
            shownViewGameForm = gameForm;
            ApplyViewCamera();
        }

        /// <summary>Подпись и доступность кнопок строки «Ракурс» из запомненного (T108c).</summary>
        private void ApplyViewCamera()
        {
            if (viewLabel == null || viewPrevButton == null || viewNextButton == null)
            {
                return; // карточки нет: значения применит RebuildRecord при сборке
            }

            viewLabel.Text = ViewLabelText(shownViewCamera, shownViewGameForm);
            var enabled = shownViewAvailable >= 2;
            viewPrevButton.IsEnabled = enabled;
            viewNextButton.IsEnabled = enabled;
        }

        /// <summary>Подпись положения (specs/player/trial-labels.md, раздел 1): «Ракурс 5» в игре
        /// (число без ведущего нуля, как GameChrome.SetCamera), «Ракурс c05» в отладке.</summary>
        private static string ViewLabelText(string camera, bool gameForm)
        {
            return "Ракурс " + (gameForm && int.TryParse(camera.TrimStart('c'), System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var number)
                ? number.ToString(System.Globalization.CultureInfo.InvariantCulture)
                : camera);
        }

        /// <summary>Сенсор запущен: кнопка «Перезаписать мерки» доступна у существующего профиля (S67, T71).</summary>
        public void SetSensor(bool running)
        {
            sensorRunning = running;
            if (remeasureButton != null)
            {
                remeasureButton.IsEnabled = running && editingProfileId != null;
            }

            if (CurrentScreen == PreGameScreen.Login)
            {
                UpdateLogin();
            }
        }

        /// <summary>
        /// Сцена входа (specs/player/trial-pre-game.md, S63, T72a): призрак-руководитель, силуэт человека,
        /// счёт руководителя. Статичный вид: фигура ростом 1,9 м вписана в высоту сцены с полями 8 процентов,
        /// пол на 92 процентах высоты, камера на корне призрака по центру сцены 420.
        /// </summary>
        public void SetRitualScene(CanonicalFrame leader, CanonicalFrame? user, int count, string caption)
        {
            loginScene.SetReference(leader);
            loginScene.SetUser(user, null);
            loginScene.SetStaticView((520 * 0.84) / 1.9, 520 * 0.92, 210);
            leaderCount = count;
            leaderCaption = caption;
            if (CurrentScreen == PreGameScreen.Login)
            {
                UpdateLogin();
            }
        }

        /// <summary>Состояние ритуала и совпадение с профилями: обновляет блок состояния входа (S63, T72a).</summary>
        public void SetRitual(RitualState state, ProfileMatch match, string hint)
        {
            ritualState = state;
            ritualMatch = match;
            ritualHint = hint;
            if (CurrentScreen == PreGameScreen.Login)
            {
                UpdateLogin();
            }
        }

        /// <summary>Вход вдвоём включён или выключен (trial-duel, раздел 4, T107c): сцена и блок
        /// состояния переключаются; при выключении строки мест очищаются. Повторный вызов с тем же
        /// значением ничего не меняет.</summary>
        public void SetLoginDuo(bool on)
        {
            if (duoLoginOn == on)
            {
                return;
            }

            duoLoginOn = on;
            loginDuoSceneFrame.Visibility = on ? Visibility.Visible : Visibility.Collapsed;
            loginSceneFrame.Visibility = on ? Visibility.Collapsed : Visibility.Visible;
            if (on)
            {
                if (CurrentScreen == PreGameScreen.Login)
                {
                    UpdateLoginDuo();
                }

                return;
            }

            duoLeftLine.Text = string.Empty;
            duoRightLine.Text = string.Empty;
            duoPlayVisible = false;
            duoLeftButtons = DuoSlotButtons.None;
            duoRightButtons = DuoSlotButtons.None;
            duoHeading = string.Empty;
            duoNote = string.Empty;
            if (CurrentScreen == PreGameScreen.Login)
            {
                UpdateLoginState();
            }
        }

        /// <summary>Сцена входа вдвоём (trial-duel, раздел 4, T107c): призрак-руководитель в центре,
        /// силуэты мест слева и справа; счёт руководителя общий с одиночным входом.</summary>
        public void SetRitualSceneDuo(CanonicalFrame leader, CanonicalFrame? left, CanonicalFrame? right, int count, string caption)
        {
            SetDuoSilhouette(loginDuoCenter, leader);
            SetDuoSilhouette(loginDuoLeft, left);
            SetDuoSilhouette(loginDuoRight, right);
            leaderCount = count;
            leaderCaption = caption;
            if (CurrentScreen == PreGameScreen.Login)
            {
                UpdateLogin();
            }
        }

        /// <summary>Состояние входа вдвоём (trial-duel, раздел 4, T107c): заголовок, пояснение,
        /// строки мест, прогресс мест; кнопки каждого места по результату счёта и «Играть
        /// вдвоём» — только когда за обоими местами закреплены профили (T107c2).</summary>
        public void SetRitualDuo(string heading, string note, string leftLine, double leftProgress01,
            DuoSlotButtons leftButtons, string rightLine, double rightProgress01,
            DuoSlotButtons rightButtons, bool playVisible)
        {
            duoHeading = heading;
            duoNote = note;
            duoLeftLineText = leftLine;
            duoRightLineText = rightLine;
            duoLeftProgress01 = leftProgress01;
            duoRightProgress01 = rightProgress01;
            duoLeftButtons = leftButtons;
            duoRightButtons = rightButtons;
            duoPlayVisible = playVisible;
            if (CurrentScreen == PreGameScreen.Login)
            {
                UpdateLoginDuo();
            }
        }

        /// <summary>«Войти вдвоём» на одиночном входе (trial-duel, раздел 4, T107c2): счёт
        /// окончен и в кадре два человека и больше — кнопка рядом с кнопками результата.</summary>
        public void SetDuoJoinOffer(bool on)
        {
            if (duoJoinOffer == on)
            {
                return;
            }

            duoJoinOffer = on;
            if (CurrentScreen == PreGameScreen.Login && !duoLoginOn)
            {
                UpdateLoginState();
            }
        }

        /// <summary>Силуэт места на сцене входа вдвоём (T107c): копия призрака руководителя,
        /// масштаб вписывает позу в колонку силуэта; человека на месте нет — силуэт прячется.</summary>
        private void SetDuoSilhouette(GhostCanvas canvas, CanonicalFrame? frame)
        {
            if (frame == null)
            {
                canvas.Visibility = Visibility.Collapsed;
                return;
            }

            canvas.Visibility = Visibility.Visible;
            canvas.SetReference(frame);
            var hScale = (520 * 0.84) / 1.9;
            var widthM = canvas.ReferencePoseWidthM();
            var scale = widthM > 0.3 ? Math.Min(hScale, (canvas.Width * 0.88) / widthM) : hScale;
            canvas.SetStaticView(scale, 520 * 0.92, canvas.Width / 2);
        }

        /// <summary>Вид блока состояния входа по режиму (T107c): duo — две строки, иначе одиночный.</summary>
        private void UpdateLogin()
        {
            if (duoLoginOn)
            {
                UpdateLoginDuo();
            }
            else
            {
                UpdateLoginState();
            }
        }

        /// <summary>Блок состояния входа вдвоём (trial-duel, раздел 4, T107c): заголовок и пояснение
        /// от окна, цифра счёта руководителя общая, две строки мест: у закончившего счёт — «Войти
        /// одному» в ряду строки и кнопки результата под строкой (T107c2).</summary>
        private void UpdateLoginDuo()
        {
            loginHeading.Text = duoHeading;
            loginNote.Text = duoNote;
            var showDigit = leaderCount > 0 && !duoPlayVisible;
            loginDigit.Text = showDigit
                ? leaderCount.ToString(System.Globalization.CultureInfo.InvariantCulture)
                : string.Empty;
            loginDigitCaption.Text = showDigit ? leaderCaption : string.Empty;
            loginProgress.Visibility = Visibility.Collapsed;
            loginButtons.Visibility = Visibility.Collapsed;
            loginDuoPanel.Visibility = Visibility.Visible;
            duoLeftLine.Text = duoLeftLineText;
            duoRightLine.Text = duoRightLineText;
            if (duoLeftBar.Child is Border leftFill)
            {
                leftFill.Width = Math.Max(0.0, Math.Min(1.0, duoLeftProgress01)) * 320;
            }

            if (duoRightBar.Child is Border rightFill)
            {
                rightFill.Width = Math.Max(0.0, Math.Min(1.0, duoRightProgress01)) * 320;
            }

            duoLeftSoloButton.Visibility = duoLeftButtons == DuoSlotButtons.Solo
                ? Visibility.Visible
                : Visibility.Collapsed;
            duoRightSoloButton.Visibility = duoRightButtons == DuoSlotButtons.Solo
                ? Visibility.Visible
                : Visibility.Collapsed;
            RebuildDuoExtraRow(duoLeftExtra, duoLeftButtons, PlayerSide.Left);
            RebuildDuoExtraRow(duoRightExtra, duoRightButtons, PlayerSide.Right);
            duoPlayButton.Visibility = duoPlayVisible ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>Ряд строки места входа вдвоём: строка с переносом по словам и «Войти одному»
        /// в одном ряду (trial-duel, раздел 4, T107c, T107c2); кнопка прячется до конца счёта.</summary>
        private static void BuildDuoSideRow(StackPanel row, TextBlock line, Button solo)
        {
            line.VerticalAlignment = VerticalAlignment.Center;
            line.Width = 360;
            line.TextWrapping = TextWrapping.Wrap;
            row.Children.Add(line);
            solo.Margin = new Thickness(12, 0, 0, 0);
            solo.VerticalAlignment = VerticalAlignment.Center;
            row.Children.Add(solo);
        }

        /// <summary>Кнопки результата места под строкой (trial-duel, раздел 4, T107c2): «Это я»
        /// и «Выбрать профиль» при предложении, «Выбрать профиль» и «Новый профиль» без узнавания;
        /// до конца счёта и с закреплённым профилем ряд пуст.</summary>
        private void RebuildDuoExtraRow(StackPanel row, DuoSlotButtons buttons, PlayerSide side)
        {
            row.Children.Clear();
            row.Margin = buttons == DuoSlotButtons.None || buttons == DuoSlotButtons.Solo
                ? new Thickness(0)
                : new Thickness(0, 8, 0, 0);
            if (buttons == DuoSlotButtons.Confirm)
            {
                row.Children.Add(MakeDuoSlotButton("Это я", 180, true, () => DuoSlotAccepted?.Invoke(side)));
                row.Children.Add(MakeDuoSlotButton("Выбрать профиль", 200, false, () => DuoSlotProfile?.Invoke(side)));
            }
            else if (buttons == DuoSlotButtons.Choose)
            {
                row.Children.Add(MakeDuoSlotButton("Выбрать профиль", 200, false, () => DuoSlotProfile?.Invoke(side)));
                row.Children.Add(MakeDuoSlotButton("Новый профиль", 200, false, () => DuoSlotNewProfile?.Invoke(side)));
            }
        }

        /// <summary>Кнопка результата места с промежутком 12, как в ряду кнопок одиночного входа (T107c2).</summary>
        private Button MakeDuoSlotButton(string text, double width, bool primary, Action onClick)
        {
            var button = primary
                ? GameStyle.MakePrimaryButton(text, width)
                : GameStyle.MakeSecondaryButton(text, width);
            button.Margin = new Thickness(0, 0, 12, 0);
            button.Click += (s, e) => onClick();
            return button;
        }

        /// <summary>Полоса прогресса места входа вдвоём — как полоса одиночного входа (T107c).</summary>
        private static Border MakeDuoBar()
        {
            var fillBrush = new LinearGradientBrush(GameStyle.AccentColor, GameStyle.ScoreColor, 0.0);
            fillBrush.Freeze();
            return new Border
            {
                Width = 320,
                Height = 8,
                Margin = new Thickness(0, 8, 0, 0),
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center,
                CornerRadius = new CornerRadius(4),
                Background = GameStyle.Solid(GameStyle.TrackColor),
                Child = new Border
                {
                    CornerRadius = new CornerRadius(4),
                    HorizontalAlignment = HorizontalAlignment.Left,
                    Background = fillBrush,
                },
            };
        }

        /// <summary>Обновляет блок состояния входа (S63, T72a): заголовок, пояснение, цифру счёта,
        /// полосу прогресса и кнопки по состоянию ритуала, совпадению и режиму перезаписи.</summary>
        private void UpdateLoginState()
        {
            // блок входа вдвоём виден только в режиме duo (его ведёт UpdateLoginDuo)
            loginDuoPanel.Visibility = Visibility.Collapsed;
            loginProgress.Visibility = Visibility.Visible;
            loginButtons.Visibility = Visibility.Visible;
            var phase = ritualState.Phase;
            var profile = ritualMatch.Profile;
            // итог ритуала: Done (мерки «в стороны») или TimedOut с мерками стойки (S63); в перезаписи узнавания нет
            var final = !remeasureMode && (phase == RitualPhase.Done || phase == RitualPhase.TimedOut);
            var known = final && profile != null && ritualMatch.Similarity >= ProfileMatcher.KnownAt;
            var suggest = final && profile != null && ritualMatch.Similarity >= ProfileMatcher.SuggestAt;

            // заголовок (S63, T72a; specs/player/trial-labels.md, раздел 5): в перезаписи имя режима;
            // после ритуала приветствие, вопрос или «Похоже, вы здесь впервые»; при таймауте
            // успокаивающая строка; иначе подсказка окна, а при пустой — приглашение к ритуалу
            if (remeasureMode)
            {
                loginHeading.Text = remeasureName.Length > 0 ? "Перезапись мерок: " + remeasureName : "Перезапись мерок";
            }
            else if (known)
            {
                loginHeading.Text = "Привет, " + profile!.Name;
            }
            else if (suggest)
            {
                loginHeading.Text = "Это вы, " + profile!.Name + "?";
            }
            else if (phase == RitualPhase.Done)
            {
                loginHeading.Text = "Похоже, вы здесь впервые";
            }
            else if (phase == RitualPhase.TimedOut)
            {
                loginHeading.Text = "Не получилось, повторим";
            }
            else
            {
                // без сенсора причина названа заголовком
                loginHeading.Text = ritualHint.Length > 0
                    ? ritualHint
                    : sensorRunning ? "Встаньте перед сенсором и повторяйте за призраком" : "Сенсор не подключён";
            }

            // пояснение (S63; specs/player/trial-labels.md, раздел 5): числа сходства на экране нет
            // (оно в журнале окна); до финала ритуала и в перезаписи — по сенсору (без сенсора —
            // как смотреть треки и как получить оценку); после финала узнавание и «Это вы, Имя?» —
            // пусто, полный ритуал без совпадения зовёт создать или выбрать профиль, иначе ветка
            // таймаута (final гарантирует Done или TimedOut)
            if (!final)
            {
                loginNote.Text = sensorRunning
                    ? string.Empty
                    : "Выберите профиль, чтобы смотреть треки без оценки. Для оценки подключите сенсор и запустите окно заново";
            }
            else if (known || suggest)
            {
                loginNote.Text = string.Empty;
            }
            else if (phase == RitualPhase.Done)
            {
                loginNote.Text = "Создайте профиль или выберите из списка";
            }
            else
            {
                loginNote.Text = "Повторите движение за призраком или выберите профиль из списка";
            }

            // цифра счёта (S63, T72a): счёт руководителя виден, пока ритуал не завершён и не сорван
            var showDigit = leaderCount > 0 && phase != RitualPhase.Done && phase != RitualPhase.TimedOut;
            loginDigit.Text = showDigit
                ? leaderCount.ToString(System.Globalization.CultureInfo.InvariantCulture)
                : string.Empty;
            loginDigitCaption.Text = showDigit ? leaderCaption : string.Empty;

            // полоса прогресса человека (S63, T72a): заполнение слева шириной Progress01 * 320
            if (loginProgress.Child is Border fill)
            {
                fill.Width = Math.Max(0.0, Math.Min(1.0, ritualState.Progress01)) * 320;
            }

            RebuildLoginButtons(known, suggest);
        }

        /// <summary>Ряд кнопок входа с промежутком 12 по состоянию (S63, T72a);
        /// в режиме перезаписи мерок добавляется «Отмена».</summary>
        private void RebuildLoginButtons(bool known, bool suggest)
        {
            loginButtons.Children.Clear();
            var phase = ritualState.Phase;
            if (phase == RitualPhase.Done)
            {
                if (known)
                {
                    AddLoginButton(GameStyle.MakePrimaryButton("Это я", 180), () => LoginAccepted?.Invoke());
                }
                else if (suggest)
                {
                    AddLoginButton(GameStyle.MakePrimaryButton("Это я", 180), () => LoginAccepted?.Invoke());
                    AddLoginButton(GameStyle.MakeSecondaryButton("Выбрать профиль", 200), () => ProfileOpened?.Invoke());
                    AddLoginButton(GameStyle.MakeSecondaryButton("Новый профиль", 200), OpenNewProfileScreen);
                }
                else
                {
                    AddLoginButton(GameStyle.MakePrimaryButton("Новый профиль", 200), OpenNewProfileScreen);
                    AddLoginButton(GameStyle.MakeSecondaryButton("Выбрать профиль", 200), () => ProfileOpened?.Invoke());
                }
            }
            else if (phase == RitualPhase.TimedOut)
            {
                if (known)
                {
                    AddLoginButton(GameStyle.MakePrimaryButton("Это я", 180), () => LoginAccepted?.Invoke());
                }
                else if (suggest)
                {
                    AddLoginButton(GameStyle.MakePrimaryButton("Это я", 180), () => LoginAccepted?.Invoke());
                }

                // без узнавания «Повторить» главное действие, с узнаванием по стойке — второстепенное
                var repeat = known || suggest
                    ? GameStyle.MakeSecondaryButton("Повторить", 180)
                    : GameStyle.MakePrimaryButton("Повторить", 180);
                AddLoginButton(repeat, () => RitualRequested?.Invoke(null));
                if (known || suggest)
                {
                    AddLoginButton(GameStyle.MakeSecondaryButton("Выбрать профиль", 200), () => ProfileOpened?.Invoke());
                }
                else
                {
                    AddLoginButton(GameStyle.MakeSecondaryButton("Выбрать профиль", 200), () => ProfileOpened?.Invoke());
                }
            }
            else if (!sensorRunning)
            {
                AddLoginButton(GameStyle.MakeSecondaryButton("Выбрать профиль", 200), () => ProfileOpened?.Invoke());
            }

            // «Войти вдвоём» (trial-duel, раздел 4, T107c2): счёт одного окончен, в кадре два
            // человека и больше — режим входа не меняется, кнопка ведёт на вход вдвоём с начала
            if (duoJoinOffer && !remeasureMode)
            {
                AddLoginButton(GameStyle.MakeSecondaryButton("Войти вдвоём", 200), () => DuoJoinRequested?.Invoke());
            }

            if (remeasureMode)
            {
                AddLoginButton(GameStyle.MakeSecondaryButton("Отмена", 180), () => ProfileClosed?.Invoke());
            }
        }

        /// <summary>Кнопка в ряд кнопок входа с промежутком 12 (S63, T72a).</summary>
        private void AddLoginButton(Button button, Action onClick)
        {
            button.Margin = new Thickness(0, 0, 12, 0);
            button.Click += (s, e) => onClick();
            loginButtons.Children.Add(button);
        }

        /// <summary>«Новый профиль» на входе и под строкой места входа вдвоём (S63, T72a;
        /// trial-duel, раздел 4, T107c2): экран профиля с панелью правки в режиме создания;
        /// событие наружу не уходит (S67, T71).</summary>
        public void OpenNewProfileScreen()
        {
            OpenProfileEditor(null);
            Show(PreGameScreen.Profile);
        }

        /// <summary>
        /// Кадр для миниатюры (specs/player/trial-pre-game.md, S65, T69b): кадры с меньшим числом
        /// валидных костей заменяются ближайшим кадром с семью и более валидными костями из восьми
        /// не дальше 5 секунд — сначала вперёд по времени шагом 0,1 с, потом назад; такого нет — null.
        /// </summary>
        internal static CanonicalFrame? PickPose(CanonicalTrack track, double tSec)
        {
            var frame = track.Sample(tSec);
            if (ValidBoneCount(frame) >= 7)
            {
                return frame;
            }

            for (var offset = 0.1; offset <= 5.0 + 1e-9; offset += 0.1)
            {
                var ahead = track.Sample(tSec + offset);
                if (ValidBoneCount(ahead) >= 7)
                {
                    return ahead;
                }

                var behind = track.Sample(tSec - offset);
                if (ValidBoneCount(behind) >= 7)
                {
                    return behind;
                }
            }

            return null;
        }

        /// <summary>Число валидных костей кадра.</summary>
        private static int ValidBoneCount(CanonicalFrame frame)
        {
            var n = 0;
            foreach (var valid in frame.BoneValid)
            {
                if (valid)
                {
                    n++;
                }
            }

            return n;
        }

        /// <summary>
        /// Экран обучения (specs/player/trial-gesture-menu.md, S80-S82, T78): шаг, наставник, силуэт человека
        /// (null: человека нет), сдвиг головы наставника в метрах и часы наставника. Панель шага перестраивается
        /// только при смене шага; сцена и учебный курсор обновляются каждым вызовом (не реже 15 раз в секунду).
        /// </summary>
        public void ShowTutorial(
            TutorialStep step, CanonicalFrame leader, CanonicalFrame? user, double headShiftXM, double headShiftYM, double tSec)
        {
            if (step != tutorialStep)
            {
                tutorialStep = step;
                RebuildTutorialPanel();
            }

            tutorialScene.HeadShiftXM = headShiftXM;
            tutorialScene.HeadShiftYM = headShiftYM;
            tutorialScene.SetReference(leader);
            tutorialScene.SetUser(user, null);
            tutorialScene.SetStaticView((520 * 0.84) / 1.9, 520 * 0.92, 210);

            // учебный курсор (S81): на шагах наведения и кивка кольцо на высоте кисти наставника, 151 пиксель
            // от верха сцены, с отступом от центра; на остальных шагах курсора нет (редакция 2)
            var cursorStep = step == TutorialStep.Point || step == TutorialStep.Nod;
            tutorialCursorLayer.Visibility = cursorStep ? Visibility.Visible : Visibility.Collapsed;
            if (cursorStep)
            {
                var offset = step == TutorialStep.Point
                    ? 90.0 * Math.Sin((2.0 * Math.PI * tSec) / GestureLeader.PointPeriodSec)
                    : 15.0;
                var x = 210.0 + offset;
                Canvas.SetLeft(tutorialCursorRing, x - 12.0);
                Canvas.SetTop(tutorialCursorRing, 151.0 - 12.0);
                tutorialCursorLine.X1 = 210.0;
                tutorialCursorLine.Y1 = 151.0;
                tutorialCursorLine.X2 = x;
                tutorialCursorLine.Y2 = 151.0;
            }
        }

        /// <summary>Кнопка звука обучения (S81): голос включён или выключен.</summary>
        public void SetTutorialSpeaker(bool on)
        {
            tutorialSoundButton.Content = on ? "🔊" : "🔇";
        }

        /// <summary>Панель шага обучения (S80, S82): заголовок, пояснение, точки и кнопки; вызывается при смене шага.</summary>
        private void RebuildTutorialPanel()
        {
            var step = tutorialStep ?? TutorialStep.Point;
            var stepIndex = Array.IndexOf(TutorialOrder, step);
            tutorialTitle.Text = GestureLeader.Title(step);
            tutorialCaption.Text = GestureLeader.Caption(step);
            for (var i = 0; i < tutorialDots.Length; i++)
            {
                // 0 пройдено, 1 текущая, 2 будущее
                var state = i < stepIndex ? 0 : i == stepIndex ? 1 : 2;
                var dot = tutorialDots[i];
                dot.Fill = state == 0 ? GameStyle.Solid(GameStyle.AccentColor) : null;
                dot.StrokeThickness = state == 0 ? 0.0 : 2.0;
                dot.Stroke = state == 1
                    ? GameStyle.Solid(GameStyle.AccentColor)
                    : state == 2 ? GameStyle.Solid(GameStyle.PanelBorder) : null;
            }

            // учебная кнопка только на шаге кивка (S82, редакция 2)
            tutorialPracticeButton!.Visibility = step == TutorialStep.Nod
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        /// <summary>Вкладка класса записей (S144; T95, разделы 3, 6, 9; T98, раздел 12):
        /// страница открывается первая.</summary>
        public void SetClass(bool advanced, bool full = false)
        {
            classAdvanced = advanced;
            classFull = full;
            recordsPage = 0;
            if (CurrentScreen == PreGameScreen.Records)
            {
                RebuildRecords();
            }
        }

        /// <summary>Открывает последнюю страницу листания карточек (T98, раздел 12): состояние
        /// снимка library-full-last.</summary>
        public void ShowLastPage()
        {
            var pageCount = PageCount();
            if (pageCount > 0)
            {
                recordsPage = pageCount - 1;
                if (CurrentScreen == PreGameScreen.Records)
                {
                    RebuildRecords();
                }
            }
        }

        /// <summary>Число страниц карточек открытой вкладки (S144; T98, раздел 12).</summary>
        private int PageCount()
        {
            var count = BuildCards(genreCode, classAdvanced, classFull).Count;
            return (count + CardsPerPage - 1) / CardsPerPage;
        }

        /// <summary>Число страниц стилей (S143).</summary>
        private int StylesPageCount()
        {
            return (RecordCatalog.GenreOrder.Length + StylesPerPage - 1) / StylesPerPage;
        }

        /// <summary>Листание страницы карточек записей (S144; T98, раздел 12): шаг −1 или +1,
        /// за границей — ничего.</summary>
        private void TurnPage(int step)
        {
            var page = recordsPage + step;
            if (page < 0 || page >= PageCount())
            {
                return;
            }

            recordsPage = page;
            RebuildRecords();
        }

        /// <summary>Листание страницы стилей (S143): шаг −1 или +1, за границей — ничего.</summary>
        private void TurnStylesPage(int step)
        {
            var page = stylesPage + step;
            if (page < 0 || page >= StylesPageCount())
            {
                return;
            }

            stylesPage = page;
            RebuildStyles();
        }

        /// <summary>Первая запись связки номера типа на открытой вкладке класса (T95, разделы 9-10;
        /// S87, T82): связки с таким номером на вкладке нет — null.</summary>
        public RecordEntry? RecordOfType(int typeNumber)
        {
            foreach (var card in BuildCards(genreCode, classAdvanced, classFull))
            {
                if (int.TryParse(card.TypeNo, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var number)
                    && number == typeNumber)
                {
                    return card.Takes[0];
                }
            }

            return null;
        }

        /// <summary>
        /// Индикатор голоса в шапке (specs/player/trial-voice-menu.md, S86, S88, T82; specs/player/trial-labels.md,
        /// раздел 5): причина («голос недоступен», «нет микрофона», «выключен»), последняя фраза или «слушаю»;
        /// уровень звука 0..1.
        /// </summary>
        public void SetVoice(VoiceStatus status, double level01, string lastPhrase)
        {
            string text;
            switch (status)
            {
                case VoiceStatus.NoModel:
                    text = "голос недоступен";
                    break;
                case VoiceStatus.NoDevice:
                    text = "нет микрофона";
                    break;
                case VoiceStatus.Off:
                    text = "выключен";
                    break;
                case VoiceStatus.Disabled:
                    text = lastPhrase;
                    break;
                default:
                    text = lastPhrase.Length > 0 ? lastPhrase : "слушаю";
                    break;
            }

            voiceText.Text = text;
            voiceButton.Opacity = status == VoiceStatus.Listening ? 1.0 : 0.5;
            voiceLevelFill.Width = Math.Max(0.0, Math.Min(1.0, level01)) * 60.0;
        }

        /// <summary>Показывает экран до трека (S140, T68, T71, T72a): вход, главное меню, стиль,
        /// записи, карточка записи, профиль, обучение, заглушка сцены.</summary>
        public void Show(PreGameScreen screen, string? remeasureProfileId = null)
        {
            // возврат с входа на профили в режиме перезаписи экран возврата не меняет: «Назад» ведёт туда,
            // откуда профили были открыты до перезаписи (S67)
            if (screen == PreGameScreen.Profile && CurrentScreen != PreGameScreen.Profile && !remeasureMode)
            {
                ProfileReturnScreen = CurrentScreen;
            }

            CurrentScreen = screen;
            remeasureMode = remeasureProfileId != null;
            remeasureName = remeasureMode ? ProfileById(remeasureProfileId!)?.Name ?? string.Empty : string.Empty;
            if (screen == PreGameScreen.Styles)
            {
                stylesPage = 0; // вход на экран — первая страница (S142, контракт «Листание»)
            }

            if (screen == PreGameScreen.Records)
            {
                recordsPage = 0; // вход на экран — первая страница (S142, контракт «Листание»)
            }

            loginScreen.Visibility = screen == PreGameScreen.Login ? Visibility.Visible : Visibility.Collapsed;
            recordScreen.Visibility = screen == PreGameScreen.Record ? Visibility.Visible : Visibility.Collapsed;
            profileScreen.Visibility = screen == PreGameScreen.Profile ? Visibility.Visible : Visibility.Collapsed;
            tutorialScreen.Visibility = screen == PreGameScreen.Tutorial ? Visibility.Visible : Visibility.Collapsed;
            stubScreen.Visibility = screen == PreGameScreen.Stub ? Visibility.Visible : Visibility.Collapsed;
            switch (screen)
            {
                case PreGameScreen.Menu:
                    RebuildMenu();
                    break;
                case PreGameScreen.Styles:
                    RebuildStyles();
                    break;
                case PreGameScreen.Records:
                    RebuildRecords();
                    break;
                default:
                    row1Grid.Children.Clear(); // прежние экраны цели в рядах сетки не занимают
                    row2Grid.Children.Clear();
                    break;
            }

            if (screen == PreGameScreen.Profile)
            {
                // ничего не выбрано и есть текущий профиль: выбран он (S67, T72a)
                if (selectedProfileId == null && profileState.CurrentId != null)
                {
                    selectedProfileId = profileState.CurrentId;
                }

                if (profilePanelMode == ProfilePanelMode.Nothing
                    && selectedProfileId != null
                    && ProfileById(selectedProfileId) != null)
                {
                    profilePanelMode = ProfilePanelMode.Details;
                    RebuildProfileList();
                    RebuildProfilePanel();
                }
            }

            if (screen == PreGameScreen.Login)
            {
                UpdateLogin();
            }

            SetBreadcrumbs();
            ScreenShown?.Invoke(screen); // окно ведёт модель по переходам экрана профиля (T103d2b)
        }

        /// <summary>«‹ Назад» шапки (S142): текст уровня решает, куда вести, и там же «нет» головой.</summary>
        private void GoBack()
        {
            switch (CurrentScreen)
            {
                case PreGameScreen.Styles:
                case PreGameScreen.Stub:
                    Show(PreGameScreen.Menu);
                    break;
                case PreGameScreen.Records:
                    Show(PreGameScreen.Styles);
                    break;
                case PreGameScreen.Record:
                    LibraryRequested?.Invoke(); // «‹ Записи»: тот же путь, что прежняя кнопка «Назад» карточки
                    break;
                case PreGameScreen.Tutorial:
                    Show(PreGameScreen.Menu); // уход из обучения иначе, чем по шагам: не отмечается (S80)
                    break;
                case PreGameScreen.Profile:
                    ProfileClosed?.Invoke(); // «‹ Назад» на экране профиля (S67)
                    break;
            }
        }

        /// <summary>Главное меню (S140, T109lb): пять кнопок в ряд 1, ряд 2 пуст.</summary>
        private void RebuildMenu()
        {
            row1Grid.Children.Clear();
            row2Grid.Children.Clear();
            AddMenuButton(0, "Танцевать", () => Show(PreGameScreen.Styles));
            AddMenuButton(1, "Обучение", () => TutorialRequested?.Invoke());
            AddMenuButton(2, "Настройка сцены", () => OpenStub("Настройка сцены"));
            AddMenuButton(3, "Параметры сцены", () => OpenStub("Параметры сцены"));
            AddMenuButton(4, "3D сцена", () => OpenStub("3D сцена"));
        }

        /// <summary>Кнопка главного меню в колонке ряда 1 (S140); клик и жест зовут одно действие.</summary>
        private void AddMenuButton(int column, string text, Action onClick)
        {
            var button = MakeTargetButton(text);
            Grid.SetColumn(button, column * 2);
            button.Click += (s, e) => onClick();
            Gesture.SetAction(button, onClick); // цель жеста: кнопка сама и есть её зона (S74)
            row1Grid.Children.Add(button);
        }

        /// <summary>Заглушка экрана сцены (S140): заголовок пункта меню, целей нет, кроме шапки.</summary>
        private void OpenStub(string title)
        {
            stubTitle = title;
            Show(PreGameScreen.Stub);
        }

        /// <summary>Экран «Стиль» (S143): все стили в порядке GenreOrder страницами по восемь;
        /// ряд 1 пять, ряд 2 три и листание «‹»/«›» в колонках 4 и 5, одной страницы нет — листания нет.</summary>
        private void RebuildStyles()
        {
            row1Grid.Children.Clear();
            row2Grid.Children.Clear();
            styleButtonTitles.Clear();
            selectedStyleButtonTitle = null;
            var pageCount = StylesPageCount();
            if (stylesPage >= pageCount)
            {
                stylesPage = Math.Max(0, pageCount - 1);
            }

            var start = stylesPage * StylesPerPage;
            var codes = RecordCatalog.GenreOrder;
            for (var i = 0; i < StylesPerPage && start + i < codes.Length; i++)
            {
                var code = codes[start + i];
                var name = RecordCatalog.GenreName(code);
                var selected = code == genreCode;
                var button = MakeTargetButton(name);
                MarkTargetSelected(button, selected);
                styleButtonTitles.Add(name);
                if (selected)
                {
                    selectedStyleButtonTitle = name;
                }

                void Pick()
                {
                    SetGenre(code); // выбор стиля открывает «Записи» (S143)
                }

                button.Click += (s, e) => Pick();
                Gesture.SetAction(button, Pick); // цель жеста (S74)
                // ряд 1 пять целей, ряд 2 три (при четырёх колонках: 4 и 4, «Считалка»)
                var grid = i < gridColumns ? row1Grid : row2Grid;
                Grid.SetColumn(button, (i % gridColumns) * 2);
                grid.Children.Add(button);
            }

            // листание (S143): «‹» и «›» в колонках 4 и 5 ряда 2, одной страницы нет — кнопок нет;
            // на первой странице «‹» и на последней «›» ничего не делают (выключены и приглушены)
            stylesPrevButton = null;
            stylesNextButton = null;
            if (pageCount > 1)
            {
                stylesPrevButton = MakePageButton("‹", "Предыдущая страница стилей", stylesPage > 0);
                stylesPrevButton.Click += (s, e) => TurnStylesPage(-1);
                Grid.SetColumn(stylesPrevButton, (gridColumns - 2) * 2);
                row2Grid.Children.Add(stylesPrevButton);
                stylesNextButton = MakePageButton("›", "Следующая страница стилей", stylesPage < pageCount - 1);
                stylesNextButton.Click += (s, e) => TurnStylesPage(1);
                Grid.SetColumn(stylesNextButton, (gridColumns - 1) * 2);
                row2Grid.Children.Add(stylesNextButton);
            }
        }

        /// <summary>Кнопка листания ряда 2 (S143, S144): вид цели сетки, выключенная приглушена.</summary>
        private Button MakePageButton(string glyph, string tooltip, bool enabled)
        {
            var button = MakeTargetButton(glyph);
            button.ToolTip = tooltip;
            button.IsEnabled = enabled;
            button.Opacity = enabled ? 1.0 : 0.4;
            return button;
        }

        /// <summary>Экран «Записи» (S144): ряд 1 вкладки класса в колонках 1-3 («Полные» скрыта,
        /// если у стиля нет полных танцев) и листание в колонках 4 и 5; ряд 2 пять карточек
        /// выбранного класса.</summary>
        private void RebuildRecords()
        {
            row1Grid.Children.Clear();
            row2Grid.Children.Clear();

            // вкладки класса (S144; T95, разделы 4, 6): «Базовые N», «Продвинутые N» и «Полные N»,
            // вкладка видна при N больше нуля, выбранная подсвечена; порядок всюду базовые,
            // продвинутые, полные
            var basicCards = BuildCards(genreCode, false, false);
            var advancedCards = BuildCards(genreCode, true, false);
            var fullCards = BuildCards(genreCode, false, true);
            var tabIndex = 0;
            if (basicCards.Count > 0)
            {
                AddClassTab(tabIndex++, "Базовые " + basicCards.Count, !classAdvanced && !classFull, () => SetClass(false));
            }

            if (advancedCards.Count > 0)
            {
                AddClassTab(tabIndex++, "Продвинутые " + advancedCards.Count, classAdvanced && !classFull, () => SetClass(true));
            }

            if (fullCards.Count > 0)
            {
                AddClassTab(tabIndex, "Полные " + fullCards.Count, classFull, () => SetClass(false, true));
            }

            // листание карточек (S144): колонки 4 и 5 ряда 1, одной страницы нет — кнопок нет
            var allCards = BuildCards(genreCode, classAdvanced, classFull);
            var pageCount = (allCards.Count + CardsPerPage - 1) / CardsPerPage;
            if (recordsPage >= pageCount)
            {
                recordsPage = Math.Max(0, pageCount - 1);
            }

            pagePrevButton = null;
            pageNextButton = null;
            pageText = string.Empty;
            if (pageCount > 1)
            {
                pageText = "Страница " + (recordsPage + 1) + " из " + pageCount;
                pagePrevButton = MakePageButton("‹", "Предыдущая страница", recordsPage > 0);
                pagePrevButton.Click += (s, e) => TurnPage(-1);
                Grid.SetColumn(pagePrevButton, (gridColumns - 2) * 2);
                row1Grid.Children.Add(pagePrevButton);
                pageNextButton = MakePageButton("›", "Следующая страница", recordsPage < pageCount - 1);
                pageNextButton.Click += (s, e) => TurnPage(1);
                Grid.SetColumn(pageNextButton, (gridColumns - 1) * 2);
                row1Grid.Children.Add(pageNextButton);
            }

            // карточки выбранного класса (S144): пять в ряду 2, память: эталоны вне страницы освобождаются
            cardTitles.Clear();
            var shown = new HashSet<RecordEntry>();
            var start = recordsPage * CardsPerPage;
            var end = Math.Min(allCards.Count, start + CardsPerPage);
            for (var i = start; i < end; i++)
            {
                var card = allCards[i];
                var title = card.Full ? DanceTitle(card.Takes[0]) : "Связка " + card.TypeNo;
                cardTitles.Add(title);
                // при четырёх колонках пятая карточка страницы кладётся в последнюю колонку (на глаз:
                // узкое окно, карточки перцептивные); при пяти каждая в своей колонке (S144)
                var cardColumn = Math.Min(i - start, gridColumns - 1);
                row2Grid.Children.Add(MakeRecordsCard(card, title, cardColumn));
                foreach (var take in card.Takes)
                {
                    shown.Add(take);
                }
            }

            foreach (var entry in records)
            {
                if (entry.TrackRead && !shown.Contains(entry) && !ReferenceEquals(entry, currentRecord))
                {
                    entry.ReleaseTrack();
                }
            }
        }

        /// <summary>Вкладка класса на «Записях» (S144): колонка tabIndex ряда 1, выбранная подсвечена.</summary>
        private void AddClassTab(int tabIndex, string title, bool selected, Action onClick)
        {
            var button = MakeTargetButton(title);
            MarkTargetSelected(button, selected);
            button.Click += (s, e) => onClick();
            Gesture.SetAction(button, onClick); // цель жеста (S74)
            Grid.SetColumn(button, tabIndex * 2);
            row1Grid.Children.Add(button);
        }

        /// <summary>Карточка записи на «Записях» (S144): название в две строки, длительность и
        /// шкала сложности; клик и жест открывают карточку записи по Seq.</summary>
        private FrameworkElement MakeRecordsCard(RecordCard card, string title, int column)
        {
            var first = card.Takes[0];
            var body = new StackPanel
            {
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(10),
            };
            var titleLabel = GameStyle.MakeText(title, 22, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
            titleLabel.TextWrapping = TextWrapping.Wrap; // название в две строки (S144)
            titleLabel.TextAlignment = TextAlignment.Center;
            titleLabel.MaxHeight = 70; // две строки шрифта 22: длинные названия обрезаются, целиком в подсказке
            titleLabel.TextTrimming = TextTrimming.CharacterEllipsis;
            titleLabel.ToolTip = title;
            body.Children.Add(titleLabel);
            var duration = GameStyle.MakeText(
                    first.Stats == null ? "—" : FormatDuration(first.Stats.DurationSec),
                    15,
                    GameStyle.Solid(GameStyle.DimColor));
            duration.HorizontalAlignment = HorizontalAlignment.Center;
            duration.Margin = new Thickness(0, 6, 0, 0);
            body.Children.Add(duration);
            var stars = MakeStars(first.Stats?.Difficulty(DifficultyScale.Default));
            stars.HorizontalAlignment = HorizontalAlignment.Center;
            stars.Margin = new Thickness(0, 6, 0, 0);
            body.Children.Add(stars);

            var cardBorder = new Border
            {
                Background = GameStyle.Solid(GameStyle.PanelColor),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(GameStyle.Radius),
                Cursor = Cursors.Hand,
                Child = body,
            };

            // при наведении рамка акцента: триггер свойства можно задать только стилем (S70, T68)
            var style = new Style(typeof(Border));
            style.Setters.Add(new Setter(Border.BorderBrushProperty, GameStyle.Solid(GameStyle.PanelBorder)));
            var hover = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
            hover.Setters.Add(new Setter(Border.BorderBrushProperty, GameStyle.Solid(GameStyle.AccentColor)));
            style.Triggers.Add(hover);
            cardBorder.Style = style;

            cardBorder.MouseLeftButtonDown += (s, e) => RecordOpened?.Invoke(first.Seq);
            Gesture.SetAction(cardBorder, () => RecordOpened?.Invoke(first.Seq)); // цель жеста (S74)
            Grid.SetColumn(cardBorder, column * 2);
            return cardBorder;
        }

        /// <summary>
        /// Карточки стиля на вкладке класса (T95, разделы 5-6; T98, раздел 12): связки — записи стиля
        /// без Full и класса advanced, сгруппированные по номеру типа в порядке каталога; полные —
        /// по одной карточке на танец (одно исполнение), в порядке каталога. Takes каждой связки
        /// сортируются CompareTakes.
        /// </summary>
        private List<RecordCard> BuildCards(string genreCode, bool advanced, bool full)
        {
            var cards = new List<RecordCard>();
            if (full)
            {
                foreach (var entry in records)
                {
                    if (entry.GenreCode != genreCode || !entry.Full)
                    {
                        continue;
                    }

                    var card = new RecordCard
                    {
                        GenreCode = entry.GenreCode,
                        Full = true,
                        Advanced = entry.Advanced,
                        TypeNo = entry.TypeNo,
                    };
                    card.Takes.Add(entry);
                    cards.Add(card);
                }

                return cards;
            }

            foreach (var entry in records)
            {
                if (entry.GenreCode != genreCode || entry.Full || entry.Advanced != advanced)
                {
                    continue;
                }

                var card = cards.Find(c => c.TypeNo == entry.TypeNo);
                if (card == null)
                {
                    card = new RecordCard
                    {
                        GenreCode = entry.GenreCode,
                        Full = entry.Full,
                        Advanced = entry.Advanced,
                        TypeNo = entry.TypeNo,
                    };
                    cards.Add(card);
                }

                card.Takes.Add(entry);
            }

            foreach (var card in cards)
            {
                card.Takes.Sort(CompareTakes);
            }

            return cards;
        }

        /// <summary>Порядок исполнений связки (T95, раздел 5): с видео сначала, затем по номеру
        /// танцора как число, затем по имени.</summary>
        internal static int CompareTakes(RecordEntry a, RecordEntry b)
        {
            if (a.HasVideo != b.HasVideo)
            {
                return a.HasVideo ? -1 : 1;
            }

            var da = int.TryParse(a.Dancer, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var va);
            var db = int.TryParse(b.Dancer, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var vb);
            if (da && db && va != vb)
            {
                return va.CompareTo(vb);
            }

            return string.CompareOrdinal(a.Seq, b.Seq);
        }

        /// <summary>Шапка по текущему экрану (S142): слева «‹ Назад» с текстом уровня, по центру
        /// заголовок экрана, справа индикатор голоса; на входе и в главном меню «Назад» нет.</summary>
        private void SetBreadcrumbs()
        {
            // кнопка звука обучения (S81): только на обучении
            tutorialSoundButton.Visibility = CurrentScreen == PreGameScreen.Tutorial ? Visibility.Visible : Visibility.Collapsed;
            // индикатор голоса (S86): виден на экранах стиля, записей, карточки записи, профиля и обучения
            var voiceScreen = CurrentScreen == PreGameScreen.Styles || CurrentScreen == PreGameScreen.Records
                || CurrentScreen == PreGameScreen.Record || CurrentScreen == PreGameScreen.Profile
                || CurrentScreen == PreGameScreen.Tutorial;
            voiceButton.Visibility = voiceScreen ? Visibility.Visible : Visibility.Collapsed;
            voiceBox.Visibility = voiceScreen ? Visibility.Visible : Visibility.Collapsed;
            // «‹ Назад» (S142): на входе и в главном меню кнопки нет, на остальных текст по уровню
            backButton.Visibility = CurrentScreen == PreGameScreen.Login || CurrentScreen == PreGameScreen.Menu
                ? Visibility.Collapsed
                : Visibility.Visible;
            backButton.Content = GameStyle.MakeText(BackButtonText(), 15, GameStyle.Solid(GameStyle.TextColor));
            switch (CurrentScreen)
            {
                case PreGameScreen.Login:
                    breadcrumbs.Text = "Вход";
                    break;
                case PreGameScreen.Menu:
                    breadcrumbs.Text = "Главное меню";
                    break;
                case PreGameScreen.Styles:
                    breadcrumbs.Text = "Стиль";
                    break;
                case PreGameScreen.Records:
                    breadcrumbs.Text = "Записи: " + RecordCatalog.GenreName(genreCode);
                    break;
                case PreGameScreen.Record:
                    breadcrumbs.Text = currentRecord == null
                        ? "Записи"
                        : "Записи: " + currentRecord.GenreName;
                    break;
                case PreGameScreen.Tutorial:
                    breadcrumbs.Text = "Обучение";
                    break;
                case PreGameScreen.Profile:
                    breadcrumbs.Text = "Профиль";
                    break;
                case PreGameScreen.Stub:
                    breadcrumbs.Text = stubTitle;
                    break;
                default:
                    breadcrumbs.Text = string.Empty;
                    break;
            }
        }

        /// <summary>Текст «‹ Назад» по уровню (S142, словарь меток): куда ведёт кнопка шапки.</summary>
        private string BackButtonText()
        {
            switch (CurrentScreen)
            {
                case PreGameScreen.Styles:
                case PreGameScreen.Tutorial:
                case PreGameScreen.Stub:
                    return "‹ Главное";
                case PreGameScreen.Records:
                    return "‹ Стили";
                case PreGameScreen.Record:
                    return "‹ Записи";
                case PreGameScreen.Profile:
                    return ProfileReturnScreen == PreGameScreen.Menu
                        ? "‹ Главное"
                        : ProfileReturnScreen == PreGameScreen.Login ? "‹ Назад"
                        : ProfileReturnScreen == PreGameScreen.Styles ? "‹ Стили" : "‹ Записи";
                default:
                    return "‹ Назад";
            }
        }

        /// <summary>Сетка ряда с колонками и зазорами: колонки звёздами через колонки зазоров
        /// 0,10 высоты окна (ширину зазоров ставит UpdateGridMetrics).</summary>
        private Grid MakeTargetGrid(int columns)
        {
            var grid = new Grid();
            for (var i = 0; i < columns; i++)
            {
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                if (i < columns - 1)
                {
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(0) });
                }
            }

            ApplyGridGaps(grid);
            return grid;
        }

        /// <summary>Цель жеста сетки («Считалка», контракт): кнопка шириной в колонку и высотой
        /// 0,25 высоты окна (высоту даёт строка сетки 25), шрифт 22, текст в две строки.</summary>
        private Button MakeTargetButton(string text)
        {
            var button = MakeTemplatedButton(10.0, new Thickness(6), true);
            button.HorizontalAlignment = HorizontalAlignment.Stretch;
            button.VerticalAlignment = VerticalAlignment.Stretch;
            var label = GameStyle.MakeText(text, 22, GameStyle.Solid(GameStyle.TextColor));
            label.TextWrapping = TextWrapping.Wrap;
            label.TextAlignment = TextAlignment.Center;
            label.VerticalAlignment = VerticalAlignment.Center;
            button.Content = label;
            return button;
        }

        /// <summary>Подсветка выбранной цели: фон акцента и тёмный текст, как у прежних кнопок стиля.</summary>
        private static void MarkTargetSelected(Button button, bool selected)
        {
            button.Background = GameStyle.Solid(selected ? GameStyle.AccentColor : GameStyle.ButtonColor);
            button.BorderBrush = GameStyle.Solid(GameStyle.PanelBorder);
            if (button.Content is TextBlock label)
            {
                label.Foreground = GameStyle.Solid(selected ? GameStyle.AccentTextColor : GameStyle.TextColor);
            }
        }

        /// <summary>Зазоры колонок сетки: 0,10 высоты окна между соседними колонками («Считалка»).</summary>
        private void ApplyGridGaps(Grid grid)
        {
            var gap = root.ActualHeight > 0 ? 0.10 * root.ActualHeight : 0.0;
            for (var i = 1; i < grid.ColumnDefinitions.Count; i += 2)
            {
                grid.ColumnDefinitions[i].Width = new GridLength(gap);
            }
        }

        /// <summary>Размеры по окну: плашки шапки 0,05 H, зазоры сетки 0,10 H, число колонок ряда —
        /// пять, или четыре, если колонка вышла меньше 0,25 H («Считалка»); при смене числа колонок
        /// экран перестраивается. Сдвиг плашек от краёв ведёт UpdatePlateOffsets (T109lb2).</summary>
        private void UpdateGridMetrics()
        {
            var height = root.ActualHeight;
            var width = root.ActualWidth;
            if (height <= 0 || width <= 0)
            {
                return; // окно ещё не разметлено
            }

            var plateHeight = 0.05 * height;
            backButton.Height = plateHeight;
            profileButton.Height = plateHeight;
            UpdatePlateOffsets();
            ApplyGridGaps(row1Grid);
            ApplyGridGaps(row2Grid);
            var columns = (width - 4 * 0.10 * height) / 5 >= 0.25 * height ? 5 : 4;
            if (columns == gridColumns)
            {
                return;
            }

            gridColumns = columns;
            row1Grid.ColumnDefinitions.Clear();
            row2Grid.ColumnDefinitions.Clear();
            for (var i = 0; i < columns; i++)
            {
                row1Grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                row2Grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                if (i < columns - 1)
                {
                    row1Grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(0.10 * height) });
                    row2Grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(0.10 * height) });
                }
            }

            switch (CurrentScreen)
            {
                case PreGameScreen.Menu:
                    RebuildMenu();
                    break;
                case PreGameScreen.Styles:
                    RebuildStyles();
                    break;
                case PreGameScreen.Records:
                    RebuildRecords();
                    break;
            }
        }

        /// <summary>Сдвиг плашек шапки от боковых краёв (T109lb2, «Считалка»
        /// specs/player/trial-layout-gesture.md): центр зоны плашки не ближе 0,125 высоты окна
        /// к боковому краю (зона строится центрированием на кнопке, ширина 0,25 H), поэтому
        /// отступ плашки от края — 0,125 высоты окна минус половина ширины плашки, но не
        /// меньше прежнего. Слева прежний отступ 8; справа плашку от края отделяет правый
        /// ряд (прежний отступ ряда 16, правее плашки кнопка отладки 40 + 12). Обрезка зон
        /// верхним краем окна остаётся: плашки прижаты к верху шапки. Ширины плашек зависят
        /// от содержимого, поэтому пересчёт также ведут SizeChanged самих кнопок.</summary>
        private void UpdatePlateOffsets()
        {
            if (root.ActualHeight <= 0 || headerGearButton == null)
            {
                return; // окно ещё не разметлено или шапка не собрана
            }

            var minCenter = 0.125 * root.ActualHeight;
            var backOffset = Math.Max(minCenter - backButton.ActualWidth / 2.0, 8.0);
            backButton.Margin = new Thickness(backOffset, 4, 0, 0);
            // правее плашки профиля кнопка отладки (40 + 12): панель отодвигается, только
            // когда половине зоны плашки не хватает прежнего отступа ряда
            var gearStack = headerGearButton.ActualWidth + headerGearButton.Margin.Left;
            var rightMargin = Math.Max(minCenter - profileButton.ActualWidth / 2.0 - gearStack, 16.0);
            headerRightPanel.Margin = new Thickness(0, 4, rightMargin, 0);
        }

        /// <summary>Открывает панель правки: id null — режим создания нового профиля (S67, T71).</summary>
        private void OpenProfileEditor(string? id)
        {
            editingProfileId = id;
            profilePanelMode = ProfilePanelMode.Edit;
            var profile = id == null ? null : ProfileById(id);
            editorName = profile == null ? string.Empty : profile.Name;
            // цвет профиля, если он есть в палитре, иначе первый (S67, T71)
            editorColorIndex = profile != null && Array.IndexOf(ProfilePalette, profile.ColorHex) >= 0
                ? Array.IndexOf(ProfilePalette, profile.ColorHex)
                : 0;
            RebuildProfilePanel();
        }

        /// <summary>Клик по строке списка: выбирает профиль и показывает сведения (S67, T71).</summary>
        private void SelectProfileRow(string id)
        {
            selectedProfileId = id;
            profilePanelMode = ProfilePanelMode.Details;
            RebuildProfileList();
            RebuildProfilePanel();
        }

        /// <summary>Перестраивает список профилей: строки 64, текущий с рамкой акцента (S67, T71).</summary>
        private void RebuildProfileList()
        {
            profileListPanel.Children.Clear();
            if (profileState.Profiles.Count == 0)
            {
                profileListPanel.Children.Add(GameStyle.MakeText("Профилей пока нет", 15, GameStyle.Solid(GameStyle.DimColor)));
                return;
            }

            foreach (var profile in profileState.Profiles)
            {
                profileListPanel.Children.Add(MakeProfileRow(profile));
            }
        }

        /// <summary>Строка профиля (S67, T71): круг 32 с первой буквой, имя 16, «заходил …» по времени
        /// Москвы; текущий профиль с рамкой акцента; клик выбирает строку.</summary>
        private FrameworkElement MakeProfileRow(UserProfile profile)
        {
            var row = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            row.Children.Add(MakeAvatar(profile, 32));
            var column = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(12, 0, 0, 0) };
            column.Children.Add(GameStyle.MakeText(profile.Name, 16, GameStyle.Solid(GameStyle.TextColor)));
            var used = GameStyle.MakeText("заходил " + FormatLastUsed(profile.LastUsedUtc), 13, GameStyle.Solid(GameStyle.DimColor));
            used.Margin = new Thickness(0, 2, 0, 0);
            column.Children.Add(used);
            row.Children.Add(column);

            var border = new Border
            {
                Height = 64,
                Margin = new Thickness(0, 0, 0, 8),
                Padding = new Thickness(12, 0, 12, 0),
                Background = GameStyle.Solid(profile.Id == selectedProfileId ? GameStyle.ButtonHover : GameStyle.ButtonColor),
                BorderBrush = GameStyle.Solid(profile.Id == profileState.CurrentId ? GameStyle.AccentColor : GameStyle.PanelBorder),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10),
                Cursor = Cursors.Hand,
                Child = row,
            };
            border.MouseLeftButtonDown += (s, e) => SelectProfileRow(profile.Id);
            Gesture.SetAction(border, () => SelectProfileRow(profile.Id)); // цель жеста (S74, T76)
            return border;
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

        /// <summary>Перестраивает правую панель по режиму: ничего, сведения, правка или удаление (S67, T71).</summary>
        private void RebuildProfilePanel()
        {
            var selected = selectedProfileId == null ? null : ProfileById(selectedProfileId);
            switch (profilePanelMode)
            {
                case ProfilePanelMode.Details when selected != null:
                    profilePanel.Child = MakeProfileDetails(selected);
                    break;
                case ProfilePanelMode.Edit:
                    profilePanel.Child = MakeProfileEditor();
                    break;
                case ProfilePanelMode.Delete when deleteProfileId != null:
                    profilePanel.Child = MakeDeleteConfirm();
                    break;
                default:
                    profilePanel.Child = GameStyle.MakeText("Выберите профиль или создайте новый", 15, GameStyle.Solid(GameStyle.DimColor));
                    break;
            }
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

        /// <summary>Сведения о выбранном профиле (S67, T71): имя, мерки, «Выбрать», «Изменить»,
        /// «Удалить» и раздел «История» (trial-history, раздел 6, T103d2a) в общем прокручиваемом
        /// контейнере.</summary>
        private FrameworkElement MakeProfileDetails(UserProfile profile)
        {
            var panel = new StackPanel();
            var name = GameStyle.MakeText(profile.Name, 26, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
            name.TextWrapping = TextWrapping.Wrap;
            name.Margin = new Thickness(0, 0, 0, 10);
            panel.Children.Add(name);
            var measures = GameStyle.MakeText(MeasuresText(profile), 15, GameStyle.Solid(GameStyle.TextColor));
            measures.TextWrapping = TextWrapping.Wrap;
            panel.Children.Add(measures);

            var buttons = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 24, 0, 0) };
            var select = GameStyle.MakePrimaryButton("Выбрать", 180);
            select.IsEnabled = profile.Id != profileState.CurrentId; // у текущего профиля выключена (S67, T71)
            select.Click += (s, e) => ProfileSelected?.Invoke(profile.Id);
            buttons.Children.Add(select);
            var edit = GameStyle.MakeSecondaryButton("Изменить", 180);
            edit.Margin = new Thickness(8, 0, 0, 0);
            edit.Click += (s, e) => OpenProfileEditor(profile.Id);
            buttons.Children.Add(edit);
            var delete = GameStyle.MakeSecondaryButton("Удалить", 180);
            delete.Margin = new Thickness(8, 0, 0, 0);
            delete.Click += (s, e) =>
            {
                deleteProfileId = profile.Id;
                profilePanelMode = ProfilePanelMode.Delete;
                RebuildProfilePanel();
            };
            buttons.Children.Add(delete);
            panel.Children.Add(buttons);

            // раздел «История» после сведений (trial-history, раздел 6, T103d2a), за ним раздел
            // «Что потренировать дальше» (T103d2b); сведения и разделы идут в общем вертикальном
            // прокручиваемом контейнере, шапка экрана профиля остаётся на месте
            panel.Children.Add(MakeHistorySection());
            panel.Children.Add(MakeRecommendSection());
            detailsScroll = new ScrollViewer
            {
                Content = panel,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                // высота ограничена размером экрана профиля в SizeChanged конструктора (T103d2b):
                // низ панели выше кнопки «Назад»; 448 — значение для окна высотой 720
                MaxHeight = 448,
            };
            return detailsScroll;
        }

        /// <summary>Танец раздела «История»: связки одного стиля, класса и номера — один танец
        /// (как ряд «Исполнение» карточки), полные танцы — по записи. Key отличает танец,
        /// ButtonText — полное название по словарю со стилем первым («Локинг · базовая связка 5»,
        /// «Брейк · AlphaTeam», trial-labels, раздел 3, T103d2e), LastT — время последней попытки
        /// (по нему танцы идут от свежих).</summary>
        private sealed class HistoryDance
        {
            public string Key = string.Empty;

            public string ButtonText = string.Empty;

            public string GenreCode = string.Empty;

            public DateTime LastT = DateTime.MinValue;

            public readonly List<TrialAttempt> Attempts = new List<TrialAttempt>();
        }

        /// <summary>Танцы истории от недавно танцеванных к давно — по времени последней попытки
        /// (trial-history, раздел 6, поправка T103d2b): список истории не обязан идти по времени,
        /// поэтому порядок задаётся явной сортировкой.</summary>
        private List<HistoryDance> HistoryDances()
        {
            var dances = new List<HistoryDance>();
            var byKey = new Dictionary<string, HistoryDance>();
            foreach (var attempt in history)
            {
                var key = attempt.Level == "full"
                    ? "full|" + attempt.Seq
                    : "combo|" + attempt.Style + "|" + attempt.Level + "|" + attempt.TypeNo;
                if (!byKey.TryGetValue(key, out var dance))
                {
                    dance = new HistoryDance
                    {
                        Key = key,
                        ButtonText = DanceLabel(attempt),
                        GenreCode = attempt.Style,
                    };
                    byKey.Add(key, dance);
                    dances.Add(dance);
                }

                dance.Attempts.Add(attempt);
                if (attempt.T > dance.LastT)
                {
                    dance.LastT = attempt.T;
                }
            }

            dances.Sort((left, right) => right.LastT.CompareTo(left.LastT)); // свежие сверху
            return dances;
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

        /// <summary>Раздел «История» экрана профиля (trial-history, раздел 6, T103d2a): заголовок,
        /// выбор танца («Все танцы» и танцы с попытками), рост и рисунок итогов выбранного танца,
        /// список попыток новыми сверху; пустая история — «Пока ни одной попытки».</summary>
        private FrameworkElement MakeHistorySection()
        {
            // поля последней сборки сбрасываются: ссылки на строку роста, рисунок и список
            // кнопок — только от текущей сборки раздела (T103d2c, T103d2d)
            historyGrowthHead = null;
            historyGrowthTail = null;
            historyDanceButtons.Clear();
            var panel = new StackPanel();
            var head = GameStyle.MakeText("История", 18, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
            head.Margin = new Thickness(0, 24, 0, 0);
            panel.Children.Add(head);

            if (history.Count == 0)
            {
                var empty = GameStyle.MakeText("Пока ни одной попытки", 15, GameStyle.Solid(GameStyle.DimColor));
                empty.Margin = new Thickness(0, 8, 0, 0);
                panel.Children.Add(empty);
                return panel;
            }

            var dances = HistoryDances();
            historyDanceOrder.Clear();
            var picker = new WrapPanel { Margin = new Thickness(0, 12, 0, 0) };
            AddHistoryDanceButton(picker, MakeHistoryDanceButton("Все танцы", null, historyDanceKey == null));
            foreach (var dance in dances)
            {
                AddHistoryDanceButton(picker, MakeHistoryDanceButton(dance.ButtonText, dance.Key, historyDanceKey == dance.Key));
                historyDanceOrder.Add(dance.ButtonText);
            }

            panel.Children.Add(picker);

            var rows = new List<TrialAttempt>(history);
            if (historyDanceKey != null)
            {
                var dance = dances.Find(d => d.Key == historyDanceKey);
                if (dance != null)
                {
                    // рост выбранного танца (S6): лучшая, последняя и слово роста, когда оно есть
                    var metrics = TrialHistory.DanceMetrics(dance.Attempts);
                    var trend = "Лучшая " + Pct(metrics.Best01 ?? 0.0)
                        + " · последняя " + Pct(metrics.Last01 ?? 0.0);
                    if (metrics.TrendWord.Length > 0)
                    {
                        trend += " · " + metrics.TrendWord;
                    }

                    var trendText = GameStyle.MakeText(trend, 15, GameStyle.Solid(GameStyle.TextColor));
                    trendText.Margin = new Thickness(0, 12, 0, 0);
                    panel.Children.Add(trendText);
                    historyGrowthHead = trendText; // верх блока роста: для регрессии (T103d2d)
                    var chart = MakeHistoryChart(dance.Attempts);
                    panel.Children.Add(chart);
                    historyGrowthTail = chart; // низ блока роста: цель HistoryGrowthIntoView (T103d2d)
                }

                rows = dance?.Attempts ?? new List<TrialAttempt>();
            }

            // новые попытки сверху (S5, поправка T103d2b): порядок задаётся сортировкой по
            // времени явно — список истории не обязан идти по времени (демонстрационный не идёт)
            rows.Sort((left, right) => right.T.CompareTo(left.T));
            foreach (var attempt in rows)
            {
                var result = attempt.Done ? Pct(attempt.Total01) : "не окончена";
                var row = GameStyle.MakeText(
                        attempt.T.ToLocalTime().ToString("dd.MM HH:mm", System.Globalization.CultureInfo.InvariantCulture)
                        + " · " + DanceLabel(attempt) // «Локинг · базовая связка 5», T103d2e
                        + " · " + result
                        + " · грубых ошибок " + attempt.Errors.ToString("0", System.Globalization.CultureInfo.InvariantCulture),
                        13,
                        GameStyle.Solid(GameStyle.DimColor));
                row.Margin = new Thickness(0, 6, 0, 0);
                row.TextWrapping = TextWrapping.Wrap;
                panel.Children.Add(row);
            }

            return panel;
        }

        /// <summary>Добавляет кнопку выбора танца в ряд выбора и в список для регрессии (T103d2c).</summary>
        private void AddHistoryDanceButton(WrapPanel picker, Button button)
        {
            picker.Children.Add(button);
            historyDanceButtons.Add(button);
        }

        /// <summary>Кнопка выбора танца раздела «История»: выбранный подсвечен видом главной
        /// кнопки (как ступени ряда «Скорость»), клик и жест сужают список (trial-history, раздел 6).
        /// Ширина по тексту (поправка T103d2c): название целиком, отступы по 16 с боков — как у
        /// соседних кнопок экрана профиля (жанры, вкладки класса); минимум 150, максимум 300.</summary>
        private Button MakeHistoryDanceButton(string text, string? key, bool selected)
        {
            var button = selected ? GameStyle.MakePrimaryButton(text, 260) : GameStyle.MakeSecondaryButton(text, 260);
            if (button.Content is TextBlock label)
            {
                // отдельный замер текста: шаблон кнопки центрирует содержимое без отступов,
                // поэтому ширина считается как текст плюс по 16 с каждой стороны
                label.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                button.Width = Math.Min(300, Math.Max(150, Math.Ceiling(label.DesiredSize.Width) + 32));
            }

            button.Margin = new Thickness(0, 0, 8, 8);
            void Pick()
            {
                historyDanceKey = key;
                RebuildProfilePanel();
            }

            button.Click += (s, e) => Pick();
            Gesture.SetAction(button, Pick); // цель жеста (S74, T76)
            return button;
        }

        /// <summary>Рисунок итогов выбранного танца (S6): по столбику на попытку в порядке времени,
        /// высота пропорциональна итогу, неоконченные серым; не больше последних 20 попыток — длинный
        /// ряд не уходит за край панели; у столбика подсказка с датой, временем и итогом (поправка
        /// T103d2b).</summary>
        private static FrameworkElement MakeHistoryChart(List<TrialAttempt> attempts)
        {
            const double ChartHeight = 110.0;
            const int MaxBars = 20;
            var row = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Height = ChartHeight,
                Margin = new Thickness(0, 8, 0, 0),
                VerticalAlignment = VerticalAlignment.Bottom,
            };
            var start = Math.Max(0, attempts.Count - MaxBars); // последние 20 попыток
            for (var i = start; i < attempts.Count; i++)
            {
                var attempt = attempts[i];
                var total = Math.Max(0.0, Math.Min(1.0, attempt.Total01));
                var bar = new Border
                {
                    Width = 18,
                    Height = Math.Max(4.0, total * ChartHeight),
                    Margin = new Thickness(2, 0, 2, 0),
                    VerticalAlignment = VerticalAlignment.Bottom,
                    CornerRadius = new CornerRadius(2),
                    Background = GameStyle.Solid(attempt.Done ? GameStyle.AccentColor : GameStyle.DimColor),
                    ToolTip = HistoryChartTip(attempt),
                };
                row.Children.Add(bar);
            }

            return row;
        }

        /// <summary>Подсказка столбика рисунка итогов (trial-history, раздел 6, T103d2b):
        /// «17.12 20:00 · 64 %», у неоконченной «17.12 20:00 · не окончена».</summary>
        private static string HistoryChartTip(TrialAttempt attempt)
        {
            var local = attempt.T.ToLocalTime().ToString("dd.MM HH:mm", System.Globalization.CultureInfo.InvariantCulture);
            return attempt.Done ? local + " · " + Pct(attempt.Total01) : local + " · не окончена";
        }

        /// <summary>Раздел «Что потренировать дальше» экрана профиля (trial-history, разделы 4 и 6,
        /// T103d2b): до трёх строк «Локинг · базовая связка 3: есть прогресс, стоит закрепить.
        /// Последняя оценка 64 %, попыток 5» с кнопкой «Открыть», под ними пояснение — текст модели
        /// или шаблонная фраза (строка-примечание под ним, пока модель идёт или не установлена).
        /// Вариантов нет — «Пока нечего посоветовать: станцуйте любой танец» без кнопок.</summary>
        private FrameworkElement MakeRecommendSection()
        {
            var panel = new StackPanel();
            var head = GameStyle.MakeText("Что потренировать дальше", 18, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
            head.Margin = new Thickness(0, 24, 0, 0);
            panel.Children.Add(head);
            recommendSectionHead = head;

            recommendRowTexts.Clear();
            // пояснение последней сборки сбрасывается: ссылки на тексты — только от текущей
            // сборки раздела; без вариантов текстов пояснения нет (T103d2d)
            adviceMainText = null;
            adviceNoteText = null;
            if (recommendations.Count == 0)
            {
                var empty = GameStyle.MakeText("Пока нечего посоветовать: станцуйте любой танец", 15, GameStyle.Solid(GameStyle.DimColor));
                empty.Margin = new Thickness(0, 8, 0, 0);
                panel.Children.Add(empty);
                return panel;
            }

            foreach (var pick in recommendations)
            {
                var rowText = RecommendRowText(pick);
                var row = new Grid { Margin = new Thickness(0, 8, 0, 0) };
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                var text = GameStyle.MakeText(rowText, 15, GameStyle.Solid(GameStyle.TextColor));
                text.TextWrapping = TextWrapping.Wrap;
                text.VerticalAlignment = VerticalAlignment.Center;
                Grid.SetColumn(text, 0);
                row.Children.Add(text);
                var seq = pick.Seq;
                void Open()
                {
                    RecommendationOpened?.Invoke(seq);
                }

                var open = GameStyle.MakeSecondaryButton("Открыть", 110);
                open.Margin = new Thickness(12, 0, 0, 0);
                open.VerticalAlignment = VerticalAlignment.Center;
                open.Click += (s, e) => Open();
                Gesture.SetAction(open, Open); // цель жеста (S74, T76), как у соседних кнопок
                Grid.SetColumn(open, 1);
                row.Children.Add(open);
                panel.Children.Add(row);
                recommendRowTexts.Add(rowText);
            }

            adviceMainText = GameStyle.MakeText(adviceMain, 15, GameStyle.Solid(GameStyle.TextColor));
            adviceMainText.TextWrapping = TextWrapping.Wrap;
            adviceMainText.Margin = new Thickness(0, 12, 0, 0);
            panel.Children.Add(adviceMainText);
            adviceNoteText = GameStyle.MakeText(adviceNote ?? string.Empty, 13, GameStyle.Solid(GameStyle.DimColor));
            adviceNoteText.Margin = new Thickness(0, 6, 0, 0);
            adviceNoteText.Visibility = string.IsNullOrEmpty(adviceNote) ? Visibility.Collapsed : Visibility.Visible;
            panel.Children.Add(adviceNoteText);

            RecommendSectionShown?.Invoke(); // окно запускает модель и спрашивает совет (раздел 5)
            return panel;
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

        /// <summary>Панель правки нового или существующего профиля (S67, T71): поле имени, шесть цветов
        /// палитры, строка мерок, «Перезаписать мерки» (только у существующего при запущенном сенсоре),
        /// «Сохранить» (выключена при пустом имени) и «Отмена».</summary>
        private FrameworkElement MakeProfileEditor()
        {
            var profile = editingProfileId == null ? null : ProfileById(editingProfileId);
            var panel = new StackPanel();

            var nameField = new TextBox
            {
                Height = 44,
                Background = GameStyle.Solid(GameStyle.ButtonColor),
                BorderBrush = GameStyle.Solid(GameStyle.PanelBorder),
                Foreground = GameStyle.Solid(GameStyle.TextColor),
                Padding = new Thickness(14),
                FontSize = 16,
                VerticalContentAlignment = VerticalAlignment.Center,
                Text = editorName,
            };
            nameField.TextChanged += (s, e) =>
            {
                editorName = nameField.Text;
                UpdateSaveAvailability();
            };
            editorNameField = nameField;
            panel.Children.Add(nameField);

            var colorLabel = GameStyle.MakeText("Цвет", 15, GameStyle.Solid(GameStyle.DimColor));
            colorLabel.Margin = new Thickness(0, 16, 0, 8);
            panel.Children.Add(colorLabel);

            var colors = new StackPanel { Orientation = Orientation.Horizontal };
            for (var i = 0; i < ProfilePalette.Length; i++)
            {
                var index = i;
                var circle = new Border
                {
                    Width = 32,
                    Height = 32,
                    CornerRadius = new CornerRadius(16),
                    Background = ColorBrush(ProfilePalette[i]),
                    BorderThickness = new Thickness(2),
                    BorderBrush = GameStyle.Solid(i == editorColorIndex ? Colors.White : Colors.Transparent),
                    Cursor = Cursors.Hand,
                    Margin = new Thickness(0, 0, 8, 0),
                };
                void Pick()
                {
                    editorColorIndex = index;
                    RebuildProfilePanel();
                }

                circle.MouseLeftButtonDown += (s, e) => Pick();
                Gesture.SetAction(circle, Pick); // цель жеста (S74, T76)
                colors.Children.Add(circle);
            }

            panel.Children.Add(colors);

            var measures = GameStyle.MakeText(
                profile == null ? "Мерок появятся после входа" : MeasuresText(profile),
                15,
                GameStyle.Solid(GameStyle.TextColor));
            measures.TextWrapping = TextWrapping.Wrap;
            measures.Margin = new Thickness(0, 16, 0, 0);
            panel.Children.Add(measures);

            remeasureButton = GameStyle.MakeSecondaryButton("Перезаписать мерки", 240);
            remeasureButton.Margin = new Thickness(0, 16, 0, 0);
            remeasureButton.IsEnabled = profile != null && sensorRunning;
            remeasureButton.Click += (s, e) => RitualRequested?.Invoke(editingProfileId);
            panel.Children.Add(remeasureButton);

            var buttons = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 24, 0, 0) };
            var save = GameStyle.MakePrimaryButton("Сохранить", 180);
            save.Click += (s, e) => SaveEditor(profile);
            buttons.Children.Add(save);
            editorSaveButton = save;
            var cancel = GameStyle.MakeSecondaryButton("Отмена", 180);
            cancel.Margin = new Thickness(8, 0, 0, 0);
            cancel.Click += (s, e) =>
            {
                if (loginDuoCreateMode)
                {
                    // карточка создания для места входа вдвоём (trial-duel, раздел 4, T107c3):
                    // «Отмена» ведёт на вход вдвоём без изменений, экран возврата решает окно
                    ProfileClosed?.Invoke();
                    return;
                }

                profilePanelMode = ProfilePanelMode.Details;
                RebuildProfilePanel();
            };
            profileCancelButton = cancel; // проверка регрессии «отмена карточки места» (T107c3)
            buttons.Children.Add(cancel);
            panel.Children.Add(buttons);
            UpdateSaveAvailability();
            return panel;
        }

        /// <summary>«Сохранить»: наружу уходит имя с обрезанными краями и выбранный цвет; панель
        /// возвращается к сведениям (S67, T71) — пока окно не прислало новый список, у нового
        /// профиля показывается вид «ничего не выбрано».</summary>
        private void SaveEditor(UserProfile? profile)
        {
            var name = editorNameField == null ? string.Empty : editorNameField.Text.Trim();
            if (name.Length == 0)
            {
                return;
            }

            var colorHex = ProfilePalette[editorColorIndex];
            if (profile != null)
            {
                ProfileEdited?.Invoke(profile.Id, name, colorHex);
            }
            else
            {
                ProfileCreated?.Invoke(name, colorHex);
            }

            profilePanelMode = ProfilePanelMode.Details;
            RebuildProfilePanel();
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

        /// <summary>Подтверждение удаления (S67, T71): «Удалить профиль Имя?» и строка про историю
        /// попыток (trial-history, S4), удаление с красным текстом кнопки и «Отмена»; оба возвращают
        /// панель к сведениям.</summary>
        private FrameworkElement MakeDeleteConfirm()
        {
            var profile = deleteProfileId == null ? null : ProfileById(deleteProfileId);
            var panel = new StackPanel();
            var question = GameStyle.MakeText("Удалить профиль " + (profile == null ? string.Empty : profile.Name) + "?", 18, GameStyle.Solid(GameStyle.TextColor));
            question.TextWrapping = TextWrapping.Wrap;
            panel.Children.Add(question);
            // история принадлежит профилю и удаляется вместе с ним (specs/player/trial-history.md, S4, раздел 2)
            var historyNote = GameStyle.MakeText("История попыток профиля будет удалена.", 15, GameStyle.Solid(GameStyle.DimColor));
            historyNote.TextWrapping = TextWrapping.Wrap;
            historyNote.Margin = new Thickness(0, 10, 0, 0);
            panel.Children.Add(historyNote);

            var buttons = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 24, 0, 0) };
            var delete = GameStyle.MakeSecondaryButton("Удалить", 180);
            if (delete.Content is TextBlock label)
            {
                label.Foreground = GameStyle.Solid(Color.FromRgb(0xE5, 0x39, 0x35));
            }

            delete.Click += (s, e) =>
            {
                if (deleteProfileId != null)
                {
                    ProfileDeleted?.Invoke(deleteProfileId);
                }

                profilePanelMode = ProfilePanelMode.Details;
                RebuildProfilePanel();
            };
            buttons.Children.Add(delete);
            var cancel = GameStyle.MakeSecondaryButton("Отмена", 180);
            cancel.Margin = new Thickness(8, 0, 0, 0);
            cancel.Click += (s, e) =>
            {
                profilePanelMode = ProfilePanelMode.Details;
                RebuildProfilePanel();
            };
            buttons.Children.Add(cancel);
            panel.Children.Add(buttons);
            return panel;
        }

        /// <summary>Строит карточку записи (specs/player/trial-pre-game.md, S65, S70, T69b):
        /// две полосы — сверху сетка поз 4 на 2 и правая колонка 240 с заголовком, сложностью
        /// и кнопками, снизу четыре строки показателей.</summary>
        private void RebuildRecord()
        {
            recordScreen.Children.Clear();
            if (currentRecord == null)
            {
                return;
            }

            var entry = currentRecord;

            // полоса поз (S65, T69b): сетка 4 на 2, под каждым кадром подпись времени «м:сс»;
            // кадр ячейки k — PickPose на DurationSec * (k + 0.5) / 8, null — пустой кадрик
            var strip = new UniformGrid
            {
                Columns = 4,
                Rows = 2,
                Margin = new Thickness(0, 0, 16, 0),
                HorizontalAlignment = HorizontalAlignment.Left,
            };
            for (var k = 0; k < 8; k++)
            {
                var stack = new StackPanel();
                if (entry.Track != null && entry.Stats != null)
                {
                    var frame = PickPose(entry.Track, entry.Stats.DurationSec * (k + 0.5) / 8);
                    if (frame != null)
                    {
                        stack.Children.Add(MakePoseThumb(entry.Track, frame, 130, 126));
                        var caption = GameStyle.MakeText(
                                FormatDuration(entry.Stats.DurationSec * (k + 0.5) / 8),
                                12,
                                GameStyle.Solid(GameStyle.DimColor));
                        caption.HorizontalAlignment = HorizontalAlignment.Center;
                        caption.Margin = new Thickness(0, 4, 0, 0);
                        stack.Children.Add(caption);
                        strip.Children.Add(stack);
                        continue;
                    }
                }

                // кадра нет: пустой тёмный прямоугольник; «—», когда показателей нет (S65, T69b)
                stack.Children.Add(MakeEmptyThumb(130, 126));
                if (entry.Stats == null)
                {
                    var dash = GameStyle.MakeText("—", 12, GameStyle.Solid(GameStyle.DimColor));
                    dash.HorizontalAlignment = HorizontalAlignment.Center;
                    dash.Margin = new Thickness(0, 4, 0, 0);
                    stack.Children.Add(dash);
                }

                strip.Children.Add(stack);
            }

            // правая колонка 240 (S65, T69b; T98, раздел 12): «Полный танец · <стиль>» (поправка первого
            // контура T98a: отдельная строка стиля налезала на ряд «Скорость») или «Базовая/Продвинутая
            // связка N», название (у танца — песня или «Танец N»), длительность, сложность
            var info = new StackPanel { Margin = new Thickness(16, 4, 0, 0) };
            var head = GameStyle.MakeText(
                    entry.Full ? "Полный танец · " + entry.GenreName
                        : (entry.Advanced ? "Продвинутая связка " : "Базовая связка ") + entry.TypeNo,
                    entry.Full ? 13 : 15,
                    GameStyle.Solid(GameStyle.DimColor));
            head.Margin = new Thickness(0, 0, 0, 6);
            if (entry.Full)
            {
                // длинный стиль переносится по словам в пределах колонки 240, а не обрезается
                // краем без многоточия (T105, раздел 12); у связок строка остаётся одной
                head.TextWrapping = TextWrapping.Wrap;
            }
            info.Children.Add(head);
            var genreName = GameStyle.MakeText(
                    entry.Full ? DanceTitle(entry) : entry.GenreName,
                    30,
                    GameStyle.Solid(GameStyle.TextColor),
                    semiBold: true);
            // после переноса строки стиля верхний блок стал выше: у танца промежутки ужаты,
            // чтобы ряд «Сложность» не упирался в «Скорость» (T105b, раздел 12); у связок — 10
            genreName.Margin = new Thickness(0, 0, 0, entry.Full ? 6 : 10);
            if (entry.Full)
            {
                // длинное название обрезается многоточием, целиком — в подсказке (T98, раздел 12,
                // поправка первого контура T98a)
                genreName.TextTrimming = TextTrimming.CharacterEllipsis;
                genreName.ToolTip = DanceTitle(entry);
            }

            info.Children.Add(genreName);
            var duration = GameStyle.MakeText(
                    entry.Stats == null ? "—" : "Длительность " + FormatDuration(entry.Stats.DurationSec),
                    15,
                    GameStyle.Solid(GameStyle.DimColor));
            duration.Margin = new Thickness(0, 0, 0, entry.Full ? 6 : 10);
            info.Children.Add(duration);

            difficultyRow = new StackPanel { Orientation = Orientation.Horizontal };
            var difficultyLabel = GameStyle.MakeText("Сложность", 15, GameStyle.Solid(GameStyle.DimColor));
            difficultyLabel.VerticalAlignment = VerticalAlignment.Center;
            difficultyRow.Children.Add(difficultyLabel);
            var stars = MakeStars(entry.Stats?.Difficulty(DifficultyScale.Default), 28);
            stars.Margin = new Thickness(12, 0, 0, 0);
            difficultyRow.Children.Add(stars);
            info.Children.Add(difficultyRow);

            // кнопки внизу правой колонки (S66, T69b): ряд «Скорость» над «Стартом» (S92, T93b),
            // «Старт» сверху, «Назад» под ней, промежуток 10; отступ сверху 10 — зазор от строки
            // «Сложность» (проверка T93b требует не меньше 6)
            var buttons = new StackPanel { VerticalAlignment = VerticalAlignment.Bottom };
            buttons.Margin = new Thickness(0, 10, 0, 0);

            // ряд «Скорость» (specs/player/trial-labels.md, раздел 1, S92, T93b): одна строка —
            // подпись «Скорость» 13 слева и четыре ступени из GameChrome.SpeedSteps в той же строке,
            // суммарная ширина не больше 240; текущая подсвечена видом главной кнопки, скорость
            // вне ступеней — не подсвечена ни одна; подсветку ведёт SetSpeed
            speedLine = new StackPanel { Orientation = Orientation.Horizontal };
            var speedLabel = GameStyle.MakeText("Скорость", 13, GameStyle.Solid(GameStyle.DimColor));
            speedLabel.VerticalAlignment = VerticalAlignment.Center;
            speedLine.Children.Add(speedLabel);
            speedRow = new StackPanel { Orientation = Orientation.Horizontal };
            speedRow.Margin = new Thickness(10, 0, 0, 0);
            RebuildSpeedRow();
            speedLine.Children.Add(speedRow);
            buttons.Children.Add(speedLine);

            // ряд «Игроки и ракурс» (trial-duel, раздел 4, T107c; specs/player/trial-catalog.md,
            // раздел 13, T108c): строка «Игроки: 1 · 2» при duo, затем подпись положения ракурса
            // и кнопки «‹»/«›» вида ступеней ряда «Скорость»; ряд общий и виден всегда (без видео
            // тоже), суммарная ширина не больше 240; выбор действуют на запуск попытки; кнопки
            // с прикреплённым действием жеста
            playersRow = new StackPanel { Orientation = Orientation.Horizontal };
            playersRow.Margin = new Thickness(0, 6, 0, 0);
            // выравнивание влево: ширина ряда равна содержимому, а не колонке — проверка регрессии
            // «суммарная ширина не больше 240» меряет фактические кнопки (раздел 13, T108c)
            playersRow.HorizontalAlignment = HorizontalAlignment.Left;
            var playersLabel = GameStyle.MakeText("Игроки:", 13, GameStyle.Solid(GameStyle.DimColor));
            playersLabel.VerticalAlignment = VerticalAlignment.Center;
            playersRow.Children.Add(playersLabel);
            playersOneButton = MakePlayersSegment("1", playersCountShown == 1, 1);
            playersRow.Children.Add(playersOneButton);
            playersTwoButton = MakePlayersSegment("2", playersCountShown == 2, 2);
            playersRow.Children.Add(playersTwoButton);
            if (!duoCardOn)
            {
                // вне duo части «Игроки» нет: скрыты, ряд остаётся ради строки «Ракурс» (раздел 13, T108c)
                playersLabel.Visibility = Visibility.Collapsed;
                playersOneButton.Visibility = Visibility.Collapsed;
                playersTwoButton.Visibility = Visibility.Collapsed;
            }

            var viewGap = new FrameworkElement { Width = 6, Visibility = duoCardOn ? Visibility.Visible : Visibility.Collapsed };
            playersRow.Children.Add(viewGap); // отступ между частями ряда
            viewLabel = GameStyle.MakeText(string.Empty, 13, GameStyle.Solid(GameStyle.DimColor));
            viewLabel.VerticalAlignment = VerticalAlignment.Center;
            playersRow.Children.Add(viewLabel);
            viewPrevButton = MakeViewStepButton("‹", "Предыдущий ракурс", -1);
            playersRow.Children.Add(viewPrevButton);
            viewNextButton = MakeViewStepButton("›", "Следующий ракурс", 1);
            playersRow.Children.Add(viewNextButton);
            ApplyViewCamera(); // подпись и доступность кнопок из запомненного SetViewCamera
            buttons.Children.Add(playersRow);

            // строка попыток после ряда «Скорость» (trial-history, раздел 6, T103d2a): размер 13 —
            // как подпись ряда «Скорость», перенос по словам в пределах колонки 240, чтобы строка
            // не налезала на соседние (урок T105)
            var attemptsLine = GameStyle.MakeText(AttemptsLineText(entry), 13, GameStyle.Solid(GameStyle.DimColor));
            attemptsLine.Margin = new Thickness(0, 6, 0, 0);
            attemptsLine.TextWrapping = TextWrapping.Wrap;
            buttons.Children.Add(attemptsLine);

            var start = GameStyle.MakePrimaryButton("Старт", 240);
            start.Margin = new Thickness(0, 8, 0, 0);
            start.Click += (s, e) => StartRequested?.Invoke();
            buttons.Children.Add(start);
            var back = GameStyle.MakeSecondaryButton("Назад", 240);
            back.Margin = new Thickness(0, 10, 0, 0);
            back.Click += (s, e) => LibraryRequested?.Invoke();
            buttons.Children.Add(back);

            var rightColumn = new Grid { Width = 240 };
            // сведения и кнопки в двух строках (T103d2a): строка попыток сделала колонку выше,
            // а наложение в одной ячейке (кнопки прижаты к низу поверх сведений) наезжало рядом
            // «Скорость» на «Сложность» — тот же урок T105
            rightColumn.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            rightColumn.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            Grid.SetRow(info, 0);
            rightColumn.Children.Add(info);
            Grid.SetRow(buttons, 1);
            rightColumn.Children.Add(buttons);

            // показатели эталона (S65, T69b; specs/player/trial-labels.md, раздел 4): название, столбик
            // «доля · 300», значение словом уровня; отступ сверху 16
            var metrics = new StackPanel { Margin = new Thickness(10, 16, 0, 0) };
            var titles = new[] { "Темп", "Низкие позы", "Повороты", "Руки выше плеч" };
            if (entry.Stats != null)
            {
                var def = DifficultyScale.Default;
                // слова уровней (specs/player/trial-labels.md, раздел 4): темп — спокойный/средний/быстрый,
                // низкие позы и повороты — мало/умеренно/много, руки выше плеч — редко/иногда/часто
                var words = new[]
                {
                    new[] { "спокойный", "средний", "быстрый" },
                    new[] { "мало", "умеренно", "много" },
                    new[] { "мало", "умеренно", "много" },
                    new[] { "редко", "иногда", "часто" },
                };
                var values = new[] { entry.Stats.TempoRadPerSec, entry.Stats.LowPoseFrac, entry.Stats.TurnsPerMin, entry.Stats.ArmsUpFrac };
                var references = new[] { def.TempoRef, def.LowPoseRef, def.TurnsRef, def.ArmsUpRef };
                for (var i = 0; i < titles.Length; i++)
                {
                    var line = MakeMetricRow(titles[i], values[i], references[i], words[i][(int)def.Level(entry.Stats, i)]);
                    line.Margin = new Thickness(0, 0, 0, 8);
                    metrics.Children.Add(line);
                }
            }
            else
            {
                // без показателей «—» (S65, T69)
                foreach (var title in titles)
                {
                    var line = MakeMetricRow(title, 0, 0, "—", hasStats: false);
                    line.Margin = new Thickness(0, 0, 0, 8);
                    metrics.Children.Add(line);
                }
            }

            // верхняя полоса (S65, T69b): слева сетка поз, справа колонка 240 прижата к правому краю
            var top = new Grid();
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(240) });
            Grid.SetColumn(strip, 0);
            top.Children.Add(strip);
            Grid.SetColumn(rightColumn, 1);
            top.Children.Add(rightColumn);

            // ряд «Исполнение» (T95, раздел 7): под верхней полосой, над показателями;
            // содержимое перестраивает RebuildTakesRow, одно исполнение — ряд скрыт
            takesRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 12, 0, 0) };
            RebuildTakesRow();

            var grid = new Grid { Margin = new Thickness(24) };
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.Children.Add(top);
            Grid.SetRow(takesRow, 1);
            grid.Children.Add(takesRow);
            Grid.SetRow(metrics, 2);
            grid.Children.Add(metrics);

            // панель карточки (S65, T69b): шириной 860, по центру, отступ 24
            var panel = GameStyle.MakePlate();
            panel.Width = 860;
            panel.Margin = new Thickness(24);
            panel.HorizontalAlignment = HorizontalAlignment.Center;
            panel.VerticalAlignment = VerticalAlignment.Center;
            panel.Child = grid;
            recordScreen.Children.Add(panel);
        }

        /// <summary>Строка попыток карточки записи (trial-history, раздел 6, T103d2a): «Попыток 5 ·
        /// лучшая 82 % · последняя 72 % · растёт», считено по оконченным попыткам этой записи
        /// (по seq); слово роста — только от двух оконченных попыток; попыток нет — «ещё не танцевали».</summary>
        private string AttemptsLineText(RecordEntry entry)
        {
            var finished = new List<TrialAttempt>();
            foreach (var attempt in history)
            {
                if (attempt.Done && attempt.Seq == entry.Seq)
                {
                    finished.Add(attempt);
                }
            }

            if (finished.Count == 0)
            {
                return "ещё не танцевали";
            }

            var metrics = TrialHistory.DanceMetrics(finished);
            var line = "Попыток " + finished.Count.ToString("0", System.Globalization.CultureInfo.InvariantCulture)
                + " · лучшая " + Pct(metrics.Best01 ?? 0.0)
                + " · последняя " + Pct(metrics.Last01 ?? 0.0);
            if (metrics.TrendWord.Length > 0)
            {
                line += " · " + metrics.TrendWord;
            }

            return line;
        }

        /// <summary>Строка показателя (S65, T69b): название 190, столбик 300 на 8 с заполнением слева,
        /// значение 110; заполнение — доля показателя от опорного числа, градиент акцент → оценка.</summary>
        private static FrameworkElement MakeMetricRow(string title, double value, double reference, string valueText, bool hasStats = true)
        {
            var row = new Grid();
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(190) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(300) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(110) });

            var name = GameStyle.MakeText(title, 15, GameStyle.Solid(GameStyle.TextColor));
            name.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(name, 0);
            row.Children.Add(name);

            if (!hasStats)
            {
                var dash = GameStyle.MakeText(valueText, 15, GameStyle.Solid(GameStyle.DimColor));
                Grid.SetColumn(dash, 2);
                row.Children.Add(dash);
                return row;
            }

            // дорожка с заполнением слева (S65, T69): как дорожка прогресса в GameChrome
            var fraction = reference > 0 ? Math.Min(1, value / reference) : 1;
            var fillBrush = new LinearGradientBrush(GameStyle.AccentColor, GameStyle.ScoreColor, 0.0);
            fillBrush.Freeze();
            var bar = new Grid
            {
                Width = 300,
                Height = 8,
                VerticalAlignment = VerticalAlignment.Center,
            };
            bar.Children.Add(new Border
            {
                Background = GameStyle.Solid(GameStyle.TrackColor),
                CornerRadius = new CornerRadius(4),
            });
            bar.Children.Add(new Border
            {
                Background = fillBrush,
                CornerRadius = new CornerRadius(4),
                HorizontalAlignment = HorizontalAlignment.Left,
                Width = fraction * 300,
            });
            Grid.SetColumn(bar, 1);
            row.Children.Add(bar);

            var label = GameStyle.MakeText(valueText, 15, GameStyle.Solid(GameStyle.TextColor));
            label.VerticalAlignment = VerticalAlignment.Center;
            label.Margin = new Thickness(8, 0, 0, 0);
            Grid.SetColumn(label, 2);
            row.Children.Add(label);
            return row;
        }

        /// <summary>Название танца (T98, раздел 12): песня; в каталоге прочерк — «Танец N» по номеру типа.</summary>
        private static string DanceTitle(RecordEntry entry)
        {
            return entry.Title.Length > 0 ? entry.Title : "Танец " + entry.TypeNo;
        }

        /// <summary>Кнопки ряда «Исполнение» (T95, раздел 7): по одной на исполнение в порядке
        /// списка, текущее подсвечено; клик и жест — TakeSelected с именем исполнения.</summary>
        private void RebuildTakesRow()
        {
            if (takesRow == null)
            {
                return;
            }

            takesRow.Children.Clear();
            takeButtonTitles.Clear();
            takesRow.Visibility = takes.Count > 1 ? Visibility.Visible : Visibility.Collapsed; // одно исполнение — ряд скрыт
            if (takesRow.Visibility == Visibility.Collapsed)
            {
                return; // ряд скрыт: кнопок нет и названий нет (T98, раздел 12, поправка первого контура T98a)
            }

            for (var i = 0; i < takes.Count; i++)
            {
                var take = takes[i];
                var selected = takeCurrent != null && take.Seq == takeCurrent.Seq;
                var title = TakeTitle(take, i);
                takeButtonTitles.Add(title);
                var button = MakeClassTab(title, selected);
                void Pick()
                {
                    TakeSelected?.Invoke(take.Seq);
                }

                button.Click += (s, e) => Pick();
                Gesture.SetAction(button, Pick); // цель жеста (S74, T76)
                takesRow.Children.Add(button);
            }
        }

        /// <summary>Подпись кнопки исполнения (T95, раздел 7): «Танцор N» — номер танцора без ведущих
        /// нулей, у исполнения без видео через точку «без видео»; без номера танцора — «Исполнение k»
        /// по порядку.</summary>
        private static string TakeTitle(RecordEntry take, int index)
        {
            if (int.TryParse(take.Dancer, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var dancer))
            {
                return "Танцор " + dancer.ToString(System.Globalization.CultureInfo.InvariantCulture)
                    + (take.HasVideo ? string.Empty : " · без видео");
            }

            return "Исполнение " + (index + 1).ToString(System.Globalization.CultureInfo.InvariantCulture);
        }

        /// <summary>Пять звёзд сложности: заполненные цветом оценки, пустые цветом нажатой кнопки; без показателей «—» (S65, T68, T69).</summary>
        private static FrameworkElement MakeStars(int? stars, double size = 22)
        {
            if (stars == null)
            {
                return GameStyle.MakeText("—", size, GameStyle.Solid(GameStyle.DimColor));
            }

            var text = new TextBlock { FontSize = size };
            var filled = Math.Min(5, Math.Max(0, stars.Value));
            for (var i = 0; i < filled; i++)
            {
                text.Inlines.Add(new Run("★") { Foreground = GameStyle.Solid(GameStyle.ScoreColor) });
            }

            for (var i = filled; i < 5; i++)
            {
                text.Inlines.Add(new Run("☆") { Foreground = GameStyle.Solid(GameStyle.ButtonPressed) });
            }

            return text;
        }

        /// <summary>Длительность записи «м:сс» из DurationSec (S65, T68).</summary>
        private static string FormatDuration(double seconds)
        {
            var total = (int)Math.Round(seconds);
            return string.Format(
                    System.Globalization.CultureInfo.InvariantCulture,
                    "{0}:{1:00}",
                    total / 60,
                    total % 60);
        }

        /// <summary>
        /// Миниатюра позы (specs/player/trial-pre-game.md, S65, T69b): GhostCanvas без пола и подписей,
        /// вид спереди; в Loaded (размеры уже известны) фигура вписывается в кадрик целиком —
        /// поля 8 процентов по высоте и 10 по ширине, пол — на 92 процентах высоты, корень — по центру.
        /// </summary>
        private static GhostCanvas MakePoseThumb(CanonicalTrack track, CanonicalFrame frame, double width, double height)
        {
            var canvas = new GhostCanvas
            {
                Width = width,
                Height = height,
                ShowLabels = false,
                ShowFloor = false,
                ShowDirectionArrow = false,
                CameraYawRad = 0,
            };
            canvas.SetLengths(GhostLengths.FromLeg(track.LegLengthM));
            canvas.SetGroundShift(GhostCanvas.ComputeGroundShift(track));
            canvas.SetReference(frame);
            canvas.Loaded += (s, e) =>
            {
                var wM = canvas.ReferencePoseWidthM();
                var hM = canvas.ReferencePoseHeightM();
                if (hM > 0 && wM > 0)
                {
                    var scale = Math.Min((height * 0.84) / hM, (width * 0.90) / wM);
                    canvas.SetStaticView(scale, height * 0.92, width / 2);
                }
            };
            return canvas;
        }

        /// <summary>Пустой кадрик миниатюры: тёмный прямоугольник цвета дорожки (S65, T69b).</summary>
        private static FrameworkElement MakeEmptyThumb(double width, double height)
        {
            return new Border
            {
                Width = width,
                Height = height,
                Background = GameStyle.Solid(GameStyle.TrackColor),
            };
        }

        /// <summary>Кисть цвета профиля из строки «#7FD3FF» (S67, T68).</summary>
        private static Brush ColorBrush(string colorHex)
        {
            return GameStyle.Solid((Color)ColorConverter.ConvertFromString(colorHex));
        }

        /// <summary>Кнопка-плашка шапки: высота 44, радиус 22, отступ текста 14; фон и рамка задаются на кнопке (S70, T68).</summary>
        private static Button MakePlateButton()
        {
            return MakeTemplatedButton(22.0, new Thickness(14), true);
        }

        /// <summary>
        /// Кнопка с шаблоном из Border с TemplateBinding фона и рамки; триггеры наведения
        /// и нажатия меняют фон «border», как в GameStyle (S70, T68). withHover false — триггеров нет.
        /// </summary>
        private static Button MakeTemplatedButton(double radius, Thickness padding, bool withHover)
        {
            var border = new FrameworkElementFactory(typeof(Border), "border");
            border.SetValue(Border.CornerRadiusProperty, new CornerRadius(radius));
            border.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Control.BackgroundProperty));
            border.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(Control.BorderBrushProperty));
            border.SetValue(Border.BorderThicknessProperty, new Thickness(1));
            border.SetValue(Border.PaddingProperty, padding);

            var content = new FrameworkElementFactory(typeof(ContentPresenter));
            content.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            border.AppendChild(content);

            var template = new ControlTemplate(typeof(Button)) { VisualTree = border };
            if (withHover)
            {
                var hover = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
                hover.Setters.Add(new Setter(Border.BackgroundProperty, GameStyle.Solid(GameStyle.ButtonHover), "border"));
                template.Triggers.Add(hover);

                var pressed = new Trigger { Property = Button.IsPressedProperty, Value = true };
                pressed.Setters.Add(new Setter(Border.BackgroundProperty, GameStyle.Solid(GameStyle.ButtonPressed), "border"));
                template.Triggers.Add(pressed);
            }

            return new Button
            {
                Cursor = Cursors.Hand,
                Template = template,
            };
        }
        /// <summary>Кнопка исполнения ряда карточки: высота 36, радиус 18, текст с отступом 16; выбранная на акценте (T95, раздел 7).</summary>
        private static Button MakeClassTab(string title, bool selected)
        {
            var button = MakeTemplatedButton(18.0, new Thickness(16, 0, 16, 0), false);
            button.Height = 36;
            button.Margin = new Thickness(0, 0, 8, 0);
            button.Background = GameStyle.Solid(selected ? GameStyle.AccentColor : GameStyle.TrackColor);
            button.Content = GameStyle.MakeText(title, 15, GameStyle.Solid(selected ? GameStyle.AccentTextColor : GameStyle.TextColor));
            return button;
        }
    }
}
