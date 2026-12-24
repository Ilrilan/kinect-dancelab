using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>T111f8sb8: точка в метрах, вынесенная из BodyMeasures.</summary>
    public sealed class Point3Tests
    {
        [Fact]
        public void Point3_StoresX()
        {
            var p = new Point3(1.5, 2.5, 3.5);

            Assert.Equal(1.5, p.X);
        }

        [Fact]
        public void Point3_StoresY()
        {
            var p = new Point3(1.5, 2.5, 3.5);

            Assert.Equal(2.5, p.Y);
        }

        [Fact]
        public void Point3_StoresZ()
        {
            var p = new Point3(1.5, 2.5, 3.5);

            Assert.Equal(3.5, p.Z);
        }
    }
}
