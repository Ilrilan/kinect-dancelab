// Regression/MusicStageHalfRegression.cs — сегмент «подготовленный звук ступеней 0.5 и 2»
// прогона music (T111f8sr, нарезка сценария, specs/player/trial-sound.md, раздел 6, T106b):
// на ступени 0.5 звучит файл вариантов 0.5/mLO1.wav, носитель беззвучен и идёт со скоростью
// ступени, второй элемент следует за временем трека; пауза, продолжение и «Сначала» действуют
// на оба; на ступени 2 — файл 2/mLO1.wav. Код перенесён слово в слово из
// Regression/MusicRegression.cs; обращение к членам окна — через window, к журналу проверок —
// через checks.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Input;

namespace PlayerTrial
{
    /// <summary>Сегмент «подготовленный звук ступеней 0.5 и 2» прогона music (S9, T106b):
    /// файл вариантов ступени, скорость и беззвучность носителя, следование второго за временем
    /// трека, пауза, продолжение и «Сначала» на обеих ступенях.</summary>
    internal sealed class MusicStageHalfRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly CultureInfo inv;

        public MusicStageHalfRegression(MainWindow window, RegressionChecks checks, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.inv = inv;
        }

        public async Task Run(string v05Path, string v2Path)
        {
            // известное исходное состояние: рестарт с нуля на скорости 1 (носитель идёт),
            // затем смена скорости на лету — тот же путь, что в шаге «скорость 0.5» выше
            // автомат стоит на шаге Final итога: «Сначала» ведёт его строка Final | Restart в Playing, итог прячет действие (C0; прежде шаг ставила проверка)
            window.SendKey(Key.R);
            await Task.Delay(300);
            window.debugPanel.SpeedSlider.Value = 0.5;
            var applied05 = await MainWindow.WaitFor(() => window.carrierState.SpeedSoundFile == v05Path && window.carrierState.SpeedSoundOpened, TimeSpan.FromSeconds(5));
            checks.Say("шаг=ступень0.5 файл=" + (window.carrierState.SpeedSoundFile ?? "нет") + " muted=" + window.media.IsMuted
                + " speedRatio=" + window.media.SpeedRatio.ToString("0.00", inv)
                + " speedMediaRatio=" + window.speedMedia.SpeedRatio.ToString("0.00", inv)
                + " отказ=" + (window.carrierState.SpeedSoundFailMessage ?? "нет"));
            checks.Assert(applied05 && window.carrierState.SpeedSoundFile == v05Path, "ступень 0.5: открыт файл 0.5/mLO1.wav",
                applied05 ? "speedSound=" + window.carrierState.SpeedSoundFile : "таймаут 5 с, speedSound=" + (window.carrierState.SpeedSoundFile ?? "нет")
                    + ", отказ=" + (window.carrierState.SpeedSoundFailMessage ?? "нет")
                    + ", openEvents=" + window.carrierState.SpeedMediaOpenedCount.ToString(inv) + ", failEvents=" + window.carrierState.SpeedMediaFailedCount.ToString(inv));
            checks.Assert(Math.Abs(window.media.SpeedRatio - 0.5) <= 0.001, "ступень 0.5: скорость носителя 0.5",
                "SpeedRatio=" + window.media.SpeedRatio.ToString("0.000", inv));
            checks.Assert(window.media.IsMuted, "ступень 0.5: носитель беззвучен", "IsMuted=" + window.media.IsMuted);
            checks.Assert(Math.Abs(window.speedMedia.SpeedRatio - 1.0) <= 0.001, "ступень 0.5: второй играет со скоростью 1",
                "SpeedRatio=" + window.speedMedia.SpeedRatio.ToString("0.000", inv));

            // следование за временем трека: выдержка 0,7 с, как в шаге про скорость
            // (применение SpeedRatio звуковым трактом запаздывает), затем ряд по 100 мс;
            // расхождение v с t/0,5 не больше 0,1 с
            await Task.Delay(700);
            var row05 = new List<string>();
            var drift05 = double.NaN;
            for (var i = 0; i < 10; i++)
            {
                await Task.Delay(100);
                var v = window.speedMedia.Position.TotalSeconds;
                var t = window.ClockSeconds();
                drift05 = Math.Abs(v - t / 0.5);
                row05.Add("v=" + v.ToString("0.000", inv) + " t=" + t.ToString("0.000", inv)
                    + " расх=" + drift05.ToString("0.000", inv));
            }

            checks.Say("шаг=ступень0.5-ряд " + string.Join(" | ", row05));
            checks.Assert(drift05 <= 0.1, "ступень 0.5: второй следует за временем трека",
                "расхождение v и t/0.5=" + drift05.ToString("0.000", inv) + "s (допуск 0.1)");

            // пауза: второй на паузе — позиция не растёт за 0,5 с
            window.SendKey(Key.Space);
            await Task.Delay(200);
            var vPause05 = window.speedMedia.Position.TotalSeconds;
            await Task.Delay(500);
            checks.Say("шаг=ступень0.5-пауза v=" + window.speedMedia.Position.TotalSeconds.ToString("0.000", inv) + " paused=" + window.paused);
            checks.Assert(window.paused && Math.Abs(window.speedMedia.Position.TotalSeconds - vPause05) < 0.02,
                "ступень 0.5: пауза ставит второй элемент на паузу",
                "v на паузе=" + vPause05.ToString("0.000", inv) + "s через 0.5с="
                + window.speedMedia.Position.TotalSeconds.ToString("0.000", inv) + "s");

            // продолжение: второй снова играет и следует за временем трека
            window.SendKey(Key.Space);
            await Task.Delay(300);
            var vResume05 = window.speedMedia.Position.TotalSeconds;
            await Task.Delay(500);
            var vAfter05 = window.speedMedia.Position.TotalSeconds;
            var tAfter05 = window.ClockSeconds();
            checks.Say("шаг=ступень0.5-плей v=" + vAfter05.ToString("0.000", inv) + " t=" + tAfter05.ToString("0.000", inv) + " paused=" + window.paused);
            checks.Assert(!window.paused && vAfter05 > vResume05 && Math.Abs(vAfter05 - tAfter05 / 0.5) <= 0.1,
                "ступень 0.5: продолжение пускает второй за временем трека",
                "v=" + vAfter05.ToString("0.000", inv) + "s было на паузе=" + vResume05.ToString("0.000", inv)
                + "s, расхождение с t/0.5=" + Math.Abs(vAfter05 - tAfter05 / 0.5).ToString("0.000", inv) + "s");

            // «Сначала»: второй с нуля и играет
            void DrainDiag() // таймлайн «Сначала» (T106h): строки окна — в лог регрессии
            {
                foreach (var line in window.restartState.DiagLines)
                {
                    checks.Say(line);
                }

                window.restartState.DiagLines.Clear();
            }

            window.SendKey(Key.R);
            await Task.Delay(300);
            checks.Say("шаг=ступень0.5-R v=" + window.speedMedia.Position.TotalSeconds.ToString("0.000", inv) + " paused=" + window.paused
                + " clock=" + window.ClockSeconds().ToString("0.000", inv)
                + " mediaPos=" + window.media.Position.TotalSeconds.ToString("0.000", inv)
                + " mediaOk=" + window.carrierState.MediaOk
                + " mediaRatio=" + window.media.SpeedRatio.ToString("0.00", inv)
                + " speedOpened=" + window.carrierState.SpeedSoundOpened
                + " speedStep=" + window.carrierState.SpeedSoundStep.ToString("0.0", inv)
                + " speedRatio=" + window.speedMedia.SpeedRatio.ToString("0.00", inv)
                + " защита=" + window.restartState.ClockFixes.ToString(inv)
                + " dt=" + (window.opts.Regress != null ? window.restartState.DiagClock.Elapsed.TotalSeconds.ToString("0.000", inv) : "-"));
            checks.Assert(!window.paused && window.speedMedia.Position.TotalSeconds < 0.3, "ступень 0.5: «Сначала» возвращает второй на ноль",
                "v=" + window.speedMedia.Position.TotalSeconds.ToString("0.000", inv) + "s, paused=" + window.paused);
            DrainDiag();

            // ступень 2: то же с файлом 2/mLO1.wav (файл и следование за временем трека);
            // смена ступени на лету, без рестарта — носитель продолжает с того же места
            window.debugPanel.SpeedSlider.Value = 2.0;
            var applied2 = await MainWindow.WaitFor(() => window.carrierState.SpeedSoundFile == v2Path && window.carrierState.SpeedSoundOpened, TimeSpan.FromSeconds(5));
            checks.Say("шаг=ступень2 файл=" + (window.carrierState.SpeedSoundFile ?? "нет") + " отказ=" + (window.carrierState.SpeedSoundFailMessage ?? "нет"));
            checks.Assert(applied2 && window.carrierState.SpeedSoundFile == v2Path, "ступень 2: открыт файл 2/mLO1.wav",
                applied2 ? "speedSound=" + window.carrierState.SpeedSoundFile : "таймаут 5 с, speedSound=" + (window.carrierState.SpeedSoundFile ?? "нет")
                    + ", отказ=" + (window.carrierState.SpeedSoundFailMessage ?? "нет")
                    + ", openEvents=" + window.carrierState.SpeedMediaOpenedCount.ToString(inv) + ", failEvents=" + window.carrierState.SpeedMediaFailedCount.ToString(inv));
            await Task.Delay(700);
            var row2 = new List<string>();
            var drift2 = double.NaN;
            for (var i = 0; i < 10; i++)
            {
                await Task.Delay(100);
                var v = window.speedMedia.Position.TotalSeconds;
                var t = window.ClockSeconds();
                drift2 = Math.Abs(v - t / 2.0);
                row2.Add("v=" + v.ToString("0.000", inv) + " t=" + t.ToString("0.000", inv)
                    + " расх=" + drift2.ToString("0.000", inv));
            }

            checks.Say("шаг=ступень2-ряд " + string.Join(" | ", row2));
            DrainDiag();
            checks.Assert(drift2 <= 0.1, "ступень 2: второй следует за временем трека",
                "расхождение v и t/2=" + drift2.ToString("0.000", inv) + "s (допуск 0.1)");

            // пауза: второй на паузе — позиция не растёт за 0,5 с (то же, что на ступени 0.5)
            window.SendKey(Key.Space);
            await Task.Delay(200);
            var vPause2 = window.speedMedia.Position.TotalSeconds;
            await Task.Delay(500);
            checks.Say("шаг=ступень2-пауза v=" + window.speedMedia.Position.TotalSeconds.ToString("0.000", inv) + " paused=" + window.paused);
            checks.Assert(window.paused && Math.Abs(window.speedMedia.Position.TotalSeconds - vPause2) < 0.02,
                "ступень 2: пауза ставит второй элемент на паузу",
                "v на паузе=" + vPause2.ToString("0.000", inv) + "s через 0.5с="
                + window.speedMedia.Position.TotalSeconds.ToString("0.000", inv) + "s");

            // продолжение: второй снова играет и следует за временем трека (S9)
            window.SendKey(Key.Space);
            await Task.Delay(300);
            var vResume2 = window.speedMedia.Position.TotalSeconds;
            await Task.Delay(500);
            var vAfter2 = window.speedMedia.Position.TotalSeconds;
            var tAfter2 = window.ClockSeconds();
            checks.Say("шаг=ступень2-плей v=" + vAfter2.ToString("0.000", inv) + " t=" + tAfter2.ToString("0.000", inv) + " paused=" + window.paused);
            checks.Assert(!window.paused && vAfter2 > vResume2 && Math.Abs(vAfter2 - tAfter2 / 2.0) <= 0.1,
                "ступень 2: продолжение пускает второй за временем трека",
                "v=" + vAfter2.ToString("0.000", inv) + "s было на паузе=" + vResume2.ToString("0.000", inv)
                + "s, расхождение с t/2=" + Math.Abs(vAfter2 - tAfter2 / 2.0).ToString("0.000", inv) + "s");
        }
    }
}
