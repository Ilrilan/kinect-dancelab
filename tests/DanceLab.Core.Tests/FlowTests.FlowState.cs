using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    public partial class FlowTests
    {
        /// <summary>(6) FlowState равен по значениям, фабрики ставят ступень и экран.</summary>
        [Fact]
        public void FlowState_EqualByValues_FactoriesSetStageAndScreen()
        {
            var menu = FlowState.PreGame(PreGameScreen.Menu);
            Assert.Equal(menu, FlowState.PreGame(PreGameScreen.Menu, ""));
            Assert.True(menu == FlowState.PreGame(PreGameScreen.Menu, ""));
            Assert.Equal(Stage.PreGame, menu.Stage);
            Assert.Equal(PreGameScreen.Menu, menu.Screen);
            Assert.Equal("", menu.Step);

            var step = FlowState.PreGame(PreGameScreen.Record, "duo");
            Assert.Equal(Stage.PreGame, step.Stage);
            Assert.Equal(PreGameScreen.Record, step.Screen);
            Assert.Equal("duo", step.Step);

            var play = FlowState.Play("final");
            Assert.Equal(Stage.Play, play.Stage);
            Assert.Equal(default(PreGameScreen), play.Screen);
            Assert.Equal("final", play.Step);

            Assert.NotEqual(menu, play);
            Assert.False(menu == play);
        }

        /// <summary>(11, T111f2b1) FlowState.Name: части через точку, пустые пропускаются —
        /// четыре примера из задачи: PreGame.Styles, PreGame.Login.duo, Play, Play.pause.</summary>
        [Fact]
        public void FlowState_Name_JoinsNonEmptyPartsWithDots()
        {
            Assert.Equal("PreGame.Styles", FlowState.PreGame(PreGameScreen.Styles).Name);
            Assert.Equal("PreGame.Login.duo", FlowState.PreGame(PreGameScreen.Login, "duo").Name);
            Assert.Equal("Play", FlowState.Play("").Name);
            Assert.Equal("Play.pause", FlowState.Play("pause").Name);
        }
    }
}
