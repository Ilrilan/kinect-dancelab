// T111f11b (specs/player/commands-change.md, S3): перечень шагов-вопросов голоса остаётся
// только для экрана входа: истина на восьми шагах со строками Confirm или Cancel таблицы
// (Question, Duo, шесть шагов Done и TimedOut), ложь для прочих шагов входа и для всех
// прочих экранов. Прежние ветки экранов сцены и настроек сняты.

using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Голос на шагах-вопросах экрана входа (T111f4b3, T111f11b).</summary>
    public class VoiceQuestionStepTests
    {
        /// <summary>Истина: вход на шагах-вопросах — Question, Duo, Done.Known, Done.Suggest,
        /// Done.None, TimedOut.Known, TimedOut.Suggest, TimedOut.None.</summary>
        [Theory]
        [InlineData("Question")]
        [InlineData("Duo")]
        [InlineData("Done.Known")]
        [InlineData("Done.Suggest")]
        [InlineData("Done.None")]
        [InlineData("TimedOut.Known")]
        [InlineData("TimedOut.Suggest")]
        [InlineData("TimedOut.None")]
        public void VoiceQuestionStep_True_OnLoginQuestionSteps(string step)
        {
            Assert.True(MainWindow.VoiceQuestionStep(PreGameScreen.Login, step));
        }

        /// <summary>Ложь: шаг входа вне перечня и все прочие экраны на любом шаге.</summary>
        [Theory]
        [InlineData(PreGameScreen.Login, "")]
        [InlineData(PreGameScreen.Login, "Counting")]
        [InlineData(PreGameScreen.Login, "NoSensor")]
        [InlineData(PreGameScreen.Login, "Remeasure")]
        [InlineData(PreGameScreen.Menu, "")]
        [InlineData(PreGameScreen.Records, "")]
        [InlineData(PreGameScreen.Settings, "")]
        [InlineData(PreGameScreen.SceneSetup, "Diagonal")]
        [InlineData(PreGameScreen.SceneCheck, "NoScreen")]
        [InlineData(PreGameScreen.SceneParams, "NoScene")]
        public void VoiceQuestionStep_False_OutsideLoginList(PreGameScreen screen, string step)
        {
            Assert.False(MainWindow.VoiceQuestionStep(screen, step));
        }
    }
}
