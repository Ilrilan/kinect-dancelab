# Разведка T111f7f (часть 1): устройство Parse и Apply

Дата: 2026-12-26
Бриф: C:/work/dancelab/.pm/briefs/audit/T111f7f-x1.md. Копия репозитория C:/work/dancelab-wt/x1, только чтение. Способ счёта строк кода: построчно в диапазоне метода, исключены пустые строки и строки, состоящие только из комментария; строка с хвостовым комментарием считается кодом (awk, трим + проверка префикса //).

## Метод 1: OptionsParser.Parse (tools/player/OptionsParser.cs)

### Заголовок
- Диапазон: строки 14-281 (сигнатура 14, тело 15-280, закрывающая скобка 281).
- Сигнатура: `public static Options Parse(string[] args)` (OptionsParser.cs:14).
- Возвращает: заполненный `Options`; при жёстких ошибках ранний возврат с `o.ParseError` (строки 96, 110, 116, 165, 223, 236).
- Строки: всего 268, пустых 37, только комментарий 49, код 182.
- Сверка с аудитом: «около строки 36» — в этой копии строка 14 (метод вынесен слово в слово из Options.cs, T111f8sg6, см. шапку файла, строки 1-4); «267 строк кода» не подтвердилась: код 182, полный диапазон 268. Точка входа с прежней сигнатурой: Options.Parse → OptionsParser.Parse (tools/player/Options.cs:21-23).

### Таблица шагов Parse (31 строка)

| № | Строки | Что делает | Локальные, читаемые позже | Поля/свойства | Помощники (определение) |
|---|--------|------------|---------------------------|---------------|--------------------------|
| 1 | 16-21 | создаёт Options o и локальную функцию Opt(name) — значение после флага | o, Opt (везде) | чтение args | Opt — OptionsParser.cs:17 |
| 2 | 23 | o.Seq из --seq или умолчание | - | запись o.Seq; статика Options.DefaultSeq | Opt |
| 3 | 24-28 | --tracker: белый список nuitrack* | tracker | запись o.Tracker | Opt |
| 4 | 30-34 | --mode: probe или scene | mode | запись o.Mode | Opt |
| 5 | 36-41 | --ui: game или debug | ui | запись o.Ui | Opt |
| 6 | 43-47 | --game-state делегирован целиком | gameState | запись через ShotStates | ShotStates.Apply — tools/player/ShotStates.cs:87 |
| 7 | 49-55 | --players: int 1..2 | players | запись o.Players | int.TryParse, Opt |
| 8 | 57-63 | --camera: Regex c?NN, 1..9, формат c00 | camera, cm, camN | запись o.Camera | Regex.Match, Opt |
| 9 | 65-71 | --views: int 1..2 | views | запись o.Views | Opt |
| 10 | 73-80 | --camera2: дословно логика шага 8 | camera2, c2m, cam2N | запись o.Camera2 | Regex.Match, Opt |
| 11 | 82-83 | флаги --no-sensor, --ritual-demo | - | запись o.NoSensor (перепишется шагом 18), o.RitualDemo | Array.IndexOf |
| 12 | 85-123 | блок --replay: путь обязателен, --replay-speed число >0, конфликт с --no-sensor; три ранних возврата с ParseError | replayAt, replayPath, replaySpeed, replaySpeedAt, speedText | чтение o.NoSensor (шаг 11); запись o.Replay, o.ReplaySpeed, o.ReplayLoop, o.ParseError | Array.IndexOf, double.TryParse |
| 13 | 126 | флаг --fullscreen | - | запись o.FullScreen | Array.IndexOf |
| 14 | 128-132 | --zoom: double 1.0..3.0 | zoom | запись o.Zoom | double.TryParse, Opt |
| 15 | 134-140 | --speed: double >0 | speed | запись o.Speed | double.TryParse, Opt |
| 16 | 142-146 | --shot путь; --shot-after double >0 | after | запись o.ShotPath, o.ShotAfterSec | Opt, double.TryParse |
| 17 | 148-167 | --regress: белый список media|ui|pregame|music|catalog|duo|capture; capture требует o.Replay (шаг 12), иначе ParseError+return | regress | чтение o.Replay; запись o.Regress, o.ParseError | Opt |
| 18 | 169-183 | тур: --tour, --tour-set (без --tour даёт data/preview/tour); тур включает NoSensor | - | чтение o.TourSet; запись o.Tour, o.TourSet, o.NoSensor (перепись шага 11) | Opt |
| 19 | 185-189 | --scan и --stats пути | - | запись o.Scan, o.Stats | Opt |
| 20 | 192 | флаг --advisor-check | - | запись o.AdvisorCheck | Array.IndexOf |
| 21 | 195 | флаг --scan-stop-pose | - | запись o.ScanStopPose | Array.IndexOf |
| 22 | 197-199 | флаг --scan-still | - | запись o.ScanStill | Array.IndexOf |
| 23 | 201-212 | --scene-check: флаг плюс опциональный путь (следующий аргумент не начинается с --) | sceneCheckAt | запись o.SceneCheck, o.SceneCheckPath | Array.IndexOf |
| 24 | 215 | флаг --live-advisor | - | запись o.LiveAdvisor | Array.IndexOf |
| 25 | 217-225 | --journal и --no-journal; вместе дают ParseError+return | - | запись o.Journal, o.NoJournal, o.ParseError | Array.IndexOf |
| 26 | 227-240 | --journal-print: путь обязателен (есть и не --), иначе ParseError+return | journalPrintAt | запись o.JournalPrint, o.ParseError | Array.IndexOf |
| 27 | 244 | --profiles путь | - | запись o.Profiles | Opt |
| 28 | 246-258 | --scan-window: Regex ШxВ, два double >0 | scanWindow, swm, scanW, scanH | запись o.ScanWindowW, o.ScanWindowH | Regex.Match, double.TryParse, Opt |
| 29 | 260-266 | --tour-times: список double, RemoveAll <=0, непустой пишется | tourTimes | запись o.TourTimes | DoubleList.Parse — tools/player/DoubleList.cs:16 |
| 30 | 268-278 | --tour-zooms: список double, зажим [1;3], непустой пишется | tourZooms | запись o.TourZooms | DoubleList.Parse, Math.Min/Max |
| 31 | 280 | return o | - | - | - |

Перекрёстные зависимости шагов только через поля o: o.NoSensor (11 -> 12, 18), o.Replay (12 -> 17), o.TourSet/o.Tour (внутри 18), o.Regress (17 -> его читает Apply). Полей класса у статического OptionsParser нет; статика — Options.DefaultSeq (23).

### Естественные швы Parse (описание групп, не проект)
- «камера»: шаги 8 и 10 — дословно одинаковая логика (Regex c?(\d{1,2}), диапазон 1..9, формат «c0N»); минимум входа — args и имя ключа, минимум результата — строка «c0N» или отсутствие записи.
- «скаляры с белым списком или диапазоном»: шаги 2-5, 7, 9, 14, 15 — один шаблон Opt + валидация + запись одного поля; вход args, результат — значение поля Options.
- «флаги и простые пути»: шаги 11, 13, 16, 19-22, 24, 27 — присваивание по наличию аргумента; вход args, результат — поля Options.
- «replay»: шаг 12 — замкнутая группа с тремя путями ParseError и ранними возвратами; вход args и o.NoSensor, результат o.Replay/o.ReplaySpeed/o.ReplayLoop либо ParseError.
- «regress»: шаг 17 — белый список плюс зависимость capture от o.Replay (ошибка и возврат).
- «тур»: шаги 18, 29, 30 — --tour/--tour-set/--tour-times/--tour-zooms и производное o.NoSensor = true.
- «безоконные прогоны»: шаги 19-23, 28 — scan, stats, advisor-check, scan-stop-pose, scan-still, scene-check, scan-window.
- «журнал»: шаги 25-26 — конфликтная пара плюс печать с обязательным путём.
Ранние возвраты с ParseError живут в шагах 12, 17, 25, 26; порядок ключей задает, какая ошибка побеждает первой.

### Соседи Parse
- tools/player/Options.cs:21-23 — переходник Options.Parse → OptionsParser.Parse (точка входа, прежняя сигнатура).
- tools/player/ShotStates.cs:87 — Apply(Options, string): валидация --game-state уже вынесена (шаг 6).
- tools/player/DoubleList.cs:16 — Parse(string?): List<double>, InvariantCulture и отбрасывание мусора уже вынесены (шаги 29-30).
- Regex-паттерны камеры (59, 76) и scan-window (250) остаются в теле метода, общего помощника нет.

### Тесты Parse
- tests/DanceLab.View.Tests/OptionsParserTests.cs — поверхность Parse: умолчания, белые списки --tracker/--mode/--ui/--regress, валидация --game-state, ошибки --replay и пары --journal, диапазоны --players/--camera/--zoom/--speed, производные --tour-set/--scene-check/--scan-window, списки --tour-times/--tour-zooms (шапка файла, строки 1-6; идёт через точку входа Options.Parse).
- tests/DanceLab.View.Tests/DoubleListTests.cs — DoubleList.Parse: InvariantCulture, отбрасывание непарсящихся и бесконечных, порядок и повторы (строки 1-3) — помощник шагов 29-30.
- git grep -l WindowStartup -- tests — 0 файлов.

## Метод 2: WindowStartup.Apply (tools/player/Startup/WindowStartup.cs)

### Заголовок
- Диапазон: строки 21-191 (сигнатура 21, тело 22-190, закрывающая скобка 191).
- Сигнатура: `internal static async Task Apply(MainWindow window)` (WindowStartup.cs:21).
- Возвращает Task без значения; вся работа — побочные эффекты на полях window и ранние return.
- Строки: всего 171, пустых 16, только комментарий 25, код 130.
- Сверка с аудитом: «170 строк кода» не подтвердилась как код — код 130, полный диапазон 171 (170 совпадает с размером диапазона без закрывающей скобки, не с кодом).

### Таблица шагов Apply (26 строк)

| № | Строки | Что делает | Локальные, читаемые позже | Поля/свойства window | Помощники (определение) |
|---|--------|------------|---------------------------|----------------------|--------------------------|
| 1 | 26 | план старта StartupPlan.From | plan (PreGameState, PlayDirectly, DemoHistoryWanted читают шаги ниже) | чтение window.opts | StartupPlan.From — Startup/StartupPlan.cs:25; MainWindow.RepoRoot — MainWindow.Other.cs:38 |
| 2 | 27 | путь сцены в состояние настроек | - | запись window.settingsState.ScenePath; чтение plan.ScenePath | - |
| 3 | 28-31 | загрузка сцены с диска, window.scene = Current, заметка в журнал | sceneAtStart (Current сразу) | запись window.scene; чтение window.settingsState.ScenePath, window.journal | SceneStore.Load — src/DanceLab.Core/Scene/SceneStore.cs:27 |
| 4 | 32 | сцена в PreGame-таблицу | - | чтение window.scene; запись через window.preGame | preGame.SetScene |
| 5 | 34-35 | два решения плана в локали | preGameState, playDirectly (везде ниже) | чтение plan | - |
| 6 | 36 | ветвление: (Ui==game или Regress==capture) и не playDirectly — игровая ветвь 37-138, иначе прямая 140-190 | - | чтение opts.Ui, opts.Regress, playDirectly | - |
| 7 | 37-38 | игровое оформление | - | запись через window.SetUiMode | SetUiMode — MainWindow.Input.cs:191 |
| 8 | 39 | демо-ритуал из ключа | - | запись window.ritualState.RitualDemo; чтение opts.RitualDemo | - |
| 9 | 40-53 | каталог записей: pregame берёт set.txt, иначе LoadGame плюс stats.tsv | - | запись window.catalog; чтение MainWindow.RepoRoot | RecordCatalog.Load — RecordCatalog.cs:36; LoadGame — 49; EnsureStats — 81 и 97; StatsTable.Load — StatsTable.cs:69 |
| 10 | 56-59 | демо-история и профили | profiles (CurrentId сразу) | запись window.historyFeature.demoHistory, window.profiles, window.Profiles.appliedProfileId; чтение plan.DemoHistoryWanted, window.Profiles.profilesPath | StartupProfiles.Load — Startup/StartupProfiles.cs:15; LoginFeature.DuoDemoProfiles — Features/LoginFeature.cs:295 |
| 11 | 60-61 | выбранная запись по Seq и вкладка записей | entry (читает шаг 13) | чтение window.catalog, opts.Seq; запись через window.preGame | preGame.SetRecords; LINQ FirstOrDefault |
| 12 | 62-88 | выбор входного экрана: catalog сразу Records; при preGameState==null — duo-регрессия, Players==2 StartDuoDemo, иначе ShowLogin | - | запись window.ritualState.RitualDemo, window.duoLoginDemo; чтение opts.Regress, opts.Players, preGameState | preGame.Show; ShowLogin — MainWindow.Login.cs:96 (Features/LoginEntryStep.cs:100); StartDuoDemo — MainWindow.Duo.cs:46 (Features/LoginFeature.cs:252) |
| 13 | 89-94 | цепочка снимков состояний Login/Record/Duo/Profile, затем демо-лучи | - | чтение preGameState, entry | StartupLoginShots.Apply — Startup/StartupLoginShots.cs:14; StartupRecordShots.Apply — Startup/StartupRecordShots.cs:16 (async Task<bool>); StartupDuoShots.Apply — Startup/StartupDuoShots.cs:11; StartupProfileShots.Apply — Startup/StartupProfileShots.cs:15; ShotBeams.Apply — Shots/ShotBeams.cs:12 |
| 14 | 96-112 | регрессии игровой ветви: pregame, catalog, duo, каждая с return | - | чтение opts.Regress | RunPreGameRegression — Regression/PreGameRegression.cs:41; RunCatalogRegression — Regression/CatalogRegression.cs:38; RunDuoRegression — Regression/DuoRegression.cs:46 |
| 15 | 114-118 | старт сенсора, если не --no-sensor | - | запись window.wantRunning; чтение opts.NoSensor | StartAsync — MainWindow.Capture.cs:205 (Features/SensorSessionController.cs:134) |
| 16 | 120-126 | capture-регрессия и return | - | чтение opts.Regress | RunCaptureRegression — Regression/CaptureRegression.cs:68 |
| 17 | 128-134 | полный экран для обычного старта или --fullscreen | - | чтение preGameState, opts.Regress, opts.ShotPath, opts.FullScreen | ApplyFullScreen — MainWindow.Settings.cs:31 (Features/SettingsFeature.cs:172, SettingsWindowChrome.cs:54) |
| 18 | 136 | снимок экрана по --shot и return | - | чтение window.shotDrivers | shotDrivers.Screen.ShotIfRequested |
| 19 | 140 | прямая ветвь: игровое оформление | - | чтение opts.Ui | SetUiMode — MainWindow.Input.cs:191 |
| 20 | 141 | загрузка записи по Seq | - | чтение opts.Seq | LoadRecord — MainWindow.Card.cs:37 (Features/RecordCardLoader.cs:108) |
| 21 | 143-149 | --game-state stop-pose: демо-кадр позы остановки | - | запись window.stopPoseDemoFrame; чтение opts.GameState | StopPoseDemo.Pose — src/DanceLab.Core/Canonical/StopPoseDemo.cs:26 |
| 22 | 151-161 | сенсор или статус без сенсора | - | запись window.wantRunning; чтение opts.NoSensor, window.carrierState.VideoOk, window.mode | StartAsync (MainWindow.Capture.cs:205); SetStatus — MainWindow.Card.cs:32 |
| 23 | 165-176 | регрессии прямой ветви: media, ui, music | - | чтение opts.Regress | RunMediaRegression — Regression/MediaRegression.cs:50; RunUiRegression — Regression/UiRegression.cs:69; RunMusicRegression — Regression/MusicRegression.cs:53 |
| 24 | 179-183 | тур и return | - | чтение opts.Tour, window.shotDrivers | RunTourAsync — Shots/TourRunner.cs:46 |
| 25 | 185-188 | --fullscreen даёт полный экран | - | чтение opts.FullScreen | ApplyFullScreen — MainWindow.Settings.cs:31 |
| 26 | 190 | финальный снимок экрана | - | чтение window.shotDrivers | shotDrivers.Screen.ShotIfRequested |

Сводно поля window: запись settingsState.ScenePath, scene, ritualState.RitualDemo, catalog, historyFeature.demoHistory, profiles, Profiles.appliedProfileId, duoLoginDemo, wantRunning, stopPoseDemoFrame; чтение opts, settingsState.ScenePath, journal, Profiles.profilesPath, carrierState.VideoOk, mode, shotDrivers; переходники окна SetUiMode, ShowLogin, StartDuoDemo, StartAsync, LoadRecord, SetStatus, ApplyFullScreen, Run*Regression, preGame.SetScene/SetProfiles/SetRecords/Show.

### Естественные швы Apply
- «план и сцена»: шаги 1-5; вход window.opts и RepoRoot, результат plan (PreGameState, PlayDirectly), window.scene, settingsState.ScenePath, preGame.SetScene.
- «игровая ветвь»: шаги 6-18 под условием строки 36. Подшвы:
  - «каталог и профили» 9-10: вход plan, opts, profilesPath; результат window.catalog, window.profiles, demoHistory;
  - «входной экран» 11-12: вход catalog, opts.Seq, preGameState, opts.Players; результат preGame.SetRecords/Show, ShowLogin/StartDuoDemo;
  - «снимки состояний» 13: цепочка else-if Startup*Shots.Apply и ShotBeams;
  - «регрессии игровой ветви» 14 и 16: три Run* и capture, каждый с return;
  - «сенсор» 15: wantRunning и StartAsync;
  - «финал игровой ветви» 17-18: fullscreen по условию и ShotIfRequested.
- «прямая ветвь»: шаги 19-26 (else): оформление и загрузка записи (19-20), демо-кадр stop-pose (21), сенсор или статус (22), регрессии media/ui/music (23), тур (24), fullscreen и финальный снимок (25-26).
Ранние return живут на строках 99, 105, 110, 125, 137, 183; порядок проверок регрессий и тура несёт поведение (тур и регрессии закрывают окно).

### Соседи Apply
- Папка tools/player/Startup: StartupPlan.cs (план старта, чистая логика, T111f8st1), StartupProfiles.cs (профили с учётом preGameState), StartupLoginShots/StartupRecordShots/StartupDuoShots/StartupProfileShots.cs (применение снимков состояний — каждый уже отдельный класс), WindowChromeSetup, WindowKeys, WindowFlowActions и др. — инфраструктура окна.
- tools/player/Shots: ShotBeams.cs:12 (демо-лучи), TourRunner.cs:46 (тур).
- tools/player/Regression: по классу на сценарий (PreGame, Catalog, Duo, Capture, Media, Ui, Music) — сами регрессии вынесены, Apply только диспетчеризует.
- tools/player/MainWindow.Startup.cs — прежнее место тела ApplyStartup(): остался переходник одной строкой (шапка WindowStartup.cs, строки 1-3).
- Фактически Apply уже диспетчер: предметная работа лежит в соседних классах, метод держит порядок план → сцена → ветвление → входной экран → снимки → регрессии/сенсор → fullscreen → снимок.

### Тесты Apply
- git grep -l WindowStartup -- tests — 0 файлов: прямых тестов нет (метод требует окна).
- tests/DanceLab.View.Tests/StartupPlanTests.cs — поверхность StartupPlan.From: PreGameState/PlayDirectly/DemoHistoryWanted/ScenePath, тур играет напрямую, игровые регрессии остаются на PreGame, остальные играют напрямую (строки 1-3, 13-39) — покрывает шаг 1 Apply.

## Сводка сверки с аудитом
- Parse: «около строки 36» — фактически строка 14 (после выноса T111f8sg6); «267 строк кода» — фактически код 182, полный диапазон 268.
- Apply: «170 строк кода» — фактически код 130, полный диапазон 171.

## Пропущено (за границей брифа)
- Объявления полей window (settingsState, preGame, shotDrivers, ritualState и т.д.) не искались по частичным классам MainWindow — таблицы фиксируют имена полей, не их объявления.
- Тела Startup*Shots, ShotStates, RecordCatalog, StartupPlan не читались — только определения и роли по шапкам файлов.
- Тестовые файлы читались по первым 30-45 строкам, как вел бриф.

## Разбор ведущего (00:34 мск)

- Оба метода длиннее нормы по строкам кода: `OptionsParser.Parse` 182 (аудит назвал 267, это брутто-длина; начало метода теперь строка 14, а не 36), `WindowStartup.Apply` 130 (аудит назвал 170 брутто-длиной).
- Решение по разрезу (задачи T111f7f-a и T111f7f-b): `Parse` остаётся перечнем простых ключей, группы со своей логикой уезжают в отдельные статические классы (`OptionsReplay`, `OptionsRegress`, `OptionsJournal`, `OptionsTour`, `OptionsHeadless`), ранние возвраты с ошибкой стоят на прежних местах через возврат `false`; логика камер `--camera` и `--camera2` объединяется, если тела совпадают дословно. `Apply` остаётся планом, сценой и выбором ветви; игровая ветвь уезжает в `WindowStartupGame` (каталог, профили и входной экран; затем снимки, регрессии, сенсор, полный экран и снимок), прямая ветвь в `WindowStartupDirect`; ранние возвраты остаются внутри методов ветвей.
- Проверки: `Parse` покрывают `OptionsParserTests` и `DoubleListTests` без изменений; у `WindowStartup` прямых тестов нет, его проверяет прогон с окном после слияния.
