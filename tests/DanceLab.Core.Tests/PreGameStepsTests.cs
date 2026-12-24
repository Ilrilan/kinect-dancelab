// T111f4a: тесты ядра — имена шагов экранов до игры (specs/player/trial-pregame-states.md,
// «Шаги экранов»): состав All по экранам (перечень буквально), пустой Of у экранов без
// шагов, Has для каждого имени и ложь на пустом и чужом, имена без двоеточий и пробелов,
// State, Screens.

using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, Flow (T111f4a): имена шагов экранов до игры.</summary>
    public class PreGameStepsTests
    {
        /// <summary>Ожидаемый состав шагов по экранам — буквально по перечню спеки.</summary>
        private static readonly IReadOnlyDictionary<PreGameScreen, string[]> Expected =
            new Dictionary<PreGameScreen, string[]>
        {
            [PreGameScreen.Camera] = new[] { "Main", "Second" },
            [PreGameScreen.Login] = new[]
            {
                "Counting", "Question", "NoSensor",
                "Done.Known", "Done.Suggest", "Done.None",
                "TimedOut.Known", "TimedOut.Suggest", "TimedOut.None",
                "Remeasure", "Duo",
            },
            [PreGameScreen.Profiles] = new[] { "Plain", "FromLogin", "DuoSlot", "Remeasure" },
            [PreGameScreen.Profile] = new[] { "Plain", "DuoSlot" },
            [PreGameScreen.ProfileEdit] = new[] { "New", "DuoNew", "NewFromList", "Edit" },
            [PreGameScreen.SceneSetup] = new[] { "Diagonal", "Ready", "Place", "Points", "Retry", "AccuracyLow", "Done" },
            [PreGameScreen.SceneCheck] = new[] { "NoScreen", "Point1", "Point2", "Point3", "Failed", "Done" },
            [PreGameScreen.SceneParams] = new[] { "Diagonal", "Height", "NoScene" },
            [PreGameScreen.Tutorial] = new[] { "Point", "Nod", "SideArm", "Foot", "Hold", "Shake", "Stop" },
            [PreGameScreen.Settings] = new[] { "Hold", "Methods" },
        };

        /// <summary>(1) All — ровно 10 экранов с шагами и 48 шагов, состав по каждому
        /// экрану буквальный.</summary>
        [Fact]
        public void All_CompositionMatchesSpec()
        {
            Assert.Equal(10, PreGameSteps.All.Count);
            var total = 0;
            foreach (var pair in Expected)
            {
                Assert.True(PreGameSteps.All.ContainsKey(pair.Key), "нет экрана: " + pair.Key);
                Assert.Equal(pair.Value, PreGameSteps.All[pair.Key]);
                total += pair.Value.Length;
            }

            Assert.Equal(48, total);
        }

        /// <summary>(2) У остальных 14 экранов Of пуст; всего экранов 24.</summary>
        [Fact]
        public void Of_ScreensWithoutSteps_Empty()
        {
            var withoutSteps = 0;
            foreach (PreGameScreen screen in Enum.GetValues(typeof(PreGameScreen)))
            {
                if (Expected.ContainsKey(screen))
                {
                    continue;
                }

                withoutSteps++;
                Assert.Empty(PreGameSteps.Of(screen));
            }

            Assert.Equal(14, withoutSteps);
            Assert.Equal(24, withoutSteps + Expected.Count);
        }

        /// <summary>(3) Has истинно для каждого имени, ложно для пустого и чужого;
        /// у экрана без шагов ложно для любого имени.</summary>
        [Fact]
        public void Has_TrueForEveryName_FalseForEmptyForeignAndStepless()
        {
            foreach (var pair in Expected)
            {
                foreach (var step in pair.Value)
                {
                    Assert.True(PreGameSteps.Has(pair.Key, step), pair.Key + "." + step);
                }

                Assert.False(PreGameSteps.Has(pair.Key, string.Empty));
                Assert.False(PreGameSteps.Has(pair.Key, "ЧужойШаг"));
            }

            Assert.False(PreGameSteps.Has(PreGameScreen.Menu, "Main"));
            Assert.False(PreGameSteps.Has(PreGameScreen.Menu, string.Empty));
        }

        /// <summary>(4) Имена шагов не содержат двоеточия и пробелов.</summary>
        [Fact]
        public void Names_NoColonsNoSpaces()
        {
            foreach (var pair in PreGameSteps.All)
            {
                foreach (var step in pair.Value)
                {
                    Assert.DoesNotContain(":", step);
                    Assert.DoesNotContain(" ", step);
                }
            }
        }

        /// <summary>(5) State даёт ступень PreGame, тот экран и тот шаг.</summary>
        [Fact]
        public void State_GivesPreGameScreenAndStep()
        {
            foreach (var pair in Expected)
            {
                foreach (var step in pair.Value)
                {
                    var state = PreGameSteps.State(pair.Key, step);
                    Assert.Equal(Stage.PreGame, state.Stage);
                    Assert.Equal(pair.Key, state.Screen);
                    Assert.Equal(step, state.Step);
                    Assert.Equal("PreGame." + pair.Key + "." + step, state.Name);
                }
            }
        }

        /// <summary>(6) Screens — те же экраны, что ключи All.</summary>
        [Fact]
        public void Screens_MatchesAllKeys()
        {
            Assert.Equal(new HashSet<PreGameScreen>(PreGameSteps.All.Keys), new HashSet<PreGameScreen>(PreGameSteps.Screens));
            Assert.Equal(PreGameSteps.All.Count, PreGameSteps.Screens.Count);
        }
    }
}
