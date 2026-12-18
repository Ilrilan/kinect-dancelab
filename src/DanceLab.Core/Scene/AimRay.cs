namespace DanceLab.Core.Scene
{
    /// <summary>
    /// Луч руки: плечо (начало) и единичное направление на запястье, система координат сенсора
    /// (specs/player/trial-scene.md, Contract).
    /// </summary>
    public readonly record struct AimRay(Vec3 Origin, Vec3 Direction);
}
