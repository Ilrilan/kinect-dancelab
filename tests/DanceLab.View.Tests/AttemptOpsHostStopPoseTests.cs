// Тесты держателя AttemptOpsHost на поверхности стоп-позы (T112a6-a): обёртки данных игроков
// строятся в конструкторе и видны через IAttemptStopPoseHost. Окно не запускается: держатель
// строится на заглушках (StubAttemptHost, StubAttemptFlow), WPF-элементы окну не нужны.
using System.Windows.Threading;
using DanceLab.Core.Canonical;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class AttemptOpsHostStopPoseTests
    {
        /// <summary>Д2: без демонстрационного кадра обёртки держателя отдают кадры игроков
        /// без изменений: LastFrame поверхности стоп-позы — те же объекты, что у игроков.</summary>
        [Fact]
        public void NoDemoFrame_SurfaceReturnsPlayerFrames_Unchanged()
        {
            var window = new StubAttemptHost(); // суррогаты окна пусты: StopPoseDemoFrameValue = null
            var flow = new StubAttemptFlow();
            var duoPlayers = new[] { new StubAttemptDuoRun(), new StubAttemptDuoRun() };
            var soloBody = new StubAttemptBody();
            var duoFrame = StopPoseDemo.Pose();
            var soloFrame = StopPoseDemo.Pose();
            duoPlayers[0].LastFrame = duoFrame;
            duoPlayers[1].LastFrame = duoFrame;
            soloBody.LastFrame = soloFrame;

            var surface = (IAttemptStopPoseHost)BuildHost(window, flow, duoPlayers, soloBody);

            Assert.Same(duoFrame, surface.DuoPlayers[0].LastFrame);
            Assert.Same(duoFrame, surface.DuoPlayers[1].LastFrame);
            Assert.Same(soloFrame, surface.SoloBody.LastFrame);
        }

        /// <summary>Держатель на заглушках: ленивые фабрики поверхностей чужих фич и делегаты
        /// ядер в этом факте не зовутся.</summary>
        private static AttemptOpsHost BuildHost(StubAttemptHost window, StubAttemptFlow flow,
            IAttemptDuoRun[] duoPlayers, IAttemptBody soloBody) =>
            new AttemptOpsHost(window, new PlayState(), new AttemptFlags(flow, window.CarrierStateValue), window.CarrierStateValue,
                window, duoPlayers, soloBody, null, new DispatcherTimer(), flow,
                () => null!, () => null!,
                () => { }, _ => { }, _ => { }, () => { }, () => { }, () => { }, () => { }, () => true, () => { }, () => { });
    }
}
