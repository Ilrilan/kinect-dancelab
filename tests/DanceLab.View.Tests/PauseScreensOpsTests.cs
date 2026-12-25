// T111f8sl15 (T111f8, specs/player/trial-architecture.md): тесты операций экранов паузы
// и ракурсов — вынесенной сущности Features/PauseScreensOps.cs. Без окна и без STA: группа
// не держит контролов, весь показ — записи заглушки вида, данные ракурсов — заглушка
// IViewsActions, пауза идущего трека — записывающее действие.

using System.Collections.Generic;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Операции экранов паузы и ракурсов без окна (T111f8sl15): открытие экрана
    /// положений ставит ряды ракурсов, закрытие и ряды ведут видом, условия требуют игры,
    /// ступени Play и открытого носителя.</summary>
    public class PauseScreensOpsTests
    {
        private static (PauseScreensOps Ops, StubAttemptView View, List<string> Pauses)
            Build(UiMode uiMode = UiMode.Debug, bool mediaOk = false)
        {
            var view = new StubAttemptView();
            var views = new StubAttemptViews();
            var carrier = new CarrierState { MediaOk = mediaOk };
            var pauses = new List<string>();
            var ops = new PauseScreensOps(view, () => views, () => uiMode, () => Stage.Play, carrier, () => pauses.Add("Pause"));
            return (ops, view, pauses);
        }

        [Fact]
        public void PauseCameraOpen_SetsScreensAndOpensCamera()
        {
            var (ops, view, _) = Build();

            ops.PauseCameraOpen();

            Assert.Contains("SetPauseCameraScreens 1,2,3,4,5,6,7,8,9 cur=1 views=1 second=1", view.Calls);
            Assert.Contains("OpenPauseCamera", view.Calls);
        }

        [Fact]
        public void PauseCameraClose_ClosesScreens()
        {
            var (ops, view, _) = Build();

            ops.PauseCameraClose();

            Assert.Contains("ClosePauseCameraScreens", view.Calls);
        }

        [Fact]
        public void PauseAndOpenPauseCamera_PausesAndOpens()
        {
            var (ops, view, pauses) = Build();

            ops.PauseAndOpenPauseCamera();

            Assert.Single(pauses);
            Assert.Contains("SetPauseCameraScreens 1,2,3,4,5,6,7,8,9 cur=1 views=1 second=1", view.Calls);
            Assert.Contains("OpenPauseCamera", view.Calls);
        }

        [Fact]
        public void ViewsScreen_OpenAndClose()
        {
            var (ops, view, _) = Build();

            ops.OpenPauseViewsScreen();
            ops.ClosePauseViewsToCamera();

            Assert.Contains("OpenPauseViews", view.Calls);
            Assert.Contains("ClosePauseViewsToCamera", view.Calls);
        }

        [Fact]
        public void Rows_SecondAndMain()
        {
            var (ops, view, _) = Build();

            ops.OpenPauseSecondRow();
            ops.OpenPauseMainRow();

            Assert.Contains("OpenPauseSecondRow", view.Calls);
            Assert.Contains("OpenPauseMainRow", view.Calls);
        }

        [Fact]
        public void TurnPauseCameraPage_NextAndPrev()
        {
            var (ops, view, _) = Build();

            ops.TurnPauseCameraPage(1);
            ops.TurnPauseCameraPage(-1);

            Assert.Contains("TurnPauseCameraPage +1", view.Calls);
            Assert.Contains("TurnPauseCameraPage -1", view.Calls);
        }

        [Fact]
        public void Conditions_RequireGameModeAndOpenCarrier()
        {
            var debug = Build();
            Assert.False(debug.Ops.GameUi());
            Assert.False(debug.Ops.CameraScreensOnPlay());

            var gameNoMedia = Build(UiMode.Game);
            Assert.True(gameNoMedia.Ops.GameUi());
            Assert.False(gameNoMedia.Ops.CameraScreensOnPlay());

            var gameWithMedia = Build(UiMode.Game, mediaOk: true);
            Assert.True(gameWithMedia.Ops.CameraScreensOnPlay());
        }

        [Fact]
        public void Refresh_DoesNothingWhenScreensClosed()
        {
            var (ops, view, _) = Build(); // заглушка вида: экраны закрыты

            ops.RefreshPauseCameraScreens();

            Assert.Empty(view.Calls);
        }
    }
}
