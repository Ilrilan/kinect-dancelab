using DanceLab.View;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Тесты структуры отчёта тика (T111f8sc1): поля конструктором, равенство по значениям,
    /// нулевое значение по умолчанию.
    /// </summary>
    public class FrameTargetTests
    {
        [Fact]
        public void Constructor_SetsFields()
        {
            var target = new FrameTarget(1.25, 100.0, 50.0);

            Assert.Equal(1.25, target.ZAutoTarget, 9);
            Assert.Equal(100.0, target.MaxPanX, 9);
            Assert.Equal(50.0, target.MaxPanY, 9);
        }

        [Fact]
        public void EqualValues_AreEqual()
        {
            Assert.Equal(new FrameTarget(1.0, 2.0, 3.0), new FrameTarget(1.0, 2.0, 3.0));
            Assert.NotEqual(new FrameTarget(1.0, 2.0, 3.0), new FrameTarget(1.0, 2.0, 4.0));
        }

        [Fact]
        public void Default_ZeroFields()
        {
            var target = default(FrameTarget);

            Assert.Equal(0.0, target.ZAutoTarget, 9);
            Assert.Equal(0.0, target.MaxPanX, 9);
            Assert.Equal(0.0, target.MaxPanY, 9);
        }
    }
}
