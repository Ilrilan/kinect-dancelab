// Группа «StartGate» файла AttemptFeatureTests.cs (разборка T111f8u21):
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
        /// <summary>Пустой канонический кадр для подставных проверок ожидания позы (24 числа —
        /// по три на восемь костей, восемь пометок валидности).</summary>
        private static CanonicalFrame EmptyFrame() => new CanonicalFrame(0.0, new double[24], new bool[8], 0, 0, 0, 0, 0, 0, 0);
        /// <summary>Факт 3: ожидание начальной позы включается при суррогате сессии (S104, T109zg)
        /// и не включается без сессии и суррогатов.</summary>
        [Fact]
        public void StartGateWanted_SessionSurrogate()
        {
            Run((feature, _, host) =>
            {
                Assert.False(feature.StartGateWanted());
                host.StartGateSessionDemo = true;
                Assert.True(feature.StartGateWanted());
                host.StartGateSessionDemo = false;
                host.StartGateDemoFrame = EmptyFrame();
                Assert.True(feature.StartGateWanted());
            });
        }
        // Факт 5 (игрока нет в кадре в ожидании начальной позы (S105) — место сброшено,
        // подсказка «Войдите в кадр целиком») с T111f8h проверяется на наблюдателе
        // StartGateWatcher в StartGateWatcherTests: StartGatePlayerReady ушла из фичи.
    }
}
