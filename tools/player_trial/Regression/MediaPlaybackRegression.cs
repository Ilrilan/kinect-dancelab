// Regression/MediaPlaybackRegression.cs — сегмент «клавишное управление воспроизведением:
// старт R, пауза и плей Space, скорость 2.0 слайдером с двумя замерами, обратно 1.0,
// R-рестарт, конец трека (MediaEnded), Space на конце (quirk: Play с конца — должен
// рестартовать с нуля, ветка TogglePlay) и финальный Space» прогона media (T111f8sr,
// нарезка сценария прогона media на сегменты, specs/player/trial-architecture.md).
// Код перенесён слово в слово из MediaRegression.cs (T111f5a1); обращение к членам окна —
// через window, к журналу проверок — через checks.
using System;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Input;

namespace PlayerTrial
{
    /// <summary>Сегмент «клавишное управление воспроизведением» прогона media: рестарт R и
    /// пауза/плей Space, скорость 2.0 слайдером по двум замерам и обратно 1.0, R-рестарт,
    /// конец трека (MediaEnded), Space на конце — Play с конца рестартует с нуля (ветка
    /// TogglePlay), финальный Space ставит паузу (T23, specs/player/trial-sound.md, раздел 6).</summary>
    internal sealed class MediaPlaybackRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly CultureInfo inv;

        public MediaPlaybackRegression(MainWindow window, RegressionChecks checks, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.inv = inv;
        }

        public async Task Run()
        {
            window.SendKey(Key.R);
            await Task.Delay(300);
            checks.Say("шаг=старт(R) pos=" + window.Pos() + "s paused=" + window.paused + " duration=" + window.Dur());
            checks.Assert(window.media.Position.TotalSeconds < 1.0, "после старт-R позиция<1с", "pos=" + window.Pos() + "s");

            // пауза Space на 1.5 с
            window.SendKey(Key.Space);
            await Task.Delay(200);
            var pausedBySpace = window.paused;
            var pos2AtPause = window.viewsFeature.ViewCount == 2 && window.carrierState.Media2Ok ? window.media2.Position.TotalSeconds : double.NaN;
            await Task.Delay(1500);
            checks.Say("шаг=пауза(Space) pos=" + window.Pos() + "s paused=" + window.paused
                + (double.IsNaN(pos2AtPause) ? string.Empty : " pos2=" + window.media2.Position.TotalSeconds.ToString("0.000", inv)));
            checks.Assert(pausedBySpace, "Space ставит паузу", "paused=" + pausedBySpace);
            checks.Assert(window.media.Position.TotalSeconds >= 0.0 && window.paused, "позиция на паузе зафиксирована", "pos=" + window.Pos() + "s paused=" + window.paused);
            if (!double.IsNaN(pos2AtPause))
            {
                checks.Assert(window.paused && Math.Abs(window.media2.Position.TotalSeconds - pos2AtPause) < 0.02,
                    "пауза останавливает оба вида (S131)",
                    "pos2 на паузе=" + pos2AtPause.ToString("0.000", inv) + "s через 1.5с="
                    + window.media2.Position.TotalSeconds.ToString("0.000", inv) + "s");
            }

            // плей
            window.SendKey(Key.Space);
            await Task.Delay(300);
            checks.Say("шаг=плей(Space) pos=" + window.Pos() + "s paused=" + window.paused);
            checks.Assert(!window.paused, "Space снимает паузу", "paused=" + window.paused);

            // замер 1: прирост позиции за 1 с при скорости 1.0
            var a0 = window.media.Position.TotalSeconds;
            await Task.Delay(1000);
            var delta1 = window.media.Position.TotalSeconds - a0;
            checks.Say("замер1 скорость=1.0 delta=" + delta1.ToString("0.000", inv) + "s");

            // скорость 2.0 (слайдер программно), замер 2 за ту же стеночную 1 с
            window.debugPanel.SpeedSlider.Value = 2.0;
            await Task.Delay(200);
            checks.Say("шаг=скорость2.0 SpeedRatio=" + window.media.SpeedRatio.ToString("0.0", inv));
            var b0 = window.media.Position.TotalSeconds;
            await Task.Delay(1000);
            var delta2 = window.media.Position.TotalSeconds - b0;
            checks.Assert(window.media.SpeedRatio == 2.0, "SpeedRatio=2.0 на лету", "SpeedRatio=" + window.media.SpeedRatio.ToString("0.000", inv));
            var ratio = delta1 > 0.05 ? delta2 / delta1 : double.NaN;
            checks.Assert(!double.IsNaN(ratio) && ratio >= 1.5 && ratio <= 2.5,
                "скорость x2 по двум замерам",
                "delta1=" + delta1.ToString("0.000", inv) + "s delta2=" + delta2.ToString("0.000", inv) + "s ratio=" + ratio.ToString("0.00", inv));
            checks.Say("шаг=скорость2.0-замер2 delta=" + delta2.ToString("0.000", inv) + "s ratio=" + ratio.ToString("0.00", inv));

            // обратно 1.0
            window.debugPanel.SpeedSlider.Value = 1.0;
            await Task.Delay(200);
            checks.Say("шаг=скорость1.0 SpeedRatio=" + window.media.SpeedRatio.ToString("0.0", inv));
            checks.Assert(window.media.SpeedRatio == 1.0, "скорость вернулась к 1.0", "SpeedRatio=" + window.media.SpeedRatio.ToString("0.000", inv));

            // R-рестарт
            window.SendKey(Key.R);
            await Task.Delay(300);
            checks.Say("шаг=рестарт(R) pos=" + window.Pos() + "s paused=" + window.paused
                + (window.viewsFeature.ViewCount == 2 && window.carrierState.Media2Ok ? " pos2=" + window.media2.Position.TotalSeconds.ToString("0.000", inv) : string.Empty));
            checks.Assert(window.media.Position.TotalSeconds < 1.0, "после R-рестарта позиция<1с", "pos=" + window.Pos() + "s");
            if (window.viewsFeature.ViewCount == 2 && window.carrierState.Media2Ok)
            {
                checks.Assert(!window.paused && window.media2.Position.TotalSeconds < 1.0,
                    "«Сначала» ставит оба вида на ноль (S131)",
                    "paused=" + window.paused + ", pos2=" + window.media2.Position.TotalSeconds.ToString("0.000", inv) + "s");
            }

            // конец трека: MediaEnded ставит paused у конца
            var ended = await MainWindow.WaitFor(() => window.paused && MediaQuirks.IsAtEnd(window.media.Position, window.media.NaturalDuration), TimeSpan.FromSeconds(20));
            checks.Say("шаг=конецТрека pos=" + window.Pos() + "s paused=" + window.paused + " duration=" + window.Dur());
            checks.Assert(ended, "MediaEnded наступил", ended ? "paused=True у конца" : "таймаут 20 с, paused=" + window.paused + " pos=" + window.Pos() + "s");

            // Space на конце: quirk Play-с-конца — ветка TogglePlay должна рестартовать с нуля
            window.SendKey(Key.Space);
            await Task.Delay(300);
            checks.Say("шаг=Space-на-конце pos=" + window.Pos() + "s paused=" + window.paused);
            checks.Assert(window.media.Position.TotalSeconds < 1.0, "после MediaEnded+Space позиция<1с", "pos=" + window.Pos() + "s");

            await Task.Delay(1000);
            window.SendKey(Key.Space);
            await Task.Delay(200);
            checks.Say("шаг=пауза-после-рестарта(Space) pos=" + window.Pos() + "s paused=" + window.paused);
            checks.Assert(window.paused, "финальный Space ставит паузу", "paused=" + window.paused);
        }
    }
}
