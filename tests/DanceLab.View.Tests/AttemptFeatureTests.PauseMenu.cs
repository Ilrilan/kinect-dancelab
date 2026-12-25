// Группа «PauseMenu» файла AttemptFeatureTests.cs (разборка T111f8u21):
// сценарий исходного файла — см. шапку AttemptFeatureTests.Helpers.cs.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Settings;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{

    public partial class AttemptFeatureTests
    {
        /// <summary>Факт 1: меню паузы (S103) — вид получил свой текст паузы (S148, T110y1b) и команду
        /// открытия; закрытие текст не меняет. Признак «меню открыто» выводится из шага автомата,
        /// который ставит автомат строкой до действия (C1c-1).</summary>
        [Fact]
        public void SetPauseMenu_Open_SetsStateHintAndView()
        {
            Run((feature, view, host) =>
            {
                flow.Step = PlaySteps.PauseMenu; // меню паузы на ступени Play: шаг ставит автомат строкой Pause до действия
                feature.SetPauseMenu(true);
                Assert.True(feature.PauseMenuOpen); // признак выводится из шага автомата (AttemptFlags)
                Assert.Equal(new[] { "SetPauseMenuHint подсказка паузы", "SetPauseMenu True" }, view.Calls);

                view.Calls.Clear();
                flow.Step = PlaySteps.Playing; // строка Resume ведёт в Playing до действия: меню закрыто
                feature.SetPauseMenu(false);
                Assert.False(feature.PauseMenuOpen);
                Assert.Equal(new[] { "SetPauseMenu False" }, view.Calls);
            });
        }

        /// <summary>Факт 2: закрытие экранов ракурсов паузы (S148, T109le) — прямой вызов вида.</summary>
        [Fact]
        public void ClosePauseCameraScreens_ForwardsToView()
        {
            Run((feature, view, _) =>
            {
                feature.ClosePauseCameraScreens();
                Assert.Equal(new[] { "ClosePauseCameraScreens" }, view.Calls);
            });
        }
    }
}
