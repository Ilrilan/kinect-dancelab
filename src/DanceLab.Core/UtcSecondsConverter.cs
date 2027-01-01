using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace DanceLab.Core
{
    /// <summary>
    /// Общий конвертер записи даты для файлов ядра (T112s-a4, вместо копий в хранилищах):
    /// даты в виде yyyy-MM-ddTHH:mm:ssZ (UTC) с точностью до секунды. Чтение идёт вручную
    /// через JsonDocument, конвертер нужен только для записи.
    /// </summary>
    internal sealed class UtcSecondsConverter : JsonConverter<DateTime>
    {
        public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            throw new NotSupportedException("Чтение идёт вручную через JsonDocument, конвертер нужен только для записи.");
        }

        public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
        {
            var utc = value.Kind == DateTimeKind.Utc ? value : value.ToUniversalTime();
            writer.WriteStringValue(utc.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture));
        }
    }
}
