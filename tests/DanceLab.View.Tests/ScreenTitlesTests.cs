// T111f8sl4: проверка заголовков экранов ScreenTitles.For (вынесен из PreGameChrome.Navigation.cs,
// SetBreadcrumbs): вход, меню, заглушка и неизвестный экран, жанр вкладки записей, карточка записи,
// стиль и экраны сцены, поддерево профилей, обучение и экраны показа. Без окна и без STA.

using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Заголовки экранов (T111f8sl4): таблица ScreenTitles.For по текущему экрану.</summary>
    public class ScreenTitlesTests
    {
        [Fact]
        public void For_LoginMenuStubAndUnknown()
        {
            Assert.Equal("Вход", ScreenTitles.For(PreGameScreen.Login, "заглушка", "LO", null));
            Assert.Equal("Главное меню", ScreenTitles.For(PreGameScreen.Menu, "заглушка", "LO", null));
            Assert.Equal("заглушка", ScreenTitles.For(PreGameScreen.Stub, "заглушка", "LO", null));
            Assert.Equal(string.Empty, ScreenTitles.For((PreGameScreen)999, "заглушка", "LO", null));
        }

        [Fact]
        public void For_RecordsUsesGenreName()
        {
            // название жанра даёт каталог (GenreLabels.Name), неизвестный код показывается как есть
            Assert.Equal("Записи: " + RecordCatalog.GenreName("LO"),
                ScreenTitles.For(PreGameScreen.Records, string.Empty, "LO", null));
            Assert.Equal("Записи: xx", ScreenTitles.For(PreGameScreen.Records, string.Empty, "xx", null));
        }

        [Fact]
        public void For_RecordCardUsesRecordTitle()
        {
            // заголовок карточки — название записи, на карточке без записи заголовок «Записи» (S145)
            Assert.Equal("Связка 1", ScreenTitles.For(PreGameScreen.Record, string.Empty, "LO", "Связка 1"));
            Assert.Equal("Записи", ScreenTitles.For(PreGameScreen.Record, string.Empty, "LO", null));
        }

        [Fact]
        public void For_StyleAndSceneScreens()
        {
            Assert.Equal("Стиль", ScreenTitles.For(PreGameScreen.Styles, string.Empty, "LO", null));
            Assert.Equal("Ракурс", ScreenTitles.For(PreGameScreen.Camera, string.Empty, "LO", null));
            Assert.Equal("Ракурсы эталона", ScreenTitles.For(PreGameScreen.Views, string.Empty, "LO", null));
            Assert.Equal("Проверка сцены", ScreenTitles.For(PreGameScreen.SceneCheck, string.Empty, "LO", null));
            Assert.Equal("Параметры сцены", ScreenTitles.For(PreGameScreen.SceneParams, string.Empty, "LO", null));
            Assert.Equal("Настройка сцены", ScreenTitles.For(PreGameScreen.SceneSetup, string.Empty, "LO", null));
            Assert.Equal("3D сцена", ScreenTitles.For(PreGameScreen.Scene3d, string.Empty, "LO", null));
            Assert.Equal("Настройки", ScreenTitles.For(PreGameScreen.Settings, string.Empty, "LO", null));
        }

        [Fact]
        public void For_ProfilesSubtree()
        {
            Assert.Equal("Кто играет", ScreenTitles.For(PreGameScreen.Profiles, string.Empty, "LO", null));
            Assert.Equal("Профиль", ScreenTitles.For(PreGameScreen.Profile, string.Empty, "LO", null));
            Assert.Equal("Изменить", ScreenTitles.For(PreGameScreen.ProfileEdit, string.Empty, "LO", null));
            Assert.Equal("Цвет", ScreenTitles.For(PreGameScreen.ProfileColours, string.Empty, "LO", null));
            Assert.Equal("Удалить", ScreenTitles.For(PreGameScreen.ProfileDelete, string.Empty, "LO", null));
            // счёт попыток в заголовке «Истории» (ux-profiles 2, T112z-e3-c), как «Записи: Локин»
            Assert.Equal("История: попыток 0", ScreenTitles.For(PreGameScreen.History, string.Empty, "LO", null));
            Assert.Equal("История: попыток 22", ScreenTitles.For(PreGameScreen.History, string.Empty, "LO", null, 22));
            Assert.Equal("Что потренировать", ScreenTitles.For(PreGameScreen.NextUp, string.Empty, "LO", null));
            Assert.Equal("Мерки", ScreenTitles.For(PreGameScreen.Measures, string.Empty, "LO", null));
        }

        [Fact]
        public void For_TutorialAndPreviewScreens()
        {
            Assert.Equal("Обучение", ScreenTitles.For(PreGameScreen.Tutorial, string.Empty, "LO", null));
            Assert.Equal("Показ", ScreenTitles.For(PreGameScreen.PreviewOffer, string.Empty, "LO", null));
            Assert.Equal("Показ закончен", ScreenTitles.For(PreGameScreen.PreviewDone, string.Empty, "LO", null));
        }
    }
}
