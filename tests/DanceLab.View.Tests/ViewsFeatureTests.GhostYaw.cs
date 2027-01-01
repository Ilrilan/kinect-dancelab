using System;
using System.IO;
using System.Windows.Controls;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Потребители операций вида в SwitchAngle (ревью T112s-c8, замечание 3 и
    /// дополнение ревью): обе ветки — запись без видео и с видео — идут через операции вида
    /// «азимут призрака» и «выбранная кнопка кольца» (T112s-c8c). Тест падает, если вызов
    /// операции убрать или заменить.</summary>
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
            var feature = new ViewsFeature(host, new StubSecondSceneView(), game, new FakePreGame(), () => card, () => attempt, () => media, host); // вид второго вида — заглушка (T112s-c6b), хост — операции защиты часов (T112s-c10b)

            feature.SwitchAngle("c03"); // запись без видео: ракурс, подпись и азимут сцены меняются

            Assert.Equal("c03", feature.CurrentCamera);
            Assert.Equal(ViewsFeature.YawRad("c03"), game.GhostYawRad); // операция вида «азимут призрака»
            Assert.Equal(new[] { "c03" }, game.SelectedRingButtons); // операция вида «выбранная кнопка кольца» (T112s-c8c)
            Assert.Contains("SetCamera c03 False", game.Calls); // вид: код камеры для отладки
        }

        /// <summary>Ветка с видео (переоткрытие источника): азимут и выбор кнопки кольца
        /// ставятся операциями вида. Носитель — заглушка StubCarrierView (T112s-c6d):
        /// элементов WPF тест не создаёт и в сбойной среде зелёный.</summary>
        [Fact]
        public void SwitchAngle_WithVideo_SetsGhostCameraYawThroughView()
        {
            StaRunner.Run(() =>
            {
                var dir = Path.Combine(Path.GetTempPath(), "ghost-yaw-" + Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(dir);
                File.WriteAllText(Path.Combine(dir, "mXX1_c05_video.mp4"), "x");
                File.WriteAllText(Path.Combine(dir, "mXX1_c03_video.mp4"), "x");

                var host = new FakeHost { VideoOk = true, CurrentVideoFile = Path.Combine(dir, "mXX1_c05_video.mp4"), RestartClockGuardUtcValue = DateTime.UtcNow };
                host.Media = new StubCarrierView(); // заглушка вида носителя (T112s-c6d); состав конструктора ViewsFeature от main (c8a)
                var game = new FakeGame();
                var feature = new ViewsFeature(host, new StubSecondSceneView(), game, new FakePreGame(),
                    () => new FakeCard(), () => new FakeAttempt(), () => new FakeMedia(), host); // вид второго вида — заглушка (T112s-c6b), хост — операции защиты часов (T112s-c10b)
                feature.CurrentCamera = "c05";

                feature.SwitchAngle("c03"); // с видео: источник переоткрывается, азимут сцены следует за камерой

                Assert.Equal("c03", feature.CurrentCamera);
                Assert.Equal(ViewsFeature.YawRad("c03"), game.GhostYawRad); // операция вида «азимут призрака»
                Assert.Equal(new[] { "c03" }, game.SelectedRingButtons); // операция вида «выбранная кнопка кольца» (T112s-c8c)
                Assert.Equal(DateTime.MinValue, host.RestartClockGuardUtcValue); // окно защиты снято операцией владельца (T112s-c10b)
                Assert.Contains("ClearRestartClockGuard", host.GuardLog);
            });
        }
    }
}
