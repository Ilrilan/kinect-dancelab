# Факты прогонов T112s-drill (мутации и оконные проверки)

Копия: `C:/work/dancelab-wt/t112sdrill` (ветка `t112sdrill`). Дата: 2027-01-03.

## 1. Мутации (11 проверок)

| # | задача | правка файл:строка | тест | итог | чем убита |
|---|---|---|---|---|---|
| d1 | T112s-a9 | `Features/AttemptParts.cs:144` (убрать `restart.Clock = opsClock`) | `ClockTestsWiring.AttemptParts_FakeClock_RestartKeepsWiredClock` | УБИТА | `Assert.Same` (`ClockTestsWiring.cs:131`) |
| d2 | T112s-c3 | `Features/MediaFeature.cs:81-82` (убрать `Media2.Stop/Close`) | `MediaFeatureTests.ResetForNewRecord_WithClockOnSecondCarrier_ResetsItByStopAndClose` | УБИТА | `Assert.Contains` (`MediaFeatureTests.Reset.cs:23`) |
| d3 | T112s-c3 | `Features/MediaFeature.cs:83` (убрать `Media2.Open(null)`) | `MediaFeatureTests.ResetForNewRecord_ClearsCarrierState_AndRemovesSecondCarrierSource` | УБИТА | `Assert.Null` (`MediaFeatureTests.Reset.cs:40`) |
| d4 | T112s-c6e | `Features/MediaFeature.cs:104,111` (`SetGhostPanelColumn` → `(0,1)/(1,1)`) | `MediaFeatureTests.ApplyVideoLayout_*` (2 теста) | УБИТА | `Assert.Equal` (`MediaFeatureTests.VideoLayout.cs:77,95`) |
| d5 | T112s-c6e | `Features/CarrierEvents.cs:183` (`SecondGhostVisible = false`) | `CarrierEventsTests.Media2Failed_ShowsSecondScene_AndUserLayers` | УБИТА | `Assert.True` (`CarrierEventsTests.cs:201`) |
| d6 | T112s-c6f | `Features/SensorSessionController.cs:199` (`"Старт сенсора"`) | `SensorSessionControllerTests.SensorIndicator_StartAsyncSuccess_EnablesIndicatorWhenRunning` | УБИТА | `Assert.Equal` (`SensorSessionControllerTests.cs:164`) |
| d7 | T112s-c6f | `Features/MediaFeature.cs:103,110` (`SetVideoPanelColumn(1, 1)`) | `MediaFeatureTests.ApplyVideoLayout_*` (2 теста) | УБИТА | `Assert.Equal` (`MediaFeatureTests.VideoLayout.cs:77,95`) |
| d8 | T112s-c6i | `PreGameChrome.Tutorial.cs:53` (`IsPracticeButton => false`) | `TutorialFeatureTests` (21 тест) | ВЫЖИЛА | 21/21 зелёные (в тестах заглушка, продукт не зовётся) |
| d9 | T112s-c8a | `Features/SettingsFeature.cs:174-177` (убрать `if (view == null) return`) | `SettingsPlayAreaHandoverTests.ApplyPlayArea_BeforeHandover_NoCalls_AfterHandover_WritesSize` | УБИТА | `NullReferenceException` (`SettingsPlayAreaHandoverTests.cs:25`) |
| d10 | T112s-c10a | `Attempt/AttemptRestart.cs:250` (убрать `owner.ClearMusicEnded()`) | `AttemptRestartTests.RestartFromZeroCore_Regress_WritesDiagLine` | УБИТА | `Assert.False` (`AttemptRestartTests.cs:140`) |
| d11 | T112s-c10a | `Attempt/PrepareCountdown.cs:62` (убрать `guardOps.ClearRestartClockGuard()`) | `PrepareCountdownTests.ResumeWithRollback_MusicClosesClockGuard` | УБИТА | `Assert.True` (`PrepareCountdownTests.cs:59`) |

## 2. Оконные проверки (33 строки [О])

Среда после перезагрузки: 0 падений `Win32Exception` во всех прогонах (повторы не требовались); все 34 отдельных именованных метода прошли 1/1.

| # | задача | тест (класс / метод) | прошло / всего | падал без окна (`_fail_c6g`) | примечание |
|---|---|---|---|---|---|
| 1 | T112s-a3-fix | `PlayerSessionFaceTests` | 11/11 | нет | `FaceBodyId_...` 1/1 |
| 2 | T112s-a9 | `ClockTestsWiring`, `LoginFeatureTests` | 4/4; 23/23 | да (2; 2) | все 3 метода по 1/1 |
| 3 | T112s-b1 | `RecordCardLoaderTests` | 8/8 | да (8) | зелёный |
| 4 | T112s-b3, c2 | `ScreenPanelsVisibilityTests` | 5/5 | да (5) | все 5 методов зелёные |
| 5 | T112s-b6-b | `RecordCardStateTestsDefaults` | 2/4 | да (4) | КРАСНЫЙ: `PassedScale_IsUsed` (:111), `WithoutParameter_DefaultScaleWorks` (:127) |
| 6 | T112s-b8, p1 | `HistoryFeatureTests`, `NextUpAdvisorTests` | 26/26; 10/10 | нет | оба метода по 1/1 |
| 7 | T112s-b11 | `AttemptRestartTests`, `AttemptPlaybackTests` | 15/15; 17/17 | да (11; 10) | `PlaybackSplitTests` нет (только хелпер `.Doubles.cs`) |
| 8 | T112s-b12-a | `MainWindowFlowWiringTests`, `FlowCoordinator*`, `SceneSetupFeatureTests`, `RegressionLogTests`, `StartupProfilesTests` | 18/18; 83/83; 40/40; 6/6; 4/4 | да (18) | `player.exe` (`Regression/*`, `StartupProfileShots`) не запускался (запрет) |
| 9 | T112s-b12-b | `FlowSceneSetupClockTests` | 6/6 | да (6) | `StartSecondRound_...` 1/1 |
| 10 | T112s-b12-b | `RecordFlowNodeSetSpeedTests` (+ `FlowCoordinator*`) | 2/2 (+83/83) | да (2) | оба метода 1/1; `player.exe` запрещён |
| 11 | T112s-c1 | `AttemptStageOpsTests` | 6/6 | да (3) | все 5 STA-фактов зелёные |
| 12 | T112s-c3 | `RecordCardLoaderTests` | 8/8 | да (8) | живой прогон окна запрещён |
| 13 | T112s-c5 | `TutorialFeatureTests` | 21/21 | да (4) | оба метода по 1/1 |
| 14 | T112s-c6a, c6d | `CarrierViewTests` | 10/13 | да (13) | КРАСНЫЙ: `Play_Forwards_SettingCarrierClock` (:127), `Pause_Forwards_KeepsCarrierClock` (:143), `Stop_Forwards_PositionRewoundToStart` (:159) |
| 15 | T112s-c6a, c6e, c7 | `RecordCardLoaderTests`, `RecordCardLoaderSecondSceneTests`, `RecordCardSpeedTests`, `RecordCardFeatureTests`, `RecordCardStartTests` | 8/8; 1/1; 10/10; 13/13; 7/7 | да (8;1;10;12;7) | 3 метода по 1/1 |
| 16 | T112s-c6b | `DuoLayoutViewTests`, `SecondViewControllerTests` | 4/4; 9/9 | да (4; 2) | зелёные |
| 17 | T112s-c6c | `MediaFeatureTests.FindMusic_...`, `RecordCardFeatureTests.ResolveTake_...`, `LoadRecord_...` | 3/3 (17/17; 13/13) | да (17; 12) | все 3 метода по 1/1 |
| 18 | T112s-c6d | `AttemptFlowCommandsTests.ResumeOrHold_...`, `AttemptRestartTests.CountdownEnd_...`, `RestartFromZeroCore_ViaStartGate_...`, `SecondViewControllerTests.UpdateSecondView_OneView_...` | 4/4 (7/7; 15/15; 9/9) | да (11; 2; нет) | все 4 «плавающих» стабильно зелёные |
| 19 | T112s-c6e | `MediaFeatureTests`, `RecordCardLoaderTests`, `RecordCardLoaderSecondSceneTests`, `RecordCardFeatureTests` | 17/17; 8/8; 1/1; 13/13 | да (17;8;1;12) | метод `LoadRecord_AppliesLengths...` 1/1 |
| 20 | T112s-c6f | `SensorSessionControllerTests`, `MediaFeatureTests` | 5/5; 17/17 | да (2; 17) | все 3 метода по 1/1 |
| 21 | T112s-c6g | `MainWindowStartValuesTests`, `InputWindowHostTests`, `SettingsFeatureTests` (`CreateDarkButtonStyle`) | 4/4; 2/2; 13/13 | да (4; 2; 2) | `CreateDarkButtonStyle_...` 1/1, `new MainWindow` зелёные; `player.exe` запрещён |
| 22 | T112s-c6i | `TutorialFeatureTests` (`HoldStep_...`, `NodStep_...`, `SideArmStep_PressOnOtherElement_...`) | 21/21 (3/3) | да (4) | все 3 метода по 1/1 |
| 23 | T112s-c6i | `MainWindow.Advisor.cs:61-65` (`INextUpAdvisorHost.RunOnUi`) | 0/0 | нет | НЕ ВЫПОЛНЕНО: теста на реальном `MainWindow` нет, `player.exe` запрещён |
| 24 | T112s-c6i | `PreGameChrome.Tutorial.cs:53` (`ITutorialView.IsPracticeButton`): `TutorialFeatureTests` | 21/21 (3/3) | да (4) | чистый зелёный, но мутация d8 (`=> false`) ВЫЖИЛА (в тестах заглушка) |
| 25 | T112s-c7 | `SecondSceneDuoTests` | 6/6 | да (3) | `player.exe` запрещён |
| 26 | T112s-c8 | `LoginFeatureTests`, `SettingsFeatureTests` | 23/23; 13/13 | да (2; 2) | оба метода стилей по 1/1 |
| 27 | T112s-c8a | `SettingsFeatureTests`, `SettingsStylesTests`, `RecordCardStateTests`, `SensorSessionControllerTests`, `RecordCard*Tests` | 13/13; 4/4; 9/9; 5/5; 32/32 (Command/Row/Stars/CarrierView/Factory) | да (2;3;9;2;3;2;4;6) | `SetRecord_...`, `Frozen_...` 1/1; `player.exe` запрещён |
| 28 | T112s-c8c | `MainWindowModeViewTests`, `InputWindowHostTests`, `AngleRingTests` (`RelabelModeRing`, `SelectAngleRingButton`) | 10/10; 2/2; 4/4 | да (10; 2; нет) | `RelabelModeRing` на `new MainWindow` зелёный; `SelectAngleRingButton` без оконного теста, `player.exe` запрещён |
| 29 | T112s-c8c | `CarrierOpenRaceTests` | 6/6 | нет | все 6 зелёные |
| 30 | T112s-c9 | `FlowLoginSoloStepsTests` | 5/5 | да (5) | зелёный |
| 31 | T112s-c10a | `AttemptStageOpsTests`, `PrepareCountdownTests`, `ClockTestsWiring`, `AttemptRestartTests`, `AttemptPlaybackTests`, `PlayEntriesTests` | 6/6; 4/4; 4/4; 15/15; 17/17; 5/5 | да (3;4;2;11;10;3) | все 6 классов зелёные |
| 32 | T112s-c10b | `RecordCardSpeedTests`, `RecordCardStartTests`, `RecordCardFeatureTests` | 10/10; 7/7; 13/13 | да (10;7;12) | `SetSpeed_SetsFallbackRateAndGuardLine` 1/1 |
| 33 | T112s-c11a | `AttemptRestartTests`, `AttemptStageOpsTests`, `ClockTestsWiring` + 16 остальных классов фильтра (19 классов) | 150/150 | да (14 из 19) | все 19 классов (вкл. 14 STA из `_fail_c6g`) зелёные |

## 3. Сводка и детали красных

- **Мутации (11)**: убито **10** (`d1..d7, d9..d11`), выжила **1** (`d8`: `tools/player/PreGameChrome.Tutorial.cs:53`, `IsPracticeButton => false` — `TutorialFeatureTests` 21/21, единственное упоминание `IsPracticeButton` в тестах — заглушка `TutorialFeatureTests.Helpers.cs:41`).
- **Оконные проверки (33)**: зелёных **30** (в т.ч. 7 с оговоркой «живой `player.exe` не запускался по запрету брифа» и #24 с выжившей мутацией d8), красных **2** (#5 `RecordCardStateTestsDefaults`, #14 `CarrierViewTests`), не выполнено **1** (#23 `MainWindow.Advisor.cs:61-65` `INextUpAdvisorHost.RunOnUi`: нет автотеста на реальном `MainWindow`, `player.exe` запрещён).
- **Среда**: 0 падений `Win32Exception` за все прогоны (повторы не требовались); сборка 0 ошибок.
- **Красный #5 (`RecordCardStateTestsDefaults`, 2/4, `DefaultsDeliveryTests.cs`)**:
  1) `WithoutParameter_DefaultScaleWorks` (`DefaultsDeliveryTests.cs:127`): `Assert.Equal() Failure: Strings differ` — Expected `"Сложность 2/5"`, Actual `"Локинг · Связка 14 · Сложность 2/5 · Раку"···`.
  2) `PassedScale_IsUsed` (`DefaultsDeliveryTests.cs:111`): `Assert.Equal() Failure: Strings differ` — Expected `"Сложность 5/5"`, Actual `"Локинг · Связка 14 · Сложность 5/5 · Раку"···`.
- **Красный #14 (`CarrierViewTests`, 10/13, `CarrierViewTests.cs`)**:
  1) `Play_Forwards_SettingCarrierClock` (`CarrierViewTests.cs:127`): `Assert.NotNull() Failure: Value is null` (известный баг из `T112s-p`).
  2) `Pause_Forwards_KeepsCarrierClock` (`CarrierViewTests.cs:143`): `Assert.NotNull() Failure: Value is null`.
  3) `Stop_Forwards_PositionRewoundToStart` (`CarrierViewTests.cs:159`): `Assert.NotNull() Failure: Value is null`.
