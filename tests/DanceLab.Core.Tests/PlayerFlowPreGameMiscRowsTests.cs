// T111f5d2a2: тесты ядра — строки Press семейства Misc (обучение и настройка) в таблице:
// таблица строится, у каждой цели клетка на ожидаемом экране с именем действия, равным
// ключу цели; число новых ключей Press семейства равно числу целей; строитель цели
// отвергает пустой аргумент и аргумент с двоеточием. Образец обращения к таблице —
// PlayerFlowPreGameTests.cs (T111f5d2a).

using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, Flow (T111f5d2a2): строки Press семейства Misc в таблице.</summary>
    public class PlayerFlowPreGameMiscRowsTests
    {
        private static FlowState Screen(PreGameScreen screen)
        {
            return FlowState.PreGame(screen);
        }

        /// <summary>Клетка цели на экране: ключ (Press, цель), единственный вариант строки.</summary>
        private static FlowEdge SingleEdge(FlowState screen, string target)
        {
            Assert.True(
                PlayerFlow.Table.TryGetValue(screen, out var row),
                "На экране нет строки таблицы: " + screen.Name);
            Assert.True(row.ContainsKey(new FlowKey(CommandKind.Press, target)), "Нет клетки цели: " + target);
            return Assert.Single(row[new FlowKey(CommandKind.Press, target)]);
        }

        /// <summary>(1) Кнопки главного меню: «Обучение» ведёт в шаг наведения экрана
        /// обучения (T111f4f), «Настройки» в шаг Hold экрана настроек (T111f4: показ экрана
        /// ставит первую страницу); имя действия равно ключу цели.</summary>
        [Fact]
        public void MenuButtons_OpenTutorialAndSettings()
        {
            var tutorial = SingleEdge(Screen(PreGameScreen.Menu), Targets.TutorialOpen);
            Assert.Equal(PreGameSteps.State(PreGameScreen.Tutorial, "Point"), tutorial.To);
            Assert.Equal(Targets.TutorialOpen, tutorial.Action);

            var settings = SingleEdge(Screen(PreGameScreen.Menu), Targets.SettingsOpen);
            Assert.Equal(PreGameSteps.State(PreGameScreen.Settings, "Hold"), settings.To);
            Assert.Equal(Targets.SettingsOpen, settings.Action);
        }

        /// <summary>(2) Клетка «Пропустить» ушла со строки экрана обучения на строки шагов
        /// (T111f4f; путь решает действие, за Show(Menu) следует условная быстрая проверка
        /// сцены): на строке экрана клетки Press Tutorial.Skip нет.</summary>
        [Fact]
        public void TutorialSkip_MovedToStepRows()
        {
            Assert.True(
                PlayerFlow.Table.TryGetValue(Screen(PreGameScreen.Tutorial), out var row),
                "На экране нет строки таблицы: " + Screen(PreGameScreen.Tutorial).Name);
            Assert.False(
                row.ContainsKey(new FlowKey(CommandKind.Press, Targets.TutorialSkip)),
                "Клетка на экране: " + Targets.TutorialSkip);
        }

        /// <summary>(3) Экран настроек: клеток страниц Press на строке экрана больше нет —
        /// они ушли на шаги Hold и Methods (T111f4c, строки шагов проверяет
        /// PlayerFlowPreGameSettingsStepRowsTests).</summary>
        [Fact]
        public void SettingsPageCells_MovedToStepRows()
        {
            Assert.True(
                PlayerFlow.Table.TryGetValue(Screen(PreGameScreen.Settings), out var row),
                "На экране нет строки таблицы: " + Screen(PreGameScreen.Settings).Name);
            foreach (var target in new[]
                     {
                         Targets.SettingsHoldPage,
                         Targets.SettingsMethodsPage,
                         Targets.SettingsHoldStepPrefix,
                         Targets.SettingsMethodTogglePrefix,
                     })
            {
                Assert.False(row.ContainsKey(new FlowKey(CommandKind.Press, target)), "Клетка на экране: " + target);
            }
        }

        /// <summary>(4) Число новых ключей Press семейства Misc в таблице равно числу целей
        /// (семь); повтора цели на нескольких экранах нет: имена уникальны.</summary>
        [Fact]
        public void FamilyPressKeys_CountEqualsTargets()
        {
            var expected = new HashSet<string>
            {
                Targets.TutorialOpen,
                Targets.TutorialSkip,
                Targets.SettingsOpen,
                Targets.SettingsHoldPage,
                Targets.SettingsMethodsPage,
                Targets.SettingsHoldStepPrefix,
                Targets.SettingsMethodTogglePrefix,
            };
            var actual = new HashSet<string>();
            foreach (var row in PlayerFlow.Table.Values)
            {
                foreach (var key in row.Keys)
                {
                    if (key.Kind == CommandKind.Press && key.TargetId != null
                        && (key.TargetId.StartsWith("Tutorial.", StringComparison.Ordinal)
                            || key.TargetId.StartsWith("Settings.", StringComparison.Ordinal)))
                    {
                        actual.Add(key.TargetId);
                    }
                }
            }

            Assert.Equal(expected, actual);
        }

        /// <summary>(5) Строители целей: приставка с двоеточием, аргумент без двоеточия;
        /// число инвариантной культурой.</summary>
        [Fact]
        public void Builders_PrefixedTargets()
        {
            Assert.Equal("Settings.HoldStep:-1", Targets.SettingsHoldStep(-1));
            Assert.Equal("Settings.HoldStep:1", Targets.SettingsHoldStep(1));
            Assert.Equal("Settings.MethodToggle:NodOn", Targets.SettingsMethodToggle("NodOn"));
        }

        /// <summary>(6) Строитель цели отвергает пустой аргумент и аргумент с двоеточием
        /// (ArgumentException).</summary>
        [Fact]
        public void Builder_RejectsEmptyAndColonArgument()
        {
            Assert.Throws<ArgumentException>(() => Targets.SettingsMethodToggle(string.Empty));
            Assert.Throws<ArgumentException>(() => Targets.SettingsMethodToggle(null!));
            Assert.Throws<ArgumentException>(() => Targets.SettingsMethodToggle("Nod:On"));
            Assert.Throws<ArgumentException>(() => Targets.Prefixed(Targets.SettingsHoldStepPrefix, "1:2"));
        }
    }
}
