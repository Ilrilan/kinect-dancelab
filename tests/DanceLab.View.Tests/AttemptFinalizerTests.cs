// T111f8sl10: итог попытки и конец носителя (AttemptFinalizer) без окна: тип строится с
// SplitOwner (IPlaybackOwner) и настоящими MediaElement без источника в STA-потоке; журнал
// передан как null! (заглушка, как в AttemptPlaybackTests.Helpers), обновление кнопки — счётчик.
// Признак показа — шаг автомата до действия (C1c-1): тест ставит шаг двойнику потока.

using System;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Итог попытки и конец носителя (T111f8sl10): AttemptFinish, FinishPlayback,
    /// PreviewEndByCarrier и ядро ShowFinalCore через владельца, без окна.</summary>
    public sealed class AttemptFinalizerTests
    {
        private static void Run(Action<AttemptFinalizer, StubAttemptView, SplitOwner, PlayState, CarrierState, StubAttemptFlow, SplitCalls> body)
        {
            StaRunner.Run(() =>
            {
                var view = new StubAttemptView();
                var state = new PlayState();
                var owner = new SplitOwner();
                var flow = new StubAttemptFlow();
                var carrier = new CarrierState();
                var flags = new AttemptFlags(flow, carrier);
                var media = new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Manual }; // носителем управляет тело
                var media2 = new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Manual };
                var speedMedia = new MediaElement { LoadedBehavior = MediaState.Manual, UnloadedBehavior = MediaState.Manual };
                var calls = new SplitCalls();
                var finalizer = new AttemptFinalizer(null, media, media2, speedMedia, carrier, state, flags, owner, history: () => owner, updatePlayButton: () => calls.UpdateButton++); // историю пишет владелец (IHistoryActions, T112s-b11)
                body(finalizer, view, owner, state, carrier, flow, calls);
            });
        }

        /// <summary>Факт: действие AttemptFinish — итог через владельца: длительность, история,
        /// закрытые экраны, итоговый оверлей, носитель стоит, кнопка синхронна; шага нет.</summary>
        [Fact]
        public void AttemptFinish_WritesFinalViaOwner()
        {
            Run((finalizer, view, owner, state, carrier, flow, calls) =>
            {
                owner.MediaOk = true;
                owner.Seconds = 7.25;
                finalizer.AttemptFinish();
                Assert.Equal(7.25, state.FinalDurationSec); // длительность трека на конец (T20)
                Assert.Equal((true, 7.25), owner.AppendAttemptsArgs);
                Assert.True(carrier.Halted); // носитель стоит (C1c-2)
                Assert.Contains("ClosePauseCameraScreensCore", owner.Calls);
                Assert.Contains("ShowFinalOverlayByMode", owner.Calls);
                Assert.Equal(1, calls.UpdateButton); // кнопка синхронна
            });
        }

        /// <summary>Факт: FinishPlayback в показе — только конец показа через владельца,
        /// без итога и без кнопки; причину ставит сам вход (C1b).</summary>
        [Fact]
        public void FinishPlayback_InPreview_EndsPreviewOnly()
        {
            Run((finalizer, view, owner, state, carrier, flow, calls) =>
            {
                flow.Step = PlaySteps.Preview; // признак показа выводится из шага (C1c-1)
                owner.Seconds = 12.5;
                finalizer.FinishPlayback();
                Assert.Equal((true, 12.5), owner.EndPreviewArgs);
                Assert.Null(owner.AppendAttemptsArgs); // итог не пишется
                Assert.Equal(0, calls.UpdateButton); // ветка показа кнопку не трогает
            });
        }

        /// <summary>Факт: FinishPlayback вне показа — тело итога и кнопка; носитель стоит.</summary>
        [Fact]
        public void FinishPlayback_OutsidePreview_WritesFinal()
        {
            Run((finalizer, view, owner, state, carrier, flow, calls) =>
            {
                owner.MediaOk = true;
                owner.Seconds = 7.25;
                finalizer.FinishPlayback();
                Assert.Equal(7.25, state.FinalDurationSec);
                Assert.Equal((true, 7.25), owner.AppendAttemptsArgs);
                Assert.Contains("ShowFinalOverlayByMode", owner.Calls);
                Assert.True(carrier.Halted);
                Assert.Equal(1, calls.UpdateButton);
            });
        }

        /// <summary>Факт: конец носителя в показе — владельцу пришёл EndPreview с done = true,
        /// итог не пишется; шага нет (PreviewEndByCarrier).</summary>
        [Fact]
        public void PreviewEndByCarrier_CallsOwnerEndPreviewDone()
        {
            Run((finalizer, view, owner, state, carrier, flow, calls) =>
            {
                owner.Seconds = 3.5;
                finalizer.PreviewEndByCarrier();
                Assert.Equal((true, 3.5), owner.EndPreviewArgs); // конец показа с итогом «просмотрен» (S106)
                Assert.Null(owner.AppendAttemptsArgs); // итог не пишется
                Assert.Equal(0, calls.UpdateButton);
            });
        }
    }
}
