using System;
using System.Collections.Generic;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Подтверждение ногой (specs/player/trial-gesture-menu-confirmation.md, S153, T153a):
    /// чистый FootConfirmTracker без окна, 30 кадров в секунду (тик 1/30 с, как в
    /// GestureTests). Позы — GestureDemo.Stance и GestureDemo.WithFootOut: в стойке
    /// выдвижение SpineBase.Z − Ankle.Z равно 0, WithFootOut на metres даёт выдвижение
    /// ровно metres. Номера кадров выведены из правила: удержание FootOutHoldSec 1,2 с —
    /// подтверждение на 36-м кадре непрерывного выдвижения (36/30 = 1,2). Кадры с
    /// неотслеженными суставами накопление не растят (контракт): при «предполагаемом»
    /// голеностопе в каждом третьем кадре накопление добирает до 1,2 с на 53-м кадре (36
    /// отслеженных кадров), в каждом втором — только на 72-м (2,4 с), поэтому в том же
    /// окне 60 кадров (2,0 с), где треть кадров даёт подтверждение, половина — не даёт.
    /// </summary>
    public class FootConfirmTests
    {
        /// <summary>Кадры подаются шагом 1/30 с.</summary>
        private const double Step = 1.0 / 30.0;

        /// <summary>Выдвижение для фактов «нога выдвинута», метры (больше FootOutMinM 0,25).</summary>
        private const double OutM = 0.30;

        [Fact]
        public void RightLeg_Hold1200ms_OneConfirmUntilReturned_SecondAfterReturn()
        {
            var tracker = new FootConfirmTracker();
            var outPose = GestureDemo.WithFootOut(GestureDemo.Stance(), FootSide.Right, OutM);
            var restPose = GestureDemo.Stance();

            // 35 кадров выдвижения — подтверждения ещё нет (35/30 < 1,2).
            for (var i = 1; i <= 35; i++)
            {
                tracker.Update(Step, outPose);
            }

            Assert.Equal(0, tracker.ConfirmCount);
            Assert.Equal(FootSide.Right, tracker.FootOut);
            Assert.Equal(OutM, tracker.FootOutM, 9);

            // 36-й кадр: 36/30 = 1,2 с непрерывного выдвижения — подтверждение.
            tracker.Update(Step, outPose);
            Assert.Equal(1, tracker.ConfirmCount);
            Assert.Equal(FootSide.Right, tracker.LastConfirm);

            // Нога остаётся выдвинутой до 3 с — повторных подтверждений нет.
            for (var i = 37; i <= 90; i++)
            {
                tracker.Update(Step, outPose);
            }

            Assert.Equal(1, tracker.ConfirmCount);

            // Возврат: выдвижение 0 меньше FootRestM — подтверждение взводится заново.
            for (var i = 91; i <= 100; i++)
            {
                tracker.Update(Step, restPose);
            }

            Assert.Equal(FootSide.None, tracker.FootOut);
            Assert.Equal(0.0, tracker.FootOutM, 9);

            // Новое выдвижение: второе подтверждение — через полное удержание (кадр 136).
            for (var i = 101; i <= 135; i++)
            {
                tracker.Update(Step, outPose);
            }

            Assert.Equal(1, tracker.ConfirmCount);
            tracker.Update(Step, outPose);
            Assert.Equal(2, tracker.ConfirmCount);
            Assert.Equal(FootSide.Right, tracker.LastConfirm);
        }

        [Fact]
        public void LeftLeg_Hold1200ms_ConfirmsWithSideLeft()
        {
            var tracker = new FootConfirmTracker();
            var outPose = GestureDemo.WithFootOut(GestureDemo.Stance(), FootSide.Left, OutM);
            var restPose = GestureDemo.Stance();

            for (var i = 1; i <= 35; i++)
            {
                tracker.Update(Step, outPose);
            }

            Assert.Equal(0, tracker.ConfirmCount);
            Assert.Equal(FootSide.Left, tracker.FootOut);

            tracker.Update(Step, outPose);
            Assert.Equal(1, tracker.ConfirmCount);
            Assert.Equal(FootSide.Left, tracker.LastConfirm);

            // Только одно, пока нога не возвращена; после возврата — второе.
            for (var i = 37; i <= 90; i++)
            {
                tracker.Update(Step, outPose);
            }

            Assert.Equal(1, tracker.ConfirmCount);

            for (var i = 91; i <= 100; i++)
            {
                tracker.Update(Step, restPose);
            }

            for (var i = 101; i <= 136; i++)
            {
                tracker.Update(Step, outPose);
            }

            Assert.Equal(2, tracker.ConfirmCount);
            Assert.Equal(FootSide.Left, tracker.LastConfirm);
        }

        [Fact]
        public void BelowThreshold_NothingInThreeSeconds()
        {
            var tracker = new FootConfirmTracker();
            var pose = GestureDemo.WithFootOut(GestureDemo.Stance(), FootSide.Right, 0.20);

            for (var i = 1; i <= 90; i++)
            {
                tracker.Update(Step, pose);
            }

            Assert.Equal(0, tracker.ConfirmCount);
            Assert.Equal(FootSide.None, tracker.FootOut);
            Assert.Equal(0.0, tracker.FootOutM, 9);
        }

        [Fact]
        public void BothLegsOut_Nothing()
        {
            var tracker = new FootConfirmTracker();
            var stance = GestureDemo.Stance();
            var pose = GestureDemo.WithFootOut(GestureDemo.WithFootOut(stance, FootSide.Right, OutM), FootSide.Left, OutM);

            for (var i = 1; i <= 90; i++)
            {
                tracker.Update(Step, pose);
            }

            Assert.Equal(0, tracker.ConfirmCount);
            Assert.Equal(FootSide.None, tracker.FootOut);
        }

        [Fact]
        public void ShortStepAndBack_Nothing_AccumulationStartsOver()
        {
            var tracker = new FootConfirmTracker();
            var outPose = GestureDemo.WithFootOut(GestureDemo.Stance(), FootSide.Right, OutM);
            var restPose = GestureDemo.Stance();

            // Выдвижение на 0,5 с и возврат — ничего.
            for (var i = 1; i <= 15; i++)
            {
                tracker.Update(Step, outPose);
            }

            Assert.Equal(0, tracker.ConfirmCount);

            for (var i = 16; i <= 25; i++)
            {
                tracker.Update(Step, restPose);
            }

            Assert.Equal(FootSide.None, tracker.FootOut);

            // Новое выдвижение: накопление начинается заново — 21-й кадр второй попытки
            // (в сумме с первой было бы 36) ещё без подтверждения.
            for (var i = 26; i <= 46; i++)
            {
                tracker.Update(Step, outPose);
            }

            Assert.Equal(0, tracker.ConfirmCount);

            // 36-й кадр второй попытки (кадр 61) — подтверждение.
            for (var i = 47; i <= 60; i++)
            {
                tracker.Update(Step, outPose);
            }

            Assert.Equal(0, tracker.ConfirmCount);
            tracker.Update(Step, outPose);
            Assert.Equal(1, tracker.ConfirmCount);
        }

        [Fact]
        public void PersonLostMidHold_AccumulationReset_ConfirmAFullHoldLater()
        {
            var tracker = new FootConfirmTracker();
            var outPose = GestureDemo.WithFootOut(GestureDemo.Stance(), FootSide.Right, OutM);

            // 18 кадров выдвижения (0,6 с), затем 18 кадров без человека (0,6 с).
            for (var i = 1; i <= 18; i++)
            {
                tracker.Update(Step, outPose);
            }

            for (var i = 19; i <= 36; i++)
            {
                tracker.Update(Step, null);
            }

            Assert.Equal(FootSide.None, tracker.FootOut);
            Assert.Equal(0.0, tracker.FootOutM, 9);

            // Человек вернулся, нога снова выдвинута: накопление с нуля — подтверждение
            // только через полное удержание, на 36-м кадре после возврата (кадр 72), то есть
            // на целый удержание (36 кадров) позже, чем без пропажи (кадр 36).
            for (var i = 37; i <= 71; i++)
            {
                tracker.Update(Step, outPose);
            }

            Assert.Equal(0, tracker.ConfirmCount);
            tracker.Update(Step, outPose);
            Assert.Equal(1, tracker.ConfirmCount);
        }

        [Fact]
        public void EveryThirdFrameReconstructedAnkle_ConfirmsOnTime()
        {
            var tracker = new FootConfirmTracker();
            var trackedPose = GestureDemo.WithFootOut(GestureDemo.Stance(), FootSide.Right, OutM);
            var untrackedPose = WithAnkleOrigin(trackedPose, "AnkleRight", JointOrigin.Reconstructed);

            // Голеностоп «предполагаемый» в каждом третьем кадре: серия короче трети
            // удержания, накопление замораживается на таких кадрах и растёт на отслеженных.
            for (var i = 1; i <= 52; i++)
            {
                tracker.Update(Step, i % 3 == 0 ? untrackedPose : trackedPose);
            }

            Assert.Equal(0, tracker.ConfirmCount);

            // Кадр 53 — 36-й отслеженный кадр: накопление добрало до 1,2 с, подтверждение.
            tracker.Update(Step, trackedPose);
            Assert.Equal(1, tracker.ConfirmCount);
            Assert.Equal(FootSide.Right, tracker.LastConfirm);

            // Дальше новых подтверждений нет, серии «предполагаемых» кадров накопление не обнуляют.
            for (var i = 54; i <= 60; i++)
            {
                tracker.Update(Step, i % 3 == 0 ? untrackedPose : trackedPose);
            }

            Assert.Equal(1, tracker.ConfirmCount);
        }

        [Fact]
        public void EverySecondFrameReconstructedAnkle_DoesNotConfirmInSameWindow()
        {
            var tracker = new FootConfirmTracker();
            var trackedPose = GestureDemo.WithFootOut(GestureDemo.Stance(), FootSide.Right, OutM);
            var untrackedPose = WithAnkleOrigin(trackedPose, "AnkleRight", JointOrigin.Reconstructed);

            // Голеностоп «предполагаемый» в каждом втором кадре: накопление растёт только на
            // отслеженных кадрах и добрало бы до 1,2 с лишь на 72-м кадре (2,4 с). В том же
            // окне 60 кадров (2,0 с), в котором «каждый третий» подтверждается на 53-м,
            // подтверждения нет.
            for (var i = 1; i <= 60; i++)
            {
                tracker.Update(Step, i % 2 == 0 ? untrackedPose : trackedPose);
            }

            Assert.Equal(0, tracker.ConfirmCount);
            Assert.Equal(FootSide.Right, tracker.FootOut);
        }

        [Fact]
        public void PoseWithoutLegJoints_Nothing()
        {
            var tracker = new FootConfirmTracker();
            var pose = WithoutLegs(GestureDemo.Stance());

            for (var i = 1; i <= 90; i++)
            {
                tracker.Update(Step, pose);
            }

            Assert.Equal(0, tracker.ConfirmCount);
            Assert.Equal(FootSide.None, tracker.FootOut);
            Assert.Equal(0.0, tracker.FootOutM, 9);
        }

        [Fact]
        public void Reset_ClearsEverythingIncludingConfirmCount()
        {
            var tracker = new FootConfirmTracker();
            var outPose = GestureDemo.WithFootOut(GestureDemo.Stance(), FootSide.Right, OutM);

            // Подтверждение состояло.
            for (var i = 1; i <= 36; i++)
            {
                tracker.Update(Step, outPose);
            }

            Assert.Equal(1, tracker.ConfirmCount);
            Assert.Equal(FootSide.Right, tracker.LastConfirm);
            Assert.Equal(FootSide.Right, tracker.FootOut);

            tracker.Reset();
            Assert.Equal(0, tracker.ConfirmCount);
            Assert.Equal(FootSide.None, tracker.LastConfirm);
            Assert.Equal(FootSide.None, tracker.FootOut);
            Assert.Equal(0.0, tracker.FootOutM, 9);

            // После Reset накопление с нуля: 35 кадров — нет, 36-й — подтверждение.
            for (var i = 1; i <= 35; i++)
            {
                tracker.Update(Step, outPose);
            }

            Assert.Equal(0, tracker.ConfirmCount);
            tracker.Update(Step, outPose);
            Assert.Equal(1, tracker.ConfirmCount);
            Assert.Equal(FootSide.Right, tracker.LastConfirm);
        }

        [Fact]
        public void NuitrackJointNames_ConfirmsSameAsKinectNames()
        {
            // Позы от Nuitrack приходят с именами трекера (Waist, RightAnkle, LeftAnkle —
            // T153b): жест распознаётся так же, как с Kinect-именами — подтверждение через
            // 1,2 с со стороной Right, одно до возврата ноги, второе после возврата.
            var tracker = new FootConfirmTracker();
            var outPose = WithNuitrackNames(GestureDemo.WithFootOut(GestureDemo.Stance(), FootSide.Right, OutM));
            var restPose = WithNuitrackNames(GestureDemo.Stance());

            for (var i = 1; i <= 35; i++)
            {
                tracker.Update(Step, outPose);
            }

            Assert.Equal(0, tracker.ConfirmCount);
            Assert.Equal(FootSide.Right, tracker.FootOut);
            Assert.Equal(OutM, tracker.FootOutM, 9);

            tracker.Update(Step, outPose);
            Assert.Equal(1, tracker.ConfirmCount);
            Assert.Equal(FootSide.Right, tracker.LastConfirm);

            for (var i = 37; i <= 90; i++)
            {
                tracker.Update(Step, outPose);
            }

            Assert.Equal(1, tracker.ConfirmCount);

            for (var i = 91; i <= 100; i++)
            {
                tracker.Update(Step, restPose);
            }

            for (var i = 101; i <= 135; i++)
            {
                tracker.Update(Step, outPose);
            }

            Assert.Equal(1, tracker.ConfirmCount);
            tracker.Update(Step, outPose);
            Assert.Equal(2, tracker.ConfirmCount);
            Assert.Equal(FootSide.Right, tracker.LastConfirm);
        }

        [Fact]
        public void ReturnThroughTransientZone_RearmsConfirm_NewExtensionConfirms()
        {
            var tracker = new FootConfirmTracker();
            var outPose = GestureDemo.WithFootOut(GestureDemo.Stance(), FootSide.Right, OutM);
            var transientPose = GestureDemo.WithFootOut(GestureDemo.Stance(), FootSide.Right, 0.15);
            var restPose = GestureDemo.Stance();

            // Подтверждение состояло.
            for (var i = 1; i <= 36; i++)
            {
                tracker.Update(Step, outPose);
            }

            Assert.Equal(1, tracker.ConfirmCount);

            // Промежуточная зона (выдвижение 0,15 — между FootRestM и FootOutMinM):
            // непрерывность нарушена, но нога ещё не возвращена — взвода нет.
            for (var i = 1; i <= 5; i++)
            {
                tracker.Update(Step, transientPose);
            }

            Assert.Equal(FootSide.None, tracker.FootOut);
            Assert.Equal(1, tracker.ConfirmCount);

            // Возврат ниже FootRestM — подтверждение взводится заново.
            for (var i = 1; i <= 5; i++)
            {
                tracker.Update(Step, restPose);
            }

            Assert.Equal(FootSide.None, tracker.FootOut);

            // Новое выдвижение: второе подтверждение через полное удержание (36-й кадр).
            for (var i = 1; i <= 35; i++)
            {
                tracker.Update(Step, outPose);
            }

            Assert.Equal(1, tracker.ConfirmCount);
            tracker.Update(Step, outPose);
            Assert.Equal(2, tracker.ConfirmCount);
            Assert.Equal(FootSide.Right, tracker.LastConfirm);
        }

        /// <summary>Копия позы с заменой происхождения одного сустава (для «предполагаемого» голеностопа).</summary>
        private static ReconstructedPose WithAnkleOrigin(ReconstructedPose pose, string name, JointOrigin origin)
        {
            var joints = new List<ReconstructedJoint>(pose.Joints.Count);
            foreach (var joint in pose.Joints)
            {
                if (joint.Name == name)
                {
                    joints.Add(new ReconstructedJoint(joint.Name, joint.X, joint.Y, joint.Z, origin, joint.Confidence));
                }
                else
                {
                    joints.Add(joint);
                }
            }

            return new ReconstructedPose(pose.DeviceTimeUs, joints);
        }

        /// <summary>Копия позы с именами суставов таза и ног в нейминге Nuitrack (Waist,
        /// RightKnee, RightAnkle, RightFoot и слева так же) — как отдаёт реконструкция Nuitrack.</summary>
        private static ReconstructedPose WithNuitrackNames(ReconstructedPose pose)
        {
            var renamed = new Dictionary<string, string>
            {
                ["SpineBase"] = "Waist",
                ["KneeLeft"] = "LeftKnee",
                ["AnkleLeft"] = "LeftAnkle",
                ["FootLeft"] = "LeftFoot",
                ["KneeRight"] = "RightKnee",
                ["AnkleRight"] = "RightAnkle",
                ["FootRight"] = "RightFoot",
            };
            var joints = new List<ReconstructedJoint>(pose.Joints.Count);
            foreach (var joint in pose.Joints)
            {
                joints.Add(renamed.TryGetValue(joint.Name, out var name)
                    ? new ReconstructedJoint(name, joint.X, joint.Y, joint.Z, joint.Origin, joint.Confidence)
                    : joint);
            }

            return new ReconstructedPose(pose.DeviceTimeUs, joints);
        }

        /// <summary>Копия стойки без суставов ног: бёдра, колени, голеностопы и стопы удалены.</summary>
        private static ReconstructedPose WithoutLegs(ReconstructedPose pose)
        {
            var joints = new List<ReconstructedJoint>(pose.Joints.Count);
            foreach (var joint in pose.Joints)
            {
                var legs = joint.Name.StartsWith("Hip", StringComparison.Ordinal)
                    || joint.Name.StartsWith("Knee", StringComparison.Ordinal)
                    || joint.Name.StartsWith("Ankle", StringComparison.Ordinal)
                    || joint.Name.StartsWith("Foot", StringComparison.Ordinal);
                if (!legs)
                {
                    joints.Add(joint);
                }
            }

            return new ReconstructedPose(pose.DeviceTimeUs, joints);
        }
    }
}
