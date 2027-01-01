
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;
using DanceLab.Voice;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class MainWindowFlowWiringTests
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
            var window = new MainWindow(new Options { Profiles = ViewTestPaths.TempProfilesPath() }); // без Show: как в LoginLayoutTests; профили во временной папке (T112z-th)
            CallPrivate(window, "SetUiMode", UiMode.Game); // игровое оформление тем же путём, каким его ставят регрессии
            CallPrivate(window, "ShowPreGame", true); // ступень PreGame (S69)
            preGame = (PreGameChrome)typeof(MainWindow).GetField("preGame", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(window)!;
            coordinator = window.coordinator;
            actions = window.actions;
            return window;
        }

        /// <summary>T112z-th-b: окно из общего помощника держит путь профилей во временной
        /// папке, а не в data репозитория; DefaultPath прогона переставлен каркасом на
        /// временный корень данных (DANCELAB_DATA_ROOT). Тело в потоке STA, как у остальных
        /// тестов с окном (S141).</summary>
        [Fact]
        public void CreateWindowInGame_PointsProfilesToTempDirectory()
        {
            StaRunner.Run(() =>
            {
                var window = CreateWindowInGame(out _, out _, out _);

                Assert.StartsWith(Path.GetTempPath(), window.Profiles.profilesPath);
                Assert.DoesNotContain(Path.Combine(MainWindow.RepoRoot(), "data"), window.Profiles.profilesPath);
                Assert.StartsWith(ViewTestPaths.DataRoot, ProfileStore.DefaultPath);
            });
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
    }
}
