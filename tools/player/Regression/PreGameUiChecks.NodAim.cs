// Regression/PreGameUiChecks.NodAim.cs — помощники прицела шагов с кивком, вынесенные из
// PreGameUiChecks.cs (T112z-e5-e-b, правки первого контура): каждый файл не длиннее 200
// строк кода. Тела перенесены слово в слово, класс — partial, вызовы не менялись.

using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using DanceLab.Core.Gestures;

namespace DanceLab.Player
{
    /// <summary>Часть PreGameUiChecks: помощники прицела шага с кивком (T112z-e5-e) —
    /// TryZoneCenterAim, ZoneNodAim, NodAimText.</summary>
    internal sealed partial class PreGameUiChecks
    {
        /// <summary>Точка прицела шага с кивком (T112z-e5-e): центр зоны без сдвига к свободному
        /// краю — кивок смещает курсор вверх (луч от глаз к кисти, точка глаз выводится из
        /// головы), и точка прицела обязана остаться в зоне с запасом не меньше гистерезиса
        /// сверху и снизу. false — зона по высоте меньше двух гистерезисов выбора: безопасной
        /// точки нет, шаг обязан дать отказ с числами зоны и кнопки.</summary>
        public static bool TryZoneCenterAim(Zone zone, double hysteresis, out (double X, double Y) aim)
        {
            if (zone.Height < 2.0 * hysteresis)
            {
                aim = (double.NaN, double.NaN);
                return false;
            }

            aim = (zone.CenterX, zone.CenterY);
            return true;
        }

        /// <summary>Зоны те же, что в ZoneAim (T112z-e5-e), точка прицела для шага с кивком —
        /// центр зоны цели без сдвига к свободному краю; false — зона не вмещает кивок.
        /// zone — прямоугольник зоны цели для чисел отказа шага.</summary>
        public bool ZoneNodAim(List<GestureTarget> targets, FrameworkElement element, string label, out (double X, double Y) aim, out Zone zone)
        {
            var zones = ScreenZones.Build(targets, window.shell.ActualWidth, window.shell.ActualHeight); // полоса — BuildStrip, прочие — Build (T110y1)
            var index = targets.FindIndex(t => ReferenceEquals(t.Element, element));
            zone = index >= 0 ? zones[index] : default(Zone);
            var nodOk = TryZoneCenterAim(zone, GestureTargetsMath.HystFrac * window.shell.ActualHeight, out aim);
            checks.Say("шаг=" + label + " целей=" + targets.Count.ToString(inv)
                + " Fits=" + GestureTargetsMath.Fits(zones, window.shell.ActualHeight)
                + " зоны=" + string.Join(";", zones.Select((z, i) => i + ":" + z.Width.ToString("0", inv) + "x" + z.Height.ToString("0", inv)))
                + (index >= 0 ? " зона-цели=" + zone.Width.ToString("0", inv) + "x" + zone.Height.ToString("0", inv) : " цели-нет-в-списке")
                + " кивок=" + nodOk.ToString(inv));
            return nodOk;
        }

        /// <summary>Числа отказа шага с кивком (T112z-e5-e): прямоугольник зоны, точка прицела
        /// и положение курсора в долях высоты окна; курсор задан после прогона кивка.</summary>
        public static string NodAimText(Zone zone, (double X, double Y) aim, double height,
            double cursorX = double.NaN, double cursorY = double.NaN)
        {
            var text = "зона-x=" + (zone.X / height).ToString("0.000", CultureInfo.InvariantCulture)
                + ".." + (zone.Right / height).ToString("0.000", CultureInfo.InvariantCulture)
                + ", зона-y=" + (zone.Y / height).ToString("0.000", CultureInfo.InvariantCulture)
                + ".." + (zone.Bottom / height).ToString("0.000", CultureInfo.InvariantCulture)
                + ", прицел=" + (aim.X / height).ToString("0.000", CultureInfo.InvariantCulture)
                + "x" + (aim.Y / height).ToString("0.000", CultureInfo.InvariantCulture);
            if (!double.IsNaN(cursorX))
            {
                text += ", курсор=" + (cursorX / height).ToString("0.000", CultureInfo.InvariantCulture)
                    + "x" + (cursorY / height).ToString("0.000", CultureInfo.InvariantCulture);
            }

            return text + " (доли H)";
        }
    }
}
