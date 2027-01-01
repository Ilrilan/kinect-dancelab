
using System;
using System.Collections.Generic;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class SceneSetupFeatureTests
    {
        /// <summary>Имя места круга: лево, право, центр (T110af3b).</summary>
        [Fact]
        public void SceneSetupPlaceName_MapsPlaces()
        {
            Assert.Equal("лево", feature.SceneSetupPlaceName(SceneSetupPlace.Left));
            Assert.Equal("право", feature.SceneSetupPlaceName(SceneSetupPlace.Right));
            Assert.Equal("центр", feature.SceneSetupPlaceName(SceneSetupPlace.Center));
        }

        /// <summary>Зона места на шаге места: лево и право — от сдвига, центр — с гистерезисом (S128, T110af3b).</summary>
        [Fact]
        public void SceneSetupZoneEnter_UsesShiftAndHysteresis()
        {
            host.SceneSetupPlace = SceneSetupPlace.Left;
            Assert.True(feature.SceneSetupZoneEnter(0.40));
            Assert.False(feature.SceneSetupZoneEnter(0.39));
            host.SceneSetupPlace = SceneSetupPlace.Right;
            Assert.True(feature.SceneSetupZoneEnter(-0.40));
            Assert.False(feature.SceneSetupZoneEnter(-0.39));
            host.SceneSetupPlace = SceneSetupPlace.Center;
            Assert.True(feature.SceneSetupZoneEnter(0.30)); // сдвиг минус гистерезис
            Assert.False(feature.SceneSetupZoneEnter(0.31));
        }

        /// <summary>Зона приёма показов шире зоны входа на гистерезис (S128, T110af3b).</summary>
        [Fact]
        public void SceneSetupZoneAccept_WiderThanEnter()
        {
            host.SceneSetupPlace = SceneSetupPlace.Left;
            Assert.True(feature.SceneSetupZoneAccept(0.301));
            Assert.False(feature.SceneSetupZoneAccept(0.299));
            host.SceneSetupPlace = SceneSetupPlace.Right;
            Assert.True(feature.SceneSetupZoneAccept(-0.301));
            Assert.False(feature.SceneSetupZoneAccept(-0.299));
            host.SceneSetupPlace = SceneSetupPlace.Center;
            Assert.True(feature.SceneSetupZoneAccept(0.40));
            Assert.False(feature.SceneSetupZoneAccept(0.41));
        }

        /// <summary>Сколько осталось до зоны: нет человека — вся дистанция места (S128, T110af3b).</summary>
        [Fact]
        public void SceneSetupPlaceRemainingM_NullMeansFullDistance()
        {
            host.SceneSetupPlace = SceneSetupPlace.Left;
            Assert.Equal(0.40, feature.SceneSetupPlaceRemainingM(null), 9);
            Assert.Equal(0.30, feature.SceneSetupPlaceRemainingM(0.10), 9);
            host.SceneSetupPlace = SceneSetupPlace.Center;
            Assert.Equal(0.30, feature.SceneSetupPlaceRemainingM(null), 9); // сдвиг минус гистерезис
            Assert.Equal(0.0, feature.SceneSetupPlaceRemainingM(0.10), 9); // 0,10 внутри зоны центра — осталось 0
            Assert.Equal(0.20, feature.SceneSetupPlaceRemainingM(0.50), 9); // 0,50 снаружи: 0,50 − 0,30
        }

        /// <summary>«Осталось N см» округляется вверх до пяти сантиметров (S128, T110af3b).</summary>
        [Fact]
        public void SceneSetupPlaceRemainingText_RoundsUpToFiveCm()
        {
            Assert.Equal("Осталось 15 см", feature.SceneSetupPlaceRemainingText(0.123));
            Assert.Equal("Осталось 30 см", feature.SceneSetupPlaceRemainingText(0.30));
        }

        /// <summary>Демо-сдвиг в зону места: 0,60 м в стороны, центр без сдвига (S128, T110af3c).</summary>
        [Fact]
        public void SceneSetupDemoShiftM_TwentyCmPastZone()
        {
            Assert.Equal(0.60, SceneSetupDriver.DemoShiftM(SceneSetupPlace.Left), 9);
            Assert.Equal(-0.60, SceneSetupDriver.DemoShiftM(SceneSetupPlace.Right), 9);
            Assert.Equal(0.0, SceneSetupDriver.DemoShiftM(SceneSetupPlace.Center), 9);
        }
        /// <summary>Шаг места: подсказка «Осталось 40 см» без живого сенсора, строка круга с местом (S128, T110af3a).</summary>
        [Fact]
        public void BeginSceneSetupPlace_ShowsPlaceHintAndPassLine()
        {
            host.SceneSetupActive = true;
            host.SceneSetupRound = 1;

            feature.BeginSceneSetupPlace(SceneSetupPlace.Left, SceneSetupFlowSteps.PlaceTo()); // T112s-b12-b: цель из To строки SceneSolvedPlace

            Assert.Equal(SceneSetupPlace.Left, host.SceneSetupPlace);
            Assert.Equal(SceneSetupStage.Place, host.SceneSetupStage);
            Assert.Equal(new[] { SceneSetupStep.Place }, view.SceneSetupStepCalls);
            Assert.Equal(new[] { "Круг 1 из 2 · лево" }, view.SceneSetupPassLineCalls);
            Assert.Equal(new[] { (host.SceneSetupPlaceTitleLeft, "Осталось 40 см") }, view.SceneSetupPlaceHintCalls);
            Assert.Equal(new[] { string.Empty }, view.SceneSetupStatusCalls);
        }
    }
}
