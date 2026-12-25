// Группа «Countdown» файла AttemptFeatureTests.cs (разборка T111f8u21):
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
        /// <summary>Факт 6: конец отсчёта «Приготовиться» действием PrepareEnd (S102): отсчёт и
        /// плашка уходят, продолжение с места (носителя нет: пуск всё равно снимает паузу носителя,
        /// звук не идёт, счётчики и кнопка обновлены); отметку «Приготовиться» снимает шаг: строка
        /// ведёт автомат в Playing до действия (C1c-1).</summary>
        [Fact]
        public void PrepareEnd_AfterPrepareCountdown_ClearsState()
        {
            Run((feature, view, host) =>
            {
                flow.Step = PlaySteps.Prepare; // шёл отсчёт «Приготовиться»: шаг даёт признак
                Assert.True(feature.ResumeCountdown);
                flow.Step = PlaySteps.Playing; // строка PrepareEnd ведёт в Playing до действия: отметку снимает шаг
                host.CarrierStateValue.Halted = true;
                feature.CountdownRemaining = 1;
                host.MediaValue.LoadedBehavior = MediaState.Manual; // носителем управляет действие (S102)
                feature.PrepareEnd();
                Assert.False(feature.ResumeCountdown);
                Assert.Equal(0, feature.CountdownRemaining);
                Assert.False(feature.Paused); // носителя нет: пуск всё равно снимает паузу носителя (ResumeCarrier)
                Assert.Contains("ShowCountdown null", view.Calls);
                Assert.Contains("ShowPrepare null", view.Calls);
            });
        }

        /// <summary>Факт 7: конец отсчёта попытки действием CountdownEnd (S14): рестарт с нуля
        /// без носителя — финал спрятан, счёт сброшен, пауза снята, кнопка «Плей»; отметки отката
        /// нет: строка ведёт автомат в Playing до действия (C1c-1).</summary>
        [Fact]
        public void CountdownEnd_AttemptRestart_ResetsAndPlays()
        {
            Run((feature, view, host) =>
            {
                flow.Step = PlaySteps.Final; // финал показан: шаг итога окно ставит после ShowFinalOverlay (B7c)
                feature.ShowFinalOverlay(); // рестарт его прячет (T20)
                host.CarrierStateValue.Halted = false;
                feature.CountdownRemaining = 1;
                view.Calls.Clear();
                flow.Step = PlaySteps.Playing; // строка CountdownEnd ведёт в Playing до действия: признак итога снят
                feature.CountdownEnd();
                Assert.False(feature.FinalShown);
                Assert.False(feature.Paused);
                Assert.True(double.IsNaN(host.SoloBodyValue.LastScoredT));
                Assert.Equal(0, host.SoloBodyValue.CoverageCount);
                Assert.Contains("SetFinalCardVisible False", view.Calls); // HideFinalOverlay: карточка скрыта
                Assert.Contains("ShowFinal null null null", view.Calls);
                Assert.Contains("AppendAttemptsForAll False", history.Calls); // прерванная попытка в историю (trial-history, поверхность истории T111f5b3-2)
                Assert.Contains("SetPlaying True", view.Calls);
                Assert.Contains("SetPaused False", view.Calls);
                Assert.Contains("SetPlayButton False", view.Calls); // трек идёт: кнопка «⏸ Пауза»
                Assert.Contains("SetStopPoseHold False 0", view.Calls); // ResetStopPoseTrackers на рестарте
            });
        }
        /// <summary>Факт 10: полный отсчёт заново действием RestartCountdown (S14, T109m5) —
        /// длительность берётся из «Отсчёта» окна (индекс 1 — 4 с), вид получил число секунд, оверлей отладки виден вне игры.</summary>
        [Fact]
        public void RestartCountdown_RecordsCountdownAndOverlay()
        {
            Run((feature, view, host) =>
            {
                host.CountdownIndexValue = 1;
                feature.RestartCountdown();
                Assert.Equal(4, feature.CountdownRemaining);
                Assert.Contains("SetCountdown 4", view.Calls);
                Assert.Contains("SetCountdownOverlay True", view.Calls); // отладка: оверлей виден
                Assert.Contains("ShowCountdown 4", view.Calls); // игровой слой
            });
        }
    }
}
