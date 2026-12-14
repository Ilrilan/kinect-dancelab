namespace DanceLab.View
{
    /// <summary>
    /// Рамка танцора в пикселях окна видео-панели (T24, S26): расширенный bbox источника,
    /// спроецированный на экран тем же отображением, которое окно применяет к видео
    /// (масштаб z от центра элемента, затем сдвиг на панораму; контент центрирован).
    /// Несёт RootX (S45, T49) — экранную X-координату корня танцора ближайшего кадра —
    /// и рамку ближайшего кадра CurTop/CurBottom/CurFeetY и CurLeft/CurRight (S47, T52)
    /// для масштаба сцены и линии пола по текущей позе.
    /// default(ScreenBox) невалиден (IsValid == false) — камеры/данных нет.
    /// </summary>
    public readonly struct ScreenBox
    {
        /// <summary>Левая кромка рамки, пиксели окна панели.</summary>
        public readonly double Left;

        /// <summary>Верхняя кромка рамки, пиксели окна панели.</summary>
        public readonly double Top;

        /// <summary>Правая кромка рамки, пиксели окна панели.</summary>
        public readonly double Right;

        /// <summary>Нижняя кромка рамки (низ bbox с ShoePadRows), пиксели окна панели.</summary>
        public readonly double Bottom;

        /// <summary>Линия обуви танцора (S32): Bottom − (ShoePadRows − FootRows)·s·z, пиксели окна панели.</summary>
        public readonly double FeetY;

        /// <summary>
        /// Экранная X-координата корня танцора (S45): центр бёдер кадра, ближайшего к текущему
        /// моменту, тем же отображением, что Left/Right; NaN, если ближайшего кадра нет.
        /// </summary>
        public readonly double RootX;

        /// <summary>
        /// Верх рамки ближайшего кадра (S47): VMin кадра, ближайшего к текущему моменту
        /// (без расширения по времени), тем же отображением, что Top; NaN, если кадра нет.
        /// </summary>
        public readonly double CurTop;

        /// <summary>
        /// Низ рамки ближайшего кадра (S47): низ bbox ближайшего кадра с запасом ShoePadRows,
        /// тем же отображением, что Bottom; NaN, если кадра нет.
        /// </summary>
        public readonly double CurBottom;

        /// <summary>
        /// Линия обуви ближайшего кадра (S47): CurBottom − (ShoePadRows − FootRows)·s·z,
        /// те же запасы обуви, что у FeetY; NaN, если ближайшего кадра нет.
        /// </summary>
        public readonly double CurFeetY;

        /// <summary>
        /// Левая кромка рамки ближайшего кадра (S47): UMin кадра, ближайшего к текущему
        /// моменту (без расширения по времени), тем же отображением, что Left;
        /// NaN, если кадра нет.
        /// </summary>
        public readonly double CurLeft;

        /// <summary>
        /// Правая кромка рамки ближайшего кадра (S47): UMax кадра, ближайшего к текущему
        /// моменту (без расширения по времени), тем же отображением, что Right;
        /// NaN, если кадра нет.
        /// </summary>
        public readonly double CurRight;

        /// <summary>Рамка есть; false у default(ScreenBox).</summary>
        public readonly bool IsValid;

        public ScreenBox(
                double left, double top, double right, double bottom, double feetY,
                double rootX = double.NaN,
                double curTop = double.NaN, double curBottom = double.NaN, double curFeetY = double.NaN,
                double curLeft = double.NaN, double curRight = double.NaN)
        {
            Left = left;
            Top = top;
            Right = right;
            Bottom = bottom;
            FeetY = feetY;
            RootX = rootX;
            CurTop = curTop;
            CurBottom = curBottom;
            CurFeetY = curFeetY;
            CurLeft = curLeft;
            CurRight = curRight;
            IsValid = true;
        }

        /// <summary>Ширина рамки, пиксели.</summary>
        public double Width => Right - Left;

        /// <summary>Высота рамки, пиксели.</summary>
        public double Height => Bottom - Top;

        /// <summary>Горизонтальный центр рамки, пиксели.</summary>
        public double CenterX => (Left + Right) / 2;
    }
}
