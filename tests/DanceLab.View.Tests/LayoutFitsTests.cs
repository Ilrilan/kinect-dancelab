using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Core.Scene;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконная проверка раскладки (T109lt2, T109lt3, specs/player/trial-layout-gesture.md, S141):
    /// экран PreGameChrome строится в корне Grid 1320 на 780 в потоке STA без создания окна,
    /// разметка Measure/Arrange/UpdateLayout, цели собираются по правилу окна
    /// CollectGestureTargets (MainWindow.cs): видимые и доступные кнопки без Tag «no-gesture»
    /// и элементы с прикреплённым Gesture.Action, границы через TransformToAncestor к корню.
    /// У элемента без показанного окна IsVisible может быть ложью, поэтому видимость тест
    /// определяет по свойству Visibility вдоль предков до корня. Правило сборки целей
    /// продублировано здесь (метод окна не трогался); позже его стоит вынести в общий
    /// помощник, чтобы тест и окно не разошлись.
    ///
    /// Проверки по брифу T109lt3:
    /// - карточка записи (S145, T109lc): состояния «несколько исполнений / одно исполнение»
    ///   и «парный режим / вне парного» (окно ставит SetPlayersSwitch: при duo видны «Один»
    ///   и «Вдвоём», вне duo они скрыты);
    /// - экран «Ракурс» (S146, T109lc): без видео — девять положений (окно зовёт
    ///   SetCameraPositions со списком положений без файлов — CardViewCameras даёт 1-9),
    ///   с видео — положений столько, сколько файлов камер (список через SetCameraPositions);
    /// - на каждом состоянии: по зонам основного поля GestureTargetsMath.Fits истинно, целей
    ///   на экране не больше 12, в одной ячейке сетки не больше одной цели (прямоугольники
    ///   целей основного поля не пересекаются), плашки шапки («‹ …» и профиль) — ширина зоны
    ///   не меньше 0,25 H, зазор до ряда 1 не меньше 0,10 H, центр не ближе 0,125 H к боковому
    ///   краю (T109lb2); высота зоны плашки меньше 0,25 H — обрезка верхним краем, допустимо;
    /// - узкое окно 990 на 780 (T109lf): экраны строятся через обёртку игровой площади
    ///   (PlayArea.Layout, как окно), площадь 990 на 600 — правило сетки проходит целиком.
    /// Итог замера 18.12.2026 (T109lt2): основное поле новых экранов проходит (меню 5 целей,
    /// «Стиль» 9/10/4, «Записи» 9 на вкладках и страницах, заглушка 0; колонки 201.6x195);
    /// после сдвига плашек от краёв в PreGameChrome (T109lb2) плашки проходят ширину, зазор
    /// и центр от края на всех экранах с шапкой: зона «‹ …» 195x121 вместо обрезанных
    /// 152.9 и 145.3, у плашки профиля прежние 195x121.5.
    /// Итог замера 18.12.2026 (T109lt3): карточка записи во всех четырёх состояниях (три
    /// исполнения/одно x парный/вне парного) и «Ракурс» без видео и с видео проходят
    /// правило сетки целиком (Fits поля, до 12 целей, одна цель в ячейке, плашки); узкое
    /// окно 990 на 780 до T109lf ловило пересечения целей поля (четыре колонки), T109lf
    /// удалило ветку и перевело тест на правило через обёртку площади.
    /// Итог замера 18.12.2026 (T109lt4): экраны профилей (S147, T109ld) проходят правило
    /// сетки целиком — «Кто играет» (одна страница из трёх; листание на десяти профилях,
    /// страницы 1 и 2), «Профиль» (тест-факт T109lt2 заменён правилом сетки), «Изменить»
    /// с полем имени, «Цвет», «Удалить», «История» и «Что потренировать» (одна страница
    /// и несколько), «Мерки» (таблица без целей, кроме шапки). Узкое окно 990 на 780
    /// дополнено четырнадцатью состояниями экранов профилей (26 всего).
    /// Экран обучения в сетке жестов (T109ze, раскладка trial-layout-gesture «Обучение»):
    /// факт старой раскладки перевёрнут — все четыре шага обучения (редакция 3, S137)
    /// проходят правило сетки; наставник в панели сцены целей не даёт, счёт времени
    /// «Держите 4 секунды» показан только на шаге остановки (T109zg: выдержка та же,
    /// что в танце — StopPoseParams.HoldSec по умолчанию).
    /// Правка T109zc2 (экран «Ракурсы эталона» и ряд второго ракурса, S146): на «Ракурсе»
    /// в пятой колонке ряда 2 кнопка «Ракурсы ›» (основной ряд) или «Основной ›» (ряд
    /// второго ракурса), строк-сегментов под кнопками больше нет; новый экран «Ракурсы
    /// эталона» — ряд 1 «Один ракурс», «Два ракурса», «Второй ›» (только при двух ракурсах),
    /// ряд 2 пуст. Числа целей: «Ракурс» девять положений 2+9+1=12 (граница MaxTargets),
    /// «Ракурсы эталона» при двух ракурсах 2+3=5, при одном 2+2=4. Узкое окно 990 на 780
    /// для новых состояний замеряется тем же тестом правила (T109lf).
    /// Экраны сцены в сетке (T109t4, S112-S118): «Проверка сцены» — 3 цели (шапка и «Позже»),
    /// макет 16:9 — наибольший прямоугольник колонок 1-4 от ряда 1 до ряда 2, шрифты от
    /// высоты площади; «Параметры сцены» — 7 целей со сценой (таблица двумя блоками по семь
    /// строк в ряду 1 целей не даёт) и 3 без сцены («Сцена не настроена» 0,028 H, «Настроить
    /// сцену» в колонке 5 ряда 2); «Полная настройка» — макет 0,20 H, колонка текста не
    /// меньше 0,34 ширины, пара по центру площади, шрифты 0,03/0,023/0,026 H; «3D сцена» —
    /// габарит рисунка не меньше 0,7 меньшей стороны холста на старте и после поворота.
    /// Узкое окно 990 на 780 дополнено десятью состояниями экранов сцены (36 всего).
    /// </summary>
    public class LayoutFitsTests
    {
        /// <summary>Размеры окна тестов (окно по умолчанию 1320 на 780, «Считалка»).</summary>
        private const double RootWidth = 1320.0;
        private const double RootHeight = 780.0;

        /// <summary>Ширина узкого окна (T109lf): при 990 на 780 окно уже 1,65 к 1, игровая
        /// площадь 990 на 600, по центру по вертикали (сдвиг 90).</summary>
        private const double NarrowRootWidth = 990.0;

        /// <summary>Допуск сравнений в пикселях: ширина/зазор сравниваются с запасом на double.</summary>
        private const double Eps = 1e-6;

        /// <summary>Карточка записи с несколькими исполнениями (S145): LO advanced m0 в каталоге
        /// игры — три исполнения, текущее среднее, листание «‹»/«›» включено.</summary>
        private const string CardSeq = "gLO_sFM_cAll_d13_mLO0_ch01";

        // ------------------------------------------------------------------
        // Вход (S74, S76): жесты выключены, целей нет.
        // ------------------------------------------------------------------

        [Fact]
        public void LoginScreen_GesturesOff_NoTargets()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                // таймаут ритуала: подсказка «Встаньте в кадр и повторите» (S111, T109s) —
                // чтобы безоконно проверить шрифты блока входа от высоты площади (T109t5)
                chrome.SetRitual(new RitualState(RitualPhase.TimedOut, 3, 1.0, null, null, true),
                    new ProfileMatch(null, 0.0), string.Empty);
                chrome.Show(PreGameScreen.Login);
            });

            Assert.Null(layout.Chrome.GestureRoot);
            Assert.Equal(0, layout.TotalCount);
            Assert.Equal(0, layout.FieldCount);
            Assert.True(layout.FieldFits);
            // блок входа от высоты площади («Размеры шрифтов», T109t5): заголовок блока
            // («Привет, …», здесь «Не получилось, повторим») 0,04 H, подсказка
            // «Встаньте в кадр и повторите» 0,028 H
            Assert.True(Math.Abs(layout.LoginHeadingFontSize - (0.04 * layout.Height)) < 0.1,
                "заголовок блока входа не 0,04 H: " + layout.LoginHeadingFontSize.ToString(CultureInfo.InvariantCulture));
            Assert.True(Math.Abs(layout.LoginNoteFontSize - (0.028 * layout.Height)) < 0.1,
                "подсказка входа не 0,028 H: " + layout.LoginNoteFontSize.ToString(CultureInfo.InvariantCulture));
        }

        // ------------------------------------------------------------------
        // Новые экраны (T109lb): пункт 1 брифа — Fits по зонам основного поля,
        // целей на экране не больше 12.
        // ------------------------------------------------------------------

        [Fact]
        public void MenuScreen_MainField_Fits()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Menu);
            });

            AssertFieldFits(layout, "Главное меню");
            // главное меню (S140, рамка редакции 3, T110y1): пять кнопок полосы,
            // «‹ Назад» в шапке нет (S142) — только плашка профиля
            Assert.Equal(5, layout.Chrome.BandCount);
            Assert.Equal(5, layout.StripCount);
            Assert.Equal(1, layout.RowCount(0)); // только плашка профиля
            Assert.True(layout.Chrome.IsBandFrame, "главное меню в новой рамке (полоса снизу)");
        }

        [Fact]
        public void StylesScreen_MainField_Fits_Page1()
        {
            var layout = BuildScreen(chrome => CatalogIntoStyles(chrome));

            AssertFieldFits(layout, "Стиль, страница 1");
            // 19 стилей страницами по 5 (S143, редакция 3, T110y1): страница 1 — пять кнопок
            // полосы, шапка из двух плашек; индикатор: «›» есть, «‹» нет
            Assert.Equal(5, layout.Chrome.BandCount);
            Assert.Equal(5, layout.StripCount);
            Assert.Equal(2, layout.RowCount(0));
            Assert.Equal(7, layout.TotalCount);
            Assert.True(layout.Chrome.PageIndicatorVisible, "индикатор листания показан на странице 1");
        }

        [Fact]
        public void StylesScreen_MainField_Fits_Page2()
        {
            var layout = BuildScreen(chrome => CatalogIntoStyles(chrome), TurnStylesForward);

            AssertFieldFits(layout, "Стиль, страница 2");
            // страница 2 — пять кнопок полосы и обе стрелки индикатора
            Assert.Equal(5, layout.Chrome.BandCount);
            Assert.Equal(7, layout.TotalCount);
            Assert.True(layout.Chrome.PageIndicatorVisible, "индикатор листания показан на странице 2");
        }

        [Fact]
        public void StylesScreen_MainField_Fits_Page3()
        {
            var layout = BuildScreen(chrome => CatalogIntoStyles(chrome), TurnStylesForwardTwice);

            AssertFieldFits(layout, "Стиль, страница 3");
            // 19 стилей: страница 3 — пять кнопок полосы, обе стрелки индикатора
            Assert.Equal(5, layout.Chrome.BandCount);
            Assert.Equal(7, layout.TotalCount);
        }

        [Fact]
        public void RecordsScreen_MainField_Fits_FirstPage()
        {
            var layout = BuildScreen(chrome => CatalogIntoRecords(chrome));

            AssertFieldFits(layout, "Записи LO, вкладка базовых, страница 1");
            // рамка T110y3a: полоса — три вкладки класса LO (базовые 12, продвинутые 18,
            // полные 9), в поле содержания ряд из пяти карточек
            Assert.True(layout.Chrome.IsBandFrame, "«Записи» в новой рамке");
            Assert.Equal(3, layout.RowCount(3)); // вкладки в полосе
            Assert.Equal(5, layout.RowCount(2)); // пять карточек ряда поля содержания
            Assert.True(layout.Chrome.PageIndicatorVisible, "индикатор листания показан (12 карточек — страницы)");
        }

        [Fact]
        public void RecordsScreen_MainField_Fits_LastPage()
        {
            var layout = BuildScreen(chrome => CatalogIntoRecords(chrome),
                (chrome, root) => chrome.ShowLastPage());

            AssertFieldFits(layout, "Записи LO, вкладка базовых, последняя страница");
            // 6 карточек базовых, 5 на страницу: последняя — 1 карточка
            Assert.Equal(1, layout.RowCount(2));
        }

        [Fact]
        public void RecordsScreen_MainField_Fits_FullTab()
        {
            var layout = BuildScreen(chrome => CatalogIntoRecords(chrome),
                (chrome, root) => chrome.SetClass(false, true));

            AssertFieldFits(layout, "Записи LO, вкладка полных, страница 1");
            // рамка T110y3a: вкладка «Полные 9» — три вкладки в полосе, пять карточек ряда
            Assert.Equal(3, layout.RowCount(3));
            Assert.Equal(5, layout.RowCount(2));
        }

        [Fact]
        public void StubScreen_MainField_Fits()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Stub);
            });

            AssertFieldFits(layout, "Заглушка «В разработке»");
            // заглушка (S140): «В разработке», целей в основном поле нет, кроме шапки
            Assert.Equal(0, layout.FieldCount);
            Assert.True(layout.StubTextFound, "текст «В разработке» не найден");
        }

        // ------------------------------------------------------------------
        // Экраны сцены (T109t2, specs/player/trial-scene.md S112-S118):
        // «Полная настройка» — кнопки шагов в ряду 2 по правилу сетки, макет
        // и подсказки в ряду 1; «3D сцена» — аксонометрия без целей, кроме шапки.
        // ------------------------------------------------------------------

        /// <summary>Полная настройка, шаг диагонали (S112; рамка T110y3b): полоса из пяти —
        /// четыре ступени и «Дальше ›», шапка — «‹ Главное» и плашка профиля.</summary>
        [Fact]
        public void SceneSetupScreen_Diagonal_MainFieldFits()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.SceneSetup);
            });

            AssertFieldFits(layout, "Полная настройка: диагональ");
            Assert.Equal(5, layout.StripCount); // четыре ступени и «Дальше ›» в полосе (T110y3b)
            Assert.Equal(7, layout.TotalCount); // шапка: «‹ Главное», плашка профиля
            AssertPlates(layout, "Полная настройка: диагональ");
        }

        /// <summary>Полная настройка, шаг готовности (S112; рамка T110y3b): одна кнопка «Готов»
        /// в полосе, макет экрана и подсказки поля содержания целей жеста не дают.</summary>
        [Fact]
        public void SceneSetupScreen_Ready_MainFieldFits()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.SceneSetup);
                chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Ready);
            });

            AssertFieldFits(layout, "Полная настройка: готовность");
            Assert.Equal(1, layout.StripCount);
            Assert.Equal(3, layout.TotalCount);
            AssertPlates(layout, "Полная настройка: готовность");
        }

        /// <summary>Полная настройка, точность низка (S113; рамка T110y3b): «Повторить
        /// настройку» и «Сохранить как есть» в полосе.</summary>
        [Fact]
        public void SceneSetupScreen_AccuracyLow_MainFieldFits()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.SceneSetup);
                chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.AccuracyLow);
            });

            AssertFieldFits(layout, "Полная настройка: точность низка");
            Assert.Equal(2, layout.StripCount);
            Assert.Equal(4, layout.TotalCount);
            AssertPlates(layout, "Полная настройка: точность низка");
        }

        /// <summary>3D сцена (S118; рамка T110y3b): рисунок в поле содержания, полосы нет,
        /// целей нет, кроме шапки.</summary>
        [Fact]
        public void Scene3dScreen_MainField_Fits()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Scene3d);
            });

            AssertFieldFits(layout, "3D сцена");
            Assert.Equal(0, layout.FieldCount);
            Assert.Equal(0, layout.StripCount); // полосы нет (S118, T110y3b)
            Assert.Equal(2, layout.TotalCount); // только «‹ Главное» и плашка профиля
            AssertPlates(layout, "3D сцена");
        }

        /// <summary>«3D сцена», открытая кнопкой главного меню (S118; дефект критика T109t5d,
        /// тот же класс, что «Мерки» T109ld2): живой путь «Главное меню» — «3D сцена» чистит
        /// ряды целей меню, остаются две шапки, правило сетки проходит; прямой вход без меню
        /// покрывает предыдущий факт.</summary>
        [Fact]
        public void Scene3dScreen_AfterMenu_MainFieldFits()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Menu);
                chrome.Show(PreGameScreen.Scene3d);
            });

            AssertFieldFits(layout, "3D сцена после главного меню");
            Assert.Equal(0, layout.FieldCount);
            Assert.Equal(2, layout.TotalCount); // только «‹ Главное» и плашка профиля
            AssertPlates(layout, "3D сцена после главного меню");
        }

        // ------------------------------------------------------------------
        // Экраны сцены в сетке жестов (S112-S118, T109t4, по снимкам
        // 19.12.2026): проверка сцены макетом на колонки 1-4, параметры
        // сцены двумя блоками по семь строк, размеры полной настройки от
        // площади, масштаб и подписи 3D сцены.
        // ------------------------------------------------------------------

        /// <summary>Проверка сцены в рамке (S114, T109t4; T110y3b): целей три (шапка и «Позже»
        /// в полосе), макет 16:9 — наибольший прямоугольник левых трёх слотов ряда содержания,
        /// тексты задания в правых двух слотах, подсказка 0,03 H.</summary>
        [Fact]
        public void SceneCheckScreen_InGestureGrid()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.SceneCheck);
                chrome.SetSceneCheck(1, 3, string.Empty);
            });

            AssertFieldFits(layout, "Проверка сцены");
            AssertPlates(layout, "Проверка сцены");
            Assert.Equal(3, layout.TotalCount); // шапка: «‹ Главное», профиль; полоса: «Позже»
            Assert.Equal(1, layout.StripCount); // «Позже» в полосе (T110y3b)

            var height = layout.Height;
            // слоты ряда содержания («Считалка», T110y3b): левые три слота под макет,
            // правые два под тексты
            var slots = StripMath.Row(5, layout.Width, height, false);
            var regionWidth = slots[2].Right - slots[0].X;

            // макет — наибольший прямоугольник 16:9 левых трёх слотов поля содержания
            // (0,154-0,733 H); прямоугольник берётся по содержимому макета (холст внутри
            // акцентной рамки 2 px)
            var mock = layout.SceneCheckMock;
            var fieldHeight = (0.733 - 0.154) * height;
            var expectedMockHeight = Math.Min(fieldHeight, regionWidth * 9.0 / 16.0) - 4.0;
            Assert.True(!mock.IsEmpty
                && Math.Abs(mock.Height - expectedMockHeight) < 1.0
                && Math.Abs(mock.Width / mock.Height - (16.0 / 9.0)) < 0.01,
                "макет проверки не 16:9 левых трёх слотов поля: " + mock.ToString()
                + ", ожидалось " + expectedMockHeight.ToString("0", CultureInfo.InvariantCulture) + " высоты");
            Assert.True(Math.Abs((mock.Left + mock.Right) / 2.0 - (slots[0].X + (regionWidth / 2.0))) < 1.0
                && Math.Abs((mock.Top + mock.Bottom) / 2.0 - ((0.154 + 0.733) / 2.0 * height)) < 2.0,
                "макет проверки не по центру левых трёх слотов поля содержания: " + mock.ToString());

            // «Позже» — кнопка полосы: слот одной кнопки не шире 0,50 H, ряд по центру
            var later = layout.SceneCheckLater;
            Assert.True(!later.IsEmpty
                && Math.Abs(later.Width - Math.Min(0.50 * height, StripMath.Slots(1, layout.Width, height, false)[0].Width)) < 1.0
                && Math.Abs(later.Height - (StripMath.BandHeightFrac * height)) < 1.0
                && Math.Abs(later.Top - (StripMath.BandTopFrac * height)) < 1.0,
                "«Позже» не кнопка полосы: " + later.ToString());

            // шрифты текстов правого блока поля от высоты площади
            Assert.True(Math.Abs(layout.SceneCheckHintFontSize - (0.03 * height)) < 0.1,
                "подсказка проверки не 0,03 H: " + layout.SceneCheckHintFontSize.ToString(CultureInfo.InvariantCulture));
            Assert.True(Math.Abs(layout.SceneCheckCounterFontSize - (0.023 * height)) < 0.1,
                "счётчик проверки не 0,023 H: " + layout.SceneCheckCounterFontSize.ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>Проверка сцены при ошибке выше допуска (S114, T110s3; рамка T110y3b): те же
        /// кнопки «Настроить сцену» и «Позже» в полосе; целей жеста четыре, подсказка и
        /// результат проверки остаются на экране.</summary>
        [Fact]
        public void SceneCheckScreen_OverTolerance_OffersSetup()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.SceneCheck);
                chrome.SetSceneCheckOverTolerance(true);
                chrome.SetSceneCheck(0, 3, "Средняя ошибка 16.3 см — точность ниже допуска");
            });

            AssertFieldFits(layout, "Проверка сцены: ошибка выше допуска");
            AssertPlates(layout, "Проверка сцены: ошибка выше допуска");
            Assert.Equal(4, layout.TotalCount); // шапка: «‹ Главное», профиль; полоса: «Настроить сцену», «Позже»
            Assert.Equal(2, layout.StripCount); // обе кнопки в полосе (T110y3b)
            Assert.True(layout.FieldNames.Contains("«Настроить сцену»"),
                "кнопки «Настроить сцену» нет среди целей: " + string.Join(", ", layout.FieldNames));
            Assert.True(layout.FieldNames.Contains("«Позже»"),
                "кнопки «Позже» нет среди целей: " + string.Join(", ", layout.FieldNames));
            Assert.True(layout.SceneCheckHintFontSize > 0,
                "подсказки проверки «Покажите рукой…» нет на экране ошибки выше допуска");
            Assert.True(layout.SceneCheckResultFontSize > 0,
                "результата проверки нет на экране ошибки выше допуска");
        }

        /// <summary>Параметры сцены со сценой (S117, T109t4; рамка T110y3b): таблица в поле
        /// содержания двумя блоками по семь строк — левый от левого края первого слота, правый
        /// от левого края четвёртого, ширина каждого два слота и зазор; шрифт 0,023 H, значение
        /// по правому краю колонки значений, пометка правее значения; полоса из пяти.</summary>
        [Fact]
        public void SceneParamsScreen_TwoBlocks_Fits()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.SetScene(DemoScene());
                chrome.Show(PreGameScreen.SceneParams);
            });

            AssertFieldFits(layout, "Параметры сцены (со сценой)");
            AssertPlates(layout, "Параметры сцены (со сценой)");
            Assert.Equal(7, layout.TotalCount); // шапка 2 + ступени 4 + «Сохранить» (полоса, T110y3b)
            Assert.Equal(5, layout.StripCount);

            var height = layout.Height;
            // блоки от слотов ряда содержания («Считалка», T110y3b): левый от первого слота,
            // правый от четвёртого
            var slots = StripMath.Row(5, layout.Width, height, false);

            var firstName = layout.SceneParamsFirstName;
            Assert.True(!firstName.IsEmpty && Math.Abs(firstName.Left - slots[0].X) < 1.0,
                "левый блок не от левого края первого слота (x=" + firstName.Left.ToString(CultureInfo.InvariantCulture)
                + ", слот " + slots[0].X.ToString(CultureInfo.InvariantCulture) + ")");
            var rightFirstName = layout.SceneParamsRightFirstName;
            Assert.True(!rightFirstName.IsEmpty && Math.Abs(rightFirstName.Left - slots[3].X) < 1.0,
                "правый блок не от левого края четвёртого слота: x=" + rightFirstName.Left.ToString(CultureInfo.InvariantCulture)
                + ", ожидалось " + slots[3].X.ToString(CultureInfo.InvariantCulture));

            // вся таблица внутри поля содержания (0,154-0,733 H)
            var fieldTop = 0.154 * height;
            var fieldBottom = 0.733 * height;
            Assert.True(firstName.Top >= fieldTop - 1.0 && firstName.Bottom <= fieldBottom + 2.0,
                "левый блок выходит из поля содержания: " + firstName.ToString());
            Assert.True(rightFirstName.Bottom <= fieldBottom + 2.0,
                "правый блок выходит из поля содержания: " + rightFirstName.ToString());

            // шрифт 0,023 H; значение по правому краю колонки значений, пометка правее значения
            Assert.True(Math.Abs(layout.SceneParamsValueFontSize - (0.023 * height)) < 0.1,
                "таблица не шрифтом 0,023 H: " + layout.SceneParamsValueFontSize.ToString(CultureInfo.InvariantCulture)
                + ", ожидалось " + (0.023 * height).ToString("0.0", CultureInfo.InvariantCulture));
            var value = layout.SceneParamsValueSample;
            var mark = layout.SceneParamsMarkSample;
            Assert.True(!value.IsEmpty && !mark.IsEmpty
                && mark.Left >= value.Right - 1.0
                && Math.Abs(mark.Top - value.Top) < 2.0,
                "пометка не правее значения в той же строке: значение " + value.ToString()
                + ", пометка " + mark.ToString());
        }

        /// <summary>Параметры сцены со сценой (S140, T109t5b): каждый текст таблицы помещается
        /// целиком, желаемая ширина не больше фактической с допуском 0,5 пикселя, на корне
        /// 1320 на 780 и на узком окне 990 на 780; шрифт таблицы между 0,02 и 0,023 высоты
        /// площади; имена строк по словарю (14 строк).</summary>
        [Fact]
        public void SceneParamsScreen_TableTextsFitColumns()
        {
            var names = new[]
            {
                "Диагональ", "Центр экрана", "Азимут экрана", "Наклон экрана",
                "Ширина экрана", "Высота экрана", "Высота сенсора", "Наклон сенсора",
                "Дистанция до экрана", "Средняя ошибка проверки", "Направление игрока",
                "Точка игрока", "Дата калибровки", "Дата проверки",
            };
            foreach (var width in new[] { RootWidth, NarrowRootWidth })
            {
                var layout = BuildScreen(width, chrome =>
                {
                    DemoProfilesInto(chrome);
                    chrome.SetScene(DemoScene());
                    chrome.Show(PreGameScreen.SceneParams);
                }, null);

                Assert.Equal(42, layout.SceneParamsTexts.Count); // два блока по 7 строк: имя, значение, пометка
                foreach (var name in names)
                {
                    Assert.True(layout.SceneParamsTexts.Count(t => t.Text == name) == 1,
                        "имя «" + name + "» не одна строка таблицы при ширине "
                        + width.ToString("0", CultureInfo.InvariantCulture));
                }

                foreach (var text in layout.SceneParamsTexts)
                {
                    Assert.True(text.DesiredWidth <= text.ActualWidth + 0.5,
                        "текст таблицы обрезан при ширине окна " + width.ToString("0", CultureInfo.InvariantCulture)
                        + ": «" + text.Text + "», желаемая "
                        + text.DesiredWidth.ToString("0.0", CultureInfo.InvariantCulture)
                        + ", фактическая " + text.ActualWidth.ToString("0.0", CultureInfo.InvariantCulture));
                    Assert.True(text.FontSize >= (0.02 * layout.Height) - 0.1
                        && text.FontSize <= (0.023 * layout.Height) + 0.1,
                        "шрифт текста «" + text.Text + "» вне полосы 0,02-0,023 высоты площади: "
                        + text.FontSize.ToString("0.0", CultureInfo.InvariantCulture));
                }
            }
        }

        /// <summary>Параметры сцены без сцены (S117, T109t4; рамка T110y3b): «Сцена не
        /// настроена» 0,028 H по центру поля содержания; целей три — шапка и «Настроить сцену»
        /// в полосе; ступеней и «Сохранить» нет.</summary>
        [Fact]
        public void SceneParamsScreen_Empty_ShowsSetupButton()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.SetScene(SceneSettings.Empty);
                chrome.Show(PreGameScreen.SceneParams);
            });

            AssertFieldFits(layout, "Параметры сцены без сцены");
            AssertPlates(layout, "Параметры сцены без сцены");
            Assert.Equal(3, layout.TotalCount); // шапка 2 + «Настроить сцену» в полосе
            Assert.Equal(1, layout.StripCount); // «Настроить сцену» — единственная кнопка полосы (T110y3b)

            var height = layout.Height;
            var width = layout.Width;
            Assert.True(Math.Abs(layout.SceneParamsEmptyFontSize - (0.028 * height)) < 0.1,
                "«Сцена не настроена» не 0,028 H: " + layout.SceneParamsEmptyFontSize.ToString(CultureInfo.InvariantCulture));
            var empty = layout.SceneParamsEmptyRect;
            Assert.True(!empty.IsEmpty
                && Math.Abs((empty.Left + empty.Right) / 2.0 - (width / 2.0)) < 1.0
                && Math.Abs((empty.Top + empty.Bottom) / 2.0 - ((0.154 + 0.733) / 2.0 * height)) < 2.0,
                "«Сцена не настроена» не по центру поля содержания: " + empty.ToString());
        }

        /// <summary>Плашка ожидания начальной позы (S104, «Размеры шрифтов», T109t5): GameChrome
        /// строится без окна; планшет шириной не меньше половины ширины площади, по центру
        /// игрового экрана, заголовок «Встаньте, как призрак» 0,04 высоты площади, подсказка
        /// конечностей 0,028 высоты.</summary>
        [Fact]
        public void StartGatePlate_HalfWidth_FontsFromArea()
        {
            Rect plateRect = Rect.Empty;
            double titleFontSize = -1;
            double hintFontSize = -1;
            StaRunner.Run(() =>
            {
                var game = new GameChrome();
                game.SetWindowSize(RootWidth, RootHeight);
                game.ShowStartGate(true);
                game.SetStartGateHint("Правая рука выше");
                var root = new Grid { Width = RootWidth, Height = RootHeight };
                root.Children.Add(game.Overlay);
                Arrange(root, RootWidth, RootHeight);
                var plate = (Border)((Grid)game.StartGateRoot).Children[0];
                plateRect = plate.TransformToAncestor(root).TransformBounds(new Rect(plate.RenderSize));
                titleFontSize = FontSizeOfText(game.Overlay, "Встаньте, как призрак");
                hintFontSize = FontSizeOfText(game.Overlay, "Правая рука выше");
            });

            Assert.True(!plateRect.IsEmpty && plateRect.Width >= (0.5 * RootWidth) - 0.5,
                "плашка ожидания уже половины ширины: " + plateRect.ToString());
            Assert.True(Math.Abs((plateRect.Left + plateRect.Right) / 2.0 - (RootWidth / 2.0)) < 1.0
                && Math.Abs((plateRect.Top + plateRect.Bottom) / 2.0 - (RootHeight / 2.0)) < 1.0,
                "плашка ожидания не по центру игрового экрана: " + plateRect.ToString());
            Assert.True(Math.Abs(titleFontSize - (0.04 * RootHeight)) < 0.1,
                "заголовок плашки ожидания не 0,04 H: " + titleFontSize.ToString(CultureInfo.InvariantCulture));
            Assert.True(Math.Abs(hintFontSize - (0.028 * RootHeight)) < 0.1,
                "подсказка плашки ожидания не 0,028 H: " + hintFontSize.ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>Полная настройка от игровой площади (S112, T109t4): макет высотой 0,20 H
        /// (16:9), подсказка 0,03 H полужирным, счётчик 0,023 H, результат 0,026 H, колонка
        /// текста не меньше 0,34 ширины, зазор не меньше 0,02 ширины; пара «макет + колонка»
        /// по центру площади.</summary>
        [Fact]
        public void SceneSetupScreen_SizesFromPlayArea()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.SceneSetup);
                chrome.SetSceneSetupHint("Выберите диагональ телевизора");
                chrome.SetSceneSetupCounter(1, 5);
                chrome.SetSceneSetupResult("Принято");
            });

            AssertFieldFits(layout, "Полная настройка: диагональ");
            AssertPlates(layout, "Полная настройка: диагональ");
            Assert.Equal(5, layout.StripCount);

            var height = layout.Height;
            var width = layout.Width;
            var mock = layout.SceneSetupMock;
            Assert.True(!mock.IsEmpty
                && Math.Abs(mock.Height - (0.20 * height)) < 1.0
                && Math.Abs(mock.Width - ((0.20 * height) * 16.0 / 9.0)) < 1.0,
                "макет полной настройки не 0,20 H (16:9): " + mock.ToString()
                + ", ожидалось " + (0.20 * height).ToString("0", CultureInfo.InvariantCulture) + " высоты");

            var text = layout.SceneSetupText;
            Assert.True(!text.IsEmpty && text.Width >= (0.34 * width) - 1.0,
                "колонка текста уже 0,34 ширины: " + text.Width.ToString("0", CultureInfo.InvariantCulture)
                + ", ожидалось не меньше " + (0.34 * width).ToString("0", CultureInfo.InvariantCulture));
            Assert.True(text.Left - mock.Right >= (0.02 * width) - 1.0,
                "зазор между макетом и колонкой текста меньше 0,02 ширины: "
                + (text.Left - mock.Right).ToString("0", CultureInfo.InvariantCulture));

            // пара «макет + колонка» по центру поля содержания (0,154-0,733 H) по горизонтали
            // и по вертикали (рамка T110y3b)
            var pairLeft = Math.Min(mock.Left, text.Left);
            var pairRight = Math.Max(mock.Right, text.Right);
            var pairTop = Math.Min(mock.Top, text.Top);
            var pairBottom = Math.Max(mock.Bottom, text.Bottom);
            Assert.True(Math.Abs((pairLeft + pairRight) / 2.0 - (width / 2.0)) < 2.0
                && Math.Abs((pairTop + pairBottom) / 2.0 - ((0.154 + 0.733) / 2.0 * height)) < 2.0,
                "пара «макет + колонка» не по центру поля содержания: x="
                + ((pairLeft + pairRight) / 2.0).ToString("0", CultureInfo.InvariantCulture)
                + " из " + (width / 2.0).ToString("0", CultureInfo.InvariantCulture)
                + ", y=" + ((pairTop + pairBottom) / 2.0).ToString("0", CultureInfo.InvariantCulture)
                + " из " + ((0.154 + 0.733) / 2.0 * height).ToString("0", CultureInfo.InvariantCulture));

            Assert.True(Math.Abs(layout.SceneSetupHintFontSize - (0.03 * height)) < 0.1,
                "подсказка полной настройки не 0,03 H: " + layout.SceneSetupHintFontSize.ToString(CultureInfo.InvariantCulture));
            Assert.True(Math.Abs(layout.SceneSetupCounterFontSize - (0.023 * height)) < 0.1,
                "счётчик полной настройки не 0,023 H: " + layout.SceneSetupCounterFontSize.ToString(CultureInfo.InvariantCulture));
            Assert.True(Math.Abs(layout.SceneSetupResultFontSize - (0.026 * height)) < 0.1,
                "результат полной настройки не 0,026 H: " + layout.SceneSetupResultFontSize.ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>Масштаб 3D сцены (S118, T109t4): рисунок занимает не меньше 0,7 меньшей
        /// стороны холста по наибольшему измерению — при старте и после поворота вида;
        /// подсказка вращения и подписи рисунка 0,02 H (T109t5c).</summary>
        [Fact]
        public void Scene3dScreen_ScalesToCanvas()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.SetScene(DemoScene());
                chrome.Show(PreGameScreen.Scene3d);
            });

            AssertFieldFits(layout, "3D сцена");
            AssertScaleRule(layout, "3D сцена на старте");

            var rotated = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.SetScene(DemoScene());
                chrome.Show(PreGameScreen.Scene3d);
            }, (chrome, root) => chrome.Scene3dCanvas.RotateAxon(40.0, -20.0));

            AssertScaleRule(rotated, "3D сцена после поворота");
            Assert.True(Math.Abs(layout.Scene3dHintFontSize - (0.02 * layout.Height)) < 0.1,
                "подсказка вращения не 0,02 H: " + layout.Scene3dHintFontSize.ToString(CultureInfo.InvariantCulture));
            Assert.True(Math.Abs(layout.Scene3dLabelFontSize - (0.02 * layout.Height)) < 0.1,
                "шрифт подписей рисунка не 0,02 H: " + layout.Scene3dLabelFontSize.ToString(CultureInfo.InvariantCulture));
            Assert.True(Math.Abs(rotated.Scene3dLabelFontSize - (0.02 * rotated.Height)) < 0.1,
                "шрифт подписей рисунка после поворота не 0,02 H: "
                + rotated.Scene3dLabelFontSize.ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>Подписи 3D сцены вне линий рисунка и не наезжают друг на друга (S118,
        /// T109t5b; T109t5c): на виде по умолчанию с демо-сценой ни одна подпись
        /// («Телевизор 65″», «Сенсор») не пересекает отрезки рисунка: прямоугольник
        /// телевизора, пирамиду сенсора, игрока, и никакие две подписи не пересекаются.</summary>
        [Fact]
        public void Scene3dScreen_LabelsClearOfDrawing()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.SetScene(DemoScene());
                chrome.Show(PreGameScreen.Scene3d);
            });

            Assert.True(layout.Scene3dLabelsClear,
                "подписи 3D сцены пересекают линии рисунка или другие подписи на виде по умолчанию");
        }

        /// <summary>Правило масштаба 3D сцены (T109t4): габарит рисунка не меньше 0,7 меньшей
        /// стороны холста и не больше меньшей стороны (рисунок масштабируется под холст).</summary>
        private static void AssertScaleRule(Layout layout, string label)
        {
            var minSide = Math.Min(layout.Scene3dCanvasSize.Width, layout.Scene3dCanvasSize.Height);
            var bounds = layout.Scene3dBounds;
            var largest = bounds.IsEmpty ? 0.0 : Math.Max(bounds.Width, bounds.Height);
            Assert.True(!bounds.IsEmpty && largest >= (0.7 * minSide) - 0.5,
                "«" + label + "»: габарит рисунка " + largest.ToString("0", CultureInfo.InvariantCulture)
                + " меньше 0,7 меньшей стороны холста " + minSide.ToString("0", CultureInfo.InvariantCulture)
                + " (габарит " + bounds.ToString() + ")");
            Assert.True(largest <= minSide + 1.0,
                "«" + label + "»: рисунок больше меньшей стороны холста: " + largest.ToString("0", CultureInfo.InvariantCulture));
        }

        // ------------------------------------------------------------------
        // Карточка записи (S145, T109lc) и экран «Ракурс» (S146, T109lc):
        // пункт 1 брифа T109lt3 — на каждом состоянии Fits по зонам основного
        // поля истинно, целей не больше 12, в одной ячейке сетки не больше
        // одной цели, плашки шапки проходят ширину, зазор и центр от края.
        // ------------------------------------------------------------------

        /// <summary>Карточка записи с несколькими исполнениями (LO advanced m0 — три) в парном
        /// режиме: окно зовёт SetDuoHeader и SetPlayersSwitch(true, 2) — «Один» и «Вдвоём» видны;
        /// исполнений больше одного — листание «‹» и «›» включено (текущее — среднее). Ряд 1:
        /// четыре ступени скорости и «Ракурс ›»; ряд 2: «Один», «Вдвоём», «‹», «›», «Старт».</summary>
        [Fact]
        public void RecordCard_MultipleTakes_Duo_MainFieldFits()
        {
            var layout = BuildScreen(chrome => RecordCardInto(chrome, duo: true, multipleTakes: true));

            AssertFieldFits(layout, "Карточка записи: три исполнения, парный режим");
            Assert.Equal(4, layout.RowCount(2)); // ряд: «Один», «Вдвоём», «‹», «›» (подпись не цель)
            Assert.Equal(6, layout.StripCount - layout.RowCount(2)); // полоса из шести
            Assert.Equal(12, layout.TotalCount);
            AssertPlates(layout, "Карточка записи: три исполнения, парный режим");
        }

        /// <summary>Карточка записи с несколькими исполнениями вне парного режима: «Один» и
        /// «Вдвоём» скрыты, остаются листание исполнений и «Старт».</summary>
        [Fact]
        public void RecordCard_MultipleTakes_NoDuo_MainFieldFits()
        {
            var layout = BuildScreen(chrome => RecordCardInto(chrome, duo: false, multipleTakes: true));

            AssertFieldFits(layout, "Карточка записи: три исполнения, вне парного");
            Assert.Equal(2, layout.RowCount(2)); // ряд: «‹», «›» и подпись-не-цель
            Assert.Equal(6, layout.StripCount - layout.RowCount(2)); // полоса из шести
            Assert.Equal(10, layout.TotalCount);
            AssertPlates(layout, "Карточка записи: три исполнения, вне парного");
        }

        /// <summary>Карточка записи с одним исполнением (полный танец: исполнение одно) в парном
        /// режиме: листания исполнений нет (S145: «‹» и «›» только когда исполнений больше
        /// одного), ряд 2 — «Один», «Вдвоём», «Старт».</summary>
        [Fact]
        public void RecordCard_OneTake_Duo_MainFieldFits()
        {
            var layout = BuildScreen(chrome => RecordCardInto(chrome, duo: true, multipleTakes: false));

            AssertFieldFits(layout, "Карточка записи: одно исполнение, парный режим");
            Assert.Equal(2, layout.RowCount(2)); // ряд: «Один», «Вдвоём»
            Assert.Equal(6, layout.StripCount - layout.RowCount(2)); // полоса из шести
            Assert.Equal(10, layout.TotalCount);
            AssertPlates(layout, "Карточка записи: одно исполнение, парный режим");
        }

        /// <summary>Карточка записи с одним исполнением вне парного режима: ряд 2 — один «Старт».</summary>
        [Fact]
        public void RecordCard_OneTake_NoDuo_MainFieldFits()
        {
            var layout = BuildScreen(chrome => RecordCardInto(chrome, duo: false, multipleTakes: false));

            AssertFieldFits(layout, "Карточка записи: одно исполнение, вне парного");
            Assert.Equal(0, layout.RowCount(2)); // ряда нет: вне duo и исполнение одно (S145)
            Assert.Equal(6, layout.StripCount); // полоса из шести
            Assert.Equal(8, layout.TotalCount);
            AssertPlates(layout, "Карточка записи: одно исполнение, вне парного");
        }

        /// <summary>Экран «Ракурс» без видео (S146, T109lc; T109zc2): девять положений — окно
        /// зовёт SetCameraPositions со списком положений без файлов (CardViewCameras даёт 1-9).
        /// Ряд 1 положения 1-5, ряд 2 положения 6-9 и «Ракурсы ›» пятой колонки.</summary>
        [Fact]
        public void CameraScreen_NoVideo_NinePositions_MainFieldFits()
        {
            var layout = BuildScreen(chrome => CameraScreenInto(chrome, AllNinePositions()));

            AssertFieldFits(layout, "Ракурс: девять положений (без видео)");
            Assert.Equal(9, layout.CameraButtonCount);
            Assert.Equal(5, layout.StripCount); // страница 1: положения 1-5 (S146, T110y2)
            Assert.Equal(7, layout.TotalCount);
            Assert.True(layout.FieldNames.Any(n => n.Contains("1 Спереди")), "подпись «1 Спереди» не найдена: "
                + string.Join(", ", layout.FieldNames));
            Assert.True(layout.FieldNames.Any(n => n.Contains("5 Сзади")), "подпись «5 Сзади» не найдена: "
                + string.Join(", ", layout.FieldNames));
            Assert.True(layout.FieldNames.All(n => !n.Contains("7 Слева")),
                "положение 7 стоит на странице 2, а показана страница 1: " + string.Join(", ", layout.FieldNames));
            // направление положения — 0,025 высоты площади («Размеры шрифтов», T109t5)
            Assert.True(Math.Abs(layout.CameraDirectionFontSize - (0.025 * layout.Height)) < 0.1,
                "направление положения не 0,025 H: " + layout.CameraDirectionFontSize.ToString(CultureInfo.InvariantCulture));
            AssertPlates(layout, "Ракурс: девять положений (без видео)");
        }

        /// <summary>Экран «Ракурс» с видео (S146, T109lc): положений столько, сколько файлов
        /// камер — список окно передаёт через SetCameraPositions (MainWindow, CardViewCameras).
        /// Проба: файлы положений 1, 3, 5, 7; «Ракурсы ›» всегда в ряду 2.</summary>
        [Fact]
        public void CameraScreen_WithVideo_AvailablePositions_MainFieldFits()
        {
            var layout = BuildScreen(chrome => CameraScreenInto(chrome, new List<int> { 1, 3, 5, 7 }));

            AssertFieldFits(layout, "Ракурс: положения 1, 3, 5, 7 (с видео)");
            Assert.Equal(4, layout.CameraButtonCount);
            Assert.Equal(5, layout.StripCount); // одна страница: четыре положения и «Ракурсы ›»
            Assert.Equal(7, layout.TotalCount);
            AssertPlates(layout, "Ракурс: положения 1, 3, 5, 7 (с видео)");
        }

        /// <summary>Ряд второго ракурса экрана «Ракурс» (S146, T109zc2; страницы по пять,
        /// T110y2): страница 2 несёт положения 6-9 и «Основной ›»; положение второго вида
        /// «7 Слева» на странице 2 подсвечено.</summary>
        [Fact]
        public void CameraScreen_SecondRow_NinePositions_MainFieldFits()
        {
            var layout = BuildScreen(chrome =>
            {
                CameraScreenInto(chrome, AllNinePositions());
                chrome.SetViewsState(2, "c03");
                chrome.OpenSecondRow();
                chrome.TurnPage(1); // «Основной ›» и положения 6-9 на странице 2 (S146, T110y2)
            });

            AssertFieldFits(layout, "Ракурс: ряд второго ракурса, страница 2");
            Assert.Equal(9, layout.CameraButtonCount);
            Assert.Equal(5, layout.StripCount); // положения 6-9 и «Основной ›»
            Assert.Equal(7, layout.TotalCount);
            Assert.True(layout.FieldNames.Any(n => n.Contains("Основной ›")), "кнопка «Основной ›» не найдена: "
                + string.Join(", ", layout.FieldNames));
            Assert.True(layout.FieldNames.Any(n => n.Contains("7 Слева")), "положение второго вида «7 Слева» не найдено: "
                + string.Join(", ", layout.FieldNames));
            AssertPlates(layout, "Ракурс: ряд второго ракурса, страница 2");
        }

        /// <summary>Экран «Ракурсы эталона» при двух ракурсах (S146, T109zc2): ряд 1 — «Один
        /// ракурс», «Два ракурса» (выбрано) и «Второй ›»; ряд 2 пуст; целей пять с шапкой.</summary>
        [Fact]
        public void ViewsScreen_TwoViews_ThreeButtons_MainFieldFits()
        {
            var layout = BuildScreen(chrome => ViewsScreenInto(chrome, viewCount: 2));

            AssertFieldFits(layout, "Ракурсы эталона: два ракурса");
            Assert.Equal(3, layout.StripCount); // полоса из трёх (S146, T110y2)
            Assert.Equal(3, layout.FieldCount);
            Assert.Equal(5, layout.TotalCount);
            Assert.True(layout.FieldNames.Any(n => n.Contains("Один ракурс")), "кнопка «Один ракурс» не найдена: "
                + string.Join(", ", layout.FieldNames));
            Assert.True(layout.FieldNames.Any(n => n.Contains("Два ракурса")), "кнопка «Два ракурса» не найдена: "
                + string.Join(", ", layout.FieldNames));
            Assert.True(layout.FieldNames.Any(n => n.Contains("Второй ›")), "кнопка «Второй ›» не найдена: "
                + string.Join(", ", layout.FieldNames));
            Assert.Equal("Ракурсы эталона", layout.HeaderText);
            AssertPlates(layout, "Ракурсы эталона: два ракурса");
        }

        /// <summary>Экран «Ракурсы эталона» при одном ракурсе (S146, T109zc2): «Второй ›» скрыта,
        /// ряд 1 — две кнопки, целей четыре с шапкой.</summary>
        [Fact]
        public void ViewsScreen_OneView_MainFieldFits()
        {
            var layout = BuildScreen(chrome => ViewsScreenInto(chrome, viewCount: 1));

            AssertFieldFits(layout, "Ракурсы эталона: один ракурс");
            Assert.Equal(2, layout.StripCount); // «Второй ›» скрыта (S146, T110y2)
            Assert.Equal(2, layout.FieldCount);
            Assert.Equal(4, layout.TotalCount);
            Assert.True(layout.FieldNames.All(n => !n.Contains("Второй ›")), "«Второй ›» видна при одном ракурсе: "
                + string.Join(", ", layout.FieldNames));
            AssertPlates(layout, "Ракурсы эталона: один ракурс");
        }

        // ------------------------------------------------------------------
        // Экраны показа (S106, trial-dance-flow.md, T109o2): предложение показа
        // и «Показ закончен» — правило сетки, как у остальных экранов.
        // ------------------------------------------------------------------

        /// <summary>Предложение показа (S106, T109o2; рамка T110y3a): вопрос «Этот танец вы
        /// танцуете впервые. Посмотреть показ?» по центру поля содержания (не цель), полоса из
        /// двух кнопок — «Посмотреть» (подсвечена) и «Сразу танцевать» — цели жеста; целей
        /// четыре с шапкой.</summary>
        [Fact]
        public void PreviewOfferScreen_TwoButtons_MainFieldFits()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.PreviewOffer);
            });

            AssertFieldFits(layout, "Предложение показа");
            Assert.True(layout.Chrome.IsBandFrame, "предложение показа в новой рамке");
            Assert.Equal(0, layout.RowCount(2)); // вопрос — текст, целей нет
            Assert.Equal(2, layout.RowCount(3)); // полоса: «Посмотреть» и «Сразу танцевать»
            Assert.Equal(4, layout.TotalCount); // + две плашки шапки («‹ Записи», профиль)
            var watch = layout.Targets.FirstOrDefault(t => t.Name.Contains("Посмотреть"));
            var dance = layout.Targets.FirstOrDefault(t => t.Name.Contains("Сразу танцевать"));
            Assert.True(watch != null, "кнопка «Посмотреть» не найдена: " + string.Join(", ", layout.FieldNames));
            Assert.True(dance != null, "кнопка «Сразу танцевать» не найдена: " + string.Join(", ", layout.FieldNames));
            Assert.True(layout.Chrome.BandTitles[0] == "Посмотреть"
                    && layout.Chrome.BandTitles[1] == "Сразу танцевать",
                "полоса предложения: «Посмотреть» первая (подсвечена), «Сразу танцевать» вторая");
            Assert.Equal("Показ", layout.HeaderText);
            AssertPlates(layout, "Предложение показа");
        }

        /// <summary>«Показ закончен» (S106, T109o2; рамка T110y3a): карточка «Показ закончен»
        /// в поле содержания (не цель), полоса из двух кнопок — «Танцевать» (подсвечена) и
        /// «К трекам»; целей четыре с шапкой.</summary>
        [Fact]
        public void PreviewDoneScreen_TwoButtons_MainFieldFits()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.PreviewDone);
            });

            AssertFieldFits(layout, "Показ закончен");
            Assert.True(layout.Chrome.IsBandFrame, "«Показ закончен» в новой рамке");
            Assert.Equal(0, layout.RowCount(2)); // карточка — текст, целей нет
            Assert.Equal(2, layout.RowCount(3)); // полоса: «Танцевать» и «К трекам»
            Assert.Equal(4, layout.TotalCount); // + две плашки шапки
            var danceTile = layout.Targets.FirstOrDefault(t => t.Name.Contains("Танцевать"));
            var tracksTile = layout.Targets.FirstOrDefault(t => t.Name.Contains("К трекам"));
            Assert.True(danceTile != null, "кнопка «Танцевать» не найдена: " + string.Join(", ", layout.FieldNames));
            Assert.True(tracksTile != null, "кнопка «К трекам» не найдена: " + string.Join(", ", layout.FieldNames));
            Assert.True(layout.Chrome.BandTitles[0] == "Танцевать"
                    && layout.Chrome.BandTitles[1] == "К трекам",
                "полоса итогов показа: «Танцевать» первая (подсвечена), «К трекам» вторая");
            Assert.Equal("Показ закончен", layout.HeaderText);
            AssertPlates(layout, "Показ закончен");
        }

        // ------------------------------------------------------------------
        // Узкое окно 990 на 780 (T109lf): окно уже 1,65 к 1, игровая площадь
        // 990 на 600 по центру по вертикали; экраны строятся через ту же
        // обёртку площади, что окно (PlayArea.Layout).
        // ------------------------------------------------------------------

        /// <summary>Правило сетки на узком окне 990 на 780 (T109lf, «Считалка»): площадь 990
        /// на 600 (сдвиг сверху 90), на всех экранах одна цель в ячейке, Fits основного поля
        /// истинно, целей не больше 12, плашки шапки проходят по размерам площади. Прежний
        /// факт (Skip до T109lf: четыре колонки, пересечения на 12 экранах из 26) перевёрнут:
        /// ветка четырёх колонок удалена, ряд всегда из пяти. С T109t4 в перечне все состояния
        /// экранов сцены: шаги полной настройки, «3D сцена», «Проверка сцены», «Параметры
        /// сцены» со сценой и без (36 состояний).</summary>
        [Fact]
        public void NarrowRoot990_PlayAreaRule()
        {
            // расчёт площади общий с окном: 990 на 780 -> площадь 990 на 600, сдвиг 90;
            // окно не уже 1,65 к 1 (1320 на 780) -> площадь равна окну
            Assert.Equal((990.0, 600.0, 90.0), PlayArea.Layout(NarrowRootWidth, RootHeight));
            Assert.Equal((RootWidth, RootHeight, 0.0), PlayArea.Layout(RootWidth, RootHeight));

            var lines = new List<string>();
            foreach (var (label, feed, interact) in NarrowScreens())
            {
                var layout = BuildScreen(NarrowRootWidth, feed, interact);
                var problems = new List<string>();
                AppendFieldCollisionProblems(layout, problems);
                if (!layout.FieldFits)
                {
                    problems.Add("поле не помещается: самая сжатая зона поля " + layout.TightestField);
                }

                if (layout.TotalCount > GestureTargetsMath.MaxTargets)
                {
                    problems.Add("целей на экране " + layout.TotalCount + " больше " + GestureTargetsMath.MaxTargets);
                }

                if (layout.TotalCount > 0)
                {
                    // на шаге показов полной настройки целей нет (плашки шапки вне целей,
                    // T110y3b) — правило плашек неприменимо
                    AppendPlateRuleProblems(layout, problems);
                }
                lines.Add(label + ": целей поле=" + layout.FieldCount + ", всего=" + layout.TotalCount
                    + (problems.Count == 0 ? ", правило проходит" : ", нарушения: " + string.Join("; ", problems)));
            }

            Assert.True(lines.All(line => line.Contains("правило проходит")),
                "Узкое окно 990 на 780 (площадь 990 на 600), правило сетки (S141, T109lf): "
                + Environment.NewLine + string.Join(Environment.NewLine, lines));
        }

        // ------------------------------------------------------------------
        // Плашки шапки (S142): пункт 2 брифа — ширина зоны плашки не меньше
        // 0,25 H (или ширины кнопки, если кнопка шире), зазор между зоной
        // плашки и любой зоной ряда 1 не меньше 0,10 H.
        // ------------------------------------------------------------------

        [Fact]
        public void HeaderPlates_WidthAndGap_Menu()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Menu);
            });

            AssertPlates(layout, "Главное меню");
        }

        /// <summary>Плашки шапки «Стиля» (S142, T109lb2): «‹ Главное» шириной 94.7 стоит на
        /// отступе 50,2 (0,125 H − половина ширины), зона 195x121 без обрезки боком; плашка
        /// профиля проходит без сдвига (центр в 118,8 от правого края при нужных 97,5).</summary>
        [Fact]
        public void HeaderPlates_WidthAndGap_Styles()
        {
            var layout = BuildScreen(chrome => CatalogIntoStyles(chrome));

            AssertPlates(layout, "Стиль");
        }

        /// <summary>Плашки шапки «Записей» (S142, T109lb2): «‹ Стили» шириной 79.6 стоит на
        /// отступе 57,7 (0,125 H − половина ширины), зона 195x121 без обрезки боком; плашка
        /// профиля проходит без сдвига.</summary>
        [Fact]
        public void HeaderPlates_WidthAndGap_Records()
        {
            var layout = BuildScreen(chrome => CatalogIntoRecords(chrome));

            AssertPlates(layout, "Записи");
        }

        // ------------------------------------------------------------------
        // Боковые поля ряда («Считалка», уточнение 19.12.2026, T109lm):
        // колонка (W − (n−1)·0,10 H − 2m)/n при поле m не меньше 0,05 H; если
        // при таком поле колонка вышла бы меньше 0,25 H, колонка 0,25 H, а
        // поле — половина того, что осталось (при отношении площади 1,65 к 1
        // поле нулевое); ряд центрируется.
        // ------------------------------------------------------------------

        /// <summary>Боковые поля ряда целей: числа по формуле RowSideMargin на окнах 1320x780
        /// (колонка 186 меньше 0,25 H: поле половина остатка), 1920x1080 (колонка 276: поле
        /// 0,05 H), 990x600 (площадь ровно 1,65 к 1: поле нулевое) и для ряда из четырёх
        /// (меню паузы); ряд 1 главного меню центрирован — крайние цели на равных полях.</summary>
        [Fact]
        public void MainField_SideMargins_Menu()
        {
            Assert.Equal(16.5, PreGameChrome.RowSideMargin(RootWidth, RootHeight, 5), 4);
            Assert.Equal(54.0, PreGameChrome.RowSideMargin(1920.0, 1080.0, 5), 4);
            Assert.Equal(0.0, PreGameChrome.RowSideMargin(990.0, 600.0, 5), 4);
            Assert.Equal(39.0, PreGameChrome.RowSideMargin(RootWidth, RootHeight, 4), 4);

            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Menu);
            });

            // меню в новой рамке (T110y1): полоса по боковым полям 0,062 H (48,36 в окне 1320),
            // крайние кнопки на равных полях
            var field = layout.StripZones.OrderBy(z => z.X).ToList();
            Assert.Equal(5, field.Count);
            Assert.Equal(48.36, field.First().X, 2);
            Assert.Equal(48.36, layout.Width - field.Last().Right, 2);
        }

        /// <summary>Плашки шапки заглушки (S142, T109lb2): та же «‹ Главное» на отступе 50,2,
        /// зона 195x121 без обрезки боком; плашка профиля проходит без сдвига. Основное поле
        /// пусто (заглушка целей не имеет), зазор до ряда 1 неприменим.</summary>
        [Fact]
        public void HeaderPlates_WidthAndGap_Stub()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Stub);
            });

            AssertPlates(layout, "Заглушка");
        }

        // ------------------------------------------------------------------
        // Экраны профилей (S147, T109ld): пункт 1 брифа T109lt4 — на каждом
        // состоянии Fits по зонам основного поля истинно, целей не больше 12,
        // в одной ячейке не больше одной цели, плашки шапки проходят ширину,
        // зазор и центр от края. Тест-факт «Профиль» из T109lt2 заменён
        // правилом сетки: экран перестроен (T109ld). Остался фактом только
        // старый экран обучения.
        // ------------------------------------------------------------------

        /// <summary>«Кто играет» с демо-хранилищем (S68: «Демо», «Аня», «Гость») — одна
        /// страница без листания: три карточки ряда 1 и «Новый профиль» в ряду 2.</summary>
        [Fact]
        public void ProfilesScreen_DemoThree_MainFieldFits()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Profiles);
            });

            AssertFieldFits(layout, "Кто играет: три профиля, одна страница");
            Assert.Equal(4, layout.StripCount); // три карточки и «Новый профиль» (S147, T110y2)
            Assert.Equal(4, layout.FieldCount);
            Assert.Equal(6, layout.TotalCount);
            AssertPlates(layout, "Кто играет: три профиля, одна страница");
        }

        /// <summary>«Кто играет» с числом игроков, дающим страницы с листанием (S147; страницы
        /// по пять, T110y2): десять профилей и «Новый профиль» — три страницы (5, 5, 1);
        /// страница 1 — пять карточек полосы, листание у края. Демо-хранилище страниц с
        /// листанием не даёт (три профиля), хранилище из десяти построено тестом через
        /// общедоступные UserProfile.Create и ProfileStoreState.</summary>
        [Fact]
        public void ProfilesScreen_Paged_FirstPage_MainFieldFits()
        {
            var layout = BuildScreen(chrome =>
            {
                PagedProfilesInto(chrome);
                chrome.Show(PreGameScreen.Profiles);
            });

            AssertFieldFits(layout, "Кто играет: десять профилей, страница 1");
            Assert.Equal(5, layout.StripCount); // пять карточек, «Новый профиль» на последней странице
            Assert.True(layout.Chrome.PageIndicatorVisible, "индикатор листания показан на «Кто играет»");
            Assert.Equal(7, layout.TotalCount);
            AssertPlates(layout, "Кто играет: десять профилей, страница 1");
        }

        /// <summary>«Кто играет», страница 2 листания (S147, T110y2): пять карточек полосы,
        /// «Новый профиль» остаётся на третьей странице; листание — TurnPage (тот же путь,
        /// что у листания у края).</summary>
        [Fact]
        public void ProfilesScreen_Paged_SecondPage_MainFieldFits()
        {
            var layout = BuildScreen(chrome =>
            {
                PagedProfilesInto(chrome);
                chrome.Show(PreGameScreen.Profiles);
            }, (chrome, root) => chrome.TurnPage(1));

            AssertFieldFits(layout, "Кто играет: десять профилей, страница 2");
            Assert.Equal(5, layout.StripCount);
            Assert.Equal(7, layout.TotalCount);
            AssertPlates(layout, "Кто играет: десять профилей, страница 2");
        }

        /// <summary>«Профиль» (S147): шесть плиток вокруг выбранного игрока — ряд 1
        /// «Танцевать», «Изменить», «Удалить», ряд 2 «История», «Что потренировать»,
        /// «Мерки»; сводка игрока в строке состояния (вне целей).</summary>
        [Fact]
        public void ProfileScreen_SixTiles_MainFieldFits()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Profile);
            });

            AssertFieldFits(layout, "Профиль: шесть плиток");
            Assert.Equal(6, layout.StripCount); // полоса из шести (S147, T110y2)
            Assert.Equal(6, layout.FieldCount);
            Assert.Equal(8, layout.TotalCount);
            AssertPlates(layout, "Профиль: шесть плиток");
        }

        /// <summary>«Изменить» с полем имени (S147): путь окна — «Профиль», затем
        /// OpenProfileEdit (публичный метод окна для состояний снимков). Сенсор в обычной
        /// игре работает (SetSensor(true)) — «Перезаписать мерки» доступна. Ряд 1 «Цвет ›»,
        /// ряд 2 «Перезаписать мерки», «Сохранить», «Отмена»; поле имени занимает строку
        /// состояния и целью жеста не является (проверяется наличие видимого TextBox).</summary>
        [Fact]
        public void ProfileEditScreen_NameField_MainFieldFits()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Profile);
                chrome.SetSensor(true); // в обычной игре сенсор работает (S67)
                chrome.OpenProfileEdit();
            });

            AssertFieldFits(layout, "Изменить: поле имени");
            Assert.Equal(4, layout.StripCount); // «Цвет ›», «Перезаписать мерки», «Сохранить», «Отмена»
            Assert.Equal(4, layout.FieldCount);
            Assert.Equal(6, layout.TotalCount);
            Assert.True(layout.NameFieldFound, "поле имени (TextBox) в строке состояния не найдено");
            AssertPlates(layout, "Изменить: поле имени");
        }

        /// <summary>«Цвет» (S147): шесть крупных пятен палитры, по три в ряду; путь окна —
        /// «Цвет ›» ряда 1 «Изменить» (клик поднимает Click, обработчик вызывает Show).</summary>
        [Fact]
        public void ProfileColoursScreen_SixSpots_MainFieldFits()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Profile);
                chrome.OpenProfileEdit();
            }, (chrome, root) => chrome.Show(PreGameScreen.ProfileColours)); // «Цвет ›» полосы зовёт тот же Show

            AssertFieldFits(layout, "Цвет: шесть пятен");
            Assert.Equal(6, layout.StripCount); // шесть пятен полосы (S147, T110y2)
            Assert.Equal(6, layout.FieldCount);
            Assert.Equal(8, layout.TotalCount);
            Assert.True(layout.FieldNames.Any(n => n.Contains("Выбран")), "выбранное пятно подсвечено словом «Выбран»: "
                + string.Join(", ", layout.FieldNames));
            AssertPlates(layout, "Цвет: шесть пятен");
        }

        /// <summary>«Удалить» (S147): подтверждение — «Удалить» и «Отмена» ряда 1; путь
        /// окна — плитка «Удалить» на «Профиле» (ставит deleteProfileId и показывает экран).</summary>
        [Fact]
        public void ProfileDeleteScreen_Confirm_MainFieldFits()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Profile);
            }, (chrome, root) => chrome.OpenProfileDelete()); // плитка «Удалить» полосы зовёт тот же путь

            AssertFieldFits(layout, "Удалить: подтверждение");
            Assert.Equal(2, layout.StripCount); // «Удалить» и «Отмена» (S147, T110y2)
            Assert.Equal(2, layout.FieldCount);
            Assert.Equal(4, layout.TotalCount);
            AssertPlates(layout, "Удалить: подтверждение");
        }

        /// <summary>«История» с одной страницей (S147): три попытки — три карточки ряда 1,
        /// листания нет (одна страница — кнопок нет). История из трёх попыток построена
        /// тестом: демо-история даёт сразу три страницы.</summary>
        [Fact]
        public void HistoryScreen_OnePage_MainFieldFits()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.SetHistory(ShortHistory());
                chrome.Show(PreGameScreen.History);
            });

            AssertFieldFits(layout, "История: три попытки, одна страница");
            Assert.Equal(3, layout.RowCount(2));
            Assert.Equal(0, layout.RowCount(4));
            Assert.Equal(3, layout.FieldCount);
            Assert.Equal(5, layout.TotalCount);
            AssertPlates(layout, "История: три попытки, одна страница");
        }

        /// <summary>«История» с несколькими страницами (S147; рамка T110y3a): демо-история
        /// (S68) — 22 попытки, пять страниц по пять; страница 1 — пять карточек ряда поля
        /// содержания, полосы нет, индикатор листания показан.</summary>
        [Fact]
        public void HistoryScreen_MultiPage_FirstPage_MainFieldFits()
        {
            var layout = BuildScreen(chrome => DemoHistoryInto(chrome));

            AssertFieldFits(layout, "История: 22 попытки, страница 1");
            Assert.Equal(0, layout.Chrome.BandCount); // полосы нет, поле растянуто (T110y3a)
            Assert.Equal(5, layout.RowCount(2));
            Assert.Equal(5, layout.FieldCount);
            Assert.Equal(7, layout.TotalCount);
            Assert.True(layout.Chrome.PageIndicatorVisible, "индикатор листания показан");
            AssertPlates(layout, "История: 22 попытки, страница 1");
        }

        /// <summary>«История», третья страница (22 попытки — пять страниц по пять): пять
        /// карточек, обе стрелки индикатора (листание у края, T110y3a).</summary>
        [Fact]
        public void HistoryScreen_MultiPage_LastPage_MainFieldFits()
        {
            var layout = BuildScreen(chrome => DemoHistoryInto(chrome), TurnRowForwardTwice);

            AssertFieldFits(layout, "История: 22 попытки, страница 3");
            Assert.Equal(5, layout.RowCount(2));
            Assert.Equal(5, layout.FieldCount);
            Assert.Equal(7, layout.TotalCount);
            AssertPlates(layout, "История: 22 попытки, страница 3");
        }

        /// <summary>«Что потренировать» по пути окна (S147, T103d2b): SetHistory демо-истории,
        /// затем SetRecommendations с правилами ядра (Recommendations.Build по демо-истории и
        /// танцам каталога, как RefreshRecommendations окна) и SetAdvice. Правила дают до трёх
        /// вариантов — одна страница без листания.</summary>
        [Fact]
        public void NextUpScreen_WindowRecommendations_MainFieldFits()
        {
            var layout = BuildScreen(chrome => RecommendationsInto(chrome));

            AssertFieldFits(layout, "Что потренировать: варианты по демо-истории");
            Assert.Equal(3, layout.RowCount(2));
            Assert.Equal(0, layout.RowCount(4));
            Assert.Equal(3, layout.FieldCount);
            Assert.Equal(5, layout.TotalCount);
            AssertPlates(layout, "Что потренировать: варианты по демо-истории");
        }

        /// <summary>«Что потренировать» со страницей с листанием (S147; рамка T110y3a):
        /// правилами ядра больше трёх вариантов не даётся (MaxPicks), живым путём страница
        /// с листанием не строится; состояние построено тем же методом окна
        /// SetRecommendations со списком десяти вариантов — страница 1: пять карточек ряда
        /// поля содержания, полосы нет, индикатор листания показан.</summary>
        [Fact]
        public void NextUpScreen_MultiPage_MainFieldFits()
        {
            var layout = BuildScreen(chrome => ManyRecommendationsInto(chrome));

            AssertFieldFits(layout, "Что потренировать: десять вариантов, страница 1");
            Assert.Equal(0, layout.Chrome.BandCount); // полосы нет, поле растянуто (T110y3a)
            Assert.Equal(5, layout.RowCount(2));
            Assert.Equal(5, layout.FieldCount);
            Assert.Equal(7, layout.TotalCount);
            Assert.True(layout.Chrome.PageIndicatorVisible, "индикатор листания показан");
            AssertPlates(layout, "Что потренировать: десять вариантов, страница 1");
        }

        /// <summary>«Мерки» (S147): таблица мерок выбранного игрока без целей жеста, кроме
        /// шапки; у демо-профиля «Демо» мерки валидны (RitualDemo.StanceMeasures) — шесть
        /// строк таблицы.</summary>
        [Fact]
        public void MeasuresScreen_TableWithoutTargets_MainFieldFits()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Measures);
            });

            AssertFieldFits(layout, "Мерки: таблица");
            Assert.Equal(0, layout.FieldCount);
            Assert.Equal(2, layout.TotalCount); // только плашки шапки
            AssertPlates(layout, "Мерки: таблица");
        }

        /// <summary>«Мерки», открытые плиткой с «Профиля» (S147; дефект критика T109ld2):
        /// живой путь «Профиль» — «Мерки» чистит ряды целей «Профиля», остаются две шапки,
        /// правило сетки проходит; прямой вход без «Профиля» покрывает предыдущий факт.</summary>
        [Fact]
        public void MeasuresScreen_AfterProfile_MainFieldFits()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Profile);
                chrome.Show(PreGameScreen.Measures);
            });

            AssertFieldFits(layout, "Мерки после «Профиля»");
            Assert.Equal(0, layout.FieldCount);
            Assert.Equal(2, layout.TotalCount); // только плашки шапки
            AssertPlates(layout, "Мерки после «Профиля»");
        }

        /// <summary>Экран обучения (раскладка trial-layout-gesture.md, «Обучение», T109ze; рамка
        /// T110y3a): наставник с призраком и колонка текста шага (заголовок, подсказка, точки) —
        /// в поле содержания, целей жеста не дают; целей: шапка («‹ Главное», плашка профиля) и
        /// «Пропустить» полосы, на шаге кивка ещё учебная кнопка «Нажмите жестом» (S82).</summary>
        [Fact]
        public void TutorialScreen_PointStep_GridFits()
        {
            AssertTutorialStepFits(TutorialStep.Point);
        }

        [Fact]
        public void TutorialScreen_NodStep_GridFits_PracticeInBand()
        {
            var layout = AssertTutorialStepFits(TutorialStep.Nod);
            // учебная кнопка видима только на шаге кивка (S82) и является целью полосы
            Assert.Equal(Visibility.Visible, layout.TutorialPracticeVisibility);
            Assert.Equal(2, layout.RowCount(3)); // «Пропустить» и «Нажмите жестом» в полосе
            Assert.Equal(2, layout.FieldCount);
            Assert.Equal(4, layout.TotalCount);
        }

        [Fact]
        public void TutorialScreen_ShakeStep_GridFits()
        {
            var layout = AssertTutorialStepFits(TutorialStep.Shake);
            Assert.Equal(Visibility.Collapsed, layout.TutorialPracticeVisibility);
        }

        /// <summary>Шаг «Остановка танца» (редакция 3, S137, T109ze; выдержка T109zg):
        /// счёт времени «Держите 4 секунды» виден, учебного курсора нет, наставник в позе
        /// остановки (кадр StopPoseDemo.Pose(), как у окна).</summary>
        [Fact]
        public void TutorialScreen_StopStep_GridFits_HoldCounterShown()
        {
            var layout = AssertTutorialStepFits(TutorialStep.Stop);
            Assert.Equal(Visibility.Collapsed, layout.TutorialPracticeVisibility);
            Assert.Equal(Visibility.Visible, layout.TutorialHoldVisibility);
            Assert.Equal("Держите 4 секунды", layout.TutorialHoldText);
        }

        /// <summary>Общий прогон шага обучения по правилу сетки: Fits поля, до 12 целей,
        /// одна цель в ячейке, плашки шапки; заголовок шапки «Обучение» (S142).</summary>
        private static Layout AssertTutorialStepFits(TutorialStep step)
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Tutorial);
                chrome.SetTutorialSpeaker(true);
                ShowTutorialStep(chrome, step);
            });

            var label = "Обучение: " + GestureLeader.Title(step);
            AssertFieldFits(layout, label);
            AssertPlates(layout, label);
            Assert.Equal("Обучение", layout.HeaderText);
            Assert.Equal(step == TutorialStep.Nod ? 4 : 3, layout.TotalCount);
            return layout;
        }

        /// <summary>Показ шага обучения, как у окна (MainWindow.ShowTutorialStep): на шаге
        /// «Остановка танца» наставник стоит в позе остановки StopPoseDemo.Pose().</summary>
        private static void ShowTutorialStep(PreGameChrome chrome, TutorialStep step)
        {
            var shift = GestureLeader.HeadShift(step, 0.3);
            var leader = step == TutorialStep.Stop
                ? DanceLab.Core.Canonical.StopPoseDemo.Pose()
                : GestureLeader.PoseAt(step, 0.3);
            chrome.ShowTutorial(step, leader, null, shift.XM, shift.YM, 0.3);
        }

        // ------------------------------------------------------------------
        // Данные экранов
        // ------------------------------------------------------------------

        /// <summary>Демо-профили в chrome, как у состояний снимков (S68): в памяти, «Демо» текущий.</summary>
        private static void DemoProfilesInto(PreGameChrome chrome)
        {
            chrome.SetProfiles(DemoProfiles.Build(withDemo: true, demoCurrent: true));
        }

        /// <summary>Хранилище из десяти профилей (S147: больше девяти игроков — страницы по
        /// семь, листание): демо-хранилище коротко (три профиля), список построен тестом
        /// через общедоступные UserProfile.Create и ProfileStoreState ядра; текущий — первый.</summary>
        private static void PagedProfilesInto(PreGameChrome chrome)
        {
            var names = new[] { "Аня", "Борис", "Вера", "Глеб", "Даша", "Егор", "Женя", "Игорь", "Лена", "Миша" };
            var profiles = new List<UserProfile>();
            foreach (var name in names)
            {
                profiles.Add(UserProfile.Create(name, "#FFC24A",
                    new DateTime(2026, 12, 15, 10, 40, 0, DateTimeKind.Utc)));
            }

            chrome.SetProfiles(new ProfileStoreState(profiles, profiles[0].Id));
        }

        /// <summary>История из трёх попыток (одна страница «Истории», S147): демо-история
        /// длиннее (22 попытки, три страницы), короткая построена тестом по конструктору
        /// TrialAttempt, как DemoHistory.Add.</summary>
        private static IReadOnlyList<TrialAttempt> ShortHistory()
        {
            var attempts = new List<TrialAttempt>();
            for (var i = 1; i <= 3; i++)
            {
                var local = DateTime.Now.Date.AddDays(-i).AddHours(20);
                attempts.Add(new TrialAttempt(local.ToUniversalTime(), "gLO_sBM_cAll_d14_mLO5_ch01",
                    "LO", "basic", "5", "Локинг", 0.6 + 0.05 * i, 2, 0.8, 90.0, 1.0, true));
            }

            return attempts;
        }

        /// <summary>Демо-история 22 попыток в chrome и экран «История» (три страницы, S147).</summary>
        private static void DemoHistoryInto(PreGameChrome chrome)
        {
            DemoProfilesInto(chrome);
            chrome.SetHistory(DemoHistory.Build());
            chrome.Show(PreGameScreen.History);
        }

        /// <summary>Танцы каталога для рекомендаций в chrome (дубль EnsureDanceRefs окна:
        /// порядок каталога, длительность — какая известна окну, название — какое показывает
        /// карточка записи). Возвращает список.</summary>
        private static List<DanceRef> DanceRefsInto(PreGameChrome chrome)
        {
            var catalog = GameCatalogInto(chrome);
            var refs = new List<DanceRef>();
            foreach (var entry in catalog)
            {
                refs.Add(new DanceRef(entry.Seq, entry.GenreCode, entry.GenreName, entry.Advanced,
                    entry.Full, entry.TypeNo, entry.Stats?.DurationSec ?? 0.0, DanceRefCardTitle(entry)));
            }

            return refs;
        }

        /// <summary>Название танца для рекомендаций (дубль DanceRefCardTitle окна): у связки —
        /// название стиля, у полного танца — песня или «Танец N».</summary>
        private static string DanceRefCardTitle(RecordEntry entry)
        {
            return entry.Full
                ? (entry.Title.Length > 0 ? entry.Title : "Танец " + entry.TypeNo)
                : entry.GenreName;
        }

        /// <summary>«Что потренировать» по пути окна (S147, T103d2b): танцы каталога,
        /// SetHistory демо-истории, SetRecommendations с правилами ядра
        /// (Recommendations.Build, как RefreshRecommendations окна) и SetAdvice;
        /// Show(NextUp). Возвращает варианты.</summary>
        private static List<Recommendation> RecommendationsInto(PreGameChrome chrome)
        {
            var danceRefs = DanceRefsInto(chrome);
            var history = DemoHistory.Build();
            chrome.SetHistory(history);
            var picks = new List<Recommendation>(Recommendations.Build(history, danceRefs, DateTime.Now));
            chrome.SetRecommendations(picks, danceRefs);
            chrome.SetAdvice("Совет по правилам: станцуйте первый вариант", null); // шаблонная фраза окна
            chrome.Show(PreGameScreen.NextUp);
            return picks;
        }

        /// <summary>«Что потренировать» с полной страницей листания: десять вариантов тем же
        /// методом окна SetRecommendations; правилами ядра столько не даётся (MaxPicks три),
        /// состояние проверяет раскладку полной страницы.</summary>
        private static void ManyRecommendationsInto(PreGameChrome chrome)
        {
            var danceRefs = DanceRefsInto(chrome);
            chrome.SetHistory(DemoHistory.Build());
            var picks = new List<Recommendation>();
            for (var i = 0; i < 10; i++)
            {
                picks.Add(new Recommendation(danceRefs[i % danceRefs.Count].Seq,
                    RecommendationReason.Progress, 0.6 + 0.02 * i, 3));
            }

            chrome.SetRecommendations(picks, danceRefs);
            chrome.SetAdvice("Совет по правилам: станцуйте первый вариант", null);
            chrome.Show(PreGameScreen.NextUp);
        }

        /// <summary>Карточка записи в состояниях брифа T109lt3 (S145): несколько исполнений —
        /// LO advanced m0 (три, текущее среднее, листание включено) или одно исполнение
        /// (полный танец); duo — как окно в парном режиме: SetDuoHeader + SetPlayersSwitch.
        /// Завершает как окно при открытии карточки: SetSpeed, SetCameraPositions (без видео —
        /// все девять положений) и SetViewCamera.</summary>
        private static void RecordCardInto(PreGameChrome chrome, bool duo, bool multipleTakes)
        {
            var catalog = GameCatalogInto(chrome);
            chrome.SetHistory(DemoHistory.Build()); // EnsureHistory у окна: демо-история снимков
            RecordEntry current;
            List<RecordEntry> takes;
            if (multipleTakes)
            {
                var entry = catalog.First(e => e.Seq == CardSeq);
                takes = TakesOf(catalog, entry);
                current = takes.Count > 2 ? takes[1] : entry; // среднее: включены «‹» и «›»
            }
            else
            {
                current = catalog.FirstOrDefault(e => e.Full && e.GenreCode == "LO") ?? catalog.First(e => e.Full);
                takes = TakesOf(catalog, current);
            }

            chrome.SetRecord(current);
            chrome.SetTakes(takes, current);
            if (duo)
            {
                chrome.SetDuoHeader(true, "Аня и Михаил"); // как окно в парной записи (trial-duel)
                chrome.SetPlayersSwitch(true, 2);
            }
            else
            {
                chrome.SetDuoHeader(false, string.Empty);
                chrome.SetPlayersSwitch(false, 1);
            }

            chrome.Show(PreGameScreen.Record);
            chrome.SetSpeed(1.0);
            chrome.SetCameraPositions(AllNinePositions()); // без видео: CardViewCameras даёт 1-9
            chrome.SetViewCamera("c01", 9, true);
        }

        /// <summary>Экран «Ракурс» в состояниях брифа T109lt3 (S146): путь окна — карточка,
        /// затем «Ракурс ›»; список положений окно передаёт SetCameraPositions (CardViewCameras:
        /// с видео только положения с файлом). Пустой список chrome заменяет на все девять.</summary>
        private static void CameraScreenInto(PreGameChrome chrome, List<int> positions)
        {
            var catalog = GameCatalogInto(chrome);
            chrome.SetHistory(DemoHistory.Build());
            var entry = catalog.FirstOrDefault(e => e.Full && e.GenreCode == "LO") ?? catalog.First(e => e.Full);
            chrome.SetRecord(entry);
            chrome.SetTakes(TakesOf(catalog, entry), entry);
            chrome.Show(PreGameScreen.Record);
            chrome.SetSpeed(1.0);
            chrome.SetCameraPositions(positions);
            chrome.SetViewCamera("c01", Math.Max(positions.Count, 1), true);
            chrome.Show(PreGameScreen.Camera);
        }

        /// <summary>Экран «Ракурсы эталона» (S146, T109zc2): путь окна — карточка, «Ракурс ›»,
        /// затем «Ракурсы ›»; число ракурсов окно задаёт SetViewsState.</summary>
        private static void ViewsScreenInto(PreGameChrome chrome, int viewCount)
        {
            CameraScreenInto(chrome, AllNinePositions());
            chrome.SetViewsState(viewCount, "c03");
            chrome.Show(PreGameScreen.Views);
        }

        /// <summary>Девять положений ракурса 1-9 (без видео, S146).</summary>
        private static List<int> AllNinePositions()
        {
            var list = new List<int>();
            for (var i = 1; i <= 9; i++)
            {
                list.Add(i);
            }

            return list;
        }

        /// <summary>Экраны прогона узкого корня 990 на 780 (пункт 3 брифа T109lt3): все экраны
        /// новой раскладки, карточка записи и «Ракурс» в состояниях карточки; пункт 2 брифа
        /// T109lt4 — экраны профилей (S147) во всех состояниях.</summary>
        private static IEnumerable<(string Label, Action<PreGameChrome> Feed, Action<PreGameChrome, Grid>? Interact)> NarrowScreens()
        {
            yield return ("Главное меню", chrome => { DemoProfilesInto(chrome); chrome.Show(PreGameScreen.Menu); }, null);
            yield return ("Стиль, страница 1", chrome => CatalogIntoStyles(chrome), null);
            yield return ("Стиль, страница 2", chrome => CatalogIntoStyles(chrome), TurnStylesForward);
            yield return ("Стиль, страница 3", chrome => CatalogIntoStyles(chrome), TurnStylesForwardTwice);
            yield return ("Записи, базовые, страница 1", chrome => CatalogIntoRecords(chrome), null);
            yield return ("Записи, базовые, последняя страница", chrome => CatalogIntoRecords(chrome), (chrome, root) => chrome.ShowLastPage());
            yield return ("Записи, полные, страница 1", chrome => CatalogIntoRecords(chrome), (chrome, root) => chrome.SetClass(false, true));
            yield return ("Карточка записи: три исполнения, парный режим", chrome => RecordCardInto(chrome, true, true), null);
            yield return ("Карточка записи: одно исполнение, вне парного", chrome => RecordCardInto(chrome, false, false), null);
            yield return ("Ракурс: девять положений", chrome => CameraScreenInto(chrome, AllNinePositions()), null);
            yield return ("Ракурс: положения 1, 3, 5, 7", chrome => CameraScreenInto(chrome, new List<int> { 1, 3, 5, 7 }), null);
            yield return ("Кто играет: три профиля", chrome => { DemoProfilesInto(chrome); chrome.Show(PreGameScreen.Profiles); }, null);
            yield return ("Кто играет: десять профилей, страница 1", chrome => { PagedProfilesInto(chrome); chrome.Show(PreGameScreen.Profiles); }, null);
            yield return ("Кто играет: десять профилей, страница 2", chrome => { PagedProfilesInto(chrome); chrome.Show(PreGameScreen.Profiles); }, (chrome, root) => chrome.TurnPage(1));
            yield return ("Профиль: шесть плиток", chrome => { DemoProfilesInto(chrome); chrome.Show(PreGameScreen.Profile); }, null);
            yield return ("Изменить: поле имени", chrome => { DemoProfilesInto(chrome); chrome.Show(PreGameScreen.Profile); chrome.SetSensor(true); chrome.OpenProfileEdit(); }, null);
            yield return ("Цвет: шесть пятен", chrome => { DemoProfilesInto(chrome); chrome.Show(PreGameScreen.Profile); chrome.OpenProfileEdit(); chrome.Show(PreGameScreen.ProfileColours); }, null);
            yield return ("Удалить: подтверждение", chrome => { DemoProfilesInto(chrome); chrome.Show(PreGameScreen.Profile); chrome.Show(PreGameScreen.ProfileDelete); }, null);
            yield return ("История: три попытки, одна страница", chrome => { DemoProfilesInto(chrome); chrome.SetHistory(ShortHistory()); chrome.Show(PreGameScreen.History); }, null);
            yield return ("История: 22 попытки, страница 1", chrome => DemoHistoryInto(chrome), null);
            yield return ("История: 22 попытки, последняя страница", chrome => DemoHistoryInto(chrome), TurnRowForwardTwice);
            yield return ("Что потренировать: варианты по демо-истории", chrome => RecommendationsInto(chrome), null);
            yield return ("Что потренировать: десять вариантов, страница 1", chrome => ManyRecommendationsInto(chrome), null);
            yield return ("Что потренировать: десять вариантов, страница 2", chrome => ManyRecommendationsInto(chrome), TurnRowForward);
            yield return ("Мерки: таблица", chrome => { DemoProfilesInto(chrome); chrome.Show(PreGameScreen.Measures); }, null);
            yield return ("Заглушка «В разработке»", chrome => { DemoProfilesInto(chrome); chrome.Show(PreGameScreen.Stub); }, null);
            // экраны сцены в сетке (S112-S118, T109t4): все состояния на узком корне
            yield return ("Проверка сцены", chrome => { DemoProfilesInto(chrome); chrome.Show(PreGameScreen.SceneCheck); chrome.SetSceneCheck(1, 3, string.Empty); }, null);
            yield return ("Проверка сцены: ошибка выше допуска", chrome => { DemoProfilesInto(chrome); chrome.Show(PreGameScreen.SceneCheck); chrome.SetSceneCheckOverTolerance(true); chrome.SetSceneCheck(0, 3, "Средняя ошибка 16.3 см — точность ниже допуска"); }, null);
            yield return ("Параметры сцены: со сценой", chrome => { DemoProfilesInto(chrome); chrome.SetScene(DemoScene()); chrome.Show(PreGameScreen.SceneParams); }, null);
            yield return ("Параметры сцены: без сцены", chrome => { DemoProfilesInto(chrome); chrome.SetScene(SceneSettings.Empty); chrome.Show(PreGameScreen.SceneParams); }, null);
            yield return ("Полная настройка: диагональ", chrome => { DemoProfilesInto(chrome); chrome.Show(PreGameScreen.SceneSetup); }, null);
            yield return ("Полная настройка: готовность", chrome => { DemoProfilesInto(chrome); chrome.Show(PreGameScreen.SceneSetup); chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Ready); }, null);
            yield return ("Полная настройка: показы точек", chrome => { DemoProfilesInto(chrome); chrome.Show(PreGameScreen.SceneSetup); chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Points); }, null);
            yield return ("Полная настройка: повтор показа", chrome => { DemoProfilesInto(chrome); chrome.Show(PreGameScreen.SceneSetup); chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Retry); }, null);
            yield return ("Полная настройка: точность низка", chrome => { DemoProfilesInto(chrome); chrome.Show(PreGameScreen.SceneSetup); chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.AccuracyLow); }, null);
            yield return ("Полная настройка: настроено", chrome => { DemoProfilesInto(chrome); chrome.Show(PreGameScreen.SceneSetup); chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Done); }, null);
            yield return ("3D сцена", chrome => { DemoProfilesInto(chrome); chrome.SetScene(DemoScene()); chrome.Show(PreGameScreen.Scene3d); }, null);
        }

        /// <summary>Каталог игры по specs/player (RecordCatalog.LoadGame, как у снимков и обычного
        /// запуска), открыт стиль LO; корень данных — временный каталог без data (каталог не
        /// создаётся): эталоны и видео не читаются, записи без Stats и без видео.</summary>
        private static List<RecordEntry> GameCatalogInto(PreGameChrome chrome)
        {
            DemoProfilesInto(chrome);
            var catalog = RecordCatalog.LoadGame(Path.Combine(RecordCatalog.RepoRoot(), "specs", "player"),
                Path.Combine(Path.GetTempPath(), "dancelab-tests-no-data"));
            chrome.SetRecords(catalog, "LO");
            return catalog;
        }

        /// <summary>Известная сцена для экранов сцены (T109t4): демо-экран 65″ (GestureDemo.Scene),
        /// пол 1,2 метра, направление 0, точка игрока (0; 0,95; 0), проверка 0,05 метра —
        /// как DemoSceneParams окна (MainWindow.cs).</summary>
        private static SceneSettings DemoScene() => SceneSettings.Empty
            .WithScreen(GestureDemo.Scene, DateTime.UtcNow)
            .WithFloor(new FloorInfo(1.2, 0.0, 0.0))
            .WithFacing(0.0, new Vec3(0.0, 0.95, 0.0))
            .WithCheck(0.05, DateTime.UtcNow);

        /// <summary>Каталог и экран «Стиль» (S143): страница 1, стиль LO выбран.</summary>
        private static void CatalogIntoStyles(PreGameChrome chrome)
        {
            GameCatalogInto(chrome);
            chrome.Show(PreGameScreen.Styles);
        }

        /// <summary>Каталог и экран «Записи» (S144): вкладка базовых, страница 1.</summary>
        private static void CatalogIntoRecords(PreGameChrome chrome)
        {
            GameCatalogInto(chrome);
            chrome.Show(PreGameScreen.Records);
        }

        /// <summary>Дубль TakesOf окна (MainWindow.cs): исполнения связки записи — тот же стиль,
        /// класс и номер; полный танец — единственное исполнение сам.</summary>
        private static List<RecordEntry> TakesOf(List<RecordEntry> catalog, RecordEntry entry)
        {
            if (entry.Full)
            {
                return new List<RecordEntry> { entry };
            }

            var takes = catalog.Where(e => !e.Full
                && e.GenreCode == entry.GenreCode
                && e.Advanced == entry.Advanced
                && e.TypeNo == entry.TypeNo).ToList();
            takes.Sort(PreGameChrome.CompareTakes);
            return takes;
        }

        // ------------------------------------------------------------------
        // Взаимодействие: листание «Стиля» кликом кнопки ряда 2 (TurnStylesPage
        // у окна закрыт; Click — маршрутизируемое событие, обработчик клика
        // срабатывает без окна и мыши).
        // ------------------------------------------------------------------

        private static void TurnStylesForward(PreGameChrome chrome, Grid chromeRoot)
        {
            chrome.TurnStylesPage(1); // тот же переворот, что у листания у края (S143, T110y1)
        }

        private static void TurnStylesForwardTwice(PreGameChrome chrome, Grid chromeRoot)
        {
            chrome.TurnStylesPage(1);
            chrome.TurnStylesPage(1);
        }

        /// <summary>Листание вперёд кликом «›» ряда 2 на профильных экранах: «Кто играет»
        /// (TurnProfilesPage), «История» (TurnHistoryPage), «Что потренировать»
        /// (TurnNextUpPage) — обработчики клика те же, что у окна.</summary>
        /// <summary>Листание ряда карточек («История», «Что потренировать»; рамка T110y3a):
        /// кнопок «›»/«‹» больше нет, страницы ведёт TurnPage — тот же вызов, что листание
        /// у края (S149).</summary>
        private static void TurnRowForward(PreGameChrome chrome, Grid chromeRoot)
        {
            chrome.TurnPage(1);
        }

        private static void TurnRowForwardTwice(PreGameChrome chrome, Grid chromeRoot)
        {
            TurnRowForward(chrome, chromeRoot);
            TurnRowForward(chrome, chromeRoot);
        }

        private static void ClickRowButton(Grid chromeRoot, int row, string glyph, string what)
        {
            var button = FindRowButton(chromeRoot, row, glyph);
            Assert.True(button != null, what + " не найдена на строке " + row + " корневой сетки");
            button!.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        }

        /// <summary>Включённая кнопка ряда с текстом-глифом («‹» или «›») в поддереве строки
        /// корневой сетки: у кнопки листания содержимое — TextBlock с глифом.</summary>
        private static Button? FindRowButton(Grid chromeRoot, int row, string glyph)
        {
            foreach (var element in Descendants(chromeRoot))
            {
                if (element is Button button && button.IsEnabled
                    && button.Content is TextBlock label && label.Text == glyph
                    && RootRowOf(button, chromeRoot) == row)
                {
                    return button;
                }
            }

            return null;
        }

        /// <summary>Есть ли в дереве TextBlock с таким текстом.</summary>
        private static bool ContainsText(DependencyObject node, string text)
        {
            foreach (var child in ChildrenOf(node))
            {
                if (child is TextBlock block && block.Text == text)
                {
                    return true;
                }

                if (ContainsText(child, text))
                {
                    return true;
                }
            }

            return false;
        }

        private static IEnumerable<DependencyObject> ChildrenOf(DependencyObject node)
        {
            var count = VisualTreeHelper.GetChildrenCount(node);
            for (var i = 0; i < count; i++)
            {
                yield return VisualTreeHelper.GetChild(node, i);
            }
        }

        private static IEnumerable<FrameworkElement> Descendants(DependencyObject node)
        {
            foreach (var child in ChildrenOf(node))
            {
                if (child is FrameworkElement element)
                {
                    yield return element;
                }

                foreach (var descendant in Descendants(child))
                {
                    yield return descendant;
                }
            }
        }

        // ------------------------------------------------------------------
        // Построение и измерение
        // ------------------------------------------------------------------

        private sealed class TargetInfo
        {
            public FrameworkElement Element = null!;

            /// <summary>Имя цели для сообщений: текст кнопки или тип элемента; снимается
            /// внутри STA-потока, без окна элементы с другого потока читать нельзя.</summary>
            public string Name = string.Empty;

            /// <summary>Колонка ряда, в которой стоит цель (Grid.GetColumn); снимается
            /// внутри STA-потока, как и Name.</summary>
            public int Column;
            public int Row;
            public Zone Bound;
            public Zone Zone;
        }

        private sealed class Layout
        {
            public PreGameChrome Chrome = null!;
            public Grid ChromeRoot = null!;

            /// <summary>Ширина игровой площади, в которой строился экран (T109lf: при узком
            /// окне 990 площадь тоже 990; ширина площади всегда равна ширине окна).</summary>
            public double Width;

            /// <summary>Высота игровой площади (T109lf): у окна 1320 на 780 равна 780,
            /// у узкого окна 990 на 780 равна 600.</summary>
            public double Height;
            public List<TargetInfo> Targets = new List<TargetInfo>();
            public List<Zone> FieldZones = new List<Zone>();

            /// <summary>Число целей полосы (Tag «band-target», T110y1); у экранов прежней
            /// рамки — 0.</summary>
            public int StripCount;

            /// <summary>Зоны полосы по BuildStrip (T110y1).</summary>
            public List<Zone> StripZones = new List<Zone>();

            /// <summary>Число кнопок положений на «Ракурсе» (chrome.CameraButtonCount,
            /// снимается внутри STA-потока).</summary>
            public int CameraButtonCount;

            /// <summary>Заголовок экрана в шапке (chrome.HeaderText, снимается внутри
            /// STA-потока: TextBlock чужого потока читать нельзя).</summary>
            public string HeaderText = string.Empty;

            /// <summary>Счёт времени шага «Остановка танца» (T109ze): текст и видимость,
            /// сняты внутри STA-потока (свойства TextBlock чужого потока).</summary>
            public string TutorialHoldText = string.Empty;
            public Visibility TutorialHoldVisibility;

            /// <summary>Видимость учебной кнопки «Нажмите жестом» на показанном шаге
            /// (T109ze), снята внутри STA-потока.</summary>
            public Visibility TutorialPracticeVisibility;

            /// <summary>Есть ли в дереве текст «В разработке» (снимается внутри STA-потока).</summary>
            public bool StubTextFound { get; set; }

            /// <summary>Есть ли видимое поле имени (TextBox) в строке состояния («Изменить»,
            /// S147; снимается внутри STA-потока).</summary>
            public bool NameFieldFound { get; set; }

            // --- Экраны сцены в сетке (S112-S118, T109t4): значения снимаются внутри STA-потока. ---

            /// <summary>Прямоугольник макета быстрой проверки в координатах площади.</summary>
            public Rect SceneCheckMock;

            /// <summary>Прямоугольник кнопки «Позже» быстрой проверки.</summary>
            public Rect SceneCheckLater;

            /// <summary>Шрифт подсказки проверки «Покажите рукой на точки и держите, пока не
            /// заполнится кольцо» (0,03 H); текста нет — −1.</summary>
            public double SceneCheckHintFontSize;

            /// <summary>Шрифт счётчика быстрой проверки (0,023 H); текста нет — −1.</summary>
            public double SceneCheckCounterFontSize;

            /// <summary>Шрифт результата быстрой проверки; текста нет — −1 (T110s3).</summary>
            public double SceneCheckResultFontSize;

            /// <summary>Шрифт «Сцена не настроена» на параметрах сцены (0,028 H); текста нет — −1.</summary>
            public double SceneParamsEmptyFontSize;

            /// <summary>Прямоугольник «Сцена не настроена» (центр ряда 1).</summary>
            public Rect SceneParamsEmptyRect;

            /// <summary>Прямоугольник имени первой строки левого блока («Диагональ»).</summary>
            public Rect SceneParamsFirstName;

            /// <summary>Прямоугольник имени первой строки правого блока («Наклон сенсора»).</summary>
            public Rect SceneParamsRightFirstName;

            /// <summary>Прямоугольник значения-образца («65″») — правый край колонки значений.</summary>
            public Rect SceneParamsValueSample;

            /// <summary>Шрифт значения-образца таблицы параметров (0,023 H); текста нет — −1.</summary>
            public double SceneParamsValueFontSize;

            /// <summary>Прямоугольник пометки-образца («внесено») — правее значения.</summary>
            public Rect SceneParamsMarkSample;

            /// <summary>Тексты блоков таблицы параметров (S140, T109t5b): текст, желаемая
            /// ширина без ограничения по ширине (поля WPF исключены), фактическая ширина
            /// текста и шрифт; снимаются внутри STA.</summary>
            public List<(string Text, double DesiredWidth, double ActualWidth, double FontSize)> SceneParamsTexts = new();

            /// <summary>Подписи 3D сцены вне линий рисунка и не пересекаются между собой
            /// на виде по умолчанию (S118, T109t5b, T109t5c): AxonLabelsClearOfDrawing.</summary>
            public bool Scene3dLabelsClear;

            /// <summary>Прямоугольник макета полной настройки.</summary>
            public Rect SceneSetupMock;

            /// <summary>Прямоугольник колонки текста полной настройки.</summary>
            public Rect SceneSetupText;

            /// <summary>Шрифты подсказки/счётчика/результата полной настройки (0,03/0,023/0,026 H);
            /// текста нет — −1.</summary>
            public double SceneSetupHintFontSize;

            public double SceneSetupCounterFontSize;

            public double SceneSetupResultFontSize;

            /// <summary>Размер холста 3D сцены.</summary>
            public Size Scene3dCanvasSize;

            /// <summary>Габарит фигур аксонометрии (AxonDrawBounds); фигур нет — Rect.Empty.</summary>
            public Rect Scene3dBounds;

            /// <summary>Размер шрифта подсказки вращения холста 3D сцены (0,02 H).</summary>
            public double Scene3dHintFontSize;

            /// <summary>Размер шрифта подписей рисунка 3D сцены «Телевизор N″» и «Сенсор» (0,02 H).</summary>
            public double Scene3dLabelFontSize;

            /// <summary>Шрифт направления положения экрана «Ракурс» (0,025 H, T109t5); текста
            /// нет (экран не ракурс) — −1.</summary>
            public double CameraDirectionFontSize;

            /// <summary>Шрифт заголовка блока входа (0,04 H, T109t5); текста нет — −1.</summary>
            public double LoginHeadingFontSize;

            /// <summary>Шрифт подсказки блока входа (0,028 H, T109t5); текста нет — −1.</summary>
            public double LoginNoteFontSize;

            /// <summary>Подписи целей основного поля и полосы (для проверки меток «Ракурса»
            /// и полосы новой рамки, S146, T110y2).</summary>
            public List<string> FieldNames
            {
                get { return Targets.Where(t => t.Row == 2 || t.Row == 3 || t.Row == 4).Select(t => t.Name).ToList(); }
            }

            public int TotalCount
            {
                get { return Targets.Count; }
            }

            public int FieldCount
            {
                get { return FieldZones.Count; }
            }

            public int RowCount(int row)
            {
                return Targets.Count(t => t.Row == row);
            }

            public bool FieldFits { get; set; }
            public bool AllFits { get; set; }
            public string Tightest { get; set; } = string.Empty;
            public string TightestField { get; set; } = string.Empty;
            public double[] RowHeights { get; set; } = Array.Empty<double>();
        }

        /// <summary>Строит экран без окна: как окно (T109lf) — корень окна 1320 на 780, в нём
        /// обёртка игровой площади (PlayArea.Layout: ширину, высоту, сдвиг сверху), в площади
        /// chrome.Root; Measure, Arrange, UpdateLayout, затем interact (листание, вкладка) и
        /// повторная разметка, затем сбор целей и зон. Всё внутри потока STA.</summary>
        private static Layout BuildScreen(Action<PreGameChrome> feed, Action<PreGameChrome, Grid>? interact = null)
        {
            return BuildScreen(RootWidth, feed, interact);
        }

        /// <summary>То же с явной шириной окна (узкое окно 990 на 780, T109lf: площадь 990 на 600).</summary>
        private static Layout BuildScreen(double width, Action<PreGameChrome> feed, Action<PreGameChrome, Grid>? interact)
        {
            Layout? result = null;
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                var chromeRoot = (Grid)chrome.Root;
                // обёртка корня, как у окна (MainWindow.cs): корень окна, в нём Grid игровой
                // площади с размерами и сдвигом сверху от PlayArea.Layout, в площади chrome.Root
                var (areaWidth, areaHeight, top) = PlayArea.Layout(width, RootHeight);
                var window = new Grid { Width = width, Height = RootHeight };
                var area = new Grid();
                window.Children.Add(area);
                area.Children.Add(chrome.Root);
                area.Width = areaWidth;
                area.Height = areaHeight;
                area.VerticalAlignment = VerticalAlignment.Top; // сдвиг сверху, полосы поровну
                area.Margin = new Thickness(0, top, 0, 0);
                feed(chrome);
                Arrange(window, width, RootHeight);
                interact?.Invoke(chrome, chromeRoot);
                Arrange(window, width, RootHeight);
                result = MeasureTargets(chrome, chromeRoot, area, areaWidth, areaHeight);
                result.CameraButtonCount = chrome.CameraButtonCount; // внутри STA: WPF-объект
                result.HeaderText = chrome.HeaderText; // внутри STA: TextBlock чужого потока читать нельзя
                result.TutorialHoldText = chrome.TutorialHoldText; // внутри STA: свойство TextBlock чужого потока
                result.TutorialHoldVisibility = chrome.TutorialHoldVisibility;
                result.TutorialPracticeVisibility = chrome.TutorialPracticeButton.Visibility;
                CaptureSceneScreens(result, chrome, chromeRoot, area); // экраны сцены (T109t4), внутри STA
            });
            return result!;
        }

        /// <summary>Снимает значения экранов сцены (S112-S118, T109t4) в объект раскладки:
        /// прямоугольники макета и колонки текста, шрифты текстов, габарит 3D. Всё внутри
        /// STA-потока: WPF-объекты и дерево чужого потока читать нельзя.</summary>
        private static void CaptureSceneScreens(Layout result, PreGameChrome chrome, Grid chromeRoot, Grid area)
        {
            result.SceneCheckMock = chrome.SceneCheckViewRect();
            var checkLater = chrome.SceneCheckLaterButton;
            result.SceneCheckLater = checkLater != null
                ? checkLater.TransformToAncestor(area).TransformBounds(new Rect(checkLater.RenderSize))
                : Rect.Empty;
            result.SceneCheckHintFontSize = FontSizeOfText(chromeRoot, PreGameChrome.SceneCheckHoldHint);
            result.SceneCheckCounterFontSize = chrome.SceneCheckCounterText.Length > 0
                ? FontSizeOfText(chromeRoot, chrome.SceneCheckCounterText) : -1;
            result.SceneCheckResultFontSize = chrome.SceneCheckResultText.Length > 0
                ? FontSizeOfText(chromeRoot, chrome.SceneCheckResultText) : -1;
            result.SceneParamsEmptyFontSize = FontSizeOfText(chromeRoot, "Сцена не настроена");
            result.SceneParamsEmptyRect = RectOfText(chromeRoot, area, "Сцена не настроена");
            result.SceneParamsFirstName = RectOfText(chromeRoot, area, "Диагональ");
            result.SceneParamsRightFirstName = RectOfText(chromeRoot, area, "Наклон сенсора");
            result.SceneParamsValueSample = RectOfText(chromeRoot, area, "65″");
            result.SceneParamsValueFontSize = FontSizeOfText(chromeRoot, "65″");
            result.SceneParamsMarkSample = RectOfText(chromeRoot, area, "внесено");
            // тексты блоков таблицы: желаемая ширина без ограничения против фактической
            // (S140, T109t5b); DesiredSize у WPF включает поля, поэтому поля исключаются
            foreach (var element in Descendants(chrome.SceneParamsTableVisual))
            {
                if (element is TextBlock text)
                {
                    text.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                    var desired = text.DesiredSize.Width - text.Margin.Left - text.Margin.Right;
                    result.SceneParamsTexts.Add((text.Text, desired, text.ActualWidth, text.FontSize));
                }
            }
            result.SceneSetupMock = chrome.SceneSetupMockRect();
            result.SceneSetupText = chrome.SceneSetupTextRect();
            result.SceneSetupHintFontSize = chrome.SceneSetupHintText.Length > 0
                ? FontSizeOfText(chromeRoot, chrome.SceneSetupHintText) : -1;
            result.SceneSetupCounterFontSize = chrome.SceneSetupCounterText.Length > 0
                ? FontSizeOfText(chromeRoot, chrome.SceneSetupCounterText) : -1;
            result.SceneSetupResultFontSize = chrome.SceneSetupResultText.Length > 0
                ? FontSizeOfText(chromeRoot, chrome.SceneSetupResultText) : -1;
            var scene3d = chrome.Scene3dCanvas;
            result.Scene3dCanvasSize = new Size(scene3d.ActualWidth, scene3d.ActualHeight);
            result.Scene3dBounds = scene3d.AxonDrawBounds();
            result.Scene3dLabelsClear = scene3d.AxonLabelsClearOfDrawing(); // подписи вне линий (T109t5b)
            result.Scene3dHintFontSize = scene3d.HintFontSize;
            result.Scene3dLabelFontSize = scene3d.LabelFontSize;
            result.CameraDirectionFontSize = FontSizeOfText(chromeRoot, "Спереди"); // «Ракурс», T109t5
            result.LoginHeadingFontSize = FontSizeOfText(chromeRoot, "Не получилось, повторим");
            result.LoginNoteFontSize = FontSizeOfText(chromeRoot, "Встаньте в кадр и повторите");
        }

        /// <summary>Шрифт TextBlock с точным текстом в поддереве; текста нет — −1.</summary>
        private static double FontSizeOfText(DependencyObject node, string text)
        {
            if (text.Length == 0)
            {
                return -1;
            }

            foreach (var element in Descendants(node))
            {
                if (element is TextBlock block && block.Text == text)
                {
                    return block.FontSize;
                }
            }

            return -1;
        }

        /// <summary>Прямоугольник TextBlock с точным текстом в координатах площади; текста нет — Rect.Empty.</summary>
        private static Rect RectOfText(DependencyObject node, FrameworkElement area, string text)
        {
            foreach (var element in Descendants(node))
            {
                if (element is TextBlock block && block.Text == text)
                {
                    return block.TransformToAncestor(area).TransformBounds(new Rect(block.RenderSize));
                }
            }

            return Rect.Empty;
        }

        private static void Arrange(Grid root, double width, double height)
        {
            root.Measure(new Size(width, height));
            root.Arrange(new Rect(0, 0, width, height));
            root.UpdateLayout();
        }

        /// <summary>Границы целей и зоны: то же преобразование, что у окна (MainWindow.cs,
        /// CollectGestureTargets): TransformToAncestor к игровой площади, цели без нулевой
        /// стороны. Один общий вызов GestureTargetsMath.Build по всем целям с размерами
        /// площади, как у окна (T109lf); цель классифицируется строкой прямого предка в
        /// корневой сетке chrome (0 — шапка, 2 — ряд 1, 4 — ряд 2, прочее — содержимое
        /// прежних экранов).</summary>
        private static Layout MeasureTargets(PreGameChrome chrome, Grid chromeRoot, Grid area, double width, double height)
        {
            var layout = new Layout { Chrome = chrome, ChromeRoot = chromeRoot, Width = width, Height = height };
            layout.RowHeights = chromeRoot.RowDefinitions.Select(r => r.ActualHeight).ToArray();
            layout.StubTextFound = ContainsText(chromeRoot, "В разработке");
            layout.NameFieldFound = Descendants(chromeRoot).Any(
                d => d is TextBox box && VisibleToRoot(box, area)); // поле имени «Изменить» (S147)
            var gestureRoot = chrome.GestureRoot;
            if (gestureRoot != null)
            {
                foreach (var element in CollectTargets(gestureRoot, area))
                {
                    var rect = element.TransformToAncestor(area).TransformBounds(new Rect(element.RenderSize));
                    if (rect.Width > 0 && rect.Height > 0)
                    {
                        layout.Targets.Add(new TargetInfo
                        {
                            Element = element,
                            Name = DescribeElement(element),
                            Column = Grid.GetColumn(element), // внутри STA: WPF-объект
                            Row = ClassifyTargetRow(element, chromeRoot, chrome.ContentPanel),
                            Bound = new Zone(rect.Left, rect.Top, rect.Width, rect.Height),
                            Zone = default,
                        });
                    }
                }
            }

            var bounds = layout.Targets.Select(t => t.Bound).ToList();
            // зоны по правилу окна (T110y1): кнопки полосы (Tag «band-target») — BuildStrip,
            // прочие — Build; группы между собой не расталкиваются, как в слое жестов
            var stripIndexes = new List<int>();
            var otherIndexes = new List<int>();
            for (var i = 0; i < layout.Targets.Count; i++)
            {
                if ((layout.Targets[i].Element.Tag as string) == "band-target")
                {
                    stripIndexes.Add(i);
                }
                else
                {
                    otherIndexes.Add(i);
                }
            }

            var stripBounds = stripIndexes.Select(i => bounds[i]).ToList();
            var otherBounds = otherIndexes.Select(i => bounds[i]).ToList();
            var builtStrip = GestureTargetsMath.BuildStrip(stripBounds, width, height);
            var builtOther = GestureTargetsMath.Build(otherBounds, width, height);
            var zones = new Zone[layout.Targets.Count];
            for (var i = 0; i < stripIndexes.Count; i++)
            {
                zones[stripIndexes[i]] = builtStrip[i];
            }

            for (var i = 0; i < otherIndexes.Count; i++)
            {
                zones[otherIndexes[i]] = builtOther[i];
            }

            for (var i = 0; i < layout.Targets.Count; i++)
            {
                layout.Targets[i].Zone = zones[i];
                // цели полосы и ряда содержания уже стоят в FieldZones через builtStrip
                // (Tag «band-target», T110y2): второй раз их считать нельзя — иначе Fits
                // видит двойников и превышение MaxTargets
                if ((layout.Targets[i].Row == 2 || layout.Targets[i].Row == 4)
                    && (layout.Targets[i].Element.Tag as string) != "band-target")
                {
                    layout.FieldZones.Add(zones[i]);
                }
            }

            layout.StripCount = stripIndexes.Count;
            layout.StripZones = builtStrip.ToList();
            foreach (var zone in builtStrip)
            {
                layout.FieldZones.Add(zone); // полоса — поле новой рамки (T110y1)
            }

            layout.FieldFits = GestureTargetsMath.Fits(layout.FieldZones, height);
            layout.AllFits = GestureTargetsMath.Fits(zones, height);
            layout.Tightest = DescribeTightest(zones, height);
            layout.TightestField = DescribeTightest(layout.FieldZones, height);
            return layout;
        }

        /// <summary>Сбор целей — дубль правила окна CollectGestureTargets (MainWindow.cs), с той
        /// разницей, что видимость определяется по свойству Visibility вдоль предков до корня:
        /// у элемента без показанного окна IsVisible может быть ложью. Позже правило стоит
        /// вынести в общий помощник окна и теста.</summary>
        private static List<FrameworkElement> CollectTargets(DependencyObject root, DependencyObject visualRoot)
        {
            var list = new List<FrameworkElement>();
            CollectTargets(root, visualRoot, list);
            return list;
        }

        private static void CollectTargets(DependencyObject node, DependencyObject visualRoot, List<FrameworkElement> list)
        {
            var count = VisualTreeHelper.GetChildrenCount(node);
            for (var i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(node, i);
                if (child is FrameworkElement element && VisibleToRoot(element, visualRoot)
                    && (element.Tag as string) != "no-gesture"
                    && ((element is Button button && button.IsEnabled) || Gesture.GetAction(element) != null))
                {
                    list.Add(element);
                }

                if (child is Visual || child is System.Windows.Media.Media3D.Visual3D)
                {
                    CollectTargets(child, visualRoot, list);
                }
            }
        }

        /// <summary>Видимость по цепочке предков до корня: у каждого FrameworkElement на пути
        /// Visibility должен быть Visible (замена IsVisible для не показанного дерева).</summary>
        private static bool VisibleToRoot(FrameworkElement element, DependencyObject root)
        {
            var node = (DependencyObject)element;
            while (node != null)
            {
                if (node is FrameworkElement frameworkElement && frameworkElement.Visibility != Visibility.Visible)
                {
                    return false;
                }

                if (ReferenceEquals(node, root))
                {
                    return true;
                }

                node = VisualTreeHelper.GetParent(node);
            }

            return false; // корень не достигнут: элемент вне дерева
        }

        /// <summary>Ряд цели по прямому предку в корневой сетке chrome (T110y2): поле содержания
        /// новой рамки стоит в строке 0 рядом с шапкой, поэтому различаются по ссылке — цели
        /// contentPanel считаются полем (ряд 2), цели bandPanel и рядов прежней сетки — по строке
        /// (3 — полоса, 0 — шапка, 2/4 — ряды); −1 — корень не достигнут.</summary>
        private static int ClassifyTargetRow(FrameworkElement element, Grid chromeRoot, Panel contentPanel)
        {
            var node = (DependencyObject)element;
            while (node != null)
            {
                var parent = VisualTreeHelper.GetParent(node);
                if (ReferenceEquals(parent, chromeRoot) && node is FrameworkElement child)
                {
                    if (ReferenceEquals(child, contentPanel))
                    {
                        return 2; // ряд содержания (карточка записи, S145, T110y2)
                    }

                    return Grid.GetRow(child);
                }

                node = parent;
            }

            return -1;
        }

        /// <summary>Строка корневой сетки chrome, в поддереве прямого предка которой лежит цель:
        /// 0 — шапка, 2 — ряд 1, 4 — ряд 2; −1 — корень не достигнут.</summary>
        private static int RootRowOf(FrameworkElement element, Grid chromeRoot)
        {
            var node = (DependencyObject)element;
            while (node != null)
            {
                var parent = VisualTreeHelper.GetParent(node);
                if (ReferenceEquals(parent, chromeRoot) && node is FrameworkElement child)
                {
                    return Grid.GetRow(child);
                }

                node = parent;
            }

            return -1;
        }

        // ------------------------------------------------------------------
        // Проверки
        // ------------------------------------------------------------------

        /// <summary>Пункт 1 брифов: Fits по зонам основного поля истинно, целей на экране
        /// не больше 12, в одной ячейке сетки не больше одной цели (прямоугольники целей
        /// основного поля не пересекаются, S141); число целей, самая сжатая зона и
        /// пересечения — в сообщении.</summary>
        private static void AssertFieldFits(Layout layout, string screen)
        {
            Assert.True(layout.FieldFits, "«" + screen + "»: поле не помещается по правилу сетки: целей поле="
                + layout.FieldCount + ", всего=" + layout.TotalCount + ", самая сжатая зона поля " + layout.TightestField);
            Assert.True(layout.TotalCount <= GestureTargetsMath.MaxTargets,
                "«" + screen + "»: целей на экране " + layout.TotalCount + " больше " + GestureTargetsMath.MaxTargets);
            var collisions = new List<string>();
            AppendFieldCollisionProblems(layout, collisions);
            Assert.True(collisions.Count == 0, "«" + screen + "»: в одной ячейке сетки больше одной цели ("
                + layout.FieldCount + " целей поля, " + layout.TotalCount + " всего): " + string.Join("; ", collisions));
        }

        /// <summary>Пересечения прямоугольников целей основного поля (S141: в одной ячейке
        /// сетки не больше одной цели): пары целей строк 2 и 4 корневой сетки, чьи
        /// прямоугольники перекрываются (разнос отрицателен).</summary>
        private static void AppendFieldCollisionProblems(Layout layout, List<string> problems)
        {
            var field = layout.Targets.Where(t => t.Row == 2 || t.Row == 4).ToList();
            for (var i = 0; i < field.Count; i++)
            {
                for (var j = i + 1; j < field.Count; j++)
                {
                    if (Separation(field[i].Bound, field[j].Bound) < 0)
                    {
                        problems.Add(DescribeTarget(field[i]) + " × " + DescribeTarget(field[j])
                            + ": прямоугольники пересекаются (" + Format(field[i].Bound) + " и "
                            + Format(field[j].Bound) + ")");
                    }
                }
            }
        }

        /// <summary>Имя цели с её ячейкой: подпись, ряд поля (1 или 2) и колонка ряда
        /// (колонка снята внутри STA-потока, как и имя).</summary>
        private static string DescribeTarget(TargetInfo target)
        {
            var rowLabel = target.Row == 2 ? "ряд 1" : "ряд 2";
            return target.Name + " [" + rowLabel + ", колонка "
                + target.Column.ToString(CultureInfo.InvariantCulture) + "]";
        }

        /// <summary>Пункт 2 брифа: у каждой плашки шапки ширина зоны не меньше 0,25 H (или
        /// ширины кнопки, если кнопка шире), зазор между зоной плашки и любой зоной ряда 1
        /// не меньше 0,10 H; плюс правило T109lb2 — центр плашки не ближе 0,125 H к боковому
        /// краю площади; высота зоны плашки меньше 0,25 H — допустимо (обрезка верхним
        /// краем), нарушение фиксируется в сообщении. Все нарушения собираются разом, чтобы
        /// в отказе были числа по всем плашкам. Размеры берутся от игровой площади (T109lf).</summary>
        private static void AssertPlates(Layout layout, string screen)
        {
            var problems = new List<string>();
            AppendPlateRuleProblems(layout, problems);
            Assert.True(problems.Count == 0, "«" + screen + "»: плашки шапки не проходят правило сетки ("
                + layout.TotalCount + " целей на экране): " + string.Join("; ", problems));
        }

        /// <summary>Нарушения правила плашек шапки по размерам игровой площади (T109lf):
        /// плашек нет; ширина зоны меньше 0,25 высоты площади (или ширины кнопки); зазор до
        /// зон ряда 1 меньше 0,10 высоты; центр ближе 0,125 высоты к боковому краю площади
        /// (T109lb2: расстояние по кнопке, зона строится центрированием на кнопке). Обрезка
        /// верхним краем площади остаётся допустимой.</summary>
        private static void AppendPlateRuleProblems(Layout layout, List<string> problems)
        {
            var minSide = GestureTargetsMath.MinZoneFrac * layout.Height;
            var gap = GestureTargetsMath.GapFrac * layout.Height;
            var plates = layout.Targets.Where(t => t.Row == 0).ToList();
            var row1 = layout.Targets.Where(t => t.Row == 2).ToList();
            if (plates.Count == 0)
            {
                problems.Add("плашек шапки не найдено (целей всего " + layout.TotalCount + ")");
                return;
            }

            AppendPlateCenterProblems(layout, problems);
            foreach (var plate in plates)
            {
                var name = plate.Name;
                var requiredWidth = Math.Max(minSide, plate.Bound.Width);
                if (plate.Zone.Width < requiredWidth - Eps)
                {
                    problems.Add("плашка " + name + " сжата по ширине: зона " + Format(plate.Zone)
                        + ", кнопка " + Format(plate.Bound) + ", требуется ширина " + FormatNumber(requiredWidth));
                }

                if (plate.Zone.Height >= minSide + Eps)
                {
                    problems.Add("плашка " + name + " не обрезана верхним краем: зона " + Format(plate.Zone)
                        + " (ожидалась высота меньше " + FormatNumber(minSide) + ")");
                }

                foreach (var target in row1)
                {
                    var separation = Separation(plate.Zone, target.Zone);
                    if (separation < gap - Eps)
                    {
                        problems.Add("плашка " + name + " (зона " + Format(plate.Zone) + ", кнопка "
                            + Format(plate.Bound) + "): зазор до зоны ряда 1 (" + Format(target.Zone)
                            + ") равен " + FormatNumber(separation) + ", меньше " + FormatNumber(gap));
                    }
                }
            }
        }

        /// <summary>Правило T109lb2 на всех экранах с шапкой: центр плашки не ближе 0,125
        /// высоты площади к боковому краю — зона шириной 0,25 H целиком в площади, боком не
        /// обрезана. Расстояние считается по кнопке: зона строится центрированием на кнопке,
        /// поэтому центр кнопки равен центру необрезанной зоны. Обрезка верхним краем
        /// остаётся допустимой и здесь не проверяется.</summary>
        private static void AssertPlateCenters(Layout layout, string screen)
        {
            var problems = new List<string>();
            AppendPlateCenterProblems(layout, problems);
            Assert.True(problems.Count == 0, "«" + screen + "»: центр плашки шапки ближе 0,125 высоты площади к боковому краю ("
                + layout.TotalCount + " целей на экране): " + string.Join("; ", problems));
        }

        /// <summary>Нарушения правила T109lb2 по всем плашкам строки 0: у каждой расстояние
        /// центра кнопки до ближайшего бокового края площади не меньше 0,125 высоты площади.</summary>
        private static void AppendPlateCenterProblems(Layout layout, List<string> problems)
        {
            var minCenter = GestureTargetsMath.MinZoneFrac / 2.0 * layout.Height;
            foreach (var plate in layout.Targets.Where(t => t.Row == 0))
            {
                var left = plate.Bound.CenterX;
                var right = layout.Width - left;
                if (Math.Min(left, right) < minCenter - Eps)
                {
                    problems.Add("плашка " + plate.Name + ": центр в " + FormatNumber(left)
                        + " от левого края и в " + FormatNumber(right) + " от правого, нужно не меньше "
                        + FormatNumber(minCenter));
                }
            }
        }

        // ------------------------------------------------------------------
        // Описания для сообщений
        // ------------------------------------------------------------------

        private static string DescribeElement(FrameworkElement element)
        {
            if (element is Button button)
            {
                var text = button.Content switch
                {
                    string s => s,
                    TextBlock block => block.Text,
                    Panel panel => string.Join(" ", panel.Children.OfType<TextBlock>().Select(b => b.Text)),
                    _ => string.Empty,
                };
                if (text.Length > 0)
                {
                    return "«" + text + "»";
                }
            }

            return element.GetType().Name;
        }

        private static string Format(Zone zone)
        {
            return FormatNumber(zone.X) + "," + FormatNumber(zone.Y) + " "
                + FormatNumber(zone.Width) + "x" + FormatNumber(zone.Height);
        }

        private static string FormatNumber(double value)
        {
            return value.ToString("0.#", CultureInfo.InvariantCulture);
        }

        /// <summary>Самая сжатая зона: наименьшая из меньших сторон; для сообщений с числами.
        /// Минимум стороны считается от высоты игровой площади (T109lf).</summary>
        private static string DescribeTightest(IReadOnlyList<Zone> zones, double height)
        {
            if (zones.Count == 0)
            {
                return "нет зон";
            }

            var best = 0;
            for (var i = 1; i < zones.Count; i++)
            {
                if (Math.Min(zones[i].Width, zones[i].Height) < Math.Min(zones[best].Width, zones[best].Height))
                {
                    best = i;
                }
            }

            var minSide = GestureTargetsMath.MinZoneFrac * height;
            var zone = zones[best];
            return "зона " + best.ToString(CultureInfo.InvariantCulture) + ": "
                + zone.Width.ToString("0", CultureInfo.InvariantCulture) + "x"
                + zone.Height.ToString("0", CultureInfo.InvariantCulture)
                + " при минимуме стороны " + minSide.ToString("0", CultureInfo.InvariantCulture);
        }

        /// <summary>Разнос пары прямоугольных зон: наибольшее из осевых расстояний (по оси X,
        /// если зоны разведены по горизонтали, иначе по Y); отрицательное — перекрытие. Тот же
        /// критерий разведённости, что у GestureTargetsMath.SeparatePair.</summary>
        private static double Separation(Zone a, Zone b)
        {
            var gapX = Math.Max(a.X, b.X) - Math.Min(a.Right, b.Right);
            var gapY = Math.Max(a.Y, b.Y) - Math.Min(a.Bottom, b.Bottom);
            return Math.Max(gapX, gapY);
        }
    }
}
