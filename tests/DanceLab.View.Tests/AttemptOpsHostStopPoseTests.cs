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
            var duoFrame0 = StopPoseDemo.Pose();
            var duoFrame1 = StopPoseDemo.Pose();
            var soloFrame = StopPoseDemo.Pose();
            duoPlayers[0].LastFrame = duoFrame0;
            duoPlayers[1].LastFrame = duoFrame1;
            soloBody.LastFrame = soloFrame;

            var surface = (IAttemptStopPoseHost)BuildHost(window, flow, duoPlayers, soloBody);

            Assert.Same(duoFrame0, surface.DuoPlayers[0].LastFrame);
            Assert.Same(duoFrame1, surface.DuoPlayers[1].LastFrame);
            Assert.Same(soloFrame, surface.SoloBody.LastFrame);
        }

        /// <summary>Д1: заданный демонстрационный кадр заменяет кадры обоих игроков и
        /// одиночных данных на поверхности стоп-позы: LastFrame — один и тот же объект кадра,
        /// кадры игроков обёртки не отдают.</summary>
        [Fact]
        public void DemoFrame_ReplacesPlayerFrames_OnStopPoseSurface()
        {
            var window = new StubAttemptHost();
            var flow = new StubAttemptFlow();
            var duoPlayers = new[] { new StubAttemptDuoRun(), new StubAttemptDuoRun() };
            var soloBody = new StubAttemptBody();
            var demoFrame = StopPoseDemo.Pose();
            duoPlayers[0].LastFrame = StopPoseDemo.Pose();
            duoPlayers[1].LastFrame = StopPoseDemo.Pose();
            soloBody.LastFrame = StopPoseDemo.Pose();
            window.StopPoseDemoFrameValue = demoFrame;

            var surface = (IAttemptStopPoseHost)BuildHost(window, flow, duoPlayers, soloBody);

            Assert.Same(demoFrame, surface.DuoPlayers[0].LastFrame);
            Assert.Same(demoFrame, surface.DuoPlayers[1].LastFrame);
            Assert.Same(demoFrame, surface.SoloBody.LastFrame);
        }

        /// <summary>Д6: обёртки строятся в конструкторе один раз: повторные чтения DuoPlayers
        /// и SoloBody отдают те же экземпляры.</summary>
        [Fact]
        public void WrappersAreBuiltOnce()
        {
            var window = new StubAttemptHost();
            var flow = new StubAttemptFlow();
            var duoPlayers = new[] { new StubAttemptDuoRun(), new StubAttemptDuoRun() };
            var soloBody = new StubAttemptBody();

            var surface = (IAttemptStopPoseHost)BuildHost(window, flow, duoPlayers, soloBody);

            Assert.Same(surface.DuoPlayers[0], surface.DuoPlayers[0]);
            Assert.Same(surface.DuoPlayers[1], surface.DuoPlayers[1]);
            Assert.Same(surface.SoloBody, surface.SoloBody);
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
