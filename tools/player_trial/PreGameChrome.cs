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
using DanceLab.Core.Gestures;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;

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
        /// <summary>Карточка записи (S145, T109lc): два ряда целей, сведения в строке состояния.</summary>
        Record,
        /// <summary>Ракурс (S146, T109lc): девять крупных кнопок положений, выбор закрывает экран;
        /// пятая колонка ряда 2 — «Ракурсы ›» (основной ряд) или «Основной ›» (ряд второго
        /// ракурса, T109zc2).</summary>
        Camera,
        /// <summary>Ракурсы эталона (S146, T109zc2): «Один ракурс», «Два ракурса» и «Второй ›»
        /// (только при двух ракурсах); «‹ Назад» ведёт на «Ракурс».</summary>
        Views,
        /// <summary>Кто играет (S147, T109ld): карточки игроков страницами по девять, «Новый профиль»
        /// в последней колонке ряда 2; выбор карточки открывает «Профиль».</summary>
        Profiles,
        /// <summary>Профиль (S147, T109ld): шесть действий вокруг выбранного игрока, сводка в строке состояния.</summary>
        Profile,
        /// <summary>Изменить (S147, T109ld): поле имени в строке состояния, «Цвет ›», мерки, сохранение.</summary>
        ProfileEdit,
        /// <summary>Цвет (S147, T109ld): шесть крупных пятен палитры, по три в ряду; выбор возвращает на «Изменить».</summary>
        ProfileColours,
        /// <summary>Удалить (S147, T109ld): подтверждение удаления профиля, «Удалить» и «Отмена».</summary>
        ProfileDelete,
        /// <summary>История (S147, T109ld): попытки строками-карточками, до восьми на страницу.</summary>
        History,
        /// <summary>Что потренировать (S147, T109ld): варианты строками-карточками, до восьми на страницу.</summary>
        NextUp,
        /// <summary>Мерки (S147, T109ld): таблица мерок выбранного игрока, целей нет, кроме шапки.</summary>
        Measures,
        /// <summary>Предложение показа (S106, trial-dance-flow.md, T109o2): первый «Старт» записи
        /// по профилю — «Посмотреть» и «Сразу танцевать» в ряду 2.</summary>
        PreviewOffer,
        /// <summary>Показ закончен (S106, trial-dance-flow.md, T109o2): конец показа —
        /// «Танцевать» и «К трекам» в ряду 2.</summary>
        PreviewDone,
        /// <summary>Обучение жестам (specs/player/trial-gesture-menu.md, S80).</summary>
        Tutorial,
        /// <summary>Быстрая проверка сцены (specs/player/trial-scene.md, S114, T109s):
        /// подсвеченная точка, счётчик, результат и «Позже».</summary>
        SceneCheck,
        /// <summary>Параметры сцены (specs/player/trial-scene.md, S117, T109t1): таблица величин
        /// сцены в ряду 1 и строке состояния, ступени диагонали и «Сохранить» в ряду 2.</summary>
        SceneParams,
        /// <summary>Полная настройка сцены (specs/player/trial-scene.md, S112, S113, T109t2):
        /// диагональ, два края зоны сенсора по четыре угла, решатель и проверка в центре.</summary>
        SceneSetup,
        /// <summary>3D сцена (specs/player/trial-scene.md, S118, T109t2): аксонометрия комнаты
        /// на SceneCanvas — телевизор, сенсоры, пол, игрок, живые скелеты; целей нет, кроме шапки.</summary>
        Scene3d,
        /// <summary>Настройки (specs/player/trial-settings.md, S2, T110ae3): строка «Удержание
        /// позы и жеста», значение крупно («2,5 с»), полоса из кнопок «−» и «+»; открыт из
        /// главного меню.</summary>
        Settings,
        /// <summary>Заглушка экранов сцены («В разработке»); после T109t2 пунктов меню с заглушкой
        /// не осталось, панель и её построение убраны (T110y3c); значение держат ветки переходов
        /// окна и шапки (покачивание = «‹ Назад», «‹ Главное», хлебные крошки).</summary>
        Stub,
    }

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
    internal sealed class PreGameChrome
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

        // Подсказка жестов в рамке с полосой (словарь specs/player/trial-labels.md,
        // «Подсказка жестов в рамке с полосой», правка первого контура T110y1b): стоит в строке
        // подсказки на экранах с полосой, пока строку не заняло особое сообщение экрана;
        // на главном меню слов «и назад» нет, в меню паузы покачивание продолжает танец (S148).
        internal const string GestureHintBand = "Рука: наведите на кнопку · Кивок: да · Покачивание: нет и назад";
        internal const string GestureHintPause = "Рука: наведите на кнопку · Кивок: да · Покачивание: нет";

        // Подсказка шага места полной настройки (S128, T110af3c, пункт 15 брифа): кивок и
        // покачивание на шаге места ничего не делают (S121, S128), кнопок-целей для головы
        // нет — слова про голову вводят в заблуждение, остаётся только про руку.
        internal const string GestureHintArmOnly = "Рука: наведите на кнопку";

        // Подсказка жестов на итогах (словарь specs/player/trial-labels.md, «Подсказка жестов
        // на итогах»): на итоговой карточке покачивание ничего не делает — слова про
        // покачивание не нужны (S151).
        internal const string GestureHintFinal = "Рука: наведите на кнопку · Кивок: да";

        /// <summary>Подсказка главного меню (словарь specs/player/trial-labels.md): слов «и назад»
        /// нет — покачивание отвечает «нет» на вопрос «Это вы?» (правка первого контура T110y2f).
        /// Текст совпадает с подсказкой паузы, но по словарю это отдельная строка словаря.</summary>
        internal const string GestureHintMenu = GestureHintPause;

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

        /// <summary>Шаг полной настройки сцены (S112, S113, T110s2): что стоит в ряду 2 и что
        /// подсвечено на площади. Ведёт окно через SetSceneSetupStep.</summary>
        public enum SceneSetupStep
        {
            /// <summary>Ступени диагонали и «Дальше ›».</summary>
            Diagonal,

            /// <summary>Подсказка встать на своё место и «Готов».</summary>
            Ready,

            /// <summary>Игра ждёт смещения игрока в зону места (S128, T110af3a): заголовок
            /// («Сместитесь на шаг влево» и т. п.) и вторая строка («Осталось N см» /
            /// «Стойте на месте») в поле содержания; полосы кнопок нет, кивок и покачивание
            /// ничего не делают.</summary>
            Place,

            /// <summary>Показы по пяти точкам: целей ряда 2 нет, точка подсвечена на площади,
            /// курсор жеста спрятан.</summary>
            Points,

            /// <summary>Решатель не сошёлся: «Повторить показ».</summary>
            Retry,

            /// <summary>Точность низка: «Повторить настройку» и «Сохранить как есть».</summary>
            AccuracyLow,

            /// <summary>Настройка закончена («Сцена настроена», «Сохранить как есть»):
            /// целей ряда 2 нет, окно ведёт в главное меню.</summary>
            Done,
        }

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

        /// <summary>Код выбранного стиля библиотеки (S64, T76).</summary>
        public string CurrentGenre => genreCode;

        /// <summary>Номер положения из кода «c0N»; чужой код — 1 «актёр лицом в камеру» (S146, T109lc).</summary>
        private static int ViewCameraNumber(string camera)
        {
            return camera != null && camera.Length >= 2
                && int.TryParse(camera.Substring(1), System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var number)
                && number >= 1 && number <= 9 ? number : 1;
        }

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
        private readonly List<Button> recordSpeedButtons = new List<Button>();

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

        /// <summary>Шаги обучения по порядку (S80, редакция 2; редакция 3, S137: добавлен шаг
        /// «Остановка танца»): Point, Nod, Shake, Stop.
        /// Номера значений перечисления больше не идут подряд: позиции шагов берутся из этого списка.</summary>
        private static readonly TutorialStep[] TutorialOrder =
        {
            TutorialStep.Point,
            TutorialStep.Nod,
            TutorialStep.Shake,
            TutorialStep.Stop,
        };

        private readonly TextBlock tutorialTitle = GameStyle.MakeText(string.Empty, 28, GameStyle.Solid(GameStyle.TextColor), semiBold: true);

        private readonly TextBlock tutorialCaption = GameStyle.MakeText(string.Empty, 18, GameStyle.Solid(GameStyle.TextColor));

        /// <summary>Колонка текста шага обучения (раскладка «Обучение», T109ze): заголовок,
        /// подсказка и точки шагов в колонках 3-5 ряда 1; в ряды сетки ставит RebuildTutorial.</summary>
        private readonly StackPanel tutorialInfoPanel = new StackPanel { VerticalAlignment = VerticalAlignment.Center };

        /// <summary>Точки шагов (S80, редакция 3: четыре): пройденные, текущая, будущие; по числу шагов TutorialOrder.</summary>
        private readonly Ellipse[] tutorialDots = new Ellipse[4];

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

        /// <summary>Сцена из последнего SetScene (S110, T109t1): таблицу параметров строит окно.</summary>
        public void SetScene(SceneSettings scene)
        {
            sceneData = scene ?? SceneSettings.Empty;
            if (CurrentScreen == PreGameScreen.SceneParams)
            {
                RebuildSceneParams(); // сцена изменилась при открытом экране — перестроить
            }

            if (CurrentScreen == PreGameScreen.Scene3d)
            {
                RebuildScene3d(); // сцена изменилась при открытом экране — перестроить
            }
        }

        /// <summary>Текст таблицы «Параметров сцены» — для проверок регрессии (S117, T109t1);
        /// сцены нет — «Сцена не настроена».</summary>
        public string SceneParamsText => sceneParamsText;

        /// <summary>Подписи ступеней диагонали показанного экрана в порядке колонок — для
        /// проверок регрессии (S117, T109t1).</summary>
        public IReadOnlyList<string> DiagonalButtonTitles => diagonalButtonTitles;

        /// <summary>Подпись подсвеченной ступени диагонали — для проверок регрессии; нет — null.</summary>
        public string? SelectedDiagonalButtonTitle => selectedDiagonalButtonTitle;

        /// <summary>Выбранная ступень диагонали в дюймах (S117, T109t1); не выбрана — null:
        /// «Сохранить» тогда ничего не пишет.</summary>
        public double? SelectedDiagonalStep => selectedDiagonal;

        /// <summary>Кнопка «Сохранить» ряда 2 параметров сцены (S117, T109t1); экрана нет — null.</summary>
        public Button? SceneParamsSaveButton => sceneParamsSaveButton;

        /// <summary>Кнопка «Готов» шага итога полной настройки (S126, T110ac) — для проверок
        /// регрессии; другой шаг или экран — null.</summary>
        public Button? SceneSetupDoneButton => sceneSetupDoneButton;

        /// <summary>Текст значения удержания экрана «Настройки» (specs/player/trial-settings.md,
        /// S2, T110ae3) — для проверок; экрана нет — текст последнего показа.</summary>
        public string SettingsHoldValueText => settingsHoldValueText;

        /// <summary>Кнопка «−» полосы экрана настроек (S2, T110ae3) — для проверок;
        /// другого экрана — null.</summary>
        public Button? SettingsMinusButton => settingsMinusButton;

        /// <summary>Кнопка «+» полосы экрана настроек (S2, T110ae3) — для проверок;
        /// другого экрана — null.</summary>
        public Button? SettingsPlusButton => settingsPlusButton;

        /// <summary>Кнопка «Настройки» главного меню (S2, T110ae3) — для проверок;
        /// меню не показано — null.</summary>
        public Button? MenuSettingsButton => FindBandButton("Настройки");

        /// <summary>Корень экрана полной настройки сцены (S112, T109t2) — для проверок регрессии.</summary>
        public Grid SceneSetupRoot => sceneSetupScreen;

        /// <summary>Шаг полной настройки из последнего SetSceneSetupStep (S112, T109t2).</summary>
        public SceneSetupStep SetupStep => sceneSetupStep;

        /// <summary>Выбранная ступень диагонали полной настройки в дюймах (S112, T109t2);
        /// «Дальше ›» без выбора ведёт ступень по умолчанию — её решает окно.</summary>
        public double? SelectedSetupDiagonalStep => selectedSetupDiagonal;

        /// <summary>Текст подсказки шага полной настройки — для проверок регрессии (T109t2).</summary>
        public string SceneSetupHintText => sceneSetupHintText;

        /// <summary>Текст счётчика точек («Точка 2 из 5») — для проверок регрессии (T109t2).</summary>
        public string SceneSetupCounterText => sceneSetupCounterText;

        /// <summary>Текст строки прохода («Круг N из 2 · место») — для проверок регрессии (T110s2).</summary>
        public string SceneSetupPassLineText => sceneSetupPassLineText;

        /// <summary>Текст строки результата («Принято», «Сцена настроена», …) — для проверок регрессии.</summary>
        public string SceneSetupResultText => sceneSetupResultText;

        /// <summary>Холст аксонометрии 3D сцены (S118, T109t2): окно подаёт живых людей,
        /// регрессия читает сводку нарисованного.</summary>
        public SceneCanvas Scene3dCanvas => scene3dCanvas;

        /// <summary>Таблица «Параметров сцены» (S140, T109t5b): тексты блоков снимает тест
        /// раскладки (каждый текст помещается целиком, имена по словарю).</summary>
        internal Grid SceneParamsTableVisual => sceneParamsTable;

        /// <summary>Панель наставника обучения (T110y3g): безоконная проверка снимает левый
        /// край панели против первого слота ряда содержания.</summary>
        internal FrameworkElement TutorialMentorPanelVisual => tutorialMentorPanel;

        /// <summary>Колонка текста шага обучения в поле содержания (T110y3e): на прочих
        /// экранах панель отсоединена (Visibility не переключается).</summary>
        internal bool TutorialInfoPanelAttached => ReferenceEquals(tutorialInfoPanel.Parent, contentPanel);

        /// <summary>Колонка текста шага обучения и её элементы (T110y3e): безоконная проверка
        /// снимает заголовок, пояснение и точки шагов против панели наставника.</summary>
        internal FrameworkElement TutorialInfoPanelVisual => tutorialInfoPanel;

        /// <summary>Заголовок шага обучения (T110y3e).</summary>
        internal FrameworkElement TutorialTitleVisual => tutorialTitle;

        /// <summary>Пояснение шага обучения (T110y3e).</summary>
        internal FrameworkElement TutorialCaptionVisual => tutorialCaption;

        /// <summary>Точки шагов обучения (T110y3e).</summary>
        internal IReadOnlyList<FrameworkElement> TutorialDotVisuals => tutorialDots;

        /// <summary>Видимость подписи «Сцена не настроена» на 3D сцене — для проверок регрессии (T109t2).</summary>
        public Visibility Scene3dCaptionVisibility => scene3dCaption.Visibility;

        /// <summary>Перенос элемента в новую панель (S112, T110s2): WPF не переносит сам —
        /// Add на занятого родителя бросает исключение; элемент уже там — ничего не делает.</summary>
        private static void MoveTo(FrameworkElement element, Panel target)
        {
            if (ReferenceEquals(element.Parent, target))
            {
                return;
            }

            (element.Parent as Panel)?.Children.Remove(element);
            target.Children.Add(element);
        }

        /// <summary>Шаг полной настройки (S112, S113, T110s2): запоминает, переносит тексты и
        /// перестраивает полосу показанного экрана; на шаге показов пара «макет + колонка» не
        /// рисуется, тексты стоят колонкой в верхней полосе ниже шапки, слой точек виден, а
        /// плашки шапки целями жеста не остаются; на прочих шагах — наоборот.</summary>
        public void SetSceneSetupStep(SceneSetupStep step)
        {
            sceneSetupStep = step;
            var points = step == SceneSetupStep.Points;
            sceneSetupPointsLayer.Visibility = points ? Visibility.Visible : Visibility.Hidden;
            sceneSetupTopStrip.Visibility = points ? Visibility.Visible : Visibility.Hidden;
            if (points)
            {
                // тексты шага показов — колонкой в верхней полосе ниже шапки (S112, T110s2;
                // правка первого контура T110s2, T110y3b); «Точка N из 5» и «Круг N из 2 · место» —
                // раздельные подписи; WPF требует отсоединить элемент от прежнего родителя,
                // прежде чем добавить в новый
                MoveTo(sceneSetupHint, sceneSetupTopStrip);
                MoveTo(sceneSetupPointLine, sceneSetupTopStrip);
                MoveTo(sceneSetupPassLine, sceneSetupTopStrip);
                MoveTo(sceneSetupResult, sceneSetupTopStrip);
                // на шаге показов целей жеста нет и курсор спрятан: сообщение прежнего шага
                // («Кивните или нажмите „Готов“…») в строке подсказки не остаётся — вход на
                // шаг сбрасывает строку, пустая строка подсказкой жестов не заменяется
                // (правка первого контура T110y3f)
                SetStatusLine(string.Empty);
                sceneSetupPassLine.Visibility = sceneSetupPassLineText.Length > 0 ? Visibility.Visible : Visibility.Collapsed;
                sceneSetupPointLine.Visibility = sceneSetupPointLineText.Length > 0 ? Visibility.Visible : Visibility.Collapsed;
                ApplySceneSetupDots();
                ApplySceneSetupPoint();
                ApplySceneSetupRing();
            }
            else
            {
                MoveTo(sceneSetupHint, sceneSetupTexts); // прежний порядок: подсказка, счётчик, результат
                MoveTo(sceneSetupCounter, sceneSetupTexts);
                MoveTo(sceneSetupResult, sceneSetupTexts);
                sceneSetupPassLine.Visibility = Visibility.Collapsed;
                sceneSetupPointLine.Visibility = Visibility.Collapsed;
                // шаг «Точность низка» (S130, T110af3c, снимок): следов шага показов нет —
                // счётчик точек не показывается; на прочих шагах виден, как прежде
                sceneSetupCounter.Visibility = step == SceneSetupStep.AccuracyLow
                    ? Visibility.Collapsed
                    : Visibility.Visible;
            }

            ApplySceneSetupStepVisuals();
            UpdateHeaderTargetTags();
            if (CurrentScreen == PreGameScreen.SceneSetup)
            {
                RebuildSceneSetup();
            }
        }

        /// <summary>Видимость пары «макет + колонка», панели шага места и инструкции «Точность
        /// низка» по шагу (правки первого контура T110s2, T110y3b; место S128 и инструкция
        /// S130, T110af3a): на шагах показов и места пара скрыта — макет телевизора не
        /// рисуется, на показах тексты стоят в верхней полосе, на месте — панель шага места;
        /// на диагонали — макет с колонкой текста; на готовности, повторе, «Точность низка»
        /// и итоге — колонка текста без макета, пустого серого прямоугольника слева нет;
        /// инструкция «Точность низка» видна только на этом шаге.</summary>
        private void ApplySceneSetupStepVisuals()
        {
            var pairHidden = sceneSetupStep == SceneSetupStep.Points
                || sceneSetupStep == SceneSetupStep.Place;
            sceneSetupPair.Visibility = pairHidden
                ? Visibility.Collapsed
                : Visibility.Visible;
            sceneSetupPlacePanel.Visibility = sceneSetupStep == SceneSetupStep.Place
                ? Visibility.Visible
                : Visibility.Collapsed;
            sceneSetupLowInstructions.Visibility = sceneSetupStep == SceneSetupStep.AccuracyLow
                ? Visibility.Visible
                : Visibility.Collapsed;
            sceneSetupFrame.Visibility = sceneSetupStep == SceneSetupStep.Diagonal
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        /// <summary>Плашки шапки — цели жеста, кроме шага показов полной настройки (S112,
        /// T110s2, T110y3b): рука показывает на точки у верхнего края площади, цели в шапке
        /// на этом шаге не остаются; на прочих шагах и экранах шапка возвращается.</summary>
        private void UpdateHeaderTargetTags()
        {
            var hide = CurrentScreen == PreGameScreen.SceneSetup && sceneSetupStep == SceneSetupStep.Points;
            backButton.Tag = hide ? "no-gesture" : null;
            profileButton.Tag = hide ? "no-gesture" : null;
        }

        /// <summary>Подсказка шага полной настройки в ряду 1 (S112, T109t2).</summary>
        public void SetSceneSetupHint(string text)
        {
            sceneSetupHintText = text ?? string.Empty;
            sceneSetupHint.Text = sceneSetupHintText;
        }

        /// <summary>Счётчик точек полной настройки («Точка 2 из 5», S112, T110s2); shown 0 — пусто.</summary>
        public void SetSceneSetupCounter(int shown, int total)
        {
            sceneSetupCounterText = shown > 0
                ? shown.ToString(System.Globalization.CultureInfo.InvariantCulture)
                    + " из " + total.ToString(System.Globalization.CultureInfo.InvariantCulture)
                : string.Empty;
            sceneSetupCounter.Text = sceneSetupCounterText;
        }

        /// <summary>Строка прохода полной настройки («Круг N из 2 · место», S113, T110s2); пустая строка прячет.</summary>
        public void SetSceneSetupPassLine(string text)
        {
            sceneSetupPassLineText = text ?? string.Empty;
            sceneSetupPassLine.Text = sceneSetupPassLineText;
            sceneSetupPassLine.Visibility = sceneSetupPassLineText.Length > 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>Кольцо заполнения удержания вокруг подсвеченной точки (S112, T110s2):
        /// progress — накопленное удержание к времени удержания из настроек (T110ae2), 0..1.</summary>
        public void SetSceneSetupHold(double progress)
        {
            sceneSetupRingProgress = Math.Max(0.0, Math.Min(1.0, progress));
            ApplySceneSetupRing();
        }

        /// <summary>Подсвеченная точка шага показов (S112, T110s2): index 0..4 по порядку
        /// SceneSetupTargetFractions; подсветка кружков и позиция кольца пересчитываются.</summary>
        public void SetSceneSetupPoint(int index)
        {
            sceneSetupPointIndex = Math.Max(0, Math.Min(SceneSetupTargetFractions.Length - 1, index));
            sceneSetupPointU = SceneSetupTargetFractions[sceneSetupPointIndex].U;
            sceneSetupPointV = SceneSetupTargetFractions[sceneSetupPointIndex].V;
            ApplySceneSetupDots();
            ApplySceneSetupPoint();
        }

        /// <summary>Прямоугольник макета полной настройки в координатах корня (T109t4) — для
        /// проверок раскладки и снимков; макет ещё не размечен — Rect.Empty.</summary>
        public Rect SceneSetupMockRect()
        {
            try
            {
                return sceneSetupView.TransformToAncestor(root).TransformBounds(
                    new Rect(0, 0, sceneSetupView.ActualWidth, sceneSetupView.ActualHeight));
            }
            catch (InvalidOperationException)
            {
                return Rect.Empty;
            }
        }

        /// <summary>Прямоугольник колонки текста полной настройки в координатах корня
        /// (T109t4) — для проверок «ширина не меньше 0,34 ширины площади» и центра пары.</summary>
        public Rect SceneSetupTextRect()
        {
            try
            {
                return sceneSetupTexts.TransformToAncestor(root).TransformBounds(
                    new Rect(0, 0, sceneSetupTexts.ActualWidth, sceneSetupTexts.ActualHeight));
            }
            catch (InvalidOperationException)
            {
                return Rect.Empty;
            }
        }

        /// <summary>Строка результата полной настройки акцентом (S112, S113, T109t2); пустая строка прячет.</summary>
        public void SetSceneSetupResult(string text)
        {
            sceneSetupResultText = text ?? string.Empty;
            sceneSetupResult.Text = sceneSetupResultText;
            sceneSetupResult.Visibility = sceneSetupResultText.Length > 0 ? Visibility.Visible : Visibility.Hidden;
        }

        /// <summary>Тексты шага места (S128, T110af3a): заголовок («Сместитесь на шаг влево»,
        /// «Сместитесь на шаг вправо», «Вернитесь в центр») и вторая строка («Осталось N см» /
        /// «Стойте на месте») в поле содержания; показывает их шаг Place вместо пары
        /// «макет + колонка», заголовок экрана, шапка и «‹ Главное» — как на других шагах.</summary>
        public void SetSceneSetupPlaceHint(string title, string remaining)
        {
            sceneSetupPlaceTitleText = title ?? string.Empty;
            sceneSetupPlaceTitle.Text = sceneSetupPlaceTitleText;
            sceneSetupPlaceRemainingText = remaining ?? string.Empty;
            sceneSetupPlaceRemaining.Text = sceneSetupPlaceRemainingText;
        }

        /// <summary>Заголовок шага места из последнего SetSceneSetupPlaceHint — для проверок регрессии (S128, T110af3a).</summary>
        public string SceneSetupPlaceTitleText => sceneSetupPlaceTitleText;

        /// <summary>Вторая строка шага места из последнего SetSceneSetupPlaceHint — для проверок регрессии (S128, T110af3a).</summary>
        public string SceneSetupPlaceRemainingText => sceneSetupPlaceRemainingText;

        /// <summary>Строка «Точка N из 5» или «Вернитесь…» шага показов — для регрессии (T110af3c).</summary>
        public string SceneSetupPointLineText => sceneSetupPointLineText;

        /// <summary>Строка состояния шагов полной настройки (S112, S113, T109t2): подсказки,
        /// счётчик углов и точек, итог проверки; ведёт окно. На шаге показов «Точка N из 5»
        /// становится подписью колонки текста верхней полосы — строку подсказки она не занимает
        /// (S112, T110s2; правка первого контура T110s2, T110y3b).</summary>
        public void SetSceneSetupStatus(string text)
        {
            if (CurrentScreen == PreGameScreen.SceneSetup && sceneSetupStep == SceneSetupStep.Points)
            {
                sceneSetupPointLineText = text ?? string.Empty;
                sceneSetupPointLine.Text = sceneSetupPointLineText;
                sceneSetupPointLine.Visibility = sceneSetupPointLineText.Length > 0
                    ? Visibility.Visible
                    : Visibility.Collapsed;
                return;
            }

            SetStatusLine(text);
        }

        /// <summary>Сброс выбора ступени диагонали полной настройки (S112, T109t2): новый вход
        /// предлагает ступень текущей сцены, а не выбор прошлых входов; зовёт окно при открытии.</summary>
        public void ResetSetupDiagonal()
        {
            selectedSetupDiagonal = null;
            if (CurrentScreen == PreGameScreen.SceneSetup)
            {
                RebuildSceneSetup();
            }
        }

        /// <summary>Кнопка звука на экране обучения (S81, T78).</summary>
        public event Action? TutorialSpeakerToggled;

        /// <summary>Учебная кнопка «Нажмите жестом» (S82): окно сверяет с ней нажатия жестом.</summary>
        public Button TutorialPracticeButton => tutorialPracticeButton!;

        /// <summary>Текущий шаг обучения из последнего ShowTutorial (S80).</summary>
        public TutorialStep CurrentTutorialStep => tutorialStep ?? TutorialStep.Point;

        /// <summary>Видимость слоя учебного курсора обучения (S81): показан на шагах Point и Nod,
        /// скрыт на Shake и Stop — для проверок регрессии (редакция 2).</summary>
        public Visibility TutorialCursorVisibility => tutorialCursorLayer.Visibility;

        /// <summary>Заголовок шага обучения — для проверок регрессии (S80, редакция 2).</summary>
        public string TutorialTitleText => tutorialTitle.Text;

        /// <summary>Счёт времени шага «Остановка танца» (S137, T109ze) — для проверок регрессии.</summary>
        public string TutorialHoldText => tutorialHoldText.Text;

        /// <summary>Видимость счёта времени шага остановки — для проверок регрессии (T109ze).</summary>
        public Visibility TutorialHoldVisibility => tutorialHoldText.Visibility;

        /// <summary>Корень жестов: шапка с кнопками и видимый экран до трека; вход: null (S72, S74, S80, T76, T78).</summary>
        public FrameworkElement? GestureRoot => CurrentScreen == PreGameScreen.Login ? null : root;

        /// <summary>«Да» и «нет» головой на экране-вопросе (specs/player/trial-scene.md, S121,
        /// T110b): действия кивка и покачивания — те же обработчики, что у главной и запасной
        /// кнопок экрана; вопроса на экране нет — (null, null).</summary>
        public (Action? Yes, Action? No) HeadAnswer { get; private set; }

        /// <summary>На экране вопрос, ответ дают головой (S121, T110b): есть хоть одно действие.</summary>
        public bool HasHeadAnswer => HeadAnswer.Yes != null || HeadAnswer.No != null;

        /// <summary>Корень экрана предложения показа (S106, trial-dance-flow.md, T109o2) — для
        /// проверок регрессии; экран предложения не показан — null.</summary>
        public FrameworkElement? PreviewOfferRoot => CurrentScreen == PreGameScreen.PreviewOffer ? root : null;

        /// <summary>Текст пояснения блока состояния входа — для проверок регрессии (T89b).</summary>
        public string LoginNoteText => loginNote.Text;

        /// <summary>Корень экрана быстрой проверки сцены (specs/player/trial-scene.md, S114, T109s) —
        /// для проверок регрессии.</summary>
        public Grid SceneCheckRoot => sceneCheckScreen;

        /// <summary>Счётчик точек быстрой проверки («1 из 3») — для проверок регрессии (T109s).</summary>
        public string SceneCheckCounterText => sceneCheckCounter.Text;

        /// <summary>Строка результата быстрой проверки — для проверок регрессии (T109s).</summary>
        public string SceneCheckResultText => sceneCheckResult.Text;

        /// <summary>Кнопка «Позже» быстрой проверки (S114, T109t4): колонка 5 ряда 2, размером
        /// в ячейку — для проверок регрессии.</summary>
        public Button? SceneCheckLaterButton => sceneCheckLaterButton;

        /// <summary>Экран проверки в состоянии «экрана сцены нет» (S114, T110b) — для проверок регрессии.</summary>
        public bool SceneCheckNoScreen => sceneCheckNoScreen;

        /// <summary>Экран проверки в состоянии «ошибка выше допуска» (S114, T110s3) — для проверок регрессии.</summary>
        public bool SceneCheckOverTolerance => sceneCheckOverTolerance;

        /// <summary>Кнопка «Настроить сцену» предложения без экрана (S114, T110b): колонка 4 ряда 2;
        /// вне состояния null — для проверок регрессии.</summary>
        public Button? SceneCheckSetupButton => sceneCheckSetupButton;

        /// <summary>Прямоугольник макета проверки в координатах корня (T109t4): доли точек
        /// проверки и цели окна меряются от него; макет ещё не размечен — Rect.Empty.</summary>
        public Rect SceneCheckViewRect()
        {
            try
            {
                return sceneCheckView.TransformToAncestor(root).TransformBounds(
                    new Rect(0, 0, sceneCheckView.ActualWidth, sceneCheckView.ActualHeight));
            }
            catch (InvalidOperationException)
            {
                return Rect.Empty; // макет ещё не в дереве или не размечен
            }
        }

        /// <summary>Ход быстрой проверки (specs/player/trial-scene.md, S114, T109s): показанная точка
        /// с единицы (итог — 0, счётчик пуст), всего точек и строка результата.</summary>
        public void SetSceneCheck(int shown, int total, string result)
        {
            sceneCheckCounter.Text = shown > 0
                ? shown.ToString(System.Globalization.CultureInfo.InvariantCulture)
                    + " из " + total.ToString(System.Globalization.CultureInfo.InvariantCulture)
                : string.Empty;
            sceneCheckResult.Text = result;
        }

        /// <summary>Экран проверки в состоянии «экрана сцены нет» (specs/player/trial-scene.md,
        /// S114, T110b): истина — предложение «Настроить сцену»/«Позже» с ответом головой (S121);
        /// ложь — обычная проверка точками. Показанный экран перестраивается сразу, строка
        /// состояния зовёт ответить головой. Предложение без экрана заменяет состояние
        /// «ошибка выше допуска» (T110s3).</summary>
        public void SetSceneCheckNoScreen(bool noScreen = true)
        {
            sceneCheckNoScreen = noScreen;
            if (noScreen)
            {
                sceneCheckOverTolerance = false;
            }

            if (CurrentScreen == PreGameScreen.SceneCheck)
            {
                RebuildSceneCheck();
                SetStatusLine(noScreen || sceneCheckOverTolerance ? SceneCheckNoScreenHint : string.Empty);
            }
        }

        /// <summary>Подсказка предложения без экрана в строке состояния (specs/player/trial-labels.md,
        /// «Ответ головой…», S121, T110b).</summary>
        internal const string SceneCheckNoScreenHint = "Кивните: настроить. Покачайте головой: позже";

        /// <summary>Подсказка проверки точками (specs/player/trial-labels.md, «Экраны сцены»,
        /// «Проверка сцены», T110s3): та же надпись в колонке 5 ряда 1.</summary>
        internal const string SceneCheckHoldHint = "Покажите рукой на точки и держите, пока не заполнится кольцо";

        /// <summary>Ход удержания точки проверки (S114, T110s3): доля заполнения кольца 0..1,
        /// как SetSceneSetupHold на шаге показов полной настройки (T110s2).</summary>
        public void SetSceneCheckHold(double progress)
        {
            sceneCheckRingProgress = Math.Max(0.0, Math.Min(1.0, progress));
            ApplySceneCheckRing();
        }

        /// <summary>Экран проверки в состоянии «ошибка выше допуска» (specs/player/trial-scene.md,
        /// S114, T110s3): те же кнопки «Настроить сцену»/«Позже» и ответ головой (S121), что на
        /// варианте без экрана; подсказка, счётчик и результат проверки остаются. Показанный
        /// экран перестраивается сразу, строка состояния зовёт ответить головой.</summary>
        public void SetSceneCheckOverTolerance(bool overTolerance = true)
        {
            sceneCheckOverTolerance = overTolerance;
            if (CurrentScreen == PreGameScreen.SceneCheck)
            {
                RebuildSceneCheck();
                SetStatusLine(overTolerance ? SceneCheckNoScreenHint : string.Empty);
            }
        }

        /// <summary>Подсказка «Параметров сцены» без сцены в строке состояния (S121, T110b).</summary>
        internal const string SceneParamsEmptyHint = "Кивните: настроить сцену";

        /// <summary>Подсвеченная точка на макете экрана (S114, T109s): доли u (0 левый край,
        /// 1 правый) и v (0 низ, 1 верх), как на настоящем экране; позиция пересчитывается
        /// при смене размера макета (T109t4).</summary>
        public void SetSceneCheckPoint(double u, double v)
        {
            sceneCheckPointU = u;
            sceneCheckPointV = v;
            ApplySceneCheckPoint();
        }

        /// <summary>Точка проверки на макете по сохранённым долям (T109t4): с отступом от
        /// краёв на радиус круга; макет ещё не sized — позиция от нуля, пересчитает размер.
        /// Кольцо заполнения стоит вокруг точки (S114, T110s3), как на шаге показов (T110s2).</summary>
        private void ApplySceneCheckPoint()
        {
            var width = sceneCheckView.ActualWidth > 0 ? sceneCheckView.ActualWidth : sceneCheckView.Width;
            var height = sceneCheckView.ActualHeight > 0 ? sceneCheckView.ActualHeight : sceneCheckView.Height;
            if (width <= 0 || height <= 0 || double.IsNaN(width) || double.IsNaN(height))
            {
                return;
            }

            var x = Math.Max(12.0, Math.Min(width - 12.0, sceneCheckPointU * width));
            var y = Math.Max(12.0, Math.Min(height - 12.0, (1.0 - sceneCheckPointV) * height));
            Canvas.SetLeft(sceneCheckPoint, x - 12.0);
            Canvas.SetTop(sceneCheckPoint, y - 12.0);
            Canvas.SetLeft(sceneCheckRingTrack, x - (sceneCheckRingTrack.Width / 2.0));
            Canvas.SetTop(sceneCheckRingTrack, y - (sceneCheckRingTrack.Height / 2.0));
            ApplySceneCheckRing();
        }

        /// <summary>Заполнение кольца удержания проверки (S114, T110s3): дуга с центром в точке,
        /// от верха по часовой; доля 0 — дуги нет, 1 — замкнутая окружность; геометрия та же,
        /// что у кольца шага показов полной настройки (T110s2).</summary>
        private void ApplySceneCheckRing()
        {
            var width = sceneCheckView.ActualWidth > 0 ? sceneCheckView.ActualWidth : sceneCheckView.Width;
            var height = sceneCheckView.ActualHeight > 0 ? sceneCheckView.ActualHeight : sceneCheckView.Height;
            if (width <= 0 || height <= 0 || double.IsNaN(width) || double.IsNaN(height))
            {
                return;
            }

            var radius = sceneCheckRingTrack.Width / 2.0;
            var x = Math.Max(12.0, Math.Min(width - 12.0, sceneCheckPointU * width));
            var y = Math.Max(12.0, Math.Min(height - 12.0, (1.0 - sceneCheckPointV) * height));
            if (sceneCheckRingProgress <= 0.0)
            {
                sceneCheckRing.Visibility = Visibility.Hidden;
                return;
            }

            sceneCheckRing.Visibility = Visibility.Visible;
            var progress = Math.Min(sceneCheckRingProgress, 1.0);
            var sweep = 2.0 * Math.PI * progress;
            var endX = x + (radius * Math.Sin(sweep));
            var endY = y - (radius * Math.Cos(sweep));
            var figure = new PathFigure
            {
                StartPoint = new Point(x, y - radius),
                IsClosed = progress >= 1.0,
            };
            figure.Segments.Add(new ArcSegment
            {
                Point = new Point(endX, endY),
                Size = new Size(radius, radius),
                IsLargeArc = progress > 0.5,
                SweepDirection = SweepDirection.Clockwise,
            });
            sceneCheckRing.StrokeStartLineCap = PenLineCap.Round;
            sceneCheckRing.StrokeEndLineCap = PenLineCap.Round;
            sceneCheckRing.Data = new PathGeometry(new[] { figure });
        }

        /// <summary>Размер макета проверки (T109t4): наибольший прямоугольник 16:9 области
        /// колонок 1-4 от ряда 1 до ряда 2; рамка акцентная 2 пикселя, точка пересчитывается.</summary>
        private void UpdateSceneCheckMockSize()
        {
            var regionWidth = sceneCheckViewHost.ActualWidth;
            var regionHeight = sceneCheckViewHost.ActualHeight;
            if (regionWidth <= 0 || regionHeight <= 0)
            {
                return; // область ещё не размечена
            }

            var mockHeight = Math.Min(regionHeight, regionWidth * 9.0 / 16.0);
            var mockWidth = mockHeight * 16.0 / 9.0;
            sceneCheckFrame.Width = mockWidth;
            sceneCheckFrame.Height = mockHeight;
            ApplySceneCheckPoint();
        }

        /// <summary>Экран быстрой проверки в сетке жестов (S114, T109t4): колонка 5 ряда 1 —
        /// «Покажите рукой на точки и держите, пока не заполнится кольцо» (0,03 высоты площади,
        /// полужирный; T110s3), счётчик (0,023) и результат; колонка 5 ряда 2 — «Позже» размером
        /// в ячейку, цель жеста. Без экрана сцены (S114, T110b): «Экран телевизора ещё не
        /// настроен» и вторая строка, счётчик и результат пусты. При ошибке выше допуска
        /// (S114, T110s3) — те же кнопки «Настроить сцену» и «Позже» с ответом головой (S121).</summary>
        private void RebuildSceneCheck()
        {
            HeadAnswer = (null, null); // обычная проверка точками вопроса не задаёт (S121, T110b)
            void Skip()
            {
                SceneCheckSkipped?.Invoke(); // «Позже» пропускает проверку без записи (S114)
            }

            void OpenSetup()
            {
                SceneSetupRequested?.Invoke(); // «Настроить сцену»: та же полная настройка (S116)
            }

            // поле содержания рамки (T110y3b): макет телевизора в левых трёх слотах, тексты
            // задания в правых двух; полоса — «Позже», при вопросе «Настроить сцену» и «Позже»
            contentPanel.Children.Clear();
            if (!ReferenceEquals(sceneCheckScreen.Parent, contentPanel))
            {
                (sceneCheckScreen.Parent as Panel)?.Children.Remove(sceneCheckScreen);
            }

            contentPanel.Children.Add(sceneCheckScreen);
            ApplySceneFieldColumns(sceneCheckScreen, 3);
            for (var i = sceneCheckScreen.Children.Count - 1; i >= 0; i--)
            {
                if (!ReferenceEquals(sceneCheckScreen.Children[i], sceneCheckViewHost))
                {
                    sceneCheckScreen.Children.RemoveAt(i); // прежний текстовый столбец: макет остаётся
                }
            }

            var info = new StackPanel
            {
                VerticalAlignment = VerticalAlignment.Center,
                IsHitTestVisible = false, // тексты целей жеста не создают
            };
            sceneCheckHint = GameStyle.MakeText(
                sceneCheckNoScreen ? "Экран телевизора ещё не настроен" : SceneCheckHoldHint,
                sceneCheckHintPx, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
            sceneCheckHint.TextWrapping = TextWrapping.Wrap;
            info.Children.Add(sceneCheckHint);
            if (sceneCheckNoScreen)
            {
                var second = GameStyle.MakeText(
                    "Настройте его один раз рукой, это займёт пару минут",
                    sceneCheckInfoPx, GameStyle.Solid(GameStyle.DimColor));
                second.TextWrapping = TextWrapping.Wrap;
                second.Margin = new Thickness(0, 8, 0, 0);
                info.Children.Add(second);
            }

            sceneCheckCounter = GameStyle.MakeText(string.Empty, sceneCheckInfoPx, GameStyle.Solid(GameStyle.DimColor));
            sceneCheckCounter.Margin = new Thickness(0, 8, 0, 0);
            info.Children.Add(sceneCheckCounter);
            sceneCheckResult = GameStyle.MakeText(string.Empty, sceneCheckInfoPx, GameStyle.Solid(GameStyle.TextColor));
            sceneCheckResult.TextWrapping = TextWrapping.Wrap;
            sceneCheckResult.Margin = new Thickness(0, 16, 0, 0);
            info.Children.Add(sceneCheckResult);
            Grid.SetColumn(info, 2); // правый блок поля: два слота (T110y3b)
            sceneCheckScreen.Children.Add(info);
            if (ReferenceEquals(sceneCheckViewHost.Parent, sceneCheckScreen))
            {
                Grid.SetColumn(sceneCheckViewHost, 0); // левые три слота под макет (T110y3b)
            }

            sceneCheckSetupButton = null;
            sceneCheckLaterButton = null;
            if (sceneCheckNoScreen || sceneCheckOverTolerance)
            {
                SetBand(false,
                    new BandItem("Настроить сцену", (Action)OpenSetup),
                    new BandItem("Позже", (Action)Skip));
                sceneCheckSetupButton = FindBandButton("Настроить сцену");
                sceneCheckLaterButton = FindBandButton("Позже");
                // вопрос «настроить сцену?»: кивок — настроить, покачивание — позже
                // (S114, S121, T110b; при ошибке выше допуска — T110s3)
                HeadAnswer = (OpenSetup, Skip);
            }
            else
            {
                SetBand(false, new BandItem("Позже", (Action)Skip));
                sceneCheckLaterButton = FindBandButton("Позже");
            }
        }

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

        /// <summary>Колонки поля экрана сцены в рамке (T110y3b): левый блок — firstLeft слотов
        /// ряда содержания StripMath.Row(5, W, H, false) с их зазорами, зазор до правого блока,
        /// правый блок — слоты 4-5; поля от левого края первого слота до правого края пятого.
        /// Проверка сцены: слоты 1-3 под макет, 4-5 под тексты; параметры сцены: блоки по два
        /// слота. Зовут RebuildSceneCheck, RebuildSceneParams и UpdateGridMetrics.</summary>
        private void ApplySceneFieldColumns(Grid grid, int firstLeft)
        {
            var width = root.ActualWidth;
            var height = LayoutHeight;
            if (width <= 0 || height <= 0)
            {
                return; // площадь ещё не размечена
            }

            var slots = StripMath.Row(5, width, height, false);
            grid.RowDefinitions.Clear(); // прежние ряды сетки не должны дробить поле
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Clear();
            grid.ColumnDefinitions.Add(new ColumnDefinition
            {
                Width = new GridLength(slots[firstLeft - 1].Right - slots[0].X), // левые слоты с зазорами
            });
            grid.ColumnDefinitions.Add(new ColumnDefinition
            {
                Width = new GridLength(slots[3].X - slots[firstLeft - 1].Right), // зазор между блоками
            });
            grid.ColumnDefinitions.Add(new ColumnDefinition
            {
                Width = new GridLength(slots[4].Right - slots[3].X), // правый блок: два слота и зазор
            });
            grid.Margin = new Thickness(slots[0].X, 0, width - slots[4].Right, 0);
        }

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

        /// <summary>Число исполнений связки из последнего SetTakes (S145, T109lc): один — кнопок
        /// исполнений нет.</summary>
        public int TakesCount => takes.Count;

        /// <summary>Текст строки состояния карточки записи или экрана «Ракурс» (S145, S146, T109lc):
        /// название, сложность, исполнение и ракурс; для проверок регрессии.</summary>
        public string RecordStatusText => recordStatusText;

        /// <summary>Текст строки подсказки внизу рамки (T110y3f): то, что видно игроку после
        /// подстановки подсказки жестов; для безоконных проверок шагов полной настройки.</summary>
        internal string StatusLineText => statusHint.Text;

        /// <summary>Кнопка «Ракурс ›» ряда 1 карточки записи (S145, T109lc); карточки нет — null.</summary>
        public Button? RecordCameraButton => cameraCardButton;

        /// <summary>Кнопка «‹» исполнений ряда 2 (S145, T109lc): первого исполнения нет — null.</summary>
        public Button? TakePrevButton => takePrevButton;

        /// <summary>Кнопка «›» исполнений ряда 2 (S145, T109lc): одного исполнения нет — null.</summary>
        public Button? TakeNextButton => takeNextButton;

        /// <summary>Доступные положения ракурса из последнего SetCameraPositions (S146, T109lc).</summary>
        public IReadOnlyList<int> CameraPositions => cameraPositions;

        /// <summary>Число кнопок положений на экране «Ракурс» (S146, T109lc): с видео — положения
        /// с файлом, без видео — все девять.</summary>
        /// <summary>Число доступных положений «Ракурса» (S146, T110y2): все положения списка,
        /// не только страницы — «Положений: N» и регрессия считают весь список.</summary>
        public int CameraButtonCount => cameraPositions.Count;

        /// <summary>Заголовки карточек показанной страницы в порядке — для проверок регрессии
        /// (T98, пункт 10); перестраивает RebuildRecords.</summary>
        public IReadOnlyList<string> CardTitles => cardTitles;

        /// <summary>Показанная страница карточек записей с нуля — для проверок регрессии
        /// (S144; T98, пункт 10); листание у края (S149, T110y3a).</summary>
        public int RecordsPage => recordsPage;

        /// <summary>Число страниц карточек открытой вкладки — для проверок регрессии
        /// (S144; T98, пункт 10; T110y3a).</summary>
        public int RecordsPageCount => PageCount();

        /// <summary>Строка «Слева: …» входа вдвоём — для проверок регрессии (T107c); входа вдвоём нет — пусто.</summary>
        public string LoginDuoLeftLine => duoLeftLine.Text;

        /// <summary>Строка «Справа: …» входа вдвоём — для проверок регрессии (T107c).</summary>
        public string LoginDuoRightLine => duoRightLine.Text;

        /// <summary>Кнопка «Играть вдвоём» входа вдвоём; не показана — null (T107c).</summary>
        public Button? LoginDuoPlayButton => duoLoginOn && duoPlayButton.Visibility == Visibility.Visible ? duoPlayButton : null;

        /// <summary>Кнопка «Да, вдвоём» вопроса входа; вопрос не показан — null (trial-duel-change, T110z1).</summary>
        public Button? LoginDuoConfirmButton => loginDuoConfirmOffer && !duoLoginOn
            && duoConfirmButton.Visibility == Visibility.Visible ? duoConfirmButton : null;

        /// <summary>Кнопка «Нет, один» вопроса входа; вопрос не показан — null (trial-duel-change, T110z1).</summary>
        public Button? LoginDuoDeclineButton => loginDuoConfirmOffer && !duoLoginOn
            && duoDeclineButton.Visibility == Visibility.Visible ? duoDeclineButton : null;

        /// <summary>Заголовок вопроса «Играем вдвоём?» — для проверок (trial-duel-change, T110z1);
        /// вопрос не показан — пусто.</summary>
        public string LoginDuoConfirmHeading => loginDuoConfirmOffer && !duoLoginOn && !remeasureMode
            ? loginHeading.Text
            : string.Empty;

        /// <summary>Подсказка вопроса «Играем вдвоём?» — для проверок (trial-duel-change, T110z1);
        /// вопрос не показан — пусто.</summary>
        public string LoginDuoConfirmNote => loginDuoConfirmOffer && !duoLoginOn && !remeasureMode
            ? loginNote.Text
            : string.Empty;

        /// <summary>Кнопка «Войти одному» левого места; входа вдвоём нет — null (T107c).</summary>
        public Button? LoginDuoLeftSoloButton => duoLoginOn ? duoLeftSoloButton : null;

        /// <summary>Режим входа вдвоём: сцена и блок состояния на две строки (trial-duel, раздел 4, T107c2).</summary>
        public bool LoginDuoMode => duoLoginOn;

        /// <summary>Показан вопрос «Играем вдвоём?» на одиночном входе (trial-duel-change, T110z1):
        /// в режиме вдвоём и в перезаписи мерок вопрос не рисуется.</summary>
        public bool LoginDuoConfirmOffer => loginDuoConfirmOffer && !duoLoginOn && !remeasureMode;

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

        /// <summary>Кнопка ряда входа по тексту подписи (T110z4, проверки ряда): null, если такой нет.</summary>
        public Button? LoginButtonByText(string text)
        {
            return FindDuoButton(loginButtons, text);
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

        /// <summary>Границы экрана входа в координатах корня экранов до трека (T110g2) — для
        /// проверок «панели целиком в площади» и «строки и кнопки внутри площади»; экрана нет
        /// в дереве — пустой прямоугольник.</summary>
        public Rect LoginScreenBounds => LoginElementBounds(loginScreen);

        /// <summary>Границы блока состояния входа в координатах корня (T110g2) — для проверки
        /// «блок состояния входа вдвоём правее сцены и не наезжает на неё».</summary>
        public Rect LoginStateBounds => LoginElementBounds(loginState);

        /// <summary>Границы строк мест и кнопок входа вдвоём в координатах корня (T110g2) —
        /// для проверки «строки мест и кнопки входа вдвоём внутри площади».</summary>
        public Rect LoginDuoRowsBounds => LoginElementBounds(loginDuoPanel);

        /// <summary>Границы подписи и рамки панели «Эталон» в координатах корня (T110g2) —
        /// для проверки «подписи и рамки не обрезаны».</summary>
        public Rect LoginLeaderLabelBounds => LoginElementBounds(loginLeaderLabel);

        public Rect LoginLeaderFrameBounds => LoginElementBounds(loginLeaderFrame);

        /// <summary>Границы подписи и рамки панели «Вы» в координатах корня (T110g2) —
        /// для проверки «подписи и рамки не обрезаны».</summary>
        public Rect LoginUserLabelBounds => LoginElementBounds(loginUserLabel);

        public Rect LoginUserFrameBounds => LoginElementBounds(loginUserFrame);

        /// <summary>Границы элемента входа в координатах корня экранов до трека (T110g2):
        /// прямоугольник фактического размера; элемент ещё не в дереве (старт окна) — пустой.</summary>
        private Rect LoginElementBounds(FrameworkElement element)
        {
            try
            {
                return element.TransformToAncestor(root).TransformBounds(new Rect(element.RenderSize));
            }
            catch (InvalidOperationException)
            {
                return Rect.Empty; // элемент ещё не в дереве: границ нет
            }
        }

        /// <summary>Холст панели «Эталон» входа (S122, T110g) — для проверок раскладки.</summary>
        public GhostCanvas LoginLeaderScene => loginLeaderScene;

        /// <summary>Холст панели «Вы» входа (S122, T110g) — для проверок раскладки.</summary>
        public GhostCanvas LoginUserScene => loginUserScene;

        /// <summary>Видимость спокойного текста «Встаньте перед сенсором» в панели «Вы»
        /// (S122, T110g) — для проверок раскладки.</summary>
        public Visibility LoginStandTextVisibility => loginStandText.Visibility;

        /// <summary>Число колонок экрана входа (S122, T110g): три — «Эталон», блок состояния, «Вы».</summary>
        public int LoginColumnCount => loginScreen.ColumnDefinitions.Count;

        /// <summary>Сцена обучения жестам (S80-S82, T78) — для проверки переключателя S123 (T110g).</summary>
        public GhostCanvas TutorialScene => tutorialScene;

        /// <summary>Кнопка «Один» ряда 2 карточки записи (S145, T109lc); при duo видна, вне duo скрыта.</summary>
        public Button? PlayersOneButton => playersOneButton;

        /// <summary>Кнопка «Вдвоём» ряда 2 карточки записи (S145, T109lc); при duo видна, вне duo скрыта.</summary>
        public Button? PlayersTwoButton => playersTwoButton;

        /// <summary>Текст плашки профиля в шапке (T107c): при duo — имена обоих, иначе имя текущего профиля.</summary>
        public string ProfilePlateText => profilePlateText;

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

            var dots = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 32, 0, 0) };
            for (var i = 0; i < tutorialDots.Length; i++)
            {
                var dot = new Ellipse { Width = 10, Height = 10, Margin = new Thickness(4) };
                tutorialDots[i] = dot;
                dots.Children.Add(dot);
            }

            tutorialInfoPanel.Children.Add(dots);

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

        /// <summary>Готовит карточку записи (S145, T109lc): два ряда целей строит RebuildRecord
        /// при показе, сведения читает строка состояния.</summary>
        public void SetRecord(RecordEntry entry)
        {
            currentRecord = entry;
            if (CurrentScreen == PreGameScreen.Record)
            {
                RebuildRecord(); // карточка уже показана (смена исполнения): ряды перестраиваются
            }

            SetBreadcrumbs();
        }

        /// <summary>Исполнения карточки записи (T95, раздел 7; S145, T109lc): запоминает исполнения
        /// связки и текущее; больше одного — кнопки «‹»/«›» ряда 2. Зовётся после SetRecord.</summary>
        public void SetTakes(IReadOnlyList<RecordEntry> takes, RecordEntry current)
        {
            this.takes = takes;
            takeCurrent = current;
            if (CurrentScreen == PreGameScreen.Record)
            {
                RebuildRecord();
            }
        }

        /// <summary>Подсветка ступеней скорости карточки (S92, T93; S145, T109lc): окно зовёт при
        /// построении карточки и при любой смене скорости — кнопка ряда, голос, ползунок отладки.
        /// Карточки нет — только запоминает скорость для следующей сборки.</summary>
        public void SetSpeed(double speed)
        {
            shownSpeed = speed;
            if (CurrentScreen == PreGameScreen.Record)
            {
                ApplySpeedHighlight();
            }
        }

        /// <summary>Подсветка ступеней скорости из запомненного: выбранная на акценте, остальные
        /// второстепенные; скорость вне ступеней — не подсвечена ни одна.</summary>
        private void ApplySpeedHighlight()
        {
            foreach (var button in recordSpeedButtons)
            {
                if (button.Content is TextBlock label && SpeedStepOf(label.Text) is double step)
                {
                    MarkTargetSelected(button, shownSpeed != null && Math.Abs(step - shownSpeed.Value) <= 0.01);
                }
            }
        }

        /// <summary>Скорость ступени по подписи кнопки («0,5×» — 0.5); чужой текст — null.</summary>
        private static double? SpeedStepOf(string text)
        {
            foreach (var (stepText, stepSpeed) in RecordSpeedSteps)
            {
                if (stepText == text)
                {
                    return stepSpeed;
                }
            }

            return null;
        }

        /// <summary>Доступные положения ракурса карточки (S146, T109lc): окно зовёт при открытии
        /// карточки и смене исполнения; с видео только положения с файлом. Экран «Ракурс»
        /// перестраивается, если показан.</summary>
        public void SetCameraPositions(IReadOnlyList<int> positions)
        {
            if (positions.Count > 0)
            {
                cameraPositions = positions;
            }
            else
            {
                var all = new List<int>();
                for (var i = 1; i <= 9; i++)
                {
                    all.Add(i);
                }

                cameraPositions = all; // список пуст: все девять положений доступны
            }

            if (CurrentScreen == PreGameScreen.Camera)
            {
                RebuildCamera();
            }
        }

        /// <summary>Ракурс карточки записи (раздел 13, T108c; S145, S146, T109lc): окно зовёт при
        /// открытии карточки, смене исполнения, выборе на экране «Ракурс», голосе и смене
        /// оформления; карточки нет — только запоминает значения для следующей сборки, как SetSpeed.</summary>
        public void SetViewCamera(string camera, int availableCount, bool gameForm)
        {
            shownViewCamera = camera;
            shownViewAvailable = availableCount;
            shownViewGameForm = gameForm;
            ApplyViewCamera();
        }

        /// <summary>Число ракурсов эталона и второй ракурс (S130, S134, T109zc2): окно зовёт при
        /// старте, выборе на экране «Ракурсы эталона», положении второго вида, голосе; помнит
        /// значения, один ракурс закрывает ряд второго вида, показанные экраны «Ракурс»
        /// и «Ракурсы эталона» перестраиваются.</summary>
        public void SetViewsState(int viewCount, string secondCamera)
        {
            var count = viewCount == 2 ? 2 : 1;
            if (count == 1)
            {
                secondRowOpen = false; // один ракурс: ряда второго вида нет
            }

            shownViewCount = count;
            shownSecondCamera = secondCamera;
            if (CurrentScreen == PreGameScreen.Camera)
            {
                BuildCameraPositionRows();
                UpdateRecordStatusLine();
            }
            else if (CurrentScreen == PreGameScreen.Views)
            {
                RebuildViews(); // подсветка выбранного числа и «Второй ›» при двух ракурсах (S146)
            }
        }

        /// <summary>Открыть ряд второго ракурса на экране «Ракурс» (S146, T109zc2): зовут окно
        /// для снимка camera-view-second и кнопка «Второй ›» экрана «Ракурсы эталона».</summary>
        public void OpenSecondRow()
        {
            secondRowOpen = true;
            if (CurrentScreen == PreGameScreen.Camera)
            {
                BuildCameraPositionRows();
                UpdateRecordStatusLine();
            }
        }

        /// <summary>«‹ Назад» и «нет» головой с экрана «Ракурс» (S146, T109zc2): из ряда второго
        /// ракурса — в основной ряд, из основного — на карточку записи.</summary>
        public void CameraRowBack()
        {
            if (secondRowOpen)
            {
                secondRowOpen = false; // возврат в основной ряд, число ракурсов не меняется
                BuildCameraPositionRows();
                UpdateRecordStatusLine();
                return;
            }

            Show(PreGameScreen.Record); // из основного ряда — на карточку записи (S146)
        }

        /// <summary>Подсветка экрана «Ракурс» и строка состояния карточки из запомненного (S146).
        /// В ряду второго ракурса подсвечивается положение второго вида (T109zc).</summary>
        private void ApplyViewCamera()
        {
            if (CurrentScreen == PreGameScreen.Camera)
            {
                var number = ViewCameraNumber(
                    shownViewCount == 2 && secondRowOpen ? shownSecondCamera : shownViewCamera);
                foreach (var pair in cameraButtons)
                {
                    MarkTargetSelected(pair.Value, pair.Key == number);
                }
            }

            if (CurrentScreen == PreGameScreen.Record || CurrentScreen == PreGameScreen.Camera)
            {
                UpdateRecordStatusLine();
            }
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
            if (CurrentScreen == PreGameScreen.ProfileEdit && bandButtons.Count > 1)
            {
                // «Перезаписать мерки» в полосе «Изменить» (S147, T110y2): доступна при сенсоре
                var remeasure = bandButtons[1];
                remeasure.IsEnabled = running && editingProfileId != null;
                remeasure.Opacity = remeasure.IsEnabled ? 1.0 : 0.4;
            }

            if (CurrentScreen == PreGameScreen.Login)
            {
                UpdateLogin();
            }
        }

        /// <summary>Холст панели входа (S122, T110g): настройки прежней сцены 420 на 520
        /// (S63, T72a) — без пола, сетки, подписей и стрелки направления; вид задаёт
        /// SetRitualScene; фигура человека рисуется у корня эталона (S123).</summary>
        private static GhostCanvas MakeLoginSceneCanvas()
        {
            var canvas = new GhostCanvas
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
                UserAtReferenceRoot = true,
            };
            canvas.SetLengths(GhostLengths.FromLeg(0.85));
            canvas.SetGroundShift(0);
            return canvas;
        }

        /// <summary>Холст панели «Вы» со спокойным текстом «Встаньте перед сенсором» поверх
        /// (S122, T110g): текст виден, только когда кадра игрока нет; видимость ведёт SetRitualScene.</summary>
        private Grid BuildLoginUserSceneHost()
        {
            var host = new Grid();
            host.Children.Add(loginUserScene);
            loginStandText = GameStyle.MakeText("Встаньте перед сенсором", 15, GameStyle.Solid(GameStyle.DimColor));
            loginStandText.HorizontalAlignment = HorizontalAlignment.Center;
            loginStandText.VerticalAlignment = VerticalAlignment.Center;
            loginStandText.TextWrapping = TextWrapping.Wrap;
            loginStandText.TextAlignment = TextAlignment.Center;
            loginStandText.Margin = new Thickness(24);
            loginStandText.IsHitTestVisible = false; // текст поверх холста, целей жеста не даёт (S74)
            host.Children.Add(loginStandText);
            return host;
        }

        /// <summary>Панель входа (S122, T110g): подпись «Эталон»/«Вы» шрифтом заголовков блока
        /// входа над рамкой; панель по центру колонки. Подпись отдаётся наружу (T110g2):
        /// высоту подписи снимает UpdateLoginPanelSizes.</summary>
        private static StackPanel MakeLoginScenePanel(string caption, Border frame, out TextBlock label)
        {
            label = GameStyle.MakeText(caption, 24, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
            label.HorizontalAlignment = HorizontalAlignment.Center;
            label.Margin = new Thickness(0, 0, 0, 6);
            var panel = new StackPanel
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
            };
            panel.Children.Add(label);
            panel.Children.Add(frame);
            return panel;
        }

        /// <summary>Ширина и высота панелей входа (S122, T110g, T110g2): обе панели равны друг другу
        /// и вписываются с блоком состояния не уже 440 в ширину входа; шире 420 панели не растут.
        /// Высота холстов — не больше 520 и не больше высоты строк 2-6 экрана входа (83 из 100 долей)
        /// за вычетом подписи с её отступом 6, полей холста 24 сверху и снизу, рамки 1 и полей рамки
        /// 12 сверху и снизу, чтобы подписи и обе рамки были видны целиком. Вход ещё не размечен —
        /// панели остаются 420 на 520.</summary>
        private void UpdateLoginPanelSizes()
        {
            var total = loginScreen.ActualWidth;
            var totalHeight = loginScreen.ActualHeight;
            if (total <= 0 || totalHeight <= 0)
            {
                return;
            }

            const double panelChrome = (2 * 24) + 2 + (2 * 12); // поля холста 24, рамка 1, поля рамки 12
            const double stateChrome = 2 * 24; // поля блока состояния
            const double stateMinWidth = 440; // блок состояния не уже (S122, T110g)
            var width = Math.Floor(Math.Min(420.0,
                Math.Max(0.0, total - (stateMinWidth + stateChrome) - (2 * panelChrome)) / 2.0));
            loginLeaderScene.Width = width;
            loginUserScene.Width = width;

            // высота холстов (T110g2, S122): подписи и рамки панелей целиком в высоте строк 2-6
            const double rowsShare = 83.0 / 100.0; // строки 2-6 входа: 83 из 100 долей высоты
            const double panelHeightChrome = 6 + (2 * 24) + 2 + (2 * 12); // отступ подписи 6, поля холста 24, рамка 1, поля рамки 12
            var labelHeight = Math.Max(loginLeaderLabel.ActualHeight, loginUserLabel.ActualHeight);
            if (labelHeight <= 0)
            {
                labelHeight = 32; // подпись 24 пт до первой разметки: оценка высоты строки
            }

            var height = Math.Floor(Math.Min(520.0,
                Math.Max(0.0, (totalHeight * rowsShare) - labelHeight - panelHeightChrome)));
            loginLeaderScene.Height = height;
            loginUserScene.Height = height;
            if (ritualLeader != null)
            {
                ApplyLoginSceneView(); // ось корня по центру новой ширины (S122, T110g)
            }
        }

        /// <summary>Статичный вид обеих панелей входа (S122, T110g): одинаковый масштаб, линия пола
        /// и ось корня по центру холста — фигуры обеих панелей одного размера и одной высоты над полом.
        /// Масштаб и пол считаются по фактической высоте холста, а не от прежней сцены 520 (T110g2).</summary>
        private void ApplyLoginSceneView()
        {
            var sceneHeight = loginLeaderScene.Height;
            if (double.IsNaN(sceneHeight) || sceneHeight <= 0)
            {
                sceneHeight = 520; // до разметки: прежняя сцена 420 на 520 (S63, T72a)
            }

            var centerX = loginUserScene.Width / 2.0;
            loginLeaderScene.SetStaticView((sceneHeight * 0.84) / 1.9, sceneHeight * 0.92, centerX);
            loginUserScene.SetStaticView((sceneHeight * 0.84) / 1.9, sceneHeight * 0.92, centerX);
        }

        /// <summary>
        /// Сцена входа (specs/player/trial-pre-game.md, S63, T72a, S122, T110g): призрак-руководитель
        /// в панели «Эталон», силуэт человека в панели «Вы», счёт руководителя. Руководитель подаётся
        /// в оба холста (в панели «Вы» он невидим и задаёт камеру), человек — только в панель «Вы»;
        /// в панели «Эталон» игрока нет. Один статичный вид: фигура ростом 1,9 м вписана в высоту
        /// сцены с полями 8 процентов, пол на 92 процентах высоты, камера на корне призрака
        /// по центру холста. Без кадра человека в панели «Вы» виден спокойный текст «Встаньте
        /// перед сенсором».
        /// </summary>
        public void SetRitualScene(CanonicalFrame leader, CanonicalFrame? user, int count, string caption)
        {
            loginLeaderScene.SetReference(leader);
            loginLeaderScene.SetUser(null, null); // в панели «Эталон» игрока нет (S122, T110g)
            loginUserScene.SetReference(leader); // невидимый эталон: цель камеры, ReferenceOpacity 0
            loginUserScene.SetUser(user, null);
            ritualLeader = leader;
            ApplyLoginSceneView();
            loginStandText.Visibility = user == null ? Visibility.Visible : Visibility.Collapsed;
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
            loginLeaderPanel.Visibility = on ? Visibility.Collapsed : Visibility.Visible;
            loginUserPanel.Visibility = on ? Visibility.Collapsed : Visibility.Visible;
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
            HeadAnswer = (null, null); // уход с входа вдвоём: ответ голосом без места снят (T110aa)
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

        /// <summary>Вопрос «Играем вдвоём?» на одиночном входе (trial-duel-change, T110z1, S1):
        /// в кадре двое и больше, счёт одного не окончен, явного ответа ещё не было. Повторный
        /// вызов с тем же значением ничего не меняет.</summary>
        public void SetDuoConfirmOffer(bool on)
        {
            if (loginDuoConfirmOffer == on)
            {
                return;
            }

            loginDuoConfirmOffer = on;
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

            // ответ голосом без места (T110aa, S23): «да» и «нет» идут в окно, адресата и
            // однозначность решает правило ответов (DuoLoginAnswers.Decide)
            void VoiceYes()
            {
                DuoAnswerRequested?.Invoke(true);
            }

            void VoiceNo()
            {
                DuoAnswerRequested?.Invoke(false);
            }

            HeadAnswer = (VoiceYes, VoiceNo);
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
            // вопрос «Играем вдвоём?» (trial-duel-change, T110z1, S1): показан вместо блока
            // состояния — цифра счёта, полоса прогресса и подсказка окна не рисуются; в режиме
            // перезаписи мерок вопроса нет
            if (LoginDuoConfirmOffer)
            {
                loginDuoPanel.Visibility = Visibility.Collapsed;
                loginProgress.Visibility = Visibility.Collapsed;
                loginButtons.Visibility = Visibility.Visible;
                loginHeading.Text = "В кадре двое. Играем вдвоём?";
                loginNote.Text = "Кивните — да, покачайте головой — нет. Поодиношке — пусть второй выйдет из кадра";
                loginDigit.Text = string.Empty;
                loginDigitCaption.Text = string.Empty;
                if (loginProgress.Child is Border confirmFill)
                {
                    confirmFill.Width = 0;
                }

                RebuildLoginButtons(false, false);
                return;
            }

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
            else if (phase == RitualPhase.TimedOut)
            {
                // таймаут (specs/player/trial-scene.md, S111, T109s): ритуал перезапустится сам через
                // 1,5 секунды, подсказка зовёт встать в кадр и повторить — и при узнавании по стойке тоже;
                // кнопки «Повторить» больше нет
                loginNote.Text = ritualHint.Length > 0 ? ritualHint : "Встаньте в кадр и повторите";
            }
            else if (known)
            {
                loginNote.Text = string.Empty; // вход выполнится сам через две секунды (S60); кивок входит сразу (S121)
            }
            else if (suggest)
            {
                // ответ головой (S121, T110b; specs/player/trial-labels.md, «Ответ головой…»):
                // слот один — подсказка одной строкой, перенос ведёт ширина
                loginNote.Text = "Кивните: это я. Покачайте головой: другой профиль";
            }
            else if (phase == RitualPhase.Done)
            {
                // вторая строка — ответ головой этого состояния (T110z4): кивок «Новый профиль»,
                // покачивание «Выбрать профиль», те же действия, что у кнопок ряда
                loginNote.Text = "Создайте профиль или выберите из списка"
                    + "\nКивните — новый профиль, покачайте головой — выбрать из списка";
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
        /// в режиме перезаписи мерок добавляется «Отмена». После ритуала при узнавании
        /// или предложении задаёт ответ головой (S121, T110b) теми же действиями.</summary>
        private void RebuildLoginButtons(bool known, bool suggest)
        {
            // ключ состояния ряда (T110z4): тот же — выходим, не трогая ряд и HeadAnswer, иначе
            // SetRitual каждым тиком заменял бы кнопку под мышью новой и клик не завершался
            var key = $"{ritualState.Phase}|{known}|{suggest}|{sensorRunning}|{duoJoinOffer}|{LoginDuoConfirmOffer}|{remeasureMode}";
            if (key == loginButtonsKey)
            {
                return;
            }

            loginButtonsKey = key;
            loginButtons.Children.Clear();
            HeadAnswer = (null, null); // вопроса нет, пока его не поставит ветка после ритуала (S121)
            // вопрос «Играем вдвоём?» (trial-duel-change, T110z1, S1): в ряду две кнопки, других
            // кнопок входа нет; ответ головой — те же действия (S121): кивок «Да, вдвоём»,
            // покачивание «Нет, один»
            if (LoginDuoConfirmOffer)
            {
                void Confirm()
                {
                    DuoConfirmRequested?.Invoke(); // «Да, вдвоём»: вход вдвоём ведёт окно (T110z1)
                }

                void Decline()
                {
                    DuoDeclineRequested?.Invoke(); // «Нет, один»: вопрос закрывается (T110z1, S13)
                }

                HeadAnswer = (Confirm, Decline);
                duoConfirmButton.Visibility = Visibility.Visible;
                duoDeclineButton.Visibility = Visibility.Visible;
                loginButtons.Children.Add(duoConfirmButton);
                loginButtons.Children.Add(duoDeclineButton);
                return;
            }

            void Accept()
            {
                LoginAccepted?.Invoke(); // «Это я» (S58, T72a)
            }

            void PickProfile()
            {
                ProfileOpened?.Invoke(); // «Выбрать профиль» (S67)
            }

            var phase = ritualState.Phase;
            if (phase == RitualPhase.Done)
            {
                if (known)
                {
                    HeadAnswer = (Accept, null); // кивок входит сразу, не дожидаясь двух секунд (S121)
                    AddLoginButton(GameStyle.MakePrimaryButton("Это я", 180), Accept);
                }
                else if (suggest)
                {
                    HeadAnswer = (Accept, PickProfile); // кивок «Это я», покачивание «Выбрать профиль» (S121)
                    AddLoginButton(GameStyle.MakePrimaryButton("Это я", 180), Accept);
                    AddLoginButton(GameStyle.MakeSecondaryButton("Выбрать профиль", 200), PickProfile);
                    AddLoginButton(GameStyle.MakeSecondaryButton("Новый профиль", 200), OpenNewProfileScreen);
                }
                else
                {
                    // без совпадения тоже есть ответ головой (T110z4): кивок «Новый профиль»,
                    // покачивание «Выбрать профиль» — те же действия, что у кнопок ряда
                    HeadAnswer = (OpenNewProfileScreen, PickProfile);
                    AddLoginButton(GameStyle.MakePrimaryButton("Новый профиль", 200), OpenNewProfileScreen);
                    AddLoginButton(GameStyle.MakeSecondaryButton("Выбрать профиль", 200), PickProfile);
                }
            }
            else if (phase == RitualPhase.TimedOut)
            {
                // «Повторить» больше нет (specs/player/trial-scene.md, S111, T109s): через 1,5 секунды
                // ритуал начинается сам; «Это я» и «Выбрать профиль» остаются — выбор, кем входить,
                // после выбора нужен пройденный ритуал (узнавание по меркам, как раньше)
                if (known || suggest)
                {
                    HeadAnswer = (Accept, suggest ? (Action?)PickProfile : null);
                    AddLoginButton(GameStyle.MakePrimaryButton("Это я", 180), Accept);
                }
                else
                {
                    // таймаут без совпадения: и кивок, и покачивание открывают выбор профиля (T110z4)
                    HeadAnswer = (PickProfile, PickProfile);
                }

                AddLoginButton(GameStyle.MakeSecondaryButton("Выбрать профиль", 200), PickProfile);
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
        /// trial-duel, раздел 4, T107c2): экран «Изменить» в режиме создания; «Отмена» и
        /// «‹ Назад» закрывают экраны профилей (окно ведёт на вход), событие наружу не уходит (S67, T71).</summary>
        public void OpenNewProfileScreen()
        {
            OpenProfileEditor(null, PreGameScreen.Profile, closes: true);
            Show(PreGameScreen.ProfileEdit);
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

            // счёт времени шага «Остановка танца» (S137, T109ze): виден только на этом шаге
            tutorialHoldText.Visibility = step == TutorialStep.Stop ? Visibility.Visible : Visibility.Collapsed;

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

        /// <summary>Экран обучения (раскладка trial-layout-gesture.md, «Обучение», T109ze; рамка
        /// редакции 3, T110y3a): в поле содержания — наставник с призраком и колонка текста
        /// шага (заголовок, подсказка, точки шагов — прежние элементы и та же логика показа),
        /// целей они не дают; полоса — «Пропустить» и учебная кнопка «Нажмите жестом» (вторая
        /// только в шаге кивка, S82 — состав полосы ведёт RebuildTutorialPanel).</summary>
        private void RebuildTutorial()
        {
            contentPanel.Children.Clear();
            contentRowElements.Clear();
            contentRowButtons.Clear();
            contentRowLabel = null;
            cardsRowElements.Clear();
            // наставник и колонка текста в поле содержания (правило перевоза: отвязать от
            // прежнего хозяина — корня прежней рамки и ряда 1 — перед добавлением)
            DetachFromParent(tutorialMentorPanel);
            contentPanel.Children.Add(tutorialMentorPanel);
            DetachFromParent(tutorialInfoPanel);
            tutorialInfoPanel.VerticalAlignment = VerticalAlignment.Center;
            PlaceTutorialColumn(); // колонка справа от панели уже при первом показе (T110y3e)
            contentPanel.Children.Add(tutorialInfoPanel);
            RebuildTutorialPanel(); // тексты шага, точки и состав полосы
        }

        /// <summary>Полоса обучения (T110y3a): «Пропустить» всегда, «Нажмите жестом» только
        /// в шаге кивка (S82), иначе одна кнопка. Кнопки построены в конструкторе и держатся
        /// ссылками окна и проверками жестов, поэтому собирает их SetBandButtons.</summary>
        private void PlaceTutorialBand()
        {
            var step = tutorialStep ?? TutorialStep.Point;
            if (step == TutorialStep.Nod)
            {
                SetBandButtons(tutorialSkipButton!, tutorialPracticeButton!);
            }
            else
            {
                SetBandButtons(tutorialSkipButton!);
            }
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

            // учебная кнопка только на шаге кивка (S82, редакция 2): состав полосы (T110y3a)
            tutorialPracticeButton!.Visibility = step == TutorialStep.Nod
                ? Visibility.Visible
                : Visibility.Collapsed;
            PlaceTutorialBand();
        }

        /// <summary>Колонка текста шага обучения (T110y3e): левый край — правый край панели
        /// наставника плюс промежуток шага кивка TutorialColumnGapFrac · H, правое поле —
        /// правое поле ряда содержания (пояснение переносится по ширине колонки). Геометрия —
        /// от той же формулы, что панель (MentorPanelGeometry), а не от фактической ширины
        /// панели до разметки; при смене размера окна пересчитывает UpdateGridMetrics.</summary>
        private void PlaceTutorialColumn()
        {
            var width = root.ActualWidth;
            var height = root.ActualHeight;
            if (width <= 0 || height <= 0)
            {
                return; // окно ещё не разметлено: геометрию поставит UpdateGridMetrics
            }

            var (panelLeft, panelWidth) = MentorPanelGeometry(width, height);
            var row = StripMath.Row(5, width, height, false);
            tutorialInfoPanel.HorizontalAlignment = HorizontalAlignment.Left;
            tutorialInfoPanel.Margin = new Thickness(
                panelLeft + panelWidth + (TutorialColumnGapFrac * height), 0, width - row[4].Right, 0);
        }

        /// <summary>Геометрия панели наставника обучения (T110y3g; T110y3e — общий источник
        /// панели и колонки текста; T110y3i — панель ровно два слота ряда содержания): левый
        /// край — первый слот ряда без листания StripMath.Row(5, W, H, false)[0].X, правый —
        /// правый край второго слота, ширина — разность. Промежуток до колонки текста —
        /// TutorialColumnGapFrac · H (PlaceTutorialColumn).</summary>
        private (double Left, double Width) MentorPanelGeometry(double width, double height)
        {
            var row = StripMath.Row(5, width, height, false);
            return (row[0].X, row[1].Right - row[0].X);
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

        /// <summary>Число страниц стилей (S143): девятнадцать стилей страницами по пять.</summary>
        private int CountStylesPages()
        {
            return (RecordCatalog.GenreOrder.Length + StylesPerPage - 1) / StylesPerPage;
        }

        /// <summary>Листание страницы карточек записей (S144; T98, раздел 12): шаг −1 или +1,
        /// за границей — ничего.</summary>
        private void TurnRecordsPage(int step)
        {
            var page = recordsPage + step;
            if (page < 0 || page >= PageCount())
            {
                return;
            }

            recordsPage = page;
            RebuildRecords();
        }

        /// <summary>Листание страницы стилей (S143): шаг −1 или +1, за границей — ничего.
        /// Открыто с T110y1: тот же переворот зовёт окно листанием у края (S149).</summary>
        public void TurnStylesPage(int step)
        {
            var page = stylesPage + step;
            if (page < 0 || page >= CountStylesPages())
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

        /// <summary>Показывает экран до трека (S140, T68, T71, T72a): вход, главное меню, стиль,
        /// записи, карточка записи, экраны профилей, обучение.</summary>
        public void Show(PreGameScreen screen, string? remeasureProfileId = null)
        {
            // рамка первым действием (T110y1, T110y2): полоса снизу — для Menu, Styles,
            // Record, Camera, Views, Profiles, Profile, ProfileEdit, ProfileColours, ProfileDelete;
            // экраны сцены — T110y3b; с T110y3a — ещё Records, History, NextUp, Measures, Tutorial,
            // PreviewOffer, PreviewDone; вход (и неоткрытая более заглушка, T110y3c) — без рамки
            UseBandFrame(screen == PreGameScreen.Menu || screen == PreGameScreen.Styles
                || screen == PreGameScreen.Record || screen == PreGameScreen.Camera
                || screen == PreGameScreen.Views || screen == PreGameScreen.Profiles
                || screen == PreGameScreen.Profile || screen == PreGameScreen.ProfileEdit
                || screen == PreGameScreen.ProfileColours || screen == PreGameScreen.ProfileDelete
                || screen == PreGameScreen.SceneCheck || screen == PreGameScreen.SceneParams
                || screen == PreGameScreen.SceneSetup || screen == PreGameScreen.Scene3d
                || screen == PreGameScreen.Settings
                || screen == PreGameScreen.Records
                || screen == PreGameScreen.History
                || screen == PreGameScreen.NextUp
                || screen == PreGameScreen.Measures
                || screen == PreGameScreen.Tutorial
                || screen == PreGameScreen.PreviewOffer
                || screen == PreGameScreen.PreviewDone);
            // вход в поддерево профилей с чужого экрана запоминает, куда ведёт «‹ Назад» (S67, S142);
            // возврат с входа в режиме перезаписи экран возврата не меняет: «Назад» ведёт туда,
            // откуда профили были открыты до перезаписи (S67)
            if (IsProfileScreen(screen) && !IsProfileScreen(CurrentScreen) && !remeasureMode)
            {
                ProfileReturnScreen = CurrentScreen;
            }

            CurrentScreen = screen;
            UpdateHeaderTargetTags(); // плашки шапки вне целей на шаге показов настройки (T110y3b)
            if (bandFrame)
            {
                // на экранах рамки, пока строку не заняло особое сообщение экрана, стоит
                // подсказка жестов из словаря (правка первого контура T110y1b); сообщение,
                // оставшееся от прежнего экрана, сбрасывается
                SetStatusLine(string.Empty);
            }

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

            if (screen == PreGameScreen.Profiles)
            {
                profilesPage = 0; // вход на экран — первая страница (S147, контракт «Листание»)
            }

            if (screen == PreGameScreen.Camera)
            {
                cameraPage = 0; // вход на экран — первая страница (S146, контракт «Листание», T110y2)
            }

            if (screen == PreGameScreen.History)
            {
                historyPage = 0;
            }

            if (screen == PreGameScreen.NextUp)
            {
                nextUpPage = 0;
            }

            loginScreen.Visibility = screen == PreGameScreen.Login ? Visibility.Visible : Visibility.Collapsed;
            measuresScreen.Visibility = screen == PreGameScreen.Measures ? Visibility.Visible : Visibility.Collapsed;
            statusHint.Visibility = Visibility.Visible; // подсказка видна и на «Изменить» (правка T110y2f)
            tutorialMentorPanel.Visibility = screen == PreGameScreen.Tutorial ? Visibility.Visible : Visibility.Collapsed;
            sceneCheckScreen.Visibility = screen == PreGameScreen.SceneCheck ? Visibility.Visible : Visibility.Collapsed;
            sceneSetupScreen.Visibility = screen == PreGameScreen.SceneSetup ? Visibility.Visible : Visibility.Collapsed;
            scene3dScreen.Visibility = screen == PreGameScreen.Scene3d ? Visibility.Visible : Visibility.Collapsed;
            sceneParamsTable.Visibility = screen == PreGameScreen.SceneParams ? Visibility.Visible : Visibility.Collapsed;
            sceneSetupPointsLayer.Visibility = screen == PreGameScreen.SceneSetup
                && sceneSetupStep == SceneSetupStep.Points ? Visibility.Visible : Visibility.Hidden;
            sceneSetupTopStrip.Visibility = screen == PreGameScreen.SceneSetup
                && sceneSetupStep == SceneSetupStep.Points ? Visibility.Visible : Visibility.Hidden;
            if (screen == PreGameScreen.Profile
                && selectedProfileId == null && profileState.CurrentId != null)
            {
                // на «Профиле» без выбора показан текущий профиль (S67, T72a)
                selectedProfileId = profileState.CurrentId;
            }

            // вопроса на новом экране нет, пока его не поставит перестройка экрана-вопроса
            // (S121, T110b); Show — единый вход смены экрана, перестройки ставят вопрос после него
            HeadAnswer = (null, null);

            // кнопки-аксессоры экранов ставят перестройки и сбрасываются при любой смене экрана:
            // после ухода с экрана они дают null (замечание критика T110ac, пункт 6, T110ae3)
            sceneSetupDoneButton = null;
            settingsMinusButton = null;
            settingsPlusButton = null;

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
                case PreGameScreen.Record:
                    RebuildRecord(); // карточка записи двумя рядами целей (S145, T109lc)
                    break;
                case PreGameScreen.Camera:
                    RebuildCamera(); // экран положений ракурса (S146, T109lc)
                    break;
                case PreGameScreen.Views:
                    RebuildViews(); // экран «Ракурсы эталона» (S146, T109zc2)
                    break;
                case PreGameScreen.Profiles:
                    RebuildProfiles(); // «Кто играет» (S147, T109ld)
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
                case PreGameScreen.History:
                    RebuildHistory();
                    break;
                case PreGameScreen.NextUp:
                    RebuildNextUp();
                    break;
                case PreGameScreen.Measures:
                    RebuildMeasures();
                    break;
                case PreGameScreen.SceneCheck:
                    RebuildSceneCheck(); // быстрая проверка в сетке жестов (S114, T109t4)
                    break;
                case PreGameScreen.SceneParams:
                    RebuildSceneParams(); // параметры сцены (S117, T109t1)
                    break;
                case PreGameScreen.SceneSetup:
                    RebuildSceneSetup(); // полная настройка сцены (S112, T109t2)
                    break;
                case PreGameScreen.Scene3d:
                    RebuildScene3d(); // 3D сцена (S118, T109t2)
                    break;
                case PreGameScreen.Settings:
                    RebuildSettings(); // настройки (specs/player/trial-settings.md, S2, T110ae3)
                    break;
                case PreGameScreen.Tutorial:
                    RebuildTutorial(); // обучение в сетке жестов (раскладка «Обучение», T109ze)
                    break;
                case PreGameScreen.PreviewOffer:
                    RebuildPreviewOffer(); // предложение показа (S106, T109o2)
                    break;
                case PreGameScreen.PreviewDone:
                    RebuildPreviewDone(); // «Показ закончен» (S106, T109o2)
                    break;
                default:
                    break; // вход и заглушка: панелей перестройка не требует
            }

            if (screen == PreGameScreen.Record || screen == PreGameScreen.Camera)
            {
                UpdateRecordStatusLine(); // сведения записи и «Ракурса» (S145, S146)
            }
            else if (!IsProfileScreen(screen))
            {
                // профильные экраны ведут строку состояния сами (S147), прочим она пуста;
                // «Параметры сцены» без сцены зовут ответить кивком (S121, T110b)
                recordStatusText = string.Empty;
                SetStatusLine(screen == PreGameScreen.SceneParams && !SceneKnown
                    ? SceneParamsEmptyHint
                    : string.Empty); // пустая строка на экране рамки — подсказка жестов (T110y1b)
            }

            if (screen == PreGameScreen.Login)
            {
                // ключ ряда сбрасывается (T110z4): Show выше снял HeadAnswer, ряд должен собраться
                // заново, чтобы вопрос экрана вернулся сразу при показе, а не при следующем тике
                loginButtonsKey = null;
                UpdateLogin();
            }

            SetBreadcrumbs();
            ScreenShown?.Invoke(screen); // окно ведёт модель по переходам экрана профиля (T103d2b)
        }

        /// <summary>«‹ Назад» шапки (S142): текст уровня решает, куда вести, и там же «нет» головой.</summary>
        public void GoBack()
        {
            switch (CurrentScreen)
            {
                case PreGameScreen.Styles:
                case PreGameScreen.SceneCheck: // общий выход шапки: как «Позже», без записи (T109t4)
                case PreGameScreen.SceneParams: // «‹ Главное»: параметры открыты из меню (S117, T109t1)
                case PreGameScreen.Settings: // «‹ Главное»: настройки открыты из меню (S2, T110ae3)
                case PreGameScreen.SceneSetup: // выход без сохранения (S112, T109t2)
                case PreGameScreen.Scene3d:
                case PreGameScreen.Stub:
                    Show(PreGameScreen.Menu);
                    break;
                case PreGameScreen.Records:
                    Show(PreGameScreen.Styles);
                    break;
                case PreGameScreen.Record:
                    LibraryRequested?.Invoke(); // «‹ Записи»: тот же путь, что прежняя кнопка «Назад» карточки
                    break;
                case PreGameScreen.Camera:
                    CameraRowBack(); // из ряда второго ракурса — в основной, из основного на карточку (S146, T109zc2)
                    break;
                case PreGameScreen.Views:
                    secondRowOpen = false; // «‹ Назад» с «Ракурсов эталона» ведёт в основной ряд (S146, T109zc2)
                    Show(PreGameScreen.Camera);
                    break;
                case PreGameScreen.Tutorial:
                    Show(PreGameScreen.Menu); // уход из обучения иначе, чем по шагам: не отмечается (S80)
                    break;
                case PreGameScreen.Profiles:
                    ProfileClosed?.Invoke(); // «‹ Главное» и «нет» головой: туда, откуда открыты (S142)
                    break;
                case PreGameScreen.Profile:
                    Show(PreGameScreen.Profiles); // «‹ Кто играет» (S147, T109ld)
                    break;
                case PreGameScreen.ProfileEdit:
                    CancelEditor(); // «‹ Профиль», у создания со входа закрытие экранов (S147, T109ld)
                    break;
                case PreGameScreen.ProfileColours:
                    Show(PreGameScreen.ProfileEdit); // выбор цвета возвращает на «Изменить» (S147)
                    break;
                case PreGameScreen.ProfileDelete:
                case PreGameScreen.History:
                case PreGameScreen.NextUp:
                case PreGameScreen.Measures:
                    Show(PreGameScreen.Profile); // «‹ Профиль» (S147, T109ld)
                    break;
                case PreGameScreen.PreviewOffer:
                case PreGameScreen.PreviewDone:
                    Show(PreGameScreen.Record); // «‹ Назад» шапки экранов показа ведёт на карточку (S106, T109o2; подпись T109lm)
                    break;
            }
        }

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

        /// <summary>Плашки шапки, видимые на показанном экране («‹ Назад», заголовок, шестерёнка,
        /// профиль) — для безоконных проверок раскладки (T110y1b); голос, звук обучения и прочие
        /// скрытые плашки не входят.</summary>
        internal IReadOnlyList<FrameworkElement> HeaderPlates()
        {
            var plates = new List<FrameworkElement>();
            if (backButton.Visibility == Visibility.Visible)
            {
                plates.Add(backButton);
            }

            if (breadcrumbs.Visibility == Visibility.Visible)
            {
                plates.Add(breadcrumbs);
            }

            if (headerGearButton.Visibility == Visibility.Visible)
            {
                plates.Add(headerGearButton);
            }

            if (profileButton.Visibility == Visibility.Visible)
            {
                plates.Add(profileButton);
            }

            return plates;
        }

        /// <summary>Поле содержания новой рамки (T110y1): панель, в которую экран кладёт превью,
        /// карточки и таблицы; в прежней рамке скрыта.</summary>
        public Panel ContentPanel => contentPanel;

        /// <summary>Текст строки подсказки меню паузы (S148): MainWindow передаёт его в
        /// GameChrome.SetPauseMenuHint при открытии меню. Как подсказка полосы, но без
        /// «и назад»: на паузе покачивание продолжает танец (словарь
        /// specs/player/trial-labels.md, правка первого контура T110y1b).</summary>
        public string MenuHintText => GestureHintPause;

        /// <summary>Показанная страница стилей с нуля (T110y1, S143).</summary>
        public int StylesPage => stylesPage;

        /// <summary>Число страниц стилей (T110y1, S143).</summary>
        public int StylesPageCount => CountStylesPages();

        /// <summary>Есть ли листаемый список на текущем экране (T110y2, S149; T110y3a): «Стиль»,
        /// «Ракурс», «Кто играет», «Записи», «История», «Что потренировать»; листаемому нужны
        /// поля 0,113 H и индикатор (у «Записей», «Истории» и «Что потренировать» — на высоте
        /// ряда карточек).</summary>
        public bool HasPages
        {
            get
            {
                switch (CurrentScreen)
                {
                    case PreGameScreen.Styles:
                    case PreGameScreen.Camera:
                    case PreGameScreen.Profiles:
                    case PreGameScreen.Records:
                    case PreGameScreen.History:
                    case PreGameScreen.NextUp:
                        return true;
                    default:
                        return false;
                }
            }
        }

        /// <summary>Есть ли следующая страница у листаемого списка текущего экрана (T110y2, S149; T110y3a).</summary>
        public bool CanTurnForward
        {
            get
            {
                switch (CurrentScreen)
                {
                    case PreGameScreen.Styles:
                        return stylesPage < CountStylesPages() - 1;
                    case PreGameScreen.Camera:
                        return cameraPage < CountCameraPages() - 1;
                    case PreGameScreen.Profiles:
                        return profilesPage < CountProfilesPages() - 1;
                    case PreGameScreen.Records:
                        return recordsPage < PageCount() - 1;
                    case PreGameScreen.History:
                        return historyPage < (history.Count + ListRowsPerPage - 1) / ListRowsPerPage - 1;
                    case PreGameScreen.NextUp:
                        return nextUpPage < (recommendations.Count + ListRowsPerPage - 1) / ListRowsPerPage - 1;
                    default:
                        return false;
                }
            }
        }

        /// <summary>Есть ли предыдущая страница у листаемого списка текущего экрана (T110y2, S149; T110y3a).</summary>
        public bool CanTurnBackward
        {
            get
            {
                switch (CurrentScreen)
                {
                    case PreGameScreen.Styles:
                        return stylesPage > 0;
                    case PreGameScreen.Camera:
                        return cameraPage > 0;
                    case PreGameScreen.Profiles:
                        return profilesPage > 0;
                    case PreGameScreen.Records:
                        return recordsPage > 0;
                    case PreGameScreen.History:
                        return historyPage > 0;
                    case PreGameScreen.NextUp:
                        return nextUpPage > 0;
                    default:
                        return false;
                }
            }
        }

        /// <summary>Листание листаемого списка текущего экрана (T110y2, S149; T110y3a): «Стиль»,
        /// «Ракурс», «Кто играет», «Записи», «История», «Что потренировать»; шаг −1 или +1.
        /// Событие переворота от листания у края и листание голосом (T110x2).</summary>
        public void TurnPage(int delta)
        {
            switch (CurrentScreen)
            {
                case PreGameScreen.Styles:
                    TurnStylesPage(delta);
                    break;
                case PreGameScreen.Camera:
                    TurnCameraPage(delta);
                    break;
                case PreGameScreen.Profiles:
                    TurnProfilesPage(delta);
                    break;
                case PreGameScreen.Records:
                    TurnRecordsPage(delta);
                    break;
                case PreGameScreen.History:
                    TurnHistoryPage(delta);
                    break;
                case PreGameScreen.NextUp:
                    TurnNextUpPage(delta);
                    break;
            }
        }

        /// <summary>Число страниц «Кто играет» (S147, T110y2): карточки игроков и «Новый
        /// профиль» последней — страницами по пять.</summary>
        private int CountProfilesPages()
        {
            return (profileState.Profiles.Count + 1 + ProfilesPerPage - 1) / ProfilesPerPage;
        }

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

        /// <summary>Главное меню (S140, T109lb; рамка редакции 3, T110y1): полоса из шести кнопок
        /// (полоса заполнена до предела шести полосных целей, specs/player/trial-gesture-targets.md),
        /// поле содержания пустое.</summary>
        private void RebuildMenu()
        {
            contentPanel.Children.Clear();
            SetBand(false,
                new BandItem("Танцевать", () => Show(PreGameScreen.Styles)),
                new BandItem("Обучение", () => TutorialRequested?.Invoke()),
                new BandItem("Настройка сцены", () => SceneSetupRequested?.Invoke()), // полная настройка (S112, T109t2)
                new BandItem("Параметры сцены", () => SceneParamsRequested?.Invoke()), // экран параметров (S117, T109t1)
                new BandItem("3D сцена", () => Scene3dRequested?.Invoke()), // аксонометрия (S118, T109t2)
                new BandItem("Настройки", () => SettingsRequested?.Invoke())); // экран настроек (S2, T110ae2)
        }

        /// <summary>Экран «Настройки» (specs/player/trial-settings.md, S2, T110ae3): название,
        /// строка «Удержание позы и жеста», значение крупно («2,5 с» — запятая, один знак),
        /// полоса из кнопок «−» и «+» — обе цели жеста. Кнопка на границе остаётся видимой
        /// и ничего не делает: границы решает окно (SettingsHoldStepRequested).</summary>
        private void RebuildSettings()
        {
            // кивка без выбранного элемента на этом экране нет; «нет» головой (покачивание)
            // ведёт в главное меню (specs/player/trial-settings.md, S2, T110ae3)
            void GoToMenu()
            {
                Show(PreGameScreen.Menu);
            }

            HeadAnswer = (null, (Action)GoToMenu);
            contentPanel.Children.Clear();

            var box = new StackPanel
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            box.Children.Add(GameStyle.MakeText("Удержание позы и жеста", 18, GameStyle.Solid(GameStyle.DimColor)));
            var value = GameStyle.MakeText(FormatHoldSec(holdSec), 44, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
            value.HorizontalAlignment = HorizontalAlignment.Center;
            value.Margin = new Thickness(0, 12, 0, 0);
            box.Children.Add(value);
            contentPanel.Children.Add(box);
            settingsHoldValueText = FormatHoldSec(holdSec);

            void Minus()
            {
                SettingsHoldStepRequested?.Invoke(-1); // границы решает окно (S2, T110ae2)
            }

            void Plus()
            {
                SettingsHoldStepRequested?.Invoke(+1);
            }

            SetBand(false, new BandItem("−", (Action)Minus), new BandItem("+", (Action)Plus));
            settingsMinusButton = FindBandButton("−");
            settingsPlusButton = FindBandButton("+");
        }

        /// <summary>Значение удержания для экрана: «2,5 с» — запятая, один знак после запятой (S2).</summary>
        private static string FormatHoldSec(double value)
        {
            return value.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',') + " с";
        }

        /// <summary>Окно подаёт значение удержания (specs/player/trial-settings.md, S3, T110ae2):
        /// текст значения обновляется; экран настроек открыт — перестраивается сразу.</summary>
        public void SetTuning(TuningSettings tuning)
        {
            holdSec = tuning.HoldSec;
            settingsHoldValueText = FormatHoldSec(holdSec);
            if (CurrentScreen == PreGameScreen.Settings)
            {
                RebuildSettings();
            }
        }

        /// <summary>Окно подаёт счёт шага «Остановка танца» обучения (specs/player/trial-settings.md,
        /// S1, T110ae4): подпись показывает время удержания из настроек.</summary>
        public void SetTutorialHoldText(string text)
        {
            tutorialHoldText.Text = text;
        }

        /// <summary>Экран «Параметры сцены» (S117, T109t1; рамка редакции 3, T110y3b): таблица
        /// величин сцены двумя блоками по семь строк в поле содержания — левый блок от левого
        /// края первого слота, правый от левого края четвёртого, ширина каждого два слота и
        /// зазор; текст без целей жеста. Полоса из пяти «43», «50», «55», «65», «Сохранить».
        /// Сцены нет: «Сцена не настроена» по центру поля, полоса из одной «Настроить сцену».</summary>
        private void RebuildSceneParams()
        {
            HeadAnswer = (null, null); // таблица с известной сценой вопроса не задаёт (S121, T110b)
            diagonalButtons.Clear();
            diagonalButtonTitles.Clear();
            selectedDiagonalButtonTitle = null;
            sceneParamsSaveButton = null;
            sceneParamsEmptyText = null;
            sceneParamsTable.Children.Clear();

            // таблица в поле содержания рамки (T110y3b): колонки блоков от слотов ряда содержания
            contentPanel.Children.Clear();
            if (!ReferenceEquals(sceneParamsTable.Parent, contentPanel))
            {
                (sceneParamsTable.Parent as Panel)?.Children.Remove(sceneParamsTable);
            }

            contentPanel.Children.Add(sceneParamsTable);
            ApplySceneFieldColumns(sceneParamsTable, 2);

            if (!SceneKnown)
            {
                // сцены нет (S117, T109t4): «Сцена не настроена» по центру поля содержания
                // (0,028 высоты площади), полоса из одной кнопки «Настроить сцену» — открывает
                // полную настройку тем же событием, что пункт главного меню; ступеней и
                // «Сохранить» нет (целей всего три)
                var empty = GameStyle.MakeText("Сцена не настроена", sceneParamsEmptyPx, GameStyle.Solid(GameStyle.DimColor));
                empty.HorizontalAlignment = HorizontalAlignment.Center;
                empty.VerticalAlignment = VerticalAlignment.Center;
                Grid.SetColumn(empty, 0);
                Grid.SetColumnSpan(empty, 3); // по центру всего поля, а не первой колонки
                sceneParamsTable.Children.Add(empty);
                sceneParamsEmptyText = empty;
                sceneParamsText = "Сцена не настроена";
                selectedDiagonal = null;
                void OpenSetup()
                {
                    SceneSetupRequested?.Invoke(); // та же полная настройка, что пункт меню (S116)
                }

                SetBand(false, new BandItem("Настроить сцену", (Action)OpenSetup));
                sceneParamsSaveButton = null;
                // вопроса с запасным действием нет: кивок «Настроить сцену», покачивание, как
                // прежде, выходит в меню (S121, T110b); строка состояния зовёт ответить кивком
                HeadAnswer = (OpenSetup, null);
                SetStatusLine(SceneParamsEmptyHint);
                return;
            }

            var rows = SceneParamRows();
            var textParts = new List<string>();
            foreach (var row in rows)
            {
                textParts.Add(row.Name + " " + row.Value + " " + row.Mark);
            }

            sceneParamsText = string.Join(" | ", textParts);
            var left = new (string Name, string Value, string Mark)[7];
            rows.CopyTo(0, left, 0, left.Length);
            var leftBlock = BuildSceneParamsBlock(left);
            Grid.SetColumn(leftBlock, 0); // левый край первого слота (T110y3b)
            sceneParamsTable.Children.Add(leftBlock);
            var right = new (string Name, string Value, string Mark)[rows.Count - 7];
            rows.CopyTo(7, right, 0, right.Length);
            var rightBlock = BuildSceneParamsBlock(right);
            Grid.SetColumn(rightBlock, 2); // левый край четвёртого слота (T110y3b)
            sceneParamsTable.Children.Add(rightBlock);
            FitSceneParamsFonts(); // колонки по самому длинному тексту блока, шрифт по ширине (T109t5b)

            // подсветка: выбранная ступень, иначе ступень текущей диагонали; не совпала ни одна —
            // подсвеченных нет (S117, T109t1). Кнопки стоят в полосе (T110y3b): ступени и
            // «Сохранить» строит SetBand, список diagonalButtons заполняется после
            var highlightStep = selectedDiagonal ?? StepOfDiagonal(sceneData.DiagonalIn);
            selectedDiagonal = null;
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            var items = new List<BandItem>();
            var pickActions = new List<(string Title, double Step, Action Pick)>();
            for (var i = 0; i < DiagonalSteps.Length; i++)
            {
                var step = DiagonalSteps[i];
                var title = step.ToString("0", inv);
                void Pick()
                {
                    selectedDiagonal = step; // выбор ступени пишется только кнопкой «Сохранить» (S117)
                    ApplyDiagonalHighlight(title);
                }

                pickActions.Add((title, step, (Action)Pick));
                items.Add(new BandItem(title, (Action)Pick));
            }

            void Save()
            {
                if (selectedDiagonal != null)
                {
                    SceneParamsSaveRequested?.Invoke(); // диагональ пишет окно в хранилище сцены (S117)
                }
            }

            items.Add(new BandItem("Сохранить", (Action)Save));
            SetBand(false, items.ToArray());
            diagonalButtons.Clear();
            diagonalButtonTitles.Clear();
            foreach (var (title, _, _) in pickActions)
            {
                var button = FindBandButton(title);
                if (button != null)
                {
                    diagonalButtons.Add(button);
                    diagonalButtonTitles.Add(title);
                }
            }

            sceneParamsSaveButton = FindBandButton("Сохранить");
            ApplyDiagonalHighlight(highlightStep == null
                ? null
                : highlightStep.Value.ToString("0", inv));
        }

        /// <summary>Есть ли у сцены хоть одно измеренное или внесённое значение (S117, T109t1):
        /// пустое состояние хранилища таблицы не имеет.</summary>
        private bool SceneKnown =>
            sceneData.Screen != null
            || sceneData.Floor != null
            || sceneData.PlayerStart != null
            || !double.IsNaN(sceneData.FacingDeg)
            || !double.IsNaN(sceneData.CheckErrorM)
            || sceneData.CalibratedUtc != null
            || sceneData.CheckedUtc != null;

        /// <summary>Ступень диагонали, совпадающая с внесённой (S117, T109t1); не совпала — null.</summary>
        private static double? StepOfDiagonal(double diagonalIn)
        {
            foreach (var step in DiagonalSteps)
            {
                if (Math.Abs(diagonalIn - step) < 0.05)
                {
                    return step;
                }
            }

            return null;
        }

        /// <summary>Подсветка ступени диагонали по подписи; чужие гасятся.</summary>
        private void ApplyDiagonalHighlight(string? title)
        {
            selectedDiagonalButtonTitle = title;
            for (var i = 0; i < diagonalButtons.Count; i++)
            {
                MarkTargetSelected(diagonalButtons[i], diagonalButtonTitles[i] == title);
            }
        }

        /// <summary>Строки таблицы параметров (S117): диагональ внесена, остальные величины
        /// измерены игрой; чего нет — прочерк.</summary>
        private List<(string Name, string Value, string Mark)> SceneParamRows()
        {
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            var rows = new List<(string Name, string Value, string Mark)>();
            void Add(string name, string value, string mark)
            {
                rows.Add((name, value, mark));
            }

            Add("Диагональ", sceneData.DiagonalIn.ToString("0.#", inv) + "″", "внесено");
            if (sceneData.Screen is { } screen)
            {
                Add("Центр экрана", PointM(screen.Center), "измерено");
                Add("Азимут экрана", screen.YawDeg.ToString("0", inv) + "°", "измерено");
                Add("Наклон экрана", screen.PitchDeg.ToString("0", inv) + "°", "измерено");
                Add("Ширина экрана", screen.WidthM.ToString("0.00", inv) + " м", "измерено");
                Add("Высота экрана", screen.HeightM.ToString("0.00", inv) + " м", "измерено");
            }
            else
            {
                Add("Центр экрана", "—", "—");
                Add("Азимут экрана", "—", "—");
                Add("Наклон экрана", "—", "—");
                Add("Ширина экрана", "—", "—");
                Add("Высота экрана", "—", "—");
            }

            if (sceneData.Floor is { } floor)
            {
                // «Высота сенсора»: высота сенсора над полом (S117; сокращено 19.12.2026, T109t5b)
                Add("Высота сенсора", floor.SensorHeightM.ToString("0.00", inv) + " м", "измерено");
                Add("Наклон сенсора", "тангаж " + floor.PitchDeg.ToString("0", inv) + "°, крен "
                    + floor.RollDeg.ToString("0", inv) + "°", "измерено");
            }
            else
            {
                Add("Высота сенсора", "—", "—");
                Add("Наклон сенсора", "—", "—");
            }

            if (sceneData.Screen is { } setupScreen && sceneData.PlayerStart is { } ritualPoint)
            {
                // расстояние от игрока до экрана из точки ритуала (S117, T109t2): перпендикуляр
                // из точки игрока на плоскость экрана; нормаль считается как в ScreenPlane
                var yaw = setupScreen.YawDeg * Math.PI / 180.0;
                var pitch = setupScreen.PitchDeg * Math.PI / 180.0;
                var axisU = new DanceLab.Core.Scene.Vec3(Math.Cos(yaw), 0.0, -Math.Sin(yaw));
                var axisV = new DanceLab.Core.Scene.Vec3(Math.Sin(yaw) * Math.Sin(pitch), Math.Cos(pitch), Math.Cos(yaw) * Math.Sin(pitch));
                var normal = DanceLab.Core.Scene.Vec3.Cross(axisU, axisV);
                var distance = Math.Abs(DanceLab.Core.Scene.Vec3.Dot(setupScreen.Center - ritualPoint, normal));
                // «Дистанция до экрана»: от игрока до экрана перпендикуляром (S117; сокращено 19.12.2026, T109t5b)
                Add("Дистанция до экрана", distance.ToString("0.00", inv) + " м", "измерено");
            }
            else
            {
                Add("Дистанция до экрана", "—", "—");
            }

            Add("Средняя ошибка проверки", double.IsNaN(sceneData.CheckErrorM)
                ? "—" : (sceneData.CheckErrorM * 100.0).ToString("0.0", inv) + " см",
                double.IsNaN(sceneData.CheckErrorM) ? "—" : "измерено");
            Add("Направление игрока", double.IsNaN(sceneData.FacingDeg)
                ? "—" : sceneData.FacingDeg.ToString("0", inv) + "°",
                double.IsNaN(sceneData.FacingDeg) ? "—" : "измерено");
            Add("Точка игрока", sceneData.PlayerStart is { } start ? PointM(start) : "—",
                sceneData.PlayerStart == null ? "—" : "измерено");
            Add("Дата калибровки", sceneData.CalibratedUtc is { } calibrated
                ? calibrated.ToLocalTime().ToString("dd.MM.yyyy HH:mm", inv) : "—",
                sceneData.CalibratedUtc == null ? "—" : "измерено");
            Add("Дата проверки", sceneData.CheckedUtc is { } checkedUtc
                ? checkedUtc.ToLocalTime().ToString("dd.MM.yyyy HH:mm", inv) : "—",
                sceneData.CheckedUtc == null ? "—" : "измерено");
            return rows;
        }

        /// <summary>Точка в метрах для таблицы параметров: «(0.00; 0.95; 0.00) м».</summary>
        private static string PointM(DanceLab.Core.Scene.Vec3 point)
        {
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            return "(" + point.X.ToString("0.00", inv) + "; "
                + point.Y.ToString("0.00", inv) + "; "
                + point.Z.ToString("0.00", inv) + ") м";
        }

        /// <summary>Блок таблицы величин (S117, T109t4; колонки S140, T109t5b): по строке на
        /// величину; имя по левому краю, значение по правому краю колонки значений блока,
        /// пометка «измерено»/«внесено» тусклым правее значения; целей жеста в таблице нет.
        /// Колонки имён и значений по самому длинному тексту блока (Auto), пометка занимает
        /// остаток; шрифт подбирает FitSceneParamsFonts.</summary>
        private Grid BuildSceneParamsBlock((string Name, string Value, string Mark)[] rows)
        {
            var table = new Grid
            {
                Margin = new Thickness(0, 8, 0, 4),
                VerticalAlignment = VerticalAlignment.Top,
                IsHitTestVisible = false, // таблица текстовая: целей жеста и нажатий в ней нет
            };
            // имя и значение по самому длинному тексту блока, пометка занимает остаток
            // (S140, T109t5b: доли 1,5 : 0,75 : 0,55 резали значения слева)
            table.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            table.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            table.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            for (var i = 0; i < rows.Length; i++)
            {
                table.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                var name = GameStyle.MakeText(rows[i].Name, sceneParamsFontPx, GameStyle.Solid(GameStyle.DimColor));
                name.Margin = new Thickness(0, 1, 8, 1);
                name.VerticalAlignment = VerticalAlignment.Center;
                Grid.SetRow(name, i);
                Grid.SetColumn(name, 0);
                table.Children.Add(name);
                var value = GameStyle.MakeText(rows[i].Value, sceneParamsFontPx, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
                value.Margin = new Thickness(0, 1, 8, 1);
                value.HorizontalAlignment = HorizontalAlignment.Right; // правый край колонки значений блока
                value.VerticalAlignment = VerticalAlignment.Center;
                Grid.SetRow(value, i);
                Grid.SetColumn(value, 1);
                table.Children.Add(value);
                var mark = GameStyle.MakeText(rows[i].Mark, sceneParamsFontPx, GameStyle.Solid(GameStyle.DimColor));
                mark.Margin = new Thickness(0, 1, 0, 1);
                mark.HorizontalAlignment = HorizontalAlignment.Left; // правее значения
                mark.VerticalAlignment = VerticalAlignment.Center;
                Grid.SetRow(mark, i);
                Grid.SetColumn(mark, 2);
                table.Children.Add(mark);
            }

            return table;
        }

        /// <summary>Ширина блока таблицы параметров (T109t5b; рамка T110y3b): два слота ряда
        /// содержания StripMath.Row(5, W, H, false) и зазор между ними; площадь не разметлена —
        /// NaN.</summary>
        private double SceneParamsBlockWidth()
        {
            var height = root.ActualHeight;
            var width = root.ActualWidth;
            if (height <= 0 || width <= 0)
            {
                return double.NaN;
            }

            var slots = StripMath.Row(5, width, height, false);
            return slots[1].Right - slots[0].X;
        }

        /// <summary>Шрифт блоков таблицы по ширине (S140, T109t5b): базовый 0,023 высоты
        /// площади; если сумма ширин колонок блока не входит в две колонки ряда, шрифт блока
        /// уменьшается, но не ниже 0,02 высоты площади, а тексты не обрезаются. Ширину блока
        /// даёт Measure без ограничения по ширине; вызывается при постройке таблицы и при
        /// смене размера площади.</summary>
        private void FitSceneParamsFonts()
        {
            var height = root.ActualHeight;
            var available = SceneParamsBlockWidth();
            if (double.IsNaN(available))
            {
                return; // площадь ещё не разметлена
            }

            var minFont = 0.02 * height;
            foreach (var child in sceneParamsTable.Children)
            {
                if (child is not Grid block)
                {
                    continue;
                }

                var font = sceneParamsFontPx;
                ApplyTableFonts(block, font); // базовый 0,023 высоты площади
                block.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                for (var guard = 0; guard < 8 && font > minFont
                        && block.DesiredSize.Width > available + 0.5; guard++)
                {
                    // ширина текста линейна по шрифту; шаг не меньше 0,25, чтобы цикл не застрял
                    var next = Math.Max(minFont, font * available / Math.Max(block.DesiredSize.Width, 1.0));
                    font = Math.Max(next, font - 0.25);
                    ApplyTableFonts(block, font);
                    block.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                }
            }
        }

        /// <summary>Экран полной настройки сцены (S112, S113, T110s2; рамка редакции 3,
        /// T110y3b; место S128 и инструкция S130, T110af3a): кнопки шага стоят в полосе;
        /// пара «макет + колонка текста» — в поле содержания по центру. Шаг диагонали:
        /// макет с колонкой и полоса из пяти ступеней и «Дальше ›»; готовность: текст в поле
        /// и «Готов»; место: заголовок и вторая строка в поле, полосы нет; показы: полосы
        /// нет, пара скрыта; повтор: «Повторить показ»; «Точность низка»: результат и три
        /// строки инструкции, кнопки «Повторить настройку» и «Сохранить как есть»; итог:
        /// «Готов» (S126, T110ac). По умолчанию подсвечена ступень текущей диагонали сцены,
        /// не совпала — «65».</summary>
        private void RebuildSceneSetup()
        {
            sceneSetupDoneButton = null; // кнопка шага итога ставится заново на шаге Done (S126, T110ac)
            HeadAnswer = (null, null); // шаги Points, Done и AccuracyLow без «нет» задают свой ответ (S121, T110b)

            // пара «макет + колонка» или панель шага места в поле содержания рамки
            // (T110y3b; место S128, T110af3a); видимость по шагу
            contentPanel.Children.Clear();
            if (!ReferenceEquals(sceneSetupPair.Parent, contentPanel))
            {
                (sceneSetupPair.Parent as Panel)?.Children.Remove(sceneSetupPair);
            }

            if (!ReferenceEquals(sceneSetupPlacePanel.Parent, contentPanel))
            {
                (sceneSetupPlacePanel.Parent as Panel)?.Children.Remove(sceneSetupPlacePanel);
            }

            contentPanel.Children.Add(sceneSetupStep == SceneSetupStep.Place
                ? sceneSetupPlacePanel
                : sceneSetupPair);
            ApplySceneSetupStepVisuals();

            var inv = System.Globalization.CultureInfo.InvariantCulture;
            if (sceneSetupStep == SceneSetupStep.Diagonal)
            {
                if (selectedSetupDiagonal == null)
                {
                    selectedSetupDiagonal = StepOfDiagonal(sceneData.DiagonalIn) ?? SceneSettings.DefaultDiagonalIn;
                }

                var items = new List<BandItem>();
                for (var i = 0; i < DiagonalSteps.Length; i++)
                {
                    var step = DiagonalSteps[i];
                    var title = step.ToString("0", inv);
                    void Pick()
                    {
                        selectedSetupDiagonal = step;
                        ApplySetupDiagonalHighlight(title);
                    }

                    items.Add(new BandItem(title, (Action)Pick));
                }

                void GoNext()
                {
                    SceneSetupNext?.Invoke(); // диагональ читает окно (SelectedSetupDiagonalStep, S112)
                }

                items.Add(new BandItem("Дальше ›", (Action)GoNext));
                SetBand(false, items.ToArray());
                // подсветка ступеней полосы: выбранная, чужие гасятся (S112)
                foreach (var button in bandButtons)
                {
                    if (button.Content is TextBlock label)
                    {
                        MarkTargetSelected(button, label.Text == selectedSetupDiagonal.Value.ToString("0", inv));
                    }
                }

                HeadAnswer = (GoNext, null); // кивок «Дальше ›», покачивание, как прежде, в меню (S121, T110b)
                return;
            }

            if (sceneSetupStep == SceneSetupStep.Ready)
            {
                void GoReady()
                {
                    SceneSetupReady?.Invoke(); // начинается первый проход показов (S112, T110s2)
                }

                SetBand(false, new BandItem("Готов", (Action)GoReady));
                HeadAnswer = (GoReady, null); // кивок «Готов»; покачивание на готовности ничего не делает (S121, T110b)
                return;
            }

            if (sceneSetupStep == SceneSetupStep.Retry)
            {
                void GoRetry()
                {
                    SceneSetupRetry?.Invoke(); // проход показами заново (S113, T110s2)
                }

                SetBand(false, new BandItem("Повторить показ", (Action)GoRetry));
                HeadAnswer = (GoRetry, null); // кивок «Повторить показ» (S121, T110b)
                return;
            }

            if (sceneSetupStep == SceneSetupStep.AccuracyLow)
            {
                void GoRestart()
                {
                    SceneSetupRestart?.Invoke(); // показы сбрасываются, настройка сначала (S113, T110s2)
                }

                void GoKeep()
                {
                    SceneSetupKeep?.Invoke(); // окно пишет последний экран и последнее среднее (S113, T110s2)
                }

                SetBand(false,
                    new BandItem("Повторить настройку", (Action)GoRestart),
                    new BandItem("Сохранить как есть", (Action)GoKeep));
                HeadAnswer = (GoRestart, GoKeep); // кивок «Повторить настройку», покачивание «Сохранить как есть» (S121, T110b)
                return;
            }

            if (sceneSetupStep == SceneSetupStep.Done)
            {
                void GoDone()
                {
                    SceneSetupFinishRequested?.Invoke(); // меню открывает окно, пока шаг Done (S126, T110ac)
                }

                SetBand(false, new BandItem("Готов", (Action)GoDone));
                sceneSetupDoneButton = FindBandButton("Готов"); // для проверок регрессии (S126, T110ac)
                HeadAnswer = (GoDone, null); // кивок «Готов», покачивание ничего не делает (S124, T110ac)
                return;
            }

            // шаги Points и Place полосы не имеют (S112, T110s2; место S128, T110af3a):
            // на показах точка подсвечена на площади, на шаге места подсказка стоит в поле
            // содержания; HeadAnswer остаётся (null, null) — кивок и покачивание ничего
            // не делают; поле содержания растягивается до строки подсказки
            SetBand(false);
        }

        /// <summary>Подсветка выбранной ступени диагонали полной настройки в полосе; чужие
        /// ступени гасятся (T110y3b).</summary>
        private void ApplySetupDiagonalHighlight(string? title)
        {
            foreach (var button in bandButtons)
            {
                if (button.Content is TextBlock label)
                {
                    var text = label.Text;
                    var isStep = text.Length > 0 && text[0] >= '0' && text[0] <= '9';
                    MarkTargetSelected(button, isStep && text == title);
                }
            }
        }

        /// <summary>Экран 3D сцены (S118, T109t2; рамка редакции 3, T110y3b): сцена из последнего
        /// SetScene — телевизор, сенсоры, пол, игрок; рисунок и подписи в поле содержания,
        /// полосы нет; сцены нет — холст рисует пол и скелеты, подпись «Сцена не настроена»;
        /// целей нет, кроме шапки.</summary>
        private void RebuildScene3d()
        {
            // экран в поле содержания рамки (T110y3b): холст растягивается на поле,
            // масштаб рисунка и подписи ведёт сам холст от его размеров
            contentPanel.Children.Clear();
            if (!ReferenceEquals(scene3dScreen.Parent, contentPanel))
            {
                (scene3dScreen.Parent as Panel)?.Children.Remove(scene3dScreen);
            }

            contentPanel.Children.Add(scene3dScreen);
            // полосы нет (S118): поле содержания занимает и место полосы, но тянется от верха
            // строки 0 — экран отступает на шапку 0,154 H, подсказка вращения остаётся в левом
            // верхнем углу поля содержания (T110y3b)
            scene3dScreen.Margin = new Thickness(0, 0.154 * LayoutHeight, 0, 0);
            SetBand(false);
            scene3dCanvas.SetAxonScene(
                sceneData.Screen, sceneData.Floor, sceneData.PlayerStart, sceneData.FacingDeg, sceneData.Sensors);
            scene3dCaption.Visibility = sceneData.Screen == null ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>Экран «Стиль» (S143, рамка редакции 3, T110y1): все стили в порядке GenreOrder
        /// страницами по пять в полосе с листанием, четыре страницы (5, 5, 5, 4); кнопок страниц
        /// нет — листание у края (S149); текущий стиль подсвечен.</summary>
        private void RebuildStyles()
        {
            contentPanel.Children.Clear();
            styleButtonTitles.Clear();
            selectedStyleButtonTitle = null;
            stylesPrevButton = null;
            stylesNextButton = null;
            var pageCount = CountStylesPages();
            if (stylesPage >= pageCount)
            {
                stylesPage = Math.Max(0, pageCount - 1);
            }

            var start = stylesPage * StylesPerPage;
            var codes = RecordCatalog.GenreOrder;
            var items = new List<BandItem>();
            for (var i = 0; i < StylesPerPage && start + i < codes.Length; i++)
            {
                var code = codes[start + i];
                var name = RecordCatalog.GenreName(code);
                var selected = code == genreCode;
                styleButtonTitles.Add(name);
                if (selected)
                {
                    selectedStyleButtonTitle = name;
                }

                void Pick()
                {
                    SetGenre(code); // выбор стиля открывает «Записи» (S143)
                }

                items.Add(new BandItem(name, (Action)Pick, selected));
            }

            SetBand(true, items.ToArray());
            // индикатор (S149): «›» — есть следующая страница, «‹» — есть предыдущая;
            // прогресс колец ведёт окно листанием у края
            SetPageIndicator(stylesPage < pageCount - 1, stylesPage > 0, 0.0, 0.0);
        }

        /// <summary>Экран «Записи» (S144; рамка редакции 3, T110y3a): полоса — вкладки класса
        /// («Базовые», «Продвинутые», «Полные», «Полные» только у стилей с полными танцами,
        /// выбранная подсвечена); в поле содержания ряд карточек записей выбранного класса по
        /// StripMath.Row(5, W, H, paged) — название в две строки, длительность, шкала
        /// сложности; страниц больше одной — листание у края (S149), индикатор на высоте
        /// ряда карточек. Смена класса ведёт первую страницу (SetClass).</summary>
        private void RebuildRecords()
        {
            contentPanel.Children.Clear();
            contentRowElements.Clear();
            contentRowButtons.Clear();
            contentRowLabel = null;

            // вкладки класса в полосе (S144; T95, разделы 4, 6): «Базовые N», «Продвинутые N» и
            // «Полные N», вкладка видна при N больше нуля, выбранная подсвечена; порядок всюду
            // базовые, продвинутые, полные
            var basicCards = BuildCards(genreCode, false, false);
            var advancedCards = BuildCards(genreCode, true, false);
            var fullCards = BuildCards(genreCode, false, true);
            var tabs = new List<BandItem>();
            if (basicCards.Count > 0)
            {
                tabs.Add(new BandItem("Базовые " + basicCards.Count, () => SetClass(false), !classAdvanced && !classFull));
            }

            if (advancedCards.Count > 0)
            {
                tabs.Add(new BandItem("Продвинутые " + advancedCards.Count, () => SetClass(true), classAdvanced && !classFull));
            }

            if (fullCards.Count > 0)
            {
                tabs.Add(new BandItem("Полные " + fullCards.Count, () => SetClass(false, true), classFull));
            }

            SetBand(false, tabs.ToArray());

            // карточки выбранного класса (S144): страницами по пять в поле содержания,
            // память: эталоны вне страницы освобождаются
            var allCards = BuildCards(genreCode, classAdvanced, classFull);
            var pageCount = (allCards.Count + CardsPerPage - 1) / CardsPerPage;
            if (recordsPage >= pageCount)
            {
                recordsPage = Math.Max(0, pageCount - 1);
            }

            cardTitles.Clear();
            var shown = new HashSet<RecordEntry>();
            var start = recordsPage * CardsPerPage;
            var end = Math.Min(allCards.Count, start + CardsPerPage);
            var cards = new List<FrameworkElement>();
            for (var i = start; i < end; i++)
            {
                var card = allCards[i];
                var title = card.Full ? DanceTitle(card.Takes[0]) : "Связка " + card.TypeNo;
                cardTitles.Add(title);
                cards.Add(MakeRecordsCard(card, title)); // пять карточек страницы (S144)
                foreach (var take in card.Takes)
                {
                    shown.Add(take);
                }
            }

            PlaceCardsRow(cards, paged: pageCount > 1);
            SetPageIndicator(recordsPage < pageCount - 1, recordsPage > 0, 0.0, 0.0);
            foreach (var entry in records)
            {
                if (entry.TrackRead && !shown.Contains(entry) && !ReferenceEquals(entry, currentRecord))
                {
                    entry.ReleaseTrack();
                }
            }
        }

        /// <summary>Карточка записи на «Записях» (S144; T110y3a): название в две строки,
        /// длительность и шкала сложности; клик и жест открывают карточку записи по Seq.
        /// Геометрию слота ряда ставит PlaceCardsRow.</summary>
        private FrameworkElement MakeRecordsCard(RecordCard card, string title)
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
            // индикатор голоса (S86): виден на экранах стиля, записей, карточки записи, экранах
            // профилей и обучения
            var voiceScreen = CurrentScreen == PreGameScreen.Styles || CurrentScreen == PreGameScreen.Records
                || CurrentScreen == PreGameScreen.Record || CurrentScreen == PreGameScreen.Tutorial
                || IsProfileScreen(CurrentScreen);
            voiceButton.Visibility = voiceScreen ? Visibility.Visible : Visibility.Collapsed;
            voiceBox.Visibility = voiceScreen ? Visibility.Visible : Visibility.Collapsed;
            // «‹ Назад» (S142): на входе и в главном меню кнопки нет, на остальных текст по
            // уровню; на быстрой проверке шапка общая — «‹ Главное» (S114, T109t4)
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
                    // заголовок карточки — название записи («Связка 1»), стиль называют «‹ Записи»
                    // и строка состояния (S145, уточнение 18.12.2026; T109lm)
                    breadcrumbs.Text = currentRecord == null
                        ? "Записи"
                        : RecordTitle(currentRecord);
                    break;
                case PreGameScreen.Camera:
                    breadcrumbs.Text = "Ракурс"; // экран положений (S146, T109lc)
                    break;
                case PreGameScreen.Views:
                    breadcrumbs.Text = "Ракурсы эталона"; // экран числа ракурсов (S146, T109zc2)
                    break;
                case PreGameScreen.Tutorial:
                    breadcrumbs.Text = "Обучение";
                    break;
                case PreGameScreen.SceneCheck:
                    breadcrumbs.Text = "Проверка сцены";
                    break;
                case PreGameScreen.SceneParams:
                    breadcrumbs.Text = "Параметры сцены"; // S117, T109t1
                    break;
                case PreGameScreen.SceneSetup:
                    breadcrumbs.Text = "Настройка сцены"; // S112, T109t2
                    break;
                case PreGameScreen.Scene3d:
                    breadcrumbs.Text = "3D сцена"; // S118, T109t2
                    break;
                case PreGameScreen.Settings:
                    breadcrumbs.Text = "Настройки"; // specs/player/trial-settings.md, S2, T110ae3
                    break;
                case PreGameScreen.Profiles:
                    breadcrumbs.Text = "Кто играет"; // S147, T109ld
                    break;
                case PreGameScreen.Profile:
                    breadcrumbs.Text = "Профиль";
                    break;
                case PreGameScreen.ProfileEdit:
                    breadcrumbs.Text = "Изменить"; // S147, T109ld
                    break;
                case PreGameScreen.ProfileColours:
                    breadcrumbs.Text = "Цвет";
                    break;
                case PreGameScreen.ProfileDelete:
                    breadcrumbs.Text = "Удалить";
                    break;
                case PreGameScreen.History:
                    breadcrumbs.Text = "История";
                    break;
                case PreGameScreen.NextUp:
                    breadcrumbs.Text = "Что потренировать";
                    break;
                case PreGameScreen.Measures:
                    breadcrumbs.Text = "Мерки";
                    break;
                case PreGameScreen.PreviewOffer:
                    breadcrumbs.Text = "Показ"; // предложение показа (S106, T109o2)
                    break;
                case PreGameScreen.PreviewDone:
                    breadcrumbs.Text = "Показ закончен"; // конец показа (S106, T109o2)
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
                case PreGameScreen.SceneCheck: // шапка общая на быстрой проверке (S114, T109t4)
                case PreGameScreen.SceneParams: // параметры сцены открыты из главного меню (S117, T109t1)
                case PreGameScreen.Settings: // настройки открыты из главного меню — экран первого уровня (S2, specs/player/trial-settings.md, T110ae4)
                case PreGameScreen.SceneSetup:
                case PreGameScreen.Scene3d:
                case PreGameScreen.Stub:
                    return "‹ Главное";
                case PreGameScreen.Records:
                    return "‹ Стили";
                case PreGameScreen.Record:
                    return "‹ Записи";
                case PreGameScreen.Views:
                    return "‹ Ракурс"; // «‹ Назад» с «Ракурсов эталона» ведёт на «Ракурс» (S146, T109zc2)
                case PreGameScreen.Profiles:
                    return ProfileReturnScreen == PreGameScreen.Menu
                        ? "‹ Главное"
                        : ProfileReturnScreen == PreGameScreen.Login ? "‹ Назад"
                        : ProfileReturnScreen == PreGameScreen.Styles ? "‹ Стили" : "‹ Записи";
                case PreGameScreen.Profile:
                    return "‹ Кто играет"; // S147, T109ld
                case PreGameScreen.ProfileEdit:
                    if (editBackCloses)
                    {
                        return "‹ Назад"; // создание со входа: закрытие экранов профилей (S67, T107c3)
                    }

                    return editBack == PreGameScreen.Profiles ? "‹ Кто играет" : "‹ Профиль";
                case PreGameScreen.ProfileColours:
                case PreGameScreen.ProfileDelete:
                case PreGameScreen.History:
                case PreGameScreen.NextUp:
                case PreGameScreen.Measures:
                    return "‹ Профиль"; // S147, T109ld
                case PreGameScreen.PreviewOffer:
                case PreGameScreen.PreviewDone:
                    return "‹ Назад"; // ведёт на карточку записи, подпись без уровня (S106, 19.12.2026; T109lm)
                default:
                    return "‹ Назад";
            }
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

        /// <summary>Размеры полной настройки от игровой площади (S112, T109t4, T110s2): макет
        /// телевизора высотой 0,20 площади (16:9), колонка текста шириной не меньше 0,34
        /// ширины, зазор между макетом и колонкой не меньше 0,02 ширины; подсказка шага 0,03
        /// высоты полужирным, счётчик и строка прохода 0,023, строка результата 0,026; верхняя
        /// полоса шага показов занимает верхние 0,12 высоты; кружки точек, кольцо и позиция
        /// подсвеченной точки пересчитываются. Пара «макет + колонка» стоит по центру площади
        /// (экран занимает строки 0-5, панель по центру).</summary>
        private void UpdateSceneSetupMetrics()
        {
            var height = root.ActualHeight;
            var width = root.ActualWidth;
            if (height <= 0 || width <= 0)
            {
                return;
            }

            sceneSetupAreaWidth = width; // те же width и height, что окно подаёт курсору жеста (S112, T110s2)
            sceneSetupAreaHeight = height;
            var mockHeight = 0.20 * height;
            sceneSetupView.Width = mockHeight * 16.0 / 9.0;
            sceneSetupView.Height = mockHeight;
            sceneSetupFrame.Margin = new Thickness(0, 0, 0.02 * width, 0); // зазор до колонки текста
            sceneSetupTexts.MinWidth = 0.34 * width;
            sceneSetupHint.FontSize = 0.03 * height;
            sceneSetupHint.FontWeight = FontWeights.SemiBold;
            sceneSetupCounter.FontSize = 0.023 * height;
            sceneSetupPassLine.FontSize = 0.023 * height;
            sceneSetupPointLine.FontSize = 0.023 * height;
            sceneSetupResult.FontSize = 0.026 * height;
            // шаг места (S128, T110af3a): заголовок как подсказка шага 0,03 H полужирным,
            // вторая строка 0,026 H с промежутком 0,012 H
            sceneSetupPlaceTitle.FontSize = 0.03 * height;
            sceneSetupPlaceTitle.FontWeight = FontWeights.SemiBold;
            sceneSetupPlaceRemaining.FontSize = 0.026 * height;
            sceneSetupPlaceRemaining.Margin = new Thickness(0, 0.012 * height, 0, 0);
            // инструкция «Точность низка» (S130, T110af3a): три строки 0,026 H, первая с
            // промежутком 0,012 H от результата, дальше 0,006 H между строками
            foreach (var line in sceneSetupLowInstructionLines)
            {
                line.FontSize = 0.026 * height;
                line.Margin = new Thickness(0, line == sceneSetupLowInstructionLines[0] ? 0.012 * height : 0.006 * height, 0, 0);
            }
            sceneSetupTopStrip.Height = 0.12 * height; // верхние 0,12 высоты площади (S112, T110s2)
            sceneSetupTopStrip.VerticalAlignment = VerticalAlignment.Top;
            // верхняя полоса текстов начинается под шапкой 0,154 H: на плашки и заголовок она
            // не наезжает (правка первого контура T110s2, T110y3b)
            sceneSetupTopStrip.Margin = new Thickness(0.02 * width, 0.154 * height, 0.02 * width, 0);
            // «Точка N из 5» и «Круг N из 2 · место» — раздельные подписи с промежутком (T110y3b);
            // результат акцентом — следующая строка колонки
            sceneSetupPassLine.Margin = new Thickness(0, 0.012 * height, 0, 0);
            sceneSetupPointLine.Margin = new Thickness(0, 0.012 * height, 0, 0);
            sceneSetupResult.Margin = new Thickness(0, 0.012 * height, 0, 0);
            ApplySceneSetupDots();
            ApplySceneSetupPoint();
            ApplySceneSetupRing();
        }

        /// <summary>Кружки пяти точек калибровки (S112, T110s2): пиксель точки —
        /// (U · W; (1 − V) · H) игровой площади; текущая подсвечена акцентом.</summary>
        private void ApplySceneSetupDots()
        {
            if (sceneSetupAreaWidth <= 0 || sceneSetupAreaHeight <= 0)
            {
                return; // площадь ещё не sized
            }

            for (var i = 0; i < sceneSetupDots.Length; i++)
            {
                var (u, v) = SceneSetupTargetFractions[i];
                var x = u * sceneSetupAreaWidth;
                var y = (1.0 - v) * sceneSetupAreaHeight;
                Canvas.SetLeft(sceneSetupDots[i], x - (sceneSetupDots[i].Width / 2.0));
                Canvas.SetTop(sceneSetupDots[i], y - (sceneSetupDots[i].Height / 2.0));
                var current = i == sceneSetupPointIndex;
                sceneSetupDots[i].Fill = current ? GameStyle.Solid(GameStyle.AccentColor) : GameStyle.Solid(GameStyle.DimColor);
                sceneSetupDots[i].Opacity = current ? 1.0 : 0.55;
            }
        }

        /// <summary>Подсвеченная точка и кольцо по сохранённым долям (S112, T110s2):
        /// наружный диаметр кольца вдвое больше кружка — 48 пикселей.</summary>
        private void ApplySceneSetupPoint()
        {
            if (sceneSetupAreaWidth <= 0 || sceneSetupAreaHeight <= 0)
            {
                return; // площадь ещё не sized
            }

            var x = sceneSetupPointU * sceneSetupAreaWidth;
            var y = (1.0 - sceneSetupPointV) * sceneSetupAreaHeight;
            Canvas.SetLeft(sceneSetupRingTrack, x - (sceneSetupRingTrack.Width / 2.0));
            Canvas.SetTop(sceneSetupRingTrack, y - (sceneSetupRingTrack.Height / 2.0));
            ApplySceneSetupRing();
        }

        /// <summary>Заполнение кольца удержания (S112, T110s2): дуга с центром в точке,
        /// от верха по часовой; доля 0 — дуги нет, 1 — замкнутая окружность.</summary>
        private void ApplySceneSetupRing()
        {
            if (sceneSetupAreaWidth <= 0 || sceneSetupAreaHeight <= 0)
            {
                return;
            }

            var radius = sceneSetupRingTrack.Width / 2.0;
            var x = sceneSetupPointU * sceneSetupAreaWidth;
            var y = (1.0 - sceneSetupPointV) * sceneSetupAreaHeight;
            if (sceneSetupRingProgress <= 0.0)
            {
                sceneSetupRing.Visibility = Visibility.Hidden;
                sceneSetupRingTrack.Visibility = sceneSetupPointsLayer.Visibility == Visibility.Visible
                    ? Visibility.Visible : Visibility.Hidden;
                return;
            }

            sceneSetupRing.Visibility = Visibility.Visible;
            sceneSetupRingTrack.Visibility = Visibility.Visible;
            var progress = Math.Min(sceneSetupRingProgress, 1.0);
            var sweep = 2.0 * Math.PI * progress;
            var endX = x + (radius * Math.Sin(sweep));
            var endY = y - (radius * Math.Cos(sweep));
            var figure = new PathFigure
            {
                StartPoint = new Point(x, y - radius),
                IsClosed = progress >= 1.0,
            };
            figure.Segments.Add(new ArcSegment
            {
                Point = new Point(endX, endY),
                Size = new Size(radius, radius),
                IsLargeArc = progress > 0.5,
                SweepDirection = SweepDirection.Clockwise,
            });
            sceneSetupRing.StrokeStartLineCap = PenLineCap.Round;
            sceneSetupRing.StrokeEndLineCap = PenLineCap.Round;
            sceneSetupRing.Data = new PathGeometry(new[] { figure });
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

        /// <summary>«Изменить» на «Профиле» (S147, T109ld): правка выбранного игрока, «‹ Назад» на «Профиль».
        /// Для состояний снимков (S57, T109ld).</summary>
        public void OpenProfileEdit()
        {
            OpenProfileEditor(selectedProfileId, PreGameScreen.Profile, closes: false);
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
        private void SelectProfileRow(string id)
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
                void Create()
                {
                    OpenProfileEditor(null, PreGameScreen.Profiles, closes: false);
                    Show(PreGameScreen.ProfileEdit);
                }

                items.Add(new BandItem("Новый профиль", (Action)Create));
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
        /// содержимым карточки; клик и жест открывают «Профиль»; текущий игрок отмечен.</summary>
        private BandItem PlayerCardItem(UserProfile profile, bool isCurrent)
        {
            void Pick()
            {
                SelectProfileRow(profile.Id); // выбор открывает «Профиль» (S147)
            }

            return new BandItem(profile.Name, (Action)Pick, PlayerCardContent(profile, isCurrent), isCurrent);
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

            return CurrentScreen == PreGameScreen.Menu ? GestureHintMenu : GestureHintBand;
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
            void Dance()
            {
                ProfileSelected?.Invoke(profile.Id);
            }

            void Edit()
            {
                OpenProfileEditor(profile.Id, PreGameScreen.Profile, closes: false);
                Show(PreGameScreen.ProfileEdit);
            }

            void Delete()
            {
                deleteProfileId = profile.Id;
                Show(PreGameScreen.ProfileDelete);
            }

            SetBand(false,
                new BandItem("Танцевать", (Action)Dance, selected: true),
                new BandItem("Изменить", (Action)Edit),
                new BandItem("Удалить", (Action)Delete),
                new BandItem("История", (Action)(() => Show(PreGameScreen.History))),
                new BandItem("Что потренировать", (Action)(() => Show(PreGameScreen.NextUp))),
                new BandItem("Мерки", (Action)(() => Show(PreGameScreen.Measures))));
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
                var card = MakeRowCard(text, "Открыть карточку записи попытки", () => RecordOpened?.Invoke(attempt.Seq));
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
                var card = MakeRowCard(rowText, "Открыть карточку записи танца", () => RecommendationOpened?.Invoke(pick.Seq));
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
        /// с переносом; клик и жест зовут одно действие — карточка записи (S147). Геометрию
        /// слота ряда ставит PlaceCardsRow.</summary>
        private Button MakeRowCard(string text, string tooltip, Action onClick)
        {
            var button = MakeTemplatedButton(10.0, new Thickness(10), true);
            button.HorizontalAlignment = HorizontalAlignment.Stretch;
            button.VerticalAlignment = VerticalAlignment.Stretch;
            button.ToolTip = tooltip + ": " + text;
            var label = GameStyle.MakeText(text, 15, GameStyle.Solid(GameStyle.TextColor));
            label.TextWrapping = TextWrapping.Wrap;
            label.TextAlignment = TextAlignment.Left;
            label.VerticalAlignment = VerticalAlignment.Center;
            button.Content = label;
            button.Click += (s, e) => onClick();
            Gesture.SetAction(button, onClick); // цель жеста: строка-карточка открывает карточку записи (S147)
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
            DetachFromParent(measuresScreen);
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

            void OpenColours()
            {
                Show(PreGameScreen.ProfileColours); // выбор цвета — на отдельном экране (S147)
            }

            void Remeasure()
            {
                RitualRequested?.Invoke(editingProfileId); // вход в режиме перезаписи (S67, T72b)
            }

            void Save()
            {
                SaveEditor(profile);
            }

            void Cancel()
            {
                CancelEditor();
            }

            SetBand(false,
                new BandItem("Цвет ›", (Action)OpenColours),
                new BandItem("Перезаписать мерки", (Action)Remeasure),
                new BandItem("Сохранить", (Action)Save),
                new BandItem("Отмена", (Action)Cancel));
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
                void Pick()
                {
                    editorColorIndex = index;
                    Show(PreGameScreen.ProfileEdit); // выбор возвращает на «Изменить» (S147)
                }

                // пятна полосы: содержимое-View у каждого (пустое), у выбранного надпись
                // «Выбран» — путь регрессии и голоса; рамку акцента ставит разметка ниже
                items.Add(new BandItem(string.Empty, (Action)Pick,
                    index == editorColorIndex
                        ? SelectedSpotLabel()
                        : new Grid(), index == editorColorIndex));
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

            void Delete()
            {
                if (deleteProfileId != null)
                {
                    ProfileDeleted?.Invoke(deleteProfileId); // окно удаляет профиль и его историю (trial-history, S4)
                }

                deleteProfileId = null;
                Show(PreGameScreen.Profiles); // список перестроен SetProfiles: профиль удалён
            }

            void Cancel()
            {
                deleteProfileId = null;
                Show(PreGameScreen.Profile);
            }

            SetBand(false,
                new BandItem("Удалить", (Action)Delete),
                new BandItem("Отмена", (Action)Cancel));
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

        /// <summary>«Отмена» и «‹ Назад» экрана «Изменить» (S147, T109ld): правка и создание со
        /// списка возвращают на свой уровень, создание со входа закрывает экраны профилей,
        /// карточка места входа вдвоём ведёт на вход вдвоём (trial-duel, раздел 4, T107c3).</summary>
        private void CancelEditor()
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

        /// <summary>Строит карточку записи в рамке редакции 3 (S145, T110y2): полоса из шести
        /// «0,5×», «1×», «1,5×», «2×», «Ракурс ›», «Старт» (последняя); над карточкой ряд целей
        /// по StripMath.Row(5) — «Один»/«Вдвоём» (только парный запуск), «‹» и «›» вокруг
        /// подписи «Исполнение N из M» (больше одного исполнения); сведения записи — карточкой
        /// в поле содержания (UpdateRecordStatusLine строит её). Кнопка «Назад» — шапка «‹ Записи».</summary>
        private void RebuildRecord()
        {
            contentPanel.Children.Clear();
            contentRowElements.Clear();
            contentRowButtons.Clear();
            contentRowLabel = null;
            recordSpeedButtons.Clear();
            cameraCardButton = null;
            playersOneButton = null;
            playersTwoButton = null;
            takePrevButton = null;
            takeNextButton = null;
            if (currentRecord == null)
            {
                SetBand(false);
                UpdateRecordStatusLine();
                return;
            }

            // полоса (S145): «0,5×», «1×», «1,5×», «2×», «Ракурс ›» и «Старт»; текущая ступень
            // подсвечена, «Старт» — главная кнопка: акцент всегда
            var items = new List<BandItem>();
            foreach (var (stepText, stepSpeed) in RecordSpeedSteps)
            {
                double speed = stepSpeed;
                void Pick()
                {
                    SpeedSelected?.Invoke(speed);
                }

                items.Add(new BandItem(stepText, (Action)Pick,
                    shownSpeed != null && Math.Abs(stepSpeed - shownSpeed.Value) <= 0.01));
            }

            void OpenCamera()
            {
                Show(PreGameScreen.Camera); // выбор положения — на отдельном экране (S146)
            }

            void Begin()
            {
                StartRequested?.Invoke();
            }

            items.Add(new BandItem("Ракурс ›", (Action)OpenCamera));
            items.Add(new BandItem("Старт", (Action)Begin, selected: true));
            SetBand(false, items.ToArray());
            cameraCardButton = bandButtons.Count > RecordSpeedSteps.Length ? bandButtons[RecordSpeedSteps.Length] : null;
            for (var i = 0; i < bandButtons.Count && i < RecordSpeedSteps.Length; i++)
            {
                recordSpeedButtons.Add(bandButtons[i]); // подсветка ступеней (SetSpeed)
            }

            // ряд целей над карточкой (S145, T110y2): «Один»/«Вдвоём» — только парный запуск,
            // слоты 1-2; «‹»/«›» исполнений вокруг подписи — слоты 3-5 (duo) или 2-4 (одиночный)
            var rowItems = new List<BandItem>();
            if (duoCardOn)
            {
                rowItems.Add(new BandItem("Один", (Action)(() => PlayersCountSelected?.Invoke(1)), playersCountShown == 1));
                rowItems.Add(new BandItem("Вдвоём", (Action)(() => PlayersCountSelected?.Invoke(2)), playersCountShown == 2));
            }
            else if (takes.Count > 1)
            {
                rowItems.Add(new BandItem(string.Empty, null)); // слот 1 пуст: «‹» стоит в слоте 2
            }

            if (takes.Count > 1)
            {
                rowItems.Add(new BandItem("‹", (Action)(() => StepTake(-1))));
                rowItems.Add(new BandItem(string.Empty, null, TakeLabel())); // подпись «Исполнение N из M» — не цель
                rowItems.Add(new BandItem("›", (Action)(() => StepTake(1))));
            }

            SetContentRow(rowItems.ToArray());
            playersOneButton = duoCardOn && contentRowButtons.Count > 0 ? contentRowButtons[0] : null;
            playersTwoButton = duoCardOn && contentRowButtons.Count > 1 ? contentRowButtons[1] : null;
            takePrevButton = ButtonOfContentRow("‹");
            takeNextButton = ButtonOfContentRow("›");
            ApplyTakeSteps();

            UpdateRecordStatusLine();
        }

        /// <summary>Кнопка ряда содержания с текстом надписи (T110y2): «‹»/«›» исполнений.</summary>
        private Button? ButtonOfContentRow(string text)
        {
            foreach (var button in contentRowButtons)
            {
                if (button.Content is TextBlock label && label.Text == text)
                {
                    return button;
                }
            }

            return null;
        }

        /// <summary>Подпись «Исполнение N из M» ряда карточки записи (S145, T110y2): не цель
        /// жеста; одно исполнение — подпись без счёта («Танцор 2»).</summary>
        private TextBlock TakeLabel()
        {
            var index = TakeIndex();
            var text = takes.Count > 1
                ? "Исполнение " + Math.Max(0, index + 1).ToString(System.Globalization.CultureInfo.InvariantCulture)
                    + " из " + takes.Count.ToString(System.Globalization.CultureInfo.InvariantCulture)
                : TakeTitle(takeCurrent!, Math.Max(0, index));
            return GameStyle.MakeText(text, 0.028 * LayoutHeight, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
        }

        /// <summary>Кнопка числа игроков ряда 2 (S145, T109lc): вид цели сетки, выбранная на
        /// акценте; клик и жест зовут PlayersCountSelected.</summary>
        private Button MakePlayersTarget(string title, bool selected, int count)
        {
            var button = MakeTargetButton(title);
            MarkTargetSelected(button, selected);
            void Pick()
            {
                PlayersCountSelected?.Invoke(count);
            }

            button.Click += (s, e) => Pick();
            Gesture.SetAction(button, Pick);
            return button;
        }

        /// <summary>Кнопки исполнений «‹»/«›» (S145, T109lc): на первом исполнении «‹» выключена,
        /// на последнем «›»; шаг зовёт TakeSelected с Seq соседнего исполнения — тот же путь, что
        /// прежние кнопки ряда исполнений (T95, раздел 7).</summary>
        private void ApplyTakeSteps()
        {
            var index = TakeIndex();
            if (takePrevButton != null)
            {
                takePrevButton.IsEnabled = index > 0;
                takePrevButton.Opacity = index > 0 ? 1.0 : 0.4;
            }

            if (takeNextButton != null)
            {
                takeNextButton.IsEnabled = index >= 0 && index < takes.Count - 1;
                takeNextButton.Opacity = takeNextButton.IsEnabled ? 1.0 : 0.4;
            }
        }

        /// <summary>Шаг по исполнениям: соседнее по порядку списка, за границей ничего.</summary>
        private void StepTake(int direction)
        {
            var index = TakeIndex();
            var next = index + direction;
            if (index < 0 || next < 0 || next >= takes.Count)
            {
                return;
            }

            TakeSelected?.Invoke(takes[next].Seq); // карточку перестраивает окно (OpenRecord)
        }

        /// <summary>Номер текущего исполнения в списке; нет — −1.</summary>
        private int TakeIndex()
        {
            if (takeCurrent == null)
            {
                return -1;
            }

            for (var i = 0; i < takes.Count; i++)
            {
                if (ReferenceEquals(takes[i], takeCurrent) || takes[i].Seq == takeCurrent.Seq)
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>Экран предложения показа (S106, trial-dance-flow.md, T109o2; рамка редакции 3,
        /// T110y3a): шапка экранов показа («‹ Назад» ведёт на карточку, T109lm), вопрос «Этот
        /// танец вы танцуете впервые. Посмотреть показ?» по центру поля содержания, полоса из
        /// двух кнопок — «Посмотреть» (подсвечена) и «Сразу танцевать», обе — цели жеста.</summary>
        private void RebuildPreviewOffer()
        {
            contentPanel.Children.Clear();
            contentRowElements.Clear();
            contentRowButtons.Clear();
            contentRowLabel = null;
            cardsRowElements.Clear();
            SetBand(false,
                new BandItem("Посмотреть", (Action)(() => PreviewWatchSelected?.Invoke()), selected: true),
                new BandItem("Сразу танцевать", (Action)(() => PreviewDanceSelected?.Invoke())));
            var question = GameStyle.MakeText(
                "Этот танец вы танцуете впервые. Посмотреть показ?",
                0.026 * LayoutHeight,
                GameStyle.Solid(GameStyle.TextColor),
                semiBold: true);
            question.TextAlignment = TextAlignment.Center;
            question.TextWrapping = TextWrapping.Wrap;
            question.Margin = new Thickness(0.05 * LayoutHeight, 0, 0.05 * LayoutHeight, 0);
            question.VerticalAlignment = VerticalAlignment.Center;
            question.HorizontalAlignment = HorizontalAlignment.Center;
            contentPanel.Children.Add(question);
        }

        /// <summary>Экран «Показ закончен» (S106, trial-dance-flow.md, T109o2; рамка редакции 3,
        /// T110y3a): карточка «Показ закончен» в поле содержания, полоса из двух кнопок —
        /// «Танцевать» (подсвечена; попытка через ожидание начальной позы) и «К трекам»
        /// (в главное меню).</summary>
        private void RebuildPreviewDone()
        {
            contentPanel.Children.Clear();
            contentRowElements.Clear();
            contentRowButtons.Clear();
            contentRowLabel = null;
            cardsRowElements.Clear();
            SetBand(false,
                new BandItem("Танцевать", (Action)(() => PreviewDoneDanceSelected?.Invoke()), selected: true),
                new BandItem("К трекам", (Action)(() => PreviewDoneLibrarySelected?.Invoke())));
            var title = GameStyle.MakeText(
                "Показ закончен",
                0.03 * LayoutHeight,
                GameStyle.Solid(GameStyle.TextColor),
                semiBold: true);
            title.TextAlignment = TextAlignment.Center;
            var card = new Border
            {
                Background = GameStyle.Solid(GameStyle.PanelColor),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(GameStyle.Radius),
                Padding = new Thickness(0.05 * LayoutHeight, 0.05 * LayoutHeight, 0.05 * LayoutHeight, 0.05 * LayoutHeight),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Child = title,
                IsHitTestVisible = false, // карточка текстовая: цели жеста не даёт (S106)
            };
            contentPanel.Children.Add(card);
        }

        /// <summary>Экран «Ракурс» (S146, T109lc; T109zc2; рамка редакции 3, T110y2): полоса
        /// страницами по пять — положения и «Ракурсы ›» (в ряду второго ракурса «Основной ›»);
        /// страницы строит BuildCameraPositionRows, строка состояния называет выбранные ракурсы.</summary>
        private void RebuildCamera()
        {
            BuildCameraPositionRows();
            UpdateRecordStatusLine();
        }

        /// <summary>Число страниц «Ракурса» (S146, T110y2): девять положений и «Ракурсы ›»
        /// страницами по пять (положения 1-5; положения 6-9 и «Ракурсы ›»).</summary>
        private int CountCameraPages()
        {
            return (cameraPositions.Count + 1 + CameraRowsBuilder.PerPage - 1) / CameraRowsBuilder.PerPage;
        }

        /// <summary>Листание «Ракурса» (S146, T110y2): шаг −1 или +1, за границей — ничего.</summary>
        public void TurnCameraPage(int step)
        {
            var page = cameraPage + step;
            if (page < 0 || page >= CountCameraPages())
            {
                return;
            }

            cameraPage = page;
            BuildCameraPositionRows();
            UpdateRecordStatusLine();
        }

        /// <summary>Экран «Ракурсы эталона» (S146, T109zc2; рамка редакции 3, T110y2): полоса
        /// из трёх — «Один ракурс», «Два ракурса» (выбранное подсвечено, выбор сохраняется
        /// в хранилище сразу — окно через ViewsCountSelected) и «Второй ›» (только при двух
        /// ракурсах). «‹ Назад» и «нет» головой ведут на «Ракурс» (GoBack, покачивание окна).</summary>
        private void RebuildViews()
        {
            contentPanel.Children.Clear();
            var items = CameraRowsBuilder.BuildViewsItems(shownViewCount,
                count => ViewsCountSelected?.Invoke(count), // сохранение сразу в окне (S130, S134)
                () =>
                {
                    OpenSecondRow(); // ряд второго ракурса (S146, T109zc2)
                    Show(PreGameScreen.Camera);
                });
            SetBand(false, items.ToArray());
        }

        /// <summary>
        /// Полоса экрана положений (S146, T109lc; T109zc2; рамка редакции 3, T110y2): строит
        /// CameraRowsBuilder.BuildBandItems — общий с экраном положений на паузе (T109le).
        /// Основной ряд: страница 1 — положения 1-5, страница 2 — положения 6-9 и «Ракурсы ›»;
        /// ряд второго ракурса (secondRowOpen): те же девять положений второго вида и
        /// «Основной ›». Выбор положения основного вида закрывает экран на карточку, второго
        /// вида — запоминает, экран не закрывает; состояние отдаёт окно (SetViewsState,
        /// SetCameraPositions, OpenSecondRow).
        /// </summary>
        private void BuildCameraPositionRows()
        {
            contentPanel.Children.Clear();
            contentRowElements.Clear();
            contentRowButtons.Clear();
            contentRowLabel = null;
            cameraButtons.Clear();
            cameraMainButton = null;
            cameraViewsButton = null;
            var secondRow = shownViewCount == 2 && secondRowOpen;
            var current = ViewCameraNumber(secondRow ? shownSecondCamera : shownViewCamera);
            var (pageItems, _) = CameraRowsBuilder.BuildBandItems(
                cameraPositions, current, secondRow, cameraPage,
                chosen =>
                {
                    ViewCameraSelected?.Invoke(chosen); // выбор запоминает окно (S146)
                    Show(PreGameScreen.Record); // выбор закрывает экран (S146)
                },
                chosen => SecondViewSelected?.Invoke(chosen), // второй ракурс, экран остаётся открытым (S146)
                () => Show(PreGameScreen.Views), // экран «Ракурсы эталона» (S146, T109zc2)
                BackToCameraMainRow);
            SetBand(CountCameraPages() > 1, pageItems.ToArray());
            // индикатор (S149, T110y2): «Ракурс» ходит страницами по пять
            SetPageIndicator(cameraPage < CountCameraPages() - 1, cameraPage > 0, 0.0, 0.0);
            foreach (var button in bandButtons)
            {
                if (button.Content is StackPanel column
                    && column.Children.Count > 0 && column.Children[0] is TextBlock number
                    && int.TryParse(number.Text, System.Globalization.NumberStyles.Integer,
                        System.Globalization.CultureInfo.InvariantCulture, out var position))
                {
                    cameraButtons.Add(position, button);
                }
            }

            // направление положения — 0,025 высоты площади сразу при построении («Размеры
            // шрифтов», 19.12.2026); смену размера окна ведёт UpdateGridMetrics
            CameraRowsBuilder.ApplyDirectionFonts(bandPanel, bandPanel, 0.025 * root.ActualHeight);

            var corner = bandButtons.Count > 0 ? bandButtons[bandButtons.Count - 1] : null;
            if (secondRow)
            {
                cameraMainButton = corner;
                if (cameraMainButton != null)
                {
                    cameraMainButton.ToolTip = "Положения основного ракурса";
                }
            }
            else
            {
                cameraViewsButton = corner;
                if (cameraViewsButton != null)
                {
                    cameraViewsButton.ToolTip = "Один или два ракурса эталона";
                }
            }
        }

        /// <summary>«Основной ›» (S146, T109zc2): возврат в основной ряд, число ракурсов не меняется.</summary>
        private void BackToCameraMainRow()
        {
            secondRowOpen = false;
            BuildCameraPositionRows();
            UpdateRecordStatusLine();
        }

        /// <summary>Строка состояния (S145, S146, T109lc): на карточке — название, сложность по
        /// показателям, выбранное исполнение (акцентом) и ракурс; на «Ракурсе» — число положений
        /// и выбранное; на прочих экранах пусто.</summary>
        private void UpdateRecordStatusLine()
        {
            if (CurrentScreen == PreGameScreen.Camera)
            {
                // «Положений: 9 · основной: Ракурс 1 · второй: Ракурс 7» (S146, редакция
                // 19.12.2026; T109lm): без повтора слова «Ракурс» в начале, основной и второй
                recordStatusText = "Положений: " + cameraPositions.Count.ToString(System.Globalization.CultureInfo.InvariantCulture)
                    + " · основной: " + ViewLabelText(shownViewCamera, shownViewGameForm)
                    + (shownViewCount == 2
                        ? " · второй: " + ViewLabelText(shownSecondCamera, shownViewGameForm)
                        : string.Empty);
                statusHint.Text = recordStatusText;
                return;
            }

            if (CurrentScreen != PreGameScreen.Record || currentRecord == null)
            {
                recordStatusText = string.Empty;
                SetStatusLine(string.Empty); // пустая строка на экране рамки — подсказка жестов (T110y1b)
                return;
            }

            var entry = currentRecord;
            var title = RecordTitle(entry);
            var difficulty = entry.Stats == null
                ? "Сложность —"
                : "Сложность " + entry.Stats.Difficulty(DifficultyScale.Default).ToString(System.Globalization.CultureInfo.InvariantCulture) + "/5";
            var cameraText = ViewLabelText(shownViewCamera, shownViewGameForm);
            var takeIndex = TakeIndex();
            var takeText = takeCurrent == null
                ? string.Empty
                : (takes.Count > 1
                    ? TakeTitle(takeCurrent, Math.Max(0, takeIndex)) + " (" + (takeIndex + 1).ToString(System.Globalization.CultureInfo.InvariantCulture)
                        + " из " + takes.Count.ToString(System.Globalization.CultureInfo.InvariantCulture) + ")"
                    : TakeTitle(takeCurrent, Math.Max(0, takeIndex)));

            recordStatusText = entry.GenreName + " · " + title + " · " + difficulty
                + (takeText.Length > 0 ? " · исполнение " + takeText : string.Empty) + " · " + cameraText;
            // строка состояния остаётся для подсказки жестов (S145, T110y2): сведения записи
            // уходят в карточку поля содержания
            statusHint.Inlines.Clear();
            SetStatusLine(string.Empty); // пустая строка на экране рамки — подсказка жестов (T110y1b)
            BuildRecordCard(entry, title, difficulty, cameraText, takeText);
        }

        /// <summary>Карточка записи в поле содержания (S145, T110y2): название, сложность по
        /// показателям, число камер, выбранное исполнение (акцентом) и ракурс — те же сведения,
        /// что прежде читала строка состояния. Не цель жеста; стоит под рядом целей.</summary>
        private void BuildRecordCard(RecordEntry entry, string title, string difficulty, string cameraText, string takeText)
        {
            if (recordCard != null)
            {
                contentPanel.Children.Remove(recordCard);
                recordCard = null;
            }

            var height = LayoutHeight;
            var cameras = entry.VideoCameras().Count;
            var column = new StackPanel { Orientation = Orientation.Vertical };
            var heading = GameStyle.MakeText(title, 0.032 * height, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
            heading.TextAlignment = TextAlignment.Center;
            heading.TextWrapping = TextWrapping.Wrap;
            column.Children.Add(heading);
            var line = GameStyle.MakeText(
                entry.GenreName + " · " + difficulty + " · Камер: "
                + cameras.ToString(System.Globalization.CultureInfo.InvariantCulture)
                + " · " + cameraText,
                0.023 * height, GameStyle.Solid(GameStyle.DimColor));
            line.Margin = new Thickness(0, 0.012 * height, 0, 0);
            line.TextAlignment = TextAlignment.Center;
            line.TextWrapping = TextWrapping.Wrap;
            column.Children.Add(line);
            if (takeText.Length > 0)
            {
                var take = GameStyle.MakeText("Исполнение: " + takeText, 0.023 * height, GameStyle.Solid(GameStyle.AccentColor));
                take.Margin = new Thickness(0, 0.008 * height, 0, 0);
                take.TextAlignment = TextAlignment.Center;
                take.TextWrapping = TextWrapping.Wrap;
                column.Children.Add(take);
            }

            recordCard = GameStyle.MakePlate();
            recordCard.Padding = new Thickness(24);
            recordCard.HorizontalAlignment = HorizontalAlignment.Center;
            recordCard.MaxWidth = 1.02 * height; // не шире 0,62 отношения площади к высоте
            recordCard.Child = column;
            contentPanel.Children.Add(recordCard);
            UpdateRecordCardGeometry();
        }

        /// <summary>Геометрия карточки записи (S145, правка первого контура T110y3f): при ряде
        /// целей карточка стоит с верхом 0,518 H в координатах площади — отступ считается от
        /// фактического верха поля содержания, а не от доли 0,154 H, и пересчитывается при
        /// смене размера окна (прежде отступ 0,364 H ставился один раз при построении и после
        /// смены размера низ карточки обрезался краем поля, снимки record-card). Зазор от ряда
        /// (низ кнопок 0,502 H) не меньше 0,016 H. Без ряда карточка внизу поля, как раньше.
        /// Зовут BuildRecordCard и ApplyBandFrameMetrics.</summary>
        private void UpdateRecordCardGeometry()
        {
            if (recordCard == null)
            {
                return;
            }

            var height = LayoutHeight;
            if (contentRowElements.Count > 0)
            {
                recordCard.VerticalAlignment = VerticalAlignment.Top;
                recordCard.Margin = new Thickness(0, Math.Max(0.0, 0.518 * height - ContentFieldTop()), 0, 0);
            }
            else
            {
                // ряда нет (одно исполнение, не duo): карточка внизу поля содержания, как раньше
                recordCard.VerticalAlignment = VerticalAlignment.Bottom;
                recordCard.Margin = new Thickness(0, 0, 0, 0.03 * height);
            }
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

        /// <summary>Название записи (S145): у связки «Связка N» по номеру типа, у полного танца
        /// песня или «Танец N» (DanceTitle).</summary>
        private static string RecordTitle(RecordEntry entry)
        {
            return entry.Full ? DanceTitle(entry) : "Связка " + entry.TypeNo;
        }

        /// <summary>Название танца (T98, раздел 12): песня; в каталоге прочерк — «Танец N» по номеру типа.</summary>
        private static string DanceTitle(RecordEntry entry)
        {
            return entry.Title.Length > 0 ? entry.Title : "Танец " + entry.TypeNo;
        }

        /// <summary>Подпись исполнения (T95, раздел 7): «Танцор N» — номер танцора без ведущих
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

        /// <summary>Кисть цвета профиля из строки «#7FD3FF» (S67, T68).</summary>
        private static Brush ColorBrush(string colorHex)
        {
            return GameStyle.Solid((Color)ColorConverter.ConvertFromString(colorHex));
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
        /// элементы идут в порядке слотов полосы.
        /// </summary>
        internal static (List<PreGameChrome.BandItem> Items, string CornerTitle) BuildBandItems(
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

            var cornerTitle = "Ракурсы ›";
            if (page == lastPage)
            {
                if (secondRow)
                {
                    cornerTitle = "Основной ›";
                    items.Add(new PreGameChrome.BandItem(cornerTitle, (Action)backToMain));
                }
                else
                {
                    items.Add(new PreGameChrome.BandItem(cornerTitle, (Action)openViews));
                }
            }

            return (items, cornerTitle);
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
