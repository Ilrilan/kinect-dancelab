// Regression/UiOpenRaceSupport.cs — общий помощник сегментов открытий носителя (T112y-c):
// возвращение носителя в идущее состояние, общее для набора stress (локальная функция
// RunStressRegression) и разовых проходов набора ui (UiOpenRaceSinglePassRegression);
// тело перенесено из RunStressRegression слово в слово (T112y-a), чтобы не дублировать.
using System;
using System.Threading.Tasks;
using System.Windows.Input;

namespace DanceLab.Player
{
    /// <summary>Общий помощник сегментов открытий носителя (T112y-c): возвращение носителя
    /// в идущее состояние — пауза продолжается клавишей (тот же путь, что в сегментах ui,
    /// S102), затем факт первого роста позиции; итог печатает строку через общий журнал
    /// проверок, чтобы попасть в RESULT (ревью T112y-a-b, замечание 3); отказ считается
    /// отказом повтора (ревью T112y-a, заметка 4).</summary>
    internal static class UiOpenRaceSupport
    {
        public static async Task<bool> EnsurePlayingAsync(MainWindow window, RegressionChecks checks, string label)
        {
            if (window.paused)
            {
                window.SendKey(Key.Space); // тот же путь продолжения, что в сегментах ui (S102)
            }

            var grew = await MediaPositionWait.Until(window, MediaPositionFactKind.FirstGrowth, 0.0, TimeSpan.FromSeconds(8));
            checks.Assert(grew.Achieved, label, "pos=" + window.Pos() + "s paused=" + window.paused);
            return grew.Achieved;
        }
    }
}
