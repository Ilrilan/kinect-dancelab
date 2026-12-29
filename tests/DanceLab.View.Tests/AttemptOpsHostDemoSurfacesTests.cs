// Тесты держателя AttemptOpsHost на двух поверхностях с подстановкой кадра (T112a6-b):
// стоп-поза и ожидание начальной позы отдают обёртки данных игроков, каждая поверхность
// подставляет свой демонстрационный кадр. Окно не запускается: держатель строится на
// заглушках (StubAttemptHost, StubAttemptFlow), WPF-элементы окну не нужны.
using System;
using System.Windows.Threading;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class AttemptOpsHostDemoSurfacesTests
    {
        /// <summary>Замечание 1 ревью T112a6-c: демонстрационный кадр стоп-позы читается
        /// при каждом обращении: кадр, заданный в окно после постройки держателя, поверхность
        /// отдаёт; замена кадра меняет и ответ поверхности.</summary>
        [Fact]
        public void StopPoseDemoFrame_SetAfterBuild_IsReadAtEachAccess()
        {
            var window = new StubAttemptHost(); // суррогаты окна пусты: StopPoseDemoFrameValue = null
            var flow = new StubAttemptFlow();
            var duoPlayers = new[] { new StubAttemptDuoRun(), new StubAttemptDuoRun() };
            var soloBody = new StubAttemptBody();
            var playerFrame0 = StopPoseDemo.Pose();
            duoPlayers[0].LastFrame = playerFrame0;
            duoPlayers[1].LastFrame = StopPoseDemo.Pose();
            soloBody.LastFrame = StopPoseDemo.Pose();

            var surface = (IAttemptStopPoseHost)BuildHost(window, flow, duoPlayers, soloBody);
            Assert.Same(playerFrame0, surface.DuoPlayers[0].LastFrame); // кадра ещё нет: кадры игроков

            var firstFrame = StopPoseDemo.Pose();
            window.StopPoseDemoFrameValue = firstFrame; // кадр задан после постройки держателя
            Assert.Same(firstFrame, surface.DuoPlayers[0].LastFrame);
            Assert.Same(firstFrame, surface.DuoPlayers[1].LastFrame);
            Assert.Same(firstFrame, surface.SoloBody.LastFrame);

            var secondFrame = StopPoseDemo.Pose();
            window.StopPoseDemoFrameValue = secondFrame; // замена кадра видна поверхности
            Assert.Same(secondFrame, surface.DuoPlayers[0].LastFrame);
            Assert.Same(secondFrame, surface.SoloBody.LastFrame);
        }

        /// <summary>Замечание 1 ревью T112a6-c для поверхности ожидания начальной позы:
        /// демонстрационный кадр ожидания читается при каждом обращении, кадр, заданный в окно
        /// после постройки держателя, поверхность отдаёт; замена кадра меняет и ответ.</summary>
        [Fact]
        public void StartGateDemoFrame_SetAfterBuild_IsReadAtEachAccess()
        {
            var window = new StubAttemptHost(); // суррогаты окна пусты: StartGateDemoFrameValue = null
            var flow = new StubAttemptFlow();
            var duoPlayers = new[] { new StubAttemptDuoRun(), new StubAttemptDuoRun() };
            var soloBody = new StubAttemptBody();
            var playerFrame0 = StopPoseDemo.Pose();
            duoPlayers[0].LastFrame = playerFrame0;
            duoPlayers[1].LastFrame = StopPoseDemo.Pose();
            soloBody.LastFrame = StopPoseDemo.Pose();

            var surface = (IAttemptStartGateHost)BuildHost(window, flow, duoPlayers, soloBody);
            Assert.Same(playerFrame0, surface.DuoPlayers[0].LastFrame); // кадра ещё нет: кадры игроков

            var firstFrame = StopPoseDemo.Pose();
            window.StartGateDemoFrameValue = firstFrame; // кадр задан после постройки держателя
            Assert.Same(firstFrame, surface.DuoPlayers[0].LastFrame);
            Assert.Same(firstFrame, surface.DuoPlayers[1].LastFrame);
            Assert.Same(firstFrame, surface.SoloBody.LastFrame);

            var secondFrame = StopPoseDemo.Pose();
            window.StartGateDemoFrameValue = secondFrame; // замена кадра видна поверхности
            Assert.Same(secondFrame, surface.DuoPlayers[0].LastFrame);
            Assert.Same(secondFrame, surface.SoloBody.LastFrame);
        }

        /// <summary>Д5: обеим поверхностям заданы разные демонстрационные кадры: каждая
        /// поверхность отдаёт только свой кадр, обёртки суть не те же объекты, что данные
        /// фичи (игроки и личные данные).</summary>
        [Fact]
        public void Surfaces_SeeOwnDemoFrames_WrappersAreNotFeatureObjects()
        {
            var window = new StubAttemptHost();
            var flow = new StubAttemptFlow();
            var duoPlayers = new[] { new StubAttemptDuoRun(), new StubAttemptDuoRun() };
            var soloBody = new StubAttemptBody();
            duoPlayers[0].LastFrame = StopPoseDemo.Pose();
            duoPlayers[1].LastFrame = StopPoseDemo.Pose();
            soloBody.LastFrame = StopPoseDemo.Pose();
            var stopPoseFrame = StopPoseDemo.Pose();
            var startGateFrame = StopPoseDemo.Pose();
            window.StopPoseDemoFrameValue = stopPoseFrame;
            window.StartGateDemoFrameValue = startGateFrame;

            var host = BuildHost(window, flow, duoPlayers, soloBody); // держатель реализует обе поверхности
            var stopPose = (IAttemptStopPoseHost)host;
            var startGate = (IAttemptStartGateHost)host;

            Assert.Same(stopPoseFrame, stopPose.DuoPlayers[0].LastFrame);
            Assert.Same(stopPoseFrame, stopPose.DuoPlayers[1].LastFrame);
            Assert.Same(stopPoseFrame, stopPose.SoloBody.LastFrame);
            Assert.Same(startGateFrame, startGate.DuoPlayers[0].LastFrame);
            Assert.Same(startGateFrame, startGate.DuoPlayers[1].LastFrame);
            Assert.Same(startGateFrame, startGate.SoloBody.LastFrame);
            Assert.NotSame(duoPlayers[0], stopPose.DuoPlayers[0]);
            Assert.NotSame(duoPlayers[1], stopPose.DuoPlayers[1]);
            Assert.NotSame(soloBody, stopPose.SoloBody);
            Assert.NotSame(duoPlayers[0], startGate.DuoPlayers[0]);
            Assert.NotSame(duoPlayers[1], startGate.DuoPlayers[1]);
            Assert.NotSame(soloBody, startGate.SoloBody);
            Assert.NotSame(stopPose.DuoPlayers[0], startGate.DuoPlayers[0]); // обёртки двух поверхностей одного держателя различны
            Assert.NotSame(stopPose.SoloBody, startGate.SoloBody);
        }

        /// <summary>Д6: обёртки поверхности ожидания строятся в конструкторе один раз:
        /// повторные чтения DuoPlayers и SoloBody отдают те же экземпляры.</summary>
        [Fact]
        public void StartGateWrappers_AreBuiltOnce()
        {
            var window = new StubAttemptHost();
            var flow = new StubAttemptFlow();
            var duoPlayers = new[] { new StubAttemptDuoRun(), new StubAttemptDuoRun() };
            var soloBody = new StubAttemptBody();

            var surface = (IAttemptStartGateHost)BuildHost(window, flow, duoPlayers, soloBody);

            Assert.Same(surface.DuoPlayers[0], surface.DuoPlayers[0]);
            Assert.Same(surface.DuoPlayers[1], surface.DuoPlayers[1]);
            Assert.Same(surface.SoloBody, surface.SoloBody);
        }

        /// <summary>Сводка источника позы: без сеанса и суррогатов false, с сеансом сенсора true,
        /// с признаком демонстрации сеанса true, только с демонстрационным кадром true.</summary>
        [Fact]
        public void HasPoseSource_ReflectsSessionAndDemoFlags()
        {
            var window = new StubAttemptHost();
            var flow = new StubAttemptFlow();

            var surface = (IAttemptStartGateHost)BuildHost(window, flow, new[] { new StubAttemptDuoRun(), new StubAttemptDuoRun() }, new StubAttemptBody());
            Assert.False(surface.HasPoseSource); // без сеанса и суррогатов

            window.StartGateSessionDemoValue = true;
            Assert.True(surface.HasPoseSource); // признак демонстрации сеанса
            window.StartGateSessionDemoValue = false;

            window.StartGateDemoFrameValue = StopPoseDemo.Pose();
            Assert.True(surface.HasPoseSource); // только демонстрационный кадр

            window.StartGateDemoFrameValue = null;
            using var session = new PlayerSession("kinect", new FakeSource(), () => null, () => "test");
            window.SessionValue = session; // непустой сеанс сенсора, суррогаты не заданы
            Assert.True(surface.HasPoseSource); // сеанс сенсора
        }

        /// <summary>Держатель на заглушках: ленивые фабрики поверхностей чужих фич и делегаты
        /// ядер в этих фактах не зовутся.</summary>
        private static AttemptOpsHost BuildHost(StubAttemptHost window, StubAttemptFlow flow,
            IAttemptDuoRun[] duoPlayers, IAttemptBody soloBody) =>
            new AttemptOpsHost(window, new PlayState(), new AttemptFlags(flow, window.CarrierStateValue), window.CarrierStateValue,
                window, duoPlayers, soloBody, null, new DispatcherTimer(), flow,
                () => null!, () => null!,
                () => { }, _ => { }, _ => { }, () => { }, () => { }, () => { }, () => { }, () => true, () => { }, () => { });

        /// <summary>Заглушка источника позы: кадры не подаёт (как в соседних тестах).</summary>
        private sealed class FakeSource : IPoseSource
        {
            public string TrackerId => "kinect-sdk-2";
            public SensorInfo Sensor { get; } = new SensorInfo("fake", null, null, null);
            public bool IsAvailable => true;
#pragma warning disable CS0067
            public event Action<SkeletonFrame>? FrameReceived;
#pragma warning restore CS0067
            public void Start()
            {
            }

            public void Stop()
            {
            }

            public void Dispose()
            {
            }
        }
    }
}
