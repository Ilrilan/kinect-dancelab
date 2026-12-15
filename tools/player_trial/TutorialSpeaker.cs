using System;
using System.Globalization;
using System.Speech.Synthesis;

namespace PlayerTrial
{
    /// <summary>
    /// Голос наставника обучения (specs/player/trial-gesture-menu.md, S81, T78): русский голос из установленных
    /// на компьютере (System.Speech), без интернета. Русского голоса или устройства вывода нет (Available false):
    /// класс ничего не делает, обучение идёт молча.
    /// </summary>
    internal sealed class TutorialSpeaker : IDisposable
    {
        private SpeechSynthesizer? synth;
        private bool resolved;

        /// <summary>Русский голос на компьютере есть (известно после первой фразы).</summary>
        public bool Available => synth != null;

        /// <summary>Голос включён кнопкой звука; по умолчанию включён.</summary>
        public bool Enabled { get; set; } = true;

        /// <summary>Произнести текст; прежняя речь снимается. Голос выключен или недоступен: ничего не делает.</summary>
        public void Speak(string text)
        {
            if (!Enabled || text.Length == 0 || Synth() == null)
            {
                return;
            }

            synth!.SpeakAsyncCancelAll();
            synth.SpeakAsync(text);
        }

        /// <summary>Прервать речь.</summary>
        public void Stop()
        {
            synth?.SpeakAsyncCancelAll();
        }

        public void Dispose()
        {
            synth?.Dispose();
        }

        /// <summary>Синтезатор создаётся при первой фразе: в регрессиях и на снимках наставник молчит и не грузит речь.</summary>
        private SpeechSynthesizer? Synth()
        {
            if (resolved)
            {
                return synth;
            }

            resolved = true;
            try
            {
                var s = new SpeechSynthesizer();
                s.SelectVoiceByHints(VoiceGender.NotSet, VoiceAge.NotSet, 0, new CultureInfo("ru-RU"));
                s.SetOutputToDefaultAudioDevice();
                synth = s;
            }
            catch (Exception)
            {
                synth = null; // русского голоса или устройства вывода нет: обучение работает молча
            }

            return synth;
        }
    }
}
