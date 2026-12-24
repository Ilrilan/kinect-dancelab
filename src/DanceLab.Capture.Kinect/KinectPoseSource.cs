using System;
using System.Collections.Generic;
using Microsoft.Kinect;

[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("DanceLab.Capture.Tests")]

namespace DanceLab.Capture.Kinect
{
    /// <summary>
    /// Источник на Kinect SDK 2.0. Скелет: 25 суставов в метрах, система координат сенсора, состояние
    /// tracked, inferred или not-tracked, плоскость пола из BodyFrame. Глубина uint16 миллиметры,
    /// цвет в сыром формате YUY2 (без преобразования). Лицо (Kinect Face API) ведёт KinectFaceTracker,
    /// читатели изображений — KinectImageReaders, чистые отображения кадра — KinectFrameMapping
    /// (T111f8sc3).
    /// </summary>
    public sealed class KinectPoseSource : IPoseSource, IRawImageSource
    {
        public const string Id = "kinect-sdk-2";
        private readonly KinectSensor sensor;
        private readonly string sensorId;
        private readonly object sync = new object();
        private readonly KinectFaceTracker faceTracker = new KinectFaceTracker();
        private readonly KinectImageReaders images = new KinectImageReaders();
        private BodyFrameReader? bodyReader;
        private Body[]? bodies;
        private bool intrinsicsSent;
        private int opened;
        private bool disposed;

        public KinectPoseSource(string sensorId)
        {
            this.sensorId = sensorId;
            var s = KinectSensor.GetDefault();
            sensor = s ?? throw new InvalidOperationException("Kinect не найден (KinectSensor.GetDefault вернул null).");
            var depth = sensor.DepthFrameSource.FrameDescription;
            var color = sensor.ColorFrameSource.FrameDescription;
            Sensor = new SensorInfo(
                sensorId,
                null,
                new FrameSize(depth.Width, depth.Height, 30, "Depth16"),
                new FrameSize(color.Width, color.Height, 30, "Yuy2"));
            images.DepthFrame += f => DepthReceived?.Invoke(f);
            images.ColorFrame += f => ColorReceived?.Invoke(f);
        }

        /// <summary>
        /// Включить определение лица (Kinect Face API): лицо находится, только когда обращено к сенсору, поэтому это признак «лицом» (S6 просмотрщика).
        /// Результат попадает в Scene.Other каждого кадра: faceTracked, faceYawDeg, facePitchDeg, faceLookingAway, faceEngaged,
        /// faceBodyId (S132: номер тела, к которому привязано лицо, — рядом с углами). Задаётся до Start.
        /// </summary>
        public bool EnableFace { get; set; }

        /// <summary>
        /// Номер тела игрока (TrackedUser.Id кадра), к которому привязывается лицо Kinect (S132); задаёт владелец
        /// сессии, можно в любой момент. Задан — лицо ведёт тело с этим номером при любом числе людей в кадре
        /// (соответствие «номер человека кадра → TrackingId тела»); не задан — прежнее правило: единственное тело кадра.
        /// </summary>
        public int? FaceBodyId { get; set; }

        public string TrackerId => Id;

        public SensorInfo Sensor { get; private set; }

        /// <summary>Kinect SDK считает сенсор доступным (поток данных идёт).</summary>
        public bool IsAvailable => sensor.IsAvailable;

        public string Version => typeof(KinectSensor).Assembly.GetName().Version?.ToString() ?? "unknown";

        public event Action<SkeletonFrame>? FrameReceived;

        public event Action<ImageFrame>? DepthReceived;

        public event Action<ImageFrame>? ColorReceived;

        public void Start()
        {
            OpenSensor();
            lock (sync)
            {
                if (bodyReader != null)
                {
                    return;
                }

                bodyReader = sensor.BodyFrameSource.OpenReader();
                bodyReader.FrameArrived += OnBodyFrame;
                if (EnableFace)
                {
                    faceTracker.Open(sensor);
                }
            }
        }

        public void Stop()
        {
            lock (sync)
            {
                if (bodyReader != null)
                {
                    bodyReader.FrameArrived -= OnBodyFrame;
                    bodyReader.Dispose();
                    bodyReader = null;
                }

                faceTracker.Close();
            }

            CloseSensorIfIdle();
        }

        public void StartImages()
        {
            OpenSensor();
            lock (sync)
            {
                images.Open(sensor);
            }
        }

        public void StopImages()
        {
            lock (sync)
            {
                images.Close();
            }

            CloseSensorIfIdle();
        }

        public void Dispose()
        {
            if (disposed)
            {
                return;
            }

            disposed = true;
            Stop();
            StopImages();
        }

        private void OpenSensor()
        {
            if (System.Threading.Interlocked.Exchange(ref opened, 1) == 0)
            {
                sensor.Open();
            }
        }

        private void CloseSensorIfIdle()
        {
            lock (sync)
            {
                if (bodyReader == null && !images.IsOpen && System.Threading.Interlocked.Exchange(ref opened, 0) == 1)
                {
                    sensor.Close();
                }
            }
        }

        /// <summary>
        /// Выбор тела для лица Kinect (S132): FaceBodyId задан — лицо ведёт тело кадра с этим номером при любом
        /// числе людей; не задан — прежнее правило, первое отслеживаемое тело кадра (firstTracked). Чистая функция
        /// без сенсора — проверяется тестом FaceBindingTests; сама перепривязка FaceFrameSource (IsTrackingIdValid,
        /// смена TrackingId при отличии от текущего) — в KinectFaceTracker.BindIfNeeded, без сенсора не проверяется.
        /// </summary>
        internal static bool FaceBindsToBody(int? faceBodyId, int userId, bool firstTracked)
        {
            return KinectFaceTracker.FaceBindsToBody(faceBodyId, userId, firstTracked);
        }

        private void OnBodyFrame(object? sender, BodyFrameArrivedEventArgs e)
        {
            var handler = FrameReceived;
            if (handler == null)
            {
                return;
            }

            using (var frame = e.FrameReference.AcquireFrame())
            {
                if (frame == null)
                {
                    return;
                }

                var host = DateTime.UtcNow.Ticks;
                if (bodies == null || bodies.Length != sensor.BodyFrameSource.BodyCount)
                {
                    bodies = new Body[sensor.BodyFrameSource.BodyCount];
                }

                frame.GetAndRefreshBodyData(bodies);
                var users = new List<TrackedUser>();
                foreach (var body in bodies)
                {
                    if (body == null || !body.IsTracked)
                    {
                        continue;
                    }

                    var joints = new List<RawJoint>(body.Joints.Count);
                    foreach (var kv in body.Joints)
                    {
                        var j = kv.Value;
                        joints.Add(new RawJoint(kv.Key.ToString(), j.Position.X, j.Position.Y, j.Position.Z, null, KinectFrameMapping.StateName(j.TrackingState)));
                    }

                    var userId = unchecked((int)body.TrackingId);
                    users.Add(new TrackedUser(userId, joints));
                    faceTracker.BindIfNeeded(FaceBodyId, userId, users.Count == 1, body.TrackingId); // S132: лицо ведёт тело игрока
                }

                var plane = frame.FloorClipPlane;
                var floor = KinectFrameMapping.FloorPlane(plane.X, plane.Y, plane.Z, plane.W);
                var floorY = SceneInfo.FloorYFromPlane(floor); // trial T17: высота пола сенсора, сменилась — пересчиталась
                Dictionary<string, object>? other = null;
                if (!intrinsicsSent)
                {
                    intrinsicsSent = true;
                    var k = sensor.CoordinateMapper.GetDepthCameraIntrinsics();
                    other = KinectFrameMapping.IntrinsicsToDictionary(k.FocalLengthX, k.FocalLengthY, k.PrincipalPointX, k.PrincipalPointY, k.RadialDistortionSecondOrder, k.RadialDistortionFourthOrder, k.RadialDistortionSixthOrder);
                }

                if (faceTracker.HasSource)
                {
                    other ??= new Dictionary<string, object>();
                    faceTracker.ApplyTo(other, users.Count);
                }

                var scene = (floor == null && other == null) ? null : new SceneInfo(floor, other);
                handler(new SkeletonFrame((long)(frame.RelativeTime.TotalMilliseconds * 1000.0), host, users, scene, floorY));
            }
        }
    }
}
