// Regression/CatalogRegression.cs — автоматическая проверка каталога (RunCatalogRegression).
// Механический перенос из MainWindow.cs (T111f5a1, specs/player/architecture.md,
// принципы 6 и 11): класс стал partial, члены переехали слово в слово, порядок сохранён.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.View;
using DanceLab.Voice;
using DuoSlotButtons = DanceLab.Player.PreGameChrome.DuoSlotButtons;

namespace DanceLab.Player
{
    internal sealed partial class MainWindow : Window
    {

        internal async Task RunCatalogRegression() // internal: WindowStartup (T111f8st4)
        {
            var inv = CultureInfo.InvariantCulture;
            var log = new RegressionLog(RepoPath("data/preview/trial-regress-catalog.log"), TimeSpan.FromMinutes(10), () => Environment.Exit(0));
            // журнальный стержень прогона — общий RegressionChecks (К16-cat1): журнал сеанса пуст,
            // прежнее тело Assert каталога совпадает с телом RegressionChecks.Assert, кроме строки
            // journal?.Reason(«регрессия»), которая при пустом журнале ничего не делает (сверка скриптом)
            var checks = new RegressionChecks(log, journal: null);
            var failures = checks.Failures;
            var ui = new CatalogUi(this);
            void Say(string line) => checks.Say(line);
            Say("regress catalog: старт (seq=" + opts.Seq + ", no-sensor=" + opts.NoSensor + ")");

            try
            {
                // первая половина сценария «просмотр каталога» — Regression/CatalogBrowseRegression.cs (К16-cat1):
                // тела перенесены слово в слово, порядок шагов не меняется
                var browse = new CatalogBrowseRegression(this, checks, ui, inv);
                await browse.Run();
                // вторая половина — Regression/CatalogRingCardsRegression.cs и CatalogRunsRegression.cs (К16-cat2):
                // кольцо ракурсов, шаги 9-13 и запуски полных танцев (шаги 14-17); читатели таблицы
                // показателей — Regression/CatalogStatsTable.cs, путь таблицы уходит параметром
                var statsPath = RepoPath("data/derived/trial/stats.tsv");
                var ringCards = new CatalogRingCardsRegression(this, checks, ui, browse.SourceBefore8, browse.MusicFileBefore8, statsPath, inv);
                await ringCards.Run();
                var runs = new CatalogRunsRegression(this, checks, ui, inv);
                await runs.Run();
            }
            catch (Exception ex)
            {
                Say("ASSERT сценарий упал: FAIL (" + ex.GetType().Name + ": " + ex.Message + ")");
                failures.Add("исключение: " + ex.GetType().Name + ": " + ex.Message);
            }

            log.Dispose();
            Say("RESULT: " + (failures.Count == 0 ? "PASS" : "FAIL: " + string.Join("; ", failures)));
            SetStatus(failures.Count == 0
                ? "Регресс catalog: PASS."
                : "Регресс catalog: FAIL — " + failures[0]);
            Close();
        }
    }
}
