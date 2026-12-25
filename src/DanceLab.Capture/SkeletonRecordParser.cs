using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;

namespace DanceLab.Capture
{
    /// <summary>
    /// Разбор строк skeleton.jsonl в RunHeader и SkeletonFrame.
    /// Вынесен из SkeletonRecordReader (T111f8sc2).
    /// </summary>
    internal static class SkeletonRecordParser
    {
        private static FrameSize? ParseSize(JsonElement parent, string name)
        {
            if (!parent.TryGetProperty(name, out var s))
            {
                return null;
            }

            var fps = s.TryGetProperty("fps", out var f) ? f.GetDouble() : 0;
            var format = s.TryGetProperty("format", out var fm) ? fm.GetString()! : string.Empty;
            return new FrameSize(s.GetProperty("width").GetInt32(), s.GetProperty("height").GetInt32(), fps, format);
        }

        internal static RunHeader ParseHeader(string text)
        {
            using var doc = JsonDocument.Parse(text);
            var root = doc.RootElement;
            if (root.GetProperty("kind").GetString() != "header")
            {
                throw new InvalidDataException("Первая строка записи не заголовок.");
            }

            if (root.GetProperty("formatVersion").GetInt32() != RunHeader.FormatVersion)
            {
                throw new InvalidDataException("Неподдерживаемая версия формата записи.");
            }

            var tracker = root.GetProperty("tracker");
            var sensor = root.GetProperty("sensor");
            var info = new SensorInfo(
                sensor.GetProperty("id").GetString()!,
                sensor.TryGetProperty("serial", out var serial) ? serial.GetString() : null,
                ParseSize(sensor, "depth"),
                ParseSize(sensor, "color"));
            return new RunHeader(
                tracker.GetProperty("id").GetString()!,
                tracker.GetProperty("version").GetString()!,
                tracker.TryGetProperty("engine", out var engine) ? engine.GetString() : null,
                info,
                DateTimeOffset.Parse(root.GetProperty("recordedAtUtc").GetString()!, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal),
                root.GetProperty("scenario").GetString()!,
                root.TryGetProperty("note", out var note) ? note.GetString() : null);
        }

        private static object ToObject(JsonElement e)
        {
            switch (e.ValueKind)
            {
                case JsonValueKind.String:
                    return e.GetString()!;
                case JsonValueKind.Number:
                    return e.GetDouble();
                case JsonValueKind.True:
                    return true;
                case JsonValueKind.False:
                    return false;
                default:
                    return e.GetRawText();
            }
        }

        internal static SkeletonFrame ParseFrame(string text)
        {
            using var doc = JsonDocument.Parse(text);
            var root = doc.RootElement;
            if (root.GetProperty("kind").GetString() != "frame")
            {
                throw new InvalidDataException("Ожидалась строка frame.");
            }

            var users = new List<TrackedUser>();
            foreach (var u in root.GetProperty("users").EnumerateArray())
            {
                var joints = new List<RawJoint>();
                foreach (var j in u.GetProperty("joints").EnumerateArray())
                {
                    joints.Add(new RawJoint(
                        j.GetProperty("name").GetString()!,
                        j.GetProperty("x").GetDouble(),
                        j.GetProperty("y").GetDouble(),
                        j.GetProperty("z").GetDouble(),
                        j.TryGetProperty("conf", out var c) && c.ValueKind == JsonValueKind.Number ? c.GetDouble() : (double?)null,
                        j.TryGetProperty("state", out var s) ? s.GetString() : null));
                }

                users.Add(new TrackedUser(u.GetProperty("id").GetInt32(), joints));
            }

            SceneInfo? scene = null;
            if (root.TryGetProperty("scene", out var sc))
            {
                double[]? floor = null;
                if (sc.TryGetProperty("floorPlane", out var fp))
                {
                    var list = new List<double>();
                    foreach (var v in fp.EnumerateArray())
                    {
                        list.Add(v.GetDouble());
                    }

                    floor = list.ToArray();
                }

                Dictionary<string, object>? other = null;
                if (sc.TryGetProperty("other", out var o))
                {
                    other = new Dictionary<string, object>();
                    foreach (var p in o.EnumerateObject())
                    {
                        other[p.Name] = ToObject(p.Value);
                    }
                }

                scene = new SceneInfo(floor, other);
            }

            // FloorY (player T17) читается из scene.other; в старых записях поля нет — null.
            double? floorY = null;
            if (scene?.Other != null && scene.Other.TryGetValue("floorY", out var floorValue) && floorValue is double d)
            {
                floorY = d;
            }

            return new SkeletonFrame(
                root.GetProperty("deviceTimeUs").GetInt64(),
                root.GetProperty("hostTimeUtcTicks").GetInt64(),
                users,
                scene,
                floorY);
        }
    }
}
