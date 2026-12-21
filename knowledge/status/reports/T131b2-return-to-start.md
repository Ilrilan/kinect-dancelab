# T131b2. Окно: возврат в начало, когда в центре появился другой человек

## Ход работы

- 05:36 — бриф прочитан, отчётный файл создан. Прочитаны FlowCoordinator.cs, MainWindow.Login.cs (область входа), RecordCardFeature.cs (BackToLibrary), MainWindow.Card.cs (пересылки), MainWindow.Capture.cs (UpdatePlayerPicker), facts-t131b.md (разделы C, D), спеки trial-scene-players.md (S131, «Возврат в начало») и trial-debug-journal.md (строка flow, NoteProgram), PlayerPicker.cs (NewcomerId), MainWindow.Profiles.cs (ApplyProfiles — пересылка в ProfilesFeature).
- 05:37 — сессия прервана (лимит тарифа), возобновлена. Дочитаны LoginFeature.cs (ShowLogin сбрасывает ритуал и места, текущий профиль не трогает), ProfilesFeature.cs (ApplyProfiles: Save, SetProfiles, ResetBodyCalibration при смене текущего, ApplyKnownBuilds), ReadFlowState (MainWindow.Input.cs:558), FlowCoordinatorTests.cs (шаблон теста), PreGameRegression.cs (голова и хвост: шаги, журнал, контроль «окно осталось»), FlowModel.cs (FlowState.Name), ProfileMatcher (порог KnownAt 0,50; «+15 см роста» даёт сходство ~0,0001 — совпадения нет), DemoProfiles («Аня»: 1,68/0,36/0,30/0,54/0,85/0,49/165), SessionJournal (Reason/Unexplained: смена экрана без Reason получает причину «auto» и роняет шаг регрессии «необъяснённых смен 0» — поэтому ReturnToStart ставит Reason).
- 05:39 — правки внесены по всем пяти пунктам брифа; сборка решения: 0 ошибок, 0 предупреждений (первая сборка поймала CS0131 на `s?.FaceBodyId = …` — заменено на явную проверку `if (s != null)`).
- 05:40 — тесты решения одним вызовом: зелёные (460+491+57+9 пройдено, 0 не пройдено); повторный прогон `--no-build` — 0 не пройдено; новые PlayerReturnTests — 3 из 3.

## Итог

### Сделал (по пунктам брифа, с file:line)

1. **NoteProgram** — `tools/player_trial/Flow/FlowCoordinator.cs:38` (метод `NoteProgram(FlowState from, FlowState to, string reason)`): пишет строку `flow` «<откуда>.Name → <куда>.Name; Program; <причина>» через `journal?.Note("flow", …)` (строка 41); таблицу не спрашивает, `machine` не трогает, окончания «окно осталось» нет.
2. **ReturnToStart** — `tools/player_trial/MainWindow.Login.cs:117` (`private void ReturnToStart(string reason)`):
   - запоминает `from = ReadFlowState()` (линза состояния окна, MainWindow.Input.cs:558) до любых сбросов;
   - `stage == Stage.Play` — `journal?.Reason(...)` и `BackToLibrary()` (пересылка `MainWindow.Card.cs:34` в `RecordCardFeature.BackToLibrary`, `Features/RecordCardFeature.cs:404`): тот же код сброса попытки, что «К трекам»; общий код не выделялся — пересылка зовётся как есть, поведение «К трекам» не меняется;
   - сброс профиля: `profiles = new ProfileStoreState(profiles.Profiles, null)` (текущего нет, список остаётся) и `ApplyProfiles(openLibrary: false)` — он пишет хранилище, снимает калибровку тела (ResetBodyCalibration при смене текущего) и заново задаёт сложения пикеру — их станет ноль (правило входа);
   - `ShowLogin()` (пересылка строки 98 в `LoginFeature.ShowLogin`, `Features/LoginFeature.cs:246`): ритуал «три счёта» с начала, места входа и закрепления вдвоём сброшены (ResetDuoLogin, там же `host.ApplyKnownBuilds` — сложения точно ноль);
   - `coordinator.NoteProgram(from, ReadFlowState(), reason)` (строка 130).
   - По размещению: по смыслу метод мог бы переехать в фичу входа (LoginFeature), но файл фичи не входит в список «файлы (только эти)» брифа, поэтому тело оставлено в файле области `MainWindow.Login.cs`, как и сказано в брифе (пункт 2); пересылки-члены окна (BackToLibrary, ApplyProfiles, ShowLogin) зовутся как есть.
3. **Проверка новичка и подмена кадров** — `tools/player_trial/MainWindow.Capture.cs`:
   - поле `playerPickerFeed` (строка 83): не null — `UpdatePlayerPicker` подаёт его вместо людей кадра, время даёт прогон аргументом; поле `returningToStart` (строка 87) — предохранитель от повторного входа (true только пока возврат выполняется, try/finally);
   - `UpdatePlayerPicker(double? tSec = null)` (строка 97; вызов из TickCore без аргумента не менялся — `MainWindow.Startup.cs:771`): после `playerPicker.Update(...)` — строки 124-131 (gesturePersonId и `s.FaceBodyId` при живой сессии) — проверка строк 133-146: `NewcomerId != null && !returningToStart` → `ReturnToStart("новичок в центре, человек <id>")`; после возврата сложения пустые, и NewcomerId обнуляется сам (SetKnownBuilds при ApplyKnownBuilds / следующий Update).
   - Причина журнала: ReturnToStart ставит `journal?.Reason("возврат в начало: " + reason)` перед сменой экрана — иначе смена экрана пишется наблюдателем с причиной «auto» и роняет строгий шаг регрессии «необъяснённых смен 0».
4. **Шаг регрессии** — `tools/player_trial/Regression/PreGameRegression.cs:3541-3600` (перед «последним шагом» — журнальной сводкой). Текст шага:
   - настройка: `preGame.Show(Styles)`, `SelectProfile(«Аня»)` (сложение пикеру задано через ApplyProfiles → ApplyKnownBuilds), `Assert(profiles.Current != null)`, снова `Show(Styles)`; `taller` = мерки «Ани» с ростом +0,15 м (остальные числа те же);
   - (а) `playerPickerFeed = { PersonAt(401, глубина 2,5, X = 0, Y = 1,0, мерки профиля) }`, тики `UpdatePlayerPicker(t)` с шагом 1/30 с до 1,2 с — `Assert(playerPicker.PlayerId == 401)`;
   - (б) в кадре только `PersonAt(402, 2,5, X = 0, Y = 1,0, taller)`, время +1,6 с (перескок окна потери игрока `PlayerLostSec` 1,5 с), затем человек стоит 5,5 с (> `NewcomerSec` 5,0) — после последнего тика `Assert(CurrentScreen == PreGameScreen.Login)`, `Assert(profiles.Current == null)`, при `opts.Journal` — в журнале есть строка `flow` с «→ PreGame.Login; Program;»;
   - (в) контроль: тот же человек 402 в стороне (X = 1,2) ещё 5,5 с — `Assert(CurrentScreen == PreGameScreen.Login)` (не изменился);
   - в конце шага `playerPickerFeed = null`.
   - Отклонение от буквы брифа, по букве контракта ядра: «стоит 5,5 с» от первого появления человека у пикера не сходится — счёт новичка (`UpdateNewcomer`) начинается только после потери игрока, а потеря требует 1,5 с (`PlayerLostSec`), то есть нужно ≥ 6,5 с. Прогон двигает время сам (аргумент `tSec` по брифу), поэтому шаг перескакивает окно потери (+1,6 с), а непрерывное стояние человека — честные 5,5 с.
5. **Тесты без окна** — `tests/DanceLab.View.Tests/PlayerReturnTests.cs` (новый файл, 3 факта): `NoteProgram_WritesProgramFlowLine_MachineUntouched` — точный текст «Play → PreGame.Login; Program; новичок в центре, человек 401», без «окно осталось», машина в прежнем состоянии; `NoteProgram_BetweenPreGameScreens_ExactLine` — «PreGame.Styles → PreGame.Login; Program; …»; `NoteProgram_NullJournal_NoExceptions`. `ReturnToStart` без окна не зовётся (окно WPF, метод закрытый) — проверен только NoteProgram; видимое поведение возврата осталось на шаг регрессии.

### Что сбрасывает возврат (состояние — до — после)

| Состояние | До | После |
|---|---|---|
| Попытка (`stage == Stage.Play`) | идёт (видео, отсчёт, стартовые ворота) | сброшена «К трекам»: попытка дописана в историю, носители на паузе, экран Menu, ступень PreGame (при шаге со ступени PreGame ветка не выполняется) |
| Текущий профиль | выбран (`CurrentId` = id) | нет (`CurrentId = null`); список профилей остаётся |
| Калибровка тела | по игроку | снята (`ResetBodyCalibration` в ApplyProfiles при смене текущего) |
| Сложения пикера (`SetKnownBuilds`) | мерки игрока (соло) или обоих (вдвоём) | пустой список — правило входа |
| Закрепления мест вдвоём (`duoSlotProfiles`) | закреплены | null (ShowLogin → ResetDuoLogin) |
| Экран и ритуал | любой / счёт шёл | `PreGame.Login`: ритуал «три счёта» с начала, места входа пустые |
| Автомат состояний (`FlowMachine`) | как был | не меняется — строк таблицы в начало нет; переход записан `NoteProgram` («…; Program; …») |

### Прогнал

- `dotnet build C:/work/dancelab-wt/t131b2/DanceLab.sln -v q -nologo -p:NuitrackNet=…` — **0 ошибок, 0 предупреждений**.
- `dotnet test C:/work/dancelab-wt/t131b2/DanceLab.sln -p:NuitrackNet=…` (одним вызовом) — **0 не пройдено**: DanceLab.View.Tests 460 пройдено (включая 3 новых), DanceLab.Core.Tests 491 (2 пропущено — существующие SKIP), DanceLab.Capture.Tests 57, DanceLab.Voice.Tests 9 (1 пропущено).
- Повторный прогон `dotnet test <копия>/DanceLab.sln --no-build -p:NuitrackNet=…` — **0 не пройдено** по всем четырём проектам.
- Фильтр по новым тестам: PlayerReturnTests — **3 из 3 пройдено**.

### Не подтвердил / проблемы

- **`--regress pregame` целиком не запускался** — по брифу регрессии с окном не запускать (прогонит ведущий с `--journal`). Числа шага рассчитаны по коду пикера (потеря 1,5 с → новичок 5,0 с; сходство «+15 см роста» ≈ 0,0001 < 0,50; сходство точных мерок = 1), но на живом прогоне не подтверждено.
- **Ветка `stage == Stage.Play` внутри ReturnToStart** (сброс попытки «К трекам») шагом регрессии не проходит: шаг идёт со ступени PreGame (регрессия возвращается на PreGame к строке 2968). Код ветки — прямой вызов существующей `BackToLibrary()`, поведение которой не менялось; на живой сцене из игры не проверено.
- Журнальная часть шага (строка `flow` с «Program») при `--journal` не подтверждена прогоном: проверка в шаге написана по формату строки из FlowCoordinator.NoteProgram, сам формат покрыт юнит-тестами 3 из 3.
