using DanceLab.Capture.Kinect;
using Xunit;

namespace DanceLab.Capture.Tests
{
    /// <summary>
    /// Выбор тела для лица Kinect без сенсора (S132, specs/player/trial-scene-players.md): KinectPoseSource.FaceBindsToBody —
    /// чистое правило привязки лица из OnBodyFrame. FaceBodyId задан — лицо ведёт тело кадра с этим номером при любом
    /// числе людей (количество людей в решении не участвует); не задан — прежнее правило T110n: первое отслеживаемое
    /// тело кадра. Сама перепривязка FaceFrameSource.TrackingId требует сенсора — живьём, пометка «проверить с сенсором».
    /// </summary>
    public class FaceBindingTests
    {
        [Fact]
        public void FaceBodyIdSet_BindsByBodyNumber_AtAnyCount()
        {
            Assert.True(KinectPoseSource.FaceBindsToBody(7, 7, firstTracked: false));
            Assert.True(KinectPoseSource.FaceBindsToBody(7, 7, firstTracked: true));
            Assert.False(KinectPoseSource.FaceBindsToBody(7, 8, firstTracked: true));
        }

        [Fact]
        public void FaceBodyIdNotSet_KeepsFirstTrackedRule()
        {
            Assert.True(KinectPoseSource.FaceBindsToBody(null, 7, firstTracked: true));
            Assert.False(KinectPoseSource.FaceBindsToBody(null, 8, firstTracked: false));
        }
    }
}
