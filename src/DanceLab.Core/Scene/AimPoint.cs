// T111f8sa3 (дробление ScreenSolver.cs): форма данных показа — свой тип в своём файле.

namespace DanceLab.Core.Scene
{
    /// <summary>Точка на плоскости экрана (доли) и луч, показывавший на неё: общая форма данных обоих решателей.</summary>
    internal readonly record struct AimPoint(double U, double V, AimRay Ray);
}
