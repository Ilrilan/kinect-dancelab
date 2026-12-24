// T111f5d2a2: тесты ядра — строки Press семейства Record: клетка у каждой цели на ожидаемом
// экране с именем действия, равным ключу цели; число целей по именам; приставки строителей
// кончаются двоеточием, простые цели без двоеточия, первый сегмент с приставкой семейства;
// строители кодов записи отвергают пустой аргумент и аргумент с двоеточием; числа целей
// строители дают инвариантной культурой.

using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, Flow (T111f5d2a2): строки Press семейства Record.</summary>
    public class PlayerFlowPreGameRecordRowsTests
    {
        /// <summary>Ожидаемые клетки: экран, ключ цели (у строителя — приставка с двоеточием),
        /// экран после действия (у моста — тот же экран).</summary>
        private static readonly (PreGameScreen Screen, string Target, PreGameScreen To)[] ExpectedCells =
        {
            (PreGameScreen.Menu, "Record.Dance", PreGameScreen.Styles),
            (PreGameScreen.Styles, "Record.Genre:", PreGameScreen.Records), // T111f5d2z1
            (PreGameScreen.Records, "Record.Open:", PreGameScreen.Record),
            (PreGameScreen.Records, "Record.ClassBasic", PreGameScreen.Records), // T111f5d2z1
            (PreGameScreen.Records, "Record.ClassAdvanced", PreGameScreen.Records),
            (PreGameScreen.Records, "Record.ClassFull", PreGameScreen.Records),
            (PreGameScreen.History, "Record.Open:", PreGameScreen.Record),
            (PreGameScreen.Record, "Record.Take:", PreGameScreen.Record),
            (PreGameScreen.Record, "Record.Start", PreGameScreen.Record),
            (PreGameScreen.Record, "Record.Camera", PreGameScreen.Camera),
            (PreGameScreen.PreviewOffer, "Preview.Watch", PreGameScreen.PreviewOffer),
            (PreGameScreen.PreviewOffer, "Preview.Dance", PreGameScreen.PreviewOffer),
            (PreGameScreen.PreviewDone, "PreviewDone.Dance", PreGameScreen.PreviewDone),
            (PreGameScreen.PreviewDone, "PreviewDone.Library", PreGameScreen.Menu),
            (PreGameScreen.Camera, "Camera.Pick:", PreGameScreen.Record), // T111f5d2a4: PickCardViewAndClose безусловно зовёт Show(Record)
            (PreGameScreen.Camera, "Camera.Second:", PreGameScreen.Camera),
            (PreGameScreen.Camera, "Camera.Views", PreGameScreen.Views),
            (PreGameScreen.Camera, "Camera.Main", PreGameScreen.Camera),
            (PreGameScreen.Views, "Views.Count:", PreGameScreen.Views),
            (PreGameScreen.Views, "Camera.SecondRow", PreGameScreen.Camera), // T111f5d2z1
            (PreGameScreen.NextUp, "Recommend.Open:", PreGameScreen.Record),
        };

        /// <summary>Имена целей семейства: повторы на нескольких экранах считаются по именам.</summary>
        private static readonly string[] TargetNames =
        {
            "Record.Dance",
            "Record.Genre:",
            "Record.ClassBasic",
            "Record.ClassAdvanced",
            "Record.ClassFull",
            "Record.Start",
            "Record.Camera",
            "Record.Open:",
            "Record.Take:",
            "Preview.Watch",
            "Preview.Dance",
            "PreviewDone.Dance",
            "PreviewDone.Library",
            "Camera.Pick:",
            "Camera.Second:",
            "Camera.Views",
            "Camera.Main",
            "Camera.SecondRow",
            "Views.Count:",
            "Recommend.Open:",
        };

        /// <summary>(1) Таблица строится: у каждой цели клетка на ожидаемом экране, имя действия
        /// равно ключу цели, исход и безусловность как заявлено.</summary>
        [Fact]
        public void RecordCells_OnExpectedScreens_WithTargetActionAndTo()
        {
            foreach (var (screen, target, to) in ExpectedCells)
            {
                var key = new FlowKey(CommandKind.Press, target);
                var row = PlayerFlow.Table[FlowState.PreGame(screen)];
                Assert.True(row.ContainsKey(key), screen + ": нет клетки " + target);
                var edge = Assert.Single(row[key]);
                Assert.Equal(target, edge.Action);
                Assert.Equal(FlowState.PreGame(to), edge.To);
                Assert.Null(edge.Guard);
            }
        }

        /// <summary>(2) Число целей семейства по именам равно списку целей: карточка записи
        /// на двух экранах считается одной целью.</summary>
        [Fact]
        public void TargetNames_CountMatchesTargetList()
        {
            var names = new HashSet<string>();
            foreach (var row in PlayerFlow.PreGameRecordRows().Values)
            {
                foreach (var key in row.Keys)
                {
                    Assert.Equal(CommandKind.Press, key.Kind);
                    names.Add(key.TargetId!);
                }
            }

            Assert.Equal(TargetNames.Length, names.Count);
            foreach (var expected in TargetNames)
            {
                Assert.Contains(expected, names);
            }
        }

        /// <summary>(3) Ключи Press семейства: первый сегмент с приставкой семейства; ключ
        /// строителя кончается двоеточием, простая цель двоеточия не содержит.</summary>
        [Fact]
        public void PressKeys_FamilyPrefixes_ColonOnlyAtBuilders()
        {
            var prefixes = new[] { "Record", "Camera", "View", "Preview", "Recommend" };
            foreach (var row in PlayerFlow.PreGameRecordRows().Values)
            {
                foreach (var key in row.Keys)
                {
                    var target = key.TargetId!;
                    var first = target.Substring(0, target.IndexOf('.'));
                    var inFamily = false;
                    foreach (var prefix in prefixes)
                    {
                        if (first.StartsWith(prefix, StringComparison.Ordinal))
                        {
                            inFamily = true;
                        }
                    }

                    Assert.True(inFamily, target + ": первый сегмент без приставки семейства");
                    var colons = target.Split(':').Length - 1;
                    if (target.EndsWith(":", StringComparison.Ordinal))
                    {
                        Assert.Equal(1, colons); // у строителя ровно одно двоеточие, замыкающее
                    }
                    else
                    {
                        Assert.Equal(0, colons);
                    }
                }
            }
        }

        /// <summary>(4) Строители кодов записи отвергают пустой аргумент и аргумент с
        /// двоеточием (ArgumentException).</summary>
        [Fact]
        public void SeqBuilders_RejectEmptyAndColonArguments()
        {
            foreach (var builder in new Func<string, string>[] { Targets.RecordOpen, Targets.RecordTake, Targets.RecommendOpen, Targets.RecordGenre }) // T111f5d2z1
            {
                Assert.Throws<ArgumentException>(() => builder(string.Empty));
                Assert.Throws<ArgumentException>(() => builder("a:b"));
            }
        }

        /// <summary>(5) Строители дают полную цель: аргумент после двоеточия, число
        /// инвариантной культурой.</summary>
        [Fact]
        public void Builders_AppendArgumentAfterColon()
        {
            Assert.Equal("Record.Open:s01", Targets.RecordOpen("s01"));
            Assert.Equal("Record.Take:s02", Targets.RecordTake("s02"));
            Assert.Equal("Recommend.Open:s03", Targets.RecommendOpen("s03"));
            Assert.Equal("Camera.Pick:3", Targets.CameraPick(3));
            Assert.Equal("Camera.Second:12", Targets.CameraSecond(12));
            Assert.Equal("Views.Count:2", Targets.ViewsCount(2));
            Assert.Equal("Record.Genre:folk", Targets.RecordGenre("folk")); // T111f5d2z1
        }

        /// <summary>(6) У каждой клетки семейства имя действия равно ключу цели, условие пусто.</summary>
        [Fact]
        public void EveryCell_ActionEqualsTargetKey_GuardEmpty()
        {
            foreach (var row in PlayerFlow.PreGameRecordRows().Values)
            {
                foreach (var pair in row)
                {
                    foreach (var edge in pair.Value)
                    {
                        Assert.Equal(pair.Key.TargetId, edge.Action);
                        Assert.Null(edge.Guard);
                    }
                }
            }
        }
    }
}
