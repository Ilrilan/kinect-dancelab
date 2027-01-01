using System;

namespace DanceLab.Player
{
    /// <summary>Последняя услышанная фраза с окном показа PhraseShowSec секунд
    /// (specs/player/voice-menu.md). Вынесено из VoiceController.cs (T111f8sl13).</summary>
    internal sealed class VoicePhraseWindow
    {
        private string phrase = string.Empty;
        private DateTime momentUtc = DateTime.MinValue;

        /// <summary>Часы окна показа (T112s-a6): единый источник времени; тесты подставляют свои.</summary>
        internal IClock Clock { get; set; } = SystemClock.Instance;

        /// <summary>Запомнить услышанную фразу (момент — текущий).</summary>
        public void Set(string heard)
        {
            Set(heard, Clock.UtcNow);
        }

        /// <summary>Запомнить фразу с заданным моментом (для проверок времени).</summary>
        public void Set(string heard, DateTime atUtc)
        {
            phrase = heard;
            momentUtc = atUtc;
        }

        /// <summary>Фраза, пока не прошло PhraseShowSec; иначе пусто.</summary>
        public string Current => Clock.UtcNow - momentUtc <= TimeSpan.FromSeconds(VoiceController.PhraseShowSec)
            ? phrase
            : string.Empty;
    }
}
