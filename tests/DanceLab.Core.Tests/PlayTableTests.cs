// T111f3a2+этап B (B2, B1, B3): тесты ядра — полнота строк ступени Play в PlayerFlow.Table
// (specs/player/trial-play-states.md, «Таблица переходов ступени Play»; изменение
// specs/player/trial-architecture-change.md): у каждого из 14 шагов ровно строки
// контракта — канонический вид строки «шаг | вид[:цель] | [условие] действие -> исход
// (+ исход, исход)» (у безусловного варианта скобок нет), сравнение как отсортированные
// наборы (порядок строк словаря не значим); числа состояний и ключей таблицы; все
// исходы — существующие состояния; AlsoTo не содержит ожидаемый исход; клетки-выбор
// семейства рестарта и старта (B2), плей/паузы и позы остановки (B1, B3) держат свои
// варианты по порядку; безусловный вариант, если он есть, последний и единственный,
// клетка может состоять и только из условных вариантов. Ожидаемые строки —
// PlayTableContract.cs (буквальный список контракта, 234 строки; с B5 экраны ракурсов
// паузы и выбор ракурса — варианты с условиями).

using System;
using System.Collections.Generic;
using System.Linq;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, Flow (T111f3a2): строки ступени Play в таблице переходов.</summary>
    public class PlayTableTests
    {
        /// <summary>(а) У каждого из 14 шагов (PlaySteps.All) строки таблицы в
        /// каноническом виде совпадают со списком контракта как отсортированные наборы;
        /// в сообщении — строки, которых не хватает или которые лишние (шаг виден в
        /// начале строки).</summary>
        [Fact]
        public void PlayStepRows_MatchContract()
        {
            var actual = new List<string>();
            foreach (var step in PlaySteps.All)
            {
                var state = PlaySteps.State(step);
                Assert.True(PlayerFlow.Table.ContainsKey(state), "шага нет в таблице: " + step);
                foreach (var pair in PlayerFlow.Table[state])
                {
                    foreach (var edge in pair.Value)
                    {
                        actual.Add(RowLine(state, pair.Key, edge));
                    }
                }
            }

            var expectedSorted = PlayTableContract.Expected.OrderBy(l => l, StringComparer.Ordinal).ToList();
            var actualSorted = actual.OrderBy(l => l, StringComparer.Ordinal).ToList();
            Assert.True(
                expectedSorted.SequenceEqual(actualSorted, StringComparer.Ordinal),
                "строки ступени Play разошлись с контрактом; не хватает: "
                + string.Join("; ", expectedSorted.Except(actualSorted))
                + "; лишние: " + string.Join("; ", actualSorted.Except(expectedSorted)));
        }

        /// <summary>(б) Числа: 38 состояний — 24 экрана до игры и 14 шагов (корень ступени
        /// Play снят T111f3b0); 37 ключей таблицы; каждый из 14 шагов — ключ таблицы и входит
        /// в States.</summary>
        [Fact]
        public void Counts_38States_37TableKeys_14StepsPresent()
        {
            Assert.Equal(38, PlayerFlow.States.Count);
            Assert.Equal(37, PlayerFlow.Table.Count);
            foreach (var step in PlaySteps.All)
            {
                var state = PlaySteps.State(step);
                Assert.Contains(state, PlayerFlow.Table.Keys);
                Assert.Contains(state, (IEnumerable<FlowState>)PlayerFlow.States);
            }
        }

        /// <summary>(в) Все исходы — существующие состояния: каждый FlowEdge.To и каждое
        /// состояние AlsoTo входят в PlayerFlow.States.</summary>
        [Fact]
        public void AllOutcomes_AreKnownStates()
        {
            foreach (var row in PlayerFlow.Table.Values)
            {
                foreach (var edges in row.Values)
                {
                    foreach (var edge in edges)
                    {
                        Assert.Contains(edge.To, (IEnumerable<FlowState>)PlayerFlow.States);
                        if (edge.AlsoTo == null)
                        {
                            continue;
                        }

                        foreach (var also in edge.AlsoTo)
                        {
                            Assert.Contains(also, (IEnumerable<FlowState>)PlayerFlow.States);
                        }
                    }
                }
            }
        }

        /// <summary>(г) AlsoTo не содержит ожидаемый исход строки.</summary>
        [Fact]
        public void AlsoTo_NeverRepeatsExpectedOutcome()
        {
            foreach (var row in PlayerFlow.Table.Values)
            {
                foreach (var edges in row.Values)
                {
                    foreach (var edge in edges)
                    {
                        if (edge.AlsoTo != null)
                        {
                            Assert.DoesNotContain(edge.To, edge.AlsoTo);
                        }
                    }
                }
            }
        }

        /// <summary>(д, T111f3b0) Мост снят: ни одна строка таблицы на ступени Play не имеет
        /// действия с именем на Legacy, и корневой ключ FlowState.Play("") не является ключом
        /// таблицы (строки ступени Play есть только у 14 именованных шагов).</summary>
        [Fact]
        public void PlayStage_NoLegacyActions_RootKeyAbsent()
        {
            Assert.DoesNotContain(FlowState.Play(string.Empty), PlayerFlow.Table.Keys);
            foreach (var stateRow in PlayerFlow.Table)
            {
                if (stateRow.Key.Stage != Stage.Play)
                {
                    continue;
                }

                foreach (var edges in stateRow.Value.Values)
                {
                    foreach (var edge in edges)
                    {
                        Assert.False(
                            edge.Action.StartsWith("Legacy", StringComparison.Ordinal),
                            "мост остался на ступени Play: " + stateRow.Key.Name + ", " + edge.Action);
                    }
                }
            }
        }

        /// <summary>(е, B2) Клетка «Сначала» (Restart) в каждом из 13 шагов семейства —
        /// ровно 3 варианта по порядку: [GateWanted] RestartHeld -> WaitStartPose,
        /// [CountdownRunning] RestartCountdown -> Countdown, Restart -> Playing;
        /// у всех AlsoTo равен null.</summary>
        [Fact]
        public void RestartCell_ThreeVariantsByEffect()
        {
            var expected = new[]
            {
                (PlayGuards.GateWanted, "RestartHeld", PlaySteps.WaitStartPose),
                (PlayGuards.CountdownRunning, "RestartCountdown", PlaySteps.Countdown),
                (null, "Restart", PlaySteps.Playing),
            };
            foreach (var step in FamilySteps())
            {
                var edges = PlayerFlow.Table[PlaySteps.State(step)][new FlowKey(CommandKind.Restart, null)];
                Assert.Equal(3, edges.Count);
                for (var i = 0; i < expected.Length; i++)
                {
                    Assert.Equal(expected[i].Item1, edges[i].Guard);
                    Assert.Equal(expected[i].Item2, edges[i].Action);
                    Assert.Equal(PlaySteps.State(expected[i].Item3), edges[i].To);
                    Assert.Null(edges[i].AlsoTo);
                }
            }
        }

        /// <summary>(ж, B2) Клетка «Старт» (Start) в 13 шагах и Retry итогов — ровно 2 варианта
        /// по порядку: [GateWanted] StartHeld -> WaitStartPose, Start -> Countdown; у всех
        /// AlsoTo равен null (строки показа проверяет факт (р), B4).</summary>
        [Fact]
        public void StartCell_TwoVariantsByEffect()
        {
            var expected = new[]
            {
                (PlayGuards.GateWanted, "StartHeld", PlaySteps.WaitStartPose),
                (null, "Start", PlaySteps.Countdown),
            };
            foreach (var (step, kind) in FamilySteps()
                .Select(s => (s, CommandKind.Start))
                .Append((PlaySteps.Final, CommandKind.Retry)))
            {
                var edges = PlayerFlow.Table[PlaySteps.State(step)][new FlowKey(kind, null)];
                Assert.Equal(2, edges.Count);
                for (var i = 0; i < expected.Length; i++)
                {
                    Assert.Equal(expected[i].Item1, edges[i].Guard);
                    Assert.Equal(expected[i].Item2, edges[i].Action);
                    Assert.Equal(PlaySteps.State(expected[i].Item3), edges[i].To);
                    Assert.Null(edges[i].AlsoTo);
                }
            }
        }

        /// <summary>(з, B2) Тик отсчёта шага Countdown — ровно 2 варианта: [CountdownNotLastTick]
        /// CountdownTickStep -> Countdown, CountdownEnd -> Playing.</summary>
        [Fact]
        public void CountdownTick_TwoVariantsByEffect()
        {
            var edges = PlayerFlow.Table[PlaySteps.State(PlaySteps.Countdown)][new FlowKey(CommandKind.CountdownTick, null)];
            Assert.Equal(2, edges.Count);
            Assert.Equal(PlayGuards.CountdownNotLastTick, edges[0].Guard);
            Assert.Equal("CountdownTickStep", edges[0].Action);
            Assert.Equal(PlaySteps.State(PlaySteps.Countdown), edges[0].To);
            Assert.Null(edges[0].AlsoTo);
            Assert.Null(edges[1].Guard);
            Assert.Equal("CountdownEnd", edges[1].Action);
            Assert.Equal(PlaySteps.State(PlaySteps.Playing), edges[1].To);
            Assert.Null(edges[1].AlsoTo);
        }

        /// <summary>(р, B4) Строки показа и конца носителя: у шага Preview конец носителя, поза
        /// остановки и «Стоп показа» — по одному варианту без условия с целью PreGame.PreviewDone;
        /// «Старт» и тик отсчёта — клетки выбора, остающиеся в Preview; у шага Final ключа
        /// PlaybackEnded нет (повторный сигнал конца носителя на итогах ничего не делает).</summary>
        [Fact]
        public void PreviewRows_OneTargetByCondition()
        {
            var preview = PlayerFlow.Table[PlaySteps.State(PlaySteps.Preview)];

            var carrier = preview[new FlowKey(CommandKind.PlaybackEnded, null)];
            Assert.Single(carrier);
            Assert.Null(carrier[0].Guard);
            Assert.Equal("PreviewEndByCarrier", carrier[0].Action);
            Assert.Equal(FlowState.PreGame(PreGameScreen.PreviewDone), carrier[0].To);
            Assert.Null(carrier[0].AlsoTo);

            var pose = preview[new FlowKey(CommandKind.StopPoseFired, null)];
            Assert.Single(pose);
            Assert.Null(pose[0].Guard);
            Assert.Equal("PreviewEndByPose", pose[0].Action);
            Assert.Equal(FlowState.PreGame(PreGameScreen.PreviewDone), pose[0].To);
            Assert.Null(pose[0].AlsoTo);

            var press = preview[new FlowKey(CommandKind.Press, Targets.StopPreview)];
            Assert.Single(press);
            Assert.Null(press[0].Guard);
            Assert.Equal("PreviewEnd", press[0].Action);
            Assert.Equal(FlowState.PreGame(PreGameScreen.PreviewDone), press[0].To);
            Assert.Null(press[0].AlsoTo);

            var start = preview[new FlowKey(CommandKind.Start, null)];
            Assert.Equal(2, start.Count);
            Assert.Equal(PlayGuards.GateWanted, start[0].Guard);
            Assert.Equal("StartHeld", start[0].Action);
            Assert.Equal(PlaySteps.State(PlaySteps.Preview), start[0].To);
            Assert.Null(start[0].AlsoTo);
            Assert.Null(start[1].Guard);
            Assert.Equal("Start", start[1].Action);
            Assert.Equal(PlaySteps.State(PlaySteps.Preview), start[1].To);
            Assert.Null(start[1].AlsoTo);

            var tick = preview[new FlowKey(CommandKind.CountdownTick, null)];
            Assert.Equal(2, tick.Count);
            Assert.Equal(PlayGuards.CountdownNotLastTick, tick[0].Guard);
            Assert.Equal("CountdownTickStep", tick[0].Action);
            Assert.Equal(PlaySteps.State(PlaySteps.Preview), tick[0].To);
            Assert.Null(tick[0].AlsoTo);
            Assert.Null(tick[1].Guard);
            Assert.Equal("PreviewCountdownEnd", tick[1].Action);
            Assert.Equal(PlaySteps.State(PlaySteps.Preview), tick[1].To);
            Assert.Null(tick[1].AlsoTo);

            Assert.False(PlayerFlow.Table[PlaySteps.State(PlaySteps.Final)].ContainsKey(new FlowKey(CommandKind.PlaybackEnded, null))); // повторный конец носителя на итогах ничего не делает
        }

        /// <summary>(и, B2) PlayerFlow.Guards содержит все три имени семейства рестарта
        /// и старта (полный набор из девяти имён держит факт Guards_NamedByStageB, B1).</summary>
        [Fact]
        public void Guards_AreTheRestartFamilyNames()
        {
            foreach (var name in new[] { PlayGuards.GateWanted, PlayGuards.CountdownRunning, PlayGuards.CountdownNotLastTick })
            {
                Assert.Contains(name, PlayerFlow.Guards);
            }
        }

        /// <summary>(к, B2) Во всей таблице безусловный вариант, если он есть, один и идёт
        /// после условных: безусловный не последний быть не может; клетка может состоять
        /// и только из условных вариантов (тогда при ложных всех условиях автомат пишет
        /// строку отказа, S5).</summary>
        [Fact]
        public void EveryCell_UnguardedVariantIsLast()
        {
            foreach (var row in PlayerFlow.Table.Values)
            {
                foreach (var edges in row.Values)
                {
                    var unguarded = edges.Count(e => e.Guard == null);
                    Assert.True(unguarded <= 1, "безусловных вариантов больше одного");
                    Assert.True(
                        unguarded == 0 || edges[edges.Count - 1].Guard == null,
                        "безусловный вариант не последний");
                }
            }
        }

        /// <summary>(л, B1) Клетки паузы и позы остановки на Playing — по одному условному
        /// варианту: (Press, PlayPause) — [CarrierOpen] Pause -> PauseMenu, (StopPoseFired, null)
        /// — [CarrierOpen] PauseByStopPose -> PauseMenu.Stop; у обеих AlsoTo равен null.</summary>
        [Fact]
        public void PauseCell_GuardedByCarrierOpen()
        {
            var pause = PlayerFlow.Table[PlaySteps.State(PlaySteps.Playing)][new FlowKey(CommandKind.Press, Targets.PlayPause)];
            Assert.Single(pause);
            Assert.Equal(PlayGuards.CarrierOpen, pause[0].Guard);
            Assert.Equal("Pause", pause[0].Action);
            Assert.Equal(PlaySteps.State(PlaySteps.PauseMenu), pause[0].To);
            Assert.Null(pause[0].AlsoTo);

            var stopPose = PlayerFlow.Table[PlaySteps.State(PlaySteps.Playing)][new FlowKey(CommandKind.StopPoseFired, null)];
            Assert.Single(stopPose);
            Assert.Equal(PlayGuards.CarrierOpen, stopPose[0].Guard);
            Assert.Equal("PauseByStopPose", stopPose[0].Action);
            Assert.Equal(PlaySteps.State(PlaySteps.PauseMenu + PlaySteps.StopSuffix), stopPose[0].To);
            Assert.Null(stopPose[0].AlsoTo);
        }

        /// <summary>(м, B1) Клетка продолжения с паузы (ResumeCell) в восьми состояниях паузы:
        /// для Press:PlayPause и Resume (и Cancel у Paused, Paused.Stop, PauseMenu, PauseMenu.Stop)
        /// — ровно 4 варианта по порядку: [Rollback] ResumeWithRollback -> Prepare,
        /// [MusicEnded] ResumeTail -> Playing, [CarrierAtEnd] RestartFromEnd -> Playing,
        /// [CarrierOpen] Resume -> Playing; у всех AlsoTo равен null.</summary>
        [Fact]
        public void ResumeCell_FourVariantsInOrder()
        {
            var expected = new[]
            {
                (PlayGuards.Rollback, "ResumeWithRollback", PlaySteps.Prepare),
                (PlayGuards.MusicEnded, "ResumeTail", PlaySteps.Playing),
                (PlayGuards.CarrierAtEnd, "RestartFromEnd", PlaySteps.Playing),
                (PlayGuards.CarrierOpen, "Resume", PlaySteps.Playing),
            };
            var cells = new List<(string Step, CommandKind Kind, string? Target)>();
            foreach (var step in new[] { PlaySteps.Paused, PlaySteps.Paused + PlaySteps.StopSuffix, PlaySteps.PauseMenu, PlaySteps.PauseMenu + PlaySteps.StopSuffix })
            {
                cells.Add((step, CommandKind.Cancel, null));
            }

            foreach (var step in new[]
            {
                PlaySteps.Paused,
                PlaySteps.Paused + PlaySteps.StopSuffix,
                PlaySteps.PauseMenu,
                PlaySteps.PauseMenu + PlaySteps.StopSuffix,
                PlaySteps.PauseCamera,
                PlaySteps.PauseCamera + PlaySteps.StopSuffix,
                PlaySteps.PauseViews,
                PlaySteps.PauseViews + PlaySteps.StopSuffix,
            })
            {
                cells.Add((step, CommandKind.Press, Targets.PlayPause));
                cells.Add((step, CommandKind.Resume, null));
            }

            Assert.Equal(20, cells.Count);
            foreach (var (step, kind, target) in cells)
            {
                var edges = PlayerFlow.Table[PlaySteps.State(step)][new FlowKey(kind, target)];
                Assert.Equal(4, edges.Count);
                for (var i = 0; i < expected.Length; i++)
                {
                    Assert.Equal(expected[i].Item1, edges[i].Guard);
                    Assert.Equal(expected[i].Item2, edges[i].Action);
                    Assert.Equal(PlaySteps.State(expected[i].Item3), edges[i].To);
                    Assert.Null(edges[i].AlsoTo);
                }
            }
        }

        /// <summary>(н, B1) Тик отсчёта «Приготовиться» (Prepare, CountdownTick) — ровно 5
        /// вариантов по порядку: [CountdownNotLastTick] CountdownTickStep -> Prepare,
        /// [CarrierClosed] PrepareEndHalted -> Paused, [MusicEnded] PrepareEndTail -> Playing,
        /// [CarrierAtEnd] PrepareEndRestart -> Playing, PrepareEnd -> Playing.</summary>
        [Fact]
        public void PrepareTick_FiveVariantsInOrder()
        {
            var edges = PlayerFlow.Table[PlaySteps.State(PlaySteps.Prepare)][new FlowKey(CommandKind.CountdownTick, null)];
            Assert.Equal(5, edges.Count);
            var expected = new[]
            {
                (PlayGuards.CountdownNotLastTick, "CountdownTickStep", PlaySteps.Prepare),
                (PlayGuards.CarrierClosed, "PrepareEndHalted", PlaySteps.Paused),
                (PlayGuards.MusicEnded, "PrepareEndTail", PlaySteps.Playing),
                (PlayGuards.CarrierAtEnd, "PrepareEndRestart", PlaySteps.Playing),
                (null, "PrepareEnd", PlaySteps.Playing),
            };
            for (var i = 0; i < expected.Length; i++)
            {
                Assert.Equal(expected[i].Item1, edges[i].Guard);
                Assert.Equal(expected[i].Item2, edges[i].Action);
                Assert.Equal(PlaySteps.State(expected[i].Item3), edges[i].To);
                Assert.Null(edges[i].AlsoTo);
            }
        }

        /// <summary>(о, B1) «Плей/пауза» под итоговой карточкой (Final, Press:PlayPause) —
        /// ровно 3 варианта: [CarrierMoving] Pause -> Final, [CarrierAtEnd] RestartFromEnd ->
        /// Playing, [CarrierOpen] Resume -> Final; шаг под карточкой не меняется.</summary>
        [Fact]
        public void FinalPlayPause_ThreeVariants()
        {
            var edges = PlayerFlow.Table[PlaySteps.State(PlaySteps.Final)][new FlowKey(CommandKind.Press, Targets.PlayPause)];
            Assert.Equal(3, edges.Count);
            var expected = new[]
            {
                (PlayGuards.CarrierMoving, "Pause", PlaySteps.Final),
                (PlayGuards.CarrierAtEnd, "RestartFromEnd", PlaySteps.Playing),
                (PlayGuards.CarrierOpen, "Resume", PlaySteps.Final),
            };
            for (var i = 0; i < expected.Length; i++)
            {
                Assert.Equal(expected[i].Item1, edges[i].Guard);
                Assert.Equal(expected[i].Item2, edges[i].Action);
                Assert.Equal(PlaySteps.State(expected[i].Item3), edges[i].To);
                Assert.Null(edges[i].AlsoTo);
            }
        }

        /// <summary>(п, B1+B5) PlayerFlow.Guards как множество — ровно двенадцать имён
        /// PlayGuards: три семейства рестарта и старта (B2), шесть плей/паузы (B1, B3)
        /// и три экранов ракурсов паузы (B5).</summary>
        [Fact]
        public void Guards_NamedByStageB()
        {
            Assert.Equal(
                new HashSet<string>
                {
                    PlayGuards.GateWanted,
                    PlayGuards.CountdownRunning,
                    PlayGuards.CountdownNotLastTick,
                    PlayGuards.CarrierOpen,
                    PlayGuards.CarrierClosed,
                    PlayGuards.CarrierAtEnd,
                    PlayGuards.MusicEnded,
                    PlayGuards.CarrierMoving,
                    PlayGuards.Rollback,
                    PlayGuards.GameUi,
                    PlayGuards.CameraScreensOnPlay,
                    PlayGuards.AngleAvailable,
                },
                new HashSet<string>(PlayerFlow.Guards));
        }

        /// <summary>(р, B5) Клетки выбора ракурса на экранах паузы — по 2 варианта на обеих
        /// строках суффикса: [AngleAvailable] SwitchAngle -> PauseMenu, SwitchAngle -> шаг
        /// экрана (PauseCamera или PauseViews); три исхода — PauseMenu, PauseCamera, PauseViews;
        /// у всех AlsoTo равен null.</summary>
        [Fact]
        public void AngleChoiceCells_TwoVariantsOnBothSuffixRows()
        {
            var cells = new List<(string Step, string Target, string ScreenStep)>
            {
                (PlaySteps.PauseCamera, Targets.PauseCameraPrefix, PlaySteps.PauseCamera),
                (PlaySteps.PauseCamera, Targets.CameraPrefix, PlaySteps.PauseCamera),
                (PlaySteps.PauseViews, Targets.CameraPrefix, PlaySteps.PauseViews),
            };
            foreach (var (step, target, screenStep) in cells)
            {
                foreach (var stop in new[] { false, true })
                {
                    var from = PlaySteps.State(stop ? step + PlaySteps.StopSuffix : step);
                    var edges = PlayerFlow.Table[from][new FlowKey(CommandKind.Press, target)];
                    Assert.Equal(2, edges.Count);
                    Assert.Equal(PlayGuards.AngleAvailable, edges[0].Guard);
                    Assert.Equal("SwitchAngle", edges[0].Action);
                    Assert.Equal(PlaySteps.State(stop ? PlaySteps.PauseMenu + PlaySteps.StopSuffix : PlaySteps.PauseMenu), edges[0].To);
                    Assert.Null(edges[0].AlsoTo);
                    Assert.Null(edges[1].Guard);
                    Assert.Equal("SwitchAngle", edges[1].Action);
                    Assert.Equal(PlaySteps.State(stop ? screenStep + PlaySteps.StopSuffix : screenStep), edges[1].To);
                    Assert.Null(edges[1].AlsoTo);
                }
            }
        }

        /// <summary>(с, B5) В таблице ступени Play не осталось строки со списком исходов:
        /// у всех вариантов всех клеток AlsoTo равен null (единственная цель на строку).</summary>
        [Fact]
        public void PlayStage_NoAlsoToRows()
        {
            foreach (var stateRow in PlayerFlow.Table)
            {
                if (stateRow.Key.Stage != Stage.Play)
                {
                    continue;
                }

                foreach (var edges in stateRow.Value.Values)
                {
                    foreach (var edge in edges)
                    {
                        Assert.Null(edge.AlsoTo);
                    }
                }
            }
        }

        /// <summary>Шаги семейства рестарта и старта (B2): 13 шагов — без Preview (его строки
        /// не тронуты, задачи B1 и B4).</summary>
        private static IEnumerable<string> FamilySteps()
        {
            return PlaySteps.All.Where(s => s != PlaySteps.Preview);
        }

        /// <summary>Каноническая строка строки таблицы: шаг (на ступени Play — Step, для
        /// экранов до игры — Name), вид команды с целью (у ключей-префиксов — заполнитель),
        /// условие в квадратных скобках перед действием (у безусловного варианта скобок
        /// нет), исход и допустимые другие исходы в порядке хранения.</summary>
        private static string RowLine(FlowState from, FlowKey key, FlowEdge edge)
        {
            var kind = key.Kind.ToString();
            if (key.Kind == CommandKind.Press && key.TargetId != null)
            {
                kind += ":" + TargetView(key.TargetId);
            }

            var action = edge.Guard == null ? edge.Action : "[" + edge.Guard + "] " + edge.Action;
            var line = Outcome(from) + " | " + kind + " | " + action + " -> " + Outcome(edge.To);
            if (edge.AlsoTo != null && edge.AlsoTo.Count > 0)
            {
                line += " (+ " + string.Join(", ", edge.AlsoTo.Select(Outcome)) + ")";
            }

            return line;
        }

        /// <summary>Имя исхода в канонической строке: шаг ступени Play или имя состояния
        /// экрана до игры (PreGame.Menu).</summary>
        private static string Outcome(FlowState state)
        {
            return state.Stage == Stage.Play ? state.Step : state.Name;
        }

        /// <summary>Цель ключа: у префиксов составных целей — заполнитель вида контракта.</summary>
        private static string TargetView(string target)
        {
            foreach (var pair in PlayTableContract.TargetViews)
            {
                if (target == pair.Prefix)
                {
                    return pair.View;
                }
            }

            return target;
        }
    }
}
