// MainWindow.Startup.cs — запуск: аргументы и ApplyStartup, тики окна (OnTick, TickCore), сторож и диагностика рестарта.
// Механический перенос из MainWindow.cs (T111f5a1, specs/player/trial-architecture.md,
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
using DuoSlotButtons = PlayerTrial.PreGameChrome.DuoSlotButtons;

namespace PlayerTrial
{
    internal sealed partial class MainWindow : Window
    {

        /// <summary>Пуск: эталон, видео, сенсор (--no-sensor пропускает), затем снимок --shot.</summary>
        private async Task ApplyStartup()
        {
            // сцена комнаты (specs/player/trial-scene.md, S110, окно T109u): загружается при старте;
            // в регрессиях и на снимках файл демо-сцены data/preview/scene-demo.json, настоящий
            // data/scene/scene.json не читается; файла нет — пустое состояние (демо-подмена в отладке).
            // Путь запоминается: после ритуала и быстрой проверки сцена пишется в тот же файл (T109s)
            scenePath = opts.Regress != null || opts.GameState != null
                ? Path.Combine(RepoRoot(), "data", "preview", "scene-demo.json")
                : Path.Combine(RepoRoot(), "data", "scene", "scene.json");
            var sceneAtStart = SceneStore.Load(scenePath);
            scene = sceneAtStart.Current;
            journal?.Note("event", "сцена при старте: " + (scene.Screen != null ? "экран есть" : "экрана нет")
                + ", версий " + (sceneAtStart.Versions.Count + 1).ToString(CultureInfo.InvariantCulture)); // сцена при старте (T110ad2)
            preGame.SetScene(scene); // таблица «Параметров сцены» строится по сцене запуска (S117, T109t1)

            // экраны до трека (specs/player/trial-pre-game.md, S66, S69, T70, T71, T72a): в игре без аргументов
            // снимков, регрессий (кроме pregame, catalog и duo) и туров окно стартует на ступени PreGame без записи;
            // перечень состояний снимков до игры — единый с Program.cs: Options.PreGameShotStates (T110y3g)
            var preGameState = opts.GameState != null
                && Array.IndexOf(Options.PreGameShotStates, opts.GameState) >= 0
                ? opts.GameState
                : null;
            var playDirectly = opts.Tour != null
                || (opts.Regress != null && opts.Regress != "pregame" && opts.Regress != "catalog" && opts.Regress != "duo"
                    && opts.Regress != "capture") // регрессия capture (T111c) идёт полным путём игры: ритуал, узнавание, настройка сцены
                || (opts.GameState != null && preGameState == null);
            if ((opts.Ui == "game" || opts.Regress == "capture") && !playDirectly)
            {
                SetUiMode(UiMode.Game);
                ritualDemo = opts.RitualDemo; // демо-ритуал без сенсора (--ritual-demo, S71, T72b)
                if (opts.Regress == "pregame")
                {
                    // регрессия pregame идёт по набору регрессии, как раньше (specs/player/trial-catalog.md, раздел 4)
                    catalog = RecordCatalog.Load(Path.Combine(RepoRoot(), "specs", "player", "trial-set.txt"));
                    RecordCatalog.EnsureStats(catalog);
                }
                else
                {
                    // обычный запуск игры и снимки состояний: каталог для игры, показатели из готовой
                    // таблицы; записи без строки таблицы досчитываются при старте (S1, S6, раздел 4)
                    catalog = RecordCatalog.LoadGame(Path.Combine(RepoRoot(), "specs", "player"));
                    RecordCatalog.EnsureStats(catalog, RepoRoot(),
                        StatsTable.Load(Path.Combine(RepoRoot(), "data", "derived", "trial", "stats.tsv")));
                }
                // состояния снимков и демо берут демо-хранилище в памяти (S68): рабочий файл не читается и не пишется;
                // для login, login-count, login-new и login-timeout-new профиля «Демо» нет, для login-known, login-timeout и login-remeasure есть, но не текущий (S68, T72b);
                // без состояния — рабочий файл, как раньше; --players 2 и регрессия duo — демо-хранилище
                // (trial-duel, S12, T107c): в нём есть «Аня» и «Гость», игроки демонстрации вдвоём
                // демонстрационная история снимков (trial-history, раздел 7, T103d2a): вместо файла
                // истории — DemoHistory.Build(); в снимках модель советов не запускается (T103d2b)
                demoHistory = preGameState == "history" || preGameState == "history-page2" || preGameState == "next-up"
                    || preGameState == "game-duo" || preGameState == "game-duo-lost"
                    || preGameState == "two-views-duo"
                    || preGameState == "preview-offer" || preGameState == "preview-done"; // снимки показа: демо-история, файлы не читаются (T109o2)
                profiles = preGameState == null
                    ? opts.Regress == "duo" || opts.Players == 2
                        ? DemoProfiles.Build(withDemo: false, demoCurrent: false)
                        : ProfileStore.Load(profilesPath)
                    : preGameState == "login" || preGameState == "login-count" || preGameState == "login-new"
                        || preGameState == "login-timeout-new" || preGameState == "login-duo"
                        || preGameState == "login-duo-confirm" // вопрос «Играем вдвоём?»: на входе ещё никто не вошёл (T110z1)
                        || preGameState == "login-duo-result" || preGameState == "game-duo"
                        || preGameState == "game-duo-lost" || preGameState == "two-views-duo"
                        ? DemoProfiles.Build(withDemo: false, demoCurrent: false)
                        : preGameState == "login-known" || preGameState == "login-timeout" || preGameState == "ritual-timeout"
                        || preGameState == "login-remeasure" || preGameState == "login-suggest"
                            ? DemoProfiles.Build(withDemo: true, demoCurrent: false)
                            : preGameState == "record-duo"
                                ? DuoDemoProfiles()
                                : DemoProfiles.Build(withDemo: true, demoCurrent: true);
                appliedProfileId = profiles.CurrentId;
                preGame.SetProfiles(profiles);
                var entry = catalog.FirstOrDefault(e => e.Seq == opts.Seq);
                preGame.SetRecords(catalog, entry?.GenreCode ?? "LO"); // открыта вкладка «Базовые» (T95, раздел 6)
                if (opts.Regress == "catalog")
                {
                    // регрессия каталога (T96, specs/player/trial-catalog.md, раздел 11): сразу записи
                    // стиля, вкладка «Базовые», как на входе обычного запуска после выбора стиля
                    preGame.Show(PreGameScreen.Records);
                }
                else if (preGameState == null)
                {
                    if (opts.Regress == "duo")
                    {
                        // регрессия duo (trial-duel, раздел 4, T107c): демо-вход вдвоём, сценарий ведёт шаги сам
                        ritualDemo = true;
                        duoLoginDemo = true;
                        ShowLogin();
                    }
                    else if (opts.Players == 2)
                    {
                        // демо вдвоём без сенсора (--players 2, S12, T107c): duo включён, игроки
                        // «Аня» и «Гость», вход пропускается — сразу библиотека
                        StartDuoDemo();
                    }
                    else
                    {
                        // обычный старт в игре (S58, T72b): вход первым экраном, библиотека после входа
                        ShowLogin();
                    }
                }
                else if (preGameState == "login")
                {
                    // экран входа, ждём человека (S58, S63, T72a): ритуал ведёт UpdateRitual по тикам окна
                    ShowLogin();
                }
                else if (preGameState == "login-count" || preGameState == "login-known" || preGameState == "login-new"
                    || preGameState == "login-timeout" || preGameState == "login-timeout-new"
                    || preGameState == "ritual-timeout" || preGameState == "login-remeasure")
                {
                    // снимки ритуала (S71): демо-человек, прогон шагом 1/30 с без задержек, потом часы стоят;
                    // в состояниях таймаута демо-человек стоит неподвижно (S63); ritual-timeout — тот же
                    // таймаут по новой логике входа (trial-scene S111, T109s): подсказка и без «Повторить»
                    ritualDemo = true; // до ShowLogin: плашки «Сенсор не подключён» нет
                    ritualDemoStand = preGameState == "login-timeout" || preGameState == "login-timeout-new"
                        || preGameState == "ritual-timeout";
                    if (preGameState == "login-remeasure")
                    {
                        // «Перезаписать мерки» на профиле «Демо» (S67): вход в режиме перезаписи
                        remeasureProfileId = profiles.Profiles.First(p => p.Name == "Демо").Id;
                    }

                    ShowLogin();
                    var step = 1.0 / 30.0;
                    // границы от констант ритуала (T110v): таймаут-состояния — до TimeoutSec,
                    // остальные — до конца расписания с задержкой и устаканиванием (приветствие
                    // и авто-вход позже границы); середину счёта ловит прерывание по Progress01,
                    // таймаут — прерывание по фазе
                    var limit = ritualDemoStand
                        ? RitualTimeoutLimitSec
                        : ritualLeader.DurationSec + RitualDemo.LagSec + RitualTracker.SettleSec;
                    for (var spent = 0.0; spent < limit; spent += step)
                    {
                        StepRitual(step);
                        if ((preGameState == "login-count" || preGameState == "login-remeasure")
                            && lastRitualState.Phase == RitualPhase.ArmsOut && lastRitualState.Progress01 >= 0.5)
                        {
                            break; // снимок на середине счёта 1 (S71)
                        }

                        if (ritualDemoStand && lastRitualState.Phase == RitualPhase.TimedOut)
                        {
                            break; // снимок после таймаута (S63)
                        }
                    }

                    ritualFrozen = true;
                }
                else if (preGameState == "scene-check")
                {
                    // снимок быстрой проверки сцены (trial-scene S119, T109s): проверка открыта,
                    // подсвечена первая точка; демо-луч наводится ниже, после ShowPreGame
                    StartSceneCheck();
                }
                else if (preGameState == "scene-check-empty")
                {
                    // снимок предложения без экрана сцены (S114, T110b): «Экран телевизора ещё
                    // не настроен», кнопки «Настроить сцену» и «Позже», ответ головой
                    scene = SceneSettings.Empty;
                    preGame.SetScene(scene);
                    preGame.Show(PreGameScreen.SceneCheck);
                    preGame.SetSceneCheckNoScreen(true);
                }
                else if (preGameState == "login-suggest")
                {
                    // вход после ритуала с вопросом «Это вы, Имя?» (S121, T110b): демо-ритуал до
                    // Done, совпадение уровня предложения — сходство между SuggestAt и KnownAt,
                    // как у демо-входа вдвоём (T107c); заморозка до приветственного входа
                    ritualDemo = true;
                    ShowLogin();
                    for (var spent = 0.0; spent < RitualDemoLimitSec; spent += 1.0 / 30.0)
                    {
                        StepRitual(1.0 / 30.0);
                        if (lastRitualState.Phase == RitualPhase.Done)
                        {
                            break; // вопрос показывается сразу после ритуала, до двух секунд приветствия
                        }
                    }

                    ritualFrozen = true;
                    var suggested = profiles.Profiles.FirstOrDefault(p => p.Name == "Демо");
                    if (suggested != null)
                    {
                        ritualMatch = new ProfileMatch(suggested, (ProfileMatcher.KnownAt + ProfileMatcher.SuggestAt) / 2.0);
                        preGame.SetRitual(lastRitualState, ritualMatch, string.Empty);
                    }
                }
                else if (preGameState == "record" && entry != null)
                {
                    OpenRecord(entry.Seq); // карточка записи вместе с рядом исполнений связки (T95, раздел 9)
                }
                else if (preGameState == "record-card" && entry != null)
                {
                    OpenRecord(entry.Seq); // карточка записи двумя рядами целей (S145, T109lc)
                }
                else if (preGameState == "camera-view" && entry != null)
                {
                    OpenRecord(entry.Seq); // экран «Ракурс», основной ряд с «Ракурсы ›» (S146, T109lc)
                    preGame.Show(PreGameScreen.Camera);
                }
                else if (preGameState == "camera-view-page2" && entry != null)
                {
                    // снимок второй страницы «Ракурса» (S146, T110y2): положения 6-9 и «Ракурсы ›»
                    OpenRecord(entry.Seq);
                    preGame.Show(PreGameScreen.Camera);
                    preGame.TurnPage(1); // листание у края зовёт тот же TurnPage (S149, T110y2)
                }
                else if (preGameState == "record-card-duo" && entry != null)
                {
                    // снимок карточки записи парного запуска с рядом целей (S145, T110y2):
                    // «Один», «Вдвоём» и исполнения; связка с несколькими исполнениями, если есть
                    StartDuoDemo();
                    var combo = catalog.FirstOrDefault(e => !e.Full && TakesOf(e).Count > 1) ?? entry;
                    OpenRecord(combo.Seq);
                }
                else if (preGameState == "camera-view-second" && entry != null)
                {
                    // экран «Ракурс» в ряду второго ракурса (S146, T109zc2): положения второго
                    // вида и «Основной ›»; число ракурсов и второй ракурс — из хранилища
                    OpenRecord(entry.Seq);
                    preGame.SetViewsState(viewCount, secondViewCamera);
                    preGame.OpenSecondRow();
                    preGame.Show(PreGameScreen.Camera);
                }
                else if (preGameState == "views" && entry != null)
                {
                    OpenRecord(entry.Seq); // экран «Ракурсы эталона» поверх открытой карточки (S146, T109zc2)
                    preGame.Show(PreGameScreen.Views);
                }
                else if (preGameState == "preview-offer" && entry != null)
                {
                    OpenRecord(entry.Seq); // карточка под предложением: «‹ Записи» ведёт на неё (S106, T109o2)
                    preGame.Show(PreGameScreen.PreviewOffer);
                }
                else if (preGameState == "preview-done" && entry != null)
                {
                    OpenRecord(entry.Seq); // карточка под экраном «Показ закончен» (S106, T109o2)
                    preGame.Show(PreGameScreen.PreviewDone);
                }
                else if (preGameState == "record-duo" && entry != null)
                {
                    // снимок карточки записи вдвоём (trial-duel, S12, T107c): duo включён, игроки
                    // «Аня» и «Гость», на карточке виден переключатель игроков
                    StartDuoDemo();
                    OpenRecord(entry.Seq);
                }
                else if ((preGameState == "game-duo" || preGameState == "game-duo-lost" || preGameState == "two-views-duo") && entry != null)
                {
                    // снимок игрового экрана вдвоём (trial-duel, S12, T107e): duo включён, игроки
                    // «Аня» и «Гость»; попытка стартует теми же шагами, что шаг 11 регрессии duo —
                    // карточка записи, LoadRecord, ShowPreGame(false), клавиша R; снимок делает
                    // ShotIfRequested через --shot-after. two-views-duo (S131, T109zb): то же с
                    // панелью второго вида в средней колонке — число ракурсов задаётся до загрузки
                    // записи, чтобы источник второго вида выбрался в LoadRecord
                    if (preGameState == "two-views-duo")
                    {
                        SetViewCount(2);
                    }

                    StartDuoDemo();
                    OpenRecord(entry.Seq);
                    LoadRecord(entry.Seq);
                    ShowPreGame(false);
                    var mediaReady = await WaitFor(() => mediaOk, TimeSpan.FromSeconds(15));
                    SendKey(Key.R);
                    if (preGameState == "game-duo-lost")
                    {
                        // вариант с подсказкой (trial-duel, S8, раздел 5, T107f): через секунду игры
                        // правое демонстрационное тело убирается; снимок через --shot-after 4 —
                        // к нему место правого пустует дольше трёх секунд, подсказка «игрока не
                        // видно» видна, процент правого замирает
                        await Task.Delay(1000);
                        SetDuoDemoRightBody(null);
                    }
                }
                else if (preGameState == "login-duo")
                {
                    // снимок входа вдвоём (trial-duel, S12, T107c): два демо-человека, прогон шагом
                    // 1/30 с без задержек до середины счёта 1, потом часы стоят
                    ritualDemo = true;
                    duoLoginDemo = true;
                    ShowLogin();
                    var step = 1.0 / 30.0;
                    for (var spent = 0.0; spent < ritualLeader.DurationSec + RitualDemo.LagSec + RitualTracker.SettleSec; spent += step)
                    {
                        StepRitualDuo(step);
                        if (duoRitualState[0].Phase == RitualPhase.ArmsOut && duoRitualState[0].Progress01 >= 0.5)
                        {
                            break; // снимок на середине счёта 1 (S71); граница от констант (T110v)
                        }
                    }

                    ritualFrozen = true;
                }
                else if (preGameState == "login-duo-confirm")
                {
                    // снимок вопроса «Играем вдвоём?» (trial-duel-change, T110z1, S16): демо
                    // ритуала с двумя демо-людьми зацепкой LoginDemoPeople, экран входа, тик
                    // входа напрямую (UpdateLoginMode + StepRitual, как у состояний ритуала S71)
                    // без общего UpdateRitual — вопрос показан, счёт одного не идёт, часы стоят
                    ritualDemo = true;
                    LoginDemoPeople = 2;
                    ShowLogin();
                    UpdateLoginMode(0.0);
                    StepRitual(1.0 / 30.0);
                    ritualFrozen = true;
                }
                else if (preGameState == "login-duo-result")
                {
                    // снимок результата входа вдвоём (trial-duel, раздел 5, T107c2): демо-прогон
                    // до конца счёта в варианте «правый без совпадения» — слева «Аня», справа
                    // «выберите профиль» с кнопками, потом часы стоят
                    ritualDemo = true;
                    duoLoginDemo = true;
                    duoDemoMatchKind = DuoDemoMatchKind.RightNoMatch;
                    ShowLogin();
                    var step = 1.0 / 30.0;
                    for (var spent = 0.0; spent < RitualDemoLimitSec; spent += step)
                    {
                        StepRitualDuo(step);
                        if (duoRitualFinished[0] && duoRitualFinished[1])
                        {
                            break; // оба закончили счёт; граница от констант (T110v)
                        }
                    }

                    ritualFrozen = true;
                }
                else if (preGameState == "tutorial-point" || preGameState == "tutorial-nod"
                    || preGameState == "tutorial-sidearm" || preGameState == "tutorial-foot"
                    || preGameState == "tutorial-hold"
                    || preGameState == "tutorial-shake" || preGameState == "tutorial-stop")
                {
                    preGame.Show(PreGameScreen.Tutorial);
                }
                else if (preGameState == "measures")
                {
                    // снимок «Мерки» (T110y3g): таблица мерок демо-профиля; демо-хранилище,
                    // рабочий файл профилей не читается (S68, как у снимков «Истории»)
                    preGame.Show(PreGameScreen.Measures);
                }
                else if (preGameState == "profile" || preGameState == "history"
                    || preGameState == "history-page2" || preGameState == "next-up")
                {
                    preGame.Show(preGameState == "profile" ? PreGameScreen.Profile
                        : preGameState == "history" || preGameState == "history-page2" ? PreGameScreen.History
                        : PreGameScreen.NextUp); // экраны профилей по S147 (T109ld)
                    EnsureHistory(); // история читается при первом показе экрана профиля (trial-history, раздел 6)
                    if (preGameState == "history-page2")
                    {
                        preGame.TurnPage(1); // вторая страница «Истории» (S147; T110y3a): демо-история 22 попыток
                    }
                }
                else if (preGameState == "profiles" || preGameState == "profile-edit"
                    || preGameState == "profile-colours" || preGameState == "profile-delete")
                {
                    // экраны профилей по S147 (S57, T109ld): «Кто играет», «Изменить» текущего,
                    // «Цвет» и «Удалить»; история не нужна, список демо-хранилища
                    if (preGameState == "profiles")
                    {
                        preGame.Show(PreGameScreen.Profiles);
                    }
                    else
                    {
                        preGame.Show(PreGameScreen.Profile); // выбран текущий профиль (S67, T72a)
                        if (preGameState == "profile-edit")
                        {
                            preGame.OpenProfileEdit();
                        }
                        else if (preGameState == "profile-colours")
                        {
                            preGame.OpenProfileEdit();
                            preGame.OpenProfileColours();
                        }
                        else
                        {
                            preGame.OpenProfileDelete();
                        }
                    }
                }
                else
                {
                    // состояния снимков на сетке экранов (T109lb): «library*» переведены на записи
                    // стиля, «main-menu» и «styles» — свои экраны, «gesture-point» наводит на
                    // «Локинг» на экране стиля, прочие («voice-heard») — записи стиля
                    switch (preGameState)
                    {
                        case "library-advanced":
                            preGame.SetClass(true); // снимок: открыта вкладка «Продвинутые» (T95, раздел 11)
                            preGame.Show(PreGameScreen.Records);
                            break;
                        case "library-full":
                        case "library-full-last":
                            // снимок: открыта вкладка «Полные» (T98, раздел 12), у last — последняя страница
                            preGame.SetClass(false, true);
                            if (preGameState == "library-full-last")
                            {
                                preGame.ShowLastPage();
                            }

                            preGame.Show(PreGameScreen.Records);
                            break;
                        case "main-menu":
                            preGame.Show(PreGameScreen.Menu);
                            break;
                        case "settings":
                            // снимок экрана настроек (specs/player/trial-settings.md, S7, T110ae3):
                            // значение из демо-файла настройки или умолчание
                            preGame.Show(PreGameScreen.Settings);
                            break;
                        case "settings-methods":
                            // снимок страницы «Способы подтверждения» (S156, S157, T157):
                            // экран открывается программно; на вторую страницу переводит
                            // ApplyGameStateForShot (Shots/GameShots.cs), перед снимком
                            preGame.Show(PreGameScreen.Settings);
                            break;
                        case "scene-params":
                            // снимок параметров сцены (trial-scene S119, T109t1): у файла демо-сцены
                            // экрана может не быть — для снимка подставляется известная сцена
                            if (scene.Screen == null)
                            {
                                scene = DemoSceneParams();
                            }

                            preGame.SetScene(scene);
                            preGame.Show(PreGameScreen.SceneParams);
                            break;
                        case "scene-params-empty":
                            // снимок параметров сцены без сцены (trial-scene S119, T109t1):
                            // пустое состояние хранилища, «Сцена не настроена»
                            scene = SceneSettings.Empty;
                            preGame.SetScene(scene);
                            preGame.Show(PreGameScreen.SceneParams);
                            break;
                        case "scene-setup":
                            // снимок полной настройки (trial-scene S119, T110s2): шаг показов,
                            // подсвечена первая точка; демо-луч наводится ниже, после ShowPreGame
                            StartSceneSetup();
                            GoSceneSetupNext();
                            GoSceneSetupReady();
                            break;
                        case "scene-setup-place":
                            // снимок шага места (S128, T110af3b): шаг Place первого круга, место
                            // лево; центр — положение демо-человека в стойке, поэтому смещение
                            // нулевое и подсказка показывает всю дистанцию «Осталось 40 см»;
                            // часы настройки стоят (gesturesFrozen ниже) — выдержка не тикает
                            StartSceneSetup();
                            GoSceneSetupNext();
                            GoSceneSetupReady();
                            var placeStance = GestureDemo.Stance();
                            var placeLeftShoulder = placeStance.Find("ShoulderLeft");
                            var placeRightShoulder = placeStance.Find("ShoulderRight");
                            if (placeLeftShoulder != null && placeRightShoulder != null)
                            {
                                sceneSetupCenterX = (placeLeftShoulder.X + placeRightShoulder.X) / 2.0;
                                sceneSetupCenterZ = (placeLeftShoulder.Z + placeRightShoulder.Z) / 2.0;
                            }

                            BeginSceneSetupPlace(SceneSetupPlace.Left);
                            UpdateSceneSetupPlaceHint(0.0); // смещение нулевое: подсказка «Осталось 40 см» без живого сенсора
                            break;
                        case "scene-setup-low":
                            // снимок шага «Точность низка» (T110y3b): четыре прохода со смещением,
                            // как в регрессии pregame (чередование ±0,20 ширины экрана демо-сцены),
                            // доведённые до этого шага — проходы крутятся ниже, после ShowPreGame;
                            // сцены в файле может не быть — подставляется известная демо-сцена,
                            // как у «Параметров сцены»
                            if (scene.Screen == null)
                            {
                                scene = DemoSceneParams();
                                preGame.SetScene(scene);
                            }

                            StartSceneSetup();
                            GoSceneSetupNext();
                            GoSceneSetupReady();
                            break;
                        case "scene-setup-done":
                            // снимок шага итога (S126, T110ac): полная настройка открыта и стоит
                            // на шаге Done с итогом «Сцена настроена»; часы настройки стоят
                            // (gesturesFrozen ниже) — автоуход в меню не срабатывает
                            StartSceneSetup();
                            GoSceneSetupNext();
                            GoSceneSetupReady();
                            ShowSceneSetupDone("Сцена настроена", "Среднее смещение 2.4 см");
                            break;
                        case "scene-3d":
                            // снимок 3D сцены (trial-scene S119, T109t2): телевизор, сенсоры, пол
                            // и игрок; у файла демо-сцены экрана может не быть — подставляется
                            // известная сцена, как у «Параметров сцены»
                            if (scene.Screen == null)
                            {
                                scene = DemoSceneParams();
                            }

                            preGame.SetScene(scene);
                            preGame.Show(PreGameScreen.Scene3d);
                            break;
                        case "records-page2":
                            // вторая страница «Записей» (S144; T110y3a): ряд карточек листается у края
                            preGame.Show(PreGameScreen.Records);
                            preGame.TurnPage(1);
                            break;
                        case "styles":
                            preGame.Show(PreGameScreen.Styles);
                            break;
                        case "gesture-point":
                            preGame.Show(PreGameScreen.Styles);
                            // «Локинг» седьмой в GenreOrder — на второй странице «Стиля»
                            // (пять стилей на странице, редакция 3, T110y1): листаем тем же
                            // вызовом, что и регрессия (TurnStylesPage(1)), иначе
                            // ApplyGestureShot кнопку не находит и снимок остаётся без
                            // курсора и ореолов
                            preGame.TurnStylesPage(1);
                            break;
                        case "styles-page4":
                            // последняя страница «Стиля» (S143, T110y1): четыре кнопки полосы
                            preGame.Show(PreGameScreen.Styles);
                            preGame.TurnStylesPage(3);
                            break;
                        case "styles-edge":
                            // первая страница «Стиля» с индикатором листания (S149, T110y1):
                            // «›» с заполнением 0,5 ставит окно напрямую; рука за правым краем ниже
                            preGame.Show(PreGameScreen.Styles);
                            break;
                        default:
                            preGame.Show(PreGameScreen.Records);
                            break;
                    }
                }

                // game-duo и game-duo-lost уже в игре: попытка стартовала по R (T107e); карточку
                // записи поверх игры не показываем — game-duo-lost тоже игровой экран (T107f2)
                ShowPreGame(preGameState != "game-duo" && preGameState != "game-duo-lost"
                    && preGameState != "two-views-duo");
                if (preGameState == "gesture-point")
                {
                    // снимок жеста (S83, редакция 2): демо-человек ведёт руку на кнопку, потом часы жестов стоят
                    shotDrivers.PreGame.ApplyGestureShot("Локинг");
                }

                if (preGameState == "styles-edge")
                {
                    // снимок листания у края (S149, T110y1): рука демо-человека за правым краем
                    // на высоте полосы (0,856 H); индикатор «›» с заполнением 0,5 окно ставит напрямую
                    shell.UpdateLayout();
                    DriveGestures(GesturePointAt(1.06 * shell.ActualWidth, 0.856 * shell.ActualHeight), 9);
                    preGame.SetPageIndicator(true, false, 0.5, 0.0);
                    gesturesFrozen = true;
                }

                if (preGameState == "scene-check")
                {
                    // снимок быстрой проверки сцены (trial-scene S119, T109s): демо-луч на подсвеченной
                    // точке макета (макет на колонках 1-4, T109t4), потом часы жестов и проверки стоят
                    shell.UpdateLayout();
                    var checkMock = preGame.SceneCheckViewRect();
                    var (su, sv) = SceneCheckPoints[0];
                    var aimX = checkMock.IsEmpty ? su * shell.ActualWidth : checkMock.Left + (su * checkMock.Width);
                    var aimY = checkMock.IsEmpty
                        ? (1.0 - sv) * shell.ActualHeight
                        : checkMock.Top + ((1.0 - sv) * checkMock.Height);
                    DriveGestures(GesturePointAt(aimX, aimY), 9);
                    gesturesFrozen = true;
                }

                if (preGameState == "scene-setup")
                {
                    // снимок полной настройки (trial-scene S119, T110s2): рука демо-человека
                    // направлена на подсвеченную первую точку (центр игрового поля — та же
                    // система координат, что у курсора жеста), потом часы жестов стоят
                    shell.UpdateLayout();
                    var (setupU, setupV) = SceneSetupTargets[0];
                    DriveGestures(GesturePointAt(
                        setupU * shell.ActualWidth, (1.0 - setupV) * shell.ActualHeight), 9);
                    gesturesFrozen = true;
                }

                if (preGameState == "scene-setup-place")
                {
                    // снимок шага места (S128, T110af3b): часы настройки стоят — выдержка зоны
                    // не тикает, подсказка остаётся, как её поставил BeginSceneSetupPlace
                    gesturesFrozen = true;
                }

                if (preGameState == "scene-setup-low")
                {
                    // снимок «Точность низка» (T110y3b): четыре прохода со смещением по
                    // демо-лучам — после ShowPreGame, размеры площади известны; часы жестов
                    // стоят — кадр стабилен
                    DriveSceneSetupLowShot();
                    gesturesFrozen = true;
                }

                if (preGameState == "scene-setup-done")
                {
                    // снимок шага итога (S126, T110ac): часы жестов стоят — StepSceneSetup
                    // не тикает и автоуход в меню через SceneSetupDoneSec не срабатывает
                    gesturesFrozen = true;
                }

                if (preGameState == "voice-heard")
                {
                    // снимок индикатора голоса (specs/player/trial-voice-menu.md, S88, T82): фраза услышана, уровень 0.4
                    voiceFrozen = true;
                    preGame.SetVoice(VoiceStatus.Listening, 0.4, "услышал: старт");
                }

                if (preGameState == "tutorial-point" || preGameState == "tutorial-nod"
                    || preGameState == "tutorial-sidearm" || preGameState == "tutorial-foot"
                    || preGameState == "tutorial-hold"
                    || preGameState == "tutorial-shake" || preGameState == "tutorial-stop")
                {
                    // снимки обучения (S83, T78; T109ze; S157, T157 — шаги новых способов):
                    // экран уже показан; наставник на 0.3 секунде показа, часы потом стоят
                    shotDrivers.PreGame.ApplyTutorialShot(preGameState);
                }

                if (opts.Regress == "pregame")
                {
                    await RunPreGameRegression();
                    return;
                }

                if (opts.Regress == "catalog")
                {
                    await RunCatalogRegression();
                    return;
                }

                if (opts.Regress == "duo")
                {
                    await RunDuoRegression();
                    return;
                }

                if (!opts.NoSensor)
                {
                    wantRunning = true;
                    await StartAsync();
                }

                if (opts.Regress == "capture")
                {
                    // --regress capture (specs/player/trial-replay.md, S126, T111c): игра идёт по записи
                    // от начала до конца, окно пишет протокол событий и итог RESULT, затем закрывается
                    await RunCaptureRegression();
                    return;
                }

                // обычный запуск игры (specs/player/trial-fullscreen.md, S1): игровое оформление без состояния
                // снимка, регрессии и снимка (тур отсечён playDirectly), или --fullscreen (S3) со снимком:
                // полный экран после первого показа экранов до трека, чтобы раскладка построилась на размер экрана
                if ((preGameState == null && opts.Regress == null && opts.ShotPath == null) || opts.FullScreen)
                {
                    ApplyFullScreen(true);
                }

                await shotDrivers.Screen.ShotIfRequested();
                return;
            }

            if (opts.Ui == "game") { SetUiMode(UiMode.Game); } // игровое оформление, ступень Play: запись грузится сразу (S57)
            LoadRecord(opts.Seq);

            if (opts.GameState == "stop-pose")
            {
                // снимок позы остановки (S101, T109le): синтетический кадр подан с самого
                // старта окна — удержание идёт, пока играет носитель, и пауза с меню придёт
                // через HoldSec; снимок с --shot-after ~3.5 ловит последние секунды удержания
                stopPoseDemoFrame = StopPoseDemo.Pose();
            }

            if (!opts.NoSensor)
            {
                wantRunning = true;
                await StartAsync();
            }
            else if (videoOk)
            {
                SetStatus(mode == AppMode.Scene
                        ? "Сцена сенсора: сенсор не запущен, «Старт сенсора» его запускает."
                        : "Идёт проба: " + opts.Seq + ", без сенсора (--no-sensor). Space: пауза/плей, R: рестарт.");
            }

            // регрессионный сценарий (T23, S57): закрытие окна в конце сценария,
            // поэтому раньше --shot (одновременно их не задают)
            if (opts.Regress == "media")
            {
                await RunMediaRegression();
            }
            else if (opts.Regress == "ui")
            {
                await RunUiRegression();
            }
            else if (opts.Regress == "music")
            {
                await RunMusicRegression();
            }

            // тур ракурсов (S34): вместо --shot, окно закрывается в конце тура
            if (opts.Tour != null)
            {
                await shotDrivers.Tour.RunTourAsync();
                return;
            }

            if (opts.FullScreen)
            {
                ApplyFullScreen(true); // --fullscreen (specs/player/trial-fullscreen.md, S3): полный экран и со снимком
            }

            await shotDrivers.Screen.ShotIfRequested();
        }


        internal void OnTick() // internal: Regression/PreGameLoginRegression (К16-d)
        {
            journal?.BeginTick(); // начало тика окна (T110ad2): наблюдение состояний, сброс причины
            try
            {
                TickCore();
            }
            finally
            {
                journal?.EndTick(); // зовётся и при раннем return из тела тика (контракт «Тик»)
            }
        }


        private void TickCore()
        {
            tick++;
            GuardRestartClock(); // часы трека не прыгают после «Сначала» (T106h), до всех потребителей ClockSeconds
            WatchTrialSession(); // сторож сессии nuitrack-триала (T19), работает в обоих режимах окна
            UpdateReplayDebug(); // строка отладки игры по записи (--replay, T111b), не чаще 4 раз в секунду
            SnapshotCapturePlane(); // --regress capture (T111c): плоскость экрана и размер окна для протокола
            UpdateFloor(); // пол сцены (T17): FloorY Kinect приоритетен, сглаживание 0.3 на тик
            if (tick % FloorRecalcTicks == 0)
            {
                RecalcFloor(); // пол по лодыжкам (S15, fallback): не чаще раза в секунду
            }

            UpdatePlayerPicker(); // люди кадра — пикеру, чтение игрока из его выходов (S131, T131b1); до return режима Scene

            JournalSensor(); // строка sensor раз в секунду и строка gap о пропуске кадров (S5, T110ad2)
            TrackSpeedSound(); // подготовленный звук за часами трека (T106b): позиция, пуск и пауза
            UpdateSecondView(); // второй вид эталона за основным носителем (S131, T109zb): размер панели, позиция media2

            if (mode == AppMode.Scene)
            {
                UpdateScene();
                return;
            }

            UpdateRitual(); // ритуал входа (S58-S63): на экране входа записи нет, поэтому до проверки track
            UpdateGestures(); // тик жестов (S72-S77, T76)
            var sceneDt = SceneDt(); // реальное время между тиками, не больше 0.1 секунды (T109t3): один раз за тик
            StepSceneCheck(sceneDt); // тик быстрой проверки сцены (S114, T109s)
            StepSceneSetup(sceneDt); // тик полной настройки сцены (S112, S113, T109t2)
            UpdateScene3d(); // живые люди на 3D сцене (S118, T109t2)
            StepTutorial(TutorialDt()); // тик обучения (S80, S81, T78)
            UpdateVoice(); // голос слушает только там, где разрешено (S84, T82)
            UpdateDuoLayout(); // игровой экран вдвоём: сетка трёх колонок вместо views (trial-duel, T107e)
            if (track == null)
            {
                UpdateVideoFrame(ClockSeconds()); // следящий кадр не зависит от эталонного трека
                return;
            }

            var t = ClockSeconds();
            // конец записи без видео (specs/player/trial-sound.md, раздел 3, T91): время трека
            // достигло последнего кадра эталона — музыка на паузу и итог тем же путём, что конец
            // видео (FinishPlayback); у записи с видео конец остаётся концом видео
            if (mediaOk && !videoOk && !paused && !finalShown && track.Frames.Count > 0
                    && t >= track.Frames[track.Frames.Count - 1].TSec)
            {
                FinishPlayback();
            }

            UpdateVideoFrame(t);
            ghost.SetReference(track.Sample(t));
            if (secondGhost.Visibility == Visibility.Visible)
            {
                // призрак второго вида (S133): тот же кадр эталона, своя камера; перерисовка
                // вручную — SetFrame основного призрака его не касается
                secondGhost.SetReference(track.Sample(t));
                // запасной широкий вид по текущему размеру холста на каждом тике (S133, T109zg):
                // первый рендер холста случается до разметки окна, и кадр, посчитанный для панели
                // 0x0 (framed=true в OnRender), рисует фигуру мимо холста — панель второго вида
                // у записи без видео оставалась пустой; запасной вид без рамки танцора не
                // сглаживается, поэтому пересчёт на каждом тике даёт тот же результат, что
                // у основного призрака в ветке !videoOk (StepVideoFrame)
                secondGhost.SetFrame(false, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
                    secondGhost.ActualWidth, secondGhost.ActualHeight, 1.0);
            }
            UpdateLive(t);
            UpdateStopPoseTick(t); // поза остановки (S101): каждый тик идущего трека, кадр игрока — из UpdateLive
            UpdateStartGateTick(); // ожидание начальной позы (S104): каждый тик, кадр игрока — из UpdateLive
            if (!previewMode)
            {
                UpdateZones(t); // зоны игрового экрана вдвоём (trial-duel, S5, T107e); в показе призраков зон нет (S106, T109o2)
            }
            if (tick % 6 == 0)
            {
                UpdateHud(t);
                UpdateGameChrome(t);
            }
        }


        /// <summary>
        /// Читает <seq>.cams.json (следящий кадр, S21/T12): по камерам кадры {t, root:[u,v],
        /// bbox:[uMin,vMin,uMax,vMax]} с t в секундах. Нет файла/камеры — авто-кадр работает
        /// в fallback (база 1.6, центр кадра). Возвращает словарь камер → CamTrack (T22):
        /// разбор в TrialData.LoadCameras (S49), математика следящего кадра — в
        /// DanceLab.View.FrameFollower.
        /// </summary>
        private Dictionary<string, CamTrack> LoadCamRoot(string path)
        {
            try
            {
                var cameras = TrialData.LoadCameras(path);
                if (cameras.Count == 0)
                {
                    SetStatus("cams.json без ключа cameras: авто-кадр в fallback (" + path + ").");
                }

                return cameras;
            }
            catch (Exception ex)
            {
                SetStatus("cams.json не загрузился: авто-кадр в fallback (" + ex.Message + ").");
                return new Dictionary<string, CamTrack>();
            }
        }


        /// <summary>Реальное время между тиками сцены — быстрой проверки (S114) и полной настройки
        /// (S112, S113), не больше 0.1 секунды на тик (T109t3): удержания считаются в секундах
        /// настенных, а не в тиках таймера. По образцу TutorialDt; зовётся один раз за тик OnTick,
        /// часы «от прошлого вызова» дважды за тик звать нельзя.</summary>
        private double SceneDt()
        {
            var now = DateTime.UtcNow;
            var dt = sceneLastTickUtc == DateTime.MinValue ? 0.0 : (now - sceneLastTickUtc).TotalSeconds;
            sceneLastTickUtc = now;
            return Math.Max(0.0, Math.Min(0.1, dt));
        }


        /// <summary>Строка таймлайна после «Сначала»: время от нажатия и событие-источник.
        /// Значения передаёт вызывающий код — метод сам не читает media.Position и
        /// speedMedia.Position: лишнее чтение в паузе переоткрытия меняет гонку (T106h).</summary>
        private void RestartDiag(string who, string extra)
        {
            if (!RestartDiagActive)
            {
                return;
            }

            restartDiagLines.Add("диаг R#" + restartDiagRun.ToString(CultureInfo.InvariantCulture)
                + " dt=" + restartDiagClock.Elapsed.TotalSeconds.ToString("0.000", CultureInfo.InvariantCulture)
                + " " + who
                + (extra.Length > 0 ? " " + extra : string.Empty));
        }


        /// <summary>
        /// Мастер-часы (S1): позиция носителя — видео или музыки (specs/player/trial-sound.md, раздел 2);
        /// при переключении ракурса (S19) позиция держится на последнем значении, чтобы призраки не
        /// прыгали на ноль, пока MediaElement перезагружает файл. После конца файла музыки (S4, T98c,
        /// раздел 3) — время конца файла плюс резервные часы, пущенные в этот момент с текущей
        /// скоростью; пауза их останавливает, продолжение пускает, смена скорости действует.
        /// </summary>
        internal double ClockSeconds() // internal: Regression/MusicPlaybackRegression.cs, MusicStageHalfRegression.cs, MusicSpeedGuardRegression.cs, MusicShortWavRegression.cs (T111f8sr)
        {
            if (startGate)
            {
                // Ожидание начальной позы (S104, T109zg): часы трека стоят на нуле при любом
                // носителе — видео и музыка стоят на нуле сами, резервные часы маскируются,
                // чтобы призрак не танцевал, пока игрок встаёт в позу первого движения
                return 0;
            }

            if (!mediaOk)
            {
                return fallbackClock.TotalSeconds;
            }

            if (switchingCamera)
            {
                return lastVideoSeconds;
            }

            if (musicEnded)
            {
                return musicEndSeconds + musicTailClock.TotalSeconds;
            }

            lastVideoSeconds = media.Position.TotalSeconds;
            return lastVideoSeconds;
        }


        /// <summary>Защита часов трека после «Сначала» у записи с музыкой (T106h): после
        /// переоткрытия на ступени не 1 носитель в первые доли секунды уводит позицию вперёд
        /// (скорость звукового тракта — обратная ступени, пока не применится SpeedRatio),
        /// часы прыгают к 0.5-0.8 с и все потребители времени трека — второй элемент, призрак,
        /// HUD — прыгают вместе с ними. В окне 2 с после «Сначала» позиция, опережающая линию
        /// «время с нуля часов × ступень» больше допуска 0.12 с, возвращается на линию.
        /// Отставание (мёртвое время до хода часов, ступень 2) не трогается: часы сами
        /// догоняют линию, когда носитель начинает играть. У видео путь Stop+Play стабилен —
        /// защита не нужна и не включается.</summary>
        private void GuardRestartClock()
        {
            if (!mediaOk || videoOk || switchingCamera || musicEnded)
            {
                return;
            }

            var sinceRestart = (DateTime.UtcNow - restartClockGuardUtc).TotalSeconds;
            if (sinceRestart < 0 || sinceRestart > 2.0)
            {
                return;
            }

            var pos = media.Position.TotalSeconds;
            if (restartClockStartUtc == DateTime.MinValue)
            {
                // часы ещё не пошли с нуля: запомнить момент первого хода (молчание до этого — норма)
                if (pos > 0.001)
                {
                    restartClockStartUtc = DateTime.UtcNow;
                }

                return;
            }

            var bound = (DateTime.UtcNow - restartClockStartUtc).TotalSeconds * Math.Abs(speedFactor) + 0.12;
            if (pos > bound)
            {
                var wasPos = pos;
                media.Position = TimeSpan.FromSeconds(bound - 0.12); // на линию: скачок переоткрытия
                restartClockFixes++;
                RestartDiag("защита-часов", "clock_было=" + wasPos.ToString("0.000", CultureInfo.InvariantCulture)
                    + " clock_стало=" + (bound - 0.12).ToString("0.000", CultureInfo.InvariantCulture)
                    + " от_нуля=" + (DateTime.UtcNow - restartClockStartUtc).TotalSeconds.ToString("0.000", CultureInfo.InvariantCulture));
            }
        }

        // --- T111f8mw: члены перенесены сюда из MainWindow.cs по основному месту использования, текст без изменений ---
        internal Options opts; // internal: Regression/CaptureRunRegression (T111f8sr) // не readonly: «Старт» из карточки меняет запись (specs/player/trial-pre-game.md, S66, T70)
        internal DateTime restartClockStartUtc { get => restartState.ClockStartUtc; set => restartState.ClockStartUtc = value; } // internal: Regression/MusicSpeedGuardRegression.cs (T111f8sr)
        /// <summary>Экраны до трека (specs/player/trial-pre-game.md, S64, T68): шапка и библиотека.</summary>
        internal readonly PreGameChrome preGame = new PreGameChrome(); // internal: Regression/PreGameUiChecks (К16-b)
        internal RitualState lastRitualState = new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false); // internal: Regression/CaptureRunRegression (T111f8sr)
        private bool ritualDemo;                                  // демо-человек вместо сенсора
        private bool ritualFrozen;                                // часы стоят (снимки состояний)
        private bool ritualDemoStand;                               // демо-человек стоит неподвижно (таймаут)
        /// <summary>Верхняя граница прогона демо-ритуала в регрессиях и снимках (секунды
        /// ритуала, T110v): конец расписания руководителя, задержка демо-человека, удержание
        /// счёта, устаканивание и запас. Считается от настройки при обращении (T110ae2):
        /// смена удержания поднимает её сама; циклы с прерыванием (середина счёта,
        /// Done, таймаут) выходят раньше границы.</summary>
        internal double RitualDemoLimitSec => ritualLeader.DurationSec + RitualDemo.LagSec // internal: Regression/PreGameLoginRegression (К16-d)
            + tuning.HoldSec + RitualTracker.SettleSec + 2.0;
        /// <summary>Игра вдвоём (trial-duel, S1-S3, T107c): поднимается «Играть вдвоём», правый
        /// игрок живёт только здесь — хранилище профилей не меняется.</summary>
        internal bool duo; // internal: Regression/DuoLoginEntranceRegression (T111f8sr)
        /// <summary>Демо-вход вдвоём (состояния снимков login-duo и регрессия duo): два демо-человека по сторонам.</summary>
        internal bool duoLoginDemo; // internal: Regression/DuoLoginConfirmRegression (T111f8sr)
        /// <summary>Сцена комнаты (specs/player/trial-scene.md, S110): загружена при старте окна; экран сцены ведёт курсор жеста (S115). В регрессиях и на снимках читается data/preview/scene-demo.json, иначе data/scene/scene.json.</summary>
        private SceneSettings scene = SceneSettings.Empty;
        private bool gesturesFrozen = false;                     // часы жестов стоят (снимки состояний)
        private DateTime sceneLastTickUtc = DateTime.MinValue; // часы реального времени сцены: проверка и настройка (T109t3)
        /// <summary>Хранилище профилей запуска (S67, T71): список и текущий профиль.</summary>
        internal ProfileStoreState profiles { get => Profiles.profiles; set => Profiles.profiles = value; } // internal: Regression/PreGameLoginRegression читает (К16-d), Regression/PreGameRitualProfilesRegression пишет (К16-i)
        /// <summary>Каталог записей набора (S64, T68): грузится для --game-state library.</summary>
        internal List<RecordEntry> catalog = new List<RecordEntry>(); // internal: Regression/UiPreviewOfferRegression.cs (T111f8sr)
        /// <summary>История попыток текущего профиля в памяти окна (trial-history, раздел 6,
        /// T103d2a): читается при первом показе экрана профиля или карточки записи (не при старте
        /// окна), держится до смены профиля и пополняется после каждой записанной попытки.</summary>
        internal IReadOnlyList<TrialAttempt> history { get => historyFeature.history; set => historyFeature.history = value; } // internal: Regression/PreGameHistoryAttemptsRegression, PreGameDemoHistoryRegression, PreGameHistoryTailRegression (T111f8sr)
        private int tick;
        private double lastVideoSeconds;
        // водители снимков и тура (T111f8sl35b): создаются лениво, хранятся вместе
        private ShotDrivers? _shotDrivers;
        private ShotDrivers shotDrivers => _shotDrivers ??= new ShotDrivers(this);
    }
}
