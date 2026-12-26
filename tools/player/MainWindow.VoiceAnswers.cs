// T111f11b (specs/player/commands-change.md, S3): перечень шагов-вопросов голоса остаётся
// только для экрана входа: микрофон слушает на входе только на шагах, где у таблицы есть
// строки Confirm или Cancel (Question, Duo, Done.Known, Done.Suggest, Done.None,
// TimedOut.Known, TimedOut.Suggest, TimedOut.None; на Counting, NoSensor и Remeasure голос
// не слушает). Прежние ветки экранов сцены и настроек сняты: правило слушания S3
// (VoiceGate.UpdateVoice) разрешает все прочие экраны до игры, кроме главного меню.

namespace DanceLab.Player
{
    using DanceLab.Core.Flow;

    /// <summary>Часть MainWindow: перечень шагов-вопросов голоса экрана входа (T111f4b3, T111f11b).</summary>
    internal sealed partial class MainWindow
    {
        /// <summary>Голос слушает на шаге-вопросе экрана входа (T111f4b3, T111f11b, S3):
        /// шаги со строками Confirm или Cancel таблицы — Question, Duo, шесть шагов Done
        /// и TimedOut. Шаги вне перечня и все прочие экраны — ложь.</summary>
        internal static bool VoiceQuestionStep(PreGameScreen screen, string step)
        {
            return screen == PreGameScreen.Login
                && step is ("Question" or "Duo" or "Done.Known" or "Done.Suggest" or "Done.None"
                    or "TimedOut.Known" or "TimedOut.Suggest" or "TimedOut.None");
        }
    }
}
