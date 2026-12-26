// Тесты сущности VoiceGate (T111f8in2, T111f11b): разрешение голоса по экранам до игры видно
// через смену статуса настоящего контроллера (Disabled становится NoModel без модели и
// устройства): на ступени PreGame слушают все экраны, кроме входа вне шагов-вопросов и
// главного меню (S3); заморозка индикатора держит статус; на паузе последняя фраза идёт на
// пластину, до игры — нет; переключение меняет включение, пишет строку ввода в настоящий
// журнал и ведёт микрофон общего входа; голос, выключенный в настройках (S156), не
// переключается; команда уходит в единый вход. Контроллер и журнал настоящие (без модели
// и устройства), окно не создаётся.
using System;
using System.Collections.Generic;
using System.IO;
using DanceLab.Core.Flow;
using DanceLab.Voice;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Голосовой канал (T111f8in2): разрешение, заморозка, переключение, команда.</summary>
    public class VoiceGateTests
    {
        /// <summary>Заглушка поверхности окна: состояние полями, контроллер и вход — настоящие.</summary>
        private sealed class HostStub : IVoiceGateHost
        {
            public bool Frozen;
            public UiMode Mode = UiMode.Game;
            public Stage StageValue = Stage.PreGame;
            public PreGameScreen Screen = PreGameScreen.Records;
            public bool QuestionStep = false;
            public bool Paused;
            public int Countdown;
            public bool MicrophoneValue = true;
            public VoiceStatus? LastSetVoice;
            public string? LastPhraseShown;
            public List<string> Status { get; } = new List<string>();

            bool IVoiceGateHost.VoiceFrozen => Frozen;
            UiMode IVoiceGateHost.UiMode => Mode;
            Stage IVoiceGateHost.Stage => StageValue;
            PreGameScreen IVoiceGateHost.CurrentScreen => Screen;
            bool IVoiceGateHost.VoiceQuestionStep(PreGameScreen screen) => QuestionStep;
            bool IVoiceGateHost.IsPaused => Paused;
            int IVoiceGateHost.CountdownRemaining => Countdown;
            SessionJournal? IVoiceGateHost.Journal => null;
            bool IVoiceGateHost.Microphone { get => MicrophoneValue; set => MicrophoneValue = value; }
            void IVoiceGateHost.SetVoice(VoiceStatus status, double level01, string lastPhrase) => LastSetVoice = status;
            void IVoiceGateHost.ShowVoicePhrase(string? phrase) => LastPhraseShown = phrase;
            VoiceController IVoiceGateHost.Voice => VoiceInstance;
            public void SendVoiceCommand(VoiceCommand command) => InputInstance.Command(command);

            public VoiceController VoiceInstance = null!;
            public VoiceInput InputInstance = null!;
        }

        private static (VoiceController Voice, VoiceInput Input) MakeVoiceInput(UiMode mode, List<FlowCommand>? sink)
        {
            var voice = new VoiceController("нет-такого-корня"); // модели и устройства нет: статус NoModel после первого разрешения
            var options = new InputOptions { Mode = mode };
            var input = new UserInput(command => sink?.Add(command), action => action(), options);
            var voiceInput = new VoiceInput(null, input, null); // источник строится тремя аргументами (T111f11b)
            return (voice, voiceInput);
        }

        private static HostStub MakeHost(VoiceController voice, VoiceInput input)
        {
            var host = new HostStub { VoiceInstance = voice, InputInstance = input };
            return host;
        }

        /// <summary>Разрешение по экранам (S84): «Записи» в игре разрешают — контроллер выходит
        /// из начального Disabled (SetAllowed дошёл до контроллера); посторонний экран запрещает.</summary>
        [Fact]
        public void AllowedScreen_TurnsGateOn_OthersKeepOff()
        {
            var (voice, input) = MakeVoiceInput(UiMode.Game, null);
            var host = MakeHost(voice, input);
            var gate = new VoiceGate(host);
            Assert.Equal(VoiceStatus.Disabled, voice.Status);

            host.Screen = PreGameScreen.Records;
            gate.UpdateVoice();
            Assert.NotEqual(VoiceStatus.Disabled, voice.Status); // разрешение дошло: статус пересчитан

            host.Screen = PreGameScreen.Menu;
            gate.UpdateVoice();
            var after = voice.Status;
            gate.UpdateVoice();
            Assert.Equal(after, voice.Status); // запрет не меняет состояние дальше
        }

        /// <summary>Слушание на ступени PreGame (S3, T111f11b): все экраны перечня
        /// PreGameScreen разрешают, кроме входа (там только шаги-вопросы), главного меню
        /// и обучения жестам; у входа прочий шаг — запрет, шаг-вопрос — разрешение.</summary>
        [Fact]
        public void PreGame_ListensOnAllScreensExceptLoginAndMenuAndTutorial()
        {
            foreach (PreGameScreen screen in Enum.GetValues(typeof(PreGameScreen)))
            {
                var (voice, input) = MakeVoiceInput(UiMode.Game, null);
                var host = MakeHost(voice, input);
                host.Screen = screen;
                new VoiceGate(host).UpdateVoice();
                Assert.Equal(screen is PreGameScreen.Login or PreGameScreen.Menu or PreGameScreen.Tutorial, voice.Status == VoiceStatus.Disabled); // вход вне вопросов, меню и обучение жестам не слушают (S3)
            }

            var (loginVoice, loginInput) = MakeVoiceInput(UiMode.Game, null);
            var loginHost = MakeHost(loginVoice, loginInput);
            loginHost.Screen = PreGameScreen.Login;
            new VoiceGate(loginHost).UpdateVoice();
            Assert.Equal(VoiceStatus.Disabled, loginVoice.Status); // прочий шаг входа: не слушают
            loginHost.QuestionStep = true;
            new VoiceGate(loginHost).UpdateVoice();
            Assert.NotEqual(VoiceStatus.Disabled, loginVoice.Status); // шаг-вопрос входа: слушают
        }

        /// <summary>Слушание на ступени Play (S151, T110y4): пауза без отсчёта разрешает,
        /// пауза с отсчётом запрещает — правило прежнее.</summary>
        [Fact]
        public void Play_PausesWithoutCountdown_Listen()
        {
            var (voice, input) = MakeVoiceInput(UiMode.Game, null);
            var host = MakeHost(voice, input);
            host.StageValue = Stage.Play;
            host.Paused = true;
            host.Countdown = 3;
            new VoiceGate(host).UpdateVoice();
            Assert.Equal(VoiceStatus.Disabled, voice.Status); // пауза с отсчётом: не слушают
            host.Countdown = 0;
            new VoiceGate(host).UpdateVoice();
            Assert.NotEqual(VoiceStatus.Disabled, voice.Status); // пауза без отсчёта: слушают
        }

        /// <summary>Заморозка индикатора (S88): часы стоят, разрешение не подаётся — статус
        /// остаётся начальным даже на разрешённом экране.</summary>
        [Fact]
        public void Frozen_KeepsGateOff()
        {
            var (voice, input) = MakeVoiceInput(UiMode.Game, null);
            var host = MakeHost(voice, input);
            host.Frozen = true;
            host.Screen = PreGameScreen.Records;
            var gate = new VoiceGate(host);

            gate.UpdateVoice();

            Assert.Equal(VoiceStatus.Disabled, voice.Status);
            Assert.Null(host.LastPhraseShown); // показ фразы тоже не выполнялся
        }

        /// <summary>Последняя фраза на паузе (S88): на паузе попытки фраза идёт на пластину,
        /// до игры шапка показывает индикатор сам — пластина пустая.</summary>
        [Fact]
        public void Pause_ShowsPhrase_PreGame_DoesNot()
        {
            var (voice, input) = MakeVoiceInput(UiMode.Game, null);
            var host = MakeHost(voice, input);
            host.StageValue = Stage.Play;
            host.Paused = true;
            host.Countdown = 0;
            var gate = new VoiceGate(host);

            gate.UpdateVoice();
            Assert.NotNull(host.LastPhraseShown); // фраза (пустая) ушла на пластину паузы

            host.StageValue = Stage.PreGame;
            gate.UpdateVoice();
            Assert.Null(host.LastPhraseShown);
        }

        /// <summary>Переключение (S90): включение меняется, микрофон общего входа ведётся,
        /// строка ввода пишется в настоящий журнал (контракт «Ввод»).</summary>
        [Fact]
        public void Toggle_FlipsEnabled_Microphone_AndJournallingInput()
        {
            var root = Path.Combine(Path.GetTempPath(), "dancelab-t111f8in2-" + Path.GetRandomFileName());
            var journal = SessionJournal.Start(root, string.Empty, () => 0.0)!;
            try
            {
                var (voice, input) = MakeVoiceInput(UiMode.Game, null);
                var host = MakeHost(voice, input);
                var gate = new VoiceGate(new JournalHost(host, journal));

                gate.ToggleVoice();
                Assert.False(voice.Enabled); // был включён по умолчанию
                Assert.False(host.MicrophoneValue);

                gate.ToggleVoice();
                Assert.True(voice.Enabled);
                Assert.True(host.MicrophoneValue);
                journal.Dispose(); // журнал держит файл открытым: строку читаем после закрытия
                Assert.Contains("voice-toggle", File.ReadAllText(journal.Path)); // строки ввода в журнале (S4)
            }
            finally
            {
                Directory.Delete(root, true);
            }
        }

        /// <summary>Голос, выключенный в настройках игры (S156, T156): переключение не действует,
        /// включение и микрофон не меняются.</summary>
        [Fact]
        public void VoiceAllowedOff_ToggleDoesNothing()
        {
            var (voice, input) = MakeVoiceInput(UiMode.Game, null);
            voice.VoiceAllowed = false;
            var host = MakeHost(voice, input);
            var gate = new VoiceGate(host);

            gate.ToggleVoice();

            Assert.True(voice.Enabled);
            Assert.True(host.MicrophoneValue);
        }

        /// <summary>Команда уходит контроллеру единого входа (S87, T111f2b3, T111f11b):
        /// фраза переводится таблицей соответствия и подаётся в раковину с источником Voice.</summary>
        [Fact]
        public void Command_GoesToVoiceInput()
        {
            var sink = new List<FlowCommand>();
            var (voice, input) = MakeVoiceInput(UiMode.Game, sink);
            var host = MakeHost(voice, input);
            var command = new VoiceCommand("стиль", 1.0, 0.0, VoiceAction.Style, "waltz", null);

            new VoiceGate(host).OnVoiceCommand(command);

            Assert.Equal(VoiceInput.Translate(command)!.Value, Assert.Single(sink)); // перевод таблицей и подача (T111f11b)
        }

        /// <summary>Хост с настоящим журналом: журнал общий с окном, заглушка остальных членов.</summary>
        private sealed class JournalHost : IVoiceGateHost
        {
            private readonly HostStub inner;
            private readonly SessionJournal journal;

            public JournalHost(HostStub inner, SessionJournal journal)
            {
                this.inner = inner;
                this.journal = journal;
            }

            bool IVoiceGateHost.VoiceFrozen => inner.Frozen;
            UiMode IVoiceGateHost.UiMode => inner.Mode;
            Stage IVoiceGateHost.Stage => inner.StageValue;
            PreGameScreen IVoiceGateHost.CurrentScreen => inner.Screen;
            bool IVoiceGateHost.VoiceQuestionStep(PreGameScreen screen) => inner.QuestionStep;
            bool IVoiceGateHost.IsPaused => inner.Paused;
            int IVoiceGateHost.CountdownRemaining => inner.Countdown;
            SessionJournal? IVoiceGateHost.Journal => journal;
            bool IVoiceGateHost.Microphone { get => inner.MicrophoneValue; set => inner.MicrophoneValue = value; }
            void IVoiceGateHost.SetVoice(VoiceStatus status, double level01, string lastPhrase) => inner.LastSetVoice = status;
            void IVoiceGateHost.ShowVoicePhrase(string? phrase) => inner.LastPhraseShown = phrase;
            VoiceController IVoiceGateHost.Voice => inner.VoiceInstance;
            public void SendVoiceCommand(VoiceCommand command) => inner.SendVoiceCommand(command);
        }
    }
}
