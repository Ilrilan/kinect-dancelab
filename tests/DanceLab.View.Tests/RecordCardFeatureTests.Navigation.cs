// Группа «Navigation» файла RecordCardFeatureTests.cs (разборка T111f8u21):
// сценарий исходного файла — см. шапку RecordCardFeatureTests.Helpers.cs.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using System.Windows.Controls;
using DanceLab.Core.Canonical;
using DanceLab.Core.Profiles;
using DanceLab.Core.Flow;
using DanceLab.View;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class RecordCardFeatureTests
    {
        [Fact]
        public void BackToLibrary_ResetsPlaybackState_AndRoutesToMenu()
        {
            var (viewLog, hostLog, gameLog, fallbackLog, attemptLog, historyLog, loginLog) = InSta((feature, view, game, host, attempt, media, history, views, login) =>
            {
                host.MediaOkValue = true; // носитель открыт: «К трекам» ставит его на паузу командой хода
                feature.BackToLibrary();
                return (view.Log.ToArray(), host.Log.ToArray(), game.Log.ToArray(), host.Fallback.Log.ToArray(), attempt.Log.ToArray(), history.Log.ToArray(), login.Log.ToArray());
            });
            // неоконченная попытка пишется в историю (trial-history, раздел 2) с часами носителя —
            // запись истории предшествует команде хода (T111f3-lite): общий журнал заглушек
            Assert.Contains("AppendAttemptsForAll False 7.5", historyLog); // история — поверхность истории (T111f5b3-2)
            Assert.True(Array.IndexOf(hostLog, "history:AppendAttemptsForAll False 7.5") < Array.IndexOf(hostLog, "attempt:LeaveToPreGame"));
            // команда хода на прежнем месте (T111f3-lite): ожидание позы, показ, меню и отсчёт закрыты
            Assert.Contains("LeaveToPreGame", attemptLog);
            Assert.Contains("Hold", attemptLog); // рядом с media.Pause()
            Assert.Contains("HideAllOverlays", gameLog);
            Assert.Contains("UpdatePlayButton", attemptLog); // кнопка — поверхность хода танца
            Assert.Contains("Show Menu", viewLog); // «К трекам» — главное меню (S140, T109lb)
            Assert.Contains("ShowPreGame True", loginLog); // показ — поверхность входа (T111f5b3-2)
            Assert.Empty(fallbackLog); // часы резервные «К трекам» не трогает (Restart лишь в LoadRecord)
        }

        [Fact]
        public void OnSpeedChanged_DefaultSliderValue_AppliesSpeedEverywhere()
        {
            var (viewLog, gameLog, fallbackLog, speedText, attemptLog, mediaLog) = InSta((feature, view, game, host, attempt, media, history, views, login) =>
            {
                feature.OnSpeedChanged();
                return (view.Log.ToArray(), game.Log.ToArray(), host.Fallback.Log.ToArray(), host.SpeedValueBlock.Text, attempt.Log.ToArray(), media.Log.ToArray());
            });
            Assert.Equal("x1.0", speedText);
            Assert.Contains("SetSpeed 1.0", gameLog); // игровой экран
            Assert.Contains("SetSpeed 1.0", viewLog); // ряд «Скорость» карточки (S92, T93)
            Assert.Contains("SetRate 1.0", fallbackLog); // коэффициент резервных часов (S17)
            Assert.Contains("RecomputeStopPoseIntervals", attemptLog); // порог интервалов позы (S102, поверхность хода танца)
            Assert.Contains("ApplySpeedSound", mediaLog); // подготовленный звук (T106b, поверхность носителей)
        }
    }
}
