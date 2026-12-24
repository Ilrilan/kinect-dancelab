using DanceLab.Core.Gestures;
using DanceLab.Core.Scene;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Состояние наведения на кадре (T74, S127, T110h3, T110h4, T110h6, T110ah1): короткие
    /// конструкторы заполняют хвост значениями по умолчанию, полный конструктор переносит
    /// все поля без изменений.
    /// </summary>
    public class PointingStateTests
    {
        [Fact]
        public void PointingState_ShortConstructor_DefaultsEmpty()
        {
            var state = new PointingState(PointingHand.None, 0.2, -0.1, false);

            Assert.Equal(PointingHand.None, state.Hand);
            Assert.Equal(0.2, state.YawRad);
            Assert.Equal(-0.1, state.PitchRad);
            Assert.False(state.PersonVisible);
            Assert.Equal(default, state.Origin);
            Assert.Equal(default, state.Tip);
            Assert.False(state.Still);
            Assert.Equal(default, state.StillOrigin);
            Assert.Equal(default, state.StillTip);
            Assert.Equal(default, state.RawOrigin);
            Assert.Equal(default, state.RawTip);
            Assert.False(state.Directed);
            Assert.False(state.SideArmOut);
            Assert.Equal(0, state.SideArmConfirmCount);
        }

        [Fact]
        public void PointingState_FullConstructor_KeepsAllFields()
        {
            var origin = new Vec3(0.1, 1.5, 0.7);
            var tip = new Vec3(0.2, 1.6, 0.1);
            var stillOrigin = new Vec3(0.1, 1.5, 0.6);
            var stillTip = new Vec3(0.2, 1.6, 0.0);
            var rawOrigin = new Vec3(0.11, 1.49, 0.71);
            var rawTip = new Vec3(0.21, 1.61, 0.09);

            var state = new PointingState(PointingHand.Right, 0.3, 0.1, true,
                origin, tip, true, stillOrigin, stillTip, rawOrigin, rawTip, true, true, 2);

            Assert.Equal(PointingHand.Right, state.Hand);
            Assert.Equal(0.3, state.YawRad);
            Assert.Equal(0.1, state.PitchRad);
            Assert.True(state.PersonVisible);
            Assert.Equal(origin, state.Origin);
            Assert.Equal(tip, state.Tip);
            Assert.True(state.Still);
            Assert.Equal(stillOrigin, state.StillOrigin);
            Assert.Equal(stillTip, state.StillTip);
            Assert.Equal(rawOrigin, state.RawOrigin);
            Assert.Equal(rawTip, state.RawTip);
            Assert.True(state.Directed);
            Assert.True(state.SideArmOut);
            Assert.Equal(2, state.SideArmConfirmCount);
        }

        [Fact]
        public void PointingState_StillPointConstructor_RawDefaultsEmpty()
        {
            // Конструктор с точкой остановки (T110h3): сырые начало и конец — нулевые.
            var state = new PointingState(PointingHand.Left, 0.0, 0.0, true,
                new Vec3(0.1, 1.5, 0.7), new Vec3(0.1, 1.6, 0.1), true,
                new Vec3(0.1, 1.5, 0.6), new Vec3(0.1, 1.6, 0.0));

            Assert.True(state.Still);
            Assert.Equal(default, state.RawOrigin);
            Assert.Equal(default, state.RawTip);
            Assert.False(state.Directed);
            Assert.False(state.SideArmOut);
            Assert.Equal(0, state.SideArmConfirmCount);
        }

        [Fact]
        public void PointingState_RawRayConstructor_SideArmDefaultsEmpty()
        {
            // Конструктор с сырым лучом (T110h4): вторая рука не в стороне, счётчик 0.
            var state = new PointingState(PointingHand.Right, 0.0, 0.0, true,
                new Vec3(0.1, 1.5, 0.7), new Vec3(0.1, 1.6, 0.1), false, default, default,
                new Vec3(0.11, 1.49, 0.71), new Vec3(0.1, 1.6, 0.1), true);

            Assert.False(state.Still);
            Assert.Equal(new Vec3(0.11, 1.49, 0.71), state.RawOrigin);
            Assert.True(state.Directed);
            Assert.False(state.SideArmOut);
            Assert.Equal(0, state.SideArmConfirmCount);
        }
    }
}
