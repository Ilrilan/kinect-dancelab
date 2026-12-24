# T111f4, разведка 5: состояния экрана входа (соло и вдвоём) (25.12.2026)

Назначение: факты для проектного решения контракта T111f4 о состоянии входа по местам (`specs/player/trial-architecture.md`, правило «Вход вдвоём»): модель ритуала в ядре, поля состояния входа с писателями и читателями, девять различимых ситуаций ряда кнопок входа, ход входа вдвоём по местам. Правило ответов мест (читается в `src/DanceLab.Core/Play/DuoLoginAnswers.cs`) разведчик не читал, его ведущий читает отдельно. Дополняет `facts-t111f4-login-profiles.md`. Собрано исполнителем-разведчиком (только чтение кода) 25.12.2026 в основной папке (4cf5435). Итог разведчика: семь фаз ритуала и пороги узнавания (KnownAt 0,50, SuggestAt 0,15); все поля входа с писателями и читателями (в том числе читатели duoSoloAsked, которых прежняя разведка не нашла: хранилище во фичи профилей); методы входа по чтению, записи и показу; ключ ряда кнопок из семи значений и ситуации S1-S9; все тексты входа вдвоём; вход вдвоём по местам (вопрос «войти одному», подтверждение «Играем вдвоём?», два, одно и ноль закреплённых мест, потеря тел). Поправки к брифу: поля duoLoginOn, loginDuoCreateMode и duoHeaderOn объявлены в PreGameChrome.cs, а не в PreGameChrome.Login.cs; RestartDue не метод, а исход шага ритуала. Не прочитано разведчиком: `tools/player_trial/Login/DuoLogin.cs` и `LoginRitual.cs` (лимит файлов), тела установщиков шапки и обработчики событий вида; тесты только по именам. Ведущий принял отчёт как собрание фактов; сверка формулировок с кодом делается при написании подпунктов. Ниже отчёт разведчика.

# T111f4, разведка: состояния экрана входа (соло и вдвоём)

## Подтверждено

### 1. Модель ритуала в ядре

- RitualState, кадр ритуала: Phase, Count (1 «в стороны», 2 «вверх», 3 «вниз», иначе 0), Progress01 (доля удержания фазы 0..1), Measures (в Done медиана «в стороны», в TimedOut медиана стойки, иначе null), ShoulderElevDeg, FullyVisible. src/DanceLab.Core/Profiles/RitualState.cs:6-31.
- Исходы ритуала: терминальные фазы Done и TimedOut, держатся до Reset. RitualTracker.cs:71-83.
- TimedOut: таймаут от первого появления человека TimeoutSec = 30 c (RitualTracker.cs:45), пропусками кадров не сбрасывается (RitualTracker.cs:111-114). Уход человека дольше GraceSec = 0.5 c: полный сброс в Waiting (RitualTracker.cs:88-98). Мерок в TimedOut нет без MinMeasures = 5 образцов стойки (RitualTracker.cs:48).
- Профиль найден и сходство ниже порога: ритуал всё равно Done, профиль не узнан решается порогами.
- ProfileMatch: поля Profile (UserProfile?, может null) и Similarity 0..1. ProfileMatcher.cs:7-19.
- Пороги: KnownAt = 0.50 (автоматический вход), SuggestAt = 0.15 (предложить профиль). ProfileMatcher.cs:25,28. Правило «узнан»: ProfileMatcher.IsKnown = match не null, Profile не null, Similarity >= KnownAt. ProfileMatcher.cs:38-41.
- Кто читает пороги (grep src+tools+tests, без ProfileMatcher.cs): IsKnown: tools/player_trial/Login/DuoLogin.cs:170; Login/LoginRitual.cs:177; Login/DuoLoginText.cs:44,66,96,178. KnownAt числом: MainWindow.Duo.cs:459 и MainWindow.Startup.cs:222 (демо-совпадение, середина порогов); PreGameChrome.Login.cs:644 (known), 645 (suggest); Regression/DuoRegression.cs:679; Regression/PreGameLoginRegression.cs:101-102,214; Regression/PreGameRitualProfilesRegression.cs:132; src/DanceLab.Core/Play/PlayerPicker.cs:56 (PlayerBuildMatchAt = KnownAt). SuggestAt числом: PreGameChrome.Login.cs:645; Regression/PreGameRitualProfilesRegression.cs:132; tests/DanceLab.Core.Tests/ProfileTests.cs:272; ещё середина порогов в тестах вида (KnownAt+SuggestAt)/2: DuoLoginTextTests.cs:135,148,161; FlowLoginButtonsTests.cs:39; LoginFeatureTests.cs:148,151,171,241; LoginRowStabilityTests.cs:105; LoginPanelFitsTests.cs:181; GestureHeadTests.cs:174.
- Исходы шага счёта (LoginRitualOutcome, потребление в LoginFeature): RemeasureFinished и Finished (LoginFeature.cs:371-391), GreetReady, вход сам по истечении GreetHoldSec (LoginFeature.cs:392-397), RestartDue, полный сброс (LoginFeature.cs:398-408).
- RitualLeader.StepAt: счёт 1 «в стороны» от StanceEndSec (1.0 c) до OutHoldEndSec, 2 «вверх» до UpHoldEndSec, 3 «вниз» до DurationSec, иначе 0 и пустая подпись. RitualLeader.cs:103-121. LeaderHoldSec = holdSec + 0.5 (RitualLeader.cs:54).

### 5. Тексты DuoLoginText.cs (все, с условиями)

- Кнопки места DuoSlotButtonsFor(finished, pinned, match), DuoLoginText.cs:27-45: счёт не окончен -> None; закреплённый профиль есть -> Solo; match.Profile == null -> Choose; сходство >= KnownAt -> Solo, иначе Confirm.
- Вид места DuoPlaceKindFor, DuoLoginText.cs:49-67: не окончен -> Counting; закреплён -> Profile; match.Profile == null -> NoMatch; >= KnownAt -> Profile, иначе Suggest.
- Строка места DuoLineText, DuoLoginText.cs:72-123. Префикс «Слева: » (side 0) или «Справа: ». Счёт окончен: soloAsked -> «войти одному? Кивните, да, покачайте, нет»; закреплённый -> имя профиля; match.Profile == null -> «выберите профиль»; >= KnownAt -> имя; иначе «похоже, вы Имя». Счёт не окончен: позы места нет -> «встаньте на место»; фаза Settle -> «отойдите на шаг назад» если LoginRitualRule.LegsMissing(pose), иначе «повторяйте за призраком»; Count > 0 -> «счёт N из 3»; иначе «повторяйте за призраком».
- SimilarityLine: «сходство место 0,00» (формат 0.00). DuoLoginText.cs:170-171.
- RecognitionLine: «узнавание: место профиль ИМЯ сходство X → узнан/не узнан», решение через IsKnown. DuoLoginText.cs:175-178.
- Константы (DuoLoginText.cs:180-183): NoSensorHeading «Сенсор не подключён»; NoSensorNote «Выберите профиль, чтобы смотреть треки без оценки. Для оценки подключите сенсор и запустите окно заново»; DuoHeading «Вход вдвоём: повторяйте за призраком оба»; AnswerHint «Отвечайте головой за своё место. Кивок, да: это вы, новый профиль, играть вдвоём. Покачивание, нет: выбрать профиль, спросить „войти одному“».
- PanelHeading(noSensor): без сенсора NoSensorHeading, иначе DuoHeading. DuoLoginText.cs:186.
- PanelNote(noSensor, anyFinished): без сенсора NoSensorNote; иначе AnswerHint если хоть одно место закончило счёт, иначе пусто. DuoLoginText.cs:189.
- DuoOfferFor(people, soloDone, declined, noRemeasure), DuoLoginText.cs:193-206: people < 2 -> (false,false), вопрос и «Войти вдвоём» скрыты; soloDone -> (true,false), «Войти вдвоём» рядом с кнопками результата, вопроса нет; declined -> null, ничего не менять; иначе (false, noRemeasure), вопрос показывается без самопереключения входа.

### 7. duoSoloAsked, где читается

- Хранилище: поле фичи профилей ProfilesFeature.cs:95 «internal readonly bool[] duoSoloAsked = { false, false }». Окно пробрасывает: MainWindow.cs:463 «private bool[] duoSoloAsked => Profiles.duoSoloAsked», MainWindow.Login.cs:74 «bool ILoginHost.DuoSoloAsked => duoSoloAsked», LoginFeature.cs:103 «duoSoloAsked => host.DuoSoloAsked».
- Читатели: LoginFeature.cs:523,527 (текст строки места DuoLineText), LoginFeature.cs:544,545 (DuoPlaceState перед решением ответа), LoginFeature.cs:571 (при «нет» без места проверка, был ли вопрос). Тест: tests/DanceLab.View.Tests/ProfilesFeatureTests.cs:128.
- Пишут false: LoginFeature.cs:187-188 (ResetDuoLogin), LoginFeature.cs:473 (закрепление из Pin в StepRitualDuo), LoginFeature.cs:643 (AcceptDuoSlot), ProfilesFeature.cs:167 (CreateProfile для места), ProfilesFeature.cs:206 (SelectProfile для места). Пишут true: LoginFeature.cs:557 (действие AskSolo в ApplyDuoAnswer).


### RitualPhase, все значения

- Waiting (человека нет или не начат), Settle (стойка), ArmsOut (1-й счёт), ArmsUp (2-й), ArmsDown (3-й), Done (завершён, держится до Reset), TimedOut (таймаут, держится до Reset). src/DanceLab.Core/Profiles/RitualPhase.cs:7-25.

### 2. Поля состояния входа (тип, объявление, кто пишет, кто читает)

- duo: bool. Окно MainWindow.cs:401 «private bool duo;». Через ILoginHost MainWindow.Login.cs:52, свойство фичи LoginFeature.cs:81.
  Пишут: MainWindow.Duo.cs:478 (EnterDuo: true), LoginFeature.cs:613 (EnterSolo: false), LoginFeature.cs:678 (StartDuoDemo: true).
  Читают: MainWindow.Duo.cs:74 (DuoAttemptOn = duo && playersCount == 2), LoginFeature.cs:671 (SetPlayersCount: SetPlayersSwitch(duo, playersCount)).
- playersCount: int, старт 1. MainWindow.cs:404. MainWindow.Login.cs:53, LoginFeature.cs:82.
  Пишут: MainWindow.Duo.cs:479 (EnterDuo: 2), LoginFeature.cs:614 (EnterSolo: 1), LoginFeature.cs:670 (SetPlayersCount: count == 2 ? 2 : 1), LoginFeature.cs:679 (StartDuoDemo: 2).
  Читают: LoginFeature.cs:617 (EnterSolo: SetPlayersSwitch(false, playersCount)), LoginFeature.cs:683 (StartDuoDemo), MainWindow.Duo.cs:74 (DuoAttemptOn).
- duoSlotChoosing: int?. Хранилище ProfilesFeature.cs:89; окно MainWindow.cs:454 (=> Profiles.duoSlotChoosing); MainWindow.Login.cs:75; LoginFeature.cs:104.
  Пишут: LoginFeature.cs:652 (OpenDuoSlotProfiles: 0 или 1), LoginFeature.cs:185 (ResetDuoLogin: null), ProfilesFeature.cs:201 (SelectProfile: null), ProfilesFeature.cs:299 (CloseProfiles: null).
  Читают: ProfilesFeature.cs:199 (SelectProfile: duoSlotChoosing is int slot, закрепление за местом).
- duoSlotCreating: int?. ProfilesFeature.cs:91; MainWindow.cs:457; MainWindow.Login.cs:76; LoginFeature.cs:105.
  Пишут: LoginFeature.cs:661 (OpenDuoSlotNewProfile: 0 или 1), LoginFeature.cs:186 (ResetDuoLogin: null), ProfilesFeature.cs:159 (CreateProfile: null), ProfilesFeature.cs:300 (CloseProfiles: null).
  Читают: ProfilesFeature.cs:157 (CreateProfile: duoSlotCreating is int slot, создание для места).
- duoSlotProfiles: UserProfile?[] = { null, null }. ProfilesFeature.cs:93; MainWindow.cs:451; MainWindow.Login.cs:73; LoginFeature.cs:102.
  Пишут: LoginFeature.cs:182-183 (ResetDuoLogin: null), LoginFeature.cs:472 (StepRitualDuo: tick.Pin[i] при JustFinished), LoginFeature.cs:642 (AcceptDuoSlot), ProfilesFeature.cs:166 (CreateProfile для места), ProfilesFeature.cs:205 (SelectProfile для места).
  Читают: LoginFeature.cs:523-531 (UpdateDuoLoginPanel: строки, кнопки, playVisible на 531 = оба != null), LoginFeature.cs:544-545 (ApplyDuoAnswer: DuoPlaceState), LoginFeature.cs:611 (EnterSolo), MainWindow.Duo.cs:474-485 (EnterDuo: профили и имена мест), MainWindow.Duo.cs:514 (условие EnterAs(left)).
- duoSoloAsked: bool[] = { false, false }. ProfilesFeature.cs:95; MainWindow.cs:463; MainWindow.Login.cs:74; LoginFeature.cs:103. Подробно в разделе 7.
- duoConfirmDeclined: bool, старт false. MainWindow.cs:420. MainWindow.Login.cs:77; LoginFeature.cs:106.
  Пишут: MainWindow.Flow.Login.cs:96 (DeclineDuoConfirm: true), LoginFeature.cs:190 (ResetDuoLogin: false), LoginFeature.cs:301 (SwitchLoginMode: false), LoginFeature.cs:280 (ApplyLoginPeople: false при people < 2).
  Читают: LoginFeature.cs:272 (ApplyLoginPeople: DuoOfferFor(people, soloDone, duoConfirmDeclined, remeasureProfileId == null)).
- ritualMatch: ProfileMatch = new ProfileMatch(null, 0.0). Окно MainWindow.cs:375; вид держит свою копию PreGameChrome.cs:868, обновляется SetRitual (PreGameChrome.Login.cs:352-361). MainWindow.Login.cs:61; LoginFeature.cs:90.
  Пишут: LoginFeature.cs:155 (ShowLogin: пустое), LoginFeature.cs:294 (SwitchLoginMode: пустое), LoginFeature.cs:388 (StepRitual: step.Match при Finished и RemeasureFinished), LoginFeature.cs:403 (RestartDue: пустое).
  Читают: LoginFeature.cs:360 (аргумент LoginRitual.Step), LoginFeature.cs:395 (GreetReady: EnterAs(ritualMatch.Profile!, ritualMeasures)), MainWindow.Flow.Login.cs:66-68 (EnterAsCurrentProfile), PreGameChrome.Login.cs:641,644,645 (UpdateLoginState: known, suggest).
- remeasureProfileId: string?. Хранилище ProfilesFeature.cs:87; окно MainWindow.cs:381 (=> Profiles.remeasureProfileId); MainWindow.Login.cs:65; LoginFeature.cs:94; для регрессии MainWindow.cs:868.
  Пишут: MainWindow.Flow.Login.cs:82 (RemeasureMeasures: editingProfileId вида), MainWindow.Flow.Login.cs:72 (EnterAsCurrentProfile: null), LoginFeature.cs:624 (EnterSolo: null), LoginFeature.cs:744 (EnterAs: null), LoginFeature.cs:754 (FinishRemeasure: null), MainWindow.Duo.cs:520 (EnterDuo: null), ProfilesFeature.cs:298 (CloseProfiles: null).
  Читают: LoginFeature.cs:163 (ShowLogin: preGame.Show(Login, remeasureProfileId)), LoginFeature.cs:225-228 (DuoLoginEngaged: не null даёт false), LoginFeature.cs:272 (noRemeasure = remeasureProfileId == null), LoginFeature.cs:360 (LoginRitual.Step: remeasureProfileId != null), LoginFeature.cs:750-755 (FinishRemeasure), ProfilesFeature.cs:297 (CloseProfiles: cancelled).
- remeasureMode: bool, поле вида PreGameChrome.cs:880. Пишет Show: remeasureMode = remeasureProfileId != null (PreGameChrome.Navigation.cs:105), remeasureName там же (106). Читают: PreGameChrome.Login.cs:77 (LoginDuoConfirmOffer), 643, 650-652 (заголовок «Перезапись мерок: Имя»), 740 (ключ ряда), 832 («Войти вдвоём» скрыта в перезаписи), 837 («Отмена»).
- duoLoginOn: bool, поле вида PreGameChrome.cs:719. Пишет SetLoginDuo (PreGameChrome.Login.cs:372); вызовы SetLoginDuo: LoginFeature.cs:192 (ResetDuoLogin: false), LoginFeature.cs:303 (SwitchLoginMode: toDuo), LoginFeature.cs:420 (StepRitualDuo: true).
  Читают: PreGameChrome.Login.cs:74 (LoginDuoMode), 77, 52, 72 (кнопки-свойства), 367 (SetLoginDuo ранний выход), 444, 460 (SetDuoJoinOffer, SetDuoConfirmOffer обновляют только вне duo), 485 (UpdateLogin), 123 (LoginDuoSceneFrameBounds).
- duoJoinOffer: bool, поле вида PreGameChrome.cs:741. Пишет SetDuoJoinOffer (PreGameChrome.Login.cs:443); вызовы: LoginFeature.cs:283 (ApplyLoginPeople: offer.JoinOffer), LoginFeature.cs:306 (SwitchLoginMode при !toDuo: false).
  Читают: PreGameChrome.Login.cs:740 (ключ ряда), 832 (добавление «Войти вдвоём»).
- loginDuoConfirmOffer: bool, поле вида PreGameChrome.cs:746. Пишет SetDuoConfirmOffer (PreGameChrome.Login.cs:459); вызовы: LoginFeature.cs:191 (ResetDuoLogin: false), LoginFeature.cs:284 (ApplyLoginPeople: offer.ConfirmOffer), LoginFeature.cs:302 (SwitchLoginMode: false), MainWindow.Flow.Login.cs:97 (DeclineDuoConfirm: false).
  Читают: PreGameChrome.Login.cs:77 (LoginDuoConfirmOffer = loginDuoConfirmOffer && !duoLoginOn && !remeasureMode), 618 (UpdateLoginState, вопрос вместо блока), 740, 752 (ветка вопроса), 55,59,63,68 (кнопки и тексты вопроса для проверок).
- duoHeaderOn: bool, поле вида PreGameChrome.cs:858. Пишет SetDuoHeader (тело в PreGameChrome.cs, не читал); вызовы SetDuoHeader: LoginFeature.cs:616 (EnterSolo: false, пустой текст), LoginFeature.cs:682 (StartDuoDemo: true, DuoHeaderText()), MainWindow.Duo.cs:512 (EnterDuo: true, DuoHeaderText()).
- loginDuoCreateMode: bool, поле вида PreGameChrome.cs:757. Пишет SetLoginDuoCreateMode (PreGameChrome.Login.cs:86-89); вызовы: LoginFeature.cs:189 (ResetDuoLogin: false), LoginFeature.cs:662 (OpenDuoSlotNewProfile: true), ProfilesFeature.cs:160 (CreateProfile duo-ветка: false), ProfilesFeature.cs:301 (CloseProfiles: false).
  Читают: PreGameChrome.Login.cs:79 (LoginDuoCreateMode).
- loginButtonsKey: string?, поле вида PreGameChrome.cs:651. Пишет и читает только RebuildLoginButtons (PreGameChrome.Login.cs:740-746).
- sensorRunning: bool, поле вида PreGameChrome.cs:546. Пишет SetSensor (PreGameChrome.Login.cs:201); вызов: LoginFeature.cs:164 (ShowLogin: SetSensor(ritualDemo || session != null)).
  Читают: PreGameChrome.Login.cs:675, 685-687 (заголовок и пояснение), 740 (ключ ряда), 824 (ряд «Выбрать профиль» без сенсора).
- Прочее, что читает блок входа вида, но не ключ ряда: ritualState (SetRitual, PreGameChrome.Login.cs:354), ritualHint (356), leaderCount и leaderCaption (344-345, 406-407).

### 3. Методы входа (кратко: читает, пишет, показывает)

- ShowLogin, LoginFeature.cs:148-165. Сброс соло-ритуала: ritual.Reset, ritualT = 0, leaderT = 0, ritualFinished = false, ritualFrozen = false, ritualMatch пустое, ritualMeasures = null, lastRitualState Waiting, ritualLastTickUtc MinValue, ritualCount.Reset; ResetDuoLogin; SetRitualScene(эталон в нуле); SetRitual(Waiting); Show(Login, remeasureProfileId); SetSensor(ritualDemo || session != null).
- ResetDuoLogin, LoginFeature.cs:170-193. Пишет: loginSlots = new PlayerSlots, duoRitual[0..1].Reset, duoRitualState Waiting, duoRitualMatch пустые, duoLogin.Reset, duoRitualFinished false, duoSlotProfiles null, host.ApplyKnownBuilds, duoSlotChoosing null, duoSlotCreating null, duoSoloAsked false,false, SetLoginDuoCreateMode(false), duoConfirmDeclined false, SetDuoConfirmOffer(false), SetLoginDuo(false).
- UpdateRitual, LoginFeature.cs:195-217. Гейт: ritualFrozen, uiMode != Game, stage != PreGame, экран != Login, ничего. DuoLoginEngaged → StepRitualDuo(dt), иначе UpdateLoginMode(dt) и StepRitual(dt).
- DuoLoginEngaged, LoginFeature.cs:223-236. remeasureProfileId != null → false; ritualDemo → duoLoginDemo; иначе preGame.LoginDuoMode.
- UpdateLoginMode, LoginFeature.cs:243-257. Демо: LoginDemoPeople < 0 → ничего, иначе ApplyLoginPeople(LoginDemoPeople); живой: ApplyLoginPeople(session?.Latest?.Users.Count ?? 0).
- ApplyLoginPeople, LoginFeature.cs:264-285. preGame.LoginDuoMode → return. soloDone = Phase Done или TimedOut. offer = DuoOfferFor(people, soloDone, duoConfirmDeclined, remeasureProfileId == null); null → return. people < 2 → duoConfirmDeclined = false. SetDuoJoinOffer(offer.JoinOffer), SetDuoConfirmOffer(offer.ConfirmOffer).
- SwitchLoginMode, LoginFeature.cs:290-308. Полный сброс соло-ритуала (как ShowLogin, без remeasure-логики), ResetDuoLogin, duoConfirmDeclined = false, SetDuoConfirmOffer(false), SetLoginDuo(toDuo); !toDuo → SetDuoJoinOffer(false).
- StepRitual, LoginFeature.cs:313-411. ritualT += dt. Поза: демо RitualDemo.PoseAt (двое в демо: hint «В кадре двое, пусть останется один», позы нет); живой: Users.Count > 1 → тот же hint, иначе поза host.PlayerId (пикер). step = ritualCount.Step(dt, ritual, ritualT, ritualFinished, pose, hint, floor, leaderT, remeasureProfileId != null, ritualMatch, profiles.Profiles). Пишет lastRitualState, leaderT, ritualFacingRad и ritualRootPos при HasFacing. SetRitualScene(leader, step.UserFrame, счёт, подпись). Исходы: RemeasureFinished и Finished → ritualFinished = true, ritualMeasures = step.State.Measures, ritualMatch = step.Match, журнал сходства и узнавания («соло»); RemeasureFinished → CalibrateSceneFromRitual, FinishRemeasure, return; Done → CalibrateSceneFromRitual. GreetReady → EnterAs(ritualMatch.Profile!, ritualMeasures), return. RestartDue → полный сброс соло-состояния (ritual.Reset, ritualFinished false, ritualMeasures null, ritualMatch пустое, ritualFacingRad NaN, ritualRootPos null, leaderT 0, lastRitualState Waiting), LoginFeature.cs:398-408. В конце SetRitual(lastRitualState, ritualMatch, step.Hint).
- StepRitualDuo, LoginFeature.cs:418-512. SetLoginDuo(true); ritualT += dt. Тела: демо BodySpot DuoDemoLeftId (-0.9, 2.5) и DuoDemoRightId (0.9, 2.5) с одинаковыми позами; живой CollectBodySpots + позы всех людей кадра. tick = duoLogin.Step(dt, loginSlots, ritualT, floor, spots, poses, ritualDemo, leaderT, duoRitual, duoRitualFinished, profiles.Profiles, DemoDuoMatch). Пишет leaderT = tick.LeaderT. tick.SwitchedSolo → SwitchLoginMode(false), return (тел нет дольше GraceSec). По местам: duoRitualState[i] = tick.States[i]; JustFinished → duoRitualFinished[i] = true, duoRitualMatch[i] = tick.Matches[i], Pin[i] != null → duoSlotProfiles[i] = Pin, duoSoloAsked[i] = false; журнал сходства и узнавания («слева», «справа»). Ответы мест исполняются после счёта: пока экран Login и LoginDuoMode, HeadNod[i] → ApplyDuoAnswer(i, true), HeadShake[i] → ApplyDuoAnswer(i, false); второе место не отвечает после смены экрана первым (485-501). SetRitualSceneDuo; duoLogin.Remember(tick.Views, poses); UpdateDuoLoginPanel.
- UpdateDuoLoginPanel, LoginFeature.cs:518-532. noSensor = !ritualDemo && session == null. SetRitualDuo(PanelHeading, PanelNote(noSensor, duoRitualFinished[0] || duoRitualFinished[1]), DuoLineText(0, ...), Progress01, DuoSlotButtonsFor(0), DuoLineText(1, ...), Progress01, DuoSlotButtonsFor(1), playVisible = duoSlotProfiles[0] != null && duoSlotProfiles[1] != null).
- ApplyDuoAnswer, LoginFeature.cs:538-579. Журнал Input(nod или shake, место). places = DuoPlaceState по DuoPlaceKindFor и duoSoloAsked обоих мест. action = duoLogin.Answer(place, yes, places). Действия: PlayDuo → EnterDuo; EnterSolo → EnterSolo(action.Place); AskSolo → duoSoloAsked[место] = true, UpdateDuoLoginPanel; AcceptSuggested → AcceptDuoSlot; ChooseProfile → OpenDuoSlotProfiles; NewProfile → OpenDuoSlotNewProfile; default (None): если action.Place задан и duoSoloAsked[место] → false и UpdateDuoLoginPanel.
- StepDuoHead, LoginFeature.cs:583-595. nod и shake от duoLogin.StepDuoHead → ApplyDuoAnswer(side, true|false).
- EnterSolo, LoginFeature.cs:607-628. Читает duoSlotProfiles[i] и duoLogin.DuoRitualMeasures[i] до ResetDuoLogin. duo = false, playersCount = 1, ResetDuoLogin, SetDuoHeader(false, пусто), SetPlayersSwitch(false, 1). Профиль есть → EnterAs(profile, measures); нет → remeasureProfileId = null, Show(Menu), ShowPreGame(true) (S140).
- AcceptDuoSlot, LoginFeature.cs:633-645. profile = duoLogin.AcceptDuoSlot(side, duoRitualMatch); null → return. duoSlotProfiles[i] = profile, duoSoloAsked[i] = false, UpdateDuoLoginPanel.
- OpenDuoSlotProfiles, LoginFeature.cs:650-654. duoSlotChoosing = 0 или 1, OpenProfiles().
- OpenDuoSlotNewProfile, LoginFeature.cs:659-664. duoSlotCreating = 0 или 1, SetLoginDuoCreateMode(true), preGame.OpenNewProfileScreen().
- SetPlayersCount, LoginFeature.cs:668-672. playersCount = count == 2 ? 2 : 1, SetPlayersSwitch(duo, playersCount).
- StartDuoDemo, LoginFeature.cs:676-685. duo = true, playersCount = 2, FillDemoPlayer(0, Left, профиль «Аня»), FillDemoPlayer(1, Right, «Гость»), SetDuoHeader(true, DuoHeaderText()), SetPlayersSwitch(true, 2), Show(Menu) (S140).
- EnterDuo, MainWindow.Duo.cs:471-524. Читает duoSlotProfiles[0..1] и duoRitualMeasures[0..1] до ResetDuoLogin. duo = true, playersCount = 2. Оба PlayerRun: Side, ProfileId, Name, BodyId = loginSlots.Slots[i].Id, Measures = duoRitualMeasures[i], LegM (мерки или трек), Scorer и счётчики сброшены. Правый профиль с валидными мерками → WithVersion, хранилище обновляется, SaveProfiles, SetProfiles (правый текущим не становится, T107c3). ResetDuoLogin, SetDuoHeader(true, DuoHeaderText()), SetPlayersSwitch(true, 2). left != null → EnterAs(left, leftMeasures); left == null → remeasureProfileId = null, Show(Menu), ShowPreGame(true).
- DemoDuoMatch, MainWindow.Duo.cs:435-464. Слева «Аня» с 0.99; справа по duoDemoMatchKind: RightNoMatch (null, 0.0), RightSuggest (сходство (KnownAt + SuggestAt) / 2), умолчание 0.99.
- DuoHeaderText, MainWindow.Duo.cs:527-542. Имена duoPlayers[0] и duoPlayers[1]: пустые пропускаются, иначе «Имя и Имя».
- EnterAs, LoginFeature.cs:734-747. updated = profile.WithLastUsed(now); меры валидны → WithVersion(measures); хранилище с обновлённым текущим; remeasureProfileId = null; ApplyProfiles(openLibrary: true); OpenSceneCheckAfterLogin().
- FinishRemeasure, LoginFeature.cs:750-763. id = remeasureProfileId, measures = ritualMeasures, remeasureProfileId = null; id != null и меры валидны → WithVersion(measures), ApplyProfiles(openLibrary: false). Show(Profile).
- LoginMeasures, LoginFeature.cs:773-778. ProfileReturnScreen == Login и ritualFinished и ritualMeasures валидны → ritualMeasures, иначе null. Используют CreateProfile (ProfilesFeature.cs:174) и SelectProfile (ProfilesFeature.cs:214) в соло-ветке.
- EnterAsCurrentProfile, MainWindow.Flow.Login.cs:64-75. ritualMatch.Profile != null → EnterAs(ritualMatch.Profile, ritualMeasures); иначе remeasureProfileId = null, Show(Menu).
- RemeasureMeasures, MainWindow.Flow.Login.cs:80-84. remeasureProfileId = id (от вида), ShowLogin().
- EnterDuoMode, MainWindow.Flow.Login.cs:87-90. SwitchLoginMode(toDuo: true).
- DeclineDuoConfirm, MainWindow.Flow.Login.cs:94-98. duoConfirmDeclined = true, SetDuoConfirmOffer(false).
- ReturnToStart, MainWindow.Login.cs:115-129. stage Play → BackToLibrary; profiles = (список, null), ApplyProfiles(false), ShowLogin(), координатор NoteProgram.

### 4. Ряд кнопок входа (PreGameChrome.Login.cs, UpdateLoginState 613-732, RebuildLoginButtons 736-841)

- known и suggest считает UpdateLoginState (643-645): final = !remeasureMode && (Phase Done или TimedOut); known = final && profile != null && Similarity >= KnownAt; suggest = final && profile != null && Similarity >= SuggestAt; profile = ritualMatch.Profile (641).
- Ключ ряда (740): key = «{ritualState.Phase}|{known}|{suggest}|{sensorRunning}|{duoJoinOffer}|{LoginDuoConfirmOffer}|{remeasureMode}». Совпал с loginButtonsKey → выход без перестройки (741-744); иначе перестройка и HeadAnswer = (null, null) перед ветками (746-748).
- S1, вопрос «Играем вдвоём?» (LoginDuoConfirmOffer истинно): UpdateLoginState рисует заголовок «В кадре двое. Играем вдвоём?» и пояснение «Кивните, да, покачайте головой, нет. Поодиношке, пусть второй выйдет из кадра» (623-624), RebuildLoginButtons(false, false) (632). Кнопки: duoConfirmButton «Да, вдвоём», duoDeclineButton «Нет, один» (765-768). HeadAnswer = (Confirm, Decline) (764). «Да» → DuoConfirmRequested → окно EnterDuoMode → SwitchLoginMode(true) (MainWindow.Flow.Login.cs:58, 87-90). «Нет» → DuoDeclineRequested → DeclineDuoConfirm → duoConfirmDeclined = true, вопрос скрыт (MainWindow.Flow.Login.cs:59, 94-98).
- S2, Done + known: кнопка «Это я» (Targets.LoginThisIsMe, primary, 788). HeadAnswer = (Accept, null) (787). «Да» → LoginAccepted → EnterAsCurrentProfile → EnterAs(ritualMatch.Profile, ritualMeasures) (MainWindow.Flow.Login.cs:48, 64-68). «Нет» нет.
- S3, Done + suggest: «Это я» (LoginThisIsMe, 793), «Выбрать профиль» (PickProfile → событие ProfileOpened, 794), «Новый профиль» (Targets.LoginNewProfile, 795). HeadAnswer = (Accept, PickProfile) (792). «Да» = «Это я», «Нет» = «Выбрать профиль».
- S4, Done без совпадения: «Новый профиль» (LoginNewProfile, primary, 802), «Выбрать профиль» (803). HeadAnswer = (OpenNewProfileScreen, PickProfile) (801). «Да» = новый профиль, «Нет» = выбор из списка.
- S5, TimedOut + known или suggest: «Это я» (LoginThisIsMe, 814) и общий «Выбрать профиль» (822). HeadAnswer = (Accept, suggest ? PickProfile : null) (813).
- S6, TimedOut без совпадения: «Выбрать профиль» (822). HeadAnswer = (PickProfile, PickProfile) (819): кивок и покачивание одинаково открывают выбор.
- S7, не финал (Waiting, Settle, ArmsOut, ArmsUp, ArmsDown) и !sensorRunning: «Выбрать профиль» (826). При запущенном сенсоре ряд пуст.
- S8, добавка ко всем рядам кроме S1: duoJoinOffer && !remeasureMode → «Войти вдвоём» (Targets.DuoJoin, secondary, 834) → node.EnterDuoMode → SwitchLoginMode(true) (MainWindow.Flow.Login.cs:120; DuoConfirm тоже EnterDuoMode, 121).
- S9, добавка: remeasureMode → «Отмена» (событие ProfileClosed, 839).
- Кнопки-команды идут через таблицу действий RegisterLoginFlowActions (MainWindow.Flow.Login.cs:110-124): LoginThisIsMe → EnterAsCurrentProfile; LoginNewProfile → OpenNewProfileScreen (редактор в режиме создания и экран «Изменить», 113 и 138); DuoJoin → EnterDuoMode; DuoConfirm → EnterDuoMode; DuoDecline → DeclineDuoConfirm; Duo.Solo: → EnterSolo(сторона); Duo.SlotAccept: → AcceptDuoSlot; Duo.SlotProfile: → OpenDuoSlotProfiles; Duo.SlotNewProfile: → OpenDuoSlotNewProfile; Players.Count → SetPlayersCount.
- Кнопки мест вдвоём, RebuildDuoExtraRow (PreGameChrome.Login.cs:561-577): Confirm → «Это я» (Targets.DuoSlotAccept(side)) и «Выбрать профиль» (Targets.DuoSlotProfile(side)); Choose → «Выбрать профиль» (DuoSlotProfile) и «Новый профиль» (Targets.DuoSlotNewProfile(side)); None и Solo → ряд пуст. «Войти одному» места: duoLeftSoloButton / duoRightSoloButton, видимость по DuoSlotButtons.Solo (521-526), цель Duo.Solo: (MainWindow.Flow.Login.cs:116). «Играть вдвоём»: duoPlayButton (529), цель Duo.Play (MainWindow.Flow.Login.cs:115), виден только при двух закреплённых местах (LoginFeature.cs:531).
- HeadAnswer (пара «да», «нет» вида): ставится RebuildLoginButtons (764, 787, 792, 801, 813, 819) и UpdateLoginDuo для голоса без места (VoiceYes, VoiceNo, PreGameChrome.Login.cs:533-543); снимается SetLoginDuo(false) (393) и при каждой перестройке ряда (748).

### 6. Вход вдвоём по местам

- Кто решает: DuoLogin.Answer(place, yes, places) (LoginFeature.cs:547); правило DuoLoginAnswers.Decide живёт в Login/DuoLogin.cs, файл в бриф не входил (не читал). Входные состояния мест: DuoPlaceKindFor (Counting, Profile, NoMatch, Suggest, DuoLoginText.cs:49-67) и duoSoloAsked.
- Откуда ответы: кивок и покачивание места, StepDuoHead (LoginFeature.cs:583-595), тик из StepRitualDuo (492-500); голос без места, DuoAnswerRequested → ApplyDuoAnswer(null, yes) (MainWindow.Flow.Login.cs:57); адресата и однозначность решает Decide (PreGameChrome.Login.cs:531-533).
- Вопрос «войти одному?» места: AskSolo → duoSoloAsked[место] = true, строка «войти одному? Кивните, да, покачайте, нет» (LoginFeature.cs:557-559, DuoLoginText.cs:81-84). Повторное «да» того же места → действие EnterSolo (LoginFeature.cs:553-555). «Нет» при вопросе → вопрос снят (571-575). Вопрос также снимается при смене состояния места: закрепление из Pin (LoginFeature.cs:473), AcceptDuoSlot (643), CreateProfile и SelectProfile для места (ProfilesFeature.cs:167, 206).
- «Да» места без вопроса (по решению Decide): EnterSolo(place), вход одного (LoginFeature.cs:607-628); с закреплённым профилем, EnterAs(profile, measures места), без профиля, главное меню (S140).
- «Это я» места → AcceptDuoSlot: предложенный профиль закрепляется, кнопки меняются на «Войти одному» (LoginFeature.cs:633-645).
- «Выбрать профиль» места → OpenDuoSlotProfiles: duoSlotChoosing = сторона, экран профилей; выбор закрепляет за местом SelectProfile (ProfilesFeature.cs:199-212), «Назад», на вход вдвоём без изменений.
- «Новый профиль» места → OpenDuoSlotNewProfile: duoSlotCreating = сторона, карточка создания; сохранение закрепляет CreateProfile (ProfilesFeature.cs:157-171), «Отмена», CloseProfiles (ProfilesFeature.cs:295-303).
- Подтверждение «Играем вдвоём?»: «Да» → EnterDuoMode → SwitchLoginMode(true), полный сброс и режим вдвоём (LoginFeature.cs:290-308). «Нет» → DeclineDuoConfirm: duoConfirmDeclined = true, вопрос скрыт (MainWindow.Flow.Login.cs:94-98); отказ сбрасывается при people < 2 (LoginFeature.cs:280), в ResetDuoLogin (190) и SwitchLoginMode (301).
- Закреплённые места: 2 → обе строки «Войти одному», «Играть вдвоём» видна (playVisible, LoginFeature.cs:531), EnterDuo ведёт обоих (MainWindow.Duo.cs:471-524). 1 → закреплённое место «Войти одному», другое по совпадению (Confirm или Choose); вход только соло этого места или продолжение счёта. 0 → оба места по совпадению; пустое совпадение даёт у каждого «Выбрать профиль» и «Новый профиль».
- Число людей и вопрос: ApplyLoginPeople в режиме вдвоём не работает (LoginFeature.cs:266-269); вопрос виден только вне duo-режима и вне перезаписи (PreGameChrome.Login.cs:77); люди < 2 → вопрос и «Войти вдвоём» скрыты, отказ сброшен (DuoLoginText.cs:195-198, LoginFeature.cs:278-281); счёт окончен → только «Войти вдвоём», вопроса нет (DuoLoginText.cs:200-203).
- Потеря тел: тел нет дольше GraceSec → tick.SwitchedSolo → SwitchLoginMode(false), вход вдвоём выключается (LoginFeature.cs:454-458).

### 8. Тесты, только имена

- tests/DanceLab.View.Tests (маски Login, Duo, Ritual): DuoLayoutTests.cs, DuoLoginTextTests.cs, FlowLoginButtonsTests.cs, HistoryCatalogInfoTests.cs (попал в маску по «login» внутри «CatalogInfo»), LayoutFitsLoginTests.cs, LoginDuoAnswerTests.cs, LoginDuoConfirmTests.cs, LoginFeatureTests.cs, LoginLayoutTests.cs, LoginPanelFitsTests.cs, LoginRowStabilityTests.cs.
- tests/DanceLab.Core.Tests: BuildMatcherTests.cs, LoginRitualRuleTests.cs, ProfileMatcherKnownTests.cs, RitualDemoTests.cs, RitualFrameAnalysisTests.cs, RitualMeasureSamplesTests.cs, RitualPhaseEngineTests.cs, RitualTimeoutWatchTests.cs, RitualTrackerTests.cs.

## Неверно или неточно

- Поле duoLoginOn из брифа: имя duoLoginOn есть только у вида (PreGameChrome.cs:719), наружу это свойство LoginDuoMode (PreGameChrome.Login.cs:74). Отдельного поля окна или фичи с таким именем нет.
- ritualMatch: бриф предполагал один узел, поле живёт в двух местах: окно MainWindow.cs:375 и копия вида PreGameChrome.cs:868, вид обновляется SetRitual (PreGameChrome.Login.cs:352-361).
- duoSoloAsked: в прошлой разведке читатели не нашлись. Читатели есть (раздел 7 отчёта); вероятно, искали по имени поля окна, а хранилище во фиче профилей, окно пробрасывает MainWindow.cs:463.
- RestartDue: не метод, а исход LoginRitualOutcome; ветка внутри StepRitual (LoginFeature.cs:398-408), отдельного метода нет.
- Уточнение к порогам: KnownAt читается и вне входа, ядром: PlayerPicker.cs:56 (PlayerBuildMatchAt = ProfileMatcher.KnownAt).
- Бюджет: перечисленные в брифе поля duoHeaderOn и loginDuoCreateMode объявлены в PreGameChrome.cs (858 и 757), а не в PreGameChrome.Login.cs.

## Пропущено

- Login/DuoLogin.cs (DuoLoginAnswers.Decide, DuoLogin.Step, Answer, AcceptDuoSlot, Remember, DuoRitualMeasures) и Login/LoginRitual.cs (LoginRitualRule, точный состав LoginRitualOutcome) не читал: файлов нет в списке брифа, лимит файлов исчерпан. Точное правило адресации голосового ответа без места и условия AskSolo остались вне отчёта.
- Тело SetDuoHeader (PreGameChrome.cs) и обработчики событий ProfileOpened, ProfileClosed, LoginAccepted со стороны вида не читал (файлы вне списка брифа).
- MainWindow.cs целиком не читал: декларации полей собраны grep'ом по строкам деклараций, использование вне входа не проверялось (запрет брифа).
- Тесты не читал, только имена (по брифу).
- Полные условия DuoLoginText.cs:193-206 (DuoOfferFor) взяты из текста функции, вызов со стороны DuoLogin.cs не проверялся.
