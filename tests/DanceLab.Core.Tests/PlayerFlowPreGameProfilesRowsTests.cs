// T111f5d2a2: тесты ядра — строки Press семейства Profiles (specs/player/trial-architecture.md,
// пункт T111f5d2a2): у каждой цели клетка на ожидаемом экране с именем действия, равным
// ключу цели; плашка профиля шапки — на всех экранах до игры; новые ключи Press семейства
// в таблице считаются по именам; строитель цели отвергает пустой аргумент и аргумент
// с двоеточием.

using System;
using System.Collections.Generic;
using System.Linq;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, Flow (T111f5d2a2): строки Press семейства Profiles в таблице.</summary>
    public class PlayerFlowPreGameProfilesRowsTests
    {
        private static FlowState Pre(PreGameScreen screen)
        {
            return FlowState.PreGame(screen);
        }

        /// <summary>Клетки семейства: цель (для строителя — ключ-префикс с двоеточием),
        /// экран кнопки и экран после действия (у мостов — тот же экран).</summary>
        private static (string Target, PreGameScreen Screen, PreGameScreen To)[] Cells => new[]
        {
            (Targets.ProfileOpen, PreGameScreen.Menu, PreGameScreen.Profiles),
            (Targets.ProfileOpen, PreGameScreen.Login, PreGameScreen.Profiles),
            (Targets.ProfileOpen, PreGameScreen.Profile, PreGameScreen.Profiles),
            // T111f4 (шаг второй): клетка Profile.Close со строки экрана Login переехала на
            // шаг Remeasure входа, её проверяет PlayerFlowPreGameLoginStepRowsTests.cs
            // T111f4: клетки Profile.Close, Profile.New и Profile.Card: списка переехали
            // на шаги Profiles, их проверяет PlayerFlowPreGameProfilesStepRowsTests.cs
            // T111f4: клетки мостов редактора Profile.Save и Profile.EditCancel переехали
            // на шаги ProfileEdit, их проверяет PlayerFlowPreGameProfileEditorStepRowsTests.cs
            // T111f4: клетка Profile.Select переехала на шаги карточки профиля, её
            // проверяет PlayerFlowPreGameProfileCardStepRowsTests.cs
            (Targets.ProfileDelete, PreGameScreen.ProfileDelete, PreGameScreen.Profiles),
            (Targets.ProfileDeleteScreen, PreGameScreen.Profile, PreGameScreen.ProfileDelete),
            (Targets.ProfileDeleteCancel, PreGameScreen.ProfileDelete, PreGameScreen.Profile),
            (Targets.ProfileEdit, PreGameScreen.Profile, PreGameScreen.ProfileEdit),
            (Targets.ProfileHistory, PreGameScreen.Profile, PreGameScreen.History),
            (Targets.ProfileNextUp, PreGameScreen.Profile, PreGameScreen.NextUp),
            (Targets.ProfileMeasures, PreGameScreen.Profile, PreGameScreen.Measures),
            (Targets.ProfileColours, PreGameScreen.ProfileEdit, PreGameScreen.ProfileColours),
            (Targets.ProfileColourPrefix, PreGameScreen.ProfileColours, PreGameScreen.ProfileEdit), // T111f5d2z1
        };

        /// <summary>(1) Таблица строится: у каждой цели есть клетка на ожидаемом экране,
        /// имя действия равно ключу цели, один безусловный вариант ведёт на ожидаемый
        /// экран.</summary>
        [Fact]
        public void Table_HasFamilyCells_OnExpectedScreens()
        {
            foreach (var (target, screen, to) in Cells)
            {
                var key = new FlowKey(CommandKind.Press, target);
                var row = PlayerFlow.Table[Pre(screen)];
                Assert.True(row.ContainsKey(key), target + " отсутствует на экране " + screen);
                var edge = Assert.Single(row[key]);
                Assert.Equal(target, edge.Action);
                Assert.Equal(Pre(to), edge.To);
                Assert.Null(edge.Guard);
            }
        }

        /// <summary>(2) Плашка профиля шапки — на всех 24 экранах до игры.</summary>
        [Fact]
        public void ProfileOpen_ShownOnEveryPreGameScreen()
        {
            var key = new FlowKey(CommandKind.Press, Targets.ProfileOpen);
            foreach (PreGameScreen screen in Enum.GetValues(typeof(PreGameScreen)))
            {
                Assert.True(
                    PlayerFlow.Table[Pre(screen)].ContainsKey(key),
                    "Profile.Open отсутствует на экране " + screen);
            }
        }

        /// <summary>Имена целей, перенесённые из списка клеток на шаги Profiles (T111f4):
        /// клетки на шагах проверяет PlayerFlowPreGameProfilesStepRowsTests.cs.</summary>
        private static readonly string[] StepNames = new[]
        {
            Targets.ProfileClose, // шаг Plain: пятнадцать условных вариантов
            Targets.ProfileNew,
            Targets.ProfileCardPrefix,
            Targets.ProfileSelectPrefix, // шаги карточки: проверяет PlayerFlowPreGameProfileCardStepRowsTests.cs
            Targets.ProfileSave, // шаги ProfileEdit: проверяет PlayerFlowPreGameProfileEditorStepRowsTests.cs
            Targets.ProfileEditCancel, // шаги ProfileEdit: проверяет PlayerFlowPreGameProfileEditorStepRowsTests.cs
        };

        /// <summary>(3) Новых ключей Press семейства в таблице, по именам, — по числу
        /// целей: повторы на нескольких экранах считаются один раз; имена шагов Profiles
        /// входят отдельным перечнем StepNames.</summary>
        [Fact]
        public void FamilyPressKeys_CountedByNames_EqualsTargetCount()
        {
            var names = new HashSet<string>();
            foreach (var row in PlayerFlow.Table.Values)
            {
                foreach (var pair in row)
                {
                    if (pair.Key.Kind == CommandKind.Press
                        && pair.Key.TargetId != null
                        && IsFamilyTarget(pair.Key.TargetId))
                    {
                        names.Add(pair.Key.TargetId);
                    }
                }
            }

            var expected = Cells.Select(cell => cell.Target)
                .Concat(StepNames)
                .Distinct()
                .Count();
            Assert.Equal(expected, names.Count);
        }

        /// <summary>(4) Строители целей выбора профиля и карточки игрока отвергают пустой
        /// аргумент и аргумент с двоеточием (ArgumentException); полный аргумент без
        /// двоеточия строится, пятно палитры строит число инвариантной культурой
        /// (T111f5d2z1).</summary>
        [Fact]
        public void ProfileSelect_RejectsEmptyAndColonArgument()
        {
            Assert.Throws<ArgumentException>(() => Targets.ProfileSelect(null!));
            Assert.Throws<ArgumentException>(() => Targets.ProfileSelect(string.Empty));
            Assert.Throws<ArgumentException>(() => Targets.ProfileSelect("a:b"));
            Assert.Equal("Profile.Select:p12", Targets.ProfileSelect("p12"));
            Assert.Throws<ArgumentException>(() => Targets.ProfileCard(null!)); // T111f5d2z1
            Assert.Throws<ArgumentException>(() => Targets.ProfileCard(string.Empty));
            Assert.Throws<ArgumentException>(() => Targets.ProfileCard("a:b"));
            Assert.Equal("Profile.Card:p13", Targets.ProfileCard("p13"));
            Assert.Equal("Profile.Colour:4", Targets.ProfileColour(4));
        }

        /// <summary>(5) Клетка без условий и все имена цели семейства попадают в список
        /// действий таблицы: имя действия цели совпадает с ключом (у строителя —
        /// с ключом-префиксом).</summary>
        [Fact]
        public void FamilyTargetKeys_AreListedAmongTableActions()
        {
            foreach (var (target, _, _) in Cells)
            {
                Assert.Contains(target, PlayerFlow.Actions);
            }
        }

        /// <summary>(6) Команда пятна палитры находит строку на экране цветов и ведёт
        /// на «Изменить», на экране редактора строки для неё нет (T111f5d2za2).</summary>
        [Fact]
        public void ProfileColourPress_FindsRowOnColoursScreen_LeadsToEdit()
        {
            var colours = new FlowMachine(PlayerFlow.Table, Pre(PreGameScreen.ProfileColours));
            var edge = Assert.Single(
                colours.Rows(new FlowCommand(CommandKind.Press, Targets.ProfileColour(1), FlowSource.Pointer)));
            Assert.Equal(Pre(PreGameScreen.ProfileEdit), edge.To);
            Assert.Null(edge.Guard);

            var edit = new FlowMachine(PlayerFlow.Table, Pre(PreGameScreen.ProfileEdit));
            Assert.Empty(
                edit.Rows(new FlowCommand(CommandKind.Press, Targets.ProfileColour(1), FlowSource.Pointer)));
        }

        private static bool IsFamilyTarget(string target)
        {
            return target.StartsWith("Profile.", StringComparison.Ordinal)
                || target.StartsWith("History.", StringComparison.Ordinal)
                || target.StartsWith("NextUp.", StringComparison.Ordinal)
                || target.StartsWith("Measures.", StringComparison.Ordinal);
        }
    }
}
