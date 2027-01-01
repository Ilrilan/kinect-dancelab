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
using DanceLab.Player;
using DanceLab.Core.Flow;
using Xunit;
using static DanceLab.View.Tests.LayoutBandRecordsHelpers;

namespace DanceLab.View.Tests
{
    /// <summary>Группа «Мерки» и обучение файла LayoutBandRecordsTests (T111f8u7).</summary>
    public partial class LayoutBandRecordsTests
    {
        /// <summary>Узкий корень проверки колонки текста обучения (T110y3e): 990 на 600.</summary>
        private const double TutorialNarrowRootWidth = 990.0;
        private const double TutorialNarrowRootHeight = 600.0;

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
            var point = BuildScreen(RootWidth, chrome => TutorialIntoMentorPose(chrome, TutorialStep.Point));
            Assert.True(point.Chrome.IsBandFrame, "обучение в новой рамке");
            Assert.Single(point.BandBounds); // одна кнопка «Пропустить»
            Assert.Empty(point.RowBounds);
            Assert.True(point.ContentChildCount >= 2,
                "наставник и текст шага не в поле содержания");
            Assert.True(point.StripFits, "полоса обучения не проходит Fits по BuildStrip");

            foreach (var yesStep in new[] { TutorialStep.Nod, TutorialStep.SideArm, TutorialStep.Foot, TutorialStep.Hold })
            {
                var yes = BuildScreen(RootWidth, chrome => TutorialIntoMentorPose(chrome, yesStep));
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
                        TutorialIntoMentorPose(chrome, step);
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
                var layout = BuildScreen(width, height, chrome => TutorialIntoMentorPose(chrome, TutorialStep.Point));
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
                    var layout = BuildScreen(width, height, chrome => TutorialIntoMentorPose(chrome, step));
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
                        place + "точки левее правого края панели: точки от "
                        + dots.Left.ToString("0.0", CultureInfo.InvariantCulture) + ", панель до "
                        + mentorRight.ToString("0.0", CultureInfo.InvariantCulture));
                    Assert.True(caption.Right <= width + Px,
                        place + "пояснение дальше правого края площади: до "
                        + caption.Right.ToString("0.0", CultureInfo.InvariantCulture) + " при ширине "
                        + width.ToString("0.0", CultureInfo.InvariantCulture));
                }
            }
        }

        /// <summary>Экран обучения на заданном шаге с собственной позой наставника (как
        /// окно ShowTutorialStep, T109ze): на «Остановке танца» наставник в позе остановки.
        /// Имя TutorialIntoMentorPose: у общего помощника LayoutFitsCatalogData.TutorialInto
        /// другое тело (SetTutorialSpeaker и LayoutFitsAsserts.ShowTutorialStep), ревью 2
        /// T112z-r6.</summary>
        private static void TutorialIntoMentorPose(PreGameChrome chrome, TutorialStep step)
        {
            DemoProfilesInto(chrome);
            chrome.Show(PreGameScreen.Tutorial);
            var shift = GestureLeader.HeadShift(step, 0.3);
            var leader = step == TutorialStep.Stop
                ? StopPoseDemo.Pose()
                : GestureLeader.PoseAt(step, 0.3);
            chrome.ShowTutorial(step, leader, null, shift.XM, shift.YM, 0.3);
        }
    }
}
