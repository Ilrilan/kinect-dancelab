// Regression/UiStartRegression.cs — сегмент «старт: видео, рестарт R, скорость и «Кадр»»
// прогона ui (T111f8sr, нарезка сценария прогона ui на сегменты, specs/player/trial-architecture.md):
// код перенесён слово в слово из UiRegression.cs (T111f5a1); обращение к членам окна — через
// window, к журналу проверок — через checks.
using System;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Input;

namespace PlayerTrial
{
    /// <summary>Сегмент «старт прогона: видео, рестарт R, скорость и «Кадр»» прогона ui:
    /// видео открылось (при двух ракурсах второй носитель тоже), рестарт R возвращает
    /// известное исходное состояние, скорость 1.5 и «Кадр» 2.0 заданы слайдерами (S50-S51).</summary>
    internal sealed class UiStartRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly CultureInfo inv;

        public UiStartRegression(MainWindow window, RegressionChecks checks, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.inv = inv;
        }

        public async Task Run()
        {
            // старт: открыть видео и рестарт с нуля — известное исходное состояние (позиция 0, идёт)
            var opened = await MainWindow.WaitFor(() => window.carrierState.MediaOk, TimeSpan.FromSeconds(15));
            checks.Assert(opened, "видео открылось", opened ? "mediaOk=True, duration=" + window.Dur() : "таймаут 15 с, mediaOk=False");
            if (window.viewsFeature.ViewCount == 2)
            {
                // два ракурса (T109zb): носитель второго вида открыт до шагов отката и отсчёта
                var openedUi2 = await MainWindow.WaitFor(() => window.carrierState.Media2Ok, TimeSpan.FromSeconds(15));
                checks.Assert(openedUi2, "второй носитель открылся (--views 2)", openedUi2
                    ? "media2Ok=True, файл=" + Path.GetFileName(window.carrierState.CurrentVideoFile2 ?? string.Empty)
                    : "таймаут 15 с, media2Ok=False, source=" + window.media2.Source);
            }

            window.SendKey(Key.R);
            await Task.Delay(300);
            checks.Say("шаг=старт(R) pos=" + window.Pos() + "s paused=" + window.paused
                + (window.viewsFeature.ViewCount == 2 && window.carrierState.Media2Ok ? " pos2=" + window.media2.Position.TotalSeconds.ToString("0.000", inv) : string.Empty));
            checks.Assert(window.media.Position.TotalSeconds < 1.0, "после старт-R позиция<1с", "pos=" + window.Pos() + "s");

            // скорость 1.5 и «Кадр» x2 слайдерами
            window.debugPanel.SpeedSlider.Value = 1.5;
            window.debugPanel.ZoomSlider.Value = 2.0;
            await Task.Delay(300);
            checks.Say("шаг=скорость1.5-кадр2.0 speedFactor=" + window.speedFactor.ToString("0.0", inv)
                + " zoom=" + Math.Round(window.debugPanel.ZoomSlider.Value, 1).ToString("0.0", inv));
            checks.Assert(window.speedFactor == 1.5, "скорость 1.5 задана слайдером", "speedFactor=" + window.speedFactor.ToString("0.0", inv));
            checks.Assert(Math.Round(window.debugPanel.ZoomSlider.Value, 1) == 2.0, "«Кадр» 2.0 задан слайдером", "zoom=" + Math.Round(window.debugPanel.ZoomSlider.Value, 1).ToString("0.0", inv));
        }
    }
}
