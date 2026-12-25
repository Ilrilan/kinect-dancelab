// Игровая палитра и фабрики элементов HUD (таблица стиля в specs/player/player.md).
// Вынесен из GameChrome.cs, задача T111f8d; кнопок GameStyle больше не строит, их
// строит GameButtons.cs (задача T111f8sd5), правило о размерах файлов
// (specs/player/architecture.md, «Размеры и размещение»). Здесь остались палитра,
// кисть, панель и текст.

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace DanceLab.Player
{
    /// <summary>Игровая палитра и фабрики элементов HUD (таблица стиля в specs/player/player.md):
    /// палитра, кисть, панель и текст; кнопок GameStyle больше не строит, их строит GameButtons.</summary>
    internal static class GameStyle
    {
        /// <summary>Радиус скругления панелей.</summary>
        public const double Radius = 14.0;

        internal static readonly Color StageCenter = Color.FromRgb(0x1B, 0x1E, 0x28);
        internal static readonly Color StageEdge = Color.FromRgb(0x0B, 0x0C, 0x10);
        internal static readonly Color PanelColor = Color.FromArgb(0xE6, 0x16, 0x18, 0x1F);
        internal static readonly Color PanelBorder = Color.FromArgb(0x40, 0xFF, 0xFF, 0xFF);
        internal static readonly Color TextColor = Color.FromRgb(0xF2, 0xF3, 0xF5);
        internal static readonly Color DimColor = Color.FromRgb(0x9A, 0xA0, 0xAA);
        internal static readonly Color AccentColor = Color.FromRgb(0x7F, 0xD3, 0xFF);
        internal static readonly Color AccentTextColor = Color.FromRgb(0x0B, 0x0C, 0x10);
        internal static readonly Color ScoreColor = Color.FromRgb(0xFF, 0xC2, 0x4A);
        internal static readonly Color TrackColor = Color.FromRgb(0x2A, 0x2C, 0x34);
        internal static readonly Color ButtonColor = Color.FromArgb(0xE6, 0x2A, 0x2C, 0x34);
        internal static readonly Color ButtonHover = Color.FromRgb(0x3A, 0x3D, 0x47);
        internal static readonly Color ButtonPressed = Color.FromRgb(0x4A, 0x4D, 0x57);
        internal static readonly Color AccentHover = Color.FromRgb(0xA5, 0xE1, 0xFF);
        internal static readonly Color AccentPressed = Color.FromRgb(0x5F, 0xB8, 0xE6);

        /// <summary>Замороженная одноцветная кисть (как в GhostCanvas).</summary>
        internal static SolidColorBrush Solid(Color color)
        {
            var brush = new SolidColorBrush(color);
            brush.Freeze();
            return brush;
        }

        /// <summary>Фон сцены: радиальный градиент от #1B1E28 (центр 0.5, 0.42) к #0B0C10.</summary>
        public static Brush StageBrush()
        {
            var brush = new RadialGradientBrush(StageCenter, StageEdge)
            {
                Center = new Point(0.5, 0.42),
                GradientOrigin = new Point(0.5, 0.42),
                RadiusX = 1.0,
                RadiusY = 1.0,
            };
            brush.Freeze();
            return brush;
        }

        /// <summary>Полупрозрачная скруглённая панель с рамкой 1px #40FFFFFF.</summary>
        public static Border MakePlate()
        {
            return new Border
            {
                Background = Solid(PanelColor),
                BorderBrush = Solid(PanelBorder),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(Radius),
            };
        }

        /// <summary>Текст заданного размера и цвета.</summary>
        public static TextBlock MakeText(string text, double size, Brush brush, bool semiBold = false)
        {
            var block = new TextBlock
            {
                Text = text,
                FontSize = size,
                Foreground = brush,
            };
            if (semiBold)
            {
                block.FontWeight = FontWeights.SemiBold;
            }

            return block;
        }

    }
}
