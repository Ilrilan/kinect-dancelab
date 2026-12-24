// T111f4a: шаги семейства Record (specs/player/trial-pregame-states.md, «Шаги экранов»):
// экран Ракурс — основной ряд положений и ряд второго ракурса.

namespace DanceLab.Core.Flow
{
    /// <summary>Часть PreGameSteps: шаги семейства Record (T111f4a).</summary>
    public static partial class PreGameSteps
    {
        /// <summary>Camera: основной ряд положений и ряд второго ракурса.</summary>
        internal static readonly string[] CameraSteps = { "Main", "Second" };
    }
}
