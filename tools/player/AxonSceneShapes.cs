// T111f8ea5: сбор фигур аксонометрии, вынесен из SceneCanvas.cs (второй шаг дробления
// длинного файла по правилу размеров). Код перенесён слово в слово; состояние холста
// (размеры, вид, сцена, люди) передаётся явными параметрами статического входа Collect.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;

namespace DanceLab.Player
{
    /// <summary>
    /// Сбор фигур аксонометрии (S118, T109t2): пол сеткой 1 м, телевизор прямоугольником
    /// ScreenPlane, сенсоры списком Sensors с пирамидой поля зрения 70 на 60 градусов, игрок
    /// в PlayerStart лицом по FacingDeg и живые скелеты людей из кадра. Ортопроекция с
    /// поворотом вида; подписи стоят на точках привязки — их расставляет AxonLabelLayout.Place.
    /// </summary>
    internal sealed class AxonSceneShapes
    {
        private static readonly Pen AxonScreenPen = AxonGeometry.Freeze(new Pen(new SolidColorBrush(Color.FromRgb(0x7f, 0xd3, 0xff)), 2));
        private static readonly Pen AxonSensorPen = AxonGeometry.Freeze(new Pen(new SolidColorBrush(Color.FromRgb(0xba, 0x68, 0xc8)), 1.5));
        private static readonly Pen AxonPlayerPen = AxonGeometry.Freeze(new Pen(new SolidColorBrush(Color.FromRgb(0xff, 0xb7, 0x4d)), 2.5));

        private readonly List<AxonShape> shapes = new List<AxonShape>();
        private readonly Pen gridPen;
        private readonly double scale;
        private readonly double cx;
        private readonly double cy;
        private readonly double cosYaw;
        private readonly double sinYaw;
        private readonly double cosPitch;
        private readonly double sinPitch;
        private readonly ScreenPlane? axonScreen;
        private readonly FloorInfo? axonFloor;
        private readonly Vec3? axonPlayerStart;
        private readonly double axonFacingDeg;
        private readonly IReadOnlyList<string> axonSensors;
        private readonly IReadOnlyList<(int id, ReconstructedPose pose)> users;
        private readonly Action<DrawingContext, string, double, double, double, Brush> drawText;

        /// <summary>Сбор фигур аксонометрии при заданном масштабе (T109t2): состояние холста
        /// явными параметрами; масштаб по габаритам фигур сцены считает BuildAxonShapes
        /// через AxonGeometry.FitToCanvas.</summary>
        public static List<AxonShape> Collect(
            double scale, double w, double h, double yawDeg, double pitchDeg,
            ScreenPlane? screen, FloorInfo? floor, Vec3? playerStart, double facingDeg,
            IReadOnlyList<string> sensors, IReadOnlyList<(int id, ReconstructedPose pose)> users,
            Pen gridPen, Action<DrawingContext, string, double, double, double, Brush> drawText)
        {
            return new AxonSceneShapes(scale, w, h, yawDeg, pitchDeg, screen, floor, playerStart, facingDeg, sensors, users, gridPen, drawText).Build();
        }

        private AxonSceneShapes(
            double scale, double w, double h, double yawDeg, double pitchDeg,
            ScreenPlane? screen, FloorInfo? floor, Vec3? playerStart, double facingDeg,
            IReadOnlyList<string> sensors, IReadOnlyList<(int id, ReconstructedPose pose)> users,
            Pen gridPen, Action<DrawingContext, string, double, double, double, Brush> drawText)
        {
            var yaw = yawDeg * Math.PI / 180.0;
            var pitch = pitchDeg * Math.PI / 180.0;
            this.scale = scale;
            cx = w / 2;
            cy = h / 2;
            cosYaw = Math.Cos(yaw);
            sinYaw = Math.Sin(yaw);
            cosPitch = Math.Cos(pitch);
            sinPitch = Math.Sin(pitch);
            axonScreen = screen;
            axonFloor = floor;
            axonPlayerStart = playerStart;
            axonFacingDeg = facingDeg;
            axonSensors = sensors ?? Array.Empty<string>();
            this.users = users;
            this.gridPen = gridPen;
            this.drawText = drawText;
        }

        private List<AxonShape> Build()
        {
            AddFloorGrid();
            AddScreen();
            AddSensors();
            AddPlayer();
            AddUsers();
            return shapes;
        }

        private Point Project(Vec3 p)
        {
            var x1 = (p.X * cosYaw) + (p.Z * sinYaw);
            var z1 = (-p.X * sinYaw) + (p.Z * cosYaw);
            var y2 = (p.Y * cosPitch) - (z1 * sinPitch);
            return new Point(cx + (x1 * scale), cy - (y2 * scale));
        }

        private void Line(Pen pen, Vec3 a, Vec3 b) => shapes.Add(new AxonShape { Kind = AxonShapeKind.Line, Pen = pen, A = Project(a), B = Project(b) });

        private void Dot(Pen pen, Vec3 a, double r) => shapes.Add(new AxonShape { Kind = AxonShapeKind.Ellipse, Pen = pen, A = Project(a), R = r });

        private void Label(string text, Vec3 a) => shapes.Add(new AxonShape { Kind = AxonShapeKind.Label, Text = text, A = Project(a) });

        // пол (S118): сетка 1 м на высоте пола из сцены, без пола — на нуле сенсора
        private void AddFloorGrid()
        {
            var floorY = -(axonFloor?.SensorHeightM ?? 0.0);
            for (var x = -3; x <= 3; x++)
            {
                Line(gridPen, new Vec3(x, floorY, -3.0), new Vec3(x, floorY, 4.0));
            }

            for (var z = -3; z <= 4; z++)
            {
                Line(gridPen, new Vec3(-3.0, floorY, z), new Vec3(3.0, floorY, z));
            }
        }

        // телевизор прямоугольником ScreenPlane (S118): четыре угла замкнутой рамкой
        private void AddScreen()
        {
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
        }

        // сенсоры списком Sensors (S118): точка у нуля сенсора и пирамида поля зрения 70 на 60 градусов
        private void AddSensors()
        {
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
        }

        // игрок в точке ритуала лицом по FacingDeg (S118): ноги, корпус, линия плеч, голова и стрелка направления
        private void AddPlayer()
        {
            if (axonPlayerStart is { } start)
            {
                var facing = double.IsNaN(axonFacingDeg) ? 0.0 : axonFacingDeg * Math.PI / 180.0;
                var fwd = new Vec3(Math.Sin(facing), 0.0, Math.Cos(facing));
                var side = new Vec3(Math.Cos(facing), 0.0, -Math.Sin(facing));
                var floorY = -(axonFloor?.SensorHeightM ?? 0.0);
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
        }

        // живые скелеты людей из кадра (S118)
        private void AddUsers()
        {
            foreach (var u in users)
            {
                SkeletonBones.Draw(null, u.id, u.pose, j => Project(new Vec3(j.X, j.Y, j.Z)), shapes, drawText);
            }
        }
    }
}
