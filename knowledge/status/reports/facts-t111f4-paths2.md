# T111f4, разведка 4: исходы действий (старт попытки, профили, настройка сцены, быстрая проверка) (25.12.2026)

Назначение: факты для контракта T111f4 «внутренние шаги экранов как шаги состояний» (`specs/player/trial-architecture.md`): для каждой команды, чей дальнейший путь сегодня решает код действия (строки-мосты), записано, при каких условиях окно оказывается на каком экране или шаге. Дополняет разведки `facts-t111f4-bridges.md`, `facts-t111f4-scene.md`, `facts-t111f4-login-profiles.md`. Собрано исполнителем-разведчиком (только чтение кода) 25.12.2026 в основной папке (4cf5435). Итог разведчика: старт попытки (три исхода кнопки «Старт» карточки, «Посмотреть», «Танцевать»); сохранение и отмена редактора профиля по четырём способам открытия; решатель полной настройки сцены (пять исходов) и стадии экрана; полная таблица «назад» шапки по экранам; четыре фазы быстрой проверки. Поправка к прежней разведке: на стадии Diagonal покачивание ничего не делает (пара ответов (GoNext, null); комментарий в виде говорит «в меню», код прямой ветки не имеет). Не собрано: внутренности шагов места и показов точек настройки, построение экрана предложения показа, полные тексты фичи попытки. Ведущий принял отчёт как собрание фактов; сверка формулировок с кодом делается при написании подпунктов. Ниже отчёт разведчика.

# T111f4, разведка: исходы действий (старт попытки, профили, настройка сцены, быстрая проверка)


## A. Старт попытки

### A1. StartFromCard (RecordCardFeature.cs:367-388)
- cardSeq пуст: выход без действий (369).
- opts = opts.WithSeq(cardSeq), LoadRecord (370-371).
- PreviewOfferWanted() истинно (372): media/media2/speedMedia на паузу, Attempt.Hold, UpdatePlayButton, preGame.Show(PreGameScreen.PreviewOffer), return (378-383).
- иначе: ShowPreGame(false) и StartAttempt() (386-387).

PreviewOfferWanted (393-416): false если previewOfferShownSeq == opts.Seq (395); false если в истории каждого игрока дуэта есть строка с этим seq (400-410, у обоих игроков, пустой profileId тоже false); одиночка: false если в истории профиля есть строка с seq (415).
previewOfferShownSeq: свойство через host.PreviewOfferShownSeq (232), пишется в StartFromCard:377 (запоминает seq, предложение один раз за запуск окна; host-свойство MainWindow.Card.cs:57).

### A2. StartAttempt и BeginPreview
StartAttempt (AttemptFeature.cs:679-690): StartGateWanted() (914: сенсорная сессия есть или демо-суррогаты) -> NoteProgram(WaitStartPose) + StartHeld (681-685); иначе NoteProgram(Countdown) + Start (688-689).
BeginPreview (IAttemptActions, AttemptFeature.cs:1035-1048): NoteProgram(Preview) (1037), скрытие финала, меню паузы, отсчёта, носитель с нуля, game.SetPreview(true).
"Посмотреть" (Preview.Watch): StartPreview -> PreviewFlow.StartPreview (PreviewFlow.cs:51-55): Attempt.BeginPreview + Login.ShowPreGame(false); игровой экран показа, без отсчёта и ожидания позы.
"Сразу танцевать" (Preview.Dance) и "Танцевать" (PreviewDone.Dance): одно тело DancePreview (MainWindow.Flow.Record.cs:81-85): ShowPreGame(false) + StartAttempt(); различие только точка входа (с экрана предложения или с экрана "Показ закончен"); регистрация 103-104.
ShowPreGame(false): в StartFromCard:386, DancePreview:83, StartPreview (PreviewFlow.cs:54). В ветке PreviewOffer:382 экран не скрывается, показывается PreviewOffer.

### A3. Таблица исходов старта попытки
| экран/цель | условие | куда попадает окно |
| Record.Start ("Старт" карточки) | история без попытки/показа этой записи и предложение ещё не показано | экран PreGameScreen.PreviewOffer (RecordCardFeature.cs:382) |
| Record.Start | предложение уже показано или в истории есть строка с seq | игровой экран, шаг WaitStartPose при сенсоре / Countdown без (386-387, AttemptFeature.cs:681-689) |
| Preview.Watch ("Посмотреть") | всегда | игровой экран, шаг Preview (PreviewFlow.cs:53) |
| Preview.Dance ("Сразу танцевать") | всегда | игровой экран, WaitStartPose/Countdown (MainWindow.Flow.Record.cs:83-84) |
| PreviewDone.Dance ("Танцевать") | всегда | то же (MainWindow.Flow.Record.cs:104) |
| PreviewDone.Library ("К трекам") | всегда | PreGameScreen.Menu (RecordCardFeature.cs:431) |

## B. Профили

### B1. ProfilesFeature.cs
- OpenProfiles (141-146): SetProfiles, EnsureHistory, Show(Profiles).
- CreateProfile (155-182): если duoSlotCreating задан (157-171): сброс режима, новый профиль в хранилище, закрепление за местом, Show(Login). Иначе (173-181): профиль с мерками входа, становится текущим, ApplyProfiles(openLibrary: true).
- EditProfile (185-190): правка имени и цвета, ApplyProfiles(openLibrary: false) - экран не меняется здесь (меняет вид).
- SelectProfile (197-235): duoSlotChoosing задан (199-212): профиль за место, UpdateDuoLoginPanel, Show(Login). Иначе: LastUsed, мерки входа, текущий, ApplyProfiles(true).
- DeleteProfile (238-244): удаление истории и профиля, ApplyProfiles(false).
- ApplyProfiles (248-273): SaveProfiles, SetProfiles, смена текущего -> ResetBodyCalibration (254-257); openLibrary (261-272): TutorialDue() -> OpenTutorial(), иначе Show(Menu).
- SaveProfiles (276-288): запись файла, журнал.
- CloseProfiles (295-303): cancelled = remeasureProfileId != null; сброс remeasureProfileId, duoSlotChoosing, duoSlotCreating, SetLoginDuoCreateMode(false); Show(cancelled ? Profile : ProfileReturnScreen).

### B2. Редактор профиля (PreGameChrome.Profiles.cs)
- OpenNewProfileScreen (146-150, вход): OpenProfileEditor(null, Profile, closes: true) + Show(ProfileEdit).
- OpenProfileEditor (179-190): пишет editingProfileId, editBack, editBackCloses, editorName, editorColorIndex; экран не показывает.
- OpenProfileEdit (193-197, "Изменить"): OpenProfileEditor(selectedProfileId, Profile, closes: false) + Show(ProfileEdit).
- OpenNewProfileFromList (200-204): OpenProfileEditor(null, Profiles, closes: false) + Show(ProfileEdit).
- SaveEditorFromBand (916-919): SaveEditor(ProfileById(editingProfileId) или null).
- SaveEditor (979-997): правка (id не null): ProfileEdited?.Invoke (991); создание: ProfileCreated?.Invoke (996), экран ведёт окно (меню, обучение или вход вдвоём).
- CancelEditor (930-940): editBackCloses или loginDuoCreateMode -> ProfileClosed?.Invoke() (934); иначе editingProfileId = null и Show(editBack) (938-939).
- loginDuoCreateMode: поле PreGameChrome.cs:757; пишет PreGameChrome.Login.cs:88 (SetLoginDuoCreateMode), читает PreGameChrome.Profiles.cs:932 и PreGameChrome.Login.cs:79.

### B3. Таблица редактора
| как открыт | сохранение | отмена |
| со входа (closes=true, back=Profile) | ProfileCreated: ApplyProfiles(true): обучение или Menu (ProfilesFeature.cs:261-271) | ProfileClosed -> CloseProfiles -> Show(ProfileReturnScreen) (ProfilesFeature.cs:302) |
| со списка "Кто играет" (back=Profiles) | ProfileCreated: то же | Show(Profiles) (939) |
| "Изменить" с "Профиля" (back=Profile) | ProfileEdited -> EditProfile -> ApplyProfiles(false): экран не меняется (ProfilesFeature.cs:189) | Show(Profile) (939) |
| дуэт-место (loginDuoCreateMode) | CreateProfile: Show(Login) (ProfilesFeature.cs:169) | ProfileClosed -> Show(Login) через CloseProfiles: duoSlotCreating сброшен, remeasure null, ProfileReturnScreen (ProfilesFeature.cs:295-302) |
Уточнение B2: SaveEditor при правке сам показывает Show(Profile) после ProfileEdited (991-992); при создании экран не показывает, ведёт окно через ApplyProfiles/Tutorial/Login (996).

## C. Настройка сцены

### C1. StartSceneSetup / AbandonSceneSetup / FinishSceneSetup (SceneSetupFeature.cs)
- StartSceneSetup (134-170): предусловий нет; stage = Diagonal, сброс состояния, Show(SceneSetup), статус "Кивните или нажмите «Дальше ›»" (169).
- AbandonSceneSetup (656-662): sceneSetupActive=false, сброс паузы, итога и приёма; экран НЕ меняет и в меню НЕ ведёт - ведёт зовущий.
- Зовущие AbandonSceneSetup: HistoryFeature.OnPreGameScreenShown (HistoryFeature.cs:304-307, любой уход с экрана SceneSetup шапкой); прямых кнопок нет; мост MainWindow.SceneSetup.cs:84.
- FinishSceneSetup (641-650): sceneSetupActive=false, сброс; если текущий экран SceneSetup - Show(Menu). Зовётся из StepSceneSetup:515 (итог простоял SceneSetupDoneSec) и, вероятно, из SceneSetupFinish - не проверял вызыва кнопки.

### C2. Кто зовёт StepSceneSetup
- Рабочий код: MainWindow.SceneSetup.cs:82 (мост window.StepSceneSetup), зовёт MainWindow.Startup.cs:798 (тик полной настройки в ходе окна).
- Регрессия: Regression/SceneSetupDriver.cs зовёт o.Step = ISceneSetupDriverHost.Step => StepSceneSetup (SceneSetupFeature.cs:87); Regression/*.cs зовут window.StepSceneSetup.
- SceneSetupDriver: это компонент ТОЛЬКО проверок и снимков (Regression/), static class, рабочий код его не создаёт (static); зовут Regression и Startup через пересылки окна (MainWindow.SceneSetup.cs:77-79). Файл сам: "Код проверок и снимков не живёт в рабочем классе фичи" (SceneSetupDriver.cs:4-5).

### C3. SolveSceneSetup (MainWindow.Solver.cs:55-187) исходы
- Не сошёлся (71-101): показы места сброшены, stage=Retry, шаг Retry, статус "Кивните: показать точки ещё раз, Отклонение N см".
- Сошёлся, место не Right (145-152): BeginSceneSetupPlace(Left или Right) - шаг места.
- Сошёлся, Right, mean <= допуска (157-167): сохранение сцены (SaveScene:159-162), ShowSceneSetupDone("Сцена настроена", ...) - шаг Done, затем FinishSceneSetup -> Menu (SceneSetupFeature.cs:512-515, 641-649).
- Сошёлся, Right, mean выше допуска, круг < SetupMaxRounds (169-176): текст "Поправка внесена... Пройдите круг ещё раз", пауза SceneSetupPauseSec, затем второй круг с места Center (SceneSetupFeature.cs:530-539).
- Сошёлся, Right, круги кончились (178-186): stage=AccuracyLow, статус "Кивните: повторить настройку, Покачайте головой: сохранить как есть".

### C4. Экран по стадиям (PreGameChrome.SceneSetup.cs:283-373)
- Diagonal (283-309): полоса - кнопки ступеней (Targets.SceneSetupDiagonalStep) + "Дальше ›" (297). Подшага нет: кнопка "Дальше ›" стоит сразу, HeadAnswer=(GoNext, null) сразу (308). Кивок GoNext -> SceneSetupNext?.Invoke (294) -> GoSceneSetupNext (MainWindow.Flow.Scene.cs:64) -> Feature.GoSceneSetupNext (MainWindow.SceneSetup.cs:68). Покачивание: обработчик null; комментарий 308 "покачивание, как прежде, в меню (S121, T110b)" - прямой ветки кода в этом блоке нет, на стадии Diagonal код покачивания не найден, поведение ведёт общий обработчик Input (не подтвердил по коду в этом районе).
- Ready (312-322): кнопка "Готов" (Targets.SceneSetupReady), кивок GoReady -> SceneSetupReady; покачивание null - ничего (320).
- Retry (324-334): кнопка "Повторить показ", кивок GoRetry -> SceneSetupRetry; покачивание null (332).
- AccuracyLow (336-353): кнопки "Повторить настройку" (SceneSetupRestart) и "Сохранить как есть" (SceneSetupKeep); кивок GoRestart, покачивание GoKeep (351).
- Done (355-366): кнопка "Готов" (SceneSetupFinish), кивок GoDone -> SceneSetupFinishRequested; покачивание null - ничего (364).
- Points и Place (368-372): полосы нет, SetBand(false), HeadAnswer=(null,null) - кивок и покачивание ничего не делают.

### C5. GoBack (PreGameChrome.Navigation.cs:264-316)
| текущий экран | действие | куда |
| Styles, SceneCheck, SceneParams, Settings, SceneSetup, Scene3d, Stub | Show(Menu) (275) | Menu |
| Records | Show(Styles) (278) | Styles |
| Record | LibraryRequested?.Invoke (281) -> Show(Records) (Flow.Record.cs:53) | Records |
| Camera | CameraRowBack (284): второй ряд -> основной, основной -> карточка | Camera/Record |
| Views | secondRowOpen=false, Show(Camera) (287-288) | Camera |
| Tutorial | Show(Menu) (291) | Menu |
| Profiles | ProfileClosed?.Invoke (294) -> CloseProfiles | ProfileReturnScreen |
| Profile | Show(Profiles) (297) | Profiles |
| ProfileEdit | CancelEditor (300) | editBack или закрытие (Profiles:930-940) |
| ProfileColours | Show(ProfileEdit) (303) | ProfileEdit |
| ProfileDelete, History, NextUp, Measures | Show(Profile) (305-309) | Profile |
| PreviewOffer, PreviewDone | Show(Record) (311-313) | Record |

### C5b. Show (Navigation.cs:66-262)
- ProfileReturnScreen (90-93): пишется, если экран профильный, прежний экран не профильный и не remeasureMode.
- remeasureMode (105-106): remeasureProfileId != null; remeasureName из профиля.
- HeadAnswer = (null, null) на каждый Show (158): сброс на входе на любой экран; вопросы ставит перестройка после Show. Отдельного поля "сбрасывает HeadAnswer" больше нет - сброс безусловный (158).

## D. Быстрая проверка

### D1. Фазы экрана (SceneCheckFeature.cs, PreGameChrome.SceneCheck.cs)
- Предложение без экрана сцены (noScreen): OpenSceneCheckAfterLogin (372-374): Show(SceneCheck) + SetSceneCheckNoScreen(true). Вид (RebuildSceneCheck:240-253): текст "Экран телевизора ещё не настроен" и вторая строка, счётчик и результат пусты; кнопки "Настроить сцену" (Targets.SceneSetupRequested) и "Позже" (Targets.SceneCheckSkipped) (273-277); HeadAnswer = (OpenSetup, Skip): кивок - полная настройка, покачивание - "Позже" (280).
- Идёт проверка: StartSceneCheck сбрасывает оба флага (384-385); вид: подсказка "Покажите рукой на точки и держите..." (SceneCheckHoldHint, 241), точка N из 3 через SetSceneCheck(index+1, total, "") (UpdateSceneCheckUi:524-529), кольцо удержания SetSceneCheckHold (446); кнопка полосы только "Позже" (284); HeadAnswer = (null, null) (206): кивок и покачивание ничего не делают.
- Итог выше допуска (FinishSceneCheck:504-508): SetSceneCheckOverTolerance(true) + SetSceneCheck(0, 3, result "Средняя ошибка N см - точность ниже допуска"); те же кнопки "Настроить сцену"/"Позже" и HeadAnswer (OpenSetup, Skip) (271-280), счётчик и результат остаются видны (комментарий 97-99).
- Успех (495-501): SetSceneCheck(0, total, result "Средняя ошибка N см - сцена верна"), scene.WithCheck + SaveScene (498-499), sceneCheckDoneUntil = clock + SceneCheckDoneSec; итог стоит на экране, кнопки как в обычной проверке ("Позже"); через SceneCheckDoneSec меню открывается само (StepSceneCheck:410-423, Show(Menu):419).

### D1b. SetSceneCheckNoScreen и SetSceneCheckOverTolerance: писатели и читатели
- SetSceneCheckNoScreen (PreGameChrome.SceneCheck.cs:76-89): зовут SceneCheckFeature.cs:373 (true, нет экрана), 384 (false, обычная проверка), MainWindow.Startup.cs:200 (демо scene-check-empty). Читается поле в RebuildSceneCheck (241, 245, 271) и свойство SceneCheckNoScreen (41) для регрессии; при true сбрасывает overTolerance (81).
- SetSceneCheckOverTolerance (101-109): зовут SceneCheckFeature.cs:385 (false), 507 (true), 516 (false, Skip), HistoryFeature.cs:312 (false, уход шапкой). Читается в RebuildSceneCheck:271 и свойство 43 для регрессии.

### D2. Ветки
- StartSceneCheck (382-395): noScreen=false, overTolerance=false, active=true, index=0, сброс часов/трекера/приёма/ошибок, Show(SceneCheck), UpdateSceneCheckUi.
- SkipSceneCheck (513-521): active=false, overTolerance=false; если текущий экран SceneCheck - Show(Menu); записи нет.
- FinishSceneCheck (480-509): mean по трём ошибкам; passed = mean <= SceneCheckTolM; успех: результат в файл, Done-таймер; иначе overTolerance=true + результат в строку.
- OpenSceneCheckAfterLogin (362-378): session == null или CurrentScreen != Menu -> выход (364-367); scene.Screen == null -> Show(SceneCheck) + noScreen(true) (369-375); иначе StartSceneCheck (377). Зовут LoginFeature.cs:746 (после входа) и TutorialFeature.cs:424 (после обучения); мосты LoginFeature.cs:123, TutorialFeature.cs:125.

### D3. MainWindow.Startup.cs:180-200
Контекст: ApplyStartup (MainWindow.Startup.cs:39), ветка демо/снимков по preGameState. Ветка "scene-check" (187-192): снимок быстрой проверки, проверка открыта, подсвечена первая точка; зовёт StartSceneCheck() (191). Соседняя ветка "scene-check-empty" (193-201) StartSceneCheck НЕ зовёт: Show(SceneCheck) + SetSceneCheckNoScreen(true) вручную.
Дополнения:
- SceneCheckDoneSec = 3.0 (SceneCheckFeature.cs:186): успех держит итог 3 с, затем Show(Menu) сам (410-423).
- Покачивание как общий путь: GestureInput.Shake -> input.Cancel(Gesture) (GestureInput.cs:44-53); строка Cancel: сначала AnswerHead(false) (MainWindow.Input.cs:621-631), при HeadAnswer.No == null AnswerHead возвращает false (MainWindow.Input.cs:442-447), исполняется действие строки. Строки-мосты зовут preGame.GoBack() или Show(Menu) (MainWindow.Input.cs:512-530); GoBack на SceneSetup ведёт Show(Menu) (Navigation.cs:272-275). Точную строку таблицы, выбираемую на экране SceneSetup, точно не нашёл.

## Неверно или неточно
- Бриф C4: "покачивание на Diagonal ведёт в меню" - комментарий так говорит (PreGameChrome.SceneSetup.cs:308), но в коде этого блока прямой ветки нет: HeadAnswer = (GoNext, null); покачивание идёт общим путём Cancel (см. выше). Итог тот же (Menu через GoBack:272-275), механизм другой.
- Бриф B2: loginDuoCreateMode живёт не в Profiles: поле PreGameChrome.cs:757, пишет SetLoginDuoCreateMode (PreGameChrome.Login.cs:86-89, зовут LoginFeature.cs:662 true и 189 false, ProfilesFeature.cs:160 и 301 false), читают PreGameChrome.Login.cs:79 и PreGameChrome.Profiles.cs:932.
- Бриф D3: StartSceneCheck() зовётся на строке 191 (район 180-200), ветка preGameState == "scene-check" внутри ApplyStartup (MainWindow.Startup.cs:39); это контекст демо/снимков, не обычный запуск.
- Подшага на Diagonal нет: кнопка "Дальше ›" и кивок доступны сразу, сначала только подсказки - не подтверждено, такого раздвоения в коде нет.

## Пропущено
- Точную строку таблицы переходов, которую получает покачивание на экране SceneSetup (реестр строк вне перечисленных файлов).
- Внутренности StepSceneSetupPlace/StepSceneSetupPoints (районы не перечислены в брифе).
- RebuildPreviewOffer (PreGameChrome.Card.cs:356) - файл не в списке; цели кнопок предложения взяты из регистраций Flow.Record.
- Полные тексты AttemptFeature вне районов 670-700, 900-920, 1025-1045 и StartGateWanted.
