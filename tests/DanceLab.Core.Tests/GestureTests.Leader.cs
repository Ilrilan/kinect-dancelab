using System;
using System.Collections.Generic;
using DanceLab.Core.Canonical;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using Xunit;
using static DanceLab.Core.Tests.GestureTestsHelpers;

namespace DanceLab.Core.Tests
{
    /// <summary>Наставник GestureLeader (S137): поза шага, тексты, поворот корпуса и расписание головы.</summary>
    public class GestureLeaderTests
    {
        [Fact]
        public void Leader_PoseAt_BonesUnitValidAndHeadingThreeQuarter()
        {
            foreach (TutorialStep step in Enum.GetValues(typeof(TutorialStep)))
            {
                var frame = GestureLeader.PoseAt(step, 1.0);
                // три четверти: π + π/4 = 3.92699 (буквально)
                Assert.True(Math.Abs(frame.HeadingRad - 3.92699) <= 0.00001, "heading " + frame.HeadingRad);
                Assert.Equal(CanonicalFrame.BoneCount * 3, frame.Bones.Length);
                for (var i = 0; i < CanonicalFrame.BoneCount; i++)
                {
                    var x = frame.Bones[(i * 3) + 0];
                    var y = frame.Bones[(i * 3) + 1];
                    var z = frame.Bones[(i * 3) + 2];
                    var norm = Math.Sqrt((x * x) + (y * y) + (z * z));
                    Assert.True(Math.Abs(norm - 1.0) <= 1e-9, $"{step} кость {CanonicalFrame.BoneNames[i]}: длина {norm}");
                    Assert.True(frame.BoneValid[i], $"{step} кость {CanonicalFrame.BoneNames[i]}: невалидна");
                }
            }
        }

        [Fact]
        public void Leader_Point_RightArmTowardViewer()
        {
            // наставник повёрнут в три четверти, но правая рука в мире всё равно смотрит на зрителя:
            // ось зрителя равна направлению π, то есть (0, 0, −1); кость переводится в мир системой торса
            foreach (var step in new[] { TutorialStep.Point, TutorialStep.Nod })
            {
                var frame = GestureLeader.PoseAt(step, 1.0);
                var torso = frame.TorsoFrame();
                foreach (var bone in new[] { "uArmR", "lArmR" })
                {
                    var local = frame.Bone(bone)!.Value;
                    var world = (torso.Left * local.X) + (torso.Up * local.Y) + (torso.Forward * local.Z);
                    Assert.True(-world.Z >= 0.9, step + " " + bone + " к зрителю " + (-world.Z));
                }
            }
        }

        /// <summary>Тексты наставника по спеке (specs/player/trial-gesture-menu.md): четыре заголовка
        /// и четыре подсказки — без кольца задержки и удержания, шага задержки в обучении нет;
        /// шаг остановки держит позу четыре секунды (S137, редакция 19.12.2026).</summary>
        [Fact]
        public void Leader_TitlesAndCaptions_MatchSpec()
        {
            Assert.Equal("Наведение", GestureLeader.Title(TutorialStep.Point));
            Assert.Equal("Кивок", GestureLeader.Title(TutorialStep.Nod));
            Assert.Equal("Отмена", GestureLeader.Title(TutorialStep.Shake));
            Assert.Equal("Остановка танца", GestureLeader.Title(TutorialStep.Stop));

            Assert.Equal(
                "Поднимите руку в сторону экрана: появится курсор. Ведите рукой: курсор идёт за рукой, кнопка под курсором подсвечивается.",
                GestureLeader.Caption(TutorialStep.Point));
            Assert.Equal(
                "Доведите курсор до кнопки и кивните: кивок нажимает выбранную кнопку.",
                GestureLeader.Caption(TutorialStep.Nod));
            Assert.Equal(
                "Покачайте головой в стороны: это „нет“ и „назад“.",
                GestureLeader.Caption(TutorialStep.Shake));
            Assert.Equal(
                "Встаньте прямо и поднимите правую руку в сторону: держите позу четыре секунды — так останавливается танец.",
                GestureLeader.Caption(TutorialStep.Stop));

            // кольцо и удержание из подписей убраны
            foreach (TutorialStep step in Enum.GetValues(typeof(TutorialStep)))
            {
                Assert.DoesNotContain("кольц", GestureLeader.Caption(step));
                Assert.DoesNotContain("Удержите", GestureLeader.Caption(step));
                Assert.DoesNotContain("удержива", GestureLeader.Caption(step));
            }
        }

        [Fact]
        public void Leader_BodyTurnedThreeQuarters_RightSideToViewer()
        {
            var frame = GestureLeader.PoseAt(TutorialStep.Point, 1.0);
            var torso = frame.TorsoFrame();

            // тело повёрнуто на 45 градусов: проекция оси взгляда наставника на ось зрителя равна 0.70711 (буквально)
            Assert.True(Math.Abs((-torso.Forward.Z) - 0.70711) <= 0.0001, "ось взгляда к зрителю " + (-torso.Forward.Z));

            // правый бок ближе к зрителю: ось правого плеча направлена к нему (−0.70711 по оси зрителя)
            Assert.True(Math.Abs((-torso.Left.Z) - (-0.70711)) <= 0.0001, "правый бок к зрителю " + (-torso.Left.Z));
        }

        [Fact]
        public void Leader_HeadShift_Schedule()
        {
            var nodEarly = GestureLeader.HeadShift(TutorialStep.Nod, 0.2);
            AssertClose(0.0, nodEarly.XM);
            AssertClose(-0.09, nodEarly.YM);

            var nodLate = GestureLeader.HeadShift(TutorialStep.Nod, 1.0);
            AssertClose(0.0, nodLate.XM);
            AssertClose(0.0, nodLate.YM);

            var shakeRight = GestureLeader.HeadShift(TutorialStep.Shake, 0.2);
            AssertClose(0.10, shakeRight.XM);
            AssertClose(0.0, shakeRight.YM);

            var shakeLeft = GestureLeader.HeadShift(TutorialStep.Shake, 1.2);
            AssertClose(-0.10, shakeLeft.XM);
            AssertClose(0.0, shakeLeft.YM);
        }
    }
}
