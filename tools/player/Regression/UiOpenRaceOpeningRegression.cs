// Regression/UiOpenRaceOpeningRegression.cs — сегменты «одна смена во время незавершённого
// открытия» и Р4 «две смены во время незавершённого открытия» прогона stress (T112y-b1,
// specs/player/arch-critic-t109-change.md, решение ведущего по T112y-b, пункт 1): посадка
// на полосу 1,0 с, затем сразу, не дожидаясь mediaOk истины, одна или две смены SwitchAngle
// (две — в одном обороте диспетчера, как в Р1); позиция до смены (posBefore) читается до
// первой; после смен факт события открытия (новая строка «музыка-открыта» в диагностике
// продукта или mediaOk истина, предел 3 с), затем факт первого роста позиции (предел 5 с);
// утверждение то же, что в правленом Р1: позиция после восстановления не меньше posBefore
// минус 0,3 с — отказ «откат позиции». Ожидаемый результат на текущем коде — отказы, это и
// есть воспроизведение дефекта (решение ведущего по T112y-b): restore-ветка MediaOpened
// пишет в позицию значение слота, а при смене во время незавершённого открытия слот
// получает ноль (ViewsFeature.cs:226 «mediaOk ? media.Position : TimeSpan.Zero»); числа
// повторов печатаются всегда, зависать сегмент не должен (все ожидания с пределами).
// Ожидания только факты (MediaPositionWait.Until, MainWindow.WaitFor), без фиксированных
// пауз; цикл 10 повторов, признак отказавшего повтора один на повтор (ревью T112y-a-b,
// замечание 2), между повторами носитель возвращается в идущее состояние, диагностика
// продукта сливается в журнал рядом со своим повтором (ревью T112y-a, замечание 4), как в
// трёх существующих сегментах (T112y-runs.md, дополнение).
using System;
using System.Globalization;
using System.Threading.Tasks;

namespace DanceLab.Player
{
    /// <summary>Сегменты «одна смена во время незавершённого открытия» и Р4 «две смены во
    /// время незавершённого открытия» прогона stress (T112y-b1): цикл 10 повторов, посадка
    /// на полосу 1,0 с, смена ракурса без ожидания mediaOk, факт открытия и первого роста,
    /// позиция после восстановления не меньше позиции до смены минус 0,3 с.</summary>
    internal sealed class UiOpenRaceOpeningRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly CultureInfo inv;

        public UiOpenRaceOpeningRegression(MainWindow window, RegressionChecks checks, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.inv = inv;
        }

        public Task RunOne(Func<string, Task<bool>> EnsurePlayingAsync, Func<string, double, Task<bool>> StopPoseRunwayAsync)
        {
            return RunCore("Р-откр", "одной сменой во время открытия", "одна смена во время открытия",
                "одна смена во время открытия: носитель продолжает с позиции смены",
                1, EnsurePlayingAsync, StopPoseRunwayAsync);
        }

        public Task RunTwice(Func<string, Task<bool>> EnsurePlayingAsync, Func<string, double, Task<bool>> StopPoseRunwayAsync)
        {
            return RunCore("Р4", "двумя сменами во время открытия (Р4)", "две смены во время открытия",
                "две смены во время открытия: носитель продолжает с позиции смены",
                2, EnsurePlayingAsync, StopPoseRunwayAsync);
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

        // событие открытия: строка «музыка-открыта», появившаяся после смен (CarrierEvents.cs:116),
        // или mediaOk истина (T112y-b1); строки считаются от метки перед сменой
        private bool OpenedSince(int baseIndex)
        {
            for (var i = baseIndex; i < window.restartState.DiagLines.Count; i++)
            {
                if (window.restartState.DiagLines[i].Contains("музыка-открыта"))
                {
                    return true;
                }
            }

            return false;
        }

        private async Task RunCore(string label, string runwayLabel, string segmentName, string checkName,
            int switches, Func<string, Task<bool>> EnsurePlayingAsync, Func<string, double, Task<bool>> StopPoseRunwayAsync)
        {
            var failedRepeats = 0;
            for (var n = 1; n <= 10; n++)
            {
                var failed = false; // повтор отказал, если отказала хотя бы одна его проверка (ревью T112y-a-b, замечание 2)
                var playing = await EnsurePlayingAsync(label + " проход " + n.ToString(inv) + ": возвращение в идущее состояние");
                if (!playing)
                {
                    failed = true; // отказ возвращения — отказ повтора (ревью T112y-a, заметка 4)
                }

                var landed = await StopPoseRunwayAsync(runwayLabel, 1.0);
                if (!landed)
                {
                    failed = true; // отказ посадки — отказ повтора (ревью T112y-a-c, замечание 2)
                }

                var cam = window.viewsFeature.CurrentCamera ?? "c01"; // образец UiGameScreensRegression.cs:104
                var camA = cam == "c01" ? "c02" : "c01";
                var posBefore = window.media.Position.TotalSeconds; // позиция до смены (T112y-b1)
                // смена сразу после посадки, не дожидаясь mediaOk истины (T112y-b1); вторая
                // смена в том же обороте диспетчера, без ожидания между ними (как в Р1)
                window.SwitchAngle(camA);
                if (switches == 2)
                {
                    window.SwitchAngle(cam);
                }

                var switched = window.viewsFeature.CurrentCamera == (switches == 2 ? cam : camA);
                if (!switched)
                {
                    // файла другой камеры нет, SwitchAngle вышел молча (ViewsFeature.cs:221):
                    // повтор не считается PASS (ревью T112y-a, заметка 5)
                    failed = true;
                    checks.Assert(false, "смена ракурса недоступна",
                        "проход " + n.ToString(inv) + " из 10: ракурс=" + (window.viewsFeature.CurrentCamera ?? "null")
                        + ", ждали=" + (switches == 2 ? cam : camA) + ", было=" + cam);
                }

                var posCalls = window.media.Position.TotalSeconds; // чтение сразу после смен, в числа строки
                var diagBase = window.restartState.DiagLines.Count;
                var opened = await MainWindow.WaitFor(() =>
                    window.carrierState.MediaOk || OpenedSince(diagBase), TimeSpan.FromSeconds(3));
                var grew = await MediaPositionWait.Until(window, MediaPositionFactKind.FirstGrowth,
                    0.0, TimeSpan.FromSeconds(5));
                var posAfter = window.media.Position.TotalSeconds; // позиция после восстановления
                var noRollback = posAfter >= posBefore - 0.3;
                var ok = switched && opened && grew.Achieved && noRollback;
                if (!ok)
                {
                    failed = true;
                }

                var reason = string.Empty;
                if (!switched)
                {
                    reason += ", смена ракурса недоступна";
                }

                if (!opened)
                {
                    reason += ", открытие не зафиксировано за 3 с";
                }

                if (!grew.Achieved)
                {
                    reason += ", рост не зафиксирован за 5 с: pos=" + posAfter.ToString("0.000", inv) + "s";
                }

                if (!noRollback)
                {
                    reason += ", откат позиции: до=" + posBefore.ToString("0.000", inv)
                        + "s, после=" + posAfter.ToString("0.000", inv) + "s";
                }

                checks.Assert(ok, checkName,
                    "проход " + n.ToString(inv) + " из 10: до=" + posBefore.ToString("0.000", inv)
                    + "s, после-смен=" + posCalls.ToString("0.000", inv)
                    + "s, после=" + posAfter.ToString("0.000", inv)
                    + "s, прирост=" + (posAfter - posBefore).ToString("0.000", inv)
                    + "s, mediaOk=" + window.carrierState.MediaOk + ", paused=" + window.paused + reason);
                FlushDiagLines();
                if (failed)
                {
                    failedRepeats++;
                }
            }

            checks.Say("сегмент " + segmentName + ": повторов 10, отказавших повторов " + failedRepeats.ToString(inv));
        }
    }
}
