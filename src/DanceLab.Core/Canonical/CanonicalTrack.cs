using System;
using System.Collections.Generic;

namespace DanceLab.Core.Canonical
{
    /// <summary>
    /// Эталонная последовательность канонических поз (player/trial Contract). Кадры идут по неубывающему
    /// времени, Sample выдаёт линейную интерполяцию на любой момент. Загрузка из canonical.json formatVersion 2.
    /// Разбор JSON вынесен в CanonicalTrackJson, интерполяция кадров — в CanonicalFrameSampler (T111f8sb4).
    /// </summary>
    public sealed class CanonicalTrack
    {
        public const int FormatVersion = 2;

        public CanonicalTrack(double fps, double legLengthM, IReadOnlyList<CanonicalFrame> frames, string? sequence = null, string? video = null)
        {
            if (frames == null || frames.Count == 0)
            {
                throw new ArgumentException("Трек без кадров.", nameof(frames));
            }

            var sorted = new List<CanonicalFrame>(frames);
            sorted.Sort((a, b) => a.TSec.CompareTo(b.TSec));
            Fps = fps;
            LegLengthM = legLengthM;
            Frames = sorted;
            Sequence = sequence;
            Video = video;
        }

        /// <summary>Частота эталонной сетки, кадров в секунду (информационная: Sample работает по временным меткам).</summary>
        public double Fps { get; }

        /// <summary>Длина ноги эталонного танцора (бедро плюс голень), метры.</summary>
        public double LegLengthM { get; }

        public IReadOnlyList<CanonicalFrame> Frames { get; }

        public string? Sequence { get; }

        public string? Video { get; }

        /// <summary>Читает canonical.json formatVersion 2. Кадры с невалидной костью (короткий или NaN вектор) получают кость с пометкой невалидной; torso.roll и torso.basis (девять чисел) обязательны.</summary>
        public static CanonicalTrack Load(string path) => CanonicalTrackJson.Load(path);

        /// <summary>Линейная интерполяция кадров на момент tSec; вне диапазона трека зажим на крайний кадр.</summary>
        public CanonicalFrame Sample(double tSec) => CanonicalFrameSampler.Sample(Frames, tSec);
    }
}
