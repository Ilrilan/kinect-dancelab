// T111f4b3: перечень шагов-вопросов голоса (specs/player/trial-pregame-states.md,
// «Механизм», пункт 7): без окна — истина построчно по перечню VoiceQuestionStep,
// ложь для шага вне перечня и для чужого экрана. У настроек ложного шага нет:
// любой шаг даёт истину (T111f4b3).

using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Голос на экранах-вопросах по шагам (T111f4b3).</summary>
    public class VoiceQuestionStepTests
    {
        /// <summary>Перечень истины: настройки (любой шаг); настройка сцены: Diagonal, Ready,
        /// Retry, AccuracyLow, Done; быстрая проверка: NoScreen, Failed; параметры сцены: NoScene.</summary>
        [Theory]
        [InlineData(PreGameScreen.Settings, "")]
        [InlineData(PreGameScreen.Settings, "Hold")]
        [InlineData(PreGameScreen.Settings, "Methods")]
        [InlineData(PreGameScreen.SceneSetup, "Diagonal")]
        [InlineData(PreGameScreen.SceneSetup, "Ready")]
        [InlineData(PreGameScreen.SceneSetup, "Retry")]
        [InlineData(PreGameScreen.SceneSetup, "AccuracyLow")]
        [InlineData(PreGameScreen.SceneSetup, "Done")]
        [InlineData(PreGameScreen.SceneCheck, "NoScreen")]
        [InlineData(PreGameScreen.SceneCheck, "Failed")]
        [InlineData(PreGameScreen.SceneParams, "NoScene")]
        public void VoiceQuestionStep_True_OnQuestionSteps(PreGameScreen screen, string step)
        {
            Assert.True(MainWindow.VoiceQuestionStep(screen, step));
        }

        /// <summary>Ложь: шаг вне перечня (у настроек такого шага нет) и чужой экран.</summary>
        [Theory]
        [InlineData(PreGameScreen.SceneSetup, "Place")]
        [InlineData(PreGameScreen.SceneSetup, "")]
        [InlineData(PreGameScreen.SceneCheck, "Point1")]
        [InlineData(PreGameScreen.SceneCheck, "")]
        [InlineData(PreGameScreen.SceneParams, "Diagonal")]
        [InlineData(PreGameScreen.SceneParams, "")]
        [InlineData(PreGameScreen.Menu, "")]
        [InlineData(PreGameScreen.Records, "")]
        [InlineData(PreGameScreen.Login, "")]
        public void VoiceQuestionStep_False_OutsideList(PreGameScreen screen, string step)
        {
            Assert.False(MainWindow.VoiceQuestionStep(screen, step));
        }
    }
}
