// Тесты сущности AttemptStageOps (T111f8af5): входы попытки фичи хода танца — постановка
// состояния хода StagePlay, попытка по программе StartAttempt, продолжение с конца файла
// RestartFromEnd, пауза по позе остановки PauseByStopPose. Хост — локальная заглушка
// IAttemptOpsHost, канал событий — StubAttemptFlow, соседние сущности — настоящие (без окна),
// вид — StubAttemptView; носители — настоящие MediaElement без источника. Факты — в STA,
// кроме теста полноты шагов: он без Run и без STA (T112s-c1).
using System;
using System.Collections.Generic;
using System.Windows.Controls;
using System.Windows.Threading;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Записывающая заглушка держателя поверхностей для входов попытки (T111f8af5):
    /// ровно члены IAttemptOpsHost; вызовы собирает списком.</summary>
    internal sealed class StubStageOpsHost : IAttemptOpsHost
    {
        public List<string> Calls { get; } = new List<string>();
        public Stage StageValue { get; set; } = Stage.PreGame;
        public bool StartGateWantedValue { get; set; }

        public Stage Stage => StageValue;
        public bool StartGateWanted() { Calls.Add("StartGateWanted"); return StartGateWantedValue; }
        public void StartHeld() => Calls.Add("StartHeld");
        public void Start() => Calls.Add("Start");
    }

    public class AttemptStageOpsTests
    {
        /// <summary>Сущность создаётся и вызывается в одном STA-потоке (владение WPF: носители и
        /// таймер, как в AttemptPlaybackTests); соседи — настоящие AttemptPlayback, AttemptRestart
        /// и AttemptStopPoseOps, данные попытки и носителя — в держателях теста.</summary>
        private static void Run(Action<AttemptStageOps, StubStageOpsHost, StubAttemptFlow, PlayState, CarrierState,
            SplitOwner, RecordingRestartOwner, StubStopPoseOpsHost> body, bool playStage = false)
        {
            StaRunner.Run(() =>
            {
                var host = new StubStageOpsHost { StageValue = playStage ? Stage.Play : Stage.PreGame };
                var flow = new StubAttemptFlow();
                var state = new PlayState();
                var carrier = new CarrierState(); // данные носителя «стоит или идёт» (C1c-2)
                var flags = new AttemptFlags(flow, carrier);
                var view = new StubAttemptView();
                var media = new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Manual };
                var media2 = new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Manual };
                var speedMedia = new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Manual };
                var splitOwner = new SplitOwner(); // владелец AttemptPlayback (IPlaybackOwner)
                var restartOwner = new RecordingRestartOwner(); // владелец AttemptRestart (IRestartOwner)
                var playback = new AttemptPlayback(view, state, flags, carrier, media, media2, speedMedia, new DispatcherTimer(), null, splitOwner, () => splitOwner); // историю пишет владелец (T112s-b11)
                var restart = new AttemptRestart(view, state, flags, carrier, media, media2, speedMedia, new DispatcherTimer(), null, restartOwner, () => restartOwner, () => restartOwner); // историю и карточку держит владелец (T112s-b11)
                var stopHost = new StubStopPoseOpsHost(); // хост сущности позы остановки (T111f8af1)
                var trackers = new[] { new StopPoseTracker(stopHost.ParamsValue), new StopPoseTracker(stopHost.ParamsValue) };
                var stopOps = new AttemptStopPoseOps(trackers, stopHost.ParamsValue, stopHost, view);
                body(new AttemptStageOps(host, flow, state, carrier, playback, restart, stopOps),
                    host, flow, state, carrier, splitOwner, restartOwner, stopHost);
            });
        }

        /// <summary>Шаги паузы ставят носитель «стоит», Playing — «идёт»; вне ступени Play
        /// остаток отсчёта не ставится (StagePlay, T111f3c1b).</summary>
        [Fact]
        public void StagePlay_PauseStepHaltsCarrier_PlayingMoves()
        {
            Run((ops, _, _, state, carrier, _, _, _) =>
            {
                ops.StagePlay(PlaySteps.PauseMenu);
                Assert.True(carrier.Halted);
                ops.StagePlay(PlaySteps.Playing);
                Assert.False(carrier.Halted);
                ops.StagePlay(PlaySteps.Countdown); // ступень PreGame: данных попытки нет
                Assert.True(carrier.Halted);
                Assert.Equal(0, state.CountdownRemaining);
            });
        }

        /// <summary>Отсчёт на ступени Play ставит остаток 3; попытка при включённом ожидании
        /// начальной позы идёт действием StartHeld с программным переходом до тела (B7a).</summary>
        [Fact]
        public void StagePlay_CountdownOnPlaySetsRemaining_StartAttemptGateWaitsStartPose()
        {
            Run((ops, _, _, state, _, _, _, _) =>
            {
                ops.StagePlay(PlaySteps.Countdown);
                Assert.Equal(3, state.CountdownRemaining);
            }, playStage: true);

            Run((ops, host, flow, _, _, _, _, _) =>
            {
                host.StartGateWantedValue = true;
                ops.StartAttempt();
                Assert.Equal((PlaySteps.WaitStartPose, "попытка: ожидание начальной позы"), flow.ProgramNotes[0]);
                Assert.Contains("StartHeld", host.Calls);
                Assert.DoesNotContain("Start", host.Calls);
            });
        }

        /// <summary>Без ожидания позы попытка идёт отсчётом: программный переход в Countdown
        /// и действие Start (B2).</summary>
        [Fact]
        public void StartAttempt_NoGate_NotesCountdown_Starts()
        {
            Run((ops, host, flow, _, _, _, _, _) =>
            {
                ops.StartAttempt();
                Assert.Equal((PlaySteps.Countdown, "попытка: старт"), flow.ProgramNotes[0]);
                Assert.Contains("Start", host.Calls);
                Assert.DoesNotContain("StartHeld", host.Calls);
            });
        }

        /// <summary>Продолжение с конца файла: подготовка продолжения (экраны ракурсов закрыты,
        /// носитель снят с «стоит» рестартом) и пуск с нуля с прежним шагом строки в диаге (C1c-2).</summary>
        [Fact]
        public void RestartFromEnd_ClosesScreens_RestartsWithStepInDiag()
        {
            Run((ops, _, _, _, carrier, splitOwner, restartOwner, _) =>
            {
                restartOwner.Regress = "t"; // диаг рестарта пишется только в прогоне проверки (T106h)
                carrier.Halted = true;
                ops.RestartFromEnd("Retry");
                Assert.Contains("ClosePauseCameraScreensCore", splitOwner.Calls); // ResumePrep (T109le)
                Assert.False(carrier.Halted); // исход Playing: носитель идёт (C1c-2)
                Assert.Contains(restartOwner.RestartDiagLines, line => line.Contains("step=Retry"));
            });
        }

        /// <summary>Пауза по позе остановки: отметка отката из часов трека (трекер без позы —
        /// часы окна), диагностика и пауза идут через хост сущности позы (T111f8af1).</summary>
        [Fact]
        public void PauseByStopPose_SetsRollbackClock_PausesByHost()
        {
            Run((ops, _, _, _, _, _, _, stopHost) =>
            {
                ops.PauseByStopPose(0);
                Assert.Equal(12.0, stopHost.StopPoseStartClockValue);
                Assert.Contains("RestartDiag поза-остановки", stopHost.Calls);
                Assert.Contains("PauseFromStopPose", stopHost.Calls);
            });
        }

        /// <summary>Полнота шагов хода (критик O, T112s-c1, ревью T112s-c1): договор с двух
        /// сторон — StagePlay не попадает в default ни на одном шаге водителя, а имена без
        /// постановки водителем бросают ArgumentException. Перечень имён механический —
        /// PlaySteps.All. Исключённые имена договорные: Prepare ставит автомат (строки
        /// ResumeWithRollback и CountdownTickStep, PlayerFlow.Play.cs:142 и :152), имена с
        /// суффиксом .Stop ставят только их владельцы (S102) — case Prepare в StagePlay не
        /// нужен (решение ведущего): если его добавят, тест покраснеет и решение будет
        /// осознанным. Порог 9 ловит и молчаливое сжатие All. Соседи не строятся: конструктор
        /// только запоминает (T111f8af5), StagePlay читает carrier, stage и данные попытки;
        /// MediaElement не создаётся — тест без STA, в сбойной среде (WPF-объекты в новом
        /// процессе падают, T112s-c1) выполняется всегда.</summary>
        [Fact]
        public void StagePlay_EveryDriverStep_NoDefault()
        {
            var names = new List<string>();
            var nonDriverNames = new List<string>();
            foreach (var name in PlaySteps.All)
            {
                if (PlaySteps.HasStopSuffix(name) || name == PlaySteps.Prepare)
                {
                    nonDriverNames.Add(name);
                }
                else
                {
                    names.Add(name);
                }
            }

            Assert.Equal(9, names.Count);
            Assert.Equal(5, nonDriverNames.Count);
            var ops = new AttemptStageOps(new StubStageOpsHost(), new StubAttemptFlow(),
                new PlayState(), new CarrierState(), null!, null!, null!);
            foreach (var name in names)
            {
                ops.StagePlay(name); // ArgumentException = убранный case вернул шаг в default
            }

            foreach (var name in nonDriverNames)
            {
                Assert.Throws<ArgumentException>(() => ops.StagePlay(name));
            }
        }
    }
}
