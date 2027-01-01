// T68: экраны до трека в игровом оформлении — шапка и экран библиотеки.
// T69: карточка записи с полосой поз, показателями и кнопками «Назад»/«Старт».
// T71: экран профиля — список, создание, правка, удаление.
// T72a: экран входа — сцена с призраком-руководителем и блок состояния ритуала.
// T109lb: сетка под жесты («Считалка» specs/player/layout-gesture.md), шапка с «‹ Назад»
// и плашкой профиля, главное меню, экраны «Стиль» и «Записи» с листанием; «Библиотека» разделена.
// T109lb2: плашки шапки сдвинуты от боковых краёв окна — центр зоны плашки не ближе
// 0,125 высоты окна к краю, зоны не обрезаны боками (обрезка верхним краем осталась).
// T109lc: карточка записи двумя рядами целей (S145), экран «Ракурс» с девятью кнопками (S146),
// сведения записи в строке состояния; полоса поз, показатели и ряд исполнений карточки убраны.
// T109ld: экраны профилей по сетке (S147): «Кто играет» страницами по девять карточек, «Профиль»
// с шестью действиями, «История» и «Что потренировать» строками-карточками с листанием, «Мерки»
// таблицей, «Изменить» с полем имени в строке состояния, «Цвет», «Удаление»; старый экран профиля
// списком и панелью сведений убран.
// T109t1: «Параметры сцены» (S117): таблица величин сцены в ряду 1 и строке состояния без целей
// жеста, ступени диагонали и «Сохранить» в ряду 2; кнопка главного меню ведёт на экран, не в заглушку.
// T109t2: полная настройка сцены (S112, S113): шаги диагонали и готовности в ряду 2, макет экрана
// с подсвеченным углом и подсказки в ряду 1; 3D сцена (S118): аксонометрия на SceneCanvas,
// целей нет, кроме шапки; кнопки «Настройка сцены» и «3D сцена» главного меню ведут на экраны.
// T109t4: экраны сцены в сетке жестов (по снимкам 19.12.2026, specs/player/layout-gesture.md
// «Экраны сцены в сетке»): «Проверка сцены» — макет 16:9 на колонках 1-4 от ряда 1 до ряда 2,
// шапка общая, «Позже» размером в ячейку колонки 5 ряда 2; «Параметры сцены» — таблица двумя
// блоками по семь строк в ряду 1, шрифт 0,023 H, без сцены «Сцена не настроена» 0,028 H и кнопка
// «Настроить сцену» в колонке 5; «Полная настройка» — размеры от площади (макет 0,20 H, подсказка
// 0,03 H, счётчик 0,023 H, результат 0,026 H, колонка текста не меньше 0,34 ширины, пара по центру).
// Спека: specs/player/pre-game.md (S58, S59, S63, S64, S65, S67, S70),
// specs/player/layout-gesture.md (S140-S146, «Считалка», раздел Contract «Окно»),
// specs/player/scene.md (S112-S119).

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

namespace DanceLab.Player
{
    /// <summary>
    /// Экраны до трека в игровом оформлении (specs/player/pre-game.md, S64, S65, S67, S70, T68-T71;
    /// specs/player/layout-gesture.md, «Считалка», контракт, T109lb-T109ld): корневая сетка строк
    /// 17/10/25/10/25/13, шапка с «‹ Назад» и плашкой профиля, главное меню, экраны «Стиль» и
    /// «Записи» с крупными целями и листанием, карточка записи двумя рядами целей со сведениями
    /// в строке состояния (S145), экран «Ракурс» с девятью кнопками положений (S146), экраны
    /// профилей по S147 (T109ld): «Кто играет», «Профиль», «Изменить», «Цвет», «Удалить»,
    /// «История», «Что потренировать», «Мерки»; «Параметры сцены» по S117 (T109t1).
    /// Кодом, без XAML, в стиле GameStyle.
    /// </summary>
    internal sealed partial class PreGameChrome
    {
        /// <summary>Корень экранов до трека: рамка редакции 3 — строки в тысячных H
        /// 690/33/51/164/62 (шапка с полем содержания, строка подсказки, зазор, полоса,
        /// нижнее поле), «Считалка» specs/player/layout-gesture.md; прежняя сетка
        /// «ряд 1 / ряд 2» удалена (T110y3c).</summary>
        internal readonly RootGrid root = new RootGrid { Background = GameStyle.StageBrush() }; // internal: ChromeGridMetrics (T111f8pg6)

        /// <summary>Поле содержания новой рамки (T110y1, «Считалка»: 0,154-0,690 H): превью,
        /// карточки, таблицы. Экран рамки кладёт содержание сам.</summary>
        internal readonly Grid contentPanel = new Grid { Visibility = Visibility.Collapsed }; // internal: ProfileScreens (T111f8pr5)

        /// <summary>Подвид рамки с полосой (T111f8l): полоса и её кнопки, ряды содержания и
        /// карточек, индикатор листания, их состояние и операции; создаётся в конструкторе,
        /// в каркас элементы добавляет Attach. Связь с видом — действия конструктора.</summary>
        internal readonly BandFrame band; // internal: читатели полосы (T111f8pg5a); читатели подвида (T111f8pg5b)

        /// <summary>Шапка (S142): «‹ Назад», заголовок, голос, звук обучения, плашка профиля,
        /// кнопка отладки. Высоту ведёт рамка (0,154 H, T110y1).</summary>
        private readonly Grid header = new Grid();

        /// <summary>Строка состояния (подсказки окна, «Считалка»).</summary>
        private readonly TextBlock statusHint = GameStyle.MakeText(string.Empty, 15, GameStyle.Solid(GameStyle.DimColor));

        /// <summary>Подвид макета быстрой проверки сцены (T111f8pg1): построение перенесено
        /// в SceneCheckMockView, здесь поле подвида и переходники с прежними именами.</summary>
        private readonly SceneCheckMockView sceneCheckMockView = null!;

        /// <summary>Макет экрана телевизора 16:9 с подсвеченной точкой (S114, T109s): наибольший
        /// прямоугольник 16:9 области колонок 1-4 от ряда 1 до ряда 2 (T109t4). Остаётся полем
        /// класса и приходит подвиду параметром: читается аргументом при создании подвида,
        /// когда поле подвида ещё не присвоено (T111f8pg1).</summary>
        private Canvas sceneCheckView = new Canvas();

        /// <summary>Подвид экрана полной настройки сцены (T111f8pg3): построение экрана,
        /// макета, колонки текста, рамки, панели места, слоя точек и кольца перенесено
        /// в SceneSetupView; здесь поле подвида и переходники с прежними именами.</summary>
        private readonly SceneSetupView sceneSetupScreenView = null!;

        /// <summary>Заголовок шага места («Сместитесь на шаг влево», S128, T110af3a);
        /// текст ведёт окно через SetSceneSetupPlaceHint, размер — UpdateSceneSetupMetrics.</summary>
        private readonly TextBlock sceneSetupPlaceTitle =
            GameStyle.MakeText(string.Empty, 15, GameStyle.Solid(GameStyle.TextColor));

        /// <summary>Вторая строка шага места («Осталось N см» / «Стойте на месте», S128,
        /// T110af3a); текст ведёт окно через SetSceneSetupPlaceHint.</summary>
        private readonly TextBlock sceneSetupPlaceRemaining =
            GameStyle.MakeText(string.Empty, 16, GameStyle.Solid(GameStyle.DimColor));

        /// <summary>Холст аксонометрии 3D сцены (S118, T109t2); сцену ставит RebuildScene3d,
        /// живых людей подаёт окно на тиках.</summary>
        internal readonly SceneCanvas scene3dCanvas = new SceneCanvas("3D сцена"); // internal: ChromeGridMetrics (T111f8pg6)

        /// <summary>Подвид экрана 3D сцены (T111f8pg3): построение подписи перенесено
        /// в Scene3dView; экран и холст остаются полями класса и приходят параметрами.</summary>
        private readonly Scene3dView scene3dView = null!;

        /// <summary>Шрифт подсказки проверки (T109t4): 0,03 высоты площади;
        /// ведёт UpdateGridMetrics.</summary>
        internal double sceneCheckHintPx = 24.0; // internal: ChromeGridMetrics (T111f8pg6)

        /// <summary>Шрифт счётчика и результата быстрой проверки (T109t4): 0,023 высоты площади.</summary>
        internal double sceneCheckInfoPx = 18.0; // internal: ChromeGridMetrics (T111f8pg6)

        /// <summary>Шрифт «Сцена не настроена» на параметрах сцены (T109t4): 0,028 высоты площади.</summary>
        internal double sceneParamsEmptyPx = 20.0; // internal: ChromeGridMetrics (T111f8pg6)

        /// <summary>Текст «Сцена не настроена» на параметрах сцены; обновляет шрифт
        /// UpdateGridMetrics (T109t4); экрана нет — null.</summary>
        internal TextBlock? sceneParamsEmptyText; // internal: ChromeGridMetrics (T111f8pg6)

        /// <summary>Заголовок неоткрытой более заглушки (панель убрана, T110y3c); держат
        /// хлебные крошки значения Stub.</summary>
        private string stubTitle = string.Empty;

        /// <summary>Подвид шапки (T111f8pg2): построение шапки уехало в HeaderView,
        /// подписки на события элементов остаются в классе.</summary>
        internal readonly HeaderView headerView = null!; // internal: читатели подвида (T111f8pg5b)

        /// <summary>«‹ Назад» шапки (S142): плашка с текстом уровня; на входе и в главном меню скрыта. Переходник к подвиду (T111f8pg2).</summary>
        internal Button backButton => headerView.BackButton; // internal: читается тестом по имени (T111f8pg5b)

        /// <summary>Экран карточки записи (S145, T109lc): цели стоят рядами содержания,
        /// сведения читает строка состояния; отдельной панели больше нет.</summary>

        /// <summary>Подвиды экрана входа (T111f8pg4): сетку и панели сцен строит LoginScenesView,
        /// блок состояния — LoginStateBlockView, панель входа вдвоём — LoginDuoPanelView;
        /// здесь поля подвидов и переходники с прежними именами.</summary>
        internal readonly LoginScenesView loginScenesView = null!; // internal: читатели подвида (T111f8pg5b)

        internal readonly LoginStateBlockView loginStateBlockView = null!; // internal: читатели подвида (T111f8pg5b)

        internal readonly LoginDuoPanelView loginDuoPanelView = null!; // internal: читатели подвида (T111f8pg5b)

        /// <summary>Экран входа (S58, S63, T72a): слева сцена с призраком-руководителем, справа блок состояния;
        /// занимает всё окно, шапки на входе нет.</summary>
        internal readonly Grid loginScreen = new Grid { Visibility = Visibility.Collapsed }; // internal: LoginScenePanels (T111f8lg2)

        /// <summary>Текущий экран из последнего Show (S64, T72a): нужен тику окна.</summary>
        public PreGameScreen CurrentScreen { get; private set; } = PreGameScreen.Login;

        /// <summary>Имя в поле правки: переживает перестроение экрана при выборе цвета (S67, T71).</summary>
        internal string editorName = string.Empty; // internal: ProfileScreens (T111f8pr5)

        /// <summary>Цифра счёта руководителя (S63, T72a).</summary>
        internal TextBlock loginDigit => loginStateBlockView.Digit; // internal: читается тестом LoginRitualStateTests (T111f8pg5b)

        /// <summary>Подпись счёта рядом с цифрой (S63, T72a).</summary>
        internal TextBlock loginDigitCaption => loginStateBlockView.DigitCaption; // internal: читается тестом LoginRitualStateTests (T111f8pg5b)

        /// <summary>Карточка создания профиля открыта для места входа вдвоём (duel, раздел 4,
        /// T107c3): «Отмена» карточки ведёт на вход вдвоём, экран возврата решает окно.</summary>
        internal bool loginDuoCreateMode; // internal: ProfileScreens (T111f8pr5)

        // Карточка записи (S145, T109lc): ряд 1 — четыре ступени скорости и «Ракурс ›»; ряд 2 —
        // исполнения «‹»/«›» (больше одного исполнения); сведения читает строка состояния.
        // Ступень хранится рядом с кнопкой (T111f2c3, «текст подписи — не идентификатор»):
        // подсветка ступени идёт по значению, запомненному при создании кнопки.
        private readonly List<(Button Button, double Step)> recordSpeedButtons = new List<(Button Button, double Step)>();

        /// <summary>Число ракурсов эталона из последнего SetViewsState (S130, T109zc): 1 или 2.</summary>
        private int shownViewCount = ViewModes.Min;

        /// <summary>Подпись «Исполнение N из M» ряда карточки записи (S145): не цель жеста
        /// (подвид `BandFrame`, T111f8l); партиалы вида сбрасывают её при перестройке.</summary>
        internal TextBlock? contentRowLabel // internal: ProfileScreens (T111f8pr5)
        {
            get => band.ContentRowLabel;
            set => band.ContentRowLabel = value;
        }

        /// <summary>Имя профиля перезаписи для заголовка входа (S67); пусто, если профиль не найден.</summary>
        internal string remeasureName = string.Empty; // internal: LoginBlockUpdater (T111f8lg2)

        /// <summary>«Назад» с карточки записи (S66, T69).</summary>
        public event Action? LibraryRequested;

        /// <summary>«Назад» на экране профиля (S67, T71).</summary>
        public event Action? ProfileClosed;

        /// <summary>«Сохранить» в режиме создания профиля: имя, цвет (S67, T71).</summary>
        public event Action<string, string>? ProfileCreated;

        /// <summary>«Сохранить» в режиме правки профиля: идентификатор, имя, цвет (S67, T71).</summary>
        public event Action<string, string, string>? ProfileEdited;

        /// <summary>«Удалить» после подтверждения: идентификатор профиля (S67, T71).</summary>
        public event Action<string>? ProfileDeleted;

        /// <summary>Клик по шестерёнке в шапке: отладка (S69, T68).</summary>
        public event Action? DebugRequested;

        /// <summary>Раздел «Что потренировать дальше» построен с вариантами: окно в этот момент
        /// запускает модель и спрашивает совет (history, раздел 5, T103d2b).</summary>
        public event Action? RecommendSectionShown;

        /// <summary>Показан экран до трека: окно ведёт модель — запуск при показе профиля,
        /// отложенная выгрузка при уходе с него (history, раздел 5, T103d2b).</summary>
        public event Action<PreGameScreen>? ScreenShown;

        // События «Играть вдвоём», «Войти одному», «Это я» места, «Выбрать профиль» места,
        // «Новый профиль» места и «Войти вдвоём» сняты (T111f5d2e): единственные подъёмы были
        // на их кнопках, те объявляют команды таблицы. События ProfileOpened, LoginAccepted,
        // DuoConfirmRequested и DuoDeclineRequested сняты (T111f4k2): подъёмов не осталось,
        // ответ на вопрос входа («Да, вдвоём», «Нет, один») идёт строками таблицы шагов
        // (клетки Confirm и Cancel шагов Counting и Question под условием DuoConfirmOffer).

        /// <summary>Подвид экрана обучения (T111f8pg1): построение перенесено в TutorialView,
        /// здесь поле подвида и переходники с прежними именами.</summary>
        internal readonly TutorialView tutorialView = null!; // internal: читатели подвида (T111f8pg5b)

        /// <summary>Ряд точек шагов обучения: точки по плану перестраивает BuildTutorialDots.
        /// Остаётся полем класса и приходит подвиду параметром: делегат BuildTutorialDots
        /// зовёт панель ещё во время конструктора подвида, когда поле подвида не присвоено
        /// (T111f8pg1).</summary>
        private readonly StackPanel tutorialDotsPanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 32, 0, 0) };

        /// <summary>Кнопка микрофона в шапке: голос включается и выключается (S90, T82).</summary>
        public event Action? VoiceToggled;

        // События ответа головой (SceneCheckSkipped, SceneSetupRequested) и события шагов
        // полной настройки (SceneSetupNext, SceneSetupReady, SceneSetupRetry,
        // SceneSetupRestart, SceneSetupKeep, SceneSetupFinishRequested) сняты (T111f4d,
        // T111f4k3a): кивок и покачивание идут командами Confirm и Cancel, их ведут строки
        // шагов таблицы (specs/player/pregame-states.md).

        /// <summary>Кнопка звука на экране обучения (S81, T78).</summary>
        public event Action? TutorialSpeakerToggled;

        /// <summary>Корень жестов: шапка с кнопками и видимый экран до трека; вход: null (S72, S74, S80, T76, T78).</summary>
        public FrameworkElement? GestureRoot => CurrentScreen == PreGameScreen.Login ? null : root;

        /// <summary>Подсказка проверки точками (specs/player/labels.md, «Экраны сцены»,
        /// «Проверка сцены», T110s3): та же надпись в колонке 5 ряда 1.</summary>
        internal const string SceneCheckHoldHint = "Покажите рукой на точки и держите, пока не заполнится кольцо";

        /// <summary>Подсказка «Параметров сцены» без сцены в строке состояния (S121, T110b).</summary>
        internal const string SceneParamsEmptyHint = "Кивните: настроить сцену";

        /// <summary>Текст строки подсказки внизу рамки (T110y3f): то, что видно игроку после
        /// подстановки подсказки жестов; для безоконных проверок шагов полной настройки.</summary>
        internal string StatusLineText => statusHint.Text;

        public PreGameChrome(DanceLab.Core.Settings.TuningSettings? startupTuning = null, int profilesPerPage = ProfilesLibrary.ProfilesPerPage)
        {
            // умолчания настроек и раскладки приходят при сборке (T112s-b6-b): параметры
            // конструктора; при старте окно уточняет их в ApplyTuning (SetTuning) из файла
            settingsTuning = startupTuning ?? DanceLab.Core.Settings.TuningSettings.Default;
            holdSec = settingsTuning.HoldSec;
            ProfilesPerPage = profilesPerPage;

            // подвид рамки с полосой (T111f8l): связь с видом — действия конструктора
            band = new BandFrame(root, header, statusHint, contentPanel,
                SetStatusLine, UpdateGridMetrics, UpdateRecordCardGeometry,
                () => CurrentScreen, () => HasPages);

            DefineFrameRows();

            // поле содержания в строке 0 под шапкой (0,154-0,690 H), полоса в строке 3
            // (0,774-0,938 H); высоты строк и полей ведёт ApplyBandFrameMetrics от площади
            band.Attach(); // элементы рамки на прежнем месте построения, порядок тот же (T111f8l)

            // строка состояния: подсказки окна (в рамке стоит в строке 1)
            root.Children.Add(statusHint);

            // шапка (T111f8pg2): построение уехало в подвид HeaderView («‹ Назад», хлебные
            // крошки, правый ряд: микрофон, блок голоса, звук обучения, плашка профиля,
            // отладка); подписки на события элементов остаются в классе, в прежнем порядке
            headerView = new HeaderView(root, header);
            WireHeaderEvents();

            // «Параметры сцены» (S117, T109t1): подвид SceneParamsView строит колонки таблицы
            // (T111f8pg3); таблица остаётся полем класса, поля и пересадку в поле содержания
            // ведёт RebuildSceneParams (T110y3b)
            new SceneParamsView(sceneParamsTable); // колонки таблицы строит конструктор подвида; мёртвое поле sceneParamsView снято (T111f8pg5a)

            // полная настройка сцены (S112, S113, T110s2): подвид SceneSetupView строит экран,
            // макет, колонку текста, рамку, панель места, слой точек и кольцо (T111f8pg3);
            // подписок на события в куске нет, панель пары подвид отдаёт свойством Pair
            sceneSetupScreenView = new SceneSetupView(root, sceneSetupHint, sceneSetupCounter,
                sceneSetupResult, sceneSetupPlaceTitle, sceneSetupPlaceRemaining, sceneSetupTopStrip);
            sceneSetupPair = sceneSetupScreenView.Pair;

            // 3D сцена (S118, T109t2): подвид Scene3dView строит подпись поверх холста
            // (T111f8pg3); сцену ставит RebuildScene3d, пересадку ведёт RebuildScene3d (T110y3b)
            scene3dView = new Scene3dView(scene3dScreen, scene3dCanvas);

            WireRootEvents();

            PlaceMeasuresScreen();

            editorNameField = MakeNameEditor();

            // экран входа (specs/player/pre-game.md, S58, S59, S63, S122, T110g): построение
            // уехало в подвиды (T111f8pg4): сетку и панели сцен строит LoginScenesView, блок
            // состояния — LoginStateBlockView, панель входа вдвоём — LoginDuoPanelView. Холст
            // панели «Вы» — поле класса: его читает делегат BuildLoginUserSceneHost прямо при
            // построении подвида (T111f8pg1); подписка размера остаётся в классе
            loginUserScene = MakeLoginSceneCanvas();
            loginScenesView = new LoginScenesView(loginScreen, loginUserScene, MakeLoginSceneCanvas,
                BuildLoginUserSceneHost, MakeLoginScenePanelTuple);
            loginScreen.SizeChanged += (s, e) => UpdateLoginPanelSizes();
            loginStateBlockView = new LoginStateBlockView();
            loginDuoPanelView = new LoginDuoPanelView(loginStateBlockView.State, BuildDuoSideRow, MakeDuoBar);
            PlaceLoginStateBlock();

            // экран обучения жестам и колонка текста шага (T111f8pg1): построение уехало в
            // подвид TutorialView; точки шагов строит делегат BuildTutorialDots
            tutorialView = new TutorialView(root, tutorialInfoPanel, tutorialTitle, tutorialDotsPanel, BuildTutorialDots);

            // экран быстрой проверки сцены (T111f8pg1): построение макета уехало в подвид
            // SceneCheckMockView; подписка размера макета остаётся в классе
            sceneCheckMockView = new SceneCheckMockView(sceneCheckScreen, sceneCheckView, sceneCheckRing, sceneCheckViewHost);
            sceneCheckViewHost.SizeChanged += (s, e) => UpdateSceneCheckMockSize();
            // в рамке с полосой экран проверки стоит в поле содержания — слева три слота под
            // макет, справа два слота под тексты; колонки и пересадку ведёт RebuildSceneCheck
            // (T110y3b)

            PlaceLoginScreen();
        }

        /// <summary>Строки рамки: веса строк, свойства шапки и строки подсказки.</summary>
        private void DefineFrameRows()
        {
            // строки рамки («Считалка», specs/player/layout-gesture.md, редакция 3):
            // в тысячных H 690/33/51/164/62; звёздные как запас до первого измерения,
            // точные пиксели от площади ставит ApplyBandFrameMetrics. Прежняя сетка
            // 17/10/25/10/25/13 удалена (T110y3c)
            foreach (var weight in new[] { 690, 33, 51, 164, 62 })
            {
                root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(weight, GridUnitType.Star) });
            }

            header.Height = double.NaN; // точную высоту 0,154 H ставит ApplyBandFrameMetrics
            // шапка прижата к верхнему краю строки 0 (правка первого контура T110y1b: при
            // явной высоте Stretch центрирует шапку в строке 0,690 H площади — плашки вставали
            // на высоте около 0,35 H площади, снимки main-menu/styles)
            header.VerticalAlignment = VerticalAlignment.Top;
            Grid.SetRow(statusHint, 1);
            statusHint.VerticalAlignment = VerticalAlignment.Center;
            statusHint.Margin = new Thickness(16, 0, 16, 0);
            statusHint.TextWrapping = TextWrapping.NoWrap; // одна строка, обрезка многоточием
            statusHint.TextTrimming = TextTrimming.CharacterEllipsis;
        }

        /// <summary>Подписки шапки: сдвиг «‹ …» от плашки и события кнопок шапки.</summary>
        private void WireHeaderEvents()
        {
            // сдвиг «‹ …» от левого края зависит от ширины плашки, а она своя на каждом
            // экране (текст уровня); SizeChanged переигрывает UpdatePlateOffsets (T109lb2)
            backButton.SizeChanged += (s, e) => UpdatePlateOffsets();
            headerView.VoiceButton.Click += (s, e) => VoiceToggled?.Invoke();
            headerView.TutorialSoundButton.Click += (s, e) => TutorialSpeakerToggled?.Invoke();
            headerView.ProfileButton.SizeChanged += (s, e) => UpdatePlateOffsets();
            headerView.GearButton.Click += (s, e) => DebugRequested?.Invoke();
        }

        /// <summary>Подписки размера окна и площади: рамка следует за размерами.</summary>
        private void WireRootEvents()
        {
            // размеры плашек шапки, колонок сетки и высоты целей ведёт размер окна
            root.SizeChanged += (s, e) => UpdateGridMetrics();
            // смена размера площади (родителя корня) без смены экрана: выход из полного
            // экрана, уменьшение окна мышью — рамка следует за площадью (T110y3d2)
            root.AreaResized += (s, e) => UpdateGridMetrics();
        }

        /// <summary>Экран «Мерки»: строка, охват и добавление в корень.</summary>
        private void PlaceMeasuresScreen()
        {
            // экран «Мерки» (S147, T109ld): таблица мерок поверх строк 2-4, целей нет, кроме шапки
            Grid.SetRow(measuresScreen, 2);
            Grid.SetRowSpan(measuresScreen, 3);
            root.Children.Add(measuresScreen);
        }

        /// <summary>Поле имени «Изменить»: создание и подписка изменения текста, отдаёт поле.</summary>
        private TextBox MakeNameEditor()
        {
            // поле имени «Изменить» (S147, T109ld): вне дерева до первого построения экрана —
            // BuildEditorContent ставит его в поле содержания; прежняя строка состояния с
            // надписью «Имя» убрана (правка T110y2f: в новой рамке надпись висела в углу окна)
            var nameField = new TextBox
            {
                Height = 36,
                MinWidth = 280,
                HorizontalAlignment = HorizontalAlignment.Left,
                Background = GameStyle.Solid(GameStyle.ButtonColor),
                BorderBrush = GameStyle.Solid(GameStyle.PanelBorder),
                Foreground = GameStyle.Solid(GameStyle.TextColor),
                Padding = new Thickness(12, 0, 12, 0),
                FontSize = 16,
                VerticalContentAlignment = VerticalAlignment.Center,
            };
            nameField.TextChanged += (s, e) =>
            {
                editorName = nameField.Text;
                UpdateSaveAvailability();
            };
            return nameField;
        }

        /// <summary>Блок состояния входа: колонка, строка, охват и добавление на экран входа.</summary>
        private void PlaceLoginStateBlock()
        {
            Grid.SetColumn(loginStateBlockView.State, 1);
            Grid.SetRow(loginStateBlockView.State, 2); // блок входа ниже шапки (T109lm): строки 3-6 входа
            Grid.SetRowSpan(loginStateBlockView.State, 4);
            loginScreen.Children.Add(loginStateBlockView.State);
        }

        /// <summary>Экран входа: строка, охват и добавление в корень поверх всей сетки.</summary>
        private void PlaceLoginScreen()
        {
            // экран входа строится поверх всей сетки (строки 0-4): шапки на входе нет (S142)
            Grid.SetRow(loginScreen, 0);
            Grid.SetRowSpan(loginScreen, 5);
            root.Children.Add(loginScreen);
        }

        /// <summary>Обёртка помощника панелей входа для подвида (T111f8pg4): MakeLoginScenePanel
        /// отдаёт подпись выходным параметром, подвиду она нужна значением — панель и подпись
        /// идут кортежем.</summary>
        private static (StackPanel Panel, TextBlock Label) MakeLoginScenePanelTuple(string caption, Border frame)
        {
            var panel = MakeLoginScenePanel(caption, frame, out var label);
            return (panel, label);
        }

        /// <summary>Корень экранов до трека: окно показывает его вместо игрового экрана (S69, T68).</summary>
        public FrameworkElement Root => root;

        /// <summary>Новая ли рамка показана (T110y1): полоса кнопок снизу или прежняя сетка
        /// «ряд 1 / ряд 2»; выбирает UseBandFrame.</summary>
        public bool IsBandFrame => band.IsBandFrame;

        /// <summary>Надписи кнопок полосы в порядке (T110y1); полосы нет — пусто
        /// (подвид `BandFrame`, T111f8l).</summary>
        public IReadOnlyList<string> BandTitles => band.BandTitles;

        /// <summary>Число кнопок полосы (T110y1) (подвид `BandFrame`, T111f8l).</summary>
        public int BandCount => band.BandCount;

        /// <summary>Индикатор листания показан (T110y1, S149): есть стрелка вперёд или назад
        /// (подвид `BandFrame`, T111f8l).</summary>
        public bool PageIndicatorVisible => band.PageIndicatorVisible;

        /// <summary>Кольца индикатора листания — для безоконных проверок раскладки (T110y1b):
        /// размеры и позицию ведёт PageIndicator.Layout (подвид `BandFrame`, T111f8l).</summary>
        internal FrameworkElement PageRingForwardElement => band.PageRingForwardElement;

        internal FrameworkElement PageRingBackwardElement => band.PageRingBackwardElement;

        /// <summary>Поле содержания новой рамки (T110y1): панель, в которую экран кладёт превью,
        /// карточки и таблицы; в прежней рамке скрыта.</summary>
        public Panel ContentPanel => contentPanel;

        /// <summary>Индикатор листания у края (T110y1, S149): «›» показывается, когда есть
        /// следующая страница, «‹» — когда есть предыдущая; кольца заполняются по прогрессу
        /// 0..1. Показ в новой рамке на листаемом экране: с видимой полосой (T110y2) и на
        /// свёрнутой полосе — «История» и «Что потренировать» (T110y3a). Целью жеста не
        /// является. (подвид `BandFrame`, T111f8l)</summary>
        public void SetPageIndicator(bool showForward, bool showBackward, double forwardProgress, double backwardProgress)
        {
            band.SetPageIndicator(showForward, showBackward, forwardProgress, backwardProgress);
        }

        /// <summary>Пересчитать геометрию рамки от площади после показа корня (T110y3d): пока
        /// корень свёрнут (игра, отладка), SizeChanged у него не приходит, и строки остаются
        /// посчитанными от прежней высоты окна; после показа размер корня может не измениться
        /// (он остаётся прежним, события нет), поэтому пересчёт меряет родителя корня — игровую
        /// площадь. Зовёт окно при возврате на ступень PreGame (ApplyStage).
        /// (подвид `BandFrame`, T111f8l)</summary>
        public void RefreshBandFrame()
        {
            band.RefreshBandFrame();
        }

        /// <summary>Размеры по окну: плашки шапки не ниже 0,05 H (растут, если содержимое
        /// выше, T109lm), шрифты экранов сцены и входа; в рамке строки, шапка и полоса
        /// ведутся ApplyBandFrameMetrics. Сдвиг плашек от краёв ведёт UpdatePlateOffsets
        /// (T109lb2). Тело в ChromeGridMetrics (T111f8pg6).</summary>
        private void UpdateGridMetrics() => ChromeGridMetrics.Update(this);

        /// <summary>Строка состояния профильных экранов (S147, T109ld): сводка игрока, вопрос
        /// удаления, совет модели; на «Изменить» строку занимает поле имени. Текст строит
        /// чистый `StatusTexts.Resolve` (T111f8l).</summary>
        internal void SetStatusLine(string text) // internal: ProfileScreens (T111f8pr5)
        {
            statusHint.Text = StatusTexts.Resolve(text, CurrentScreen, sceneSetupStep, band.IsBandFrame, confirmMethods);
        }

        /// <summary>Фактический верх поля содержания в координатах корня (T110y3f): поле стоит
        /// прижатым к низу строки 0, поэтому верх — фактическая строка 0 минус фактическая
        /// высота поля (значения ставит ApplyBandFrameMetrics); до первой разметки — доли
        /// рамки 0,690 − 0,536 = 0,154 H. Чтение позиций дерева здесь не годится: смену
        /// размера окна SizeChanged ловит посреди прохода разметки, когда поле ещё стоит
        /// по старым строкам. Тело в ChromeGridMetrics (T111f8pg6).</summary>
        private double ContentFieldTop() => ChromeGridMetrics.ContentFieldTop(this);

    }

}
