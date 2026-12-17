using System;

namespace DanceLab.View
{
    /// <summary>
    /// Общие для трёх частей игровой области масштаб и пол плюс положение игрока и корень
    /// эталона (specs/player/trial-duel.md, раздел Contract 2, S5): масштаб и линия пола
    /// считает следящий кадр центра (SceneFollower), положение игрока сглаженное по
    /// горизонтали и текущее по глубине, корень эталона — те же оси, метры.
    /// </summary>
    public sealed class ZoneFrame
    {
        public ZoneFrame(double scale, double floorY, double rootX, double rootZ,
            double referenceX, double referenceZ)
        {
            Scale = scale;
            FloorY = floorY;
            RootX = rootX;
            RootZ = rootZ;
            ReferenceX = referenceX;
            ReferenceZ = referenceZ;
        }

        /// <summary>Масштаб сцены, пикселей на метр.</summary>
        public double Scale { get; }

        /// <summary>Линия пола, пикселей от верха области.</summary>
        public double FloorY { get; }

        /// <summary>Сглаженное положение игрока по горизонтали, метры (та же ось, что у ReferenceX).</summary>
        public double RootX { get; }

        /// <summary>Глубина игрока, метры (та же ось, что у ReferenceZ).</summary>
        public double RootZ { get; }

        /// <summary>Корень эталона по горизонтали, метры.</summary>
        public double ReferenceX { get; }

        /// <summary>Корень эталона по глубине, метры.</summary>
        public double ReferenceZ { get; }
    }

    /// <summary>
    /// Математика зоны игрока (specs/player/trial-duel.md, раздел Contract 2, S5), чистая,
    /// без WPF-типов. AxisCenterX даёт экранную ось середины холста зоны (аргумент
    /// centerScreenX у SetStaticView), ZoneScale — масштаб зоны под строку имени.
    /// Знак и перспектива — как у холста сцены: GhostCanvas.Project при азимуте 0 даёт
    /// cx − x · f · scale, экранная ось растёт в сторону меньшего мирового x, поэтому
    /// смещение от корня эталона входит с плюсом.
    /// </summary>
    public static class ZoneProjection
    {
        /// <summary>Расстояние камеры сцены, метры (S18) — то же число, что частная константа
        /// GhostCanvas.CameraDistanceM: входит в перспективный множитель оси середины.</summary>
        public const double CameraDistanceM = 4.0;

        /// <summary>
        /// Экранная ось середины холста зоны шириной zoneWidth:
        /// zoneWidth / 2 + (RootX − ReferenceX) · f · Scale, где
        /// f = CameraDistanceM / (CameraDistanceM + (RootZ − ReferenceZ)) — перспектива сцены
        /// с камерой в CameraDistanceM метрах. Знаменатель по модулю меньше 1e-6 — вместо него
        /// 1e-6 (как в GhostCanvas.Project): глубина за камерой не делит на ноль.
        /// </summary>
        public static double AxisCenterX(ZoneFrame frame, double zoneWidth)
        {
            var depth = CameraDistanceM + (frame.RootZ - frame.ReferenceZ);
            if (Math.Abs(depth) < 1e-6)
            {
                depth = 1e-6;
            }

            var perspective = CameraDistanceM / depth;
            return (zoneWidth / 2.0) + ((frame.RootX - frame.ReferenceX) * perspective * frame.Scale);
        }

        /// <summary>
        /// Масштаб зоны: масштаб центра, умноженный на отношение высоты холста зоны к высоте
        /// холста центра, но не больше масштаба центра (S5): призрак целиком помещается под
        /// строкой имени. Высота зоны не положительна или не число — масштаб центра.
        /// </summary>
        public static double ZoneScale(double centerScale, double zoneHeightPx, double centerHeightPx)
        {
            if (!(zoneHeightPx > 0) || !(centerHeightPx > 0))
            {
                return centerScale;
            }

            var scale = centerScale * (zoneHeightPx / centerHeightPx);
            return scale > 0 && scale < centerScale ? scale : centerScale;
        }
    }
}
