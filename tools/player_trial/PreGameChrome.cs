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
        /// <summary>Кнопка полосы (T110y1, «Считалка»): надпись, действие, признак выбранной,
        /// признак «цель жеста» (не цели — подложки и подписи, Tag «no-gesture»). Пустая надпись
        /// кнопку не создаёт. Запись-структура: рекорды на таргете проекта недоступны.</summary>
        public readonly struct BandItem
        {
            public BandItem(string text, Action? click, bool selected = false, bool isTarget = true)
            {
                Text = text;
                Click = click;
                Selected = selected;
                IsTarget = isTarget;
                View = null;
            }

            /// <summary>Кнопка со своим содержимым (две строки положений «Ракурса», S146):
            /// не null — содержимое кнопки, вместо надписи из Text.</summary>
            public BandItem(string text, Action? click, FrameworkElement? view, bool selected = false)
            {
                Text = text;
                Click = click;
                Selected = selected;
                IsTarget = true;
                View = view;
            }

            /// <summary>Надпись кнопки; пустая надпись кнопку не создаёт.</summary>
            public string Text { get; }

            /// <summary>Действие кнопки: клик мышью и жест зовут одно.</summary>
            public Action? Click { get; }

            /// <summary>Выбранная кнопка подсвечена, как выбранная цель.</summary>
            public bool Selected { get; }

            /// <summary>Цель жеста: иначе кнопка помечена Tag «no-gesture».</summary>
            public bool IsTarget { get; }

            /// <summary>Содержимое кнопки вместо текстовой надписи (положения «Ракурса»); null — надпись.</summary>
            public FrameworkElement? View { get; }
        }

        /// <summary>Корень экранов до трека: рамка редакции 3 — строки в тысячных H
        /// 733/33/8/164/62 (шапка с полем содержания, строка подсказки, зазор, полоса,
        /// нижнее поле), «Считалка» specs/player/trial-layout-gesture.md; прежняя сетка
        /// «ряд 1 / ряд 2» удалена (T110y3c).</summary>
        private readonly RootGrid root = new RootGrid { Background = GameStyle.StageBrush() };

        /// <summary>Поле содержания новой рамки (T110y1, «Считалка»: 0,154-0,733 H): превью,
        /// карточки, таблицы. Экран рамки кладёт содержание сам.</summary>
        private readonly Grid contentPanel = new Grid { Visibility = Visibility.Collapsed };

        /// <summary>Полоса кнопок новой рамки (T110y1, «Считалка»: 0,774-0,938 H): кнопки по
        /// StripMath.Slots; пустой полосы нет — строка свёрнута, поле содержания растянуто.</summary>
        private readonly Grid bandPanel = new Grid { Visibility = Visibility.Collapsed };

        /// <summary>Индикатор листания в боковых полях полосы (T110y1, S149; правка первого
        /// контура T110y2f): один класс PageIndicator для экранов до трека и экранов паузы;
        /// целей жеста не даёт.</summary>
        private readonly PageIndicator pageIndicator = new PageIndicator();

        /// <summary>Кнопки полосы в порядке SetBand (T110y1); пересчёт геометрии ведёт
        /// UpdateBandButtonsGeometry.</summary>
        private readonly List<Button> bandButtons = new List<Button>();

        /// <summary>Надписи кнопок полосы в порядке (T110y1); перестраивает SetBand.</summary>
        private readonly List<string> bandTitles = new List<string>();

        /// <summary>Элементы последнего SetBand (T110y1): пересборка полосы при смене размера
        /// окна ведёт UpdateGridMetrics.</summary>
        private BandItem[] bandItems = Array.Empty<BandItem>();

        /// <summary>Листаемая ли полоса последнего SetBand (T110y1): поля 0,113 H под индикатор.</summary>
        private bool bandPaged;

        /// <summary>Рамка с полосой (T110y1) показана: истина на экранах с жестами, ложь на
        /// входе — там пустая строка подсказки остаётся пустой (T110y1b); ведёт UseBandFrame.
        /// Прежней сетки «ряд 1 / ряд 2» больше нет (T110y3c).</summary>
        private bool bandFrame;

        /// <summary>Сборка подсказки жестов по включённым способам (S156, T156): рука — всегда;
        /// «Кивок: да» — только при включённом кивке, «Покачивание: нет [и назад]» — только при
        /// включённом покачивании; оба выключены — одна строка про руку. pause — экраны, где
        /// покачивание отвечает только «нет» (главное меню, пауза), прочие экраны рамки —
        /// «нет и назад». Единственный сборщик текста: его же зовут селектор подсказок
        /// и проверки. Новые способы (вторая рука, нога, удержание) в подсказках не называются,
        /// как теперь.</summary>
        internal static string GestureHint(bool pause, bool nod, bool shake)
        {
            var hint = "Рука: наведите на кнопку"; // база словаря — тоже GestureHintArmOnly (ниже)
            if (nod)
            {
                hint += " · Кивок: да";
            }

            if (shake)
            {
                hint += pause ? " · Покачивание: нет" : " · Покачивание: нет и назад";
            }

            return hint;
        }

        /// <summary>Подсказка жестов для экрана по маске способов (S156, T156): единственная
        /// развилка контекста — главное меню (слов «и назад» нет — покачивание отвечает «нет»
        /// на вопрос «Это вы?», правка первого контура T110y2f), прочие экраны рамки — «нет
        /// и назад». Селектор подсказок и проверки зовут её.</summary>
        internal static string HintTextFor(PreGameScreen screen, ConfirmMethods methods)
        {
            return GestureHint(screen == PreGameScreen.Menu, methods.Nod, methods.Shake);
        }

        // Подсказка жестов в рамке с полосой (словарь specs/player/trial-labels.md,
        // «Подсказка жестов в рамке с полосой», правка первого контура T110y1b): стоит в строке
        // подсказки на экранах с полосой, пока строку не заняло особое сообщение экрана;
        // на главном меню слов «и назад» нет, в меню паузы покачивание продолжает танец (S148).
        // Тексты собраны сборщиком GestureHint (S156, T156): база — одна строка про руку,
        // при всех включённых способах это прежние строки словаря.
        internal const string GestureHintArmOnly = "Рука: наведите на кнопку";
        internal static readonly string GestureHintBand = GestureHint(false, true, true);
        internal static readonly string GestureHintPause = GestureHint(true, true, true);
        internal static readonly string GestureHintFinal = GestureHint(false, true, false);

        // Подсказка шага места полной настройки (S128, T110af3c, пункт 15 брифа): кивок и
        // покачивание на шаге места ничего не делают (S121, S128), кнопок-целей для головы
        // нет — слова про голову вводят в заблуждение, остаётся только про руку.
        // (текст совпадает со сборкой при выключенных кивке и покачивании)

        // Подсказка жестов на итогах (словарь specs/player/trial-labels.md, «Подсказка жестов
        // на итогах»): на итоговой карточке покачивание ничего не делает — слова про
        // покачивание не нужны (S151).

        /// <summary>Подсказка главного меню (словарь specs/player/trial-labels.md): совпадает
        /// с подсказкой паузы, но по словарю это отдельная строка словаря.</summary>
        internal static readonly string GestureHintMenu = GestureHintPause;

        /// <summary>Шапка (S142): «‹ Назад», заголовок, голос, звук обучения, плашка профиля,
        /// кнопка отладки. Высоту ведёт рамка (0,154 H, T110y1).</summary>
        private readonly Grid header = new Grid();

        /// <summary>Строка состояния (подсказки окна, «Считалка»).</summary>
        private readonly TextBlock statusHint = GameStyle.MakeText(string.Empty, 15, GameStyle.Solid(GameStyle.DimColor));

        /// <summary>Экран быстрой проверки сцены (specs/player/trial-scene.md, S114, T109s;
        /// сетка жестов T109t4): макет телевизора 16:9 на колонках 1-4 от ряда 1 до ряда 2,
        /// тексты и «Позже» в колонке 5; шапка общая.</summary>
        private readonly Grid sceneCheckScreen = new Grid { Visibility = Visibility.Collapsed };

        /// <summary>Счётчик точек быстрой проверки: «1 из 3»; вне проверки пусто.</summary>
        private TextBlock sceneCheckCounter = new TextBlock();

        /// <summary>Строка результата быстрой проверки: средняя ошибка и вердикт.</summary>
        private TextBlock sceneCheckResult = new TextBlock();

        /// <summary>Подсказка «Покажите рукой на точки и держите, пока не заполнится кольцо»
        /// в колонке 5 ряда 1 (T109t4; полный текст — T110s3).</summary>
        private TextBlock sceneCheckHint = new TextBlock();

        /// <summary>Макет экрана телевизора 16:9 с подсвеченной точкой (S114, T109s): наибольший
        /// прямоугольник 16:9 области колонок 1-4 от ряда 1 до ряда 2 (T109t4).</summary>
        private Canvas sceneCheckView = new Canvas();

        /// <summary>Рамка макета проверки: акцентная линия 2 пикселя, чтобы макет читался на
        /// тёмном фоне (T109t4).</summary>
        private Border sceneCheckFrame = new Border();

        /// <summary>Область макета проверки: колонки 1-4 от ряда 1 до ряда 2; размер макета
        /// ведёт UpdateSceneCheckMockSize.</summary>
        private Grid sceneCheckViewHost = new Grid();

        /// <summary>Подсвеченная точка на макете экрана: круг 24 пикселя акцентного цвета (S114).</summary>
        private Ellipse sceneCheckPoint = new Ellipse();

        /// <summary>Подсвеченная точка в долях макета (S114): запоминается, чтобы пересчитать
        /// позицию при смене размера макета (T109t4).</summary>
        private double sceneCheckPointU = 0.5;

        private double sceneCheckPointV = 0.5;

        /// <summary>Кнопка «Позже» колонки 5 ряда 2 (S114): размером в ячейку, цель жеста.</summary>
        private Button? sceneCheckLaterButton;

        /// <summary>Кнопка «Настроить сцену» колонки 4 ряда 2 в состоянии «экрана сцены нет»
        /// (S114, T110b): размером в ячейку, цель жеста; вне этого состояния null.</summary>
        private Button? sceneCheckSetupButton;

        /// <summary>Экран проверки в состоянии «экрана сцены нет» (S114, T110b): истина —
        /// предложение «Настроить сцену»/«Позже» с ответом головой; ложь — проверка точками.</summary>
        private bool sceneCheckNoScreen;

        /// <summary>Экран проверки в состоянии «ошибка выше допуска» (S114, T110s3): истина —
        /// те же кнопки «Настроить сцену»/«Позже» и ответ головой, что без экрана; тексты
        /// подсказки, счётчика и результата проверки остаются.</summary>
        private bool sceneCheckOverTolerance;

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

        /// <summary>Заполнение кольца удержания проверки (S114, T110s3): дуга растёт с
        /// накоплением, наружный диаметр 48 пикселей; геометрию строит ApplySceneCheckRing.</summary>
        private readonly Path sceneCheckRing = new Path
        {
            StrokeThickness = 6,
            Visibility = Visibility.Hidden,
        };

        /// <summary>Доля заполнения кольца удержания из последнего SetSceneCheckHold, 0..1 (S114, T110s3).</summary>
        private double sceneCheckRingProgress;

        /// <summary>Таблица «Параметров сцены» (specs/player/trial-scene.md, S117, T109t1):
        /// в ряду 1 двумя блоками по семь строк (T109t4), целей жеста в таблице нет.</summary>
        private readonly Grid sceneParamsTable = new Grid { Visibility = Visibility.Collapsed };

        /// <summary>Сцена из последнего SetScene (S110, T109t1): значения таблицы; её ведёт окно.</summary>
        private SceneSettings sceneData = SceneSettings.Empty;

        /// <summary>Ступени диагонали ряда 2 (S117, T109t1). Бриф ведущего проекта называет пять
        /// ступеней 43/50/55/65/75 в четырёх колонках и «Сохранить» в пятой: шесть целей ряда не
        /// помещаются (зоны 0,25 H с зазором 0,10 H — Fits ложь), поэтому ступеней четыре, «75»
        /// отложено до решения ведущего проекта (расхождение — в отчёте T109t1).</summary>
        private static readonly double[] DiagonalSteps = { 43, 50, 55, 65 };

        /// <summary>Кнопки ступеней диагонали показанного экрана; перестраивает RebuildSceneParams.</summary>
        private readonly List<Button> diagonalButtons = new List<Button>();

        /// <summary>Подписи ступеней диагонали показанного экрана («43», «50», …) — для проверок регрессии.</summary>
        private readonly List<string> diagonalButtonTitles = new List<string>();

        /// <summary>Подпись подсвеченной ступени из последнего RebuildSceneParams; нет — null.</summary>
        private string? selectedDiagonalButtonTitle;

        /// <summary>Выбранная ступень диагонали в дюймах; до выбора — null: «Сохранить» ничего не пишет.</summary>
        private double? selectedDiagonal;

        /// <summary>Кнопка «Сохранить» ряда 2 (S117, T109t1); экрана нет — null.</summary>
        private Button? sceneParamsSaveButton;

        /// <summary>Кнопка «Готов» шага итога (S126, T110ac); другой шаг или экран — null.</summary>
        private Button? sceneSetupDoneButton;

        /// <summary>Удержание, поданное окном через SetTuning (specs/player/trial-settings.md,
        /// T110ae2); текст значения строит RebuildSettings.</summary>
        private double holdSec = TuningSettings.DefaultHoldSec;

        /// <summary>Кнопки «−» и «+» полосы экрана настроек (S2, T110ae3); другого экрана — null
        /// (сбрасываются в Show, замечание критика T110ac, пункт 6).</summary>
        private Button? settingsMinusButton;
        private Button? settingsPlusButton;

        /// <summary>Текст значения удержания из последнего RebuildSettings (S2) — для проверок.</summary>
        private string settingsHoldValueText = string.Empty;

        /// <summary>Текст таблицы «Параметров сцены» из последнего RebuildSceneParams — для
        /// проверок регрессии; сцены нет — «Сцена не настроена».</summary>
        private string sceneParamsText = string.Empty;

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

        /// <summary>Пара «макет + колонка текста» полной настройки (S112, T109t4): в рамке с
        /// полосой стоит по центру поля содержания — пересаживает RebuildSceneSetup (T110y3b);
        /// на шаге показов скрыта (макет не рисуется, тексты в верхней полосе, S112).</summary>
        private StackPanel sceneSetupPair = new StackPanel();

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

        /// <summary>Номер подсвеченной точки шага показов из последнего SetSceneSetupPoint, 0..4 (S112, T110s2).</summary>
        private int sceneSetupPointIndex;

        /// <summary>Подсвеченная точка шага показов в долях игровой площади (S112, T110s2):
        /// запоминается для пересчёта при смене размера.</summary>
        private double sceneSetupPointU = 0.5;

        private double sceneSetupPointV = 0.5;

        /// <summary>Подсказка шага полной настройки (S112, T109t2); размер 0,03 высоты площади
        /// полужирным ведёт UpdateSceneSetupMetrics (T109t4); текст ведёт окно.</summary>
        private readonly TextBlock sceneSetupHint = GameStyle.MakeText(string.Empty, 15, GameStyle.Solid(GameStyle.TextColor));

        /// <summary>Счётчик точек полной настройки («Точка 2 из 5», S112, T110s2); размер 0,023
        /// высоты площади ведёт UpdateSceneSetupMetrics (T109t4); текст ведёт окно.</summary>
        private readonly TextBlock sceneSetupCounter = GameStyle.MakeText(string.Empty, 15, GameStyle.Solid(GameStyle.DimColor));

        /// <summary>Строка прохода («Круг N из 2 · место», S113, T110s2); размер 0,023 высоты площади;
        /// текст ведёт окно.</summary>
        private readonly TextBlock sceneSetupPassLine = GameStyle.MakeText(string.Empty, 15, GameStyle.Solid(GameStyle.DimColor));

        /// <summary>Строка результата полной настройки акцентом («Принято», «Сцена настроена»,
        /// «Точность низка (N см)», S112, S113, T109t2); размер 0,026 высоты площади (T109t4);
        /// текст ведёт окно.</summary>
        private readonly TextBlock sceneSetupResult = GameStyle.MakeText(string.Empty, 16, GameStyle.Solid(GameStyle.AccentColor), semiBold: true);

        /// <summary>Подпись «Точка N из 5» шага показов (S112, T110s2): раздельная строка
        /// верхней полосы под подсказкой, шрифт 0,023 высоты площади; текст ведёт окно через
        /// SetSceneSetupStatus — на шаге показов она не занимает строку подсказки (T110y3b).</summary>
        private readonly TextBlock sceneSetupPointLine = GameStyle.MakeText(string.Empty, 15, GameStyle.Solid(GameStyle.DimColor));

        private string sceneSetupPointLineText = string.Empty;

        /// <summary>Верхняя полоса шага показов (S112, T110s2; правка первого контура T110s2,
        /// T110y3b): подсказка, подписи «Точка N из 5» и «Круг N из 2 · место» и результат стоят
        /// колонкой в верхних 0,12 высоты площади — ниже шапки, на плашки, заголовок и кружки
        /// не наезжают; тексты переносит SetSceneSetupStep.</summary>
        private readonly StackPanel sceneSetupTopStrip = new StackPanel
        {
            IsHitTestVisible = false,
            Visibility = Visibility.Hidden,
        };

        /// <summary>Доля заполнения кольца удержания из последнего SetSceneSetupHold, 0..1 (S112, T110s2).</summary>
        private double sceneSetupRingProgress;

        /// <summary>Доля ширины и высоты игровой площади: кружки точек и полоса текстов
        /// стоят от неё, как курсор жеста (S112, T110s2); ведёт UpdateSceneSetupMetrics.</summary>
        private double sceneSetupAreaWidth;

        private double sceneSetupAreaHeight;

        /// <summary>Шаг полной настройки из последнего SetSceneSetupStep; ряд 2 строит RebuildSceneSetup.</summary>
        private SceneSetupStep sceneSetupStep = SceneSetupStep.Diagonal;

        /// <summary>Выбранная ступень диагонали полной настройки в дюймах; до выбора — ступень
        /// текущей диагонали сцены или 65 (S112, T109t2).</summary>
        private double? selectedSetupDiagonal;

        /// <summary>Ступени диагонали кнопок полосы шага Diagonal в порядке кнопок (T111f2c3):
        /// запоминаются при создании в RebuildSceneSetup, подсветка сравнивает значения;
        /// «Дальше ›» стоит после ступеней и своей ступени не имеет.</summary>
        private readonly List<double> setupDiagonalSteps = new List<double>();

        /// <summary>Текст подсказки, счётчика, строки прохода и результата полной настройки — для проверок регрессии.</summary>
        private string sceneSetupHintText = string.Empty;

        private string sceneSetupCounterText = string.Empty;

        private string sceneSetupPassLineText = string.Empty;

        private string sceneSetupResultText = string.Empty;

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

        /// <summary>Тексты заголовка и второй строки шага места — для проверок регрессии (S128, T110af3a).</summary>
        private string sceneSetupPlaceTitleText = string.Empty;

        private string sceneSetupPlaceRemainingText = string.Empty;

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

        /// <summary>Экран 3D сцены (S118, T109t2): аксонометрия комнаты на SceneCanvas в строках
        /// 2-4, целей нет, кроме шапки; подпись «Сцена не настроена» без экрана в сцене.</summary>
        private readonly Grid scene3dScreen = new Grid { Visibility = Visibility.Collapsed };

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

        /// <summary>Шрифт таблицы «Параметров сцены» (T109t4): 0,023 высоты площади.</summary>
        private double sceneParamsFontPx = 14.0;

        /// <summary>Шрифт «Сцена не настроена» на параметрах сцены (T109t4): 0,028 высоты площади.</summary>
        private double sceneParamsEmptyPx = 20.0;

        /// <summary>Текст «Сцена не настроена» на параметрах сцены; обновляет шрифт
        /// UpdateGridMetrics (T109t4); экрана нет — null.</summary>
        private TextBlock? sceneParamsEmptyText;

        /// <summary>Заголовок неоткрытой более заглушки (панель убрана, T110y3c); держат
        /// хлебные крошки значения Stub.</summary>
        private string stubTitle = string.Empty;

        /// <summary>«‹ Назад» шапки (S142): плашка с текстом уровня; на входе и в главном меню скрыта.</summary>
        private readonly Button backButton = MakePlateButton();

        /// <summary>Экран карточки записи (S145, T109lc): цели стоят рядами содержания,
        /// сведения читает строка состояния; отдельной панели больше нет.</summary>

        /// <summary>Экран входа (S58, S63, T72a): слева сцена с призраком-руководителем, справа блок состояния;
        /// занимает всё окно, шапки на входе нет.</summary>
        private readonly Grid loginScreen = new Grid { Visibility = Visibility.Collapsed };

        /// <summary>Экран «Мерки» (S147, T109ld): таблица мерок выбранного игрока, целей нет,
        /// кроме шапки; содержимое перестраивает RebuildMeasures.</summary>
        private readonly Grid measuresScreen = new Grid { Visibility = Visibility.Collapsed };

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

        /// <summary>Стилей на странице экрана «Стиль» (S143, редакция 3): пять в полосе,
        /// четыре страницы (5, 5, 5, 4).</summary>
        private const int StylesPerPage = 5;

        /// <summary>Показанная страница стилей с нуля (S143): входу на экран открывает первую.</summary>
        private int stylesPage;

        /// <summary>Показанная страница карточек записей с нуля (S144, T98): входу на экран,
        /// смене стиля и класса открывает первую страницу.</summary>
        private int recordsPage;

        /// <summary>Заголовки карточек показанной страницы в порядке показа (S144; T98, пункт 10).</summary>
        private readonly List<string> cardTitles = new List<string>();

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

        /// <summary>Экран, с которого открыты профили: «Назад» возвращает на него (S67, T72a).</summary>
        public PreGameScreen ProfileReturnScreen { get; private set; } = PreGameScreen.Records;

        /// <summary>Запись из последнего SetRecord; нет — карточка пуста (S65, T69).</summary>
        private RecordEntry? currentRecord;

        /// <summary>Исполнения связки из последнего SetTakes (T95, раздел 7); пусто — ряда нет.</summary>
        private IReadOnlyList<RecordEntry> takes = new List<RecordEntry>();

        /// <summary>Текущее исполнение из последнего SetTakes: подсветка ряда (T95, раздел 7).</summary>
        private RecordEntry? takeCurrent;

        /// <summary>Скорость из последнего SetSpeed; вне ступеней — null, ни одна кнопка не подсвечена (S92, T93).</summary>
        private double? shownSpeed;

        /// <summary>Хранилище профилей из последнего SetProfiles (S67, T71).</summary>
        private ProfileStoreState profileState = ProfileStoreState.Empty;

        /// <summary>Выбранный игрок экранов профилей; хранится, пока такой профиль есть (S67, T71).</summary>
        private string? selectedProfileId;

        /// <summary>Профиль в режиме правки; null — создаётся новый профиль (S67, T71).</summary>
        private string? editingProfileId;

        /// <summary>Профиль, для которого открыто подтверждение удаления (S67, T71).</summary>
        private string? deleteProfileId;

        /// <summary>Имя в поле правки: переживает перестроение экрана при выборе цвета (S67, T71).</summary>
        private string editorName = string.Empty;

        /// <summary>Цвет в правке: индекс палитры ProfilePalette (S67, T71).</summary>
        private int editorColorIndex;

        /// <summary>Сенсор запущен из последнего SetSensor: доступна кнопка «Перезаписать мерки» (S67, T71).</summary>
        private bool sensorRunning;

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

        /// <summary>Сцены входа (S122, T110g): холст панели «Эталон» и холст панели «Вы», оба одним
        /// статичным видом; в панели «Вы» эталон невидим (ReferenceOpacity 0) и задаёт камеру.</summary>
        private readonly GhostCanvas loginLeaderScene;

        private readonly GhostCanvas loginUserScene;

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

        /// <summary>Ключ состояния ряда кнопок входа (T110z4): ряд перестраивается только при смене
        /// состояния, иначе кнопка под мышью заменяется новой между нажатием и отпусканием и клик
        /// не завершается. Show сбрасывает ключ при показе экрана входа.</summary>
        private string? loginButtonsKey;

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

        /// <summary>Спокойный текст «Встаньте перед сенсором» поверх холста панели «Вы» (S122, T110g):
        /// виден, только когда кадра игрока нет; строится в BuildLoginUserSceneHost.</summary>
        private TextBlock loginStandText = null!;

        /// <summary>Руководитель последнего SetRitualScene (S122, T110g): после смены ширины панелей
        /// статичный вид переигрывается, если руководитель уже подан.</summary>
        private CanonicalFrame? ritualLeader;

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

        /// <summary>Вопрос «Играем вдвоём?» на одиночном входе (trial-duel-change, T110z1): в кадре
        /// двое и больше, счёт одного не окончен; вход вдвоём только после явного «да». В режиме
        /// перезаписи мерок и в режиме вдвоём вопрос не рисуется.</summary>
        private bool loginDuoConfirmOffer;

        /// <summary>«Да, вдвоём» вопроса — постоянная кнопка: ряд входа перестраивается каждым
        /// тиком ритуала, клик ведёт событие один раз (trial-duel-change, T110z1).</summary>
        private readonly Button duoConfirmButton;

        /// <summary>«Нет, один» вопроса — постоянная кнопка, как duoConfirmButton (trial-duel-change, T110z1).</summary>
        private readonly Button duoDeclineButton;

        /// <summary>Карточка создания профиля открыта для места входа вдвоём (trial-duel, раздел 4,
        /// T107c3): «Отмена» карточки ведёт на вход вдвоём, экран возврата решает окно.</summary>
        private bool loginDuoCreateMode;

        // Переключатель числа игроков на карточке записи (specs/player/trial-duel.md, раздел 4, T107c;
        // S145, T109lc): цели «Один» и «Вдвоём» ряда 2; видны только при duo (содержание
        // trial-duel остаётся в силе), выбор действуют на запуск попытки.
        private bool duoCardOn;

        private int playersCountShown = 2;

        private Button? playersOneButton;

        private Button? playersTwoButton;

        // Карточка записи (S145, T109lc): ряд 1 — четыре ступени скорости и «Ракурс ›»; ряд 2 —
        // исполнения «‹»/«›» (больше одного исполнения); сведения читает строка состояния.
        // Ступень хранится рядом с кнопкой (T111f2c3, «текст подписи — не идентификатор»):
        // подсветка ступени идёт по значению, запомненному при создании кнопки.
        private readonly List<(Button Button, double Step)> recordSpeedButtons = new List<(Button Button, double Step)>();

        private Button? cameraCardButton;

        private Button? takePrevButton;

        private Button? takeNextButton;

        /// <summary>Экран «Ракурс» (S146, T109lc): кнопки положений; ключ — номер положения 1-9.</summary>
        private readonly Dictionary<int, Button> cameraButtons = new Dictionary<int, Button>();

        /// <summary>Число ракурсов эталона из последнего SetViewsState (S130, T109zc): 1 или 2.</summary>
        private int shownViewCount = 1;

        /// <summary>Второй ракурс из последнего SetViewsState (S132, T109zc): код камеры «c01»..«c09».</summary>
        private string shownSecondCamera = "c03";

        /// <summary>Показан ряд второго ракурса на экране «Ракурс» (S146, T109zc2): положения
        /// второго вида и кнопка «Основной ›»; открывают «Второй ›» экрана «Ракурсы эталона»,
        /// закрывают «Основной ›» и «‹ Назад» (ведёт в основной ряд).</summary>
        private bool secondRowOpen;

        /// <summary>Страница экрана «Ракурс» (редакция 3, S146, T110y2): положения страницами
        /// по пять в полосе; первая при входе (Show).</summary>
        private int cameraPage;

        /// <summary>Ряд целей над карточкой записи (S145, T110y2): кнопки «Один», «Вдвоём»,
        /// «‹»/«›» исполнений; слоты StripMath.Row(5), высота кнопки 0,164 H, по центру ряда
        /// карточек; геометрию ведёт UpdateContentRowGeometry.</summary>
        private readonly List<Button> contentRowButtons = new List<Button>();

        /// <summary>Элементы ряда содержания в порядке слотов (кнопки, подпись-не-цель,
        /// пустые слоты — null); пересборка геометрии при смене размера окна.</summary>
        private readonly List<FrameworkElement?> contentRowElements = new List<FrameworkElement?>();

        /// <summary>Элементы ряда содержания из последнего SetContentRow: пересборка геометрии
        /// при смене размера окна.</summary>
        private BandItem[] contentRowItems = Array.Empty<BandItem>();

        /// <summary>Подпись «Исполнение N из M» ряда карточки записи (S145): не цель жеста.</summary>
        private TextBlock? contentRowLabel;

        /// <summary>Карточки ряда содержания (T110y3a): «Записи», «История», «Что потренировать»;
        /// слоты StripMath.Row(5, W, H, cardsRowPaged); пересборка геометрии при смене размера
        /// окна ведёт UpdateCardsRowGeometry.</summary>
        private readonly List<FrameworkElement> cardsRowElements = new List<FrameworkElement>();

        /// <summary>Листается ли ряд карточек из последнего PlaceCardsRow (T110y3a): страницы
        /// по пять, поля 0,113 H под индикатор; одной странице хватает 0,062 H.</summary>
        private bool cardsRowPaged;

        /// <summary>Карточка записи в поле содержания (S145, T110y2): название, сложность,
        /// число камер, исполнение и ракурс; строит BuildRecordCard.</summary>
        private Border? recordCard;

        /// <summary>Карточка игрока «Профиля» в поле содержания (S147, T110y2): строит
        /// BuildProfileCard.</summary>
        private Border? profileCard;

        /// <summary>Кнопка «Основной ›» (S146, T109zc2): пятая колонка ряда 2 в ряду второго ракурса,
        /// возврат в основной ряд.</summary>
        private Button? cameraMainButton;

        /// <summary>Кнопка «Ракурсы ›» (S146, T109zc2): пятая колонка ряда 2 основного ряда,
        /// открывает экран «Ракурсы эталона».</summary>
        private Button? cameraViewsButton;

        /// <summary>Доступные положения ракурса из последнего SetCameraPositions (S146, T109lc):
        /// с видео только положения с файлом; без списка — все девять.</summary>
        private IReadOnlyList<int> cameraPositions = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 };

        /// <summary>Текст строки состояния карточки записи или экрана «Ракурс» (S145, S146, T109lc):
        /// название, сложность по показателям, исполнение и ракурс; для проверок регрессии.</summary>
        private string recordStatusText = string.Empty;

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

        /// <summary>«Посмотреть» на экране предложения показа (S106, trial-dance-flow.md, T109o2).</summary>
        public event Action? PreviewWatchSelected;

        /// <summary>«Сразу танцевать» на экране предложения показа (S106, trial-dance-flow.md, T109o2).</summary>
        public event Action? PreviewDanceSelected;

        /// <summary>«Танцевать» на экране «Показ закончен»: попытка через ожидание начальной позы
        /// (S106, trial-dance-flow.md, T109o2).</summary>
        public event Action? PreviewDoneDanceSelected;

        /// <summary>«К трекам» на экране «Показ закончен»: в главное меню (S106, T109o2).</summary>
        public event Action? PreviewDoneLibrarySelected;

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

        /// <summary>«Да, вдвоём» на вопросе входа (trial-duel-change, T110z1, S1): явное «да» —
        /// вход вдвоём начинается с начала счёта; ведёт окно.</summary>
        public event Action? DuoConfirmRequested;

        /// <summary>«Нет, один» на вопросе входа (trial-duel-change, T110z1, S13): вопрос
        /// закрывается, вход остаётся одиночным; отказ запоминает окно.</summary>
        public event Action? DuoDeclineRequested;

        /// <summary>Ответ голосом без места на входе вдвоём (T110aa, S23): истина — «да»,
        /// ложь — «нет»; голос не знает, кто сказал, адресата и однозначность решает окно
        /// (DuoLoginAnswers.Decide).</summary>
        public event Action<bool>? DuoAnswerRequested;

        /// <summary>Кнопка переключателя игроков на карточке записи (trial-duel, раздел 4, T107c): 1 или 2.</summary>
        public event Action<int>? PlayersCountSelected;

        /// <summary>Выбор положения на экране «Ракурс» (S146, T109lc): номер положения 1-9;
        /// выбор запоминает окно, экран закрывает панель сама.</summary>
        public event Action<int>? ViewCameraSelected;

        /// <summary>Сегмент «1»/«2» строки «Ракурсы эталона» (S130, S134, T109zc): число ракурсов
        /// 1 или 2; сохранение в хранилище делает окно.</summary>
        public event Action<int>? ViewsCountSelected;

        /// <summary>Положение в ряду второго ракурса (S132, S134, T109zc): номер положения 1-9 второго
        /// ракурса; сохранение и подмену источника второго вида делает окно, экран не закрывается.</summary>
        public event Action<int>? SecondViewSelected;

        /// <summary>Панель наставника экрана обучения (S80-S82, T78; раскладка trial-layout-gesture,
        /// «Обучение», T109ze): стоит в корневой сетке слева (колонки 1-2, от ряда 1 до ряда 2),
        /// цели жеста не даёт; сцену 420x520 масштабирует в панель целиком.</summary>
        private readonly Border tutorialMentorPanel = new Border { Visibility = Visibility.Collapsed };

        /// <summary>Масштаб сцены наставника в панели обучения (T109ze): сцена остаётся 420x520,
        /// целым масштабом вписывается в панель, чтобы курсор и поза не расходились.</summary>
        private readonly ScaleTransform tutorialStageScale = new ScaleTransform();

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

        /// <summary>План шагов обучения (S157, T157): подаёт фича методом ShowTutorialPlan —
        /// вид план не считает, состояние фичи виду не принадлежит (принципы спеки). По
        /// умолчанию — полный план (все способы включены, как до чтения настройки): снимки
        /// обучения (ApplyTutorialShot) показывают шаг без фичи. Позиция шага и число точек —
        /// из этого списка (RebuildTutorialPanel); прежний фиксированный TutorialOrder
        /// удалён (S157).</summary>
        private IReadOnlyList<TutorialStep> tutorialPlan = GestureLeader.TutorialPlan(ConfirmMethods.All);

        private readonly TextBlock tutorialTitle = GameStyle.MakeText(string.Empty, 28, GameStyle.Solid(GameStyle.TextColor), semiBold: true);

        private readonly TextBlock tutorialCaption = GameStyle.MakeText(string.Empty, 18, GameStyle.Solid(GameStyle.TextColor));

        /// <summary>Колонка текста шага обучения (раскладка «Обучение», T109ze): заголовок,
        /// подсказка и точки шагов в колонках 3-5 ряда 1; в ряды сетки ставит RebuildTutorial.</summary>
        private readonly StackPanel tutorialInfoPanel = new StackPanel { VerticalAlignment = VerticalAlignment.Center };

        /// <summary>Точки шагов (S80; S157, T157 — по плану): пройденные, текущая, будущие;
        /// число точек — числу шагов плана (BuildTutorialDots).</summary>
        private readonly List<Ellipse> tutorialDots = new List<Ellipse>();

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

        /// <summary>«Позже» на быстрой проверке сцены (specs/player/trial-scene.md, S114, T109s):
        /// пропуск проверки без записи результата.</summary>
        public event Action? SceneCheckSkipped;

        /// <summary>Кнопка «Параметры сцены» главного меню (S116, T109t1): окно подаёт свежую
        /// сцену (SetScene) и открывает экран.</summary>
        public event Action? SceneParamsRequested;

        /// <summary>«Сохранить» на параметрах сцены (S117, T109t1): окно пишет выбранную ступень
        /// (SelectedDiagonalStep) в хранилище сцены и возвращает сцену через SetScene.</summary>
        public event Action? SceneParamsSaveRequested;

        /// <summary>Кнопка «Настройка сцены» главного меню (S116, T109t2): окно открывает
        /// полную настройку с шага диагонали.</summary>
        public event Action? SceneSetupRequested;

        /// <summary>Кнопка «3D сцена» главного меню (S116, T109t2): окно показывает сцену
        /// (SetScene) и открывает аксонометрию.</summary>
        public event Action? Scene3dRequested;

        /// <summary>Кнопка «Настройки» главного меню (specs/player/trial-settings.md, S2, T110ae2):
        /// окно открывает экран настроек.</summary>
        public event Action? SettingsRequested;

        /// <summary>Кнопки «−» и «+» экрана настроек (S2, T110ae2): «−» даёт −1, «+» даёт +1;
        /// границы решает окно.</summary>
        public event Action<int>? SettingsHoldStepRequested;

        /// <summary>«Дальше ›» шага диагонали полной настройки (S112, T109t2): диагональ —
        /// SelectedSetupDiagonalStep.</summary>
        public event Action? SceneSetupNext;

        /// <summary>«Готов» шага готовности полной настройки (S112, T109t2): игрок встал в край
        /// зоны сенсора; сторона — по текущему шагу окна.</summary>
        public event Action? SceneSetupReady;

        /// <summary>«Повторить показ» после неудачи решателя (S112, T109t2).</summary>
        public event Action? SceneSetupRetry;

        /// <summary>«Повторить настройку» при низкой точности проверки (S113, T109t2).</summary>
        public event Action? SceneSetupRestart;

        /// <summary>«Сохранить как есть» при низкой точности проверки (S113, T109t2): окно пишет
        /// решённый экран без результата проверки.</summary>
        public event Action? SceneSetupKeep;

        /// <summary>«Готов» шага итога полной настройки (S126, T110ac): кивок, голос и кнопка
        /// ведут в главное меню — решает окно, пока шаг Done.</summary>
        public event Action? SceneSetupFinishRequested;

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

        /// <summary>Подсказка предложения без экрана в строке состояния (specs/player/trial-labels.md,
        /// «Ответ головой…», S121, T110b).</summary>
        internal const string SceneCheckNoScreenHint = "Кивните: настроить. Покачайте головой: позже";

        /// <summary>Подсказка проверки точками (specs/player/trial-labels.md, «Экраны сцены»,
        /// «Проверка сцены», T110s3): та же надпись в колонке 5 ряда 1.</summary>
        internal const string SceneCheckHoldHint = "Покажите рукой на точки и держите, пока не заполнится кольцо";

        /// <summary>Подсказка «Параметров сцены» без сцены в строке состояния (S121, T110b).</summary>
        internal const string SceneParamsEmptyHint = "Кивните: настроить сцену";

        /// <summary>Кнопка полосы по надписи из последнего SetBand; нет — null (T110y3b):
        /// свойства кнопок экранов сцены для проверок регрессии.</summary>
        private Button? FindBandButton(string title)
        {
            for (var i = 0; i < bandButtons.Count && i < bandTitles.Count; i++)
            {
                if (bandTitles[i] == title)
                {
                    return bandButtons[i];
                }
            }

            return null;
        }

        /// <summary>Текст строки подсказки внизу рамки (T110y3f): то, что видно игроку после
        /// подстановки подсказки жестов; для безоконных проверок шагов полной настройки.</summary>
        internal string StatusLineText => statusHint.Text;

        public PreGameChrome()
        {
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
            Grid.SetRow(contentPanel, 0);
            root.Children.Add(contentPanel);
            Grid.SetRow(bandPanel, 3);
            root.Children.Add(bandPanel);
            Grid.SetRow(pageIndicator.Canvas, 3);
            root.Children.Add(pageIndicator.Canvas);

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

            // кнопки вопроса «Играем вдвоём?» (trial-duel-change, T110z1): постоянные, как кнопки
            // мест; клики ведут события один раз, ряд входа перестраивается каждым тиком ритуала
            duoConfirmButton = GameStyle.MakePrimaryButton("Да, вдвоём", 200);
            duoConfirmButton.Margin = new Thickness(0, 0, 12, 0);
            duoConfirmButton.Click += (s, e) => DuoConfirmRequested?.Invoke();
            duoDeclineButton = GameStyle.MakeSecondaryButton("Нет, один", 200);
            duoDeclineButton.Margin = new Thickness(0, 0, 12, 0);
            duoDeclineButton.Click += (s, e) => DuoDeclineRequested?.Invoke();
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
            var skip = MakeTargetButton("Пропустить");
            skip.Click += (s, e) => TutorialSkipRequested?.Invoke();
            tutorialSkipButton = skip;
            var practice = MakeTargetButton("Нажмите жестом");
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

        /// <summary>Высота площади для строителей содержания (T110y2): до первой разметки окна
        /// ActualHeight равен нулю — берётся высота окна по умолчанию 780 («Считалка»); шрифты
        /// карточек пересчитывает перестройка экрана.</summary>
        private double LayoutHeight => root.ActualHeight > 0 ? root.ActualHeight : 780.0;

        /// <summary>Надписи кнопок полосы в порядке (T110y1); полосы нет — пусто.</summary>
        public IReadOnlyList<string> BandTitles => bandTitles;

        /// <summary>Число кнопок полосы (T110y1).</summary>
        public int BandCount => bandTitles.Count;

        /// <summary>Индикатор листания показан (T110y1, S149): есть стрелка вперёд или назад.</summary>
        public bool PageIndicatorVisible => pageIndicator.IsVisible;

        /// <summary>Кольца индикатора листания — для безоконных проверок раскладки (T110y1b):
        /// размеры и позицию ведёт PageIndicator.Layout.</summary>
        internal FrameworkElement PageRingForwardElement => pageIndicator.RingForwardElement;

        internal FrameworkElement PageRingBackwardElement => pageIndicator.RingBackwardElement;

        /// <summary>Поле содержания новой рамки (T110y1): панель, в которую экран кладёт превью,
        /// карточки и таблицы; в прежней рамке скрыта.</summary>
        public Panel ContentPanel => contentPanel;

        /// <summary>
        /// Переключает признак рамки с полосой (T110y1, «Считалка» редакции 3): истина на
        /// экранах с жестами, ложь на входе (S142). Строки 733/33/8/164/62 строит конструктор —
        /// прежней сетки «ряд 1 / ряд 2» больше нет (T110y3c); при уходе с рамки содержание
        /// и полоса чистятся, строка подсказки сбрасывается.
        /// </summary>
        private void UseBandFrame(bool on)
        {
            if (bandFrame == on)
            {
                return;
            }

            bandFrame = on;
            if (!on)
            {
                // экран без рамки (вход): содержание и полоса чистятся, чтобы не просвечивали
                // сквозь панель входа; строка подсказки пустая, как раньше (T110y1b)
                contentPanel.Children.Clear();
                contentPanel.Visibility = Visibility.Collapsed;
                bandItems = Array.Empty<BandItem>();
                bandTitles.Clear();
                bandButtons.Clear();
                contentRowElements.Clear();
                contentRowButtons.Clear();
                contentRowLabel = null;
                cardsRowElements.Clear();
                bandPanel.Children.Clear();
                bandPanel.Visibility = Visibility.Collapsed;
                SetPageIndicator(false, false, 0.0, 0.0);
                SetStatusLine(string.Empty);
            }

            ApplyBandFrameMetrics();
        }

        /// <summary>Точные размеры новой рамки от игровой площади (T110y1): строки 0,733/0,033/
        /// 0,008/0,164/0,062 H (пустая полоса — строка 3 свёрнута, поле содержания до строки
        /// подсказки), шапка 0,154 H, поле содержания 0,579 H под ней, шрифт подсказки 0,023 H,
        /// геометрия кнопок полосы и индикатора листания.</summary>
        private void ApplyBandFrameMetrics()
        {
            if (!bandFrame)
            {
                return;
            }

            var area = FrameAreaSize(); // от площади: ActualHeight корня может остаться прежним (T110y3d)
            var height = area.Height;
            var width = area.Width;
            var hasBand = bandTitles.Count > 0;
            if (height <= 0 || width <= 0)
            {
                return; // окно ещё не разметлено: остаются звёздные строки
            }

            var rows = new[] { 0.733, 0.033, 0.008, hasBand ? 0.164 : 0.0, 0.062 };
            for (var i = 0; i < rows.Length && i < root.RowDefinitions.Count; i++)
            {
                root.RowDefinitions[i].Height = new GridLength(rows[i] * height);
            }

            header.Height = 0.154 * height;
            statusHint.FontSize = 0.023 * height;
            contentPanel.Visibility = Visibility.Visible;
            bandPanel.Visibility = hasBand ? Visibility.Visible : Visibility.Collapsed;
            if (hasBand)
            {
                contentPanel.Height = 0.579 * height; // 0,154-0,733 H
                contentPanel.VerticalAlignment = VerticalAlignment.Bottom;
            }
            else
            {
                contentPanel.Height = double.NaN; // полосы нет: содержание до строки подсказки
                contentPanel.VerticalAlignment = VerticalAlignment.Stretch;
            }

            UpdateBandButtonsGeometry(width, height);
            UpdateContentRowGeometry(); // ряд целей над карточкой записи (S145, T110y2)
            UpdateCardsRowGeometry(); // ряд карточек «Записей», «Истории», «Что потренировать» (T110y3a)
            UpdateRecordCardGeometry(); // карточка записи: верх 0,518 H от фактического верха поля (T110y3f)
            ApplyPageIndicatorGeometry(width, height);
        }

        /// <summary>
        /// Полоса кнопок (T110y1, контракт «Окно»): слоты по StripMath.Slots(count, W, H, paged),
        /// кнопки вид вида MakeTargetButton; пустая надпись кнопку не создаёт, целей-кнопок полоса
        /// помечает Tag «band-target», прочие — «no-gesture». Полоса без кнопок не рисуется.
        /// </summary>
        private void SetBand(bool paged, params BandItem[] items)
        {
            bandPaged = paged;
            bandItems = items ?? Array.Empty<BandItem>();
            bandTitles.Clear();
            bandButtons.Clear();
            bandPanel.Children.Clear();
            var visible = new List<BandItem>();
            foreach (var item in bandItems)
            {
                // кнопка без надписи строится, если у неё своё содержимое (пятна «Цвета»,
                // S147, T110y2); пустая надпись без содержимого слот не занимает
                if (!string.IsNullOrEmpty(item.Text) || item.View != null)
                {
                    visible.Add(item);
                }
            }

            if (visible.Count == 0)
            {
                bandPanel.Visibility = Visibility.Collapsed;
                ApplyBandFrameMetrics(); // строка 3 свёрнута, содержание растянуто
                return;
            }

            var width = root.ActualWidth;
            var height = root.ActualHeight;
            IReadOnlyList<Zone>? slots = width > 0 && height > 0
                ? StripMath.Slots(visible.Count, width, height, paged)
                : null;
            for (var i = 0; i < visible.Count; i++)
            {
                var item = visible[i];
                var slotWidth = slots != null ? slots[i].Width : StripMath.BandHeightFrac * Math.Max(1.0, height);
                var button = MakeBandButton(item.Text, slotWidth, StripMath.BandHeightFrac * Math.Max(1.0, height), item.View);
                button.Tag = item.IsTarget ? "band-target" : "no-gesture";
                var click = item.Click;
                if (click != null)
                {
                    button.Click += (s, e) => click();
                    Gesture.SetAction(button, click); // клик мышью и жест зовут одно действие (S74)
                }

                MarkTargetSelected(button, item.Selected);
                bandTitles.Add(item.Text);
                bandButtons.Add(button);
                bandPanel.Children.Add(button);
            }

            bandPanel.Visibility = Visibility.Visible;
            ApplyBandFrameMetrics(); // строка 3 развёрнута, содержание поджато, геометрия по слотам
        }

        /// <summary>Полоса из готовых кнопок (T110y3a, обучение): «Пропустить» и «Нажмите
        /// жестом» уже построены в конструкторе и держатся ссылками окна и проверками жестов,
        /// поэтому их нельзя пересоздавать, как делает SetBand; размещение тех же кнопок по
        /// слотам StripMath.Slots ведёт этот метод — та же полоса, без пересоздания.</summary>
        private void SetBandButtons(params Button[] buttons)
        {
            bandPaged = false;
            bandItems = Array.Empty<BandItem>();
            bandTitles.Clear();
            bandButtons.Clear();
            bandPanel.Children.Clear();
            var width = root.ActualWidth;
            var height = root.ActualHeight;
            IReadOnlyList<Zone>? slots = width > 0 && height > 0 && buttons.Length > 0
                ? StripMath.Slots(buttons.Length, width, height, false)
                : null;
            foreach (var button in buttons)
            {
                DetachFromParent(button); // ряд 2 прежней рамки, если был (правило перевоза)
                button.Tag = "band-target";
                button.Width = slots != null ? slots[bandButtons.Count].Width : StripMath.BandHeightFrac * Math.Max(1.0, height);
                button.Height = StripMath.BandHeightFrac * Math.Max(1.0, height);
                button.HorizontalAlignment = HorizontalAlignment.Left;
                button.VerticalAlignment = VerticalAlignment.Top;
                button.Margin = slots != null ? new Thickness(slots[bandButtons.Count].X, 0, 0, 0) : new Thickness(0);
                bandTitles.Add(button.Content is TextBlock label ? label.Text : string.Empty);
                bandButtons.Add(button);
                bandPanel.Children.Add(button);
            }

            bandPanel.Visibility = Visibility.Visible;
            ApplyBandFrameMetrics();
        }

        /// <summary>Ряд карточек в поле содержания (T110y3a, «Записи», «История», «Что
        /// потренировать»): слоты StripMath.Row(5, W, H, paged), верх ряда 0,295 H и высота
        /// 0,308 H по «Считалке»; paged — страницы по пять с листанием у края (поля 0,113 H
        /// под индикатор), одной странице хватает полей 0,062 H. Поле содержания стоит в
        /// строке 0: с полосой его верх 0,154 H, без полосы — 0, поэтому вертикальный отступ
        /// карточки в поле различается. Геометрию при смене размера ведёт
        /// UpdateCardsRowGeometry.</summary>
        private void PlaceCardsRow(IReadOnlyList<FrameworkElement> cards, bool paged)
        {
            foreach (var element in cardsRowElements)
            {
                if (element != null)
                {
                    contentPanel.Children.Remove(element);
                }
            }

            cardsRowElements.Clear();
            cardsRowPaged = paged;
            var width = root.ActualWidth;
            var height = LayoutHeight;
            // до первой разметки окна площадь нулевая: карточки создаются с запасной
            // геометрией, точные слоты ведёт UpdateCardsRowGeometry (T110y2)
            var slots = width > 0
                ? StripMath.Row(5, width, height, paged)
                : RepeatSlot(StripMath.BandHeightFrac * height);
            var topOffset = bandPanel.Visibility == Visibility.Visible ? 0.154 * height : 0.0;
            var rowHeight = StripMath.RowHeightFrac * height;
            for (var i = 0; i < cards.Count && i < slots.Count; i++)
            {
                var card = cards[i];
                DetachFromParent(card); // карточка прежнего экрана, если была (правило перевоза)
                card.Tag = "band-target"; // зона ряда — BuildStrip, как у полосы (T110y1)
                card.Width = slots[i].Width;
                card.Height = rowHeight;
                card.HorizontalAlignment = HorizontalAlignment.Left;
                card.VerticalAlignment = VerticalAlignment.Top;
                card.Margin = new Thickness(slots[i].X, StripMath.RowTopFrac * height - topOffset, 0, 0);
                contentPanel.Children.Add(card);
                cardsRowElements.Add(card);
            }
        }

        /// <summary>Геометрия ряда карточек при смене размера окна (T110y3a): те же карточки
        /// по слотам StripMath.Row(5, W, H, cardsRowPaged) заново. Зовёт
        /// ApplyBandFrameMetrics (через UpdateGridMetrics).</summary>
        private void UpdateCardsRowGeometry()
        {
            if (cardsRowElements.Count == 0)
            {
                return;
            }

            var width = root.ActualWidth;
            var height = LayoutHeight;
            if (width <= 0)
            {
                return;
            }

            var slots = StripMath.Row(5, width, height, cardsRowPaged);
            var rowHeight = StripMath.RowHeightFrac * height;
            var topOffset = bandPanel.Visibility == Visibility.Visible ? 0.154 * height : 0.0;
            for (var i = 0; i < cardsRowElements.Count && i < slots.Count; i++)
            {
                var card = cardsRowElements[i];
                if (card == null || !ReferenceEquals(card.Parent, contentPanel))
                {
                    continue; // карточка чужого экрана: список обновит её PlaceCardsRow
                }

                card.Width = slots[i].Width;
                card.Height = rowHeight;
                card.Margin = new Thickness(slots[i].X, StripMath.RowTopFrac * height - topOffset, 0, 0);
            }
        }

        /// <summary>Отвязывает элемент от любого прежнего хозяина (правило перевоза, дефект
        /// T110y2): панель — Children.Remove, Border — Child = null, ContentControl —
        /// Content = null; иначе повторное добавление бросает «элемент уже является
        /// логическим дочерним» (так делает BuildEditorContent, T110y2f).</summary>
        private static void DetachFromParent(FrameworkElement element)
        {
            switch (element.Parent)
            {
                case Panel panel:
                    panel.Children.Remove(element);
                    break;
                case Border border:
                    border.Child = null;
                    break;
                case ContentControl contentControl:
                    contentControl.Content = null;
                    break;
            }
        }

        /// <summary>Геометрия кнопок полосы от размеров площади (T110y1): слоты StripMath.Slots,
        /// ширина, высота, отступ слева и шрифт 0,028 H; зовут UpdateGridMetrics при смене размера.</summary>
        private void UpdateBandButtonsGeometry(double width, double height)
        {
            if (bandButtons.Count == 0 || height <= 0 || width <= 0)
            {
                return;
            }

            var slots = StripMath.Slots(bandButtons.Count, width, height, bandPaged);
            var font = 0.028 * height;
            for (var i = 0; i < bandButtons.Count && i < slots.Count; i++)
            {
                var button = bandButtons[i];
                button.Width = slots[i].Width;
                button.Height = StripMath.BandHeightFrac * height;
                button.HorizontalAlignment = HorizontalAlignment.Left;
                button.VerticalAlignment = VerticalAlignment.Top;
                button.Margin = new Thickness(slots[i].X, 0, 0, 0);
                if (button.Content is TextBlock label)
                {
                    label.FontSize = font;
                }
            }
        }

        /// <summary>
        /// Ряд целей в поле содержания над карточкой записи (S145, T110y2): слоты
        /// StripMath.Row(5, W, H, false); кнопка ряда высотой 0,164 H (не высота карточки ряда),
        /// по центру вертикали ряда карточек (0,295-0,603 H); Tag «band-target», пустая надпись
        /// слот пропускает; подпись-не-цель (View без действия) стоит в своём слоте.
        /// </summary>
        private void SetContentRow(params BandItem[] items)
        {
            foreach (var element in contentRowElements)
            {
                if (element != null)
                {
                    contentPanel.Children.Remove(element);
                }
            }

            contentRowElements.Clear();
            contentRowButtons.Clear(); // повторный вызов без перестройки не копит кнопки (T110y2f)
            contentRowLabel = null;
            contentRowItems = items ?? Array.Empty<BandItem>();
            PlaceContentRowItems();
        }

        /// <summary>Раскладка ряда содержания (S145, T110y2; правка T110y2f — ряд над карточкой):
        /// слоты StripMath.Row(5), ширины и X от слота, высота 0,164 H; верх зоны жеста ряда
        /// (0,25 H по центру кнопки) — верх ряда карточек по «Считалке» 0,295 H, поэтому верх
        /// кнопок 0,338 H, низ 0,502 H (0,184 H внутри поля содержания 0,154-0,733 H). Зовут
        /// SetContentRow и ApplyBandFrameMetrics.</summary>
        private void PlaceContentRowItems()
        {
            var width = root.ActualWidth;
            var height = LayoutHeight;
            // до первой разметки окна площадь нулевая: элементы ряда создаются с запасной
            // геометрией одной кнопки, точные слоты ведёт UpdateContentRowGeometry (T110y2)
            var slots = width > 0
                ? StripMath.Row(5, width, height, false)
                : RepeatSlot(StripMath.BandHeightFrac * height);
            var buttonHeight = StripMath.BandHeightFrac * height;
            // центр кнопок: верх зоны ряда — верх ряда карточек по «Считалке», зазор до плашек
            // шапки как у прежнего ряда карточек; 0,125 — полвысоты зоны 0,25 H (MinZoneFrac/2)
            var rowCenter = (StripMath.RowTopFrac + 0.125 - 0.154) * height;
            var font = 0.028 * height;
            var slotIndex = 0;
            foreach (var item in contentRowItems)
            {
                if (slotIndex >= slots.Count)
                {
                    break;
                }

                var slot = slots[slotIndex];
                slotIndex++;
                if (item.View is TextBlock label)
                {
                    // подпись-не-цель («Исполнение N из M», S145): TextBlock в слоте ряда
                    label.FontSize = font;
                    label.Width = slot.Width;
                    label.Height = buttonHeight;
                    label.TextAlignment = TextAlignment.Center;
                    label.Margin = new Thickness(slot.X, rowCenter - buttonHeight / 2.0, 0, 0);
                    label.VerticalAlignment = VerticalAlignment.Top;
                    label.HorizontalAlignment = HorizontalAlignment.Left;
                    contentPanel.Children.Add(label);
                    contentRowElements.Add(label);
                    contentRowLabel = label;
                    continue;
                }

                if (string.IsNullOrEmpty(item.Text) && item.View == null)
                {
                    contentRowElements.Add(null); // пустой слот: места держит, элемента нет (S145)
                    continue;
                }

                var button = MakeBandButton(item.Text, slot.Width, buttonHeight, item.View);
                button.Tag = item.IsTarget ? "band-target" : "no-gesture";
                var click = item.Click;
                if (click != null)
                {
                    button.Click += (s, e) => click();
                    Gesture.SetAction(button, click); // клик мышью и жест зовут одно действие (S74)
                }

                MarkTargetSelected(button, item.Selected);
                button.Margin = new Thickness(slot.X, rowCenter - buttonHeight / 2.0, 0, 0);
                contentPanel.Children.Add(button);
                contentRowElements.Add(button);
                contentRowButtons.Add(button);
            }
        }

        /// <summary>Запасные слоты ряда до первой разметки окна (T110y2): пять кнопок шириной
        /// 0,25 H подряд; раскладку ведёт UpdateContentRowGeometry.</summary>
        private static IReadOnlyList<Zone> RepeatSlot(double width)
        {
            var slots = new List<Zone>();
            for (var i = 0; i < 5; i++)
            {
                slots.Add(new Zone(i * width, 0, width, 0));
            }

            return slots;
        }

        /// <summary>Геометрия ряда содержания при смене размера окна (T110y2): те же элементы
        /// по слотам заново; порядок элементов в contentRowElements — порядок contentRowItems.
        /// Зовёт ApplyBandFrameMetrics (через UpdateGridMetrics).</summary>
        private void UpdateContentRowGeometry()
        {
            if (contentRowElements.Count == 0)
            {
                return;
            }

            var width = root.ActualWidth;
            var height = LayoutHeight;
            if (width <= 0)
            {
                return;
            }

            var slots = StripMath.Row(5, width, height, false);
            var buttonHeight = StripMath.BandHeightFrac * height;
            // тот же ряд, что поставил PlaceContentRowItems: центр кнопок на 0,125 ниже
            // верха зоны (верх зоны 0,295 H — верх ряда карточек по «Считалке»)
            var rowCenter = (StripMath.RowTopFrac + 0.125 - 0.154) * height;
            var font = 0.028 * height;
            for (var i = 0; i < contentRowElements.Count && i < slots.Count; i++)
            {
                var element = contentRowElements[i];
                if (element == null)
                {
                    continue; // пустой слот ряда
                }

                var slot = slots[i];
                element.Width = slot.Width;
                element.Height = buttonHeight;
                element.Margin = new Thickness(slot.X, rowCenter - buttonHeight / 2.0, 0, 0);
                if (element is TextBlock label)
                {
                    label.FontSize = font;
                }
                else if (element is Button button && button.Content is TextBlock text)
                {
                    text.FontSize = font;
                }
            }
        }

        /// <summary>Кнопка полосы (T110y1, «Считалка»): тот же вид, что у MakeTargetButton (цвета,
        /// рамка, две строки текста), шрифт 0,028 H; высоту и ширину задаёт слот. Статическая:
        /// те же кнопки строит меню паузы (GameChrome).</summary>
        internal static Button MakeBandButton(string text, double width, double height, FrameworkElement? view = null)
        {
            var button = MakeTemplatedButton(10.0, new Thickness(6), true);
            button.Width = width;
            button.Height = height;
            button.HorizontalAlignment = HorizontalAlignment.Left;
            button.VerticalAlignment = VerticalAlignment.Top;
            if (view != null)
            {
                button.Content = view; // своё содержимое (положения «Ракурса», S146)
                return button;
            }

            // шрифт 0,028 H: H восстанавливается из высоты кнопки (BandHeightFrac)
            var font = 0.028 * (height / StripMath.BandHeightFrac);
            var label = GameStyle.MakeText(text, font, GameStyle.Solid(GameStyle.TextColor));
            label.TextWrapping = TextWrapping.Wrap;
            label.TextAlignment = TextAlignment.Center;
            label.VerticalAlignment = VerticalAlignment.Center;
            button.Content = label;
            return button;
        }

        /// <summary>Индикатор листания у края (T110y1, S149): «›» показывается, когда есть
        /// следующая страница, «‹» — когда есть предыдущая; кольца заполняются по прогрессу
        /// 0..1. Показ в новой рамке на листаемом экране: с видимой полосой (T110y2) и на
        /// свёрнутой полосе — «История» и «Что потренировать» (T110y3a). Целью жеста не
        /// является.</summary>
        public void SetPageIndicator(bool showForward, bool showBackward, double forwardProgress, double backwardProgress)
        {
            if (bandFrame && HasPages && (showForward || showBackward))
            {
                pageIndicator.Set(showForward, showBackward, forwardProgress, backwardProgress);
            }
            else
            {
                pageIndicator.Set(false, false, 0.0, 0.0);
            }

            ApplyPageIndicatorGeometry(root.ActualWidth, root.ActualHeight);
        }

        /// <summary>Геометрия индикатора листания (T110y1, S149; T110y3a): размеры и позицию
        /// ведёт PageIndicator.Layout по правилу T110y1b; на «Записях», «Истории» и «Что
        /// потренировать» кольца стоят в боковых полях ряда карточек (поле ряда с листанием
        /// 0,113 H) по центру вертикали ряда — холст индикатора стоит в строке полосы, поэтому
        /// центр считается от верха полосы; на прочих листаемых экранах боковое поле — как его
        /// поставил SetBand первому слоту (0,113 H по «Считалке»), полосы нет — 0,113 H, и
        /// центр полосы по вертикали.</summary>
        private void ApplyPageIndicatorGeometry(double width, double height)
        {
            double margin;
            double centerY;
            switch (CurrentScreen)
            {
                case PreGameScreen.Records:
                case PreGameScreen.History:
                case PreGameScreen.NextUp:
                    margin = 0.113 * height; // поле ряда с листанием по «Считалке»
                    centerY = (StripMath.RowTopFrac + StripMath.RowHeightFrac / 2.0 - StripMath.BandTopFrac) * height;
                    break;
                default:
                    margin = bandButtons.Count > 0
                        ? bandButtons[0].Margin.Left
                        : 0.113 * height;
                    centerY = StripMath.BandHeightFrac * height / 2.0;
                    break;
            }

            pageIndicator.Layout(width, height, margin, centerY);
        }

        /// <summary>Цель жеста («Считалка», контракт): кнопка во всю ячейку, шрифт 22, текст
        /// в две строки. Статический с T109le: те же кнопки строит экран положений на паузе
        /// (GameChrome); в рамке с полосой геометрию ведёт UpdateBandButtonsGeometry.</summary>
        internal static Button MakeTargetButton(string text)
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

        /// <summary>Подсветка выбранной цели: фон акцента и тёмный текст, как у прежних кнопок стиля.
        /// Открыта для T109le: подсветку на экране положений паузы ведёт тот же метод.</summary>
        internal static void MarkTargetSelected(Button button, bool selected)
        {
            button.Background = GameStyle.Solid(selected ? GameStyle.AccentColor : GameStyle.ButtonColor);
            button.BorderBrush = GameStyle.Solid(GameStyle.PanelBorder);
            if (button.Content is TextBlock label)
            {
                label.Foreground = GameStyle.Solid(selected ? GameStyle.AccentTextColor : GameStyle.TextColor);
            }
        }

        /// <summary>Корень экранов до игры: следит за родителем-площадью (T110y3d2) — при
        /// смене родителя подписка на SizeChanged площади переклеивается, при изменении
        /// размера площади поднимается AreaResized. Сумма абсолютных строк держит высоту
        /// корня прежней, поэтому SizeChanged у самого корня при уменьшении площади не
        /// приходит — сигнал берут у родителя.</summary>
        private sealed class RootGrid : Grid
        {
            /// <summary>Площадь (родитель корня) сменила размер (T110y3d2).</summary>
            public event EventHandler? AreaResized;

            /// <summary>Родитель сменился: отписаться от прежней площади, подписаться на
            /// новую (корень без родителя — безоконные проверки — молча остаётся без подписки).</summary>
            protected override void OnVisualParentChanged(DependencyObject oldParent)
            {
                base.OnVisualParentChanged(oldParent);
                if (oldParent is FrameworkElement oldArea)
                {
                    oldArea.SizeChanged -= OnAreaSizeChanged;
                }

                if (Parent is FrameworkElement newArea)
                {
                    newArea.SizeChanged += OnAreaSizeChanged;
                }
            }

            private void OnAreaSizeChanged(object sender, SizeChangedEventArgs e)
            {
                AreaResized?.Invoke(this, EventArgs.Empty);
            }
        }

        /// <summary>Пересчитать геометрию рамки от площади после показа корня (T110y3d): пока
        /// корень свёрнут (игра, отладка), SizeChanged у него не приходит, и строки остаются
        /// посчитанными от прежней высоты окна; после показа размер корня может не измениться
        /// (он остаётся прежним, события нет), поэтому пересчёт меряет родителя корня — игровую
        /// площадь. Зовёт окно при возврате на ступень PreGame (ApplyStage).</summary>
        public void RefreshBandFrame()
        {
            UpdateGridMetrics();
        }

        /// <summary>Размер площади для расчётов рамки (T110y3d): родитель корня — игровая
        /// площадь (shell у окна); после показа свёрнутого корня ActualHeight корня может
        /// остаться от прежнего размера окна, а событие SizeChanged у свёрнутого корня не
        /// приходит. Корень вне дерева — размеры самого корня (безоконные проверки).</summary>
        private Size FrameAreaSize()
        {
            return VisualTreeHelper.GetParent(root) is FrameworkElement parent
                    && parent.ActualWidth > 0 && parent.ActualHeight > 0
                ? new Size(parent.ActualWidth, parent.ActualHeight)
                : new Size(root.ActualWidth, root.ActualHeight);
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
        /// удаления, совет модели; на «Изменить» строку занимает поле имени.</summary>
        private void SetStatusLine(string text)
        {
            statusHint.Text = ResolveStatusText(text);
        }

        /// <summary>Текст строки подсказки (T110y1b, словарь specs/player/trial-labels.md):
        /// на экранах рамки пустое значение показывает подсказку жестов (на главном меню —
        /// без «и назад»); особое сообщение экрана заменяет её, после сброса сообщения
        /// подсказка возвращается. Вне рамки (вход, жестов нет) пусто значит пусто.</summary>
        private string ResolveStatusText(string text)
        {
            // шаг показов полной настройки: целей жеста нет, курсор спрятан — пустая строка
            // не заменяется подсказкой жестов (правка первого контура T110y3f)
            if (CurrentScreen == PreGameScreen.SceneSetup && sceneSetupStep == SceneSetupStep.Points)
            {
                return text;
            }

            // шаг места полной настройки (S128, T110af3c, пункт 15 брифа): кивок и покачивание
            // ничего не делают, кнопок-целей для головы нет — вместо общей подсказки жестов
            // только слова про руку; непустое сообщение шага возвращается как есть
            if (CurrentScreen == PreGameScreen.SceneSetup && sceneSetupStep == SceneSetupStep.Place
                && string.IsNullOrEmpty(text))
            {
                return GestureHintArmOnly;
            }

            if (!bandFrame || !string.IsNullOrEmpty(text))
            {
                return text;
            }

            return HintTextFor(CurrentScreen, confirmMethods); // подсказка по включённым способам (S156, T156)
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

        /// <summary>Кнопка-плашка шапки: радиус 22, отступ текста 14 по бокам и 4 по вертикали
        /// (T109lm: отступ 14 со всех сторон делал содержимое 20-26 выше плашки 0,05 H, текст
        /// обрезался; с отступом 4 текст 15 и круг 26 помещаются в 0,05 H); фон и рамка задаются
        /// на кнопке (S70, T68).</summary>
        private static Button MakePlateButton()
        {
            return MakeTemplatedButton(22.0, new Thickness(14, 4, 14, 4), true);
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
    }

    /// <summary>
    /// Общий построитель экранов ракурсов (S146): один источник рядов положений и ряда числа
    /// ракурсов для карточки записи (PreGameChrome, T109lc/T109zc2) и меню паузы
    /// (GameChrome, T109le). Кнопки и подсветку создаёт переданный делегат (на обоих местах —
    /// PreGameChrome.MakeTargetButton и MarkTargetSelected), действия выбора отдаёт хозяину
    /// экрана: карточка закрывает экран на карточку записи, пауза возвращает в меню паузы.
    /// </summary>
    internal static class CameraRowsBuilder
    {
        /// <summary>Пять кнопок на странице полосы положений (S146, редакция 3, T110y2).</summary>
        public const int PerPage = 5;

        /// <summary>
        /// Страницы полосы положений по пять (S146, редакция 3, T110y2): возвращает элементы
        /// BandItem показанной страницы — до пяти положений, на последней странице угловая
        /// кнопка: «Ракурсы ›» в основном ряду (открывает экран «Ракурсы эталона») или
        /// «Основной ›» в ряду второго ракурса (возврат в основной ряд). С видео только
        /// положения с файлом (список positions), выбранное (current) подсвечено. Кнопки из
        /// элементов строит хозяин экрана — PreGameChrome.MakeBandButton и MarkTargetSelected;
        /// вместе со страницей возвращается индекс угловой кнопки в списке (−1 — страницы
        /// последней нет): ссылку хозяин берёт у созданной кнопки по этому индексу, текст
        /// подписи значением не служит (T111f2c3). Элементы идут в порядке слотов полосы.
        /// </summary>
        internal static (List<PreGameChrome.BandItem> Items, int CornerIndex) BuildBandItems(
            IReadOnlyList<int> positions, int current, bool secondRow, int page,
            Action<int> pickMain, Action<int> pickSecond,
            Action openViews, Action backToMain)
        {
            var total = positions.Count + 1;
            var pageCount = (total + PerPage - 1) / PerPage;
            page = Math.Max(0, Math.Min(page, pageCount - 1));
            var lastPage = pageCount - 1;
            var start = page * PerPage;
            var end = Math.Min(positions.Count, start + (page < lastPage ? PerPage : PerPage - 1));
            var items = new List<PreGameChrome.BandItem>();
            for (var i = start; i < end; i++)
            {
                var position = positions[i];
                if (position < 1 || position > 9)
                {
                    continue;
                }

                int chosen = position;
                void Pick()
                {
                    if (secondRow)
                    {
                        pickSecond(chosen); // второй ракурс, экран остаётся открытым (S146)
                    }
                    else
                    {
                        pickMain(chosen); // выбор закрывает экран (S146)
                    }
                }

                // подпись двумя строками (S146, 19.12.2026): номер крупно, направление строкой
                // ниже; положение 9 остаётся номером
                items.Add(new PreGameChrome.BandItem(
                    PositionLabel(position), (Action)Pick,
                    position <= 8 ? MakePositionContent(position) : null,
                    position == current));
            }

            var cornerIndex = -1; // страницы последней нет — угловой кнопки нет (T111f2c3)
            if (page == lastPage)
            {
                if (secondRow)
                {
                    items.Add(new PreGameChrome.BandItem("Основной ›", (Action)backToMain));
                }
                else
                {
                    items.Add(new PreGameChrome.BandItem("Ракурсы ›", (Action)openViews));
                }

                cornerIndex = items.Count - 1; // угловая кнопка добавлена последней
            }

            return (items, cornerIndex);
        }

        /// <summary>
        /// Полоса экрана «Ракурсы эталона» (S146): «Один ракурс» и «Два ракурса» (выбранное
        /// число viewCount подсвечено, выбор сразу через pickCount), при двух ракурсах —
        /// «Второй ›» (открывает ряд второго ракурса через openSecond).
        /// </summary>
        internal static List<PreGameChrome.BandItem> BuildViewsItems(
            int viewCount, Action<int> pickCount, Action openSecond)
        {
            var items = new List<PreGameChrome.BandItem>
            {
                new PreGameChrome.BandItem("Один ракурс", (Action)(() => pickCount(1)), viewCount == 1),
                new PreGameChrome.BandItem("Два ракурса", (Action)(() => pickCount(2)), viewCount == 2),
            };
            if (viewCount == 2)
            {
                items.Add(new PreGameChrome.BandItem("Второй ›", (Action)openSecond));
            }

            return items;
        }

        /// <summary>Подпись кнопки положения (S146): «1 Спереди», «3 Справа», «5 Сзади», «7 Слева»,
        /// остальные номером. Направление для двух строк берёт MakePositionContent.</summary>
        internal static string PositionLabel(int position)
        {
            switch (position)
            {
                case 1: return "1 Спереди";
                case 3: return "3 Справа";
                case 5: return "5 Сзади";
                case 7: return "7 Слева";
                default: return position.ToString(System.Globalization.CultureInfo.InvariantCulture);
            }
        }

        /// <summary>Направление положения (S146, редакция 19.12.2026): «Спереди», «Спереди справа»,
        /// «Справа», «Сзади справа», «Сзади», «Сзади слева», «Слева», «Спереди слева»; у 9 направления нет.</summary>
        internal static string PositionDirection(int position)
        {
            switch (position)
            {
                case 1: return "Спереди";
                case 2: return "Спереди справа";
                case 3: return "Справа";
                case 4: return "Сзади справа";
                case 5: return "Сзади";
                case 6: return "Сзади слева";
                case 7: return "Слева";
                case 8: return "Спереди слева";
                default: return string.Empty;
            }
        }

        /// <summary>Шрифт направлений положений в построенных рядах («Размеры шрифтов»,
        /// 19.12.2026: направление — 0,025 высоты площади, номер остаётся): ряды уже стоят
        /// в колонках сетки, пересчёт при смене размера окна. Зовут PreGameChrome и
        /// GameChrome после построения рядов и в пересчёте размеров. Размер не задан
        /// (окно ещё не разметлено) — подписи остаются при построителе.</summary>
        internal static void ApplyDirectionFonts(Grid row1, Grid row2, double fontSize)
        {
            if (fontSize <= 0)
            {
                return;
            }

            ApplyDirectionFonts(row1, fontSize);
            ApplyDirectionFonts(row2, fontSize);
        }

        /// <summary>Шрифт направлений в одном ряду: у кнопки содержимое двумя строками,
        /// направление — TextBlock с текстом из PositionDirection.</summary>
        private static void ApplyDirectionFonts(Grid row, double fontSize)
        {
            var directions = new HashSet<string>();
            for (var position = 1; position <= 8; position++)
            {
                directions.Add(PositionDirection(position));
            }

            foreach (var child in row.Children)
            {
                if (child is Button button && button.Content is StackPanel column)
                {
                    foreach (var element in column.Children)
                    {
                        if (element is TextBlock label && directions.Contains(label.Text))
                        {
                            label.FontSize = fontSize;
                        }
                    }
                }
            }
        }

        /// <summary>Содержимое кнопки положения двумя строками (S146, T109lm): номер крупно
        /// (26, как заголовок шапки; «Считалка» размер не задаёт) и направление строкой ниже
        /// (14); положение 9 остаётся номером и приходит обычным makeButton.</summary>
        internal static FrameworkElement MakePositionContent(int position)
        {
            var column = new StackPanel
            {
                Orientation = Orientation.Vertical,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
            };
            var number = GameStyle.MakeText(
                position.ToString(System.Globalization.CultureInfo.InvariantCulture),
                26, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
            number.HorizontalAlignment = HorizontalAlignment.Center;
            column.Children.Add(number);
            var direction = PositionDirection(position);
            if (direction.Length > 0)
            {
                var label = GameStyle.MakeText(direction, 14, GameStyle.Solid(GameStyle.TextColor));
                label.HorizontalAlignment = HorizontalAlignment.Center;
                label.TextWrapping = TextWrapping.Wrap;
                label.TextAlignment = TextAlignment.Center;
                column.Children.Add(label);
            }

            return column;
        }
    }

    /// <summary>
    /// Игровая площадь по «Считалке» (specs/player/trial-layout-gesture.md, T109lf):
    /// отношение сторон не уже 1,65 к 1. Окно не уже 1,65 к 1: площадь равна окну.
    /// Окно уже: высота площади равна ширине окна, делённой на 1,65, площадь стоит
    /// по центру окна по вертикали, сверху и снизу пустые полосы цвета фона окна.
    /// Одну эту функцию используют окно (обёртка корня в MainWindow) и безоконный
    /// тест раскладки (LayoutFitsTests) — расчёт площади не расходится.
    /// </summary>
    internal static class PlayArea
    {
        /// <summary>Наименьшее отношение сторон площади (ширина к высоте), «Считалка».</summary>
        public const double MinAspect = 1.65;

        /// <summary>Ширина, высота и сдвиг сверху игровой площади для окна width на height.
        /// Сдвиг сверху равен снизу: площадь стоит по центру по вертикали.</summary>
        public static (double Width, double Height, double Top) Layout(double width, double height)
        {
            if (width <= 0 || height <= 0 || width / MinAspect >= height)
            {
                return (width, height, 0.0); // окно не уже 1,65 к 1: площадь равна окну
            }

            var areaHeight = width / MinAspect; // окно уже: высота по ширине
            return (width, areaHeight, (height - areaHeight) / 2.0);
        }
    }
}
