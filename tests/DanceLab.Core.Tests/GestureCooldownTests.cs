using DanceLab.Core.Gestures;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Кулдаун жестов головы (T110m): после засчитанного жеста новые жесты не распознаются
    /// CooldownSec; таймер общий для путей по углам лица и по сдвигу точки. Порог 0,8 с и шаг
    /// 1/30 с — как в GestureTests.cs.
    /// </summary>
    public class GestureCooldownTests
    {
        /// <summary>Пауза GestureTracker: CooldownSec 0,8 с.</summary>
        private const double CooldownSec = 0.8;

        /// <summary>Кадры подаются шагом 1/30 с.</summary>
        private const double Step = 1.0 / 30.0;

        [Fact]
        public void Cooldown_BeforeFirstGesture_IsCool()
        {
            var cooldown = new GestureCooldown(CooldownSec);
            Assert.True(cooldown.IsCool(0.0));
        }

        [Fact]
        public void Cooldown_Fire_BlocksInsideWindow()
        {
            var cooldown = new GestureCooldown(CooldownSec);
            cooldown.Fire(1.0);

            // 0,4 с после жеста (12/30): меньше CooldownSec 0,8 — жесты не распознаются.
            Assert.False(cooldown.IsCool(1.0 + (12 * Step)));
        }

        [Fact]
        public void Cooldown_Fire_AfterWindow_IsCool()
        {
            var cooldown = new GestureCooldown(CooldownSec);
            cooldown.Fire(1.0);

            // 0,8 с после жеста (24/30 = CooldownSec): жесты распознаются.
            Assert.True(cooldown.IsCool(1.0 + (24 * Step)));
        }

        [Fact]
        public void Cooldown_Reset_IsCool()
        {
            var cooldown = new GestureCooldown(CooldownSec);
            cooldown.Fire(1.0);
            cooldown.Reset();

            Assert.True(cooldown.IsCool(1.0 + Step));
        }
    }
}
