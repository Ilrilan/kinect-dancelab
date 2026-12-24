using System;
using System.Threading;
using nuitrack;

namespace DanceLab.Capture.Nuitrack
{
    /// <summary>
    /// Источник на Nuitrack. Скелет: суставы в метрах (Nuitrack отдаёт миллиметры), система координат сенсора,
    /// уверенность из Joint.Confidence. Глубина uint16 (как отдал Nuitrack), цвет RGB24.
    /// Nuitrack отдаёт события только внутри Nuitrack.Update, поэтому у источника свой поток-насос.
    /// Здесь жизненный цикл и подписки; инициализация Nuitrack в NuitrackRuntime, преобразование
    /// кадров в NuitrackFrames, насос в NuitrackPump (T111f8sc5, дробление по правилу размеров).
    /// </summary>
    public sealed class NuitrackPoseSource : IPoseSource, IRawImageSource
    {
        public const string Id = "nuitrack";
        private readonly string sensorId;
        private readonly string? skeletonEngine;
        private readonly NuitrackRuntime runtime;
        private readonly object sync = new object();
        private DepthSensor? depthSensor;
        private ColorSensor? colorSensor;
        private SkeletonTracker? skeletonTracker;
        private Thread? pump;
        private volatile bool running;
        private bool wantSkeleton;
        private bool wantImages;
        private bool sceneSent;
        private SceneInfo? sceneOnce;

        /// <param name="sensorId">Имя сенсора из сцены.</param>
        /// <param name="skeletonEngine">Значение Skeletonization.Type (например CNN_HPE для AI), null оставляет конфиг как есть.</param>
        public NuitrackPoseSource(string sensorId, string? skeletonEngine = null)
        {
            this.sensorId = sensorId;
            this.skeletonEngine = skeletonEngine;
            Sensor = new SensorInfo(sensorId, null, null, null);
            runtime = new NuitrackRuntime(sensorId, skeletonEngine, ConfigOverrides, ConfigResults);
        }

        /// <summary>false: не создавать цветовой датчик (только для скелета, диагностика частоты). Задаётся до Start.</summary>
        public bool UseColorSensor { get; set; } = true;

        /// <summary>Дополнительные значения конфига Nuitrack (ключ и значение), применяются после выбора устройства. Для диагностики.</summary>
        public System.Collections.Generic.IDictionary<string, string> ConfigOverrides { get; } = new System.Collections.Generic.Dictionary<string, string>();

        /// <summary>Что вернул GetConfigValue для каждого переопределённого ключа (или текст ошибки).</summary>
        public System.Collections.Generic.IDictionary<string, string> ConfigResults { get; } = new System.Collections.Generic.Dictionary<string, string>();

        public string TrackerId => Id;

        public SensorInfo Sensor { get; private set; }

        /// <summary>Nuitrack инициализирован, устройство найдено и насос работает.</summary>
        public bool IsAvailable => running;

        /// <summary>Значение Skeletonization.Type, которое реально действует.</summary>
        public string? Engine { get; private set; }

        /// <summary>Версия Nuitrack, известна после Start или StartImages, до этого unknown.</summary>
        public string Version { get; private set; } = "unknown";

        public event Action<SkeletonFrame>? FrameReceived;

        public event Action<ImageFrame>? DepthReceived;

        public event Action<ImageFrame>? ColorReceived;

        /// <summary>Последняя ошибка потока-насоса, если он остановился или сбоил.</summary>
        public string? LastError { get; private set; }

        public void Start()
        {
            lock (sync)
            {
                wantSkeleton = true;
                EnsureRunning();
            }
        }

        public void Stop()
        {
            lock (sync)
            {
                wantSkeleton = false;
                StopIfIdle();
            }
        }

        public void StartImages()
        {
            lock (sync)
            {
                wantImages = true;
                EnsureRunning();
            }
        }

        public void StopImages()
        {
            lock (sync)
            {
                wantImages = false;
                StopIfIdle();
            }
        }

        public void Dispose()
        {
            lock (sync)
            {
                wantSkeleton = false;
                wantImages = false;
                StopIfIdle();
            }
        }

        private void EnsureRunning()
        {
            if (running)
            {
                return;
            }

            runtime.Init();
            Version = runtime.Version;
            runtime.SelectDevice();
            runtime.ApplyOverrides();
            Engine = runtime.ReadEngine();
            depthSensor = runtime.CreateDepthSensor();
            colorSensor = runtime.CreateColorSensor(UseColorSensor);
            skeletonTracker = runtime.CreateSkeletonTracker();
            depthSensor.OnUpdateEvent += OnDepth;
            if (colorSensor != null)
            {
                colorSensor.OnUpdateEvent += OnColor;
            }

            skeletonTracker.OnSkeletonUpdateEvent += OnSkeleton;
            var metadata = runtime.BuildMetadata(depthSensor, colorSensor);
            Sensor = metadata.Sensor;
            sceneOnce = metadata.Scene;
            sceneSent = false;
            runtime.Run();
            running = true;
            pump = new Thread(Pump) { IsBackground = true, Name = "nuitrack-pump" };
            pump.Start();
        }

        private void StopIfIdle()
        {
            if (wantSkeleton || wantImages || !running)
            {
                return;
            }

            running = false;
            pump?.Join();
            pump = null;
            if (depthSensor != null)
            {
                depthSensor.OnUpdateEvent -= OnDepth;
            }

            if (colorSensor != null)
            {
                colorSensor.OnUpdateEvent -= OnColor;
            }

            if (skeletonTracker != null)
            {
                skeletonTracker.OnSkeletonUpdateEvent -= OnSkeleton;
            }

            depthSensor = null;
            colorSensor = null;
            skeletonTracker = null;
            runtime.Release();
        }

        private void Pump()
        {
            NuitrackPump.Run(
                () => running,
                message => { running = false; LastError = message; },
                message => LastError = message);
        }

        private void OnSkeleton(SkeletonData data)
        {
            var handler = FrameReceived;
            if (handler == null || !wantSkeleton)
            {
                return;
            }

            var host = DateTime.UtcNow.Ticks;
            SceneInfo? scene = null;
            if (!sceneSent)
            {
                scene = sceneOnce;
                sceneSent = true;
            }

            handler(NuitrackFrames.ToSkeletonFrame(data, host, scene));
        }

        private void OnDepth(DepthFrame frame)
        {
            var handler = DepthReceived;
            if (handler == null || !wantImages)
            {
                return;
            }

            var host = DateTime.UtcNow.Ticks;
            handler(NuitrackFrames.ToImage(frame, host));
        }

        private void OnColor(ColorFrame frame)
        {
            var handler = ColorReceived;
            if (handler == null || !wantImages)
            {
                return;
            }

            var host = DateTime.UtcNow.Ticks;
            handler(NuitrackFrames.ToImage(frame, host));
        }
    }
}
