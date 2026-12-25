// T111f4 (вход без вдвоём): имена исхода счёта в TargetId события LoginOutcome
// (specs/player/trial-pregame-states.md, «Вход (экран Login)», поправка 25.12.2026 08:45):
// фича входа подаёт событие с исходом (LoginFeature.StepRitual), условия строк шагов входа
// читают TargetId по этим именам (PreGameGuards.Login.cs, MainWindow.Flow.Login.cs).
// Образец оформления: PreGameGuards.Record.cs. Класс публичный, как PreGameGuards и
// Targets: константы зовёт фича входа в другом проекте (tools/player_trial), а ядро
// открывает internals только тестам ядра (CoreTestsVisibility.cs).

namespace DanceLab.Core.Flow
{
    /// <summary>Исход счёта входа в TargetId события LoginOutcome (T111f4): значение
    /// константы равно её имени.</summary>
    public static class RitualOutcomes
    {
        /// <summary>Перезапуск счёта (ветка RestartDue, S63).</summary>
        public const string Restart = "RitualRestart";

        /// <summary>Счёт окончен (ветка Finished: фаза Done или TimedOut).</summary>
        public const string Done = "RitualDone";

        /// <summary>Счёт не окончен по времени (ветка Finished, фаза TimedOut).</summary>
        public const string TimedOut = "RitualTimedOut";

        /// <summary>Приветствие готово (ветка GreetReady, S60).</summary>
        public const string Greet = "RitualGreet";

        /// <summary>Перезапись мерок окончена (ветка RemeasureFinished, S67).</summary>
        public const string Remeasured = "RitualRemeasured";

        /// <summary>Тела входа вдвоём пропали из кадра дольше допустимого (T111f4, вход
        /// вдвоём: ветка SwitchedSolo счёта мест, S-серия trial-duel).</summary>
        public const string BodiesLost = "RitualBodiesLost";
    }
}
