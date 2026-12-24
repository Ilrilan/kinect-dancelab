# T111f5d2zC2: чистка после перевода кнопок, часть 2

Статус: готово. Копия C:/work/dancelab-wt/s52-zc2, ветка s52-zc2. Правки не коммичены.

## Подтверждено

Контракт: specs/player/trial-architecture.md:346 (T111f5d2z, хвосты), читался только этот участок.

Изменено (всё поведение сохранено: у снятых событий не было ни одного живого подъёма):

- tools/player_trial/PreGameChrome.cs:914-921: сняты объявление RitualRequested и держатель HasRitualRequestedSubscribers с комментарием. Дополнительно по пункту 4: снято событие TakeSelected (док-комментарий и объявление, бывшие строки 899-900).
- tools/player_trial/MainWindow.Flow.Login.cs: снята подписка RitualRequested (была строка 47); подписка LoginAccepted и метод SubscribeLoginFlow остались (не пустой). Комментарии поправлены: шапка файла (строки 5-12, добавлена запись T111f5d2z о снятии), док-комментарий RemeasureMeasures (теперь тело команды Ritual.RemeasureMeasures), строка 130 (явная реализация узла, убрана ссылка на событие). Метод SubscribeLoginPlayersFlow (был 61-66) и его вызов сняты.
- tools/player_trial/MainWindow.Flow.Record.cs: снят пустой SubscribeRecordRecommendFlow (был 71-75); шапка файла (строки 11-15) переписана. Дополнительно по пункту 4: снята подписка TakeSelected (была строка 52), SubscribeRecordFlow остался с живыми подписками.
- tools/player_trial/MainWindow.cs: сняты вызовы SubscribeLoginPlayersFlow() и SubscribeRecordRecommendFlow() (были строки 1672 и 1678); комментариев возле вызовов с их именами не было, новых не добавлялось.
- tools/player_trial/PreGameChrome.Login.cs:80-82: из док-комментария EditingProfileId убрана ссылка на снятое событие.
- tools/player_trial/PreGameChrome.Card.cs: снят мёртвый StepTake с док-комментарием (был 334-346); вызовов по поиску не было. Комментарий ряда 279-282 не менялся (уже говорит про кнопку без соседа без действия). Дополнительно: док-комментарий ApplyTakeSteps переписан без ссылки на TakeSelected.
- tools/player_trial/Features/RecordCardFeature.cs:326: из комментария убрана ссылка на TakeSelected.
- tools/player_trial/Regression/PreGameProfileEditorRegression.cs:44: комментарий «как Перезаписать мерки» переведён на команду Ritual.RemeasureMeasures (RemeasureProfileIdForChecks остался, это не читатель снятого члена).
- tests/DanceLab.View.Tests/FlowLoginButtonsTests.cs:150-151: комментарий без ослабления проверки (факт RemeasureAction_TakesProfileIdFromView не менялся).

Таблица событий (объявления в PreGameChrome*.cs и Features/*.cs, подъёмы по поиску имени в tools/player_trial, после правок):

| событие | подъёмы | что сделано |
|---|---|---|
| RitualRequested | 0 | снято с держателем и подпиской |
| TakeSelected | 0 | снято с подпиской (подъём был только из мёртвого StepTake) |
| DebugRequested | 1 | живое, не тронуто |
| DuoAnswerRequested | 2 | живое |
| DuoConfirmRequested | 1 | живое |
| DuoDeclineRequested | 1 | живое |
| LibraryRequested | 1 | живое |
| LoginAccepted | 1 | живое |
| ProfileClosed | 3 | живое |
| ProfileCreated | 1 | живое |
| ProfileDeleted | 1 | живое |
| ProfileEdited | 1 | живое |
| ProfileOpened | 2 | живое |
| RecommendSectionShown | 1 | живое |
| SceneCheckSkipped | 1 | живое |
| SceneSetupFinishRequested | 1 | живое |
| SceneSetupKeep | 1 | живое |
| SceneSetupNext | 1 | живое |
| SceneSetupReady | 1 | живое |
| SceneSetupRequested | 2 | живое |
| SceneSetupRestart | 1 | живое |
| SceneSetupRetry | 1 | живое |
| ScreenShown | 1 | живое |
| SpeedSelected | 3 | живое |
| TutorialSpeakerToggled | 1 | живое |
| ViewCameraSelected | 1 | живое |
| VoiceToggled | 1 | живое |

Читатели снятых членов (RitualRequested, HasRitualRequestedSubscribers, StepTake, SubscribeLoginPlayersFlow, SubscribeRecordRecommendFlow, TakeSelected) в tests/DanceLab.View.Tests, tools/player_trial/Regression, tools/player_trial/Shots: только два комментария, оба переведены (выше); кодовых читателей нет.

Размеры (node locfile.cjs, счётчик кода; до правки → после):

- tools/player_trial/PreGameChrome.cs: 976 → 973
- tools/player_trial/MainWindow.Flow.Login.cs: 95 → 91
- tools/player_trial/MainWindow.cs: 1128 → 1126
- tools/player_trial/PreGameChrome.Card.cs: 456 → 446
- tools/player_trial/PreGameChrome.Login.cs: 641 → 641 (только комментарий)
- tools/player_trial/MainWindow.Flow.Record.cs: 89 → 85
- tools/player_trial/Features/RecordCardFeature.cs: 512 (после; до правки не замерялся, менялся один комментарий)

Проверка копии: bash /c/work/dancelab/.pm/copy_check.sh s52-zc2 f5d2zc2. Build exit 0, test exit 0, отказов 0: Core 985 (983 passed, 2 skipped), Capture 93, Voice 23 (22 passed, 1 skipped), View 1357. Совпадает с ожиданием брифа.

## Неверно или неточно

- Бриф называл три комментария с живым именем RitualRequested; таких мест четыре: шапка Flow.Login.cs:8, комментарий RemeasureMeasures:83, PreGameChrome.Login.cs:81 (все из брифа) и явная реализация ILoginFlowNode.RemeasureMeasures (строка 134). Четвёртое поправлено тем же правилом.
- Пункт 4 нашёл сверх пунктов 1-3 одно событие без подъёмов: TakeSelected (его единственный подъём был в мёртвом StepTake). Снято по правилу пункта 4; на поведение не влияет, подписка никогда не выполнялась.

## Пропущено

Нет.
