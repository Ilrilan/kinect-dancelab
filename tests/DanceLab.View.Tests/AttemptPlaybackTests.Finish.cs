using System;
using System.Collections.Generic;
using System.Windows.Controls;
using System.Windows.Threading;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class AttemptPlaybackTests
    {

        /// <summary>Факт 7: FinishPlayback в показе — только конец показа через владельца, без итога и без шага.</summary>
        [Fact]
        public void FinishPlayback_InPreview_EndsPreviewOnly() => Run((playback, view, owner, state, carrier, flow, flags) =>
        {
            flow.Step = PlaySteps.Preview; // признак показа выводится из шага (C1c-1)
            owner.Seconds = 12.5;
            playback.FinishPlayback();
            Assert.Equal((true, 12.5), owner.EndPreviewArgs); // часы владельца
            Assert.Null(owner.AppendAttemptsArgs); // итог не пишется
            Assert.Empty(view.Calls);
        });

        /// <summary>Факт 8: FinishPlayback на паузе — длительность и история через владельца, шага нет (B7d),
        /// экраны закрываются через владельца; носитель уже стоит: остановка безусловна, повторная безопасна (C1c-2).</summary>
        [Fact]
        public void FinishPlayback_OnPause_WritesFinalViaOwner() => Run((playback, view, owner, state, carrier, flow, flags) =>
        {
            carrier.Halted = true;
            owner.MediaOk = true;
            owner.Seconds = 7.25;
            playback.FinishPlayback();
            Assert.Equal(7.25, state.FinalDurationSec);
            Assert.Equal((true, 7.25), owner.AppendAttemptsArgs); // те же часы владельца
            Assert.Contains("ClosePauseCameraScreensCore", owner.Calls);
            Assert.Contains("ShowFinalOverlayByMode", owner.Calls);
            Assert.Equal(new[] { "SetPlayButton True", "SetPlaying False", "SetPaused True" }, view.Calls);
        });

        /// <summary>Факт (B4): действие AttemptFinish — те же вызовы владельца, что у факта 8,
        /// но шага нет: его пишет автомат по строке (Final).</summary>
        [Fact]
        public void AttemptFinish_SameCallsAsFinishPlayback_WritesNoStep() => Run((playback, view, owner, state, carrier, flow, flags) =>
        {
            carrier.Halted = true;
            owner.MediaOk = true;
            owner.Seconds = 7.25;
            playback.AttemptFinish();
            Assert.Equal(7.25, state.FinalDurationSec);
            Assert.Equal((true, 7.25), owner.AppendAttemptsArgs); // те же часы владельца
            Assert.Contains("ClosePauseCameraScreensCore", owner.Calls);
            Assert.Contains("ShowFinalOverlayByMode", owner.Calls);
            Assert.Equal(new[] { "SetPlayButton True", "SetPlaying False", "SetPaused True" }, view.Calls);
        });

        /// <summary>Факт (B4): конец носителя в показе — владельцу пришёл EndPreview с done = true,
        /// итог не пишется, шага нет: его пишет автомат (PreviewEndByCarrier).</summary>
        [Fact]
        public void PreviewEndByCarrier_CallsOwnerEndPreviewDone_WritesNoStep() => Run((playback, view, owner, state, carrier, flow, flags) =>
        {
            flow.Step = PlaySteps.Preview; // признак показа выводится из шага (C1c-1)
            owner.Seconds = 12.5;
            playback.PreviewEndByCarrier();
            Assert.Equal((true, 12.5), owner.EndPreviewArgs); // конец показа с итогом «просмотрен» (S106)
            Assert.Null(owner.AppendAttemptsArgs); // итог не пишется
            Assert.Empty(view.Calls);
        });
    }
}
