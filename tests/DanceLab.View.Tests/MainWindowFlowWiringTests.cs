// T111f2b2: проверка подключения окна (specs/player/trial-architecture.md, «Проверки»):
// окно собирает общий вход команд — после создания окна все действия таблицы для видов
// Confirm и Cancel зарегистрированы в реестре; условие AccuracyLowNodAllowed строки
// Confirm шага «Точность низка» настройки сцены различает голос и ранний кивок (S130,
// T111f4d); настоящая строка Cancel на «Стилях» ведёт в меню; после перехода в журнале
// появляется строка flow. Окно в тестовом хосте без Show —
// как в LoginLayoutTests; в игровое оформление переводится тем же путём, каким это
// делают регрессии (SetUiMode + ShowPreGame). Поверхность проверок окна ещё не собрана
// (T111f5a), поэтому частные методы, поле preGame и журнал координатора тест достаёт
// отражением; в тестовом процессе окно журнал не создаёт (имя процесса testhost).

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Voice;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Коллекция без параллельности: создание MainWindow держит статические
    /// незамороженные кисти окна (thread affinity), параллельные с STA-потоками создания
    /// окна и работы с ним дают гонку стилей WPF — проверка окна идёт вне параллельной фазы.</summary>
    [CollectionDefinition("MainWindowSerial", DisableParallelization = true)]
    public class MainWindowSerialCollection
    {
    }

    /// <summary>Подключение окна: регистрация действий, мост «зовёт прежний код»,
    /// настоящая строка Cancel, строка flow в журнале.</summary>
    [Collection("MainWindowSerial")]
    public class MainWindowFlowWiringTests : IDisposable
    {
        private readonly string root;

        public MainWindowFlowWiringTests()
        {
            root = Path.Combine(Path.GetTempPath(), "flow-wiring-tests-" + Guid.NewGuid().ToString("N"));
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

        /// <summary>Вызов частного метода окна (SetUiMode, ShowPreGame): поверхность проверок
        /// окна собирается в T111f5a, до тех пор тест зовёт тем же путём, каким его зовут
        /// регрессии и старт.</summary>
        private static void CallPrivate(MainWindow window, string name, params object[] args)
        {
            typeof(MainWindow).GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic)!
                .Invoke(window, args);
        }

        /// <summary>Окно в тестовом хосте, в игровом оформлении и на ступени PreGame (S50, S69).</summary>
        private MainWindow CreateWindowInGame(out PreGameChrome preGame, out FlowCoordinator coordinator, out FlowActions actions)
        {
            var window = new MainWindow(new Options()); // без Show: как в LoginLayoutTests
            CallPrivate(window, "SetUiMode", UiMode.Game); // игровое оформление тем же путём, каким его ставят регрессии
            CallPrivate(window, "ShowPreGame", true); // ступень PreGame (S69)
            preGame = (PreGameChrome)typeof(MainWindow).GetField("preGame", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(window)!;
            coordinator = window.coordinator;
            actions = window.actions;
            return window;
        }

        /// <summary>Журнал в координаторе: окно в тестовом процессе журнал не создаёт
        /// (имя процесса testhost), тест подставляет свой временный журнал.</summary>
        private SessionJournal AttachJournal(FlowCoordinator coordinator)
        {
            var journal = SessionJournal.Start(root, string.Empty, () => 0.0)!;
            typeof(FlowCoordinator).GetField("journal", BindingFlags.Instance | BindingFlags.NonPublic)!
                .SetValue(coordinator, journal);
            return journal;
        }

        /// <summary>(а) После создания окна все действия таблицы для видов Confirm и Cancel
        /// зарегистрированы: у каждой строки этих видов действие найдено в реестре.</summary>
        [Fact]
        public void Window_Created_AllConfirmAndCancelActionsRegistered()
        {
            StaRunner.Run(() =>
            {
                CreateWindowInGame(out _, out _, out var actions);

                foreach (var stateRow in PlayerFlow.Table)
                {
                    foreach (var kind in new[] { CommandKind.Confirm, CommandKind.Cancel })
                    {
                        if (stateRow.Value.TryGetValue(new FlowKey(kind, null), out var edges))
                        {
                            foreach (var edge in edges)
                            {
                                Assert.True(actions.IsRegistered(edge.Action),
                                    "не зарегистрировано: " + stateRow.Key.Name + ", " + kind + ", " + edge.Action);
                            }
                        }
                    }
                }
            });
        }

        /// <summary>(а2, B2+B1+B5) После создания окна в игре для каждой строки таблицы с непустым
        /// Guard условие зарегистрировано в реестре условий окна — все двенадцать имён этапа B
        /// (поле guards — тем же отражением, каким CreateWindowInGame достаёт coordinator), и для
        /// видов Restart, Start, Retry, CountdownTick, StartPoseHeld, Press, Resume, Cancel,
        /// StopPoseFired, PageNext, PagePrev, PauseScreensClosed каждое действие строки зарегистрировано в actions;
        /// действия по эффекту B5 PauseAndOpenPauseCamera и PauseCameraClose зарегистрированы.</summary>
        [Fact]
        public void Window_Created_AllGuardsAndRestartFamilyActionsRegistered()
        {
            StaRunner.Run(() =>
            {
                var window = CreateWindowInGame(out _, out _, out var actions);
                var guards = (FlowGuards)typeof(MainWindow)
                    .GetField("guards", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(window)!;
                var kinds = new[]
                {
                    CommandKind.Restart,
                    CommandKind.Start,
                    CommandKind.Retry,
                    CommandKind.CountdownTick,
                    CommandKind.StartPoseHeld,
                    CommandKind.Press,
                    CommandKind.Resume,
                    CommandKind.Cancel,
                    CommandKind.StopPoseFired,
                    CommandKind.PageNext, // листание экрана положений (B5: строки таблицы)
                    CommandKind.PagePrev,
                    CommandKind.PauseScreensClosed, // окно закрыло экраны паузы само (B7c)
                };
                Assert.True(actions.IsRegistered("PauseAndOpenPauseCamera"), "не зарегистрировано: PauseAndOpenPauseCamera (B5)");
                Assert.True(actions.IsRegistered("PauseCameraClose"), "не зарегистрировано: PauseCameraClose (B5)");
                foreach (var name in new[]
                {
                    PlayGuards.GateWanted,
                    PlayGuards.CountdownRunning,
                    PlayGuards.CountdownNotLastTick,
                    PlayGuards.CarrierOpen,
                    PlayGuards.CarrierClosed,
                    PlayGuards.CarrierAtEnd,
                    PlayGuards.MusicEnded,
                    PlayGuards.CarrierMoving,
                    PlayGuards.Rollback,
                    PlayGuards.GameUi,
                    PlayGuards.CameraScreensOnPlay,
                    PlayGuards.AngleAvailable,
                })
                {
                    Assert.True(guards.IsRegistered(name), "условие не зарегистрировано: " + name);
                }

                foreach (var stateRow in PlayerFlow.Table)
                {
                    foreach (var pair in stateRow.Value)
                    {
                        foreach (var edge in pair.Value)
                        {
                            if (edge.Guard != null)
                            {
                                Assert.True(guards.IsRegistered(edge.Guard),
                                    "условие не зарегистрировано: " + stateRow.Key.Name + ", " + edge.Guard);
                            }

                            if (kinds.Contains(pair.Key.Kind))
                            {
                                Assert.True(actions.IsRegistered(edge.Action),
                                    "действие не зарегистрировано: " + stateRow.Key.Name + ", " + pair.Key.Kind + ", " + edge.Action);
                            }
                        }
                    }
                }
            });
        }

        /// <summary>(б, T111f4d, часть a) Строка с условием настройки сцены: ранний кивок
        /// на шаге «Точность низка» (первые полторы секунды) даёт строку отказа, окно
        /// остаётся на шаге; после задержки кивок ведёт на готовность; голосовое «да»
        /// задержки не имеет (S130, T110af3b). Отличие от прежнего поведения: раньше
        /// ранний кивок проходил молча (specs/player/trial-pregame-states.md,
        /// «Отличия от поведения»). Прежний факт о мосте LegacyHeadYes на входе снят
        /// вместе с мостом настройки: различие голоса и раннего кивка живёт в условии.</summary>
        [Fact]
        public void AccuracyLowNodAllowed_GestureWithinDelayDenied_VoiceConfirms()
        {
            StaRunner.Run(() =>
            {
                var window = CreateWindowInGame(out var preGame, out var coordinator, out _);
                preGame.Show(PreGameScreen.SceneSetup);
                var type = typeof(MainWindow);
                const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
                type.GetField("sceneSetupActive", Private)!.SetValue(window, true);
                var stageField = type.GetField("sceneSetupStage", Private)!;
                stageField.SetValue(window, Enum.Parse(stageField.FieldType, "AccuracyLow"));
                type.GetField("sceneSetupClock", Private)!.SetValue(window, 0.0);
                type.GetField("sceneSetupAccuracyLowOpenedAt", Private)!.SetValue(window, 0.0);
                var journal = AttachJournal(coordinator);

                coordinator.Handle(new FlowCommand(CommandKind.Confirm, null, FlowSource.Gesture));
                Assert.Equal("AccuracyLow", type.GetField("sceneSetupStage", Private)!.GetValue(window)!.ToString());
                var lines = ParseAll(journal.Path);
                Assert.Contains(
                    "отказано: AccuracyLowNodAllowed",
                    lines[lines.Length - 1].Details); // новая строка отказа в журнале (T111f4d)

                type.GetField("sceneSetupClock", Private)!.SetValue(window, 2.0); // задержка истекла
                coordinator.Handle(new FlowCommand(CommandKind.Confirm, null, FlowSource.Gesture));
                Assert.Equal("Ready", type.GetField("sceneSetupStage", Private)!.GetValue(window)!.ToString());

                stageField.SetValue(window, Enum.Parse(stageField.FieldType, "AccuracyLow")); // шаг открыт заново
                type.GetField("sceneSetupClock", Private)!.SetValue(window, 0.0);
                type.GetField("sceneSetupAccuracyLowOpenedAt", Private)!.SetValue(window, 0.0);
                coordinator.Handle(new FlowCommand(CommandKind.Confirm, null, FlowSource.Voice));
                Assert.Equal("Ready", type.GetField("sceneSetupStage", Private)!.GetValue(window)!.ToString());
                journal.Dispose();
            });
        }

        /// <summary>(в) Настоящая строка: на «Стилях» Cancel с источником Gesture ведёт в меню.</summary>
        [Fact]
        public void CancelRow_OnStyles_GestureLeadsToMenu()
        {
            StaRunner.Run(() =>
            {
                CreateWindowInGame(out var preGame, out var coordinator, out _);
                preGame.Show(PreGameScreen.Styles);

                coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture));

                Assert.Equal(PreGameScreen.Menu, preGame.CurrentScreen);
            });
        }

        /// <summary>(г) Строка flow появляется в журнале после перехода: точный текст строки
        /// от координатора окна (PreGame.Styles → PreGame.Menu; Cancel; Gesture).</summary>
        [Fact]
        public void CancelRow_WritesFlowLineToJournal()
        {
            StaRunner.Run(() =>
            {
                var window = CreateWindowInGame(out var preGame, out var coordinator, out _);
                preGame.Show(PreGameScreen.Styles);
                var journal = AttachJournal(coordinator);

                coordinator.Handle(new FlowCommand(CommandKind.Cancel, null, FlowSource.Gesture));

                Assert.Equal(PreGameScreen.Menu, preGame.CurrentScreen);
                var flow = Assert.Single(ParseAll(journal.Path).Where(l => l.Kind == "flow"));
                Assert.Equal("PreGame.Styles → PreGame.Menu; Cancel; Gesture", flow.Details);
                journal.Dispose();
            });
        }

        /// <summary>Кнопка «‹ Назад» шапки — поле backButton вида (единственная кнопка с
        /// объявленной командой; командой объявляет вид, нажатие ведёт PointerInput окна).</summary>
        private static Button BackButtonOf(PreGameChrome preGame)
        {
            return (Button)typeof(PreGameChrome).GetField("backButton", BindingFlags.Instance | BindingFlags.NonPublic)!
                .GetValue(preGame)!;
        }

        /// <summary>(д) T111f2c2: на «Стилях» нажатие мышью (RaiseEvent Click, путь мыши через
        /// PointerInput окна) кнопки «назад» шапки ведёт в меню, в журнале строка flow с Back
        /// и источником Pointer.</summary>
        [Fact]
        public void HeaderBackButton_OnStyles_Click_LeadsToMenu_FlowLineWithPointer()
        {
            StaRunner.Run(() =>
            {
                var window = CreateWindowInGame(out var preGame, out var coordinator, out _);
                preGame.Show(PreGameScreen.Styles);
                var journal = AttachJournal(coordinator);
                var backButton = BackButtonOf(preGame);

                backButton.RaiseEvent(new System.Windows.RoutedEventArgs(Button.ClickEvent));

                Assert.Equal(PreGameScreen.Menu, preGame.CurrentScreen);
                var flow = Assert.Single(ParseAll(journal.Path).Where(l => l.Kind == "flow"));
                Assert.Equal("PreGame.Styles → PreGame.Menu; Back; Pointer", flow.Details);
                journal.Dispose();
            });
        }

        /// <summary>(е) T111f2c2: на «Записях» нажатие кнопки «назад» шапки ведёт на «Стили».</summary>
        [Fact]
        public void HeaderBackButton_OnRecords_Click_LeadsToStyles()
        {
            StaRunner.Run(() =>
            {
                var window = CreateWindowInGame(out var preGame, out _, out _);
                preGame.Show(PreGameScreen.Records);
                var backButton = BackButtonOf(preGame);

                backButton.RaiseEvent(new System.Windows.RoutedEventArgs(Button.ClickEvent));

                Assert.Equal(PreGameScreen.Styles, preGame.CurrentScreen);
            });
        }

        /// <summary>(ё) T111f2c2: жестовый путь — прямой вызов обработчика источника
        /// GestureInput для Activated с элементом кнопки (журнал «activate» пишет окно, команду
        /// подаёт источник): на «Настройках» кивок на кнопке шапки ведёт в меню.</summary>
        [Fact]
        public void GestureInputActivated_OnSettings_LeadsToMenu()
        {
            StaRunner.Run(() =>
            {
                var window = CreateWindowInGame(out var preGame, out _, out _);
                preGame.Show(PreGameScreen.Settings);
                var backButton = BackButtonOf(preGame);

                window.gestureInput.Activated(backButton);

                Assert.Equal(PreGameScreen.Menu, preGame.CurrentScreen);
            });
        }

        /// <summary>(ж) T111f2c2: на «Ракурсе» кнопка ведёт туда же, куда ведёт
        /// preGame.GoBack() — сверка с прямым вызовом на таком же состоянии (T111f4c: строка
        /// Back шага Camera.Main ведёт на карточку записи действием Camera.RowBack, вид
        /// зовёт тот же CameraRowBack).</summary>
        [Fact]
        public void HeaderBackButton_OnCamera_LeadsWhereGoBackLeads()
        {
            StaRunner.Run(() =>
            {
                var window = CreateWindowInGame(out var preGame, out _, out _);
                var backButton = BackButtonOf(preGame);

                preGame.Show(PreGameScreen.Camera);
                backButton.RaiseEvent(new System.Windows.RoutedEventArgs(Button.ClickEvent));
                var afterClick = preGame.CurrentScreen;

                preGame.Show(PreGameScreen.Camera);
                preGame.GoBack();

                Assert.Equal(preGame.CurrentScreen, afterClick);
            });
        }

        /// <summary>(з) T111f2b3: голосовое «да» на входе с вопросом «Играем вдвоём?» —
        /// прямой вызов OnVoiceCommand (тем же, каким зовут регрессии) исполняет действие
        /// «да» (вход в режим вдвоём), в журнале строка flow с источником Voice.</summary>
        [Fact]
        public void VoiceYes_OnLoginWithHeadAnswer_InvokesYesAction_FlowLineWithVoice()
        {
            StaRunner.Run(() =>
            {
                var window = CreateWindowInGame(out var preGame, out var coordinator, out _);
                preGame.Show(PreGameScreen.Login);
                preGame.SetDuoConfirmOffer(true); // вопрос «Играем вдвоём?»: HeadAnswer = (Confirm, Decline)
                Assert.True(preGame.HasHeadAnswer, "вопрос входа поставил ответ головой");
                var journal = AttachJournal(coordinator);

                CallPrivate(window, "OnVoiceCommand",
                    new VoiceCommand("да", 1.0, 0.0, VoiceAction.Yes, null, null));

                Assert.True(preGame.LoginDuoMode, "голосовое «да» зовёт действие «да» вопроса");
                var flow = Assert.Single(ParseAll(journal.Path).Where(l => l.Kind == "flow"));
                Assert.Contains("Voice", flow.Details);
                journal.Dispose();
            });
        }
    }
}
