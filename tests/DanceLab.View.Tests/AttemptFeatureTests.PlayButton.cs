// Группа «PlayButton» файла AttemptFeatureTests.cs (разборка T111f8u21):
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
        /// <summary>Факт 11: кнопка «Плей/Пауза» синхронна состоянию (S102) — на паузе вид получил
        /// подпись «▶ Плей» (SetPlayButton True) и признаки остановленного трека.</summary>
        [Fact]
        public void UpdatePlayButton_RecordsButtonAndChrome()
        {
            Run((feature, view, host) =>
            {
                host.CarrierStateValue.Halted = true;
                feature.UpdatePlayButton();
                Assert.Equal(new[] { "SetPlayButton True", "SetPlaying False", "SetPaused True" }, view.Calls);
            });
        }
    }
}
