# Архфакты: инвентаризация MainWindow.cs по областям (T111f5a, T111f5b, T111f5c)

Дата: 2026-12-21. Только чтение; источник: tools/player_trial/MainWindow.cs (20485 строк, UTF-8).

Скрипт: C:/Users/ilril/AppData/Local/Temp/pg_inventory_main/inventory.js (вне репозитория). Принцип: маскирование строк/комментариев (включая интерполяцию), тело class MainWindow ищется по фигурным скобкам, члены = объявления на верхнем уровне класса; вложенные методы/лямбды не выделяются. Пометка «проверка»: имя содержит Regress/Shot/WaitFor/Drive/Expect ИЛИ член лежит внутри тела Run*Regression/CaptureRegression.

## 1. Сводка по областям (без полей; по убыванию строк)

| область | членов | строк | рабочие | проверки |
|---|---|---|---|---|
| regression | 32 | 8133 | 21 | 11 |
| startup | 6 | 1584 | 6 | 0 |
| play | 49 | 1462 | 49 | 0 |
| login | 43 | 1007 | 43 | 0 |
| scenesetup | 46 | 910 | 44 | 2 |
| input | 27 | 795 | 27 | 0 |
| shots | 17 | 754 | 12 | 5 |
| views | 27 | 673 | 27 | 0 |
| capture | 17 | 442 | 17 | 0 |
| media | 17 | 385 | 17 | 0 |
| card | 11 | 333 | 11 | 0 |
| profiles | 20 | 299 | 20 | 0 |
| scene3d | 11 | 273 | 11 | 0 |
| solver | 18 | 214 | 18 | 0 |
| tutorial | 11 | 165 | 11 | 0 |
| other | 20 | 138 | 20 | 0 |
| journal | 7 | 121 | 7 | 0 |
| settings | 2 | 46 | 2 | 0 |

Всего членов (методы/свойства/конструкторы/вложенные типы): 381; полей: 381 (поля отдельной таблицей в разделе 3). Файл: 20485 строк.

## 2. Члены (исходный порядок строк)

| область | имя | строки | длина | обращений |
|---|---|---|---|---|
| shots?/regression | TourExitCode | 46–46 | 1 | 4 |
| other | Frozen | 64–68 | 5 | 5 |
| views?/other | RingArrowElement | 143–143 | 1 | 1 |
| solver?/play | coverageSum | 249–249 | 1 | 9 |
| solver?/play | coverageCount | 250–250 | 1 | 10 |
| login?/regression | RitualDemoLimitSec | 390–391 | 2 | 12 |
| play?/login | PlayerBySide | 412–423 | 12 | 2 |
| login | DuoDemoMatchKind | 488–495 | 8 | 19 |
| regression?/other | GameGhost | 539–539 | 1 | 0 |
| regression?/other | SecondGameGhost | 541–541 | 1 | 0 |
| login | DuoZoneGhostLeft | 543–543 | 1 | 0 |
| login | DuoZoneGhostRight | 545–545 | 1 | 0 |
| other?/play | PlayerRun | 604–628 | 25 | 9 |
| scenesetup | SceneSetupStage | 761–776 | 16 | 49 |
| scenesetup | SceneSetupPlace | 780–787 | 8 | 38 |
| solver?/play | scorer | 1023–1023 | 1 | 4 |
| solver?/play | lastScore | 1024–1024 | 1 | 13 |
| other?/play | UserBody | 1033–1073 | 41 | 5 |
| profiles?/play | attemptOpen | 1081–1081 | 1 | 11 |
| solver | AdvisorAskOutcome | 1129–1140 | 12 | 5 |
| input?/other | userHeading | 1147–1147 | 1 | 2 |
| solver?/play | lastScoredT | 1170–1170 | 1 | 2 |
| other?/solver | calArmLU | 1200–1200 | 1 | 1 |
| other?/solver | calArmLL | 1201–1201 | 1 | 1 |
| other?/solver | calArmRU | 1202–1202 | 1 | 1 |
| other?/solver | calArmRL | 1203–1203 | 1 | 1 |
| other?/solver | calLegLU | 1204–1204 | 1 | 1 |
| other?/solver | calLegLL | 1205–1205 | 1 | 1 |
| other?/solver | calLegRU | 1206–1206 | 1 | 1 |
| other?/solver | calLegRL | 1207–1207 | 1 | 1 |
| other?/solver | calibStart | 1208–1208 | 1 | 3 |
| other?/solver | lastCalibUs | 1209–1209 | 1 | 1 |
| other?/solver | calibrated | 1210–1210 | 1 | 2 |
| other?/solver | userBones | 1211–1211 | 1 | 1 |
| other?/solver | userLegM | 1212–1212 | 1 | 2 |
| views?/other | AppMode | 1256–1260 | 5 | 9 |
| other | StopwatchLike | 1266–1289 | 24 | 4 |
| startup | MainWindow | 1316–1318 | 3 | 3 |
| startup | **MainWindow** | 1320–2090 | 771 | 2 |
| journal | RegisterJournalWatchers | 2094–2118 | 25 | 1 |
| journal | PeopleWatch | 2122–2143 | 22 | 1 |
| journal | JournalSensor | 2149–2172 | 24 | 1 |
| journal | PreviewSessionDirCount | 2175–2179 | 5 | 2 |
| journal | ReadJournalLines | 2184–2201 | 18 | 2 |
| journal | AttemptPlayersText | 2204–2212 | 9 | 1 |
| journal | StopSessionRecorder | 2215–2232 | 18 | 2 |
| views | ApplyPlayArea | 2237–2243 | 7 | 1 |
| views | ApplyFullScreen | 2250–2268 | 19 | 3 |
| views | CreateDarkButtonStyle | 2277–2325 | 49 | 1 |
| views | **CreateDarkComboBoxStyle** | 2337–2417 | 81 | 1 |
| views | CreateDarkComboBoxItemStyle | 2426–2459 | 34 | 1 |
| other? | SetStatus | 2465–2469 | 5 | 44 |
| card | OpenRecord | 2474–2490 | 17 | 29 |
| card | TakesOf | 2496–2509 | 14 | 2 |
| card | TakeKey | 2512–2516 | 5 | 2 |
| card | ResolveTake | 2520–2529 | 10 | 2 |
| card | StartFromCard | 2534–2555 | 22 | 2 |
| media | PreviewOfferWanted | 2561–2584 | 24 | 1 |
| regression | DismissPreviewOffer | 2590–2606 | 17 | 3 |
| play | BackToLibrary | 2611–2632 | 22 | 20 |
| profiles | OpenProfiles | 2637–2642 | 6 | 4 |
| profiles | CreateProfile | 2650–2677 | 28 | 3 |
| profiles | EditProfile | 2679–2684 | 6 | 1 |
| profiles | SelectProfile | 2690–2728 | 39 | 5 |
| profiles | DeleteProfile | 2730–2736 | 7 | 1 |
| profiles | ApplyProfiles | 2739–2762 | 24 | 6 |
| profiles | SaveProfiles | 2764–2776 | 13 | 4 |
| regression?/other | SayDebug | 2780–2785 | 6 | 14 |
| profiles | HistoryPath | 2789–2790 | 2 | 5 |
| profiles | EnsureHistory | 2797–2812 | 16 | 8 |
| solver | AdvisorAutoEnabled | 2818–2818 | 1 | 2 |
| solver | RefreshRecommendations | 2824–2842 | 19 | 2 |
| solver | EnsureDanceRefs | 2848–2871 | 24 | 1 |
| solver?/card | DanceRefCardTitle | 2875–2880 | 6 | 1 |
| solver?/card | FindDanceRef | 2883–2899 | 17 | 2 |
| solver | AdvisorDebug | 2903–2913 | 11 | 1 |
| login?/solver | OnPreGameScreenShown | 2918–2943 | 26 | 1 |
| solver | AdvisorOnSectionShown | 2948–2956 | 9 | 2 |
| solver | AdvisorOpenAndAsk | 2962–2995 | 34 | 2 |
| solver | AdvisorAskAsync | 3001–3059 | 59 | 1 |
| solver | AdvisorFailNote | 3064–3069 | 6 | 5 |
| card?/media | TrackDurationSec | 3073–3074 | 2 | 5 |
| profiles | DeleteHistoryFile | 3078–3095 | 18 | 1 |
| profiles | AppendAttempt | 3099–3104 | 6 | 5 |
| profiles | AppendAttempt | 3110–3115 | 6 | 5 |
| profiles | AppendAttemptsForAll | 3119–3129 | 11 | 4 |
| profiles | CatalogHistoryFields | 3135–3165 | 31 | 2 |
| profiles | AppendAttemptCore | 3178–3228 | 51 | 2 |
| card | **LoadRecord** | 3233–3374 | 142 | 8 |
| views | ApplyVideoLayout | 3382–3407 | 26 | 4 |
| views | UpdateSecondView | 3421–3482 | 62 | 1 |
| views?/media | UpdateSecondViewLabel | 3486–3495 | 10 | 1 |
| views | ApplySecondViewSource | 3504–3566 | 63 | 3 |
| views | SetViewCount | 3573–3597 | 25 | 4 |
| media | EnsureMusicOpenedAsync | 3606–3635 | 30 | 1 |
| startup | **ApplyStartup** | 3638–4340 | 703 | 1 |
| startup | OnTick | 4342–4353 | 12 | 2 |
| startup | TickCore | 4355–4431 | 77 | 1 |
| startup | LoadCamRoot | 4440–4457 | 18 | 1 |
| play | StepVideoFrame | 4467–4505 | 39 | 2 |
| play?/media | UpdateVideoFrame | 4508–4508 | 1 | 2 |
| play | UpdateLive | 4514–4576 | 63 | 1 |
| play | StepUserBody | 4589–4630 | 42 | 3 |
| scene3d | ResetUserDisplay | 4635–4642 | 8 | 5 |
| solver?/other | CoverageOk | 4645–4646 | 2 | 3 |
| solver?/other | PoseScore01 | 4650–4658 | 9 | 1 |
| scene3d | ResetBodyCalibration | 4663–4687 | 25 | 2 |
| scene3d | CollectCalibration | 4690–4764 | 75 | 1 |
| scene3d?/other | Median | 4767–4779 | 13 | 4 |
| play | UpdateHud | 4781–4828 | 48 | 2 |
| play | UpdateGameChrome | 4835–4860 | 26 | 2 |
| play | LegHudLine | 4867–4896 | 30 | 1 |
| scene3d | CollectFloorSample | 4899–4937 | 39 | 2 |
| scene3d | RecalcFloor | 4941–4956 | 16 | 1 |
| scene3d | TrackFloorY | 4960–4966 | 7 | 3 |
| scene3d | UpdateFloor | 4970–4988 | 19 | 1 |
| scene3d | FloorHudLine | 4990–5001 | 12 | 2 |
| scene3d | UpdateScene | 5004–5049 | 46 | 1 |
| scene3d?/other | RootHeight | 5052–5064 | 13 | 11 |
| views | OnModeChanged | 5067–5081 | 15 | 1 |
| card | TitleEntry | 5087–5101 | 15 | 3 |
| card | GameTrackTitle | 5113–5150 | 38 | 2 |
| play | OpenPauseCameraScreens | 5159–5182 | 24 | 4 |
| play | RefreshPauseCameraScreens | 5186–5192 | 7 | 4 |
| play | ClosePauseCameraScreens | 5196–5199 | 4 | 14 |
| login | ShowPreGame | 5202–5206 | 5 | 15 |
| login | ApplyStage | 5209–5220 | 12 | 2 |
| login | ShowLogin | 5223–5241 | 19 | 22 |
| login | ResetDuoLogin | 5246–5272 | 27 | 4 |
| login | UpdateRitual | 5276–5296 | 21 | 3 |
| login | DuoLoginEngaged | 5302–5315 | 14 | 3 |
| login | UpdateLoginMode | 5322–5336 | 15 | 2 |
| login?/play | ApplyLoginPeople | 5343–5370 | 28 | 2 |
| login | SwitchLoginMode | 5375–5394 | 20 | 7 |
| input | **UpdateGestures** | 5400–5515 | 116 | 6 |
| input | ScreenFits | 5523–5540 | 18 | 6 |
| input | UpdateEdgePager | 5553–5595 | 43 | 1 |
| input | UpdatePauseEdgePager | 5600–5643 | 44 | 1 |
| input | BuildScreenZones | 5648–5692 | 45 | 4 |
| input | CollectPauseGestureTargets | 5700–5723 | 24 | 11 |
| input | NearestPoseForGestures | 5741–5801 | 61 | 8 |
| input | GestureBodyIdForDuo | 5806–5820 | 15 | 10 |
| input | GestureDuoSlotViews | 5825–5836 | 12 | 1 |
| input | CollectGestureTargets | 5839–5844 | 6 | 36 |
| input | CollectGestureTargets | 5846–5875 | 30 | 36 |
| input | AnswerHead | 5880–5896 | 17 | 5 |
| input | OnGestureShake | 5900–5903 | 4 | 12 |
| input?/other | ReadFlowState | 5908–5911 | 4 | 1 |
| input?/other | RegisterFlowActions | 5917–5971 | 55 | 1 |
| input?/other | CancelRow | 5975–5986 | 12 | 9 |
| tutorial | TutorialDue | 5989–5993 | 5 | 1 |
| tutorial | TutorialDt | 5996–6002 | 7 | 1 |
| scenesetup?/other | SceneDt | 6008–6014 | 7 | 1 |
| tutorial | OpenTutorial | 6017–6026 | 10 | 5 |
| tutorial | OpenTutorialFromHeader | 6028–6031 | 4 | 1 |
| tutorial | StartTutorialStep | 6034–6049 | 16 | 2 |
| tutorial | ShowTutorialStep | 6053–6060 | 8 | 2 |
| tutorial | TutorialUserFrame | 6063–6084 | 22 | 2 |
| tutorial | StepTutorial | 6087–6130 | 44 | 4 |
| input | OnGestureActivated | 6133–6146 | 14 | 1 |
| tutorial | NextTutorialStep | 6150–6166 | 17 | 4 |
| tutorial | FinishTutorial | 6170–6191 | 22 | 2 |
| tutorial | ToggleTutorialSpeaker | 6194–6203 | 10 | 1 |
| input | UpdateVoice | 6208–6230 | 23 | 1 |
| input | OnVoiceStatusChanged | 6233–6237 | 5 | 1 |
| input | ToggleVoice | 6240–6245 | 6 | 2 |
| input | **OnVoiceCommand** | 6248–6359 | 112 | 15 |
| card | StepSpeedVoice | 6365–6390 | 26 | 2 |
| regression | ReadWavPcm16 | 6393–6413 | 21 | 15 |
| regression | VoiceFixturePath | 6417–6436 | 20 | 15 |
| regression | FindButtonByText | 6441–6463 | 23 | 160 |
| regression | ButtonContentText | 6468–6477 | 10 | 2 |
| regression | FindTextBox | 6480–6502 | 23 | 1 |
| input | GestureScreenPlane | 6513–6549 | 37 | 6 |
| input | GestureAimAt | 6552–6556 | 5 | 6 |
| input | GesturePointAt | 6559–6562 | 4 | 30 |
| regression | DriveGestures | 6568–6577 | 10 | 88 |
| regression | WithHeadShift | 6580–6591 | 12 | 12 |
| shots | ApplyGestureShot | 6598–6612 | 15 | 1 |
| shots | ApplyTutorialShot | 6619–6632 | 14 | 1 |
| login | **StepRitual** | 6636–6789 | 154 | 15 |
| login | **StepRitualDuo** | 6798–6942 | 145 | 10 |
| login | UpdateDuoLoginPanel | 6948–6971 | 24 | 8 |
| login | DuoSlotButtonsFor | 6976–6995 | 20 | 2 |
| login | DuoPlaceKindFor | 6999–7018 | 20 | 2 |
| login | ApplyDuoAnswer | 7024–7066 | 43 | 5 |
| login | StepDuoHead | 7070–7082 | 13 | 1 |
| regression | DriveDuoHead | 7088–7094 | 7 | 5 |
| login | DuoLineText | 7099–7152 | 54 | 2 |
| login?/play | SlotUserFrame | 7155–7170 | 16 | 2 |
| login | CollectBodySpots | 7178–7196 | 19 | 4 |
| login | DemoDuoMatch | 7202–7231 | 30 | 1 |
| login | EnterDuo | 7238–7291 | 54 | 2 |
| login?/play | EnterSolo | 7296–7317 | 22 | 3 |
| login | AcceptDuoSlot | 7321–7333 | 13 | 2 |
| login | OpenDuoSlotProfiles | 7338–7342 | 5 | 2 |
| login | OpenDuoSlotNewProfile | 7347–7352 | 6 | 2 |
| login | SetPlayersCount | 7356–7360 | 5 | 1 |
| login | DuoHeaderText | 7363–7378 | 16 | 2 |
| login | StartDuoDemo | 7382–7391 | 10 | 4 |
| login | FillDemoPlayer | 7394–7412 | 19 | 2 |
| play?/login | DuoAttemptOn | 7415–7415 | 1 | 11 |
| login | AttemptBodySpots | 7421–7437 | 17 | 2 |
| login | SetDuoDemoRightBody | 7443–7446 | 4 | 5 |
| login?/regression | LoginDemoPeople | 7451–7451 | 1 | 8 |
| login?/play | DemoFrameOnFloor | 7460–7466 | 7 | 2 |
| play | FindPlayerByBody | 7470–7486 | 17 | 2 |
| play?/login | OtherPlayer | 7489–7489 | 1 | 2 |
| play | StartDuoAttempt | 7501–7545 | 45 | 1 |
| play | UpdateLiveDuo | 7555–7623 | 69 | 1 |
| play | UpdateDuoLayout | 7633–7707 | 75 | 1 |
| play | UpdateZones | 7719–7748 | 30 | 1 |
| play | UpdateZoneSide | 7756–7822 | 67 | 2 |
| login | DuoDemoProfiles | 7825–7837 | 13 | 1 |
| login | EnterAs | 7840–7853 | 14 | 4 |
| profiles | FinishRemeasure | 7856–7869 | 14 | 1 |
| profiles | CloseProfiles | 7875–7883 | 9 | 6 |
| profiles | ProfileLegM | 7886–7890 | 5 | 1 |
| profiles | LoginMeasures | 7893–7898 | 6 | 2 |
| login?/play | LegsMissing | 7901–7909 | 9 | 2 |
| login | RitualRootPosition | 7915–7937 | 23 | 1 |
| login | CalibrateSceneFromRitual | 7944–7975 | 32 | 2 |
| scenesetup | SaveScene | 7979–7999 | 21 | 7 |
| scenesetup | ApplySceneParamsSave | 8003–8012 | 10 | 1 |
| scenesetup | DemoSceneParams | 8017–8025 | 9 | 3 |
| scenesetup | OpenSceneCheckAfterLogin | 8037–8053 | 17 | 3 |
| scenesetup | StartSceneCheck | 8057–8070 | 14 | 8 |
| scenesetup | StepSceneCheck | 8083–8149 | 67 | 6 |
| scenesetup | FinishSceneCheck | 8155–8184 | 30 | 1 |
| scenesetup | SkipSceneCheck | 8188–8196 | 9 | 1 |
| scenesetup | UpdateSceneCheckUi | 8199–8204 | 6 | 2 |
| scenesetup | StartSceneSetup | 8238–8274 | 37 | 12 |
| scenesetup | OpenScene3d | 8277–8281 | 5 | 1 |
| scenesetup | GoSceneSetupNext | 8285–8300 | 16 | 5 |
| scenesetup?/play | StepOfCurrentSceneDiagonal | 8303–8314 | 12 | 1 |
| scenesetup | GoSceneSetupReady | 8319–8337 | 19 | 5 |
| scenesetup | BeginSceneSetupPoints | 8341–8356 | 16 | 3 |
| scenesetup | BeginSceneSetupPlace | 8361–8378 | 18 | 3 |
| scenesetup | StepSceneSetupPlace | 8384–8406 | 23 | 1 |
| scenesetup | UpdateSceneSetupPlaceHint | 8411–8418 | 8 | 3 |
| scenesetup | UpdateSceneSetupUi | 8421–8428 | 8 | 3 |
| scenesetup | RestartSceneSetupShow | 8432–8442 | 11 | 1 |
| scenesetup | SceneSetupPassLine | 8445–8450 | 6 | 2 |
| scenesetup | SceneSetupPlaceName | 8453–8461 | 9 | 11 |
| scenesetup | SceneSetupPlaceTitle | 8464–8472 | 9 | 1 |
| scenesetup | SceneSetupZoneReturnText | 8475–8483 | 9 | 1 |
| scenesetup | SceneSetupPlayerPosition | 8488–8508 | 21 | 3 |
| scenesetup | SceneSetupPlayerOffset | 8513–8527 | 15 | 3 |
| scenesetup | SceneSetupZoneEnter | 8532–8540 | 9 | 2 |
| scenesetup | SceneSetupZoneAccept | 8544–8552 | 9 | 1 |
| scenesetup | SceneSetupPlaceRemainingM | 8556–8571 | 16 | 1 |
| scenesetup | SceneSetupPlaceRemainingText | 8575–8579 | 5 | 2 |
| scenesetup | SceneSetupAccuracyLowNodAllowed | 8583–8587 | 5 | 1 |
| scenesetup | DriveSceneSetupPass | 8598–8620 | 23 | 1 |
| scenesetup | SceneSetupDemoShiftM | 8627–8635 | 9 | 6 |
| scenesetup | DriveSceneSetupPlaceWait | 8641–8655 | 15 | 1 |
| shots | DriveSceneSetupLowShot | 8661–8673 | 13 | 1 |
| scenesetup | RestartSceneSetup | 8677–8707 | 31 | 1 |
| scenesetup | KeepSceneSetupAsIs | 8711–8725 | 15 | 1 |
| scenesetup | ShowSceneSetupDone | 8731–8742 | 12 | 4 |
| scenesetup | StepSceneSetup | 8746–8795 | 50 | 27 |
| scenesetup | **StepSceneSetupPoints** | 8808–8888 | 81 | 1 |
| scenesetup | **SolveSceneSetup** | 8898–9030 | 133 | 1 |
| scenesetup | FinishSceneSetup | 9033–9042 | 10 | 2 |
| scenesetup | AbandonSceneSetup | 9048–9054 | 7 | 1 |
| scenesetup | UpdateScene3d | 9058–9081 | 24 | 1 |
| input | SetUiMode | 9092–9154 | 63 | 10 |
| play?/other | RestartDiagActive | 9158–9159 | 2 | 1 |
| play | RestartDiag | 9164–9175 | 12 | 13 |
| play | ClockSeconds | 9184–9211 | 28 | 72 |
| play | GuardRestartClock | 9222–9257 | 36 | 1 |
| play | UpdateStopPoseTick | 9271–9331 | 61 | 1 |
| play | FireStopPose | 9335–9351 | 17 | 2 |
| play | ResetStopPoseTrackers | 9356–9364 | 9 | 7 |
| play | RecomputeStopPoseIntervals | 9369–9374 | 6 | 3 |
| play | InReferenceStopPose | 9377–9388 | 12 | 1 |
| play | StartGateWanted | 9396–9396 | 1 | 2 |
| play | ResetStartGateHold | 9399–9405 | 7 | 3 |
| play | StartGateMismatchedLimbs | 9420–9441 | 22 | 1 |
| play | UpdateStartGateTick | 9457–9504 | 48 | 2 |
| play | StartGatePlayerReady | 9513–9547 | 35 | 2 |
| play | PlayOrResume | 9554–9564 | 11 | 3 |
| play | SetPauseMenu | 9569–9578 | 10 | 12 |
| play | ResumeFromPause | 9587–9633 | 47 | 4 |
| play | **TogglePlay** | 9635–9719 | 85 | 7 |
| play | UpdatePlayButton | 9722–9727 | 6 | 23 |
| play | FinishPlayback | 9736–9772 | 37 | 3 |
| play | RestartAttemptCountdown | 9776–9785 | 10 | 3 |
| play | StartAttempt | 9789–9826 | 38 | 9 |
| play | CountdownTick | 9828–9851 | 24 | 1 |
| media | StartPreview | 9863–9879 | 17 | 1 |
| media | StopPreviewByButton | 9882–9888 | 7 | 1 |
| media | EndPreview | 9896–9926 | 31 | 3 |
| media | WritePreviewRows | 9933–9951 | 19 | 1 |
| media | WritePreviewRow | 9956–9986 | 31 | 2 |
| play | ShowFinalOverlay | 9997–10049 | 53 | 4 |
| play | ShowFinalOverlayDuo | 10058–10097 | 40 | 1 |
| play | FinalRetry | 10101–10104 | 4 | 2 |
| play | FinalToTracks | 10108–10112 | 5 | 2 |
| play | HideFinalOverlay | 10116–10121 | 6 | 8 |
| views?/journal | AngleButtonLabel | 10124–10134 | 11 | 3 |
| views | PopulateAngles | 10139–10187 | 49 | 2 |
| views?/other | AddRingButton | 10191–10209 | 19 | 2 |
| views?/other | StyleRingButton | 10212–10216 | 5 | 3 |
| views?/other | YawRad | 10219–10223 | 5 | 12 |
| views | **SwitchAngle** | 10229–10315 | 87 | 6 |
| views | CardViewCameras | 10323–10339 | 17 | 4 |
| views?/other | CameraNumber | 10343–10348 | 6 | 5 |
| views?/other | UpdateCardViewCamera | 10354–10367 | 14 | 5 |
| views | PickCardView | 10372–10376 | 5 | 1 |
| views | SetViewsCount | 10383–10388 | 6 | 5 |
| views | PickSecondView | 10393–10404 | 12 | 2 |
| settings | SaveAppearance | 10408–10420 | 13 | 2 |
| settings | ApplyTuning | 10428–10460 | 33 | 11 |
| regression?/input | HoldTicks | 10465–10468 | 4 | 8 |
| views | VoiceViewAngle | 10473–10495 | 23 | 1 |
| card | OnSpeedChanged | 10498–10539 | 42 | 1 |
| views | OnZoomChanged | 10545–10561 | 17 | 2 |
| play | **RestartFromZero** | 10569–10735 | 167 | 12 |
| media | ApplySpeedSound | 10749–10821 | 73 | 4 |
| media | RemoveSpeedSound | 10826–10844 | 19 | 4 |
| media | TrackSpeedSound | 10856–10898 | 43 | 1 |
| media | SpeedSoundStep | 10903–10914 | 12 | 1 |
| media?/card | SpeedStepDir | 10918–10918 | 1 | 2 |
| media | SpeedSoundName | 10923–10932 | 10 | 1 |
| media | UpdateSoundStatusLine | 10937–10957 | 21 | 3 |
| input?/play | NearestUserId | 10959–10977 | 19 | 6 |
| capture?/other | IndexOfTracker | 10980–10980 | 1 | 1 |
| capture?/other | SelectedKey | 10982–10982 | 1 | 2 |
| capture | OnTrackerChanged | 10984–10997 | 14 | 1 |
| capture | OnSensorButton | 10999–11020 | 22 | 1 |
| capture | ToggleRecord | 11023–11043 | 21 | 1 |
| capture | StopRecorder | 11045–11058 | 14 | 3 |
| capture | WatchTrialSession | 11069–11096 | 28 | 1 |
| capture | RestartTrialSessionAsync | 11101–11140 | 40 | 1 |
| capture | TrackReplayFrame | 11150–11166 | 17 | 1 |
| capture | ReplaySec | 11170–11178 | 9 | 5 |
| capture | CaptureCursorSample | 11200–11216 | 17 | 9 |
| capture | SnapshotCapturePlane | 11220–11230 | 11 | 1 |
| capture | TrackCaptureGestures | 11236–11310 | 75 | 1 |
| regression | **CaptureRegression** | 11314–11464 | 151 | 13 |
| capture | UpdateReplayDebug | 11470–11488 | 19 | 1 |
| capture | StartAsync | 11490–11564 | 75 | 5 |
| capture | StopAsync | 11566–11606 | 41 | 4 |
| capture | StopNow | 11608–11644 | 37 | 1 |
| media | FindVideo | 11646–11670 | 25 | 3 |
| media | FindMusic | 11675–11685 | 11 | 1 |
| media | MusicFromCatalog | 11690–11700 | 11 | 1 |
| other? | RepoRoot | 11702–11711 | 10 | 30 |
| shots | ShotIfRequested | 11714–11729 | 16 | 2 |
| shots | **ApplyGameStateForShot** | 11732–11856 | 125 | 1 |
| shots?/regression | **RunTourAsync** | 11866–12078 | 213 | 1 |
| shots?/regression | SeekTourMomentAsync | 12086–12109 | 24 | 2 |
| shots | ImageHash | 12115–12141 | 27 | 2 |
| shots?/regression | TourZoomStepAsync | 12146–12198 | 53 | 2 |
| shots?/regression | **BuildTourRow** | 12207–12296 | 90 | 1 |
| shots?/other | MinSceneOpaquePx | 12301–12315 | 15 | 1 |
| shots?/regression | SaveTourSheet | 12320–12396 | 77 | 1 |
| shots | CaptureElement | 12402–12424 | 23 | 4 |
| shots?/other | CountOpaquePixels | 12427–12446 | 20 | 1 |
| other?/card | ReadCanonicalSource | 12449–12463 | 15 | 1 |
| shots?/other | JoinNums | 12466–12475 | 10 | 2 |
| shots | SavePng | 12478–12495 | 18 | 4 |
| regression | **RunMediaRegression** | 12509–12728 | 220 | 1 |
| regression | **RunMusicRegression** | 12741–13235 | 495 | 1 |
| regression?/media | **TryWriteShortWav** | 13244–13327 | 84 | 1 |
| regression | **RunUiRegression** | 13360–14443 | 1084 | 1 |
| regression | **RunCaptureRegression** | 14475–14745 | 271 | 1 |
| regression | **RunPreGameRegression** | 14750–18218 | 3469 | 1 |
| regression | **RunDuoRegression** | 18240–19494 | 1255 | 1 |
| regression | OpenStyleFromMenu | 19511–19532 | 22 | 6 |
| regression | **RunCatalogRegression** | 19534–20336 | 803 | 1 |
| regression | EntryTypeNo | 20339–20342 | 4 | 1 |
| regression | CountCardTitles | 20345–20364 | 20 | 6 |
| regression | FindTextBlockByText | 20367–20389 | 23 | 5 |
| regression | FindCardByTitle | 20392–20402 | 11 | 7 |
| regression | WaitFor | 20405–20419 | 15 | 89 |
| regression | SendKey | 20426–20461 | 36 | 45 |
| regression | Pos | 20464–20464 | 1 | 46 |
| regression | Dur | 20467–20469 | 3 | 7 |
| regression | RepoPath | 20472–20482 | 11 | 20 |

Жирным — методы/члены длиннее 80 строк (25 шт.).

## 3. Поля (исходный порядок строк)

| имя | строка | тип | области обращающихся методов |
|---|---|---|---|
| TourTsvColumns | 49 | string | shots |
| Panel | 70 | Brush | startup, regression |
| Text | 71 | Brush | solver, startup, views |
| RingIdle | 72 | Brush | views |
| RingActive | 75 | Brush | views |
| RingActiveText | 78 | Brush | views |
| opts | 80 | Options | startup, journal, card, media, solver, profiles, play, views, input, tutorial, login, capture, shots, regression |
| trackerBox | 81 | ComboBox | startup, capture |
| sensorButton | 82 | Button | startup, capture |
| recordButton | 83 | Button | startup, capture |
| modeLabel | 86 | TextBlock | startup |
| modeBox | 87 | ComboBox | startup, views, input |
| sceneFront | 90 | SceneCanvas | startup, scene3d |
| sceneTop | 91 | SceneCanvas | startup, scene3d |
| sceneStats | 92 | TextBlock | startup, scene3d |
| sceneNoSensor | 104 | TextBlock | startup, scene3d |
| playButton | 115 | Button | startup, play |
| restartButton | 116 | Button | startup |
| attemptButton | 117 | Button | startup |
| countdownLabel | 118 | TextBlock | startup |
| countdownBox | 120 | ComboBox | startup, play, regression |
| CameraYawStepDeg | 125 | double | views |
| RingArrowToolTip | 129 | string | startup, regression |
| CameraYawSign | 137 | double | views |
| angleRing | 138 | Canvas | startup, views, regression |
| ringButtons | 139 | List<Button> | input, views, regression |
| ringArrow | 144 | System.Windows.Shapes.Path | views, startup, regression |
| currentCamera | 145 | string? | card, play, input, views, shots, regression |
| viewCamera | 150 | string? | card, views, regression |
| speedLabel | 151 | TextBlock | startup |
| speedSlider | 152 | Slider | startup, input, card, regression |
| speedValue | 153 | TextBlock | startup, card |
| soundValue | 158 | TextBlock | startup, media |
| zoomLabel | 162 | TextBlock | startup |
| zoomSlider | 163 | Slider | startup, play, input, views, shots, regression |
| zoomValue | 164 | TextBlock | startup, views |
| countdownText | 165 | TextBlock | startup, play, media, shots |
| countdownTimer | 177 | DispatcherTimer | startup, play, card, media, capture |
| FinalCardBrush | 186 | Brush | — |
| finalCard | 187 | Border | startup, play, regression |
| finalTitle | 198 | TextBlock | startup, play |
| finalTotal | 199 | TextBlock | startup, play |
| finalStats | 207 | TextBlock | startup, play |
| finalRetryButton | 214 | Button | startup |
| finalCloseButton | 215 | Button | startup |
| finalSoloStack | 220 | StackPanel | startup, play |
| finalDuoGrid | 221 | Grid | startup, play |
| finalDuoNames | 222 | TextBlock | startup, play |
| finalDuoTitles | 227 | TextBlock | startup, play |
| finalDuoBigs | 232 | TextBlock | startup, play |
| finalDuoStats | 237 | TextBlock | startup, play |
| finalDuoDuration | 242 | TextBlock | startup, play |
| finalDurationSec | 244 | double | play |
| recorder | 252 | LiveRecorder? | capture |
| status | 253 | TextBlock | startup, other, input, regression |
| videoZoom | 254 | ScaleTransform | startup, play |
| videoPan | 255 | TranslateTransform | startup, play |
| media | 256 | MediaElement | startup, card, play, views, media, shots, regression |
| speedMedia | 265 | MediaElement | startup, card, play, media, shots, regression |
| speedSoundFile | 266 | string? | startup, card, play, media, shots, regression |
| speedSoundStep | 267 | double | startup, play, media, regression |
| speedSoundOpened | 268 | bool | startup, play, media, regression |
| speedSoundFailedFile | 269 | string? | startup, media |
| speedSoundFailedStep | 270 | double | startup, media |
| speedSoundFailMessage | 271 | string? | startup, media, regression |
| speedSoundAppliedUtc | 272 | DateTime | play, media |
| speedSoundPendingSource | 273 | string? | play, media |
| speedMediaOpenedCount | 274 | int | startup, regression |
| speedMediaFailedCount | 275 | int | startup, regression |
| speedSoundRetries | 276 | int | startup, media |
| SpeedSoundOpenTimeoutSec | 277 | double | media |
| SpeedSoundOpenRetries | 278 | int | media |
| restartDiagClock | 279 | System.Diagnostics.Stopwatch | play, regression |
| restartDiagLines | 280 | List<string> | play, regression |
| restartDiagRun | 281 | int | play |
| restartClockGuardUtc | 282 | DateTime | play, views, card |
| restartClockStartUtc | 283 | DateTime | play, regression |
| restartClockFixes | 284 | int | play, regression |
| videoPanel | 287 | Grid | startup, views, play, input, shots, regression |
| ghost | 288 | GhostCanvas | regression, startup, card, play, scene3d, input, views, capture, shots |
| ghostPanel | 291 | Grid | startup, views, play, input, shots, regression |
| viewCount | 297 | int | startup, card, play, views, media, settings, regression |
| appearancePath | 301 | string | startup, settings, regression |
| tuning | 306 | TuningSettings | login, startup, tutorial, play, settings, regression |
| tuningPath | 310 | string | startup, settings, regression |
| stopPoseParams | 314 | StopPoseParams | startup, play, settings, regression |
| ritualLeader | 318 | RitualLeader | login, startup, settings |
| secondViewCamera | 319 | string | startup, views, play, settings, regression |
| media2Ok | 320 | bool | startup, card, play, views, media, regression |
| secondViewCorrections | 321 | int | card, views, regression |
| currentVideoFile2 | 322 | string? | startup, card, views, regression |
| media2 | 326 | MediaElement | startup, card, play, views, media, capture, regression |
| secondGhost | 330 | GhostCanvas | regression, startup, card, views |
| secondViewBorder | 333 | Border | startup |
| secondViewLabel | 342 | TextBlock | startup, views |
| secondViewPanel | 356 | Grid | startup, views, play, regression |
| game | 366 | GameChrome | startup, play, card, input, media, views, shots, regression |
| preGame | 369 | PreGameChrome | startup, journal, card, regression, play, profiles, solver, login, input, tutorial, shots, scenesetup, media, views, settings, capture |
| ritual | 370 | RitualTracker | startup, login, settings |
| ritualT | 371 | double | login, regression |
| leaderT | 372 | double | login, regression |
| ritualMatch | 373 | ProfileMatch | startup, login, regression |
| ritualMeasures | 374 | BodyMeasures? | startup, login, profiles |
| lastRitualState | 375 | RitualState | journal, startup, login, regression |
| ritualFinished | 376 | bool | login, profiles, regression |
| ritualDemo | 377 | bool | startup, login, regression |
| ritualFrozen | 378 | bool | startup, login |
| remeasureProfileId | 379 | string? | startup, login, profiles, regression |
| ritualLastTickUtc | 380 | DateTime | login, regression |
| leaderAbsentSec | 381 | double | login |
| ritualDoneT | 382 | double | login |
| ritualDemoStand | 383 | bool | startup, login, regression |
| RitualTimeoutLimitSec | 395 | double | startup, regression |
| duo | 401 | bool | input, login, play, regression |
| playersCount | 404 | int | login, play, regression |
| duoPlayers | 407 | PlayerRun | play, media, profiles, login, regression |
| DuoDemoLeftId | 426 | int | login, regression |
| DuoDemoRightId | 428 | int | login, regression |
| duoLoginDemo | 431 | bool | startup, login, regression |
| duoConfirmDeclined | 436 | bool | startup, login |
| loginSlots | 439 | PlayerSlots | login, input |
| attemptSlots | 443 | PlayerSlots | input, play, regression |
| duoRitual | 447 | RitualTracker | startup, login, settings |
| duoRitualState | 449 | RitualState | journal, startup, login |
| duoRitualMatch | 455 | ProfileMatch | login, regression |
| duoRitualMeasures | 461 | BodyMeasures? | login |
| duoRitualFinished | 463 | bool | startup, login, regression |
| duoSlotProfiles | 468 | UserProfile? | journal, profiles, login, regression |
| duoSlotChoosing | 471 | int? | profiles, login, input, regression |
| duoSlotCreating | 474 | int? | profiles, login, input, regression |
| duoHead | 478 | HeadAnswerTracker | login |
| duoSoloAsked | 483 | bool | profiles, login |
| duoDemoMatchKind | 497 | DuoDemoMatchKind | startup, login, regression |
| lastDuoViews | 501 | SlotView | login |
| lastDuoPoses | 507 | Dictionary<int, ReconstructedPose> | login |
| lastDuoFloor | 509 | double | login |
| duoLeaderAbsentSec | 511 | double | login |
| mainArea | 517 | Grid | startup, play |
| duoViews | 522 | Grid | startup, views, play, input, regression |
| duoCenter | 526 | Grid | startup, views, play, regression |
| duoLeftZone | 531 | Grid | startup, regression |
| duoRightZone | 532 | Grid | startup, regression |
| zoneGhostLeft | 533 | GhostCanvas | login, startup, card, play, regression |
| zoneGhostRight | 534 | GhostCanvas | login, startup, card, play, regression |
| duoDividerLayer | 549 | Canvas | startup, play |
| duoLeftDivider | 550 | System.Windows.Shapes.Rectangle | startup, play |
| duoRightDivider | 555 | System.Windows.Shapes.Rectangle | startup, play |
| DuoDemoLagSec | 563 | double | play |
| ZoneSmoothWindowSec | 567 | double | play |
| zoneAxisM | 571 | double | play |
| zoneAxisValid | 572 | bool | play |
| zoneAxisUtc | 573 | DateTime | play |
| DuoLostHintSec | 577 | double | play |
| duoDemoRightBodyId | 582 | int? | login |
| DuoDemoReturnId | 586 | int | regression |
| referenceGroundShift | 591 | double | card, play, regression |
| gestureMenuSlots | 595 | PlayerSlots | input |
| gestureMenuSec | 598 | double | input |
| saySink | 635 | Action<string>? | regression, login |
| GreetHoldSec | 638 | double | login |
| gestures | 642 | GestureController | startup, journal, input, tutorial, regression |
| edgePager | 653 | EdgePager | startup, input, settings, regression |
| _pauseCameraList | 657 | bool | input |
| gestureOverlay | 660 | GestureOverlay | startup, input, regression |
| scene | 663 | SceneSettings | startup, views, input, login, scenesetup, regression |
| scenePath | 666 | string | startup, scenesetup, regression |
| ritualFacingRad | 670 | double | login |
| ritualRootPos | 673 | DanceLab.Core.Scene.Vec3? | login |
| RitualRestartSec | 676 | double | login |
| RitualRestartHint | 679 | string | login |
| SceneCheckPoints | 683 | (double U, double V) | startup, scenesetup, regression |
| SceneCheckTolM | 686 | double | scenesetup, regression |
| SceneCheckDoneSec | 690 | double | scenesetup |
| sceneCheckActive | 693 | bool | journal, login, scenesetup, regression |
| sceneCheckIndex | 696 | int | journal, scenesetup, regression |
| sceneCheckErrors | 699 | double | scenesetup, regression |
| sceneCheckClock | 703 | double | scenesetup |
| sceneCheckDoneUntil | 707 | double | login, scenesetup |
| sceneCheckTracker | 711 | GestureTracker | scenesetup |
| sceneCheckAccept | 716 | SceneSetupShowAccept | startup, scenesetup, settings |
| SceneSetupTargets | 723 | (double U, double V) | startup, scenesetup, regression |
| SceneSetupHoldDriftDeg | 732 | double | — |
| SetupPlaceShiftM | 736 | double | scenesetup |
| SetupPlaceHysteresisM | 740 | double | scenesetup |
| SetupPlaceSettleSec | 744 | double | scenesetup |
| SetupMaxRounds | 747 | int | scenesetup, shots, regression |
| AccuracyLowNodDelaySec | 751 | double | scenesetup |
| SceneSetupPauseSec | 754 | double | scenesetup |
| SceneSetupDoneSec | 758 | double | scenesetup |
| sceneSetupActive | 790 | bool | startup, journal, login, input, scenesetup, regression |
| sceneSetupStage | 792 | SceneSetupStage | startup, journal, input, scenesetup, regression |
| sceneSetupDiagonal | 795 | double? | scenesetup |
| sceneSetupAims | 798 | List<ScreenAim> | scenesetup, regression |
| sceneSetupPassAims | 801 | List<ScreenAim> | scenesetup, regression |
| sceneSetupRound | 804 | int | journal, scenesetup, regression |
| sceneSetupPlace | 808 | SceneSetupPlace | journal, scenesetup, shots, regression |
| sceneSetupPoint | 811 | int | journal, scenesetup, regression |
| sceneSetupActing | 814 | ScreenPlane? | scenesetup |
| sceneSetupSolved | 817 | ScreenPlane? | input, scenesetup |
| sceneSetupLastMeanM | 820 | double | scenesetup, regression |
| sceneSetupCenterX | 824 | double | startup, scenesetup |
| sceneSetupCenterZ | 827 | double | startup, scenesetup |
| sceneSetupCenterSamples | 831 | List<(double X, double Z)> | scenesetup |
| sceneSetupZoneSince | 835 | double? | scenesetup |
| sceneSetupPlayerOffsetM | 839 | double | scenesetup |
| sceneSetupZoneAsked | 843 | bool | scenesetup, regression |
| sceneSetupAccuracyLowOpenedAt | 847 | double | scenesetup |
| sceneSetupPauseUntil | 851 | double | scenesetup, shots, regression |
| sceneSetupDoneUntil | 855 | double | scenesetup |
| sceneSetupTracker | 858 | GestureTracker | scenesetup |
| sceneSetupClock | 861 | double | scenesetup |
| sceneSetupAccept | 865 | SceneSetupShowAccept | startup, scenesetup, settings |
| sceneSetupAcceptedUntil | 868 | double | scenesetup |
| GestureSceneMissingText | 871 | string | input, regression |
| gestureSceneSuppressed | 874 | bool | input, regression |
| gesturePlaneFromScene | 879 | bool | input, regression |
| gesturePersonId | 883 | int? | journal, input |
| NoGestureTargets | 887 | IReadOnlyList<GestureTarget> | input |
| gestureDemoPose | 889 | ReconstructedPose? | input, regression, scenesetup |
| gesturesFrozen | 890 | bool | startup, input, shots, scenesetup |
| gestureScreen | 891 | PreGameScreen? | input |
| gestureFitsNote | 892 | string | input |
| tutorialOn | 895 | bool | input, tutorial |
| tutorialStep | 896 | TutorialStep | input, tutorial |
| tutorialT | 897 | double | tutorial |
| tutorialPointSec | 898 | double | tutorial |
| tutorialFrozen | 899 | bool | tutorial, shots |
| tutorialLastTickUtc | 900 | DateTime | tutorial |
| sceneLastTickUtc | 901 | DateTime | scenesetup |
| tutorialSpeaker | 902 | TutorialSpeaker | tutorial |
| tutorialStopTracker | 908 | StopPoseTracker | startup, tutorial |
| tutorialStopWallSec | 910 | double | tutorial |
| tutorialDemoFrame | 914 | CanonicalFrame? | tutorial, regression |
| voice | 917 | VoiceController | startup, input, regression |
| voiceFrozen | 919 | bool | startup, input |
| profiles | 922 | ProfileStoreState | journal, profiles, startup, tutorial, login, media, regression |
| profilesPath | 925 | string | startup, profiles, regression |
| appliedProfileId | 928 | string? | profiles, startup, regression |
| stage | 931 | Stage | startup, journal, play, login, input, tutorial, scenesetup, regression |
| cardSeq | 934 | string | card, views, regression |
| takeSelection | 939 | Dictionary<string, string> | card |
| shell | 944 | Grid | startup, regression, input, shots, scenesetup, capture |
| playAreaHost | 948 | Grid | startup, views, regression |
| playArea | 952 | Grid | startup, views |
| playRoot | 955 | DockPanel | startup, login, input, regression |
| catalog | 958 | List<RecordEntry> | card, solver, startup, views, media, regression |
| gameCatalog | 959 | List<RecordEntry>? | card |
| uiMode | 962 | UiMode | startup, journal, profiles, card, views, media, play, login, input, tutorial, settings, shots, regression |
| normalMaxWidth | 968 | double | startup, views |
| normalMaxHeight | 969 | double | startup, views |
| uiButton | 972 | Button | startup |
| controls | 975 | StackPanel | startup, regression |
| bars | 978 | StackPanel | startup, input, regression |
| views | 979 | Grid | startup, views, input, login, play, regression |
| sceneView | 980 | Grid | startup, views |
| PoseLineFontSize | 983 | double | play |
| hud | 984 | TextBlock | startup, play |
| hudPlate | 995 | Border | startup, play, input, regression |
| timer | 1005 | DispatcherTimer | startup, capture, shots |
| fallbackClock | 1006 | StopwatchLike | card, play, regression |
| track | 1008 | CanonicalTrack? | card, startup, play, scene3d, login, profiles, shots, regression |
| follower | 1013 | FrameFollower | card, play, input, shots |
| camTracks | 1016 | Dictionary<string, CamTrack> | card, shots |
| trialParams | 1019 | TrialParams | card, solver, play |
| soloBody | 1076 | UserBody | solver, profiles, input, other, play, scene3d |
| history | 1086 | IReadOnlyList<TrialAttempt> | media, profiles, solver, regression |
| historyOwner | 1090 | string | profiles, media, regression |
| demoHistory | 1095 | bool | profiles, solver, startup, media, regression |
| advisor | 1100 | AdvisorClient? | startup, solver, login, capture, regression |
| danceRefs | 1104 | List<DanceRef>? | solver, regression |
| danceRefsSource | 1106 | List<RecordEntry>? | solver |
| recommendations | 1110 | IReadOnlyList<Recommendation> | solver |
| recommendGen | 1112 | int | solver |
| advisorAskGen | 1116 | int | solver |
| advisorEverOpened | 1119 | bool | solver, regression |
| advisorFallback | 1122 | string | solver |
| advisorLast | 1125 | AdvisorAskOutcome? | solver, regression |
| session | 1142 | PlayerSession? | journal, play, scene3d, login, input, tutorial, scenesetup, capture, regression |
| mode | 1149 | AppMode | startup, views, input, capture |
| busy | 1150 | bool | capture |
| wantRunning | 1151 | bool | startup, capture |
| TrialDeadFps | 1155 | double | capture |
| TrialDeadSeconds | 1156 | double | capture |
| TrialStartupGraceSec | 1157 | double | capture |
| TrialRestartLimit | 1158 | int | capture |
| trialDeadSince | 1159 | DateTime? | capture |
| trialRestarts | 1160 | int | capture |
| trialRestarting | 1161 | bool | capture |
| trialRestartLimitHit | 1162 | bool | capture |
| paused | 1163 | bool | startup, journal, card, play, views, input, media, shots, regression |
| mediaOk | 1164 | bool | startup, card, play, views, media, shots, regression |
| videoOk | 1165 | bool | startup, card, views, play, shots, regression |
| tick | 1166 | int | startup, scene3d, regression |
| lastUserSeen | 1171 | DateTime? | play |
| livePose01 | 1172 | double | play, scene3d |
| livePoseValid | 1173 | bool | play, scene3d |
| ghostLen | 1174 | GhostLengths | card, scene3d, play |
| CalibrationSeconds | 1177 | double | scene3d, play |
| FloorSampleCap | 1181 | int | scene3d |
| FloorMinSamples | 1182 | int | scene3d |
| FloorRecalcTicks | 1183 | int | startup |
| KinectFloorAlpha | 1184 | double | scene3d |
| AnkleNames | 1185 | string | scene3d |
| floorAnkleHeights | 1190 | List<double> | scene3d |
| ankleFloorYm | 1191 | double | scene3d |
| ankleReady | 1192 | bool | scene3d |
| floorYm | 1193 | double | play, scene3d, tutorial, login |
| floorSource | 1194 | FloorSource | scene3d |
| lastFloorSampleUs | 1195 | long | scene3d |
| floorYSync | 1196 | object | scene3d, capture |
| rawFloorY | 1197 | double? | scene3d, capture |
| currentVideoFile | 1215 | string? | startup, card, views, regression |
| currentMusicFile | 1216 | string? | card, play, media, regression |
| musicEnded | 1219 | bool | startup, card, views, play, media, regression |
| musicEndSeconds | 1220 | double | startup, play |
| musicTailClock | 1221 | StopwatchLike | startup, play, media, card |
| mediaEndedCount | 1222 | int | startup, regression |
| mediaGeneration | 1223 | int | play, card, media |
| pendingRestore | 1224 | TimeSpan? | startup, views |
| pendingResume | 1225 | bool | startup, views |
| speedFactor | 1226 | double | startup, card, profiles, play, input, media, regression |
| countdownRemaining | 1227 | int | play, input, media, shots, regression |
| finalShown | 1228 | bool | journal, startup, input, play, regression |
| switchingCamera | 1229 | bool | startup, views, play |
| lastVideoSeconds | 1230 | double | card, play |
| stopPoseTrackers | 1234 | StopPoseTracker | startup, play, regression |
| stopPoseIntervals | 1235 | IReadOnlyList<(double FromSec, double ToSec)> | play, regression |
| stopPoseDemoFrame | 1236 | CanonicalFrame? | startup, play, regression |
| pauseMenuOpen | 1237 | bool | input, play, regression |
| stopPoseRollback | 1238 | bool | play, card, media, regression |
| stopPoseStartClock | 1239 | double | play, regression |
| resumeCountdown | 1240 | bool | play, card, media, regression |
| stopPoseWallSec | 1241 | double | play |
| stopPoseLastTickUtc | 1242 | DateTime | play |
| startGate | 1247 | bool | startup, play, regression |
| startGateReadySince | 1248 | DateTime? | play |
| startGateDemoFrame | 1249 | CanonicalFrame? | play, shots, regression |
| startGateSessionDemo | 1250 | bool | play, shots, regression |
| previewMode | 1252 | bool | play, startup, media, shots, regression |
| previewOfferShownSeq | 1253 | string? | card, media, regression |
| journal | 1295 | SessionJournal? | startup, journal, profiles, regression, login, input, tutorial, scenesetup, play, settings, capture |
| inputOptions | 1300 | InputOptions | startup, input |
| userInput | 1301 | UserInput | startup |
| machine | 1302 | FlowMachine | startup |
| actions | 1303 | FlowActions | startup, input |
| coordinator | 1304 | FlowCoordinator | startup |
| gestureInput | 1305 | GestureInput | startup, input |
| sessionRecorder | 1306 | LiveRecorder? | journal, capture |
| sessionSkeletonFrames | 1307 | int | journal, capture |
| lastSensorFrameUtc | 1308 | DateTime? | journal, capture |
| lastGapNoteUtc | 1309 | DateTime | journal |
| clickHandlerRegistered | 1313 | bool | startup |
| SceneSetupHintDiagonal | 8209 | string | scenesetup, regression |
| SceneSetupHintReady | 8211 | string | scenesetup, regression |
| SceneSetupHintPoints | 8214 | string | scenesetup |
| SceneSetupHintRetry | 8216 | string | scenesetup |
| SceneSetupPlaceTitleLeft | 8220 | string | scenesetup, regression |
| SceneSetupPlaceTitleRight | 8222 | string | scenesetup, regression |
| SceneSetupPlaceTitleCenter | 8224 | string | scenesetup, regression |
| SceneSetupPlaceStay | 8226 | string | scenesetup |
| SceneSetupZoneReturnLeft | 8228 | string | scenesetup, regression |
| SceneSetupZoneReturnRight | 8230 | string | scenesetup |
| SceneSetupZoneReturnCenter | 8232 | string | scenesetup |
| StartGateLimbs | 9410 | (string Name, int  Bones) | play |
| StartGateNoPersonHint | 9507 | string | play |
| replayClockSync | 11145 | object | capture |
| replayFirstUs | 11146 | double | capture |
| replayLastUs | 11147 | double | capture |
| lastReplayDebugTicks | 11148 | long | capture |
| captureGestures | 11185 | GestureTracker | capture |
| captureSync | 11186 | object | capture, regression |
| captureEvents | 11187 | List<string> | capture, regression |
| captureCursorBuffer | 11188 | List<CaptureCursorSample> | capture, regression |
| captureCursorFrames | 11189 | List<CursorFrameSample> | capture, regression |
| captureNodSecs | 11190 | List<double> | capture, regression |
| captureShakeSecs | 11191 | List<double> | capture, regression |
| captureCursorLastSec | 11192 | double | capture |
| captureLastFrameTicks | 11193 | long | capture, regression |
| capturePlane | 11194 | ScreenPlane? | capture |
| captureWidth | 11195 | double | capture |
| captureHeight | 11196 | double | capture |

## 4. Область → прямые вызовы имя( ) методов других областей (топ-15 на область)

| область | вызванное имя | область цели | обращений |
|---|---|---|---|
| regression | ClockSeconds | play | 53 |
| regression | CollectGestureTargets | input | 29 |
| regression | GesturePointAt | input | 25 |
| regression | StepSceneSetup | scenesetup | 22 |
| regression | OnVoiceCommand | input | 14 |
| regression | BackToLibrary | play | 14 |
| regression | OpenRecord | card | 14 |
| regression | ShowLogin | login | 13 |
| regression | OnGestureShake | input | 12 |
| regression | StepRitual | login | 11 |
| regression | ApplyTuning | settings | 10 |
| regression | CollectPauseGestureTargets | input | 10 |
| regression | GestureBodyIdForDuo | input | 9 |
| regression | SetStatus | other | 8 |
| regression | RepoRoot | other | 7 |
| startup | OpenRecord | card | 14 |
| startup | RepoRoot | other | 13 |
| startup | ShowLogin | login | 9 |
| startup | SetStatus | other | 8 |
| startup | SetUiMode | input | 6 |
| startup | StartAttempt | play | 5 |
| startup | ClockSeconds | play | 5 |
| startup | RestartFromZero | play | 4 |
| startup | BackToLibrary | play | 4 |
| startup | ShowPreGame | login | 4 |
| startup | StartDuoDemo | login | 4 |
| startup | StartSceneSetup | scenesetup | 4 |
| startup | GoSceneSetupNext | scenesetup | 4 |
| startup | GoSceneSetupReady | scenesetup | 4 |
| startup | PlayOrResume | play | 3 |
| play | ResetUserDisplay | scene3d | 5 |
| play | CameraNumber | views | 4 |
| play | AppendAttemptsForAll | profiles | 3 |
| play | CoverageOk | solver | 3 |
| play | CardViewCameras | views | 2 |
| play | AttemptBodySpots | login | 2 |
| play | EndPreview | media | 2 |
| play | Pos | regression | 2 |
| play | ShowPreGame | login | 1 |
| play | NearestUserId | input | 1 |
| play | ProfileLegM | profiles | 1 |
| play | PoseScore01 | solver | 1 |
| play | CollectCalibration | scene3d | 1 |
| play | CollectFloorSample | scene3d | 1 |
| play | FloorHudLine | scene3d | 1 |
| login | AbandonSceneSetup | scenesetup | 1 |
| login | AdvisorOnSectionShown | solver | 1 |
| login | NearestUserId | input | 1 |
| login | FinishRemeasure | profiles | 1 |
| login | SaveProfiles | profiles | 1 |
| login | OpenProfiles | profiles | 1 |
| login | ApplyProfiles | profiles | 1 |
| login | OpenSceneCheckAfterLogin | scenesetup | 1 |
| login | SaveScene | scenesetup | 1 |
| scenesetup | SayDebug | regression | 7 |
| scenesetup | NearestPoseForGestures | input | 3 |
| scenesetup | GestureScreenPlane | input | 1 |
| input | SetStatus | other | 3 |
| input | NextTutorialStep | tutorial | 2 |
| input | ClosePauseCameraScreens | play | 2 |
| input | ResumeFromPause | play | 2 |
| input | StepSpeedVoice | card | 2 |
| input | SetViewsCount | views | 2 |
| input | RefreshPauseCameraScreens | play | 2 |
| input | CollectBodySpots | login | 1 |
| input | SceneSetupAccuracyLowNodAllowed | scenesetup | 1 |
| input | OpenRecord | card | 1 |
| input | OpenProfiles | profiles | 1 |
| input | StartFromCard | card | 1 |
| input | VoiceViewAngle | views | 1 |
| input | RestartFromZero | play | 1 |
| input | StartAttempt | play | 1 |
| shots | UpdatePlayButton | play | 8 |
| shots | SetPauseMenu | play | 4 |
| shots | FindButtonByText | regression | 2 |
| shots | GestureAimAt | input | 2 |
| shots | DriveGestures | regression | 2 |
| shots | GesturePointAt | input | 2 |
| shots | RepoRoot | other | 2 |
| shots | RepoPath | regression | 2 |
| shots | SetStatus | other | 1 |
| shots | DriveSceneSetupPlaceWait | scenesetup | 1 |
| shots | DriveSceneSetupPass | scenesetup | 1 |
| shots | SceneSetupDemoShiftM | scenesetup | 1 |
| shots | StepSceneSetup | scenesetup | 1 |
| shots | OpenPauseCameraScreens | play | 1 |
| shots | SetViewCount | views | 1 |
| views | ClosePauseCameraScreens | play | 4 |
| views | SetStatus | other | 2 |
| views | SaveAppearance | settings | 2 |
| views | RestartDiag | play | 1 |
| views | FindVideo | media | 1 |
| capture | SetStatus | other | 13 |
| capture | StopSessionRecorder | journal | 2 |
| capture | ResetBodyCalibration | scene3d | 1 |
| capture | RepoRoot | other | 1 |
| capture | GestureScreenPlane | input | 1 |
| capture | NearestPoseForGestures | input | 1 |
| capture | AppendAttemptsForAll | profiles | 1 |
| capture | ClockSeconds | play | 1 |
| capture | RemoveSpeedSound | media | 1 |
| media | RepoRoot | other | 4 |
| media | ClockSeconds | play | 3 |
| media | RestartDiag | play | 3 |
| media | DuoAttemptOn | play | 2 |
| media | HistoryPath | profiles | 2 |
| media | SetStatus | other | 2 |
| media | ShowPreGame | login | 2 |
| media | HideFinalOverlay | play | 1 |
| media | SetPauseMenu | play | 1 |
| media | ResetStopPoseTrackers | play | 1 |
| media | RestartFromZero | play | 1 |
| media | UpdatePlayButton | play | 1 |
| media | CatalogHistoryFields | profiles | 1 |
| media | SayDebug | regression | 1 |
| card | SetStatus | other | 3 |
| card | UpdatePlayButton | play | 2 |
| card | RepoRoot | other | 2 |
| card | RecomputeStopPoseIntervals | play | 2 |
| card | PopulateAngles | views | 2 |
| card | ApplySpeedSound | media | 2 |
| card | EnsureHistory | profiles | 1 |
| card | UpdateCardViewCamera | views | 1 |
| card | PreviewOfferWanted | media | 1 |
| card | ShowPreGame | login | 1 |
| card | StartAttempt | play | 1 |
| card | RemoveSpeedSound | media | 1 |
| card | SetPauseMenu | play | 1 |
| card | ResetStopPoseTrackers | play | 1 |
| card | HideFinalOverlay | play | 1 |
| profiles | UpdateDuoLoginPanel | login | 2 |
| profiles | RefreshRecommendations | solver | 2 |
| profiles | SayDebug | regression | 2 |
| profiles | ResetBodyCalibration | scene3d | 1 |
| profiles | TutorialDue | tutorial | 1 |
| profiles | OpenTutorial | tutorial | 1 |
| profiles | SetStatus | other | 1 |
| profiles | DuoAttemptOn | play | 1 |
| profiles | TitleEntry | card | 1 |
| profiles | TrackDurationSec | card | 1 |
| scene3d | NearestUserId | input | 1 |
| solver | SayDebug | regression | 4 |
| tutorial | NearestPoseForGestures | input | 1 |
| tutorial | SaveProfiles | profiles | 1 |
| tutorial | OpenSceneCheckAfterLogin | scenesetup | 1 |
| journal | DuoLoginEngaged | login | 2 |
| journal | SceneSetupPlaceName | scenesetup | 1 |
| journal | NearestUserId | input | 1 |
| journal | RepoRoot | other | 1 |
| journal | DuoAttemptOn | play | 1 |
| settings | SetStatus | other | 2 |

## 5. Не подтвердил / пропущено

Верификация скрипта (сверка границ чтением строк файла):
- AnswerHead 5880–5896 — сигнатура на 5880, закрывающая скобка на 5896: подтверждено.
- OnGestureShake 5900–5903: подтверждено. В текущей версии это обёртка 4 строк (тело: gestureInput.Shake()), а не 75 строк, как в карте arch-facts.md — файл изменился с момента той карты.
- TogglePlay 9635–9719 (85 строк): подтверждено.
- RestartFromZero 10569–10735 (167 строк): подтверждено.
- RunPreGameRegression 14750–18218 (3469 строк): подтверждено.

Ограничения и допущения:
- Файл менялся по ходу работы: при старте сессии wc давал 20440 строк, на момент инвентаризации — 20484/20485. Все номера строк в отчёте соответствуют снапшоту, снятому перед инвентаризацией: C:/Users/ilril/AppData/Local/Temp/pg_inventory_main/MainWindow.snapshot.cs (копия, не репозиторий). Карта arch-facts.md (раздел A) снята с ещё более ранней версии (20617 строк) — её номера строк не совпадают с текущими.
- Метка «проверка» механическая: имя содержит Regress/Shot/WaitFor/Drive/Expect либо член лежит внутри тела Run*Regression/CaptureRegression. Например, DriveSceneSetupPass/DriveSceneSetupPlaceWait помечены проверками, но лежат в области scenesetup (по блоку карты), а DriveDuoHead отнесён в regression по имени.
- Вложенный класс CursorMetrics отдельно НЕ выделялся (вложенные типы внутри вложенных типов не сканируются) — он внутри члена CaptureRegression 11314–11464.
- Область члена присвоена автоматически по имени/док-комментарию/блоку карты arch-facts.md; «?» и кандидат через «/» означают сомнение. Кандидат в сводке не учитывается (берётся метка до «?»). Спорные: свойства-делегаты к soloBody (cal*, scorer, lastScore, coverage*) отнесены в solver?/play — они про состояние оценки/калибровки игрока; тур снимков (--tour) отнесён в shots?/regression.
- Обращения (refs) — подсчёт вхождений \bимя\b по всему файлу вне собственного определения; совпадения по чужим одноимённым идентификаторам не отфильтрованы. Для перегрузок (AppendAttempt, CollectGestureTargets, два конструктора MainWindow) счётчик общий на имя.
- Поля: области обращающихся методов — по тем же вхождениям \bимя\b вне объявлений полей; вхождения после точки (obj.Name) исключены; инициализаторы полей и сами поля не учитывались. Возможен шум от совпадений с именами WPF-свойств в объектных инициализаторах.
- Раздел 4: только прямые вызовы имя( ) без «new», без ключевых слов; цель — только член MainWindow; вызовы в пределах своей области не показаны. Вызовы через делегаты/события и вызовы методов других классов не видны.
- Не покрыто: PreGameChrome.cs (8350 строк) — вне задания; T111f5a/b/c режут только MainWindow.cs.
