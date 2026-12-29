// Regression/UiStartGateRegression.cs — сегмент «ожидание начальной позы» прогона ui
// (T111f8sr, нарезка сценария прогона ui на сегменты, specs/player/architecture.md):
// T109n (S104, S105, S133, T109zg): «Старт» при суррогате сессии открывает ожидание
// начальной позы вместо отсчёта, стойка не-начальной позы за 2 секунды не запускает
// отсчёт и даёт подсказку по конечностям, кадр track.Sample(0), удержанный время
// удержания из настроек, запускает отсчёт и пуск с нуля, «Сначала» (R) открывает
// ожидание заново, «К трекам» выходит из ожидания. Код перенесён слово в слово
// из UiRegression.cs (T111f5a1); обращение к членам окна — через window, к журналу
// проверок — через checks, к статическим помощникам окна — через MainWindow.
using System;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>Сегмент «ожидание начальной позы» прогона ui (T109n): старт через
    /// ожидание, стойка не-начальной позы, удержание кадра Sample(0), «Сначала»
    /// заново, «К трекам» и повторный «Старт».</summary>
    internal sealed class UiStartGateRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly CultureInfo inv;

        public UiStartGateRegression(MainWindow window, RegressionChecks checks, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.inv = inv;
        }

        public async Task Run()
        {
            // T109n: ожидание начальной позы (S104, S105): «Старт» при сенсорной сессии
            // открывает ожидание вместо отсчёта; кадр, равный track.Sample(0), удержанный
            // время удержания из настроек (T110v, T110ae4), запускает отсчёт, а за полсекунды
            // до него — ещё нет; стойка не-начальной позы за 2 секунды не запускает;
            // «К трекам» выходит из ожидания. Сенсора в регрессии нет: суррогат сессии и кадр игрока —
            // startGateDemoFrame, как stopPoseDemoFrame у позы остановки.
            // Блок идёт на записи без видео и музыки (T109zg): носитель — резервные часы,
            // тот случай, где ожидание раньше позволяло часам идти и призраку танцевать;
            // дальше по сценарию запись opts.Seq открывается заново (блок показа)
            window.LoadRecord("gLO_sFM_cAll_d14_mLO1_ch09");
            await Task.Delay(300);
            checks.Assert(!window.carrierState.VideoOk, "запись блока ожидания без видео",
                "videoOk=" + window.carrierState.VideoOk + ", mediaOk=" + window.carrierState.MediaOk);
            window.debugPanel.CountdownBox.SelectedIndex = 0; // полный отсчёт попытки 3-2-1 после выхода из ожидания
            var gateStartButton = MainWindow.FindButtonByText(window.game.Bottom, "Старт");
            checks.Assert(gateStartButton != null, "кнопка «Старт» найдена перед ожиданием позы",
                "кнопка=" + (gateStartButton != null));
            window.startGateSessionDemo = true; // суррогат сессии: ожидание открывается без сенсора (T109zg)
            window.startGateDemoFrame = null; // человека в кадре нет: StartGateWanted держит суррогат сессии
                                        // (основание ожидания), подсказку «Войдите в кадр целиком» ставит тик;
                                        // фикстура «не начальной позы» ниже — кадр эталона из середины
                                        // танца (T109lk), стойка StopPoseDemo в мёртвой зоне не годится
            gateStartButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            await Task.Delay(300);
            checks.Assert(window.startGate && window.paused && window.media.Position.TotalSeconds <= 0.5,
                "«Старт» при суррогате сессии открывает ожидание начальной позы",
                "gate=" + window.startGate + ", paused=" + window.paused + ", pos=" + window.Pos() + "s");
            checks.Assert(!window.game.StopPoseHoldVisible,
                "в ожидании начальной позы индикатор скрыт",
                "виден=" + window.game.StopPoseHoldVisible + ", gate=" + window.startGate);
            checks.Assert(window.game.StartGateRoot.Visibility == Visibility.Visible,
                "экран ожидания начальной позы показан", "Root=" + window.game.StartGateRoot.Visibility);
            window.startGateDemoFrame = null; // человека в кадре нет: подсказку ставит тик ожидания
            await Task.Delay(300);
            checks.Assert(window.game.StartGateHintText == "Войдите в кадр целиком",
                "без человека в кадре подсказка «Войдите в кадр целиком»",
                "подсказка=" + window.game.StartGateHintText);
            checks.Assert(window.countdownRemaining == 0,
                "отсчёт во время ожидания не идёт", "осталось=" + window.countdownRemaining.ToString(inv));

            // поза из середины танца — не начальная: среднее отклонение больше мёртвой зоны,
            // за 2 секунды отсчёт не запускается. Стойка StopPoseDemo не годится: её среднее
            // в мёртвой зоне, правило «встал» (S104: среднее и покрытие) честно закрывает
            // ожидание отсчётом, несовпадение подсказкой отдельной конечности не мешает
            // (находка T109lk: gate=False, осталось=2 на прогоне 03:03)
            window.startGateDemoFrame = window.track!.Sample(window.TrackDurationSec() * 0.5);
            await Task.Delay(2000);
            checks.Assert(window.startGate && window.countdownRemaining == 0,
                "поза не в начальной стойке за 2 секунды не запускает отсчёт",
                "gate=" + window.startGate + ", осталось=" + window.countdownRemaining.ToString(inv));
            checks.Assert(window.game.StartGateHintText.Length > 0 && window.game.StartGateHintText != "Войдите в кадр целиком",
                "подсказка ожидания называет несовпадающие конечности",
                "подсказка=" + window.game.StartGateHintText);
            checks.Assert(window.ClockSeconds() == 0,
                "часы трека в ожидании стоят на нуле при носителе-резерве (S104, T109zg)",
                "clock=" + window.ClockSeconds().ToString("0.000", inv) + ", gate=" + window.startGate);
            if (window.viewsFeature.ViewCount == 2)
            {
                // призрак второго вида у записи без видео (S133, T109zg): показан, кадры
                // эталона на месте, проекция внутри холста — раньше кадр замерал на запасном
                // виде, посчитанном для панели 0x0 первого рендера, и рисовал мимо холста
                window.shell.UpdateLayout();
                checks.Assert(window.secondGhost.Visibility == Visibility.Visible
                        && window.secondViewPanel.Visibility == Visibility.Visible
                        && window.track != null && window.track.Frames.Count > 0,
                    "без видео при двух ракурсах призрак второго вида показан с кадрами эталона",
                    "призрак=" + window.secondGhost.Visibility + ", панель=" + window.secondViewPanel.Visibility
                    + ", кадров=" + (window.track?.Frames.Count ?? 0).ToString(inv));
                var secondBounds = window.secondGhost.ReferenceBounds();
                checks.Assert(!secondBounds.IsEmpty && secondBounds.Left >= -2.0 && secondBounds.Top >= -2.0
                        && secondBounds.Right <= window.secondGhost.ActualWidth + 2.0
                        && secondBounds.Bottom <= window.secondGhost.ActualHeight + 2.0,
                    "призрак второго вида проецируется в панель, а не мимо холста",
                    "bounds=" + secondBounds.ToString(inv) + ", холст="
                    + window.secondGhost.ActualWidth.ToString("0", inv)
                    + "x" + window.secondGhost.ActualHeight.ToString("0", inv));
                checks.Assert(window.media2.Visibility == Visibility.Collapsed,
                    "без видео носитель второго вида свёрнут, осталась одна вторая сцена (S1, T109ze-a)",
                    "media2=" + window.media2.Visibility);
                checks.Assert(window.secondViewPanel.Height > 0
                        && window.secondViewPanel.Height <= window.ghostPanel.ActualHeight * 0.9 + 0.5,
                    "окно второго вида не выше 90 процентов высоты панели сцены (S5)",
                    "окно=" + window.secondViewPanel.Height.ToString("0", inv)
                    + ", панель=" + window.ghostPanel.ActualHeight.ToString("0", inv));
            }

            // кадр, равный track.Sample(0): за секунду до времени удержания из настроек —
            // ещё нет (T110v, T110ae4), удержанное время удержания — обычный отсчёт
            // попытки. Удержание идёт по настоящим часам: предел ожидания
            // не меньше 8 секунд (правило T110v)
            window.startGateDemoFrame = window.track!.Sample(0);
            await Task.Delay(Math.Max(0, (int)(window.settingsState.Tuning.HoldSec * 1000.0) - 1000)); // HoldSec из настроек минус секунда
            checks.Assert(window.startGate && window.countdownRemaining == 0,
                "кадр Sample(0) за секунду до времени удержания из настроек отсчёт не запускает",
                "gate=" + window.startGate + ", осталось=" + window.countdownRemaining.ToString(inv));
            var gateCountdown = await MainWindow.WaitFor(() => window.countdownRemaining > 0, TimeSpan.FromSeconds(8));
            checks.Assert(gateCountdown && !window.startGate,
                "кадр Sample(0), удержанный время удержания из настроек, запускает отсчёт",
                "осталось=" + window.countdownRemaining.ToString(inv) + ", gate=" + window.startGate);
            checks.Assert(window.game.StartGateRoot.Visibility == Visibility.Collapsed,
                "экран ожидания закрыт с началом отсчёта", "Root=" + window.game.StartGateRoot.Visibility);
            var gateStarted = await MainWindow.WaitFor(() => !window.paused, TimeSpan.FromSeconds(8));
            checks.Assert(gateStarted && window.media.Position.TotalSeconds < 1.0,
                "после отсчёта попытка стартовала с нуля", "paused=" + window.paused + ", pos=" + window.Pos() + "s");

            // «Сначала» (R) посреди танца открывает ожидание заново: носитель на нуле,
            // отсчёта нет (S104: ожидание и отсчёт идут с начала)
            window.startGateDemoFrame = StopPoseDemo.Pose();
            window.SendKey(Key.R);
            await Task.Delay(300);
            checks.Assert(window.startGate && window.paused && window.media.Position.TotalSeconds <= 0.5 && window.countdownRemaining == 0,
                "«Сначала» посреди танца открывает ожидание начальной позы",
                "gate=" + window.startGate + ", paused=" + window.paused + ", pos=" + window.Pos()
                + "s, осталось=" + window.countdownRemaining.ToString(inv));

            // «К трекам» (кнопка шапки) — выход из ожидания (S104)
            var gateTracksButton = MainWindow.FindButtonByText(window.game.Top, "К трекам");
            checks.Assert(gateTracksButton != null, "кнопка «К трекам» в шапке найдена",
                "кнопка=" + (gateTracksButton != null));
            gateTracksButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            await Task.Delay(300);
            checks.Assert(!window.startGate && window.stage == Stage.PreGame && window.game.StartGateRoot.Visibility == Visibility.Collapsed,
                "«К трекам» выходит из ожидания начальной позы",
                "gate=" + window.startGate + ", stage=" + window.stage + ", Root=" + window.game.StartGateRoot.Visibility);

            // возврат в игру тем же путём, что карточка записи: «Старт» → ожидание → отсчёт → пуск
            window.ShowPreGame(false);
            window.startGateDemoFrame = window.track!.Sample(0);
            window.StartAttempt(); // программный вход попытки, как у «Старта» карточки: шаг и строку flow пишет автомат (C0)
            var gateCountdown2 = await MainWindow.WaitFor(() => window.countdownRemaining > 0, TimeSpan.FromSeconds(8)); // удержание из настроек (T110v, T110ae4)
            checks.Assert(gateCountdown2 && !window.startGate,
                "после «К трекам» «Старт» снова идёт через ожидание",
                "осталось=" + window.countdownRemaining.ToString(inv) + ", gate=" + window.startGate);
            var gateStarted2 = await MainWindow.WaitFor(() => !window.paused, TimeSpan.FromSeconds(8));
            checks.Assert(gateStarted2 && window.media.Position.TotalSeconds < 1.0,
                "повторный пуск после ожидания идёт с нуля", "paused=" + window.paused + ", pos=" + window.Pos() + "s");
            window.startGateDemoFrame = null; // суррогат сессии снят: дальше ожидания нет
            window.startGateSessionDemo = false;
            checks.Assert(!window.startGate, "ожидание закрыто после пуска", "gate=" + window.startGate);
            window.debugPanel.CountdownBox.SelectedIndex = 2; // ступень «Отсчёт» возвращена
        }
    }
}
