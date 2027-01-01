// PreGameUiChecksNodAimTests.cs — проверки помощника прицела шага с кивком (T112z-e5-e):
// точка прицела — центр зоны по прямоугольнику (без сдвига к свободному краю), низкая
// зона не вмещает кивок. Без окна.

using System;
using DanceLab.Core.Gestures;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public sealed class PreGameUiChecksNodAimTests
    {
        [Fact]
        public void TryZoneCenterAim_aims_zone_center_and_rejects_too_low_zone()
        {
            // центр зоны по прямоугольнику: (0,2+0,1; 0,5+0,125), запас по высоте есть
            var ok = PreGameUiChecks.TryZoneCenterAim(new Zone(0.2, 0.5, 0.2, 0.25), 0.015, out var aim);
            Assert.True(ok);
            Assert.Equal(0.3, aim.X, 10);
            Assert.Equal(0.625, aim.Y, 10);
            // зона по высоте меньше двух гистерезисов (0,02 < 2·0,015): безопасной точки нет
            Assert.False(PreGameUiChecks.TryZoneCenterAim(new Zone(0.2, 0.5, 0.2, 0.02), 0.015, out var lowAim));
            Assert.True(double.IsNaN(lowAim.X) && double.IsNaN(lowAim.Y));
        }
    }
}
