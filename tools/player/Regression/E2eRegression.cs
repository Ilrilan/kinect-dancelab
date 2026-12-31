// Regression/E2eRegression.cs — корень набора e2e (--regress e2e, T112z-b1,
// specs/player/arch-critic-t109-change.md, секция T112z): один запуск окна без сенсора,
// часть «до игры» — от входа (демо-ритуал соло или вдвоём по --players) до каждого экрана
// PreGameScreen, кроме Stub, только жестами и голосом; часть «игра» добавит задача T112z-b2
// отдельным файлом. Итог набора — «e2e до игры: шагов N, отказов K»; лог
// data/preview/trial-regress-e2e.log. Ввод: DriveGestures и FeedFixture, клавиши и
// внутренние нажатия запрещены (бриф T112z-b1, пункт 2).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using DanceLab.Core.Profiles;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;

namespace DanceLab.Player
{
    internal sealed partial class MainWindow : Window
    {
        /// <summary>Регрессионный сценарий e2e (T112z-b1): вход и часть «до игры»
        /// жестами и голосом в одном запуске окна; окно закрывается, вердикт в логе и статусе.</summary>
        internal async Task RunE2eRegression()
        {
            var inv = CultureInfo.InvariantCulture;
            var log = new RegressionLog(RepoPath("data/preview/trial-regress-e2e.log"), TimeSpan.FromMinutes(10), () => Environment.Exit(0));
            var checks = new RegressionChecks(log, journal);
            var failures = checks.Failures;
            void Say(string line) => checks.Say(line);

            ApplyTuning(TuningSettings.Default); // страховка от грязного демо-файла настроек (как в прогоне ui, T110ae4)
            scene = SceneSettings.Empty; // сцена без экрана: после входа сразу меню (как в прогоне pregame, T109li)
            preGame.SetScene(scene);
            SaveScene();

            // хранилище профиля сценария временное (S71, T72b): рабочий файл профилей не читается и не пишется
            Profiles.profilesPath = Path.Combine(Path.GetTempPath(), "player_e2e_regress", "profiles.json");
            Directory.CreateDirectory(Path.GetDirectoryName(Profiles.profilesPath)!);
            if (File.Exists(Profiles.profilesPath))
            {
                File.Delete(Profiles.profilesPath);
            }

            profiles = DemoProfiles.Build(withDemo: true, demoCurrent: false);
            Profiles.appliedProfileId = profiles.CurrentId;
            preGame.SetProfiles(profiles);

            Say("regress e2e: старт (seq=" + opts.Seq + ", no-sensor=" + opts.NoSensor
                + ", players=" + opts.Players.ToString(inv) + ")");
            var walk = new E2eWalk(this, checks, inv);
            try
            {
                var entered = opts.Players == 2
                    ? new E2ePreGameDuoLogin(this, walk, inv).Run()
                    : new E2ePreGameLogin(this, walk, inv).Run();
                if (entered)
                {
                    var styles = new E2ePreGameStyles(this, walk, inv);
                    if (!await styles.Run())
                    {
                        Say("e2e: стиль и записи остановлены");
                    }

                    var profiles = new E2ePreGameProfiles(this, walk, inv);
                    if (!await profiles.Run())
                    {
                        Say("e2e: профили остановлены");
                    }

                    var sceneSegment = new E2ePreGameScene(this, walk, inv);
                    if (!await sceneSegment.Run())
                    {
                        Say("e2e: настройки и сцена остановлены");
                    }

                    var card = new E2ePreGameCard(this, walk, inv);
                    if (!await card.Run())
                    {
                        Say("e2e: карточка и показ остановлены");
                    }
                }
                else
                {
                    Say("e2e: вход не выполнен, часть до игры остановлена");
                }
            }
            catch (Exception ex)
            {
                Say("ASSERT сценарий упал: FAIL (" + ex.GetType().Name + ": " + ex.Message + ")");
                failures.Add("исключение: " + ex.GetType().Name + ": " + ex.Message);
            }

            Say("e2e до игры: шагов " + walk.Steps.ToString(inv) + ", отказов " + walk.Fails.ToString(inv));

            // проверка «переходы без расхождений» (T111f2b3): в журнале нет строки flow
            // с «окно осталось» (образец UiRegression.cs:247-269)
            if (opts.Journal)
            {
                var flowMismatch = 0;
                var flowTotal = 0;
                foreach (var raw in ReadJournalLines(journal == null ? string.Empty : journal.Path))
                {
                    var parsed = JournalLine.Parse(raw);
                    if (parsed.Kind == "flow")
                    {
                        flowTotal++;
                        if (parsed.Details.Contains("окно осталось"))
                        {
                            flowMismatch++;
                        }
                    }
                }

                checks.Assert(flowMismatch == 0, "переходы без расхождений",
                    "строк flow=" + flowTotal.ToString(inv) + ", с «окно осталось»=" + flowMismatch.ToString(inv));
            }

            ApplyTuning(TuningSettings.Default);
            failures.AddRange(checks.Failures);
            checks.Failures.Clear();
            log.Dispose();
            Say("RESULT: " + (failures.Count == 0 ? "PASS" : "FAIL: " + string.Join("; ", failures)));
            SetStatus(failures.Count == 0
                ? "Регресс e2e: PASS."
                : "Регресс e2e: FAIL — " + failures[0]);
            Close();
        }
    }
}
