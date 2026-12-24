// Игровая палитра и фабрики элементов HUD (таблица стиля в specs/player/trial.md).
// Вынесен из GameChrome.cs, задача T111f8d; фабрики кнопок вынесены в GameButtons.cs
// (задача T111f8sd5), правило о размерах файлов (specs/player/trial-architecture.md,
// «Размеры и размещение»). Одноимённые члены оставлены делегатами: их имена и сигнатуры
// читают другие файлы.

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace PlayerTrial
{
    /// <summary>Игровая палитра и фабрики элементов HUD (таблица стиля в specs/player/trial.md);
    /// кнопки строит GameButtons, члены-делегаты сохраняют прежнюю поверхность GameStyle.*.</summary>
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

        /// <summary>Круглая кнопка с глифом; TextBlock глифа лежит в Tag, чтобы менять текст снаружи.</summary>
        public static Button MakeRoundButton(string glyph, double size = 48.0)
        {
            return GameButtons.MakeRoundButton(glyph, size);
        }

        /// <summary>Главная кнопка «Старт»: высота 44, радиус 22, фон акцента.</summary>
        public static Button MakePrimaryButton(string text, double width)
        {
            return GameButtons.MakePrimaryButton(text, width);
        }

        /// <summary>Вторичная кнопка (например, «К трекам»): высота 44, радиус 22, фон ButtonColor.</summary>
        public static Button MakeSecondaryButton(string text, double width)
        {
            return GameButtons.MakeSecondaryButton(text, width);
        }

        /// <summary>Сегментная кнопка скорости: 44 на 32, радиус 6; фон задаёт SetSegmentSelected.</summary>
        public static Button MakeSegmentButton(string text)
        {
            return GameButtons.MakeSegmentButton(text);
        }

        /// <summary>Отметить сегмент выбранным (фон акцента, текст тёмный) или снять выделение.</summary>
        public static void SetSegmentSelected(Button button, bool selected)
        {
            GameButtons.SetSegmentSelected(button, selected);
        }
    }
}
