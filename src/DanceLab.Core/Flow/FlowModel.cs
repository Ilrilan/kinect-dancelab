// T111f1: типы состояния, команды и переходов автомата состояний игры
// (specs/player/trial-architecture.md, Contract «Ядро: автомат состояний»).

namespace DanceLab.Core.Flow
{
    using System.Collections.Generic;

    /// <summary>
    /// Состояние игры: ступень, экран до игры и именованный шаг внутри экрана ("" — шага нет).
    /// </summary>
    public readonly record struct FlowState(Stage Stage, PreGameScreen Screen, string Step)
    {
        /// <summary>Состояние до игры: ступень PreGame, шаг по умолчанию пуст.</summary>
        public static FlowState PreGame(PreGameScreen screen, string step = "")
        {
            return new FlowState(Stage.PreGame, screen, step);
        }

        /// <summary>Игровое состояние: ступень Play, экран не используется.</summary>
        public static FlowState Play(string step)
        {
            return new FlowState(Stage.Play, default(PreGameScreen), step);
        }

        /// <summary>
        /// Имя состояния для журнала и тестов (T111f2b1): части через точку, пустые
        /// пропускаются — ступень, для PreGame экран, шаг, если не пуст.
        /// Примеры: PreGame.Styles, PreGame.Login.duo, Play, Play.pause.
        /// </summary>
        public string Name
        {
            get
            {
                var name = Stage.ToString();
                if (Stage == Stage.PreGame)
                {
                    name += "." + Screen;
                }

                if (!string.IsNullOrEmpty(Step))
                {
                    name += "." + Step;
                }

                return name;
            }
        }
    }

    /// <summary>
    /// Вид команды игрока (SA1): «да», «нет», «назад», нажатие цели, старт, продолжить,
    /// сначала, к трекам, повтор, листание; события попытки (T111f3a) — источник только
    /// Program, источники ввода их подать не могут.
    /// </summary>
    public enum CommandKind
    {
        Confirm,
        Cancel,
        Back,
        Press,
        Start,
        Resume,
        Restart,
        ToTracks,
        Retry,
        PageNext,
        PagePrev,
        CountdownTick,
        StartPoseHeld,
        PlaybackEnded,
        StopPoseFired,
        PauseScreensClosed,
    }

    /// <summary>Откуда пришла команда (SA1): источники переводят сырой ввод в команду и больше ничего не решают.</summary>
    public enum FlowSource
    {
        Gesture,
        Voice,
        Pointer,
        Keyboard,
        Program,
    }

    /// <summary>Команда игрока (T111f1 без TargetId-реестра целей: Press оставлен в виде, TargetId может быть пуст).</summary>
    public readonly record struct FlowCommand(CommandKind Kind, string? TargetId, FlowSource Source);

    /// <summary>
    /// Ключ строки таблицы (T111f2c1): вид команды и для Press — цель. Ключ (Press, "Start") и
    /// (Press, "SpeedDown") — разные строки (К8); у остальных видов цель в ключ не входит.
    /// </summary>
    public readonly record struct FlowKey(CommandKind Kind, string? TargetId);

    /// <summary>
    /// Одна строка таблицы: команда в состоянии ведёт в именованное состояние и исполняет
    /// действие. AlsoTo (T111f3a) — допустимые исходы, кроме первого (To — ожидаемый);
    /// null или пусто — исход один. Guard — имя условия строки из PlayerFlow.Guards или
    /// null (условия нет): строка применяется, только если её условие истинно; на этапе A
    /// изменения (specs/player/trial-architecture-change.md) условия пусты — Guard всегда
    /// null. AlsoTo и составные цели временно остаются до этапа B.
    /// </summary>
    public sealed record FlowEdge(
        FlowState To,
        string Action,
        IReadOnlyList<FlowState>? AlsoTo = null,
        string? Guard = null);

    /// <summary>
    /// Состояние и команда дают новое состояние и действие; Action — имя действия.
    /// AlsoTo (T111f3b0) — допустимые исходы исполненной строки, кроме ожидаемого To:
    /// координатор сверяет фактическое состояние окна с To или с одним из AlsoTo;
    /// null или пусто — исход один. Guard — имя условия строки из PlayerFlow.Guards или
    /// null (условия нет); на этапе A изменения (specs/player/trial-architecture-change.md)
    /// всегда null.
    /// </summary>
    public sealed record FlowStep(
        FlowState From,
        FlowCommand Command,
        FlowState To,
        string Action,
        IReadOnlyList<FlowState>? AlsoTo = null,
        string? Guard = null);
}
