using System;
using System.Collections.Generic;
using System.Globalization;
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
    /// </summary>
    internal sealed class SceneCanvas : FrameworkElement
    {
        private static readonly Brush Background = AxonGeometry.Freeze(new SolidColorBrush(Color.FromRgb(0x14, 0x15, 0x19)));
        private static readonly Pen GridPen = AxonGeometry.Freeze(new Pen(new SolidColorBrush(Color.FromRgb(0x2c, 0x2e, 0x36)), 1));
        private static readonly Pen FloorPen = AxonGeometry.Freeze(new Pen(new SolidColorBrush(Color.FromRgb(0x4c, 0xaf, 0x50)), 2));
        private static readonly Brush LabelBrush = AxonGeometry.Freeze(new SolidColorBrush(Color.FromRgb(0x9a, 0xa0, 0xaa)));
        private static readonly Brush CaptionPillBrush = AxonGeometry.Freeze(new SolidColorBrush(Color.FromArgb(0xB0, 0x10, 0x11, 0x14)));

        private static readonly (int id, ReconstructedPose pose)[] EmptyUsers = Array.Empty<(int id, ReconstructedPose pose)>();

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
                var hint = MakeText("Вращение: мышь или стрелки", HintFontSize, LabelBrush);
                Caption(dc, hint, 12, 10);
                DrawAxon(dc, w, h);
            }
            else if (top)
            {
                // подпись панели прижата к правому верхнему углу: слева она пересекается с осевой меткой «5 м»
                var ft = MakeText(title, 13, LabelBrush);
                Caption(dc, ft, w - ft.Width - 12, 10);
                DrawTop(dc, w, h);
            }
            else
            {
                var ft = MakeText(title, 13, LabelBrush);
                Caption(dc, ft, 12, 10);
                DrawFront(dc, w, h);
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
                        Text(dc, shape.Text, shape.A.X, shape.A.Y, LabelFontSize, LabelBrush);
                        break;
                }
            }
        }

        private static readonly Pen AxonScreenPen = AxonGeometry.Freeze(new Pen(new SolidColorBrush(Color.FromRgb(0x7f, 0xd3, 0xff)), 2));
        private static readonly Pen AxonSensorPen = AxonGeometry.Freeze(new Pen(new SolidColorBrush(Color.FromRgb(0xba, 0x68, 0xc8)), 1.5));
        private static readonly Pen AxonPlayerPen = AxonGeometry.Freeze(new Pen(new SolidColorBrush(Color.FromRgb(0xff, 0xb7, 0x4d)), 2.5));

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

            var unit = CollectAxonShapes(1.0); // проекция при единичном масштабе
            AxonGeometry.FitToCanvas(unit, w, h, GridPen);
            AxonLabelLayout.Place(unit, w, h, text => MakeText(text, LabelFontSize, LabelBrush), GridPen);
            return unit;
        }

        /// <summary>Сбор фигур аксонометрии при заданном масштабе (T109t2): пол сеткой,
        /// телевизор, сенсоры с пирамидами, игрок и живые скелеты; подписи стоят на точках
        /// привязки — их расставляет PlaceAxonLabels (T109t4).</summary>
        private List<AxonShape> CollectAxonShapes(double scale)
        {
            var shapes = new List<AxonShape>();
            var w = ActualWidth;
            var h = ActualHeight;
            var cx = w / 2;
            var cy = h / 2;
            var yaw = axonViewYawDeg * Math.PI / 180.0;
            var pitch = axonViewPitchDeg * Math.PI / 180.0;
            var cosYaw = Math.Cos(yaw);
            var sinYaw = Math.Sin(yaw);
            var cosPitch = Math.Cos(pitch);
            var sinPitch = Math.Sin(pitch);

            Point Project(Vec3 p)
            {
                var x1 = (p.X * cosYaw) + (p.Z * sinYaw);
                var z1 = (-p.X * sinYaw) + (p.Z * cosYaw);
                var y2 = (p.Y * cosPitch) - (z1 * sinPitch);
                return new Point(cx + (x1 * scale), cy - (y2 * scale));
            }

            void Line(Pen pen, Vec3 a, Vec3 b) => shapes.Add(new AxonShape { Kind = AxonShapeKind.Line, Pen = pen, A = Project(a), B = Project(b) });
            void Dot(Pen pen, Vec3 a, double r) => shapes.Add(new AxonShape { Kind = AxonShapeKind.Ellipse, Pen = pen, A = Project(a), R = r });
            void Label(string text, Vec3 a) => shapes.Add(new AxonShape { Kind = AxonShapeKind.Label, Text = text, A = Project(a) });

            // пол (S118): сетка 1 м на высоте пола из сцены, без пола — на нуле сенсора
            var floorY = -(axonFloor?.SensorHeightM ?? 0.0);
            for (var x = -3; x <= 3; x++)
            {
                Line(GridPen, new Vec3(x, floorY, -3.0), new Vec3(x, floorY, 4.0));
            }

            for (var z = -3; z <= 4; z++)
            {
                Line(GridPen, new Vec3(-3.0, floorY, z), new Vec3(3.0, floorY, z));
            }

            // телевизор прямоугольником ScreenPlane (S118): четыре угла замкнутой рамкой
            if (axonScreen is { } screen)
            {
                var c0 = screen.Point(0.0, 0.0);
                var c1 = screen.Point(1.0, 0.0);
                var c2 = screen.Point(1.0, 1.0);
                var c3 = screen.Point(0.0, 1.0);
                Line(AxonScreenPen, c0, c1);
                Line(AxonScreenPen, c1, c2);
                Line(AxonScreenPen, c2, c3);
                Line(AxonScreenPen, c3, c0);
                Label("Телевизор " + screen.DiagonalIn.ToString("0", CultureInfo.InvariantCulture) + "″", c2);
            }

            // сенсоры списком Sensors (S118): точка у нуля сенсора и пирамида поля зрения 70 на 60 градусов
            foreach (var sensor in axonSensors)
            {
                var apex = new Vec3(0.0, 0.0, 0.0);
                Dot(AxonSensorPen, apex, 4);
                Label("Сенсор", new Vec3(0.0, 0.18, 0.0));
                var halfH = 35.0 * Math.PI / 180.0;
                var halfV = 30.0 * Math.PI / 180.0;
                var len = 3.5;
                Vec3 End(double hRad, double vRad)
                {
                    return new Vec3(
                        Math.Sin(hRad) * Math.Cos(vRad) * len,
                        Math.Sin(vRad) * len,
                        -Math.Cos(hRad) * Math.Cos(vRad) * len);
                }

                var e00 = End(-halfH, -halfV);
                var e10 = End(halfH, -halfV);
                var e11 = End(halfH, halfV);
                var e01 = End(-halfH, halfV);
                Line(AxonSensorPen, apex, e00);
                Line(AxonSensorPen, apex, e10);
                Line(AxonSensorPen, apex, e11);
                Line(AxonSensorPen, apex, e01);
                Line(AxonSensorPen, e00, e10);
                Line(AxonSensorPen, e10, e11);
                Line(AxonSensorPen, e11, e01);
                Line(AxonSensorPen, e01, e00);
            }

            // игрок в точке ритуала лицом по FacingDeg (S118): ноги, корпус, линия плеч, голова и стрелка направления
            if (axonPlayerStart is { } start)
            {
                var facing = double.IsNaN(axonFacingDeg) ? 0.0 : axonFacingDeg * Math.PI / 180.0;
                var fwd = new Vec3(Math.Sin(facing), 0.0, Math.Cos(facing));
                var side = new Vec3(Math.Cos(facing), 0.0, -Math.Sin(facing));
                var footL = new Vec3(start.X + (side.X * 0.12), floorY, start.Z + (side.Z * 0.12));
                var footR = new Vec3(start.X - (side.X * 0.12), floorY, start.Z - (side.Z * 0.12));
                var neck = new Vec3(start.X, start.Y + 0.55, start.Z);
                var head = new Vec3(start.X, start.Y + 0.73, start.Z);
                Line(AxonPlayerPen, footL, start);
                Line(AxonPlayerPen, footR, start);
                Line(AxonPlayerPen, start, neck);
                Line(AxonPlayerPen, neck - (side * 0.20), neck + (side * 0.20));
                Dot(AxonPlayerPen, head, 6);
                Line(AxonPlayerPen, start + (fwd * 0.15), start + (fwd * 0.45));
            }

            // живые скелеты людей из кадра (S118)
            foreach (var u in users)
            {
                DrawUser(null, u.id, u.pose, j => Project(new Vec3(j.X, j.Y, j.Z)), shapes);
            }

            return shapes;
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

        /// <summary>Вид спереди (x, y): масштаб и сетка как в GhostCanvas, пол — линия на оценке пола.</summary>
        private void DrawFront(DrawingContext dc, double w, double h)
        {
            var scale = h / 3.2;
            var floorPx = floorReady ? h * 0.86 - (floorYm * scale) : h * 0.86;
            var cx = w / 2;
            var sign = Topology.ScreenXSign(TrackerId);

            for (var m = -3; m <= 3; m++)
            {
                var x = cx + (m * scale);
                dc.DrawLine(GridPen, new Point(x, 0), new Point(x, h));
            }

            for (var m = 1; floorPx - (m * scale) > 0; m++)
            {
                var y = floorPx - (m * scale);
                dc.DrawLine(GridPen, new Point(0, y), new Point(w, y));
            }

            if (floorReady)
            {
                dc.DrawLine(FloorPen, new Point(0, floorPx), new Point(w, floorPx));
                Text(dc, "пол " + floorYm.ToString("0.00", CultureInfo.InvariantCulture) + " м", 6, floorPx - 16, 11, FloorPen.Brush);
            }

            // масштабные метки высоты (S29): 0..3 м от пола вверх, пропускаем метки под подписью панели или у нижней кромки
            for (var m = 0; m <= 3; m++)
            {
                // при готовой оценке пола нулевую линию уже подписывает зелёная метка «пол X.XX м»
                if (m == 0 && floorReady)
                {
                    continue;
                }

                var y = floorPx - (m * scale);
                if (y - 14 < 36 || y > h - 6)
                {
                    continue;
                }

                Text(dc, m.ToString(CultureInfo.InvariantCulture) + " м", 10, y - 14, 11, LabelBrush);
            }

            foreach (var u in users)
            {
                DrawUser(dc, u.id, u.pose, j => new Point(cx + (sign * j.X * scale), floorPx - (j.Y * scale)));
            }
        }

        /// <summary>Вид сверху (x, z): сенсор у нижней кромки, глубина — вверх по экрану, сетка 1 м.</summary>
        private void DrawTop(DrawingContext dc, double w, double h)
        {
            var scale = Math.Min((h - 40) / 5.0, w / 5.0);
            var cx = w / 2;
            var originY = h - 20;
            var sign = Topology.ScreenXSign(TrackerId);

            for (var m = 0; m <= 5; m++)
            {
                var y = originY - (m * scale);
                dc.DrawLine(GridPen, new Point(0, y), new Point(w, y));
                Text(dc, m + " м", 10, y - 14, 11, LabelBrush);
            }

            for (var m = -2; m <= 2; m++)
            {
                var x = cx + (m * scale);
                dc.DrawLine(GridPen, new Point(x, 0), new Point(x, h));
            }

            dc.DrawEllipse(null, new Pen(LabelBrush, 1), new Point(cx, originY), 5, 5);
            Text(dc, "сенсор", cx + 8, originY - 8, 11, LabelBrush);

            foreach (var u in users)
            {
                DrawUser(dc, u.id, u.pose, j => new Point(cx + (sign * j.X * scale), originY - (j.Z * scale)));
            }
        }

        private void DrawUser(
            DrawingContext? dc, int id, ReconstructedPose pose, Func<ReconstructedJoint, Point> map, List<AxonShape>? sink = null)
        {
            SkeletonBones.Draw(dc, id, pose, map, sink, Text);
        }

        private FormattedText MakeText(string text, double size, Brush brush)
        {
            return new FormattedText(text, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, new Typeface("Segoe UI"), size, brush, VisualTreeHelper.GetDpi(this).PixelsPerDip);
        }

        /// <summary>Подпись вида (S29): пилюля-подложка скруглённым прямоугольником, чтобы текст читался поверх линий сетки.</summary>
        private void Caption(DrawingContext dc, FormattedText ft, double x, double y)
        {
            dc.DrawRoundedRectangle(CaptionPillBrush, null, new Rect(x - 8, y - 4, ft.Width + 16, ft.Height + 8), 4, 4);
            dc.DrawText(ft, new Point(x, y));
        }

        private void Text(DrawingContext dc, string text, double x, double y, double size, Brush brush)
        {
            dc.DrawText(MakeText(text, size, brush), new Point(x, y));
        }
    }
}
