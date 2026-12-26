// Features/VideoFrameStep.cs — шаг кадра видео (T111f8sl15, задача T111f8 «Размеры файлов»,
// specs/player/architecture.md, правило о размерах файлов): тело StepVideoFrame вынесено
// из Features/AttemptFeature.cs слово в слово; фича — владелец связей и зовёт шаг через
// пересылки StepVideoFrame/UpdateVideoFrame с прежними именами. Показ — через IAttemptView,
// состояние носителей — держатель CarrierState, текущая камера и значение кадра — делегаты
// (resolving в момент вызова, правило 9; значение кадра — у фичи ракурсов, T111f12c).
using System;
using System.Windows.Controls;
using DanceLab.View;

namespace DanceLab.Player
{
    /// <summary>Шаг кадра видео (T111f8sl15): авто-зум и панорама видео по bbox танцора и
    /// пересчёт рамки сцены — тело прежнего StepVideoFrame фичи попытки слово в слово.
    /// Входы: вид, носитель, следящий кадр, состояние носителей, текущая камера,
    /// поставщик значения кадра (T111f12c: значение — у фичи ракурсов).</summary>
    internal sealed class VideoFrameStep
    {
        private readonly IAttemptView game;
        private readonly MediaElement media;
        private readonly FrameFollower follower;
        private readonly CarrierState carrierState;
        private readonly Func<string?> currentCameraProvider;
        private readonly Func<double> sliderZoomProvider;

        /// <summary>Конструктор запоминает переданное (шаблон выноса, п. 2).</summary>
        internal VideoFrameStep(IAttemptView game, MediaElement media, FrameFollower follower,
            CarrierState carrierState, Func<string?> currentCameraProvider, Func<double> sliderZoomProvider)
        {
            this.game = game;
            this.media = media;
            this.follower = follower;
            this.carrierState = carrierState;
            this.currentCameraProvider = currentCameraProvider;
            this.sliderZoomProvider = sliderZoomProvider;
        }

        // --- члены прежнего окружения фичи, чтение через переданные поверхности ---
        private bool mediaOk => carrierState.MediaOk;
        private bool videoOk => carrierState.VideoOk;
        private string? currentCamera => currentCameraProvider();

        /// <summary>
        /// Один тик следящего кадра с результатом (S21, T12 → T22 → S34): авто-зум и панорама видео
        /// по bbox танцора из cams.json текущей камеры. Математика (формулы zAuto/Tx/Ty, клампы,
        /// сглаживание 0.2, окно ±0.7 с, fallback 1.6) — в DanceLab.View.FrameFollower; окно только
        /// проверяет готовность видео, кормит числами и применяет итог к трансформам. Возвращает
        /// итоговый зум, панораму и рамку танцора (тур S34 пишет их в tour.tsv); видео не готово —
        /// зум слайдера, нули и невалидная рамка.
        /// </summary>
        internal (double Zoom, double PanX, double PanY, ScreenBox Box) Step(double t)
        {
            var sliderZoom = Math.Max(1.0, Math.Min(3.0, Math.Round(sliderZoomProvider(), 1)));
            var winH = game.VideoPanelHeight;
            if (!videoOk || !mediaOk || media.NaturalVideoWidth <= 0 ||
                    media.ActualWidth < 10 || media.ActualHeight < 10 || winH < 10)
            {
                follower.Reset(sliderZoom);
                game.SetVideoPan(0, 0);
                game.SetGhostFrame(false, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, sliderZoom);
                return (sliderZoom, 0, 0, default(ScreenBox));
            }

            var frame = follower.Update(t, currentCamera,
                media.ActualWidth, winH,
                media.NaturalVideoWidth, media.NaturalVideoHeight, sliderZoom);
            game.SetVideoZoom(frame.Zoom);
            game.SetVideoPan(frame.PanX, frame.PanY);

            // кадр сцены (S26, S44, S45): рамка танцора (верх, низ, бока), линия обуви (S32), экранная
            // X корня танцора текущего кадра (S45; ближайшего кадра нет — центр рамки) и рамка текущего
            // кадра (cur*, S47) пересчитываются из пикселей панели видео в систему панели сцены,
            // дальше сцену ведёт SceneFollower целиком
            var vw = media.ActualWidth;
            var vh = winH;
            var gw = game.GhostWidth;
            var gh = game.GhostHeight;
            var kx = vw > 0 ? gw / vw : 1.0;
            var ky = vh > 0 ? gh / vh : 1.0;
            var rootX = double.IsNaN(frame.Box.RootX) ? frame.Box.CenterX * kx : frame.Box.RootX * kx;
            game.SetGhostFrame(frame.Box.IsValid, frame.Box.Top * ky, frame.Box.Bottom * ky,
                    frame.Box.Left * kx, frame.Box.Right * kx, frame.Box.FeetY * ky, rootX,
                    frame.Box.CurTop * ky, frame.Box.CurBottom * ky, frame.Box.CurFeetY * ky,
                    frame.Box.CurLeft * kx, frame.Box.CurRight * kx, sliderZoom);
            return frame;
        }
    }
}
