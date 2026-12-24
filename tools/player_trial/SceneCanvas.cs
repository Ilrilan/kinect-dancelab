using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.View;

namespace PlayerTrial
{
    /// <summary>
    /// Сцена сенсора (specs/player/trial.md S16): скелеты всех людей палками одним проходом OnRender,
    /// без WPF Shape на кадр. Вид спереди (x, y) или сверху (x, z) — флаг в конструкторе.
    /// Кости парами суставов (корень-грудь-шея-голова, линия плеч, линия бёдер, плечо-локоть-кисть,
    /// бедро-колено-стопа, крест плечо-бедро своего борта); измерённые суставы (Measured) сплошной
    /// линией цветом человека, достроенные (Reconstructed/Extrapolated) золотым, Invalid пропускаются.
    /// Цвет человека — по id (палитра из 4), подпись id рядом с корнем. Пол — горизонтальная линия
    /// на оценке пола (вид спереди), сетка 1 м как в GhostCanvas.
    /// Дробление (T111f8ea4, T111f8ea5): SkeletonBones, AxonGeometry, AxonLabelLayout, AxonSceneShapes,
    /// SceneViews и SceneTextStack вынесены в свои файлы; здесь состояние холста, публичные методы,
    /// OnRender с DrawAxon и ввод вращения аксонометрии.
    /// </summary>
    internal sealed class SceneCanvas : FrameworkElement
    {
        private static readonly Brush Background = AxonGeometry.Freeze(new SolidColorBrush(Color.FromRgb(0x14, 0x15, 0x19)));
        private static readonly Pen GridPen = AxonGeometry.Freeze(new Pen(new SolidColorBrush(Color.FromRgb(0x2c, 0x2e, 0x36)), 1));
        private static readonly Brush LabelBrush = AxonGeometry.Freeze(new SolidColorBrush(Color.FromRgb(0x9a, 0xa0, 0xaa)));

        private static readonly (int id, ReconstructedPose pose)[] EmptyUsers = Array.Empty<(int id, ReconstructedPose pose)>();

        private readonly SceneTextStack textStack;

        private readonly bool top;

        /// <summary>Аксонометрия (S118, T109t2): третий вид SceneCanvas — комната в трёх измерениях
        /// с телевизором, сенсорами, полом, игроком и живыми скелетами; вид вращается мышью и клавишами.</summary>
        private readonly bool axon;
        private readonly string title;
        private IReadOnlyList<(int id, ReconstructedPose pose)> users = EmptyUsers;
        private double floorYm;
        private bool floorReady;

        // Сцена аксонометрии (S118, T109t2): телевизор, пол, игрок и сенсоры из SceneSettings.
        private ScreenPlane? axonScreen;
        private FloorInfo? axonFloor;
        private Vec3? axonPlayerStart;
        private double axonFacingDeg = double.NaN;
        private IReadOnlyList<string> axonSensors = Array.Empty<string>();

        /// <summary>Азимут вида аксонометрии, градусы; вращается мышью и клавишами (S118, на глаз).</summary>
        private double axonViewYawDeg = 32.0;

        /// <summary>Наклон вида аксонометрии, градусы; вращается мышью и клавишами (S118, на глаз).</summary>
        private double axonViewPitchDeg = 22.0;

        /// <summary>Точка захвата мыши для вращения вида; захвата нет — null.</summary>
        private Point? axonDragOrigin;

        /// <summary>Размер шрифта подсказки «Вращение: мышь или стрелки» в левом верхнем углу
        /// холста (S118, T109t4): 0,02 высоты игровой площади; ведёт PreGameChrome.</summary>
        public double HintFontSize { get; set; } = 12.0;

        /// <summary>Размер шрифта подписей рисунка 3D сцены «Телевизор N″» и «Сенсор»
        /// (S118, «Размеры шрифтов» trial-layout-gesture.md, T109t5): 0,02 высоты игровой
        /// площади; ведёт PreGameChrome.</summary>
        public double LabelFontSize { get; set; } = 11.0;

        /// <summary>
        /// Трекер сессии для знака экранного x (Topology.ScreenXSign, как SkeletonCanvas в sensor_view):
        /// по умолчанию Kinect — знак −1, вид от сенсора без зеркала (прежнее поведение cx − x·scale).
        /// </summary>
        public string TrackerId { get; set; } = Topology.Kinect;

        public SceneCanvas(bool topView, string title)
        {
            textStack = new SceneTextStack(this);
            top = topView;
            this.title = title;
            ClipToBounds = true;
        }

        /// <summary>
        /// Аксонометрия 3D сцены (S118, T109t2): сцену ставит SetAxonScene, живых людей SetUsers,
        /// вид вращают RotateAxon и мышь с клавишами.
        /// </summary>
        public SceneCanvas(string title)
        {
            textStack = new SceneTextStack(this);
            axon = true;
            this.title = title;
            ClipToBounds = true;
            Focusable = true; // клавиши вращения приходят в холст после клика (S118)
        }

        /// <summary>
        /// Сцена аксонометрии (S118, T109t2): экран телевизора, пол, точка игрока с направлением
        /// корпуса и список сенсоров комнаты; null/NaN — соответствующего в комнате нет.
        /// </summary>
        public void SetAxonScene(
            ScreenPlane? screen, FloorInfo? floor, Vec3? playerStart, double facingDeg, IReadOnlyList<string> sensors)
        {
            axonScreen = screen;
            axonFloor = floor;
            axonPlayerStart = playerStart;
            axonFacingDeg = facingDeg;
            axonSensors = sensors ?? Array.Empty<string>();
            InvalidateVisual();
        }

        /// <summary>Поворот вида аксонометрии (S118): шаг азимута и наклона в градусах; наклон зажат ±80.</summary>
        public void RotateAxon(double dYawDeg, double dPitchDeg)
        {
            axonViewYawDeg += dYawDeg;
            axonViewPitchDeg = Math.Max(-80.0, Math.Min(80.0, axonViewPitchDeg + dPitchDeg));
            InvalidateVisual();
        }

        /// <summary>Текущий азимут вида аксонометрии, градусы — для проверок регрессии (T109t2).</summary>
        public double AxonViewYawDegrees()
        {
            return axonViewYawDeg;
        }

        /// <summary>Текущий наклон вида аксонометрии, градусы — для проверок регрессии (T109t2).</summary>
        public double AxonViewPitchDegrees()
        {
            return axonViewPitchDeg;
        }

        /// <summary>Сводка нарисованного аксонометрии (S118, T109t2): число фигур и что из
        /// телевизора, сенсоров, пола и игрока построено. Считает ту же геометрию, что OnRender.</summary>
        public (int Shapes, bool Screen, bool Sensors, bool Floor, bool Player) AxonSummary()
        {
            var shapes = BuildAxonShapes();
            return (shapes.Count, axonScreen != null, axonSensors.Count > 0, true, axonPlayerStart != null);
        }

        /// <summary>Габарит нарисованной аксонометрии (T109t4): прямоугольник фигур сцены
        /// (телевизор, сенсоры, игрок, скелеты; сетка пола — фон, в габарит не входит) в
        /// пикселях холста после поворота вида; фигур нет — Rect.Empty. Для проверки
        /// «рисунок занимает не меньше 0,7 меньшей стороны холста».</summary>
        public Rect AxonDrawBounds()
        {
            var shapes = BuildAxonShapes();
            return AxonGeometry.FigureBounds(shapes, GridPen);
        }

        /// <summary>Все ли подписи аксонометрии вне линий рисунка и не наезжают друг на друга
        /// (S118, T109t5b; T109t5c): ни один прямоугольник подписи не пересекает отрезок
        /// рисунка (телевизор, пирамиды сенсоров, игрок, скелеты; сетка пола — фон, не
        /// рисунок) и никакие два прямоугольника подписей не пересекаются между собой.
        /// Подписей или фигур нет — true. Только для чтения: проверка раскладки и регрессии.</summary>
        public bool AxonLabelsClearOfDrawing()
        {
            return AxonLabelLayout.ClearOfDrawing(BuildAxonShapes(), GridPen);
        }

        /// <summary>Оценка пола живой сцены (S15), метры; ready=false — оценки ещё нет, линия пола не рисуется.</summary>
        public void SetFloor(double floorMeters, bool ready)
        {
            floorYm = floorMeters;
            floorReady = ready;
            InvalidateVisual();
        }

        public void SetUsers(IReadOnlyList<(int id, ReconstructedPose pose)> newUsers)
        {
            users = newUsers ?? EmptyUsers;
            InvalidateVisual();
        }

        protected override void OnRender(DrawingContext dc)
        {
            var w = ActualWidth;
            var h = ActualHeight;
            dc.DrawRectangle(Background, null, new Rect(0, 0, w, h));
            if (w < 50 || h < 50)
            {
                return;
            }

            if (axon)
            {
                // подсказка вращения вместо заголовка (S118, T109t4): «Вращение: мышь или
                // стрелки» тусклым в левом верхнем углу холста
                var hint = textStack.MakeText("Вращение: мышь или стрелки", HintFontSize, LabelBrush);
                textStack.Caption(dc, hint, 12, 10);
                DrawAxon(dc, w, h);
            }
            else if (top)
            {
                // подпись панели прижата к правому верхнему углу: слева она пересекается с осевой меткой «5 м»
                var ft = textStack.MakeText(title, 13, LabelBrush);
                textStack.Caption(dc, ft, w - ft.Width - 12, 10);
                SceneViews.DrawTop(dc, w, h, users, TrackerId, GridPen, LabelBrush, textStack.Text);
            }
            else
            {
                var ft = textStack.MakeText(title, 13, LabelBrush);
                textStack.Caption(dc, ft, 12, 10);
                SceneViews.DrawFront(dc, w, h, floorYm, floorReady, users, TrackerId, GridPen, LabelBrush, textStack.Text);
            }
        }

        /// <summary>
        /// Аксонометрия комнаты (S118, T109t2): пол сеткой 1 м, телевизор прямоугольником ScreenPlane,
        /// сенсоры списком Sensors с пирамидой поля зрения 70 на 60 градусов, игрок в PlayerStart лицом
        /// по FacingDeg и живые скелеты людей из кадра. Ортопроекция с поворотом вида мышью и клавишами.
        /// </summary>
        private void DrawAxon(DrawingContext dc, double w, double h)
        {
            foreach (var shape in BuildAxonShapes())
            {
                switch (shape.Kind)
                {
                    case AxonShapeKind.Line:
                        dc.DrawLine(shape.Pen, shape.A, shape.B);
                        break;
                    case AxonShapeKind.Ellipse:
                        dc.DrawEllipse(shape.Pen.Brush, shape.Pen, shape.A, shape.R, shape.R);
                        break;
                    case AxonShapeKind.Label:
                        textStack.Text(dc, shape.Text, shape.A.X, shape.A.Y, LabelFontSize, LabelBrush);
                        break;
                }
            }
        }

        /// <summary>Вид аксонометрии для проверки «экран, сенсор, пол и игрок нарисованы»
        /// (T109t2, масштаб T109t4): масштаб считается по габаритам фигур сцены (телевизор,
        /// сенсоры, игрок, скелеты; сетка пола — фон) после поворота вида — рисунок занимает
        /// не меньше 0,7 меньшей стороны холста по наибольшему измерению; фигуры строятся при
        /// единичном масштабе и пересчитываются от центра холста; подписи сдвигаются от
        /// линий рисунка.</summary>
        private List<AxonShape> BuildAxonShapes()
        {
            var shapes = new List<AxonShape>();
            var w = ActualWidth;
            var h = ActualHeight;
            if (w < 50 || h < 50)
            {
                return shapes;
            }

            var unit = AxonSceneShapes.Collect( // проекция при единичном масштабе
                1.0, w, h, axonViewYawDeg, axonViewPitchDeg, axonScreen, axonFloor,
                axonPlayerStart, axonFacingDeg, axonSensors, users, GridPen, textStack.Text);
            AxonGeometry.FitToCanvas(unit, w, h, GridPen);
            AxonLabelLayout.Place(unit, w, h, text => textStack.MakeText(text, LabelFontSize, LabelBrush), GridPen);
            return unit;
        }

        /// <summary>Клавиши и мышь вращают вид аксонометрии (S118): стрелки влево/вправо — азимут,
        /// вверх/вниз — наклон; перетаскивание мышью вращает за курсором.</summary>
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (!axon)
            {
                return;
            }

            switch (e.Key)
            {
                case Key.Left:
                    RotateAxon(-10.0, 0.0);
                    e.Handled = true;
                    break;
                case Key.Right:
                    RotateAxon(10.0, 0.0);
                    e.Handled = true;
                    break;
                case Key.Up:
                    RotateAxon(0.0, 5.0);
                    e.Handled = true;
                    break;
                case Key.Down:
                    RotateAxon(0.0, -5.0);
                    e.Handled = true;
                    break;
            }
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            if (!axon)
            {
                return;
            }

            axonDragOrigin = e.GetPosition(this);
            Focus();
            CaptureMouse();
            e.Handled = true;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (!axon || axonDragOrigin == null || !IsMouseCaptured)
            {
                return;
            }

            var position = e.GetPosition(this);
            RotateAxon((position.X - axonDragOrigin.Value.X) * 0.4, -(position.Y - axonDragOrigin.Value.Y) * 0.4);
            axonDragOrigin = position;
            e.Handled = true;
        }

        protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonUp(e);
            if (!axon)
            {
                return;
            }

            axonDragOrigin = null;
            if (IsMouseCaptured)
            {
                ReleaseMouseCapture();
            }

            e.Handled = true;
        }
    }
}
