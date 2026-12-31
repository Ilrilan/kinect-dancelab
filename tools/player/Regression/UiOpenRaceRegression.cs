// Regression/UiOpenRaceRegression.cs — прогон stress (--regress stress, T112y-a,
// specs/player/arch-critic-t109-change.md, решение ведущего 1): воспроизведение гонок
// открытий носителя циклами повторов в одном запуске. Два сегмента в этом файле: корень
// прогона RunStressRegression и Р2 «отмотка на ноль»; Р1 и Р3 — в соседних файлах
// UiOpenRaceAngleRegression.cs и UiOpenRaceViewsRegression.cs; «одна смена во время
// незавершённого открытия» и Р4 «две смены во время незавершённого открытия» — в
// UiOpenRaceOpeningRegression.cs (T112y-b1). Ожидания только факты
// (MediaPositionWait.Until, PollWait для посадки по образцу StopPoseRunwayAsync),
// без фиксированных пауз; диагностика продукта («музыка-открыта», «второй-вид-открыт»)
// держится включённой на время каждого сегмента (DiagForced, SW8) и сливается в журнал
// в конце каждого повтора, чтобы строки стояли рядом со своим «проходом N из 10»
// (ревью T112y-a, замечание 4); новых диагностических строк продукта нет.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using DanceLab.Core.Settings;

namespace DanceLab.Player
{
    internal sealed partial class MainWindow : Window
    {
        /// <summary>Регрессионный сценарий stress (T112y-a, T112y-b1): пять сегментов-стрессов
        /// открытий носителя по 10 повторов каждый: Р1 две быстрые смены ракурса, Р2 отмотка
        /// на ноль, Р3 число видов два-один-два, «одна смена на открытом носителе (контроль)»,
        /// Р4 две смены во время незавершённого открытия. Каждый повтор печатает «проход N из
        /// 10» с PASS/FAIL и числами, отказ повтор (в том числе отказ возвращения в идущее
        /// состояние) не прерывает цикл; повтор считается отказавшим один раз при отказе любой
        /// его проверки (ревью T112y-a-b, замечание 2); в конце сегмента итог
        /// «сегмент …: повторов 10, отказавших повторов K». Окно закрывается, вердикт в логе и статусе.</summary>
        internal async Task RunStressRegression()
        {
            var inv = CultureInfo.InvariantCulture;
            var log = new RegressionLog(RepoPath("data/preview/trial-regress-stress.log"), TimeSpan.FromMinutes(10), () => Environment.Exit(0));
            var failures = new List<string>();
            void Say(string line) => log.Say(line);

            var checks = new RegressionChecks(log, journal: null);
            ApplyTuning(TuningSettings.Default); // страховка от грязного демо-файла настроек (как в прогоне ui, T110ae4)
            debugPanel.SpeedSlider.Value = 1.0; // ступень 1.0: запас в окнах контроля и до конца записи (находка T109li)
            Say("regress stress: старт (seq=" + opts.Seq + ", no-sensor=" + opts.NoSensor + ")");

            // возвращение носителя в идущее состояние ожиданием факта (T112y-a): пауза —
            // продолжение клавишей, затем факт первого роста позиции носителя; итог ждёт
            // сегмент: отказ считается отказом повтора (ревью T112y-a, заметка 4), строка
            // через общий журнал проверок, чтобы попасть в RESULT (ревью T112y-a-b, замечание 3)
            async Task<bool> EnsurePlayingAsync(string label)
            {
                if (paused)
                {
                    SendKey(Key.Space); // тот же путь продолжения, что в сегментах ui (S102)
                }

                var grew = await MediaPositionWait.Until(this, MediaPositionFactKind.FirstGrowth, 0.0, TimeSpan.FromSeconds(8));
                checks.Assert(grew.Achieved, label, "pos=" + Pos() + "s paused=" + paused);
                return grew.Achieved;
            }

            // посадка носителя перед повтором — слово в слово по образцу StopPoseRunwayAsync
            // (UiRegression.cs:98-105): ступень 1.0 и seek без паузы, факт посадки по часам;
            // признак посадки возвращается сегменту: отказ посадки — отказ повтора
            // (ревью T112y-a-c, замечание 2)
            async Task<bool> StopPoseRunwayAsync(string label, double targetSec)
            {
                debugPanel.SpeedSlider.Value = 1.0;
                media.Position = TimeSpan.FromSeconds(targetSec);
                var rewound = await WaitFor(() => ClockSeconds() <= targetSec + 0.3, TimeSpan.FromSeconds(3));
                checks.Assert(rewound, "носитель на " + targetSec.ToString("0.00", inv) + " с перед " + label,
                    "clock=" + ClockSeconds().ToString("0.000", inv) + "s, paused=" + paused);
                return rewound;
            }

            try
            {
                checks.Assert(carrierState.VideoOk, "запись с видео открыта",
                    "videoOk=" + carrierState.VideoOk + ", seq=" + opts.Seq);

                // пять сегментов набора (T112y-b1-b): запуск вынесен в отдельный метод —
                // предел 80 строк кода на RunStressRegression
                await RunOpeningSegmentsAsync(checks, inv, EnsurePlayingAsync, StopPoseRunwayAsync);
            }
            catch (Exception ex)
            {
                Say("ASSERT сценарий упал: FAIL (" + ex.GetType().Name + ": " + ex.Message + ")");
                failures.Add("исключение: " + ex.GetType().Name + ": " + ex.Message);
            }

            ApplyTuning(TuningSettings.Default);
            // остаток строк диагностики за прогон — в лог набора (образец UiRegression.cs:275-281);
            // основные сливы идут по повторам в сегментах
            Say("диаг-рестарт: строки канала RestartDiag за прогон stress:");
            foreach (var line in restartState.DiagLines)
            {
                Say(line);
            }

            restartState.DiagLines.Clear();
            failures.AddRange(checks.Failures);
            checks.Failures.Clear();
            log.Dispose();
            Say("RESULT: " + (failures.Count == 0 ? "PASS" : "FAIL: " + string.Join("; ", failures)));
            SetStatus(failures.Count == 0
                ? "Регресс stress: PASS."
                : "Регресс stress: FAIL — " + failures[0]);
            Close();
        }

        // запуск пяти сегментов набора (T112y-b1-b, предел 80 строк кода на RunStressRegression):
        // порядок Р1, Р2, Р3, «одна смена на открытом носителе (контроль)», Р4; диагностика
        // продукта включена на время каждого сегмента, корень снимает (SW8, T112w-d2; образец
        // UiRegression.cs:125-133)
        private async Task RunOpeningSegmentsAsync(RegressionChecks checks, CultureInfo inv,
            Func<string, Task<bool>> EnsurePlayingAsync, Func<string, double, Task<bool>> StopPoseRunwayAsync)
        {
            async Task RunForcedAsync(Func<Task> run)
            {
                restartState.DiagForced = true;
                try
                {
                    await run();
                }
                finally
                {
                    restartState.DiagForced = false;
                }
            }

            // Р1: две быстрые смены ракурса (T112y-a)
            var angle = new UiOpenRaceAngleRegression(this, checks, inv);
            await RunForcedAsync(() => angle.Run(EnsurePlayingAsync, StopPoseRunwayAsync));

            // Р2: отмотка на ноль (T112y-a)
            var rewind = new UiOpenRaceRewindRegression(this, checks, inv);
            await RunForcedAsync(() => rewind.Run(EnsurePlayingAsync));

            // Р3: число видов два-один-два (T112y-a)
            var views = new UiOpenRaceViewsRegression(this, checks, inv);
            await RunForcedAsync(() => views.Run(EnsurePlayingAsync, StopPoseRunwayAsync));

            // одна смена на открытом носителе (контроль) и Р4 «две смены во время
            // незавершённого открытия» (T112y-b1, T112y-b1-b)
            var opening = new UiOpenRaceOpeningRegression(this, checks, inv);
            await RunForcedAsync(() => opening.RunOne(EnsurePlayingAsync, StopPoseRunwayAsync));
            await RunForcedAsync(() => opening.RunTwice(EnsurePlayingAsync, StopPoseRunwayAsync));
        }
    }

    /// <summary>Сегмент Р2 «отмотка на ноль» прогона stress (T112y-a): seek позиции в ноль
    /// при идущем треке без паузы (по образцу StopPoseRunwayAsync, UiRegression.cs:98-105,
    /// targetSec 0.0), затем факт роста позиции не меньше чем на 0,5 с за окно контроля
    /// 1,5 с; часы попытки растут не меньше чем на 0,3 с за собственное окно контроля
    /// 1,5 с после отмотки, не совмещённое с ожиданием факта (ревью T112y-a, замечание 3;
    /// ревью T112y-a-b, замечание 1), носитель остаётся открытым. Зависание носителя после отмотки
    /// (specs/player/arch-critic-t109-change.md, T112y) ожидается как отказ факта.</summary>
    internal sealed class UiOpenRaceRewindRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly CultureInfo inv;

        public UiOpenRaceRewindRegression(MainWindow window, RegressionChecks checks, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.inv = inv;
        }

        // слив строк диагностики продукта в журнал рядом со своим повтором (ревью T112y-a, замечание 4)
        private void FlushDiagLines()
        {
            foreach (var line in window.restartState.DiagLines)
            {
                checks.Say(line);
            }

            window.restartState.DiagLines.Clear();
        }

        public async Task Run(Func<string, Task<bool>> EnsurePlayingAsync)
        {
            const string checkName = "отмотка на ноль: носитель продолжает с нуля";
            var failedRepeats = 0;
            for (var n = 1; n <= 10; n++)
            {
                var failed = false; // повтор отказал, если отказала хотя бы одна его проверка (ревью T112y-a-b, замечание 2)
                var playing = await EnsurePlayingAsync("Р2 проход " + n.ToString(inv) + ": возвращение в идущее состояние");
                if (!playing)
                {
                    failed = true; // отказ возвращения — отказ повтора (ревью T112y-a, заметка 4)
                }

                window.debugPanel.SpeedSlider.Value = 1.0; // ступень 1.0 перед посадкой (образец StopPoseRunwayAsync)
                var posBefore = window.media.Position.TotalSeconds;
                window.media.Position = TimeSpan.Zero; // seek без паузы: носитель не перезапускается
                // позиция после отмотки: повторные чтения до совпадения двух соседних в зоне
                // нуля (оба не больше 0,5 с), предел по образцу соседних PollWait-фактов (3 с);
                // устаревшее чтение геттера не даёт ложный отказ (ревью T112y-a, заметка 2)
                var posRead = double.NaN;
                var posRewound = double.NaN;
                var settled = await MainWindow.WaitFor(() =>
                {
                    var now = window.media.Position.TotalSeconds;
                    if (now <= 0.5 && !double.IsNaN(posRead) && posRead <= 0.5)
                    {
                        posRewound = Math.Min(posRead, now); // два соседних чтения согласны: геттер догнал seek
                        return true;
                    }

                    posRead = now;
                    return false;
                }, TimeSpan.FromSeconds(3));
                if (!settled)
                {
                    posRewound = window.media.Position.TotalSeconds; // не устоялось: последнее чтение, судят числа строки отказа
                }

                // часы идут (ревью T112y-a-b, замечание 1): собственное окно контроля 1.5 с
                // после отмотки, не совмещённое с ожиданием факта: часы читаются на его границах
                var clockBefore = window.ClockSeconds();
                var clockDeadline = DateTime.UtcNow + TimeSpan.FromSeconds(1.5);
                var fact = await MediaPositionWait.Until(window, MediaPositionFactKind.Threshold,
                    0.5, TimeSpan.FromSeconds(1.5), () => !window.paused);
                var posAfter = window.media.Position.TotalSeconds;
                await MainWindow.WaitFor(() => DateTime.UtcNow >= clockDeadline, TimeSpan.FromSeconds(3));
                var clockAfter = window.ClockSeconds();
                var clockGrew = clockAfter - clockBefore >= 0.3;
                var ok = fact.Achieved && posRewound <= 0.5 && clockGrew && window.carrierState.MediaOk;
                if (!ok)
                {
                    failed = true;
                }

                var reason = string.Empty;
                if (!fact.Achieved)
                {
                    reason = fact.RolledBack
                        ? ", откат: макс=" + fact.PrevPosition.ToString("0.000", inv) + "s, pos=" + fact.Position.ToString("0.000", inv) + "s"
                        : (fact.PausedAgain ? ", повторная пауза" : ", порог не достигнут")
                            + ": макс=" + fact.PrevPosition.ToString("0.000", inv) + "s, pos=" + fact.Position.ToString("0.000", inv) + "s";
                }

                if (!clockGrew)
                {
                    reason += ", часы не идут: было=" + clockBefore.ToString("0.000", inv)
                        + "s, стало=" + clockAfter.ToString("0.000", inv) + "s";
                }

                checks.Assert(ok, checkName,
                    "проход " + n.ToString(inv) + " из 10: до=" + posBefore.ToString("0.000", inv)
                    + "s, после-отмотки=" + posRewound.ToString("0.000", inv)
                    + "s, после=" + posAfter.ToString("0.000", inv)
                    + "s, прирост=" + (posAfter - posRewound).ToString("0.000", inv)
                    + "s, часы=" + clockBefore.ToString("0.000", inv) + "→" + clockAfter.ToString("0.000", inv)
                    + "s (прирост " + (clockAfter - clockBefore).ToString("0.000", inv) + "s)"
                    + ", mediaOk=" + window.carrierState.MediaOk + ", paused=" + window.paused + reason);
                FlushDiagLines();
                if (failed)
                {
                    failedRepeats++;
                }
            }

            checks.Say("сегмент отмотка на ноль: повторов 10, отказавших повторов " + failedRepeats.ToString(inv));
        }
    }
}
