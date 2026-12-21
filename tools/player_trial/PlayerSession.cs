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
        /// Углы лица из кадра сенсора (S132, specs/player/trial-scene-players.md; правка правила T110n):
        /// faceBodyId задан и в кадре есть ключ faceBodyId — истинно, когда сцена привязывает лицо к этому
        /// телу (ключ faceBodyId рядом с углами ставит KinectPoseSource) и несёт faceTracked = true и
        /// конечные faceYawDeg и facePitchDeg (значения лежат как double, float или строка); кадр без
        /// пометки тела (старые записи) — прежнее правило: ровно один человек в кадре. faceBodyId не
        /// задан — то же прежнее правило. Иначе ложь и нули.
        /// Значения углов не меняются: без инверсии знаков и насыщения.
        /// </summary>
        internal static bool TryReadFaceAngles(SkeletonFrame? frame, out double yawDeg, out double pitchDeg, int? faceBodyId = null)
        {
            yawDeg = 0.0;
            pitchDeg = 0.0;
            if (frame == null)
            {
                return false;
            }

            var other = frame.Scene?.Other;
            if (other == null)
            {
                return false;
            }

            if (faceBodyId.HasValue && other.ContainsKey("faceBodyId"))
            {
                // S132: лицо должно быть привязано к телу игрока, сколько бы людей ни было в кадре.
                if (!TryReadFaceBodyId(other, faceBodyId.Value))
                {
                    return false;
                }
            }
            else if (frame.Users.Count != 1)
            {
                // Прежнее правило (номер не задан или кадр без пометки тела — записи до S132):
                // углы только при ровно одном человеке.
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

        /// <summary>Номер тела лица из сцены: ключ faceBodyId, целое значение (double, float или строка, как углы), равное номеру игрока; ключа нет, значение не читается или чужое — ложь.</summary>
        private static bool TryReadFaceBodyId(IReadOnlyDictionary<string, object> other, int expected)
        {
            if (!other.TryGetValue("faceBodyId", out var raw))
            {
                return false;
            }

            try
            {
                return Convert.ToInt64(raw, CultureInfo.InvariantCulture) == expected;
            }
            catch (Exception)
            {
                return false;
            }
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
                faceValid = TryReadFaceAngles(f, out faceYaw, out facePitch, faceBodyId);
            }
        }
    }
}
