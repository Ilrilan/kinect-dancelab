// Столбцы отчёта тура (--tour, --tour-set, S34).
// Вынесено из MainWindow.cs, T111f8mw10. Код возврата тура переведён на
// результат RunTourAsync (T112s-a5, D4): изменяемой статики нет.

namespace DanceLab.Player
{
    internal static class TourReport
    {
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
