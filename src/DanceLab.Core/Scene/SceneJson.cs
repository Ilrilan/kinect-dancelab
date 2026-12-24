using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;

namespace DanceLab.Core.Scene
{
    /// <summary>
    /// Узкие доступники к элементам JsonElement при разборе scene.json (задача T111f8sa4,
    /// выделено из SceneStore): число с запасным значением и без, число с «нет», объектный
    /// элемент, дата ISO 8601 в UTC, точка {x, y, z}, список имён сенсоров.
    /// </summary>
    internal static class SceneJson
    {
        /// <summary>Точка {x, y, z}; поле отсутствует или null — null.</summary>
        public static Vec3? ParseVec3OrNull(JsonElement el, string name)
        {
            if (!el.TryGetProperty(name, out var prop) || prop.ValueKind == JsonValueKind.Null)
            {
                return null;
            }

            if (prop.ValueKind != JsonValueKind.Object)
            {
                throw new InvalidDataException("scene.json: поле " + name + " не объект.");
            }

            if (!TryNumber(prop, "x", out var x)
                || !TryNumber(prop, "y", out var y)
                || !TryNumber(prop, "z", out var z))
            {
                throw new InvalidDataException("scene.json: у поля " + name + " нет x, y, z.");
            }

            return new Vec3(x, y, z);
        }

        /// <summary>Число или null (null — запасное значение, для NaN); поле другого вида — исключение.</summary>
        public static double OptionalNumber(JsonElement el, string name, double fallback)
        {
            if (!el.TryGetProperty(name, out var prop) || prop.ValueKind == JsonValueKind.Null)
            {
                return fallback;
            }

            if (prop.ValueKind != JsonValueKind.Number)
            {
                throw new InvalidDataException("scene.json: поле " + name + " не число.");
            }

            return prop.GetDouble();
        }

        /// <summary>Необязательное число с «нет»: поле отсутствует или null — null (S133:
        /// внесённой высоты нет), число — значение, другой вид — исключение.</summary>
        public static double? OptionalNullableNumber(JsonElement el, string name)
        {
            if (!el.TryGetProperty(name, out var prop) || prop.ValueKind == JsonValueKind.Null)
            {
                return null;
            }

            if (prop.ValueKind != JsonValueKind.Number)
            {
                throw new InvalidDataException("scene.json: поле " + name + " не число.");
            }

            return prop.GetDouble();
        }

        /// <summary>Объектный элемент: поле отсутствует или null — null, объект — разбор, другое — исключение.</summary>
        public static T? OptionalObject<T>(JsonElement el, string name, Func<JsonElement, T> parse)
            where T : class
        {
            if (!el.TryGetProperty(name, out var prop) || prop.ValueKind == JsonValueKind.Null)
            {
                return null;
            }

            return parse(prop);
        }

        /// <summary>Дата ISO 8601 в UTC; поле отсутствует или null — null, неверный вид — исключение.</summary>
        public static DateTime? OptionalDate(JsonElement el, string name)
        {
            if (!el.TryGetProperty(name, out var prop) || prop.ValueKind == JsonValueKind.Null)
            {
                return null;
            }

            if (prop.ValueKind != JsonValueKind.String)
            {
                throw new InvalidDataException("scene.json: поле " + name + " не дата.");
            }

            return DateTime.Parse(prop.GetString()!, CultureInfo.InvariantCulture,
                DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal);
        }

        /// <summary>Список имён сенсоров; поле отсутствует или null — null (даст стандартный «kinect»), элемент не строка — исключение.</summary>
        public static List<string>? ParseSensors(JsonElement el)
        {
            if (!el.TryGetProperty("sensors", out var prop) || prop.ValueKind == JsonValueKind.Null)
            {
                return null;
            }

            if (prop.ValueKind != JsonValueKind.Array)
            {
                throw new InvalidDataException("scene.json: sensors не массив.");
            }

            var sensors = new List<string>();
            foreach (var sensorEl in prop.EnumerateArray())
            {
                if (sensorEl.ValueKind != JsonValueKind.String)
                {
                    throw new InvalidDataException("scene.json: имя сенсора не строка.");
                }

                sensors.Add(sensorEl.GetString()!);
            }

            return sensors;
        }

        /// <summary>Число; поле отсутствует — false, поле есть, но не число — исключение (неверный тип).</summary>
        public static bool TryNumber(JsonElement el, string name, out double value)
        {
            value = 0.0;
            if (!el.TryGetProperty(name, out var prop))
            {
                return false;
            }

            if (prop.ValueKind != JsonValueKind.Number)
            {
                throw new InvalidDataException("scene.json: поле " + name + " не число.");
            }

            value = prop.GetDouble();
            return true;
        }
    }
}
