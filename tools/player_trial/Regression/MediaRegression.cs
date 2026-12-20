// Regression/MediaRegression.cs — автоматическая проверка носителей (RunMediaRegression).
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
        /// Регрессионный сценарий медиа-quirks MediaElement (T23, аудит P2.13, --regress media), один запуск
        /// окна: открытие видео и звуковая дорожка (specs/player/trial-sound.md, раздел 6, T91) → старт
        /// (R с нуля, чтобы конец трека не наступил посреди сценария) → пауза Space на 1.5 с →
        /// плей → скорость 2.0 слайдером на 1 с (два замера позиции против замера при 1.0) → обратно 1.0 →
        /// R-рестарт → конец трека (MediaEnded) → Space на конце (quirk: Play с конца — должен рестартовать
        /// с нуля, ветка TogglePlay) → 1 с → Space (пауза) → скриншот data/preview/trial-regress-media.png.
        /// Каждый шаг пишет в лог data/preview/trial-regress-media.log позицию и paused; утверждения —
        /// позиция &lt; 1 с после каждого рестарта и после Space на конце, скорость x2 по двум замерам —
        /// дают PASS/FAIL в лог и статус. Клавиши идут по реальному пути обработки окна
        /// (RaiseEvent PreviewKeyDown), слайдер — программно. Выход: exit 0, вердикт — в логе и статусе.
        /// </summary>
        private async Task RunMediaRegression()
        {
            var inv = CultureInfo.InvariantCulture;
            var log = new RegressionLog(RepoPath("data/preview/trial-regress-media.log"), TimeSpan.FromMinutes(10), () => Environment.Exit(0));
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

            Say("regress media: старт (seq=" + opts.Seq + ", no-sensor=" + opts.NoSensor + ")");
            try
            {
                // старт: открыть видео и рестарт с нуля — известное исходное состояние (позиция 0, идёт)
                var opened = await WaitFor(() => mediaOk, TimeSpan.FromSeconds(15));
                Assert(opened, "видео открылось", opened ? "mediaOk=True, duration=" + Dur() : "таймаут 15 с, mediaOk=False");
                Assert(media.HasAudio, "у видео есть звуковая дорожка",
                    "HasAudio=" + media.HasAudio + ", HasVideo=" + media.HasVideo);

                // два ракурса эталона (specs/player/trial-reference-views.md, S131, T109zb): при
                // --views 2 загружены оба носителя, через 2 с расхождение позиций не больше 0,1 с
                if (viewCount == 2)
                {
                    Assert(secondViewPanel.Visibility == Visibility.Visible,
                        "панель второго вида показана при --views 2", "панель=" + secondViewPanel.Visibility);
                    Assert(media2.Visibility == Visibility.Visible,
                        "носитель второго вида видим у записи с видео", "media2=" + media2.Visibility);
                    var opened2 = await WaitFor(() => media2Ok, TimeSpan.FromSeconds(15));
                    Say("шаг=второй-вид media2=" + (currentVideoFile2 ?? "нет") + " media2Ok=" + media2Ok
                        + " второй=" + secondViewCorrections.ToString(inv));
                    Assert(opened2, "второй носитель открылся", opened2
                        ? "media2Ok=True, файл=" + Path.GetFileName(currentVideoFile2 ?? string.Empty)
                        : "таймаут 15 с, media2Ok=False, source=" + media2.Source);
                    await Task.Delay(2000);
                    var driftViews = Math.Abs((media2.Position - media.Position).TotalSeconds);
                    Say("шаг=второй-вид-расхождение pos=" + media.Position.TotalSeconds.ToString("0.000", inv)
                        + " pos2=" + media2.Position.TotalSeconds.ToString("0.000", inv)
                        + " расхождение=" + driftViews.ToString("0.000", inv)
                        + " второй=" + secondViewCorrections.ToString(inv));
                    Assert(driftViews <= 0.1, "расхождение видов не больше 0,1 с (S131)",
                        "расхождение=" + driftViews.ToString("0.000", inv) + "s (допуск 0.1), второй="
                        + secondViewCorrections.ToString(inv));
                }

                SendKey(Key.R);
                await Task.Delay(300);
                Say("шаг=старт(R) pos=" + Pos() + "s paused=" + paused + " duration=" + Dur());
                Assert(media.Position.TotalSeconds < 1.0, "после старт-R позиция<1с", "pos=" + Pos() + "s");

                // пауза Space на 1.5 с
                SendKey(Key.Space);
                await Task.Delay(200);
                var pausedBySpace = paused;
                var pos2AtPause = viewCount == 2 && media2Ok ? media2.Position.TotalSeconds : double.NaN;
                await Task.Delay(1500);
                Say("шаг=пауза(Space) pos=" + Pos() + "s paused=" + paused
                    + (double.IsNaN(pos2AtPause) ? string.Empty : " pos2=" + media2.Position.TotalSeconds.ToString("0.000", inv)));
                Assert(pausedBySpace, "Space ставит паузу", "paused=" + pausedBySpace);
                Assert(media.Position.TotalSeconds >= 0.0 && paused, "позиция на паузе зафиксирована", "pos=" + Pos() + "s paused=" + paused);
                if (!double.IsNaN(pos2AtPause))
                {
                    Assert(paused && Math.Abs(media2.Position.TotalSeconds - pos2AtPause) < 0.02,
                        "пауза останавливает оба вида (S131)",
                        "pos2 на паузе=" + pos2AtPause.ToString("0.000", inv) + "s через 1.5с="
                        + media2.Position.TotalSeconds.ToString("0.000", inv) + "s");
                }

                // плей
                SendKey(Key.Space);
                await Task.Delay(300);
                Say("шаг=плей(Space) pos=" + Pos() + "s paused=" + paused);
                Assert(!paused, "Space снимает паузу", "paused=" + paused);

                // замер 1: прирост позиции за 1 с при скорости 1.0
                var a0 = media.Position.TotalSeconds;
                await Task.Delay(1000);
                var delta1 = media.Position.TotalSeconds - a0;
                Say("замер1 скорость=1.0 delta=" + delta1.ToString("0.000", inv) + "s");

                // скорость 2.0 (слайдер программно), замер 2 за ту же стеночную 1 с
                speedSlider.Value = 2.0;
                await Task.Delay(200);
                Say("шаг=скорость2.0 SpeedRatio=" + media.SpeedRatio.ToString("0.0", inv));
                var b0 = media.Position.TotalSeconds;
                await Task.Delay(1000);
                var delta2 = media.Position.TotalSeconds - b0;
                Assert(media.SpeedRatio == 2.0, "SpeedRatio=2.0 на лету", "SpeedRatio=" + media.SpeedRatio.ToString("0.000", inv));
                var ratio = delta1 > 0.05 ? delta2 / delta1 : double.NaN;
                Assert(!double.IsNaN(ratio) && ratio >= 1.5 && ratio <= 2.5,
                    "скорость x2 по двум замерам",
                    "delta1=" + delta1.ToString("0.000", inv) + "s delta2=" + delta2.ToString("0.000", inv) + "s ratio=" + ratio.ToString("0.00", inv));
                Say("шаг=скорость2.0-замер2 delta=" + delta2.ToString("0.000", inv) + "s ratio=" + ratio.ToString("0.00", inv));

                // обратно 1.0
                speedSlider.Value = 1.0;
                await Task.Delay(200);
                Say("шаг=скорость1.0 SpeedRatio=" + media.SpeedRatio.ToString("0.0", inv));
                Assert(media.SpeedRatio == 1.0, "скорость вернулась к 1.0", "SpeedRatio=" + media.SpeedRatio.ToString("0.000", inv));

                // R-рестарт
                SendKey(Key.R);
                await Task.Delay(300);
                Say("шаг=рестарт(R) pos=" + Pos() + "s paused=" + paused
                    + (viewCount == 2 && media2Ok ? " pos2=" + media2.Position.TotalSeconds.ToString("0.000", inv) : string.Empty));
                Assert(media.Position.TotalSeconds < 1.0, "после R-рестарта позиция<1с", "pos=" + Pos() + "s");
                if (viewCount == 2 && media2Ok)
                {
                    Assert(!paused && media2.Position.TotalSeconds < 1.0,
                        "«Сначала» ставит оба вида на ноль (S131)",
                        "paused=" + paused + ", pos2=" + media2.Position.TotalSeconds.ToString("0.000", inv) + "s");
                }

                // конец трека: MediaEnded ставит paused у конца
                var ended = await WaitFor(() => paused && MediaQuirks.IsAtEnd(media.Position, media.NaturalDuration), TimeSpan.FromSeconds(20));
                Say("шаг=конецТрека pos=" + Pos() + "s paused=" + paused + " duration=" + Dur());
                Assert(ended, "MediaEnded наступил", ended ? "paused=True у конца" : "таймаут 20 с, paused=" + paused + " pos=" + Pos() + "s");

                // Space на конце: quirk Play-с-конца — ветка TogglePlay должна рестартовать с нуля
                SendKey(Key.Space);
                await Task.Delay(300);
                Say("шаг=Space-на-конце pos=" + Pos() + "s paused=" + paused);
                Assert(media.Position.TotalSeconds < 1.0, "после MediaEnded+Space позиция<1с", "pos=" + Pos() + "s");

                await Task.Delay(1000);
                SendKey(Key.Space);
                await Task.Delay(200);
                Say("шаг=пауза-после-рестарта(Space) pos=" + Pos() + "s paused=" + paused);
                Assert(paused, "финальный Space ставит паузу", "paused=" + paused);

                // подготовленный звук (T106b, S9, S12): на ступени 0.5 видео беззвучно, второй
                // элемент играет 0.5/mLO5.wav и следует за временем трека; возврат на ступень 1
                // возвращает звук видео. Позиция v файла вариантов ступени s содержит исходник
                // в точке v·s (вариант растянут 1/s и играет со скоростью 1), поэтому следование —
                // это v = t/s; эквивалентная проверка S9: |v·s − t| ≤ 0,1 с. Файл готовит
                // music_speed.py (render --only mLO1,mLO5)
                var v05Media = Path.Combine(RepoRoot(), "data", "derived", "music-speed", "0.5", "mLO5.wav");
                var variantReady = File.Exists(v05Media);
                Assert(variantReady, "файл вариантов готов",
                    variantReady
                        ? "0.5/mLO5.wav на месте"
                        : "нет data/derived/music-speed/0.5/mLO5.wav; подготовка из корня репозитория: "
                          + "PYTHONIOENCODING=utf-8 tools/aist_import/.venv/Scripts/python.exe tools/aist_import/music_speed.py render --only mLO1,mLO5 --jobs 4");
                if (variantReady)
                {
                    // известное исходное состояние: рестарт с нуля на скорости 1, затем смена
                    // скорости на лету — тот же путь, что в шаге «скорость 2.0» выше
                    SendKey(Key.R);
                    await Task.Delay(300);
                    speedSlider.Value = 0.5;
                    var appliedM = await WaitFor(() => speedSoundFile == v05Media && speedSoundOpened, TimeSpan.FromSeconds(5));
                    Say("шаг=ступень0.5 файл=" + (speedSoundFile ?? "нет") + " muted=" + media.IsMuted
                        + " отказ=" + (speedSoundFailMessage ?? "нет"));
                    Assert(appliedM && speedSoundFile == v05Media, "ступень 0.5: открыт файл 0.5/mLO5.wav",
                        appliedM ? "speedSound=" + speedSoundFile : "таймаут 5 с, speedSound=" + (speedSoundFile ?? "нет")
                            + ", отказ=" + (speedSoundFailMessage ?? "нет"));
                    Assert(media.IsMuted, "ступень 0.5: видео беззвучно", "IsMuted=" + media.IsMuted);

                    await Task.Delay(700);
                    var rowM = new List<string>();
                    var driftM = double.NaN;
                    for (var i = 0; i < 10; i++)
                    {
                        await Task.Delay(100);
                        var v = speedMedia.Position.TotalSeconds;
                        var t = ClockSeconds();
                        driftM = Math.Abs(v - t / 0.5);
                        rowM.Add("v=" + v.ToString("0.000", inv) + " t=" + t.ToString("0.000", inv)
                            + " расх=" + driftM.ToString("0.000", inv));
                    }

                    Say("шаг=ступень0.5-ряд " + string.Join(" | ", rowM));
                    Assert(driftM <= 0.1, "ступень 0.5: второй следует за временем трека",
                        "расхождение v и t/0.5=" + driftM.ToString("0.000", inv) + "s (допуск 0.1)");

                    speedSlider.Value = 1.0;
                    await Task.Delay(300);
                    Say("шаг=ступень1 speedSound=" + (speedSoundFile ?? "нет") + " muted=" + media.IsMuted);
                    Assert(speedSoundFile == null && speedMedia.Source == null, "ступень 1: второй закрыт",
                        "speedSound=" + (speedSoundFile ?? "нет") + ", source="
                        + (speedMedia.Source == null ? "нет" : speedMedia.Source.ToString()));
                    Assert(!media.IsMuted, "ступень 1: звук видео вернулся", "IsMuted=" + media.IsMuted);
                }

                // один ракурс (specs/player/trial-reference-views.md, S136, T109zb): панель скрыта,
                // второй носитель закрыт и больше не ведётся; основной вид не меняется (S135)
                if (viewCount == 2)
                {
                    SetViewCount(1);
                    await Task.Delay(300);
                    Say("шаг=один-ракурс панель=" + secondViewPanel.Visibility + " media2Ok=" + media2Ok
                        + " source=" + (media2.Source == null ? "нет" : "есть") + " pos=" + Pos() + "s paused=" + paused);
                    Assert(secondViewPanel.Visibility == Visibility.Collapsed,
                        "1 ракурс: панель второго вида скрыта", "панель=" + secondViewPanel.Visibility);
                    Assert(!media2Ok && media2.Source == null,
                        "1 ракурс: второй носитель закрыт (S136)",
                        "media2Ok=" + media2Ok + ", source=" + (media2.Source == null ? "нет" : media2.Source.ToString()));
                    Assert(mediaOk && !paused, "1 ракурс: основной вид продолжает играть (S135)",
                        "mediaOk=" + mediaOk + ", paused=" + paused);
                }
            }
            catch (Exception ex)
            {
                Say("ASSERT сценарий упал: FAIL (" + ex.GetType().Name + ": " + ex.Message + ")");
                failures.Add("исключение: " + ex.GetType().Name + ": " + ex.Message);
            }

            log.Dispose();
            Say("RESULT: " + (failures.Count == 0 ? "PASS" : "FAIL: " + string.Join("; ", failures)));
            SetStatus(failures.Count == 0
                ? "Регресс media: PASS."
                : "Регресс media: FAIL — " + failures[0]);
            SavePng(RepoPath("data/preview/trial-regress-media.png"));
            Close();
        }
    }
}
