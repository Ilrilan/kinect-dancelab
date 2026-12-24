using System;
using System.IO;
using System.Text.Json;
using DanceLab.Core.Scene;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Поверхность SceneJson (T111f8sa4, выделен из SceneStore): доступники к
    /// элементам JsonElement при разборе scene.json.</summary>
    public class SceneJsonTests
    {
        /// <summary>Корень разбора из строки (Clone переживает удаление JsonDocument).</summary>
        private static JsonElement Root(string json)
        {
            using var doc = JsonDocument.Parse(json);
            return doc.RootElement.Clone();
        }

        [Fact]
        public void TryNumber_NumberMissingAndWrongKind()
        {
            Assert.True(SceneJson.TryNumber(Root("{\"a\": 1.5}"), "a", out var value));
            Assert.Equal(1.5, value);

            Assert.False(SceneJson.TryNumber(Root("{}"), "a", out _));
            Assert.Throws<InvalidDataException>(() => SceneJson.TryNumber(Root("{\"a\": \"x\"}"), "a", out _));
        }

        /// <summary>Число или null: null и отсутствие дают запасное значение, для NaN.</summary>
        [Fact]
        public void OptionalNumber_FallbackValueAndWrongKind()
        {
            Assert.Equal(7.5, SceneJson.OptionalNumber(Root("{}"), "a", 7.5));
            Assert.Equal(7.5, SceneJson.OptionalNumber(Root("{\"a\": null}"), "a", 7.5));
            Assert.Equal(3.25, SceneJson.OptionalNumber(Root("{\"a\": 3.25}"), "a", 7.5));
            Assert.Throws<InvalidDataException>(() => SceneJson.OptionalNumber(Root("{\"a\": \"x\"}"), "a", 7.5));
        }

        /// <summary>Необязательное число с «нет» (S133): null и отсутствие дают null.</summary>
        [Fact]
        public void OptionalNullableNumber_MissingOrNullNumberAndWrongKind()
        {
            Assert.Null(SceneJson.OptionalNullableNumber(Root("{}"), "a"));
            Assert.Null(SceneJson.OptionalNullableNumber(Root("{\"a\": null}"), "a"));
            Assert.Equal(2.5, SceneJson.OptionalNullableNumber(Root("{\"a\": 2.5}"), "a"));
            Assert.Throws<InvalidDataException>(() => SceneJson.OptionalNullableNumber(Root("{\"a\": true}"), "a"));
        }

        [Fact]
        public void OptionalObject_MissingOrNullGivesNullObjectIsParsed()
        {
            var parsed = 0;
            Func<JsonElement, string> parse = el =>
            {
                parsed++;
                return "ok";
            };

            Assert.Null(SceneJson.OptionalObject(Root("{}"), "o", parse));
            Assert.Null(SceneJson.OptionalObject(Root("{\"o\": null}"), "o", parse));
            Assert.Equal(0, parsed);

            Assert.Equal("ok", SceneJson.OptionalObject(Root("{\"o\": {}}"), "o", parse));
            Assert.Equal(1, parsed);
        }

        /// <summary>Дата ISO 8601 в UTC: строка даёт UTC-дату, отсутствие null, не строка исключение.</summary>
        [Fact]
        public void OptionalDate_IsoUtcWrongKindAndMissing()
        {
            Assert.Null(SceneJson.OptionalDate(Root("{}"), "d"));

            var date = SceneJson.OptionalDate(Root("{\"d\": \"2026-12-18T10:00:00Z\"}"), "d");
            Assert.NotNull(date);
            Assert.Equal(new DateTime(2026, 12, 18, 10, 0, 0, DateTimeKind.Utc), date!.Value);
            Assert.Equal(DateTimeKind.Utc, date.Value.Kind);

            Assert.Throws<InvalidDataException>(() => SceneJson.OptionalDate(Root("{\"d\": 5}"), "d"));
        }

        /// <summary>Точка {x, y, z}: отсутствие и null дают null, не объект и неполный объект исключение.</summary>
        [Fact]
        public void ParseVec3OrNull_MissingOrNullObjectAndWrongShape()
        {
            Assert.Null(SceneJson.ParseVec3OrNull(Root("{}"), "p"));
            Assert.Null(SceneJson.ParseVec3OrNull(Root("{\"p\": null}"), "p"));
            Assert.Equal(new Vec3(1, 2, 3), SceneJson.ParseVec3OrNull(Root("{\"p\": {\"x\": 1, \"y\": 2, \"z\": 3}}"), "p"));

            Assert.Throws<InvalidDataException>(() => SceneJson.ParseVec3OrNull(Root("{\"p\": 5}"), "p"));
            Assert.Throws<InvalidDataException>(() => SceneJson.ParseVec3OrNull(Root("{\"p\": {\"x\": 1}}"), "p"));
        }

        /// <summary>Сенсоры: отсутствие и null дают null, массив читается, не массив и не строка исключение.</summary>
        [Fact]
        public void ParseSensors_MissingOrNullArrayAndWrongElement()
        {
            Assert.Null(SceneJson.ParseSensors(Root("{}")));
            Assert.Null(SceneJson.ParseSensors(Root("{\"sensors\": null}")));

            var sensors = SceneJson.ParseSensors(Root("{\"sensors\": [\"kinect\", \"nuitrack\"]}"));
            Assert.NotNull(sensors);
            Assert.Equal(2, sensors!.Count);
            Assert.Equal("nuitrack", sensors[1]);

            Assert.Throws<InvalidDataException>(() => SceneJson.ParseSensors(Root("{\"sensors\": [5]}")));
            Assert.Throws<InvalidDataException>(() => SceneJson.ParseSensors(Root("{\"sensors\": {}}")));
        }
    }
}
