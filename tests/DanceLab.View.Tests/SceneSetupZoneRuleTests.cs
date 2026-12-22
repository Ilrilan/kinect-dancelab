// T111f8aj: чистые правила зоны места настройки сцены SceneSetupZoneRule (вынесены из
// Features/SceneSetupFeature.cs, specs/player/trial-architecture.md): вход в зону на границе
// и на шаг от неё, приём показов с гистерезисом, остаток дистанции. Чистые функции — без окна.

using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Правила зоны места (T111f8aj, S128, T110af3b): границы Enter по трём местам,
    /// границы Accept с гистерезисом, остаток RemainingM со смещением и без человека.</summary>
    public class SceneSetupZoneRuleTests
    {
        private const double Shift = SceneSetupZoneRule.SetupPlaceShiftM;
        private const double Hyst = SceneSetupZoneRule.SetupPlaceHysteresisM;

        /// <summary>Вход в зону, лево: на 0,001 до границы ложь, ровно на границе истина.</summary>
        [Fact]
        public void Enter_Left_FalseBeforeBoundary_TrueAtIt()
        {
            Assert.False(SceneSetupZoneRule.Enter(SceneSetupPlace.Left, Shift - 0.001));
            Assert.True(SceneSetupZoneRule.Enter(SceneSetupPlace.Left, Shift));
        }

        /// <summary>Вход в зону, право: симметрично леву.</summary>
        [Fact]
        public void Enter_Right_MirrorsLeft()
        {
            Assert.False(SceneSetupZoneRule.Enter(SceneSetupPlace.Right, -(Shift - 0.001)));
            Assert.True(SceneSetupZoneRule.Enter(SceneSetupPlace.Right, -Shift));
        }

        /// <summary>Вход в зону, центр: плюс-минус разности сдвига и гистерезиса истина,
        /// на 0,001 дальше каждого края ложь.</summary>
        [Fact]
        public void Enter_Center_TrueInsideBand_FalseBeyondIt()
        {
            Assert.True(SceneSetupZoneRule.Enter(SceneSetupPlace.Center, Shift - Hyst));
            Assert.True(SceneSetupZoneRule.Enter(SceneSetupPlace.Center, -(Shift - Hyst)));
            Assert.False(SceneSetupZoneRule.Enter(SceneSetupPlace.Center, (Shift - Hyst) + 0.001));
            Assert.False(SceneSetupZoneRule.Enter(SceneSetupPlace.Center, -((Shift - Hyst) + 0.001)));
        }

        /// <summary>Приём с гистерезисом, лево: на границе зоны с гистерезисом истина,
        /// на 0,001 меньше ложь.</summary>
        [Fact]
        public void Accept_Left_TrueAtHysteresisLine_FalseBelowIt()
        {
            Assert.True(SceneSetupZoneRule.Accept(SceneSetupPlace.Left, Shift - Hyst));
            Assert.False(SceneSetupZoneRule.Accept(SceneSetupPlace.Left, (Shift - Hyst) - 0.001));
        }

        /// <summary>Приём с гистерезисом, право: симметрично леву.</summary>
        [Fact]
        public void Accept_Right_MirrorsLeft()
        {
            Assert.True(SceneSetupZoneRule.Accept(SceneSetupPlace.Right, -(Shift - Hyst)));
            Assert.False(SceneSetupZoneRule.Accept(SceneSetupPlace.Right, -((Shift - Hyst) - 0.001)));
        }

        /// <summary>Приём с гистерезисом, центр: плюс-минус сдвига истина, дальше ложь.</summary>
        [Fact]
        public void Accept_Center_TrueAtShift_FalseBeyondIt()
        {
            Assert.True(SceneSetupZoneRule.Accept(SceneSetupPlace.Center, Shift));
            Assert.True(SceneSetupZoneRule.Accept(SceneSetupPlace.Center, -Shift));
            Assert.False(SceneSetupZoneRule.Accept(SceneSetupPlace.Center, Shift + 0.001));
            Assert.False(SceneSetupZoneRule.Accept(SceneSetupPlace.Center, -(Shift + 0.001)));
        }

        /// <summary>Остаток, лево: смещение на 0,1 меньше сдвига даёт 0,1, с превышением 0.</summary>
        [Fact]
        public void RemainingM_Left_ShortByTenth_ExcessGivesZero()
        {
            Assert.Equal(0.1, SceneSetupZoneRule.RemainingM(SceneSetupPlace.Left, Shift - 0.1), 10);
            Assert.Equal(0.0, SceneSetupZoneRule.RemainingM(SceneSetupPlace.Left, Shift + 0.1));
        }

        /// <summary>Остаток, центр: смещение 0,4 даёт 0,1 (0,4 − (0,4 − 0,1)), смещение 0,2 — 0.</summary>
        [Fact]
        public void RemainingM_Center_BeyondGivesTenth_InsideGivesZero()
        {
            Assert.Equal(0.1, SceneSetupZoneRule.RemainingM(SceneSetupPlace.Center, 0.4), 10);
            Assert.Equal(0.0, SceneSetupZoneRule.RemainingM(SceneSetupPlace.Center, 0.2));
        }

        /// <summary>Остаток без человека: центр — вся его зона (сдвиг минус гистерезис),
        /// лево и право — весь сдвиг.</summary>
        [Fact]
        public void RemainingM_NoOffset_FullDistances()
        {
            Assert.Equal(Shift - Hyst, SceneSetupZoneRule.RemainingM(SceneSetupPlace.Center, null));
            Assert.Equal(Shift, SceneSetupZoneRule.RemainingM(SceneSetupPlace.Left, null));
            Assert.Equal(Shift, SceneSetupZoneRule.RemainingM(SceneSetupPlace.Right, null));
        }
    }
}
