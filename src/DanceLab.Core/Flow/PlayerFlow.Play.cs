// T111f2c1+T111f3a2+T111f3b0: часть таблицы PlayerFlow — помощники строк шагов ступени
// Play (specs/player/trial-play-states.md, «Таблица переходов ступени Play»). Таблица
// ступени Play — единственный источник хода танца: строк-мостов на ней нет (мост
// LegacyShake и корневой ключ сняты T111f3b0 — «нет» покачиванием и кнопкой идут
// настоящими строками Cancel шагов паузы). Строки шагов задаются описаниями (строка
// с * — одно описание на оба варианта суффикса .Stop) и собираются по частям:
// WaitStartPose, Countdown, Prepare, Playing, Final, Preview — PlayerFlow.PlayStart.cs;
// Paused, PauseMenu — PlayerFlow.PlayPause.cs; PauseCamera, PauseViews —
// PlayerFlow.PlayScreens.cs. С этапа B, задачи B2 (изменение
// specs/player/trial-architecture-change.md) у клетки может быть список вариантов
// с условиями: выбор исхода делает условие строки, у каждого варианта ровно одна цель.

namespace DanceLab.Core.Flow
{
    using System;
    using System.Collections.Generic;

    /// <summary>Часть таблицы: помощники строк шагов ступени Play и сборка PlayRows.</summary>
    public static partial class PlayerFlow
    {
        private const string SameStep = "=same";

        private static readonly IReadOnlyDictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> PlayRows =
            BuildPlayRows();

        /// <summary>Сборка PlayRows по частям: только строки шагов — таблица ступени Play
        /// единственный источник хода танца, корня и строк-мостов на ней нет.</summary>
        private static IReadOnlyDictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> BuildPlayRows()
        {
            var play = new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>();
            PlayStartRows(play);
            PlayPauseRows(play);
            PlayScreensRows(play);
            return play;
        }

        /// <summary>Вариант клетки: условие строки (null — безусловный), действие, токен
        /// исхода и токены допустимых других исходов (с этапа B, задачи B2 у варианта
        /// ровно одна цель).</summary>
        private readonly struct PlayVariant
        {
            public PlayVariant(string? guard, string action, string to, string[] also)
            {
                Guard = guard;
                Action = action;
                To = to;
                Also = also;
            }

            /// <summary>Имя условия строки; null — вариант без условия.</summary>
            public string? Guard { get; }

            /// <summary>Имя действия.</summary>
            public string Action { get; }

            /// <summary>Токен исхода варианта.</summary>
            public string To { get; }

            /// <summary>Токены допустимых других исходов (могут быть пустыми).</summary>
            public string[] Also { get; }
        }

        /// <summary>Клетка строки: вид команды, цель (у Press) и упорядоченные варианты —
        /// один (клетка Cell) или несколько (клетка Choice, этап B: применяется первый
        /// вариант с истинным условием, безусловный вариант последний).</summary>
        private readonly struct PlayCell
        {
            public PlayCell(CommandKind kind, string? target, PlayVariant[] variants)
            {
                Kind = kind;
                Target = target;
                Variants = variants;
            }

            /// <summary>Вид команды клетки.</summary>
            public CommandKind Kind { get; }

            /// <summary>Цель Press-клетки; у остальных видов — null.</summary>
            public string? Target { get; }

            /// <summary>Варианты клетки в порядке применения.</summary>
            public PlayVariant[] Variants { get; }
        }

        /// <summary>Фабрика клетки строки с одним вариантом.</summary>
        private static PlayCell Cell(CommandKind kind, string? target, string action, string to, params string[] also)
        {
            return new PlayCell(kind, target, new[] { new PlayVariant(null, action, to, also) });
        }

        /// <summary>Вариант клетки с условием (B2): применяется, когда условие с этим именем
        /// истинно; у варианта ровно одна цель.</summary>
        private static PlayVariant When(string guard, string action, string to)
        {
            return new PlayVariant(guard, action, to, Array.Empty<string>());
        }

        /// <summary>Безусловный вариант клетки (B2): применяется, когда ни одно условие
        /// клетки не истинно; клетка может состоять и только из условных вариантов — тогда
        /// при ложных всех условиях автомат пишет строку отказа (S5).</summary>
        private static PlayVariant Plain(string action, string to)
        {
            return new PlayVariant(null, action, to, Array.Empty<string>());
        }

        /// <summary>Клетка-выбор (B2): упорядоченные варианты «условие, действие, цель»;
        /// применяется первый вариант с истинным условием, безусловный вариант — последний.</summary>
        private static PlayCell Choice(CommandKind kind, string? target, params PlayVariant[] variants)
        {
            return new PlayCell(kind, target, variants);
        }

        /// <summary>Клетка «Сначала» шага (B2): через ожидание начальной позы, перезапуск
        /// отсчёта или пуск с нуля — решают условия строки.</summary>
        private static PlayCell RestartCell()
            => Choice(CommandKind.Restart, null,
                When(PlayGuards.GateWanted, "RestartHeld", PlaySteps.WaitStartPose),
                When(PlayGuards.CountdownRunning, "RestartCountdown", PlaySteps.Countdown),
                Plain("Restart", PlaySteps.Playing));

        /// <summary>Клетка «Старт» (и Retry итогов, B2): через ожидание начальной позы или
        /// отсчёт попытки.</summary>
        private static PlayCell StartCell(CommandKind kind)
            => Choice(kind, null,
                When(PlayGuards.GateWanted, "StartHeld", PlaySteps.WaitStartPose),
                Plain("Start", PlaySteps.Countdown));

        /// <summary>Клетка «плей/пауза» на идущем треке (B1): пауза с меню; носитель не открыт —
        /// отказа нет, ничего не меняется.</summary>
        private static PlayCell PauseCell()
            => Choice(CommandKind.Press, Targets.PlayPause,
                When(PlayGuards.CarrierOpen, "Pause", PlaySteps.PauseMenu));

        /// <summary>Клетка «плей/пауза» под итоговой карточкой (B1): идущий носитель — пауза под
        /// карточкой; носитель на конце — рестарт с нуля (T20); иначе продолжение под карточкой.
        /// Шаг под карточкой не меняется.</summary>
        private static PlayCell FinalPlayPauseCell()
            => Choice(CommandKind.Press, Targets.PlayPause,
                When(PlayGuards.CarrierMoving, "Pause", PlaySteps.Final),
                When(PlayGuards.CarrierAtEnd, "RestartFromEnd", PlaySteps.Playing),
                When(PlayGuards.CarrierOpen, "Resume", PlaySteps.Final));

        /// <summary>Клетка продолжения с паузы (B1): пауза после позы остановки — откат и отсчёт
        /// «Приготовиться»; музыка кончилась — часы хвоста; носитель на конце — рестарт с нуля;
        /// иначе продолжение с места. Одно описание на оба варианта суффикса: вариант Rollback
        /// срабатывает только у состояния с суффиксом .Stop.</summary>
        private static PlayCell ResumeCell(CommandKind kind, string? target)
            => Choice(kind, target,
                When(PlayGuards.Rollback, "ResumeWithRollback", PlaySteps.Prepare),
                When(PlayGuards.MusicEnded, "ResumeTail", PlaySteps.Playing),
                When(PlayGuards.CarrierAtEnd, "RestartFromEnd", PlaySteps.Playing),
                When(PlayGuards.CarrierOpen, "Resume", PlaySteps.Playing));

        /// <summary>Клетка тика отсчёта «Приготовиться» (B1): не последний тик — следующее число;
        /// носитель не открыт — отсчёт кончается без пуска, трек остаётся на паузе; музыка кончилась,
        /// носитель на конце или обычный пуск — продолжение.</summary>
        private static PlayCell PrepareTickCell()
            => Choice(CommandKind.CountdownTick, null,
                When(PlayGuards.CountdownNotLastTick, "CountdownTickStep", PlaySteps.Prepare),
                When(PlayGuards.CarrierClosed, "PrepareEndHalted", PlaySteps.Paused),
                When(PlayGuards.MusicEnded, "PrepareEndTail", PlaySteps.Playing),
                When(PlayGuards.CarrierAtEnd, "PrepareEndRestart", PlaySteps.Playing),
                Plain("PrepareEnd", PlaySteps.Playing));

        /// <summary>Клетка срабатывания позы остановки на идущем треке (B3): пауза с меню и
        /// отметкой отката.</summary>
        private static PlayCell StopPoseCell()
            => Choice(CommandKind.StopPoseFired, null,
                When(PlayGuards.CarrierOpen, "PauseByStopPose", PlaySteps.PauseMenu + PlaySteps.StopSuffix));

        /// <summary>Клетка «экран положений» на идущем треке (B5): пауза с меню и экран положений;
        /// вне игры или с закрытым носителем экрана нет: отказ по условию (S5).</summary>
        private static PlayCell PlayingPauseCameraCell()
            => Choice(CommandKind.Press, Targets.PauseCameraScreen,
                When(PlayGuards.CameraScreensOnPlay, "PauseAndOpenPauseCamera", PlaySteps.PauseCamera));

        /// <summary>Клетка «ракурс» на экранах паузы (B5): ракурс доступен: выбор закрывает экраны
        /// и ведёт в меню паузы; иначе экран остаётся. Цели с тем же суффиксом, что у прежнего шага.</summary>
        private static PlayCell PauseAngleCell(CommandKind kind, string target, string screenStep)
            => Choice(kind, target,
                When(PlayGuards.AngleAvailable, "SwitchAngle", PlaySteps.PauseMenu + "*"),
                Plain("SwitchAngle", screenStep + "*"));

        /// <summary>Строка обычного шага: пара PlaySteps.State(step) → строка клеток.</summary>
        private static void AddRow(
            Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> table,
            string step,
            params PlayCell[] cells)
        {
            var from = PlaySteps.State(step);
            table.Add(from, BuildRow(from, stop: false, cells));
        }

        /// <summary>Строка шага паузы: одно описание на два состояния — без суффикса и с .Stop.</summary>
        private static void AddPauseRow(
            Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> table,
            string pauseStep,
            params PlayCell[] cells)
        {
            var from = PlaySteps.State(pauseStep);
            table.Add(from, BuildRow(from, stop: false, cells));
            var fromStop = PlaySteps.State(pauseStep + PlaySteps.StopSuffix);
            table.Add(fromStop, BuildRow(fromStop, stop: true, cells));
        }

        /// <summary>Разворот клеток в строку: ключ — (вид, цель у Press, иначе null); на ключ —
        /// варианты клетки по порядку (клетка может состоять и только из условных вариантов —
        /// тогда при ложных всех условиях автомат пишет строку отказа, S5; безусловный вариант,
        /// если он есть, последний, иначе InvalidOperationException с именем шага и вида команды:
        /// после безусловного варианта условные не имеют смысла); ожидаемый исход —
        /// токен, разрешённый по варианту суффикса (пустой или неизвестный — ошибка); AlsoTo —
        /// разрешённые токены Also, без повторов и без ожидаемого исхода; пусто — null.</summary>
        private static IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>> BuildRow(FlowState from, bool stop, PlayCell[] cells)
        {
            var row = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>>(cells.Length);
            foreach (var cell in cells)
            {
                var edges = new List<FlowEdge>(cell.Variants.Length);
                foreach (var variant in cell.Variants)
                {
                    var to = Resolve(variant.To, from, stop)
                        ?? throw new InvalidOperationException(
                            "пустой или неизвестный токен исхода \"" + variant.To + "\" в строке шага " + from.Name);
                    IReadOnlyList<FlowState>? also = null;
                    if (variant.Also.Length > 0)
                    {
                        var list = new List<FlowState>(variant.Also.Length);
                        foreach (var token in variant.Also)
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

                    edges.Add(new FlowEdge(to, variant.Action, also, variant.Guard));
                }

                var unguardedSeen = false;
                foreach (var edge in edges)
                {
                    if (edge.Guard == null)
                    {
                        unguardedSeen = true;
                    }
                    else if (unguardedSeen)
                    {
                        throw new InvalidOperationException(
                            "условный вариант после безусловного: шаг " + from.Name + ", команда " + cell.Kind);
                    }
                }

                row.Add(
                    new FlowKey(cell.Kind, cell.Kind == CommandKind.Press ? cell.Target : null),
                    edges);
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
