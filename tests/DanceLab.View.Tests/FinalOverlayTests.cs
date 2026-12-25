// T111f8sl15 (T111f8, specs/player/trial-architecture.md): тесты итоговой вуали —
// вынесенной сущности Features/FinalOverlay.cs. Без окна и без STA: показ итога по режиму
// игры (карточка соло, две колонки вдвоём), прятанье оверлея и «К трекам»; все операции —
// записи заглушки вида, тексты строит FinalCardTexts.

using System.Collections.Generic;
using DanceLab.Core.Canonical;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Итоговая вуаль без окна (T111f8sl15): в отладке карточка видна, в игре её
    /// рисует игровой слой, у пары — две колонки, «К трекам» прячет оверлей и зовёт библиотеку.</summary>
    public class FinalOverlayTests
    {
        private static (FinalOverlay Overlay, StubAttemptView View, StubAttemptBody Body, List<string> Backs)
            Build(UiMode uiMode, bool duo = false)
        {
            var view = new StubAttemptView();
            var body = new StubAttemptBody();
            var state = new PlayState { FinalDurationSec = 95.0 };
            var players = new[] { new StubAttemptDuoRun { Name = "Аня" }, new StubAttemptDuoRun { Name = "Оля" } };
            var backs = new List<string>();
            var overlay = new FinalOverlay(view, body, players, state, () => uiMode, () => duo, () => backs.Add("Back"));
            return (overlay, view, body, backs);
        }

        [Fact]
        public void ShowFinal_SoloDebug_WithoutScore_ShowsDebugCard()
        {
            var (overlay, view, _, _) = Build(UiMode.Debug);

            overlay.ShowFinalOverlayByMode();

            Assert.Contains("SetFinalLayout False", view.Calls);
            Assert.Contains("SetFinalCardVisible True", view.Calls);
            Assert.Contains(view.Calls, c => c.StartsWith("SetFinalCard Трек закончен"));
            Assert.Contains(view.Calls, c => c.StartsWith("ShowFinal Трек закончен"));
        }

        [Fact]
        public void ShowFinal_SoloGame_WithoutScore_KeepsDebugCardHidden()
        {
            var (overlay, view, _, _) = Build(UiMode.Game);

            overlay.ShowFinalOverlayByMode();

            Assert.Contains("SetFinalCardVisible False", view.Calls);
            Assert.Contains(view.Calls, c => c.StartsWith("ShowFinal Трек закончен Подключите сенсор"));
        }

        [Fact]
        public void ShowFinal_SoloDebug_WithScore_ShowsPassedTitle()
        {
            var (overlay, view, body, _) = Build(UiMode.Debug);
            body.LastScore = new TrialScore(0.9, 0.456, 3, 0.832, 0);

            overlay.ShowFinalOverlayByMode();

            Assert.Contains(view.Calls, c => c.StartsWith("ShowFinal Трек пройден"));
        }

        [Fact]
        public void ShowFinal_Duo_ShowsTwoColumns()
        {
            var (overlay, view, _, _) = Build(UiMode.Debug, duo: true);

            overlay.ShowFinalOverlayByMode();

            Assert.Contains("SetFinalLayout True", view.Calls);
            Assert.Contains("SetFinalCardVisible True", view.Calls);
            Assert.Contains(view.Calls, c => c.StartsWith("SetFinalDuoCard 2 "));
            Assert.Contains("ShowFinalDuo 2", view.Calls);
        }

        [Fact]
        public void HideFinalOverlayCore_HidesCard()
        {
            var (overlay, view, _, _) = Build(UiMode.Debug);

            overlay.HideFinalOverlayCore();

            Assert.Contains("SetFinalCardVisible False", view.Calls);
            Assert.Contains("ShowFinal null null null", view.Calls);
        }

        [Fact]
        public void FinalToTracks_HidesAndGoesToLibrary()
        {
            var (overlay, view, _, backs) = Build(UiMode.Debug);

            overlay.FinalToTracks();

            Assert.Single(backs);
            Assert.Contains("SetFinalCardVisible False", view.Calls);
            Assert.Contains("ShowFinal null null null", view.Calls);
        }
    }
}
