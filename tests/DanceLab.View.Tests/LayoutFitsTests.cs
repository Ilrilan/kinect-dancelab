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
                chrome.Show(PreGameScreen.Login);
            });

            Assert.Null(layout.Chrome.GestureRoot);
            Assert.Equal(0, layout.TotalCount);
            Assert.Equal(0, layout.FieldCount);
            Assert.True(layout.FieldFits);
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
            // главное меню (S140): пять кнопок в ряду 1, «‹ Назад» в шапке нет (S142)
            Assert.Equal(5, layout.RowCount(2));
            Assert.Equal(1, layout.RowCount(0)); // только плашка профиля
        }

        [Fact]
        public void StylesScreen_MainField_Fits_Page1()
        {
            var layout = BuildScreen(chrome => CatalogIntoStyles(chrome));

            AssertFieldFits(layout, "Стиль, страница 1");
            // 19 стилей страницами по 8 (S143): страница 1 — пять стилей ряда 1,
            // три стиля ряда 2 и включённая «›» в ряду 2
            Assert.Equal(5, layout.RowCount(2));
            Assert.Equal(4, layout.RowCount(4));
            Assert.Equal(9, layout.FieldCount);
        }

        [Fact]
        public void StylesScreen_MainField_Fits_Page2()
        {
            var layout = BuildScreen(chrome => CatalogIntoStyles(chrome), TurnStylesForward);

            AssertFieldFits(layout, "Стиль, страница 2");
            // страница 2 — 8 стилей и обе кнопки листания
            Assert.Equal(10, layout.FieldCount);
        }

        [Fact]
        public void StylesScreen_MainField_Fits_Page3()
        {
            var layout = BuildScreen(chrome => CatalogIntoStyles(chrome), TurnStylesForwardTwice);

            AssertFieldFits(layout, "Стиль, страница 3");
            // 19 стилей: страница 3 — три стиля ряда 1 и включённая «‹» ряда 2 («›» выключена)
            Assert.Equal(3, layout.RowCount(2));
            Assert.Equal(4, layout.FieldCount);
        }

        [Fact]
        public void RecordsScreen_MainField_Fits_FirstPage()
        {
            var layout = BuildScreen(chrome => CatalogIntoRecords(chrome));

            AssertFieldFits(layout, "Записи LO, вкладка базовых, страница 1");
            // ряд 1: вкладки класса LO (базовые 12, продвинутые 18, полные 9) и включённая «›»
            Assert.Equal(4, layout.RowCount(2));
            // ряд 2 (S144): пять карточек
            Assert.Equal(5, layout.RowCount(4));
        }

        [Fact]
        public void RecordsScreen_MainField_Fits_LastPage()
        {
            var layout = BuildScreen(chrome => CatalogIntoRecords(chrome),
                (chrome, root) => chrome.ShowLastPage());

            AssertFieldFits(layout, "Записи LO, вкладка базовых, последняя страница");
            // 6 карточек базовых, 5 на страницу: последняя — 1 карточка
            Assert.Equal(1, layout.RowCount(4));
        }

        [Fact]
        public void RecordsScreen_MainField_Fits_FullTab()
        {
            var layout = BuildScreen(chrome => CatalogIntoRecords(chrome),
                (chrome, root) => chrome.SetClass(false, true));

            AssertFieldFits(layout, "Записи LO, вкладка полных, страница 1");
            // вкладка «Полные 9»: три вкладки ряда 1 и включённая «›», пять карточек ряда 2
            Assert.Equal(4, layout.RowCount(2));
            Assert.Equal(5, layout.RowCount(4));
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

        /// <summary>Полная настройка, шаг диагонали (S112): четыре ступени и «Дальше ›» в ряду 2,
        /// шапка — «‹ Главное» и плашка профиля.</summary>
        [Fact]
        public void SceneSetupScreen_Diagonal_MainFieldFits()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.SceneSetup);
            });

            AssertFieldFits(layout, "Полная настройка: диагональ");
            Assert.Equal(5, layout.RowCount(4)); // четыре ступени и «Дальше ›»
            Assert.Equal(7, layout.TotalCount); // шапка: «‹ Главное», плашка профиля
            AssertPlates(layout, "Полная настройка: диагональ");
        }

        /// <summary>Полная настройка, шаг готовности (S112): одна кнопка «Готов» в ряду 2,
        /// макет экрана и подсказки ряда 1 целей жеста не дают.</summary>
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
            Assert.Equal(1, layout.RowCount(4));
            Assert.Equal(3, layout.TotalCount);
            AssertPlates(layout, "Полная настройка: готовность");
        }

        /// <summary>Полная настройка, точность низка (S113): «Повторить настройку» и
        /// «Сохранить как есть» в ряду 2.</summary>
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
            Assert.Equal(2, layout.RowCount(4));
            Assert.Equal(4, layout.TotalCount);
            AssertPlates(layout, "Полная настройка: точность низка");
        }

        /// <summary>3D сцена (S118): аксонометрия на весь ряд, целей нет, кроме шапки.</summary>
        [Fact]
        public void Scene3dScreen_MainField_Fits()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Scene3d);
            });

            AssertFieldFits(layout, "3D сцена");
            Assert.Equal(0, layout.RowCount(2));
            Assert.Equal(0, layout.RowCount(4));
            Assert.Equal(0, layout.FieldCount);
            Assert.Equal(2, layout.TotalCount); // только «‹ Главное» и плашка профиля
            AssertPlates(layout, "3D сцена");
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
            Assert.Equal(5, layout.RowCount(2));
            Assert.Equal(5, layout.RowCount(4));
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
            Assert.Equal(5, layout.RowCount(2));
            Assert.Equal(3, layout.RowCount(4));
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
            Assert.Equal(5, layout.RowCount(2));
            Assert.Equal(3, layout.RowCount(4));
            Assert.Equal(10, layout.TotalCount);
            AssertPlates(layout, "Карточка записи: одно исполнение, парный режим");
        }

        /// <summary>Карточка записи с одним исполнением вне парного режима: ряд 2 — один «Старт».</summary>
        [Fact]
        public void RecordCard_OneTake_NoDuo_MainFieldFits()
        {
            var layout = BuildScreen(chrome => RecordCardInto(chrome, duo: false, multipleTakes: false));

            AssertFieldFits(layout, "Карточка записи: одно исполнение, вне парного");
            Assert.Equal(5, layout.RowCount(2));
            Assert.Equal(1, layout.RowCount(4));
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
            Assert.Equal(5, layout.RowCount(2));
            Assert.Equal(5, layout.RowCount(4)); // положения 6-9 и «Ракурсы ›»
            Assert.Equal(12, layout.TotalCount);
            Assert.True(layout.FieldNames.Any(n => n.Contains("1 Спереди")), "подпись «1 Спереди» не найдена: "
                + string.Join(", ", layout.FieldNames));
            Assert.True(layout.FieldNames.Any(n => n.Contains("7 Слева")), "подпись «7 Слева» не найдена: "
                + string.Join(", ", layout.FieldNames));
            Assert.True(layout.FieldNames.Any(n => n.Contains("Ракурсы ›")), "кнопка «Ракурсы ›» не найдена: "
                + string.Join(", ", layout.FieldNames));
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
            Assert.Equal(3, layout.RowCount(2)); // положения 1, 3, 5
            Assert.Equal(2, layout.RowCount(4)); // положение 7 и «Ракурсы ›»
            Assert.Equal(7, layout.TotalCount);
            AssertPlates(layout, "Ракурс: положения 1, 3, 5, 7 (с видео)");
        }

        /// <summary>Ряд второго ракурса экрана «Ракурс» (S146, T109zc2): те же девять положений
        /// второго вида и «Основной ›» в пятой колонке ряда 2; всего целей двенадцать —
        /// верхняя граница MaxTargets.</summary>
        [Fact]
        public void CameraScreen_SecondRow_NinePositions_MainFieldFits()
        {
            var layout = BuildScreen(chrome =>
            {
                CameraScreenInto(chrome, AllNinePositions());
                chrome.SetViewsState(2, "c03");
                chrome.OpenSecondRow();
            });

            AssertFieldFits(layout, "Ракурс: ряд второго ракурса, девять положений");
            Assert.Equal(9, layout.CameraButtonCount);
            Assert.Equal(5, layout.RowCount(2));
            Assert.Equal(5, layout.RowCount(4)); // положения 6-9 и «Основной ›»
            Assert.Equal(12, layout.TotalCount);
            Assert.True(layout.FieldNames.Any(n => n.Contains("Основной ›")), "кнопка «Основной ›» не найдена: "
                + string.Join(", ", layout.FieldNames));
            Assert.True(layout.FieldNames.Any(n => n.Contains("3 Справа")), "подсвеченное положение второго вида «3 Справа» не найдено: "
                + string.Join(", ", layout.FieldNames));
            AssertPlates(layout, "Ракурс: ряд второго ракурса, девять положений");
        }

        /// <summary>Экран «Ракурсы эталона» при двух ракурсах (S146, T109zc2): ряд 1 — «Один
        /// ракурс», «Два ракурса» (выбрано) и «Второй ›»; ряд 2 пуст; целей пять с шапкой.</summary>
        [Fact]
        public void ViewsScreen_TwoViews_ThreeButtons_MainFieldFits()
        {
            var layout = BuildScreen(chrome => ViewsScreenInto(chrome, viewCount: 2));

            AssertFieldFits(layout, "Ракурсы эталона: два ракурса");
            Assert.Equal(3, layout.RowCount(2));
            Assert.Equal(0, layout.RowCount(4));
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
            Assert.Equal(2, layout.RowCount(2));
            Assert.Equal(0, layout.RowCount(4));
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

        /// <summary>Предложение показа (S106, T109o2): ряд 1 — текст «Этот танец вы танцуете
        /// впервые. Посмотреть показ?» (не цель), ряд 2 — «Посмотреть» в колонке 4 и «Сразу
        /// танцевать» в колонке 5, обе размером в ячейку — цели жеста; целей четыре с шапкой.</summary>
        [Fact]
        public void PreviewOfferScreen_TwoButtons_MainFieldFits()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.PreviewOffer);
            });

            AssertFieldFits(layout, "Предложение показа");
            Assert.Equal(0, layout.RowCount(2)); // ряд 1 — текст, целей нет
            Assert.Equal(2, layout.RowCount(4)); // «Посмотреть» и «Сразу танцевать»
            Assert.Equal(4, layout.TotalCount); // + две плашки шапки («‹ Записи», профиль)
            var watch = layout.Targets.FirstOrDefault(t => t.Name.Contains("Посмотреть"));
            var dance = layout.Targets.FirstOrDefault(t => t.Name.Contains("Сразу танцевать"));
            Assert.True(watch != null, "кнопка «Посмотреть» не найдена: " + string.Join(", ", layout.FieldNames));
            Assert.True(dance != null, "кнопка «Сразу танцевать» не найдена: " + string.Join(", ", layout.FieldNames));
            Assert.Equal(6, watch!.Column); // колонка 4 ряда (Grid 6, как «‹» исполнений на карточке)
            Assert.Equal(8, dance!.Column); // колонка 5 ряда (Grid 8, как «Старт» на карточке)
            Assert.Equal("Показ", layout.HeaderText);
            AssertPlates(layout, "Предложение показа");
        }

        /// <summary>«Показ закончен» (S106, T109o2): ряд 1 — заголовок (не цель), ряд 2 —
        /// «Танцевать» в колонке 4 и «К трекам» в колонке 5; целей четыре с шапкой.</summary>
        [Fact]
        public void PreviewDoneScreen_TwoButtons_MainFieldFits()
        {
            var layout = BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.PreviewDone);
            });

            AssertFieldFits(layout, "Показ закончен");
            Assert.Equal(0, layout.RowCount(2)); // ряд 1 — заголовок, целей нет
            Assert.Equal(2, layout.RowCount(4)); // «Танцевать» и «К трекам»
            Assert.Equal(4, layout.TotalCount); // + две плашки шапки
            var danceTile = layout.Targets.FirstOrDefault(t => t.Name.Contains("Танцевать"));
            var tracksTile = layout.Targets.FirstOrDefault(t => t.Name.Contains("К трекам"));
            Assert.True(danceTile != null, "кнопка «Танцевать» не найдена: " + string.Join(", ", layout.FieldNames));
            Assert.True(tracksTile != null, "кнопка «К трекам» не найдена: " + string.Join(", ", layout.FieldNames));
            Assert.Equal(6, danceTile!.Column); // колонка 4 ряда
            Assert.Equal(8, tracksTile!.Column); // колонка 5 ряда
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
        /// ветка четырёх колонок удалена, ряд всегда из пяти.</summary>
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

                AppendPlateRuleProblems(layout, problems);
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

            var field = layout.Targets.Where(t => t.Row == 2).OrderBy(t => t.Bound.X).ToList();
            Assert.Equal(5, field.Count);
            Assert.Equal(16.5, field.First().Bound.X, 4);
            Assert.Equal(16.5, layout.Width - field.Last().Bound.Right, 4);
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
            Assert.Equal(3, layout.RowCount(2));
            Assert.Equal(1, layout.RowCount(4)); // «Новый профиль»
            Assert.Equal(4, layout.FieldCount);
            Assert.Equal(6, layout.TotalCount);
            AssertPlates(layout, "Кто играет: три профиля, одна страница");
        }

        /// <summary>«Кто играет» с числом игроков, дающим страницу с листанием (S147):
        /// больше девяти профилей — страницы по семь; страница 1 — пять карточек ряда 1,
        /// две карточки ряда 2, «Новый профиль» и включённая «›» («‹» первой страницы
        /// выключена — не цель). Демо-хранилище страниц с листанием не даёт (три профиля),
        /// хранилище из десяти построено тестом через общедоступные UserProfile.Create и
        /// ProfileStoreState.</summary>
        [Fact]
        public void ProfilesScreen_Paged_FirstPage_MainFieldFits()
        {
            var layout = BuildScreen(chrome =>
            {
                PagedProfilesInto(chrome);
                chrome.Show(PreGameScreen.Profiles);
            });

            AssertFieldFits(layout, "Кто играет: десять профилей, страница 1");
            Assert.Equal(5, layout.RowCount(2));
            Assert.Equal(4, layout.RowCount(4)); // две карточки, «Новый профиль», «›»
            Assert.Equal(9, layout.FieldCount);
            Assert.Equal(11, layout.TotalCount);
            AssertPlates(layout, "Кто играет: десять профилей, страница 1");
        }

        /// <summary>«Кто играет», страница 2 листания: три карточки ряда 1, «Новый профиль»
        /// и включённая «‹» ряда 2 («›» последней страницы выключена). Листание — кликом
        /// кнопки «›» ряда 2, как на «Стиле» (TurnProfilesPage у chrome закрыт).</summary>
        [Fact]
        public void ProfilesScreen_Paged_SecondPage_MainFieldFits()
        {
            var layout = BuildScreen(chrome =>
            {
                PagedProfilesInto(chrome);
                chrome.Show(PreGameScreen.Profiles);
            }, TurnRowForward);

            AssertFieldFits(layout, "Кто играет: десять профилей, страница 2");
            Assert.Equal(3, layout.RowCount(2));
            Assert.Equal(2, layout.RowCount(4)); // «Новый профиль» и «‹»
            Assert.Equal(5, layout.FieldCount);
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
            Assert.Equal(3, layout.RowCount(2));
            Assert.Equal(3, layout.RowCount(4));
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
            Assert.Equal(1, layout.RowCount(2)); // «Цвет ›»
            Assert.Equal(3, layout.RowCount(4)); // «Перезаписать мерки», «Сохранить», «Отмена»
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
            }, (chrome, root) => ClickRowButton(root, 2, "Цвет ›", "кнопка «Цвет ›» ряда 1 «Изменить»"));

            AssertFieldFits(layout, "Цвет: шесть пятен");
            Assert.Equal(3, layout.RowCount(2));
            Assert.Equal(3, layout.RowCount(4));
            Assert.Equal(6, layout.FieldCount);
            Assert.Equal(8, layout.TotalCount);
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
            }, (chrome, root) => ClickRowButton(root, 2, "Удалить", "плитка «Удалить» ряда 1 «Профиля»"));

            AssertFieldFits(layout, "Удалить: подтверждение");
            Assert.Equal(2, layout.RowCount(2));
            Assert.Equal(0, layout.RowCount(4));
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

        /// <summary>«История» с несколькими страницами (S147): демо-история (S68) — 22
        /// попытки, три страницы по восемь строк; страница 1 — пять карточек ряда 1, три
        /// ряда 2 и включённая «›» («‹» первой страницы выключена — не цель).</summary>
        [Fact]
        public void HistoryScreen_MultiPage_FirstPage_MainFieldFits()
        {
            var layout = BuildScreen(chrome => DemoHistoryInto(chrome));

            AssertFieldFits(layout, "История: 22 попытки, страница 1");
            Assert.Equal(5, layout.RowCount(2));
            Assert.Equal(4, layout.RowCount(4)); // три карточки и «›»
            Assert.Equal(9, layout.FieldCount);
            Assert.Equal(11, layout.TotalCount);
            AssertPlates(layout, "История: 22 попытки, страница 1");
        }

        /// <summary>«История», последняя (третья) страница: шесть оставшихся попыток —
        /// пять ряда 1 и одна ряда 2, «‹» включена, «›» выключена.</summary>
        [Fact]
        public void HistoryScreen_MultiPage_LastPage_MainFieldFits()
        {
            var layout = BuildScreen(chrome => DemoHistoryInto(chrome), TurnRowForwardTwice);

            AssertFieldFits(layout, "История: 22 попытки, последняя страница");
            Assert.Equal(5, layout.RowCount(2));
            Assert.Equal(2, layout.RowCount(4)); // карточка и «‹»
            Assert.Equal(7, layout.FieldCount);
            Assert.Equal(9, layout.TotalCount);
            AssertPlates(layout, "История: 22 попытки, последняя страница");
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

        /// <summary>«Что потренировать» со страницей с листанием (S147): правилами ядра
        /// больше трёх вариантов не даётся (MaxPicks), живым путём страница с листанием не
        /// строится; состояние построено тем же методом окна SetRecommendations со списком
        /// десяти вариантов — страница 1: пять карточек ряда 1, три ряда 2 и включённая «›»
        /// («‹» первой страницы выключена — не цель).</summary>
        [Fact]
        public void NextUpScreen_MultiPage_MainFieldFits()
        {
            var layout = BuildScreen(chrome => ManyRecommendationsInto(chrome));

            AssertFieldFits(layout, "Что потренировать: десять вариантов, страница 1");
            Assert.Equal(5, layout.RowCount(2));
            Assert.Equal(4, layout.RowCount(4)); // три карточки и «›»
            Assert.Equal(9, layout.FieldCount);
            Assert.Equal(11, layout.TotalCount);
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

        /// <summary>Экран обучения в сетке жестов (раскладка trial-layout-gesture.md, «Обучение»,
        /// T109ze; прежний факт старой раскладки перевёрнут: экран перестроен в сетку). Наставник
        /// с призраком стоит в панели сцены слева (колонки 1-2, от ряда 1 до ряда 2) и целей жеста
        /// не даёт; колонка текста шага (заголовок, подсказка, точки) и счёт времени — не цели;
        /// целей: шапка («‹ Главное», плашка профиля) и «Пропустить» ряда 2, на шаге кивка ещё
        /// учебная кнопка «Нажмите жестом» (колонка 5, S82).</summary>
        [Fact]
        public void TutorialScreen_PointStep_GridFits()
        {
            AssertTutorialStepFits(TutorialStep.Point);
        }

        [Fact]
        public void TutorialScreen_NodStep_GridFits_PracticeInRow2()
        {
            var layout = AssertTutorialStepFits(TutorialStep.Nod);
            // учебная кнопка видима только на шаге кивка (S82) и является целью поля
            Assert.Equal(Visibility.Visible, layout.TutorialPracticeVisibility);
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
            yield return ("Кто играет: десять профилей, страница 2", chrome => { PagedProfilesInto(chrome); chrome.Show(PreGameScreen.Profiles); }, TurnRowForward);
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
        }

        /// <summary>Каталог игры по specs/player (RecordCatalog.LoadGame, как у снимков и обычного
        /// запуска), открыт стиль LO; таблицы показателей data нет — записи без Stats.</summary>
        private static List<RecordEntry> GameCatalogInto(PreGameChrome chrome)
        {
            DemoProfilesInto(chrome);
            var catalog = RecordCatalog.LoadGame(Path.Combine(RecordCatalog.RepoRoot(), "specs", "player"));
            chrome.SetRecords(catalog, "LO");
            return catalog;
        }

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
            ClickRowButton(chromeRoot, 4, "›", "кнопка листания «›» ряда 2 «Стиля»");
        }

        private static void TurnStylesForwardTwice(PreGameChrome chrome, Grid chromeRoot)
        {
            ClickRowButton(chromeRoot, 4, "›", "кнопка листания «›» ряда 2 «Стиля» (шаг 1)");
            ClickRowButton(chromeRoot, 4, "›", "кнопка листания «›» ряда 2 «Стиля» (шаг 2)");
        }

        /// <summary>Листание вперёд кликом «›» ряда 2 на профильных экранах: «Кто играет»
        /// (TurnProfilesPage), «История» (TurnHistoryPage), «Что потренировать»
        /// (TurnNextUpPage) — обработчики клика те же, что у окна.</summary>
        private static void TurnRowForward(PreGameChrome chrome, Grid chromeRoot)
        {
            ClickRowButton(chromeRoot, 4, "›", "кнопка листания «›» ряда 2");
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

            /// <summary>Подписи целей основного поля (для проверки меток «Ракурса», S146).</summary>
            public List<string> FieldNames
            {
                get { return Targets.Where(t => t.Row == 2 || t.Row == 4).Select(t => t.Name).ToList(); }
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
            });
            return result!;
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
                            Row = RootRowOf(element, chromeRoot),
                            Bound = new Zone(rect.Left, rect.Top, rect.Width, rect.Height),
                            Zone = default,
                        });
                    }
                }
            }

            var bounds = layout.Targets.Select(t => t.Bound).ToList();
            var zones = GestureTargetsMath.Build(bounds, width, height);
            for (var i = 0; i < layout.Targets.Count; i++)
            {
                layout.Targets[i].Zone = zones[i];
                if (layout.Targets[i].Row == 2 || layout.Targets[i].Row == 4)
                {
                    layout.FieldZones.Add(zones[i]);
                }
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
                        problems.Add("плашка " + name + ": зазор до зоны ряда 1 (" + Format(target.Zone)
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
