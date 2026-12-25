// Shots/TourTsvRow.cs — строка числового отчёта тура tour.tsv.
// Вынесено из MainWindow (T111f8sl17, дробление Shots/GameShots.cs по правилу размеров):
// тело слово в слово, зависимости окна (носитель, панели, следящий кадр, камеры эталона,
// призрак, имя записи) передаются параметрами метода.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Controls;
using DanceLab.View;

namespace DanceLab.Player
{
    /// <summary>Построение строки tour.tsv (S34): TourTsvRow.BuildTourRow считает поля строки
    /// из состояния носителя и панелей окна, кадра следящего отображения, рамок камеры эталона
    /// и эталон-призрака.</summary>
    internal static class TourTsvRow
    {
        /// <summary>Строка tour.tsv (S34): числа InvariantCulture «0.###», пустое поле — значения нет.
        /// Рамка cur* — bbox текущего кадра cams.json этой камеры (без расширения по времени и без
        /// запаса обуви) тем же отображением, что строит FrameFollower; ghost* — ReferenceBounds;
        /// feetDy — низ габарита призрака минус линия ног танцора, пересчитанная в панель сцены;
        /// sceneOpaquePx — число непрозрачных пикселей кадра сцены; curRootDx — корень танцора
        /// текущего кадра cams.json тем же отображением минус половина ширины окна; ghostRootDx —
        /// проекция корня эталон-призрака (ReferenceRootX) минус половина ширины панели сцены.</summary>
        internal static string BuildTourRow(string cam, double t, double z, string source,
                (double Zoom, double PanX, double PanY, ScreenBox Box) step, CultureInfo inv, int sceneOpaquePx,
                FrameFollower follower, MediaElement media, Grid videoPanel, bool videoOk, bool mediaOk,
                Dictionary<string, CamTrack> camTracks, GhostCanvas ghost, Grid ghostPanel, string seq)
        {
            string Num(double v) => v.ToString("0.###", inv);

            var target = follower.LastTarget;
            var winW = media.ActualWidth;
            var winH = videoPanel.ActualHeight;
            var videoW = (double)media.NaturalVideoWidth;
            var videoH = (double)media.NaturalVideoHeight;
            var hasVideo = videoOk && mediaOk && videoW > 0 && winW > 0 && winH > 0;
            var panAtLimitX = target.MaxPanX > 0 && Math.Abs(step.PanX) >= target.MaxPanX - 0.5;
            var panAtLimitY = target.MaxPanY > 0 && Math.Abs(step.PanY) >= target.MaxPanY - 0.5;

            var boxLeft = string.Empty;
            var boxTop = string.Empty;
            var boxRight = string.Empty;
            var boxBottom = string.Empty;
            var feetY = string.Empty;
            var boxCenterDx = string.Empty;
            if (step.Box.IsValid)
            {
                boxLeft = Num(step.Box.Left);
                boxTop = Num(step.Box.Top);
                boxRight = Num(step.Box.Right);
                boxBottom = Num(step.Box.Bottom);
                feetY = Num(step.Box.FeetY);
                boxCenterDx = Num(step.Box.CenterX - (winW / 2.0));
            }

            var curLeft = string.Empty;
            var curTop = string.Empty;
            var curRight = string.Empty;
            var curBottom = string.Empty;
            var curRootDx = string.Empty;
            if (hasVideo && cam.Length > 0 && camTracks.TryGetValue(cam, out var camTrack)
                    && camTrack.TryGetBox(t, 0.0, out var cur))
            {
                var s = Math.Min(winW / videoW, winH / videoH);
                curLeft = Num((winW / 2.0) + ((cur.UMin - (videoW / 2.0)) * s * step.Zoom) + step.PanX);
                curTop = Num((winH / 2.0) + ((cur.VMin - (videoH / 2.0)) * s * step.Zoom) + step.PanY);
                curRight = Num((winW / 2.0) + ((cur.UMax - (videoW / 2.0)) * s * step.Zoom) + step.PanX);
                curBottom = Num((winH / 2.0) + ((cur.VMax - (videoH / 2.0)) * s * step.Zoom) + step.PanY);

                // корень танцора кадра ровно t: то же отображение, z — итоговый зум шага (step.Zoom)
                if (camTrack.TryGetRoot(t, out var root))
                {
                    curRootDx = Num(((root.U - (videoW / 2.0)) * s * step.Zoom) + step.PanX);
                }
            }

            var bounds = ghost.ReferenceBounds();
            var ghostLeft = string.Empty;
            var ghostTop = string.Empty;
            var ghostRight = string.Empty;
            var ghostBottom = string.Empty;
            var feetDy = string.Empty;
            if (!bounds.IsEmpty && winH > 0)
            {
                ghostLeft = Num(bounds.Left);
                ghostTop = Num(bounds.Top);
                ghostRight = Num(bounds.Right);
                ghostBottom = Num(bounds.Bottom);
                var gh = ghostPanel.ActualHeight;
                feetDy = Num(bounds.Bottom - (step.Box.FeetY * (gh / winH)));
            }

            // проекция корня эталон-призрака относительно центра панели сцены; эталона нет — NaN
            var ghostRootDx = string.Empty;
            var rootX = ghost.ReferenceRootX();
            var panelW = ghostPanel.ActualWidth;
            if (!double.IsNaN(rootX) && panelW > 0)
            {
                ghostRootDx = Num(rootX - (panelW / 2.0));
            }

            var cols = new[]
            {
                seq, source, cam, Num(t), Num(z), Num(step.Zoom), Num(target.ZAutoTarget),
                Num(step.PanX), Num(step.PanY),
                panAtLimitX ? "1" : "0", panAtLimitY ? "1" : "0",
                Num(winW), Num(winH), Num(videoW), Num(videoH),
                boxLeft, boxTop, boxRight, boxBottom, feetY, boxCenterDx,
                curLeft, curTop, curRight, curBottom,
                ghostLeft, ghostTop, ghostRight, ghostBottom, feetDy,
                sceneOpaquePx.ToString(inv),
                curRootDx, ghostRootDx,
            };
            return string.Join("\t", cols);
        }
    }
}
