namespace DanceLab.View
{
    /// <summary>
    /// Общие для трёх частей игровой области масштаб и пол плюс положение игрока
    /// (specs/player/trial-duel.md, раздел Contract 2, S5): масштаб и линия пола считает
    /// следящий кадр центра (SceneFollower), положение игрока сглаженное.
    /// </summary>
    public sealed class ZoneFrame
    {
        public ZoneFrame(double scale, double floorY, double rootX)
        {
            Scale = scale;
            FloorY = floorY;
            RootX = rootX;
        }

        /// <summary>Масштаб сцены, пикселей на метр.</summary>
        public double Scale { get; }

        /// <summary>Линия пола, пикселей от верха области.</summary>
        public double FloorY { get; }

        /// <summary>Сглаженное положение игрока по горизонтали, метры (та же ось, что у X точки).</summary>
        public double RootX { get; }
    }

    /// <summary>
    /// Перевод точки сцены игрока в пиксели его зоны (specs/player/trial-duel.md, раздел
    /// Contract 2, S5): по горизонтали игрок стоит в середине своей зоны (корень — RootX),
    /// по вертикали тот же пол и тот же масштаб, что в центре. Чистая математика
    /// без WPF-типов.
    /// </summary>
    public static class ZoneProjection
    {
        /// <summary>Точка сцены игрока в пикселях его зоны.</summary>
        public struct ZonePoint
        {
            /// <summary>Пиксели зоны по горизонтали.</summary>
            public readonly double X;

            /// <summary>Пиксели зоны по вертикали.</summary>
            public readonly double Y;

            public ZonePoint(double x, double y)
            {
                X = x;
                Y = y;
            }
        }

        /// <summary>
        /// Точка сцены игрока (x — метры по горизонтали, y — метры над полом) в пиксели
        /// зоны шириной zoneWidth: X = zoneWidth / 2 + (x − RootX) · Scale,
        /// Y = FloorY − y · Scale.
        /// </summary>
        public static ZonePoint Project(ZoneFrame frame, double zoneWidth, double x, double y)
        {
            return new ZonePoint(
                zoneWidth / 2.0 + (x - frame.RootX) * frame.Scale,
                frame.FloorY - y * frame.Scale);
        }
    }
}
