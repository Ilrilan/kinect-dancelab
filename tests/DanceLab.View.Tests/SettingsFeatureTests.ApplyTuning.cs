using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Canonical;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Core.Settings;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class SettingsFeatureTests
    {

        /// <summary>Применение настройки с другим удержанием (specs/player/trial-settings.md, S3,
        /// T110ae2): трекеры ритуала и вдвоём пересоздаются с новым удержанием, лидер ритуала
        /// пересоздаётся всегда, включатели раздаются, настройка пишется в файл.</summary>
        [Fact]
        public void ApplyTuning_ChangedHold_RebuildsRitualTrackersAndSaves()
        {
            var oldRitual = host.RitualValue;
            var oldLeader = host.RitualLeaderValue;
            var next = new TuningSettings(3.5, nod: true, shake: true, sideArm: true, foot: true, cursorHold: true, voice: false);

            feature.ApplyTuning(next);

            Assert.Same(next, host.TuningValue);
            Assert.NotSame(oldRitual, host.RitualValue);
            Assert.Equal(3.5, host.RitualValue.HoldSec);
            Assert.NotSame(oldRitual, host.DuoRitualValue[0]);
            Assert.NotSame(oldRitual, host.DuoRitualValue[1]);
            Assert.Equal(3.5, host.DuoRitualValue[0].HoldSec);
            Assert.Equal(3.5, host.DuoRitualValue[1].HoldSec);
            Assert.NotSame(oldLeader, host.RitualLeaderValue);
            Assert.Equal(3.5, gestures.HoldSec);
            Assert.False(voice.VoiceAllowed);
            Assert.False(inputOptions.Microphone);
            Assert.Equal(3.5, sceneSetupAccept.NeedHoldSec);
            Assert.Equal(3.5, sceneCheckAccept.NeedHoldSec);
            Assert.Equal(3.5, stopPoseParams.HoldSec);
            Assert.Equal(3.5, edgePager.HoldSec);
            Assert.Same(next, Assert.Single(view.SetTuningCalls));
            Assert.Equal(new[] { "Держите " + TuningSettings.HoldWords(3.5) }, view.SetTutorialHoldTextCalls);
            var mask = Assert.Single(view.SetConfirmMethodsCalls); // в маске нет голоса — поле есть только у настройки
            Assert.True(mask.Nod);
            Assert.True(mask.Shake);
            Assert.True(mask.SideArm);
            Assert.True(mask.Foot);
            Assert.True(mask.CursorHold);
            Assert.Equal(3.5, TuningStore.Load(host.TuningPathValue).HoldSec);
        }

        /// <summary>Применение настройки с тем же удержанием (S3): трекеры ритуала не
        /// пересоздаются (накопленные секунды приёмников показа сохраняются), лидер ритуала
        /// пересоздаётся всегда.</summary>
        [Fact]
        public void ApplyTuning_SameHold_KeepsRitualTrackersAndRefreshesLeader()
        {
            var oldRitual = host.RitualValue;
            var oldDuo0 = host.DuoRitualValue[0];
            var oldLeader = host.RitualLeaderValue;

            feature.ApplyTuning(host.TuningValue);

            Assert.Same(oldRitual, host.RitualValue);
            Assert.Same(oldDuo0, host.DuoRitualValue[0]);
            Assert.NotSame(oldLeader, host.RitualLeaderValue);
            Assert.Same(host.TuningValue, Assert.Single(view.SetTuningCalls));
        }

        /// <summary>Неудача записи настройки (S3, как SaveAppearance): сообщение в строке
        /// состояния, игра не ломается; на игровом экране — короткое сообщение, в отладке —
        /// с путём файла. Путь, у которого место каталога занято файлом, — IOException,
        /// которую окно ловит (путь с недопустимыми знаками падает на GetFullPath раньше,
        /// и это сегодняшний код, фича его сохраняет).</summary>
        [Fact]
        public void ApplyTuning_SaveFailure_ReportsStatusForBothUiModes()
        {
            var next = host.TuningValue.WithHoldSec(3.0);
            var blocker = Path.Combine(root, "blocker");
            File.WriteAllText(blocker, "файл вместо каталога"); // каталог создать нельзя: имя занято файлом
            host.TuningPathValue = Path.Combine(blocker, "tuning.json");
            host.UiModeValue = UiMode.Game;

            feature.ApplyTuning(next);

            Assert.Equal(new[] { "Настройку удержания сохранить не удалось." }, card.StatusCalls);
            Assert.Same(next, host.TuningValue); // настройка применена, несмотря на неудачу записи

            host.UiModeValue = UiMode.Debug;
            feature.ApplyTuning(host.TuningValue.WithHoldSec(3.5));

            var second = Assert.Single(card.StatusCalls.Skip(1));
            Assert.StartsWith("Настройку удержания сохранить не удалось: ", second);
            Assert.Contains("blocker", second);
        }
    }
}
