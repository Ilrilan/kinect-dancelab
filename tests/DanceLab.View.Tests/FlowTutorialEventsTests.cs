// T111f4f (часть b): тесты окна — шаги обучения ведут событиями (specs/player/trial-pregame-states.md,
// «Обучение», «Механизм» п. 3-5): событие TutorialStepDone на шаге Nod ведёт на следующий
// включённый шаг плана при всех включателях и при части выключателей; Elapsed на Point ведёт
// на первый включённый из Nod, SideArm, Foot, Hold, иначе Shake; StopPoseFired на Stop ведёт
// туда же, куда «Пропустить»; в журнале нет строки «окно осталось». Окно без Show, по образцу
// FlowTutorialStepsTests и FlowSceneSetupClockTests: SetUiMode и ShowPreGame частными методами,
// поля и фича — отражением, журнал координатора подставной.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>События шагов обучения в окне (T111f4f, часть b). Коллекция без
    /// параллельности: создание MainWindow держит статические кисти окна, как в
    /// MainWindowFlowWiringTests.</summary>
    [Collection("MainWindowSerial")]
    public class FlowTutorialEventsTests : IDisposable
    {
        private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
        private readonly string root;

        public FlowTutorialEventsTests()
        {
            root = Path.Combine(Path.GetTempPath(), "flow-tutorial-events-tests-" + Guid.NewGuid().ToString("N"));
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
            MuteSpeaker(window); // наставник молчит (S6): речевой поток не держит testhost
            return window;
        }

        /// <summary>Голос обучения выключен: Speak с выключенным звуком синтезатор
        /// не создаёт, testhost выгружается без речевого потока (T111f4f, часть b).</summary>
        private static void MuteSpeaker(MainWindow window)
        {
            var tutorial = typeof(MainWindow).GetProperty("tutorial", Private)!.GetValue(window)!;
            var speaker = typeof(TutorialFeature).GetField("tutorialSpeaker", Private)!.GetValue(tutorial)!;
            speaker.GetType().GetProperty("Enabled")!.SetValue(speaker, false);
        }

        /// <summary>Шаг и план выставляются полям фичи отражением (без побочных эффектов
        /// StartTutorialStep), шаг рисует вид; обучение включено.</summary>
        private static void SetupAt(MainWindow window, PreGameChrome preGame, string step, ConfirmMethods methods)
        {
            var tutorial = typeof(MainWindow).GetProperty("tutorial", Private)!.GetValue(window)!;
            typeof(TutorialFeature).GetField("tutorialPlan", Private)!.SetValue(
                tutorial, GestureLeader.TutorialPlan(methods));
            typeof(TutorialFeature).GetField("tutorialOn", Private)!.SetValue(tutorial, true);
            var value = (TutorialStep)Enum.Parse(typeof(TutorialStep), step);
            typeof(TutorialFeature).GetField("tutorialStep", Private)!.SetValue(tutorial, value);
            preGame.Show(PreGameScreen.Tutorial);
            preGame.ShowTutorial(value, GestureLeader.PoseAt(value, 0.0), null, 0.0, 0.0, 0.0);
        }

        /// <summary>Текущий шаг фичи обучения.</summary>
        private static TutorialStep FeatureStep(MainWindow window)
        {
            var tutorial = typeof(MainWindow).GetProperty("tutorial", Private)!.GetValue(window)!;
            return (TutorialStep)typeof(TutorialFeature).GetField("tutorialStep", Private)!.GetValue(tutorial)!;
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

        /// <summary>(1) TutorialStepDone на шаге Nod ведёт на следующий включённый шаг
        /// плана: все включены — SideArm; выключена вторая рука — Foot; вторая рука и
        /// нога — Hold; вторая рука, нога и удержание — Shake.</summary>
        [Fact]
        public void TutorialStepDone_AtNod_LeadsToNextEnabledStep()
        {
            StaRunner.Run(() =>
            {
                var cases = new (ConfirmMethods Methods, TutorialStep Next)[]
                {
                    (new ConfirmMethods { Nod = true, Shake = true, SideArm = true, Foot = true, CursorHold = true }, TutorialStep.SideArm),
                    (new ConfirmMethods { Nod = true, Shake = true, SideArm = false, Foot = true, CursorHold = true }, TutorialStep.Foot),
                    (new ConfirmMethods { Nod = true, Shake = true, SideArm = false, Foot = false, CursorHold = true }, TutorialStep.Hold),
                    (new ConfirmMethods { Nod = true, Shake = true, SideArm = false, Foot = false, CursorHold = false }, TutorialStep.Shake),
                };
                var window = WindowInGame(out var preGame);
                var journal = AttachJournal(window);
                foreach (var (methods, next) in cases)
                {
                    SetupAt(window, preGame, "Nod", methods);

                    window.preGameFlow.Emit(CommandKind.TutorialStepDone, null); // шаг «да» засчитан

                    Assert.Equal(next, FeatureStep(window));
                }

                Assert.DoesNotContain(ParseAll(journal.Path), l => l.Details.Contains("окно осталось"));
                journal.Dispose();
            });
        }

        /// <summary>(2) Elapsed на Point ведёт на первый включённый из Nod, SideArm, Foot,
        /// Hold, иначе Shake: пять планов по включателям.</summary>
        [Fact]
        public void Elapsed_AtPoint_LeadsToFirstEnabledStep()
        {
            StaRunner.Run(() =>
            {
                var cases = new (ConfirmMethods Methods, TutorialStep Next)[]
                {
                    (new ConfirmMethods { Nod = true, Shake = true, SideArm = true, Foot = true, CursorHold = true }, TutorialStep.Nod),
                    (new ConfirmMethods { Nod = false, Shake = true, SideArm = true, Foot = true, CursorHold = true }, TutorialStep.SideArm),
                    (new ConfirmMethods { Nod = false, Shake = true, SideArm = false, Foot = true, CursorHold = true }, TutorialStep.Foot),
                    (new ConfirmMethods { Nod = false, Shake = true, SideArm = false, Foot = false, CursorHold = true }, TutorialStep.Hold),
                    (new ConfirmMethods { Nod = false, Shake = true, SideArm = false, Foot = false, CursorHold = false }, TutorialStep.Shake),
                };
                var window = WindowInGame(out var preGame);
                var journal = AttachJournal(window);
                foreach (var (methods, next) in cases)
                {
                    SetupAt(window, preGame, "Point", methods);

                    window.preGameFlow.Emit(CommandKind.Elapsed, null); // выдержка наведения истекла

                    Assert.Equal(next, FeatureStep(window));
                }

                Assert.DoesNotContain(ParseAll(journal.Path), l => l.Details.Contains("окно осталось"));
                journal.Dispose();
            });
        }

        /// <summary>(3) StopPoseFired на Stop ведёт туда же, куда «Пропустить» (поправка
        /// T111f4f: оба без варианта TutorialDue, по сцене и меню); строки «окно осталось» нет.</summary>
        [Fact]
        public void StopPoseFired_AtStop_LeadsSameAsSkip()
        {
            StaRunner.Run(() =>
            {
                var window = WindowInGame(out var preGame);
                var journal = AttachJournal(window);
                SetupAt(window, preGame, "Stop", ConfirmMethods.All);
                window.coordinator.Handle(new FlowCommand(CommandKind.Press, Targets.TutorialSkip, FlowSource.Gesture));
                var viaSkip = preGame.CurrentScreen;

                SetupAt(window, preGame, "Stop", ConfirmMethods.All);

                window.preGameFlow.Emit(CommandKind.StopPoseFired, null); // поза остановки сработала

                Assert.Equal(viaSkip, preGame.CurrentScreen);
                Assert.DoesNotContain(ParseAll(journal.Path), l => l.Details.Contains("окно осталось"));
                journal.Dispose();
            });
        }
    }
}
