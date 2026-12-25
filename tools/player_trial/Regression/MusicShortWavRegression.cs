// Regression/MusicShortWavRegression.cs — сегмент «музыка короче движения» прогона music
// (T111f8sr, нарезка сценария, specs/player/trial-sound.md, раздел 6, S4, T98c): регрессия
// готовит data/preview/music-short.wav (первые 3 секунды пьесы записи, TryWriteShortWav) и
// переоткрывает носитель с этим файлом; после конца файла итог не показан, время трека
// переросло длину файла и растёт, призрак идёт, пауза и продолжение действуют. Код перенесён
// слово в слово из Regression/MusicRegression.cs; обращение к членам окна — через window,
// к журналу проверок — через checks.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Input;
using DanceLab.Core.Flow;

namespace PlayerTrial
{
    /// <summary>Сегмент «музыка короче движения» прогона music (S4, T98c): короткий WAV из
    /// пьесы записи, конец файла без итога, часы трека перерастают файл, призрак идёт,
    /// пауза и продолжение — один Assert на все шаги.</summary>
    internal sealed class MusicShortWavRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly CultureInfo inv;

        public MusicShortWavRegression(MainWindow window, RegressionChecks checks, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.inv = inv;
        }

        public async Task Run()
        {
            string Clock() => window.ClockSeconds().ToString("0.000", inv);

            // метка кадра эталона в текущий момент часов трека: сумма направлений костей и корня —
            // число, меняющееся от позы к позе
            double FrameMark()
            {
                var f = window.TrackForChecks!.Sample(window.ClockSeconds());
                var sum = f.RootForward + f.RootSide + f.RootHeight;
                foreach (var b in f.Bones)
                {
                    sum += b;
                }

                return sum;
            }

            var step9 = new List<string>();
            var ok9 = true;
            void Check9(bool cond, string name, string detail)
            {
                step9.Add(name + "=" + (cond ? "да" : "НЕТ") + " (" + detail + ")");
                if (!cond)
                {
                    ok9 = false;
                }
            }

            var endedBefore9 = window.carrierState.MediaEndedCount;
            var shortPath9 = MainWindow.RepoPath("data/preview/music-short.wav");
            var made9 = window.CurrentMusicFileForChecks != null && MainWindow.TryWriteShortWav(window.CurrentMusicFileForChecks, shortPath9, 3.0);
            Check9(made9, "файл",
                made9 ? "data/preview/music-short.wav из " + window.CurrentMusicFileForChecks
                    : "не собран, музыка=" + (window.CurrentMusicFileForChecks ?? "нет"));
            if (made9)
            {
                checks.Say("шаг=короткаяМузыка файл=" + shortPath9 + " размер=" + new FileInfo(shortPath9).Length.ToString(inv) + "Б");
                // переоткрытие записи с тестовым файлом: тот же путь, что загрузка записи без видео
                window.HideFinalOverlay();
                window.Checks.SetMusicEnded(false);
                window.Checks.SetMediaOk(false); // часы трека на резерв, пока носитель не открылся
                window.restartState.FallbackClock.Restart();
                window.Checks.StagePlay(PlaySteps.Playing);
                window.media.Source = new Uri(shortPath9);
                window.media.Play();
                var opened9 = await MainWindow.WaitFor(() => window.MediaOkForChecks, TimeSpan.FromSeconds(5));
                Check9(opened9, "носитель открылся",
                    opened9 ? "mediaOk=True, duration=" + window.Dur() : "таймаут 5 с, mediaOk=False, source=" + window.media.Source);
                var ended9 = opened9 && await MainWindow.WaitFor(() => window.carrierState.MediaEndedCount > endedBefore9, TimeSpan.FromSeconds(5));
                Check9(ended9, "конец файла пришёл",
                    "mediaEnded=" + window.carrierState.MediaEndedCount.ToString(inv) + ", было=" + endedBefore9.ToString(inv));
                Check9(ended9 && !window.finalShown && window.carrierState.MusicEnded, "итога после конца файла нет",
                    "finalShown=" + window.finalShown + ", musicEnded=" + window.carrierState.MusicEnded);
                // часы трека должны перерости длину файла до измерений: конец файла мог прийти
                // раньше, чем часы дошли до 3 с (квирк чтения длительности, находка 18.12.2026:
                // MediaEnded при часах 0,611 с), — ждём условие до 12 с и только потом
                // измеряем рост часов и призрака; не дождались — отказ с числами
                var grew9 = ended9 && await MainWindow.WaitFor(() => window.ClockSeconds() > 3.0, TimeSpan.FromSeconds(12));
                Check9(grew9, "время трека переросло файл",
                    "clock=" + window.ClockSeconds().ToString("0.000", inv) + "s, файл=3.000s"
                    + (grew9 ? string.Empty : ": не перерос за 12 с"));
                if (grew9)
                {
                    var t0_9 = window.ClockSeconds();
                    var mark0_9 = FrameMark();
                    await Task.Delay(500);
                    var t1_9 = window.ClockSeconds();
                    var mark1_9 = FrameMark();
                    var lastT9 = window.TrackForChecks!.Frames[window.TrackForChecks.Frames.Count - 1].TSec;
                    Check9(t1_9 > t0_9, "время трека растёт",
                        "прирост=" + (t1_9 - t0_9).ToString("0.000", inv) + "s за 0.5с");
                    Check9(Math.Abs(mark1_9 - mark0_9) > 0.0001, "призрак идёт",
                        "mark0=" + mark0_9.ToString("0.0000", inv) + ", mark1=" + mark1_9.ToString("0.0000", inv));
                    Check9(!window.finalShown && t1_9 < lastT9, "итога до конца движения нет",
                        "finalShown=" + window.finalShown + ", clock=" + t1_9.ToString("0.000", inv)
                        + "s, эталон=" + lastT9.ToString("0.00", inv) + "s");
                    window.SendKey(Key.Space);
                    await Task.Delay(300);
                    var tPause9 = window.ClockSeconds();
                    await Task.Delay(500);
                    Check9(window.paused && Math.Abs(window.ClockSeconds() - tPause9) < 0.05, "пауза остановила часы",
                        "clock на паузе=" + tPause9.ToString("0.000", inv) + "s, через 0.5с="
                        + window.ClockSeconds().ToString("0.000", inv) + "s");
                    window.SendKey(Key.Space);
                    await Task.Delay(300);
                    Check9(!window.paused && window.ClockSeconds() > tPause9, "продолжение пустило часы",
                        "clock=" + window.ClockSeconds().ToString("0.000", inv) + "s, было на паузе="
                        + tPause9.ToString("0.000", inv) + "s");
                }
                else
                {
                    checks.Say("шаг=короткаяМузыка: часы трека не переросли файл за 12 с, измерения пропущены");
                }

                checks.Say("шаг=короткаяМузыка-итог clock=" + Clock() + "s finalShown=" + window.finalShown
                    + ": " + string.Join("; ", step9));
            }

            checks.Assert(ok9, "музыка короче движения: попытка не обрывается, часы трека идут, призрак идёт",
                (ok9 ? "все шаги: " : "не сошлось: ") + string.Join("; ", step9));
        }
    }
}
