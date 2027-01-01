using System;
using System.Collections.Generic;
using System.Linq;
using DanceLab.Core.Reconstruction;

namespace DanceLab.Capture
{
    /// <summary>Параметры потока кадров, как их сообщает трекер.</summary>
    public sealed class FrameSize
    {
        public FrameSize(int width, int height, double fps, string format)
        {
            Width = width;
            Height = height;
            Fps = fps;
            Format = format;
        }

        public int Width { get; }
        public int Height { get; }
        public double Fps { get; }
        public string Format { get; }
    }

    public sealed class SensorInfo
    {
        public SensorInfo(string id, string? serial, FrameSize? depth, FrameSize? color)
        {
            Id = id;
            Serial = serial;
            Depth = depth;
            Color = color;
        }

        public string Id { get; }
        public string? Serial { get; }
        public FrameSize? Depth { get; }
        public FrameSize? Color { get; }
    }

    /// <summary>Сустав как его отдал трекер: имя трекера, метры, система координат сенсора.</summary>
    public sealed class RawJoint
    {
        public RawJoint(string name, double x, double y, double z, double? conf = null, string? state = null)
        {
            Name = name;
            X = x;
            Y = y;
            Z = z;
            Conf = conf;
            State = state;
        }

        public string Name { get; }
        public double X { get; }
        public double Y { get; }
        public double Z { get; }
        public double? Conf { get; }

        /// <summary>tracked, inferred, not-tracked или null, если трекер состояние не даёт.</summary>
        public string? State { get; }

        /// <summary>Перевод в минимальный тип ядра Reconstruction (T112s-a1): делегирует Conversion.ToCore.</summary>
        public static implicit operator SourceJoint(RawJoint j) => Conversion.ToCore(j);
    }

    public sealed class TrackedUser
    {
        public TrackedUser(int id, IReadOnlyList<RawJoint> joints)
        {
            Id = id;
            Joints = joints;
        }

        public int Id { get; }
        public IReadOnlyList<RawJoint> Joints { get; }
    }

    /// <summary>Сведения о сцене, которые трекер отдаёт сам.</summary>
    public sealed class SceneInfo
    {
        public SceneInfo(double[]? floorPlane, IReadOnlyDictionary<string, object>? other = null)
        {
            if (floorPlane != null && floorPlane.Length != 4)
            {
                throw new ArgumentException("Плоскость пола задаётся четырьмя числами a, b, c, d.", nameof(floorPlane));
            }

            FloorPlane = floorPlane;
            Other = other;
        }

        /// <summary>Плоскость пола ax+by+cz+d=0 в системе сенсора, метры, или null.</summary>
        public double[]? FloorPlane { get; }

        public IReadOnlyDictionary<string, object>? Other { get; }

        /// <summary>
        /// Высота пола в системе координат сенсора (м) из плоскости в hessian-форме (player T17):
        /// точка пола на оси Y при x=z=0, то есть y = -d/b. Kinect FloorClipPlane (x,y,z) — нормаль,
        /// w — расстояние до плоскости (Microsoft.Kinect.xml). Нулевая плоскость (пол не измерен),
        /// b≈0 (вертикальная плоскость — проекции на Y нет) или кривая длина — null.
        /// </summary>
        public static double? FloorYFromPlane(double[]? floorPlane)
        {
            if (floorPlane == null || floorPlane.Length != 4)
            {
                return null;
            }

            var a = floorPlane[0];
            var b = floorPlane[1];
            var c = floorPlane[2];
            var d = floorPlane[3];
            if (a == 0 && b == 0 && c == 0 && d == 0)
            {
                return null;
            }

            return Math.Abs(b) < 1e-6 ? null : -d / b;
        }
    }

    /// <summary>Источник оценки пола живой сцены (player T17).</summary>
    public enum FloorSource
    {
        /// <summary>Данных нет — «оцениваю».</summary>
        Estimating,

        /// <summary>Пол от трекера: SkeletonFrame.FloorY из FloorClipPlane (Kinect).</summary>
        Tracker,

        /// <summary>Оценка по лодыжкам, 2-й перцентиль (player S15, fallback).</summary>
        Ankles,
    }

    public sealed class SkeletonFrame
    {
        public SkeletonFrame(long deviceTimeUs, long hostTimeUtcTicks, IReadOnlyList<TrackedUser> users, SceneInfo? scene = null, double? floorY = null)
        {
            DeviceTimeUs = deviceTimeUs;
            HostTimeUtcTicks = hostTimeUtcTicks;
            Users = users;
            Scene = scene;
            FloorY = floorY;
        }

        public long DeviceTimeUs { get; }
        public long HostTimeUtcTicks { get; }
        public IReadOnlyList<TrackedUser> Users { get; }
        public SceneInfo? Scene { get; }

        /// <summary>
        /// Высота пола в системе координат сенсора, м (player T17): KinectPoseSource считает её из
        /// FloorClipPlane каждого BodyFrame (SceneInfo.FloorYFromPlane), Nuitrack пола не даёт — null.
        /// В записи живёт внутри scene.other: схема capture-record не допускает новых полей кадра
        /// верхнего уровня; старые записи без поля читаются как null.
        /// </summary>
        public double? FloorY { get; }

        /// <summary>
        /// Выбор пола живой сцены (player T17/S15): валидный FloorY последнего кадра приоритетнее
        /// оценки по лодыжкам. Валидность — конечное число в разумном диапазоне (|y| меньше 3 м;
        /// NaN и бесконечность отсекаются сравнением). FloorY нет (Nuitrack, старые записи) —
        /// готовая оценка по лодыжкам, иначе «оцениваю».
        /// </summary>
        public static FloorSource PickFloorSource(double? frameFloorY, bool anklesReady)
        {
            if (frameFloorY.HasValue && Math.Abs(frameFloorY.Value) < 3.0)
            {
                return FloorSource.Tracker;
            }

            return anklesReady ? FloorSource.Ankles : FloorSource.Estimating;
        }

        /// <summary>Перевод в минимальный кадр ядра Reconstruction (T112s-a1): время, люди и суставы; сцена ядром не читается.</summary>
        public static implicit operator SourceFrame(SkeletonFrame f) => Conversion.ToCore(f);
    }

    /// <summary>Кадр глубины или цвета как отдал трекер, без преобразования. Буфер принадлежит получателю.</summary>
    public sealed class ImageFrame
    {
        public ImageFrame(long deviceTimeUs, long hostTimeUtcTicks, int width, int height, string format, byte[] data)
        {
            DeviceTimeUs = deviceTimeUs;
            HostTimeUtcTicks = hostTimeUtcTicks;
            Width = width;
            Height = height;
            Format = format;
            Data = data;
        }

        public long DeviceTimeUs { get; }
        public long HostTimeUtcTicks { get; }
        public int Width { get; }
        public int Height { get; }
        public string Format { get; }
        public byte[] Data { get; }
    }

    public interface IPoseSource : IDisposable
    {
        /// <summary>kinect-sdk-2 или nuitrack.</summary>
        string TrackerId { get; }

        SensorInfo Sensor { get; }

        /// <summary>Сенсор отдаёт данные (для Kinect SDK это IsAvailable).</summary>
        bool IsAvailable { get; }

        void Start();

        void Stop();

        /// <summary>Вызывается на потоке трекера. Подписчик не должен блокировать.</summary>
        event Action<SkeletonFrame> FrameReceived;
    }

    /// <summary>Способность источника: привязка лица Kinect к номеру тела (S132); источники без лица её не объявляют.</summary>
    public interface IFaceBodyIdSource
    {
        /// <summary>Номер тела игрока (TrackedUser.Id кадра), к которому привязывается лицо Kinect; null не задан.</summary>
        int? FaceBodyId { get; set; }
    }

    /// <summary>Способность источника: длительность записи (источник «из записи»).</summary>
    public interface IRecordDurationSource
    {
        /// <summary>Длительность записи, с: время последнего кадра от первого.</summary>
        double DurationSec { get; }
    }

    public interface IRawImageSource : IDisposable
    {
        void StartImages();

        void StopImages();

        event Action<ImageFrame> DepthReceived;

        event Action<ImageFrame> ColorReceived;
    }

    /// <summary>
    /// Граница захвата и Reconstruction (T112s-a1, D1): перевод типов захвата в минимальные типы
    /// ядра (ToCore, одна функция перевода) и достроенной позы обратно в кадр захвата (ToFrame,
    /// логика переехала из DanceLab.Core.Reconstruction.Conversion без изменений; ядро больше
    /// не ссылается на захват). Неявные операторы на RawJoint и SkeletonFrame делегируют ToCore.
    /// </summary>
    public static class Conversion
    {
        public const string StateReconstructed = "reconstructed";
        public const string StateExtrapolated = "extrapolated";

        /// <summary>Кадр захвата в минимальный кадр ядра: время, люди, суставы; сцена и пол ядром не читаются.</summary>
        public static SourceFrame ToCore(SkeletonFrame f) =>
            new SourceFrame(f.DeviceTimeUs, f.HostTimeUtcTicks, f.Users.Select(u => new SourceUser(u.Id, u.Joints.Select(ToCore).ToList())).ToList());

        /// <summary>Сустав захвата в минимальный сустав ядра.</summary>
        public static SourceJoint ToCore(RawJoint j) => new SourceJoint(j.Name, j.X, j.Y, j.Z, j.Conf, j.State);

        /// <summary>
        /// Достроенная поза обратно в кадр слоя захвата (для просмотрщика и записи): Measured: tracked, Reconstructed: reconstructed, Extrapolated: extrapolated,
        /// Invalid: нули, уверенность 0, not-tracked. Время, сцена и идентификатор человека берутся из исходного кадра.
        /// </summary>
        public static SkeletonFrame ToFrame(ReconstructedPose pose, SkeletonFrame source)
        {
            if (pose.Joints.Count == 0 || source.Users.Count == 0)
            {
                return new SkeletonFrame(source.DeviceTimeUs, source.HostTimeUtcTicks, new List<TrackedUser>(), source.Scene);
            }

            var joints = new List<RawJoint>(pose.Joints.Count);
            foreach (var j in pose.Joints)
            {
                var state = j.Origin == JointOrigin.Measured ? "tracked" : j.Origin == JointOrigin.Reconstructed ? StateReconstructed : j.Origin == JointOrigin.Extrapolated ? StateExtrapolated : "not-tracked";
                var pos = j.Origin == JointOrigin.Invalid ? (0.0, 0.0, 0.0) : (j.X, j.Y, j.Z);
                joints.Add(new RawJoint(j.Name, pos.Item1, pos.Item2, pos.Item3, j.Origin == JointOrigin.Invalid ? 0 : j.Confidence, state));
            }

            return new SkeletonFrame(source.DeviceTimeUs, source.HostTimeUtcTicks, new List<TrackedUser> { new TrackedUser(source.Users[0].Id, joints) }, source.Scene);
        }
    }
}
