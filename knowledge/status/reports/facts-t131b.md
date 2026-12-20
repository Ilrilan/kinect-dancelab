# T131b и T132: факты для подключения выбора игрока

Ведёт: explorer (читатель). Начато 01:07 (московское время).

## A. Тик окна

- Подписка: `tools/player_trial/MainWindow.cs:2067` `timer.Tick += (s, e) => OnTick();` и `:2068` `timer.Start();`.
- Таймер: `MainWindow.cs:983` `private readonly DispatcherTimer timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(33) };` — WPF DispatcherTimer, тик в потоке интерфейса (UI-поток).
- `OnTick`: `MainWindow.Startup.cs:744-755` — `journal?.BeginTick(); try { TickCore(); } finally { journal?.EndTick(); }`.
- `TickCore` (`MainWindow.Startup.cs:758-834`), порядок вызовов:
  1. `tick++` (760)
  2. `GuardRestartClock()` (761)
  3. `WatchTrialSession()` (762)
  4. `UpdateReplayDebug()` (763)
  5. `SnapshotCapturePlane()` (764)
  6. `UpdateFloor()` (765); раз в `FloorRecalcTicks` — `RecalcFloor()` (766-769)
  7. `JournalSensor()` (771)
  8. `TrackSpeedSound()` (772)
  9. `UpdateSecondView()` (773)
  10. режим Scene: `UpdateScene(); return;` (775-779)
  11. `UpdateRitual()` (781)
  12. `UpdateGestures()` (782)
  13. `SceneDt()` (783)
  14. `StepSceneCheck(sceneDt)` (784)
  15. `StepSceneSetup(sceneDt)` (785)
  16. `UpdateScene3d()` (786)
  17. `StepTutorial(TutorialDt())` (787)
  18. `UpdateVoice()` (788)
  19. `UpdateDuoLayout()` (789)
  20. если `track == null`: `UpdateVideoFrame(ClockSeconds()); return;` (790-794)
  21. конец записи без видео → `FinishPlayback()` (800-804)
  22. `UpdateVideoFrame(t)` (806), `ghost.SetReference(track.Sample(t))` (807), второй призрак (808-821)
  23. `UpdateLive(t)` (822)
  24. `UpdateStopPoseTick(t)` (823)
  25. `UpdateStartGateTick()` (824)
  26. `UpdateZones(t)` (825-828, не в previewMode)
  27. раз в 6 тиков: `UpdateHud(t)`, `UpdateGameChrome(t)` (829-833)

Чтение `session.Latest` на тике (все в UI-потоке тика):
- `MainWindow.Ritual.cs:66` (`StepRitual`, зовётся из `UpdateRitual` → TickCore:781); `MainWindow.Ritual.cs:222` (`StepRitualDuo`)
- `MainWindow.Input.cs:392` (`NearestPoseForGestures`, из `UpdateGestures` → TickCore:782); `:483` (`GestureDuoSlotViews`)
- `MainWindow.Play.cs:112` (`UpdateLive` → TickCore:822; при вдвоём уходит в `UpdateLiveDuo`, `MainWindow.Play.cs:99`)
- `MainWindow.Duo.cs:598` (`UpdateLiveDuo`)
- `MainWindow.Scene3d.cs:178` (`UpdateScene` → TickCore:777 в режиме Scene; `UpdateScene3d` — `MainWindow.SceneSetup.cs:762`)
- `MainWindow.Journal.cs:72` (`PeopleWatch` — лямбда наблюдателя `people`); `:117` (`JournalSensor` → TickCore:771)
- `MainWindow.Capture.cs:293` (`UpdateReplayDebug` → TickCore:763)

## B. Выбор тела игроком

Определение `NearestUserId`: `MainWindow.Capture.cs:56-74` — статический, ближайший к сенсору по минимуму `Math.Abs(j.Z)` корневого сустава (`Topology.Root(trackerId)`); несколько людей — берётся один ближайший.

Таблица вызовов:
| Место | Что выбирает | Стадия/экран | Несколько людей |
|---|---|---|---|
| `MainWindow.Ritual.cs:76` (`StepRitual`) | тело для ритуала входа (поза в `ritual.Update`) | PreGame.Login, соло-вход | позы нет, подсказка «В кадре двое, пусть останется один» (Ritual.cs:70-72) |
| `MainWindow.Ritual.cs:225-232` (`StepRitualDuo`) | все тела кадра → `CollectBodySpots` → `loginSlots.Update` (Ritual.cs:236) | PreGame.Login вдвоём | каждое тело на своё место PlayerSlots |
| `MainWindow.Play.cs:119` (`UpdateLive`) | тело игрока для соло-попытки | Stage.Play соло | ближайший, остальные игнорируются |
| `MainWindow.Duo.cs:608,616` (`UpdateLiveDuo`) | тела кадра → `attemptSlots.Update` | Stage.Play вдвоём | места attemptSlots, `view.Id` → `s.TryGetUser` (Duo.cs:650) |
| `MainWindow.Input.cs:402` (`NearestPoseForGestures`) | тело для ответа «Играем вдвоём?» | Login + LoginDuoConfirmOffer | ближайший |
| `MainWindow.Input.cs:439,443,447` (`NearestPoseForGestures`) | тело жестов (не duo): `GesturePerson.Pick(ids, nearestId, gesturePersonId)` (447) | прочие экраны/игра соло | держится `gesturePersonId`, пропал — ближайший из оставшихся |
| `MainWindow.Input.cs:425` (`NearestPoseForGestures`) | тело жестов при duo: `GestureBodyIdForDuo(GestureDuoSlotViews())` (425) | duo | левое занятое место, иначе правое (Input.cs:455-469) |
| `MainWindow.Input.cs:419` (`NearestPoseForGestures`) | `loginSlots.Slots[slot].Id` — тело места при экране профилей для места | duoSlotChoosing/duoSlotCreating | тело конкретного места, нет — null |
| `MainWindow.Scene3d.cs:181` (`UpdateScene`) | `nearest` для статистики и пола | AppMode.Scene | ближайший — источник образцов пола (Scene3d.cs:190-194) |
| `MainWindow.Journal.cs:86` (`PeopleWatch`) | «ближайший» в журнале | наблюдатель | только журнал |

Поля/состояния выбора:
- `gesturePersonId`: `MainWindow.cs:861` `private int? gesturePersonId;` — «игра держится его, пока оно в кадре; выбор обновляет GesturePerson.Pick». Пишется только `MainWindow.Input.cs:447`.
- `loginSlots`: `MainWindow.cs:417` (не readonly), пересоздаётся в `ResetDuoLogin` — `MainWindow.Login.cs:88` `loginSlots = new PlayerSlots();`. Тик — `MainWindow.Ritual.cs:236` `loginSlots.Update(spots, ritualT)`. Чтения: `MainWindow.Input.cs:419`, `MainWindow.Duo.cs:282` (`run.BodyId = loginSlots.Slots[i].Id;` в `EnterDuo`).
- `attemptSlots`: `MainWindow.cs:421` `private readonly PlayerSlots attemptSlots = new PlayerSlots();`. Тики: `MainWindow.Duo.cs:542` (`StartDuoAttempt`), `MainWindow.Duo.cs:616` (`UpdateLiveDuo`). Чтение: `MainWindow.Input.cs:479` (`attemptSlots.Slots` при `stage == Stage.Play`).
- `gestureMenuSlots`: `MainWindow.cs:573` `private readonly PlayerSlots gestureMenuSlots = new PlayerSlots();` — тела кадра на экранах до трека; тик `MainWindow.Input.cs:485` (`GestureDuoSlotViews`, когда stage != Play).

`PlayerSlots` (ядро): `src/DanceLab.Core/Play/PlayerSlots.cs:81-192` — занятое место держит Id тела (правило 1, :110-114), пустое место берёт свободное тело своей стороны (:158-183), оба пустые и тел ≥2 — два ближайших по Z (:133-155).

## C. Жизненный цикл профиля

Хранилище: окно держит `profiles` типа `ProfileStoreState` — `src/DanceLab.Core/Profiles/ProfileStoreState.cs:16-30`: `CurrentId` и `Current` — только для чтения, задаются конструктором `ProfileStoreState(profiles, currentId)`. Отдельного поля `profiles.Current = ...` нет; Current меняется пересозданием объекта.

Назначение текущего (`new ProfileStoreState(list, id)`):
- `MainWindow.Profiles.cs:63` — создание профиля для левого места вдвоём (slot==1 сохраняет CurrentId, иначе новый Id)
- `MainWindow.Profiles.cs:80` — `CreateProfile` соло: новый профиль становится текущим
- `MainWindow.Profiles.cs:88` — `EditProfile` (CurrentId сохраняется)
- `MainWindow.Profiles.cs:133` — `SelectProfile`: выбранный Id становится текущим
- `MainWindow.Profiles.cs:142` — `DeleteProfile` (CurrentId сохраняется)
- `MainWindow.Duo.cs:302` — `EnterDuo`: мерки правого дописаны, CurrentId сохранён (правый текущим не становится, комментарий Duo.cs:297)
- `MainWindow.Duo.cs:894` — `EnterAs(profile, measures)`: `profiles = new ProfileStoreState(list, updated.Id);` — вход узнанного/выбранного
- `MainWindow.Duo.cs:910` — `FinishRemeasure`: CurrentId сохранён

Сброс/смена последствий: `ApplyProfiles` (`MainWindow.Profiles.cs:148-171`) — `SaveProfiles()`, `preGame.SetProfiles(profiles)`, при смене `CurrentId` против `appliedProfileId` — `ResetBodyCalibration()` (:152-157). `appliedProfileId`: `MainWindow.cs:906`, стартовое значение `MainWindow.Startup.cs:109`.

События: явных C#-событий на смену Current не нашёл (поиск ProfileChanged/event в tools/player_trial и src/DanceLab.Core — только watchers журнала `RegisterJournalWatchers`, `MainWindow.Journal.cs:40-64`). Обновления идут явными вызовами `preGame.SetProfiles` и `UpdateDuoLoginPanel`.

Связь профиля с местом вдвоём:
- `duoSlotProfiles`: `MainWindow.cs:446` `private readonly UserProfile?[] duoSlotProfiles = { null, null };`
- закрепление: узнавание — `MainWindow.Ritual.cs:294` (`duoSlotProfiles[i] = duoRitualMatch[i].Profile;`), «Это я» — `MainWindow.Duo.cs:361`, выбор с экрана — `MainWindow.Profiles.cs:105`, создание — `MainWindow.Profiles.cs:66`
- сброс: `MainWindow.Login.cs:99-100` (`ResetDuoLogin`)
- тело места: `MainWindow.Duo.cs:282` `run.BodyId = loginSlots.Slots[i].Id;` — в `EnterDuo`, до `ResetDuoLogin()` (:307)

Ритуал «три счёта» и мерки:
- фаза Done/TimedOut обрабатывается в `MainWindow.Ritual.cs:138-165`: `ritualFinished = true; ritualMeasures = lastRitualState.Measures;` (:140-141)
- действительность мерок — паттерн `Measures is { IsValid: true }` (Ritual.cs:155, Duo.cs:284, Duo.cs:888, Duo.cs:907, Duo.cs:929)
- `ritualMeasures`: объявление в MainWindow.cs (найти), пишется только Ritual.cs:141, сброс Ritual.cs:183 (`ritualMeasures = null;` при TimedOut-рестарте) и Ritual.cs:142-146 ветка remeasure
- окно узнаёт о входе: `EnterAs` зовётся из `MainWindow.Ritual.cs:173` (автовход после GreetHoldSec) и из `EnterSolo`/`EnterDuo`
- `LoginMeasures()` — `MainWindow.Duo.cs:927-932`: мерки отдают профилю при создании/выборе со входа после ритуала (`ritualFinished && ritualMeasures is { IsValid: true }`)

## D. Возврат в начало

Методы с возвратом на экран входа или в начало:

- `ShowLogin` — `MainWindow.Login.cs:62-80`. Сбрасывает: `ritual.Reset()`, `ritualT=0`, `leaderT=0`, `ritualFinished=false`, `ritualFrozen=false`, `ritualMatch` нулевой, `ritualMeasures=null`, `lastRitualState=Waiting` (64-74); `ResetDuoLogin()` (75) — места (`loginSlots = new PlayerSlots()`, Login.cs:88), счёты и закрепления мест (`duoSlotProfiles` null, Login.cs:99-100). Текущий профиль НЕ сбрасывает. Вызовы: `MainWindow.Startup.cs:126,137,143,161,208,320,341,354` (пути запуска), `MainWindow.cs:1927` («Перезаписать мерки» на профиле, `preGame.RitualRequested`).
- `BackToLibrary` («К трекам») — `MainWindow.Card.cs:173-194`. Сбрасывает попытку: `AppendAttemptsForAll(done: false, ...)` (175), `startGate=false` (176), `previewMode=false` (178), меню паузы и экраны ракурсов закрыты (180-181), отсчёт остановлен (184), носители на паузу (185-187). Ведёт в `preGame.Show(PreGameScreen.Menu)` + `ShowPreGame(true)` (192-193). Профили и места входа не сбрасывает. Вызовы: `MainWindow.cs:1984` (`game.BackClick`, «К трекам»), `:1994` (`game.PauseBackClick`), `:1439` (кнопка закрытия финала), `:1900` (`PreviewDoneLibrarySelected`), `MainWindow.Play.cs:963` (`FinalToTracks`), голос `VoiceAction.ToTracks` на паузе — `MainWindow.Input.cs:812` и на финале `:818`.
- `RestartFromZero` — `MainWindow.Play.cs:983` («Сначала», клавиша R — MainWindow.cs:2043): рестарт попытки, из Play не выходит.
- `GoBack` шапки — `PreGameChrome.Navigation.cs:264-…`: `Show(PreGameScreen.Menu)` для Styles/SceneCheck/SceneParams/Settings/SceneSetup/Scene3d/Stub/Tutorial (268-292); голос «назад» ведёт туда же — `MainWindow.Input.cs:796-798` (`VoiceAction.Back` → `preGame.GoBack()`).
- Подпись «‹ Главное»: `PreGameChrome.Navigation.cs:529` (`BackButtonText`, случаи 521-528: Styles, Tutorial, SceneCheck, SceneParams, Settings, SceneSetup, Scene3d, Stub) и `:537-538` (Profiles при `ProfileReturnScreen == Menu`). Диспетчеризация нажатия: `PreGameChrome.Navigation.cs:270-271` (комментарий к строкам таблицы) и реестр `actions.Register("HeaderBack", step => preGame.GoBack())` — `MainWindow.Input.cs:623`.

Методов с именами `ChangeProfile`, `ReturnTo`, `ExitTo`, `ResetToStart` — не нашёл (grep по tools/player_trial, включая MainWindow*.cs и PreGameChrome*.cs; совпадений нет).

`PlayerFlow.Table` и `PreGame.Login`:
- Строк, ведущих В `S(PreGameScreen.Login)`, в таблице нет: Login встречается только как состояние-источник с мостами в себя — `PlayerFlow.Screens.cs:20-22`: `(Confirm, S(PreGameScreen.Login), "LegacyHeadYes")`, `(Cancel, S(PreGameScreen.Login), "LegacyHeadNo")` (комментарий PlayerFlow.cs:16: «Login стал ключом — его Confirm и Cancel ведут в то же состояние»).
- Из корня Play: `PlayerFlow.Play.cs:19-21` — единственная строка `(Cancel, PlayRoot, "LegacyShake")`, цель = тот же PlayRoot. Пути из `Play` в начало в таблице нет; действие `LegacyShake` (`MainWindow.Input.cs:595-613`) при паузе зовёт `ResumeFromPause`, состояние не меняет.
- Действие `ShowMenu` (`MainWindow.Input.cs:627`) ведёт в Menu из Styles/SceneParams/Scene3d/Settings/Stub по строкам `PlayerFlow.Screens.cs:24,44,47,50,90`.
- Состояние окна для координатора снимается линзой `ReadFlowState` — `MainWindow.Input.cs:563-566`: `stage == Stage.Play ? FlowState.Play(string.Empty) : FlowState.PreGame(preGame.CurrentScreen)`.

## E. Пол (floorYm)

- Поле: `MainWindow.cs:1171` `private double floorYm;  // итоговый пол сцены: FloorY трекера или ankleFloorYm`. (Отдельное `floorYm` в `SceneCanvas.cs:86` — собственное поле холста рисования, не окна.)
- `TrackFloorY` — `MainWindow.Scene3d.cs:102-108`: `lock (floorYSync) { rawFloorY = f.FloorY; }`. Вызывается как обработчик `created.Source.FrameReceived += TrackFloorY;` — `MainWindow.Capture.cs:348`; отписки `:391`, `:435`. Поток — поток трекера: `KinectPoseSource.OnBodyFrame` → `FrameReceived` (KinectPoseSource.cs:249-331, 331); комментарий PlayerSession.cs:16 «обработчики приходят на потоках трекера».
- Читает/пишет `floorYm` только `UpdateFloor` (`MainWindow.Scene3d.cs:116-143`) — тик окна, UI-поток (TickCore:765): трекер-пол со сглаживанием 0.3 (:131-134), иначе лодыжки из `RecalcFloor` (:82-97, раз в `FloorRecalcTicks`, TickCore:766-769). Сброс: `ResetBodyCalibration` — `MainWindow.Play.cs:249` `floorYm = 0;` (плюс `rawFloorY = null` под замком :240-243); вызовы `MainWindow.Capture.cs:92` (смена трекера) и `MainWindow.Profiles.cs:156` (смена текущего профиля).
- `BodyMeasures.FromPose` в окне не зовётся: grep по tools/player_trial — 0 вхождений; в ядре только `src/DanceLab.Core/Profiles/RitualTracker.cs:175` (`measures = BodyMeasures.FromPose(pose, floorYm);`) и `src/DanceLab.Core/Profiles/RitualDemo.cs:67`. Подтверждено.
- `MainWindow.Ritual.cs:46`: `var floor = ritualDemo ? 0.0 : floorYm;` (StepRitual) — подтверждено; `MainWindow.Ritual.cs:207`: та же строка (StepRitualDuo) — подтверждено.

## F. Лицо (T132)

- `TryReadFaceAngles` — `tools/player_trial/PlayerSession.cs:157-185`, `internal static`, сигнатура `(SkeletonFrame? frame, out double yawDeg, out double pitchDeg)` — параметра «номер тела» нет, работает на весь кадр.
- Правило «углы только при одном человеке» живёт здесь же: `PlayerSession.cs:161` `if (frame == null || frame.Users.Count != 1) { return false; }` + doc-комментарий :152-156 («истинно только когда в кадре ровно один человек и сцена несёт faceTracked = true…»). Второе место с тем же ограничением — источник Kinect: `KinectPoseSource.cs:287-290` `if (faceSource != null && users.Count == 1 && …) { faceSource.TrackingId = body.TrackingId; }` — лицо Kinect привязывается к единственному телу в кадре; при двух телах TrackingId не переключается.
- Запись углов: `PlayerSession.OnSkeleton` — `PlayerSession.cs:227-232`: `faceValid = TryReadFaceAngles(f, out faceYaw, out facePitch);` под общим `lock (sync)` на потоке трекера.
- Выдача окну: `TryGetUser(id, ...)` — `PlayerSession.cs:119-136`: при `faceValid` углы подмешиваются в позу любого запрошенного тела: `pose = pose.WithHeadAngles(faceYaw, facePitch);` (:129-132). Отдельной выборки «тела для лица» по слотам нет: лицо кадровое, не персональное; номер тела игрока в `TryReadFaceAngles` передать некуда (сигнатура без тела), при одном человеке в кадре углы и так принадлежат ему.
- Источник лица Kinect: `PlayerSession.Create` — `PlayerSession.cs:80-82`: `var k = new KinectPoseSource("viewer") { EnableFace = true };` (nuitrack-ветка лица не создаёт). `EnableFace` — `KinectPoseSource.cs:55`; результат пишется в `Scene.Other` каждого кадра: faceTracked/faceLookingAway/faceEngaged + при fresh faceYawDeg/facePitchDeg — `KinectPoseSource.cs:313-328` (fresh = пользователи есть и лицо трекалось не позже 0,5 с, :318). Порог «ненулевой кватернион» — `KinectPoseSource.cs:241`.
- Nuitrack: поле faceValid в PlayerSession заполняется только через TryReadFaceAngles по Scene.Other; nuitrack-источник эти ключи не пишет (проверка: grep faceTracked в src/DanceLab.Capture.Nuitrack — совпадений нет).

Отчёт завершён 01:11 (московское). Разделы A-F заполнены; T131a (src/DanceLab.Core/Play/PlayerPicker.cs) по брифу не читался.
