// Regression/MediaRegression.cs — автоматическая проверка носителей (RunMediaRegression).
// Механический перенос из MainWindow.cs (T111f5a1, specs/player/architecture.md,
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

namespace DanceLab.Player
{
    internal sealed partial class MainWindow : Window
    {

        /// <summary>
        /// Регрессионный сценарий медиа-quirks MediaElement (T23, аудит P2.13, --regress media), один запуск
        /// окна: открытие видео и звуковая дорожка (specs/player/sound.md, раздел 6, T91) → старт
        /// (R с нуля, чтобы конец трека не наступил посреди сценария) → пауза Space на 1.5 с →
        /// плей → скорость 2.0 слайдером на 1 с (два замера позиции против замера при 1.0) → обратно 1.0 →
        /// R-рестарт → конец трека (MediaEnded) → Space на конце (quirk: Play с конца — должен рестартовать
        /// с нуля, ветка TogglePlay) → 1 с → Space (пауза) → скриншот data/preview/trial-regress-media.png.
        /// Каждый шаг пишет в лог data/preview/trial-regress-media.log позицию и paused; утверждения —
        /// позиция &lt; 1 с после каждого рестарта и после Space на конце, скорость x2 по двум замерам —
        /// дают PASS/FAIL в лог и статус. Клавиши идут по реальному пути обработки окна
        /// (RaiseEvent PreviewKeyDown), слайдер — программно. Выход: exit 0, вердикт — в логе и статусе.
        /// </summary>
        internal async Task RunMediaRegression() // internal: WindowStartup (T111f8st4)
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

            // журнал проверок сегмента MediaPlaybackRegression: тот же лог, отказы сегмента
            // сливаются в список прогона (T111f8sr)
            var mediaRegressionChecks = new RegressionChecks(log, journal: null);

            Say("regress media: старт (seq=" + opts.Seq + ", no-sensor=" + opts.NoSensor + ")");
            try
            {
                // старт: открыть видео и рестарт с нуля — известное исходное состояние (позиция 0, идёт)
                var opened = await WaitFor(() => carrierState.MediaOk, TimeSpan.FromSeconds(15));
                Assert(opened, "видео открылось", opened ? "mediaOk=True, duration=" + Dur() : "таймаут 15 с, mediaOk=False");
                Assert(media.HasAudio, "у видео есть звуковая дорожка",
                    "HasAudio=" + media.HasAudio + ", HasVideo=" + media.HasVideo);

                // два ракурса эталона (specs/player/reference-views.md, S131, T109zb): при
                // --views 2 загружены оба носителя, через 2 с расхождение позиций не больше 0,1 с
                if (viewsFeature.ViewCount == 2)
                {
                    Assert(secondViewPanel.Visibility == Visibility.Visible,
                        "панель второго вида показана при --views 2", "панель=" + secondViewPanel.Visibility);
                    Assert(media2.Visibility == Visibility.Visible,
                        "носитель второго вида видим у записи с видео", "media2=" + media2.Visibility);
                    Assert(secondGhost.Visibility == Visibility.Visible,
                        "вторая сцена второго вида показана под видео (S1, T109ze-a)",
                        "призрак=" + secondGhost.Visibility);
                    Assert(secondViewPanel.Height > 0 && secondViewPanel.Height <= ghostPanel.ActualHeight * 0.9 + 0.5,
                        "окно второго вида не выше 90 процентов высоты панели сцены (S5)",
                        "окно=" + secondViewPanel.Height.ToString("0", inv)
                        + ", панель=" + ghostPanel.ActualHeight.ToString("0", inv));
                    var opened2 = await WaitFor(() => carrierState.Media2Ok, TimeSpan.FromSeconds(15));
                    Say("шаг=второй-вид media2=" + (carrierState.CurrentVideoFile2 ?? "нет") + " media2Ok=" + carrierState.Media2Ok
                        + " второй=" + secondViewCorrections.ToString(inv));
                    Assert(opened2, "второй носитель открылся", opened2
                        ? "media2Ok=True, файл=" + Path.GetFileName(carrierState.CurrentVideoFile2 ?? string.Empty)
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

                // клавишное управление воспроизведением: старт R, пауза/плей Space, скорость 2.0
                // слайдером по двум замерам, обратно 1.0, R-рестарт, конец трека, Space на конце
                // и финальный Space — сегмент MediaPlaybackRegression (T111f8sr)
                var playback = new MediaPlaybackRegression(this, mediaRegressionChecks, inv);
                await playback.Run();
                failures.AddRange(mediaRegressionChecks.Failures); // отказы сегмента (T111f8sr)
                mediaRegressionChecks.Failures.Clear();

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
                    debugPanel.SpeedSlider.Value = 0.5;
                    var appliedM = await WaitFor(() => carrierState.SpeedSoundFile == v05Media && carrierState.SpeedSoundOpened, TimeSpan.FromSeconds(5));
                    Say("шаг=ступень0.5 файл=" + (carrierState.SpeedSoundFile ?? "нет") + " muted=" + media.IsMuted
                        + " отказ=" + (carrierState.SpeedSoundFailMessage ?? "нет"));
                    Assert(appliedM && carrierState.SpeedSoundFile == v05Media, "ступень 0.5: открыт файл 0.5/mLO5.wav",
                        appliedM ? "speedSound=" + carrierState.SpeedSoundFile : "таймаут 5 с, speedSound=" + (carrierState.SpeedSoundFile ?? "нет")
                            + ", отказ=" + (carrierState.SpeedSoundFailMessage ?? "нет"));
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

                    debugPanel.SpeedSlider.Value = 1.0;
                    await Task.Delay(300);
                    Say("шаг=ступень1 speedSound=" + (carrierState.SpeedSoundFile ?? "нет") + " muted=" + media.IsMuted);
                    Assert(carrierState.SpeedSoundFile == null && speedMedia.Source == null, "ступень 1: второй закрыт",
                        "speedSound=" + (carrierState.SpeedSoundFile ?? "нет") + ", source="
                        + (speedMedia.Source == null ? "нет" : speedMedia.Source.ToString()));
                    Assert(!media.IsMuted, "ступень 1: звук видео вернулся", "IsMuted=" + media.IsMuted);
                }

                // один ракурс (specs/player/reference-views.md, S136, T109zb): панель скрыта,
                // второй носитель закрыт и больше не ведётся; основной вид не меняется (S135)
                if (viewsFeature.ViewCount == 2)
                {
                    SetViewCount(1);
                    await Task.Delay(300);
                    Say("шаг=один-ракурс панель=" + secondViewPanel.Visibility + " media2Ok=" + carrierState.Media2Ok
                        + " source=" + (media2.Source == null ? "нет" : "есть") + " pos=" + Pos() + "s paused=" + paused);
                    Assert(secondViewPanel.Visibility == Visibility.Collapsed,
                        "1 ракурс: панель второго вида скрыта", "панель=" + secondViewPanel.Visibility);
                    Assert(!carrierState.Media2Ok && media2.Source == null,
                        "1 ракурс: второй носитель закрыт (S136)",
                        "media2Ok=" + carrierState.Media2Ok + ", source=" + (media2.Source == null ? "нет" : media2.Source.ToString()));
                    Assert(carrierState.MediaOk && !paused, "1 ракурс: основной вид продолжает играть (S135)",
                        "mediaOk=" + carrierState.MediaOk + ", paused=" + paused);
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
