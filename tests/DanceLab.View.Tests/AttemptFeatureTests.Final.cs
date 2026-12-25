// Группа «Final» файла AttemptFeatureTests.cs (разборка T111f8u21):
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
        /// <summary>Факт 12: итог без оценки в отладке (S28) — отладочная карточка получила титул
        /// «Трек закончен», «без оценки» (размер 40) и видима; игровой слой получил ShowFinal.</summary>
        [Fact]
        public void ShowFinalOverlay_NoScore_DebugRecordsCard()
        {
            Run((feature, view, host) =>
            {
                feature.ShowFinalOverlay();
                Assert.False(feature.FinalShown); // признак итога выводится из шага: вид показал тело, шаг ставит окно после ShowFinalOverlay (B7c, C1c-1)
                flow.Step = PlaySteps.Final; // окно ставит шаг итога проверкой IGameChecks.StagePlay
                Assert.True(feature.FinalShown);
                Assert.Contains("SetFinalLayout False", view.Calls); // вариант вдвоём не показывать (T107d)
                Assert.Contains("SetFinalCard Трек закончен без оценки Сенсор не видел танцора, итог не накоплен. | «Старт» или Space: попытка заново. 40", view.Calls);
                Assert.Contains("SetFinalCardVisible True", view.Calls); // отладка: карточка видна
                Assert.Contains("ShowFinal Трек закончен без оценки Сенсор не видел танцора, итог не накоплен. | «Старт» или Space: попытка заново.", view.Calls);
            });
        }
        /// <summary>Факт 19: поверхность карточки записи (T111f5b3-2) — «К трекам» с финала зовёт
        /// Card.BackToLibrary на прежнем месте: после прятанья финальной карточки.</summary>
        [Fact]
        public void FinalToTracks_CallsCardBackToLibrary()
        {
            Run((feature, view, host) =>
            {
                feature.ShowFinalOverlay();
                view.Calls.Clear();
                feature.FinalToTracks();
                Assert.Contains("SetFinalCardVisible False", view.Calls); // HideFinalOverlay на прежнем месте (T20)
                Assert.Equal(new[] { "BackToLibrary" }, card.Calls); // «К трекам» — поверхность карточки (S66, T70)
            });
        }

        /// <summary>Факт 20: поверхность носителей (T111f5b3-2) — конец показа зовёт
        /// Media.EndPreview на прежнем месте (ветка показа конца носителя, S106).</summary>
        [Fact]
        public void FinishPlayback_InPreview_CallsMediaEndPreview()
        {
            Run((feature, view, host) =>
            {
                flow.Step = PlaySteps.Preview; // признак показа выводится из шага (C1c-1)
                host.ClockSecondsValue = 12.5;
                feature.FinishPlayback();
                Assert.Equal(new[] { "EndPreview True 12.5" }, media.Calls); // конец показа (S106, T109o2)
            });
        }
    }
}
