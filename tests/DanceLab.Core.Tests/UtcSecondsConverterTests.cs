using System;
using System.Text.Json;
using DanceLab.Core;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Формат даты при записи файлов ядра (T112s-a4): общий UtcSecondsConverter пишет
    /// yyyy-MM-ddTHH:mm:ssZ (UTC) с точностью до секунды; чтение через конвертер запрещено,
    /// файлы читаются вручную через JsonDocument.
    /// </summary>
    public class UtcSecondsConverterTests
    {
        [Fact]
        public void Write_WritesUtcSecondsString()
        {
            var options = new JsonSerializerOptions { Converters = { new UtcSecondsConverter() } };
            var value = new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);
            var json = JsonSerializer.Serialize(value, options);
            using (var doc = JsonDocument.Parse(json))
            {
                Assert.Equal("2026-01-02T03:04:05Z", doc.RootElement.GetString());
            }
        }

        [Fact]
        public void Write_TruncatesFractionalSeconds()
        {
            var options = new JsonSerializerOptions { Converters = { new UtcSecondsConverter() } };
            var value = new DateTime(2026, 1, 2, 3, 4, 5, 678, DateTimeKind.Utc);
            var json = JsonSerializer.Serialize(value, options);
            using (var doc = JsonDocument.Parse(json))
            {
                Assert.Equal("2026-01-02T03:04:05Z", doc.RootElement.GetString());
            }
        }

        [Fact]
        public void Read_ThrowsNotSupportedException()
        {
            var options = new JsonSerializerOptions { Converters = { new UtcSecondsConverter() } };
            Assert.Throws<NotSupportedException>(
                () => JsonSerializer.Deserialize<DateTime>("\"2026-01-02T03:04:05Z\"", options));
        }
    }
}
