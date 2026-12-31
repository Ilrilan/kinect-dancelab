// Regression/UiOpenRaceSinglePassRegression.cs — разовые проходы Р1 и Р4 в наборе ui
// (T112y-c, specs/player/arch-critic-t109-change.md, решение ведущего по T112y-b, пункт 4):
// по одному повтору логики сегментов Р1 (UiOpenRaceAngleRegression) и Р4
// (UiOpenRaceOpeningRegression, RunTwiceOnce) сразу за проверками игры (RunUiRegression,
// после сегмента UiGameScreensRegression), постоянная защита дефекта отката позиции на
// фиксированном коде (T112y-b2). Цикла десяти повторов нет; ожидания те же, что в наборе
// stress: факт открытого носителя перед первой сменой (Р1), факт первого роста после
// второй смены с пределом 5 с, позиция после факта не меньше позиции до минус 0,3 с,
// mediaOk истинно; отказ печатает числа «до», «после» и «сразу-после-смен». Диагностика
// рестарта включена на время проходов и снята (SW8, как вокруг сегмента игры); обычная
// длительность проходов не больше 5 с, все ожидания с пределами.
using System;
using System.Globalization;
using System.Threading.Tasks;

namespace DanceLab.Player
{
    /// <summary>Разовые проходы Р1 и Р4 набора ui (T112y-c): один повтор каждого сегмента
    /// смен ракурса с ожиданиями набора stress; логика живёт в общих классах сегментов
    /// (UiOpenRaceAngleRegression, UiOpenRaceOpeningRegression), здесь только регистрация
    /// и имена проверок набора ui.</summary>
    internal sealed class UiOpenRaceSinglePassRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly CultureInfo inv;

        public UiOpenRaceSinglePassRegression(MainWindow window, RegressionChecks checks, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.inv = inv;
        }

        // регистрация в наборе ui сразу за проверками игры (RunUiRegression, T111f8sr):
        // вызов одной строкой — предел 200 строк кода на UiRegression.cs. Посадка в наборе
        // ui возвращает Task (отказ печатает строку и попадает в список отказов прогона),
        // сегментам нужен признак посадки: обёртка читает тот же факт по часам
        public static async Task RunAfterGameScreens(MainWindow window, RegressionChecks checks, CultureInfo inv,
            Func<string, double, Task> StopPoseRunwayAsync)
        {
            Func<string, double, Task<bool>> runway = async (label, targetSec) =>
            {
                await StopPoseRunwayAsync(label, targetSec);
                return window.ClockSeconds() <= targetSec + 0.3; // тот же факт, что в утверждении посадки
            };
            var passes = new UiOpenRaceSinglePassRegression(window, checks, inv);
            window.restartState.DiagForced = true;
            try
            {
                await passes.RunAngleOnce(passes.EnsurePlayingAsync, runway);
                await passes.RunOpeningOnce(passes.EnsurePlayingAsync, runway);
            }
            finally
            {
                window.restartState.DiagForced = false;
            }
        }

        // возвращение в идущее состояние — общий помощник сегментов (T112y-c)
        private Task<bool> EnsurePlayingAsync(string label)
        {
            return UiOpenRaceSupport.EnsurePlayingAsync(window, checks, label);
        }

        // Р1 одним повтором: имя проверки набора ui (T112y-c)
        private Task RunAngleOnce(Func<string, Task<bool>> EnsurePlayingAsync, Func<string, double, Task<bool>> StopPoseRunwayAsync)
        {
            var angle = new UiOpenRaceAngleRegression(window, checks, inv);
            return angle.Run(1, "две быстрые смены ракурса не откатывают позицию", EnsurePlayingAsync, StopPoseRunwayAsync);
        }

        // Р4 одним повтором: имя проверки набора ui (T112y-c)
        private Task RunOpeningOnce(Func<string, Task<bool>> EnsurePlayingAsync, Func<string, double, Task<bool>> StopPoseRunwayAsync)
        {
            var opening = new UiOpenRaceOpeningRegression(window, checks, inv);
            return opening.RunTwiceOnce("две смены во время незавершённого открытия не откатывают позицию",
                EnsurePlayingAsync, StopPoseRunwayAsync);
        }
    }
}
