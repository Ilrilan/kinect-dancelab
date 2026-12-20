using System;
using System.Collections.Generic;
using DanceLab.Core.Canonical;
using DanceLab.Core.Settings;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Ядро позы остановки (specs/player/trial-dance-flow.md, Contract, тесты): срабатывание через
    /// HoldSec ровно одним кадром Fired, часы трека вдвое медленнее реального времени, сброс счёта
    /// при опускании руки, стойка за десять секунд не срабатывает, движение другой руки ломает
    /// неподвижность, нарушение 0,2 с не сбрасывает и 0,4 с сбрасывает, без человека всё сбрасывается,
    /// поиск интервалов в синтетическом эталоне, демо-кадр StopPoseDemo проходит условие позы.
    /// </summary>
    public class StopPoseTests
    {
        /// <summary>Шаг подачи кадров, секунды (0,25 — точное двоичное число, накопление без дрейфа).</summary>
        private const double Step = 0.25;

        /// <summary>Поза остановки, поданная с нуля (wallSec и trackSec растут одинаково): через HoldSec
        /// ровно один кадр Fired, HoldStartTrackSec равен trackSec первого кадра.</summary>
        [Fact]
        public void PoseFromZeroFiresExactlyOnceAfterHoldSec()
        {
            var tracker = new StopPoseTracker();
            var firedCount = 0;
            var firedAtSec = -1.0;
            var holdStartSec = double.NaN;
            var heldAtFireSec = -1.0;
            for (var k = 0; k <= 24; k++) // 0..6 с
            {
                var t = k * Step;
                var state = tracker.Update(t, t, StopPoseDemo.Pose());
                if (state == StopPoseState.Fired)
                {
                    firedCount++;
                    firedAtSec = t;
                    holdStartSec = tracker.HoldStartTrackSec;
                    heldAtFireSec = tracker.HeldSec;
                }
            }

            Assert.Equal(1, firedCount);
            Assert.Equal(TuningSettings.DefaultHoldSec, firedAtSec, 9);       // через HoldSec реального времени
            Assert.Equal(0.0, holdStartSec, 9);     // часы трека первого кадра
            Assert.Equal(TuningSettings.DefaultHoldSec, heldAtFireSec, 9);
            Assert.Equal(StopPoseState.Fired, tracker.State);
            Assert.Equal(0.0, tracker.HoldStartTrackSec, 9); // отметка осталась после срабатывания
        }

        /// <summary>Часы трека идут вдвое медленнее (trackSec = wallSec / 2): Fired приходит через те же
        /// HoldSec реального времени, HoldStartTrackSec вдвое меньше стартового wallSec.</summary>
        [Fact]
        public void HalfSpeedTrackClockFiresAfterSameRealTime()
        {
            var tracker = new StopPoseTracker();
            var firedCount = 0;
            var firedAtWallSec = -1.0;
            var holdStartTrackSec = double.NaN;
            for (var k = 0; k <= 24; k++) // wall 10..16 с, track 5..8 с
            {
                var wall = 10.0 + (k * Step);
                var state = tracker.Update(wall, wall / 2.0, StopPoseDemo.Pose());
                if (state == StopPoseState.Fired)
                {
                    firedCount++;
                    firedAtWallSec = wall;
                    holdStartTrackSec = tracker.HoldStartTrackSec;
                }
            }

            Assert.Equal(1, firedCount);
            Assert.Equal(10.0 + TuningSettings.DefaultHoldSec, firedAtWallSec, 9); // 10 + HoldSec: те же реальные секунды
            Assert.Equal(5.0, holdStartTrackSec, 9); // вдвое меньше отметки по реальным часам (10 / 2)
            Assert.Equal(StopPoseState.Fired, tracker.State);
        }

        /// <summary>Рука опустилась в середине: счёт начался заново, Fired на HoldSec позже возобновления.</summary>
        [Fact]
        public void ArmDropRestartsHoldCount()
        {
            var tracker = new StopPoseTracker();
            var firedAtSec = -1.0;
            var holdStartSec = double.NaN;
            var firedCount = 0;
            for (var k = 0; k <= 29; k++) // 0..7,25 с
            {
                var t = k * Step;
                var inPose = t <= 2.0 || t >= 3.0; // рука опущена 2,25..2,75 с (дольше GraceSec)
                var frame = inPose ? StopPoseDemo.Pose() : StanceFrame(t);
                if (tracker.Update(t, t, frame) == StopPoseState.Fired)
                {
                    firedCount++;
                    firedAtSec = t;
                    holdStartSec = tracker.HoldStartTrackSec;
                }
            }

            Assert.Equal(1, firedCount);
            Assert.Equal(3.0 + TuningSettings.DefaultHoldSec, firedAtSec, 9);   // возобновление 3,0 + HoldSec: на HoldSec позже
            Assert.Equal(3.0, holdStartSec, 9); // счёт начался заново с кадра возобновления
        }

        /// <summary>Стойка с опущенными руками за десять секунд не даёт Fired.</summary>
        [Fact]
        public void StanceDoesNotFireForTenSeconds()
        {
            var tracker = new StopPoseTracker();
            for (var k = 0; k <= 40; k++) // 0..10 с
            {
                var t = k * Step;
                Assert.NotEqual(StopPoseState.Fired, tracker.Update(t, t, StanceFrame(t)));
            }

            Assert.Equal(StopPoseState.None, tracker.State);
            Assert.True(double.IsNaN(tracker.HoldStartTrackSec));
            Assert.Equal(0.0, tracker.HeldSec, 9);
        }

        /// <summary>Поза с непрерывным движением другой руки больше StillDeg не даёт Fired: попытка
        /// перезапускается раньше HoldSec, пока движение не кончилось.</summary>
        [Fact]
        public void OtherArmMotionBeyondStillDegPreventsFiring()
        {
            var tracker = new StopPoseTracker();
            for (var k = 0; k <= 24; k++) // 0..6 с
            {
                var t = k * Step;
                // Левая рука уходит со 2° до 28° (~4,3°/с): условие позы выполняется (левое ≤ 30°),
                // отклонение от точки отсчёта превышает StillDeg раньше HoldSec.
                var leftDeg = 2.0 + ((26.0 / 6.0) * t);
                Assert.NotEqual(StopPoseState.Fired, tracker.Update(t, t, PoseFrame(t, leftDeg, StopPoseDemo.ArmDeg)));
            }

            Assert.Equal(StopPoseState.Holding, tracker.State);
        }

        /// <summary>Нарушение на 0,2 секунды не сбрасывает счёт: Fired приходит в тот же момент, что и без нарушения.</summary>
        [Fact]
        public void ShortViolationOfTwoTenthsKeepsCount()
        {
            var tracker = new StopPoseTracker();
            var firedAtSec = -1.0;
            var holdStartSec = double.NaN;
            var firedCount = 0;
            var fineStep = 0.1;
            for (var k = 0; k <= 45; k++) // 0..4,5 с
            {
                var t = k * fineStep;
                var inPose = t <= 0.9 || t >= 1.2; // нарушение 1,0..1,1: 0,2 с
                var frame = inPose ? StopPoseDemo.Pose() : StanceFrame(t);
                if (tracker.Update(t, t, frame) == StopPoseState.Fired)
                {
                    firedCount++;
                    firedAtSec = t;
                    holdStartSec = tracker.HoldStartTrackSec;
                }
            }

            Assert.Equal(1, firedCount);
            Assert.Equal(TuningSettings.DefaultHoldSec, firedAtSec, 1);
            Assert.Equal(0.0, holdStartSec, 1);
        }

        /// <summary>Нарушение на 0,4 секунды сбрасывает счёт: новая попытка с кадра возобновления, Fired на HoldSec позже.</summary>
        [Fact]
        public void LongViolationOfFourTenthsResetsCount()
        {
            var tracker = new StopPoseTracker();
            var firedAtSec = -1.0;
            var holdStartSec = double.NaN;
            var firedCount = 0;
            var fineStep = 0.1;
            for (var k = 0; k <= 60; k++) // 0..6,0 с
            {
                var t = k * fineStep;
                var inPose = t <= 0.9 || t >= 1.4; // нарушение 1,0..1,3: 0,4 с
                var frame = inPose ? StopPoseDemo.Pose() : StanceFrame(t);
                if (tracker.Update(t, t, frame) == StopPoseState.Fired)
                {
                    firedCount++;
                    firedAtSec = t;
                    holdStartSec = tracker.HoldStartTrackSec;
                }
            }

            Assert.Equal(1, firedCount);
            Assert.Equal(1.4 + TuningSettings.DefaultHoldSec, firedAtSec, 1);   // возобновление 1,4 + HoldSec
            Assert.Equal(1.4, holdStartSec, 1);
        }

        /// <summary>Без человека дольше GraceSec всё сбрасывается: состояние None, отметка начала NaN, счёт заново.</summary>
        [Fact]
        public void MissingPersonResetsEverything()
        {
            var tracker = new StopPoseTracker();
            var fineStep = 0.1;
            for (var k = 0; k <= 20; k++) // 0..2,0 с позы
            {
                var t = k * fineStep;
                tracker.Update(t, t, StopPoseDemo.Pose());
            }

            Assert.Equal(StopPoseState.Holding, tracker.State);

            double stateTrack = 0;
            for (var k = 21; k <= 25; k++) // человека нет 2,1..2,5 с (дольше GraceSec)
            {
                var t = k * fineStep;
                tracker.Update(t, t, null);
                stateTrack = t;
            }

            Assert.Equal(StopPoseState.None, tracker.State);
            Assert.True(double.IsNaN(tracker.HoldStartTrackSec));
            Assert.Equal(0.0, tracker.HeldSec, 9);
            Assert.True(stateTrack > 0);

            var firedAtSec = -1.0;
            var holdStartSec = double.NaN;
            var firedCount = 0;
            for (var k = 26; k <= 67; k++) // 2,6..6,7 с позы
            {
                var t = k * fineStep;
                if (tracker.Update(t, t, StopPoseDemo.Pose()) == StopPoseState.Fired)
                {
                    firedCount++;
                    firedAtSec = t;
                    holdStartSec = tracker.HoldStartTrackSec;
                }
            }

            Assert.Equal(1, firedCount);
            Assert.Equal(2.6 + TuningSettings.DefaultHoldSec, firedAtSec, 1);   // возобновление 2,6 + HoldSec
            Assert.Equal(2.6, holdStartSec, 1);
        }

        /// <summary>Перемещение корня 0,16 доли длины ноги (меньше StillRootM) неподвижность не нарушает:
        /// счёт идёт, Fired приходит через HoldSec ровно одним кадром.</summary>
        [Fact]
        public void RootShiftWithinStillRootMKeepsHold()
        {
            var tracker = new StopPoseTracker();
            var firedCount = 0;
            var firedAtSec = -1.0;
            for (var k = 0; k <= 24; k++) // 0..6 с
            {
                var t = k * Step;
                // Корень уходит в сторону 0,04 доли длины ноги в секунду: 0,16 к моменту HoldSec,
                // меньше StillRootM, попытка не перезапускается.
                var frame = PoseFrame(t, 8.0, StopPoseDemo.ArmDeg, 0.0, 0.04 * t);
                if (tracker.Update(t, t, frame) == StopPoseState.Fired)
                {
                    firedCount++;
                    firedAtSec = t;
                }
            }

            Assert.Equal(1, firedCount);
            Assert.Equal(TuningSettings.DefaultHoldSec, firedAtSec, 9);
        }

        /// <summary>Перемещение корня больше StillRootM нарушает неподвижность: попытка перезапускается, Fired нет.</summary>
        [Fact]
        public void RootShiftBeyondStillRootMPreventsFiring()
        {
            var tracker = new StopPoseTracker();
            for (var k = 0; k <= 28; k++) // 0..7 с
            {
                var t = k * Step;
                // Корень уходит в сторону 0,08 доли длины ноги в секунду: порог StillRootM 0,18
                // проходится за 2,25 с, раньше HoldSec (2,5 с), и снова после перезапуска.
                var frame = PoseFrame(t, 8.0, StopPoseDemo.ArmDeg, 0.0, 0.08 * t);
                Assert.NotEqual(StopPoseState.Fired, tracker.Update(t, t, frame));
            }

            Assert.Equal(StopPoseState.Holding, tracker.State);
        }

        /// <summary>Демо-кадр StopPoseDemo.Pose() проходит условие позы трекера: все обязательные кости
        /// валидны, basis задан, правое плечо ~45° от вертикали вбок, торс вертикален, ноги у вертикали.</summary>
        [Fact]
        public void DemoPosePassesCondition()
        {
            var frame = StopPoseDemo.Pose();
            Assert.True(frame.HasTorsoBasis);
            foreach (var name in new[] { "uArmR", "uArmL", "thighL", "thighR", "shinL", "shinR" })
            {
                var index = Array.IndexOf(CanonicalFrame.BoneNames, name);
                Assert.True(frame.BoneValid[index], "Кость " + name + " невалидна в демо-кадре");
            }

            var torso = frame.TorsoFrame();
            var vertical = new Vec3(torso.Left.Y, torso.Up.Y, torso.Forward.Y);
            var deg = 180.0 / Math.PI;
            var right = ToVec(frame.Bone("uArmR")!.Value);
            var rightAngleDeg = LineAngleDeg(right, vertical);
            Assert.InRange(rightAngleDeg, 30.0, 65.0);
            Assert.True(Math.Abs(rightAngleDeg - StopPoseDemo.ArmDeg) < 0.5, "правое плечо " + rightAngleDeg);
            Assert.True(-right.X >= 0.5, "плечо не вбок от тела: " + right.X);
            Assert.True(Math.Abs(right.Z) < 0.5, "плечо вперёд/назад: " + right.Z);
            Assert.True(LineAngleDeg(ToVec(frame.Bone("uArmL")!.Value), vertical) <= 30.0);
            Assert.True(Math.Acos(Math.Max(0.0, Math.Min(1.0, torso.Up.Y))) * deg <= 15.0);
            Assert.True(LineAngleDeg(ToVec(frame.Bone("thighL")!.Value), vertical) <= 25.0);
            Assert.True(LineAngleDeg(ToVec(frame.Bone("thighR")!.Value), vertical) <= 25.0);
            Assert.True(LineAngleDeg(ToVec(frame.Bone("shinL")!.Value), vertical) <= 25.0);
            Assert.True(LineAngleDeg(ToVec(frame.Bone("shinR")!.Value), vertical) <= 25.0);

            // И через трекер: демо-кадр срабатывает через HoldSec ровно одним кадром.
            var tracker = new StopPoseTracker();
            var firedCount = 0;
            for (var k = 0; k <= 20; k++) // 0..5 с
            {
                var t = k * Step;
                if (tracker.Update(t, t, StopPoseDemo.Pose()) == StopPoseState.Fired)
                {
                    firedCount++;
                }
            }

            Assert.Equal(1, firedCount);
        }

        /// <summary>Поиск в синтетическом эталоне с интервалом позы 5 секунд: при speed 1 и HoldSec 4
        /// находит интервал длиной 5, при HoldSec 6 не находит; при speed 0,5 и HoldSec 8 находит
        /// (порог 4 секунды трека), при HoldSec 12 не находит.</summary>
        [Theory]
        [InlineData(1.0, 4.0, true)]
        [InlineData(1.0, 6.0, false)]
        [InlineData(0.5, 8.0, true)]
        [InlineData(0.5, 12.0, false)]
        public void SearchOnSyntheticTrack(double speed, double holdSec, bool shouldFind)
        {
            var frames = new List<CanonicalFrame>();
            for (var k = 0; k <= 40; k++) // 0..10 с
            {
                var t = k * Step;
                frames.Add(t >= 2.5 && t <= 7.5 ? PoseFrame(t, 8.0, StopPoseDemo.ArmDeg) : StanceFrame(t));
            }

            var track = new CanonicalTrack(1.0 / Step, 0.83, frames);
            var found = StopPoseSearch.Find(track, new StopPoseParams { HoldSec = holdSec }, speed);
            if (shouldFind)
            {
                var interval = Assert.Single(found);
                Assert.Equal(2.5, interval.FromSec, 9);
                Assert.Equal(7.5, interval.ToSec, 9);
                Assert.Equal(5.0, interval.ToSec - interval.FromSec, 9);
            }
            else
            {
                Assert.Empty(found);
            }
        }

        /// <summary>Кадр стойки: руки вдоль тела на 8° от вертикали, ноги как в стойке, корень на месте.</summary>
        private static CanonicalFrame StanceFrame(double tSec)
        {
            return PoseFrame(tSec, 8.0, 8.0);
        }

        /// <summary>
        /// Кадр в системе торса: левое плечо на leftDeg от вертикали (в сторону левой руки, плюс x),
        /// правое на rightDeg (в сторону правой руки, минус x), предплечья вдоль плеч, ноги чуть врозь
        /// как в стойке RitualDemo; торс вертикален (heading 0, lean 0), корень без сдвига.
        /// </summary>
        private static CanonicalFrame PoseFrame(double tSec, double leftDeg, double rightDeg, double rootForward = 0.0, double rootSide = 0.0)
        {
            var bones = new double[CanonicalFrame.BoneCount * 3];
            SetArm(bones, 0, leftDeg, 1.0);   // uArmL
            SetArm(bones, 1, rightDeg, -1.0); // uArmR
            SetArm(bones, 2, leftDeg, 1.0);   // lArmL
            SetArm(bones, 3, rightDeg, -1.0); // lArmR
            SetLeg(bones, 4, 0.01);           // thighL
            SetLeg(bones, 5, -0.01);          // thighR
            SetLeg(bones, 6, 0.0);            // shinL
            SetLeg(bones, 7, 0.0);            // shinR

            var valid = new bool[CanonicalFrame.BoneCount];
            for (var i = 0; i < valid.Length; i++)
            {
                valid[i] = true;
            }

            return new CanonicalFrame(tSec, bones, valid, 0.0, 0.0, 0.0, rootForward, rootSide, 1.14, 0.0);
        }

        /// <summary>Плечо и предплечье стороны sign на angleDeg от вертикали вниз.</summary>
        private static void SetArm(double[] bones, int index, double angleDeg, double sign)
        {
            var e = angleDeg * Math.PI / 180.0;
            bones[index * 3] = sign * Math.Sin(e);
            bones[(index * 3) + 1] = -Math.Cos(e);
            bones[(index * 3) + 2] = 0.0;
        }

        /// <summary>Кость ноги: направление (x, −1, 0), нормализованное, как бедро стойки (0,01, −0,42).</summary>
        private static void SetLeg(double[] bones, int index, double x)
        {
            var length = Math.Sqrt((x * x) + 1.0);
            bones[index * 3] = x / length;
            bones[(index * 3) + 1] = -1.0 / length;
            bones[(index * 3) + 2] = 0.0;
        }

        private static Vec3 ToVec((double X, double Y, double Z) bone)
        {
            return new Vec3(bone.X, bone.Y, bone.Z);
        }

        /// <summary>Угол с вертикальной прямой, градусы.</summary>
        private static double LineAngleDeg(Vec3 bone, Vec3 vertical)
        {
            return Math.Atan2(Vec3.Cross(bone, vertical).Length, Math.Abs(Vec3.Dot(bone, vertical))) * (180.0 / Math.PI);
        }
    }
}
