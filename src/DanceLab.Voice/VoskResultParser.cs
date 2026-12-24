// T111f8sc4 (дробление VoiceListener.cs): разбор JSON итога распознавателя вынесен
// в отдельную сущность; тестируется без микрофона и без модели из DanceLab.Voice.Tests.

using System.Text.Json;

namespace DanceLab.Voice
{
    /// <summary>
    /// Разбор итога распознавателя Vosk (JSON): text (нет свойства: пустая строка), уверенность
    /// как среднее conf по массиву result (массива нет или пуст: 0). Битый JSON: null.
    /// </summary>
    internal static class VoskResultParser
    {
        /// <summary>Текст и уверенность 0..1; JSON не разобрался: null (поток захвата не должен падать).</summary>
        internal static (string Text, double Confidence)? TryParse(string json)
        {
            var text = "";
            var confidence = 0.0;
            try
            {
                using (var document = JsonDocument.Parse(json))
                {
                    var root = document.RootElement;
                    if (root.ValueKind == JsonValueKind.Object)
                    {
                        if (root.TryGetProperty("text", out var textElement) && textElement.ValueKind == JsonValueKind.String)
                            text = textElement.GetString() ?? "";
                        if (root.TryGetProperty("result", out var resultElement) && resultElement.ValueKind == JsonValueKind.Array)
                        {
                            var sum = 0.0;
                            var count = 0;
                            foreach (var item in resultElement.EnumerateArray())
                            {
                                if (item.ValueKind == JsonValueKind.Object
                                    && item.TryGetProperty("conf", out var confElement)
                                    && confElement.ValueKind == JsonValueKind.Number
                                    && confElement.TryGetDouble(out var conf))
                                {
                                    sum += conf;
                                    count++;
                                }
                            }

                            if (count > 0)
                                confidence = sum / count;
                        }
                    }
                }
            }
            catch (JsonException)
            {
                return null; // итог распознавателя не разобрался: фразы нет, поток захвата не должен падать
            }

            return (text, confidence);
        }
    }
}
