// T111f8sl4: проверка подписи «‹ Назад» BackButtonLabels.For (вынесена из PreGameChrome.Navigation.cs,
// BackButtonText): экраны первого уровня ведут в меню, библиотека по уровням, поддерево профилей
// по экрану возврата, редактор по editBack/editBackCloses, прочие ветки. Без окна и без STA.

using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Подписи «‹ Назад» (T111f8sl4): таблица BackButtonLabels.For по уровню экрана.</summary>
    public class BackButtonLabelsTests
    {
        [Fact]
        public void For_FirstLevelScreensGoToMenu()
        {
            Assert.Equal("‹ Главное",
                BackButtonLabels.For(PreGameScreen.Styles, PreGameScreen.Records, PreGameScreen.Profile, false));
            Assert.Equal("‹ Главное",
                BackButtonLabels.For(PreGameScreen.Tutorial, PreGameScreen.Records, PreGameScreen.Profile, false));
            Assert.Equal("‹ Главное",
                BackButtonLabels.For(PreGameScreen.SceneCheck, PreGameScreen.Records, PreGameScreen.Profile, false));
            Assert.Equal("‹ Главное",
                BackButtonLabels.For(PreGameScreen.SceneParams, PreGameScreen.Records, PreGameScreen.Profile, false));
            Assert.Equal("‹ Главное",
                BackButtonLabels.For(PreGameScreen.Settings, PreGameScreen.Records, PreGameScreen.Profile, false));
            Assert.Equal("‹ Главное",
                BackButtonLabels.For(PreGameScreen.SceneSetup, PreGameScreen.Records, PreGameScreen.Profile, false));
            Assert.Equal("‹ Главное",
                BackButtonLabels.For(PreGameScreen.Scene3d, PreGameScreen.Records, PreGameScreen.Profile, false));
            Assert.Equal("‹ Главное",
                BackButtonLabels.For(PreGameScreen.Stub, PreGameScreen.Records, PreGameScreen.Profile, false));
        }

        [Fact]
        public void For_LibraryLevels()
        {
            Assert.Equal("‹ Стили", BackButtonLabels.For(PreGameScreen.Records, PreGameScreen.Records, PreGameScreen.Profile, false));
            Assert.Equal("‹ Записи", BackButtonLabels.For(PreGameScreen.Record, PreGameScreen.Records, PreGameScreen.Profile, false));
            Assert.Equal("‹ Ракурс", BackButtonLabels.For(PreGameScreen.Views, PreGameScreen.Records, PreGameScreen.Profile, false));
        }

        [Fact]
        public void For_ProfilesByReturnScreen()
        {
            Assert.Equal("‹ Главное", BackButtonLabels.For(PreGameScreen.Profiles, PreGameScreen.Menu, PreGameScreen.Profile, false));
            Assert.Equal("‹ Назад", BackButtonLabels.For(PreGameScreen.Profiles, PreGameScreen.Login, PreGameScreen.Profile, false));
            Assert.Equal("‹ Стили", BackButtonLabels.For(PreGameScreen.Profiles, PreGameScreen.Styles, PreGameScreen.Profile, false));
            Assert.Equal("‹ Записи", BackButtonLabels.For(PreGameScreen.Profiles, PreGameScreen.Records, PreGameScreen.Profile, false));
        }

        [Fact]
        public void For_ProfileEditor()
        {
            // создание со входа: закрытие экранов профилей (S67, T107c3)
            Assert.Equal("‹ Назад", BackButtonLabels.For(PreGameScreen.ProfileEdit, PreGameScreen.Records, PreGameScreen.Profile, true));
            Assert.Equal("‹ Кто играет", BackButtonLabels.For(PreGameScreen.ProfileEdit, PreGameScreen.Records, PreGameScreen.Profiles, false));
            Assert.Equal("‹ Профиль", BackButtonLabels.For(PreGameScreen.ProfileEdit, PreGameScreen.Records, PreGameScreen.Profile, false));
        }

        [Fact]
        public void For_ProfileSubtree()
        {
            foreach (var screen in new[]
                { PreGameScreen.ProfileColours, PreGameScreen.ProfileDelete, PreGameScreen.History, PreGameScreen.NextUp, PreGameScreen.Measures })
            {
                Assert.Equal("‹ Профиль", BackButtonLabels.For(screen, PreGameScreen.Records, PreGameScreen.Profile, false));
            }

            Assert.Equal("‹ Кто играет", BackButtonLabels.For(PreGameScreen.Profile, PreGameScreen.Records, PreGameScreen.Profile, false));
        }

        [Fact]
        public void For_PreviewAndDefault()
        {
            Assert.Equal("‹ Назад", BackButtonLabels.For(PreGameScreen.PreviewOffer, PreGameScreen.Records, PreGameScreen.Profile, false));
            Assert.Equal("‹ Назад", BackButtonLabels.For(PreGameScreen.PreviewDone, PreGameScreen.Records, PreGameScreen.Profile, false));
            Assert.Equal("‹ Назад", BackButtonLabels.For((PreGameScreen)999, PreGameScreen.Records, PreGameScreen.Profile, false));
        }
    }
}
