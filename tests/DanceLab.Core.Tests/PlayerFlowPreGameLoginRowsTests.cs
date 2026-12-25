// T111f5d2a2, семейство Login: тесты ядра — строки Press до игры семейства Login:
// таблица строится, у каждой цели есть клетка на ожидаемом экране с ожидаемым именем
// действия, число ключей Press семейства равно числу целей (счёт по именам), строители
// целей склеивают полную цель и отвергают пустой аргумент и аргумент с двоеточием.

using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, Flow (T111f5d2a2): строки Press семейства Login и его строители целей.</summary>
    public class PlayerFlowPreGameLoginRowsTests
    {
        /// <summary>Ожидаемые клетки семейства: экран, шаг (null для строки экрана), ключ цели,
        /// имя действия, состояние после действия.</summary>
        private static readonly (PreGameScreen Screen, string? Step, string Key, string Action, FlowState To)[] ExpectedCells =
        {
            // T111f4 (шаг второй): Press-клетки входа без вдвоём стоят на строках шагов.
            (PreGameScreen.Login, "Done.Known", "Login.ThisIsMe", "Login.ThisIsMe", FlowState.PreGame(PreGameScreen.Login)),
            (PreGameScreen.Login, null, "Duo.Play", "Duo.Play", FlowState.PreGame(PreGameScreen.Login)),
            (PreGameScreen.Login, null, "Duo.Solo:", "Duo.Solo:", FlowState.PreGame(PreGameScreen.Login)),
            (PreGameScreen.Login, null, "Duo.SlotAccept:", "Duo.SlotAccept:", FlowState.PreGame(PreGameScreen.Login)),
            (PreGameScreen.Login, null, "Duo.SlotProfile:", "Duo.SlotProfile:", FlowState.PreGame(PreGameScreen.Profiles)),
            (PreGameScreen.Login, null, "Duo.SlotNewProfile:", "Duo.SlotNewProfile:", FlowState.PreGame(PreGameScreen.ProfileEdit)),
            // T111f4 (вход вдвоём): вопрос места стоит на строке шага Duo, команду подаёт фича
            (PreGameScreen.Login, "Duo", "Duo.AskSolo:", "Duo.AskSolo:", PreGameSteps.State(PreGameScreen.Login, "Duo")),
            (PreGameScreen.Login, null, "Duo.Join", "Duo.Join", FlowState.PreGame(PreGameScreen.Login)),
            (PreGameScreen.Login, null, "Duo.Confirm", "Duo.Confirm", FlowState.PreGame(PreGameScreen.Login)),
            (PreGameScreen.Login, null, "Duo.Decline", "Duo.Decline", FlowState.PreGame(PreGameScreen.Login)),
            (PreGameScreen.Login, null, "Players.Count:", "Players.Count:", FlowState.PreGame(PreGameScreen.Login)),
            (PreGameScreen.Login, "Done.Suggest", "Login.NewProfile", "Login.NewProfile", PreGameSteps.State(PreGameScreen.ProfileEdit, "New")),
            (PreGameScreen.Login, "NoSensor", "Login.PickProfile", "Login.PickProfile", FlowState.PreGame(PreGameScreen.Profiles)),
            // T111f4: клетка Ritual.RemeasureMeasures переехала в строки профилей (на строку
            // экрана ProfileEdit, цель Login.Remeasure), её проверяет
            // PlayerFlowPreGameProfileEditorStepRowsTests.cs
            (PreGameScreen.Record, null, "Players.Count:", "Players.Count:", FlowState.PreGame(PreGameScreen.Record)),
        };

        /// <summary>Ожидаемые имена целей семейства: 14 целей, Players.Count один на двух
        /// экранах; Ritual.RemeasureMeasures уехал в семейство профилей; Profile.Close стоит
        /// на шаге Remeasure входа; Duo.AskSolo: подаёт фича вопросом места (T111f4, вход
        /// вдвоём).</summary>
        private static readonly string[] ExpectedTargetNames =
        {
            "Login.ThisIsMe",
            "Login.NewProfile",
            "Login.PickProfile",
            "Profile.Close",
            "Duo.Play",
            "Duo.Join",
            "Duo.Confirm",
            "Duo.Decline",
            "Duo.Solo:",
            "Duo.SlotAccept:",
            "Duo.SlotProfile:",
            "Duo.SlotNewProfile:",
            "Duo.AskSolo:",
            "Players.Count:",
        };

        /// <summary>(1) Полная таблица строится без ошибок повтора ключа, и у каждой цели
        /// семейства есть клетка на ожидаемом экране с ожидаемым действием и экраном после
        /// действия.</summary>
        [Fact]
        public void LoginFamily_EveryTargetHasExpectedCell_TableBuilds()
        {
            Assert.NotEmpty(PlayerFlow.Table); // сборка таблицы со всеми семействами не падает

            var rows = PlayerFlow.PreGameLoginRows();
            foreach (var (screen, step, key, action, to) in ExpectedCells)
            {
                var row = step == null ? rows[FlowState.PreGame(screen)] : rows[PreGameSteps.State(screen, step)];
                var pressKey = new FlowKey(CommandKind.Press, key);
                Assert.True(row.ContainsKey(pressKey));
                var edges = row[pressKey];
                foreach (var edge in edges)
                {
                    Assert.Equal(action, edge.Action);
                }

                if (edges.Count > 1)
                {
                    // «Это я» на шаге узнанного профиля ведёт псевдоцелью «Вход» (четыре
                    // условных варианта), порядок вариантов проверяет
                    // PlayerFlowPreGameLoginStepRowsTests.cs.
                    Assert.Equal(4, edges.Count);
                    continue;
                }

                var single = edges[0];
                Assert.Null(single.Guard);
                Assert.Equal(to, single.To);
            }
        }

        /// <summary>(2) Число ключей Press семейства (счёт по именам) равно числу целей:
        /// 14 целей, Players.Count показан на двух экранах под одним именем.</summary>
        [Fact]
        public void LoginFamily_PressKeyNames_MatchTargetList()
        {
            var names = new SortedSet<string>();
            foreach (var pair in PlayerFlow.PreGameLoginRows())
            {
                foreach (var key in pair.Value.Keys)
                {
                    if (key.Kind == CommandKind.Press)
                    {
                        names.Add(key.TargetId!);
                    }
                }
            }

            Assert.Equal(ExpectedTargetNames.Length, names.Count);
            foreach (var name in ExpectedTargetNames)
            {
                Assert.Contains(name, names);
            }
        }

        /// <summary>(3) Строители склеивают приставку и аргумент в полную цель.</summary>
        [Fact]
        public void Builders_ComposePrefixAndArgument()
        {
            Assert.Equal("Duo.Solo:Left", Targets.DuoSolo("Left"));
            Assert.Equal("Duo.Solo:Right", Targets.DuoSolo("Right"));
            Assert.Equal("Duo.SlotAccept:Right", Targets.DuoSlotAccept("Right"));
            Assert.Equal("Duo.SlotProfile:Left", Targets.DuoSlotProfile("Left"));
            Assert.Equal("Duo.SlotNewProfile:Right", Targets.DuoSlotNewProfile("Right"));
            Assert.Equal("Players.Count:1", Targets.PlayersCount(1));
            Assert.Equal("Players.Count:2", Targets.PlayersCount(2));
        }

        /// <summary>(4) Строители отвергают аргумент с двоеточием: ArgumentException.</summary>
        [Fact]
        public void Builders_RejectArgumentWithColon()
        {
            Assert.Throws<ArgumentException>(() => Targets.DuoSolo("Left:Right"));
            Assert.Throws<ArgumentException>(() => Targets.DuoSlotAccept(":Left"));
            Assert.Throws<ArgumentException>(() => Targets.DuoSlotProfile("Left:"));
            Assert.Throws<ArgumentException>(() => Targets.DuoSlotNewProfile("Le:ft"));
        }

        /// <summary>(5) Строители отвергают пустой аргумент: ArgumentException.</summary>
        [Fact]
        public void Builders_RejectEmptyArgument()
        {
            Assert.Throws<ArgumentException>(() => Targets.DuoSolo(string.Empty));
            Assert.Throws<ArgumentException>(() => Targets.DuoSlotAccept(string.Empty));
            Assert.Throws<ArgumentException>(() => Targets.DuoSlotProfile(string.Empty));
            Assert.Throws<ArgumentException>(() => Targets.DuoSlotNewProfile(string.Empty));
        }
    }
}
