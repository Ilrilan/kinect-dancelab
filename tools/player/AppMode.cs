// Режим одного окна плеера: проба с видео и оценкой либо сцена сенсора.
// Вынесено из MainWindow.cs (было вложенным типом окна), T111f8mw10.

namespace DanceLab.Player
{
    /// <summary>Режимы одного окна (S16): проба с видео и оценкой либо сцена сенсора без видео.</summary>
    internal enum AppMode // internal: WindowStartup, InputWindowHost, части окна (T111f8mw10)
    {
        Probe,
        Scene,
    }
}
