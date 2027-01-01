// Startup/WindowStartupGame.cs — игровая ветвь применения настроек старта (T111f7f): вынесена
// из WindowStartup.Apply слово в слово. Каталог записей, выбор первого экрана, снимки состояний,
// затем регрессии, сенсор, полный экран и снимок; состояние снимка до игры читается из плана
// (plan.PreGameState).
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>
    /// Игровая ветвь старта (T111f7f): каталог записей и экран старта, снимки состояний,
    /// регрессии, сенсор, полный экран и снимок.
    /// </summary>
    internal static class WindowStartupGame
    {
        /// <summary>Игровая ветвь: оформление и демо-ритуал, затем каталог с экраном старта и проверки.</summary>
        internal static async Task RunAsync(MainWindow window, StartupPlan plan)
        {
            window.SetUiMode(UiMode.Game);
            window.ritualState.RitualDemo = window.opts.RitualDemo; // демо-ритуал без сенсора (--ritual-demo, S71, T72b)
            await LoadCatalogAndOpenStartScreenAsync(window, plan);
            await RunChecksAsync(window, plan);
        }

        /// <summary>Каталог записей и открытие первого экрана: регрессии, вход, библиотека, снимки состояний.</summary>
        internal static async Task LoadCatalogAndOpenStartScreenAsync(MainWindow window, StartupPlan plan)
        {
            if (window.opts.Regress == "pregame")
            {
                // регрессия pregame идёт по набору регрессии, как раньше (specs/player/catalog.md, раздел 4)
                window.catalog = RecordCatalog.Load(Path.Combine(MainWindow.RepoRoot(), "specs", "player", "set.txt"));
                RecordCatalog.EnsureStats(window.catalog);
            }
            else
            {
                // обычный запуск игры и снимки состояний: каталог для игры, показатели из готовой
                // таблицы; записи без строки таблицы досчитываются при старте (S1, S6, раздел 4)
                window.catalog = RecordCatalog.LoadGame(Path.Combine(MainWindow.RepoRoot(), "specs", "player"));
                RecordCatalog.EnsureStats(window.catalog, MainWindow.RepoRoot(),
                    StatsTable.Load(Path.Combine(MainWindow.RepoRoot(), "data", "derived", "trial", "stats.tsv")));
            }
            // демо-хранилище или рабочий файл и демо-история — по плану старта (T111f8st1):
            // рабочий файл не читается и не пишется в снимках и демо (S68, T72b); состояние
            // профилей и демо-история пишутся операциями владельцев (T112s-c5)
            window.historyFeature.LoadAtStart(plan.DemoHistoryWanted);
            window.Profiles.LoadAtStart(StartupProfiles.Load(plan.PreGameState, window.opts, window.Profiles.profilesPath, LoginFeature.DuoDemoProfiles));
            window.preGame.SetProfiles(window.profiles);
            var entry = window.catalog.FirstOrDefault(e => e.Seq == window.opts.Seq);
            window.preGame.SetRecords(window.catalog, entry?.GenreCode ?? "LO"); // открыта вкладка «Базовые» (T95, раздел 6)
            if (window.opts.Regress == "catalog")
            {
                // регрессия каталога (T96, specs/player/catalog.md, раздел 11): сразу записи
                // стиля, вкладка «Базовые», как на входе обычного запуска после выбора стиля
                window.preGame.Show(PreGameScreen.Records);
            }
            else if (plan.PreGameState == null)
            {
                if (window.opts.Regress == "duo")
                {
                    // регрессия duo (duel, раздел 4, T107c): демо-вход вдвоём, сценарий ведёт шаги сам
                    window.ritualState.RitualDemo = true;
                    window.duoLoginDemo = true;
                    window.ShowLogin();
                }
                else if (window.opts.Players == 2)
                {
                    // демо вдвоём без сенсора (--players 2, S12, T107c): duo включён, игроки
                    // «Аня» и «Гость», вход пропускается — сразу библиотека
                    window.StartDuoDemo();
                }
                else
                {
                    // обычный старт в игре (S58, T72b): вход первым экраном, библиотека после входа
                    window.ShowLogin();
                }
            }
            else if (StartupLoginShots.Apply(window, plan.PreGameState)) { }
            else if (await StartupRecordShots.Apply(window, plan.PreGameState, entry)) { }
            else if (StartupDuoShots.Apply(window, plan.PreGameState)) { }
            else if (StartupProfileShots.Apply(window, plan.PreGameState)) { }
        }

        /// <summary>Проверки игровой ветви: демо-лучи, регрессии pregame, catalog, duo, capture, сенсор, полный экран, снимок.</summary>
        internal static async Task RunChecksAsync(MainWindow window, StartupPlan plan)
        {
            ShotBeams.Apply(window, plan.PreGameState); // демо-лучи снимков состояний и заморозки часов (T111f8st1)

            if (window.opts.Regress == "pregame")
            {
                await window.RunPreGameRegression();
                return;
            }

            if (window.opts.Regress == "catalog")
            {
                await window.RunCatalogRegression();
                return;
            }

            if (window.opts.Regress == "duo")
            {
                await window.RunDuoRegression();
                return;
            }

            if (!window.opts.NoSensor)
            {
                window.wantRunning = true;
                await window.StartAsync();
            }

            if (window.opts.Regress == "capture")
            {
                // --regress capture (specs/player/replay.md, S126, T111c): игра идёт по записи
                // от начала до конца, окно пишет протокол событий и итог RESULT, затем закрывается
                await window.RunCaptureRegression();
                return;
            }

            // обычный запуск игры (specs/player/fullscreen.md, S1): игровое оформление без состояния
            // снимка, регрессии и снимка (тур отсечён playDirectly), или --fullscreen (S3) со снимком:
            // полный экран после первого показа экранов до трека, чтобы раскладка построилась на размер экрана
            if ((plan.PreGameState == null && window.opts.Regress == null && window.opts.ShotPath == null) || window.opts.FullScreen)
            {
                window.ApplyFullScreen(true);
            }

            await window.shotDrivers.Screen.ShotIfRequested();
            return;
        }
    }
}
