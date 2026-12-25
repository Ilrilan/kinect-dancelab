// Regression/DuoPlayFinalRegression.cs — сегмент «итог вдвоём: плашка «Совпадение», масштаб
// зон с видео, колонки итога, полоса финала, выход к трекам» прогона duo (trial-duel, T107e,
// T107f, T110y4, S140, S151, нарезка DuoRegression.cs, T111f8sr15,
// specs/player/trial-architecture.md): плашка «Совпадение» шапки скрыта вдвоём, верх призрака
// эталона в зоне не срезан краем холста; конец носителя показывает итог двумя колонками
// с именами и процентами; «Старт» и «К трекам» стоят в полосе итогов, целей жеста — две;
// выход в главное меню тем же путём, что кнопка «К трекам».
// Код перенесён слово в слово (T111f8sr15); обращение к членам окна — через window,
// к журналу проверок — через checks; помощник HasText переехал закрытым методом.
using System;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using DanceLab.Core.Flow;

namespace PlayerTrial
{
    /// <summary>Сегмент «итог вдвоём: плашка, масштаб зон, колонки итога, полоса финала,
    /// выход к трекам» прогона duo (T107e, T107f, T110y4, S140, S151).</summary>
    internal sealed class DuoPlayFinalRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly CultureInfo inv;

        public DuoPlayFinalRegression(MainWindow window, RegressionChecks checks, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.inv = inv;
        }

        public async Task Run()
        {
            // часть 4, T107f: плашка «Совпадение» шапки скрыта вдвоём, верх призрака эталона
            // в зоне не срезан краем холста и отстоит от верха не меньше чем на 4 пикселя
            // (запись с видео)
            var videoZoneLeftBounds = window.duoScreen.ZoneGhostLeft.ReferenceBounds();
            var videoZoneRightBounds = window.duoScreen.ZoneGhostRight.ReferenceBounds();
            checks.Say("шаг=плашка-и-масштаб plate=" + window.game.ScorePlateElement.Visibility
                + " верх-л=" + (videoZoneLeftBounds.IsEmpty ? "нет" : videoZoneLeftBounds.Top.ToString("0.0", inv))
                + " верх-п=" + (videoZoneRightBounds.IsEmpty ? "нет" : videoZoneRightBounds.Top.ToString("0.0", inv))
                + " высота-зоны=" + window.duoScreen.ZoneGhostLeft.ActualHeight.ToString("0.0", inv));
            checks.Assert(window.game.ScorePlateElement.Visibility == Visibility.Collapsed,
                "в игре вдвоём плашка «Совпадение» шапки скрыта",
                "plate=" + window.game.ScorePlateElement.Visibility);
            checks.Assert(!videoZoneLeftBounds.IsEmpty && !videoZoneRightBounds.IsEmpty
                        && videoZoneLeftBounds.Top >= 4 && videoZoneRightBounds.Top >= 4,
                "верх призрака эталона в зоне ниже верха холста не меньше чем на 4 пикселя (с видео)",
                "left=" + (videoZoneLeftBounds.IsEmpty ? "нет" : videoZoneLeftBounds.Top.ToString("0.0", inv))
                + ", right=" + (videoZoneRightBounds.IsEmpty ? "нет" : videoZoneRightBounds.Top.ToString("0.0", inv)));

            // итог вдвоём: естественный конец носителя — MediaEnded — FinishPlayback. Перемотку
            // не делать (правило опасной перемотки, T110ad6: три зависания 20.12.2026):
            // носитель 7 секунд кончается сам меньше чем через секунду после «6 секунд игры»
            var lastT = window.track!.Frames[window.track.Frames.Count - 1].TSec;
            var finished = await MainWindow.WaitFor(() => window.finalShown, TimeSpan.FromSeconds(10));
            checks.Say("шаг=итог finalShown=" + window.finalShown + " clock=" + window.ClockSeconds().ToString("0.00", inv)
                + " эталон=" + lastT.ToString("0.00", inv));
            checks.Assert(finished, "конец движения показывает итог вдвоём",
                "finalShown=" + window.finalShown + ", clock=" + window.ClockSeconds().ToString("0.00", inv)
                + ", эталон=" + lastT.ToString("0.00", inv));
            var leftTotal = (window.duoPlayers[0].LastScore!.Total01 * 100).ToString("0", inv) + "%";
            var rightTotal = (window.duoPlayers[1].LastScore!.Total01 * 100).ToString("0", inv) + "%";
            checks.Say("шаг=итог-колонки left=" + leftTotal + " (" + window.game.DuoColumnName(0) + ") right="
                + rightTotal + " (" + window.game.DuoColumnName(1) + ")");
            checks.Assert(!string.Equals(leftTotal, rightTotal, StringComparison.Ordinal)
                        && window.game.DuoColumnName(0) == "Аня" && window.game.DuoColumnName(1) == "Гость"
                        && window.game.DuoColumnBig(0) == leftTotal && window.game.DuoColumnBig(1) == rightTotal,
                "карточка итога содержит два имени и два различающихся итога",
                "left=" + window.game.DuoColumnName(0) + " " + window.game.DuoColumnBig(0)
                + ", right=" + window.game.DuoColumnName(1) + " " + window.game.DuoColumnBig(1));
            checks.Assert(HasText(window.game.Overlay, "Аня") && HasText(window.game.Overlay, "Гость")
                        && HasText(window.game.Overlay, leftTotal) && HasText(window.game.Overlay, rightTotal),
                "колонки итога показаны в оверлее",
                "Аня=" + HasText(window.game.Overlay, "Аня").ToString(inv)
                + ", Гость=" + HasText(window.game.Overlay, "Гость").ToString(inv)
                + ", left=" + HasText(window.game.Overlay, leftTotal).ToString(inv)
                + ", right=" + HasText(window.game.Overlay, rightTotal).ToString(inv));
            checks.Assert(HasText(window.final.FinalCard, "Аня") && HasText(window.final.FinalCard, leftTotal)
                        && HasText(window.final.FinalCard, rightTotal),
                "отладочная карточка показывает те же две колонки",
                "Аня=" + HasText(window.final.FinalCard, "Аня").ToString(inv)
                + ", left=" + HasText(window.final.FinalCard, leftTotal).ToString(inv)
                + ", right=" + HasText(window.final.FinalCard, rightTotal).ToString(inv));

            // T110y4: итоговая карточка с полосой из двух кнопок внизу (S151, редакция 3):
            // «Старт» и «К трекам» стоят в полосе итогов, кнопок 180 на 44 на карточке нет;
            // целей жеста на итогах — две кнопки полосы (больше целей на итогах не было);
            // нижняя полоса HUD на итогах скрыта, верхняя видна
            window.shell.UpdateLayout();
            checks.Assert(window.finalShown && window.game.FinalShown
                        && window.game.Bottom.Visibility == Visibility.Collapsed
                        && window.game.Top.Visibility == Visibility.Visible,
                "итог вдвоём скрывает нижнюю полосу HUD, верхняя видна",
                "final=" + window.finalShown + ", Bottom=" + window.game.Bottom.Visibility
                + ", Top=" + window.game.Top.Visibility);
            var duoFinalStart = MainWindow.FindButtonByText(window.game.FinalBandRoot!, "Старт");
            var duoFinalTracks = MainWindow.FindButtonByText(window.game.FinalBandRoot!, "К трекам");
            checks.Assert(duoFinalStart != null && duoFinalTracks != null,
                "итог вдвоём: «Старт» и «К трекам» найдены в полосе итогов",
                "старт=" + (duoFinalStart != null) + ", к-трекам=" + (duoFinalTracks != null));
            var duoFinalTargets = window.CollectPauseGestureTargets(); // реальный путь окна (S151)
            checks.Assert(duoFinalTargets.Count == 2,
                "целей жеста на итогах — две кнопки полосы",
                "целей=" + duoFinalTargets.Count);

            // выход в главное меню тем же путём, что кнопка «К трекам» финальной карточки (S140)
            duoFinalTracks!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            var backInMenu = await MainWindow.WaitFor(() => window.preGame.CurrentScreen == PreGameScreen.Menu && window.stage == Stage.PreGame, TimeSpan.FromSeconds(3));
            checks.Say("шаг=к-трекам screen=" + window.preGame.CurrentScreen + " stage=" + window.stage);
            checks.Assert(backInMenu, "выход в главное меню тем же путём, что кнопка «К трекам»",
                "screen=" + window.preGame.CurrentScreen + ", stage=" + window.stage);
        }

        private static bool HasText(DependencyObject rootObject, string needle) // по образцу регрессии pregame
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
    }
}
