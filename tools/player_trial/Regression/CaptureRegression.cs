// Regression/CaptureRegression.cs — автоматическая проверка capture (RunCaptureRegression).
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
        /// Регрессия игры по записи сенсора (--regress capture, specs/player/trial-replay.md,
        /// S126, T111c, один запуск окна, только вместе с --replay): игра идёт по записи от
        /// начала до конца — ритуал входа, узнавание, ответы головой, курсор жеста, настройка
        /// сцены, танец; окно пишет протокол data/preview/trial-regress-capture.log по строке на
        /// событие «&lt;секунда записи&gt; &lt;событие&gt; &lt;подробности&gt;»: фазы ритуала и
        /// результат узнавания (имя, сходство), смены экранов до игры и стадия окна, шаги и
        /// принятые точки настройки сцены (проход, точка, направление луча, среднее смещение),
        /// срабатывание и начало удержания позы остановки
        /// танца, кивок и покачивание на каждом кадре события, курсор жеста раз в 0,5 секунды
        /// записи (пиксели окна, азимут и угол луча в градусах), конец записи. События жестов и
        /// курсора считает отдельный трекер жестов окна (captureGestures), который на игру не
        /// влияет. Проверки ожиданий по имени файла записи: «movements» — кивки в 26,3–47,0 с
        /// не меньше 5 и в 0–26,2 с ни одного, покачивания в 47,0–81,9 с не меньше 8 и в
        /// 0–47,0 с ни одного, кивков в 47,0–100 с ни одного (повороты головы не кивок, T110m2);
        /// удержания позы остановки (82,30–86,67; 89,84–93,47; 96,44–99,97 с)
        /// идут в протокол без утверждений; «pointing» — честные метрики курсора строкой «cursor:»
        /// (T110h5, градусы выданного луча, шаги и размах только по честным парам: непрерывное
        /// наведение без сброса фильтров, обе точки курсора внутри экрана): 99-й процентиль шага
        /// в спокойных кадрах не больше 2,4 градуса, доля шагов больше 0,36 градуса не больше 36%,
        /// размах выданного направления за 1 секунду (p90) не больше 2,5 градуса, отставание
        /// выданного направления от сырого луча при скорости сырого луча больше 20 град/с (p90)
        /// не больше 5,0 градуса;
        /// любой другой файл — только «запись прочитана до конца» (последняя секунда не меньше
        /// длительности − 0,5). Конец записи: 3 секунды без нового кадра и неизменная секунда
        /// записи, либо --replay-loop и прошла длительность записи. Итог — последней строкой
        /// RESULT; код выхода 0 и при неудаче. Хранилище профилей — демонстрационное, тот же
        /// путь настройки, что у регрессии pregame. Лог перезаписывается целиком по ходу прогона:
        /// падение окна не теряет протокол.
        /// </summary>
        private async Task RunCaptureRegression()
        {
            var inv = CultureInfo.InvariantCulture;
            var log = new RegressionLog(RepoPath("data/preview/trial-regress-capture.log"), TimeSpan.FromMinutes(10), () => Environment.Exit(0));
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

            string S(double sec) => sec.ToString("0.00", inv);

            Say("regress capture: старт (seq=" + opts.Seq + ", replay=" + Path.GetFileName(opts.Replay ?? string.Empty)
                + ", скорость=" + opts.ReplaySpeed.ToString("0.0#", inv) + ", loop=" + opts.ReplayLoop.ToString(inv) + ")");

            // демонстрационное хранилище профилей — тот же путь настройки, что у регрессии pregame
            // (T111c): рабочий файл профилей не используется, узнавание по записи идёт против демо-хранилища
            profilesPath = Path.Combine(RepoRoot(), "data", "preview", "pre-game", "profiles-regress.json");
            if (File.Exists(profilesPath))
            {
                File.Delete(profilesPath);
            }

            profiles = DemoProfiles.Build(withDemo: true, demoCurrent: false);
            appliedProfileId = profiles.CurrentId;
            preGame.SetProfiles(profiles);
            saySink = line => Say(line); // строки SayDebug («сходство N», «угол N принят…») идут в протокол (T111c)

            var s = session;
            var duration = s?.Source is ReplayPoseSource replay ? replay.DurationSec : 0.0;
            if (s == null)
            {
                // старт записи не удался: окно уже показало «Сенсор не запустился…» (StartAsync) —
                // в протокол честный FAIL и закрытие, как у остальных регрессий
                Assert(false, "запись открылась", "сессия не запустилась, причина в статусе окна");
            }
            else
            {
                Say("запись открыта: длительность " + duration.ToString("0.0", inv) + " с, скорость "
                    + opts.ReplaySpeed.ToString("0.0#", inv) + (opts.ReplayLoop ? ", по кругу" : string.Empty));

                // события окна между тиками: фазы ритуала, узнавание, экраны, стадия, настройка
                // сцены, поза остановки; события трекера протокола вынимаются из captureEvents
                var lastPhase = lastRitualState.Phase;
                var matchKey = string.Empty;
                var lastScreen = preGame.CurrentScreen;
                var lastStage = stage;
                var lastSetup = string.Empty;
                var stopHoldingSeen = false;
                var stopFiredSeen = false;
                void Pump()
                {
                    var sec = ReplaySec();
                    var phase = lastRitualState.Phase;
                    if (phase != lastPhase)
                    {
                        lastPhase = phase;
                        Say(S(sec) + " ritual " + phase);
                        if (phase == RitualPhase.Waiting)
                        {
                            matchKey = string.Empty; // новый заход ритуала: результат узнавания ждём заново
                        }
                    }

                    if ((phase == RitualPhase.Done || phase == RitualPhase.TimedOut) && matchKey.Length == 0)
                    {
                        matchKey = phase + "|" + ritualMatch.Similarity.ToString("0.000", inv);
                        Say(S(sec) + " match " + (ritualMatch.Profile != null ? ritualMatch.Profile.Name : "нет")
                            + " " + ritualMatch.Similarity.ToString("0.000", inv));
                    }

                    if (preGame.CurrentScreen != lastScreen)
                    {
                        lastScreen = preGame.CurrentScreen;
                        Say(S(sec) + " screen " + lastScreen);
                    }

                    if (stage != lastStage)
                    {
                        lastStage = stage;
                        Say(S(sec) + " stage " + lastStage);
                    }

                    var setupText = preGame.SceneSetupResultText;
                    if (setupText.Length > 0 && setupText != lastSetup)
                    {
                        lastSetup = setupText;
                        Say(S(sec) + " setup " + setupText); // «Принято», «Сцена настроена», «Точность низка (N см)»
                    }

                    var stopState = stopPoseTrackers[0].State;
                    if (stopState == StopPoseState.Holding && !stopHoldingSeen)
                    {
                        stopHoldingSeen = true;
                        Say(S(sec) + " stoppose начало удержания");
                    }

                    if (stopState == StopPoseState.Fired && !stopFiredSeen)
                    {
                        stopFiredSeen = true;
                        Say(S(sec) + " stoppose сработала");
                    }

                    if (stopState == StopPoseState.None)
                    {
                        stopHoldingSeen = false;
                        stopFiredSeen = false;
                    }

                    lock (captureSync)
                    {
                        foreach (var line in captureEvents)
                        {
                            Say(line);
                        }

                        captureEvents.Clear();
                    }
                }

                try
                {
                    // конец записи (T111c): без loop — 3 секунды без нового кадра и неизменная
                    // секунда записи; с loop — прошла длительность записи в пересчёте на скорость
                    var startedUtc = DateTime.UtcNow;
                    var lastSeenSec = -1.0;
                    var ended = false;
                    var endSec = 0.0;
                    var endNote = string.Empty;
                    while (!ended)
                    {
                        await Task.Delay(100);
                        Pump();
                        var sec = ReplaySec();
                        if (opts.ReplayLoop)
                        {
                            var wallPlayed = (DateTime.UtcNow - startedUtc).TotalSeconds;
                            if (duration > 0 && wallPlayed >= duration / Math.Max(0.01, opts.ReplaySpeed))
                            {
                                ended = true;
                                endSec = sec;
                                endNote = "loop: прошло " + duration.ToString("0.0", inv) + " с записи";
                            }
                        }
                        else if (captureLastFrameTicks != 0)
                        {
                            var idleSec = (DateTime.UtcNow.Ticks - captureLastFrameTicks) / 1e7;
                            if (lastSeenSec >= 0 && idleSec >= 3.0 && sec == lastSeenSec)
                            {
                                ended = true;
                                endSec = sec;
                                endNote = "3 секунды без нового кадра";
                            }

                            lastSeenSec = sec;
                        }

                        if (!ended && (DateTime.UtcNow - startedUtc).TotalSeconds > Math.Max(180.0, duration + 180.0))
                        {
                            ended = true; // страховка от вечного ожидания: итог решит «запись прочитана до конца»
                            endSec = sec;
                            endNote = "таймаут ожидания конца записи";
                        }
                    }

                    Say(S(endSec) + " end" + (endNote.Length > 0 ? " (" + endNote + ")" : string.Empty));

                    // запись прочитана до конца — единственное общее утверждение (S126)
                    var finalSec = ReplaySec();
                    var readToEnd = opts.ReplayLoop || finalSec >= duration - 0.5;
                    Assert(readToEnd, "запись прочитана до конца",
                        "сек=" + finalSec.ToString("0.00", inv) + " длительность=" + duration.ToString("0.0", inv)
                        + (opts.ReplayLoop ? " loop" : string.Empty));

                    List<double> nodSecs;
                    List<double> shakeSecs;
                    List<CaptureCursorSample> buffer;
                    List<CursorFrameSample> frames;
                    lock (captureSync)
                    {
                        nodSecs = new List<double>(captureNodSecs);
                        shakeSecs = new List<double>(captureShakeSecs);
                        buffer = new List<CaptureCursorSample>(captureCursorBuffer);
                        frames = new List<CursorFrameSample>(captureCursorFrames); // честные метрики (T110h5)
                    }

                    Say("кадров протокола: кивков=" + nodSecs.Count.ToString(inv)
                        + " покачиваний=" + shakeSecs.Count.ToString(inv)
                        + " кадров курсора=" + buffer.Count.ToString(inv));
                    var expectations = CaptureRegression.ExpectationsOf(opts.Replay);
                    var expectationsName = expectations switch
                    {
                        CaptureRegression.Expectations.Movements => "movements",
                        CaptureRegression.Expectations.Pointing => "pointing",
                        _ => "None"
                    };
                    Say("ожидания: " + expectationsName + " по пути " + (opts.Replay ?? string.Empty));
                    if (expectations == CaptureRegression.Expectations.Movements)
                    {
                        // ожидания по записи владельца «movements» (спека trial-replay, T110m, T110n)
                        Assert(CaptureRegression.CountEvents(nodSecs, 26.3, 47.0) >= 5,
                            "кивков в 26,3–47,0 с не меньше 5",
                            "найдено=" + CaptureRegression.CountEvents(nodSecs, 26.3, 47.0).ToString(inv));
                        Assert(CaptureRegression.CountEvents(nodSecs, 0.0, 26.2) == 0,
                            "кивков в 0–26,2 с нет",
                            "найдено=" + CaptureRegression.CountEvents(nodSecs, 0.0, 26.2).ToString(inv));
                        Assert(CaptureRegression.CountEvents(shakeSecs, 47.0, 81.9) >= 8,
                            "покачиваний в 47,0–81,9 с не меньше 8",
                            "найдено=" + CaptureRegression.CountEvents(shakeSecs, 47.0, 81.9).ToString(inv));
                        Assert(CaptureRegression.CountEvents(shakeSecs, 0.0, 47.0) == 0,
                            "покачиваний в 0–47,0 с нет",
                            "найдено=" + CaptureRegression.CountEvents(shakeSecs, 0.0, 47.0).ToString(inv));
                        // пятая проверка (T111c3): кивков в 47,0–100 с ни одного —
                        // повороты головы не кивок (спека trial-replay, T110m2)
                        var nodsTailSecs = nodSecs.Where(t => t >= 47.0 && t <= 100.0).ToList();
                        Assert(nodsTailSecs.Count == 0,
                            "кивков в 47,0–100 с ни одного (повороты не кивок)",
                            "кивков=" + nodsTailSecs.Count.ToString(inv)
                            + (nodsTailSecs.Count > 0
                                ? "; секунды: "
                                  + string.Join("; ", nodsTailSecs.Select(t => t.ToString("0.00", inv)))
                                : string.Empty));
                        Say("stoppose ожидания записи: 82,30–86,67; 89,84–93,47; 96,44–99,97 с (без утверждений)");
                    }
                    else if (expectations == CaptureRegression.Expectations.Pointing)
                    {
                        // спокойный курсор по записи владельца «pointing» (спека trial-replay, T111c;
                        // честные метрики в градусах — T110h5): шаг и размах по выданному направлению,
                        // только по честным парам (непрерывное наведение без сброса фильтров,
                        // обе точки курсора внутри экрана); отставание — от сырого луча в движении
                        var metrics = new CursorMetrics(frames);
                        Say(metrics.LogLine());
                        Assert(metrics.StepP99Deg <= 2.4,
                            "99-й процентиль шага в спокойных кадрах не больше 2,4 градуса",
                            metrics.StepP99Deg.ToString("0.000", inv) + " град");
                        Assert(metrics.ShareStepsOverDeg <= 0.36,
                            "доля шагов больше 0,36 градуса не больше 36%",
                            (metrics.ShareStepsOverDeg * 100.0).ToString("0.00", inv) + "%");
                        Assert(metrics.SpreadP90Deg <= 2.5,
                            "размах выданного направления за 1 секунду (p90) не больше 2,5 градуса",
                            metrics.SpreadP90Deg.ToString("0.000", inv) + " град");
                        Assert(metrics.RawLagP90Deg <= 5.0,
                            "отставание выданного направления от сырого луча (p90) не больше 5,0 градуса",
                            metrics.RawLagP90Deg.ToString("0.000", inv) + " град");
                    }
                    else
                    {
                        Say("файл записи без ожиданий: проверяется только чтение до конца");
                    }
                }
                catch (Exception ex)
                {
                    Say("ASSERT сценарий упал: FAIL (" + ex.GetType().Name + ": " + ex.Message + ")");
                    failures.Add("исключение: " + ex.GetType().Name + ": " + ex.Message);
                }
            }

            log.Dispose();
            Say("RESULT: " + (failures.Count == 0 ? "PASS" : "FAIL: " + string.Join("; ", failures)));
            SetStatus(failures.Count == 0
                ? "Регресс capture: PASS."
                : "Регресс capture: FAIL — " + failures[0]);
            saySink = null;
            Close();
        }
    }
}
