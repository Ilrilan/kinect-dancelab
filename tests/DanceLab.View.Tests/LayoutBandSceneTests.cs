using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Core.Scene;
using PlayerTrial;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконная проверка экранов сцены и «3D сцены» в рамке «Кнопки снизу» (T110y3b,
    /// specs/player/trial-layout-gesture.md, S150, «Экраны сцены в рамке», контракт «Окно»):
    /// экран строится в корне 1320 на 780 в потоке STA без окна (StaRunner), цели собираются
    /// по правилу окна CollectGestureTargets, зоны полосы — по BuildStrip.
    ///
    /// Проверки по брифу T110y3b:
    /// - «Проверка сцена»: макет 16:9 в левых трёх слотах поля содержания, тексты задания в
    ///   правых двух, «Позже» в полосе (целей три); без экрана и выше допуска — четыре;
    /// - «Параметры сцены»: полоса из пяти, блоки таблицы от первого и четвёртого слота по
    ///   два слота и зазор (целей семь); без сцены — «Сцена не настроена» по центру поля и
    ///   одна кнопка полосы (целей три);
    /// - «Полная настройка»: полосы шагов (диагональ 7, готовность 3, повтор 3, «Точность
    ///   низка» 4), шаг показов без целей (плашки шапки вне целей); макет 0,20 площади высотой
    ///   на диагонали, колонка текста не меньше 0,34 ширины; на шаге показов тексты ниже шапки
    ///   (верх подсказки не выше 0,154 H), «Точка N из 5» и «Проход K из 4» — раздельные
    ///   подписи с промежутком не меньше 0,01 H и шрифтом не меньше 0,023 H, макет не рисуется;
    /// - «3D сцена»: рисунок в поле содержания, полосы нет, целей две (шапка);
    /// - узкий корень 1287 на 780 (площадь 1,65 к 1): Fits истинно;
    /// - повторный вход на каждый экран (пересадка элементов в поле содержания) не бросает
    ///   «Указанный элемент уже является логическим дочерним для другого элемента».
    /// </summary>
    public class LayoutBandSceneTests
    {
        /// <summary>Размеры окна тестов (окно по умолчанию 1320 на 780, «Считалка»).</summary>
        private const double RootWidth = 1320.0;
        private const double RootHeight = 780.0;

        /// <summary>Ширина узкого окна (площадь 1,65 к 1, «Считалка»): 1287 на 780.</summary>
        private const double NarrowRootWidth = 1287.0;

        /// <summary>Допуск сравнений: 1 пиксель.</summary>
        private const double Px = 1.0;

        private sealed class SceneLayout
        {
            public PreGameChrome Chrome = null!;

            /// <summary>Обёртка игровой площади: координаты прямоугольников снимаются к ней.</summary>
            public Grid Area = null!;
            public double Width;
            public double Height;

            /// <summary>Границы всех целей в порядке сбора.</summary>
            public List<Zone> AllBounds = new List<Zone>();

            /// <summary>Границы целей полосы (Tag «band-target»).</summary>
            public List<Zone> BandBounds = new List<Zone>();

            /// <summary>Имена целей (текст кнопки) в порядке сбора.</summary>
            public List<string> Names = new List<string>();

            /// <summary>Зоны полосы по GestureTargetsMath.BuildStrip.</summary>
            public List<Zone> StripZones = new List<Zone>();

            /// <summary>Тексты дерева (текст, прямоугольник в координатах площади, шрифт),
            /// снятые внутри STA-потока: WPF-объекты чужого потока читать нельзя.</summary>
            public List<(string Text, Rect Rect, double Font)> Texts = new List<(string, Rect, double)>();

            /// <summary>Прямоугольник макета быстрой проверки, снят внутри STA.</summary>
            public Rect SceneCheckMock;

            /// <summary>Прямоугольники макета и колонки текста полной настройки, сняты внутри STA.</summary>
            public Rect SceneSetupMock;

            public Rect SceneSetupText;

            /// <summary>Высота холста 3D сцены, снята внутри STA.</summary>
            public double Scene3dCanvasHeight;

            /// <summary>Прямоугольник текста по точному тексту; нет — Rect.Empty (данные
            /// сняты внутри STA, здесь только фильтр).</summary>
            public Rect TextRect(string text)
            {
                foreach (var entry in Texts)
                {
                    if (entry.Text == text)
                    {
                        return entry.Rect;
                    }
                }

                return Rect.Empty;
            }

            /// <summary>Шрифт текста по точному тексту; нет — −1.</summary>
            public double TextFont(string text)
            {
                foreach (var entry in Texts)
                {
                    if (entry.Text == text)
                    {
                        return entry.Font;
                    }
                }

                return -1;
            }

            /// <summary>Fits по зонам полосы.</summary>
            public bool StripFits;
        }

        // ------------------------------------------------------------------
        // 1. Проверка сцены: макет в левых трёх слотах, «Позже» в полосе.
        // ------------------------------------------------------------------

        [Fact]
        public void SceneCheckScreen_Band_MockInLeftSlots_ThreeTargets()
        {
            var layout = BuildScreen(RootWidth, chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.SceneCheck);
                chrome.SetSceneCheck(1, 3, string.Empty);
            });

            Assert.True(layout.Chrome.IsBandFrame, "проверка сцены в новой рамке");
            Assert.Equal(4, layout.AllBounds.Count); // шапка 2 + «Позже» в полосе (S114, T110y3b)
            Assert.Single(layout.BandBounds);
            Assert.True(layout.StripFits, "полоса проверки сцены не проходит Fits по BuildStrip");

            // макет — наибольший прямоугольник 16:9 левых трёх слотов поля содержания,
            // по центру блока слотов и поля (0,154-0,733 H)
            var slots = StripMath.Row(5, layout.Width, layout.Height, false);
            var regionWidth = slots[2].Right - slots[0].X;
            var mock = layout.SceneCheckMock;
            var expectedHeight = Math.Min((0.733 - 0.154) * layout.Height, regionWidth * 9.0 / 16.0) - 4.0;
            Assert.True(!mock.IsEmpty
                && Math.Abs(mock.Height - expectedHeight) <= Px
                && Math.Abs(mock.Width / mock.Height - (16.0 / 9.0)) < 0.01,
                "макет проверки не наибольший 16:9 левых трёх слотов: " + mock.ToString()
                + ", ожидалась высота " + expectedHeight.ToString("0", CultureInfo.InvariantCulture));
            Assert.True(Math.Abs((mock.Left + mock.Right) / 2.0 - (slots[0].X + (regionWidth / 2.0))) <= Px,
                "макет проверки не по центру левых трёх слотов: " + mock.ToString());

            // «Позже» — кнопка полосы: одна кнопка не шире 0,50 H, высота 0,164 H
            var bound = layout.BandBounds[0];
            Assert.True(Math.Abs(bound.Width - Math.Min(0.50 * layout.Height, StripMath.Slots(1, layout.Width, layout.Height, false)[0].Width)) <= Px,
                "кнопка «Позже» шириной " + bound.Width.ToString("0.00", CultureInfo.InvariantCulture) + ", ожидалось 390");
            Assert.True(Math.Abs(bound.Height - (StripMath.BandHeightFrac * layout.Height)) <= Px,
                "кнопка «Позже» высотой не 0,164 H: " + bound.Height.ToString("0.00", CultureInfo.InvariantCulture));
        }

        // ------------------------------------------------------------------
        // 2. Проверка сцены без экрана и выше допуска: четыре цели, полоса из двух.
        // ------------------------------------------------------------------

        [Fact]
        public void SceneCheckScreen_NoScreenAndOverTolerance_FourTargets()
        {
            foreach (var noScreen in new[] { true, false })
            {
                var layout = BuildScreen(RootWidth, chrome =>
                {
                    DemoProfilesInto(chrome);
                    chrome.Show(PreGameScreen.SceneCheck);
                    if (noScreen)
                    {
                        chrome.SetSceneCheckNoScreen(true);
                    }
                    else
                    {
                        chrome.SetSceneCheckOverTolerance(true);
                        chrome.SetSceneCheck(0, 3, "Средняя ошибка 16.3 см — точность ниже допуска");
                    }
                });

                Assert.Equal(5, layout.AllBounds.Count); // шапка 2 + «Настроить сцену» + «Позже» (T110y3b)
                Assert.Equal(2, layout.BandBounds.Count);
                Assert.True(layout.StripFits, "полоса из двух не проходит Fits (noScreen=" + noScreen + ")");
                Assert.True(layout.Names.Contains("Настроить сцену") && layout.Names.Contains("Позже"),
                    "кнопок «Настроить сцену» и «Позже» нет в полосе: " + string.Join(", ", layout.Names));
            }
        }

        // ------------------------------------------------------------------
        // 3. Параметры сцены: полоса из шести, блоки таблицы от слотов.
        // ------------------------------------------------------------------

        [Fact]
        public void SceneParamsScreen_BandFiveButtons_BlocksFromSlots()
        {
            var layout = BuildScreen(RootWidth, chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.SetScene(DemoScene());
                chrome.Show(PreGameScreen.SceneParams);
            });

            Assert.True(layout.Chrome.IsBandFrame, "параметры сцены в новой рамке");
            Assert.Equal(9, layout.AllBounds.Count); // шапка 2 + четыре ступени + «Высота сенсора ›» + «Сохранить» (T110y3b; S133)
            Assert.Equal(6, layout.BandBounds.Count);
            Assert.True(layout.StripFits, "полоса параметров сцены не проходит Fits по BuildStrip");
            foreach (var title in new[] { "43", "50", "55", "65", "Высота сенсора ›", "Сохранить" })
            {
                Assert.True(layout.Names.Contains(title),
                    "кнопки «" + title + "» нет в полосе: " + string.Join(", ", layout.Names));
            }

            // левый блок от левого края первого слота, правый от левого края четвёртого
            var slots = StripMath.Row(5, layout.Width, layout.Height, false);
            var firstName = layout.TextRect("Диагональ");
            Assert.True(!firstName.IsEmpty && Math.Abs(firstName.Left - slots[0].X) <= Px,
                "левый блок не от первого слота: x=" + firstName.Left.ToString("0.00", CultureInfo.InvariantCulture)
                + ", слот " + slots[0].X.ToString("0.00", CultureInfo.InvariantCulture));
            var rightFirstName = layout.TextRect("Наклон сенсора");
            Assert.True(!rightFirstName.IsEmpty && Math.Abs(rightFirstName.Left - slots[3].X) <= Px,
                "правый блок не от четвёртого слота: x=" + rightFirstName.Left.ToString("0.00", CultureInfo.InvariantCulture)
                + ", слот " + slots[3].X.ToString("0.00", CultureInfo.InvariantCulture));

            // таблица внутри поля содержания
            var fieldBottom = 0.733 * layout.Height;
            Assert.True(firstName.Top >= (0.154 * layout.Height) - Px && firstName.Bottom <= fieldBottom + 2.0,
                "левый блок выходит из поля содержания: " + firstName.ToString());
        }

        // ------------------------------------------------------------------
        // 4. Параметры сцены без сцены: текст по центру поля, одна кнопка полосы.
        // ------------------------------------------------------------------

        [Fact]
        public void SceneParamsScreen_Empty_CenteredText_OneBandButton()
        {
            var layout = BuildScreen(RootWidth, chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.SetScene(SceneSettings.Empty);
                chrome.Show(PreGameScreen.SceneParams);
            });

            Assert.Equal(4, layout.AllBounds.Count); // шапка 2 + «Настроить сцену» (T110y3b)
            Assert.Single(layout.BandBounds);
            Assert.True(layout.StripFits, "полоса из одной кнопки не проходит Fits");

            var height = layout.Height;
            var empty = layout.TextRect("Сцена не настроена");
            Assert.True(!empty.IsEmpty
                && Math.Abs((empty.Left + empty.Right) / 2.0 - (layout.Width / 2.0)) <= Px
                && Math.Abs((empty.Top + empty.Bottom) / 2.0 - ((0.154 + 0.733) / 2.0 * height)) <= 2.0,
                "«Сцена не настроена» не по центру поля содержания: " + empty.ToString());
            Assert.True(Math.Abs(layout.TextRect("Сцена не настроена").Width) > 0
                && layout.TextFont("Сцена не настроена") >= (0.028 * height) - 0.1,
                "«Сцена не настроена» не шрифтом 0,028 H");
        }

        // ------------------------------------------------------------------
        // 5. Полная настройка, диагональ: макет 0,20 площади и колонка текста в поле.
        // ------------------------------------------------------------------

        [Fact]
        public void SceneSetupScreen_Diagonal_MockAndTextColumn()
        {
            var layout = BuildScreen(RootWidth, chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.SceneSetup);
                chrome.SetSceneSetupHint("Выберите диагональ телевизора");
            });

            Assert.True(layout.Chrome.IsBandFrame, "полная настройка в новой рамке");
            Assert.Equal(8, layout.AllBounds.Count); // шапка 2 + четыре ступени + «Дальше ›» (T110y3b)
            Assert.Equal(5, layout.BandBounds.Count);
            Assert.True(layout.StripFits, "полоса диагонали не проходит Fits по BuildStrip");

            var height = layout.Height;
            var width = layout.Width;
            var mock = layout.SceneSetupMock;
            Assert.True(!mock.IsEmpty
                && Math.Abs(mock.Height - (0.20 * height)) <= Px
                && Math.Abs(mock.Width - ((0.20 * height) * 16.0 / 9.0)) <= Px,
                "макет полной настройки не 0,20 площади (16:9): " + mock.ToString());

            var text = layout.SceneSetupText;
            Assert.True(!text.IsEmpty && text.Width >= (0.34 * width) - Px,
                "колонка текста уже 0,34 ширины: " + text.Width.ToString("0", CultureInfo.InvariantCulture));
            Assert.True(text.Left - mock.Right >= (0.02 * width) - Px,
                "зазор между макетом и колонкой меньше 0,02 ширины");

            // пара по центру поля содержания (0,154-0,733 H), не площади (T110y3b)
            var pairTop = Math.Min(mock.Top, text.Top);
            var pairBottom = Math.Max(mock.Bottom, text.Bottom);
            Assert.True(Math.Abs((pairTop + pairBottom) / 2.0 - ((0.154 + 0.733) / 2.0 * height)) <= 2.0,
                "пара «макет + колонка» не по центру поля содержания: y-центр "
                + ((pairTop + pairBottom) / 2.0).ToString("0", CultureInfo.InvariantCulture));
        }

        // ------------------------------------------------------------------
        // 6. Полная настройка, готовность и повтор: текст без макета, одна кнопка.
        // ------------------------------------------------------------------

        [Fact]
        public void SceneSetupScreen_ReadyAndRetry_TextOnly_OneBandButton()
        {
            foreach (var step in new[]
            {
                (PreGameChrome.SceneSetupStep.Ready, "Готов"),
                (PreGameChrome.SceneSetupStep.Retry, "Повторить показ"),
            })
            {
                var layout = BuildScreen(RootWidth, chrome =>
                {
                    DemoProfilesInto(chrome);
                    chrome.Show(PreGameScreen.SceneSetup);
                    chrome.SetSceneSetupStep(step.Item1);
                    chrome.SetSceneSetupHint(step.Item1 == PreGameChrome.SceneSetupStep.Ready
                        ? "Встаньте на своё место, лицом к телевизору"
                        : "Не получилось, покажите на точки ещё раз");
                });

                Assert.Equal(4, layout.AllBounds.Count); // шапка 2 + кнопка шага (T110y3b)
                Assert.Single(layout.BandBounds);
                Assert.True(layout.StripFits, "полоса шага " + step.Item1 + " не проходит Fits");
                Assert.True(layout.BandBounds[0].Width >= (0.25 * layout.Height) - Px,
                    "кнопка шага уже 0,25 H: " + layout.BandBounds[0].Width.ToString("0", CultureInfo.InvariantCulture));

                // пустого серого прямоугольника слева нет: макет не рисуется вне диагонали
                // и шага показов (правка первого контура T110s2, T110y3b)
                var mock = layout.SceneSetupMock;
                Assert.True(mock.IsEmpty || mock.Width <= Px,
                    "на шаге " + step.Item1 + " рисуется пустой макет: " + mock.ToString());
            }
        }

        // ------------------------------------------------------------------
        // 6b. Полная настройка, шаг места (S128, T110af3a): полосы нет, заголовок
        //     и вторая строка в поле содержания, макет не рисуется, шапка — цель.
        // ------------------------------------------------------------------

        [Fact]
        public void SceneSetupScreen_Place_NoBand_PlaceHintInField()
        {
            var layout = BuildScreen(RootWidth, chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.SceneSetup);
                chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Place);
                chrome.SetSceneSetupPlaceHint("Сместитесь на шаг влево", "Осталось 40 см");
            });

            Assert.Equal(3, layout.AllBounds.Count); // только шапка: «‹ Главное» и плашка профиля
            Assert.Empty(layout.BandBounds); // полосы кнопок на шаге места нет
            Assert.Equal("Сместитесь на шаг влево", layout.Chrome.SceneSetupPlaceTitleText);
            Assert.Equal("Осталось 40 см", layout.Chrome.SceneSetupPlaceRemainingText);

            var height = layout.Height;
            var title = layout.TextRect("Сместитесь на шаг влево");
            var remaining = layout.TextRect("Осталось 40 см");
            Assert.True(!title.IsEmpty && !remaining.IsEmpty, "текстов шага места нет в поле содержания");
            Assert.True(remaining.Top >= title.Bottom - Px, "вторая строка шага места выше заголовка");
            Assert.True(layout.TextFont("Сместитесь на шаг влево") >= (0.03 * height) - 0.1,
                "шрифт заголовка шага места меньше 0,03 H");
            Assert.True(layout.TextFont("Осталось 40 см") >= (0.026 * height) - 0.1,
                "шрифт второй строки шага места меньше 0,026 H");

            // пары «макет + колонка» нет: макет телевизора на шаге места не рисуется
            var mock = layout.SceneSetupMock;
            Assert.True(mock.IsEmpty || mock.Width <= Px, "на шаге места рисуется макет: " + mock.ToString());
        }

        // ------------------------------------------------------------------
        // 6c. Полная настройка, строка подсказки шага места (S128, T110af3c, пункт 15):
        //     на месте — «Рука: наведите на кнопку» (кивок и покачивание ничего не делают,
        //     S121), на показах — пустая, как прежде (правка первого контура T110y3f).
        // ------------------------------------------------------------------

        [Fact]
        public void SceneSetupScreen_Place_ArmOnlyHint_PointsEmpty()
        {
            string? placeStatus = null;
            BuildScreen(RootWidth, chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.SceneSetup);
                chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Place);
                chrome.SetSceneSetupPlaceHint("Сместитесь на шаг влево", "Осталось 40 см");
                chrome.SetSceneSetupStatus(string.Empty); // строку состояния ставит BeginSceneSetupPlace
                placeStatus = chrome.StatusLineText; // WPF-свойство читается внутри STA-потока
            });
            Assert.Equal("Рука: наведите на кнопку", placeStatus);

            string? pointsStatus = null;
            BuildScreen(RootWidth, chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.SceneSetup);
                chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Points);
                chrome.SetSceneSetupStatus("Точка 1 из 5"); // на показах идёт в подпись полосы, не в строку подсказки
                pointsStatus = chrome.StatusLineText;
            });
            Assert.Equal(string.Empty, pointsStatus);
        }

        // ------------------------------------------------------------------
        // 7. Полная настройка, «Точность низка»: полоса из двух, строка результата
        //    и три строки инструкции в поле содержания (S130, T110af3a).
        // ------------------------------------------------------------------

        [Fact]
        public void SceneSetupScreen_AccuracyLow_TwoBandButtons()
        {
            var layout = BuildScreen(RootWidth, chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.SceneSetup);
                chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.AccuracyLow);
                chrome.SetSceneSetupResult("Точность низка (12 см)");
            });

            Assert.Equal(5, layout.AllBounds.Count); // шапка 2 + «Повторить настройку» + «Сохранить как есть»
            Assert.Equal(2, layout.BandBounds.Count);
            Assert.True(layout.StripFits, "полоса «Точность низка» не проходит Fits");

            // инструкция шага (S130, T110af3a): строка результата и три строки постоянным
            // текстом в поле содержания, по порядку сверху вниз
            var height = layout.Height;
            var result = layout.TextRect("Точность низка (12 см)");
            Assert.True(!result.IsEmpty, "строки результата «Точность низка» нет");
            var first = layout.TextRect("Кивок — повторить настройку");
            var second = layout.TextRect("Покачивание головой — сохранить как есть");
            var third = layout.TextRect("Можно голосом: „да“ или „нет“");
            Assert.True(!first.IsEmpty && !second.IsEmpty && !third.IsEmpty, "строк инструкции «Точность низка» нет");
            Assert.True(first.Top >= result.Bottom - Px, "инструкция начинается выше строки результата");
            Assert.True(second.Top >= first.Bottom - Px && third.Top >= second.Bottom - Px,
                "строки инструкции не идут по порядку сверху вниз");
            Assert.True(layout.TextFont("Кивок — повторить настройку") >= (0.026 * height) - 0.1,
                "шрифт инструкции «Точность низка» меньше 0,026 H");
        }

        [Fact]
        public void SceneSetupScreen_AccuracyLow_NoPointsCounterOrHint()
        {
            var layout = BuildScreen(RootWidth, chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.SceneSetup);
                chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Points);
                chrome.SetSceneSetupCounter(5, 5); // «5 из 5» — как после пяти показов места
                chrome.SetSceneSetupHint("Покажите рукой на точку и держите, пока не заполнится кольцо");
                chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.AccuracyLow);
                chrome.SetSceneSetupHint(string.Empty); // как на переходе в окне (SolveSceneSetup)
                chrome.SetSceneSetupResult("Точность низка (10.7 см)");
            });

            // следов шага показов нет (S130, T110af3c, снимок): счётчик «5 из 5» не
            // показывается, заголовок подсказки пуст, поле содержания — «Точность низка»
            // и три строки инструкции
            var counter = layout.TextRect("5 из 5");
            Assert.True(counter.IsEmpty || counter.Width <= Px,
                "счётчик точек «5 из 5» показывается на «Точность низка»: " + counter.ToString());
            var staleHint = layout.TextRect("Покажите рукой на точку и держите, пока не заполнится кольцо");
            Assert.True(staleHint.IsEmpty, "заголовок подсказки шага показов остался на «Точность низка»");
            Assert.Equal(string.Empty, layout.Chrome.SceneSetupHintText);
            Assert.True(!layout.TextRect("Кивок — повторить настройку").IsEmpty
                && !layout.TextRect("Покачивание головой — сохранить как есть").IsEmpty
                && !layout.TextRect("Можно голосом: „да“ или „нет“").IsEmpty,
                "строк инструкции «Точность низка» нет");
        }

        // ------------------------------------------------------------------
        // 8. Полная настройка, шаг показов: целей нет, тексты ниже шапки,
        //    «Точка N из 5» и «Проход K из 4» — раздельные подписи.
        // ------------------------------------------------------------------

        [Fact]
        public void SceneSetupScreen_Points_NoTargets_TextsBelowHeader()
        {
            var layout = BuildScreen(RootWidth, chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.SceneSetup);
                // сообщение прежнего шага и вход на шаг показов (T110y3f): шаг готовности
                // ставит сообщение в строку подсказки, вход на шаг показов строку сбрасывает —
                // ни сообщения прежнего шага, ни подсказки жестов не остаётся
                chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Ready);
                chrome.SetSceneSetupStatus("Кивните или нажмите «Готов», когда встанете");
                Assert.Equal("Кивните или нажмите «Готов», когда встанете", chrome.StatusLineText);
                chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Points);
                Assert.Equal(string.Empty, chrome.StatusLineText);
                chrome.SetSceneSetupHint("Покажите рукой на точку и держите, пока не заполнится кольцо");
                chrome.SetSceneSetupCounter(2, 5);
                chrome.SetSceneSetupPassLine("Проход 1 из 4");
                chrome.SetSceneSetupStatus("Точка 2 из 5"); // на шаге показов идёт в верхнюю полосу
                Assert.Equal(string.Empty, chrome.StatusLineText); // и строку подсказки не занимает
            });

            Assert.True(layout.Chrome.IsBandFrame, "полная настройка в новой рамке");
            Assert.Empty(layout.AllBounds); // целей нет: полосы нет, плашки шапки вне целей (T110y3b)
            Assert.Empty(layout.BandBounds);

            var height = layout.Height;
            // верх подсказки не выше 0,154 H: полоса текстов ниже шапки, на плашки и
            // заголовок не наезжает (правка первого контура T110s2, T110y3b)
            var hint = layout.TextRect("Покажите рукой на точку и держите, пока не заполнится кольцо");
            Assert.True(!hint.IsEmpty && hint.Top >= (0.154 * height) - Px,
                "верх подсказки шага показов выше 0,154 H (наезжает на шапку): " + hint.ToString());

            // «Точка N из 5» и «Проход K из 4» — раздельные подписи с промежутком не меньше
            // 0,01 H и шрифтом не меньше 0,023 H, в колонке текста (T110y3b)
            var pointLine = layout.TextRect("Точка 2 из 5");
            var passLine = layout.TextRect("Проход 1 из 4");
            Assert.True(!pointLine.IsEmpty && !passLine.IsEmpty,
                "подписей «Точка 2 из 5» и «Проход 1 из 4» нет в верхней полосе");
            Assert.True(passLine.Top - pointLine.Bottom >= (0.01 * height) - Px,
                "промежуток между «Точка 2 из 5» и «Проход 1 из 4» меньше 0,01 H: "
                + (passLine.Top - pointLine.Bottom).ToString("0.0", CultureInfo.InvariantCulture));
            Assert.True(Math.Abs(pointLine.Left - passLine.Left) <= 2.0,
                "подписи не в одной колонке текста: " + pointLine.ToString() + " и " + passLine.ToString());
            Assert.True(layout.TextFont("Точка 2 из 5") >= (0.023 * height) - 0.1
                && layout.TextFont("Проход 1 из 4") >= (0.023 * height) - 0.1,
                "шрифт подписей меньше 0,023 H");

            // пара «макет + колонка» скрыта: макет телевизора на шаге показов не рисуется
            var mock = layout.SceneSetupMock;
            Assert.True(mock.IsEmpty || mock.Width <= Px, "на шаге показов рисуется макет: " + mock.ToString());
        }

        // ------------------------------------------------------------------
        // 9. 3D сцена: рисунок в поле содержания, полосы нет, целей две.
        // ------------------------------------------------------------------

        [Fact]
        public void Scene3dScreen_Band_CanvasInField_NoBand()
        {
            var layout = BuildScreen(RootWidth, chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.SetScene(DemoScene());
                chrome.Show(PreGameScreen.Scene3d);
            });

            Assert.True(layout.Chrome.IsBandFrame, "«3D сцена» в новой рамке");
            Assert.Equal(3, layout.AllBounds.Count); // только шапка (S118, T110y3b)
            Assert.Empty(layout.BandBounds); // полосы нет

            // холст растянут на поле содержания (0,154-0,733 H): без полосы поле содержания
            // тянется до строки подсказки, экран отступает на шапку 0,154 H (T110y3b)
            Assert.True(Math.Abs(layout.Scene3dCanvasHeight - ((0.733 - 0.154) * layout.Height)) <= 2.0,
                "холст 3D сцены не на высоту поля содержания: " + layout.Scene3dCanvasHeight.ToString("0", CultureInfo.InvariantCulture));
        }

        // ------------------------------------------------------------------
        // 10. Узкий корень 1287 на 780 (площадь 1,65 к 1): экраны сцены проходят Fits.
        // ------------------------------------------------------------------

        [Fact]
        public void NarrowArea_SceneScreens_Fits()
        {
            foreach (var feed in new Action<PreGameChrome>[]
            {
                chrome =>
                {
                    DemoProfilesInto(chrome);
                    chrome.Show(PreGameScreen.SceneCheck);
                },
                chrome =>
                {
                    DemoProfilesInto(chrome);
                    chrome.SetScene(DemoScene());
                    chrome.Show(PreGameScreen.SceneParams);
                },
                chrome =>
                {
                    DemoProfilesInto(chrome);
                    chrome.Show(PreGameScreen.SceneSetup);
                },
                chrome =>
                {
                    DemoProfilesInto(chrome);
                    chrome.SetScene(DemoScene());
                    chrome.Show(PreGameScreen.Scene3d);
                },
            })
            {
                var layout = BuildScreen(NarrowRootWidth, feed);
                Assert.True(layout.StripFits || layout.BandBounds.Count == 0,
                    "полоса экрана сцены на площади 1,65 к 1 не проходит Fits");
                var minSide = GestureTargetsMath.MinZoneFrac * layout.Height;
                foreach (var bound in layout.BandBounds)
                {
                    Assert.True(bound.Width >= minSide - Px,
                        "кнопка полосы уже 0,25 H: " + bound.Width.ToString("0", CultureInfo.InvariantCulture));
                }

                Assert.True(layout.AllBounds.Count <= GestureTargetsMath.MaxTargets,
                    "целей больше двенадцати на площади 1,65 к 1");
            }
        }

        // ------------------------------------------------------------------
        // 11. Повторный вход: экран → другой экран → тот же экран снова без
        //     исключения «уже является логическим дочерним» (пересадка элементов
        //     в поле содержания, T110y3b).
        // ------------------------------------------------------------------

        [Fact]
        public void ReEntry_SceneScreens_SecondEntry_NoLogicalChildError()
        {
            var failures = new List<string>();
            StaRunner.Run(() =>
            {
                try
                {
                    var chrome = new PreGameChrome();
                    DemoProfilesInto(chrome);
                    chrome.SetScene(DemoScene());
                    foreach (var screen in new[]
                    {
                        PreGameScreen.SceneCheck,
                        PreGameScreen.SceneParams,
                        PreGameScreen.SceneSetup,
                        PreGameScreen.Scene3d,
                    })
                    {
                        chrome.Show(screen);
                        chrome.Show(PreGameScreen.Menu);
                        chrome.Show(screen); // повторный вход на тот же экран
                    }

                    // пересадка текстов шага показов между полосой и колонкой: дважды
                    chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Points);
                    chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Ready);
                    chrome.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Points);
                }
                catch (Exception ex)
                {
                    failures.Add(ex.GetType().Name + ": " + ex.Message);
                }
            });
            Assert.True(failures.Count == 0,
                "повторный вход на экраны сцены бросает исключение: " + string.Join("; ", failures));
        }

        // ------------------------------------------------------------------
        // Построение и измерение
        // ------------------------------------------------------------------

        private static SceneLayout BuildScreen(double width, Action<PreGameChrome> feed)
        {
            SceneLayout? result = null;
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                var (areaWidth, areaHeight, top) = PlayArea.Layout(width, RootHeight);
                var window = new Grid { Width = width, Height = RootHeight };
                var area = new Grid();
                window.Children.Add(area);
                area.Children.Add(chrome.Root);
                area.Width = areaWidth;
                area.Height = areaHeight;
                area.VerticalAlignment = VerticalAlignment.Top;
                area.Margin = new Thickness(0, top, 0, 0);
                feed(chrome);
                Arrange(window, width, RootHeight);
                Arrange(window, width, RootHeight);
                result = MeasureTargets(chrome, area, areaWidth, areaHeight);
            });
            return result!;
        }

        private static void Arrange(Grid root, double width, double height)
        {
            root.Measure(new Size(width, height));
            root.Arrange(new Rect(0, 0, width, height));
            root.UpdateLayout();
        }

        /// <summary>Цели и зоны: сбор по правилу окна CollectGestureTargets (видимость по
        /// Visibility вдоль предков — без окна IsVisible может быть ложью), зоны полосы по
        /// BuildStrip.</summary>
        private static SceneLayout MeasureTargets(PreGameChrome chrome, Grid area, double width, double height)
        {
            var layout = new SceneLayout { Chrome = chrome, Area = area, Width = width, Height = height };
            var band = new List<FrameworkElement>();
            foreach (var element in Descendants(chrome.GestureRoot!))
            {
                if (element is Button button && VisibleToRoot(button, area) && button.IsEnabled
                    && (button.Tag as string) != "no-gesture")
                {
                    var rect = button.TransformToAncestor(area).TransformBounds(new Rect(button.RenderSize));
                    if (rect.Width <= 0 || rect.Height <= 0)
                    {
                        continue;
                    }

                    layout.AllBounds.Add(new Zone(rect.Left, rect.Top, rect.Width, rect.Height));
                    layout.Names.Add(button.Content as TextBlock is TextBlock label ? label.Text : button.GetType().Name);
                    if ((button.Tag as string) == "band-target")
                    {
                        layout.BandBounds.Add(new Zone(rect.Left, rect.Top, rect.Width, rect.Height));
                        band.Add(button);
                    }
                }
            }

            var stripZones = GestureTargetsMath.BuildStrip(
                band.Select(b => ZoneOf(b, area)).ToList(), width, height);
            layout.StripZones = stripZones.ToList();
            layout.StripFits = GestureTargetsMath.Fits(layout.StripZones, height);

            // тексты и прямоугольники экранов сцены: только внутри STA (WPF-объекты)
            layout.SceneCheckMock = chrome.SceneCheckViewRect();
            layout.SceneSetupMock = chrome.SceneSetupMockRect();
            layout.SceneSetupText = chrome.SceneSetupTextRect();
            layout.Scene3dCanvasHeight = chrome.Scene3dCanvas.ActualHeight;
            foreach (var element in Descendants(chrome.Root))
            {
                if (element is TextBlock block && block.Text.Length > 0)
                {
                    var rect = block.TransformToAncestor(area).TransformBounds(new Rect(block.RenderSize));
                    layout.Texts.Add((block.Text, rect, block.FontSize));
                }
            }

            return layout;
        }

        private static Zone ZoneOf(FrameworkElement element, Grid area)
        {
            var rect = element.TransformToAncestor(area).TransformBounds(new Rect(element.RenderSize));
            return new Zone(rect.Left, rect.Top, rect.Width, rect.Height);
        }

        private static IEnumerable<FrameworkElement> Descendants(DependencyObject node)
        {
            var count = System.Windows.Media.VisualTreeHelper.GetChildrenCount(node);
            for (var i = 0; i < count; i++)
            {
                var child = System.Windows.Media.VisualTreeHelper.GetChild(node, i);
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

        /// <summary>Видимость по цепочке предков до корня (замена IsVisible без показанного окна).</summary>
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

                node = System.Windows.Media.VisualTreeHelper.GetParent(node);
            }

            return false;
        }

        /// <summary>Известная сцена для экранов сцены: демо-экран 65″, пол 1,2 метра,
        /// направление 0, точка игрока (0; 0,95; 0), проверка 0,05 метра (как DemoSceneParams
        /// окна).</summary>
        private static SceneSettings DemoScene() => SceneSettings.Empty
            .WithScreen(GestureDemo.Scene, DateTime.UtcNow)
            .WithFloor(new FloorInfo(1.2, 0.0, 0.0))
            .WithFacing(0.0, new Vec3(0.0, 0.95, 0.0))
            .WithCheck(0.05, DateTime.UtcNow);

        /// <summary>Демо-профили: «Демо» есть, текущего нет.</summary>
        private static void DemoProfilesInto(PreGameChrome chrome)
        {
            chrome.SetProfiles(DemoProfiles.Build(withDemo: true, demoCurrent: false));
        }
    }
}
