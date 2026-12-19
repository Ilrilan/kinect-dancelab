using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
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

        // T110n: углы лица последнего кадра (TryReadFaceAngles); TryGetUser подмешивает их в позу.
        private bool faceValid;
        private double faceYaw;
        private double facePitch;

        private PlayerSession(string key, IPoseSource pose, Func<string?> lastError, Func<string> version)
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

            // T110n: лицо Kinect нужно в игре — кивок и покачивание считаются по углам головы.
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

                // T110n: углы из того же кадра (замок общий), значения не меняются.
                if (faceValid)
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
        /// Углы лица из кадра сенсора (T110n, specs/player/trial-replay.md): истинно только когда
        /// в кадре ровно один человек и сцена несёт faceTracked = true и конечные faceYawDeg и
        /// facePitchDeg (значения лежат как double, float или строка). Иначе ложь и нули.
        /// Значения углов не меняются: без инверсии знаков и насыщения.
        /// </summary>
        internal static bool TryReadFaceAngles(SkeletonFrame? frame, out double yawDeg, out double pitchDeg)
        {
            yawDeg = 0.0;
            pitchDeg = 0.0;
            if (frame == null || frame.Users.Count != 1)
            {
                return false;
            }

            var other = frame.Scene?.Other;
            if (other == null)
            {
                return false;
            }

            if (!other.TryGetValue("faceTracked", out var tracked) || tracked is not true)
            {
                return false;
            }

            if (!TryReadAngle(other, "faceYawDeg", out yawDeg) || !TryReadAngle(other, "facePitchDeg", out pitchDeg))
            {
                yawDeg = 0.0;
                pitchDeg = 0.0;
                return false;
            }

            return true;
        }

        /// <summary>Число угла из double, float или строки (инвариантная культура); не приводится, NaN или бесконечность — ложь.</summary>
        private static bool TryReadAngle(IReadOnlyDictionary<string, object> other, string key, out double deg)
        {
            deg = 0.0;
            if (!other.TryGetValue(key, out var raw))
            {
                return false;
            }

            double value;
            try
            {
                value = Convert.ToDouble(raw, CultureInfo.InvariantCulture);
            }
            catch (Exception)
            {
                return false;
            }

            if (double.IsNaN(value) || double.IsInfinity(value))
            {
                return false;
            }

            deg = value;
            return true;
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
                faceValid = TryReadFaceAngles(f, out faceYaw, out facePitch);
            }
        }
    }
}
