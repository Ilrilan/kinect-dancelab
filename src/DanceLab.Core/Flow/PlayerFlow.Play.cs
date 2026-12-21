// T111f2c1+T111f3a2: часть таблицы PlayerFlow — корень ступени Play и помощники строк
// её шагов (specs/player/trial-play-states.md, «Таблица переходов ступени Play»). Пока
// ход танца не перенесён (T111f3b0), на корне остаётся строка-мост LegacyShake (цель —
// тот же корень, состояние не меняется, путь решает прежний код окна), и окно читает
// ступень Play как корень. Строки шагов задаются описаниями (строка с * — одно описание
// на оба варианта суффикса .Stop) и собираются по частям: WaitStartPose, Countdown,
// Prepare, Playing, Final, Preview — PlayerFlow.PlayStart.cs; Paused, PauseMenu —
// PlayerFlow.PlayPause.cs; PauseCamera, PauseViews — PlayerFlow.PlayScreens.cs.

namespace DanceLab.Core.Flow
{
    using System;
    using System.Collections.Generic;

    /// <summary>Часть таблицы: корень ступени Play, помощники строк шагов и сборка PlayRows.</summary>
    public static partial class PlayerFlow
    {
        private const string SameStep = "=same";

        // Корень ступени Play: ключ таблицы, пока ход танца не перенесён (T111f3b0) — строка одна.
        private static readonly FlowState PlayRoot = FlowState.Play(string.Empty);

        private static readonly IReadOnlyDictionary<FlowState, IReadOnlyDictionary<FlowKey, FlowEdge>> PlayRows =
            BuildPlayRows();

        /// <summary>Сборка PlayRows по частям: корень с мостом, затем строки шагов.</summary>
        private static IReadOnlyDictionary<FlowState, IReadOnlyDictionary<FlowKey, FlowEdge>> BuildPlayRows()
        {
            var play = new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, FlowEdge>>();
            play[PlayRoot] = Row(
                (CommandKind.Cancel, PlayRoot, "LegacyShake"));
            PlayStartRows(play);
            PlayPauseRows(play);
            PlayScreensRows(play);
            return play;
        }

        /// <summary>Клетка строки: вид команды, цель (у Press), действие, ожидаемый исход
        /// и допустимые другие исходы — токенами из списка контракта.</summary>
        private readonly struct PlayCell
        {
            public PlayCell(CommandKind kind, string? target, string action, string to, string[] also)
            {
                Kind = kind;
                Target = target;
                Action = action;
                To = to;
                Also = also;
            }

            /// <summary>Вид команды клетки.</summary>
            public CommandKind Kind { get; }

            /// <summary>Цель Press-клетки; у остальных видов — null.</summary>
            public string? Target { get; }

            /// <summary>Имя действия.</summary>
            public string Action { get; }

            /// <summary>Токен ожидаемого исхода.</summary>
            public string To { get; }

            /// <summary>Токены допустимых других исходов (могут быть пустыми).</summary>
            public string[] Also { get; }
        }

        /// <summary>Фабрика клетки строки.</summary>
        private static PlayCell Cell(CommandKind kind, string? target, string action, string to, params string[] also)
        {
            return new PlayCell(kind, target, action, to, also);
        }

        /// <summary>Строка обычного шага: пара PlaySteps.State(step) → строка клеток.</summary>
        private static void AddRow(
            Dictionary<FlowState, IReadOnlyDictionary<FlowKey, FlowEdge>> table,
            string step,
            params PlayCell[] cells)
        {
            var from = PlaySteps.State(step);
            table.Add(from, BuildRow(from, stop: false, cells));
        }

        /// <summary>Строка шага паузы: одно описание на два состояния — без суффикса и с .Stop.</summary>
        private static void AddPauseRow(
            Dictionary<FlowState, IReadOnlyDictionary<FlowKey, FlowEdge>> table,
            string pauseStep,
            params PlayCell[] cells)
        {
            var from = PlaySteps.State(pauseStep);
            table.Add(from, BuildRow(from, stop: false, cells));
            var fromStop = PlaySteps.State(pauseStep + PlaySteps.StopSuffix);
            table.Add(fromStop, BuildRow(fromStop, stop: true, cells));
        }

        /// <summary>Разворот клеток в строку: ключ — (вид, цель у Press, иначе null); ожидаемый
        /// исход — токен, разрешённый по варианту суффикса (пустой или неизвестный — ошибка);
        /// AlsoTo — разрешённые токены Also, без повторов и без ожидаемого исхода; пусто — null.</summary>
        private static IReadOnlyDictionary<FlowKey, FlowEdge> BuildRow(FlowState from, bool stop, PlayCell[] cells)
        {
            var row = new Dictionary<FlowKey, FlowEdge>(cells.Length);
            foreach (var cell in cells)
            {
                var to = Resolve(cell.To, from, stop)
                    ?? throw new InvalidOperationException(
                        "пустой или неизвестный токен исхода \"" + cell.To + "\" в строке шага " + from.Name);
                IReadOnlyList<FlowState>? also = null;
                if (cell.Also.Length > 0)
                {
                    var list = new List<FlowState>(cell.Also.Length);
                    foreach (var token in cell.Also)
                    {
                        var candidate = Resolve(token, from, stop);
                        if (candidate == null || to.Equals(candidate.Value) || list.Contains(candidate.Value))
                        {
                            continue;
                        }

                        list.Add(candidate.Value);
                    }

                    if (list.Count > 0)
                    {
                        also = list;
                    }
                }

                row.Add(
                    new FlowKey(cell.Kind, cell.Kind == CommandKind.Press ? cell.Target : null),
                    new FlowEdge(to, cell.Action, also));
            }

            return row;
        }

        /// <summary>Токен исхода → состояние: =same — тот же шаг (у строк паузы — тот же вариант
        /// суффикса); Name* — шаг паузы Name с вариантом суффикса; A|B — A без суффикса, B с
        /// суффиксом; PreGame.&lt;Экран&gt; — экран до игры; пустая часть — исхода нет (бывает
        /// только среди допустимых); неизвестный токен — InvalidOperationException с его именем.</summary>
        private static FlowState? Resolve(string token, FlowState from, bool stop)
        {
            if (token.Length == 0)
            {
                return null;
            }

            var bar = token.IndexOf('|');
            if (bar >= 0)
            {
                return Resolve(stop ? token.Substring(bar + 1) : token.Substring(0, bar), from, stop);
            }

            if (token == SameStep)
            {
                return from;
            }

            if (token.EndsWith("*", StringComparison.Ordinal))
            {
                var name = token.Substring(0, token.Length - 1);
                return FlowState.Play(stop ? name + PlaySteps.StopSuffix : name);
            }

            if (token.StartsWith("PreGame.", StringComparison.Ordinal))
            {
                var screen = (PreGameScreen)Enum.Parse(typeof(PreGameScreen), token.Substring("PreGame.".Length));
                return FlowState.PreGame(screen);
            }

            if (PlaySteps.IsPlayStep(token))
            {
                return FlowState.Play(token);
            }

            throw new InvalidOperationException(
                "неизвестный токен исхода \"" + token + "\" в строке шага " + from.Name);
        }
    }
}
