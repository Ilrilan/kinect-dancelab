// Regression/UiOpenRaceAngleRegression.cs — сегмент Р1 «две быстрые смены ракурса» прогона
// stress (T112y-a, specs/player/arch-critic-t109-change.md): два вызова window.SwitchAngle
// подряд в одной очереди диспетчера, без ожидания между ними (смена ракурса по образцу
// UiGameScreensRegression.cs:117), затем ожидание факта роста позиции не меньше чем на
// 0,5 с за окно контроля от позиции второй смены (допуск назад 0,3 с) и проверка MediaOk.
// Гонка (факты-t112y, окно 1): второй вызов перезаписывает однослотовые pendingRestore/
// pendingResume до отработки MediaOpened первой смены; повторный MediaOpened уходит в ветку
// open и при holdAtZero ставит паузу и ноль — «открыт, но не идёт». Ожидания только факты
// (MediaPositionWait.Until); перед каждым повтором носитель возвращается в идущее состояние
// ожиданием факта (его отказ считается отказом повтора, ревью T112y-a, заметка 4) и садится
// на полосу seek без паузы (по образцу StopPoseRunwayAsync), чтобы цикл не упирался в конец
// записи (находка T109li). Ракурс меняется синхронно (ViewsFeature.cs:231), молчаливый выход
// без смены бывает только при отсутствии файла другой камеры (ViewsFeature.cs:221) — такой
// повтор считается отказом «смена ракурса недоступна», а не PASS (ревью T112y-a, заметка 5).
using System;
using System.Globalization;
using System.Threading.Tasks;

namespace DanceLab.Player
{
    /// <summary>Сегмент Р1 «две быстрые смены ракурса» прогона stress (T112y-a): цикл
    /// 10 повторов, каждый повтор — посадка на полосу, две смены ракурса подряд, факт
    /// роста от позиции второй смены за окно контроля 1,5 с и MediaOk.</summary>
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
            const string checkName = "две быстрые смены ракурса: носитель продолжает с позиции второй смены";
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
                var cam = window.viewsFeature.CurrentCamera ?? "c01"; // образец UiGameScreensRegression.cs:104
                var camA = cam == "c01" ? "c02" : "c01";
                var posBefore = window.media.Position.TotalSeconds;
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
                // позиция второй смены: restore сядет на pendingRestore, снятый вторым вызовом;
                // max — на случай, если чтение сразу после смен возвращает уже сброшенную позицию
                var basePos = Math.Max(posBefore, posCalls);
                // факт роста 0,5 с от позиции второй смены с допуском назад 0,3 с: порог basePos + 0,2
                var fact = await MediaPositionWait.Until(window, MediaPositionFactKind.Threshold,
                    basePos + 0.2, TimeSpan.FromSeconds(1.5), () => !window.paused);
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
                    "проход " + n.ToString(inv) + " из 10: до=" + basePos.ToString("0.000", inv)
                    + "s, после=" + posAfter.ToString("0.000", inv)
                    + "s, прирост=" + (posAfter - basePos).ToString("0.000", inv)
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
