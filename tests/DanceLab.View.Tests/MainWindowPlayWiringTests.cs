// T111f3b3: подключение окна к строкам ступени Play (specs/player/play-states.md,
// «Таблица переходов ступени Play»): после создания окна зарегистрировано каждое действие
// строк ступени Play; нажатие «Ракурсы ›» на открытом экране положений подаёт команду
// Press с целью PauseViewsScreen и источником Pointer — экран ведёт действие таблицы
// PauseViewsOpen, в журнале строка flow. Окно в тестовом хосте без Show (как в
// MainWindowFlowWiringTests, та же коллекция без параллельности); частные поля stage и
// game и свойство attemptFeature тест достаёт отражением (поверхность проверок окна —
// T111f5a); журнал в тестовом процессе окно не создаёт — тест подставляет свой.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Строки ступени Play в окне: регистрация действий, нажатие «Ракурсов ›».</summary>
    [Collection("MainWindowSerial")]
    public class MainWindowPlayWiringTests : IDisposable
    {
        private readonly string root;

        public MainWindowPlayWiringTests()
        {
            root = Path.Combine(Path.GetTempPath(), "play-wiring-tests-" + Guid.NewGuid().ToString("N"));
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

        private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;

        /// <summary>Чтение строк журнала при открытом писателе: FileShare.ReadWrite (как в MainWindowFlowWiringTests).</summary>
        private string[] FlowLines(string path)
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var reader = new StreamReader(stream, new UTF8Encoding(false));
            var lines = new List<string>();
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                lines.Add(line);
            }

            return lines.Select(JournalLine.Parse)
                .Where(l => l.Kind == "flow")
                .Select(l => l.Details)
                .ToArray();
        }

        /// <summary>Окно в тестовом хосте в игровом оформлении, ступень Play (S50, S69).</summary>
        private MainWindow CreateWindowOnPlayStage(out GameChrome game, out FlowActions actions)
        {
            var window = new MainWindow(new Options()); // без Show: как в LoginLayoutTests
            typeof(MainWindow).GetMethod("SetUiMode", Private)!.Invoke(window, new object?[] { UiMode.Game });
            typeof(MainWindow).GetField("stage", Private)!.SetValue(window, Stage.Play);
            game = (GameChrome)typeof(MainWindow).GetField("game", Private)!.GetValue(window)!;
            actions = window.actions;
            return window;
        }

        /// <summary>Журнал в координаторе: тест подставляет свой временный (окно в testhost его не создаёт).</summary>
        private SessionJournal AttachJournal(MainWindow window)
        {
            var coordinator = window.coordinator;
            var journal = SessionJournal.Start(root, string.Empty, () => 0.0)!;
            typeof(FlowCoordinator).GetField("journal", Private)!.SetValue(coordinator, journal);
            return journal;
        }

        /// <summary>(а) После создания окна зарегистрировано каждое действие строк ступени
        /// Play: обход таблицы по состояниям со ступенью Play, у каждой строки действие
        /// найдено в реестре.</summary>
        [Fact]
        public void Window_Created_AllPlayStageActionsRegistered()
        {
            StaRunner.Run(() =>
            {
                CreateWindowOnPlayStage(out _, out var actions);

                var checkedRows = 0;
                foreach (var stateRow in PlayerFlow.Table)
                {
                    if (stateRow.Key.Stage != Stage.Play)
                    {
                        continue;
                    }

                    foreach (var edges in stateRow.Value.Values)
                    {
                        foreach (var edge in edges)
                        {
                            Assert.True(actions.IsRegistered(edge.Action),
                                "не зарегистрировано: " + stateRow.Key.Name + ", " + edge.Action);
                            checkedRows++;
                        }
                    }
                }

                Assert.Equal(244, checkedRows); // прежние 121 строка + 41 вариант рестарта и старта (B2) + 66 вариантов плей/паузы, тика «Приготовиться» и позы остановки (B1, B3: клетки-выбор) + 6 вариантов выбора ракурса на экранах паузы (B5: клетки-выбор) + 1 строка показа и конца носителя (B4: строка Final | PlaybackEnded снята, «Старт» и тик в показе стали клетками выбора) + 4 строки события PauseScreensClosed (B7c: окно закрыло экраны паузы) + 5 строк Press цели Speed на шагах танца (T111f11a: WaitStartPose, Countdown, Prepare, Playing, Preview)
            });
        }

        /// <summary>(б) У открытого экрана положений (размер передан виду напрямую: окно без
        /// Show размера не получает) нажатие «Ракурсы ›» подаёт Press с целью PauseViewsScreen
        /// и источником Pointer: действие PauseViewsOpen открывает «Ракурсы эталона», в
        /// журнале строка flow перехода Play.PauseCamera → Play.PauseViews.</summary>
        [Fact]
        public void PauseCameraScreen_CornerClick_SubmitsPressPauseViewsScreenFromPointer()
        {
            StaRunner.Run(() =>
            {
                var window = CreateWindowOnPlayStage(out var game, out _);
                game.SetWindowSize(1320.0, 780.0); // окно без Show размера не передаёт (как в LayoutBandTests)
                game.OpenPauseCamera();
                ((IGameChecks)window).StagePlay(PlaySteps.PauseCamera); // экран открыли напрямую видом, а не строкой таблицы: шаг ставит проверка, экраны ракурсов живут на паузе (S103, T109le3)
                var journal = AttachJournal(window);
                var corner = game.PauseCameraCornerButton;
                if (corner == null)
                {
                    game.TurnPauseCameraPage(1); // окно уже передало девять положений: две страницы, «Ракурсы ›» на последней
                    corner = game.PauseCameraCornerButton;
                }


                Assert.NotNull(corner); // на последней странице «Ракурсы ›» стоит
                corner!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

                Assert.True(game.PauseViewsOpen, "«Ракурсы ›» открыл экран «Ракурсы эталона» действием PauseViewsOpen");
                Assert.False(game.PauseCameraOpen);
                var flow = Assert.Single(FlowLines(journal.Path));
                Assert.Equal("Play.PauseCamera → Play.PauseViews; Press [PauseViewsScreen]; Pointer", flow);
                journal.Dispose();
            });
        }
    }
}
