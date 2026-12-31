// Regression/UiOpenRaceAngleRegression.cs — сегмент Р1 «две быстрые смены ракурса» прогона
// stress (T112y-a, specs/player/arch-critic-t109-change.md; правки T112y-b1 и T112y-b1-b,
// решение ведущего по T112y-b, пункт 1; тот же код одним повтором — разовый проход набора
// ui, T112y-c): посадка на полосу seek без паузы, затем факт
// открытого носителя (mediaOk истина и первый рост позиции, MediaPositionWait.Until
// FirstGrowth, предел 5 с, по образцу UiGameScreensRegression.cs:224); позиция до первой
// смены (posBefore) читается после факта. Два вызова window.SwitchAngle подряд в одной
// очереди диспетчера, без ожидания между ними (смена ракурса по образцу
// UiGameScreensRegression.cs:117); позиция сразу после второй смены читается только числом
// в строке отказа (до MediaOpened геттер даёт позицию, сброшенную заменой Source, ревью
// T112y-b1, блокирует 1), затем факт первого роста (предел 5 с) и позиция после факта не
// меньше posBefore минус 0,3 с (отказ «откат позиции», форма Р4), затем факт роста не
// меньше чем на 0,5 с от posBefore за окно контроля 1,5 с (допуск назад 0,3 с: порог
// posBefore + 0,2; max-маскирование снято, база роста равна posBefore, T112y-b1) и
// проверка MediaOk.
// Гонка (факты-t112y, окно 1; T112y-runs.md, дополнение): второй вызов читает уже сброшенную
// первым Source позицию и перезаписывает однослотовые pendingRestore/pendingResume до
// отработки MediaOpened первой смены; MediaOpened уходит в restore со слотом 0.000 и
// откатывает позицию играющего носителя к нулю (на прогонах 221 это пропускалось: база
// читалась после отката, а детектор стоял до события восстановления). Ожидания только факты
// (MediaPositionWait.Until); перед каждым повтором носитель возвращается в идущее состояние
// ожиданием факта (его отказ считается отказом повтора, ревью T112y-a, заметка 4), отказ
// факта открытого носителя завершает повтор без смен (ревью T112y-b1, заметка 4); посадка
// на полосу по образцу StopPoseRunwayAsync, чтобы цикл не упирался в конец записи (находка
// T109li). Ракурс меняется синхронно (ViewsFeature.cs:231), молчаливый выход без смены
// бывает только при отсутствии файла другой камеры (ViewsFeature.cs:221) — такой повтор
// считается отказом «смена ракурса недоступна», а не PASS (ревью T112y-a, заметка 5).
using System;
using System.Globalization;
using System.Threading.Tasks;

namespace DanceLab.Player
{
    /// <summary>Сегмент Р1 «две быстрые смены ракурса» прогона stress (T112y-a, T112y-b1,
    /// T112y-b1-b; один повтор — разовый проход набора ui, T112y-c): цикл повторов (десять
    /// в наборе stress, один в проходе ui), каждый повтор — посадка на полосу, затем факт
    /// открытого носителя, две смены ракурса подряд, факт первого роста и проверка отката
    /// позиции после него, факт роста 0,5 с от позиции до первой смены за окно контроля
    /// 1,5 с и MediaOk.</summary>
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

        public Task Run(Func<string, Task<bool>> EnsurePlayingAsync, Func<string, double, Task<bool>> StopPoseRunwayAsync)
        {
            // набор stress: десять повторов со своим именем проверки (T112y-a)
            return Run(10, "две быстрые смены ракурса: носитель продолжает с позиции до первой смены",
                EnsurePlayingAsync, StopPoseRunwayAsync);
        }

        // цикл повторов: десять в наборе stress, один в разовом проходе набора ui (T112y-c);
        // имя проверки — параметр: у прохода ui своё («две быстрые смены ракурса не откатывают
        // позицию»); итог печатается всегда, зависать сегмент не должен (все ожидания с пределами)
        public async Task Run(int repeats, string checkName, Func<string, Task<bool>> EnsurePlayingAsync,
            Func<string, double, Task<bool>> StopPoseRunwayAsync)
        {
            var failedRepeats = 0;
            for (var n = 1; n <= repeats; n++)
            {
                var passSuffix = " из " + repeats.ToString(inv); // «проход N из 10» у stress, «из 1» у прохода ui
                if (await RepeatAsync(n, passSuffix, checkName, EnsurePlayingAsync, StopPoseRunwayAsync))
                {
                    failedRepeats++; // повтор отказал, если отказала хотя бы одна его проверка (ревью T112y-a-b, замечание 2)
                }
            }

            checks.Say("сегмент две быстрые смены ракурса: повторов " + repeats.ToString(inv)
                + ", отказавших повторов " + failedRepeats.ToString(inv));
        }

        // один повтор Р1, возвращает признак отказавшего повтора (ревью T112y-a-b, замечание 2);
        // тело вынесено из Run по пределу 80 строк кода на метод (T112y-b1-b); номер прохода и
        // суффикс «из N» приходят параметрами: у разового прохода ui он «из 1» (T112y-c)
        private async Task<bool> RepeatAsync(int n, string passSuffix, string checkName, Func<string, Task<bool>> EnsurePlayingAsync,
            Func<string, double, Task<bool>> StopPoseRunwayAsync)
        {
            var failed = false;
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
            var opened = await MediaPositionWait.Until(window, MediaPositionFactKind.FirstGrowth, 0.0, TimeSpan.FromSeconds(5));
            var carrierOpen = opened.Achieved && window.carrierState.MediaOk;
            if (!carrierOpen)
            {
                checks.Assert(false, "носитель не открыт",
                    "проход " + n.ToString(inv) + passSuffix + ": mediaOk=" + window.carrierState.MediaOk
                    + ", pos=" + window.media.Position.TotalSeconds.ToString("0.000", inv)
                    + "s, ожидание=" + opened.Elapsed.TotalSeconds.ToString("0.00", inv) + "s");
                FlushDiagLines();
                return true; // отказ факта открытого носителя завершает повтор без смен (ревью T112y-b1, заметка 4)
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
                    "проход " + n.ToString(inv) + passSuffix + ": ракурс=" + (window.viewsFeature.CurrentCamera ?? "null")
                    + ", ждали=" + camA + ", было=" + cam);
            }

            window.SwitchAngle(cam);
            // чтение сразу после смены — только число в строке отказа: в том же обороте
            // диспетчера, до MediaOpened, геттер даёт позицию, сброшенную заменой Source
            // (ViewsFeature.cs:241), и от содержимого слота не зависит (ревью T112y-b1, блокирует 1)
            var posCalls = window.media.Position.TotalSeconds;
            // факт первого роста: до открытия носителя позиция расти не может (ревью
            // T112y-b1, блокирует 1; форма Р4, UiOpenRaceOpeningRegression.cs:123-124), предел 5 с
            var grew = await MediaPositionWait.Until(window, MediaPositionFactKind.FirstGrowth, 0.0, TimeSpan.FromSeconds(5));
            var posGrew = window.media.Position.TotalSeconds; // позиция после факта роста, её судит откат
            // позиция после восстановления не меньше posBefore минус 0,3 с (T112y-b1-b, форма Р4);
            // на прогонах 221 откат 1.000 → 0.000 маскировался max и чтением до MediaOpened
            // (T112y-runs.md, дополнение, разделы 1 и 4)
            var noRollback = grew.Achieved && posGrew >= posBefore - 0.3;
            if (!noRollback)
            {
                failed = true;
            }

            checks.Assert(noRollback, "откат позиции", grew.Achieved
                ? "проход " + n.ToString(inv) + passSuffix + ": до=" + posBefore.ToString("0.000", inv)
                    + "s, после=" + posGrew.ToString("0.000", inv)
                    + "s, сразу-после-смен=" + posCalls.ToString("0.000", inv) + "s"
                : "проход " + n.ToString(inv) + passSuffix + ": первый рост не достигнут за 5 с"
                    + ": pos=" + window.media.Position.TotalSeconds.ToString("0.000", inv)
                    + "s, ожидание=" + grew.Elapsed.TotalSeconds.ToString("0.00", inv) + "s");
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
                "проход " + n.ToString(inv) + passSuffix + ": до=" + posBefore.ToString("0.000", inv)
                + "s, после=" + posAfter.ToString("0.000", inv)
                + "s, прирост=" + (posAfter - posBefore).ToString("0.000", inv)
                + "s, mediaOk=" + window.carrierState.MediaOk + ", paused=" + window.paused + reason);
            FlushDiagLines();
            return failed;
        }
    }
}
