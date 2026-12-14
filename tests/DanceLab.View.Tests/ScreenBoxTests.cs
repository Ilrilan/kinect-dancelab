using System;
using DanceLab.View;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Тесты ScreenBox (T49/E57, S45): корень танцора в рамке.</summary>
    public class ScreenBoxTests
    {
        [Fact]
        public void ScreenBox_RootX_DefaultIsNaN()
        {
            // (S45/E57) шестой параметр не задан: RootX = NaN (ближайшего кадра нет);
            // шестой параметр задан: RootX проходит насквозь
            var noRoot = new ScreenBox(10, 20, 30, 40, 35);
            Assert.True(double.IsNaN(noRoot.RootX));

            var withRoot = new ScreenBox(10, 20, 30, 40, 35, 25.5);
            Assert.Equal(25.5, withRoot.RootX, 12);
        }

        [Fact]
        public void ScreenBox_CurrentFrame_DefaultIsNaN()
        {
            // (S47/E60a) параметры текущей рамки не заданы: CurTop/CurBottom/CurFeetY = NaN
            // (ближайшего кадра нет); заданы — те же числа проходят насквозь
            var noCur = new ScreenBox(10, 20, 30, 40, 35);
            Assert.True(double.IsNaN(noCur.CurTop));
            Assert.True(double.IsNaN(noCur.CurBottom));
            Assert.True(double.IsNaN(noCur.CurFeetY));

            var withCur = new ScreenBox(10, 20, 30, 40, 35, 25.5, 5.0, 45.0, 41.0);
            Assert.Equal(5.0, withCur.CurTop, 12);
            Assert.Equal(45.0, withCur.CurBottom, 12);
            Assert.Equal(41.0, withCur.CurFeetY, 12);
        }

        [Fact]
        public void ScreenBox_CurrentSides_DefaultIsNaN()
        {
            // (S47/E61) параметры боковых кромок не заданы: CurLeft/CurRight = NaN; заданы — проходят насквозь
            var noCur = new ScreenBox(10, 20, 30, 40, 35, 25.5, 5.0, 45.0, 41.0);
            Assert.True(double.IsNaN(noCur.CurLeft));
            Assert.True(double.IsNaN(noCur.CurRight));

            var withCur = new ScreenBox(10, 20, 30, 40, 35, 25.5, 5.0, 45.0, 41.0, 12.0, 28.0);
            Assert.Equal(12.0, withCur.CurLeft, 12);
            Assert.Equal(28.0, withCur.CurRight, 12);
        }
    }
}
