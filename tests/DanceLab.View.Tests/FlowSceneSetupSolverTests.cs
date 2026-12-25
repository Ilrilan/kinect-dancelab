// T111f4d (часть b2): тесты окна — решатель настройки сцены подаёт событие SceneSolved
// с исходом в TargetId, шаг экрана ведут действия строк (specs/player/trial-pregame-states.md,
// «Настройка сцены», пять строк SceneSolved): каждый из пяти исходов ведёт окно на шаг-цель
// строки (Retry, Place, Done, Points — пауза круга, AccuracyLow), в журнале нет строки
// «окно осталось»; неизвестный исход шаг не меняет; пять условий истинны только для своего
// имени исхода. Окно без Show, по образцу MainWindowFlowWiringTests.cs (SetUiMode и
// ShowPreGame частными методами, поля и вид — отражением, журнал координатора подставной).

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
    /// <summary>Исходы решателя настройки сцены в окне (T111f4d, часть b2). Коллекция без
    /// параллельности: создание MainWindow держит статические кисти окна, как в
    /// MainWindowFlowWiringTests.</summary>
    [Collection("MainWindowSerial")]
    public class FlowSceneSetupSolverTests : IDisposable
    {
        private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
        private readonly string root;

        public FlowSceneSetupSolverTests()
        {
            root = Path.Combine(Path.GetTempPath(), "flow-setup-solver-tests-" + Guid.NewGuid().ToString("N"));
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

        /// <summary>Пять исходов решателя: имя TargetId, ожидаемый шаг после строки.</summary>
        private static (string Outcome, string Step)[] Outcomes()
        {
            return new (string, string)[]
            {
                (SceneSetupFeature.SolvedRetry, "Retry"),
                (SceneSetupFeature.SolvedPlace, "Place"),
                (SceneSetupFeature.SolvedSaved, "Done"),
                (SceneSetupFeature.SolvedSecondRound, "Points"), // тот же шаг: пауза круга
                (SceneSetupFeature.SolvedAccuracyLow, "AccuracyLow"),
            };
        }

        /// <summary>(1) Каждый из пяти исходов: окно на шаге Points, preGameFlow подаёт
        /// SceneSolved с именем исхода, окно встаёт на шаг-цель строки; в журнале нет
        /// строки «окно осталось». Пауза круга остаётся на Points и назначает конец паузы.</summary>
        [Fact]
        public void SceneSolved_Outcomes_LeadWindowToRowTargetStep()
        {
            StaRunner.Run(() =>
            {
                foreach (var (outcome, step) in Outcomes())
                {
                    var window = WindowInGame(out var preGame);
                    var journal = AttachJournal(window);
                    SetupAt(window, preGame, "Points");
                    SetField(window, "sceneSetupClock", 7.0);
                    SetField(window, "sceneSetupPauseUntil", -1.0);

                    window.preGameFlow.Emit(CommandKind.SceneSolved, outcome); // решатель подал исход

                    Assert.Equal(step, StageOf(window));
                    Assert.Equal(PreGameScreen.SceneSetup, preGame.CurrentScreen);
                    if (outcome == SceneSetupFeature.SolvedSecondRound)
                    {
                        Assert.Equal(11.0, (double)FieldOf(window, "sceneSetupPauseUntil")!); // 7 + SceneSetupPauseSec
                    }

                    Assert.DoesNotContain(ParseAll(journal.Path), l => l.Details.Contains("окно осталось"));
                    journal.Dispose();
                }
            });
        }

        /// <summary>(2) Неизвестное имя исхода: ни одно условие не истинно, шаг остаётся
        /// прежним (Points), пауза круга не назначается.</summary>
        [Fact]
        public void SceneSolved_UnknownOutcome_KeepsStep()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out var preGame);
                SetupAt(window, preGame, "Points");
                SetField(window, "sceneSetupClock", 7.0);
                SetField(window, "sceneSetupPauseUntil", -1.0);

                window.preGameFlow.Emit(CommandKind.SceneSolved, "NoSuchOutcome");

                Assert.Equal("Points", StageOf(window));
                Assert.Equal(-1.0, (double)FieldOf(window, "sceneSetupPauseUntil")!);
            });
        }

        /// <summary>(3) Пять условий исходов дают истину только для своего имени TargetId
        /// события SceneSolved.</summary>
        [Fact]
        public void SceneSolvedGuards_TrueOnlyForOwnOutcome()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out var preGame);
                var guards = (FlowGuards)typeof(MainWindow).GetField("guards", Private)!.GetValue(window)!;
                Assert.True(guards.IsRegistered(PreGameGuards.SceneSolvedRetry));
                Assert.True(guards.IsRegistered(PreGameGuards.SceneSolvedPlace));
                Assert.True(guards.IsRegistered(PreGameGuards.SceneSolvedSaved));
                Assert.True(guards.IsRegistered(PreGameGuards.SceneSolvedSecondRound));
                Assert.True(guards.IsRegistered(PreGameGuards.SceneSolvedAccuracyLow));

                var names = new (string Guard, string Outcome)[]
                {
                    (PreGameGuards.SceneSolvedRetry, SceneSetupFeature.SolvedRetry),
                    (PreGameGuards.SceneSolvedPlace, SceneSetupFeature.SolvedPlace),
                    (PreGameGuards.SceneSolvedSaved, SceneSetupFeature.SolvedSaved),
                    (PreGameGuards.SceneSolvedSecondRound, SceneSetupFeature.SolvedSecondRound),
                    (PreGameGuards.SceneSolvedAccuracyLow, SceneSetupFeature.SolvedAccuracyLow),
                };
                foreach (var (guard, ownOutcome) in names)
                {
                    foreach (var (outcome, _) in Outcomes())
                    {
                        var step = new FlowStep(
                            default, new FlowCommand(CommandKind.SceneSolved, outcome, FlowSource.Program),
                            default, Targets.SceneSetupRetry, guard);
                        Assert.Equal(outcome == ownOutcome, guards.Pass(step));
                    }

                    var unknown = new FlowStep(
                        default, new FlowCommand(CommandKind.SceneSolved, "NoSuchOutcome", FlowSource.Program),
                        default, Targets.SceneSetupRetry, guard);
                    Assert.False(guards.Pass(unknown), guard);
                }
            });
        }
    }
}
