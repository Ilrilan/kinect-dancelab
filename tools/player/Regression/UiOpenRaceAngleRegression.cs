// Regression/UiOpenRaceAngleRegression.cs — сегмент Р1 «две быстрые смены ракурса» прогона
// stress (T112y-a, specs/player/arch-critic-t109-change.md; правка T112y-b1, решение ведущего
// по T112y-b, пункт 1): перед первой сменой факт открытого носителя (mediaOk истина и первый
// рост позиции, MediaPositionWait.Until FirstGrowth, предел 5 с, по образцу
// UiGameScreensRegression.cs:224); позиция до первой смены (posBefore) читается после факта.
// Два вызова window.SwitchAngle подряд в одной очереди диспетчера, без ожидания между ними
// (смена ракурса по образцу UiGameScreensRegression.cs:117); сразу после второй смены
// позиция (posCalls) не меньше posBefore минус 0,3 с (отказ «откат позиции»), затем факт
// роста не меньше чем на 0,5 с от posBefore за окно контроля 1,5 с (допуск назад 0,3 с:
// порог posBefore + 0,2; max-маскирование снято, база роста равна posBefore, T112y-b1)
// и проверка MediaOk.
// Гонка (факты-t112y, окно 1; T112y-runs.md, дополнение): второй вызов читает уже сброшенную
// первым Source позицию и перезаписывает однослотовые pendingRestore/pendingResume до
// отработки MediaOpened первой смены; MediaOpened уходит в restore со слотом 0.000 и
// откатывает позицию играющего носителя к нулю (на прогонах 221 это пропускалось: база
// читалась после отката). Ожидания только факты (MediaPositionWait.Until); перед каждым
// повтором носитель возвращается в идущее состояние ожиданием факта (его отказ считается
// отказом повтора, ревью T112y-a, заметка 4) и садится на полосу seek без паузы (по образцу
// StopPoseRunwayAsync), чтобы цикл не упирался в конец записи (находка T109li). Ракурс
// меняется синхронно (ViewsFeature.cs:231), молчаливый выход без смены бывает только при
// отсутствии файла другой камеры (ViewsFeature.cs:221) — такой повтор считается отказом
// «смена ракурса недоступна», а не PASS (ревью T112y-a, заметка 5).
using System;
using System.Globalization;
using System.Threading.Tasks;

namespace DanceLab.Player
{
    /// <summary>Сегмент Р1 «две быстрые смены ракурса» прогона stress (T112y-a, T112y-b1):
    /// цикл 10 повторов, каждый повтор — факт открытого носителя, посадка на полосу, две
    /// смены ракурса подряд, проверка отката позиции сразу после второй смены, факт роста
    /// от позиции до первой смены за окно контроля 1,5 с и MediaOk.</summary>
    internal sealed class UiOpenRaceAngleRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly CultureInfo inv;

        public UiOpenRaceAngleRegression(MainWindow window, RegressionChecks checks, CultureInfo inv)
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

        public async Task Run(Func<string, Task<bool>> EnsurePlayingAsync, Func<string, double, Task<bool>> StopPoseRunwayAsync)
        {
            const string checkName = "две быстрые смены ракурса: носитель продолжает с позиции до первой смены";
            var failedRepeats = 0;
            for (var n = 1; n <= 10; n++)
            {
                var failed = false; // повтор отказал, если отказала хотя бы одна его проверка (ревью T112y-a-b, замечание 2)
                var playing = await EnsurePlayingAsync("Р1 проход " + n.ToString(inv) + ": возвращение в идущее состояние");
                if (!playing)
                {
                    failed = true; // отказ возвращения — отказ повтора (ревью T112y-a, заметка 4)
                }

                var landed = await StopPoseRunwayAsync("быстрыми сменами ракурса (Р1)", 1.0);
                if (!landed)
                {
                    failed = true; // отказ посадки — отказ повтора (ревью T112y-a-c, замечание 2)
                }

                // факт открытого носителя: mediaOk истина и первый рост позиции, предел 5 с
                // (T112y-b1, решение ведущего по T112y-b, пункт 1; образец UiGameScreensRegression.cs:224)
                var opened = await MediaPositionWait.Until(window, MediaPositionFactKind.FirstGrowth,
                    0.0, TimeSpan.FromSeconds(5));
                var carrierOpen = opened.Achieved && window.carrierState.MediaOk;
                if (!carrierOpen)
                {
                    failed = true;
                    checks.Assert(false, "носитель не открыт",
                        "проход " + n.ToString(inv) + " из 10: mediaOk=" + window.carrierState.MediaOk
                        + ", pos=" + window.media.Position.TotalSeconds.ToString("0.000", inv)
                        + "s, ожидание=" + opened.Elapsed.TotalSeconds.ToString("0.00", inv) + "s");
                }

                var cam = window.viewsFeature.CurrentCamera ?? "c01"; // образец UiGameScreensRegression.cs:104
                var camA = cam == "c01" ? "c02" : "c01";
                var posBefore = window.media.Position.TotalSeconds; // после факта открытого носителя (T112y-b1)
                // две смены подряд в одном обороте диспетчера, без ожидания между ними (T112y):
                // оба вызова и чтение ракурса синхронные, MediaOpened первой смены не успевает
                // отработать до второй; Dispatcher.BeginInvoke не нужен
                window.SwitchAngle(camA);
                var switched = window.viewsFeature.CurrentCamera == camA; // чтение ракурса как в соседнем сегменте (UiGameScreensRegression.cs:114)
                if (!switched)
                {
                    // файла другой камеры нет, SwitchAngle вышел молча (ViewsFeature.cs:221):
                    // повтор не считается PASS (ревью T112y-a, заметка 5)
                    failed = true;
                    checks.Assert(false, "смена ракурса недоступна",
                        "проход " + n.ToString(inv) + " из 10: ракурс=" + (window.viewsFeature.CurrentCamera ?? "null")
                        + ", ждали=" + camA + ", было=" + cam);
                }

                window.SwitchAngle(cam);
                var posCalls = window.media.Position.TotalSeconds;
                // позиция сразу после второй смены не меньше posBefore минус 0,3 с (T112y-b1);
                // на прогонах 221 здесь был откат 1.000 → 0.000, замаскированный max (T112y-runs.md,
                // дополнение, разделы 1 и 4)
                var noRollback = posCalls >= posBefore - 0.3;
                if (!noRollback)
                {
                    failed = true;
                }

                checks.Assert(noRollback, "откат позиции",
                    "проход " + n.ToString(inv) + " из 10: до=" + posBefore.ToString("0.000", inv)
                    + "s, после=" + posCalls.ToString("0.000", inv) + "s");
                // факт роста 0,5 с от posBefore с допуском назад 0,3 с: порог posBefore + 0,2;
                // max-маскирование снято, база роста равна posBefore (T112y-b1)
                var fact = await MediaPositionWait.Until(window, MediaPositionFactKind.Threshold,
                    posBefore + 0.2, TimeSpan.FromSeconds(1.5), () => !window.paused);
                var posAfter = window.media.Position.TotalSeconds;
                var ok = switched && fact.Achieved && window.carrierState.MediaOk;
                if (!ok)
                {
                    failed = true;
                }

                var reason = fact.Achieved ? string.Empty
                    : fact.RolledBack
                        ? ", откат: макс=" + fact.PrevPosition.ToString("0.000", inv) + "s, pos=" + fact.Position.ToString("0.000", inv) + "s"
                        : (fact.PausedAgain ? ", повторная пауза" : ", порог не достигнут")
                            + ": макс=" + fact.PrevPosition.ToString("0.000", inv) + "s, pos=" + fact.Position.ToString("0.000", inv) + "s";
                checks.Assert(ok, checkName,
                    "проход " + n.ToString(inv) + " из 10: до=" + posBefore.ToString("0.000", inv)
                    + "s, после=" + posAfter.ToString("0.000", inv)
                    + "s, прирост=" + (posAfter - posBefore).ToString("0.000", inv)
                    + "s, mediaOk=" + window.carrierState.MediaOk + ", paused=" + window.paused + reason);
                FlushDiagLines();
                if (failed)
                {
                    failedRepeats++;
                }
            }

            checks.Say("сегмент две быстрые смены ракурса: повторов 10, отказавших повторов " + failedRepeats.ToString(inv));
        }
    }
}
