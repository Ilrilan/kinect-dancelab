# T111f5d2c: подписки окна разложены по семействам

Дата: 24.12.2026
Статус: готово

## Сделано

Подписки MainWindow.cs на события вида preGame перенесены слово в слово в пять новых
частичных файлов, порядок исполнения всех подписок прежний (семейства чередовались,
поэтому у Record, Login, Profiles, Scene и Misc по 2-3 метода; вызовы стоят в MainWindow.cs
на местах первых строк блоков). Новые файлы: tools/player_trial/MainWindow.Flow.Record.cs,
MainWindow.Flow.Login.cs, MainWindow.Flow.Profiles.cs, MainWindow.Flow.Scene.cs,
MainWindow.Flow.Misc.cs.

Методы: SubscribeRecordFlow, SubscribeRecordPreviewFlow, SubscribeRecordRecommendFlow;
SubscribeLoginFlow, SubscribeLoginDuoFlow, SubscribeLoginPlayersFlow;
SubscribeProfilesFlow, SubscribeProfilesEditFlow, SubscribeProfilesHistoryFlow;
SubscribeSceneCheckFlow, SubscribeSceneParamsFlow, SubscribeSceneSetupFlow;
SubscribeMiscTutorialFlow, SubscribeMiscSettingsFlow.

Таблица всех подписок (в исходном порядке, номера строк до переноса):

| Событие | Где теперь |
|---|---|
| DebugRequested (1614) | осталось в MainWindow.cs |
| TutorialRequested | MainWindow.Flow.Misc.cs, SubscribeMiscTutorialFlow |
| TutorialSkipRequested | Misc, SubscribeMiscTutorialFlow |
| TutorialSpeakerToggled | Misc, SubscribeMiscTutorialFlow |
| SceneCheckSkipped | MainWindow.Flow.Scene.cs, SubscribeSceneCheckFlow |
| gestures.Activated | осталось в MainWindow.cs (по брифу) |
| VoiceToggled | осталось в MainWindow.cs |
| voice.StatusChanged | осталось в MainWindow.cs (по брифу) |
| RecordOpened | MainWindow.Flow.Record.cs, SubscribeRecordFlow |
| TakeSelected | Record, SubscribeRecordFlow |
| LibraryRequested | Record, SubscribeRecordFlow (выбор по экрану) |
| StartRequested | Record, SubscribeRecordFlow |
| PreviewWatchSelected | Record, SubscribeRecordPreviewFlow |
| PreviewDanceSelected | Record, SubscribeRecordPreviewFlow (выбор по экрану) |
| PreviewDoneDanceSelected | Record, SubscribeRecordPreviewFlow (выбор по экрану) |
| PreviewDoneLibrarySelected | Record, SubscribeRecordPreviewFlow |
| SpeedSelected | Record, SubscribeRecordPreviewFlow (выбор по экрану) |
| ViewCameraSelected | Record, SubscribeRecordPreviewFlow |
| ViewsCountSelected | Record, SubscribeRecordPreviewFlow |
| SecondViewSelected | Record, SubscribeRecordPreviewFlow |
| ProfileOpened | MainWindow.Flow.Profiles.cs, SubscribeProfilesFlow |
| ProfileClosed | Profiles, SubscribeProfilesFlow |
| LoginAccepted | MainWindow.Flow.Login.cs, SubscribeLoginFlow |
| RitualRequested | Login, SubscribeLoginFlow |
| DuoPlayRequested | Login, SubscribeLoginDuoFlow (выбор по экрану) |
| DuoSoloRequested | Login, SubscribeLoginDuoFlow |
| DuoSlotAccepted | Login, SubscribeLoginDuoFlow |
| DuoSlotProfile | Login, SubscribeLoginDuoFlow |
| DuoSlotNewProfile | Login, SubscribeLoginDuoFlow |
| DuoAnswerRequested | Login, SubscribeLoginDuoFlow |
| DuoJoinRequested | Login, SubscribeLoginDuoFlow |
| DuoConfirmRequested | Login, SubscribeLoginDuoFlow |
| DuoDeclineRequested | Login, SubscribeLoginDuoFlow (выбор по экрану) |
| SceneParamsRequested | MainWindow.Flow.Scene.cs, SubscribeSceneParamsFlow (выбор по экрану) |
| SceneParamsSaveRequested | Scene, SubscribeSceneParamsFlow |
| SceneSetupRequested | Scene, SubscribeSceneParamsFlow |
| Scene3dRequested | Scene, SubscribeSceneParamsFlow |
| SettingsRequested | MainWindow.Flow.Misc.cs, SubscribeMiscSettingsFlow (выбор по экрану) |
| SettingsHoldStepRequested | Misc, SubscribeMiscSettingsFlow |
| SettingsMethodToggled | Misc, SubscribeMiscSettingsFlow |
| SceneSetupNext | MainWindow.Flow.Scene.cs, SubscribeSceneSetupFlow |
| SceneSetupReady | Scene, SubscribeSceneSetupFlow |
| SceneSetupRetry | Scene, SubscribeSceneSetupFlow |
| SceneSetupRestart | Scene, SubscribeSceneSetupFlow |
| SceneSetupKeep | Scene, SubscribeSceneSetupFlow |
| SceneSetupFinishRequested | Scene, SubscribeSceneSetupFlow |
| PlayersCountSelected | Login, SubscribeLoginPlayersFlow |
| ProfileCreated | MainWindow.Flow.Profiles.cs, SubscribeProfilesEditFlow |
| ProfileEdited | Profiles, SubscribeProfilesEditFlow |
| ProfileSelected | Profiles, SubscribeProfilesEditFlow |
| ProfileDeleted | Profiles, SubscribeProfilesEditFlow |
| RecommendationOpened | MainWindow.Flow.Record.cs, SubscribeRecordRecommendFlow |
| RecommendSectionShown | MainWindow.Flow.Profiles.cs, SubscribeProfilesHistoryFlow |
| ScreenShown | Profiles, SubscribeProfilesHistoryFlow |

Отдельная таблица: выбор семейства, когда обработчик в окне или в виде, а не в фиче из
правила брифа (по экрану кнопки):

| Событие | Обработчик | Семейство по экрану кнопки |
|---|---|---|
| LibraryRequested | лямбда: preGame.Show (член вида PreGameChrome) | Record: «Назад» к записям с карточки |
| PreviewDanceSelected | лямбда: ShowPreGame (LoginFeature) + StartAttempt (AttemptFeature) | Record: экраны показа, область MediaFeature |
| PreviewDoneDanceSelected | тот же | Record: экраны показа |
| SpeedSelected | лямбда: speedSlider (поле окна) | Record: ступень скорости карточки |
| DuoPlayRequested | EnterDuo, тело в окне (MainWindow.Duo.cs) | Login: экран входа |
| DuoDeclineRequested | лямбда: duoConfirmDeclined (поле окна) + preGame.SetDuoConfirmOffer (вид) | Login: вопрос входа |
| SceneParamsRequested | лямбда: preGame.SetScene и preGame.Show (вид) | Scene: экран параметров сцены |
| SettingsRequested | лямбда: preGame.Show(PreGameScreen.Settings) (вид) | Misc: экран настроек |

Осталось в MainWindow.cs (обработчик целиком член окна, к семейству по таблице владельцев
не привязан): DebugRequested (SetUiMode, MainWindow.Input.cs, к тому же строка стоит до
блока общего входа), VoiceToggled (ToggleVoice, MainWindow.Input.cs, кнопка микрофона в
общей шапке), gestures.Activated и voice.StatusChanged (примеры из брифа).

Пункт 4 брифа (захват локальной переменной) не понадобился: все лямбды ссылаются только
на поля окна (ritualMatch, ritualMeasures, remeasureProfileId, duoConfirmDeclined,
sceneSetupActive, sceneSetupStage, speedSlider, scene, tuning); ни одна подписка не
осталась из-за захвата.

Прогон: bash /c/work/dancelab/.pm/copy_check.sh s44-flowfamilies f5d2c. Сборка exit 0,
0 Warning(s), 0 Error(s). Тесты: Core 924 (922 passed, 2 skipped, 0 failed), Capture 93
(0 failed), Voice 23 (22 passed, 1 skipped, 0 failed), View 1133 (0 failed). Совпадает
с ожидаемым из брифа; 2 пропущенных в Core и 1 в Voice были и до задачи (поведение не
менялось, новых тестов нет). Проверку окна на экране после слияния делает ведущий.

## Неверно или неточно

- Существенных расхождений с брифом нет. Уточнение: у SettingsRequested, SceneParamsRequested,
  LibraryRequested, DuoDeclineRequested обработчики из таблицы владельцев помечены «вид
  PreGameChrome», правило брифа про фичи их напрямую не покрывает; отнесены по экрану
  кнопки на основании примера preGame.Show и SetDuoConfirmOffer из брифа.
- Ожидание брифа «Core 924» сошлось как общее число; реально 922 passed плюс 2 skipped,
  отказов 0.

## Пропущено

- Ничего из объёма не пропущено: перенесены все 54 подписки из таблицы владельцев
  (раздел 3), диапазон 1614-1742 просмотрен целиком, прочие строки диапазона (создание
  voice, voiceInput, profilesPath, advisor, voice.VoiceAllowed и подписки игрового
  экрана game.*) по условию задачи не тронуты.
