// Regression/PreGameVoiceOpenCardRegression.cs — сегмент «голос открывает карточку записи»
// прогона pregame (T111f8sr, нарезка водителей регрессий, specs/player/trial-architecture.md):
// основная фраза «связка пять» из звуковой фикстуры, без микрофона, открывает карточку
// записи выбранного стиля; нет модели, фикстуры или записи в манифесте — шаг пропущен.
// Код перенесён слово в слово (T111f8sr); обращение к членам окна — через window,
// к журналу проверок — через checks.

using System;
using System.IO;
using System.Threading.Tasks;
using DanceLab.Core.Flow;

namespace PlayerTrial
{
    /// <summary>Сегмент «голос открывает карточку записи» прогона pregame: фикстура
    /// «связка пять» без микрофона открывает карточку записи связки 5 (T87, T82).</summary>
    internal sealed class PreGameVoiceOpenCardRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;

        public PreGameVoiceOpenCardRegression(MainWindow window, RegressionChecks checks)
        {
            this.window = window;
            this.checks = checks;
        }

        public async Task Run()
        {
            // 1g-голос: основная фраза «связка пять» из звуковой фикстуры, без микрофона, открывает карточку
            // записи выбранного стиля со связкой 5 (trial-labels T87, T82); имя файла — из manifest.json.
            // Голос слушает на «Записях», поэтому перед фикстурой открываются записи «Локинг».
            // Нет модели, фикстуры или записи в манифесте: шаг пропущен
            window.preGame.SetGenre("LO");
            var voiceFixture = MainWindow.VoiceFixturePath("связка пять");
            if (window.voice.ModelPresent && voiceFixture != null && File.Exists(voiceFixture))
            {
                var pcm = MainWindow.ReadWavPcm16(voiceFixture);
                window.voice.FeedFixture(pcm, pcm.Length); // команда придёт в поток окна через очередь диспетчера
                var heard = await MainWindow.WaitFor(() => window.preGame.CurrentScreen == PreGameScreen.Record, TimeSpan.FromSeconds(3));
                checks.Assert(heard && window.CardSeqForChecks == window.OptsForChecks.Seq,
                    "фраза «связка пять» открывает карточку записи связки 5",
                    "screen=" + window.preGame.CurrentScreen + ", cardSeq=" + window.CardSeqForChecks + ", genre=" + window.preGame.CurrentGenre);
            }
            else
            {
                checks.Say("шаг=голос пропущен: нет модели или фикстуры (" + (voiceFixture ?? "нет в манифесте") + ")");
            }
        }
    }
}
