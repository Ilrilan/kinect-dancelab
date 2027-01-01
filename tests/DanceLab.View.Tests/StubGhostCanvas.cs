// StubGhostCanvas.cs — заглушка холста призрака (IGhostCanvasView, T112s-c7) для безоконных
// тестов DuoZoneRenderer и загрузчика записи: операции показа записываются (вызовы и
// аргументы), масштаб, линия пола и размеры — поля, перевод точки — настроенный сдвиг;
// элемента WPF нет. Свой файл по правилу размеров файлов (ревью T112s-c7).

using System.Collections.Generic;
using DanceLab.Core.Canonical;
using DanceLab.Core.Play;
using DanceLab.Player;

namespace DanceLab.View.Tests
{
    internal sealed class StubGhostCanvas : IGhostCanvasView
    {
        public double ScaleValue = 125.0;
        public double FloorYValue = 368.0;
        public double WidthValue = 300.0;
        public double HeightValue = 400.0;
        public double TranslateTopY; // Y точки (0, 0) в системе холста отсчёта (сдвиг верха)

        public int ResetFrameCalls;
        public int SetLengthsCalls;
        public int SetGroundShiftCalls;
        public double LastGroundShift = double.NaN;
        public int SetReferenceCalls;
        public int SetStaticViewCalls;
        public int ScaleReads;
        public GhostLengths? LastLengths;
        public CanonicalFrame? LastUserFrame;
        public double[]? LastUserDeviation;
        public double LastStaticFloor = double.NaN;
        public double LastStaticScale = double.NaN;
        public IGhostCanvasView? LastTranslateRelativeTo; // холст отсчёта последнего перевода точки
        public double LastTranslateX = double.NaN;
        public double LastTranslateY = double.NaN;

        public void ResetFrame() { ResetFrameCalls++; }
        public void SetLengths(GhostLengths newLengths) { SetLengthsCalls++; LastLengths = newLengths; }
        public void SetGroundShift(double legUnits) { SetGroundShiftCalls++; LastGroundShift = legUnits; }
        public void SetReference(CanonicalFrame frame) { SetReferenceCalls++; }
        public void SetUser(CanonicalFrame? frame, double[]? deviationRad) { LastUserFrame = frame; LastUserDeviation = deviationRad; }
        public void SetStaticView(double scalePxPerM, double floorScreenY, double centerScreenX)
        {
            SetStaticViewCalls++;
            LastStaticFloor = floorScreenY;
            LastStaticScale = scalePxPerM;
        }

        public double ScalePxPerM
        {
            get { ScaleReads++; return ScaleValue; }
        }

        public double FloorScreenY => FloorYValue;
        public double ActualWidth => WidthValue;
        public double ActualHeight => HeightValue;
        public double CameraYawRad { get; set; } // угол второй камеры (S18); пишет SecondViewController через ISecondSceneView (T112s-c6b)
        public double TranslatePointY(double x, double y, IGhostCanvasView relativeTo)
        {
            LastTranslateX = x;
            LastTranslateY = y;
            LastTranslateRelativeTo = relativeTo;
            return TranslateTopY;
        }
    }
}
