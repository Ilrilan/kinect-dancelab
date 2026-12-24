namespace DanceLab.Core.Canonical
{
    /// <summary>
    /// Уровень показателя по отношению к опорному числу шкалы (specs/player/trial-labels.md, раздел 4):
    /// окно подставляет слово («спокойный», «мало», «редко» и т.п.), ядро считает уровень.
    /// Вынесен из TrackStats.cs задачей T111f8sb6.
    /// </summary>
    public enum MetricLevel
    {
        Low,
        Mid,
        High,
    }
}
