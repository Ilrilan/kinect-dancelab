using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.Player;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Форматирование сообщений проверок (T109lt2-T109lt4): имя цели, строка зоны, разнос пары зон.</summary>
    internal static class LayoutFitsFormat
    {
        /// <summary>Имя цели с её ячейкой: подпись, ряд поля (1 или 2) и колонка ряда
        /// (колонка снята внутри STA-потока, как и имя).</summary>
        internal static string DescribeTarget(LayoutFitsTargetInfo target)
        {
            var rowLabel = target.Row == 2 ? "ряд 1" : "ряд 2";
            return target.Name + " [" + rowLabel + ", колонка "
                + target.Column.ToString(CultureInfo.InvariantCulture) + "]";
        }

        internal static string Format(Zone zone)
        {
            return FormatNumber(zone.X) + "," + FormatNumber(zone.Y) + " "
                + FormatNumber(zone.Width) + "x" + FormatNumber(zone.Height);
        }

        internal static string FormatNumber(double value)
        {
            return value.ToString("0.#", CultureInfo.InvariantCulture);
        }

        /// <summary>Разнос пары прямоугольных зон: наибольшее из осевых расстояний (по оси X,
        /// если зоны разведены по горизонтали, иначе по Y); отрицательное — перекрытие. Тот же
        /// критерий разведённости, что у GestureTargetsMath.SeparatePair.</summary>
        internal static double Separation(Zone a, Zone b)
        {
            var gapX = Math.Max(a.X, b.X) - Math.Min(a.Right, b.Right);
            var gapY = Math.Max(a.Y, b.Y) - Math.Min(a.Bottom, b.Bottom);
            return Math.Max(gapX, gapY);
        }
    }
}
