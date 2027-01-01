// Замороженные статические кисти цвета окна плеера: фон панелей, текст, кольцо камер.
// Вынесено из MainWindow.cs, T111f8mw10.

using System.Windows.Media;

namespace DanceLab.Player
{
    // Статические кисти заморожены: RingIdle и Text стоят в сеттерах тёмного стиля кнопки
    // (CreateDarkButtonStyle), Style.Seal в окне на другом потоке пытается их заморозить и
    // инвалидирует элементы чужого потока — в параллельных тестах окна это гонка стилей
    // (T111f2b2); заморозка кисти не меняет показ.
    internal static class WindowBrushes
    {
        internal static readonly Brush Panel = Frozen(new SolidColorBrush(Color.FromRgb(0x1b, 0x1c, 0x22))); // internal: WindowChromeSetup, WindowViewParts, части окна (T111f8mw10)
        internal static readonly Brush Text = Frozen(new SolidColorBrush(Color.FromRgb(0xe6, 0xe6, 0xea))); // internal: WindowViewParts, части окна (T111f8mw10)
        internal static readonly Brush RingIdle = Frozen(new SolidColorBrush(Color.FromRgb(0x2a, 0x2c, 0x34))); // internal: WindowViewParts, части окна (T111f8mw10)

        /// <summary>Заливка активной кнопки камеры (primary, как LeftColor в SkeletonCanvas).</summary>
        internal static readonly Brush RingActive = Frozen(new SolidColorBrush(Color.FromRgb(0x42, 0xa5, 0xf5))); // internal: части окна (T111f8mw10)

        /// <summary>Тёмная подпись на выбранной (синей) кнопке камеры (S24): тёмный текст на синем.</summary>
        internal static readonly Brush RingActiveText = Frozen(new SolidColorBrush(Color.FromRgb(0x10, 0x11, 0x14))); // internal: части окна (T111f8mw10)

        private static Brush Frozen(Brush brush) => SettingsStyles.Frozen(brush); // тело в SettingsStyles (T111f8sl8); обёртка SettingsFeature.Frozen снята (T112s-c6g)
    }
}
