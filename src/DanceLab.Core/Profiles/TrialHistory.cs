using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace DanceLab.Core.Profiles
{
    /// <summary>
    /// Показатели одного танца по оконченным попыткам в порядке времени
    /// (specs/player/trial-history.md, раздел 3). Неопределённое число — null:
    /// Best01 и Last01 при нуле попыток, Previous01 при одной, средние трёх при
    /// меньше трёх, Trend01 при меньше двух (роста нет).
    /// </summary>
    public sealed class DanceHistory
    {
        /// <summary>Число оконченных попыток.</summary>
        public int Count { get; }

        /// <summary>Наибольший итог.</summary>
        public double? Best01 { get; }

        /// <summary>Последний итог.</summary>
        public double? Last01 { get; }

        /// <summary>Итог перед последним.</summary>
        public double? Previous01 { get; }

        /// <summary>Среднее итогов первых трёх попыток.</summary>
        public double? FirstThreeMean01 { get; }

        /// <summary>Среднее итогов последних трёх попыток.</summary>
        public double? LastThreeMean01 { get; }

        /// <summary>Рост: две-три попытки — last − first, четыре и больше — среднее последних трёх минус среднее первых трёх; меньше двух — null.</summary>
        public double? Trend01 { get; }

        /// <summary>«растёт», «на месте», «падает»; роста нет — пустая строка.</summary>
        public string TrendWord { get; }

        public DanceHistory(int count, double? best01, double? last01, double? previous01,
            double? firstThreeMean01, double? lastThreeMean01, double? trend01, string trendWord)
        {
            Count = count;
            Best01 = best01;
            Last01 = last01;
            Previous01 = previous01;
            FirstThreeMean01 = firstThreeMean01;
            LastThreeMean01 = lastThreeMean01;
            Trend01 = trend01;
            TrendWord = trendWord;
        }
    }

    /// <summary>Итоги одного стиля для сводки (specs/player/trial-history.md, раздел 3): оконченные попытки.</summary>
    public sealed class StyleTotals
    {
        /// <summary>Код стиля.</summary>
        public string Style { get; }

        /// <summary>Число оконченных попыток стиля.</summary>
        public int FinishedCount { get; }

        /// <summary>Средний итог оконченных; их нет — null.</summary>
        public double? MeanTotal01 { get; }

        /// <summary>Последний итог оконченных; их нет — null.</summary>
        public double? LastTotal01 { get; }

        public StyleTotals(string style, int finishedCount, double? meanTotal01, double? lastTotal01)
        {
            Style = style;
            FinishedCount = finishedCount;
            MeanTotal01 = meanTotal01;
            LastTotal01 = lastTotal01;
        }
    }

    /// <summary>Общая сводка истории для модели (specs/player/trial-history.md, раздел 3, S11).</summary>
    public sealed class HistorySummary
    {
        private readonly List<TrialAttempt> _attempts;

        /// <summary>Всего попыток в истории, включая неоконченные; показы (preview) не считаются.</summary>
        public int TotalCount { get; }

        /// <summary>Стили истории по алфавиту; по каждому — оконченные попытки, средний и последний итог.</summary>
        public IReadOnlyList<StyleTotals> Styles { get; }

        public HistorySummary(int totalCount, IReadOnlyList<StyleTotals> styles, List<TrialAttempt> attempts)
        {
            TotalCount = totalCount;
            Styles = styles;
            _attempts = attempts;
        }

        /// <summary>Стили, у которых есть попытка (любая) с заданной местной датой, по алфавиту.</summary>
        public IReadOnlyList<string> StylesDancedOn(DateTime localDate)
        {
            var styles = new SortedSet<string>(StringComparer.Ordinal);
            foreach (var attempt in _attempts)
            {
                if (attempt.T.ToLocalTime().Date == localDate.Date)
                {
                    styles.Add(attempt.Style);
                }
            }

            var result = new List<string>(styles.Count);
            foreach (var style in styles)
            {
                result.Add(style);
            }

            return result;
        }
    }

    /// <summary>
    /// Файл истории попыток профиля (specs/player/trial-history.md, раздел 2): по строке JSON
    /// на попытку, только дополнение; отсутствующий или повреждённый файл — пустая история.
    /// </summary>
    public static class TrialHistory
    {
        /// <summary>Порог слова роста, три процентных пункта (раздел 3).</summary>
        private const double GrowthThreshold = 0.03;

        private static readonly TrialAttempt[] Empty = new TrialAttempt[0];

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
        public static IReadOnlyList<TrialAttempt> Load(string path)
        {
            try
            {
                var lines = File.ReadAllLines(path);
                var indexed = new List<(TrialAttempt Attempt, int Order)>(lines.Length);
                for (var i = 0; i < lines.Length; i++)
                {
                    var line = lines[i].Trim();
                    if (line.Length == 0)
                    {
                        continue;
                    }

                    var attempt = ParseLine(line);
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

                var result = new List<TrialAttempt>(indexed.Count);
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
        public static void Append(string path, TrialAttempt attempt)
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

        /// <summary>
        /// Есть ли в истории строка с этим seq — попытка или показ (specs/player/trial-dance-flow.md,
        /// S106: предложение показа открывается, пока в истории нет ни одной строки с этим seq).
        /// Порядок строк не важен; seq пустой или attempts null — false.
        /// </summary>
        public static bool HasRowWithSeq(IEnumerable<TrialAttempt> attempts, string seq)
        {
            var wanted = seq ?? "";
            if (attempts != null)
            {
                foreach (var attempt in attempts)
                {
                    if (attempt != null && string.Equals(attempt.Seq, wanted, StringComparison.Ordinal))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Показатели танца (раздел 3): из попыток остаются оконченные непоказы (строки с preview
        /// не входят, S106), порядок входа — порядок времени, как возвращает Load.
        /// </summary>
        public static DanceHistory DanceMetrics(IEnumerable<TrialAttempt> attempts)
        {
            var finished = new List<TrialAttempt>();
            if (attempts != null)
            {
                foreach (var attempt in attempts)
                {
                    if (attempt != null && attempt.Done && !attempt.Preview)
                    {
                        finished.Add(attempt);
                    }
                }
            }

            var count = finished.Count;
            double? best01 = null;
            double? last01 = null;
            double? previous01 = null;
            double? firstThreeMean01 = null;
            double? lastThreeMean01 = null;
            double? trend01 = null;
            var trendWord = "";
            if (count > 0)
            {
                var best = finished[0].Total01;
                for (var i = 1; i < count; i++)
                {
                    if (finished[i].Total01 > best)
                    {
                        best = finished[i].Total01;
                    }
                }

                best01 = best;
                last01 = finished[count - 1].Total01;
                if (count >= 2)
                {
                    previous01 = finished[count - 2].Total01;
                    var trend = count >= 4
                        ? MeanOf(finished, count - 3, 3) - MeanOf(finished, 0, 3)
                        : last01.Value - finished[0].Total01;
                    // Двойная арифметика на границе 0,03 шумит в обе стороны (0,73−0,70 и
                    // 0,46−0,43 — оба ровно +0,03 в десятичной, но в double по разные стороны
                    // порога): округление до 10 знаков делает границу «не меньше +0,03» стабильной.
                    trend01 = Math.Round(trend, 10);
                    trendWord = trend01.Value >= GrowthThreshold ? "растёт"
                        : trend01.Value <= -GrowthThreshold ? "падает"
                        : "на месте";
                }

                if (count >= 3)
                {
                    firstThreeMean01 = MeanOf(finished, 0, 3);
                    lastThreeMean01 = MeanOf(finished, count - 3, 3);
                }
            }

            return new DanceHistory(count, best01, last01, previous01, firstThreeMean01, lastThreeMean01, trend01, trendWord);
        }

        /// <summary>
        /// Сводка по стилям для модели (раздел 3): по каждому стилю оконченные попытки, средний
        /// и последний итог; всего попыток; показы (preview) не входят никуда, включая
        /// StylesDancedOn (S106); порядок входа — порядок времени, как возвращает Load.
        /// </summary>
        public static HistorySummary Summary(IEnumerable<TrialAttempt> attempts)
        {
            var all = new List<TrialAttempt>();
            if (attempts != null)
            {
                foreach (var attempt in attempts)
                {
                    if (attempt != null && !attempt.Preview)
                    {
                        all.Add(attempt);
                    }
                }
            }

            var byStyle = new SortedDictionary<string, List<TrialAttempt>>(StringComparer.Ordinal);
            foreach (var attempt in all)
            {
                if (!byStyle.TryGetValue(attempt.Style, out var list))
                {
                    list = new List<TrialAttempt>();
                    byStyle.Add(attempt.Style, list);
                }

                list.Add(attempt);
            }

            var styles = new List<StyleTotals>(byStyle.Count);
            foreach (var pair in byStyle)
            {
                var finished = new List<TrialAttempt>();
                foreach (var attempt in pair.Value)
                {
                    if (attempt.Done)
                    {
                        finished.Add(attempt);
                    }
                }

                double? mean = null;
                double? last = null;
                if (finished.Count > 0)
                {
                    var sum = 0.0;
                    foreach (var attempt in finished)
                    {
                        sum += attempt.Total01;
                    }

                    mean = sum / finished.Count;
                    last = finished[finished.Count - 1].Total01;
                }

                styles.Add(new StyleTotals(pair.Key, finished.Count, mean, last));
            }

            return new HistorySummary(all.Count, styles, all);
        }

        /// <summary>Строка истории в объект попытки; разобрать не удалось — null (строка пропускается).</summary>
        private static TrialAttempt? ParseLine(string line)
        {
            try
            {
                using var doc = JsonDocument.Parse(line);
                var root = doc.RootElement;
                if (root.ValueKind != JsonValueKind.Object)
                {
                    return null;
                }

                // Время — единственное обязательное поле: без него попытку нечем упорядочить.
                if (!TryDate(root, "t", out var t))
                {
                    return null;
                }

                var seq = TryString(root, "seq", out var seqValue) ? seqValue : "";
                var style = TryString(root, "style", out var styleValue) ? styleValue : "";
                var level = TryString(root, "level", out var levelValue) ? levelValue : "";
                var typeNo = TryString(root, "typeNo", out var typeNoValue) ? typeNoValue : "";
                var title = TryString(root, "title", out var titleValue) ? titleValue : "";
                var total = TryNumber(root, "total", out var totalValue) ? totalValue : 0.0;
                var errors = TryNumber(root, "errors", out var errorsValue) ? (int)errorsValue : 0;
                var coverage = TryNumber(root, "coverage", out var coverageValue) ? coverageValue : 0.0;
                var sec = TryNumber(root, "sec", out var secValue) ? secValue : 0.0;
                var speed = TryNumber(root, "speed", out var speedValue) ? speedValue : 0.0;
                var done = TryBool(root, "done", out var doneValue) && doneValue;
                // Поле необязательное (specs/player/trial-dance-flow.md, S106): нет поля или false — попытка.
                var preview = TryBool(root, "preview", out var previewValue) && previewValue;
                return new TrialAttempt(t, seq, style, level, typeNo, title, total, errors, coverage, sec, speed, done, preview);
            }
            catch
            {
                return null;
            }
        }

        private static AttemptDto ToDto(TrialAttempt attempt)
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

        /// <summary>Среднее итогов count попыток, начиная с start.</summary>
        private static double MeanOf(List<TrialAttempt> finished, int start, int count)
        {
            var sum = 0.0;
            for (var i = start; i < start + count; i++)
            {
                sum += finished[i].Total01;
            }

            return sum / count;
        }

        /// <summary>Строка; поле отсутствует — false, поле не строка — строка пропускается.</summary>
        private static bool TryString(JsonElement el, string name, out string value)
        {
            value = "";
            if (!el.TryGetProperty(name, out var prop))
            {
                return false;
            }

            if (prop.ValueKind != JsonValueKind.String)
            {
                throw new InvalidDataException("история: поле " + name + " не строка.");
            }

            value = prop.GetString()!;
            return true;
        }

        /// <summary>Число; поле отсутствует — false, поле не число — строка пропускается.</summary>
        private static bool TryNumber(JsonElement el, string name, out double value)
        {
            value = 0.0;
            if (!el.TryGetProperty(name, out var prop))
            {
                return false;
            }

            if (prop.ValueKind != JsonValueKind.Number)
            {
                throw new InvalidDataException("история: поле " + name + " не число.");
            }

            value = prop.GetDouble();
            return true;
        }

        /// <summary>Логическое поле; поле отсутствует — false, поле не true/false — строка пропускается.</summary>
        private static bool TryBool(JsonElement el, string name, out bool value)
        {
            value = false;
            if (!el.TryGetProperty(name, out var prop))
            {
                return false;
            }

            if (prop.ValueKind != JsonValueKind.True && prop.ValueKind != JsonValueKind.False)
            {
                throw new InvalidDataException("история: поле " + name + " не true/false.");
            }

            value = prop.GetBoolean();
            return true;
        }

        /// <summary>Дата ISO 8601, читается как UTC; поле отсутствует — false, неверный формат — строка пропускается.</summary>
        private static bool TryDate(JsonElement el, string name, out DateTime value)
        {
            value = default;
            if (!TryString(el, name, out var raw))
            {
                return false;
            }

            value = DateTime.Parse(raw, CultureInfo.InvariantCulture,
                DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal);
            return true;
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
