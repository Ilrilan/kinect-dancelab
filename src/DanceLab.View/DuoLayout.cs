namespace DanceLab.View
{
    /// <summary>Прямоугольник части игровой области в пикселях (specs/player/trial-duel.md, раздел Contract 2).</summary>
    public readonly struct DuoRect
    {
        public DuoRect(double x, double y, double width, double height)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }

        /// <summary>Левая кромка, пиксели от левого края игровой области.</summary>
        public readonly double X;

        /// <summary>Верхняя кромка, пиксели от верха игровой области.</summary>
        public readonly double Y;

        /// <summary>Ширина, пиксели.</summary>
        public readonly double Width;

        /// <summary>Высота, пиксели.</summary>
        public readonly double Height;
    }

    /// <summary>Прямоугольники трёх частей игровой области (specs/player/trial-duel.md, раздел Contract 2, S4).</summary>
    public sealed class DuoRects
    {
        public DuoRects(DuoRect left, DuoRect center, DuoRect right, double leftDividerX, double rightDividerX)
        {
            Left = left;
            Center = center;
            Right = right;
            LeftDividerX = leftDividerX;
            RightDividerX = rightDividerX;
        }

        /// <summary>Левая часть: зона левого игрока.</summary>
        public DuoRect Left { get; }

        /// <summary>Центральная часть: эталон (видео танцора или призрак).</summary>
        public DuoRect Center { get; }

        /// <summary>Правая часть: зона правого игрока.</summary>
        public DuoRect Right { get; }

        /// <summary>
        /// Координата левого края разделителя центра и левой части: крайние 2 пикселя
        /// правой границы левой части; контент туда не рисуется.
        /// </summary>
        public double LeftDividerX { get; }

        /// <summary>
        /// Координата левого края разделителя центра и правой части: крайние 2 пикселя
        /// левой границы правой части; контент туда не рисуется.
        /// </summary>
        public double RightDividerX { get; }
    }

    /// <summary>
    /// Раскладка игровой области на три части (specs/player/trial-duel.md, раздел Contract 2,
    /// S4, «Раскладка экрана», вариант A): три равные по ширине колонки без зазоров и
    /// наложений; разделители по 2 пикселя входят в боковые части (крайние 2 пикселя левой
    /// части у её правой границы и правой части у её левой границы). Чистая математика
    /// без WPF-типов: область задаётся числами.
    /// </summary>
    public static class DuoLayout
    {
        /// <summary>Толщина разделителя, пиксели; входит в боковую часть.</summary>
        public const double DividerPx = 2.0;

        /// <summary>
        /// Прямоугольники левой, центральной и правой частей. Ширина нулевая или
        /// отрицательная — все прямоугольники нулевые, исключений нет.
        /// </summary>
        public static DuoRects Layout(double width, double height)
        {
            if (width <= 0)
            {
                var zero = new DuoRect(0, 0, 0, 0);
                return new DuoRects(zero, zero, zero, 0, 0);
            }

            var part = width / 3.0;
            var left = new DuoRect(0, 0, part, height);
            var center = new DuoRect(part, 0, part, height);
            var right = new DuoRect(2.0 * part, 0, part, height);
            return new DuoRects(left, center, right, part - DividerPx, 2.0 * part);
        }
    }
}
