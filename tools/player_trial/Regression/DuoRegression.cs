// Regression/DuoRegression.cs — автоматическая проверка duo (RunDuoRegression).
// Механический перенос из MainWindow.cs (T111f5a1, specs/player/trial-architecture.md,
// принципы 6 и 11): класс стал partial, члены переехали слово в слово, порядок сохранён.
// Сценарий нарезан на сегменты (T111f8sr10, T111f8sr15): DuoLoginConfirmRegression
// (вопрос «Играем вдвоём?» на одиночном входе, T110z1), DuoLoginEntranceRegression (вход
// вдвоём: строки мест, счёт, «Играть вдвоём»), DuoLoginProfilesRegression (карточка записи,
// «Войти одному», профили правого места, шаги 4-10), DuoLoginHeadAnswersRegression (ответ
// головой и голосом, T110aa), DuoPlayStartRegression (попытка вдвоём: вход в игру, старт-R,
// счёт, три колонки), DuoPlayFinalRegression (итог вдвоём: плашка, масштаб, колонки, полоса,
// выход к трекам), DuoPlaySoloRegression (история хранилища и одиночная попытка),
// DuoNoVideoRegression (запись без видео, ракурсы, поза остановки), DuoGestureFloorRegression
// (выбор позы жестов, демо-кадр на полу) и DuoPlayerLossRegression (потеря и возврат игрока,
// «Сначала»); остаток ведёт журнал проверок RegressionChecks и порядок сегментов.
using System;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using DanceLab.Core.Settings;

namespace PlayerTrial
{
    internal sealed partial class MainWindow : Window
    {

        /// <summary>
        /// Регрессионный сценарий входа вдвоём (specs/player/trial-duel.md, раздел 4, T107c,
        /// T107c2, --regress duo, один запуск окна): окно стартует на демо-входе вдвоём (без
        /// сенсора) — до конца счёта у строк мест кнопок нет; после двух завершённых счётов
        /// «Играть вдвоём» входит в библиотеку с duo и двумя именами в шапке; переключатель
        /// игроков меняет playersCount; «Войти одному» входит одним; одиночный демо-вход
        /// пустых строк и duo ложного не даёт; правый без совпадения — «выберите профиль»,
        /// «Выбрать профиль» и «Новый профиль», созданный профиль закрепляется за местом;
        /// правый с предложением — «Это я» открывает «Играть вдвоём»; «Выбрать профиль» с
        /// «Назад» возвращает на вход вдвоём с сохранёнными строками, выбор «Гость» закрепляет
        /// его за правым местом; рамка сцены входа вдвоём целиком внутри колонки сцены.
        /// Попытка вдвоём: счётчики с нуля, стороны по местам, оценки через 6 секунд
        /// различаются не меньше чем на 3 п.п.; игровой экран на три части (T107e): ширины
        /// колонок DuoLayout равны и в сумме дают ширину области, над зонами имена и
        /// различающиеся проценты; итог двумя колонками; история двух профилей; в одиночной
        /// попытке боковых зон нет; на записи без видео (gLO_sFM_cAll_d14_mLO1_ch09) обе зоны
        /// на месте, в центре призрак эталона.
        /// Хранилище профилей сценария — во временном каталоге. Каждый шаг пишет в лог
        /// data/preview/trial-regress-duo.log; вердикт — в последней строке RESULT и статусе.
        /// </summary>
        internal async Task RunDuoRegression() // internal: WindowStartup (T111f8st4)
        {
            var inv = CultureInfo.InvariantCulture;
            var log = new RegressionLog(RepoPath("data/preview/trial-regress-duo.log"), TimeSpan.FromMinutes(10), () => Environment.Exit(0));
            var checks = new RegressionChecks(log, journal);
            var failures = checks.Failures;
            void Say(string line) => checks.Say(line);
            void Assert(bool ok, string name, string detail) => checks.Assert(ok, name, detail);

            ApplyTuning(TuningSettings.Default); // страховка от грязного демо-файла настроек: прогон начинается с умолчания (T110ae4)

            Say("regress duo: старт (seq=" + opts.Seq + ", no-sensor=" + opts.NoSensor + ", players="
                + opts.Players.ToString(inv) + ")");

            // хранилище для сценария — во временном каталоге (T107c2): входы сценария пишут
            // SaveProfiles, рабочий файл профилей и data/preview не трогаются
            Profiles.profilesPath = Path.Combine(Path.GetTempPath(), "player_trial_regress_duo", "profiles.json");
            Directory.CreateDirectory(Path.GetDirectoryName(Profiles.profilesPath)!);
            if (File.Exists(Profiles.profilesPath))
            {
                File.Delete(Profiles.profilesPath);
            }

            profiles = DemoProfiles.Build(withDemo: false, demoCurrent: false);
            Profiles.appliedProfileId = profiles.CurrentId;
            preGame.SetProfiles(profiles);
            try
            {
                var step = 1.0 / 30.0;

                var duoConfirm = new DuoLoginConfirmRegression(this, checks, inv);
                await duoConfirm.Run();

                var duoEntrance = new DuoLoginEntranceRegression(this, checks, inv);
                await duoEntrance.Run(step);

                var duoPlaces = new DuoLoginProfilesRegression(this, checks, inv);
                duoPlaces.Run(step);

                var duoHeadAnswers = new DuoLoginHeadAnswersRegression(this, checks, inv);
                duoHeadAnswers.Run(step);

                var duoPlayStart = new DuoPlayStartRegression(this, checks, inv);
                await duoPlayStart.Run();

                var duoPlayFinal = new DuoPlayFinalRegression(this, checks, inv);
                await duoPlayFinal.Run();

                var duoPlaySolo = new DuoPlaySoloRegression(this, checks, inv);
                await duoPlaySolo.Run();

                var duoNoVideo = new DuoNoVideoRegression(this, checks, inv);
                await duoNoVideo.Run();

                var duoGestureFloor = new DuoGestureFloorRegression(checks, inv);
                duoGestureFloor.Run();

                var duoPlayerLoss = new DuoPlayerLossRegression(this, checks, inv);
                await duoPlayerLoss.Run();
            }
            catch (Exception ex)
            {
                Say("ASSERT сценарий упал: FAIL (" + ex.GetType().Name + ": " + ex.Message + ")");
                failures.Add("исключение: " + ex.GetType().Name + ": " + ex.Message);
            }

            // проверка «переходы без расхождений» (T111f2b3): с журналом — в нём нет строки
            // flow, в подробностях которой есть «окно осталось» (детектор ошибки таблицы,
            // правило «Временная линза» спеки trial-architecture); без журнала нечего проверять
            if (opts.Journal)
            {
                var flowLines = ReadJournalLines(journal == null ? string.Empty : journal.Path);
                var flowTotal = 0;
                var flowMismatch = 0;
                foreach (var raw in flowLines)
                {
                    var parsed = JournalLine.Parse(raw);
                    if (parsed.Kind != "flow")
                    {
                        continue;
                    }

                    flowTotal++;
                    if (parsed.Details.Contains("окно осталось"))
                    {
                        flowMismatch++;
                    }
                }

                Assert(flowMismatch == 0, "переходы без расхождений",
                    "строк flow=" + flowTotal.ToString(inv) + ", с «окно осталось»=" + flowMismatch.ToString(inv));
            }

            ApplyTuning(TuningSettings.Default); // демо-файл настроек возвращён к умолчанию (T110ae4)
            log.Dispose();
            Say("RESULT: " + (failures.Count == 0 ? "PASS" : "FAIL: " + string.Join("; ", failures)));
            SetStatus(failures.Count == 0
                ? "Регресс duo: PASS."
                : "Регресс duo: FAIL — " + failures[0]);
            Close();
        }
    }
}
