using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace DanceLab.Core.Profiles
{
    /// <summary>
    /// Хранилище файла истории попыток (specs/player/history.md, раздел 2): чтение файла
    /// и дополнение строками JSON, формат строки при записи. Вынесено из AttemptHistory
    /// (T111f8sa6), код перенесён без изменений; публичная поверхность AttemptHistory прежняя.
    /// </summary>
    internal static class AttemptHistoryStore
    {
        private static readonly AttemptRecord[] Empty = new AttemptRecord[0];

        /// <summary>Настройки записи: имена полей camelCase как в разделе 2, строка без отступов, даты с точностью до секунды, числа коротко.</summary>
        private static readonly JsonSerializerOptions SaveOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Converters = { new UtcSecondsConverter(), new RoundedDoubleConverter() }
        };

        /// <summary>
        /// Читает файл истории. Нет файла или файл не читается — пустая история; строка, которую
        /// не удалось разобрать (не JSON, не объект, поле не того типа), пропускается. Попытки
        /// упорядочены по времени t, при равенстве — по порядку строк в файле.
        /// </summary>
        public static IReadOnlyList<AttemptRecord> Load(string path)
        {
            try
            {
                var lines = File.ReadAllLines(path);
                var indexed = new List<(AttemptRecord Attempt, int Order)>(lines.Length);
                for (var i = 0; i < lines.Length; i++)
                {
                    var line = lines[i].Trim();
                    if (line.Length == 0)
                    {
                        continue;
                    }

                    var attempt = AttemptHistoryLineParser.ParseLine(line);
                    if (attempt != null)
                    {
                        indexed.Add((attempt, i));
                    }
                }

                indexed.Sort((left, right) =>
                {
                    var byTime = left.Attempt.T.CompareTo(right.Attempt.T);
                    return byTime != 0 ? byTime : left.Order.CompareTo(right.Order);
                });

                var result = new List<AttemptRecord>(indexed.Count);
                foreach (var item in indexed)
                {
                    result.Add(item.Attempt);
                }

                return result;
            }
            catch
            {
                return Empty;
            }
        }

        /// <summary>Дописывает попытку одной строкой JSON в конец файла; каталог и файл создаются при отсутствии.</summary>
        public static void Append(string path, AttemptRecord attempt)
        {
            if (path == null)
            {
                throw new ArgumentNullException(nameof(path));
            }

            if (attempt == null)
            {
                throw new ArgumentNullException(nameof(attempt));
            }

            var full = Path.GetFullPath(path);
            var directory = Path.GetDirectoryName(full);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var line = JsonSerializer.Serialize(ToDto(attempt), SaveOptions);
            File.AppendAllText(full, line + "\n");
        }

        private static AttemptDto ToDto(AttemptRecord attempt)
        {
            // Числа при записи округляются до четырёх знаков: строка истории остаётся читаемой,
            // а показатели считаются по прочитанным значениям.
            return new AttemptDto
            {
                T = attempt.T,
                Seq = attempt.Seq,
                Style = attempt.Style,
                Level = attempt.Level,
                TypeNo = attempt.TypeNo,
                Title = attempt.Title,
                Total = Math.Round(attempt.Total01, 4),
                Errors = attempt.Errors,
                Coverage = Math.Round(attempt.Coverage01, 4),
                Sec = Math.Round(attempt.Sec, 4),
                Speed = Math.Round(attempt.Speed, 4),
                Done = attempt.Done,
                Preview = attempt.Preview
            };
        }

        private sealed class AttemptDto
        {
            public DateTime T { get; set; }

            public string Seq { get; set; } = "";

            public string Style { get; set; } = "";

            public string Level { get; set; } = "";

            public string TypeNo { get; set; } = "";

            public string Title { get; set; } = "";

            public double Total { get; set; }

            public int Errors { get; set; }

            public double Coverage { get; set; }

            public double Sec { get; set; }

            public double Speed { get; set; }

            public bool Done { get; set; }

            /// <summary>Поле необязательное (S106): false означает попытку, как и отсутствие поля,
            /// поэтому false не пишется — строки, записанные до показов, остаются без него.</summary>
            [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
            public bool Preview { get; set; }
        }

        /// <summary>Даты в виде yyyy-MM-ddTHH:mm:ssZ (UTC), как в хранилище профилей.</summary>
        private sealed class UtcSecondsConverter : JsonConverter<DateTime>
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

        /// <summary>
        /// Число пишется округлённым до четырёх знаков короткой десятичной формой («0.72», а не
        /// 17-значная форма net48). Значение при записи уже округлено в ToDto; чтение идёт
        /// вручную через JsonDocument, конвертер нужен только для записи.
        /// </summary>
        private sealed class RoundedDoubleConverter : JsonConverter<double>
        {
            public override double Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            {
                throw new NotSupportedException("Чтение идёт вручную через JsonDocument, конвертер нужен только для записи.");
            }

            public override void Write(Utf8JsonWriter writer, double value, JsonSerializerOptions options)
            {
                if (double.IsNaN(value) || double.IsInfinity(value))
                {
                    throw new InvalidDataException("история: число не конечное.");
                }

                writer.WriteRawValue(Math.Round(value, 4).ToString("0.####", CultureInfo.InvariantCulture));
            }
        }
    }
}
