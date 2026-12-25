// Regression/CaptureRunRegression.cs — сегмент «прогон по записи до конца» прогона capture
// (нарезка сценария, T111f8sr, specs/player/trial-architecture.md): окно между тиками пишет
// в протокол события прогона (фазы ритуала, результат узнавания, смены экранов, стадия
// окна, принятые точки настройки сцены, поза остановки, события трекера протокола) и ждёт
// конца записи: 3 секунды без нового кадра при неизменной секунде записи, либо loop
// и прошла длительность записи, либо таймаут; после конца — строка «end» протокола. Код
// перенесён слово в слово из CaptureRegression.cs (T111f8sr): обращение к членам окна —
// через window, к журналу проверок — через checks.
using System;
using System.Globalization;
using System.Threading.Tasks;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;

namespace PlayerTrial
{
    /// <summary>Сегмент «прогон по записи до конца» прогона capture: события окна между
    /// тиками (фазы ритуала, результат узнавания, смены экранов, стадия окна, принятые
    /// точки настройки сцены, срабатывание и удержание позы остановки, события трекера
    /// протокола) и ожидание конца записи (3 секунды без кадра, loop, таймаут) со строкой
    /// «end» (S126, T111c).</summary>
    internal sealed class CaptureRunRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly CultureInfo inv;
        private RitualPhase lastPhase;
        private string matchKey = string.Empty;
        private PreGameScreen lastScreen;
        private Stage lastStage;
        private string lastSetup = string.Empty;
        private bool stopHoldingSeen;
        private bool stopFiredSeen;

        public CaptureRunRegression(MainWindow window, RegressionChecks checks, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.inv = inv;
        }

        private string S(double sec) => sec.ToString("0.00", inv);

        private void Pump()
        {
            var sec = window.ReplaySec();
            var phase = window.ritualState.LastRitualState.Phase;
            if (phase != lastPhase)
            {
                lastPhase = phase;
                checks.Say(S(sec) + " ritual " + phase);
                if (phase == RitualPhase.Waiting)
                {
                    matchKey = string.Empty; // новый заход ритуала: результат узнавания ждём заново
                }
            }

            if ((phase == RitualPhase.Done || phase == RitualPhase.TimedOut) && matchKey.Length == 0)
            {
                matchKey = phase + "|" + window.ritualState.RitualMatch.Similarity.ToString("0.000", inv);
                checks.Say(S(sec) + " match " + (window.ritualState.RitualMatch.Profile != null ? window.ritualState.RitualMatch.Profile.Name : "нет")
                    + " " + window.ritualState.RitualMatch.Similarity.ToString("0.000", inv));
            }

            if (window.preGame.CurrentScreen != lastScreen)
            {
                lastScreen = window.preGame.CurrentScreen;
                checks.Say(S(sec) + " screen " + lastScreen);
            }

            if (window.stage != lastStage)
            {
                lastStage = window.stage;
                checks.Say(S(sec) + " stage " + lastStage);
            }

            var setupText = window.preGame.SceneSetupResultText;
            if (setupText.Length > 0 && setupText != lastSetup)
            {
                lastSetup = setupText;
                checks.Say(S(sec) + " setup " + setupText); // «Принято», «Сцена настроена», «Точность низка (N см)»
            }

            var stopState = window.stopPoseTrackers[0].State;
            if (stopState == StopPoseState.Holding && !stopHoldingSeen)
            {
                stopHoldingSeen = true;
                checks.Say(S(sec) + " stoppose начало удержания");
            }

            if (stopState == StopPoseState.Fired && !stopFiredSeen)
            {
                stopFiredSeen = true;
                checks.Say(S(sec) + " stoppose сработала");
            }

            if (stopState == StopPoseState.None)
            {
                stopHoldingSeen = false;
                stopFiredSeen = false;
            }

            lock (window.tracker.captureSync)
            {
                foreach (var line in window.captureEvents)
                {
                    checks.Say(line);
                }

                window.captureEvents.Clear();
            }
        }

        public async Task Run(double duration)
        {
            // события окна между тиками: фазы ритуала, узнавание, экраны, стадия, настройка
            // сцены, поза остановки; события трекера протокола вынимаются из captureEvents
            lastPhase = window.ritualState.LastRitualState.Phase;
            matchKey = string.Empty;
            lastScreen = window.preGame.CurrentScreen;
            lastStage = window.stage;
            lastSetup = string.Empty;
            stopHoldingSeen = false;
            stopFiredSeen = false;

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
                var sec = window.ReplaySec();
                if (window.opts.ReplayLoop)
                {
                    var wallPlayed = (DateTime.UtcNow - startedUtc).TotalSeconds;
                    if (duration > 0 && wallPlayed >= duration / Math.Max(0.01, window.opts.ReplaySpeed))
                    {
                        ended = true;
                        endSec = sec;
                        endNote = "loop: прошло " + duration.ToString("0.0", inv) + " с записи";
                    }
                }
                else if (window.tracker.captureLastFrameTicks != 0)
                {
                    var idleSec = (DateTime.UtcNow.Ticks - window.tracker.captureLastFrameTicks) / 1e7;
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

            checks.Say(S(endSec) + " end" + (endNote.Length > 0 ? " (" + endNote + ")" : string.Empty));
        }
    }
}
