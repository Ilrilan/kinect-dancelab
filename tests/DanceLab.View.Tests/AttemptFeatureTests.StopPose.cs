// Группа «StopPose» файла AttemptFeatureTests.cs (разборка T111f8u21):
// сценарий исходного файла — см. шапку AttemptFeatureTests.Helpers.cs.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Settings;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{

    public partial class AttemptFeatureTests
    {
        /// <summary>Факт 4: интервалы позы остановки без записи пусты (контракт «Замер по
        /// каталогу»); часы внутри заданного интервала распознаются как эталонные (S101).
        /// Владелец интервалов — StopPoseWatcher во фиче (T111f8c): тест читает и подставляет
        /// через приведение фичи к IAttemptActions.</summary>
        [Fact]
        public void StopPoseIntervals_EmptyWithoutTrack_InReferenceByWindow()
        {
            Run((feature, _, _) =>
            {
                feature.RecomputeStopPoseIntervals();
                var actions = (IAttemptActions)feature;
                Assert.Empty(actions.StopPoseIntervals);
                Assert.False(feature.InReferenceStopPose(1.0));

                actions.SetStopPoseIntervals(new List<(double FromSec, double ToSec)> { (0.5, 2.0) });
                Assert.True(feature.InReferenceStopPose(0.5));
                Assert.True(feature.InReferenceStopPose(2.0));
                Assert.False(feature.InReferenceStopPose(2.1));
                Assert.False(feature.InReferenceStopPose(0.4));
            });
        }
        /// <summary>Факт 8: сброс трекеров позы остановки (S107, T110p) — удержание начинается
        /// заново, индикатор скрыт.</summary>
        [Fact]
        public void ResetStopPoseTrackers_ResetsAndHidesIndicator()
        {
            Run((feature, view, host) =>
            {
                feature.ResetStopPoseTrackers();
                Assert.Equal(StopPoseState.None, host.StopPoseTrackersValue[0].State);
                Assert.Equal(StopPoseState.None, host.StopPoseTrackersValue[1].State);
                Assert.Contains("SetStopPoseHold False 0", view.Calls);
            });
        }
        /// <summary>Факт 21: поверхность носителей, позиция (T111f5b3-2) — диагностика позы
        /// остановки (действие PauseByStopPose, B3) берёт позицию носителя Media.Pos на прежнем месте.</summary>
        [Fact]
        public void PauseByStopPose_CallsMediaPosForDiag()
        {
            Run((feature, view, host) =>
            {
                host.MediaValue.LoadedBehavior = MediaState.Manual; // носителем управляет действие (S102)
                feature.PauseByStopPose(0);
                Assert.Contains("Pos", media.Calls); // RestartDiag("поза-остановки", "clock=" + Pos())
            });
        }
    }
}
