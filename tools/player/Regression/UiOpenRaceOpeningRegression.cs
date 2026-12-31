// Regression/UiOpenRaceOpeningRegression.cs — сегменты «одна смена на открытом носителе
// (контроль)» и Р4 «две смены во время незавершённого открытия» прогона stress (T112y-b1,
// переименование и правки формы T112y-b1-b; specs/player/arch-critic-t109-change.md,
// решение ведущего по T112y-b, пункт 1; Р4 тем же кодом одним повтором — разовый проход
// набора ui, T112y-c): посадка на полосу 1,0 с, затем сразу, не дожидаясь
// mediaOk истины, одна или две смены SwitchAngle (две — в одном обороте диспетчера, как
// в Р1); позиция до смены (posBefore) читается до первой. Ожидание mediaOk и строки
// «музыка-открыта» снято (T112y-b1-b, пункт 3): mediaOk в наборе истинен с первого открытия
// прогона (сброс только в загрузке записи, RecordCardLoader.cs:58), а строка дедуплицируется
// в повторах 2-10 (тот же номер рестарта, имя и дополнение, TrackClock.cs:109-113);
// единственный реальный факт после смен — первый рост позиции (предел 5 с), строка открытия,
// если канал её записал, уходит в диагностику повтора (FlushDiagLines). Утверждение то же,
// что в правленом Р1: позиция после первого роста не меньше posBefore минус 0,3 с — отказ
// «откат позиции». Контроль (одна смена на открытом носителе) ждёт PASS на любом коде:
// слот получает позицию смены (ViewsFeature.cs:226), восстановление возвращает её
// (CarrierEvents.cs:54); ожидаемый отказ на текущем коде — только Р4, это и есть
// воспроизведение дефекта (решение ведущего по T112y-b): второй вызов читает позицию,
// сброшенную первым Source, и перезаписывает слот нулём; числа повторов печатаются всегда,
// зависать сегмент не должен (все ожидания с пределами).
// Ракурс читается после первого вызова и до второго: молчаливый выход без смены
// (ViewsFeature.cs:221-223) отказывает повтор «смена не прошла» без второй смены (ревью
// T112y-b1, стоит поправить 1). Ожидания только факты (MediaPositionWait.Until), без
// фиксированных пауз; цикл повторов (десять в наборе stress, один в проходе ui), признак
// отказавшего повтора один на повтор (ревью
// T112y-a-b, замечание 2), между повторами носитель возвращается в идущее состояние,
// диагностика продукта сливается в журнал рядом со своим повтором (ревью T112y-a,
// замечание 4), как в остальных сегментах.
using System;
using System.Globalization;
using System.Threading.Tasks;

namespace DanceLab.Player
{
    /// <summary>Сегменты «одна смена на открытом носителе (контроль)» и Р4 «две смены во
    /// время незавершённого открытия» прогона stress (T112y-b1, T112y-b1-b; один повтор —
    /// разовый проход набора ui, T112y-c): цикл повторов, посадка на полосу 1,0 с, смена
    /// ракурса без ожидания mediaOk, факт первого роста, позиция после него не меньше
    /// позиции до смены минус 0,3 с.</summary>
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
            return RunCore("Р-контроль", "одной сменой на открытом носителе", "одна смена на открытом носителе (контроль)",
                "одна смена на открытом носителе (контроль): носитель продолжает с позиции смены",
                1, 10, EnsurePlayingAsync, StopPoseRunwayAsync);
        }

        public Task RunTwice(Func<string, Task<bool>> EnsurePlayingAsync, Func<string, double, Task<bool>> StopPoseRunwayAsync)
        {
            return RunCore("Р4", "двумя сменами во время незавершённого открытия (Р4)", "две смены во время незавершённого открытия",
                "две смены во время незавершённого открытия: носитель продолжает с позиции смены",
                2, 10, EnsurePlayingAsync, StopPoseRunwayAsync);
        }

        // разовый проход Р4 в наборе ui (T112y-c): один повтор с ожиданиями набора stress,
        // имя проверки у прохода своё («две смены во время незавершённого открытия не
        // откатывают позицию»)
        public Task RunTwiceOnce(string checkName, Func<string, Task<bool>> EnsurePlayingAsync,
            Func<string, double, Task<bool>> StopPoseRunwayAsync)
        {
            return RunCore("Р4", "двумя сменами во время незавершённого открытия (Р4)", "две смены во время незавершённого открытия",
                checkName, 2, 1, EnsurePlayingAsync, StopPoseRunwayAsync);
        }

        // слив строк диагностики продукта в журнал рядом со своим повтором (ревью T112y-a, замечание 4);
        // строка «музыка-открыта», если канал её записал, уходит в диагностику повтора здесь
        private void FlushDiagLines()
        {
            foreach (var line in window.restartState.DiagLines)
            {
                checks.Say(line);
            }

            window.restartState.DiagLines.Clear();
        }

        private async Task RunCore(string label, string runwayLabel, string segmentName, string checkName,
            int switches, int repeats, Func<string, Task<bool>> EnsurePlayingAsync, Func<string, double, Task<bool>> StopPoseRunwayAsync)
        {
            var failedRepeats = 0;
            for (var n = 1; n <= repeats; n++)
            {
                var passSuffix = " из " + repeats.ToString(inv); // «проход N из 10» у stress, «из 1» у прохода ui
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
                // смена сразу после посадки, не дожидаясь mediaOk истины (T112y-b1); ракурс
                // читается после первого вызова и до второго: молчаливый выход без смены
                // (ViewsFeature.cs:221-223) отказывает повтор без второй смены, иначе обе
                // смены прошли бы мимо и повтор был бы ложным PASS (ревью T112y-b1, стоит
                // поправить 1); вторая смена в том же обороте диспетчера, как в Р1
                window.SwitchAngle(camA);
                var switched = window.viewsFeature.CurrentCamera == camA;
                if (!switched)
                {
                    failed = true;
                    checks.Assert(false, "смена не прошла",
                        "проход " + n.ToString(inv) + passSuffix + ": ракурс=" + (window.viewsFeature.CurrentCamera ?? "null")
                        + ", ждали=" + camA + ", было=" + cam);
                }
                else if (switches == 2)
                {
                    window.SwitchAngle(cam);
                }

                var posCalls = window.media.Position.TotalSeconds; // чтение сразу после смен, в числа строки
                // факт первого роста — единственный реальный факт после смен: mediaOk в наборе
                // истинен с первого открытия прогона (сброс только в загрузке записи,
                // RecordCardLoader.cs:58), а строка «музыка-открыта» дедуплицируется в повторах
                // 2-10: тот же номер рестарта, имя и дополнение (TrackClock.cs:109-113), поэтому
                // ожидание строки дало бы ложные отказы; если канал строку записал, она уходит
                // в диагностику повтора через FlushDiagLines (T112y-b1-b, пункт 3); предел 5 с
                var grew = await MediaPositionWait.Until(window, MediaPositionFactKind.FirstGrowth,
                    0.0, TimeSpan.FromSeconds(5));
                var posAfter = window.media.Position.TotalSeconds; // позиция после восстановления
                var noRollback = posAfter >= posBefore - 0.3;
                var ok = switched && grew.Achieved && noRollback;
                if (!ok)
                {
                    failed = true;
                }

                var reason = string.Empty;
                if (!switched)
                {
                    reason += ", смена не прошла";
                }

                if (!grew.Achieved)
                {
                    reason += ", первый рост не достигнут за 5 с: pos=" + posAfter.ToString("0.000", inv) + "s";
                }

                if (!noRollback)
                {
                    reason += ", откат позиции: до=" + posBefore.ToString("0.000", inv)
                        + "s, после=" + posAfter.ToString("0.000", inv) + "s";
                }

                checks.Assert(ok, checkName,
                    "проход " + n.ToString(inv) + passSuffix + ": до=" + posBefore.ToString("0.000", inv)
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

            checks.Say("сегмент " + segmentName + ": повторов " + repeats.ToString(inv)
                + ", отказавших повторов " + failedRepeats.ToString(inv));
        }
    }
}
