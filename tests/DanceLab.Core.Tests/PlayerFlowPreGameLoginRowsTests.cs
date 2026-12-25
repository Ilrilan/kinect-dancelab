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
        /// <summary>Ожидаемые клетки семейства: экран, ключ цели, имя действия, экран после действия.</summary>
        private static readonly (PreGameScreen Screen, string Key, string Action, PreGameScreen To)[] ExpectedCells =
        {
            (PreGameScreen.Login, "Login.ThisIsMe", "Login.ThisIsMe", PreGameScreen.Login),
            (PreGameScreen.Login, "Duo.Play", "Duo.Play", PreGameScreen.Login),
            (PreGameScreen.Login, "Duo.Solo:", "Duo.Solo:", PreGameScreen.Login),
            (PreGameScreen.Login, "Duo.SlotAccept:", "Duo.SlotAccept:", PreGameScreen.Login),
            (PreGameScreen.Login, "Duo.SlotProfile:", "Duo.SlotProfile:", PreGameScreen.Profiles),
            (PreGameScreen.Login, "Duo.SlotNewProfile:", "Duo.SlotNewProfile:", PreGameScreen.ProfileEdit),
            (PreGameScreen.Login, "Duo.Join", "Duo.Join", PreGameScreen.Login),
            (PreGameScreen.Login, "Duo.Confirm", "Duo.Confirm", PreGameScreen.Login),
            (PreGameScreen.Login, "Duo.Decline", "Duo.Decline", PreGameScreen.Login),
            (PreGameScreen.Login, "Players.Count:", "Players.Count:", PreGameScreen.Login),
            (PreGameScreen.Login, "Login.NewProfile", "Login.NewProfile", PreGameScreen.ProfileEdit),
            (PreGameScreen.Login, "Login.PickProfile", "Login.PickProfile", PreGameScreen.Profiles),
            // T111f4: клетка Ritual.RemeasureMeasures переехала в строки профилей (на строку
            // экрана ProfileEdit, цель Login.Remeasure), её проверяет
            // PlayerFlowPreGameProfileEditorStepRowsTests.cs
            (PreGameScreen.Record, "Players.Count:", "Players.Count:", PreGameScreen.Record),
        };

        /// <summary>Ожидаемые имена целей семейства: 12 целей, Players.Count один на двух
        /// экранах; Ritual.RemeasureMeasures уехал в семейство профилей (T111f4).</summary>
        private static readonly string[] ExpectedTargetNames =
        {
            "Login.ThisIsMe",
            "Login.NewProfile",
            "Login.PickProfile",
            "Duo.Play",
            "Duo.Join",
            "Duo.Confirm",
            "Duo.Decline",
            "Duo.Solo:",
            "Duo.SlotAccept:",
            "Duo.SlotProfile:",
            "Duo.SlotNewProfile:",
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
            foreach (var (screen, key, action, to) in ExpectedCells)
            {
                var row = rows[FlowState.PreGame(screen)];
                var pressKey = new FlowKey(CommandKind.Press, key);
                Assert.True(row.ContainsKey(pressKey));
                var edge = Assert.Single(row[pressKey]);
                Assert.Null(edge.Guard);
                Assert.Equal(action, edge.Action);
                Assert.Equal(FlowState.PreGame(to), edge.To);
            }
        }

        /// <summary>(2) Число ключей Press семейства (счёт по именам) равно числу целей:
        /// 12 целей, Players.Count показан на двух экранах под одним именем.</summary>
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
