using System.Collections.Generic;
using DanceLab.Capture;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.View;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Поверхность CapturePeople (T111f8sl5): люди кадра для пикера и ближайший пользователь,
    /// чистые функции над SkeletonFrame, вынесенные из MainWindow.Capture.cs:
    /// - NearestUserId: ближайший по модулю Z корневого сустава трекера; корня нет — -1;
    /// - CollectPeople: глубина — модуль Z корня, X/Y сырые; корня нет — человека нет,
    ///   позы нет — мерки null, поза есть — мерки по BodyMeasures.FromPose с полом сцены.
    /// </summary>
    public class CapturePeopleTests
    {
        /// <summary>Кадр с одним человеком и его суставами.</summary>
        private static SkeletonFrame FrameOne(int id, params RawJoint[] joints)
        {
            return new SkeletonFrame(0, 0, new List<TrackedUser> { new TrackedUser(id, new List<RawJoint>(joints)) });
        }

        [Fact]
        public void NearestUserId_Kinect_PicksMinModuleZOfRootJoint()
        {
            var frame = new SkeletonFrame(0, 0, new List<TrackedUser>
            {
                new TrackedUser(1, new List<RawJoint>
                {
                    new RawJoint("SpineBase", 0.3, 0.9, -2.5),
                    new RawJoint("Head", 0.0, 1.7, -0.1), // не корень — на выбор не влияет
                }),
                new TrackedUser(2, new List<RawJoint> { new RawJoint("SpineBase", -0.4, 1.0, 1.8) }),
            });

            Assert.Equal(2, CapturePeople.NearestUserId(frame, Topology.Kinect));
        }

        [Fact]
        public void NearestUserId_NoRootJoint_ReturnsMinusOne()
        {
            var frame = FrameOne(3, new RawJoint("Head", 0.1, 1.6, 1.2));

            Assert.Equal(-1, CapturePeople.NearestUserId(frame, Topology.Kinect));
        }

        [Fact]
        public void NearestUserId_Nuitrack_RootIsWaist()
        {
            var frame = new SkeletonFrame(0, 0, new List<TrackedUser>
            {
                new TrackedUser(1, new List<RawJoint>
                {
                    new RawJoint("Waist", 0.0, 1.0, 3.0),
                    new RawJoint("Head", 0.0, 1.6, 0.2), // голова не корень nuitrack — не влияет
                }),
                new TrackedUser(2, new List<RawJoint> { new RawJoint("Waist", 0.0, 1.0, 1.0) }),
            });

            Assert.Equal(2, CapturePeople.NearestUserId(frame, Topology.Nuitrack));
        }

        [Fact]
        public void CollectPeople_DepthIsModuleZ_XyRaw_NoRootSkipped_NoPoseMeansNullMeasures()
        {
            var frame = new SkeletonFrame(0, 0, new List<TrackedUser>
            {
                new TrackedUser(1, new List<RawJoint> { new RawJoint("SpineBase", 0.3, 0.9, -2.5) }),
                new TrackedUser(3, new List<RawJoint> { new RawJoint("Head", 0.1, 1.6, 1.2) }), // корня нет
            });

            var people = CapturePeople.CollectPeople(frame, Topology.Kinect, _ => null, 0.0);

            var person = Assert.Single(people);
            Assert.Equal(1, person.Id);
            Assert.Equal(2.5, person.DepthM, 9); // модуль Z
            Assert.Equal(0.3, person.X, 9); // сырой X
            Assert.Equal(0.9, person.Y, 9);
            Assert.Null(person.Measures); // позы нет — мерки null
        }

        [Fact]
        public void CollectPeople_PoseFromPoseOf_GivesValidMeasures()
        {
            var frame = FrameOne(5, new RawJoint("SpineBase", 0.2, 1.0, 3.0));

            var people = CapturePeople.CollectPeople(frame, Topology.Kinect, _ => RitualDemo.PoseAt(0), 0.0);

            var person = Assert.Single(people);
            Assert.Equal(3.0, person.DepthM, 9);
            Assert.True(person.Measures != null && person.Measures.IsValid);
        }
    }
}
