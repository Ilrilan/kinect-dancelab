// Startup/WindowStartup.cs — применение аргументов запуска окна (T111f8st4): тело ApplyStartup()
// из MainWindow.Startup.cs перенесено слово в слово; в окне остаётся переходник одной строкой.
// Члены окна читаются через параметр window, статические члены окна — через MainWindow.
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Scene;

namespace PlayerTrial
{
    /// <summary>
    /// Применение аргументов запуска (T111f8st4): план старта, сцена, профили, каталог записей,
    /// снимки состояний и регрессии, прямой старт записи, полный экран, снимок.
    /// </summary>
    internal static class WindowStartup
    {
        /// <summary>Пуск: эталон, видео, сенсор (--no-sensor пропускает), затем снимок --shot.</summary>
        internal static async Task Apply(MainWindow window)
        {
            // план старта (T111f8st1): путь сцены, состояние снимка до игры, прямой старт,
            // демонстрационная история; сцена пишется в тот же файл после ритуала и быстрой
            // проверки (T109s), файла нет — пустое состояние (демо-подмена в отладке)
            var plan = StartupPlan.From(window.opts, MainWindow.RepoRoot());
            window.settingsState.ScenePath = plan.ScenePath;
            var sceneAtStart = SceneStore.Load(window.settingsState.ScenePath);
            window.scene = sceneAtStart.Current;
            window.journal?.Note("event", "сцена при старте: " + (window.scene.Screen != null ? "экран есть" : "экрана нет")
                + ", версий " + (sceneAtStart.Versions.Count + 1).ToString(CultureInfo.InvariantCulture)); // сцена при старте (T110ad2)
            window.preGame.SetScene(window.scene); // таблица «Параметров сцены» строится по сцене запуска (S117, T109t1)

            var preGameState = plan.PreGameState;
            var playDirectly = plan.PlayDirectly;
            if ((window.opts.Ui == "game" || window.opts.Regress == "capture") && !playDirectly)
            {
                window.SetUiMode(UiMode.Game);
                window.ritualState.RitualDemo = window.opts.RitualDemo; // демо-ритуал без сенсора (--ritual-demo, S71, T72b)
                if (window.opts.Regress == "pregame")
                {
                    // регрессия pregame идёт по набору регрессии, как раньше (specs/player/trial-catalog.md, раздел 4)
                    window.catalog = RecordCatalog.Load(Path.Combine(MainWindow.RepoRoot(), "specs", "player", "trial-set.txt"));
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
                // рабочий файл не читается и не пишется в снимках и демо (S68, T72b)
                window.historyFeature.demoHistory = plan.DemoHistoryWanted;
                window.profiles = StartupProfiles.Load(preGameState, window.opts, window.Profiles.profilesPath, MainWindow.DuoDemoProfiles);
                window.Profiles.appliedProfileId = window.profiles.CurrentId;
                window.preGame.SetProfiles(window.profiles);
                var entry = window.catalog.FirstOrDefault(e => e.Seq == window.opts.Seq);
                window.preGame.SetRecords(window.catalog, entry?.GenreCode ?? "LO"); // открыта вкладка «Базовые» (T95, раздел 6)
                if (window.opts.Regress == "catalog")
                {
                    // регрессия каталога (T96, specs/player/trial-catalog.md, раздел 11): сразу записи
                    // стиля, вкладка «Базовые», как на входе обычного запуска после выбора стиля
                    window.preGame.Show(PreGameScreen.Records);
                }
                else if (preGameState == null)
                {
                    if (window.opts.Regress == "duo")
                    {
                        // регрессия duo (trial-duel, раздел 4, T107c): демо-вход вдвоём, сценарий ведёт шаги сам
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
                else if (StartupLoginShots.Apply(window, preGameState)) { }
                else if (await StartupRecordShots.Apply(window, preGameState, entry)) { }
                else if (StartupDuoShots.Apply(window, preGameState)) { }
                else if (StartupProfileShots.Apply(window, preGameState)) { }

                ShotBeams.Apply(window, preGameState); // демо-лучи снимков состояний и заморозки часов (T111f8st1)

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
                    // --regress capture (specs/player/trial-replay.md, S126, T111c): игра идёт по записи
                    // от начала до конца, окно пишет протокол событий и итог RESULT, затем закрывается
                    await window.RunCaptureRegression();
                    return;
                }

                // обычный запуск игры (specs/player/trial-fullscreen.md, S1): игровое оформление без состояния
                // снимка, регрессии и снимка (тур отсечён playDirectly), или --fullscreen (S3) со снимком:
                // полный экран после первого показа экранов до трека, чтобы раскладка построилась на размер экрана
                if ((preGameState == null && window.opts.Regress == null && window.opts.ShotPath == null) || window.opts.FullScreen)
                {
                    window.ApplyFullScreen(true);
                }

                await window.shotDrivers.Screen.ShotIfRequested();
                return;
            }

            if (window.opts.Ui == "game") { window.SetUiMode(UiMode.Game); } // игровое оформление, ступень Play: запись грузится сразу (S57)
            window.LoadRecord(window.opts.Seq);

            if (window.opts.GameState == "stop-pose")
            {
                // снимок позы остановки (S101, T109le): синтетический кадр подан с самого
                // старта окна — удержание идёт, пока играет носитель, и пауза с меню придёт
                // через HoldSec; снимок с --shot-after ~3.5 ловит последние секунды удержания
                window.stopPoseDemoFrame = StopPoseDemo.Pose();
            }

            if (!window.opts.NoSensor)
            {
                window.wantRunning = true;
                await window.StartAsync();
            }
            else if (window.carrierState.VideoOk)
            {
                window.SetStatus(window.mode == MainWindow.AppMode.Scene
                        ? "Сцена сенсора: сенсор не запущен, «Старт сенсора» его запускает."
                        : "Идёт проба: " + window.opts.Seq + ", без сенсора (--no-sensor). Space: пауза/плей, R: рестарт.");
            }

            // регрессионный сценарий (T23, S57): закрытие окна в конце сценария,
            // поэтому раньше --shot (одновременно их не задают)
            if (window.opts.Regress == "media")
            {
                await window.RunMediaRegression();
            }
            else if (window.opts.Regress == "ui")
            {
                await window.RunUiRegression();
            }
            else if (window.opts.Regress == "music")
            {
                await window.RunMusicRegression();
            }

            // тур ракурсов (S34): вместо --shot, окно закрывается в конце тура
            if (window.opts.Tour != null)
            {
                await window.shotDrivers.Tour.RunTourAsync();
                return;
            }

            if (window.opts.FullScreen)
            {
                window.ApplyFullScreen(true); // --fullscreen (specs/player/trial-fullscreen.md, S3): полный экран и со снимком
            }

            await window.shotDrivers.Screen.ShotIfRequested();
        }
    }
}
