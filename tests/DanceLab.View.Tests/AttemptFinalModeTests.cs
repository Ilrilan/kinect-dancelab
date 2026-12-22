// T111f3c1a, регрессия дуэта: факт «FinishPlayback показывает итог по режиму игры»
// (trial-duel, T107d): вдвоём — итог двумя колонками (ShowFinalDuo/SetFinalDuoCard с двумя
// колонками, layout вдвоём), соло — одиночная карточка (ShowFinal/SetFinalCard, layout соло).
// Образец записи вызовов вида — факты итогов в AttemptFeatureTests (заглушка StubAttemptView,
// STA-поток); окно не создаётся. Отдельный файл: AttemptStepTests стоит на пределе размера.

using System;
using System.Windows.Controls;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Показ итоговой карточки в FinishPlayback по режиму игры (вдвоём / соло).</summary>
    public class AttemptFinalModeTests
    {
        /// <summary>Фича с заглушками и двойником потока в одном STA-потоке (владение WPF) —
        /// та же сводка, что в AttemptFeatureTests.Run; режим игры задаёт duo.</summary>
        private static void Run(bool duo, Action<AttemptFeature, StubAttemptView, StubAttemptFlow> body)
        {
            StaRunner.Run(() =>
            {
                var view = new StubAttemptView();
                var host = new StubAttemptHost();
                host.SetupWpf();
                host.DuoAttemptOnValue = duo;
                host.MediaValue.LoadedBehavior = MediaState.Manual; // носителем управляет фича (S102)
                var flow = new StubAttemptFlow { Step = "Playing" };
                var feature = new AttemptFeature(host, view, null, new RestartState(), host.CarrierStateValue, host.MediaValue, host.Media2Value,
                    host.SpeedMediaValue, host.FollowerValue, host.PlayerPickerValue,
                    host.SoloBodyValue, host.DuoPlayersValue, host.StopPoseTrackersValue, host.StopPoseParamsValue,
                    host.CountdownTimerValue, () => new StubAttemptCard(), () => new StubAttemptMedia(),
                    () => new StubAttemptHistory(), () => new StubAttemptLogin(), () => new StubAttemptViews(),
                    () => new StubAttemptScene(), flow);
                body(feature, view, flow);
            });
        }

        /// <summary>Конец носителя: вдвоём — итог двумя колонками и без соло-оверлея; соло —
        /// одиночная карточка и без колонок; в обоих случаях записан шаг Final.</summary>
        [Fact]
        public void FinishPlayback_ShowsFinal_ByGameMode()
        {
            Run(duo: true, (feature, view, flow) =>
            {
                feature.FinishPlayback();
                Assert.Contains("ShowFinalDuo 2", view.Calls); // оверлей: две колонки
                Assert.Contains(view.Calls, c => c.StartsWith("SetFinalDuoCard 2 ")); // отладочная карточка: те же две колонки
                Assert.Contains(view.Calls, c => c.StartsWith("SetFinalLayout True"));
                Assert.DoesNotContain(view.Calls, c => c.StartsWith("ShowFinal ")); // соло-оверлея нет
                Assert.Equal(new[] { "Final" }, flow.Jumps);
            });
            Run(duo: false, (feature, view, flow) =>
            {
                feature.FinishPlayback();
                Assert.Contains(view.Calls, c => c.StartsWith("ShowFinal Трек закончен")); // соло-оверлей
                Assert.Contains(view.Calls, c => c.StartsWith("SetFinalCard "));
                Assert.Contains(view.Calls, c => c.StartsWith("SetFinalLayout False"));
                Assert.DoesNotContain(view.Calls, c => c.StartsWith("ShowFinalDuo"));
                Assert.Equal(new[] { "Final" }, flow.Jumps);
            });
        }
    }
}
