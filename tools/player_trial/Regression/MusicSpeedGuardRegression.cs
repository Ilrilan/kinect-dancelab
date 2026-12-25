// Regression/MusicSpeedGuardRegression.cs — сегмент «защита часов «Сначала» и ступени без
// файла вариантов» прогона music (T111f8sr, нарезка сценария, specs/player/trial-sound.md):
// «Сначала» на ступени 2 — защита часов держит время трека на линии, второй на ноль;
// отладочный ползунок 0.7 и ступень 1 — второй закрыт, носитель звучит; смена скорости внутри
// окна защиты «Сначала» не возвращает часы назад (T106h, S10, S12, T106h2). Код перенесён
// слово в слово из Regression/MusicRegression.cs; обращение к членам окна — через window,
// к журналу проверок — через checks.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Input;

namespace PlayerTrial
{
    /// <summary>Сегмент «защита часов «Сначала» и ступени без файла» прогона music (T106h,
    /// S10, S12, T106h2): «Сначала» на ступени 2 держит часы на линии, ползунок 0.7 и ступень 1
    /// закрывают второй, смена скорости после «Сначала» не возвращает часы назад.</summary>
    internal sealed class MusicSpeedGuardRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly CultureInfo inv;

        public MusicSpeedGuardRegression(MainWindow window, RegressionChecks checks, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.inv = inv;
        }

        public async Task Run()
        {
            void DrainDiag() // таймлайн «Сначала» (T106h): строки окна — в лог регрессии
            {
                foreach (var line in window.restartState.DiagLines)
                {
                    checks.Say(line);
                }

                window.restartState.DiagLines.Clear();
            }

            // «Сначала» на ступени 2: после переоткрытия носитель может скачком уйти
            // вперёд на любой ступени (на 0.5 и на 2), защита часов возвращает часы
            // на линию раздела 4; проверка смотрит на конец ряда, когда скачок уже погашен
            window.SendKey(Key.R);
            var rowR2 = new List<string>();
            var clockLast = 0.0;
            for (var i = 0; i < 6; i++)
            {
                await Task.Delay(100);
                var clockR2 = window.ClockSeconds();
                clockLast = clockR2;
                rowR2.Add("dt=" + (window.opts.Regress != null ? window.restartState.DiagClock.Elapsed.TotalSeconds.ToString("0.000", inv) : "-")
                    + " clock=" + clockR2.ToString("0.000", inv)
                    + " mediaPos=" + window.media.Position.TotalSeconds.ToString("0.000", inv)
                    + " v=" + window.speedMedia.Position.TotalSeconds.ToString("0.000", inv)
                    + " защита=" + window.restartState.ClockFixes.ToString(inv));
            }

            var startUtcR2 = window.restartClockStartUtc;
            var lineR2 = startUtcR2 == DateTime.MinValue
                ? 0.0
                : (DateTime.UtcNow - startUtcR2).TotalSeconds * 2.0 + 0.12;
            var marginR2 = startUtcR2 == DateTime.MinValue ? 0.001 : 0.05;
            checks.Say("шаг=ступень2-R-ряд " + string.Join(" | ", rowR2));
            checks.Say("шаг=ступень2-R v=" + window.speedMedia.Position.TotalSeconds.ToString("0.000", inv) + " paused=" + window.paused
                + " clock=" + window.ClockSeconds().ToString("0.000", inv)
                + " mediaPos=" + window.media.Position.TotalSeconds.ToString("0.000", inv)
                + " mediaOk=" + window.carrierState.MediaOk
                + " mediaRatio=" + window.media.SpeedRatio.ToString("0.00", inv)
                + " speedOpened=" + window.carrierState.SpeedSoundOpened
                + " speedStep=" + window.carrierState.SpeedSoundStep.ToString("0.0", inv)
                + " speedRatio=" + window.speedMedia.SpeedRatio.ToString("0.00", inv)
                + " защита=" + window.restartState.ClockFixes.ToString(inv)
                + " dt=" + (window.opts.Regress != null ? window.restartState.DiagClock.Elapsed.TotalSeconds.ToString("0.000", inv) : "-"));
            checks.Assert(clockLast <= lineR2 + marginR2, "ступень 2: после «Сначала» защита часов держит время трека на линии",
                "clock=" + clockLast.ToString("0.000", inv) + " line=" + lineR2.ToString("0.000", inv)
                + " опережение clock-line=" + (clockLast - lineR2).ToString("0.000", inv)
                + "s (допуск " + marginR2.ToString("0.000", inv) + "), защита="
                + window.restartState.ClockFixes.ToString(inv));
            // «на ноль» на ступени 2 — линия часов трека после рестарта (v = t/2, S9):
            // порог clock < 2.0 ловит игнорирование «Сначала» (до R часы >5 с, после
            // рестарта ~0.9 с — запас больше чем вдвое), расхождение с линией — нерестарт второго
            var vR2 = window.speedMedia.Position.TotalSeconds;
            var tR2 = window.ClockSeconds();
            checks.Assert(!window.paused && tR2 < 2.0 && Math.Abs(vR2 - tR2 / 2.0) <= 0.1, "ступень 2: «Сначала» возвращает второй на ноль",
                "v=" + vR2.ToString("0.000", inv) + "s, clock=" + tR2.ToString("0.000", inv)
                + "s (порог 2.0), линия=" + (tR2 / 2.0).ToString("0.000", inv) + "s, расх="
                + Math.Abs(vR2 - tR2 / 2.0).ToString("0.000", inv) + "s (допуск 0.1), paused=" + window.paused);
            DrainDiag();

            // отладочный ползунок 0.7 (не ступень): второй закрыт, носитель звучит (S10)
            window.debugPanel.SpeedSlider.Value = 0.7;
            await Task.Delay(300);
            checks.Say("шаг=ползунок0.7 speedSound=" + (window.carrierState.SpeedSoundFile ?? "нет") + " muted=" + window.media.IsMuted);
            checks.Assert(window.carrierState.SpeedSoundFile == null && window.speedMedia.Source == null, "ползунок 0.7: второй закрыт",
                "speedSound=" + (window.carrierState.SpeedSoundFile ?? "нет") + ", source="
                + (window.speedMedia.Source == null ? "нет" : window.speedMedia.Source.ToString()));
            checks.Assert(!window.media.IsMuted, "ползунок 0.7: носитель звучит", "IsMuted=" + window.media.IsMuted);

            // ступень 1: второй закрыт, носитель звучит (S12)
            window.debugPanel.SpeedSlider.Value = 1.0;
            await Task.Delay(300);
            checks.Say("шаг=ступень1 speedSound=" + (window.carrierState.SpeedSoundFile ?? "нет") + " muted=" + window.media.IsMuted);
            checks.Assert(window.carrierState.SpeedSoundFile == null && window.speedMedia.Source == null, "ступень 1: второй закрыт",
                "speedSound=" + (window.carrierState.SpeedSoundFile ?? "нет") + ", source="
                + (window.speedMedia.Source == null ? "нет" : window.speedMedia.Source.ToString()));
            checks.Assert(!window.media.IsMuted, "ступень 1: носитель звучит", "IsMuted=" + window.media.IsMuted);
            DrainDiag(); // хвост двухсекундного окна «Сначала» (T106h)

            // T106h2: смена скорости внутри окна защиты «Сначала» — линия GuardRestartClock
            // считается с новой скоростью за всё время от нуля часов; при уменьшении скорости
            // линия становится ниже уже набранной позиции, и защита ложно возвращает носитель
            // назад (слышимый скачок музыки назад). R на ступени 1, через 1,0 с переход на
            // 0.5, ещё через 0,6 с замер: часы не прыгают назад и идут со скоростью 0.5
            window.SendKey(Key.R);
            await Task.Delay(1000);
            var t1h2 = window.ClockSeconds();
            window.debugPanel.SpeedSlider.Value = 0.5;
            await Task.Delay(600);
            var t2h2 = window.ClockSeconds();
            checks.Say("шаг=ступень1-R-скорость0.5 t1=" + t1h2.ToString("0.000", inv)
                + " t2=" + t2h2.ToString("0.000", inv)
                + " защита=" + window.restartState.ClockFixes.ToString(inv));
            checks.Assert(t2h2 >= t1h2 - 0.05, "часы трека не прыгают назад после смены скорости вслед за «Сначала»",
                "t1=" + t1h2.ToString("0.000", inv) + "s, t2=" + t2h2.ToString("0.000", inv) + "s (допуск назад 0.05)");
            checks.Assert(t2h2 <= t1h2 + 0.5 * 0.6 + 0.3, "часы трека идут вперёд с новой скоростью",
                "t2=" + t2h2.ToString("0.000", inv) + "s, граница=" + (t1h2 + 0.5 * 0.6 + 0.3).ToString("0.000", inv) + "s");
            window.debugPanel.SpeedSlider.Value = 1.0;
            await MainWindow.WaitFor(() => !window.media.IsMuted, TimeSpan.FromSeconds(5));
            checks.Say("шаг=возврат-ступень1 muted=" + window.media.IsMuted + " (ожидалось False)");
        }
    }
}
