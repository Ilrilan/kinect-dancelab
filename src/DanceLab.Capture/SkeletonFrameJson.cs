using System.Collections.Generic;
using System.Text.Json;

namespace DanceLab.Capture
{
    /// <summary>
    /// Сериализация SkeletonFrame в JSON-объект строки skeleton.jsonl.
    /// Вынесена из SkeletonRecordWriter (T111f8sc2); flush строки делает вызывающий код.
    /// </summary>
    internal static class SkeletonFrameJson
    {
        internal static void Write(Utf8JsonWriter json, SkeletonFrame f, int n)
        {
            json.WriteStartObject();
            json.WriteString("kind", "frame");
            json.WriteNumber("n", n);
            json.WriteNumber("deviceTimeUs", f.DeviceTimeUs);
            json.WriteNumber("hostTimeUtcTicks", f.HostTimeUtcTicks);
            json.WriteStartArray("users");
            foreach (var u in f.Users)
            {
                json.WriteStartObject();
                json.WriteNumber("id", u.Id);
                json.WriteStartArray("joints");
                foreach (var j in u.Joints)
                {
                    json.WriteStartObject();
                    json.WriteString("name", j.Name);
                    json.WriteNumber("x", j.X);
                    json.WriteNumber("y", j.Y);
                    json.WriteNumber("z", j.Z);
                    if (j.Conf.HasValue)
                    {
                        json.WriteNumber("conf", j.Conf.Value);
                    }

                    if (j.State != null)
                    {
                        json.WriteString("state", j.State);
                    }

                    json.WriteEndObject();
                }

                json.WriteEndArray();
                json.WriteEndObject();
            }

            json.WriteEndArray();
            if (f.Scene != null || f.FloorY != null)
            {
                json.WriteStartObject("scene");
                if (f.Scene?.FloorPlane != null)
                {
                    json.WriteStartArray("floorPlane");
                    foreach (var v in f.Scene.FloorPlane)
                    {
                        json.WriteNumberValue(v);
                    }

                    json.WriteEndArray();
                }

                // FloorY (player T17) едет внутри scene.other: схема capture-record не допускает
                // новых полей кадра верхнего уровня (additionalProperties: false), other открыт.
                IReadOnlyDictionary<string, object>? other = f.Scene?.Other;
                if (f.FloorY != null)
                {
                    var merged = new Dictionary<string, object>();
                    if (other != null)
                    {
                        foreach (var kv in other)
                        {
                            merged[kv.Key] = kv.Value;
                        }
                    }

                    merged["floorY"] = f.FloorY;
                    other = merged;
                }

                if (other != null)
                {
                    json.WritePropertyName("other");
                    JsonSerializer.Serialize(json, other);
                }

                json.WriteEndObject();
            }

            json.WriteEndObject();
        }
    }
}
