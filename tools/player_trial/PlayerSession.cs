using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using DanceLab.Capture;
using DanceLab.Capture.Kinect;
using DanceLab.Capture.Nuitrack;
using DanceLab.Core.Reconstruction;
using DanceLab.View;

namespace PlayerTrial
{
    /// <summary>
    /// Урезанная копия tools/sensor_view/LiveSession.cs для пробы: без глубины и записи.
    /// Один запущенный трекер; обработчики приходят на потоках трекера и ничего не блокируют.
    /// Latest отдаёт последний кадр (с достройкой), рядом достроенная поза и длины костей каждого человека.
    /// </summary>
    internal sealed class PlayerSession : IDisposable
    {
        private readonly object sync = new object();
        private readonly IPoseSource pose;
        private readonly Func<string?> lastError;
        private readonly Func<string> version;
        private readonly Stopwatch clock = new Stopwatch();
        private readonly MultiUserReconstructor reconstructor;
        private SkeletonFrame? latest;

        // S132: углы лица последнего кадра (TryReadFaceAngles); TryGetUser подмешивает их только телу игрока.
        private bool faceValid;
        private double faceYaw;
        private double facePitch;

        // S132: номер тела игрока (TrackedUser.Id) для лица; единственный писатель — окно (UpdatePlayerPicker).
        private int? faceBodyId;

        // internal: синтетические тесты без сенсора (PlayerSessionFaceTests) собирают сессию на фейковом источнике.
        internal PlayerSession(string key, IPoseSource pose, Func<string?> lastError, Func<string> version)
        {
            Key = key;
            TrackerId = Topology.TrackerId(key);
            this.pose = pose;
            this.lastError = lastError;
            this.version = version;
            reconstructor = new MultiUserReconstructor(TrackerId);
            pose.FrameReceived += OnSkeleton;
        }

        public string Key { get; }

        /// <summary>Живой источник кадров: нужен LiveRecorder для записи сессии.</summary>
        public IPoseSource Source => pose;

        /// <summary>
        /// Номер тела игрока для привязки лица (S132, specs/player/trial-scene-players.md): передаётся источнику
        /// лица (KinectPoseSource.FaceBodyId; источники без такой настройки — Nuitrack, запись — пропускаются,
        /// как соседняя настройка EnableFace) и сужает TryReadFaceAngles и TryGetUser на тело игрока при любом
        /// числе людей в кадре. Не задан — прежнее правило: углы только при ровно одном человеке в кадре.
        /// </summary>
        public int? FaceBodyId
        {
            get
            {
                lock (sync)
                {
                    return faceBodyId;
                }
            }

            set
            {
                lock (sync)
                {
                    faceBodyId = value;
                }

                if (pose is KinectPoseSource kinect)
                {
                    kinect.FaceBodyId = value;
                }
            }
        }

        public string TrackerId { get; }

        public string Version => version();

        public string? LastError => lastError();

        public TimeSpan Elapsed => clock.Elapsed;

        public double SkeletonFps
        {
            get
            {
                lock (sync)
                {
                    return skeleton.Fps;
                }
            }
        }

        private readonly StreamStats skeleton = new StreamStats(90);

        public static PlayerSession Create(string key)
        {
            if (key == "nuitrack-ai" || key == "nuitrack-native")
            {
                // нативный режим оставляет Skeletonization.Type из конфига Nuitrack, AI ставит CNN_HPE
                var n = new NuitrackPoseSource("viewer", key == "nuitrack-ai" ? "CNN_HPE" : null) { UseColorSensor = false };
                return new PlayerSession(key, n, () => n.LastError, () => n.Version);
            }

            // S132: лицо Kinect нужно в игре — кивок и покачивание считаются по углам головы; тело игрока для лица окно ставит через FaceBodyId.
            var k = new KinectPoseSource("viewer") { EnableFace = true };
            return new PlayerSession(key, k, () => null, () => k.Version);
        }

        /// <summary>
        /// Сессия по записи сенсора (specs/player/trial-replay.md, раздел «Игра», T111b): тот же
        /// конструктор и достройка (MultiUserReconstructor), что у живого сенсора; источник —
        /// ReplayPoseSource. Ошибка чтения записи (InvalidOperationException) вылетает отсюда
        /// при создании источника и показывается окном как ошибка запуска сенсора, поэтому
        /// LastError всегда null. Версия — «replay &lt;имя файла&gt;». Трекер достройки — по
        /// заголовку записи (nuitrack-записи реконструируются по nuitrack-топологии).
        /// </summary>
        public static PlayerSession CreateReplay(string path, double speed, bool loop)
        {
            var replay = new ReplayPoseSource(path, speed, loop);
            var key = replay.TrackerId == Topology.Nuitrack ? "nuitrack-ai" : "kinect";
            return new PlayerSession(key, replay, () => null, () => "replay " + Path.GetFileName(path));
        }

        public void Start()
        {
            pose.Start();
            clock.Restart();
        }

        /// <summary>Последний кадр (достроенный), null пока кадров нет.</summary>
        public SkeletonFrame? Latest
        {
            get
            {
                lock (sync)
                {
                    return latest;
                }
            }
        }

        /// <summary>Достроенная поза и снимок длин костей человека из последнего кадра.</summary>
        public bool TryGetUser(int id, out ReconstructedPose pose, out IReadOnlyDictionary<string, LimbLengths> lengths)
        {
            lock (sync)
            {
                if (!reconstructor.TryGetUser(id, out pose, out lengths))
                {
                    return false;
                }

                // S132: углы из того же кадра (замок общий), значения не меняются; подмешиваются только телу игрока.
                // faceBodyId не задан — прежнее правило: в кадре ровно один человек, и достроенный id и есть он.
                if (faceValid && (faceBodyId == null || faceBodyId == id))
                {
                    pose = pose.WithHeadAngles(faceYaw, facePitch);
                }

                return true;
            }
        }

        public void Dispose()
        {
            pose.FrameReceived -= OnSkeleton;
            try
            {
                pose.Stop();
            }
            finally
            {
                pose.Dispose();
            }
        }

        /// <summary>
        /// Делегат к FaceAngleReader.TryReadFaceAngles (вынесено, T111f8sd4): правило чтения углов
        /// и его история — в комментарии там. Сигнатура прежняя: её читают тесты
        /// (PlayerSessionFaceTests, PlayerSessionFaceAnglesTests).
        /// </summary>
        internal static bool TryReadFaceAngles(SkeletonFrame? frame, out double yawDeg, out double pitchDeg, int? faceBodyId = null)
        {
            return FaceAngleReader.TryReadFaceAngles(frame, out yawDeg, out pitchDeg, faceBodyId);
        }

        private void OnSkeleton(SkeletonFrame f)
        {
            SkeletonFrame? rebuilt = null;
            try
            {
                rebuilt = reconstructor.Process(f);
            }
            catch (Exception)
            {
                reconstructor.Reset();
            }

            lock (sync)
            {
                latest = rebuilt ?? f;
                skeleton.Add(f.DeviceTimeUs);
                faceValid = TryReadFaceAngles(f, out faceYaw, out facePitch, faceBodyId);
            }
        }
    }
}
