using System;
using System.Collections.Generic;
using System.Globalization;
using DanceLab.Capture;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.View;
using DanceLab.Player;
using Xunit;
using Xunit.Abstractions;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконная проверка проводки PlayerPicker в окне (specs/player/trial-scene-players.md,
    /// «Окно и захват», S131, T131b1). Чистые функции окна:
    /// - CollectPeople: люди кадра для пикера — корень сырого кадра (глубина — модуль Z, как в
    ///   NearestUserId; X — сырой, без знака экрана), позы нет — мерки null, корня нет — человека нет;
    /// - KnownBuilds: известные сложения — вдвоём по закреплённым профилям, соло по текущему,
    ///   действительных нет — пустой список (правило входа);
    /// - демо-согласованность: мерки демонстрационных поз валидны и сходство с мерками стойки
    ///   RitualDemo.StanceMeasures() не меньше PlayerPicker.PlayerBuildMatchAt.
    /// </summary>
    public class PlayerPickerWiringTests
    {
        private readonly ITestOutputHelper output;

        public PlayerPickerWiringTests(ITestOutputHelper output)
        {
            this.output = output;
        }

        /// <summary>Мерки первого сложения: рост 1,70 м.</summary>
        private static readonly BodyMeasures M = new BodyMeasures(1.70, 0.40, 0.30, 0.55, 0.85, 0.55, 10.0);

        /// <summary>Мерки второго сложения: рост на 15 см больше, плечи шире на 10 %.</summary>
        private static readonly BodyMeasures N = new BodyMeasures(1.85, 0.44, 0.30, 0.55, 0.85, 0.55, 10.0);

        /// <summary>Кадр с одним человеком Kinect: только корневой сустав SpineBase.</summary>
        private static SkeletonFrame FrameWithRoot(int id, double rootX, double rootY, double rootZ)
        {
            return new SkeletonFrame(0, 0, new List<TrackedUser>
            {
                new TrackedUser(id, new List<RawJoint> { new RawJoint("SpineBase", rootX, rootY, rootZ) }),
            });
        }

        [Fact]
        public void DemoPosePersonAt_MeasuresValid_AndSimilarToStanceAtLeastBuildMatch()
        {
            var stance = RitualDemo.StanceMeasures();
            Assert.True(stance.IsValid);
            var min = double.MaxValue;
            foreach (var t in new[] { 0.0, 0.4, 0.8, 1.2, 2.0, 3.0, 4.0 })
            {
                var people = MainWindow.CollectPeople(FrameWithRoot(7, 0.0, 0.95, 2.2), Topology.Kinect, _ => RitualDemo.PoseAt(t), 0.0);
                var person = Assert.Single(people);
                Assert.Equal(7, person.Id);
                var measures = person.Measures;
                Assert.True(measures != null && measures.IsValid,
                    "мерки демо-позы t=" + t.ToString(CultureInfo.InvariantCulture) + " должны быть валидны");
                var similarity = ProfileMatcher.Similarity(measures!, stance);
                min = Math.Min(min, similarity);
                Assert.True(similarity >= PlayerPicker.PlayerBuildMatchAt,
                    "сходство демо-позы t=" + t.ToString(CultureInfo.InvariantCulture) + " со стойкой " + similarity.ToString("0.000", CultureInfo.InvariantCulture));
            }

            output.WriteLine("минимальное сходство мерок демо-поз с RitualDemo.StanceMeasures(): "
                + min.ToString("0.0000", CultureInfo.InvariantCulture));
        }

        [Fact]
        public void CollectPeople_DepthAndOffsetAsNearestUserId_NoPoseMeansNullMeasures()
        {
            var frame = new SkeletonFrame(0, 0, new List<TrackedUser>
            {
                new TrackedUser(1, new List<RawJoint>
                {
                    new RawJoint("SpineBase", 0.3, 0.9, -2.5),
                    new RawJoint("Head", 0.0, 1.7, -2.5),
                }),
                new TrackedUser(2, new List<RawJoint> { new RawJoint("SpineBase", -0.4, 1.0, 1.8) }),
                new TrackedUser(3, new List<RawJoint> { new RawJoint("Head", 0.1, 1.6, 1.2) }), // корня нет
            });
            var people = MainWindow.CollectPeople(frame, Topology.Kinect, _ => null, 0.0);

            // человек без корневого сустава (3) в кадр пикера не идёт
            Assert.Equal(2, people.Count);
            var first = people[0];
            Assert.Equal(1, first.Id);
            Assert.Equal(2.5, first.DepthM, 9); // модуль Z, как в NearestUserId
            Assert.Equal(0.3, first.X, 9); // сырой X сустава, без знака экрана
            Assert.Equal(0.9, first.Y, 9); // высота корня в системе сенсора
            Assert.Null(first.Measures); // позы нет — мерки null
            var second = people[1];
            Assert.Equal(2, second.Id);
            Assert.Equal(1.8, second.DepthM, 9);
            Assert.Equal(-0.4, second.X, 9);
            Assert.Equal(1.0, second.Y, 9);
            Assert.Null(second.Measures);

            // ближайший по модулю Z корня — человек 2 (1,8 м против 2,5 м), как считает NearestUserId
            Assert.Equal(2, NearestByRootDepth(frame, Topology.Kinect));
        }

        /// <summary>То же правило, что NearestUserId окна: минимум модуля Z корневого сустава.</summary>
        private static int NearestByRootDepth(SkeletonFrame frame, string trackerId)
        {
            var root = Topology.Root(trackerId);
            var best = -1;
            var bestZ = double.MaxValue;
            foreach (var u in frame.Users)
            {
                foreach (var j in u.Joints)
                {
                    if (j.Name == root && Math.Abs(j.Z) < bestZ)
                    {
                        bestZ = Math.Abs(j.Z);
                        best = u.Id;
                    }
                }
            }

            return best;
        }

        [Fact]
        public void CollectPeople_NuitrackRootIsWaist_AndPoseGivesValidMeasures()
        {
            var frame = new SkeletonFrame(0, 0, new List<TrackedUser>
            {
                new TrackedUser(5, new List<RawJoint> { new RawJoint("Waist", 0.2, 1.0, 3.0) }),
            });
            var people = MainWindow.CollectPeople(frame, Topology.Nuitrack, _ => RitualDemo.PoseAt(0), 0.0);

            var person = Assert.Single(people);
            Assert.Equal(5, person.Id);
            Assert.Equal(3.0, person.DepthM, 9);
            Assert.Equal(0.2, person.X, 9);
            Assert.Equal(1.0, person.Y, 9);
            Assert.True(person.Measures != null && person.Measures.IsValid);
        }

        [Fact]
        public void KnownBuilds_SoloWithValidProfile_GivesOneBuild()
        {
            var utc = new DateTime(2026, 12, 21, 0, 0, 0, DateTimeKind.Utc);
            var profile = UserProfile.Restore("p1", "Аня", "#112233", utc, utc, new[] { M });
            var builds = MainWindow.KnownBuilds(new UserProfile?[] { null, null }, profile);
            var build = Assert.Single(builds);
            Assert.True(build.IsValid);
            Assert.Equal(M.HeightM, build.HeightM, 9);
            Assert.Equal(M.ShoulderM, build.ShoulderM, 9);
        }

        [Fact]
        public void KnownBuilds_SoloWithoutValidMeasures_GivesEmptyList()
        {
            var utc = new DateTime(2026, 12, 21, 0, 0, 0, DateTimeKind.Utc);
            var fresh = UserProfile.Create("Гость", "#445566", utc); // Reference невалиден
            Assert.Empty(MainWindow.KnownBuilds(new UserProfile?[] { null, null }, fresh));
            Assert.Empty(MainWindow.KnownBuilds(new UserProfile?[] { null, null }, null));
        }

        [Fact]
        public void KnownBuilds_DuoGivesTwoBuildsInSlotOrder()
        {
            var utc = new DateTime(2026, 12, 21, 0, 0, 0, DateTimeKind.Utc);
            var left = UserProfile.Restore("l", "Аня", "#112233", utc, utc, new[] { M });
            var right = UserProfile.Restore("r", "Гость", "#445566", utc, utc, new[] { N });
            var builds = MainWindow.KnownBuilds(new UserProfile?[] { left, right }, left);
            Assert.Equal(2, builds.Count);
            Assert.Equal(M.HeightM, builds[0].HeightM, 9);
            Assert.Equal(N.HeightM, builds[1].HeightM, 9);
        }
    }
}
