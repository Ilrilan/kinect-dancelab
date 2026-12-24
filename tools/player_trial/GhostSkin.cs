using System;
using System.Windows.Media;
using DanceLab.Core.Canonical;

namespace PlayerTrial
{
    /// <summary>
    /// Разметка одного призрака (S20, E7): панели торса без цвета стороны (S3 trial-ghost-sides.md),
    /// капсулы по сторонам, бейсболка. Вместе с ней — статические палитры эталона и пользователя
    /// (ReferenceSkin, UserSkin), центральные цвета и краска отклонений по порогам TrialParams.
    /// Вынесено из GhostCanvas (задача T111f8ea1), тела перенесены слово в слово.
    /// </summary>
    internal readonly struct GhostSkin
    {
        /// <summary>Центр эталона без цвета стороны (S3 trial-ghost-sides.md): голова, основа туловища, позвоночник, стрелка направления.</summary>
        internal static readonly Color ReferenceColor = Color.FromRgb(0xB3, 0x9D, 0xDB);

        /// <summary>Нейтральный цвет кости пользователя (мёртвая зона).</summary>
        internal static readonly Color UserBaseColor = Color.FromRgb(0xe0, 0xe0, 0xe0);

        /// <summary>Насыщенный цвет грубого отклонения.</summary>
        internal static readonly Color ErrorColor = Color.FromRgb(0xe5, 0x39, 0x35);

        /// <summary>Пробные пороги краски (TrialParams: мёртвая зона и насыщение, радиан).</summary>
        private static readonly TrialParams Paint = new TrialParams();

        /// <summary>
        /// Разметка эталона: капсулы по сторонам (S1, S4 trial-ghost-sides.md) — лево голубое (#64B5F6/#2B4C78),
        /// право янтарное (#FFC85C/#5C4722), ободок = цвет зада стороны, чтобы серпики слоёв на сгибах сливались
        /// с задом (E7, E53); центр сиреневый: бейсболка под цвет ReferenceColor (S3), панели торса прежние.
        /// </summary>
        internal static readonly GhostSkin ReferenceSkin = new GhostSkin(
            new SideSkin(Color.FromRgb(0x64, 0xB5, 0xF6), Color.FromRgb(0x2B, 0x4C, 0x78), Color.FromRgb(0x2B, 0x4C, 0x78)),
            new SideSkin(Color.FromRgb(0xFF, 0xC8, 0x5C), Color.FromRgb(0x5C, 0x47, 0x22), Color.FromRgb(0x5C, 0x47, 0x22)),
            Color.FromRgb(0xFF, 0xC8, 0x5C), Color.FromRgb(0x22, 0x34, 0x4A),
            Color.FromRgb(0x7E, 0x6B, 0xB5), Color.FromRgb(0x95, 0x75, 0xCD), 1.0, 1.0, 1.0, 1.0);

        /// <summary>
        /// Разметка пользователя: перед капсул по сторонам (лево #7CC0F4, право #FFB74D), зад и ободок без цвета
        /// стороны, ободок светлый поверх краски отклонений; слои 0.75 (E7, S5 trial-ghost-sides.md);
        /// бейсболка и панели торса прежние.
        /// </summary>
        internal static readonly GhostSkin UserSkin = new GhostSkin(
            new SideSkin(Color.FromRgb(0x7C, 0xC0, 0xF4), Color.FromRgb(0x37, 0x47, 0x4F), Color.FromRgb(0xE0, 0xE0, 0xE0)),
            new SideSkin(Color.FromRgb(0xFF, 0xB7, 0x4D), Color.FromRgb(0x37, 0x47, 0x4F), Color.FromRgb(0xE0, 0xE0, 0xE0)),
            Color.FromRgb(0xFF, 0xB7, 0x4D), Color.FromRgb(0x37, 0x47, 0x4F),
            Color.FromRgb(0x96, 0x9A, 0xA4), Color.FromRgb(0xB2, 0xB6, 0xC0), 0.75, 0.75, 0.75, 0.7);

        public GhostSkin(SideSkin left, SideSkin right, Color front, Color back, Color cap, Color brim,
            double frontOpacity, double backOpacity, double panelFrontOpacity, double panelBackOpacity)
        {
            Left = left;
            Right = right;
            Front = front;
            Back = back;
            Cap = cap;
            Brim = brim;
            FrontOpacity = frontOpacity;
            BackOpacity = backOpacity;
            PanelFrontOpacity = panelFrontOpacity;
            PanelBackOpacity = panelBackOpacity;
        }

        /// <summary>Левая сторона капсул: чётные кости CanonicalFrame.BoneNames (uArmL, lArmL, thighL, shinL).</summary>
        public SideSkin Left { get; }

        /// <summary>Правая сторона капсул: нечётные кости (uArmR, lArmR, thighR, shinR).</summary>
        public SideSkin Right { get; }

        /// <summary>Передняя панель торса — центр фигуры без цвета стороны (S3 trial-ghost-sides.md).</summary>
        public Color Front { get; }

        /// <summary>Задняя панель торса — центр фигуры без цвета стороны.</summary>
        public Color Back { get; }

        /// <summary>Цвет купола бейсболки (чуть темнее базового цвета призрака).</summary>
        public Color Cap { get; }

        /// <summary>Цвет козырька (чуть светлее купола).</summary>
        public Color Brim { get; }

        /// <summary>Непрозрачность переднего слоя капсул: у эталона непрозрачно, у пользователя поверх краски отклонений.</summary>
        public double FrontOpacity { get; }

        /// <summary>Непрозрачность заднего слоя капсул.</summary>
        public double BackOpacity { get; }

        /// <summary>Непрозрачность передней панели торса.</summary>
        public double PanelFrontOpacity { get; }

        /// <summary>Непрозрачность задней панели торса.</summary>
        public double PanelBackOpacity { get; }

        /// <summary>Цвета слоёв капсулы одной стороны (S1 trial-ghost-sides.md): перед — яркий цвет стороны, зад и ободок — тёмный оттенок того же цвета.</summary>
        internal readonly struct SideSkin
        {
            public SideSkin(Color front, Color back, Color rim)
            {
                Front = front;
                Back = back;
                Rim = rim;
            }

            /// <summary>Передний слой капсул стороны.</summary>
            public Color Front { get; }

            /// <summary>Задний слой капсул стороны.</summary>
            public Color Back { get; }

            /// <summary>Цвет тонкого ободка базовой капсулы: у эталона — цвет зада стороны (E53), у пользователя — светлый, поверх краска отклонений.</summary>
            public Color Rim { get; }
        }

        /// <summary>Кисть цвета с альфой: полупрозрачные слои разметки поверх базы (S20).</summary>
        internal static SolidColorBrush Fade(Color color, double alpha)
        {
            var a = Math.Max(0, Math.Min(1, alpha));
            return new SolidColorBrush(a >= 0.999 ? color : Color.FromArgb((byte)Math.Round(255 * a), color.R, color.G, color.B));
        }

        /// <summary>Мёртвая зона — базовый цвет, дальше плавная краска к насыщенному (TrialParams).</summary>
        internal static Color DeviationColor(double deviationRad, Color baseColor)
        {
            if (deviationRad <= Paint.DeadZone)
            {
                return baseColor;
            }

            var t = (deviationRad - Paint.DeadZone) / Math.Max(Paint.Saturation - Paint.DeadZone, 1e-9);
            t = Math.Max(0, Math.Min(1, t));
            return Color.FromRgb(
                (byte)(baseColor.R + ((ErrorColor.R - baseColor.R) * t)),
                (byte)(baseColor.G + ((ErrorColor.G - baseColor.G) * t)),
                (byte)(baseColor.B + ((ErrorColor.B - baseColor.B) * t)));
        }
    }
}
