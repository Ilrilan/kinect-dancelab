using System;
using System.Windows;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконная проверка индикатора позы остановки (S107, specs/player/trial-dance-flow.md,
    /// T110p): GameChrome строится в потоке STA без создания окна, как в LayoutFitsTests.
    /// Проверки по брифу T110p:
    /// - StopPoseSecondsLeft: holdSec − heldSec с округлением вверх, минимум 1; нечисловые
    ///   аргументы и не положительный holdSec дают 1;
    /// - плашка: SetStopPoseHold показывает и прячет, число секунд на плашке; ShowFinal и
    ///   HideAllOverlays прячут индикатор, чтобы он не остался поверх итоговой карточки
    ///   и меню паузы; размер плашки 220 на 140.
    /// </summary>
    public class StopPoseIndicatorTests
    {
        /// <summary>Выдержка позы по умолчанию (StopPoseParams.HoldSec): числа ниже — из брифа.</summary>
        private const double HoldSec = 4.0;

        [Theory]
        [InlineData(0.0, 4.0, 4)]
        [InlineData(0.2, 4.0, 4)]
        [InlineData(1.01, 4.0, 3)]
        [InlineData(3.2, 4.0, 1)]
        [InlineData(3.999, 4.0, 1)]
        [InlineData(4.0, 4.0, 1)]
        [InlineData(0.0, 0.0, 1)]
        [InlineData(2.0, double.NaN, 1)]
        public void StopPoseSecondsLeft_CeilMinimumOne(double heldSec, double holdSec, int expected)
        {
            Assert.Equal(expected, GameChrome.StopPoseSecondsLeft(heldSec, holdSec));
        }

        /// <summary>Секунды до паузы при выдержке 4: после секунды удержания остаётся 3,
        /// после двух — 2 (числа на индикаторе убывают).</summary>
        [Fact]
        public void StopPoseSecondsLeft_CountsDownDuringHold()
        {
            Assert.Equal(3, GameChrome.StopPoseSecondsLeft(1.0, HoldSec));
            Assert.Equal(2, GameChrome.StopPoseSecondsLeft(2.0, HoldSec));
            Assert.True(GameChrome.StopPoseSecondsLeft(2.0, HoldSec) < GameChrome.StopPoseSecondsLeft(1.0, HoldSec));
        }

        /// <summary>Плашка индикатора: показ и скрытие, число секунд, скрытие итоговой
        /// карточкой и HideAllOverlays, размер 220 на 140.</summary>
        [Fact]
        public void StopPosePlate_ShowHide_StateAndSize()
        {
            StaRunner.Run(() =>
            {
                var game = new GameChrome();

                // изначально скрыта
                Assert.False(game.StopPoseHoldVisible);
                Assert.Equal(Visibility.Collapsed, game.StopPoseHoldRoot.Visibility);

                game.SetStopPoseHold(true, 3);
                Assert.True(game.StopPoseHoldVisible);
                Assert.Equal(3, game.StopPoseHoldSeconds);
                Assert.Equal(Visibility.Visible, game.StopPoseHoldRoot.Visibility);

                game.SetStopPoseHold(true, 1);
                Assert.True(game.StopPoseHoldVisible);
                Assert.Equal(1, game.StopPoseHoldSeconds);

                game.SetStopPoseHold(false, 0);
                Assert.False(game.StopPoseHoldVisible);
                Assert.Equal(Visibility.Collapsed, game.StopPoseHoldRoot.Visibility);

                // итоговая карточка прячет индикатор (S107: поверх итога плашки нет)
                game.SetStopPoseHold(true, 2);
                game.ShowFinal("Пауза", "12", "—");
                Assert.False(game.StopPoseHoldVisible);
                Assert.Equal(Visibility.Collapsed, game.StopPoseHoldRoot.Visibility);

                // HideAllOverlays прячет индикатор (S107: поверх меню паузы плашки нет)
                game.SetStopPoseHold(true, 2);
                game.HideAllOverlays();
                Assert.False(game.StopPoseHoldVisible);
                Assert.Equal(Visibility.Collapsed, game.StopPoseHoldRoot.Visibility);

                // размер плашки 220 на 140
                Assert.Equal(220.0, game.StopPoseHoldRoot.Width);
                Assert.Equal(140.0, game.StopPoseHoldRoot.Height);
            });
        }
    }
}
