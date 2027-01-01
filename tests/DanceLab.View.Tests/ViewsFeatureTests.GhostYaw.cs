using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Потребитель SetGhostCameraYaw в SwitchAngle (ревью T112s-c8, замечание 3):
    /// запись без видео меняет ракурс через операцию вида «азимут призрака»; тест без
    /// элементов WPF. Падает, если вызов операции убрать или заменить.</summary>
    public class ViewsFeatureGhostYawTests
    {
        [Fact]
        public void SwitchAngle_WithoutVideo_SetsGhostCameraYawThroughView()
        {
            var host = new FakeHost { VideoOk = false };
            var game = new FakeGame();
            var card = new FakeCard();
            var attempt = new FakeAttempt();
            var media = new FakeMedia();
            var feature = new ViewsFeature(host, game, new FakePreGame(), () => card, () => attempt, () => media);

            feature.SwitchAngle("c03"); // запись без видео: ракурс, подпись и азимут сцены меняются

            Assert.Equal("c03", feature.CurrentCamera);
            Assert.Equal(ViewsFeature.YawRad("c03"), host.GhostYawRad); // операция вида «азимут призрака»
            Assert.Contains("SetCamera c03 False", game.Calls); // вид: код камеры для отладки
        }
    }
}
