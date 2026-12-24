using System;
using Microsoft.Kinect;

namespace DanceLab.Capture.Kinect
{
    /// <summary>
    /// Читатели кадров изображений Kinect (T111f8sc3, вынесено из KinectPoseSource): глубина uint16
    /// миллиметры отдаётся как Depth16 (байты little-endian, без преобразования), цвет в сыром
    /// формате YUY2, а не YUY2 — конвертация в Bgra. Готовые кадры уходят в события DepthFrame и
    /// ColorFrame, которые KinectPoseSource пересылает в свои публичные события.
    /// </summary>
    internal sealed class KinectImageReaders
    {
        private DepthFrameReader? depthReader;
        private ColorFrameReader? colorReader;
        private ushort[]? depthBuffer;

        internal event Action<ImageFrame>? DepthFrame;

        internal event Action<ImageFrame>? ColorFrame;

        /// <summary>Хотя бы один читатель изображений открыт.</summary>
        internal bool IsOpen => depthReader != null || colorReader != null;

        /// <summary>Открыть читатели глубины и цвета (идемпотентно).</summary>
        internal void Open(KinectSensor sensor)
        {
            if (depthReader == null)
            {
                depthReader = sensor.DepthFrameSource.OpenReader();
                depthReader.FrameArrived += OnDepthFrame;
            }

            if (colorReader == null)
            {
                colorReader = sensor.ColorFrameSource.OpenReader();
                colorReader.FrameArrived += OnColorFrame;
            }
        }

        internal void Close()
        {
            if (depthReader != null)
            {
                depthReader.FrameArrived -= OnDepthFrame;
                depthReader.Dispose();
                depthReader = null;
            }

            if (colorReader != null)
            {
                colorReader.FrameArrived -= OnColorFrame;
                colorReader.Dispose();
                colorReader = null;
            }
        }

        /// <summary>uint16 миллиметры — байты little-endian (Depth16 без преобразования).</summary>
        internal static byte[] DepthBytes(ushort[] depth)
        {
            var data = new byte[depth.Length * 2];
            Buffer.BlockCopy(depth, 0, data, 0, data.Length);
            return data;
        }

        private void OnDepthFrame(object? sender, DepthFrameArrivedEventArgs e)
        {
            var handler = DepthFrame;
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
                var w = frame.FrameDescription.Width;
                var h = frame.FrameDescription.Height;
                if (depthBuffer == null || depthBuffer.Length != w * h)
                {
                    depthBuffer = new ushort[w * h];
                }

                frame.CopyFrameDataToArray(depthBuffer);
                var data = DepthBytes(depthBuffer);
                handler(new ImageFrame((long)(frame.RelativeTime.TotalMilliseconds * 1000.0), host, w, h, "Depth16", data));
            }
        }

        private void OnColorFrame(object? sender, ColorFrameArrivedEventArgs e)
        {
            var handler = ColorFrame;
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
                var w = frame.FrameDescription.Width;
                var h = frame.FrameDescription.Height;
                if (frame.RawColorImageFormat != ColorImageFormat.Yuy2)
                {
                    var data = new byte[w * h * 4];
                    frame.CopyConvertedFrameDataToArray(data, ColorImageFormat.Bgra);
                    handler(new ImageFrame((long)(frame.RelativeTime.TotalMilliseconds * 1000.0), host, w, h, "Bgra", data));
                    return;
                }

                var raw = new byte[w * h * 2];
                frame.CopyRawFrameDataToArray(raw);
                handler(new ImageFrame((long)(frame.RelativeTime.TotalMilliseconds * 1000.0), host, w, h, "Yuy2", raw));
            }
        }
    }
}
