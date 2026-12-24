using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace DanceLab.Capture
{
    /// <summary>Чтение skeleton.jsonl.</summary>
    public sealed class SkeletonRecordReader : IDisposable
    {
        private readonly StreamReader reader;

        public SkeletonRecordReader(Stream stream)
        {
            reader = new StreamReader(stream, new UTF8Encoding(false));
            var first = reader.ReadLine() ?? throw new InvalidDataException("Пустой файл записи.");
            Header = SkeletonRecordParser.ParseHeader(first);
        }

        public RunHeader Header { get; }

        public IEnumerable<SkeletonFrame> ReadFrames()
        {
            string? text;
            while ((text = reader.ReadLine()) != null)
            {
                if (text.Length == 0)
                {
                    continue;
                }

                yield return SkeletonRecordParser.ParseFrame(text);
            }
        }

        public void Dispose() => reader.Dispose();
    }
}
