using System.Collections.Generic;

// T111f8sc6 (дробление ImageRun.cs): накопление кадров в памяти; запись файлов прогона вынесена в ImageRunWriter.

namespace DanceLab.Capture
{
    /// <summary>
    /// Накопление кадров глубины и цвета в памяти и сброс в папку прогона после остановки.
    /// Ёмкость задаётся заранее, кадры сверх ёмкости не принимаются (запись по длительности).
    /// </summary>
    public sealed class ImageRunRecorder
    {
        private readonly object sync = new object();
        private readonly List<ImageFrame> depth;
        private readonly List<ImageFrame> color;
        private readonly int depthCapacity;
        private readonly int colorCapacity;

        public ImageRunRecorder(int depthCapacity, int colorCapacity)
        {
            this.depthCapacity = depthCapacity;
            this.colorCapacity = colorCapacity;
            depth = new List<ImageFrame>(depthCapacity);
            color = new List<ImageFrame>(colorCapacity);
        }

        public int DepthCount
        {
            get
            {
                lock (sync)
                {
                    return depth.Count;
                }
            }
        }

        public int ColorCount
        {
            get
            {
                lock (sync)
                {
                    return color.Count;
                }
            }
        }

        public bool IsFull
        {
            get
            {
                lock (sync)
                {
                    return depth.Count >= depthCapacity && color.Count >= colorCapacity;
                }
            }
        }

        public void AddDepth(ImageFrame frame)
        {
            lock (sync)
            {
                if (depth.Count < depthCapacity)
                {
                    depth.Add(frame);
                }
            }
        }

        public void AddColor(ImageFrame frame)
        {
            lock (sync)
            {
                if (color.Count < colorCapacity)
                {
                    color.Add(frame);
                }
            }
        }

        /// <summary>Пишет run.json, depth.bin, color.bin и файлы времён в папку. Формат: specs/capture/index.md.</summary>
        public void Save(string directory, RunHeader header)
        {
            ImageFrame[] d;
            ImageFrame[] c;
            lock (sync)
            {
                d = depth.ToArray();
                c = color.ToArray();
            }

            ImageRunWriter.Save(directory, header, d, c);
        }
    }
}
