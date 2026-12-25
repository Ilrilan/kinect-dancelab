// T111f5b-SceneCheck: безоконная проверка фичи «быстрая проверка сцены» (specs/player/trial-architecture.md,
// раздел «Фичи», «Шаблон выноса фичи», шаг 6): фича с подставными поверхностями — записывающие
// заглушки ISceneCheckView и ISceneCheckHost; после вызова метода фичи заглушки записали ожидаемые
// вызовы вида и окна с ожидаемыми аргументами, состояние (поля области живут в фиче) изменилось
// как в сегодняшнем коде. Методы, работающие с медиа, устройствами и таймерами (StepSceneCheck —
// трекер руки, часы и звук приёма; SaveScene с непустым путём — запись файла через SceneStore),
// без окна не проверяются. Фича создаётся и вызывается в одном STA-потоке StaRunner (владение WPF),
// окно не создаётся.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using DanceLab.Capture;
using DanceLab.Core.Flow;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Фича «быстрая проверка сцены» без окна (T111f5b): предложение без экрана, старт,
    /// пропуск, итог проверки, «Сохранить» на параметрах сцены и калибровка сцены из ритуала;
    /// состояние — в фиче.</summary>
    public partial class SceneCheckFeatureTests
    {
        /// <summary>Факт 1: без сенсорной сессии проверка и предложение не открываются (S114).</summary>
        [Fact]
        public void OpenSceneCheckAfterLogin_NoSession_DoesNothing()
        {
            Run((feature, view, host) =>
            {
                host.SessionValue = null;
                feature.OpenSceneCheckAfterLogin();
                Assert.Empty(view.Calls);
                Assert.Equal(0, host.SceneWrites);
                Assert.False(feature.sceneCheckActive);
            });
        }

        /// <summary>Факт 2: экрана сцены нет — предложение «Настроить сцену»/«Позже» вместо меню (S114, T110b).</summary>
        [Fact]
        public void OpenSceneCheckAfterLogin_NoScreen_SuggestsSetup()
        {
            Run((feature, view, host) =>
            {
                host.SessionValue = MakeSession();
                host.SceneValue = SceneSettings.Empty; // Screen == null
                feature.OpenSceneCheckAfterLogin();
                Assert.Equal(new[] { "Show SceneCheck", "SetSceneCheckNoScreen True" }, view.Calls);
                Assert.False(feature.sceneCheckActive);
            });
        }

        /// <summary>Факт 3: экран записан — старт проверки: сброс состояния, показ экрана и первой
        /// точки (S114, T109s); вызовы идут и через UpdateSceneCheckUi.</summary>
        [Fact]
        public void OpenSceneCheckAfterLogin_WithScreen_StartsCheck()
        {
            Run((feature, view, host) =>
            {
                host.SessionValue = MakeSession();
                host.SceneValue = SceneCheckFeature.DemoSceneParams(); // экран записан
                feature.OpenSceneCheckAfterLogin();
                Assert.Equal(new[]
                {
                    "SetSceneCheckNoScreen False",
                    "SetSceneCheckOverTolerance False",
                    "SetSceneCheckHold 0",
                    "Show SceneCheck",
                    "SetSceneCheckPoint 0.25 0.75", // первая точка SceneCheckPoints
                    "SetSceneCheck 1 3 ",
                }, view.Calls);
                Assert.True(feature.sceneCheckActive);
                Assert.Equal(0, feature.sceneCheckIndex);
            });
        }

        /// <summary>Факт 4: «Позже» на проверке — сброс и главное меню (S114, T109s).</summary>
        [Fact]
        public void SkipSceneCheck_OnCheckScreen_ClearsAndShowsMenu()
        {
            Run((feature, view, host) =>
            {
                feature.sceneCheckActive = true;
                view.CurrentScreenValue = PreGameScreen.SceneCheck;
                feature.SkipSceneCheck();
                Assert.False(feature.sceneCheckActive);
                Assert.Equal(new[] { "SetSceneCheckOverTolerance False", "Show Menu" }, view.Calls);
            });
        }

        /// <summary>Факт 5: «Позже» вне экрана проверки — сброс без показа меню.</summary>
        [Fact]
        public void SkipSceneCheck_OnOtherScreen_DoesNotShow()
        {
            Run((feature, view, host) =>
            {
                feature.sceneCheckActive = true;
                view.CurrentScreenValue = PreGameScreen.Menu;
                feature.SkipSceneCheck();
                Assert.False(feature.sceneCheckActive);
                Assert.Equal(new[] { "SetSceneCheckOverTolerance False" }, view.Calls);
            });
        }
    }
}
