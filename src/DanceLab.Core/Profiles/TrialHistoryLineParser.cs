using System;
using System.Globalization;
using System.IO;
using System.Text.Json;

namespace DanceLab.Core.Profiles
{
    /// <summary>
    /// Разбор одной строки файла истории в попытку (specs/player/trial-history.md, раздел 2):
    /// строка, которую не удалось разобрать, даёт null и пропускается. Вынесено из TrialHistory
    /// (T111f8sa6), код перенесён без изменений; публичная поверхность TrialHistory прежняя.
    /// </summary>
    internal static class TrialHistoryLineParser
    {
        /// <summary>Строка истории в объект попытки; разобрать не удалось — null (строка пропускается).</summary>
        public static TrialAttempt? ParseLine(string line)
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
    }
}
