// T111f1+T111f2b1+T111f2c1: тесты ядра — автомат состояний (specs/player/trial-architecture.md,
// «Проверки», FlowTests): каждая строка таблицы как фикстура, отсутствие строки, Jump,
// полнота имён действий и состояний, мосты Legacy, ключ Press по цели и не-Press без цели,
// строки Back по переключателю GoBack() шапки (HeaderBack и три моста), исчезнувшие прежние
// имена строк Back, имя состояния; ожидания буквальные по таблице уровня экранов до игры.

using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, Flow (T111f1, T111f2b1, T111f2c1): таблица переходов уровня экранов до игры и машина.</summary>
    public class FlowTests
    {
        /// <summary>Столбцы таблицы по брифу T111f2b1: разрешённые команды на каждом экране (буквально);
        /// T111f2c1 столбцы не менял — поменялся только ключ строки.</summary>
        private static readonly IReadOnlyDictionary<PreGameScreen, CommandKind[]> AllowedColumns =
            new Dictionary<PreGameScreen, CommandKind[]>
        {
            [PreGameScreen.Login] = new[] { CommandKind.Confirm, CommandKind.Cancel },
            [PreGameScreen.Menu] = new CommandKind[0],
            [PreGameScreen.Styles] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.Records] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.Record] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.Camera] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.Views] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.Profiles] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.Profile] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.ProfileEdit] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.ProfileColours] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.ProfileDelete] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.History] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.NextUp] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.Measures] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.PreviewOffer] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.PreviewDone] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.Tutorial] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.SceneCheck] = new[] { CommandKind.Confirm, CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.SceneParams] = new[] { CommandKind.Confirm, CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.SceneSetup] = new[] { CommandKind.Back }, // T111f4d: Confirm и Cancel ушли в строки шагов настройки
            [PreGameScreen.Scene3d] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.Settings] = new[] { CommandKind.Cancel, CommandKind.Back },
            [PreGameScreen.Stub] = new[] { CommandKind.Cancel, CommandKind.Back },
        };

        /// <summary>Пошаговые столбцы вместо столбца экрана (T111f4d, часть a): на шагах
        /// настройки сцены Confirm и Cancel объявлены строками шагов, на остальных шагах
        /// экрана действует столбец экрана. Часть b1: часы подают Elapsed, строки часов
        /// объявлены на Place, Points и Done. Ключ — (экран, шаг).</summary>
        private static readonly IReadOnlyDictionary<(PreGameScreen, string), CommandKind[]> AllowedStepColumns =
            new Dictionary<(PreGameScreen, string), CommandKind[]>
        {
            [(PreGameScreen.SceneSetup, "Diagonal")] = new[] { CommandKind.Confirm, CommandKind.Back },
            [(PreGameScreen.SceneSetup, "Ready")] = new[] { CommandKind.Confirm, CommandKind.Back },
            [(PreGameScreen.SceneSetup, "Place")] = new[] { CommandKind.Back, CommandKind.Elapsed },
            [(PreGameScreen.SceneSetup, "Points")] = new[] { CommandKind.Back, CommandKind.Elapsed, CommandKind.SceneSolved }, // T111f4d, часть b2: клетка SceneSolved
            [(PreGameScreen.SceneSetup, "Retry")] = new[] { CommandKind.Confirm, CommandKind.Back },
            [(PreGameScreen.SceneSetup, "AccuracyLow")] = new[] { CommandKind.Confirm, CommandKind.Cancel, CommandKind.Back },
            [(PreGameScreen.SceneSetup, "Done")] = new[] { CommandKind.Confirm, CommandKind.Back, CommandKind.Elapsed },
        };

        /// <summary>Мосты по брифам T111f2b1 и T111f2c1: имя действия начинается с Legacy,
        /// цель — то же состояние. Confirm/Cancel экранов-вопросов — прежние ветки «да»/«нет»
        /// (Login, SceneCheck, SceneParams; строки настройки сцены сняты T111f4d, часть a,
        /// покачивание Tutorial — T111f4f). Условные выходы шапки (T111f2c1): Cancel и Back списков
        /// профилей — закрытие туда, откуда открыт (ProfileReturnScreen); Cancel и Back
        /// редактора профиля — путь решают editBack и editBackCloses. Мосты LegacyCameraRowBack
        /// сняты T111f4c: Back и Cancel «Ракурса» объявлены на шагах без Legacy. Мост корня
        /// Play снят T111f3b0: строк «Legacy» на ступени Play нет.</summary>
        private static readonly (FlowState From, CommandKind Kind, string Action)[] Bridges =
        {
            (FlowState.PreGame(PreGameScreen.Login), CommandKind.Confirm, "LegacyHeadYes"),
            (FlowState.PreGame(PreGameScreen.Login), CommandKind.Cancel, "LegacyHeadNo"),
            (FlowState.PreGame(PreGameScreen.SceneCheck), CommandKind.Confirm, "LegacyHeadYes"),
            (FlowState.PreGame(PreGameScreen.SceneCheck), CommandKind.Cancel, "LegacyHeadNo"),
            (FlowState.PreGame(PreGameScreen.SceneParams), CommandKind.Confirm, "LegacyHeadYes"),
            (FlowState.PreGame(PreGameScreen.Profiles), CommandKind.Cancel, "LegacyCloseProfiles"),
            (FlowState.PreGame(PreGameScreen.Profiles), CommandKind.Back, "LegacyCloseProfiles"),
            (FlowState.PreGame(PreGameScreen.ProfileEdit), CommandKind.Cancel, "LegacyCancelEditor"),
            (FlowState.PreGame(PreGameScreen.ProfileEdit), CommandKind.Back, "LegacyCancelEditor"),
        };

        /// <summary>Цели строк Back с безусловным выходом — буквально по переключателю GoBack()
        /// (arch-facts-press.md, раздел C); условные выходы (Camera, Profiles, ProfileEdit) в
        /// списке нет — они мосты (T111f2c1).</summary>
        private static readonly IReadOnlyDictionary<PreGameScreen, PreGameScreen> BackTargets =
            new Dictionary<PreGameScreen, PreGameScreen>
        {
            [PreGameScreen.Styles] = PreGameScreen.Menu,
            [PreGameScreen.SceneCheck] = PreGameScreen.Menu,
            [PreGameScreen.SceneParams] = PreGameScreen.Menu,
            [PreGameScreen.Settings] = PreGameScreen.Menu,
            [PreGameScreen.SceneSetup] = PreGameScreen.Menu,
            [PreGameScreen.Scene3d] = PreGameScreen.Menu,
            [PreGameScreen.Stub] = PreGameScreen.Menu,
            [PreGameScreen.Tutorial] = PreGameScreen.Menu,
            [PreGameScreen.Records] = PreGameScreen.Styles,
            [PreGameScreen.Record] = PreGameScreen.Records,
            [PreGameScreen.Views] = PreGameScreen.Camera,
            [PreGameScreen.Profile] = PreGameScreen.Profiles,
            [PreGameScreen.ProfileColours] = PreGameScreen.ProfileEdit,
            [PreGameScreen.ProfileDelete] = PreGameScreen.Profile,
            [PreGameScreen.History] = PreGameScreen.Profile,
            [PreGameScreen.NextUp] = PreGameScreen.Profile,
            [PreGameScreen.Measures] = PreGameScreen.Profile,
            [PreGameScreen.PreviewOffer] = PreGameScreen.Record,
            [PreGameScreen.PreviewDone] = PreGameScreen.Record,
        };

        /// <summary>(1) Каждая строка таблицы: Send возвращает шаг с указанными To и Action, машина перешла в To.
        /// Перебор по спискам вариантов (с этапа B, задачи B2 в списках бывают варианты: каждый проверяется своим фильтром).</summary>
        [Fact]
        public void Send_EveryTableRow_ReturnsStepAndMoves()
        {
            foreach (var stateRow in PlayerFlow.Table)
            {
                foreach (var cell in stateRow.Value)
                {
                    foreach (var edge in cell.Value)
                    {
                        var machine = new FlowMachine(PlayerFlow.Table, stateRow.Key);
                        var command = new FlowCommand(cell.Key.Kind, cell.Key.TargetId, FlowSource.Gesture);

                        var step = Send(machine, command, candidate => candidate == edge); // свой фильтр на каждый вариант (B2)

                        Assert.NotNull(step);
                        Assert.Equal(stateRow.Key, step.From);
                        Assert.Equal(command, step.Command);
                        Assert.Equal(edge.To, step.To);
                        Assert.Equal(edge.Action, step.Action);
                        Assert.Equal(edge.To, machine.State);
                    }
                }
            }
        }

        /// <summary>(2) Для каждого состояния таблицы команда без строки даёт null, состояние прежнее.</summary>
        [Fact]
        public void Send_MissingRow_ReturnsNullAndKeepsState()
        {
            foreach (var stateRow in PlayerFlow.Table)
            {
                var present = new HashSet<CommandKind>();
                foreach (var key in stateRow.Value.Keys)
                {
                    present.Add(key.Kind);
                }

                foreach (CommandKind kind in Enum.GetValues(typeof(CommandKind)))
                {
                    if (present.Contains(kind))
                    {
                        continue;
                    }

                    var machine = new FlowMachine(PlayerFlow.Table, stateRow.Key);
                    var step = Send(machine, new FlowCommand(kind, null, FlowSource.Program));

                    Assert.Null(step);
                    Assert.Equal(stateRow.Key, machine.State);
                }
            }
        }

        /// <summary>(3) Каждое Action таблицы есть в PlayerFlow.Actions, и каждое имя из Actions названо хотя бы одной строкой.</summary>
        [Fact]
        public void Actions_ClosedOverTable()
        {
            var named = new HashSet<string>();
            foreach (var row in PlayerFlow.Table.Values)
            {
                foreach (var edges in row.Values)
                {
                    foreach (var edge in edges)
                    {
                        Assert.Contains(edge.Action, PlayerFlow.Actions);
                        named.Add(edge.Action);
                    }
                }
            }

            Assert.Equal(named, new HashSet<string>(PlayerFlow.Actions));
        }

        /// <summary>(4) Каждое состояние-цель и каждый ключ таблицы входят в PlayerFlow.States.</summary>
        [Fact]
        public void TargetsAndKeys_AreInStates()
        {
            foreach (var stateRow in PlayerFlow.Table)
            {
                Assert.Contains(stateRow.Key, PlayerFlow.States);
                foreach (var edges in stateRow.Value.Values)
                {
                    foreach (var edge in edges)
                    {
                        Assert.Contains(edge.To, PlayerFlow.States);
                    }
                }
            }
        }

        /// <summary>(5) Jump меняет состояние; действия не возвращает.</summary>
        [Fact]
        public void Jump_ChangesState()
        {
            var machine = new FlowMachine(PlayerFlow.Table, FlowState.PreGame(PreGameScreen.Login));
            machine.Jump(FlowState.Play("countdown"));
            Assert.Equal(FlowState.Play("countdown"), machine.State);
            machine.Jump(FlowState.PreGame(PreGameScreen.Menu));
            Assert.Equal(FlowState.PreGame(PreGameScreen.Menu), machine.State);
        }

        /// <summary>(6) FlowState равен по значениям, фабрики ставят ступень и экран.</summary>
        [Fact]
        public void FlowState_EqualByValues_FactoriesSetStageAndScreen()
        {
            var menu = FlowState.PreGame(PreGameScreen.Menu);
            Assert.Equal(menu, FlowState.PreGame(PreGameScreen.Menu, ""));
            Assert.True(menu == FlowState.PreGame(PreGameScreen.Menu, ""));
            Assert.Equal(Stage.PreGame, menu.Stage);
            Assert.Equal(PreGameScreen.Menu, menu.Screen);
            Assert.Equal("", menu.Step);

            var step = FlowState.PreGame(PreGameScreen.Record, "duo");
            Assert.Equal(Stage.PreGame, step.Stage);
            Assert.Equal(PreGameScreen.Record, step.Screen);
            Assert.Equal("duo", step.Step);

            var play = FlowState.Play("final");
            Assert.Equal(Stage.Play, play.Stage);
            Assert.Equal(default(PreGameScreen), play.Screen);
            Assert.Equal("final", play.Step);

            Assert.NotEqual(menu, play);
            Assert.False(menu == play);
        }

        /// <summary>(7) Машина с пустой таблицей на любую команду даёт null.</summary>
        [Fact]
        public void EmptyTable_AnyCommand_GivesNull()
        {
            var machine = new FlowMachine(
                new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>(),
                FlowState.PreGame(PreGameScreen.Login));

            foreach (CommandKind kind in Enum.GetValues(typeof(CommandKind)))
            {
                    Assert.Null(Send(machine, new FlowCommand(kind, null, FlowSource.Program)));
            }

            Assert.Equal(FlowState.PreGame(PreGameScreen.Login), machine.State);
        }

        /// <summary>(8) Ровно 86 состояний и 86 ключей: было 38 (24 экрана до игры и 14
        /// шагов ступени Play), T111f4a добавил 48 состояний шагов экранов до игры; у
        /// PreGame-экранов строки только из своего столбца таблицы; на каждом шаге экрана
        /// таблица отвечает только теми видами, что разрешены экрану или его шагу
        /// (AllowedStepColumns, T111f4d; обход по PreGameSteps.All).</summary>
        [Fact]
        public void Counts_And_ColumnsMatchSpec()
        {
            Assert.Equal(86, PlayerFlow.States.Count); // было 38: +48 шагов экранов до игры (T111f4a)
            Assert.Equal(86, PlayerFlow.Table.Count); // было 38: +48 состояний шагов экранов до игры (T111f4a)

            foreach (PreGameScreen screen in Enum.GetValues(typeof(PreGameScreen)))
            {
                var machine = new FlowMachine(PlayerFlow.Table, FlowState.PreGame(screen));
                var allowed = AllowedColumns[screen];
                foreach (CommandKind kind in Enum.GetValues(typeof(CommandKind)))
                {
                    if (Array.IndexOf(allowed, kind) >= 0)
                    {
                        continue;
                    }

                    Assert.Null(Send(machine, new FlowCommand(kind, null, FlowSource.Gesture)));
                }
            }

            foreach (var pair in PreGameSteps.All)
            {
                foreach (var step in pair.Value)
                {
                    var allowed = AllowedStepColumns.TryGetValue((pair.Key, step), out var stepAllowed)
                        ? stepAllowed
                        : AllowedColumns[pair.Key];
                    var machine = new FlowMachine(PlayerFlow.Table, PreGameSteps.State(pair.Key, step));
                    foreach (CommandKind kind in Enum.GetValues(typeof(CommandKind)))
                    {
                        if (Array.IndexOf(allowed, kind) >= 0)
                        {
                            continue;
                        }

                        Assert.Null(Send(machine, new FlowCommand(kind, null, FlowSource.Gesture)));
                    }
                }
            }
        }

        /// <summary>(9, T111f2b1+T111f2c1) Мосты: каждая строка брифа есть в таблице, имя с Legacy,
        /// цель — то же состояние; других строк с Legacy в таблице нет.</summary>
        [Fact]
        public void Bridges_NamedLegacy_LeadToSameState()
        {
            foreach (var (from, kind, action) in Bridges)
            {
                Assert.Contains(from, (IEnumerable<FlowState>)PlayerFlow.States);
                var row = PlayerFlow.Table[from];
                Assert.True(row.ContainsKey(new FlowKey(kind, null)), "моста нет: " + from.Name + ", " + kind);
                var edge = row[new FlowKey(kind, null)][0];
                Assert.Equal(action, edge.Action);
                Assert.StartsWith("Legacy", edge.Action, StringComparison.Ordinal);
                Assert.Equal(from, edge.To);
            }

            var legacyCount = 0;
            foreach (var stateRow in PlayerFlow.Table)
            {
                if (!string.IsNullOrEmpty(stateRow.Key.Step))
                {
                    continue; // на шагах копии строк экрана (T111f4a): те же мосты, считает список Bridges выше
                }

                foreach (var edges in stateRow.Value.Values)
                {
                    foreach (var edge in edges)
                    {
                        if (edge.Action.StartsWith("Legacy", StringComparison.Ordinal))
                        {
                            legacyCount++;
                        }
                    }
                }
            }

            Assert.Equal(Bridges.Length, legacyCount);
        }

        /// <summary>(11, T111f2b1) FlowState.Name: части через точку, пустые пропускаются —
        /// четыре примера из задачи: PreGame.Styles, PreGame.Login.duo, Play, Play.pause.</summary>
        [Fact]
        public void FlowState_Name_JoinsNonEmptyPartsWithDots()
        {
            Assert.Equal("PreGame.Styles", FlowState.PreGame(PreGameScreen.Styles).Name);
            Assert.Equal("PreGame.Login.duo", FlowState.PreGame(PreGameScreen.Login, "duo").Name);
            Assert.Equal("Play", FlowState.Play("").Name);
            Assert.Equal("Play.pause", FlowState.Play("pause").Name);
        }

        /// <summary>(12, а T111f2c1) Ключ Press с разными целями — разные строки: на учебной
        /// таблице две клетки (Press, "A") и (Press, "B") одного состояния ведут в разные
        /// состояния; Press с третьей целью строки не находит.</summary>
        [Fact]
        public void Send_PressKeysByTarget_DistinctRows()
        {
            var state = FlowState.PreGame(PreGameScreen.Menu);
            var toA = FlowState.PreGame(PreGameScreen.Styles);
            var toB = FlowState.PreGame(PreGameScreen.Records);
            var table = new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>
            {
                [state] = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>>
                {
                    [new FlowKey(CommandKind.Press, "A")] = new[] { new FlowEdge(null, toA, "PressA") },
                    [new FlowKey(CommandKind.Press, "B")] = new[] { new FlowEdge(null, toB, "PressB") },
                },
            };

            var machineA = new FlowMachine(table, state);
            var stepA = Send(machineA, new FlowCommand(CommandKind.Press, "A", FlowSource.Gesture));
            Assert.NotNull(stepA);
            Assert.Equal(toA, stepA.To);
            Assert.Equal(toA, machineA.State);

            var machineB = new FlowMachine(table, state);
            var stepB = Send(machineB, new FlowCommand(CommandKind.Press, "B", FlowSource.Gesture));
            Assert.NotNull(stepB);
            Assert.Equal(toB, stepB.To);
            Assert.Equal(toB, machineB.State);

            var machineC = new FlowMachine(table, state);
            Assert.Null(Send(machineC, new FlowCommand(CommandKind.Press, "C", FlowSource.Gesture)));
            Assert.Equal(state, machineC.State);
        }

        /// <summary>(13, б T111f2c1) Вид, не равный Press, с непустой целью в команде находит
        /// ту же строку, что и с пустой целью: ключ не-Press — (вид, null), цель отбрасывается.</summary>
        [Fact]
        public void Send_NonPressKind_TargetInCommandIgnored()
        {
            foreach (var stateRow in PlayerFlow.Table)
            {
                foreach (var key in stateRow.Value.Keys)
                {
                    if (key.Kind == CommandKind.Press)
                    {
                        continue;
                    }

                    var withNull = Send(
                        new FlowMachine(PlayerFlow.Table, stateRow.Key),
                        new FlowCommand(key.Kind, null, FlowSource.Gesture));
                    var withTarget = Send(
                        new FlowMachine(PlayerFlow.Table, stateRow.Key),
                        new FlowCommand(key.Kind, "чужая-цель", FlowSource.Gesture));

                    Assert.NotNull(withNull);
                    Assert.NotNull(withTarget);
                    Assert.Equal(withNull.To, withTarget.To);
                    Assert.Equal(withNull.Action, withTarget.Action);
                }
            }
        }

        /// <summary>(14, в T111f2c1) Строки Back — по переключателю GoBack() шапки: у 18 экранов
        /// с безусловным выходом действие HeaderBack и цель буквально из BackTargets; остальные
        /// два (Profiles, ProfileEdit) — мосты Legacy с целью «то же состояние»; строка Back
        /// экрана Camera снята T111f4c (объявлена на шагах).</summary>
        [Fact]
        public void BackRows_UnconditionalHeaderBackByGoBack_ConditionalAreLegacyBridges()
        {
            var backRows = 0;
            var legacyRows = 0;
            foreach (var stateRow in PlayerFlow.Table)
            {
                if (stateRow.Key.Stage != Stage.PreGame
                    || !string.IsNullOrEmpty(stateRow.Key.Step) // шаги — копии строк экрана (T111f4a)
                    || !stateRow.Value.TryGetValue(new FlowKey(CommandKind.Back, null), out var edges))
                {
                    continue;
                }

                foreach (var edge in edges)
                {
                    backRows++;
                    if (BackTargets.TryGetValue(stateRow.Key.Screen, out var target))
                    {
                        Assert.Equal("HeaderBack", edge.Action);
                        Assert.Equal(FlowState.PreGame(target), edge.To);
                    }
                    else
                    {
                        legacyRows++;
                        Assert.True(
                            edge.Action.StartsWith("Legacy", StringComparison.Ordinal),
                            "условный Back без моста: " + stateRow.Key.Name + ", " + edge.Action);
                        Assert.Equal(stateRow.Key, edge.To);
                    }
                }
            }

            Assert.Equal(21, backRows); // 18 безусловных выходов плюс два моста (T111f4c: строка Back экрана Camera на шагах)
            Assert.Equal(2, legacyRows);
            Assert.Equal(19, BackTargets.Count);
        }

        /// <summary>(15, г T111f2c1) Прежние имена строк Back исчезли из таблицы; ProfileBack
        /// остался только строками Cancel (экран Profile и четыре его подвэкрана), CardBack —
        /// строками Cancel экранов показа (строки Cancel не менялись).</summary>
        [Fact]
        public void OldBackActionNames_GoneFromTable_ProfileBackOnlyOnCancelRows()
        {
            var gone = new[]
            {
                "LibraryFromCard",
                "CloseProfiles",
                "CancelEditor",
                "AbandonSceneSetup",
                "LeaveSceneCheck",
                "CameraRowBack",
            };

            foreach (var row in PlayerFlow.Table.Values)
            {
                foreach (var edges in row.Values)
                {
                    foreach (var edge in edges)
                    {
                        foreach (var name in gone)
                        {
                            Assert.NotEqual(name, edge.Action);
                        }
                    }
                }
            }

            var profileBackRows = 0;
            foreach (var stateRow in PlayerFlow.Table)
            {
                if (!string.IsNullOrEmpty(stateRow.Key.Step))
                {
                    continue; // шаги — копии строк экрана (T111f4a)
                }

                foreach (var pair in stateRow.Value)
                {
                    if (pair.Value[0].Action != "ProfileBack")
                    {
                        continue;
                    }

                    profileBackRows++;
                    Assert.Equal(CommandKind.Cancel, pair.Key.Kind);
                }
            }

            Assert.Equal(5, profileBackRows); // Cancel: Profile, ProfileDelete, History, NextUp, Measures
            Assert.Equal(
                "ProfileBack",
                PlayerFlow.Table[FlowState.PreGame(PreGameScreen.Profile)][new FlowKey(CommandKind.Cancel, null)][0].Action);
            Assert.Equal(
                "CardBack",
                PlayerFlow.Table[FlowState.PreGame(PreGameScreen.PreviewOffer)][new FlowKey(CommandKind.Cancel, null)][0].Action);
        }

        /// <summary>Прежний Send (снят в задаче A2, specs/player/trial-architecture-change.md):
        /// подбор строки через Find по условию «истина» и Jump — проверяемые факты те же.</summary>
        private static FlowStep? Send(FlowMachine machine, FlowCommand command, Func<FlowEdge, bool>? pass = null)
        {
            var from = machine.State;
            var edge = machine.Find(command, pass ?? (_ => true));
            if (edge == null)
            {
                return null;
            }

            machine.Jump(edge.To);
            return new FlowStep(from, command, edge.To, edge.Action, edge.Guard);
        }
    }
}
