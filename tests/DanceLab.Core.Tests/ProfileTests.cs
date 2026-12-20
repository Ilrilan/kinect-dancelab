using System;
using System.Collections.Generic;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Мерки тела, узнавание и профиль (specs/player/trial-pre-game.md, S60-S62, T67): формулы мерок, медиана, среднее, история версий, сходство и выбор профиля.</summary>
    public class ProfileTests
    {
        private static ReconstructedJoint J(string name, double x, double y, double z)
        {
            return new ReconstructedJoint(name, x, y, z, JointOrigin.Measured, 1);
        }

        /// <summary>Полная поза с заданным положением локтей; остальные суставы — стойка из проверки чисел мерок.</summary>
        private static ReconstructedPose PoseWith(double leftElbowX, double leftElbowY, double rightElbowX, double rightElbowY)
        {
            return new ReconstructedPose(0, new List<ReconstructedJoint>
            {
                J("Head", 0, 1.70, 0),
                J("ShoulderLeft", -0.20, 1.40, 0),
                J("ShoulderRight", 0.20, 1.40, 0),
                J("ElbowLeft", leftElbowX, leftElbowY, 0),
                J("ElbowRight", rightElbowX, rightElbowY, 0),
                J("WristLeft", -0.76, 1.40, 0),
                J("WristRight", 0.76, 1.40, 0),
                J("HipLeft", -0.10, 0.90, 0),
                J("HipRight", 0.10, 0.90, 0),
                J("KneeLeft", -0.10, 0.50, 0),
                J("KneeRight", 0.10, 0.50, 0),
                J("AnkleLeft", -0.10, 0.10, 0),
                J("AnkleRight", 0.10, 0.10, 0),
            });
        }

        /// <summary>Мерки напрямую: рост, плечи, таз, руки, ноги, торс, угол.</summary>
        private static BodyMeasures M(double height, double shoulder, double hip, double arm, double leg, double torso, double elev)
        {
            return new BodyMeasures(height, shoulder, hip, arm, leg, torso, elev);
        }

        /// <summary>Все величины растут с шагом step, чтобы медиана отличалась от среднего.</summary>
        private static BodyMeasures Sample(double step)
        {
            return M(1.70 + step, 0.40 + step, 0.20 + step, 0.56 + step, 0.80 + step, 0.50 + step, 90 + step);
        }

        /// <summary>Мерки с теми же пропорциями, что в стойке из проверки чисел.</summary>
        private static BodyMeasures Proportional(double height)
        {
            return M(height, height * 0.40 / 1.70, height * 0.20 / 1.70, height * 0.56 / 1.70, height * 0.80 / 1.70, height * 0.50 / 1.70, 90.0);
        }

        private static BodyMeasures InvalidMeasures()
        {
            return M(double.NaN, 0.40, 0.20, 0.56, 0.80, 0.50, 90);
        }

        private static void AssertInvalid(BodyMeasures m)
        {
            Assert.False(m.IsValid);
            Assert.True(double.IsNaN(m.HeightM));
            Assert.True(double.IsNaN(m.ShoulderM));
            Assert.True(double.IsNaN(m.HipM));
            Assert.True(double.IsNaN(m.ArmM));
            Assert.True(double.IsNaN(m.LegM));
            Assert.True(double.IsNaN(m.TorsoM));
            Assert.True(double.IsNaN(m.ShoulderElevDeg));
        }

        private static void AssertMeasuresEqual(BodyMeasures expected, BodyMeasures actual)
        {
            Assert.Equal(expected.HeightM, actual.HeightM, 10);
            Assert.Equal(expected.ShoulderM, actual.ShoulderM, 10);
            Assert.Equal(expected.HipM, actual.HipM, 10);
            Assert.Equal(expected.ArmM, actual.ArmM, 10);
            Assert.Equal(expected.LegM, actual.LegM, 10);
            Assert.Equal(expected.TorsoM, actual.TorsoM, 10);
            Assert.Equal(expected.ShoulderElevDeg, actual.ShoulderElevDeg, 10);
        }

        /// <summary>Числа мерок стойки: рост, плечи, таз, руки, ноги, торс, угол 90.</summary>
        [Fact]
        public void MeasuresOfStandardPose()
        {
            var measures = BodyMeasures.FromPose(PoseWith(-0.50, 1.40, 0.50, 1.40), 0);
            Assert.True(measures.IsValid);
            Assert.Equal(1.70 + BodyMeasures.HeadTopM, measures.HeightM, 10);

            // Пол на 0.10 выше — рост на 0.10 меньше.
            var raisedFloor = BodyMeasures.FromPose(PoseWith(-0.50, 1.40, 0.50, 1.40), 0.10);
            Assert.True(raisedFloor.IsValid);
            Assert.Equal(1.60 + BodyMeasures.HeadTopM, raisedFloor.HeightM, 10);
            Assert.Equal(0.40, measures.ShoulderM, 10);
            Assert.Equal(0.20, measures.HipM, 10);
            Assert.Equal(0.56, measures.ArmM, 10);
            Assert.Equal(0.80, measures.LegM, 10);
            Assert.Equal(0.50, measures.TorsoM, 10);
            Assert.Equal(90.0, measures.ShoulderElevDeg, 1e-9);
        }

        /// <summary>Угол: руки вдоль тела — 0, руки вверх — 180.</summary>
        [Fact]
        public void ElevationAngleDownAndUp()
        {
            var down = BodyMeasures.FromPose(PoseWith(-0.20, 1.20, 0.20, 1.20), 0);
            Assert.True(down.IsValid);
            Assert.Equal(0.0, down.ShoulderElevDeg, 1e-9);

            var up = BodyMeasures.FromPose(PoseWith(-0.20, 1.60, 0.20, 1.60), 0);
            Assert.True(up.IsValid);
            Assert.Equal(180.0, up.ShoulderElevDeg, 1e-9);
        }

        /// <summary>Разные стороны: левая рука вдоль тела (0), правая горизонтально (90), среднее 45.</summary>
        [Fact]
        public void ElevationAngleAveragesSides()
        {
            var measures = BodyMeasures.FromPose(PoseWith(-0.20, 1.20, 0.50, 1.40), 0);
            Assert.True(measures.IsValid);
            Assert.Equal(45.0, measures.ShoulderElevDeg, 1e-9);
        }

        /// <summary>Нет сустава или он Invalid — мерки невалидны, все числа NaN.</summary>
        [Fact]
        public void MissingOrInvalidJointGivesInvalidMeasures()
        {
            var withoutWrist = new List<ReconstructedJoint>(PoseWith(-0.50, 1.40, 0.50, 1.40).Joints);
            withoutWrist.RemoveAll(j => j.Name == "WristRight");
            AssertInvalid(BodyMeasures.FromPose(new ReconstructedPose(0, withoutWrist), 0));

            var invalidAnkle = new List<ReconstructedJoint>(PoseWith(-0.50, 1.40, 0.50, 1.40).Joints);
            invalidAnkle.RemoveAll(j => j.Name == "AnkleLeft");
            invalidAnkle.Add(new ReconstructedJoint("AnkleLeft", -0.10, 0.10, 0, JointOrigin.Invalid, 0));
            AssertInvalid(BodyMeasures.FromPose(new ReconstructedPose(0, invalidAnkle), 0));
        }

        /// <summary>Медиана: три образца — средний, четыре — среднее двух средних, пустой список — невалидные мерки.</summary>
        [Fact]
        public void MedianTakesMiddleOrMeanOfTwoMiddle()
        {
            var median3 = BodyMeasures.Median(new List<BodyMeasures> { Sample(0.00), Sample(0.02), Sample(0.04) });
            Assert.True(median3.IsValid);
            AssertMeasuresEqual(Sample(0.02), median3);

            var median4 = BodyMeasures.Median(new List<BodyMeasures> { Sample(0.00), Sample(0.02), Sample(0.04), Sample(0.06) });
            Assert.True(median4.IsValid);
            AssertMeasuresEqual(Sample(0.03), median4);

            AssertInvalid(BodyMeasures.Median(new List<BodyMeasures>()));
        }

        /// <summary>Mean: покомпонентно this · (1 − weight) + other · weight; null запрещён.</summary>
        [Fact]
        public void MeanWeightsComponentwise()
        {
            var mean = Sample(0.00).Mean(Sample(0.04), 0.25);
            Assert.True(mean.IsValid);
            AssertMeasuresEqual(Sample(0.01), mean);
            Assert.Throws<ArgumentNullException>(() => Sample(0.00).Mean(null!, 0.5));
        }

        /// <summary>Создание профиля, правки-копии и история из 25 версий до 20 последних.</summary>
        [Fact]
        public void ProfileCreateAndVersionHistory()
        {
            var utc = new DateTime(2026, 12, 15, 12, 0, 0, DateTimeKind.Utc);
            var profile = UserProfile.Create("Танцор", "#7FD3FF", utc);
            Assert.True(Guid.TryParse(profile.Id, out _));
            Assert.Empty(profile.Versions);
            Assert.False(profile.Reference.IsValid);
            Assert.Equal(utc, profile.CreatedUtc);
            Assert.Equal(utc, profile.LastUsedUtc);

            // Правки возвращают копию с заменённым полем.
            var renamed = profile.WithName("Втора");
            Assert.Equal("Втора", renamed.Name);
            Assert.Equal(profile.Id, renamed.Id);
            var recolored = renamed.WithColor("#FFC24A");
            Assert.Equal("#FFC24A", recolored.ColorHex);
            var later = new DateTime(2026, 12, 15, 13, 0, 0, DateTimeKind.Utc);
            var used = recolored.WithLastUsed(later);
            Assert.Equal(later, used.LastUsedUtc);
            Assert.Equal(utc, used.CreatedUtc);

            // Невалидные мерки возвращают тот же экземпляр без изменений.
            var updated = used.WithVersion(Sample(0.00));
            Assert.Same(updated, updated.WithVersion(InvalidMeasures()));

            for (var k = 0; k < 25; k++)
            {
                updated = updated.WithVersion(M(1.60 + (0.01 * k), 0.40, 0.20, 0.56, 0.80, 0.50, 90));
            }

            Assert.Equal(UserProfile.MaxVersions, updated.Versions.Count);
            Assert.Equal(1.60 + (0.01 * 5), updated.Versions[0].HeightM, 10);

            // Reference — среднее ростов версий k = 5..24.
            var sum = 0.0;
            for (var k = 5; k < 25; k++)
            {
                sum += 1.60 + (0.01 * k);
            }

            Assert.Equal(sum / 20, updated.Reference.HeightM, 10);
        }

        /// <summary>TutorialDoneUtc: Create даёт null, Restore читает дату, все With-методы переносят значение, WithTutorialDone ставит дату, не трогая LastUsedUtc, имя и цвет (specs/player/trial-gesture-menu.md, S80, T75).</summary>
        [Fact]
        public void TutorialDonePropagatesAndWithTutorialDoneSets()
        {
            var utc = new DateTime(2026, 12, 15, 12, 0, 0, DateTimeKind.Utc);
            var done = new DateTime(2026, 12, 15, 12, 0, 0, DateTimeKind.Utc);

            Assert.Null(UserProfile.Create("А", "#7FD3FF", utc).TutorialDoneUtc);

            var restored = UserProfile.Restore("44444444-4444-4444-4444-444444444444", "Миша", "#7FD3FF", utc, utc, new BodyMeasures[0], done);
            Assert.Equal(done, restored.TutorialDoneUtc);

            // Все With-методы переносят TutorialDoneUtc.
            var renamed = restored.WithName("Втора");
            Assert.Equal(done, renamed.TutorialDoneUtc);
            var recolored = renamed.WithColor("#FFC24A");
            Assert.Equal(done, recolored.TutorialDoneUtc);
            var used = recolored.WithLastUsed(new DateTime(2026, 12, 15, 13, 0, 0, DateTimeKind.Utc));
            Assert.Equal(done, used.TutorialDoneUtc);
            var versioned = used.WithVersion(M(1.82, 0.39, 0.31, 0.58, 0.92, 0.50, 165.0));
            Assert.Equal(done, versioned.TutorialDoneUtc);

            // WithTutorialDone ставит дату; LastUsedUtc, имя и цвет прежние.
            var finished = versioned.WithTutorialDone(new DateTime(2026, 12, 15, 13, 30, 0, DateTimeKind.Utc));
            Assert.Equal(new DateTime(2026, 12, 15, 13, 30, 0, DateTimeKind.Utc), finished.TutorialDoneUtc);
            Assert.Equal(versioned.LastUsedUtc, finished.LastUsedUtc);
            Assert.Equal("Втора", finished.Name);
            Assert.Equal("#FFC24A", finished.ColorHex);

            // Kind Unspecified приводится к UTC.
            var unspecified = UserProfile.Create("А", "#7FD3FF", utc).WithTutorialDone(new DateTime(2026, 12, 15, 14, 0, 0));
            Assert.Equal(new DateTime(2026, 12, 15, 14, 0, 0, DateTimeKind.Utc), unspecified.TutorialDoneUtc);
        }

        /// <summary>Сходство: одинаковые — 1, рост +0.04 при тех же пропорциях — exp(−0.5), +15 процентов — ниже SuggestAt, невалидные — 0.</summary>
        [Fact]
        public void Similarity()
        {
            var baseM = Sample(0.00);
            Assert.Equal(1.0, ProfileMatcher.Similarity(baseM, baseM), 12);

            // Все мерки масштабированы на 1 + 0.04 / рост: различие только в росте, ровно 0.04.
            var scale = 1.0 + (0.04 / baseM.HeightM);
            var scaled = M(
                baseM.HeightM * scale,
                baseM.ShoulderM * scale,
                baseM.HipM * scale,
                baseM.ArmM * scale,
                baseM.LegM * scale,
                baseM.TorsoM * scale,
                baseM.ShoulderElevDeg);
            Assert.Equal(Math.Exp(-0.5), ProfileMatcher.Similarity(baseM, scaled), 12);

            // Все мерки больше на 15 процентов — сходство ниже порога предложения.
            var bigger = M(
                baseM.HeightM * 1.15,
                baseM.ShoulderM * 1.15,
                baseM.HipM * 1.15,
                baseM.ArmM * 1.15,
                baseM.LegM * 1.15,
                baseM.TorsoM * 1.15,
                baseM.ShoulderElevDeg);
            Assert.True(ProfileMatcher.Similarity(baseM, bigger) < ProfileMatcher.SuggestAt);

            Assert.Equal(0.0, ProfileMatcher.Similarity(InvalidMeasures(), baseM), 12);
            Assert.Equal(0.0, ProfileMatcher.Similarity(baseM, InvalidMeasures()), 12);
        }

        /// <summary>Match: пустой список — null и 0, из двух профилей выбран ближний по росту, невалидные мерки — null и 0.</summary>
        [Fact]
        public void MatchPicksBestProfile()
        {
            var utc = new DateTime(2026, 12, 15, 12, 0, 0, DateTimeKind.Utc);
            var profile170 = UserProfile.Create("Низкий", "#7FD3FF", utc).WithVersion(Proportional(1.70));
            var profile190 = UserProfile.Create("Высокий", "#FFC24A", utc).WithVersion(Proportional(1.90));
            var profiles = new List<UserProfile> { profile170, profile190 };
            var measures = Proportional(1.72);

            var match = ProfileMatcher.Match(measures, profiles);
            Assert.Same(profile170, match.Profile);
            Assert.Equal(ProfileMatcher.Similarity(measures, profile170.Reference), match.Similarity, 12);

            var empty = ProfileMatcher.Match(measures, new List<UserProfile>());
            Assert.Null(empty.Profile);
            Assert.Equal(0.0, empty.Similarity, 12);

            var invalid = ProfileMatcher.Match(InvalidMeasures(), profiles);
            Assert.Null(invalid.Profile);
            Assert.Equal(0.0, invalid.Similarity, 12);
        }

        /// <summary>Restore: прежний id, даты и версии сохраняются, Reference равен среднему версий, null-аргументы запрещены.</summary>
        [Fact]
        public void RestorePreservesIdDatesVersionsAndReference()
        {
            var versions = new[]
            {
                M(1.82, 0.39, 0.31, 0.58, 0.92, 0.50, 165.0),
                M(1.83, 0.40, 0.32, 0.59, 0.93, 0.51, 166.0),
            };
            var created = new DateTime(2026, 12, 14, 9, 0, 0, DateTimeKind.Utc);
            var lastUsed = new DateTime(2026, 12, 15, 10, 30, 0, DateTimeKind.Utc);

            var restored = UserProfile.Restore("44444444-4444-4444-4444-444444444444", "Миша", "#7FD3FF", created, lastUsed, versions);

            Assert.Equal("44444444-4444-4444-4444-444444444444", restored.Id);
            Assert.Equal("Миша", restored.Name);
            Assert.Equal("#7FD3FF", restored.ColorHex);
            Assert.Equal(created, restored.CreatedUtc);
            Assert.Equal(lastUsed, restored.LastUsedUtc);
            Assert.Equal(2, restored.Versions.Count);
            Assert.Equal(1.82, restored.Versions[0].HeightM, 10);
            Assert.Equal(166.0, restored.Versions[1].ShoulderElevDeg, 10);

            // Reference равен среднему версий по каждой величине.
            Assert.Equal((1.82 + 1.83) / 2, restored.Reference.HeightM, 10);
            Assert.Equal((165.0 + 166.0) / 2, restored.Reference.ShoulderElevDeg, 10);

            Assert.Throws<ArgumentNullException>(() => UserProfile.Restore(null!, "Миша", "#7FD3FF", created, lastUsed, versions));
            Assert.Throws<ArgumentNullException>(() => UserProfile.Restore("id", null!, "#7FD3FF", created, lastUsed, versions));
            Assert.Throws<ArgumentNullException>(() => UserProfile.Restore("id", "Миша", null!, created, lastUsed, versions));
            Assert.Throws<ArgumentNullException>(() => UserProfile.Restore("id", "Миша", "#7FD3FF", created, lastUsed, null!));
        }
    }
}
