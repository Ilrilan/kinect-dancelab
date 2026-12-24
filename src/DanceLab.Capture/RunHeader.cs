using System;

namespace DanceLab.Capture
{
    /// <summary>Заголовок записи (первая строка skeleton.jsonl), версия формата 1.</summary>
    public sealed class RunHeader
    {
        public const int FormatVersion = 1;

        public RunHeader(string trackerId, string trackerVersion, string? engine, SensorInfo sensor, DateTimeOffset recordedAtUtc, string scenario, string? note = null)
        {
            TrackerId = trackerId;
            TrackerVersion = trackerVersion;
            Engine = engine;
            Sensor = sensor;
            RecordedAtUtc = recordedAtUtc;
            Scenario = scenario;
            Note = note;
        }

        public string TrackerId { get; }
        public string TrackerVersion { get; }
        public string? Engine { get; }
        public SensorInfo Sensor { get; }
        public DateTimeOffset RecordedAtUtc { get; }
        public string Scenario { get; }
        public string? Note { get; }
    }
}
