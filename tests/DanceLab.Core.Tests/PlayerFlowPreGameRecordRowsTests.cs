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
        /// состояние после действия (T111f4c: у клеток шагов «Ракурса» состояние с шагом;
        /// T111f4h: клетки с вариантами старта попытки — «Старт», «Посмотреть», «Сразу
        /// танцевать» и «Танцевать» после показа — и «Танцевать» меню сверяет с таблицей
        /// контракта PlayerFlowPreGameRecordStartRowsTests, мостов пути нет; T111f4: клетку
        /// «Ракурс ›» с вариантами ряда второго сверяет PlayerFlowSteppedTargetsTests).</summary>
        private static readonly (PreGameScreen Screen, string Target, FlowState To)[] ExpectedCells =
        {
            (PreGameScreen.Styles, "Record.Genre:", FlowState.PreGame(PreGameScreen.Records)), // T111f5d2z1
            (PreGameScreen.Records, "Record.Open:", FlowState.PreGame(PreGameScreen.Record)),
            (PreGameScreen.Records, "Record.ClassBasic", FlowState.PreGame(PreGameScreen.Records)), // T111f5d2z1
            (PreGameScreen.Records, "Record.ClassAdvanced", FlowState.PreGame(PreGameScreen.Records)),
            (PreGameScreen.Records, "Record.ClassFull", FlowState.PreGame(PreGameScreen.Records)),
            (PreGameScreen.History, "Record.Open:", FlowState.PreGame(PreGameScreen.Record)),
            (PreGameScreen.Record, "Record.Take:", FlowState.PreGame(PreGameScreen.Record)),
            // T111f11a: ступени скорости карточки записи; у Camera: и PauseViewsCount:
            // имена действий Record.ViewAngle и Record.ViewsCount — сверяет
            // PlayerFlowCommandsChangeRowsTests, клетка-выбор Record.OpenType: — тоже.
            (PreGameScreen.Record, "Speed.Down", FlowState.PreGame(PreGameScreen.Record)),
            (PreGameScreen.Record, "Speed.Up", FlowState.PreGame(PreGameScreen.Record)),
            (PreGameScreen.Record, "Speed.Normal", FlowState.PreGame(PreGameScreen.Record)),
            (PreGameScreen.Record, "Speed:", FlowState.PreGame(PreGameScreen.Record)),
            (PreGameScreen.PreviewDone, "PreviewDone.Library", FlowState.PreGame(PreGameScreen.Menu)),
            (PreGameScreen.Camera, "Camera.Pick:", FlowState.PreGame(PreGameScreen.Record)), // T111f5d2a4: PickCardViewAndClose безусловно зовёт Show(Record)
            (PreGameScreen.Camera, "Camera.Second:", PreGameSteps.State(PreGameScreen.Camera, "Second")), // T111f4c: ряд второго остаётся открытым
            (PreGameScreen.Camera, "Camera.Views", FlowState.PreGame(PreGameScreen.Views)),
            (PreGameScreen.Camera, "Camera.Main", PreGameSteps.State(PreGameScreen.Camera, "Main")), // T111f4c: «Основной ›» закрывает ряд второго
            (PreGameScreen.Views, "Views.Count:", FlowState.PreGame(PreGameScreen.Views)),
            (PreGameScreen.Views, "Camera.SecondRow", PreGameSteps.State(PreGameScreen.Camera, "Second")), // T111f5d2z1, T111f4c
            (PreGameScreen.NextUp, "Recommend.Open:", FlowState.PreGame(PreGameScreen.Record)),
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
            // T111f11a: голосовые команды карточки записи и «Записей»
            "Record.OpenType:",
            "Speed.Down",
            "Speed.Up",
            "Speed.Normal",
            "Speed:",
            "Camera:",
            "PauseViewsCount:",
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
                Assert.Equal(to, edge.To);
                Assert.Null(edge.Guard);
            }
        }

        /// <summary>(2) Число целей семейства по именам равно списку целей: карточка записи
        /// на двух экранах считается одной целью; строки шагов семейства (T111f4c: Back и
        /// Cancel шагов Camera) целей не добавляют.</summary>
        [Fact]
        public void TargetNames_CountMatchesTargetList()
        {
            var names = new HashSet<string>();
            foreach (var pair in PlayerFlow.PreGameRecordRows())
            {
                if (!string.IsNullOrEmpty(pair.Key.Step))
                {
                    continue; // строки шагов семейства (T111f4c): клеток Press с целью там нет
                }

                foreach (var key in pair.Value.Keys)
                {
                    if (key.Kind != CommandKind.Press)
                    {
                        continue; // T111f11a: (Start, null) карточки записи — не Press
                    }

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
        /// строителя кончается двоеточием, простая цель двоеточия не содержит; клетки строк
        /// шагов семейства (T111f4c) других видов, их цели проверяют факты 2 и 6.</summary>
        [Fact]
        public void PressKeys_FamilyPrefixes_ColonOnlyAtBuilders()
        {
            // T111f11a: строки голосовых команд карточки записи приносят первые сегменты
            // Speed и PauseViewsCount
            var prefixes = new[] { "Record", "Camera", "View", "Preview", "Recommend", "Speed", "PauseViewsCount" };
            foreach (var row in PlayerFlow.PreGameRecordRows().Values)
            {
                foreach (var key in row.Keys)
                {
                    if (key.Kind != CommandKind.Press)
                    {
                        continue; // строки шагов семейства (T111f4c): Back и Cancel без цели
                    }

                    var target = key.TargetId!;
                    var dot = target.IndexOf('.'); // T111f11a: у Speed: и PauseViewsCount: точки нет, первый сегмент до двоеточия
                    var first = dot < 0 ? target : target.Substring(0, dot);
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

        /// <summary>(6) У каждой Press-клетки семейства имя действия равно ключу цели,
        /// условие пусто; у строк старта попытки и «Танцевать» меню имя действия не равно
        /// цели кнопки (T111f4h), их сверяет с таблицей контракта
        /// PlayerFlowPreGameRecordStartRowsTests; у «Ракурса ›» (T111f4) первый вариант
        /// с условием ряда второго, его сверяет PlayerFlowSteppedTargetsTests; клетки строк
        /// шагов (T111f4c: Back и Cancel шагов Camera) проверяет
        /// PlayerFlowPreGameCameraStepRowsTests.</summary>
        [Fact]
        public void EveryCell_ActionEqualsTargetKey_GuardEmpty()
        {
            var contractChecked = new HashSet<string>
            {
                "Record.Dance", "Record.Start", "Preview.Watch", "Preview.Dance", "PreviewDone.Dance",
                "Record.Camera", // T111f4: вариант с условием ряда второго, сверяет PlayerFlowSteppedTargetsTests
                "Record.OpenType:", "Camera:", "PauseViewsCount:", // T111f11a: клетка-выбор и имена действий карточки, сверяет PlayerFlowCommandsChangeRowsTests
            };

            foreach (var pair in PlayerFlow.PreGameRecordRows())
            {
                if (!string.IsNullOrEmpty(pair.Key.Step))
                {
                    continue; // строки шагов семейства (T111f4c): виды Back и Cancel без цели
                }

                foreach (var cell in pair.Value)
                {
                    if (cell.Key.TargetId == null)
                    {
                        continue; // T111f11a: (Start, null) карточки записи, сверяет PlayerFlowCommandsChangeRowsTests
                    }

                    if (contractChecked.Contains(cell.Key.TargetId))
                    {
                        continue; // строки старта попытки и «Танцевать» меню (T111f4h)
                    }

                    foreach (var edge in cell.Value)
                    {
                        Assert.Equal(cell.Key.TargetId, edge.Action);
                        Assert.Null(edge.Guard);
                    }
                }
            }
        }
    }
}
