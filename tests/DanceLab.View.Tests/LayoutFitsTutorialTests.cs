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
using DanceLab.Core.Settings;
using PlayerTrial;
using DanceLab.Core.Flow;
using Xunit;
using static DanceLab.View.Tests.LayoutFitsScreen;
using static DanceLab.View.Tests.LayoutFitsTargets;
using static DanceLab.View.Tests.LayoutFitsAsserts;
using static DanceLab.View.Tests.LayoutFitsProfilesData;
using static DanceLab.View.Tests.LayoutFitsCatalogData;
using static DanceLab.View.Tests.LayoutFitsPages;

namespace DanceLab.View.Tests
{
    /// <summary>Обучение (T109ze): четыре шага по правилу сетки.</summary>
    public class LayoutFitsTutorialTests
    {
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
            Assert.Equal(5, layout.TotalCount);
        }

        [Fact]
        public void TutorialScreen_ShakeStep_GridFits()
        {
            var layout = AssertTutorialStepFits(TutorialStep.Shake);
            Assert.Equal(Visibility.Collapsed, layout.TutorialPracticeVisibility);
        }

        /// <summary>Шаг «Остановка танца» (редакция 3, S137, T109ze; выдержка — время
        /// удержания из настроек, T110ae4): счёт времени «Держите N,N секунды» виден,
        /// учебного курсора нет, наставник в позе остановки (кадр StopPoseDemo.Pose(),
        /// как у окна).</summary>
        [Fact]
        public void TutorialScreen_StopStep_GridFits_HoldCounterShown()
        {
            var layout = AssertTutorialStepFits(TutorialStep.Stop);
            Assert.Equal(Visibility.Collapsed, layout.TutorialPracticeVisibility);
            Assert.Equal(Visibility.Visible, layout.TutorialHoldVisibility);
            Assert.Equal("Держите " + TuningSettings.HoldWords(TuningSettings.DefaultHoldSec), layout.TutorialHoldText);
        }
    }
}
