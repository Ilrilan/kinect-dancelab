// T157 (S157, specs/player/trial-gesture-menu-confirmation.md, раздел Contract «Обучение по
// способам»): порядок шагов обучения — чистая функция ядра GestureLeader.TutorialPlan по маске
// включённых способов (ConfirmMethods, T156): Point, по каждому включённому способу «да» в
// порядке кивок, вторая рука, нога, удержание, по каждому включённому способу «нет»
// (покачивание), Stop. Выключенный способ шага не получает; без способов, дающих шаг,
// кроме наведения, план — Point и Stop.

using DanceLab.Core.Gestures;
using Xunit;

namespace DanceLab.Core.Tests
{
    public class TutorialPlanTests
    {
        /// <summary>Маска включённых способов из включателей (как окно собирает из TuningSettings).</summary>
        private static ConfirmMethods Mask(bool nod, bool shake, bool sideArm, bool foot, bool cursorHold)
        {
            return new ConfirmMethods
            {
                Nod = nod,
                Shake = shake,
                SideArm = sideArm,
                Foot = foot,
                CursorHold = cursorHold
            };
        }

        /// <summary>S157: все способы включены — семь шагов в порядке «да»: кивок, вторая рука,
        /// нога, удержание, затем «нет» покачиванием, затем остановка.</summary>
        [Fact]
        public void Plan_AllMethodsOn_SevenStepsInContractOrder()
        {
            var plan = GestureLeader.TutorialPlan(Mask(nod: true, shake: true, sideArm: true, foot: true, cursorHold: true));

            Assert.Equal(
                new[]
                {
                    TutorialStep.Point,
                    TutorialStep.Nod,
                    TutorialStep.SideArm,
                    TutorialStep.Foot,
                    TutorialStep.Hold,
                    TutorialStep.Shake,
                    TutorialStep.Stop,
                },
                plan);
        }

        /// <summary>S157: кивок и нога выключены — их шагов нет, остальные идут в своём порядке.</summary>
        [Fact]
        public void Plan_NodAndFootOff_SkipsTheirSteps()
        {
            var plan = GestureLeader.TutorialPlan(Mask(nod: false, shake: true, sideArm: true, foot: false, cursorHold: true));

            Assert.Equal(
                new[]
                {
                    TutorialStep.Point,
                    TutorialStep.SideArm,
                    TutorialStep.Hold,
                    TutorialStep.Shake,
                    TutorialStep.Stop,
                },
                plan);
        }

        /// <summary>S157: включено только удержание — наведение, удержание и остановка.</summary>
        [Fact]
        public void Plan_OnlyHoldOn_PointHoldStop()
        {
            var plan = GestureLeader.TutorialPlan(Mask(nod: false, shake: false, sideArm: false, foot: false, cursorHold: true));

            Assert.Equal(new[] { TutorialStep.Point, TutorialStep.Hold, TutorialStep.Stop }, plan);
        }

        /// <summary>S157: всё выключено, что могло бы дать шаг, — обучение из Point и Stop.</summary>
        [Fact]
        public void Plan_AllOff_PointAndStop()
        {
            var plan = GestureLeader.TutorialPlan(Mask(nod: false, shake: false, sideArm: false, foot: false, cursorHold: false));

            Assert.Equal(new[] { TutorialStep.Point, TutorialStep.Stop }, plan);
        }

        /// <summary>S157: план — чистая функция: одна и та же маска даёт равные планы, маска не меняется.</summary>
        [Fact]
        public void Plan_IsPure_SameMaskSamePlan()
        {
            var methods = Mask(nod: true, shake: false, sideArm: true, foot: false, cursorHold: true);

            var first = GestureLeader.TutorialPlan(methods);
            var second = GestureLeader.TutorialPlan(methods);

            Assert.Equal(first, second);
            Assert.True(methods.Nod);
            Assert.False(methods.Shake);
            Assert.True(methods.SideArm);
            Assert.False(methods.Foot);
            Assert.True(methods.CursorHold);
        }
    }
}
