namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Общие константы тестов кивка и покачивания по углам головы (выделены из
    /// GestureHeadAngleTests.cs при дроблении, T111f8u2): шаг кадра и окно регрессий.
    /// </summary>
    internal static class GestureHeadAngleHelpers
    {
        /// <summary>Кадры подаются шагом 1/30 с.</summary>
        internal const double Step = 1.0 / 30.0;

        /// <summary>Окно регрессий, пиксели (как в GestureTests).</summary>
        internal const double WindowW = 1320.0;

        internal const double WindowH = 780.0;
    }
}
