// Regression/MusicPlaybackRegression.cs — сегмент «носитель музыки записи» прогона music
// (T111f8sr, нарезка сценария, specs/player/trial-architecture.md): носитель открылся (событие
// открытия), есть звук и нет изображения, часы трека идут от носителя, призрак идёт, пауза
// держит позицию, продолжение с того же места, скорость 0.5 замедляет, перемотка к концу
// эталона завершает запись. Код перенесён слово в слово из Regression/MusicRegression.cs;
// обращение к членам окна — через window, к журналу проверок — через checks.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Input;

namespace PlayerTrial
{
    /// <summary>Сегмент «носитель музыки записи» прогона music: открытие, звук без изображения,
    /// часы трека от носителя, призрак, пауза, продолжение, скорость 0.5, конец движения
    /// завершает запись (specs/player/trial-sound.md, раздел 6, T91).</summary>
    internal sealed class MusicPlaybackRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly CultureInfo inv;

        public MusicPlaybackRegression(MainWindow window, RegressionChecks checks, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.inv = inv;
        }

        public async Task Run()
        {
            string Clock() => window.ClockSeconds().ToString("0.000", inv);
            string Pos() => window.media.Position.TotalSeconds.ToString("0.000", inv);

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

            // 1: носитель открылся (событие открытия пришло)
            var opened = await MainWindow.WaitFor(() => window.MediaOkForChecks, TimeSpan.FromSeconds(15));
            checks.Assert(opened, "носитель открылся", opened
                ? "mediaOk=True, duration=" + window.Dur()
                : "таймаут 15 с, mediaOk=False, source=" + window.media.Source + ", HasAudio=" + window.media.HasAudio);

            // 2: есть звук и нет изображения
            checks.Assert(window.media.HasAudio && !window.media.HasVideo, "есть звук и нет изображения",
                "HasAudio=" + window.media.HasAudio + ", HasVideo=" + window.media.HasVideo);

            // старт с нуля — известное исходное состояние (позиция 0, идёт)
            window.SendKey(Key.R);
            await Task.Delay(300);
            checks.Say("шаг=старт(R) clock=" + Clock() + "s pos=" + Pos() + "s paused=" + window.paused);

            // 3: часы трека идут от носителя: расхождение не больше 0.05 с, время растёт
            var clock0 = window.ClockSeconds();
            await Task.Delay(500);
            var clock1 = window.ClockSeconds();
            var pos1 = window.media.Position.TotalSeconds;
            checks.Assert(clock1 > clock0 && Math.Abs(clock1 - pos1) <= 0.05, "часы трека идут от носителя",
                "clock=" + Clock() + "s pos=" + Pos() + "s расхождение=" + Math.Abs(clock1 - pos1).ToString("0.000", inv) + "s");

            // 4: призрак идёт: кадр эталона по времени трека меняется
            var mark0 = FrameMark();
            var t0 = window.ClockSeconds();
            await Task.Delay(700);
            var mark1 = FrameMark();
            var t1 = window.ClockSeconds();
            checks.Say("шаг=призрак кадр0 t=" + t0.ToString("0.000", inv) + "s mark=" + mark0.ToString("0.0000", inv)
                + " | кадр1 t=" + t1.ToString("0.000", inv) + "s mark=" + mark1.ToString("0.0000", inv));
            checks.Assert(t1 > t0 && Math.Abs(mark1 - mark0) > 0.0001, "призрак идёт: кадр эталона меняется",
                "mark0=" + mark0.ToString("0.0000", inv) + " (t=" + t0.ToString("0.000", inv) + "s) mark1="
                + mark1.ToString("0.0000", inv) + " (t=" + t1.ToString("0.000", inv) + "s)");

            // 5: пауза останавливает музыку: позиция не меняется за 0.5 с
            window.SendKey(Key.Space);
            await Task.Delay(200);
            var posAtPause = window.media.Position.TotalSeconds;
            await Task.Delay(500);
            checks.Say("шаг=пауза(Space) pos=" + Pos() + "s paused=" + window.paused);
            checks.Assert(window.paused && Math.Abs(window.media.Position.TotalSeconds - posAtPause) < 0.02, "пауза останавливает музыку",
                "pos на паузе=" + posAtPause.ToString("0.000", inv) + "s через 0.5с=" + Pos() + "s");

            // 6: продолжение идёт с того же места
            window.SendKey(Key.Space);
            await Task.Delay(300);
            checks.Say("шаг=плей(Space) pos=" + Pos() + "s paused=" + window.paused);
            checks.Assert(!window.paused && window.media.Position.TotalSeconds >= posAtPause - 0.001, "продолжение идёт с того же места",
                "pos=" + Pos() + "s было на паузе=" + posAtPause.ToString("0.000", inv) + "s");

            // 7: скорость 0.5 действует: за 1 с позиция носителя растёт на 0.5 с (допуск 0.15).
            // Выдержка 700 мс после ползунка: применение SpeedRatio звуковым трактом Windows
            // может запаздывать до ~0.5 с, замер начатый раньше ловит старую скорость.
            // Всю паузу (около 1.7 с) пишем позицию каждые 100 мс — ряд в лог для диагноза.
            window.speedSlider.Value = 0.5;
            checks.Say("шаг=скорость0.5 SpeedRatio=" + window.media.SpeedRatio.ToString("0.0", inv));
            var row = new List<string>();
            double s0 = 0, s1 = 0;
            for (var i = 0; i < 17; i++)
            {
                await Task.Delay(100);
                var pos = window.media.Position.TotalSeconds;
                row.Add(pos.ToString("0.000", inv));
                if (i == 6)
                {
                    s0 = pos; // точка отсчёта: 700 мс после установки ползунка
                }

                if (i == 16)
                {
                    s1 = pos; // конец замера: 1000 мс после точки отсчёта
                }
            }

            checks.Say("шаг=скорость0.5-ряд pos=" + string.Join(" ", row));
            var delta = s1 - s0;
            checks.Say("шаг=скорость0.5-замер delta=" + delta.ToString("0.000", inv) + "s за 1 с");
            checks.Assert(delta >= 0.35 && delta <= 0.65, "скорость 0.5 действует",
                "delta=" + delta.ToString("0.000", inv) + "s за 1 с (ожидалось 0.5±0.15)");
            window.speedSlider.Value = 1.0;
            await Task.Delay(200);

            // 8: конец движения завершает запись: перемотка времени к концу эталона —
            // итог показан и музыка на паузе (тот же путь, что конец видео, T91)
            var lastT = window.TrackForChecks!.Frames[window.TrackForChecks.Frames.Count - 1].TSec;
            checks.Say("шаг=перемотка-к-концу-эталона t=" + lastT.ToString("0.00", inv) + "s duration=" + window.Dur());
            window.media.Position = TimeSpan.FromSeconds(Math.Max(0.0, lastT - 0.5));
            var finished = await MainWindow.WaitFor(() => window.finalShown && window.paused, TimeSpan.FromSeconds(10));
            checks.Say("шаг=конецДвижения clock=" + Clock() + "s pos=" + Pos() + "s paused=" + window.paused
                + " finalShown=" + window.finalShown);
            checks.Assert(finished, "конец движения завершает запись",
                finished
                    ? "итог показан, paused=True, clock=" + Clock() + "s, эталон=" + lastT.ToString("0.00", inv) + "s"
                    : "таймаут 10 с, finalShown=" + window.finalShown + ", paused=" + window.paused + ", pos=" + Pos() + "s");
        }
    }
}
