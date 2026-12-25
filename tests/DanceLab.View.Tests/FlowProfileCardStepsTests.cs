// T111f4: тесты окна — шаги карточки профиля (specs/player/trial-pregame-states.md,
// таблица шагов Profile): читатель шага карточки даёт Plain на карточке с демо-
// профилями и DuoSlot при выбираемом месте окна, после сброса снова Plain; условие
// PreGameGuards.TutorialDue зарегистрировано в реестре условий окна; общая проверка
// шага проходит на Profile.Plain (карточка с демо-профилями, как в каталоге
// LayoutFitsCatalogData, «Профиль: шесть плиток»; вид — «Отмена»). Окно без Show,
// по образцу FlowProfilesStepsTests.cs.

using System.Reflection;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;
using static DanceLab.View.Tests.LayoutFitsProfilesData;

namespace DanceLab.View.Tests
{
    /// <summary>Шаги карточки профиля (T111f4). Коллекция без параллельности: создание
    /// MainWindow держит статические незамороженные кисти окна (thread affinity),
    /// как в MainWindowFlowWiringTests.</summary>
    [Collection("MainWindowSerial")]
    public class FlowProfileCardStepsTests
    {
        private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;

        /// <summary>Окно в тестовом хосте, в игровом оформлении и на ступени PreGame, без
        /// Show; вид — поле preGame отражением.</summary>
        private static MainWindow WindowInGame(out PreGameChrome preGame)
        {
            var window = new MainWindow(new Options());
            typeof(MainWindow).GetMethod("SetUiMode", Private)!.Invoke(window, new object[] { UiMode.Game });
            typeof(MainWindow).GetMethod("ShowPreGame", Private)!.Invoke(window, new object[] { true });
            preGame = (PreGameChrome)typeof(MainWindow).GetField("preGame", Private)!.GetValue(window)!;
            return window;
        }

        /// <summary>Выбираемое место окна: закрытое свойство duoSlotChoosing (оно
        /// пересылает в фичу профилей), чтобы не строить вход вдвоём.</summary>
        private static void SetDuoSlotChoosing(MainWindow window, int? slot)
        {
            typeof(MainWindow).GetProperty("duoSlotChoosing", Private)!.SetValue(window, slot);
        }

        /// <summary>(1) Читатель шага карточки (MainWindow.Flow.Profiles.cs): карточка
        /// с демо-профилями даёт Plain, при выбираемом месте окна — DuoSlot; после
        /// сброса снова Plain.</summary>
        [Fact]
        public void StepReader_GivesPlainAndDuoSlot()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out var preGame);
                DemoProfilesInto(preGame);
                preGame.Show(PreGameScreen.Profile);
                Assert.Equal("Plain", window.stepReaders.Read(PreGameScreen.Profile));

                SetDuoSlotChoosing(window, 0);
                Assert.Equal("DuoSlot", window.stepReaders.Read(PreGameScreen.Profile));
                SetDuoSlotChoosing(window, null);

                Assert.Equal("Plain", window.stepReaders.Read(PreGameScreen.Profile));
            });
        }

        /// <summary>(2) Условие PreGameGuards.TutorialDue зарегистрировано в реестре
        /// условий окна (RegisterProfilesFlowGuards, MainWindow.Flow.Profiles.cs).</summary>
        [Fact]
        public void TutorialDue_RegisteredInWindowGuards()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out _);
                var guards = (FlowGuards)typeof(MainWindow).GetField("guards", Private)!.GetValue(window)!;
                Assert.True(guards.IsRegistered(PreGameGuards.TutorialDue),
                    "условие TutorialDue не зарегистрировано");
            });
        }

        /// <summary>(3) Общая проверка шага проходит на Profile.Plain: карточка с
        /// демо-профилями, как в каталоге (LayoutFitsCatalogData, «Профиль: шесть
        /// плиток»); вид строки — «Отмена».</summary>
        [Fact]
        public void Coverage_Check_PassesOnPlain()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out var preGame);
                DemoProfilesInto(preGame);
                preGame.Show(PreGameScreen.Profile);
                PreGameStepRowsCoverage.Check(
                    window, PreGameScreen.Profile, "Plain", CommandKind.Cancel);
            });
        }
    }
}
