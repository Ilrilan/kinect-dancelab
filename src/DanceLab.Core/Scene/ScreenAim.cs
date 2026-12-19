namespace DanceLab.Core.Scene
{
    /// <summary>
    /// Показ на точку экрана: доли точки (U: 0 левый край, 1 правый край; V: 0 низ, 1 верх)
    /// и луч руки, показывавшей на неё (specs/player/trial-scene.md, Contract, S112).
    /// </summary>
    public readonly record struct ScreenAim(double U, double V, AimRay Ray);
}
