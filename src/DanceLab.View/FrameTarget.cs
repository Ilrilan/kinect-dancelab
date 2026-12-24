namespace DanceLab.View
{
    // T111f8sc1 (дробление FrameFollower.cs): структура отчёта тура вынесена в свой файл,
    // код перенесён слово в слово, открытая поверхность прежняя.
    /// <summary>
    /// Цель и пределы панорамы последнего тика <see cref="FrameFollower.Update"/> (S34, T34):
    /// числовой отчёт тура — zAutoTarget и maxPanX/maxPanY каждого тика записываются, чтобы
    /// тур мог дописать их в отчёт; на поведение следящего кадра значения не влияют.
    /// </summary>
    public readonly struct FrameTarget
    {
        /// <summary>Цель авто-зума тика до сглаживания: по рамке либо AutoZoomFallback в запасном виде.</summary>
        public readonly double ZAutoTarget;

        /// <summary>Предел панорамы тика по горизонтали, пиксели окна (окно не выходит за края контента).</summary>
        public readonly double MaxPanX;

        /// <summary>Предел панорамы тика по вертикали, пиксели окна.</summary>
        public readonly double MaxPanY;

        public FrameTarget(double zAutoTarget, double maxPanX, double maxPanY)
        {
            ZAutoTarget = zAutoTarget;
            MaxPanX = maxPanX;
            MaxPanY = maxPanY;
        }
    }
}
