using DanceLab.Core.Gestures;
using DanceLab.Core.Scene;

namespace PlayerTrial
{
    /// <summary>
    /// Курсор по лучу руки (specs/player/trial-scene.md, S115): пересечение луча плечо → запястье
    /// с плоскостью экрана сцены; пересечения нет — последняя точка, где оно было, или центр окна.
    /// Вынесено из GestureController при дроблении файла (T111f8, задача T111f8sk3).
    /// </summary>
    internal sealed class RayCursor
    {
        private bool rayHitSeen;   // пересечение луча с экраном уже было (S115)
        private double rayHitX;    // последняя точка пересечения, пиксели окна
        private double rayHitY;

        /// <summary>Точка курсора на этом тике: пересечение луча с экраном; пересечения нет —
        /// последняя точка, где оно было, или центр окна.</summary>
        public (double X, double Y) Next(PointingState pointing, ScreenPlane screen, double width, double height)
        {
            var ray = new AimRay(pointing.Origin, (pointing.Tip - pointing.Origin).Normalized());
            var hit = GestureMath.ToScreen(ray, screen, width, height);
            if (hit.HasValue)
            {
                rayHitSeen = true;
                rayHitX = hit.Value.X;
                rayHitY = hit.Value.Y;
            }

            return rayHitSeen ? (rayHitX, rayHitY) : (width / 2.0, height / 2.0);
        }

        /// <summary>Забыть последнее пересечение (смена экрана, Reset): без нового пересечения
        /// курсор возвращается в центр окна.</summary>
        public void Reset()
        {
            rayHitSeen = false;
            rayHitX = 0.0;
            rayHitY = 0.0;
        }
    }
}
