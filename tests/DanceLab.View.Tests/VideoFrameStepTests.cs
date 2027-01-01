// T111f8sl15 (T111f8, specs/player/architecture.md): тесты шага кадра видео —
// вынесенной сущности Features/VideoFrameStep.cs. Без окна: носитель — заглушка вида
// StubCarrierView (T112s-c6d), следящий кадр в STA-потоке StaRunner; путь готового видео
// (размеры носителя после раскладки) без окна недостижим, поэтому проверяются неготовность
// и кламп значения кадра: сброс следящего кадра, нулевая панорама, невалидная рамка.

using System.Collections.Generic;
using System.Windows.Controls;
using DanceLab.View;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Шаг кадра видео без окна (T111f8sl15): неготовый носитель ведёт видом
    /// (сброс следящего кадра, нулевая панорама, невалидная рамка) и возвращает значение
    /// кадра, зажатое в 1..3.</summary>
    public class VideoFrameStepTests
    {
        private static VideoFrameStep Build(StubAttemptView view, CarrierState carrier,
            out ICarrierView media, out FrameFollower follower)
        {
            media = new StubCarrierView(); // размеры вида нулевые: путь неготового видео (T112s-c6d)
            follower = new FrameFollower(new Dictionary<string, CamTrack>());
            return new VideoFrameStep(view, media, follower, carrier, () => "c01", () => view.ZoomValueValue); // значение кадра — поставщик из заглушки (T111f12c)
        }

        [Fact]
        public void NotReady_VideoOff_ReturnsFrameValueAndClearsView()
        {
            StaRunner.Run(() =>
            {
                var view = new StubAttemptView();
                var step = Build(view, new CarrierState(), out _, out _); // VideoOk = false

                var result = step.Step(0.0);

                Assert.Equal(1.0, result.Zoom);
                Assert.Equal(0.0, result.PanX);
                Assert.Equal(0.0, result.PanY);
                Assert.False(result.Box.IsValid);
                Assert.Contains("SetVideoPan 0.0 0.0", view.Calls);
                Assert.Contains("SetGhostFrame False", view.Calls);
            });
        }

        [Fact]
        public void NotReady_MediaOff_SameEvenWhenVideoOk()
        {
            StaRunner.Run(() =>
            {
                var view = new StubAttemptView();
                var carrier = new CarrierState { VideoOk = true, MediaOk = false };

                var result = Build(view, carrier, out _, out _).Step(0.0);

                Assert.Equal(1.0, result.Zoom);
                Assert.False(result.Box.IsValid);
                Assert.Contains("SetVideoPan 0.0 0.0", view.Calls);
            });
        }

        [Fact]
        public void NotReady_MediaWithoutFrame_SameEvenWhenCarrierOk()
        {
            StaRunner.Run(() =>
            {
                var view = new StubAttemptView();
                var carrier = new CarrierState { VideoOk = true, MediaOk = true }; // NaturalVideoWidth свежего носителя 0

                var result = Build(view, carrier, out _, out _).Step(0.0);

                Assert.False(result.Box.IsValid);
                Assert.Contains("SetVideoPan 0.0 0.0", view.Calls);
                Assert.Contains("SetGhostFrame False", view.Calls);
            });
        }

        [Fact]
        public void FrameValue_ClampedToThree()
        {
            StaRunner.Run(() =>
            {
                var view = new StubAttemptView { ZoomValueValue = 5.0 };

                var result = Build(view, new CarrierState(), out _, out _).Step(0.0);

                Assert.Equal(3.0, result.Zoom);
            });
        }

        [Fact]
        public void FrameValue_ClampedToOne()
        {
            StaRunner.Run(() =>
            {
                var view = new StubAttemptView { ZoomValueValue = 0.5 };

                var result = Build(view, new CarrierState(), out _, out _).Step(0.0);

                Assert.Equal(1.0, result.Zoom);
            });
        }
    }
}
