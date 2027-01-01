using System;
using DanceLab.Capture;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Частичная часть PlayerSessionFaceTests: тесты способности источника позы из T112s-a3.
    /// Сеттер FaceBodyId пишет номер в источник с умением IFaceBodyIdSource; источник без умения
    /// пропускается без исключения. Окно не создаётся, сенсор не нужен.
    /// </summary>
    public partial class PlayerSessionFaceTests
    {
        [Fact]
        public void FaceBodyId_SetterWritesCapabilitySource_AndSkipsSourceWithoutAbility()
        {
            // заглушка с умением: сеттер сессии пишет номер в источник через IFaceBodyIdSource (T112s-a3).
            var capable = new FaceCapableSource();
            using var session = new PlayerSession("kinect", capable, () => null, () => "test");
            session.FaceBodyId = PlayerId;
            Assert.Equal(PlayerId, capable.FaceBodyId);

            // заглушка без умения: FakeSource запечатан и способность не реализует, сеттер не пишет
            // никуда и не бросает (как Nuitrack и запись); само отсутствие умения гарантирует компилятор.
            var plain = new FakeSource();
            using var session2 = new PlayerSession("kinect", plain, () => null, () => "test");
            session2.FaceBodyId = PlayerId;
            Assert.Equal(PlayerId, session2.FaceBodyId);
        }

        /// <summary>Заглушка с умением лица (IFaceBodyIdSource): сеттер сессии пишет номер сюда.</summary>
        private sealed class FaceCapableSource : IPoseSource, IFaceBodyIdSource
        {
            public string TrackerId => "kinect-sdk-2";

            public SensorInfo Sensor { get; } = new SensorInfo("fake", null, null, null);

            public bool IsAvailable => true;

            public int? FaceBodyId { get; set; }

            public event Action<SkeletonFrame>? FrameReceived;

            public void Start()
            {
            }

            public void Stop()
            {
            }

            public void Dispose()
            {
            }

            public void Push(SkeletonFrame frame)
            {
                FrameReceived?.Invoke(frame);
            }
        }
    }
}
