using System;
using System.Collections.Concurrent;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading;

namespace DanceLab.Capture
{
    // RunHeader, CaptureBufferOverflowException, SkeletonFrameJson, SkeletonRecordParser
    // и SkeletonRecordReader живут в своих файлах (T111f8sc2).

    /// <summary>
    /// Запись skeleton.jsonl. Write не блокирует поток трекера: кадр кладётся в ограниченную очередь,
    /// сериализация и запись на диск идут в отдельном потоке. При переполнении очереди запись
    /// останавливается с ошибкой, которую выбрасывает Complete.
    /// </summary>
    public sealed class SkeletonRecordWriter : IDisposable
    {
        private static readonly UTF8Encoding Utf8NoBom = new UTF8Encoding(false);
        private readonly Stream stream;
        private readonly bool leaveOpen;
        private readonly BlockingCollection<SkeletonFrame> queue;
        private readonly Thread worker;
        private readonly MemoryStream line = new MemoryStream();
        private readonly Utf8JsonWriter json;
        private Exception? failure;
        private int written;
        private bool completed;

        public SkeletonRecordWriter(Stream stream, RunHeader header, int capacity = 4096, bool leaveOpen = false)
        {
            this.stream = stream;
            this.leaveOpen = leaveOpen;
            queue = new BlockingCollection<SkeletonFrame>(capacity);
            json = new Utf8JsonWriter(line);
            WriteHeader(header);
            worker = new Thread(Run) { IsBackground = true, Name = "skeleton-record-writer" };
            worker.Start();
        }

        public int FramesWritten => Volatile.Read(ref written);

        /// <summary>Не блокирует. После переполнения или ошибки записи последующие кадры игнорируются, ошибка выбросится в Complete.</summary>
        public void Write(SkeletonFrame frame)
        {
            if (Volatile.Read(ref failure) != null)
            {
                return;
            }

            if (!queue.TryAdd(frame))
            {
                Interlocked.CompareExchange(ref failure, new CaptureBufferOverflowException("Очередь записи скелета переполнена, диск не успевает."), null);
            }
        }

        /// <summary>Дожидается записи всех принятых кадров. Выбрасывает ошибку записи или переполнения, если она была.</summary>
        public void Complete()
        {
            if (!completed)
            {
                completed = true;
                queue.CompleteAdding();
                worker.Join();
                stream.Flush();
            }

            var error = Volatile.Read(ref failure);
            if (error != null)
            {
                throw error;
            }
        }

        public void Dispose()
        {
            try
            {
                if (!completed)
                {
                    completed = true;
                    queue.CompleteAdding();
                    worker.Join();
                    stream.Flush();
                }
            }
            finally
            {
                json.Dispose();
                queue.Dispose();
                if (!leaveOpen)
                {
                    stream.Dispose();
                }
            }
        }

        private void Run()
        {
            try
            {
                var n = 0;
                foreach (var frame in queue.GetConsumingEnumerable())
                {
                    WriteFrame(frame, n++);
                    Interlocked.Increment(ref written);
                }
            }
            catch (Exception ex)
            {
                Interlocked.CompareExchange(ref failure, ex, null);
            }
        }

        private void FlushLine()
        {
            json.Flush();
            line.WriteByte((byte)'\n');
            line.Position = 0;
            line.CopyTo(stream);
            line.SetLength(0);
            json.Reset(line);
        }

        internal static void WriteFrameSize(Utf8JsonWriter w, string name, FrameSize? size)
        {
            if (size == null)
            {
                return;
            }

            w.WriteStartObject(name);
            w.WriteNumber("width", size.Width);
            w.WriteNumber("height", size.Height);
            w.WriteNumber("fps", size.Fps);
            if (size.Format != null)
            {
                w.WriteString("format", size.Format);
            }

            w.WriteEndObject();
        }

        private void WriteHeader(RunHeader h)
        {
            WriteHeaderObject(json, h, null);
            FlushLine();
        }

        /// <summary>Пишет объект заголовка по схеме. extra дописывает свои свойства в конец объекта (run.json).</summary>
        internal static void WriteHeaderObject(Utf8JsonWriter json, RunHeader h, Action<Utf8JsonWriter>? extra)
        {
            json.WriteStartObject();
            json.WriteString("kind", "header");
            json.WriteNumber("formatVersion", RunHeader.FormatVersion);
            json.WriteStartObject("tracker");
            json.WriteString("id", h.TrackerId);
            json.WriteString("version", h.TrackerVersion);
            if (h.Engine != null)
            {
                json.WriteString("engine", h.Engine);
            }

            json.WriteEndObject();
            json.WriteStartObject("sensor");
            json.WriteString("id", h.Sensor.Id);
            if (h.Sensor.Serial != null)
            {
                json.WriteString("serial", h.Sensor.Serial);
            }

            WriteFrameSize(json, "depth", h.Sensor.Depth);
            WriteFrameSize(json, "color", h.Sensor.Color);
            json.WriteEndObject();
            json.WriteString("recordedAtUtc", h.RecordedAtUtc.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'", CultureInfo.InvariantCulture));
            json.WriteString("scenario", h.Scenario);
            if (h.Note != null)
            {
                json.WriteString("note", h.Note);
            }

            extra?.Invoke(json);
            json.WriteEndObject();
        }

        private void WriteFrame(SkeletonFrame f, int n)
        {
            SkeletonFrameJson.Write(json, f, n);
            FlushLine();
        }
    }
}
