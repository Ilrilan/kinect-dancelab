// Features/IPlayAreaView.cs — узкая поверхность игровой площадки окна (T112s-c8a, правило 9
// шаблона specs/player/architecture.md): чтение двух размеров обёртки и операция
// SetPlayAreaSize переехали из ISettingsHost. Реализует HudShellView — владелец PlayArea
// и PlayAreaHost; потребитель — оформление окна настроек SettingsWindowChrome.
namespace DanceLab.Player
{
    /// <summary>Площадка окна настроек (T112s-c8a): размер обёртки читается двумя double,
    /// площадка задаётся шириной, высотой и отступами четырьмя double — типов окна (Grid,
    /// Thickness) в сигнатурах поверхности нет.</summary>
    internal interface IPlayAreaView
    {
        double PlayAreaHostWidth { get; }
        double PlayAreaHostHeight { get; }

        /// <summary>Задать игровую площадку: ширина, высота и отступы (лево, верх, право, низ);
        /// элемент у владельца, потребитель передаёт числа.</summary>
        void SetPlayAreaSize(double width, double height, double left, double top, double right, double bottom);
    }
}
