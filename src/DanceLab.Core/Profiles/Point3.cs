namespace DanceLab.Core.Profiles
{
    /// <summary>
    /// Точка в метрах для расчёта мерок тела (T111f8sb8): вынесена из BodyMeasures,
    /// где была приватным вложенным типом; код перенесён слово в слово.
    /// </summary>
    internal readonly struct Point3
    {
        public Point3(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public double X { get; }

        public double Y { get; }

        public double Z { get; }
    }
}
