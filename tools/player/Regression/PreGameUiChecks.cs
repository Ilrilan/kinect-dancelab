// Regression/PreGameUiChecks.cs — помощники интерфейса прогона pregame (К16-b, нарезка
// водителей регрессий, specs/player/architecture.md): чтение дерева и целей, проверка
// посадки экранов в сетку, предложение показа, состояние листалки и карточки записи. Тела
// из локальных функций RunPreGameRegression перенесены слово в слово (К16, строка
// T111f8y–T111f8af); обращение к членам окна — через window, к журналу проверок — через checks.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;

namespace DanceLab.Player
{
    /// <summary>Помощники проверок интерфейса прогона pregame: Tr, InPlayArea,
    /// AssertLoginPanelsInArea, AssertScreenFits, HandlePreviewOffer, TabSelected,
    /// PagerState, CardStatus, HasText, CountText, ZoneAim.</summary>
    internal sealed class PreGameUiChecks
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly CultureInfo inv;

        // T109o2 (S106, dance-flow.md): у профиля запуска истории этой записи нет —
        // первый «Старт» карточки открывает предложение показа; «Сразу танцевать» начинает
        // попытку тем же путём, что «Старт» (без сенсора — сразу отсчёт). Помечает, что
        // предложение было показано: дальше по сценарию его больше не видно (отметка
        // показа за запуск окна)
        private bool previewOfferSeen = false;

        /// <summary>Отметка «предложение показа было показано» (прежний захваченный local
        /// previewOfferSeen): сценарий читает и взводит её после «Старта» карточки (S106, T109o2).</summary>
        public bool PreviewOfferSeen { get => previewOfferSeen; set => previewOfferSeen = value; }

        public PreGameUiChecks(MainWindow window, RegressionChecks checks, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.inv = inv;
        }

        public string Tr() => window.track == null ? "null" : "загружен";

        // границы элемента внутри площади (T110g2): экраны до трека стоят в площади, у корня
        // chrome размеры площади; допуск 0,5 — как у проверок рамки входа вдвоём
        public bool InPlayArea(Rect bounds) => !bounds.IsEmpty && bounds.Left >= -0.5 && bounds.Top >= -0.5
            && bounds.Right <= window.preGame.Root.ActualWidth + 0.5
            && bounds.Bottom <= window.preGame.Root.ActualHeight + 0.5;

        public void AssertLoginPanelsInArea() // панели «Эталон» и «Вы» целиком в площади (T110g2, S122)
        {
            window.shell.UpdateLayout();
            var leaderLabelBounds = LoginScreenProbe.LeaderLabelBounds(window.preGame);
            var leaderFrameBounds = LoginScreenProbe.LeaderFrameBounds(window.preGame);
            var userLabelBounds = LoginScreenProbe.UserLabelBounds(window.preGame);
            var userFrameBounds = LoginScreenProbe.UserFrameBounds(window.preGame);
            checks.Assert(InPlayArea(leaderLabelBounds) && InPlayArea(leaderFrameBounds)
                    && InPlayArea(userLabelBounds) && InPlayArea(userFrameBounds),
                "панели «Эталон» и «Вы» целиком в площади: подписи и рамки не обрезаны",
                "leaderLabel=" + leaderLabelBounds.ToString(inv) + ", leaderFrame="
                + leaderFrameBounds.ToString(inv) + ", userLabel=" + userLabelBounds.ToString(inv)
                + ", userFrame=" + userFrameBounds.ToString(inv));
        }

        // проверка «экран помещается в сетку» (specs/player/layout-gesture.md, S141):
        // цели видимого экрана собираются, зоны строятся, ScreenFits обязан быть истинным;
        // assert: false — экран ещё перестраивается другой задачей (T109lc, T109ld), тогда
        // цели и зоны идут в лог без утверждения, для списка экранов на переразбивку (T109g);
        // expectedTargets: задано — после Fits проверяется и число целей («цели предыдущего
        // экрана остаются целями жеста» ловятся регрессией, T109t5e, S141-S147)
        public void AssertScreenFits(string label, bool assert = true, int? expectedTargets = null)
        {
            window.shell.UpdateLayout();
            if (window.preGame.GestureRoot == null)
            {
                checks.Say("шаг=сетка-" + label + " целей=0 Fits=нет-корня");
                if (assert)
                {
                    checks.Assert(false, "экран «" + label + "» помещается в сетку", "корня жестов нет");
                }

                return;
            }

            var screenTargets = window.CollectGestureTargets(window.preGame.GestureRoot);
            var screenZones = ScreenZones.Build(screenTargets, window.shell.ActualWidth, window.shell.ActualHeight); // полоса — BuildStrip, прочие — Build (T110y1)
            var fits = ScreenFit.Fits(screenZones, window.shell.ActualHeight);
            checks.Say("шаг=сетка-" + label + " целей=" + screenTargets.Count.ToString(inv)
                + " Fits=" + fits.ToString(inv)
                + " зоны=" + string.Join(";", screenZones.Select((z, i) => i + ":" + z.Width.ToString("0", inv) + "x" + z.Height.ToString("0", inv))));
            if (assert)
            {
                checks.Assert(fits, "экран «" + label + "» помещается в сетку",
                    "целей=" + screenTargets.Count.ToString(inv));
                if (expectedTargets.HasValue)
                {
                    checks.Assert(screenTargets.Count == expectedTargets.Value,
                        "«" + label + "»: целей " + screenTargets.Count.ToString(inv)
                        + ", ожидалось " + expectedTargets.Value.ToString(inv),
                        "целей=" + screenTargets.Count.ToString(inv)
                        + ", ожидалось=" + expectedTargets.Value.ToString(inv));
                }
            }
        }

        /// <summary>Точка наведения внутри зоны элемента: центр кнопки, сдвинутый к свободному краю его зоны.
        /// На плотных экранах зоны соседей подрезаны зазором, и центр кнопки может остаться в чужой
        /// зоне (S99); дамп зон пишется в лог регрессии (список экранов на переразбивку, T109g).</summary>
        public (double X, double Y) ZoneAim(List<GestureTarget> targets, FrameworkElement element, string label)
        {
            var zones = ScreenZones.Build(targets, window.shell.ActualWidth, window.shell.ActualHeight); // полоса — BuildStrip, прочие — Build (T110y1)
            var index = targets.FindIndex(t => ReferenceEquals(t.Element, element));
            var zone = index >= 0 ? zones[index] : default(Zone);
            var marginX = Math.Min(15.0, zone.Width / 4.0);
            var marginY = Math.Min(15.0, zone.Height / 4.0);
            var offsetX = (zone.Right - zone.CenterX >= zone.CenterX - zone.X ? 1.0 : -1.0) * 30.0;
            var offsetY = (zone.Bottom - zone.CenterY >= zone.CenterY - zone.Y ? 1.0 : -1.0) * 20.0;
            var x = Math.Max(zone.X + marginX, Math.Min(zone.Right - marginX, zone.CenterX + offsetX));
            var y = Math.Max(zone.Y + marginY, Math.Min(zone.Bottom - marginY, zone.CenterY + offsetY));
            checks.Say("шаг=" + label + " целей=" + targets.Count.ToString(inv)
                + " Fits=" + GestureTargetsMath.Fits(zones, window.shell.ActualHeight)
                + " зоны=" + string.Join(";", zones.Select((z, i) => i + ":" + z.Width.ToString("0", inv) + "x" + z.Height.ToString("0", inv)))
                + (index >= 0 ? " зона-цели=" + zone.Width.ToString("0", inv) + "x" + zone.Height.ToString("0", inv) : " цели-нет-в-списке"));
            return (x, y);
        }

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

        public bool HandlePreviewOffer(string step)
        {
            window.shell.UpdateLayout();
            if (window.preGame.CurrentScreen != PreGameScreen.PreviewOffer)
            {
                return false;
            }

            previewOfferSeen = true;
            checks.Assert(window.preGame.PreviewOfferRoot != null, "экран предложения показа показан («" + step + "»)",
                "Root=" + (window.preGame.PreviewOfferRoot != null));
            checks.Assert(MainWindow.FindButtonByText(window.preGame.GestureRoot!, "Посмотреть") != null
                    && MainWindow.FindButtonByText(window.preGame.GestureRoot!, "Сразу танцевать") != null,
                "ряд 2 предложения: «Посмотреть» и «Сразу танцевать» («" + step + "»)",
                "screen=" + window.preGame.CurrentScreen);
            AssertScreenFits("предложение показа");
            var danceNow = MainWindow.FindButtonByText(window.preGame.GestureRoot!, "Сразу танцевать");
            checks.Assert(danceNow != null, "кнопка «Сразу танцевать» найдена («" + step + "»)",
                "кнопка=" + (danceNow != null));
            danceNow!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            checks.Say("шаг=" + step + " предложение-показа: «Сразу танцевать», stage=" + window.stage);
            return true;
        }

        // подсветка вкладки класса на «Записях»: выбранный фон акцента (S144)
        public bool TabSelected(string title)
        {
            var button = MainWindow.FindButtonByText(window.preGame.Root, title);
            return button != null && button.Background is SolidColorBrush brush && brush.Color == GameStyle.AccentColor;
        }

        // состояние листалки в подробностях отказов листания (T110ae4): кольца, зоны,
        // доля курсора — следующий отказ читается по журналу
        public string PagerState() => "кольцо›=" + window.edgePager.ForwardProgress.ToString("0.00", inv)
            + ", кольцо‹=" + window.edgePager.BackwardProgress.ToString("0.00", inv)
            + ", зона›=" + window.edgePager.InForwardZone.ToString(inv)
            + ", зона‹=" + window.edgePager.InBackwardZone.ToString(inv)
            + ", u=" + (window.gestures.CursorX / window.shell.ActualWidth).ToString("0.000", inv);

        public string CardStatus() => window.preGame.RecordStatusText;

        public bool HasText(DependencyObject rootObject, string needle)
        {
            var children = VisualTreeHelper.GetChildrenCount(rootObject);
            for (var i = 0; i < children; i++)
            {
                var child = VisualTreeHelper.GetChild(rootObject, i);
                if (child is TextBlock text && text.Text.Contains(needle))
                {
                    return true;
                }

                if ((child is Visual || child is Visual3D) && HasText(child, needle))
                {
                    return true;
                }
            }

            return false;
        }

        public int CountText(DependencyObject rootObject, string needle)
        {
            var count = 0;
            var children = VisualTreeHelper.GetChildrenCount(rootObject);
            for (var i = 0; i < children; i++)
            {
                var child = VisualTreeHelper.GetChild(rootObject, i);
                if (child is TextBlock text && text.Text.Contains(needle))
                {
                    count++;
                }

                if (child is Visual || child is Visual3D)
                {
                    count += CountText(child, needle);
                }
            }

            return count;
        }
    }
}
