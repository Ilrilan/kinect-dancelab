// Regression/E2eWalkVoice.cs — голосовые шаги шагомера e2e (T112z-b1, довесок b1-b):
// голос фикстурой через FeedFixture (T82, T93; образец CatalogVoiceTabsRegression.cs:51),
// команда идёт путём VoiceInput в единый вход. Нет модели — отказ с причиной; нет записи
// манифеста — SKIP «нет фикстуры», не отказ (бриф T112z-b1-b, пункт 6). Подача без
// утверждения (VoiceSkip) — для «связки N» (бриф T112z-b1-b, пункт 2).
using System;
using System.IO;
using System.Threading.Tasks;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>Голосовая часть шагомера e2e: подача WAV-фикстур реальным путём голоса,
    /// строка шага с причиной и пометкой.</summary>
    internal sealed partial class E2eWalk
    {
        /// <summary>Голос фикстурой (T82, T93): FeedFixture подаёт WAV в слушатель
        /// (VoiceController.cs:116-133), команда идёт путём VoiceInput в единый вход;
        /// нет модели — отказ с причиной; нет записи манифеста — SKIP «нет фикстуры»,
        /// не отказ (бриф T112z-b1-b, пункт 6).</summary>
        internal async Task<bool> Voice(string phrase, PreGameScreen expected, string label,
            Func<bool>? fact = null, string? note = null)
        {
            var path = MainWindow.VoiceFixturePath(phrase);
            if (!window.voice.ModelPresent)
            {
                StepFact(expected, "голос", false, label, "нет модели голоса", note);
                return false;
            }

            if (path == null || !File.Exists(path))
            {
                SkipFact(expected, "голос", "нет фикстуры", note);
                return false;
            }

            try
            {
                var pcm = MainWindow.ReadWavPcm16(path);
                window.voice.FeedFixture(pcm, pcm.Length); // команда придёт в поток окна через очередь диспетчера
            }
            catch (Exception ex)
            {
                StepFact(expected, "голос", false, label, "фикстура не прочитана (" + ex.GetType().Name + ")", note);
                return false;
            }

            var ok = await Await(expected, fact, 5.0);
            StepFact(expected, "голос", ok, label + " «" + phrase + "»", null, note);
            return ok;
        }

        /// <summary>Подача фикстуры без утверждения перехода (связка N, бриф T112z-b1-b,
        /// пункт 2): команда подана всегда; исход не утверждается, шаг SKIP с причиной.
        /// Заметка 4 review-t112zb1b: возвращает экран, на который ушла команда, если она
        /// сменила экран (следующий шаг знает, что путь ушёл с места подачи), иначе null.</summary>
        internal async Task<PreGameScreen?> VoiceSkip(string phrase, PreGameScreen expected, string reason)
        {
            var path = MainWindow.VoiceFixturePath(phrase);
            if (!window.voice.ModelPresent)
            {
                StepFact(expected, "голос", false, "голос «" + phrase + "»", "нет модели голоса");
                return null;
            }

            if (path == null || !File.Exists(path))
            {
                SkipFact(expected, "голос", "нет фикстуры");
                return null;
            }

            var before = window.preGame.CurrentScreen;
            try
            {
                var pcm = MainWindow.ReadWavPcm16(path);
                window.voice.FeedFixture(pcm, pcm.Length);
                await Await(expected, null, 1.0); // команде даём дойти, исход не утверждаем
            }
            catch (Exception ex)
            {
                StepFact(expected, "голос", false, "голос «" + phrase + "»", "фикстура не прочитана (" + ex.GetType().Name + ")");
                return null;
            }

            SkipFact(expected, "голос", reason);
            var after = window.preGame.CurrentScreen;
            return after == before ? null : after;
        }

        /// <summary>Вкладка записей голосом (T112z-b1-e, пункт Г): вкладку класса с нулевым
        /// счётчиком продукт не строит (RecordTabsBuilder.cs), вкладки нет на «Записях» —
        /// SKIP «нет данных нужного рода», не FAIL; вкладка есть, а команда не сработала —
        /// FAIL (кандидат в дефект продукта, покажет следующий прогон). Экран не «Записи» —
        /// обычный FAIL по факту, род SKIP не подменяет.</summary>
        internal async Task VoiceTab(CatalogUi ui, string word, string tab, string label)
        {
            window.shell.UpdateLayout();
            var onRecords = window.preGame.CurrentScreen == PreGameScreen.Records;
            var button = onRecords ? ui.FindButtonStartingWith(window.preGame.Root, tab) : null;
            if (onRecords && button == null)
            {
                SkipFact(PreGameScreen.Records, "голос",
                    "вкладки «" + tab + "» для жанра нет (нет данных нужного рода)", label);
                return;
            }

            await Voice(word, PreGameScreen.Records, label,
                () => ui.IsSelected(ui.FindButtonStartingWith(window.preGame.Root, tab)));
        }
    }
}
