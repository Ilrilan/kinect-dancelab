# Архитектурный критик: разрезание LoginFeature.cs и SceneSetupFeature.cs — факты и план

**Вердикт: оба файла резать предложенным ниже образом (LoginFeature — 2 задачи, SceneSetupFeature — 3 задачи); остаток обеих фич не резать до T111f4 — это связки без собственного состояния, их ужимает автомат состояний, а не дробление.**

Дата 22.12.2026. Копия arch_login, HEAD 46a7dda. База: .agents/skills/clean-architecture-review; yardstick specs/player/trial-architecture.md (правило размеров 150-200 строк кода, раздел «Размеры и размещение»; шаблон выноса, п. 2, 3, 9, 10; принцип 10 — код проверок и снимков вне рабочих классов); specs/decisions.md Д21. Образцы: tools/player_trial/Attempt/AttemptPlayback.cs + Attempt/IPlaybackOwner.cs (тело слово в слово, узкий контракт владельца), Login/DuoLoginText.cs (тексты), Regression/ScreenZones.cs (код проверок вне рабочего класса, T111f8o). Числа — строки кода (без пустых и чисто-комментарных), счётчик и поиск вызывателей — скрипты в .pm/ копии (scan.cjs, fields.cjs, members.cjs).

## 1. Инвентаризация

### 1.1 LoginFeature.cs — 918 строк, 721 строка кода

Каркас — 185 строк кода: ILoginView :41-63 (18 членов, все используются телом класса), ILoginHost :68-117 (47 членов: 41 свойство + 6 методов; мёртвых нет — проверено скриптом members.cjs), ILoginActions :122-135 (4 члена); шимы состояния окна :181-221 (41 свойство-пересылка к host); пересылки в чужие области :224-231 (8); поля и конструктор :144-168 (два поля своих типов ritualCount, duoLogin); явные реализации ILoginActions :172-178.

Группы методов (темы по doc-комментариям файла и по перечню T111f8 спеки):

| Группа | Метод (диапазон, строк кода) | Сумма |
| --- | --- | --- |
| Ступень и показ | ShowPreGame :234-238 (5), ApplyStage :241-252 (10) | 15 |
| Открытие и сбросы | ShowLogin :255-272 (18), ResetDuoLogin :277-300 (24), SwitchLoginMode :403-421 (19) | 61 |
| Тик и режимы входа | UpdateRitual :304-324 (20), DuoLoginEngaged :330-343 (12), UpdateLoginMode :350-364 (13), ApplyLoginPeople :371-398 (27) | 72 |
| Соло-шаг ритуала | StepRitual :426-527 (93) | 93 |
| Вход вдвоём | StepRitualDuo :534-633 (85), UpdateDuoLoginPanel :639-668 (27), ApplyDuoAnswer :674-715 (40), StepDuoHead :719-731 (12), CollectBodySpots :735-738 (4), EnterSolo :743-764 (21), AcceptDuoSlot :769-781 (12), OpenDuoSlotProfiles :786-790 (5), OpenDuoSlotNewProfile :795-800 (6) | 212 |
| Демо-вход и подготовка попытки | SetPlayersCount :804-808 (5), StartDuoDemo :812-821 (10), AttemptBodySpots :827-843 (15), SetDuoDemoRightBody :849-852 (4), DuoDemoProfiles :855-867 (12, static) | 46 |
| Вход выполнен: мерки и профиль | EnterAs :870-883 (13), FinishRemeasure :886-899 (13), ProfileLegM :902-906 (5), LoginMeasures :909-914 (6) | 37 |

Событий, таймеров и подписок в файле нет (совпадения += — арифметика :428, :537); тик даёт окно (MainWindow.Startup.cs:794 — UpdateRitual). Собственного состояния у фичи два поля-обёртки (ritualCount, duoLogin — уже типы T111f8k), всё остальное состояние — поля окна через host.

### 1.2 SceneSetupFeature.cs — 1007 строк, 705 строк кода

Каркас — 164 строки кода: enum SceneSetupStage :28-43 (7), enum SceneSetupPlace :48-55 (4), ISceneSetupView :61-110 (19 кода, 16 членов, все используются), ISceneSetupHost :117-163 (41 кода, 35 членов, мёртвых нет), ISceneSetupActions :168-177 (5, 2 члена); поля фичи :198-212 (4 поля состояния + GestureTracker :209) и константы :214-235 (6: SetupPlaceShiftM, SetupPlaceHysteresisM, SceneSetupHintPoints, SceneSetupPlaceStay, SceneSetupZoneReturnRight/Center); шимы окна :254-295 (10 членов вне области + 19 полей области + 12 констант области); конструктор :237-245; явные реализации :249-251.

| Группа | Метод (диапазон, строк кода) | Сумма |
| --- | --- | --- |
| Открытие и ступени | StartSceneSetup :302-338 (35), OpenScene3d :341-345 (5), GoSceneSetupNext :349-364 (15), StepOfCurrentSceneDiagonal :367-378 (11), GoSceneSetupReady :383-401 (18), RestartSceneSetupShow :496-506 (10), RestartSceneSetup :741-771 (30) | 124 |
| Шаг места | BeginSceneSetupPlace :425-442 (18), StepSceneSetupPlace :448-470 (22), UpdateSceneSetupPlaceHint :475-482 (8) | 48 |
| Показы и тик | BeginSceneSetupPoints :405-420 (16), UpdateSceneSetupUi :485-492 (8), StepSceneSetup :810-859 (41), StepSceneSetupPoints :872-952 (73), ShowSceneSetupDone :795-806 (12), FinishSceneSetup :955-964 (10), AbandonSceneSetup :970-976 (7) | 167 |
| Правила и тексты места | SceneSetupPassLine :509-514 (6), SceneSetupPlaceName :517-525 (9), SceneSetupPlaceTitle :528-536 (9), SceneSetupZoneReturnText :539-547 (9), SceneSetupPlayerPosition :552-572 (19), SceneSetupPlayerOffset :577-591 (13), SceneSetupZoneEnter :596-604 (9), SceneSetupZoneAccept :608-616 (9), SceneSetupPlaceRemainingM :620-635 (15), SceneSetupPlaceRemainingText :639-643 (5), SceneSetupAccuracyLowNodAllowed :647-651 (5) | 108 |
| Водители снимков и регрессий | DriveSceneSetupPass :662-684 (22), SceneSetupDemoShiftM :691-699 (9), DriveSceneSetupPlaceWait :705-719 (14), DriveSceneSetupLowShot :725-737 (13) | 58 |
| 3D-сцена | UpdateScene3d :980-1003 (22) | 22 |

Событий, таймеров и подписок нет; тик даёт окно (MainWindow.Startup.cs:798 StepSceneSetup, :799 UpdateScene3d; водители тикают сами — DriveSceneSetupPass :678, :682). Звук приёма — SystemSounds.Asterisk :943.

## 2. Поля: кто пишет

### 2.1 LoginFeature — состояние области лежит в окне (host), своих полей, кроме ritualCount/duoLogin, нет

| Поле окна | Пишут группы фичи | Пишут вне фичи | Читают вне фичи (свидетельства) |
| --- | --- | --- | --- |
| Stage | Ступень (ShowPreGame :236) | — | MainWindow.Input.cs:878 |
| LastRitualState | Открытие, Тик, Соло-шаг | — | MainWindow.Journal.cs (наблюдатель), Startup :4, CaptureRegression :2, PreGameRegression :17 |
| RitualFrozen | Открытие (сброс :261) | MainWindow.Startup.cs:185,218,331,344,365 | Startup :5 |
| RitualMatch | Открытие, Соло-шаг | MainWindow.Startup.cs:222 | PreGameChrome.Login.cs:4, Startup :2, CaptureRegression :3, PreGameRegression :11 |
| RitualMeasures, RitualFinished, RitualT, LeaderT, RitualLastTickUtc, RitualFacingRad, RitualRootPos | Открытие, Соло-шаг (сброс в ветке RestartDue :514-524), Мерки (чтение) | — | PreGameRegression (RitualT :2, LeaderT :5, Finished :3, LastTickUtc :1), SceneCheckFeature (FacingRad :3, RootPos :2), MainWindow.SceneCheck.cs |
| Profiles | Мерки (EnterAs :879, FinishRemeasure :894) | — | — |
| Duo, PlayersCount | Демо (:749-750, :806, :814-815), Вдвоём (EnterSolo :749) | — | — |
| LoginSlots | Открытие (сброс :279), Вдвоём (чтение в Step :567) | — | MainWindow.Input.cs:1 |
| DuoRitual (трекеры мест) | Открытие (Reset x2 :280-281) | MainWindow.Settings.cs (сброс при смене трекера) | SettingsFeature :3 |
| DuoRitualState/Match/Finished | Открытие, Вдвоём (:576-590) | — | Journal, Startup, DuoRegression (:1,:1,:5) |
| DuoSlotProfiles | Открытие (сброс), Вдвоём (pin :586-589, AcceptDuoSlot :778) | ProfilesFeature :3 (закрепление после выбора/создания профиля) | MainWindow.Capture.cs:6 (демо), MainWindow.Duo.cs:4, Journal, DuoRegression :2, ProfilesFeatureTests :3 |
| DuoSoloAsked | Открытие (сброс), Вдвоём (ответы :693-710, Accept :779) | ProfilesFeature :3 | ProfilesFeatureTests :1 |
| DuoSlotChoosing / DuoSlotCreating | Открытие (сброс), Вдвоём (Open* :788, :797) | — | ProfilesFeature :4/:4 (закрепление результата), MainWindow.Input :3/:3, DuoRegression :4/:2, ProfilesFeatureTests :2/:4 |
| DuoConfirmDeclined | Открытие (:297, :414), Тик (ApplyLoginPeople :394) | — | — |
| DuoDemoRightBodyId | Демо (SetDuoDemoRightBody :851) | — | — |

Существенно: у каждой группы соло-состояния есть внешний писатель (Startup, Settings) или внешний читатель (Journal, SceneCheck, цепочка профилей, Regression) — перенос этих полей в класс сейчас требует правки чужих файлов, которую шаблон (п. 2) откладывает до правила 10/T111f4.

### 2.2 SceneSetupFeature — своих полей четыре + трекер, пороги тоже только фичи

| Поле | Пишет | Читают вне фичи |
| --- | --- | --- |
| sceneSetupZoneSince, sceneSetupPlayerOffsetM, sceneSetupDoneUntil, sceneSetupAcceptedUntil | только фича (ONLY-FEATURE — fields.cjs) | — |
| sceneSetupTracker (GestureTracker) | только фича (:328 Reset, :875 Update) | — |
| SetupPlaceShiftM :220, SetupPlaceHysteresisM :224 | константы; используются :602-628, :633, :695-696 | — |
| sceneSetupActive | фича (:304, :957, :972) | MainWindow.Input.cs:1, PreGameRegression :23 (только чтение — присваиваний в Regression нет), MainWindowFlowWiringTests :2 |
| sceneSetupStage | фича (:305, :358, :407, :428, :763, :797) | MainWindow.Input :2 (ответ головой), MainWindow.Journal :2 (наблюдатель scene-setup), MainWindow.Solver :2, PreGameRegression :41 (чтения-assert), тесты :1 |
| sceneSetupDiagonal | фича (:306, :356) | MainWindow.Solver.cs:1 |
| sceneSetupAims / sceneSetupPassAims | фича (сбросы, добавления :390-391, :916-917) | MainWindow.Solver :4/:6 (решатель места — читает результаты), PreGameRegression :30/:1 |
| sceneSetupRound | фича (:310, :392, :750, :851) | Journal, Solver :5, PreGameRegression :6 |
| sceneSetupPlace | фича (:311, :393, :427, :751) | Journal, Solver :4, PreGameRegression :13 |
| sceneSetupPoint | фича (:318, :408, :429, :944) | Journal, PreGameRegression :2 |
| sceneSetupActing / sceneSetupSolved | фича (:319-320, :399, :758-759) | MainWindow.Input :2 (solved), Solver :3/:1 |
| sceneSetupLastMeanM | фича (:321, :760) — пишет и Solver (через host) | PreGameRegression :4 |
| sceneSetupCenterX/Z, sceneSetupCenterSamples | фича (:312-314, :394-396, :752-754, :922) | MainWindow.Solver :2/:2/:6, Startup :1/:1 |
| sceneSetupZoneAsked | фича (:316, :398, :409, :890-898) | PreGameRegression :2 |
| sceneSetupAccuracyLowOpenedAt | фича (:317, :757) — пишет и Solver | Input, тесты :1 |
| sceneSetupPauseUntil | фича (:322, :411, :761, :844-856) | Solver :1, PreGameRegression :7 |
| sceneSetupClock | фича (:329, :818) | Solver :2, тесты :1 |
| константы области (SceneSetupTargets, SetupPlaceSettleSec, SetupMaxRounds, AccuracyLowNodDelaySec, SceneSetupDoneSec, подсказки и заголовки мест) | живут в окне | Startup, Input, Solver, PreGameRegression, SceneSetupFeatureTests |

Четыре «своих» поля + два порога переезжают с сущностью свободно; остальные 18 полей — общие с Input, Journal, Solver, Startup, Regression (писатели вне фичи: Solver — результаты решения), их перенос — правило 10/T111f4.

## 3. Кто зовёт группы снаружи (сводка, file:line)

- Окно-пересылки: MainWindow.Login.cs:94-101, MainWindow.Ritual.cs:39-41, MainWindow.Duo.cs:42-55 (тела областей уже в фичах), MainWindow.SceneSetup.cs:70-89 (19 пересылок).
- Регистрации и обработчики окна: MainWindow.cs:1608-1609, 1626, 1637, 1644-1646 (ShowPreGame, EnterAs, ShowLogin, ApplyDuoAnswer, SwitchLoginMode), :1672 (FinishSceneSetup); MainWindow.Input.cs:878 (ApplyStage), :503 (SceneSetupAccuracyLowNodAllowed), duoSlotChoosing/Creating :3+:3; MainWindow.Journal.cs:47-48 (DuoLoginEngaged — наблюдатель duo), :55 (SceneSetupPlaceName).
- Startup (тики и демо): :107 DuoDemoProfiles, :126-143 ShowLogin/StartDuoDemo, :172/:211 StepRitual, :185-222 (пишет ritualFrozen/ritualMatch), :250/:282/:298 StartDuoDemo, :311 SetDuoDemoRightBody, :324/:358 StepRitualDuo, :476-523 StartSceneSetup/Go*/ShowSceneSetupDone, :572 ShowPreGame, :629 DriveSceneSetupLowShot, :794 UpdateRitual, :798 StepSceneSetup, :799 UpdateScene3d.
- Водители проверок: Regression/DuoRegression.cs (ShowLogin :6, ShowPreGame :5, UpdateRitual :2, SwitchLoginMode :4, StepRitualDuo :10, UpdateDuoLoginPanel :2, SetDuoDemoRightBody :4); Regression/PreGameRegression.cs (ShowLogin :6, StepRitual :9, ShowPreGame, StartSceneSetup :7, StepSceneSetup :17, SceneSetupPlaceName :2, SceneSetupDemoShiftM :4); Regression/UiRegression.cs:876 (ShowPreGame).
- Чужие фичи: ProfilesFeature :123/:168/:207 (UpdateDuoLoginPanel), :125/:174/:214 (LoginMeasures), закрепления duoSlot* :3+:4+:4; AttemptFeature :117/:319 (ProfileLegM); MediaFeature :267/:318 и RecordCardFeature :270/:386/:432 (ShowPreGame через ILoginActions); HistoryFeature :490 (AbandonSceneSetup через ISceneSetupActions).
- Тесты без окна: LoginFeatureTests (DuoLoginEngaged :4, ApplyLoginPeople :4, ResetDuoLogin :2, ApplyDuoAnswer :2, SwitchLoginMode, EnterSolo, AcceptDuoSlot); SceneSetupFeatureTests (StepSceneSetup :6, ZoneEnter :6, ZoneAccept :6, PlaceRemainingM :5, StepOfCurrentSceneDiagonal :3, PlaceName :3, DemoShiftM :3, AccuracyLowNodAllowed :3, GoSceneSetupNext :3, StartSceneSetup :2, ShowSceneSetupDone :2, PlaceRemainingText :2, RestartSceneSetup :2, KeepSceneSetupAsIs :2, FinishSceneSetup :2, GoSceneSetupReady, BeginSceneSetupPlace, AbandonSceneSetup). Прямых вызовов через окно в tests/ нет; MainWindowFlowWiringTests читает поля области сцены.

## 4. Кандидаты на вынос

### 4.1 LoginFeature

| Кандидат | Состав | Состояние, которое уедет | Контракт | Размер будущего файла | Остаётся во фиче |
| --- | --- | --- | --- | --- | --- |
| Л1. Интерфейсы — в файлы папки Login/ (образец T111f8p) | ILoginView :41-63, ILoginHost :68-117, ILoginActions :122-135 | нет | текст слово в слово, namespace тот же | 3 файла: 23, 50, 7 строк кода + шапки | 721 -> ~641 |
| Л2. Тексты входа и правило вопроса — в Login/ (образец DuoLoginText, T111f8q/r) | заголовок и пояснение панели :641-656; строки узнавания и «сходство …» :502-506 и :592-598 (дубль — см. раздел 6, №2); правило вопроса «Играем вдвоём?» ApplyLoginPeople :371-398 | нет (правило без состояния: people, soloDone, declined, remeasure -> выход) | статические функции: панельные тексты, RecognitionLine(место, match), SaySimilarity, OfferForPeople | DuoLoginText.cs 169 -> ~200; фича -20-25 -> ~618 | обвязка: вызовы вида, журнал, запись флага |
| Не кандидат: Открытие и сбросы (61), Тик и режимы (72), Соло-шаг (93), Вдвоём-тела (212), Демо (46), Мерки (37) | — | своего состояния нет: сбор входных, записи 20+ полей окна, журнал, показ | контракт вышел бы из 20-40 членов при нуле уехавшего состояния — церемония, нарушение принципа 5 и запах «ленивый класс» | — | режет T111f4: вход соло и вдвоём — шаги состояний автомата; до тех пор дробить нецелесообразно |

### 4.2 SceneSetupFeature

| Кандидат | Состав | Состояние, которое уедет | Контракт | Размер будущего файла | Остаётся во фиче |
| --- | --- | --- | --- | --- | --- |
| С1. Интерфейсы и enum'ы — в файлы папки SceneSetup/ | ISceneSetupView :61-110, ISceneSetupHost :117-163, ISceneSetupActions :168-177, enum SceneSetupStage :28-43, enum SceneSetupPlace :48-55 | нет | слово в слово | 5 файлов: 19, 41, 5, 7, 4 строк кода | 705 -> ~627 |
| С2. Правила зоны — в ядро; тексты места — в SceneSetup/ | чистые правила: SceneSetupZoneEnter :596-604, SceneSetupZoneAccept :608-616, SceneSetupPlaceRemainingM :620-635 + пороги :220/:224 (только фича) — образец LoginRitualRule (src/DanceLab.Core/Play/LoginRitualRule.cs); тексты: SceneSetupPlaceName :517-525, SceneSetupPassLine :509-514, SceneSetupPlaceTitle :528-536 (заголовки из окна — параметрами), SceneSetupZoneReturnText :539-547, SceneSetupPlaceRemainingText :639-643 + строковые константы :227-235 — образец DuoLoginText, StatusTexts | нет (правила без состояния, place и offset — параметры) | SceneSetupZoneRule.Enter/Accept/RemainingM(place, offset, shift, hysteresis); тексты — функции с параметрами | ядро ~30-35 кода; SceneSetupTexts ~50 кода | во фиче пересылки с прежними именами (зовут окно :78-82, Solver :59, Journal :55, PreGameRegression :1027/:1052, тесты) |
| С3. Водители снимков — в Regression/ (принцип 10; образец T111f8o ScreenZones) | DriveSceneSetupPass :662-684, DriveSceneSetupPlaceWait :705-719, DriveSceneSetupLowShot :725-737, SceneSetupDemoShiftM :691-699 (зовут только водители и PreGameRegression :1045/:1256/:1328/:1440) | нет | водителю передаётся фича (внутренний тип, та же сборка) — как сегодня через пересылки окна | Regression/SceneSetupDriver.cs ~70 кода | 705-58; пересылки окна :81/:83 снимаются |
| С4 (вопрос, не задача этого разбора). UpdateScene3d :980-1003 | 3D-сцена по карте частей — «SceneFeature (параметры и 3D сцена)», не настройка | нет | правило 9 — узкая поверхность SceneFeature | — | — |
| Не кандидат: Открытие и ступени (124), Шаг места (48), Показы и тик (167) | — | своего состояния мало (4 поля); 18 полей общие с Input/Journal/Solver/Regression, писатель вне фичи — Solver | те же возражения принципа 5; режет T111f4 (шаги настройки — состояния автомата, поля — к владельцу по правилу 10) | — | см. выше |

## 5. План разрезки

### LoginFeature — 2 задачи, последовательно

1. Л-1 «Интерфейсы входа — в файлы»: новые Login/ILoginView.cs, Login/ILoginHost.cs, Login/ILoginActions.cs; из Features/LoginFeature.cs удаляются строки :39-135. Риски: нет — файлы новые, namespace PlayerTrial тот же, конструктор и тела не правятся, заглушки тестов реализуют те же интерфейсы. Проверки: сборка 0/0, тесты View (LoginFeatureTests, DuoLoginTextTests, LoginDuoAnswerTests, LoginDuoConfirmTests), прогон pregame; вид не правится, ui можно не гонять.
2. Л-2 «Тексты входа — в DuoLoginText; правило вопроса — значение»: перенос :502-506, :592-598 (одна функция строки узнавания с параметром места: «соло»/«слева»/«справа»), :641-656, решения ApplyLoginPeople :371-398 — в статическую функцию; фича вызывает её и делает записи/показ как теперь. Обе задачи правят LoginFeature.cs — строго последовательно. Риски: склейка дублей «узнан/не узнан» — строки журнала слово в слово (параметр места), порядок saySink -> journal.Note сохраняется (:502-506); duoConfirmDeclined пишут три места (:297, :394, :414) — функция возвращает новое значение флага, пишет по-прежнему фича. Проверки: DuoLoginTextTests (+факты), LoginFeatureTests (перевод 4 фактов ApplyLoginPeople), прогоны pregame с --journal (строки «узнавание: …» сверяются по журналу), duo.

### SceneSetupFeature — 3 задачи, последовательно (все правят файл фичи)

1. С-1 «Интерфейсы и enum'ы настройки — в файлы»: SceneSetup/ISceneSetupView.cs, ISceneSetupHost.cs, ISceneSetupActions.cs, SceneSetupStage.cs, SceneSetupPlace.cs; из фичи удаляются :24-177. Риски: нет. Проверки: сборка 0/0, тесты SceneSetupFeatureTests, SceneSetupShowAcceptTests, MainWindowFlowWiringTests, прогон pregame.
2. С-2 «Правила зоны — в ядро; тексты места — в SceneSetupTexts»: ядро src/DanceLab.Core/Scene/SceneSetupZoneRule.cs (Enter, Accept, RemainingM — слово в слово, place/offset/shift/hysteresis параметрами, тесты без окна) + SceneSetup/SceneSetupTexts.cs (PlaceName, PassLine, PlaceTitle, ZoneReturnText, RemainingText; строки-константы :227-235 переезжают, заголовки мест остаются в окне и передаются параметрами). Фича сохраняет методы-пересылки с прежними именами. Риски: правилу место передаётся параметром (сегодня читает поле sceneSetupPlace) — допустимое отличие по образцу T111f8h («правило покрытия фича передаёт функцией/параметром»); пороги :220/:224 переезжают с правилом (внешних читателей нет — fields.cjs). Проверки: новые тесты правила (на каждый place), факты SceneSetupFeatureTests по ZoneEnter/ZoneAccept/RemainingM/RemainingText/PlaceName перевести на правило и тексты, прогоны pregame (строки состояния и подсказки), ui (раскладка подсказок места).
3. С-3 «Водители снимков настройки — в Regression»: Regression/SceneSetupDriver.cs — DriveSceneSetupPass, DriveSceneSetupPlaceWait, DriveSceneSetupLowShot, SceneSetupDemoShiftM (слово в слово); Startup:629 и PreGameRegression :1045/:1256/:1328/:1440 зовут водителя; пересылки окна :81/:83 снимаются. Риски: водителю нужна фича (StepSceneSetup, Stage/Place/PassAims/PauseUntil, shell, targets, gestureDemoPose) — передать ленивый доступ к sceneSetupFeature или окно; не менять порядок gesturesFrozen=true (Startup:621, :630) и числа тиков 180/33/150. Проверки: снимки scene-setup-low и scene-setup-done (preGameState в Startup), прогон pregame; числа строк протокола — те же.

## 6. Запахи: что закрывается, что остаётся (механические детекторы)

| № | Серьёзность | Принцип/правило | Свидетельство | Что не так | Направление |
| --- | --- | --- | --- | --- | --- |
| 1 | важно | Правило размеров 150-200 (спека, «Размеры и размещение») | LoginFeature.cs 721 кода, SceneSetupFeature.cs 705 (scan.cjs) | оба в 3.5 раза выше нормы; T111f8k записал недобор Login (944->721 вместо 450-500) | план раздела 5: Л-1/Л-2 -> ~618; С-1/С-2/С-3 -> ~490; дальше норму даёт T111f4 |
| 2 | важно | SSOT (принцип 7) | порог «узнан» Similarity >= ProfileMatcher.KnownAt в 8 местах: LoginFeature :505, :597; DuoLoginText :44, :66, :96; Login/LoginRitual.cs:177; Login/DuoLogin.cs:170; PreGameChrome.Login.cs:633 (плюс 3 места смешанного порога KnownAt+SuggestAt: MainWindow.Duo.cs:475, Startup :222, DuoRegression :679) | одно правило в восьми строках — смена порога правится в восьми местах | один предикат в ядре (DanceLab.Core.Profiles, рядом с ProfileMatcher); Л-2 закрывает 2 из 8 |
| 3 | важно | Принцип 10 спеки: код проверок и снимков вне рабочих классов | DriveSceneSetupPass/PlaceWait/LowShot + SceneSetupDemoShiftM = 58 строк кода в рабочей фиче (:662-737); зовут только Startup:629 и PreGameRegression :4 | водители живут в рабочем классе | задача С-3 (образец T111f8o) |
| 4 | важно | Long method >80 (спека) | StepRitual 93, StepRitualDuo 85 (LoginFeature); в SceneSetup максимум StepSceneSetupPoints 73 — норма | два метода выше 80 | не резать механически: ужимает T111f4 (шаги входа — состояния); записать в перечень T111f4 |
| 5 | желательно | Принцип 1: фича не ссылается на класс вида | Features/LoginFeature.cs:35 (alias DuoSlotButtons = PreGameChrome.DuoSlotButtons), Login/DuoLoginText.cs:44 (перечисление объявлено в PreGameChrome.Login.cs:32) | фичевый слой импортирует перечисление вида ради ILoginView.SetRitualDuo | перевод DuoPlaceKind -> кнопки оставить виду (метод вида), перечисление фиче не передавать |
| 6 | желательно | Гигиена | 11 неиспользуемых using в LoginFeature.cs:11-23, 34 (IO, RegularExpressions, Json, Tasks, Documents, Input, Media, Imaging, Media3D, Threading, Voice — grep типов: 0 вхождений) | мёртвые директивы переехали из окна как были | снять в Л-1 (файл всё равно правится) |
| 7 | желательно | Одна ответственность части | UpdateScene3d :980-1003 в SceneSetupFeature, по карте частей 3D-сцена — SceneFeature | тик чужой области в фиче настройки | С4: перенос в SceneFeature (правило 9) или строка плана T111f4 |
| 8 | — | State handling (принцип 8) | писатели полей: все внутри фичи, кроме Startup (ritualFrozen :5 мест, ritualMatch :222; Settings — duoRitual) и Solver (результаты) | подтверждено: фича — единственный писатель своего хода; внешние писатели — 2 файла, временно, до T111f4 | не править этим шагом |

Детекторы: public event = 0 в обоих файлах; подписки += = 0 (совпадения — арифметика); static mutable = 0; маркеры заплаток (TODO/HACK/костыль) = 0; CurrentScreen == = 1 (Scene :813); stage == = 1 (Login :306); sceneSetupStage == = 6 (Scene :351, :498, :707, :743, :826, :839 — условия ступени внутри одного владельца шагов, не «разбросанный переключатель»); мёртвых членов view (18/18 и 16/16) и host (47/47 и 35/35) нет — обе поверхности точны по принципу 5.

## 7. Вопросы, на которые спеки не отвечают

1. Владелец полей входа и настройки сцены: правило 10 называет владельцев только флагов хода танца, носителей, ракурсов, пола и stage; поля входа (ritualT, leaderT, ritualMatch…) и настройки сцены (sceneSetupStage, aims, center…) не названы — T111f4 говорит «как шаги состояний», но какой класс держит sceneSetupClock и aims после T111f4 (автомат, фича, держатель по образцу PlayState) — не сказано.
2. Куда класть чистые правила порогов: LoginRitualRule лег в ядро (Core/Play), ScreenZones — в Regression; для правил зоны места (С-2) допустимы оба места — ядро названо «чистые правила и вычисления», но порогов настройки спека не касается.
3. Поверхность проверок для водителей: IGameChecks даёт «подать позу жестам» и чтение состояния, но водители настройки тикают фичу напрямую (StepSceneSetup :678) и ставят gestureDemoPose; допустим ли водителю прямой вызов внутренней фичи, или им нужен член поверхности проверок — спека не говорит.
4. UpdateScene3d: переносить в SceneFeature отдельной задачей до T111f4 или вместе с T111f4 — порядок не определён.
5. Действует ли норма 150-200 на статические текстовые типы без состояния (DuoLoginText после Л-2 ≈ 200; SceneSetupTexts ~50) — прецедент BandFrame 169 «одним к
лассом» есть, правило для статических типов не сформулировано.

## 8. Вердикт по файлам и список задач

- LoginFeature.cs — резать предложенным образом (Л-1, Л-2); остальное — не резать до T111f4. Основание: после T111f8k в файле нет группы с собственным состоянием — 536 строк кода это связки (сбор входных, записи полей окна, журнал, показ, действия); вынос их сейчас создал бы классы-пересылки с контрактами в 20-40 членов (принцип 5, запах «ленивый класс»), а T111f4 перепишет те же места как шаги автомата.
- SceneSetupFeature.cs — резать предложенным образом (С-1, С-2, С-3). В отличие от входа здесь есть выносимые сущности без состояния: чистые правила зоны (в ядро), тексты места, водители снимков (принцип 10). Остаток ~490 строк — шаги области с 18 общими полями; их режет T111f4, не механика.

Задачи с составом: Л-1 (Login/ILoginView.cs, ILoginHost.cs, ILoginActions.cs; из фичи :39-135), Л-2 (Login/DuoLoginText.cs + фича :371-398, :502-506, :592-598, :641-656), С-1 (SceneSetup/ — 5 файлов; из фичи :24-177), С-2 (src/DanceLab.Core/Scene/SceneSetupZoneRule.cs + SceneSetup/SceneSetupTexts.cs + пересылки; из фичи :220-235, :509-547, :596-651), С-3 (Regression/SceneSetupDriver.cs; из фичи :662-737; правки Startup:629, PreGameRegression :4 места, снятие пересылок MainWindow.SceneSetup.cs:81,:83).

## Не подтвердил

1. Поведение в живой игре: прогоны с окном запрещены брифом; сведение опирается на вызыватели, писатели полей и безоконные тесты — живых pregame/duo/ui не было.
2. Полный помемберный подсчёт ILoginHost: проверено 47 членов списка против объявления :68-117; с прошлым отчётом (51 член до T111f3-lite/T111f5b3-2) построчно не сверял.
3. Куда именно зовут PreGameRegression :1045 и далее (через окно-пересылку или поле фичи) — читал сигнатуры пересылок MainWindow.SceneSetup.cs:70-89; построчное чтение водителя не делал.
4. LayoutFitsSceneSetupTests/LoginLayoutTests проверяют вид и от задач не зависят — по составу членов вида не проверял, тесты не запускались.
