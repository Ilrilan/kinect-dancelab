// T111f8sl19: кадр человека обучения (TutorialUserFrameSource) — демо-кадр регрессии,
// отсутствие ближайшего человека, канонизация ближайшего человека.
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Settings;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Кадр человека обучения (T111f8sl19): демо-кадр регрессии сильнее сенсора
    /// и не зависит от хоста, без ближайшего человека кадра нет, ближайший человек
    /// канонизуется в кадр.</summary>
    public class TutorialUserFrameSourceTests
    {
        /// <summary>Хост с одной позой: проверка пути канонизации (S81).</summary>
        private sealed class PoseHost : ITutorialHost
        {
            private readonly ReconstructedPose? pose;

            internal PoseHost(ReconstructedPose? pose) => this.pose = pose;

            public UiMode UiMode => UiMode.Game;
            public Stage Stage => Stage.PreGame;
            public PlayerSession? Session => null;
            public ProfileStoreState Profiles { get; set; } = ProfileStoreState.Empty;
            public double FloorYm => 0.85;
            public Options Opts => Options.Parse(new[] { "--regress", "pregame" }); // наставник молчит (S6)
            public TuningSettings Tuning => TuningSettings.Default;

            public ReconstructedPose? NearestPoseForGestures() => pose;
        }

        [Fact]
        public void Get_ReturnsDemoFrameAsIs()
        {
            var demo = StopPoseDemo.Pose();
            var source = new TutorialUserFrameSource(new TutorialHostStub());
            Assert.Same(demo, source.Get(demo));
        }

        [Fact]
        public void Get_WithoutNearestPoseReturnsNull()
        {
            var source = new TutorialUserFrameSource(new TutorialHostStub());
            Assert.Null(source.Get(null));
        }

        [Fact]
        public void Get_DemoFrameWinsOverNearestPose()
        {
            var pose = new ReconstructedPose(0, new[]
            {
                new ReconstructedJoint("Head", 0.0, 1.6, 0.0, JointOrigin.Measured, 1.0)
            });
            var demo = StopPoseDemo.Pose();
            var source = new TutorialUserFrameSource(new PoseHost(pose));
            Assert.Same(demo, source.Get(demo));
        }

        [Fact]
        public void Get_CanonicalizesNearestPose()
        {
            var pose = new ReconstructedPose(0, new[]
            {
                new ReconstructedJoint("ShoulderLeft", -0.2, 1.3, 0.0, JointOrigin.Measured, 1.0),
                new ReconstructedJoint("ShoulderRight", 0.2, 1.3, 0.0, JointOrigin.Measured, 1.0),
                new ReconstructedJoint("ElbowLeft", -0.35, 1.0, 0.0, JointOrigin.Measured, 1.0),
                new ReconstructedJoint("ElbowRight", 0.35, 1.0, 0.0, JointOrigin.Measured, 1.0),
                new ReconstructedJoint("WristLeft", -0.35, 0.7, 0.0, JointOrigin.Measured, 1.0),
                new ReconstructedJoint("WristRight", 0.35, 0.7, 0.0, JointOrigin.Measured, 1.0),
                new ReconstructedJoint("HipLeft", -0.1, 0.9, 0.0, JointOrigin.Measured, 1.0),
                new ReconstructedJoint("HipRight", 0.1, 0.9, 0.0, JointOrigin.Measured, 1.0),
                new ReconstructedJoint("KneeLeft", -0.1, 0.5, 0.0, JointOrigin.Measured, 1.0),
                new ReconstructedJoint("KneeRight", 0.1, 0.5, 0.0, JointOrigin.Measured, 1.0),
                new ReconstructedJoint("AnkleLeft", -0.1, 0.1, 0.0, JointOrigin.Measured, 1.0),
                new ReconstructedJoint("AnkleRight", 0.1, 0.1, 0.0, JointOrigin.Measured, 1.0)
            });
            var source = new TutorialUserFrameSource(new PoseHost(pose));
            Assert.NotNull(source.Get(null));
        }
    }
}
