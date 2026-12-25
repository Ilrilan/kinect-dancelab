// T111f8h: правило ожидания начальной позы (S105): имена конечностей, у которых хоть одна кость
// отклоняется больше мёртвой зоны, — не больше трёх, в порядке словаря; плечо и предплечье
// одной руки, бедро и голень одной ноги — одно имя. Сравнение строится AttemptComparer.Compare
// на канонических кадрах: ровный кадр — все кости направлены (0,-1,0), отклонённая кость —
// поворот вокруг X; граница зоны — направление (1,0,0) против (0,-1,0), угол ровно π/2.

using System;
using DanceLab.Core.Canonical;
using DanceLab.Core.Play;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Правило StartGateRule (specs/player/dance-flow.md, S105, T111f8h): отклонение
    /// одной кости правой руки — имя «Правая рука», кости одной конечности — одно имя, при
    /// отклонении всех четырёх — три имени в порядке словаря, отклонение ровно равно зоне —
    /// имени нет (больше — есть), без отклонений — пустой список.
    /// </summary>
    public class StartGateRuleTests
    {
        /// <summary>Мёртвая зона по умолчанию ScoringParams (0,35 рад).</summary>
        private const double DeadZone = 0.35;

        /// <summary>Поворот кости вокруг X больше мёртвой зоны (0,5 рад).</summary>
        private const double Tilt = 0.5;

        /// <summary>Кадр: кость i направлена (0,-1,0); кости из списка turned повёрнуты на Tilt
        /// вокруг X (направление (0,-cos Tilt, sin Tilt)).</summary>
        private static CanonicalFrame Frame(params int[] turned)
        {
            var bones = new double[CanonicalFrame.BoneCount * 3];
            var valid = new bool[CanonicalFrame.BoneCount];
            for (var i = 0; i < CanonicalFrame.BoneCount; i++)
            {
                var angle = Array.IndexOf(turned, i) >= 0 ? Tilt : 0.0;
                bones[i * 3] = 0.0;
                bones[(i * 3) + 1] = -Math.Cos(angle);
                bones[(i * 3) + 2] = Math.Sin(angle);
                valid[i] = true;
            }

            return new CanonicalFrame(0.0, bones, valid, 0, 0, 0, 0, 0, 0, 0);
        }

        /// <summary>Кадр, у кости bone направление (x, y, z), остальные — (0,-1,0): для точной
        /// границы мёртвой зоны.</summary>
        private static CanonicalFrame Bone(int bone, double x, double y, double z)
        {
            var bones = new double[CanonicalFrame.BoneCount * 3];
            var valid = new bool[CanonicalFrame.BoneCount];
            for (var i = 0; i < CanonicalFrame.BoneCount; i++)
            {
                bones[i * 3] = i == bone ? x : 0.0;
                bones[(i * 3) + 1] = i == bone ? y : -1.0;
                bones[(i * 3) + 2] = i == bone ? z : 0.0;
                valid[i] = true;
            }

            return new CanonicalFrame(0.0, bones, valid, 0, 0, 0, 0, 0, 0, 0);
        }

        /// <summary>Отклонение одной кости правой руки (uArmR, индекс 1) больше зоны — имя «Правая рука».</summary>
        [Fact]
        public void OneBoneOfRightArm_RightArmName()
        {
            var comparison = AttemptComparer.Compare(Frame(), Frame(1));
            Assert.Equal(new[] { "Правая рука" }, StartGateRule.MismatchedLimbs(comparison, DeadZone));
        }

        /// <summary>Обе кости одной конечности (uArmR и lArmR) — одно имя: рука одна.</summary>
        [Fact]
        public void BothBonesOfOneLimb_SingleName()
        {
            var comparison = AttemptComparer.Compare(Frame(), Frame(1, 3));
            Assert.Equal(new[] { "Правая рука" }, StartGateRule.MismatchedLimbs(comparison, DeadZone));
        }

        /// <summary>Отклонение всех четырёх конечностей — не больше трёх имён, в порядке словаря.</summary>
        [Fact]
        public void AllFourLimbs_AtMostThreeNames_InDictionaryOrder()
        {
            var comparison = AttemptComparer.Compare(Frame(), Frame(0, 1, 2, 3, 4, 5, 6, 7));
            Assert.Equal(new[] { "Правая рука", "Левая рука", "Правая нога" }, StartGateRule.MismatchedLimbs(comparison, DeadZone));
        }

        /// <summary>Граница мёртвой зоны: отклонение ровно равно зоне — имени нет; больше — есть.
        /// Направление (1,0,0) против (0,-1,0): угол ровно π/2 (Atan2(1, 0)), без ошибки округления.</summary>
        [Fact]
        public void DeadZoneBoundary_ExactlyAt_NoName_Above_Name()
        {
            var comparison = AttemptComparer.Compare(Frame(), Bone(1, 1.0, 0.0, 0.0));
            Assert.Empty(StartGateRule.MismatchedLimbs(comparison, Math.PI / 2));
            Assert.Equal(new[] { "Правая рука" }, StartGateRule.MismatchedLimbs(comparison, 1.5));
        }

        /// <summary>Без отклонений — пустой список.</summary>
        [Fact]
        public void NoDeviations_EmptyList()
        {
            var comparison = AttemptComparer.Compare(Frame(), Frame());
            Assert.Empty(StartGateRule.MismatchedLimbs(comparison, DeadZone));
        }
    }
}
