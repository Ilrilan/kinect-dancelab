// T111f8sr18: тесты автоухода линзы проверки сцены (SceneCheckRunner): итог выше
// допуска читается раньше «экрана сцены нет», автоуход итога подаёт событие Elapsed
// раньше сброса срока. Раковина StepReadingFlow и оба факта перенесены слово в слово
// из SceneCheckRunnerTests.cs (T111f8sr18); заглушки первого факта собираются в самом
// факте, помощник MakeRunner остался в исходном классе.

using System.Collections.Generic;
using DanceLab.Core.Flow;
using DanceLab.Core.Scene;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Тесты автоухода SceneCheckRunner (T111f8sr18, перенесено из
    /// SceneCheckRunnerTests): при Failed и отсутствии экрана сцены линза даёт
    /// Failed, событие Elapsed подаётся раньше сброса срока.</summary>
    public class SceneCheckRunnerAutoExitTests
    {
        /// <summary>Факт: итог выше допуска читается раньше «экрана сцены нет» (T111f4n):
        /// при Failed и отсутствии экрана сцены линза даёт Failed, а не NoScreen.</summary>
        [Fact]
        public void Step_Failed_WithoutSceneScreen_ReturnsFailed()
        {
            StaRunner.Run(() =>
            {
                var host = new StubSceneCheckHost();
                var view = new StubSceneCheckView();
                var state = new SceneCheckState();
                var flow = new RecordingPreGameFlow();
                var runner = new SceneCheckRunner(host, view, state, new SceneSetupShowAccept(1.0, 3.0), flow, null);
                host.SceneValue = SceneSettings.Empty; // экрана сцены нет
                state.sceneCheckFailed = true;
                Assert.Equal("Failed", runner.Step());
            });
        }

        /// <summary>Факт: автоуход итога подаёт событие первым, сброс срока вторым (T111f4n):
        /// в момент подачи Elapsed линза ещё читает шаг Done, после тика срок сброшен.</summary>
        [Fact]
        public void StepSceneCheck_DoneDeadline_EmitsElapsedBeforeReset()
        {
            StaRunner.Run(() =>
            {
                var host = new StubSceneCheckHost();
                var view = new StubSceneCheckView();
                var state = new SceneCheckState();
                var flow = new StepReadingFlow();
                var runner = new SceneCheckRunner(host, view, state, new SceneSetupShowAccept(1.0, 3.0), flow, null);
                flow.Runner = runner; // ссылка на runner ставится после его создания
                state.sceneCheckDoneUntil = 0.5;
                view.CurrentScreenValue = PreGameScreen.SceneCheck;
                host.SceneValue = SceneSettings.Empty; // экрана сцены нет: сброшенный срок линза читала бы как NoScreen
                runner.StepSceneCheck(0.6);
                var elapsed = Assert.Single(flow.Events);
                Assert.Equal(CommandKind.Elapsed, elapsed.Kind);
                Assert.Equal(new[] { "Done" }, flow.StepsAtEmit);
                Assert.Equal(-1.0, state.sceneCheckDoneUntil, 9);
            });
        }

        /// <summary>Раковина событий, которая в момент подачи читает шаг линзы (T111f4n):
        /// как RecordingPreGameFlow, но с ссылкой на runner, ставится после его создания.</summary>
        private sealed class StepReadingFlow : IPreGameFlow
        {
            internal SceneCheckRunner? Runner; // ставится после создания runner

            /// <summary>Записанные события в порядке подачи: пары (вид, цель).</summary>
            internal List<(CommandKind Kind, string? TargetId)> Events { get; } = new();

            /// <summary>Шаг линзы, прочитанный в момент каждой подачи.</summary>
            internal List<string> StepsAtEmit { get; } = new();

            public void Emit(CommandKind kind, string? targetId)
            {
                Events.Add((kind, targetId));
                StepsAtEmit.Add(Runner?.Step() ?? string.Empty);
            }
        }
    }
}
