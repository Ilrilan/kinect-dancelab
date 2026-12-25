using System;
using System.Collections.Generic;
using System.Windows.Controls;
using System.Windows.Threading;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class AttemptPlaybackTests
    {
        /// <summary>Факт 2: ядро меню паузы — подсказка с текстом владельца и меню; закрытие без
        /// подсказки. Признак «меню открыто» выводится из шага автомата (C1c-1): открытие — шаг
        /// PauseMenu (строка Pause ставит его до действия), закрытие — шаг Playing (строка Resume).</summary>
        [Fact]
        public void SetPauseMenuCore_HintAndView_FlagFromStep() => Run((playback, view, owner, state, carrier, flow, flags) =>
        {
            flow.Step = PlaySteps.PauseMenu; // шаг ставит автомат до действия
            playback.SetPauseMenuCore(true);
            Assert.True(flags.PauseMenuOpen);
            Assert.Equal(new[] { "SetPauseMenuHint " + owner.MenuHintText, "SetPauseMenu True" }, view.Calls);
            view.Calls.Clear();
            flow.Step = PlaySteps.Playing; // строка Resume ведёт в Playing до действия: меню закрыто
            playback.SetPauseMenuCore(false);
            Assert.False(flags.PauseMenuOpen);
            Assert.Equal(new[] { "SetPauseMenu False" }, view.Calls); // закрытие подсказку не ставит
        });

        /// <summary>Факт 3 (B7d): вход меню паузы шага не пишет — ни по полям;
        /// признак меню выводится из шага автомата (C1c-1): тест ставит шаг, как автомат до действия.</summary>
        [Fact]
        public void SetPauseMenu_DoesNotWriteStep() => Run((playback, view, owner, state, carrier, flow, flags) =>
        {
            playback.SetPauseMenu(true);
            flow.Step = PlaySteps.PauseMenu; // шаг ставит автомат строкой Pause до действия
            Assert.True(flags.PauseMenuOpen);
            playback.SetPauseMenu(false);
            flow.Step = PlaySteps.Playing; // строка Resume ведёт в Playing до действия
            Assert.False(flags.PauseMenuOpen);
            Assert.Empty(owner.Calls);
        });

    }
}
