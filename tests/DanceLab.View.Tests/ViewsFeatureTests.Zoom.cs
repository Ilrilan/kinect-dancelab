// ViewsFeatureTests.Zoom.cs — значение кадра у фичи ракурсов (T111f12c,
// specs/player/values-owner-change.md, сценарии S4, S7): OnZoomChanged(значение) округляет
// до 0,1, зажимает в 1..3, повторный вызов с тем же значением ничего не делает, показ идёт
// через хост (ShowZoom: ползок и подпись) и игровой ползок (SetZoom вида). Окно не создаётся.

using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Значение кадра без окна (T111f12c): фича хранит значение, показывает его
    /// через заглушку хоста и вида; свежая фича хранит 1,0 и не показывает.</summary>
    public partial class ViewsFeatureTests
    {
        [Fact]
        public void OnZoomChanged_RoundsToTenths_ShowsLabelAndGameZoom()
        {
            var (feature, host, game, _, _, _, _) = Make();

            feature.OnZoomChanged(1.234);

            Assert.Equal(1.2, ((IViewsActions)feature).ZoomValue, 10);
            Assert.Equal(1.2, host.ShownZoomValue, 10);
            Assert.Equal("x1.2 × авто", host.ShownZoomText);
            Assert.Contains("SetZoom 1.2", game.Calls);
        }

        [Fact]
        public void OnZoomChanged_ClampsToRange()
        {
            var (feature, host, game, _, _, _, _) = Make();

            feature.OnZoomChanged(5.0); // зажим сверху: 3,0
            Assert.Equal(3.0, ((IViewsActions)feature).ZoomValue, 10);
            Assert.Equal(3.0, host.ShownZoomValue, 10);

            feature.OnZoomChanged(0.5); // зажим снизу: 1,0
            Assert.Equal(1.0, ((IViewsActions)feature).ZoomValue, 10);
            Assert.Equal(1.0, host.ShownZoomValue, 10);
            Assert.Contains("SetZoom 3.0", game.Calls);
            Assert.Contains("SetZoom 1.0", game.Calls);
        }

        [Fact]
        public void OnZoomChanged_SameValue_DoesNothing()
        {
            var (feature, host, _, _, _, _, _) = Make();

            feature.OnZoomChanged(2.5);
            feature.OnZoomChanged(2.5); // идемпотентность: эхо события ползка гасится

            Assert.Equal(1, host.ShowZoomCalls);
            Assert.Equal(2.5, ((IViewsActions)feature).ZoomValue, 10);
        }

        [Fact]
        public void OnZoomChanged_StartValue_DoesNotShow()
        {
            var (feature, host, _, _, _, _, _) = Make();

            feature.OnZoomChanged(1.0); // стартовое значение — показ не нужен

            Assert.Equal(0, host.ShowZoomCalls);
            Assert.Equal(1.0, ((IViewsActions)feature).ZoomValue, 10);
        }
    }
}
