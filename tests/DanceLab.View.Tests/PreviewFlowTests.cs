// T111f8sd8: безоконная проверка сущности «показ записи» (PreviewFlow), вынесенной из MediaFeature
// по правилу размеров владельца. Заглушки поверхностей — те же, что у MediaFeatureTests;
// сущность создаётся и вызывается в одном STA-потоке StaRunner (владение WPF), окно не
// создаётся, настоящие носители видео не открываются.

using System;
using System.IO;
using System.Linq;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Сущность показа записи без окна (T111f8sd8): начало и конец показа, строки
    /// истории preview; состояние окна — в заглушке StubMediaHost.</summary>
    public class PreviewFlowTests : IDisposable
    {
        private readonly string root;

        public PreviewFlowTests()
        {
            root = Path.Combine(Path.GetTempPath(), "preview-flow-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
        }

        public void Dispose()
        {
            try
            {
                Directory.Delete(root, recursive: true);
            }
            catch (Exception)
            {
                // занятый файл не роняет тесты: временный каталог останется до конца сессии
            }
        }

        // Поверхности чужих фич этой попытки (правило 9, T111f5b3-2): без WPF — создаются вне STA.
        private StubMediaCard Card = null!;
        private StubMediaHistory History = null!;
        private StubMediaLogin Login = null!;

        /// <summary>Сущность с заглушками создаётся и вызывается в одном STA-потоке (владение WPF).</summary>
        private void Run(Action<PreviewFlow, StubMediaView, StubMediaHost, StubMediaAttempt> body)
        {
            Card = new StubMediaCard();
            History = new StubMediaHistory(root);
            Login = new StubMediaLogin();
            StaRunner.Run(() =>
            {
                var view = new StubMediaView();
                var host = new StubMediaHost(root);
                host.SetupWpf();
                History.Own(host); // дозапись показа идёт в список памяти окна-заглушки (T112s-c5)
                var attempt = new StubMediaAttempt(host);
                var flow = new PreviewFlow(host, view, host.MediaValue, () => attempt, () => Login, () => History);
                body(flow, view, host, attempt);
            });
        }

        /// <summary>Факт 1: «Посмотреть» (S106) — показ начинается командой хода (T111f3-lite):
        /// сущность зовёт BeginPreview и сразу ShowPreGame(false); вид и окно не тронуты.</summary>
        [Fact]
        public void StartPreview_CallsBeginPreviewAndShowsPreGame()
        {
            Run((flow, view, host, attempt) =>
            {
                flow.StartPreview();
                Assert.True(host.PreviewMode);
                Assert.Equal(new[] { "BeginPreview" }, attempt.Calls);
                Assert.Equal(new[] { "ShowPreGame False" }, Login.Calls);
                Assert.Empty(host.Calls);
                Assert.Empty(view.Calls);
            });
        }

        /// <summary>Факт 2: конец показа кнопкой (S106) при открытом носителе — команда
        /// PreviewEnded, пауза командой хода, экран «Показ закончен»; демо-история не пишется,
        /// часы хвоста музыки не тронуты.</summary>
        [Fact]
        public void StopPreviewByButton_OpenCarrier_PausesAndShowsDoneScreen()
        {
            Run((flow, view, host, attempt) =>
            {
                host.DemoHistoryValue = true;
                host.MediaOkValue = true;
                host.ClockSecondsValue = 12.25;
                flow.StopPreviewByButton();
                Assert.False(host.PreviewMode);
                Assert.Equal(new[] { "PreviewEnded", "Hold", "UpdatePlayButton" }, attempt.Calls);
                Assert.Equal(new[] { "HideAllOverlays" }, view.Calls);
                Assert.Equal(new[] { "ShowPreGame True" }, Login.Calls);
                Assert.Equal(new[] { "ShowPreviewDoneScreen" }, host.Calls);
                Assert.DoesNotContain(host.Calls, c => c.StartsWith("SetTailClockRate"));
            });
        }

        /// <summary>Факт 3: конец показа при закрытом носителе — паузы нет (охрана носителя),
        /// остальное как при открытом.</summary>
        [Fact]
        public void StopPreviewByButton_ClosedCarrier_SkipsHold()
        {
            Run((flow, view, host, attempt) =>
            {
                host.DemoHistoryValue = true;
                flow.StopPreviewByButton();
                Assert.False(host.PreviewMode);
                Assert.Equal(new[] { "PreviewEnded", "UpdatePlayButton" }, attempt.Calls);
                Assert.Equal(new[] { "HideAllOverlays" }, view.Calls);
                Assert.Equal(new[] { "ShowPreviewDoneScreen" }, host.Calls);
            });
        }

        /// <summary>Факт 4: строка показа пишется по игроку вдвоём (duel, T107d): HistoryPath
        /// получает оба профиля, строка в памяти окна дополняется.</summary>
        [Fact]
        public void WritePreviewRows_Duo_WritesRowPerProfile()
        {
            Run((flow, _, host, _) =>
            {
                host.DuoAttemptOnValue = true;
                host.DuoProfileIdsValue = new string?[] { "p1", "p2" };
                host.OptsValue = Options.Parse(Array.Empty<string>());
                host.DemoHistoryValue = false;
                host.HistoryOwnerValue = "p1";
                flow.WritePreviewRows(12.25, done: true);
                Assert.True(File.Exists(History.HistoryPath("p1")));
                Assert.True(File.Exists(History.HistoryPath("p2")));
                Assert.Contains("PreviewHistoryUpdated 1", host.Calls);
                Assert.Single(host.History);
                Assert.DoesNotContain(host.Calls, c => c.StartsWith("SayDebug"));
            });
        }

        /// <summary>Факт 5: демо-история (S12) — файл не пишется и память окна не меняется.</summary>
        [Fact]
        public void WritePreviewRows_DemoHistory_WritesNothing()
        {
            Run((flow, _, host, _) =>
            {
                host.DuoAttemptOnValue = true;
                host.DuoProfileIdsValue = new string?[] { "p1" };
                host.OptsValue = Options.Parse(Array.Empty<string>());
                host.DemoHistoryValue = true;
                flow.WritePreviewRows(1, done: false);
                Assert.Empty(Directory.GetFiles(root, "history-*.txt"));
                Assert.DoesNotContain(host.Calls, c => c.StartsWith("PreviewHistoryUpdated"));
                Assert.DoesNotContain(host.Calls, c => c.StartsWith("SayDebug"));
            });
        }
    }
}
