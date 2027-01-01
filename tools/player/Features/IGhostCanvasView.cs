// Features/IGhostCanvasView.cs — узкая поверхность холста призрака (T112s-c7, критик D
// второго круга, находка 1; правило 9 шаблона выноса, specs/player/architecture.md:265):
// операции призраков карточки и зон, которые зовут RecordCardLoader, RecordCardHostBridge
// и DuoZoneRenderer. Реализует сам класс вида GhostCanvas (как хром реализует IAttemptView);
// типов окна в сигнатурах нет: точка — два double, холст отсчёта — тот же интерфейс,
// фактические размеры — числа.

using DanceLab.Core.Canonical;
using DanceLab.Core.Play;

namespace DanceLab.Player
{
    /// <summary>Холст призрака (GhostCanvas): кадр эталона и игрока, длины костей, сдвиг
    /// пола, масштаб и линия пола сцены, перевод точки в холст отсчёта (S26, S32, T107e).</summary>
    internal interface IGhostCanvasView
    {
        /// <summary>Сброс кадра сцены для нового прогона сглаживания (S34).</summary>
        void ResetFrame();

        /// <summary>Длины костей призрака по эталону (S26).</summary>
        void SetLengths(GhostLengths newLengths);

        /// <summary>Поправка высоты корня эталона, доли длины ноги (S32).</summary>
        void SetGroundShift(double legUnits);

        /// <summary>Кадр эталона-призрака (S26).</summary>
        void SetReference(CanonicalFrame frame);

        /// <summary>Кадр игрока и краска отклонений (S123); кадра нет — фигура пуста.</summary>
        void SetUser(CanonicalFrame? frame, double[]? deviationRad);

        /// <summary>Статичный вид зоны: масштаб (px/м), экранная линия пола и ось середины зоны (duel, T107f).</summary>
        void SetStaticView(double scalePxPerM, double floorScreenY, double centerScreenX);

        /// <summary>Масштаб сцены холста, px/м (T107e).</summary>
        double ScalePxPerM { get; }

        /// <summary>Экранная Y линии пола сцены холста, px (T107e).</summary>
        double FloorScreenY { get; }

        /// <summary>Фактическая ширина холста, px.</summary>
        double ActualWidth { get; }

        /// <summary>Фактическая высота холста, px.</summary>
        double ActualHeight { get; }

        /// <summary>Y точки (x, y) холста в системе холста отсчёта (тот же TranslatePoint.Y);
        /// холст не в дереве вида — исключение, как прежде.</summary>
        double TranslatePointY(double x, double y, IGhostCanvasView relativeTo);

        /// <summary>Азимут второй камеры сцены холста (GhostCanvas.CameraYawRad, S18);
        /// установка и чтение — SecondViewController через ISecondSceneView.SecondSceneLayers
        /// (T112s-c6b): при одном ракурсе контроллер оставляет прежний угол холста.</summary>
        double CameraYawRad { get; set; }
    }
}
