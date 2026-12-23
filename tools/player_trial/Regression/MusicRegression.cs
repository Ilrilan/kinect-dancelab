// Regression/MusicRegression.cs — автоматическая проверка музыки и скорости звука (RunMusicRegression).
// Механический перенос из MainWindow.cs (T111f5a1, specs/player/trial-architecture.md,
// принципы 6 и 11): класс стал partial, члены переехали слово в слово, порядок сохранён.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.View;
using DanceLab.Voice;
using DuoSlotButtons = PlayerTrial.PreGameChrome.DuoSlotButtons;

namespace PlayerTrial
{
    internal sealed partial class MainWindow : Window
    {

        /// <summary>
        /// Регрессионный сценарий музыки записи без видео (specs/player/trial-sound.md, раздел 6, T91,
        /// --regress music), один запуск окна: носитель открылся (событие открытия) → есть звук и нет
        /// изображения → часы трека идут от носителя (расхождение не больше 0.05 с, время растёт) →
        /// призрак идёт (кадр эталона по времени трека меняется) → пауза держит позицию 0.5 с →
        /// продолжение с того же места → скорость 0.5 замедляет (прирост 0.5 с за 1 с, допуск 0.15) →
        /// перемотка времени к концу эталона завершает запись (итог показан, музыка на паузе).
        /// Каждый шаг пишет в лог data/preview/trial-regress-music.log время трека и позицию носителя;
        /// клавиши идут по реальному пути обработки окна (RaiseEvent PreviewKeyDown), слайдер —
        /// программно. Выход: окно закрывается, вердикт — в логе и статусе.
        /// </summary>
        private async Task RunMusicRegression()
        {
            var inv = CultureInfo.InvariantCulture;
            var log = new RegressionLog(RepoPath("data/preview/trial-regress-music.log"), TimeSpan.FromMinutes(10), () => Environment.Exit(0));
            var failures = new List<string>();
            void Say(string line) => log.Say(line);
            void Assert(bool ok, string name, string detail)
            {
                log.StepName = name;
                Say("ASSERT " + name + ": " + (ok ? "PASS" : "FAIL") + " (" + detail + ")");
                if (!ok)
                {
                    failures.Add(name + " (" + detail + ")");
                }
            }

            string Clock() => ClockSeconds().ToString("0.000", inv);
            string Pos() => media.Position.TotalSeconds.ToString("0.000", inv);

            // метка кадра эталона в текущий момент часов трека: сумма направлений костей и корня —
            // число, меняющееся от позы к позе
            double FrameMark()
            {
                var f = track!.Sample(ClockSeconds());
                var sum = f.RootForward + f.RootSide + f.RootHeight;
                foreach (var b in f.Bones)
                {
                    sum += b;
                }

                return sum;
            }

            Say("regress music: старт (seq=" + opts.Seq + ", no-sensor=" + opts.NoSensor + ")");
            try
            {
                if (track == null)
                {
                    throw new InvalidOperationException("эталон не загружен (track=null)");
                }

                // 1: носитель открылся (событие открытия пришло)
                var opened = await WaitFor(() => mediaOk, TimeSpan.FromSeconds(15));
                Assert(opened, "носитель открылся", opened
                    ? "mediaOk=True, duration=" + Dur()
                    : "таймаут 15 с, mediaOk=False, source=" + media.Source + ", HasAudio=" + media.HasAudio);

                // 2: есть звук и нет изображения
                Assert(media.HasAudio && !media.HasVideo, "есть звук и нет изображения",
                    "HasAudio=" + media.HasAudio + ", HasVideo=" + media.HasVideo);

                // старт с нуля — известное исходное состояние (позиция 0, идёт)
                SendKey(Key.R);
                await Task.Delay(300);
                Say("шаг=старт(R) clock=" + Clock() + "s pos=" + Pos() + "s paused=" + paused);

                // 3: часы трека идут от носителя: расхождение не больше 0.05 с, время растёт
                var clock0 = ClockSeconds();
                await Task.Delay(500);
                var clock1 = ClockSeconds();
                var pos1 = media.Position.TotalSeconds;
                Assert(clock1 > clock0 && Math.Abs(clock1 - pos1) <= 0.05, "часы трека идут от носителя",
                    "clock=" + Clock() + "s pos=" + Pos() + "s расхождение=" + Math.Abs(clock1 - pos1).ToString("0.000", inv) + "s");

                // 4: призрак идёт: кадр эталона по времени трека меняется
                var mark0 = FrameMark();
                var t0 = ClockSeconds();
                await Task.Delay(700);
                var mark1 = FrameMark();
                var t1 = ClockSeconds();
                Say("шаг=призрак кадр0 t=" + t0.ToString("0.000", inv) + "s mark=" + mark0.ToString("0.0000", inv)
                    + " | кадр1 t=" + t1.ToString("0.000", inv) + "s mark=" + mark1.ToString("0.0000", inv));
                Assert(t1 > t0 && Math.Abs(mark1 - mark0) > 0.0001, "призрак идёт: кадр эталона меняется",
                    "mark0=" + mark0.ToString("0.0000", inv) + " (t=" + t0.ToString("0.000", inv) + "s) mark1="
                    + mark1.ToString("0.0000", inv) + " (t=" + t1.ToString("0.000", inv) + "s)");

                // 5: пауза останавливает музыку: позиция не меняется за 0.5 с
                SendKey(Key.Space);
                await Task.Delay(200);
                var posAtPause = media.Position.TotalSeconds;
                await Task.Delay(500);
                Say("шаг=пауза(Space) pos=" + Pos() + "s paused=" + paused);
                Assert(paused && Math.Abs(media.Position.TotalSeconds - posAtPause) < 0.02, "пауза останавливает музыку",
                    "pos на паузе=" + posAtPause.ToString("0.000", inv) + "s через 0.5с=" + Pos() + "s");

                // 6: продолжение идёт с того же места
                SendKey(Key.Space);
                await Task.Delay(300);
                Say("шаг=плей(Space) pos=" + Pos() + "s paused=" + paused);
                Assert(!paused && media.Position.TotalSeconds >= posAtPause - 0.001, "продолжение идёт с того же места",
                    "pos=" + Pos() + "s было на паузе=" + posAtPause.ToString("0.000", inv) + "s");

                // 7: скорость 0.5 действует: за 1 с позиция носителя растёт на 0.5 с (допуск 0.15).
                // Выдержка 700 мс после ползунка: применение SpeedRatio звуковым трактом Windows
                // может запаздывать до ~0.5 с, замер начатый раньше ловит старую скорость.
                // Всю паузу (около 1.7 с) пишем позицию каждые 100 мс — ряд в лог для диагноза.
                speedSlider.Value = 0.5;
                Say("шаг=скорость0.5 SpeedRatio=" + media.SpeedRatio.ToString("0.0", inv));
                var row = new List<string>();
                double s0 = 0, s1 = 0;
                for (var i = 0; i < 17; i++)
                {
                    await Task.Delay(100);
                    var pos = media.Position.TotalSeconds;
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

                Say("шаг=скорость0.5-ряд pos=" + string.Join(" ", row));
                var delta = s1 - s0;
                Say("шаг=скорость0.5-замер delta=" + delta.ToString("0.000", inv) + "s за 1 с");
                Assert(delta >= 0.35 && delta <= 0.65, "скорость 0.5 действует",
                    "delta=" + delta.ToString("0.000", inv) + "s за 1 с (ожидалось 0.5±0.15)");
                speedSlider.Value = 1.0;
                await Task.Delay(200);

                // 8: конец движения завершает запись: перемотка времени к концу эталона —
                // итог показан и музыка на паузе (тот же путь, что конец видео, T91)
                var lastT = track.Frames[track.Frames.Count - 1].TSec;
                Say("шаг=перемотка-к-концу-эталона t=" + lastT.ToString("0.00", inv) + "s duration=" + Dur());
                media.Position = TimeSpan.FromSeconds(Math.Max(0.0, lastT - 0.5));
                var finished = await WaitFor(() => finalShown && paused, TimeSpan.FromSeconds(10));
                Say("шаг=конецДвижения clock=" + Clock() + "s pos=" + Pos() + "s paused=" + paused
                    + " finalShown=" + finalShown);
                Assert(finished, "конец движения завершает запись",
                    finished
                        ? "итог показан, paused=True, clock=" + Clock() + "s, эталон=" + lastT.ToString("0.00", inv) + "s"
                        : "таймаут 10 с, finalShown=" + finalShown + ", paused=" + paused + ", pos=" + Pos() + "s");

                // 10+: подготовленный звук игровых ступеней (specs/player/trial-sound.md, раздел 6,
                // T106b): на ступени 0.5 звучит файл вариантов 0.5/mLO1.wav, носитель
                // беззвучен и идёт со скоростью ступени, второй элемент следует за временем трека
                // (S9); пауза, продолжение и «Сначала» действуют на оба; на ступени 2 — файл
                // 2/mLO1.wav; на отладочном ползунке 0.7 и на ступени 1 второй закрыт, носитель
                // звучит. Позиция v файла вариантов ступени s содержит исходник в точке v·s
                // (вариант растянут 1/s и играет со скоростью 1), поэтому следование — это
                // v = t/s; эквивалентная проверка S9: |v·s − t| ≤ 0,1 с. Файлы готовит
                // music_speed.py (render --only mLO1,mLO5)
                var v05Path = Path.Combine(RepoRoot(), "data", "derived", "music-speed", "0.5", "mLO1.wav");
                var v2Path = Path.Combine(RepoRoot(), "data", "derived", "music-speed", "2", "mLO1.wav");
                var variantsReady = File.Exists(v05Path) && File.Exists(v2Path);
                Assert(variantsReady, "файл вариантов готов",
                    variantsReady
                        ? "0.5/mLO1.wav и 2/mLO1.wav на месте"
                        : "нет data/derived/music-speed/{0.5,2}/mLO1.wav; подготовка из корня репозитория: "
                          + "PYTHONIOENCODING=utf-8 tools/aist_import/.venv/Scripts/python.exe tools/aist_import/music_speed.py render --only mLO1,mLO5 --jobs 4");
                if (variantsReady)
                {
                    // известное исходное состояние: рестарт с нуля на скорости 1 (носитель идёт),
                    // затем смена скорости на лету — тот же путь, что в шаге «скорость 0.5» выше
                    // автомат стоит на шаге Final итога: «Сначала» ведёт его строка Final | Restart в Playing, итог прячет действие (C0; прежде шаг ставила проверка)
                    SendKey(Key.R);
                    await Task.Delay(300);
                    speedSlider.Value = 0.5;
                    var applied05 = await WaitFor(() => speedSoundFile == v05Path && speedSoundOpened, TimeSpan.FromSeconds(5));
                    Say("шаг=ступень0.5 файл=" + (speedSoundFile ?? "нет") + " muted=" + media.IsMuted
                        + " speedRatio=" + media.SpeedRatio.ToString("0.00", inv)
                        + " speedMediaRatio=" + speedMedia.SpeedRatio.ToString("0.00", inv)
                        + " отказ=" + (speedSoundFailMessage ?? "нет"));
                    Assert(applied05 && speedSoundFile == v05Path, "ступень 0.5: открыт файл 0.5/mLO1.wav",
                        applied05 ? "speedSound=" + speedSoundFile : "таймаут 5 с, speedSound=" + (speedSoundFile ?? "нет")
                            + ", отказ=" + (speedSoundFailMessage ?? "нет")
                            + ", openEvents=" + speedMediaOpenedCount.ToString(inv) + ", failEvents=" + speedMediaFailedCount.ToString(inv));
                    Assert(Math.Abs(media.SpeedRatio - 0.5) <= 0.001, "ступень 0.5: скорость носителя 0.5",
                        "SpeedRatio=" + media.SpeedRatio.ToString("0.000", inv));
                    Assert(media.IsMuted, "ступень 0.5: носитель беззвучен", "IsMuted=" + media.IsMuted);
                    Assert(Math.Abs(speedMedia.SpeedRatio - 1.0) <= 0.001, "ступень 0.5: второй играет со скоростью 1",
                        "SpeedRatio=" + speedMedia.SpeedRatio.ToString("0.000", inv));

                    // следование за временем трека: выдержка 0,7 с, как в шаге про скорость
                    // (применение SpeedRatio звуковым трактом запаздывает), затем ряд по 100 мс;
                    // расхождение v с t/0,5 не больше 0,1 с
                    await Task.Delay(700);
                    var row05 = new List<string>();
                    var drift05 = double.NaN;
                    for (var i = 0; i < 10; i++)
                    {
                        await Task.Delay(100);
                        var v = speedMedia.Position.TotalSeconds;
                        var t = ClockSeconds();
                        drift05 = Math.Abs(v - t / 0.5);
                        row05.Add("v=" + v.ToString("0.000", inv) + " t=" + t.ToString("0.000", inv)
                            + " расх=" + drift05.ToString("0.000", inv));
                    }

                    Say("шаг=ступень0.5-ряд " + string.Join(" | ", row05));
                    Assert(drift05 <= 0.1, "ступень 0.5: второй следует за временем трека",
                        "расхождение v и t/0.5=" + drift05.ToString("0.000", inv) + "s (допуск 0.1)");

                    // пауза: второй на паузе — позиция не растёт за 0,5 с
                    SendKey(Key.Space);
                    await Task.Delay(200);
                    var vPause05 = speedMedia.Position.TotalSeconds;
                    await Task.Delay(500);
                    Say("шаг=ступень0.5-пауза v=" + speedMedia.Position.TotalSeconds.ToString("0.000", inv) + " paused=" + paused);
                    Assert(paused && Math.Abs(speedMedia.Position.TotalSeconds - vPause05) < 0.02,
                        "ступень 0.5: пауза ставит второй элемент на паузу",
                        "v на паузе=" + vPause05.ToString("0.000", inv) + "s через 0.5с="
                        + speedMedia.Position.TotalSeconds.ToString("0.000", inv) + "s");

                    // продолжение: второй снова играет и следует за временем трека
                    SendKey(Key.Space);
                    await Task.Delay(300);
                    var vResume05 = speedMedia.Position.TotalSeconds;
                    await Task.Delay(500);
                    var vAfter05 = speedMedia.Position.TotalSeconds;
                    var tAfter05 = ClockSeconds();
                    Say("шаг=ступень0.5-плей v=" + vAfter05.ToString("0.000", inv) + " t=" + tAfter05.ToString("0.000", inv) + " paused=" + paused);
                    Assert(!paused && vAfter05 > vResume05 && Math.Abs(vAfter05 - tAfter05 / 0.5) <= 0.1,
                        "ступень 0.5: продолжение пускает второй за временем трека",
                        "v=" + vAfter05.ToString("0.000", inv) + "s было на паузе=" + vResume05.ToString("0.000", inv)
                        + "s, расхождение с t/0.5=" + Math.Abs(vAfter05 - tAfter05 / 0.5).ToString("0.000", inv) + "s");

                    // «Сначала»: второй с нуля и играет
                    void DrainDiag() // таймлайн «Сначала» (T106h): строки окна — в лог регрессии
                    {
                        foreach (var line in restartDiagLines)
                        {
                            Say(line);
                        }

                        restartDiagLines.Clear();
                    }

                    SendKey(Key.R);
                    await Task.Delay(300);
                    Say("шаг=ступень0.5-R v=" + speedMedia.Position.TotalSeconds.ToString("0.000", inv) + " paused=" + paused
                        + " clock=" + ClockSeconds().ToString("0.000", inv)
                        + " mediaPos=" + media.Position.TotalSeconds.ToString("0.000", inv)
                        + " mediaOk=" + mediaOk
                        + " mediaRatio=" + media.SpeedRatio.ToString("0.00", inv)
                        + " speedOpened=" + speedSoundOpened
                        + " speedStep=" + speedSoundStep.ToString("0.0", inv)
                        + " speedRatio=" + speedMedia.SpeedRatio.ToString("0.00", inv)
                        + " защита=" + restartClockFixes.ToString(inv)
                        + " dt=" + (opts.Regress != null ? restartDiagClock.Elapsed.TotalSeconds.ToString("0.000", inv) : "-"));
                    Assert(!paused && speedMedia.Position.TotalSeconds < 0.3, "ступень 0.5: «Сначала» возвращает второй на ноль",
                        "v=" + speedMedia.Position.TotalSeconds.ToString("0.000", inv) + "s, paused=" + paused);
                    DrainDiag();

                    // ступень 2: то же с файлом 2/mLO1.wav (файл и следование за временем трека);
                    // смена ступени на лету, без рестарта — носитель продолжает с того же места
                    speedSlider.Value = 2.0;
                    var applied2 = await WaitFor(() => speedSoundFile == v2Path && speedSoundOpened, TimeSpan.FromSeconds(5));
                    Say("шаг=ступень2 файл=" + (speedSoundFile ?? "нет") + " отказ=" + (speedSoundFailMessage ?? "нет"));
                    Assert(applied2 && speedSoundFile == v2Path, "ступень 2: открыт файл 2/mLO1.wav",
                        applied2 ? "speedSound=" + speedSoundFile : "таймаут 5 с, speedSound=" + (speedSoundFile ?? "нет")
                            + ", отказ=" + (speedSoundFailMessage ?? "нет")
                            + ", openEvents=" + speedMediaOpenedCount.ToString(inv) + ", failEvents=" + speedMediaFailedCount.ToString(inv));
                    await Task.Delay(700);
                    var row2 = new List<string>();
                    var drift2 = double.NaN;
                    for (var i = 0; i < 10; i++)
                    {
                        await Task.Delay(100);
                        var v = speedMedia.Position.TotalSeconds;
                        var t = ClockSeconds();
                        drift2 = Math.Abs(v - t / 2.0);
                        row2.Add("v=" + v.ToString("0.000", inv) + " t=" + t.ToString("0.000", inv)
                            + " расх=" + drift2.ToString("0.000", inv));
                    }

                    Say("шаг=ступень2-ряд " + string.Join(" | ", row2));
                    DrainDiag();
                    Assert(drift2 <= 0.1, "ступень 2: второй следует за временем трека",
                        "расхождение v и t/2=" + drift2.ToString("0.000", inv) + "s (допуск 0.1)");

                    // пауза: второй на паузе — позиция не растёт за 0,5 с (то же, что на ступени 0.5)
                    SendKey(Key.Space);
                    await Task.Delay(200);
                    var vPause2 = speedMedia.Position.TotalSeconds;
                    await Task.Delay(500);
                    Say("шаг=ступень2-пауза v=" + speedMedia.Position.TotalSeconds.ToString("0.000", inv) + " paused=" + paused);
                    Assert(paused && Math.Abs(speedMedia.Position.TotalSeconds - vPause2) < 0.02,
                        "ступень 2: пауза ставит второй элемент на паузу",
                        "v на паузе=" + vPause2.ToString("0.000", inv) + "s через 0.5с="
                        + speedMedia.Position.TotalSeconds.ToString("0.000", inv) + "s");

                    // продолжение: второй снова играет и следует за временем трека (S9)
                    SendKey(Key.Space);
                    await Task.Delay(300);
                    var vResume2 = speedMedia.Position.TotalSeconds;
                    await Task.Delay(500);
                    var vAfter2 = speedMedia.Position.TotalSeconds;
                    var tAfter2 = ClockSeconds();
                    Say("шаг=ступень2-плей v=" + vAfter2.ToString("0.000", inv) + " t=" + tAfter2.ToString("0.000", inv) + " paused=" + paused);
                    Assert(!paused && vAfter2 > vResume2 && Math.Abs(vAfter2 - tAfter2 / 2.0) <= 0.1,
                        "ступень 2: продолжение пускает второй за временем трека",
                        "v=" + vAfter2.ToString("0.000", inv) + "s было на паузе=" + vResume2.ToString("0.000", inv)
                        + "s, расхождение с t/2=" + Math.Abs(vAfter2 - tAfter2 / 2.0).ToString("0.000", inv) + "s");

                    // «Сначала» на ступени 2: после переоткрытия носитель может скачком уйти
                    // вперёд на любой ступени (на 0.5 и на 2), защита часов возвращает часы
                    // на линию раздела 4; проверка смотрит на конец ряда, когда скачок уже погашен
                    SendKey(Key.R);
                    var rowR2 = new List<string>();
                    var clockLast = 0.0;
                    for (var i = 0; i < 6; i++)
                    {
                        await Task.Delay(100);
                        var clockR2 = ClockSeconds();
                        clockLast = clockR2;
                        rowR2.Add("dt=" + (opts.Regress != null ? restartDiagClock.Elapsed.TotalSeconds.ToString("0.000", inv) : "-")
                            + " clock=" + clockR2.ToString("0.000", inv)
                            + " mediaPos=" + media.Position.TotalSeconds.ToString("0.000", inv)
                            + " v=" + speedMedia.Position.TotalSeconds.ToString("0.000", inv)
                            + " защита=" + restartClockFixes.ToString(inv));
                    }

                    var startUtcR2 = restartClockStartUtc;
                    var lineR2 = startUtcR2 == DateTime.MinValue
                        ? 0.0
                        : (DateTime.UtcNow - startUtcR2).TotalSeconds * 2.0 + 0.12;
                    var marginR2 = startUtcR2 == DateTime.MinValue ? 0.001 : 0.05;
                    Say("шаг=ступень2-R-ряд " + string.Join(" | ", rowR2));
                    Say("шаг=ступень2-R v=" + speedMedia.Position.TotalSeconds.ToString("0.000", inv) + " paused=" + paused
                        + " clock=" + ClockSeconds().ToString("0.000", inv)
                        + " mediaPos=" + media.Position.TotalSeconds.ToString("0.000", inv)
                        + " mediaOk=" + mediaOk
                        + " mediaRatio=" + media.SpeedRatio.ToString("0.00", inv)
                        + " speedOpened=" + speedSoundOpened
                        + " speedStep=" + speedSoundStep.ToString("0.0", inv)
                        + " speedRatio=" + speedMedia.SpeedRatio.ToString("0.00", inv)
                        + " защита=" + restartClockFixes.ToString(inv)
                        + " dt=" + (opts.Regress != null ? restartDiagClock.Elapsed.TotalSeconds.ToString("0.000", inv) : "-"));
                    Assert(clockLast <= lineR2 + marginR2, "ступень 2: после «Сначала» защита часов держит время трека на линии",
                        "clock=" + clockLast.ToString("0.000", inv) + " line=" + lineR2.ToString("0.000", inv)
                        + " опережение clock-line=" + (clockLast - lineR2).ToString("0.000", inv)
                        + "s (допуск " + marginR2.ToString("0.000", inv) + "), защита="
                        + restartClockFixes.ToString(inv));
                    // «на ноль» на ступени 2 — линия часов трека после рестарта (v = t/2, S9):
                    // порог clock < 2.0 ловит игнорирование «Сначала» (до R часы >5 с, после
                    // рестарта ~0.9 с — запас больше чем вдвое), расхождение с линией — нерестарт второго
                    var vR2 = speedMedia.Position.TotalSeconds;
                    var tR2 = ClockSeconds();
                    Assert(!paused && tR2 < 2.0 && Math.Abs(vR2 - tR2 / 2.0) <= 0.1, "ступень 2: «Сначала» возвращает второй на ноль",
                        "v=" + vR2.ToString("0.000", inv) + "s, clock=" + tR2.ToString("0.000", inv)
                        + "s (порог 2.0), линия=" + (tR2 / 2.0).ToString("0.000", inv) + "s, расх="
                        + Math.Abs(vR2 - tR2 / 2.0).ToString("0.000", inv) + "s (допуск 0.1), paused=" + paused);
                    DrainDiag();

                    // отладочный ползунок 0.7 (не ступень): второй закрыт, носитель звучит (S10)
                    speedSlider.Value = 0.7;
                    await Task.Delay(300);
                    Say("шаг=ползунок0.7 speedSound=" + (speedSoundFile ?? "нет") + " muted=" + media.IsMuted);
                    Assert(speedSoundFile == null && speedMedia.Source == null, "ползунок 0.7: второй закрыт",
                        "speedSound=" + (speedSoundFile ?? "нет") + ", source="
                        + (speedMedia.Source == null ? "нет" : speedMedia.Source.ToString()));
                    Assert(!media.IsMuted, "ползунок 0.7: носитель звучит", "IsMuted=" + media.IsMuted);

                    // ступень 1: второй закрыт, носитель звучит (S12)
                    speedSlider.Value = 1.0;
                    await Task.Delay(300);
                    Say("шаг=ступень1 speedSound=" + (speedSoundFile ?? "нет") + " muted=" + media.IsMuted);
                    Assert(speedSoundFile == null && speedMedia.Source == null, "ступень 1: второй закрыт",
                        "speedSound=" + (speedSoundFile ?? "нет") + ", source="
                        + (speedMedia.Source == null ? "нет" : speedMedia.Source.ToString()));
                    Assert(!media.IsMuted, "ступень 1: носитель звучит", "IsMuted=" + media.IsMuted);
                    DrainDiag(); // хвост двухсекундного окна «Сначала» (T106h)

                    // T106h2: смена скорости внутри окна защиты «Сначала» — линия GuardRestartClock
                    // считается с новой скоростью за всё время от нуля часов; при уменьшении скорости
                    // линия становится ниже уже набранной позиции, и защита ложно возвращает носитель
                    // назад (слышимый скачок музыки назад). R на ступени 1, через 1,0 с переход на
                    // 0.5, ещё через 0,6 с замер: часы не прыгают назад и идут со скоростью 0.5
                    SendKey(Key.R);
                    await Task.Delay(1000);
                    var t1h2 = ClockSeconds();
                    speedSlider.Value = 0.5;
                    await Task.Delay(600);
                    var t2h2 = ClockSeconds();
                    Say("шаг=ступень1-R-скорость0.5 t1=" + t1h2.ToString("0.000", inv)
                        + " t2=" + t2h2.ToString("0.000", inv)
                        + " защита=" + restartClockFixes.ToString(inv));
                    Assert(t2h2 >= t1h2 - 0.05, "часы трека не прыгают назад после смены скорости вслед за «Сначала»",
                        "t1=" + t1h2.ToString("0.000", inv) + "s, t2=" + t2h2.ToString("0.000", inv) + "s (допуск назад 0.05)");
                    Assert(t2h2 <= t1h2 + 0.5 * 0.6 + 0.3, "часы трека идут вперёд с новой скоростью",
                        "t2=" + t2h2.ToString("0.000", inv) + "s, граница=" + (t1h2 + 0.5 * 0.6 + 0.3).ToString("0.000", inv) + "s");
                    speedSlider.Value = 1.0;
                    await WaitFor(() => !media.IsMuted, TimeSpan.FromSeconds(5));
                    Say("шаг=возврат-ступень1 muted=" + media.IsMuted + " (ожидалось False)");
                }

                // 9: музыка короче движения (S4, T98c, specs/player/trial-sound.md, раздел 6, девятая
                // проверка): регрессия готовит data/preview/music-short.wav (первые 3 секунды пьесы
                // записи) и открывает носитель заново с этим файлом; после конца файла итог не показан,
                // время трека переросло длину файла и растёт, призрак идёт; итог не показан, пока время
                // трека меньше времени последнего кадра эталона; пауза остановила часы трека,
                // продолжение пустило. Один Assert на все шаги (девять проверок у регрессии);
                // проход занимает около 6 с, лимит 10 с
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

                var endedBefore9 = mediaEndedCount;
                var shortPath9 = RepoPath("data/preview/music-short.wav");
                var made9 = currentMusicFile != null && TryWriteShortWav(currentMusicFile, shortPath9, 3.0);
                Check9(made9, "файл",
                    made9 ? "data/preview/music-short.wav из " + currentMusicFile
                        : "не собран, музыка=" + (currentMusicFile ?? "нет"));
                if (made9)
                {
                    Say("шаг=короткаяМузыка файл=" + shortPath9 + " размер=" + new FileInfo(shortPath9).Length.ToString(inv) + "Б");
                    // переоткрытие записи с тестовым файлом: тот же путь, что загрузка записи без видео
                    HideFinalOverlay();
                    Checks.SetMusicEnded(false);
                    Checks.SetMediaOk(false); // часы трека на резерв, пока носитель не открылся
                    fallbackClock.Restart();
                    Checks.StagePlay(PlaySteps.Playing);
                    media.Source = new Uri(shortPath9);
                    media.Play();
                    var opened9 = await WaitFor(() => mediaOk, TimeSpan.FromSeconds(5));
                    Check9(opened9, "носитель открылся",
                        opened9 ? "mediaOk=True, duration=" + Dur() : "таймаут 5 с, mediaOk=False, source=" + media.Source);
                    var ended9 = opened9 && await WaitFor(() => mediaEndedCount > endedBefore9, TimeSpan.FromSeconds(5));
                    Check9(ended9, "конец файла пришёл",
                        "mediaEnded=" + mediaEndedCount.ToString(inv) + ", было=" + endedBefore9.ToString(inv));
                    Check9(ended9 && !finalShown && musicEnded, "итога после конца файла нет",
                        "finalShown=" + finalShown + ", musicEnded=" + musicEnded);
                    // часы трека должны перерости длину файла до измерений: конец файла мог прийти
                    // раньше, чем часы дошли до 3 с (квирк чтения длительности, находка 18.12.2026:
                    // MediaEnded при часах 0,611 с), — ждём условие до 12 с и только потом
                    // измеряем рост часов и призрака; не дождались — отказ с числами
                    var grew9 = ended9 && await WaitFor(() => ClockSeconds() > 3.0, TimeSpan.FromSeconds(12));
                    Check9(grew9, "время трека переросло файл",
                        "clock=" + ClockSeconds().ToString("0.000", inv) + "s, файл=3.000s"
                        + (grew9 ? string.Empty : ": не перерос за 12 с"));
                    if (grew9)
                    {
                        var t0_9 = ClockSeconds();
                        var mark0_9 = FrameMark();
                        await Task.Delay(500);
                        var t1_9 = ClockSeconds();
                        var mark1_9 = FrameMark();
                        var lastT9 = track!.Frames[track.Frames.Count - 1].TSec;
                        Check9(t1_9 > t0_9, "время трека растёт",
                            "прирост=" + (t1_9 - t0_9).ToString("0.000", inv) + "s за 0.5с");
                        Check9(Math.Abs(mark1_9 - mark0_9) > 0.0001, "призрак идёт",
                            "mark0=" + mark0_9.ToString("0.0000", inv) + ", mark1=" + mark1_9.ToString("0.0000", inv));
                        Check9(!finalShown && t1_9 < lastT9, "итога до конца движения нет",
                            "finalShown=" + finalShown + ", clock=" + t1_9.ToString("0.000", inv)
                            + "s, эталон=" + lastT9.ToString("0.00", inv) + "s");
                        SendKey(Key.Space);
                        await Task.Delay(300);
                        var tPause9 = ClockSeconds();
                        await Task.Delay(500);
                        Check9(paused && Math.Abs(ClockSeconds() - tPause9) < 0.05, "пауза остановила часы",
                            "clock на паузе=" + tPause9.ToString("0.000", inv) + "s, через 0.5с="
                            + ClockSeconds().ToString("0.000", inv) + "s");
                        SendKey(Key.Space);
                        await Task.Delay(300);
                        Check9(!paused && ClockSeconds() > tPause9, "продолжение пустило часы",
                            "clock=" + ClockSeconds().ToString("0.000", inv) + "s, было на паузе="
                            + tPause9.ToString("0.000", inv) + "s");
                    }
                    else
                    {
                        Say("шаг=короткаяМузыка: часы трека не переросли файл за 12 с, измерения пропущены");
                    }

                    Say("шаг=короткаяМузыка-итог clock=" + Clock() + "s finalShown=" + finalShown
                        + ": " + string.Join("; ", step9));
                }

                Assert(ok9, "музыка короче движения: попытка не обрывается, часы трека идут, призрак идёт",
                    (ok9 ? "все шаги: " : "не сошлось: ") + string.Join("; ", step9));
            }
            catch (Exception ex)
            {
                Say("ASSERT сценарий упал: FAIL (" + ex.GetType().Name + ": " + ex.Message + ")");
                failures.Add("исключение: " + ex.GetType().Name + ": " + ex.Message);
            }

            log.Dispose();
            Say("RESULT: " + (failures.Count == 0 ? "PASS" : "FAIL: " + string.Join("; ", failures)));
            SetStatus(failures.Count == 0
                ? "Регресс music: PASS."
                : "Регресс music: FAIL — " + failures[0]);
            Close();
        }


        /// <summary>
        /// Тестовый WAV укороченной музыки (T98c, specs/player/trial-sound.md, раздел 6): из исходного
        /// файла пьесы блок RIFF «fmt » копируется целиком, из блока «data» берутся первые seconds
        /// секунд (кратно blockAlign), размеры блоков пересчитываются; прочие блоки (LIST, fact) не
        /// переносятся — для несжатого WAV достаточны fmt и data. Собрано — true; исходник не RIFF/WAVE
        /// или ошибка записи — false, тогда проверка 9 фиксирует несостоявшуюся подготовку файла.
        /// </summary>
        private static bool TryWriteShortWav(string sourcePath, string targetPath, double seconds)
        {
            try
            {
                var bytes = File.ReadAllBytes(sourcePath);
                if (bytes.Length < 12
                    || System.Text.Encoding.ASCII.GetString(bytes, 0, 4) != "RIFF"
                    || System.Text.Encoding.ASCII.GetString(bytes, 8, 4) != "WAVE")
                {
                    return false;
                }

                byte[]? fmt = null;
                byte[]? data = null;
                var offset = 12;
                while (offset + 8 <= bytes.Length && (fmt == null || data == null))
                {
                    var id = System.Text.Encoding.ASCII.GetString(bytes, offset, 4);
                    var size = BitConverter.ToInt32(bytes, offset + 4);
                    if (size < 0 || offset + 8 + size > bytes.Length)
                    {
                        return false;
                    }

                    if (id == "fmt ")
                    {
                        fmt = new byte[size];
                        Array.Copy(bytes, offset + 8, fmt, 0, size);
                    }
                    else if (id == "data")
                    {
                        data = new byte[size];
                        Array.Copy(bytes, offset + 8, data, 0, size);
                    }

                    offset += 8 + size + (size & 1); // блоки выровнены по слову
                }

                if (fmt == null || data == null || fmt.Length < 16)
                {
                    return false;
                }

                var byteRate = BitConverter.ToInt32(fmt, 8);    // байт за секунду
                var blockAlign = BitConverter.ToInt16(fmt, 12); // один кадр всех каналов
                if (byteRate <= 0 || blockAlign <= 0)
                {
                    return false;
                }

                var take = (int)Math.Min((long)byteRate * (long)seconds, data.Length);
                take -= take % blockAlign; // не резать кадр посередине
                if (take <= 0)
                {
                    return false;
                }

                using var writer = new BinaryWriter(new FileStream(targetPath, FileMode.Create, FileAccess.Write));
                writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
                writer.Write(4 + 8 + fmt.Length + (fmt.Length & 1) + 8 + take + (take & 1));
                writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVE"));
                writer.Write(System.Text.Encoding.ASCII.GetBytes("fmt "));
                writer.Write(fmt.Length);
                writer.Write(fmt);
                if ((fmt.Length & 1) == 1)
                {
                    writer.Write((byte)0);
                }

                writer.Write(System.Text.Encoding.ASCII.GetBytes("data"));
                writer.Write(take);
                writer.Write(data, 0, take);
                if ((take & 1) == 1)
                {
                    writer.Write((byte)0);
                }

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
