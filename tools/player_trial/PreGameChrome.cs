// T68: экраны до трека в игровом оформлении — шапка и экран библиотеки.
// T69: карточка записи с полосой поз, показателями и кнопками «Назад»/«Старт».
// T71: экран профиля — список, создание, правка, удаление.
// T72a: экран входа — сцена с призраком-руководителем и блок состояния ритуала.
// T109lb: сетка под жесты («Считалка» specs/player/trial-layout-gesture.md), шапка с «‹ Назад»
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
// T109t4: экраны сцены в сетке жестов (по снимкам 19.12.2026, specs/player/trial-layout-gesture.md
// «Экраны сцены в сетке»): «Проверка сцены» — макет 16:9 на колонках 1-4 от ряда 1 до ряда 2,
// шапка общая, «Позже» размером в ячейку колонки 5 ряда 2; «Параметры сцены» — таблица двумя
// блоками по семь строк в ряду 1, шрифт 0,023 H, без сцены «Сцена не настроена» 0,028 H и кнопка
// «Настроить сцену» в колонке 5; «Полная настройка» — размеры от площади (макет 0,20 H, подсказка
// 0,03 H, счётчик 0,023 H, результат 0,026 H, колонка текста не меньше 0,34 ширины, пара по центру).
// Спека: specs/player/trial-pre-game.md (S58, S59, S63, S64, S65, S67, S70),
// specs/player/trial-layout-gesture.md (S140-S146, «Считалка», контракт «Проба: экраны»),
// specs/player/trial-scene.md (S112-S119).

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
    /// Экраны до трека в игровом оформлении (specs/player/trial-pre-game.md, S64, S65, S67, S70, T68-T71;
    /// specs/player/trial-layout-gesture.md, «Считалка», контракт, T109lb-T109ld): корневая сетка строк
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
        /// 733/33/8/164/62 (шапка с полем содержания, строка подсказки, зазор, полоса,
        /// нижнее поле), «Считалка» specs/player/trial-layout-gesture.md; прежняя сетка
        /// «ряд 1 / ряд 2» удалена (T110y3c).</summary>
        private readonly RootGrid root = new RootGrid { Background = GameStyle.StageBrush() };

        /// <summary>Поле содержания новой рамки (T110y1, «Считалка»: 0,154-0,733 H): превью,
        /// карточки, таблицы. Экран рамки кладёт содержание сам.</summary>
        private readonly Grid contentPanel = new Grid { Visibility = Visibility.Collapsed };

        /// <summary>Подвид рамки с полосой (T111f8l): полоса и её кнопки, ряды содержания и
        /// карточек, индикатор листания, их состояние и операции; создаётся в конструкторе,
        /// в каркас элементы добавляет Attach. Связь с видом — действия конструктора.</summary>
        private readonly BandFrame band;

        /// <summary>Полоса кнопок новой рамки (T110y1, «Считалка»: 0,774-0,938 H): кнопки по
        /// StripMath.Slots (подвид `BandFrame`, T111f8l); партиалы вида читают её напрямую.</summary>
        private Grid bandPanel => band.BandPanel;

        /// <summary>Рамка с полосой (T110y1) показана: истина на экранах с жестами, ложь на
        /// входе — там пустая строка подсказки остаётся пустой (T110y1b); ведёт UseBandFrame
        /// (подвид `BandFrame`, T111f8l).</summary>
        private bool bandFrame => band.IsBandFrame;

        /// <summary>Шапка (S142): «‹ Назад», заголовок, голос, звук обучения, плашка профиля,
        /// кнопка отладки. Высоту ведёт рамка (0,154 H, T110y1).</summary>
        private readonly Grid header = new Grid();

        /// <summary>Строка состояния (подсказки окна, «Считалка»).</summary>
        private readonly TextBlock statusHint = GameStyle.MakeText(string.Empty, 15, GameStyle.Solid(GameStyle.DimColor));

        /// <summary>Макет экрана телевизора 16:9 с подсвеченной точкой (S114, T109s): наибольший
        /// прямоугольник 16:9 области колонок 1-4 от ряда 1 до ряда 2 (T109t4).</summary>
        private Canvas sceneCheckView = new Canvas();

        /// <summary>Рамка макета проверки: акцентная линия 2 пикселя, чтобы макет читался на
        /// тёмном фоне (T109t4).</summary>
        private Border sceneCheckFrame = new Border();

        /// <summary>Подсвеченная точка на макете экрана: круг 24 пикселя акцентного цвета (S114).</summary>
        private Ellipse sceneCheckPoint = new Ellipse();

        /// <summary>Кольцо заполнения удержания вокруг подсвеченной точки проверки (S114, T110s3):
        /// контур будущего кольца (наружный диаметр вдвое больше кружка, 48 пикселей), как на
        /// шаге показов полной настройки (T110s2).</summary>
        private readonly Ellipse sceneCheckRingTrack = new Ellipse
        {
            Width = 48,
            Height = 48,
            StrokeThickness = 6,
            Visibility = Visibility.Hidden,
        };

        /// <summary>Ступени диагонали ряда 2 (S117, T109t1). Бриф ведущего проекта называет пять
        /// ступеней 43/50/55/65/75 в четырёх колонках и «Сохранить» в пятой: шесть целей ряда не
        /// помещаются (зоны 0,25 H с зазором 0,10 H — Fits ложь), поэтому ступеней четыре, «75»
        /// отложено до решения ведущего проекта (расхождение — в отчёте T109t1).</summary>
        private static readonly double[] DiagonalSteps = { 43, 50, 55, 65 };

        /// <summary>Экран полной настройки сцены (S112, S113, T109t2): макет и колонка текста
        /// стоят парой по центру площади (T109t4), кнопки шагов строит RebuildSceneSetup в ряду 2.</summary>
        private readonly Grid sceneSetupScreen = new Grid { Visibility = Visibility.Collapsed };

        /// <summary>Макет экрана телевизора 16:9 с углами и точками проверки (S112, S113, T109t2);
        /// размер 0,20 высоты площади ведёт UpdateSceneSetupMetrics (T109t4).</summary>
        private readonly Canvas sceneSetupView = new Canvas();

        /// <summary>Рамка вокруг макета полной настройки (T109t2); зазор до колонки текста
        /// 0,02 ширины площади ведёт UpdateSceneSetupMetrics (T109t4).</summary>
        private Border sceneSetupFrame = new Border();

        /// <summary>Колонка текста полной настройки (подсказка, счётчик, результат): ширина
        /// не меньше 0,34 ширины площади (T109t4).</summary>
        private StackPanel sceneSetupTexts = new StackPanel();

        /// <summary>Слой точек шага показов (S112, T110s2): кружки пяти точек поверх экрана
        /// в долях игрового поля (та же система координат, что у курсора жеста) и кольцо
        /// заполнения; виден только на шаге Points.</summary>
        private readonly Canvas sceneSetupPointsLayer = new Canvas
        {
            IsHitTestVisible = false,
            Visibility = Visibility.Hidden,
        };

        /// <summary>Кружки пяти точек калибровки (S112, T110s2): круг 24 пикселя; текущая
        /// подсвечена акцентом, остальные тусклые.</summary>
        private readonly Ellipse[] sceneSetupDots = new Ellipse[5];

        /// <summary>Кольцо заполнения удержания вокруг подсвеченной точки (S112, T110s2):
        /// контур будущего кольца (наружный диаметр вдвое больше кружка, 48 пикселей).</summary>
        private readonly Ellipse sceneSetupRingTrack = new Ellipse
        {
            Width = 48,
            Height = 48,
            StrokeThickness = 6,
            Visibility = Visibility.Hidden,
        };

        /// <summary>Заполнение кольца удержания (S112, T110s2): дуга растёт с накоплением,
        /// наружный диаметр 48 пикселей; геометрию строит ApplySceneSetupRing.</summary>
        private readonly Path sceneSetupRing = new Path
        {
            StrokeThickness = 6,
            Visibility = Visibility.Hidden,
        };

        /// <summary>Точки калибровки в долях игровой площади в порядке показа (S112, T110s2):
        /// центр, левая верхняя, правая верхняя, правая нижняя, левая нижняя — те же числа, что
        /// у окна (MainWindow.SceneSetupTargets).</summary>
        private static readonly (double U, double V)[] SceneSetupTargetFractions =
        {
            (0.5, 0.5), (0.15, 0.85), (0.85, 0.85), (0.85, 0.15), (0.15, 0.15)
        };

        /// <summary>Панель шага места (S128, T110af3a): заголовок и вторая строка в поле
        /// содержания вместо пары «макет + колонка»; в поле содержания её пересаживает
        /// RebuildSceneSetup, видимость ведёт ApplySceneSetupStepVisuals.</summary>
        private StackPanel sceneSetupPlacePanel = new StackPanel();

        /// <summary>Заголовок шага места («Сместитесь на шаг влево», S128, T110af3a);
        /// текст ведёт окно через SetSceneSetupPlaceHint, размер — UpdateSceneSetupMetrics.</summary>
        private readonly TextBlock sceneSetupPlaceTitle =
            GameStyle.MakeText(string.Empty, 15, GameStyle.Solid(GameStyle.TextColor));

        /// <summary>Вторая строка шага места («Осталось N см» / «Стойте на месте», S128,
        /// T110af3a); текст ведёт окно через SetSceneSetupPlaceHint.</summary>
        private readonly TextBlock sceneSetupPlaceRemaining =
            GameStyle.MakeText(string.Empty, 16, GameStyle.Solid(GameStyle.DimColor));

        /// <summary>Панель инструкции шага «Точность низка» (S130, T110af3a): три строки
        /// постоянным текстом под строкой результата в колонке текста; видна только на
        /// шаге AccuracyLow (ведёт ApplySceneSetupStepVisuals).</summary>
        private readonly StackPanel sceneSetupLowInstructions = new StackPanel();

        /// <summary>Строки инструкции шага «Точность низка» (S130, T110af3a): «Кивок —
        /// повторить настройку», «Покачивание головой — сохранить как есть», «Можно голосом:
        /// „да“ или „нет“»; размер и отступы ведёт UpdateSceneSetupMetrics.</summary>
        private readonly TextBlock[] sceneSetupLowInstructionLines =
        {
            GameStyle.MakeText("Кивок — повторить настройку", 16, GameStyle.Solid(GameStyle.TextColor)),
            GameStyle.MakeText("Покачивание головой — сохранить как есть", 16, GameStyle.Solid(GameStyle.TextColor)),
            GameStyle.MakeText("Можно голосом: „да“ или „нет“", 16, GameStyle.Solid(GameStyle.TextColor)),
        };

        /// <summary>Холст аксонометрии 3D сцены (S118, T109t2); сцену ставит RebuildScene3d,
        /// живых людей подаёт окно на тиках.</summary>
        private readonly SceneCanvas scene3dCanvas = new SceneCanvas("3D сцена");

        /// <summary>Подпись «Сцена не настроена» поверх аксонометрии (S118, T109t2).</summary>
        private readonly TextBlock scene3dCaption = GameStyle.MakeText("Сцена не настроена", 20, GameStyle.Solid(GameStyle.DimColor));

        /// <summary>Шрифт подсказки проверки (T109t4): 0,03 высоты площади;
        /// ведёт UpdateGridMetrics.</summary>
        private double sceneCheckHintPx = 24.0;

        /// <summary>Шрифт счётчика и результата быстрой проверки (T109t4): 0,023 высоты площади.</summary>
        private double sceneCheckInfoPx = 18.0;

        /// <summary>Шрифт «Сцена не настроена» на параметрах сцены (T109t4): 0,028 высоты площади.</summary>
        private double sceneParamsEmptyPx = 20.0;

        /// <summary>Текст «Сцена не настроена» на параметрах сцены; обновляет шрифт
        /// UpdateGridMetrics (T109t4); экрана нет — null.</summary>
        private TextBlock? sceneParamsEmptyText;

        /// <summary>Заголовок неоткрытой более заглушки (панель убрана, T110y3c); держат
        /// хлебные крошки значения Stub.</summary>
        private string stubTitle = string.Empty;

        /// <summary>«‹ Назад» шапки (S142): плашка с текстом уровня; на входе и в главном меню скрыта.</summary>
        private readonly Button backButton = TargetButtons.MakePlateButton();

        /// <summary>Экран карточки записи (S145, T109lc): цели стоят рядами содержания,
        /// сведения читает строка состояния; отдельной панели больше нет.</summary>

        /// <summary>Экран входа (S58, S63, T72a): слева сцена с призраком-руководителем, справа блок состояния;
        /// занимает всё окно, шапки на входе нет.</summary>
        private readonly Grid loginScreen = new Grid { Visibility = Visibility.Collapsed };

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
        private readonly Button profileButton = TargetButtons.MakePlateButton();

        /// <summary>Правый ряд шапки: голос, звук обучения, плашка профиля, отладка; отступ
        /// от правого края ведёт UpdatePlateOffsets (T109lb2).</summary>
        private readonly StackPanel headerRightPanel;

        /// <summary>Кнопка отладки «⚙» шапки: стоит правее плашки профиля, её ширина и отступ
        /// входят в подсчёт отступа плашки от края (T109lb2).</summary>
        private readonly Button headerGearButton;

        /// <summary>Ступени скорости карточки записи (S145, T109lc): ряд 1, подписи с запятой
        /// по словарю меток (trial-labels.md раздел 1; тексты те же, что у GameChrome.SpeedSteps
        /// игрового экрана, T109le). Значения те же, что у ступеней игрового экрана.</summary>
        private static readonly (string Text, double Speed)[] RecordSpeedSteps =
        {
            ("0,5×", 0.5),
            ("1×", 1.0),
            ("1,5×", 1.5),
            ("2×", 2.0),
        };

        /// <summary>Текущий экран из последнего Show (S64, T72a): нужен тику окна.</summary>
        public PreGameScreen CurrentScreen { get; private set; } = PreGameScreen.Login;

        /// <summary>Имя в поле правки: переживает перестроение экрана при выборе цвета (S67, T71).</summary>
        private string editorName = string.Empty;

        /// <summary>Цифра счёта руководителя (S63, T72a).</summary>
        private readonly TextBlock loginDigit;

        /// <summary>Подпись счёта рядом с цифрой (S63, T72a).</summary>
        private readonly TextBlock loginDigitCaption;

        // Вход вдвоём (specs/player/trial-duel.md, раздел 4, T107c): вторая сцена — человек слева,
        // призрак-руководитель в центре, человек справа; блок состояния на две строки «Слева/Справа»,
        // полосы прогресса мест и кнопки «Играть вдвоём»/«Войти одному».
        private readonly Border loginDuoSceneFrame;

        /// <summary>Рамки панелей входа (S122, T110g): PanelBorder, радиус 14, отступ 12 — как у прежней сцены.</summary>
        private readonly Border loginLeaderFrame;

        private readonly Border loginUserFrame;

        /// <summary>Хосты панелей входа (S122, T110g): подпись над рамкой; прячутся во входе вдвоём.</summary>
        private readonly StackPanel loginLeaderPanel;

        private readonly StackPanel loginUserPanel;

        /// <summary>Подписи панелей входа «Эталон»/«Вы» (S122, T110g2): высоту подписи снимает
        /// UpdateLoginPanelSizes для расчёта высоты холстов; прячутся вместе с панелью во входе вдвоём.</summary>
        private readonly TextBlock loginLeaderLabel;

        private readonly TextBlock loginUserLabel;

        /// <summary>Блок состояния входа (S122, T110g2): заголовок, счёт, кнопки и панель входа
        /// вдвоём; в средней колонке, правее сцены входа вдвоём.</summary>
        private readonly StackPanel loginState;

        private readonly GhostCanvas loginDuoLeft;

        private readonly GhostCanvas loginDuoCenter;

        private readonly GhostCanvas loginDuoRight;

        private readonly StackPanel loginDuoPanel = new StackPanel { Visibility = Visibility.Collapsed };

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

        /// <summary>«Да, вдвоём» вопроса — постоянная кнопка: ряд входа перестраивается каждым
        /// тиком ритуала, клик ведёт событие один раз (trial-duel-change, T110z1).</summary>
        private readonly Button duoConfirmButton;

        /// <summary>«Нет, один» вопроса — постоянная кнопка, как duoConfirmButton (trial-duel-change, T110z1).</summary>
        private readonly Button duoDeclineButton;

        /// <summary>Карточка создания профиля открыта для места входа вдвоём (trial-duel, раздел 4,
        /// T107c3): «Отмена» карточки ведёт на вход вдвоём, экран возврата решает окно.</summary>
        private bool loginDuoCreateMode;

        // Карточка записи (S145, T109lc): ряд 1 — четыре ступени скорости и «Ракурс ›»; ряд 2 —
        // исполнения «‹»/«›» (больше одного исполнения); сведения читает строка состояния.
        // Ступень хранится рядом с кнопкой (T111f2c3, «текст подписи — не идентификатор»):
        // подсветка ступени идёт по значению, запомненному при создании кнопки.
        private readonly List<(Button Button, double Step)> recordSpeedButtons = new List<(Button Button, double Step)>();

        /// <summary>Число ракурсов эталона из последнего SetViewsState (S130, T109zc): 1 или 2.</summary>
        private int shownViewCount = 1;

        /// <summary>Подпись «Исполнение N из M» ряда карточки записи (S145): не цель жеста
        /// (подвид `BandFrame`, T111f8l); партиалы вида сбрасывают её при перестройке.</summary>
        private TextBlock? contentRowLabel
        {
            get => band.ContentRowLabel;
            set => band.ContentRowLabel = value;
        }

        /// <summary>Карточки ряда содержания (T110y3a): «Записи», «История», «Что потренировать»;
        /// слоты StripMath.Row(5, W, H, cardsRowPaged) (подвид `BandFrame`, T111f8l).</summary>
        private List<FrameworkElement> cardsRowElements => band.CardsRowElements;

        /// <summary>Имя профиля перезаписи для заголовка входа (S67); пусто, если профиль не найден.</summary>
        private string remeasureName = string.Empty;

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

        /// <summary>«Назад» с карточки записи (S66, T69).</summary>
        public event Action? LibraryRequested;

        /// <summary>Клик по плашке профиля в шапке (S67, T68).</summary>
        public event Action? ProfileOpened;

        /// <summary>«Назад» на экране профиля (S67, T71).</summary>
        public event Action? ProfileClosed;

        /// <summary>«Это я» на входе: профиль из последнего SetRitual (S58, T72a).</summary>
        public event Action? LoginAccepted;

        /// <summary>«Сохранить» в режиме создания профиля: имя, цвет (S67, T71).</summary>
        public event Action<string, string>? ProfileCreated;

        /// <summary>«Сохранить» в режиме правки профиля: идентификатор, имя, цвет (S67, T71).</summary>
        public event Action<string, string, string>? ProfileEdited;

        /// <summary>«Удалить» после подтверждения: идентификатор профиля (S67, T71).</summary>
        public event Action<string>? ProfileDeleted;

        /// <summary>Клик по шестерёнке в шапке: отладка (S69, T68).</summary>
        public event Action? DebugRequested;

        /// <summary>Раздел «Что потренировать дальше» построен с вариантами: окно в этот момент
        /// запускает модель и спрашивает совет (trial-history, раздел 5, T103d2b).</summary>
        public event Action? RecommendSectionShown;

        /// <summary>Показан экран до трека: окно ведёт модель — запуск при показе профиля,
        /// отложенная выгрузка при уходе с него (trial-history, раздел 5, T103d2b).</summary>
        public event Action<PreGameScreen>? ScreenShown;

        // События «Играть вдвоём», «Войти одному», «Это я» места, «Выбрать профиль» места,
        // «Новый профиль» места и «Войти вдвоём» сняты (T111f5d2e): единственные подъёмы были
        // на их кнопках, те объявляют команды таблицы; кивки и покачивания вопросов идут
        // через DuoConfirmRequested и DuoDeclineRequested, оставленные ниже.

        /// <summary>«Да, вдвоём» на вопросе входа (trial-duel-change, T110z1, S1): явное «да» —
        /// вход вдвоём начинается с начала счёта; ведёт окно.</summary>
        public event Action? DuoConfirmRequested;

        /// <summary>«Нет, один» на вопросе входа (trial-duel-change, T110z1, S13): вопрос
        /// закрывается, вход остаётся одиночным; отказ запоминает окно.</summary>
        public event Action? DuoDeclineRequested;

        /// <summary>Панель наставника экрана обучения (S80-S82, T78; раскладка trial-layout-gesture,
        /// «Обучение», T109ze): стоит в корневой сетке слева (колонки 1-2, от ряда 1 до ряда 2),
        /// цели жеста не даёт; сцену 420x520 масштабирует в панель целиком.</summary>
        private readonly Border tutorialMentorPanel = new Border { Visibility = Visibility.Collapsed };

        /// <summary>Масштаб сцены наставника в панели обучения (T109ze): сцена остаётся 420x520,
        /// целым масштабом вписывается в панель, чтобы курсор и поза не расходились.</summary>
        private readonly ScaleTransform tutorialStageScale = new ScaleTransform();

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

        private readonly TextBlock tutorialCaption = GameStyle.MakeText(string.Empty, 18, GameStyle.Solid(GameStyle.TextColor));

        /// <summary>Ряд точек шагов обучения: точки по плану перестраивает BuildTutorialDots.</summary>
        private readonly StackPanel tutorialDotsPanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 32, 0, 0) };

        /// <summary>Подпись оставшихся шагов обучения (S157, T157): «Осталось шагов: N», N —
        /// число шагов после текущего по плану; текст ведёт RebuildTutorialPanel.</summary>
        private readonly TextBlock tutorialStepsLeft = GameStyle.MakeText(string.Empty, 18, GameStyle.Solid(GameStyle.DimColor));

        /// <summary>Промежуток панель наставника → колонка текста шага, доля H (T110y3e):
        /// числа шага кивка из снимка tutorial-nod не меняются (586 − 478 ≈ 108 px при 713).</summary>
        private const double TutorialColumnGapFrac = 0.15;

        /// <summary>Счёт времени шага «Остановка танца» (S137, T109ze): «Держите N,N секунды»
        /// под сценой наставника; виден только на этом шаге. Число — время удержания из
        /// настроек, окно подаёт его SetTutorialHoldText (specs/player/trial-settings.md,
        /// S1, T110ae2, T110ae4); начальный текст — из умолчания.</summary>
        private readonly TextBlock tutorialHoldText = GameStyle.MakeText(
            "Держите " + TuningSettings.HoldWords(TuningSettings.DefaultHoldSec), 20, GameStyle.Solid(GameStyle.AccentColor), semiBold: true);

        private readonly Button tutorialSoundButton = GameStyle.MakeRoundButton("🔊", 40);

        private Button? tutorialSkipButton;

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

        /// <summary>«Позже» на быстрой проверке сцены (specs/player/trial-scene.md, S114, T109s):
        /// пропуск проверки без записи результата.</summary>
        public event Action? SceneCheckSkipped;

        /// <summary>Кнопка «Настройка сцены» главного меню (S116, T109t2): окно открывает
        /// полную настройку с шага диагонали.</summary>
        public event Action? SceneSetupRequested;

        // События шагов полной настройки (SceneSetupNext, SceneSetupReady, SceneSetupRetry,
        // SceneSetupRestart, SceneSetupKeep, SceneSetupFinishRequested) сняты (T111f4d,
        // часть a): кивок и покачивание идут командами Confirm и Cancel, кнопки полосы —
        // Press, их ведут строки шагов таблицы (specs/player/trial-pregame-states.md).

        /// <summary>Кнопка звука на экране обучения (S81, T78).</summary>
        public event Action? TutorialSpeakerToggled;

        /// <summary>Корень жестов: шапка с кнопками и видимый экран до трека; вход: null (S72, S74, S80, T76, T78).</summary>
        public FrameworkElement? GestureRoot => CurrentScreen == PreGameScreen.Login ? null : root;

        /// <summary>«Да» и «нет» головой на экране-вопросе (specs/player/trial-scene.md, S121,
        /// T110b): действия кивка и покачивания — те же обработчики, что у главной и запасной
        /// кнопок экрана; вопроса на экране нет — (null, null).</summary>
        public (Action? Yes, Action? No) HeadAnswer { get; private set; }

        /// <summary>На экране вопрос, ответ дают головой (S121, T110b): есть хоть одно действие.</summary>
        public bool HasHeadAnswer => HeadAnswer.Yes != null || HeadAnswer.No != null;

        /// <summary>Подсказка проверки точками (specs/player/trial-labels.md, «Экраны сцены»,
        /// «Проверка сцены», T110s3): та же надпись в колонке 5 ряда 1.</summary>
        internal const string SceneCheckHoldHint = "Покажите рукой на точки и держите, пока не заполнится кольцо";

        /// <summary>Подсказка «Параметров сцены» без сцены в строке состояния (S121, T110b).</summary>
        internal const string SceneParamsEmptyHint = "Кивните: настроить сцену";

        /// <summary>Кнопка полосы по надписи из последнего SetBand; нет — null (T110y3b):
        /// свойства кнопок экранов сцены для проверок регрессии (подвид `BandFrame`, T111f8l).</summary>
        private Button? FindBandButton(string title)
        {
            return band.FindBandButton(title);
        }

        /// <summary>Текст строки подсказки внизу рамки (T110y3f): то, что видно игроку после
        /// подстановки подсказки жестов; для безоконных проверок шагов полной настройки.</summary>
        internal string StatusLineText => statusHint.Text;

        public PreGameChrome()
        {
            // подвид рамки с полосой (T111f8l): связь с видом — действия конструктора
            band = new BandFrame(root, header, statusHint, contentPanel,
                SetStatusLine, UpdateGridMetrics, UpdateRecordCardGeometry,
                () => CurrentScreen, () => HasPages);

            // строки рамки («Считалка», specs/player/trial-layout-gesture.md, редакция 3):
            // в тысячных H 733/33/8/164/62; звёздные как запас до первого измерения,
            // точные пиксели от площади ставит ApplyBandFrameMetrics. Прежняя сетка
            // 17/10/25/10/25/13 удалена (T110y3c)
            foreach (var weight in new[] { 733, 33, 8, 164, 62 })
            {
                root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(weight, GridUnitType.Star) });
            }

            header.Height = double.NaN; // точную высоту 0,154 H ставит ApplyBandFrameMetrics
            // шапка прижата к верхнему краю строки 0 (правка первого контура T110y1b: при
            // явной высоте Stretch центрирует шапку в строке 0,733 H площади — плашки вставали
            // на высоте около 0,35 H площади, снимки main-menu/styles)
            header.VerticalAlignment = VerticalAlignment.Top;
            Grid.SetRow(statusHint, 1);
            statusHint.VerticalAlignment = VerticalAlignment.Center;
            statusHint.Margin = new Thickness(16, 0, 16, 0);
            statusHint.TextWrapping = TextWrapping.NoWrap; // одна строка, обрезка многоточием
            statusHint.TextTrimming = TextTrimming.CharacterEllipsis;

            // поле содержания в строке 0 под шапкой (0,154-0,733 H), полоса в строке 3
            // (0,774-0,938 H); высоты строк и полей ведёт ApplyBandFrameMetrics от площади
            band.Attach(); // элементы рамки на прежнем месте построения, порядок тот же (T111f8l)

            // строка состояния: подсказки окна (в рамке стоит в строке 1)
            root.Children.Add(statusHint);

            // шапка (S142): слева «‹ Назад» (текст по уровню), по центру заголовок экрана, справа
            // индикатор голоса, кнопка звука обучения и плашка профиля; плашки-цели стоят наверху:
            // их зоны жестов обрезаны верхним краем окна (до 0,17 H, «Считалка»)
            backButton.HorizontalAlignment = HorizontalAlignment.Left;
            backButton.VerticalAlignment = VerticalAlignment.Top;
            backButton.Margin = new Thickness(8, 4, 0, 0);
            FlowDecl.SetKind(backButton, CommandKind.Back); // «назад» шапки — команда Back: мышь и жест ведёт таблица (T111f2c2)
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
            // Плашка профиля с командой (T111f5d2f): мышь и жест ведёт таблицу переходов
            // по цели Profile.Open, своего обработчика нет — иначе действие выполнилось
            // бы дважды; подъёмы ProfileOpened остаются на кнопках входа (Login.cs).
            FlowDecl.SetKind(profileButton, CommandKind.Press);
            FlowDecl.SetTarget(profileButton, Targets.ProfileOpen);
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

            // «Параметры сцены» (S117, T109t1): таблица двумя блоками по семь строк — текст без
            // целей жеста; в рамке с полосой левый блок стоит от левого края первого слота,
            // правый от левого края четвёртого, ширина каждого два слота и зазор; колонки,
            // поля и пересадку в поле содержания ведёт RebuildSceneParams (T110y3b)
            for (var i = 0; i < 5; i++)
            {
                sceneParamsTable.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                if (i < 4)
                {
                    sceneParamsTable.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(0) });
                }
            }

            // полная настройка сцены (S112, S113, T110s2): макет и колонка текста стоят парой
            // по центру площади (T109t4) на шагах кроме показов; размеры от площади ведёт
            // UpdateSceneSetupMetrics; кнопки шагов строит RebuildSceneSetup
            sceneSetupView.Background = GameStyle.Solid(GameStyle.TrackColor);
            sceneSetupHint.TextWrapping = TextWrapping.Wrap;
            sceneSetupTexts = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            sceneSetupTexts.Children.Add(sceneSetupHint);
            sceneSetupTexts.Children.Add(sceneSetupCounter);
            sceneSetupTexts.Children.Add(sceneSetupResult);
            // инструкция шага «Точность низка» (S130, T110af3a): три строки постоянным текстом
            // под строкой результата в колонке текста
            foreach (var line in sceneSetupLowInstructionLines)
            {
                sceneSetupLowInstructions.Children.Add(line);
            }

            sceneSetupTexts.Children.Add(sceneSetupLowInstructions);
            var setupPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                IsHitTestVisible = false, // панель текстовая: целей жеста и нажатий в ней нет
            };
            sceneSetupFrame = new Border
            {
                BorderBrush = GameStyle.Solid(GameStyle.PanelBorder),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(6),
                Margin = new Thickness(0, 0, 16, 0),
                Child = sceneSetupView,
            };
            setupPanel.Children.Add(sceneSetupFrame);
            setupPanel.Children.Add(sceneSetupTexts);
            sceneSetupPair = setupPanel;
            sceneSetupScreen.Children.Add(setupPanel);

            // шаг места (S128, T110af3a): заголовок и вторая строка по центру поля содержания
            // вместо пары «макет + колонка»; панель текстовая, целей жеста и нажатий в ней нет;
            // в поле содержания её пересаживает RebuildSceneSetup
            sceneSetupPlaceTitle.TextWrapping = TextWrapping.Wrap;
            sceneSetupPlacePanel = new StackPanel
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                IsHitTestVisible = false,
            };
            sceneSetupPlacePanel.Children.Add(sceneSetupPlaceTitle);
            sceneSetupPlacePanel.Children.Add(sceneSetupPlaceRemaining);
            sceneSetupScreen.Children.Add(sceneSetupPlacePanel);

            // шаг показов (S112, T110s2): кружки точек поверх экрана в долях игрового поля —
            // та же система координат, что у курсора жеста; слой и верхняя полоса текстов
            // видит только SetSceneSetupStep(Points)
            for (var i = 0; i < sceneSetupDots.Length; i++)
            {
                var dot = new Ellipse
                {
                    Width = 24,
                    Height = 24,
                    Fill = GameStyle.Solid(GameStyle.DimColor),
                    Opacity = 0.55,
                };
                sceneSetupDots[i] = dot;
                sceneSetupPointsLayer.Children.Add(dot);
            }

            sceneSetupRingTrack.Stroke = GameStyle.Solid(GameStyle.PanelBorder);
            sceneSetupRing.Stroke = GameStyle.Solid(GameStyle.AccentColor);
            sceneSetupPointsLayer.Children.Add(sceneSetupRingTrack);
            sceneSetupPointsLayer.Children.Add(sceneSetupRing);
            Grid.SetRow(sceneSetupPointsLayer, 0); // вся игровая площадь
            Grid.SetRowSpan(sceneSetupPointsLayer, 6);
            sceneSetupScreen.Children.Add(sceneSetupPointsLayer);
            sceneSetupTopStrip.HorizontalAlignment = HorizontalAlignment.Center;
            Grid.SetRow(sceneSetupTopStrip, 0); // верхние 0,12 высоты площади (S112, T110s2)
            Grid.SetRowSpan(sceneSetupTopStrip, 6);
            sceneSetupScreen.Children.Add(sceneSetupTopStrip);
            sceneSetupScreen.IsHitTestVisible = false; // экран целей жеста не держит, нажатия идут сквозь
            Grid.SetRow(sceneSetupScreen, 0); // вся игровая площадь: слой точек шага
            // показов и верхняя полоса текстов рисуются поверх всего поля (S112, T110s2);
            // пару «макет + колонка» в поле содержания пересаживает RebuildSceneSetup (T110y3b)
            Grid.SetRowSpan(sceneSetupScreen, 5);
            root.Children.Add(sceneSetupScreen);

            // 3D сцена (S118, T109t2): аксонометрия комнаты, целей нет, кроме шапки; подпись
            // «Сцена не настроена» поверх холста, сцену ставит RebuildScene3d. В рамке с полосой
            // экран стоит в поле содержания — туда его пересаживает RebuildScene3d (T110y3b)
            scene3dCaption.HorizontalAlignment = HorizontalAlignment.Center;
            scene3dCaption.VerticalAlignment = VerticalAlignment.Center;
            scene3dScreen.Children.Add(scene3dCanvas);
            scene3dScreen.Children.Add(scene3dCaption);

            // размеры плашек шапки, колонок сетки и высоты целей ведёт размер окна
            root.SizeChanged += (s, e) => UpdateGridMetrics();
            // смена размера площади (родителя корня) без смены экрана: выход из полного
            // экрана, уменьшение окна мышью — рамка следует за площадью (T110y3d2)
            root.AreaResized += (s, e) => UpdateGridMetrics();

            // экран «Мерки» (S147, T109ld): таблица мерок поверх строк 2-4, целей нет, кроме шапки
            Grid.SetRow(measuresScreen, 2);
            Grid.SetRowSpan(measuresScreen, 3);
            root.Children.Add(measuresScreen);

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
            editorNameField = nameField;

            // экран входа (specs/player/trial-pre-game.md, S58, S59, S63, S122, T110g): три колонки —
            // панель «Эталон» (ширина по холсту), блок состояния, панель «Вы» (ширина по холсту):
            // эталон и силуэт человека в разных частях экрана и не накладываются (владелец, 19.12.2026).
            // Строки как у корневой сетки («Считалка», T109lm): панели и блок входа ниже шапки —
            // заголовок «Вход» и плашки шапки больше не наезжают на блок входа
            loginScreen.RowDefinitions.Add(new RowDefinition { Height = new GridLength(17, GridUnitType.Star) });
            loginScreen.RowDefinitions.Add(new RowDefinition { Height = new GridLength(10, GridUnitType.Star) });
            loginScreen.RowDefinitions.Add(new RowDefinition { Height = new GridLength(25, GridUnitType.Star) });
            loginScreen.RowDefinitions.Add(new RowDefinition { Height = new GridLength(10, GridUnitType.Star) });
            loginScreen.RowDefinitions.Add(new RowDefinition { Height = new GridLength(25, GridUnitType.Star) });
            loginScreen.RowDefinitions.Add(new RowDefinition { Height = new GridLength(13, GridUnitType.Star) });
            loginScreen.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            loginScreen.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            loginScreen.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            // панели входа (S122, T110g): два GhostCanvas без пола, сетки, подписей и стрелки
            // направления, оба с настройками прежней сцены 420 на 520 (S63, T72a); вид задаёт
            // SetRitualScene. У обоих UserAtReferenceRoot (S123): фигура человека рисуется у корня
            // эталона; в панели «Вы» эталон невидим (ReferenceOpacity 0) и задаёт только камеру.
            // Ширину панелей ведёт UpdateLoginPanelSizes: на 1320 они меньше 420, чтобы блок
            // состояния остался не уже 440 (S122)
            loginLeaderScene = MakeLoginSceneCanvas();
            loginUserScene = MakeLoginSceneCanvas();
            loginUserScene.ReferenceOpacity = 0;
            loginLeaderFrame = new Border
            {
                // рамка по размеру сцены, а не на всю высоту колонки (T72b)
                BorderBrush = GameStyle.Solid(GameStyle.PanelBorder),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(14),
                Margin = new Thickness(12),
                Child = loginLeaderScene,
            };
            loginUserFrame = new Border
            {
                BorderBrush = GameStyle.Solid(GameStyle.PanelBorder),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(14),
                Margin = new Thickness(12),
                Child = BuildLoginUserSceneHost(),
            };
            loginLeaderPanel = MakeLoginScenePanel("Эталон", loginLeaderFrame, out loginLeaderLabel);
            loginUserPanel = MakeLoginScenePanel("Вы", loginUserFrame, out loginUserLabel);
            foreach (var panel in new[] { loginLeaderPanel, loginUserPanel })
            {
                Grid.SetColumn(panel, panel == loginLeaderPanel ? 0 : 2);
                Grid.SetRow(panel, 1); // ниже шапки (T109lm): строки 2-6 входа
                Grid.SetRowSpan(panel, 5);
                loginScreen.Children.Add(panel);
            }

            // ширина панелей от ширины входа (S122, T110g): панели равны друг другу и не теснят
            // блок состояния уже 440
            loginScreen.SizeChanged += (s, e) => UpdateLoginPanelSizes();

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
            Grid.SetColumn(loginDuoSceneFrame, 0); // рамка только в колонке сцены (T110g2, S122):
            // Auto-колонка 0 получает ширину сцены вдвоём, и блок состояния в средней колонке
            // встаёт правее рамки, не наезжая на сцену; при одиночном входе рамка скрыта и
            // колонки ведут себя как прежде — ширины задаёт UpdateLoginPanelSizes
            Grid.SetRow(loginDuoSceneFrame, 1); // ниже шапки (T109lm), как одиночная сцена
            Grid.SetRowSpan(loginDuoSceneFrame, 5);
            loginScreen.Children.Add(loginDuoSceneFrame);

            loginState = new StackPanel { Margin = new Thickness(24, 12, 24, 12) };
            loginHeading = GameStyle.MakeText(string.Empty, 24, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
            loginHeading.TextWrapping = TextWrapping.Wrap;
            loginState.Children.Add(loginHeading);
            loginNote = GameStyle.MakeText(string.Empty, 15, GameStyle.Solid(GameStyle.DimColor));
            loginNote.TextWrapping = TextWrapping.Wrap;
            // промежуток под заголовками блока входа не меньше 0,012 высоты площади
            // («Экраны сцены в сетке», 19.12.2026; T109lm): точную долю ставит UpdateGridMetrics
            loginNote.Margin = new Thickness(0, 12, 0, 0);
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

            // ряд кнопок входа с переносом (T110g3, «Это вы?»): в средней колонке небольшого
            // окна три кнопки (604 px) не помещаются — не поместившиеся по ширине блока
            // состояния переходят на следующую строку с тем же промежутком, порядок кнопок
            // слева направо сохраняется; в широком окне вид прежний, одна строка
            loginButtons = new WrapPanel();
            loginState.Children.Add(loginButtons);

            // блок входа вдвоём (trial-duel, раздел 4, T107c): строки «Слева/Справа» с полосами
            // прогресса мест; у места, закончившего счёт, — «Войти одному» в ряду строки, под
            // строкой кнопки результата («Это я», «Выбрать профиль», «Новый профиль», T107c2);
            // ниже «Играть вдвоём» — только когда за обоими местами закреплены профили;
            // панель показывается в UpdateLoginDuo
            // кнопки мест и «Играть вдвоём» объявляют команды таблицы (T111f5d2e): Duo.Solo:,
            // Duo.Play; вопрос «Играем вдвоём?» — Duo.Confirm и Duo.Decline; у всех своя цель,
            // мышь и жест ведёт таблица, своих обработчиков нет; кивки и покачивания ведут
            // события вида (HeadAnswer в RebuildLoginButtons), как раньше
            duoLeftSoloButton = GameStyle.MakeSecondaryButton("Войти одному", 150);
            FlowDecl.SetKind(duoLeftSoloButton, CommandKind.Press);
            FlowDecl.SetTarget(duoLeftSoloButton, Targets.DuoSolo(PlayerSide.Left.ToString()));
            duoRightSoloButton = GameStyle.MakeSecondaryButton("Войти одному", 150);
            FlowDecl.SetKind(duoRightSoloButton, CommandKind.Press);
            FlowDecl.SetTarget(duoRightSoloButton, Targets.DuoSolo(PlayerSide.Right.ToString()));
            duoPlayButton = GameStyle.MakePrimaryButton("Играть вдвоём", 240);
            duoPlayButton.Margin = new Thickness(0, 16, 0, 0);
            FlowDecl.SetKind(duoPlayButton, CommandKind.Press);
            FlowDecl.SetTarget(duoPlayButton, Targets.DuoPlay);

            // кнопки вопроса «Играем вдвоём?» (trial-duel-change, T110z1): постоянные, как кнопки
            // мест; ряд входа перестраивается каждым тиком ритуала, команды у кнопок постоянные
            duoConfirmButton = GameStyle.MakePrimaryButton("Да, вдвоём", 200);
            duoConfirmButton.Margin = new Thickness(0, 0, 12, 0);
            FlowDecl.SetKind(duoConfirmButton, CommandKind.Press);
            FlowDecl.SetTarget(duoConfirmButton, Targets.DuoConfirm);
            duoDeclineButton = GameStyle.MakeSecondaryButton("Нет, один", 200);
            duoDeclineButton.Margin = new Thickness(0, 0, 12, 0);
            FlowDecl.SetKind(duoDeclineButton, CommandKind.Press);
            FlowDecl.SetTarget(duoDeclineButton, Targets.DuoDecline);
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
            Grid.SetRow(loginState, 2); // блок входа ниже шапки (T109lm): строки 3-6 входа
            Grid.SetRowSpan(loginState, 4);
            loginScreen.Children.Add(loginState);

            // экран обучения жестам (specs/player/trial-gesture-menu.md, S80-S82, T78; раскладка
            // specs/player/trial-layout-gesture.md, «Обучение», T109ze): та же сетка и шапка, что у
            // прочих экранов (текст шага и кнопки в рядах ставит RebuildTutorial), наставник с
            // призраком — в панели сцены слева (колонки 1-2, от ряда 1 до ряда 2). Сцена остаётся
            // 420x520 и вписывается в панель целым масштабом: учебный курсор и поза наставника
            // остаются согласованными (высота кисти 151, центр 210, взмах 90 — в системе сцены)
            tutorialScene = new GhostCanvas
            {
                Width = 420,
                Height = 520,
                ShowLabels = false,
                ShowFloor = false,
                ShowDirectionArrow = false,
                CameraYawRad = 0,
                UserAtReferenceRoot = true, // фигура ученика у корня эталона (S123, T110g)
            };
            tutorialScene.SetLengths(GhostLengths.FromLeg(0.85));
            tutorialScene.SetGroundShift(0);
            var tutorialStage = new Grid
            {
                Width = 420,
                Height = 520,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                RenderTransform = tutorialStageScale,
                RenderTransformOrigin = new Point(0.5, 0.5),
            };
            tutorialStage.Children.Add(tutorialScene);
            tutorialCursorLayer.Children.Add(tutorialCursorLine);
            tutorialCursorLayer.Children.Add(tutorialCursorRing);
            tutorialStage.Children.Add(tutorialCursorLayer);
            tutorialHoldText.HorizontalAlignment = HorizontalAlignment.Center;
            tutorialHoldText.VerticalAlignment = VerticalAlignment.Bottom;
            tutorialHoldText.Margin = new Thickness(0, 0, 0, 14);
            tutorialHoldText.Visibility = Visibility.Collapsed; // показывается только на шаге Stop (S137, T109ze)
            var tutorialMentorHost = new Grid();
            tutorialMentorHost.Children.Add(tutorialStage);
            tutorialMentorHost.Children.Add(tutorialHoldText);
            tutorialMentorPanel.BorderBrush = GameStyle.Solid(GameStyle.PanelBorder);
            tutorialMentorPanel.BorderThickness = new Thickness(1);
            tutorialMentorPanel.CornerRadius = new CornerRadius(14);
            tutorialMentorPanel.Margin = new Thickness(0, 12, 12, 12); // левый край по колонке 1 ряда и ширину ведёт UpdateGridMetrics (T110y3g)
            tutorialMentorPanel.HorizontalAlignment = HorizontalAlignment.Left;
            tutorialMentorPanel.VerticalAlignment = VerticalAlignment.Stretch;
            tutorialMentorPanel.Child = tutorialMentorHost;
            Grid.SetRow(tutorialMentorPanel, 2); // от ряда 1 до ряда 2: строки 2-4 корневой сетки
            Grid.SetRowSpan(tutorialMentorPanel, 3);
            root.Children.Add(tutorialMentorPanel);

            // колонка текста шага (раскладка «Обучение», T109ze): заголовок, подсказка, точки шагов;
            // в ряд 1 (колонки 3-5) ставит RebuildTutorial
            tutorialInfoPanel.Children.Add(tutorialTitle);
            tutorialCaption.TextWrapping = TextWrapping.Wrap;
            tutorialCaption.Margin = new Thickness(0, 16, 24, 0);
            tutorialInfoPanel.Children.Add(tutorialCaption);

            tutorialInfoPanel.Children.Add(tutorialDotsPanel);
            BuildTutorialDots(); // точки по умолчанию — полный план (S157); по плану фичи перестраивает ShowTutorialPlan
            tutorialStepsLeft.Margin = new Thickness(0, 8, 0, 0);
            tutorialInfoPanel.Children.Add(tutorialStepsLeft);

            // кнопки ряда 2 (раскладка «Обучение», T109ze): «Пропустить» в колонке 4, учебная
            // кнопка «Нажмите жестом» в колонке 5; обе размером в ячейку, как цели сетки
            var skip = TargetButtons.MakeTargetButton("Пропустить");
            FlowDecl.SetKind(skip, CommandKind.Press); // команда Tutorial.Skip ведёт таблицу (T111f5d2e)
            FlowDecl.SetTarget(skip, Targets.TutorialSkip);
            tutorialSkipButton = skip;
            var practice = TargetButtons.MakeTargetButton("Нажмите жестом");
            tutorialPracticeButton = practice;
            practice.Visibility = Visibility.Collapsed; // до первой перестройки панели шага

            // экран быстрой проверки сцены (specs/player/trial-scene.md, S114, T109s; сетка
            // жестов T109t4): макет телевизора 16:9 занимает колонки 1-4 от ряда 1 до ряда 2
            // (наибольший прямоугольник 16:9 области), рамка акцентная 2 пикселя; тексты
            // колонки 5 ряда 1 и «Позже» колонки 5 ряда 2 строит RebuildSceneCheck
            sceneCheckScreen.RowDefinitions.Add(new RowDefinition { Height = new GridLength(25, GridUnitType.Star) });
            sceneCheckScreen.RowDefinitions.Add(new RowDefinition { Height = new GridLength(10, GridUnitType.Star) });
            sceneCheckScreen.RowDefinitions.Add(new RowDefinition { Height = new GridLength(25, GridUnitType.Star) });
            for (var i = 0; i < 5; i++)
            {
                sceneCheckScreen.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                if (i < 4)
                {
                    sceneCheckScreen.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(0) });
                }
            }

            sceneCheckView.Background = GameStyle.Solid(GameStyle.TrackColor);
            sceneCheckPoint.Width = 24; // круг 24 пикселя акцентного цвета (S114)
            sceneCheckPoint.Height = 24;
            sceneCheckPoint.Fill = GameStyle.Solid(GameStyle.AccentColor);
            sceneCheckRingTrack.Stroke = GameStyle.Solid(GameStyle.PanelBorder); // кольцо удержания (T110s3)
            sceneCheckRing.Stroke = GameStyle.Solid(GameStyle.AccentColor);
            sceneCheckRingTrack.Visibility = Visibility.Visible; // пустое кольцо — контур вокруг точки
            sceneCheckView.Children.Add(sceneCheckRingTrack);
            sceneCheckView.Children.Add(sceneCheckRing);
            sceneCheckView.Children.Add(sceneCheckPoint);
            sceneCheckFrame = new Border
            {
                BorderBrush = GameStyle.Solid(GameStyle.AccentColor),
                BorderThickness = new Thickness(2),
                CornerRadius = new CornerRadius(4),
                Child = sceneCheckView,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
            };
            sceneCheckViewHost.SizeChanged += (s, e) => UpdateSceneCheckMockSize();
            sceneCheckViewHost.Children.Add(sceneCheckFrame);
            sceneCheckScreen.Children.Add(sceneCheckViewHost);
            // в рамке с полосой экран проверки стоит в поле содержания — слева три слота под
            // макет, справа два слота под тексты; колонки и пересадку ведёт RebuildSceneCheck
            // (T110y3b)

            // экран входа строится поверх всей сетки (строки 0-4): шапки на входе нет (S142)
            Grid.SetRow(loginScreen, 0);
            Grid.SetRowSpan(loginScreen, 5);
            root.Children.Add(loginScreen);
        }

        /// <summary>Корень экранов до трека: окно показывает его вместо игрового экрана (S69, T68).</summary>
        public FrameworkElement Root => root;

        /// <summary>Новая ли рамка показана (T110y1): полоса кнопок снизу или прежняя сетка
        /// «ряд 1 / ряд 2»; выбирает UseBandFrame.</summary>
        public bool IsBandFrame => bandFrame;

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

        /// <summary>
        /// Переключает признак рамки с полосой (T110y1, «Считалка» редакции 3): истина на
        /// экранах с жестами, ложь на входе (S142). Строки 733/33/8/164/62 строит конструктор —
        /// прежней сетки «ряд 1 / ряд 2» больше нет (T110y3c); при уходе с рамки содержание
        /// и полоса чистятся, строка подсказки сбрасывается. (подвид `BandFrame`, T111f8l)
        /// </summary>
        private void UseBandFrame(bool on)
        {
            band.UseBandFrame(on);
        }

        /// <summary>Точные размеры новой рамки от игровой площади (T110y1): строки 0,733/0,033/
        /// 0,008/0,164/0,062 H (пустая полоса — строка 3 свёрнута, поле содержания до строки
        /// подсказки), шапка 0,154 H, поле содержания 0,579 H под ней, шрифт подсказки 0,023 H,
        /// геометрия кнопок полосы и индикатора листания. (подвид `BandFrame`, T111f8l)</summary>
        private void ApplyBandFrameMetrics()
        {
            band.ApplyBandFrameMetrics();
        }

        /// <summary>
        /// Полоса кнопок (T110y1, контракт «Окно»): слоты по StripMath.Slots(count, W, H, paged),
        /// кнопки вид вида MakeTargetButton; пустая надпись кнопку не создаёт, целей-кнопок полоса
        /// помечает Tag «band-target», прочие — «no-gesture». Полоса без кнопок не рисуется.
        /// (подвид `BandFrame`, T111f8l)
        /// </summary>
        private void SetBand(bool paged, params BandItem[] items)
        {
            band.SetBand(paged, items);
        }

        /// <summary>Полоса из готовых кнопок (T110y3a, обучение): «Пропустить» и «Нажмите
        /// жестом» уже построены в конструкторе и держатся ссылками окна и проверками жестов,
        /// поэтому их нельзя пересоздавать, как делает SetBand; размещение тех же кнопок по
        /// слотам StripMath.Slots ведёт этот метод — та же полоса, без пересоздания.
        /// (подвид `BandFrame`, T111f8l)</summary>
        private void SetBandButtons(params Button[] buttons)
        {
            band.SetBandButtons(buttons);
        }

        /// <summary>Ряд карточек в поле содержания (T110y3a, «Записи», «История», «Что
        /// потренировать»): слоты StripMath.Row(5, W, H, paged), верх ряда 0,295 H и высота
        /// 0,308 H по «Считалке»; paged — страницы по пять с листанием у края (поля 0,113 H
        /// под индикатор), одной странице хватает полей 0,062 H. Поле содержания стоит в
        /// строке 0: с полосой его верх 0,154 H, без полосы — 0, поэтому вертикальный отступ
        /// карточки в поле различается. Геометрию при смене размера ведёт
        /// UpdateCardsRowGeometry. (подвид `BandFrame`, T111f8l)</summary>
        private void PlaceCardsRow(IReadOnlyList<FrameworkElement> cards, bool paged)
        {
            band.PlaceCardsRow(cards, paged);
        }

        /// <summary>
        /// Ряд целей в поле содержания над карточкой записи (S145, T110y2): слоты
        /// StripMath.Row(5, W, H, false); кнопка ряда высотой 0,164 H (не высота карточки ряда),
        /// по центру вертикали ряда карточек (0,295-0,603 H); Tag «band-target», пустая надпись
        /// слот пропускает; подпись-не-цель (View без действия) стоит в своём слоте.
        /// (подвид `BandFrame`, T111f8l)
        /// </summary>
        private void SetContentRow(params BandItem[] items)
        {
            band.SetContentRow(items);
        }

        /// <summary>Раскладка ряда содержания (S145, T110y2; правка T110y2f — ряд над карточкой):
        /// слоты StripMath.Row(5), ширины и X от слота, высота 0,164 H; верх зоны жеста ряда
        /// (0,25 H по центру кнопки) — верх ряда карточек по «Считалке» 0,295 H, поэтому верх
        /// кнопок 0,338 H, низ 0,502 H (0,184 H внутри поля содержания 0,154-0,733 H). Зовут
        /// SetContentRow и ApplyBandFrameMetrics. (подвид `BandFrame`, T111f8l)</summary>
        private void PlaceContentRowItems()
        {
            band.PlaceContentRowItems();
        }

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

        /// <summary>Размер площади для расчётов рамки (T110y3d): родитель корня — игровая
        /// площадь (shell у окна); после показа свёрнутого корня ActualHeight корня может
        /// остаться от прежнего размера окна, а событие SizeChanged у свёрнутого корня не
        /// приходит. Корень вне дерева — размеры самого корня (безоконные проверки).
        /// (подвид `BandFrame`, T111f8l)</summary>
        private Size FrameAreaSize()
        {
            return band.FrameAreaSize();
        }

        /// <summary>Размеры по окну: плашки шапки не ниже 0,05 H (растут, если содержимое
        /// выше, T109lm), шрифты экранов сцены и входа; в рамке строки, шапка и полоса
        /// ведутся ApplyBandFrameMetrics. Сдвиг плашек от краёв ведёт UpdatePlateOffsets
        /// (T109lb2).</summary>
        private void UpdateGridMetrics()
        {
            var area = FrameAreaSize(); // от площади: ActualHeight корня может остаться прежним (T110y3d)
            var height = area.Height;
            var width = area.Width;
            if (height <= 0 || width <= 0)
            {
                return; // окно ещё не разметлено
            }

            var plateHeight = 0.05 * height;
            backButton.MinHeight = plateHeight;
            profileButton.MinHeight = plateHeight;
            UpdatePlateOffsets();
            if (bandFrame)
            {
                ApplyBandFrameMetrics(); // строки рамки, шапка 0,154 H, полоса и индикатор (T110y1)
            }

            // подсказка входа стоит под заголовками блока с промежутком не меньше 0,012 высоты
            // площади («Экраны сцены в сетке», 19.12.2026; T109lm)
            loginNote.Margin = new Thickness(0, 0.012 * height, 0, 0);
            // экраны сцены в рамке с полосой (T110y3b): колонки макета проверки и блоков
            // таблицы параметров стоят по слотам ряда содержания StripMath.Row(5)
            ApplySceneFieldColumns(sceneCheckScreen, 3);
            ApplySceneFieldColumns(sceneParamsTable, 2);
            // экраны сцены в сетке (T109t4): зазоры таблицы параметров и макета проверки,
            // шрифты текстов, подсказка вращения 3D сцены и размеры полной настройки
            sceneCheckHintPx = 0.03 * height;
            sceneCheckInfoPx = 0.023 * height;
            sceneParamsFontPx = 0.023 * height;
            sceneParamsEmptyPx = 0.028 * height;
            UpdateSceneCheckMockSize();
            scene3dCanvas.HintFontSize = 0.02 * height;
            // подписи рисунка 3D сцены («Телевизор N″», «Сенсор») — 0,02 высоты площади
            // («Размеры шрифтов», 19.12.2026: 11 пикселей мелко для телевизора)
            scene3dCanvas.LabelFontSize = 0.02 * height;
            // экран «Ракурс»: направление положения (вторая строка подписи) — 0,025 высоты
            // площади, номер остаётся («Размеры шрифтов», 19.12.2026); полоса положений
            // стоит в bandPanel (T110y2)
            CameraRowsBuilder.ApplyDirectionFonts(bandPanel, bandPanel, 0.025 * height);
            // блок входа: заголовок («Привет, …») 0,04 высоты площади, подсказка
            // «Встаньте в кадр и повторите» 0,028 («Размеры шрифтов», 19.12.2026)
            loginHeading.FontSize = 0.04 * height;
            loginNote.FontSize = 0.028 * height;
            UpdateSceneSetupMetrics();
            // панель наставника обучения (раскладка «Обучение», T109ze; рамка редакции 3,
            // T110y3a: панель в поле содержания): два слота ряда содержания (T110y3i), высота —
            // фактическая панель (поле содержания 0,579 H с полосой), в старой рамке 0,60
            // высоты; сцена 420x520 вписывается в панель целым масштабом, поля рамки 12 и
            // линия 1 учтены
            var (mentorLeft, mentorWidth) = MentorPanelGeometry(width, height);
            tutorialMentorPanel.Width = mentorWidth;
            // левый край панели — левый край первого слота ряда содержания без листания
            // (T110y3g): пересчёт при смене размера окна вместе с остальной геометрией; правое
            // и вертикальное поля — 12
            tutorialMentorPanel.Margin = new Thickness(mentorLeft, 12, 12, 12);
            PlaceTutorialColumn(); // колонка текста шага справа от панели (T110y3e)
            var innerW = Math.Max(1.0, mentorWidth - 26.0);
            var panelHeight = tutorialMentorPanel.ActualHeight > 0 ? tutorialMentorPanel.ActualHeight : 0.60 * height;
            var innerH = Math.Max(1.0, panelHeight - 26.0);
            var stageScale = Math.Min(innerW / 420.0, innerH / 520.0);
            tutorialStageScale.ScaleX = stageScale;
            tutorialStageScale.ScaleY = stageScale;
            // экраны сцены строят тексты от размеров окна: шрифты показанного экрана
            // обновляются на месте — текст и выбор ступени не сбрасываются (T109t4)
            if (CurrentScreen == PreGameScreen.SceneParams)
            {
                FitSceneParamsFonts(); // базовый шрифт и подбор по ширине блока (S140, T109t5b)
                if (sceneParamsEmptyText != null)
                {
                    sceneParamsEmptyText.FontSize = sceneParamsEmptyPx;
                }
            }
            else if (CurrentScreen == PreGameScreen.SceneCheck)
            {
                sceneCheckHint.FontSize = sceneCheckHintPx;
                sceneCheckCounter.FontSize = sceneCheckInfoPx;
                sceneCheckResult.FontSize = sceneCheckInfoPx;
            }
        }

        /// <summary>Шрифт всем текстам поддерева (T109t4): обновление таблицы параметров на
        /// месте при смене размера окна.</summary>
        private static void ApplyTableFonts(DependencyObject node, double size)
        {
            var count = VisualTreeHelper.GetChildrenCount(node);
            for (var i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(node, i);
                if (child is TextBlock block)
                {
                    block.FontSize = size;
                }

                ApplyTableFonts(child, size);
            }
        }

        /// <summary>Строка состояния профильных экранов (S147, T109ld): сводка игрока, вопрос
        /// удаления, совет модели; на «Изменить» строку занимает поле имени. Текст строит
        /// чистый `StatusTexts.Resolve` (T111f8l).</summary>
        private void SetStatusLine(string text)
        {
            statusHint.Text = StatusTexts.Resolve(text, CurrentScreen, sceneSetupStep, bandFrame, confirmMethods);
        }

        /// <summary>Фактический верх поля содержания в координатах корня (T110y3f): поле стоит
        /// прижатым к низу строки 0, поэтому верх — фактическая строка 0 минус фактическая
        /// высота поля (значения ставит ApplyBandFrameMetrics); до первой разметки — доли
        /// рамки 0,733 − 0,579 = 0,154 H. Чтение позиций дерева здесь не годится: смену
        /// размера окна SizeChanged ловит посреди прохода разметки, когда поле ещё стоит
        /// по старым строкам.</summary>
        private double ContentFieldTop()
        {
            var height = LayoutHeight;
            if (root.ActualHeight > 0 && root.RowDefinitions.Count > 0
                && root.RowDefinitions[0].Height.IsAbsolute)
            {
                var row0 = root.RowDefinitions[0].Height.Value;
                var panelHeight = double.IsNaN(contentPanel.Height) ? row0 : contentPanel.Height;
                return Math.Max(0.0, row0 - panelHeight);
            }

            return 0.154 * height;
        }

    }

}
