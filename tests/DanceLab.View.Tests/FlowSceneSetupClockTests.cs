// T111f4d (часть b1): тесты окна — часы настройки сцены подают события Elapsed
// (specs/player/trial-pregame-states.md, «Настройка сцены», строки Elapsed, «Механизм»
// п. 3-5): на шагах Place и Points общая проверка шага проходит с видом Elapsed;
// условие SceneSetupPauseOver ложно без паузы и во время паузы, истинно после конца;
// каждый из трёх переходов часов ведёт окно на шаг-цель строки (событие подаёт
// preGameFlow, сверка исхода в журнале — строки «окно осталось» нет); действие второй
// круга при непрошедшей паузе ничего не меняет. Окно без Show, по образцу
// MainWindowFlowWiringTests.cs: SetUiMode и ShowPreGame частными методами, поля и вид —
// отражением, журнал координатора подставной.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;
using static DanceLab.View.Tests.LayoutFitsProfilesData;

namespace DanceLab.View.Tests
{
    /// <summary>Часы настройки сцены в окне (T111f4d, часть b1). Коллекция без
    /// параллельности: создание MainWindow держит статические кисти окна, как в
    /// MainWindowFlowWiringTests.</summary>
    [Collection("MainWindowSerial")]
    public class FlowSceneSetupClockTests : IDisposable
    {
        private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
        private readonly string root;

        public FlowSceneSetupClockTests()
        {
            root = Path.Combine(Path.GetTempPath(), "flow-setup-clock-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
        }

        public void Dispose()
        {
            try
            {
                Directory.Delete(root, recursive: true);
            }
            catch (Exception)
            {
                // занятый файл не роняет тесты: временный каталог останется до конца сессии
            }
        }

        /// <summary>Окно в тестовом хосте, в игровом оформлении и на ступени PreGame,
        /// без Show; вид — поле preGame отражением.</summary>
        private static MainWindow WindowInGame(out PreGameChrome preGame)
        {
            var window = new MainWindow(new Options());
            typeof(MainWindow).GetMethod("SetUiMode", Private)!.Invoke(window, new object[] { UiMode.Game });
            typeof(MainWindow).GetMethod("ShowPreGame", Private)!.Invoke(window, new object[] { true });
            preGame = (PreGameChrome)typeof(MainWindow).GetField("preGame", Private)!.GetValue(window)!;
            return window;
        }

        /// <summary>Шаг настройки выставляется окном и видом вместе, как ставит фича:
        /// поля stage, active и часы шага, виду — SetSceneSetupStep.</summary>
        private static void SetupAt(MainWindow window, PreGameChrome preGame, string step)
        {
            DemoProfilesInto(preGame);
            preGame.Show(PreGameScreen.SceneSetup);
            preGame.SetSceneSetupStep((PreGameChrome.SceneSetupStep)Enum.Parse(typeof(PreGameChrome.SceneSetupStep), step));
            var stageField = typeof(MainWindow).GetField("sceneSetupStage", Private)!;
            stageField.SetValue(window, Enum.Parse(stageField.FieldType, step));
            typeof(MainWindow).GetField("sceneSetupActive", Private)!.SetValue(window, true);
        }

        private static string StageOf(MainWindow window)
        {
            return typeof(MainWindow).GetField("sceneSetupStage", Private)!.GetValue(window)!.ToString()!;
        }

        private static object? FieldOf(MainWindow window, string name)
        {
            return typeof(MainWindow).GetField(name, Private)!.GetValue(window);
        }

        private static void SetField(MainWindow window, string name, object value)
        {
            typeof(MainWindow).GetField(name, Private)!.SetValue(window, value);
        }

        /// <summary>Фича настройки окна: поле ленивое, обращение к свойству тем же путём,
        /// каким фичу достают методы окна.</summary>
        private static SceneSetupFeature FeatureOf(MainWindow window)
        {
            return (SceneSetupFeature)typeof(MainWindow).GetProperty("sceneSetupFeature", Private)!.GetValue(window)!;
        }

        /// <summary>Журнал в координаторе: окно в тестовом процессе журнал не создаёт
        /// (имя процесса testhost), тест подставляет свой временный журнал.</summary>
        private SessionJournal AttachJournal(MainWindow window)
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0.0)!;
            typeof(FlowCoordinator).GetField("journal", BindingFlags.Instance | BindingFlags.NonPublic)!
                .SetValue(window.coordinator, journal);
            return journal;
        }

        /// <summary>Чтение строк журнала при открытом писателе: FileShare.ReadWrite (как в SessionJournalTests).</summary>
        private static string[] ReadAll(string path)
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var reader = new StreamReader(stream, new UTF8Encoding(false));
            var lines = new List<string>();
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                lines.Add(line);
            }

            return lines.ToArray();
        }

        private static JournalLine[] ParseAll(string path)
        {
            return ReadAll(path).Select(JournalLine.Parse).ToArray();
        }

        /// <summary>(1) На шагах Place и Points общая проверка шага проходит с видом
        /// Elapsed: строка часов есть, цели жеста и копия строки экрана согласованы.</summary>
        [Fact]
        public void Coverage_Check_PassesWithElapsedOnPlaceAndPoints()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out var preGame);
                SetupAt(window, preGame, "Place");
                PreGameStepRowsCoverage.Check(window, PreGameScreen.SceneSetup, "Place", CommandKind.Elapsed);
                SetupAt(window, preGame, "Points");
                PreGameStepRowsCoverage.Check(window, PreGameScreen.SceneSetup, "Points", CommandKind.Elapsed);
            });
        }

        /// <summary>(2) Условие SceneSetupPauseOver зарегистрировано; без паузы и во время
        /// паузы ложно, после конца паузы истинно (читает часы настройки и паузу у фичи).</summary>
        [Fact]
        public void PauseOver_Registered_FalseWithoutAndDuringPause_TrueAfterEnd()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out var preGame);
                var guards = (FlowGuards)typeof(MainWindow).GetField("guards", Private)!.GetValue(window)!;
                Assert.True(guards.IsRegistered(PreGameGuards.SceneSetupPauseOver));
                var feature = FeatureOf(window);
                SetupAt(window, preGame, "Points");
                SetField(window, "sceneSetupPauseUntil", -1.0); // пауза не назначена
                SetField(window, "sceneSetupClock", 5.0);

                Assert.False(feature.SceneSetupPauseOver(), "без назначенной паузы условие ложно");

                SetField(window, "sceneSetupPauseUntil", 10.0); // пауза идёт
                Assert.False(feature.SceneSetupPauseOver(), "во время паузы условие ложно");

                SetField(window, "sceneSetupClock", 10.0); // часы дошли до конца паузы
                Assert.True(feature.SceneSetupPauseOver(), "после конца паузы условие истинно");
            });
        }

        /// <summary>(3а) Выдержка на месте истекла: preGameFlow подал Elapsed на шаге
        /// Place, окно встало на шаг-цель строки Points; строки «окно осталось» нет.</summary>
        [Fact]
        public void Elapsed_AtPlace_LeadsWindowToPoints()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out var preGame);
                var journal = AttachJournal(window);
                SetupAt(window, preGame, "Place");

                window.preGameFlow.Emit(CommandKind.Elapsed, null); // часы настройки подали событие

                Assert.Equal("Points", StageOf(window));
                Assert.Equal(PreGameScreen.SceneSetup, preGame.CurrentScreen);
                Assert.DoesNotContain(ParseAll(journal.Path), l => l.Details.Contains("окно осталось"));
                journal.Dispose();
            });
        }

        /// <summary>(3б) Пауза круга кончилась: preGameFlow подал Elapsed на шаге Points,
        /// строка ведёт на шаг места второго круга (центр); «окно осталось» нет.</summary>
        [Fact]
        public void Elapsed_AtPoints_AfterPause_LeadsWindowToSecondRoundPlace()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out var preGame);
                var journal = AttachJournal(window);
                SetupAt(window, preGame, "Points");
                SetField(window, "sceneSetupRound", 1);
                SetField(window, "sceneSetupPauseUntil", 1.0);
                SetField(window, "sceneSetupClock", 1.5);

                window.preGameFlow.Emit(CommandKind.Elapsed, null);

                Assert.Equal("Place", StageOf(window));
                Assert.Equal(2, (int)FieldOf(window, "sceneSetupRound")!); // второй круг
                Assert.Equal(-1.0, (double)FieldOf(window, "sceneSetupPauseUntil")!);
                Assert.Equal(PreGameScreen.SceneSetup, preGame.CurrentScreen);
                Assert.DoesNotContain(ParseAll(journal.Path), l => l.Details.Contains("окно осталось"));
                journal.Dispose();
            });
        }

        /// <summary>(3в) Итог простоял свой срок: preGameFlow подал Elapsed на шаге Done,
        /// окно сам перешёл в меню; строки «окно осталось» нет.</summary>
        [Fact]
        public void Elapsed_AtDone_LeadsWindowToMenu()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out var preGame);
                var journal = AttachJournal(window);
                SetupAt(window, preGame, "Done");

                window.preGameFlow.Emit(CommandKind.Elapsed, null);

                Assert.Equal(PreGameScreen.Menu, preGame.CurrentScreen);
                Assert.DoesNotContain(ParseAll(journal.Path), l => l.Details.Contains("окно осталось"));
                journal.Dispose();
            });
        }

        /// <summary>(4) Действие второй круга при непрошедшей паузе ничего не меняет:
        /// повторная проверка конца паузы (строка подаёт событие каждым тиком).</summary>
        [Fact]
        public void StartSecondRound_WhilePauseNotOver_ChangesNothing()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out var preGame);
                SetupAt(window, preGame, "Points");
                SetField(window, "sceneSetupRound", 1);
                SetField(window, "sceneSetupPauseUntil", 10.0);
                SetField(window, "sceneSetupClock", 1.0);

                FeatureOf(window).StartSecondRound();

                Assert.Equal("Points", StageOf(window));
                Assert.Equal(1, (int)FieldOf(window, "sceneSetupRound")!);
                Assert.Equal(10.0, (double)FieldOf(window, "sceneSetupPauseUntil")!);
                Assert.Equal(PreGameScreen.SceneSetup, preGame.CurrentScreen);
            });
        }
    }
}
