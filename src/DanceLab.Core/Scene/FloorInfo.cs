namespace DanceLab.Core.Scene
{
    /// <summary>
    /// Пол в системе координат сенсора (specs/player/trial-scene.md, Contract): высота сенсора над полом
    /// в метрах и наклоны плоскости пола в градусах (тангаж вокруг X, крен вокруг Z).
    /// </summary>
    public sealed record FloorInfo(double SensorHeightM, double PitchDeg, double RollDeg);
}
