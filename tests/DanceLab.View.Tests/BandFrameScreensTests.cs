// T111f8sl4: проверка перечня экранов с полосой-рамкой BandFrameScreens.Includes (вынесен из
// PreGameChrome.Navigation.cs, решение Show): меню, стиль и библиотека, ракурсы, поддерево
// профилей, экраны сцены, настройки, листаемые списки, обучение и показ; вход и заглушка без
// рамки. Без окна и без STA — чистый предикат.

using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Экраны с рамкой (T111f8sl4): предикат BandFrameScreens.Includes.</summary>
    public class BandFrameScreensTests
    {
        [Fact]
        public void Includes_MainAndLibraryScreens()
        {
            Assert.True(BandFrameScreens.Includes(PreGameScreen.Menu));
            Assert.True(BandFrameScreens.Includes(PreGameScreen.Styles));
            Assert.True(BandFrameScreens.Includes(PreGameScreen.Records));
            Assert.True(BandFrameScreens.Includes(PreGameScreen.Record));
            Assert.True(BandFrameScreens.Includes(PreGameScreen.Camera));
            Assert.True(BandFrameScreens.Includes(PreGameScreen.Views));
        }

        [Fact]
        public void Includes_ProfilesSubtree()
        {
            Assert.True(BandFrameScreens.Includes(PreGameScreen.Profiles));
            Assert.True(BandFrameScreens.Includes(PreGameScreen.Profile));
            Assert.True(BandFrameScreens.Includes(PreGameScreen.ProfileEdit));
            Assert.True(BandFrameScreens.Includes(PreGameScreen.ProfileColours));
            Assert.True(BandFrameScreens.Includes(PreGameScreen.ProfileDelete));
            Assert.True(BandFrameScreens.Includes(PreGameScreen.History));
            Assert.True(BandFrameScreens.Includes(PreGameScreen.NextUp));
            Assert.True(BandFrameScreens.Includes(PreGameScreen.Measures));
        }

        [Fact]
        public void Includes_SceneSettingsTutorialAndPreview()
        {
            Assert.True(BandFrameScreens.Includes(PreGameScreen.SceneCheck));
            Assert.True(BandFrameScreens.Includes(PreGameScreen.SceneParams));
            Assert.True(BandFrameScreens.Includes(PreGameScreen.SceneSetup));
            Assert.True(BandFrameScreens.Includes(PreGameScreen.Scene3d));
            Assert.True(BandFrameScreens.Includes(PreGameScreen.Settings));
            Assert.True(BandFrameScreens.Includes(PreGameScreen.Tutorial));
            Assert.True(BandFrameScreens.Includes(PreGameScreen.PreviewOffer));
            Assert.True(BandFrameScreens.Includes(PreGameScreen.PreviewDone));
        }

        [Fact]
        public void Includes_LoginStubAndUnknownHaveNoFrame()
        {
            // вход (и неоткрытая более заглушка, T110y3c) — без рамки
            Assert.False(BandFrameScreens.Includes(PreGameScreen.Login));
            Assert.False(BandFrameScreens.Includes(PreGameScreen.Stub));
            Assert.False(BandFrameScreens.Includes((PreGameScreen)999));
        }
    }
}
