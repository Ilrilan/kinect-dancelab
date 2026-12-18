namespace DanceLab.Core.Gestures
{
    /// <summary>
    /// Прямоугольная зона цели жеста (specs/player/trial-gesture-targets.md, «Ядро: размеры целей»).
    /// Собственная запись вместо System.Windows.Rect: ядро не ссылается на WPF.
    /// </summary>
    public readonly struct Zone
    {
        /// <summary>Создаёт зону по левому верхнему углу и размерам.</summary>
        public Zone(double x, double y, double width, double height)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }

        /// <summary>Левый край зоны.</summary>
        public double X { get; }

        /// <summary>Верхний край зоны.</summary>
        public double Y { get; }

        /// <summary>Ширина зоны.</summary>
        public double Width { get; }

        /// <summary>Высота зоны.</summary>
        public double Height { get; }

        /// <summary>Правый край зоны.</summary>
        public double Right => X + Width;

        /// <summary>Нижний край зоны.</summary>
        public double Bottom => Y + Height;

        /// <summary>Центр зоны по горизонтали.</summary>
        public double CenterX => X + Width / 2.0;

        /// <summary>Центр зоны по вертикали.</summary>
        public double CenterY => Y + Height / 2.0;
    }
}
