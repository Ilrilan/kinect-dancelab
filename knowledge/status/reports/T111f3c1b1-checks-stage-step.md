# T111f3c1b, часть 1: проверки и снимки ставят шаг (IGameChecks.StagePlay), установщики флагов сняты, сверка шага автомата с линзой перед командой

## Ход работы

- Начало: читаю спеку и код (AttemptFeature, GameChecks, MainWindow.Play, FlowCoordinator, водители, тесты).
- 20:58 Прочитал спеку (trial-play-states, этап T111f3c1, поверхность IAttemptFlow), AttemptFeature (StepTo/StepByFlags/Outcome от T111f3c1a), GameChecks, AttemptFlow, FlowCoordinator, все 16 мест водителей (GameShots лежит в Shots/, имена строк совпадают), тесты (GameChecksTests, FlowCoordinatorMismatchTests, AttemptStepTests, StubAttemptFlow), ядро (FlowState, FlowMachine, PlaySteps, Stage). Приступаю к правкам.
- Правки кода сделаны: AttemptFeature.Stage (10 строк кода), IGameChecks — StagePlay вместо трёх установщиков, реализация StagePlay в MainWindow.Play.cs, 16 замен вызовов в водителях (Shots/GameShots 10, UiRegression 1, PreGameRegression 4, MusicRegression 1), сверка перед командой в FlowCoordinator.Handle. Тесты: GameChecksTests переведён на StagePlay (2 факта), FlowCoordinatorMismatchTests +2 факта, новый AttemptStageTests (5 фактов). Дальше: grep остатков, сборка, тесты.
- 21:00 Сборка 1: ошибка CS0119 — метод Stage(string) затеняет перечисление Stage внутри AttemptFeature (единственное место: stage != Stage.Play в OpenPauseCameraScreens). Решение: имя метода сохранено по проекту, перечисление в том сравнении зовётся алиасом `using PlayStage = DanceLab.Core.Flow.Stage` (минимальная правка сверх «только метод Stage», перечислю в отчёте). Сборка 2: 0 ошибок, 0 предупреждений.
- 21:07 Тесты 1: 1 провал — AttemptFlowTests.Jump_LensDiffers_NextFlowLineEndsWithMismatchOnce (старый факт T111f3c1a): его сценарий держит линзу навсегда расходящейся с автоматом, при новой сверке перед каждой командой вторая строка законно получает окончание. Минимальная правка сценария факта: действие доводит линзу до исхода строки и у второго шага появилась строка «тот же шаг» — смысл факта (окончание ровно один раз, дальше чисто) сохранён; сама сверка провала не вскрывала. Файл вне списка брифа — правку перечислю в отчёте. Перезапускаю тесты.
- 21:12 Тесты 2: всё зелёное — View.Tests 666/666, Core.Tests 555+2 пропущено, Capture.Tests 57/57, Voice.Tests 9+1 пропущено; неустойчивый GhostCanvasRootTests не падал. Финальная сборка решения: 0 ошибок, 0 предупреждений. Сверка 16 мест по коду — все согласованы с линзой (таблица в «Итоге»). Grep: SetPreviewMode/SetCountdownRemaining в tools/ и tests/ — 0; SetPaused — 14 вхождений, все на поверхности показа IAttemptView/GameChrome (игровой экран), к IGameChecks не относятся.

## Итог

### Изменения по файлам (строки кода без комментариев и пустых строк, до → после)

| Файл | До | После | Что сделано |
|---|---|---|---|
| `tools/player_trial/Features/AttemptFeature.cs` | 1293 | 1305 | +12: метод `internal void Stage(string step)` (11 строк: Playing→paused=false, Paused→paused=true, Countdown→countdownRemaining=3, Preview→previewMode=true, прочие — ArgumentException) и алиас `using PlayStage = DanceLab.Core.Flow.Stage`; сравнение ступени в OpenPauseCameraScreens переведено на алиас (коллизия имени, см. отступления) |
| `tools/player_trial/Regression/GameChecks.cs` | 16 | 14 | −3 установщика (`SetPaused`, `SetPreviewMode`, `SetCountdownRemaining`), +1 член `void StagePlay(string step);`, комментарии обновлены |
| `tools/player_trial/MainWindow.Play.cs` | 181 | 186 | явная реализация `IGameChecks.StagePlay`: `attemptFeature.Stage(step)`, на ступени Play — `attemptFlow.Jump(step)`; три явных установщика сняты |
| `tools/player_trial/Shots/GameShots.cs` | 663 | 663 | 10 замен вызовов по таблице |
| `tools/player_trial/Regression/UiRegression.cs` | 1024 | 1024 | 1 замена |
| `tools/player_trial/Regression/PreGameRegression.cs` | 3078 | 3078 | 4 замены |
| `tools/player_trial/Regression/MusicRegression.cs` | 506 | 506 | 1 замена |
| `tools/player_trial/Flow/FlowCoordinator.cs` | 65 | 70 | +5: в `Handle` перед пересинхронизацией сверка `machine.State` с `readState()` без выравнивания (оба на ступени Play и не равны → `NoteFlagMismatch(lens.Step)`), затем прежний `machine.Jump(lens)`; шапка-комментарий дополнена T111f3c1b |
| `tests/DanceLab.View.Tests/GameChecksTests.cs` | 36 | 36 | факты переведены на StagePlay: карта членов — 4 имени, лишних членов — 4 |
| `tests/DanceLab.View.Tests/FlowCoordinatorMismatchTests.cs` | 92 | 143 | +2 факта: расхождение на ступени Play перед командой даёт окончание строке flow; вне ступени Play расхождения нет |
| `tests/DanceLab.View.Tests/AttemptFlowTests.cs` | 145 | 151 | +6: сценарий факта Jump_LensDiffers доведён до нового поведения координатора (линза следует за действием, у второго шага строка «тот же шаг»); смысл факта сохранён |
| `tests/DanceLab.View.Tests/AttemptStageTests.cs` | — | 99 | новый файл, 5 фактов (лимит 150 не превышен) |

### Таблица шестнадцати мест (сверка по коду)

Линза — правило PlayLens по порядку: Preview → Final → WaitStartPose → Prepare → Countdown → Playing (!paused) → PauseViews → PauseCamera → PauseMenu → Paused.

| Место | Было | Стало | Ступень окна в месте | Линза сразу после вызова | Согласован |
|---|---|---|---|---|---|
| Shots/GameShots.cs:115 (снимок pause) | SetPaused(true) | StagePlay(Paused) | Play (запись загружена) | paused=true, меню/экраны ещё закрыты (SetPauseMenu позже) → Paused | да |
| Shots/GameShots.cs:125 (pause-menu) | SetPaused(true) | StagePlay(Paused) | Play | → Paused | да |
| Shots/GameShots.cs:137 (camera-view-pause) | SetPaused(true) | StagePlay(Paused) | Play | экран положений открывается позже → Paused | да |
| Shots/GameShots.cs:152 (two-views) | SetPaused(true) | StagePlay(Paused) | Play | → Paused | да |
| Shots/GameShots.cs:159 (countdown) | SetCountdownRemaining(3) | StagePlay(Countdown) | Play | после StartAttempt: paused=true, countdown=3, resumeCountdown=false → Countdown | да |
| Shots/GameShots.cs:167 (final) | SetPaused(true) | StagePlay(Paused) | Play | finalShown ещё ложь (ShowFinalOverlay позже) → Paused | да |
| Shots/GameShots.cs:178 (gesture-pause) | SetPaused(true) | StagePlay(Paused) | Play | → Paused | да |
| Shots/GameShots.cs:202 (stop-pose) | SetPaused(false) | StagePlay(Playing) | Play | пауза позой остановки уже встала; paused→false, строка 6 (!paused) раньше строк меню → Playing | да |
| Shots/GameShots.cs:224 (preview) | SetPreviewMode(true) | StagePlay(Preview) | Play | previewMode=true → Preview | да |
| Shots/GameShots.cs:301 (тур ракурсов) | SetPaused(true) | StagePlay(Paused) | Play (запись загружена, таймер остановлен) | → Paused | да |
| Regression/UiRegression.cs:899 | SetPaused(true) | StagePlay(Paused) | Play (попытка идёт) | startGate снят строками выше, отсчёт окончен, меню закрыто → Paused | да |
| Regression/PreGameRegression.cs:3023 | SetPaused(true) | StagePlay(Paused) | Play (попытка идёт) | отсчёт окончен (ожидание на 3019), экраны/меню закрыты → Paused | да |
| Regression/PreGameRegression.cs:3053 | SetPaused(true) | StagePlay(Paused) | Play | то же → Paused | да |
| Regression/PreGameRegression.cs:3214 (история 9a) | SetPaused(true) | StagePlay(Paused) | PreGame (после «К трекам», шаги 6-8) | вне ступени Play: StagePlay пишет только флаги, автомат и сверка не трогаются; в живом прогоне вызов и вовсе пропускается — guard `mediaOk && !paused` ложен (paused=true с шага 5b) | да (вне ступени) |
| Regression/PreGameRegression.cs:3250 (история 9c) | SetPaused(true) | StagePlay(Paused) | PreGame (после 9b RestartFromZero) | вне ступени Play: только флаги | да (вне ступени) |
| Regression/MusicRegression.cs:472 | SetPaused(false) | StagePlay(Playing) | Play (попытка с музыкой идёт) | finalShown=false (HideFinalOverlay на 468), отсчёта нет, paused→false → Playing | да |

Вывод: все шестнадцать мест согласованы с линзой — в исправном коде окончание «; флаги разошлись» в журнале не появляется.

### Тесты

- `GameChecksTests.cs` — 2 факта изменены под новую поверхность (члены StagePlay/SetMediaOk/SetMusicEnded/SetGesturesFrozen; лишних членов 4).
- `FlowCoordinatorMismatchTests.cs` — +2 факта: `Handle_PlayStageMachineDiffersFromLens_FlowLineGetsSuffix` (автомат Playing, линза Paused → строка «Play.Paused → Play.Playing; Cancel; Gesture; флаги разошлись: Paused»), `Handle_OutsidePlayStage_NoMismatchSuffix` (оба на PreGame с разными состояниями → строка без окончания). Всего в файле 4 факта.
- `AttemptStageTests.cs` — новый, 5 фактов: Paused/Playing/Countdown/Preview ставят ровно один флаг (остальные поля не меняются, Jumps пуст — Stage шаг автомата не пишет), прочие шаги (PauseMenu, «Paused.Stop», «чужой-шаг») — ArgumentException без записей.
- `AttemptFlowTests.cs` — факт Jump_LensDiffers_NextFlowLineEndsWithMismatchOnce сохранён по смыслу, сценарий приведён к новому поведению координатора.

### Сборка и тесты (копия C:\work\dancelab-wt\checks1)

- `dotnet build DanceLab.sln -p:NuitrackNet=...`: успешно, 0 ошибок, 0 предупреждений (три прогона: после правок кода — после исправления коллизии — финальный).
- `dotnet test DanceLab.sln -p:NuitrackNet=...` одним вызовом: View.Tests 666/666; Core.Tests 555 пройдено, 2 пропущено (фикстуры владельца); Capture.Tests 57/57; Voice.Tests 9 пройдено, 1 пропущено (фикстура). Первый прогон: 1 провал (AttemptFlowTests, см. ход работы), второй — всё зелёное; GhostCanvasRootTests не падал ни разу.
- Регрессии с окном не запускались (их гоняет ведущий).

### Отступления от проекта

1. `AttemptFeature.cs`, одна существенная строка вне метода Stage: метод `Stage(string)` затеняет перечисление `DanceLab.Core.Flow.Stage` внутри класса (CS0119 на `stage != Stage.Play` в `OpenPauseCameraScreens` — единственное такое место в файле). Имя метода сохранено по проекту; перечисление в этом сравнении зовётся алиасом `using PlayStage = DanceLab.Core.Flow.Stage;`. Бюджет роста файла соблюдён: +12 строк кода (лимит 12).
2. `tests/DanceLab.View.Tests/AttemptFlowTests.cs` — вне списка файлов брифа: старый факт T111f3c1a падал при новой сверке координатора (его сценарий держал линзу навсегда расходящейся, вторая команда законно получала окончание). Правка минимальна: действие доводит линзу до исхода строки, у второго шага добавлена строка «тот же шаг» — смысл факта (окончание ровно один раз, дальше чисто) сохранён.
3. Папка файла снимков — `Shots/GameShots.cs`, не `Regression/GameShots.cs`, как в таблице брифа; имена строк совпали точно.

### Не подтвердил

- Grep «SetPaused|SetPreviewMode|SetCountdownRemaining» в tools/ и tests/ по букве брифа даёт не 0: `SetPreviewMode|SetCountdownRemaining` — 0 вхождений, но `SetPaused` — 14 вхождений, все на другой поверхности (IAttemptView — признак паузы игрового экрана: GameChrome.cs 2, AttemptFeature.cs 3 — объявление члена IAttemptView и два вызова game.SetPaused, AttemptFeatureTests.cs 3 — двойник вида и проверки, NoButtonTests.cs 6). К IGameChecks они не относятся; файл AttemptFeature.cs в этой задаче правится «только метод Stage», поэтому члены показа не трогались. Вхождений, связанных с IGameChecks, — 0.
- Согласованность шага с линзой в 14 из 16 мест проверена чтением кода драйверов (флаги в момент вызова); живым прогоном регрессий не подтверждена — прогоны с окном по брифу не запускаются, их гоняет ведущий. Для мест 14-15 (история 9a/9c) ступень окна PreGame подтверждена ассертами драйвера (строки 3081-3103 PreGameRegression); вызов на 3214 в живом прогоне пропускается guard'ом.

## Поправка первого контура

- (1) Метод фичи переименован `Stage` → `StagePlay` (как член IGameChecks), вызов окна — `attemptFeature.StagePlay(step)`; алиас `using PlayStage = ...` удалён, сравнение в `OpenPauseCameraScreens` возвращено к `stage != Stage.Play` — файл AttemptFeature.cs теперь не меняет прежних строк вовсе. XML-комментарий метода и комментарии MainWindow.Play.cs и GameChecks.cs обновлены под новое имя.
- (2) Слова «Staged-»/«staged-» убраны из комментариев AttemptFeature.cs, MainWindow.Play.cs, GameChecks.cs и из текста исключения: «Состояние хода, которое ставят проверки и снимки», «шаг без постановки водителем», «постановку шага ведёт AttemptFeature.StagePlay», «шаг хода попытки, поставленный водителем». Смысл тот же.
- (3) AttemptFlowTests.cs сокращён до предела: ключ Resume — локальная переменная, вторая строка таблицы — одной строкой; смысл фактов не менялся. AttemptStageTests.cs и AttemptFlowTests.cs обновлены под новое имя метода.
- Проверки: grep «Staged|staged|PlayStage|AttemptFeature.Stage|feature.Stage(|.Stage(string» по правленным файлам — 0 вхождений (единственное вхождение подстроки PlayStage — имя существовавшего факта Step_OnPlayStage_NameWithoutPrefix_OutsideStage_Empty, было до этой задачи); сборка решения — 0 ошибок, 0 предупреждений; тесты решения одним вызовом — 0 не пройдено (View.Tests 666/666, Core.Tests 555 + 2 пропущено, Capture.Tests 57/57, Voice.Tests 9 + 1 пропущено). CRLF: отчётный файл был LF — приведён к CRLF (86 строк), во всех остальных правленых файлах CRLF подтверждён (число строк с CR = числу строк).
- Строки кода после поправки: AttemptFeature.cs 1305 → 1304 (алиас удалён, больше прежних строк файл не меняет); AttemptFlowTests.cs 151 → 149 (предел 150 соблюдён); AttemptStageTests.cs 99; MainWindow.Play.cs 186; GameChecks.cs 14.

## Поправка ведущего (критик партии 22 и прогон 74, 21.12.2026)

- Число в таблице исправлено по замечанию критика: `FlowCoordinatorMismatchTests.cs` до задачи — 92 строки кода (не 90).
- Числа отчёта даны от копии на базе 93f4536 (`AttemptFeature.cs` 1304, View 666); в слитой ветке — `AttemptFeature.cs` 1308 и View 675 (вместе с T111f8k).
- Прогон ведущего с окном после влива (прогон 74): duo 124, ui 189, catalog 40, pregame 724 — отказов 0; строк flow 145, окончаний «флаги разошлись» и «окно осталось» — 0: сверка перед командой на живых прогонах расхождений не нашла. Тесты: Core 569, Capture 57, View 675, Voice 10.

