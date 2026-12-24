using System;
using System.Globalization;
using System.Text;
using System.Windows.Controls;
using DanceLab.Capture;
using DanceLab.View;

namespace SensorView
{
    /// <summary>
    /// Воспроизведение записи: чтение skeleton.jsonl, выбор кадра по времени (по кругу) и отрисовка
    /// видов со статистикой. Вынесено слово в слово из MainWindow (T111f8sh3); окно трогается
    /// только через параметры конструктора.
    /// </summary>
    internal sealed class ReplayController
    {
        private readonly SkeletonCanvas front;
        private readonly SkeletonCanvas top;
        private readonly TextBlock status;
        private readonly TextBlock stats;
        private readonly Button startButton;
        private readonly ComboBox trackerBox;
        private readonly Func<bool> reconOn;
        private readonly Func<double[]?> getLastFloor;
        private readonly Action<double[]> setLastFloor;
        private readonly Func<int> takeTick;

        private System.Collections.Generic.List<SkeletonFrame>? replay;
        private System.Collections.Generic.List<SkeletonFrame>? replayRecon;
        private string replayTracker = Topology.Kinect;
        private DateTime replayStart;
        private double replayFrom;
        private string replayName = string.Empty;

        public ReplayController(SkeletonCanvas front, SkeletonCanvas top, TextBlock status, TextBlock stats, Button startButton, ComboBox trackerBox, Func<bool> reconOn, Func<double[]?> getLastFloor, Action<double[]> setLastFloor, Func<int> takeTick)
        {
            this.front = front;
            this.top = top;
            this.status = status;
            this.stats = stats;
            this.startButton = startButton;
            this.trackerBox = trackerBox;
            this.reconOn = reconOn;
            this.getLastFloor = getLastFloor;
            this.setLastFloor = setLastFloor;
            this.takeTick = takeTick;
        }

        /// <summary>Загружена ли запись: окно проверяет это перед тиком.</summary>
        public bool Active
        {
            get { return replay != null; }
        }

        /// <summary>Читает запись, достраивает кадры и включает режим воспроизведения.</summary>
        public void Load(string path, double fromSeconds)
        {
            using var reader = new SkeletonRecordReader(System.IO.File.OpenRead(path));
            replayTracker = reader.Header.TrackerId;
            replay = new System.Collections.Generic.List<SkeletonFrame>(reader.ReadFrames());
            replayFrom = fromSeconds;
            replayRecon = new System.Collections.Generic.List<SkeletonFrame>(replay.Count);
            var rec = new MultiUserReconstructor(replayTracker);
            foreach (var rf in replay)
            {
                replayRecon.Add(rec.Process(rf));
            }

            replayStart = DateTime.UtcNow;
            replayName = System.IO.Path.GetFileName(System.IO.Path.GetDirectoryName(path) ?? path) + " (" + reader.Header.Scenario + ")";
            startButton.IsEnabled = false;
            trackerBox.IsEnabled = false;
            status.Text = "Воспроизведение записи: " + replayName;
        }

        public void Tick()
        {
            if (replay == null || replay.Count < 2)
            {
                return;
            }

            var total = DurationSeconds(replay);
            var pos = replayFrom + (DateTime.UtcNow - replayStart).TotalSeconds;
            pos = total > 0 ? pos % total : 0;
            var idx = FrameIndexAt(replay, pos);

            var f = reconOn() && replayRecon != null ? replayRecon[idx] : replay[idx];
            double[]? floor = f.Scene?.FloorPlane;
            if (floor != null)
            {
                setLastFloor(floor);
            }

            var lastFloor = getLastFloor();
            front.SetData(f, replayTracker, lastFloor, null);
            top.SetData(f, replayTracker, lastFloor, null);
            if (takeTick() % 3 == 0)
            {
                var sb = new StringBuilder();
                sb.AppendLine("ЗАПИСЬ: " + replayName);
                sb.AppendLine("Трекер: " + replayTracker);
                sb.AppendLine("Время: " + pos.ToString("0.0", CultureInfo.InvariantCulture) + " из " + total.ToString("0.0", CultureInfo.InvariantCulture) + " с (по кругу)");
                sb.AppendLine("Кадр " + idx + " из " + replay.Count);
                sb.AppendLine();
                sb.AppendLine("ЛЮДИ В КАДРЕ: " + f.Users.Count);
                if (f.Users.Count > 0)
                {
                    StatsTextBuilder.AppendUser(sb, replayTracker, f.Users[0], lastFloor);
                }

                stats.Text = sb.ToString();
            }
        }

        /// <summary>Длительность записи в секундах по временам устройства.</summary>
        internal static double DurationSeconds(System.Collections.Generic.List<SkeletonFrame> frames)
        {
            var t0 = frames[0].DeviceTimeUs;
            return (frames[frames.Count - 1].DeviceTimeUs - t0) / 1e6;
        }

        /// <summary>Индекс кадра, активного в момент pos секунд от начала записи.</summary>
        internal static int FrameIndexAt(System.Collections.Generic.List<SkeletonFrame> frames, double pos)
        {
            var t0 = frames[0].DeviceTimeUs;
            var idx = 0;
            while (idx < frames.Count - 1 && ((frames[idx + 1].DeviceTimeUs - t0) / 1e6) <= pos)
            {
                idx++;
            }

            return idx;
        }
    }
}
