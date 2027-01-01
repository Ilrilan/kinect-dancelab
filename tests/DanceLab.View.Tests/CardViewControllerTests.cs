// CardViewControllerTests.cs — ракурсы карточки и хранилище выбора без окна (T111f8sl1):
// положения «Ракурса» карточки, ряды экранов до игры, выборы положения и числа ракурсов,
// голосовой выбор, сохранение в хранилище оформления. Носители MediaElement не создаются
// (PickSecondView с доступным номером трогает носитель второго вида — не проверяется,
// как и в ViewsFeatureTests); окно не создаётся.
using System;
using System.IO;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class CardViewControllerTests : IDisposable
    {
        private readonly string root;

        public CardViewControllerTests()
        {
            root = Path.Combine(Path.GetTempPath(), "card-view-controller-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
        }

        public void Dispose()
        {
            try
            {
                Directory.Delete(root, recursive: true);
            }
            catch (Exception)
            {
                // занятый файл не роняет тесты: временный каталог останется до конца сессии
            }
        }

        [Fact]
        public void CardViewCameras_EmptyCatalog_ReturnsAllNine()
        {
            var (_, _, _, controller, _) = Make();

            Assert.Equal(new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 }, controller.CardViewCameras()); // видео нет: все девять
        }

        [Fact]
        public void UpdateCardViewCamera_AlienCode_ShowsDefault_WritesThreeRows()
        {
            var (host, _, preGame, controller, _) = Make();
            host.ViewCamera = "c99"; // чужой код камеры

            controller.UpdateCardViewCamera();

            Assert.Contains("SetCameraPositions 9", preGame.Calls);      // экран «Ракурс»: положения
            Assert.Contains("SetViewCamera c01 9 False", preGame.Calls); // чужой код сжимается к c01
            Assert.Contains("SetViewsState 1 c03", preGame.Calls);       // число ракурсов и второй ракурс из хранилища
        }

        [Fact]
        public void PickCardView_StoresCamera_AndUpdatesRows()
        {
            var (host, _, preGame, controller, _) = Make();

            controller.PickCardView(3);

            Assert.Equal("c03", host.ViewCamera); // выбор положения запомнен
            Assert.Contains("SetViewCamera c03 9 False", preGame.Calls);
        }

        [Fact]
        public void SetViewsCount_SavesAppearance_AndShowsState()
        {
            var (host, _, preGame, controller, media) = Make();
            host.AppearancePath = Path.Combine(root, "appearance.json");

            controller.SetViewsCount(1); // число ракурсов не меняется

            Assert.True(File.Exists(host.AppearancePath)); // выбор сохранён в хранилище сразу (S130)
            Assert.Contains("SetViewsState 1 c03", preGame.Calls); // состояние ракурсов на экранах до игры
            Assert.Contains("ApplyVideoLayout", media.Calls); // раскладка согласована, носитель не трогается
        }

        [Fact]
        public void VoiceViewAngle_OnCard_StoresCamera_AndUpdatesLabel()
        {
            var (host, _, preGame, controller, _) = Make();

            controller.VoiceViewAngle(7);

            Assert.Equal("c07", host.ViewCamera); // выбор голосом запомнен
            Assert.Contains("SetViewCamera c07 9 False", preGame.Calls);
        }

        [Fact]
        public void PickSecondView_OutOfRange_IsIgnored()
        {
            var (_, second, preGame, controller, _) = Make();

            controller.PickSecondView(0); // вне 1..9: без действия

            Assert.Empty(preGame.Calls); // ряды и хранилище не трогаются
            Assert.Equal("c03", second.SecondViewCamera); // второй ракурс не менялся
        }

        private static (FakeHost Host, SecondViewController Second, FakePreGame PreGame, CardViewController Controller, FakeMedia Media) Make()
        {
            var host = new FakeHost();
            var preGame = new FakePreGame();
            var card = new FakeCard();
            var media = new FakeMedia();
            var second = new SecondViewController(host, new StubSecondSceneView(), () => media); // вид второго вида — заглушка (T112s-c6b)
            var controller = new CardViewController(host, preGame, second, () => card, cam => { });
            return (host, second, preGame, controller, media);
        }
    }
}
