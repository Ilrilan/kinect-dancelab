# Разведка T111f6b: смены экранов вне строк таблицы

Дата: 2026-12-26


## 1. Смены экрана до игры вне координатора

Метод: grep по `\.(Show|Open)[A-Za-z]*\(` в tools/player без bin/obj: 342 совпадения. Шум отброшен: игровые оверлеи (GameChrome.cs:320-514, Attempt/*, ShowCountdown/ShowPrepare/ShowFinal/ShowHud), WPF `window.Show()` (Program.cs:138), контексты рисования и файлов (GhostFigurePainter.cs:200, GhostRenderHelpers.cs:23,46, RunData.cs:28, JournalPrint.cs:30, AdvisorCheck.cs:65). Ниже только смены экранов до игры.

### 1а. Из действий строк таблицы (координатор зовёт действие, Show внутри действия)

| file:line | кто | экран/шаг | примечание |
|---|---|---|---|
| tools/player/MainWindow.Flow.Profiles.cs:120 | IProfilesFlowNode.ShowScreen | любой PreGameScreen | общий хвост строк: ProfileHistory (109), ProfileNextUp (110), ProfileMeasures (111), ProfileColours (112) |
| tools/player/MainWindow.Flow.Profiles.cs:126,127,129 | действия строк ProfileEdit/ProfileDeleteScreen/ProfileNew | ProfileEdit, ProfileDelete, редактор | preGame.OpenProfileEdit / OpenProfileDelete / OpenNewProfileFromList |
| tools/player/MainWindow.Flow.Login.cs:215 | ILoginFlowNode.ShowScreen | любой PreGameScreen | |
| tools/player/MainWindow.Flow.Login.cs:226 | строка LoginNewProfile (192) | ProfileEdit | preGame.OpenNewProfileScreen |
| tools/player/MainWindow.Flow.Login.cs:227 | строка LoginPickProfile (203) | Profiles | OpenProfiles |
| tools/player/MainWindow.Flow.Record.cs:163 | IRecordFlowNode.ShowScreen | любой PreGameScreen | строки RecordCamera (144), CameraViews (150), 154-155 CameraSecondRow: OpenSecondRow + Show(Camera) |
| tools/player/MainWindow.Flow.Record.cs:193 | тело OpenRecordFromLibrary, строки RecordOpenPrefix/RecordTakePrefix (140,141) | Record (карточка) | Show(Record) |
| tools/player/MainWindow.Flow.Scene.cs:148,232,237 | OpenSceneParams, строка SceneParamsOpen (188) | SceneParams | |
| tools/player/MainWindow.Flow.Misc.cs:73,126,135 | ShowSettingsScreen, строка SettingsOpen | Settings | |
| tools/player/MainWindow.Flow.Misc.cs:122,134 | строка TutorialOpen | Tutorial | тело OpenTutorialFromHeader: MainWindow.Tutorial.cs:31 |

### 1б. Фичи (программные пути, не строки таблицы)

| file:line | экран | повод |
|---|---|---|
| tools/player/Features/ProfilesFeature.cs:103 | Profiles | тело OpenProfiles |
| tools/player/Features/ProfilesFeature.cs:127,168 | Login | программные показы входа |
| tools/player/Features/ProfilesFeature.cs:228 | Menu | после входа (S140) |
| tools/player/Features/ProfilesFeature.cs:287 | Profile или ProfileReturnScreen | тело CloseProfiles; тот же путь зовут и строка ProfileClose (MainWindow.Flow.Profiles.cs:102), и событие ProfileClosed (:50) |
| tools/player/Features/LoginFeature.cs:260 | Menu | демо вдвоём стартует в меню (S140) |
| tools/player/Features/LoginFeature.cs:338 | Profile | |
| tools/player/Features/LoginEntryStep.cs:115 | Login | показ входа с remeasureProfileId |
| tools/player/Features/LoginDuoAnswers.cs:186,224 | Menu; ProfileEdit | вход вдвоём завершён; новый профиль слота |
| tools/player/Features/DuoEntryOps.cs:160,161 | Menu + ShowPreGame(true) | вход завершён (S140) |
| tools/player/Features/TutorialFeature.cs:238,239 | Tutorial | ShowTutorialPlan + Show(Tutorial) |
| tools/player/Features/TutorialFeature.cs:343 | Menu | после обучения (S140) |
| tools/player/Features/SceneSetupStartSteps.cs:71,79 | SceneSetup; Scene3d | шаги старта настройки сцены |
| tools/player/Features/SceneSetupFinishExit.cs:37 | Menu | выход из настройки сцены |
| tools/player/Features/PreviewFlow.cs:100 | PreviewDone | через MainWindow.Media.cs:50 (IMediaHost.ShowPreviewDoneScreen) |
| tools/player/Features/LoginFeature.cs:116,118 | Profiles; SceneCheck | OpenProfiles / OpenSceneCheckAfterLogin (тоже TutorialFeature.cs:153) |

### 1в. Часть окна (методы MainWindow, public/internal)

| file:line | экран | примечание |
|---|---|---|
| tools/player/MainWindow.Login.cs:94 | ShowPreGame(on) | internal: Regression/UiStartGateRegression, DuoPlayStartRegression |
| tools/player/MainWindow.Login.cs:96 | ShowLogin() | internal: PreGameLoginRegression; зовётся также из ReturnToStart (:127) и RemeasureMeasures (MainWindow.Flow.Login.cs:156) |
| tools/player/MainWindow.Tutorial.cs:30,31 | OpenTutorial | internal для PreGameTutorialStepsRegression |
| tools/player/MainWindow.Profiles.cs:25,39 | OpenProfiles; CloseProfiles | internal для регрессий |
| tools/player/MainWindow.SceneCheck.cs:28 | OpenSceneCheckAfterLogin | internal: PreGameSceneCheckRegression |
| tools/player/MainWindow.SceneSetup.cs:83 | ShowSceneSetupDone | internal: PreGameSceneSetupPointsRegression |
| tools/player/MainWindow.Card.cs:33 | OpenRecord(seq) | internal: PreGameVoiceSpeedAngleRegression |
| tools/player/MainWindow.Duo.cs:43,44,189 | OpenDuoSlotProfiles/NewProfile; IDuoEntryHost.ShowPreGame | |

### 1г. Вид (PreGameChrome и видовые классы, Show зовёт сам вид)

| file:line | экран | повод |
|---|---|---|
| tools/player/PreGameChrome.Navigation.cs:171-175 | GoBack: BackRoutes.Run(CurrentScreen, screen => Show(screen), () => LibraryRequested?.Invoke(), ...) | «Назад» шапки: часть экранов вид показывает сам (Show), карточка поднимает LibraryRequested; маршрут в BackRoutes.cs:21,39 |
| tools/player/RecordsLibrary.cs:114 | Records | выбор стиля и голос «локинг» (S143) |
| tools/player/ProfileEditorEntry.cs:65,105,112 | ProfileEdit | входы редактора |
| tools/player/ProfileEditorEntry.cs:117,127 | ProfileColours; ProfileDelete | |
| tools/player/ProfileScreens.cs:116,131 | screen => chrome.Show(screen) | колбэки вида профиля |
| tools/player/PreGameChrome.Profiles.cs:88,96,99,101,103 | Open* вида (NewProfileScreen, ProfileEdit, NewProfileFromList, ProfileColours, ProfileDelete) | |

### 1д. Подписки окна на события вида, меняющие экран

| file:line | событие | обработчик |
|---|---|---|
| tools/player/MainWindow.Flow.Record.cs:75 | preGame.LibraryRequested | `() => preGame.Show(PreGameScreen.Records)`; строка с тем же переходом ЕСТЬ: src/DanceLab.Core/Flow/PlayerFlow.Screens.cs:31-33 (экран Record: Cancel → Records, действие ShowRecords; Back → Records, HeaderBack); подъём из Navigation.cs:173, BackRoutes.cs:39 |
| tools/player/MainWindow.Flow.Profiles.cs:50 | preGame.ProfileClosed | CloseProfiles → ProfilesFeature.cs:280-287 (Show(cancelled ? Profile : ProfileReturnScreen)); те же переходы в таблице: PlayerFlow.Screens.cs:70-72,78-80,81-89 (Cancel → ProfileBack, Back → HeaderBack), строка-мост ProfileClose: MainWindow.Flow.Profiles.cs:102 |

Прочие подписки экран не меняют: ScreenShown → OnPreGameScreenShown (MainWindow.Flow.Profiles.cs:73 → MainWindow.Advisor.cs:29 → Features/HistoryFeature.cs:302, журнал и советчик), ProfileCreated/Edited/Deleted (65-67, данные), RecommendSectionShown (72), SpeedSelected/ViewCameraSelected (MainWindow.Flow.Record.cs:90,91), TutorialSpeakerToggled (MainWindow.Flow.Misc.cs:45), VoiceToggled (MainWindow.cs:323).

### 1е. Стартовая обвязка (shots/regression)

tools/player/Startup/StartupProfileShots.cs: строки 22,29,35,52,56,59,63,64,68,86,94,97,100,105,111,134,141,193,205,221,225,228,238,244,247; StartupLoginShots.cs: 19,38,78,88; StartupDuoShots.cs: 19,41,55; StartupRecordShots.cs: 20,25,30,31,37,38,48,55,57,58,63,64,69,70,75,76,84. Прямые window.preGame.Show / window.ShowLogin / window.OpenRecord.

### 1ж. Программный возврат в начало

tools/player/MainWindow.Login.cs:115-129 ReturnToStart: ShowLogin() (:127). В обход таблицы по построению (см. раздел 4).

Итог по обходу таблицы (без стартовой обвязки и регрессионных internal-вызовов): фичи 16 вызовов Show/Open из 1б, вид 6 строк 1г (GoBack, RecordsLibrary, ProfileEditorEntry x5, ProfileScreens x2), события 2 (1д), возврат в начало 1. Со строками таблицы: 10 строк 1а.

## 2. Переход Jump и NoteProgram

Определение: src/DanceLab.Core/Flow/FlowMachine.cs:111-115: `public void Jump(FlowState sta
oid Jump(FlowState state) { State = state; }; журнала не пишет (программная смена состояния без действия).

Вызовы machine.Jump: FlowCoordinator.cs:63 (в NoteProgram); :107 (блок 104-118: вне ступени Play и на экранах до игры автомат следует за окном, Jump(lens); догон шага на том же экране PreGame пишет строку «<from> → <to>; Program; шаг догнан», :116); :150 (Jump(edge.To) по строке таблицы); MainWindow.Play.cs:254 (вход в Play).

NoteProgram: FlowCoordinator.cs:61-65, сигнатура public void NoteProgram(FlowState from, FlowState to, string reason); пишет machine.Jump(to) и строку flow «from → to; Program; reason». Вызовы: MainWindow.Login.cs:128 (ReturnToStart), Flow/AttemptFlow.cs:47-49, Features/AttemptFlowCommands.cs:94, Features/AttemptStageOps.cs:110 и 115.

## 3. События вида с прямым показом

См. таблицу 1д: два события. LibraryRequested (MainWindow.Flow.Record.cs:75, Show(Records)): строка с тем же переходом есть, PlayerFlow.Screens.cs:31-33, экран Record: Cancel → Records (ShowRecords), Back → Records (HeaderBack); подъём из Navigation.cs:173 и BackRoutes.cs:39. ProfileClosed (MainWindow.Flow.Profiles.cs:50 → ProfilesFeature.cs:287): те же переходы в таблице, Screens.cs:70-89 (Cancel → ProfileBack, Back → HeaderBack), строка-мост ProfileClose: MainWindow.Flow.Profiles.cs:102.

## 4. Возврат в начало

MainWindow.Login.cs:115-129 ReturnToStart(string reason): Reason «возврат в начало: <причина>» (:120 при stage Play вместе с BackToLibrary, и :124), снятие текущего профиля (:125-126), ShowLogin (:127), NoteProgram (:128). Вызов единственный: MainWindow.Capture.cs:112, причина «новичок в центре, человек N» (комментарии :59, :68). Строк таблицы в начало нет: комментарий MainWindow.Login.cs:112-113; строка экрана Login снята (PlayerFlow.Screens.cs:22-24); строки Login в таблице (PlayerFlow.PreGame.Login.cs:118-128, 146-239) это шаги входа, не возврат.

## 5. Наблюдатели stage и screen (слово в слово)

MainWindow.Journal.cs:43: journal?.Watch("stage", () => stage.ToString());
MainWindow.Journal.cs:44: journal?.Watch("screen", () => stage == Stage.PreGame ? preGame.CurrentScreen.ToString() : string.Empty);
Рядом остаются scene-setup (:51-57) и scene-check (:58-60).

## 6. Как проверяются строки переходов

Базеля-файла строк flow в репозитории нет: каталог data/ в копии отсутствует, data/preview не существует. Проверка инвариантом по журналу прогона: tools/player/Regression/UiRegression.cs:238-260, PreGameRegression.cs:218-243, DuoRegression.cs:123: ReadJournalLines(journal.Path), JournalLine.Parse, Kind == "flow"; расхождение = Details.Contains("окно осталось"); Assert(flowMismatch == 0, "переходы без расхождений"). Окончание «окно осталось» дописывает FlowCoordinator.cs:164-167 при сверке исхода.

Тесты Jump: tests/DanceLab.Core.Tests/FlowTests.Machine.cs:77,79; FlowTests.Helpers.cs:21; FlowMachineTargetsTests.cs:198; FlowMachineRowsFindTests.cs:131,134,143,165; tests/DanceLab.View.Tests/AttemptFlowTests.cs:81,83; PreGameStepRowsCoverage.cs:27.

Тесты NoteProgram и возврата: tests/DanceLab.View.Tests/PlayerReturnTests.cs:66,85,102; AttemptFlowCommandsTests.cs:28,137; AttemptProgramStepTests.cs:3. Регресс возврата в начало: tools/player/Regression/PreGameNewcomerJournalRegression.cs:80 (в журнале ищется строка flow «→ PreGame.Login» с «; Program;»).


## Разбор ведущего (00:57 мск)

Факты приняты. Чтение ведущего по коду координатора (`tools/player/Flow/FlowCoordinator.cs:101-118`, прочитан целиком):

- Строку перехода `flow` координатор пишет в трёх случаях: после действия строки (строка с видом команды и целью), программной записью `NoteProgram` (переходы на ступени игры и возврат в начало), догоном шага на том же экране («шаг догнан»). Смена экрана до игры программным путём (после входа, после обучения, после настройки сцены, демо вдвоём, показ записи) строку не пишет вовсе: условие догона требует того же экрана, поэтому автомат догоняет окно молчаливым `Jump` при следующей команде. Эти смены записывает только наблюдатель `screen`.
- Разведка классифицировала вызовы по месту в коде (фича, окно, вид), а не по признаку «пишет ли координатор строку в момент смены». По этому признаку нужен ещё один проход: для каждого вызова из таблиц 1б и 1д указать, идёт ли он внутри действия строки.
- Направление работы (проект после второй разведки): единственный механизм, пишущий строку в момент любой смены экрана вне действия строки. Вид уже поднимает `ScreenShown` на каждый показ, и окно на него подписано (`tools/player/MainWindow.Flow.Profiles.cs:73`); тот же сигнал должен получать координатор и писать программную строку тем же способом, что `NoteProgram`, когда смена произошла вне действия. Параллельный механизм не заводится, расширяется существующий. Возврат в начало переезжает из части окна во фичу входа.
- Что нужно узнать до проекта: порядок подъёма `ScreenShown` относительно записи экрана; вызовы `GoBack` и подъёмы `LibraryRequested` и `ProfileClosed`; читатели строк наблюдателей `stage` и `screen` (программы, регрессии, тесты); все записи поля `stage`; тесты и места спеки, где названы эти наблюдатели. Это задача второй разведки.
- Неточности первой разведки: состава строк таблицы 1г частично дан по сигнатурам, тела методов вида не читались; базеля строк переходов как файла в репозитории нет (проверка идёт инвариантом «окно осталось» по журналу прогона), это нормальный факт, а не пропуск.

Расход: один разведчик, 25 вызовов при бюджете 22, около 0,56 миллиона токенов.
