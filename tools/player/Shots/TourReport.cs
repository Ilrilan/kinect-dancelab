// Код возврата и столбцы отчёта тура (--tour, --tour-set, S34).
// Вынесено из MainWindow.cs, T111f8mw10.

namespace DanceLab.Player
{
    internal static class TourReport
    {
        /// <summary>Код возврата процесса тура (S34): 0 — PASS, 1 — FAIL; читает Program.Main.</summary>
        public static int ExitCode { get; internal set; }

        /// <summary>Столбцы tour.tsv (S34) ровно в порядке контракта.</summary>
        internal static readonly string[] TsvColumns =
        {
            "seq", "source", "cam", "t", "zoom", "z", "zAutoTarget", "panX", "panY",
            "panAtLimitX", "panAtLimitY", "winW", "winH", "videoW", "videoH",
            "boxLeft", "boxTop", "boxRight", "boxBottom", "feetY", "boxCenterDx",
            "curLeft", "curTop", "curRight", "curBottom",
            "ghostLeft", "ghostTop", "ghostRight", "ghostBottom", "feetDy",
            "sceneOpaquePx", "curRootDx", "ghostRootDx",
        };
    }
}
