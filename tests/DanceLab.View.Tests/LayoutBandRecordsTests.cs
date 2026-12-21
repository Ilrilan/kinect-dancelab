using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Canonical;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using PlayerTrial;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконная проверка рамки «Кнопки снизу» для экранов задачи T110y3a
    /// (specs/player/trial-layout-gesture.md, «Считалка», S141, S144, S147, S149-S151,
    /// контракт «Безоконная проверка раскладки»): «Записи» (вкладки класса в полосе, ряд
    /// карточек по StripMath.Row(5, W, H, paged) в поле содержания, листание у края),
    /// «История» и «Что потренировать» (полоса свёрнута, страницы по пять, кольца индикатора
    /// на высоте ряда), «Мерки» (таблица в поле содержания), обучение (наставник и текст
    /// шага в поле содержания, «Пропустить» и «Нажмите жестом» в полосе), предложение показа
    /// и «Показ закончен» (вопрос/карточка в поле содержания, полоса из двух). Стиль — как
    /// у LayoutBandTests: экран строится в корне 1320 на 780 в потоке STA без окна
    /// (StaRunner), цели собираются по правилу окна, зоны полосы и ряда — по BuildStrip.
    /// Вспомогательные методы продублированы в классе: общих помощников между файлами
    /// тестов задача не заводит.
    /// </summary>
    public class LayoutBandRecordsTests
    {
        /// <summary>Размеры окна тестов (окно по умолчанию 1320 на 780, «Считалка»).</summary>
        private const double RootWidth = 1320.0;
        private const double RootHeight = 780.0;

        /// <summary>Ширина узкого окна (площадь 1,65 к 1, «Считалка»): 1287 на 780.</summary>
        private const double NarrowRootWidth = 1287.0;

        /// <summary>Узкий корень проверки колонки текста обучения (T110y3e): 990 на 600.</summary>
        private const double TutorialNarrowRootWidth = 990.0;
        private const double TutorialNarrowRootHeight = 600.0;

        /// <summary>Допуск сравнений: 1 пиксель (бриф T110y1).</summary>
        private const double Px = 1.0;

        private sealed class BandLayout
        {
            public PreGameChrome Chrome = null!;
            public double Width;
            public double Height;

            /// <summary>Границы целей полосы (Tag «band-target» ниже 0,7 высоты нет —
            /// полоса снизу) в порядке сбора.</summary>
            public List<Zone> BandBounds = new List<Zone>();

            /// <summary>Границы целей ряда содержания (Tag «band-target» выше 0,7 высоты).</summary>
            public List<Zone> RowBounds = new List<Zone>();

            /// <summary>Fits по зонам полосы (BuildStrip).</summary>
            public bool StripFits;

            /// <summary>Fits по зонам ряда (BuildStrip).</summary>
            public bool RowFits;

            /// <summary>Прямоугольники видимых плашек шапки (T110y1b).</summary>
            public List<Rect> HeaderPlateRects = new List<Rect>();

            /// <summary>Прямоугольник поля содержания в координатах площади.</summary>
            public Rect ContentRect;

            /// <summary>Прямоугольники видимых колец индикатора листания (T110y1b).</summary>
            public List<Rect> RingRects = new List<Rect>();

            /// <summary>Число детей поля содержания (снято внутри STA: дерево чужого потока).</summary>
            public int ContentChildCount;

            /// <summary>Есть ли Border-карточка в поле содержания (снято внутри STA).</summary>
            public bool HasContentBorder;

            /// <summary>Левый край панели наставника в координатах площади (снят внутри
            /// STA); null — панель не видна (T110y3g).</summary>
            public double? MentorLeft;

            /// <summary>Правый край панели наставника в координатах площади (T110y3e).</summary>
            public double? MentorRight;

            /// <summary>Прямоугольники заголовка, пояснения и точек шагов обучения
            /// в координатах площади (сняты внутри STA; T110y3e).</summary>
            public Rect? TutorialTitleRect;
            public Rect? TutorialCaptionRect;
            public Rect? TutorialDotsRect;

            /// <summary>Прямоугольник подписи оставшихся шагов обучения в координатах
            /// площади (снят внутри STA; S157, T157).</summary>
            public Rect? TutorialStepsLeftRect;

            /// <summary>Текст подписи оставшихся шагов (снят внутри STA; S157, T157).</summary>
            public string TutorialStepsLeftText = string.Empty;

            /// <summary>Заливка точек по индексу (снята внутри STA; S157, T157):
            /// true — точка пройденная (залита).</summary>
            public List<bool> TutorialDotsFilled = new List<bool>();
        }

        // ------------------------------------------------------------------
        // 1. «Записи»: вкладки класса в полосе, ряд карточек по StripMath.Row.
        // ------------------------------------------------------------------

        /// <summary>«Записи» LO (S144, T110y3a): полоса — три вкладки («Базовые 6»,
        /// «Продвинутые N», «Полные N»), ряд карточек в поле содержания — верх 0,295 H,
        /// высота 0,308 H, пять карточек шириной 209,4 (страница с листанием), Fits ряда
        /// по BuildStrip, отступ ряда от плашек шапки и полосы не меньше 0,10 H.</summary>
        [Fact]
        public void RecordsScreen_TabsInBand_CardsRow_ByStripMath()
        {
            var layout = BuildScreen(RootWidth, chrome => RecordsInto(chrome));

            Assert.True(layout.Chrome.IsBandFrame, "«Записи» в новой рамке");
            Assert.Equal(3, layout.BandBounds.Count); // «Базовые 6», «Продвинутые», «Полные»
            Assert.Equal(5, layout.RowBounds.Count); // страница 1 — пять карточек
            var slots = StripMath.Row(5, layout.Width, layout.Height, paged: true);
            for (var i = 0; i < layout.RowBounds.Count; i++)
            {
                var bound = layout.RowBounds[i];
                Assert.True(Math.Abs(bound.X - slots[i].X) <= Px,
                    "карточка " + i + ": X " + bound.X.ToString("0.00", CultureInfo.InvariantCulture)
                    + ", ожидался слот ряда " + slots[i].X.ToString("0.00", CultureInfo.InvariantCulture));
                Assert.True(Math.Abs(bound.Width - 209.4) <= Px,
                    "карточка " + i + ": ширина " + bound.Width.ToString("0.00", CultureInfo.InvariantCulture)
                    + ", ожидалось 209,4 (поле ряда с листанием 0,113 H)");
                Assert.True(Math.Abs(bound.Y - StripMath.RowTopFrac * layout.Height) <= Px,
                    "карточка " + i + ": верх " + bound.Y.ToString("0.00", CultureInfo.InvariantCulture)
                    + ", ожидался 0,295 H");
                Assert.True(Math.Abs(bound.Height - StripMath.RowHeightFrac * layout.Height) <= Px,
                    "карточка " + i + ": высота " + bound.Height.ToString("0.00", CultureInfo.InvariantCulture)
                    + ", ожидалась 0,308 H");
            }

            Assert.True(layout.RowFits, "ряд карточек «Записей» не проходит Fits по BuildStrip");
            Assert.True(layout.StripFits, "полоса вкладок «Записей» не проходит Fits по BuildStrip");

            // отступ ряда от зон шапки и полосы не меньше 0,10 H (S141, бриф T110y3a)
            var minGap = GestureTargetsMath.GapFrac * layout.Height;
            var rowTop = layout.RowBounds.Min(b => b.Y);
            var rowBottom = layout.RowBounds.Max(b => b.Bottom);
            foreach (var plate in layout.HeaderPlateRects)
            {
                Assert.True(rowTop - plate.Bottom >= minGap - Px,
                    "ряд карточек ближе 0,10 H к плашке шапки: зазор "
                    + (rowTop - plate.Bottom).ToString("0.0", CultureInfo.InvariantCulture));
            }

            Assert.True(StripMath.BandTopFrac * layout.Height - rowBottom >= minGap - Px,
                "ряд карточек ближе 0,10 H к полосе: зазор "
                + (StripMath.BandTopFrac * layout.Height - rowBottom).ToString("0.0", CultureInfo.InvariantCulture));
        }

        /// <summary>Листание «Записей» (S144, S149, T110y3a): страница 2 — оставшаяся одна
        /// карточка (шесть базовых по пять на страницу), «‹» и «›» индикатора по краям;
        /// смена вкладки ведёт первую страницу; кольца индикатора — по центру вертикали
        /// ряда карточек в боковых полях 0,113 H.</summary>
        [Fact]
        public void RecordsScreen_TurnPage_SecondPage_TabResets()
        {
            var layout = BuildScreen(RootWidth, chrome =>
            {
                RecordsInto(chrome);
                chrome.TurnPage(1); // листание у края (S149)
            });

            Assert.Equal(1, layout.Chrome.RecordsPage);
            Assert.Equal(2, layout.Chrome.RecordsPageCount);
            Assert.Single(layout.RowBounds); // 6 карточек базовых: страница 2 — одна
            Assert.True(layout.Chrome.PageIndicatorVisible, "индикатор листания не показан на странице 2");

            // кольца на высоте ряда: на странице 2 видно только кольцо «‹»
            Assert.Single(layout.RingRects);
            var ring = layout.RingRects[0];
            var rowCenterY = (StripMath.RowTopFrac + StripMath.RowHeightFrac / 2.0) * layout.Height;
            Assert.True(Math.Abs((ring.Top + ring.Bottom) / 2.0 - rowCenterY) <= Px,
                "кольцо индикатора не по центру ряда: центр "
                + ((ring.Top + ring.Bottom) / 2.0).ToString("0.00", CultureInfo.InvariantCulture)
                + ", ожидался " + rowCenterY.ToString("0.00", CultureInfo.InvariantCulture));
            var margin = 0.113 * layout.Height;
            Assert.True(Math.Abs((ring.Left + ring.Right) / 2.0 - (layout.Width - margin / 2.0)) <= Px
                    || Math.Abs((ring.Left + ring.Right) / 2.0 - margin / 2.0) <= Px,
                "кольцо индикатора не в боковом поле ряда");

            // вкладка сбрасывает на первую страницу (S144)
            var first = BuildScreen(RootWidth, chrome =>
            {
                RecordsInto(chrome);
                chrome.TurnPage(1);
                chrome.SetClass(true); // «Продвинутые»
            });
            Assert.Equal(0, first.Chrome.RecordsPage);
            Assert.Equal(5, first.RowBounds.Count);
        }

        /// <summary>«Записи» на узкой площади 1287 на 780 (1,65 к 1): ряд карточек и полоса
        /// вкладок проходят Fits по BuildStrip.</summary>
        [Fact]
        public void RecordsScreen_NarrowRoot_Fits()
        {
            var layout = BuildScreen(NarrowRootWidth, chrome => RecordsInto(chrome));

            Assert.True(layout.Chrome.IsBandFrame, "«Записи» в новой рамке");
            Assert.True(layout.StripFits, "полоса вкладок на площади 1,65 к 1 не проходит Fits");
            Assert.True(layout.RowFits, "ряд карточек на площади 1,65 к 1 не проходит Fits");
        }

        // ------------------------------------------------------------------
        // 2. «История» и «Что потренировать»: полоса свёрнута, страницы по пять.
        // ------------------------------------------------------------------

        /// <summary>«История» (S147, T110y3a): полосы нет (поле содержания растянуто, верх
        /// 0), пять карточек страницы по StripMath.Row(5, W, H, paged), кольца индикатора —
        /// по центру вертикали ряда.</summary>
        [Fact]
        public void HistoryScreen_BandCollapsed_RowByFive_IndicatorAtRow()
        {
            var layout = BuildScreen(RootWidth, chrome => DemoHistoryInto(chrome));

            Assert.True(layout.Chrome.IsBandFrame, "«История» в новой рамке");
            Assert.Equal(0, layout.Chrome.BandCount); // полоса свёрнута (T110y3a)
            Assert.Equal(5, layout.RowBounds.Count);
            var slots = StripMath.Row(5, layout.Width, layout.Height, paged: true);
            for (var i = 0; i < layout.RowBounds.Count; i++)
            {
                Assert.True(Math.Abs(layout.RowBounds[i].X - slots[i].X) <= Px,
                    "карточка истории " + i + ": X не из StripMath.Row(5, paged)");
            }

            // поле растянуто: верх поля содержания — 0 (полосы нет)
            Assert.True(Math.Abs(layout.ContentRect.Top) <= Px,
                "поле содержания не растянуто: верх " + layout.ContentRect.Top.ToString("0.00", CultureInfo.InvariantCulture));
            Assert.True(layout.Chrome.PageIndicatorVisible, "индикатор листания не показан");
            Assert.True(layout.RowFits, "ряд «Истории» не проходит Fits по BuildStrip");
            Assert.Single(layout.RingRects); // страница 1: кольцо «›»
            var ring = layout.RingRects[0];
            var rowCenterY = (StripMath.RowTopFrac + StripMath.RowHeightFrac / 2.0) * layout.Height;
            Assert.True(Math.Abs((ring.Top + ring.Bottom) / 2.0 - rowCenterY) <= Px,
                "кольцо «Истории» не по центру ряда карточек");
        }

        /// <summary>Листание «Истории» (S147, T110y3a): страница 2 несёт следующие пять
        /// попыток, возврат — на первую со свежими сверху (S5).</summary>
        [Fact]
        public void HistoryScreen_TurnPage_SecondPage_AndBack()
        {
            var page2 = BuildScreen(RootWidth, chrome =>
            {
                DemoHistoryInto(chrome);
                chrome.TurnPage(1);
            });

            Assert.Equal(1, page2.Chrome.HistoryPage);
            Assert.Equal(5, page2.Chrome.HistoryRowTexts.Count);
            var page1 = BuildScreen(RootWidth, chrome =>
            {
                DemoHistoryInto(chrome);
                chrome.TurnPage(1);
                chrome.TurnPage(-1);
            });
            Assert.Equal(0, page1.Chrome.HistoryPage);
            Assert.Equal(5, page1.Chrome.HistoryRowTexts.Count);
            // новые сверху (S5): первая строка первой страницы — самая свежая попытка
            Assert.True(page1.Chrome.HistoryRowTexts[0].IndexOf("Локинг · базовая связка 5", StringComparison.Ordinal) >= 0,
                "первая строка истории не самая свежая: " + page1.Chrome.HistoryRowTexts[0]);
        }

        /// <summary>«Что потренировать» (S147, T110y3a): полоса свёрнута, страница 1 — пять
        /// карточек из десяти, индикатор листания показан.</summary>
        [Fact]
        public void NextUpScreen_BandCollapsed_RowByFive()
        {
            var layout = BuildScreen(RootWidth, chrome => ManyRecommendationsInto(chrome));

            Assert.True(layout.Chrome.IsBandFrame, "«Что потренировать» в новой рамке");
            Assert.Equal(0, layout.Chrome.BandCount);
            Assert.Equal(5, layout.RowBounds.Count);
            Assert.True(layout.Chrome.PageIndicatorVisible, "индикатор листания не показан");
            Assert.True(layout.RowFits, "ряд «Что потренировать» не проходит Fits по BuildStrip");
        }

        // ------------------------------------------------------------------
        // 3. «Мерки», обучение, экраны показа.
        // ------------------------------------------------------------------

        /// <summary>«Мерки» (S147, T110y3a): полосы нет, таблица мерок в поле содержания,
        /// целей жеста только две плашки шапки.</summary>
        [Fact]
        public void MeasuresScreen_TableInContent_NoBand()
        {
            var layout = BuildScreen(RootWidth, chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.Profile);
                chrome.Show(PreGameScreen.Measures);
            });

            Assert.True(layout.Chrome.IsBandFrame, "«Мерки» в новой рамке");
            Assert.Equal(0, layout.Chrome.BandCount);
            Assert.Empty(layout.BandBounds);
            Assert.Empty(layout.RowBounds);
            Assert.True(layout.ContentChildCount > 0,
                "таблица мерок не в поле содержания");
        }

        /// <summary>Обучение (раскладка «Обучение», T110y3a; S157, T157): полоса —
        /// «Пропустить», на шагах «да» (кивок, вторая рука, нога, удержание) ещё
        /// «Нажмите жестом»; наставник и колонка текста шага в поле содержания.</summary>
        [Fact]
        public void TutorialScreen_BandButtons_ToggledByStep()
        {
            var point = BuildScreen(RootWidth, chrome => TutorialInto(chrome, TutorialStep.Point));
            Assert.True(point.Chrome.IsBandFrame, "обучение в новой рамке");
            Assert.Single(point.BandBounds); // одна кнопка «Пропустить»
            Assert.Empty(point.RowBounds);
            Assert.True(point.ContentChildCount >= 2,
                "наставник и текст шага не в поле содержания");
            Assert.True(point.StripFits, "полоса обучения не проходит Fits по BuildStrip");

            foreach (var yesStep in new[] { TutorialStep.Nod, TutorialStep.SideArm, TutorialStep.Foot, TutorialStep.Hold })
            {
                var yes = BuildScreen(RootWidth, chrome => TutorialInto(chrome, yesStep));
                Assert.Equal(2, yes.BandBounds.Count); // «Пропустить» и «Нажмите жестом»
                var yesTitles = yes.Chrome.BandTitles;
                Assert.True(yesTitles.Count == 2 && yesTitles[0] == "Пропустить"
                        && yesTitles[1] == "Нажмите жестом",
                    "полоса шага " + yesStep + " не «Пропустить» + «Нажмите жестом»: " + string.Join(", ", yesTitles));
            }
        }

        /// <summary>Точки и подпись оставшихся шагов по плану (S157, T157): число точек равно
        /// числу шагов плана, текущая подсвечена, пройденные залиты, будущие с обводкой;
        /// подпись «Осталось шагов: N» сходится с планом. Самый длинный план (все способы —
        /// семь шагов) и самый короткий (Point и Stop) — точки и подпись правее панели
        /// наставника и левее правого края площади, корни 1320 на 780 и 990 на 600.</summary>
        [Fact]
        public void TutorialScreen_DotsAndStepsLeft_FollowPlan_LongestAndShortest()
        {
            var fullPlan = new[]
            {
                TutorialStep.Point, TutorialStep.Nod, TutorialStep.SideArm, TutorialStep.Foot,
                TutorialStep.Hold, TutorialStep.Shake, TutorialStep.Stop,
            };
            var shortPlan = new[] { TutorialStep.Point, TutorialStep.Stop };
            foreach (var (width, height) in new[]
                     {
                         (RootWidth, RootHeight),
                         (TutorialNarrowRootWidth, TutorialNarrowRootHeight),
                     })
            {
                foreach (var (plan, step, stepIndex, left) in new[]
                         {
                             (fullPlan, TutorialStep.SideArm, 2, 4), // самый длинный план: после SideArm — 4 шага
                             (shortPlan, TutorialStep.Point, 0, 1), // самый короткий: после Point — Stop
                         })
                {
                    var layout = BuildScreen(width, height, chrome =>
                    {
                        chrome.ShowTutorialPlan(plan);
                        TutorialInto(chrome, step);
                    });
                    var place = "шаг " + step + ", корень " + width.ToString("0", CultureInfo.InvariantCulture)
                        + "x" + height.ToString("0", CultureInfo.InvariantCulture) + ": ";
                    Assert.True(layout.Chrome.IsBandFrame, place + "обучение не в новой рамке");
                    Assert.Equal(plan.Length, layout.TutorialDotsFilled.Count); // точек — по плану
                    Assert.Equal("Осталось шагов: " + left.ToString(CultureInfo.InvariantCulture),
                        layout.TutorialStepsLeftText); // подпись сходится с планом

                    // пройденные залиты, текущая и будущие — без заливки
                    for (var i = 0; i < layout.TutorialDotsFilled.Count; i++)
                    {
                        Assert.True((i < stepIndex) == layout.TutorialDotsFilled[i],
                            place + "точка " + i.ToString(CultureInfo.InvariantCulture) + ": заливка не по позиции шага");
                    }

                    // точки и подпись в границах: правее панели наставника, левее правого края площади
                    Assert.True(layout.TutorialDotsRect.HasValue && layout.TutorialStepsLeftRect.HasValue,
                        place + "точки или подпись оставшихся шагов не найдены");
                    var mentorRight = layout.MentorRight!.Value;
                    var dots = layout.TutorialDotsRect!.Value;
                    var label = layout.TutorialStepsLeftRect.Value;
                    Assert.True(dots.Left >= mentorRight - Px, place + "точки левее панели наставника");
                    Assert.True(dots.Right <= width + Px, place + "точки дальше правого края площади");
                    Assert.True(label.Left >= mentorRight - Px, place + "подпись шагов левее панели наставника");
                    Assert.True(label.Right <= width + Px, place + "подпись шагов дальше правого края площади");
                    Assert.True(label.Top >= dots.Bottom - Px, place + "подпись выше точек");
                }
            }
        }

        /// <summary>Панель наставника обучения (T110y3g; T110y3i — панель ровно два слота
        /// ряда): левый край панели на левом крае первого слота ряда содержания без листания
        /// StripMath.Row(5, W, H, false), правый — на правом крае второго слота; корни
        /// 1320 на 780 и 990 на 600, допуск 1 пиксель.</summary>
        [Fact]
        public void TutorialScreen_MentorPanel_AlignedWithFirstContentSlot()
        {
            foreach (var (width, height) in new[]
                     {
                         (RootWidth, RootHeight),
                         (TutorialNarrowRootWidth, TutorialNarrowRootHeight),
                     })
            {
                var layout = BuildScreen(width, height, chrome => TutorialInto(chrome, TutorialStep.Point));
                var place = "корень " + width.ToString("0", CultureInfo.InvariantCulture)
                    + "x" + height.ToString("0", CultureInfo.InvariantCulture) + ": ";
                Assert.True(layout.MentorLeft.HasValue && layout.MentorRight.HasValue,
                    place + "панель наставника не видна на обучении");
                var slots = StripMath.Row(5, layout.Width, layout.Height, paged: false);
                Assert.True(Math.Abs(layout.MentorLeft!.Value - slots[0].X) <= Px,
                    place + "левый край панели наставника " + layout.MentorLeft!.Value.ToString(CultureInfo.InvariantCulture)
                    + " не на первом слоте ряда содержания " + slots[0].X.ToString(CultureInfo.InvariantCulture));
                Assert.True(Math.Abs(layout.MentorRight!.Value - slots[1].Right) <= Px,
                    place + "правый край панели наставника " + layout.MentorRight!.Value.ToString(CultureInfo.InvariantCulture)
                    + " не на втором слоте ряда содержания " + slots[1].Right.ToString(CultureInfo.InvariantCulture));
            }
        }

        /// <summary>Колонка текста шага обучения (T110y3e): при первом показе шага —
        /// «Наведение» без перехода на другие шаги и «Кивок» — заголовок стоит не левее
        /// правого края панели наставника (допуск 1 px), пояснение и точки шагов не заходят
        /// на панель по горизонтали, правый край пояснения не дальше правого края площади.
        /// Корни 1320 на 780 и 990 на 600.</summary>
        [Fact]
        public void TutorialScreen_TextColumn_RightOfMentorPanel_AtFirstShow()
        {
            foreach (var (width, height) in new[]
                     {
                         (RootWidth, RootHeight),
                         (TutorialNarrowRootWidth, TutorialNarrowRootHeight),
                     })
            {
                foreach (var step in new[] { TutorialStep.Point, TutorialStep.Nod })
                {
                    var layout = BuildScreen(width, height, chrome => TutorialInto(chrome, step));
                    var place = "шаг " + step + ", корень " + width.ToString("0", CultureInfo.InvariantCulture)
                        + "x" + height.ToString("0", CultureInfo.InvariantCulture) + ": ";
                    Assert.True(layout.Chrome.IsBandFrame, place + "обучение не в новой рамке");
                    Assert.True(layout.MentorRight.HasValue, place + "панель наставника не видна");
                    Assert.True(layout.TutorialTitleRect.HasValue && layout.TutorialCaptionRect.HasValue
                            && layout.TutorialDotsRect.HasValue,
                        place + "колонка текста шага не найдена в поле содержания");
                    var mentorRight = layout.MentorRight!.Value;
                    var title = layout.TutorialTitleRect!.Value;
                    var caption = layout.TutorialCaptionRect!.Value;
                    var dots = layout.TutorialDotsRect!.Value;
                    Assert.True(title.Left >= mentorRight - Px,
                        place + "заголовок левее правого края панели: заголовок от "
                        + title.Left.ToString("0.0", CultureInfo.InvariantCulture) + ", панель до "
                        + mentorRight.ToString("0.0", CultureInfo.InvariantCulture));
                    Assert.True(caption.Left >= mentorRight - Px,
                        place + "пояснение левее правого края панели: пояснение от "
                        + caption.Left.ToString("0.0", CultureInfo.InvariantCulture) + ", панель до "
                        + mentorRight.ToString("0.0", CultureInfo.InvariantCulture));
                    Assert.True(dots.Left >= mentorRight - Px,
                        place + "точки шагов левее правого края панели: точки от "
                        + dots.Left.ToString("0.0", CultureInfo.InvariantCulture) + ", панель до "
                        + mentorRight.ToString("0.0", CultureInfo.InvariantCulture));
                    Assert.True(caption.Right <= width + Px,
                        place + "пояснение дальше правого края площади: до "
                        + caption.Right.ToString("0.0", CultureInfo.InvariantCulture) + " при ширине "
                        + width.ToString("0.0", CultureInfo.InvariantCulture));
                }
            }
        }

        /// <summary>Предложение показа (S106, T110y3a): вопрос в поле содержания по центру,
        /// полоса из двух — «Посмотреть» (подсвечена, первая) и «Сразу танцевать».</summary>
        [Fact]
        public void PreviewOfferScreen_TwoBandButtons_QuestionInContent()
        {
            var layout = BuildScreen(RootWidth, chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.PreviewOffer);
            });

            Assert.True(layout.Chrome.IsBandFrame, "предложение показа в новой рамке");
            Assert.Equal(2, layout.BandBounds.Count);
            Assert.Empty(layout.RowBounds);
            var slots = StripMath.Slots(2, layout.Width, layout.Height, false);
            for (var i = 0; i < layout.BandBounds.Count; i++)
            {
                Assert.True(Math.Abs(layout.BandBounds[i].X - slots[i].X) <= Px,
                    "кнопка предложения " + i + ": X не из StripMath.Slots(2)");
                Assert.True(Math.Abs(layout.BandBounds[i].Y - StripMath.BandTopFrac * layout.Height) <= Px,
                    "кнопка предложения " + i + ": верх не 0,774 H");
            }

            Assert.True(layout.StripFits, "полоса предложения показа не проходит Fits по BuildStrip");
            Assert.True(layout.ContentChildCount > 0,
                "вопрос не в поле содержания");
        }

        /// <summary>«Показ закончен» (S106, T110y3a): карточка в поле содержания, полоса из
        /// двух — «Танцевать» (первая, подсвечена) и «К трекам».</summary>
        [Fact]
        public void PreviewDoneScreen_TwoBandButtons_CardInContent()
        {
            var layout = BuildScreen(RootWidth, chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.PreviewDone);
            });

            Assert.True(layout.Chrome.IsBandFrame, "«Показ закончен» в новой рамке");
            Assert.Equal(2, layout.BandBounds.Count);
            Assert.True(layout.Chrome.BandTitles[0] == "Танцевать"
                    && layout.Chrome.BandTitles[1] == "К трекам",
                "полоса «Показа закончен» не «Танцевать» + «К трекам»: " + string.Join(", ", layout.Chrome.BandTitles));
            Assert.True(layout.HasContentBorder, "карточка «Показ закончен» не найдена в поле содержания");
            Assert.True(layout.StripFits, "полоса «Показа закончен» не проходит Fits по BuildStrip");
        }

        // ------------------------------------------------------------------
        // 4. Повторный вход: переводимые элементы отвязаны от прежних хозяев.
        // ------------------------------------------------------------------

        /// <summary>Правило перевоза (дефект T110y2, T110y3a): панель наставника, экран мерок
        /// и кнопки полосы переезжают между корнем прежней рамки и полем содержания —
        /// экран → другой экран → тот же экран снова не бросает «элемент уже является
        /// логическим дочерним». Наставник и «Мерки» исходно лежат в корне, поэтому их
        /// первый вход проверяет отсоединение от корня.</summary>
        [Fact]
        public void Reentry_AfterOtherScreen_DoesNotThrow()
        {
            var failures = new List<string>();
            StaRunner.Run(() =>
            {
                try
                {
                    var chrome = new PreGameChrome();
                    var (areaWidth, areaHeight, top) = PlayArea.Layout(RootWidth, RootHeight);
                    var window = new Grid { Width = RootWidth, Height = RootHeight };
                    var area = new Grid();
                    window.Children.Add(area);
                    area.Children.Add(chrome.Root);
                    area.Width = areaWidth;
                    area.Height = areaHeight;
                    area.VerticalAlignment = VerticalAlignment.Top;
                    area.Margin = new Thickness(0, top, 0, 0);
                    RecordsInto(chrome);
                    Arrange(window, RootWidth, RootHeight);
                    foreach (var screen in new[]
                    {
                        PreGameScreen.Records,
                        PreGameScreen.History,
                        PreGameScreen.NextUp,
                        PreGameScreen.Measures,
                        PreGameScreen.Tutorial,
                        PreGameScreen.PreviewOffer,
                        PreGameScreen.PreviewDone,
                    })
                    {
                        chrome.Show(PreGameScreen.Menu); // другой экран рамки
                        chrome.Show(screen); // тот же экран снова
                        Arrange(window, RootWidth, RootHeight);
                        chrome.Show(PreGameScreen.Record); // карточка записи (полоса из шести)
                        chrome.Show(screen); // возврат с экрана вне рамки или карточки
                        Arrange(window, RootWidth, RootHeight);
                    }
                }
                catch (Exception ex)
                {
                    failures.Add(ex.GetType().Name + ": " + ex.Message);
                }
            });
            Assert.True(failures.Count == 0, "повторный вход бросает: " + string.Join("; ", failures));
        }

        // ------------------------------------------------------------------
        // Построение и измерение (как в LayoutBandTests, копии без общих помощников).
        // ------------------------------------------------------------------

        private static BandLayout BuildScreen(double width, Action<PreGameChrome> feed)
        {
            return BuildScreen(width, RootHeight, feed);
        }

        private static BandLayout BuildScreen(double width, double height, Action<PreGameChrome> feed)
        {
            BandLayout? result = null;
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                var (areaWidth, areaHeight, top) = PlayArea.Layout(width, height);
                var window = new Grid { Width = width, Height = height };
                var area = new Grid();
                window.Children.Add(area);
                area.Children.Add(chrome.Root);
                area.Width = areaWidth;
                area.Height = areaHeight;
                area.VerticalAlignment = VerticalAlignment.Top;
                area.Margin = new Thickness(0, top, 0, 0);
                feed(chrome);
                Arrange(window, width, height);
                Arrange(window, width, height);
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

        /// <summary>Цели и зоны: сбор по правилу окна CollectGestureTargets; полоса — цели
        /// Tag «band-target» ниже 0,7 высоты, ряд — выше (карточки ряда — Border с Gesture,
        /// поэтому собираются не только кнопки); зоны по BuildStrip (T110y1). Значения
        /// дерева WPF снимаются внутри STA.</summary>
        private static BandLayout MeasureTargets(PreGameChrome chrome, Grid area, double width, double height)
        {
            var layout = new BandLayout { Chrome = chrome, Width = width, Height = height };
            var band = new List<FrameworkElement>();
            var row = new List<FrameworkElement>();
            foreach (var element in Descendants(chrome.GestureRoot!))
            {
                if ((element.Tag as string) == "band-target" && VisibleToRoot(element, area))
                {
                    var rect = element.TransformToAncestor(area).TransformBounds(new Rect(element.RenderSize));
                    if (rect.Width <= 0 || rect.Height <= 0)
                    {
                        continue;
                    }

                    var bound = new Zone(rect.Left, rect.Top, rect.Width, rect.Height);
                    if (rect.Top < 0.7 * height)
                    {
                        layout.RowBounds.Add(bound); // ряд карточек поля содержания (T110y3a)
                        row.Add(element);
                    }
                    else
                    {
                        layout.BandBounds.Add(bound); // полоса снизу (T110y1)
                        band.Add(element);
                    }
                }
            }

            var bandZones = GestureTargetsMath.BuildStrip(
                band.Select(b => ZoneOf(b, area)).ToList(), width, height);
            var rowZones = GestureTargetsMath.BuildStrip(
                row.Select(b => ZoneOf(b, area)).ToList(), width, height);
            layout.StripFits = GestureTargetsMath.Fits(bandZones, height);
            layout.RowFits = GestureTargetsMath.Fits(rowZones, height);
            foreach (var plate in chrome.HeaderPlates())
            {
                layout.HeaderPlateRects.Add(plate.TransformToAncestor(area)
                    .TransformBounds(new Rect(plate.RenderSize)));
            }

            layout.ContentRect = chrome.ContentPanel.TransformToAncestor(area)
                .TransformBounds(new Rect(chrome.ContentPanel.RenderSize));
            layout.ContentChildCount = chrome.ContentPanel.Children.Count;
            layout.HasContentBorder = chrome.ContentPanel.Children.OfType<Border>().Any();
            foreach (var ring in new[] { chrome.PageRingForwardElement, chrome.PageRingBackwardElement })
            {
                if (ring.Visibility == Visibility.Visible)
                {
                    layout.RingRects.Add(ring.TransformToAncestor(area)
                        .TransformBounds(new Rect(ring.RenderSize)));
                }
            }

            if (chrome.TutorialMentorPanelVisual.Visibility == Visibility.Visible)
            {
                var mentorRect = chrome.TutorialMentorPanelVisual.TransformToAncestor(area)
                    .TransformBounds(new Rect(chrome.TutorialMentorPanelVisual.RenderSize));
                layout.MentorLeft = mentorRect.Left;
                layout.MentorRight = mentorRect.Right;
            }

            if (chrome.TutorialInfoPanelAttached
                    && chrome.TutorialInfoPanelVisual.Visibility == Visibility.Visible)
            {
                layout.TutorialTitleRect = chrome.TutorialTitleVisual.TransformToAncestor(area)
                    .TransformBounds(new Rect(chrome.TutorialTitleVisual.RenderSize));
                layout.TutorialCaptionRect = chrome.TutorialCaptionVisual.TransformToAncestor(area)
                    .TransformBounds(new Rect(chrome.TutorialCaptionVisual.RenderSize));
                var dotRects = chrome.TutorialDotVisuals.Select(d =>
                    d.TransformToAncestor(area).TransformBounds(new Rect(d.RenderSize))).ToList();
                if (dotRects.Count > 0)
                {
                    var dots = dotRects[0];
                    foreach (var dot in dotRects.Skip(1))
                    {
                        dots.Union(dot);
                    }

                    layout.TutorialDotsRect = dots;
                }

                layout.TutorialStepsLeftRect = chrome.TutorialStepsLeftVisual.TransformToAncestor(area)
                    .TransformBounds(new Rect(chrome.TutorialStepsLeftVisual.RenderSize));
                layout.TutorialStepsLeftText = chrome.TutorialStepsLeftText; // чтение внутри STA (сродство потоков)
                layout.TutorialDotsFilled = chrome.TutorialDotVisuals
                    .Select(d => ((System.Windows.Shapes.Ellipse)d).Fill != null).ToList();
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

        /// <summary>Видимость по цепочке предков до корня (замена IsVisible без окна).</summary>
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

        /// <summary>«Записи» LO (S144): каталог игры, выбранный стиль LO, вкладка базовых.</summary>
        private static void RecordsInto(PreGameChrome chrome)
        {
            DemoProfilesInto(chrome);
            var catalog = RecordCatalog.LoadGame(Path.Combine(RecordCatalog.RepoRoot(), "specs", "player"),
                Path.Combine(Path.GetTempPath(), "dancelab-tests-no-data"));
            chrome.SetRecords(catalog, "LO");
            chrome.Show(PreGameScreen.Records);
        }

        /// <summary>«История» с демо-историей 22 попыток (S68, S147): пять страниц по пять.</summary>
        private static void DemoHistoryInto(PreGameChrome chrome)
        {
            DemoProfilesInto(chrome);
            chrome.SetHistory(DemoHistory.Build());
            chrome.Show(PreGameScreen.History);
        }

        /// <summary>«Что потренировать» с десятью вариантами (SetRecommendations, как окно;
        /// правилами ядра столько не даётся — состояние проверяет раскладку полной страницы).</summary>
        private static void ManyRecommendationsInto(PreGameChrome chrome)
        {
            DemoProfilesInto(chrome);
            var catalog = RecordCatalog.LoadGame(Path.Combine(RecordCatalog.RepoRoot(), "specs", "player"),
                Path.Combine(Path.GetTempPath(), "dancelab-tests-no-data"));
            var refs = new List<DanceRef>();
            foreach (var entry in catalog)
            {
                refs.Add(new DanceRef(entry.Seq, entry.GenreCode, entry.GenreName, entry.Advanced,
                    entry.Full, entry.TypeNo, entry.Stats?.DurationSec ?? 0.0,
                    entry.Full ? (entry.Title.Length > 0 ? entry.Title : "Танец " + entry.TypeNo) : entry.GenreName));
            }

            chrome.SetHistory(DemoHistory.Build());
            var picks = new List<Recommendation>();
            for (var i = 0; i < 10; i++)
            {
                picks.Add(new Recommendation(refs[i % refs.Count].Seq,
                    RecommendationReason.Progress, 0.6 + 0.02 * i, 3));
            }

            chrome.SetRecommendations(picks, refs);
            chrome.SetAdvice("Совет по правилам: станцуйте первый вариант", null);
            chrome.Show(PreGameScreen.NextUp);
        }

        /// <summary>Экран обучения на заданном шаге (как окно ShowTutorialStep, T109ze):
        /// на «Остановке танца» наставник в позе остановки.</summary>
        private static void TutorialInto(PreGameChrome chrome, TutorialStep step)
        {
            DemoProfilesInto(chrome);
            chrome.Show(PreGameScreen.Tutorial);
            var shift = GestureLeader.HeadShift(step, 0.3);
            var leader = step == TutorialStep.Stop
                ? StopPoseDemo.Pose()
                : GestureLeader.PoseAt(step, 0.3);
            chrome.ShowTutorial(step, leader, null, shift.XM, shift.YM, 0.3);
        }

        /// <summary>Демо-профили (как в LayoutFitsTests): «Демо» есть, текущего нет.</summary>
        private static void DemoProfilesInto(PreGameChrome chrome)
        {
            chrome.SetProfiles(DemoProfiles.Build(withDemo: true, demoCurrent: false));
        }
    }
}
