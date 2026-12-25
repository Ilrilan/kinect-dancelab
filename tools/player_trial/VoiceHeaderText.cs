// VoiceHeaderText.cs — текст индикатора голоса в шапке PreGameChrome и ширина полосы уровня:
// причина («голос недоступен», «нет микрофона», «выключен»), последняя фраза или «слушаю»
// (specs/player/trial-voice-menu.md, S86, S88, T82; specs/player/trial-labels.md, раздел 5).
// Вынесено из PreGameChrome.Header.cs (T111f8sl12): чистый перенос кода без изменения поведения.

using System;

namespace PlayerTrial
{
    /// <summary>
    /// Текст индикатора голоса в шапке PreGameChrome и ширина полосы уровня (specs/player/
    /// trial-voice-menu.md, S86, S88, T82; specs/player/trial-labels.md, раздел 5). Вынесено из
    /// PreGameChrome.Header.cs (T111f8sl12) без изменения поведения.
    /// </summary>
    internal static class VoiceHeaderText
    {
        /// <summary>Текст индикатора по статусу: причина, последняя фраза или «слушаю».</summary>
        public static string For(VoiceStatus status, string lastPhrase)
        {
            string text;
            switch (status)
            {
                case VoiceStatus.NoModel:
                    text = "голос недоступен";
                    break;
                case VoiceStatus.NoDevice:
                    text = "нет микрофона";
                    break;
                case VoiceStatus.Off:
                    text = "выключен";
                    break;
                case VoiceStatus.Disabled:
                    text = lastPhrase;
                    break;
                default:
                    text = lastPhrase.Length > 0 ? lastPhrase : "слушаю";
                    break;
            }

            return text;
        }

        /// <summary>Ширина полосы уровня звука: уровень 0..1 масштабируется на 60 пикселей,
        /// значения вне диапазона обрезаются.</summary>
        public static double LevelWidth(double level01)
        {
            return Math.Max(0.0, Math.Min(1.0, level01)) * 60.0;
        }
    }
}
