using System;
using System.Collections.Generic;
using nuitrack;
using nuitrack.device;

namespace DanceLab.Capture.Nuitrack
{
    /// <summary>
    /// Инициализация Nuitrack для NuitrackPoseSource: Init/Release, версия, выбор устройства и конфиг
    /// Skeletonization.Type, применение переопределений, создание датчиков, метаданные сенсора и сцены.
    /// Вынесено из NuitrackPoseSource (T111f8sc5, правило размеров файлов); код тел перенесён
    /// слово в слово, порядок вызовов от владельца сохранён.
    /// </summary>
    internal sealed class NuitrackRuntime
    {
        private readonly string sensorId;
        private readonly string? skeletonEngine;
        private readonly IDictionary<string, string> configOverrides;
        private readonly IDictionary<string, string> configResults;
        private bool initialized;
        private string? serial;

        /// <summary>Версия Nuitrack, известна после Init.</summary>
        internal string Version { get; private set; } = "unknown";

        /// <param name="sensorId">Имя сенсора из сцены.</param>
        /// <param name="skeletonEngine">Значение Skeletonization.Type, null оставляет конфиг как есть.</param>
        internal NuitrackRuntime(string sensorId, string? skeletonEngine,
            IDictionary<string, string> configOverrides, IDictionary<string, string> configResults)
        {
            this.sensorId = sensorId;
            this.skeletonEngine = skeletonEngine;
            this.configOverrides = configOverrides;
            this.configResults = configResults;
        }

        internal void Init()
        {
            nuitrack.Nuitrack.Init();
            initialized = true;
            Version = nuitrack.Nuitrack.GetVersion().ToString();
        }

        internal void SelectDevice()
        {
            var devices = nuitrack.Nuitrack.GetDeviceList();
            if (devices.Count == 0)
            {
                nuitrack.Nuitrack.Release();
                initialized = false;
                throw new InvalidOperationException("Nuitrack не нашёл устройств.");
            }

            var device = devices[0];
            nuitrack.Nuitrack.SetDevice(device);
            if (skeletonEngine != null)
            {
                nuitrack.Nuitrack.SetConfigValue("Skeletonization.Type", skeletonEngine);
            }

            serial = null;
            try
            {
                serial = device.GetInfo(DeviceInfoType.SERIAL_NUMBER);
            }
            catch (System.Exception)
            {
                serial = null;
            }
        }

        internal void ApplyOverrides()
        {
            NuitrackConfigOverrides.Apply(configOverrides, configResults, nuitrack.Nuitrack.SetConfigValue, nuitrack.Nuitrack.GetConfigValue);
        }

        /// <summary>Значение Skeletonization.Type, которое реально действует.</summary>
        internal string ReadEngine()
        {
            return nuitrack.Nuitrack.GetConfigValue("Skeletonization.Type");
        }

        internal DepthSensor CreateDepthSensor()
        {
            return DepthSensor.Create();
        }

        internal ColorSensor? CreateColorSensor(bool useColorSensor)
        {
            return useColorSensor ? ColorSensor.Create() : null;
        }

        internal SkeletonTracker CreateSkeletonTracker()
        {
            return SkeletonTracker.Create();
        }

        /// <summary>Метаданные сенсора (серийник, размеры кадров) и сцены (константы камеры глубины).</summary>
        internal (SensorInfo Sensor, SceneInfo Scene) BuildMetadata(DepthSensor depthSensor, ColorSensor? colorSensor)
        {
            var dm = depthSensor.GetOutputMode();
            var cm = colorSensor?.GetOutputMode();
            var sensor = new SensorInfo(
                sensorId,
                serial,
                new FrameSize(dm.Size.Width, dm.Size.Height, dm.FPS, "Depth16"),
                cm == null ? null : new FrameSize(cm.Value.Size.Width, cm.Value.Size.Height, cm.Value.FPS, "Rgb24"));
            var scene = new SceneInfo(null, new Dictionary<string, object>
            {
                { "depthHFovRad", (double)dm.HFOV },
                { "depthVFovRad", (double)dm.VFOV },
                { "depthFx", (double)dm.FX },
                { "depthFy", (double)dm.FY },
                { "depthCx", (double)dm.CX },
                { "depthCy", (double)dm.CY },
            });
            return (sensor, scene);
        }

        internal void Run()
        {
            nuitrack.Nuitrack.Run();
        }

        internal void Release()
        {
            if (initialized)
            {
                nuitrack.Nuitrack.Release();
                initialized = false;
            }
        }
    }
}
