# Факты: T112a5, поверхность ILoginHost (карта членов и потребителей)

Дата: 2026-12-31. Разведка по брифу .pm/briefs/explorer-facts-t112a5-login.md.

## Вопрос 1: объявление

1. tools/player/Login/ILoginHost.cs:15, internal interface ILoginHost, namespace DanceLab.Player. 47 членов: 42 свойства (строки 17-57 и 63) и 5 методов (58-62). Событий нет.
2. Свойства: Stage 17, LastRitualState 18, Opts 19, Session 20, UiMode 21, Profiles 22, Track 23, Duo 24, PlayersCount 25, LoginSlots 26, Ritual 27, RitualT 28, LeaderT 29, RitualFinished 30, RitualFrozen 31, RitualLastTickUtc 32, RitualMatch 33, RitualMeasures 34, RitualDemo 35, RitualDemoStand 36, RemeasureProfileId 37, FloorYm 38, RitualFacingRad 39, RitualRootPos 40, DuoRitual 41, DuoRitualState 42, DuoRitualMatch 43, DuoRitualFinished 44, DuoSlotProfiles 45, DuoSoloAsked 46, DuoSlotChoosing 47, DuoSlotCreating 48, DuoConfirmDeclined 49, DuoLoginDemo 50, DuoDemoRightBodyId 51, SaySink 52, LoginDemoPeople 53, PlayRoot 54, RitualLeader 55, DuoDemoLeftId 56, DuoDemoRightId 57, PlayerId 63.
3. Методы: DemoDuoMatch(int side) 58, EnterDuo() 59, DuoHeaderText() 60, FillDemoPlayer(int, PlayerSide, UserProfile?) 61, ApplyKnownBuilds() 62.
4. Имена в camelCase: в самом ILoginHost таких нет, все 47 PascalCase. CamelCase-имена нашлись только на соседней поверхности ICarrierEventsHost (stage :32, uiMode :25).
5. Установщики (get;set) у 24 свойств: Stage, LastRitualState, Profiles, Duo, PlayersCount, LoginSlots, RitualT, LeaderT, RitualFinished, RitualFrozen, RitualLastTickUtc, RitualMatch, RitualMeasures, RemeasureProfileId, RitualFacingRad, RitualRootPos, DuoSlotChoosing, DuoSlotCreating, DuoConfirmDeclined, DuoDemoRightBodyId; остальные только для чтения.

## Вопрос 2: потребители и реализация

1. Потребителей 6, все принимают ILoginHost полем и параметром конструктора: Features/LoginFeature.cs:36 (ctor 57), Features/LoginReturn.cs:19 (ctor 26), Features/LoginSoloStep.cs:30 (ctor 40), Features/LoginDuoAnswers.cs:49 (ctor 56), Features/LoginEntryStep.cs:26 (ctor 35), Features/LoginDuoStep.cs:24 (ctor 30).
2. Реализует окно: MainWindow.Login.cs:34, partial MainWindow : Window, ILoginHost; явные реализации интерфейса в строках 44-90 того же файла.
3. Переходников и мостов к ILoginHost нет: grep по tools/player, кроме окна и шести фичей имя не встречается; приведений ((ILoginHost), as, is нет.
4. Раздача: окно создаёт LoginFeature с this (MainWindow.Login.cs:41) и LoginReturn (MainWindow.Login.cs:111); LoginFeature в ctor создаёт остальных четырёх, передавая свой host (LoginFeature.cs:66-69).

## Вопрос 3: члены и читатели

Regression и Shots: упоминаний ILoginHost нет (grep по tools/player, 0 вхождений), колонка пуста для всех членов.
Сокращения: LF=Features/LoginFeature.cs, LR=Features/LoginReturn.cs, LS=Features/LoginSoloStep.cs, LA=Features/LoginDuoAnswers.cs, LE=Features/LoginEntryStep.cs, LD=Features/LoginDuoStep.cs.

| член (ILoginHost.cs) | читатели в tools/player | Regression/Shots |
|---|---|---|
| Stage 17 | LR:41, LE:49 | нет |
| LastRitualState 18 | LS:53, LE:50 | нет |
| Opts 19 | LF:101 | нет |
| Session 20 | LF:100, LS:54, LE:51, LD:46 | нет |
| UiMode 21 | LE:52 | нет |
| Profiles 22 | LF:102, LR:48, LS:55, LD:47 | нет |
| Track 23 | LF:103 | нет |
| Duo 24 | LF:104, LA:68 | нет |
| PlayersCount 25 | LF:105, LA:69 | нет |
| LoginSlots 26 | LE:53, LD:48 | нет |
| Ritual 27 | LS:52, LE:54 | нет |
| RitualT 28 | LS:56, LE:55, LD:41 | нет |
| LeaderT 29 | LS:57, LE:56, LD:42 | нет |
| RitualFinished 30 | LF:106, LS:58, LE:57 | нет |
| RitualFrozen 31 | LE:58 | нет |
| RitualLastTickUtc 32 | LE:59 | нет |
| RitualMatch 33 | LS:59, LE:60 | нет |
| RitualMeasures 34 | LF:107, LS:60, LE:61 | нет |
| RitualDemo 35 | LS:61, LE:62, LD:43 | нет |
| RitualDemoStand 36 | LS:62, LD:44 | нет |
| RemeasureProfileId 37 | LF:108, LS:63, LA:70, LE:63 | нет |
| FloorYm 38 | LS:64, LD:45 | нет |
| RitualFacingRad 39 | LS:65 | нет |
| RitualRootPos 40 | LS:66 | нет |
| DuoRitual 41 | LE:64, LD:49 | нет |
| DuoRitualState 42 | LE:65, LD:50 | нет |
| DuoRitualMatch 43 | LA:71, LE:66, LD:51 | нет |
| DuoRitualFinished 44 | LA:74, LE:67, LD:52 | нет |
| DuoSlotProfiles 45 | LA:72, LE:68, LD:53 | нет |
| DuoSoloAsked 46 | LA:73, LE:69, LD:54 | нет |
| DuoSlotChoosing 47 | LA:75, LE:70 | нет |
| DuoSlotCreating 48 | LA:76, LE:71 | нет |
| DuoConfirmDeclined 49 | LE:72 | нет |
| DuoLoginDemo 50 | LE:73 | нет |
| DuoDemoRightBodyId 51 | LF:109 | нет |
| SaySink 52 | LS:67, LD:55 | нет |
| LoginDemoPeople 53 | LS:68, LE:74 | нет |
| PlayRoot 54 | LE:75 | нет |
| RitualLeader 55 | LS:69, LE:76, LD:56 | нет |
| DuoDemoLeftId 56 | LF:110, LD:57 | нет |
| DuoDemoRightId 57 | LD:58 | нет |
| DemoDuoMatch 58 | LD:61 | нет |
| EnterDuo 59 | нет (мёртвый член) | нет |
| DuoHeaderText 60 | LF:113 | нет |
| FillDemoPlayer 61 | LF:114 | нет |
| ApplyKnownBuilds 62 | LE:136 | нет |
| PlayerId 63 | LS:112 | нет |

Писатели: прямое присваивание через интерфейс одно, LR:48 (host.Profiles = ...). Остальная запись идёт через приватные свойства-переходники внутри потребителей (читают и пишут тем же членом): LF:102,104-109; LS:53,56-60,65,66; LA:68-70,75,76; LE:49,50,53,55-61,70-72; LD:41,42. Прочие потребители только читают.

## Вопрос 4: мёртвые члены

1. EnterDuo (ILoginHost.cs:59): ни один потребитель не зовёт host.EnterDuo, приведений нет. Окно вызывает собственный метод EnterDuo напрямую, член интерфейса не нужен.
2. Остальные 46 членов имеют хотя бы одного потребителя (таблица выше).

## Вопрос 5: группировка по потребителям

Единственного потребителя нет. Множества читаемых членов и размер дополнения:

1. LoginFeature, 13: Opts, Session, Track, Profiles, Duo, PlayersCount, RitualFinished, RitualMeasures, RemeasureProfileId, DuoDemoLeftId, DuoDemoRightBodyId, DuoHeaderText, FillDemoPlayer; не читает 34.
2. LoginReturn, 2: Stage, Profiles; не читает 45.
3. LoginSoloStep, 19: Session, Profiles, Ritual, LastRitualState, RitualT, LeaderT, RitualFinished, RitualMatch, RitualMeasures, RitualDemo, RitualDemoStand, RemeasureProfileId, FloorYm, RitualFacingRad, RitualRootPos, SaySink, LoginDemoPeople, RitualLeader, PlayerId; не читает 28.
4. LoginDuoAnswers, 9: Duo, PlayersCount, RemeasureProfileId, DuoRitualMatch, DuoSlotProfiles, DuoSoloAsked, DuoRitualFinished, DuoSlotChoosing, DuoSlotCreating; не читает 38.
5. LoginEntryStep, 29: Stage, Session, UiMode, LoginSlots, Ritual, LastRitualState, RitualT, LeaderT, RitualFinished, RitualFrozen, RitualLastTickUtc, RitualMatch, RitualMeasures, RitualDemo, RemeasureProfileId, DuoRitual, DuoRitualState, DuoRitualMatch, DuoRitualFinished, DuoSlotProfiles, DuoSoloAsked, DuoSlotChoosing, DuoSlotCreating, DuoConfirmDeclined, DuoLoginDemo, LoginDemoPeople, PlayRoot, RitualLeader, ApplyKnownBuilds; не читает 18.
6. LoginDuoStep, 19: Session, Profiles, LoginSlots, RitualT, LeaderT, RitualDemo, RitualDemoStand, FloorYm, DuoRitual, DuoRitualState, DuoRitualMatch, DuoRitualFinished, DuoSlotProfiles, DuoSoloAsked, SaySink, RitualLeader, DuoDemoLeftId, DuoDemoRightId, DemoDuoMatch; не читает 28.

## Вопрос 6: тесты (tests/DanceLab.View.Tests)

Шесть заглушек, все реализуют 47 членов интерфейса неявно (публичные свойства и методы, явных реализаций ILoginHost.X нет нигде). Число читаемых тестами членов:

1. LoginDuoStepTests.cs:159, StubHost : ILoginHost (тело 163-211), 47 членов, читаются 5: Session 56, RitualDemo 39, DuoRitualFinished 75,94,99, DuoRitualMatch 77, DuoSlotProfiles 76,95,100.
2. LoginDuoAnswersTests.cs:184, StubHost : ILoginHost, IPreGameFlow (тело 188-235), читаются 7: Duo 85,89, DuoRitualFinished 40,53,66,117, DuoRitualMatch 41,54,67,118, DuoSlotProfiles 43,68,87, DuoSoloAsked 72,74, PlayersCount 86,90, RemeasureProfileId 105.
3. LoginEntryStepTests.cs:185, StubHost : ILoginHost, IPreGameFlow (тело 189-236), читаются 13: Stage 100,106, LoginSlots 63,70, RitualFrozen 102,105, RitualLastTickUtc 45,49,104,108, RitualMatch 46,50,51, RemeasureProfileId 89, DuoSlotProfiles 64,71,72, DuoSlotChoosing 65,73, DuoSlotCreating 66,74, DuoSoloAsked 68,76, DuoConfirmDeclined 67,75, LoginDemoPeople 130, RitualDemo 129; плюс KnownBuildsCount 77, член не интерфейса, счётчик вызовов ApplyKnownBuilds.
4. LoginSoloStepTests.cs:156, StubHost : ILoginHost (тело 162-209), читаются 4: LastRitualState 47,72,88, RitualFinished 46, RitualMatch 59,61,73,89, RitualMeasures 90,95.
5. LoginFeatureTests.Helpers.cs:125, StubHost : ILoginHost (тело 132-193), читаются 17, читают тесты partial-класса: Stage (Surface.cs:36, EnterSolo.cs:29), Track (Surface.cs:31), Duo (EnterSolo.cs:21,24), PlayersCount (EnterSolo.cs:20,25), LastRitualState (EnterSolo.cs:47), RitualFinished (EnterSolo.cs:46), RitualMatch (Match.cs:38,41), DuoLoginDemo (Surface.cs:63,65), RemeasureProfileId (ApplyLoginPeople.cs:20, EnterSolo.cs:30), DuoSlotChoosing (Reset.cs:21,27), DuoSlotCreating (Reset.cs:22,28), DuoSlotProfiles (Reset.cs:20,26, DuoAnswer.cs:26,64, DuoPlace.cs:22 и далее), DuoSoloAsked (Reset.cs:30, DuoAnswer.cs:65, DuoPlace.cs:66 и далее), DuoConfirmDeclined (Reset.cs:23,29, EnterSolo.cs:40,45, ApplyLoginPeople.cs:45,47), DuoRitualFinished (DuoAnswer.cs:25,44, DuoPlace.cs:22 и далее), DuoRitualMatch (DuoAnswer.cs:45,61, DuoPlace.cs:22 и далее), DuoRitualState (DuoPlace.cs:66,69,84,90).
6. LoginReturnTests.Helpers.cs:32, StubHost : ILoginHost, IPreGameFlow (тело 36-83), читается 1: Profiles (LoginReturnTests.cs:87,113,141,166,167).
7. Рефлексия по типу интерфейса: LoginFeatureTests.Reset.cs:53-54, GetMethod("NearestUserId") должен быть null, GetProperty("PlayerId") не null.
8. Поля заглушек сверх 47 членов (чужие интерфейсы и помощники): Flow, Events, Calls, KnownBuildsCount, ProfilesActions, SceneCheckActions; в счёт членов интерфейса не входят.

## Вопрос 7: дубли с другими поверхностями

1. Opts: ILoginHost.cs:19; IHistoryHost.cs:48 (get); IRecordCardHost.cs:49 (get;set); MediaHost.cs:28 (get).
2. UiMode: ILoginHost.cs:21; IHistoryHost.cs:32; IRecordCardHost.cs:90; IViewsHost.cs:59; MediaHost.cs:29; плюс camelCase uiMode в ICarrierEventsHost.cs:25.
3. Profiles: ILoginHost.cs:22; IHistoryHost.cs:28; MediaHost.cs:30.
4. Track: ILoginHost.cs:23; IHistoryHost.cs:30; IRecordCardHost.cs:67 (get;set).
5. Stage: ILoginHost.cs:17; camelCase stage в ICarrierEventsHost.cs:32.
6. ISensorSessionHost.cs: совпадающих имён нет. Остальные 41 член ILoginHost в других поверхностях не повторяются.

## Вопрос 8: размеры (node .pm/locfile.cjs, первое число, LOC)

1. Login/ILoginHost.cs 58.
2. Потребители: Features/LoginFeature.cs 192, Features/LoginReturn.cs 40, Features/LoginSoloStep.cs 177, Features/LoginDuoAnswers.cs 152, Features/LoginEntryStep.cs 199, Features/LoginDuoStep.cs 139.
3. Заглушки тестов: LoginDuoStepTests.cs 197, LoginDuoAnswersTests.cs 195, LoginEntryStepTests.cs 198, LoginSoloStepTests.cs 196, LoginFeatureTests.Helpers.cs 194, LoginReturnTests.Helpers.cs 72.
4. Сверх брифа, реализатор: MainWindow.Login.cs 97.

## Не подтвердил

1. Членов ILoginHost в camelCase нет (бриф предполагал их возможным); camelCase остался только на ICarrierEventsHost (stage :32, uiMode :25).
2. Число членов 47, не 46, как в контексте брифа (42 свойства и 5 методов, пересчитано по декларации).

## Заметки

1. Поверхность сужается от потребителя: LoginReturn читает 2 члена, LoginDuoAnswers 9, а LoginEntryStep 29, почти две трети интерфейса.
2. Запись состояния идёт через приватные camelCase-линзы потребителей (ритуальные счётчики в LoginSoloStep.cs:53-66, LoginEntryStep.cs:49-72), окно остаётся единственным хранителем.
