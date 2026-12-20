# T111f5a1 — разбиение файла окна по областям, проверки и снимки отдельно

## Ход работы

- 00:13 — старт: отчёт создан. Прочитан бриф, спека `specs/player/trial-architecture.md` (принципы 6 и 11, шаблон выноса фичи п.8, задача T111f5a1), карта `arch-facts.md` раздел A (20617 строк — номера сместились, сверяю своим скриптом; в копии `arch-facts-areas.md` нет — раскладываю по именам и док-комментариям).
- 00:20 — написан парсер `pg_split_t111f5a1/parse.js` (Node, вне репозитория): лексер кода (комментарии/строки/символы вырезаются), скобочный разбор, 762 члена верхнего класса. Исправлены три ошибки разбора: относительная глубина закрытия класса, начало члена по первому код-символу (не по первой скобке), распознавание методов с кортежными типами `(double X, …)`.
- 00:26 — таблица членов: 338 методов, 30 свойств, 382 поля, 2 конструктора, 10 вложенных типов. Все свойства — состояние и зацепки тестов (пересылки к soloBody, internal-гейты, TourExitCode, LoginDemoPeople) — остаются в главном файле вместе с полями.
- 00:30 — написана раскладка `mapping.js` + `analyze.js`: анализ мест вызова всех 338 методов. Помощники, которых зовёт только рабочий код (SayDebug, Pos/Dur, GestureScreenPlane, RootHeight…), не идут в `Regression/Drivers.cs`. Снимочные помощники — в `Shots/GameShots.cs`, решатель и оценка — в `MainWindow.Solver.cs`.
- 00:33 — csproj SDK-стиль: новые файлы подхватываются без правки csproj. Скрипт разбиения `split.js` готов: перенос диапазонами строк с док-комментариями, проглатывание пустых строк за членом, класс объявляется `partial` в главном файле и в каждой части.

## Итог

### Таблица членов верхнего уровня класса MainWindow (скрипт pg_split_t111f5a1/parse.js)

Всего строк в файле: 20484; членов: 762 (методов 338, свойств 30, полей 382, конструкторов 2, вложенных типов 10, событий 0).

| Строки (от–до) | Строк | Вид | Имя |
|---|---|---|---|
| 45–46 | 2 | prop | TourExitCode (с коммент.) |
| 48–57 | 10 | field | TourTsvColumns (с коммент.) |
| 64–68 | 5 | method | Frozen |
| 70–70 | 1 | field | Panel |
| 71–71 | 1 | field | Text |
| 72–72 | 1 | field | RingIdle |
| 74–75 | 2 | field | RingActive (с коммент.) |
| 77–78 | 2 | field | RingActiveText (с коммент.) |
| 80–80 | 1 | field | opts |
| 81–81 | 1 | field | trackerBox |
| 82–82 | 1 | field | sensorButton |
| 83–83 | 1 | field | recordButton |
| 85–86 | 2 | field | modeLabel (с коммент.) |
| 87–87 | 1 | field | modeBox |
| 89–90 | 2 | field | sceneFront (с коммент.) |
| 91–91 | 1 | field | sceneTop |
| 92–103 | 12 | field | sceneStats |
| 104–112 | 9 | field | sceneNoSensor |
| 114–115 | 2 | field | playButton (с коммент.) |
| 116–116 | 1 | field | restartButton |
| 117–117 | 1 | field | attemptButton |
| 118–118 | 1 | field | countdownLabel |
| 119–120 | 2 | field | countdownBox (с коммент.) |
| 122–125 | 4 | field | CameraYawStepDeg (с коммент.) |
| 127–129 | 3 | field | RingArrowToolTip (с коммент.) |
| 131–137 | 7 | field | CameraYawSign (с коммент.) |
| 138–138 | 1 | field | angleRing |
| 139–139 | 1 | field | ringButtons |
| 141–143 | 3 | prop | RingArrowElement (с коммент.) |
| 144–144 | 1 | field | ringArrow |
| 145–145 | 1 | field | currentCamera |
| 147–150 | 4 | field | viewCamera (с коммент.) |
| 151–151 | 1 | field | speedLabel |
| 152–152 | 1 | field | speedSlider |
| 153–153 | 1 | field | speedValue |
| 155–158 | 4 | field | soundValue (с коммент.) |
| 160–162 | 3 | field | zoomLabel (с коммент.) |
| 163–163 | 1 | field | zoomSlider |
| 164–164 | 1 | field | zoomValue |
| 165–176 | 12 | field | countdownText |
| 177–177 | 1 | field | countdownTimer |
| 179–186 | 8 | field | FinalCardBrush (с коммент.) |
| 187–197 | 11 | field | finalCard |
| 198–198 | 1 | field | finalTitle |
| 199–206 | 8 | field | finalTotal |
| 207–213 | 7 | field | finalStats |
| 214–214 | 1 | field | finalRetryButton |
| 215–215 | 1 | field | finalCloseButton |
| 217–220 | 4 | field | finalSoloStack (с коммент.) |
| 221–221 | 1 | field | finalDuoGrid |
| 222–226 | 5 | field | finalDuoNames |
| 227–231 | 5 | field | finalDuoTitles |
| 232–236 | 5 | field | finalDuoBigs |
| 237–241 | 5 | field | finalDuoStats |
| 242–242 | 1 | field | finalDuoDuration |
| 244–244 | 1 | field | finalDurationSec |
| 246–249 | 4 | prop | coverageSum (с коммент.) |
| 250–250 | 1 | prop | coverageCount |
| 252–252 | 1 | field | recorder |
| 253–253 | 1 | field | status |
| 254–254 | 1 | field | videoZoom |
| 255–255 | 1 | field | videoPan |
| 256–256 | 1 | field | media |
| 258–265 | 8 | field | speedMedia (с коммент.) |
| 266–266 | 1 | field | speedSoundFile |
| 267–267 | 1 | field | speedSoundStep |
| 268–268 | 1 | field | speedSoundOpened |
| 269–269 | 1 | field | speedSoundFailedFile |
| 270–270 | 1 | field | speedSoundFailedStep |
| 271–271 | 1 | field | speedSoundFailMessage |
| 272–272 | 1 | field | speedSoundAppliedUtc |
| 273–273 | 1 | field | speedSoundPendingSource |
| 274–274 | 1 | field | speedMediaOpenedCount |
| 275–275 | 1 | field | speedMediaFailedCount |
| 276–276 | 1 | field | speedSoundRetries |
| 277–277 | 1 | field | SpeedSoundOpenTimeoutSec |
| 278–278 | 1 | field | SpeedSoundOpenRetries |
| 279–279 | 1 | field | restartDiagClock |
| 280–280 | 1 | field | restartDiagLines |
| 281–281 | 1 | field | restartDiagRun |
| 282–282 | 1 | field | restartClockGuardUtc |
| 283–283 | 1 | field | restartClockStartUtc |
| 284–284 | 1 | field | restartClockFixes |
| 286–287 | 2 | field | videoPanel (с коммент.) |
| 288–288 | 1 | field | ghost |
| 290–291 | 2 | field | ghostPanel (с коммент.) |
| 293–297 | 5 | field | viewCount (с коммент.) |
| 299–301 | 3 | field | appearancePath (с коммент.) |
| 303–306 | 4 | field | tuning (с коммент.) |
| 308–310 | 3 | field | tuningPath (с коммент.) |
| 312–314 | 3 | field | stopPoseParams (с коммент.) |
| 316–318 | 3 | field | ritualLeader (с коммент.) |
| 319–319 | 1 | field | secondViewCamera |
| 320–320 | 1 | field | media2Ok |
| 321–321 | 1 | field | secondViewCorrections |
| 322–322 | 1 | field | currentVideoFile2 |
| 324–326 | 3 | field | media2 (с коммент.) |
| 328–330 | 3 | field | secondGhost (с коммент.) |
| 332–338 | 7 | field | secondViewBorder (с коммент.) |
| 340–352 | 13 | field | secondViewLabel (с коммент.) |
| 354–363 | 10 | field | secondViewPanel (с коммент.) |
| 365–366 | 2 | field | game (с коммент.) |
| 368–369 | 2 | field | preGame (с коммент.) |
| 370–370 | 1 | field | ritual |
| 371–371 | 1 | field | ritualT |
| 372–372 | 1 | field | leaderT |
| 373–373 | 1 | field | ritualMatch |
| 374–374 | 1 | field | ritualMeasures |
| 375–375 | 1 | field | lastRitualState |
| 376–376 | 1 | field | ritualFinished |
| 377–377 | 1 | field | ritualDemo |
| 378–378 | 1 | field | ritualFrozen |
| 379–379 | 1 | field | remeasureProfileId |
| 380–380 | 1 | field | ritualLastTickUtc |
| 381–381 | 1 | field | leaderAbsentSec |
| 382–382 | 1 | field | ritualDoneT |
| 383–383 | 1 | field | ritualDemoStand |
| 385–391 | 7 | prop | RitualDemoLimitSec (с коммент.) |
| 393–395 | 3 | field | RitualTimeoutLimitSec (с коммент.) |
| 399–401 | 3 | field | duo (с коммент.) |
| 403–404 | 2 | field | playersCount (с коммент.) |
| 406–407 | 2 | field | duoPlayers (с коммент.) |
| 409–423 | 15 | method | PlayerBySide (с коммент.) |
| 425–426 | 2 | field | DuoDemoLeftId (с коммент.) |
| 428–428 | 1 | field | DuoDemoRightId |
| 430–431 | 2 | field | duoLoginDemo (с коммент.) |
| 433–436 | 4 | field | duoConfirmDeclined (с коммент.) |
| 438–439 | 2 | field | loginSlots (с коммент.) |
| 441–443 | 3 | field | attemptSlots (с коммент.) |
| 445–447 | 3 | field | duoRitual (с коммент.) |
| 449–453 | 5 | field | duoRitualState |
| 455–459 | 5 | field | duoRitualMatch |
| 461–461 | 1 | field | duoRitualMeasures |
| 463–463 | 1 | field | duoRitualFinished |
| 465–468 | 4 | field | duoSlotProfiles (с коммент.) |
| 470–471 | 2 | field | duoSlotChoosing (с коммент.) |
| 473–474 | 2 | field | duoSlotCreating (с коммент.) |
| 476–478 | 3 | field | duoHead (с коммент.) |
| 480–483 | 4 | field | duoSoloAsked (с коммент.) |
| 485–495 | 11 | nested | DuoDemoMatchKind (с коммент.) |
| 497–497 | 1 | field | duoDemoMatchKind |
| 499–505 | 7 | field | lastDuoViews (с коммент.) |
| 507–507 | 1 | field | lastDuoPoses |
| 509–509 | 1 | field | lastDuoFloor |
| 511–511 | 1 | field | duoLeaderAbsentSec |
| 515–517 | 3 | field | mainArea (с коммент.) |
| 519–522 | 4 | field | duoViews (с коммент.) |
| 524–526 | 3 | field | duoCenter (с коммент.) |
| 528–531 | 4 | field | duoLeftZone (с коммент.) |
| 532–532 | 1 | field | duoRightZone |
| 533–533 | 1 | field | zoneGhostLeft |
| 534–534 | 1 | field | zoneGhostRight |
| 536–539 | 4 | prop | GameGhost (с коммент.) |
| 541–541 | 1 | prop | SecondGameGhost |
| 543–543 | 1 | prop | DuoZoneGhostLeft |
| 545–545 | 1 | prop | DuoZoneGhostRight |
| 547–549 | 3 | field | duoDividerLayer (с коммент.) |
| 550–554 | 5 | field | duoLeftDivider |
| 555–559 | 5 | field | duoRightDivider |
| 561–563 | 3 | field | DuoDemoLagSec (с коммент.) |
| 565–567 | 3 | field | ZoneSmoothWindowSec (с коммент.) |
| 569–571 | 3 | field | zoneAxisM (с коммент.) |
| 572–572 | 1 | field | zoneAxisValid |
| 573–573 | 1 | field | zoneAxisUtc |
| 575–577 | 3 | field | DuoLostHintSec (с коммент.) |
| 579–582 | 4 | field | duoDemoRightBodyId (с коммент.) |
| 584–586 | 3 | field | DuoDemoReturnId (с коммент.) |
| 588–591 | 4 | field | referenceGroundShift (с коммент.) |
| 593–595 | 3 | field | gestureMenuSlots (с коммент.) |
| 597–598 | 2 | field | gestureMenuSec (с коммент.) |
| 600–628 | 29 | nested | PlayerRun (с коммент.) |
| 630–635 | 6 | field | saySink (с коммент.) |
| 637–638 | 2 | field | GreetHoldSec (с коммент.) |
| 640–642 | 3 | field | gestures (с коммент.) |
| 650–653 | 4 | field | edgePager (с коммент.) |
| 655–657 | 3 | field | _pauseCameraList (с коммент.) |
| 659–660 | 2 | field | gestureOverlay (с коммент.) |
| 662–663 | 2 | field | scene (с коммент.) |
| 665–666 | 2 | field | scenePath (с коммент.) |
| 668–670 | 3 | field | ritualFacingRad (с коммент.) |
| 672–673 | 2 | field | ritualRootPos (с коммент.) |
| 675–676 | 2 | field | RitualRestartSec (с коммент.) |
| 678–679 | 2 | field | RitualRestartHint (с коммент.) |
| 681–683 | 3 | field | SceneCheckPoints (с коммент.) |
| 685–686 | 2 | field | SceneCheckTolM (с коммент.) |
| 688–690 | 3 | field | SceneCheckDoneSec (с коммент.) |
| 692–693 | 2 | field | sceneCheckActive (с коммент.) |
| 695–696 | 2 | field | sceneCheckIndex (с коммент.) |
| 698–699 | 2 | field | sceneCheckErrors (с коммент.) |
| 701–703 | 3 | field | sceneCheckClock (с коммент.) |
| 705–707 | 3 | field | sceneCheckDoneUntil (с коммент.) |
| 709–711 | 3 | field | sceneCheckTracker (с коммент.) |
| 713–716 | 4 | field | sceneCheckAccept (с коммент.) |
| 721–726 | 6 | field | SceneSetupTargets (с коммент.) |
| 728–732 | 5 | field | SceneSetupHoldDriftDeg (с коммент.) |
| 734–736 | 3 | field | SetupPlaceShiftM (с коммент.) |
| 738–740 | 3 | field | SetupPlaceHysteresisM (с коммент.) |
| 742–744 | 3 | field | SetupPlaceSettleSec (с коммент.) |
| 746–747 | 2 | field | SetupMaxRounds (с коммент.) |
| 749–751 | 3 | field | AccuracyLowNodDelaySec (с коммент.) |
| 753–754 | 2 | field | SceneSetupPauseSec (с коммент.) |
| 756–758 | 3 | field | SceneSetupDoneSec (с коммент.) |
| 760–776 | 17 | nested | SceneSetupStage (с коммент.) |
| 778–787 | 10 | nested | SceneSetupPlace (с коммент.) |
| 789–790 | 2 | field | sceneSetupActive (с коммент.) |
| 792–792 | 1 | field | sceneSetupStage |
| 794–795 | 2 | field | sceneSetupDiagonal (с коммент.) |
| 797–798 | 2 | field | sceneSetupAims (с коммент.) |
| 800–801 | 2 | field | sceneSetupPassAims (с коммент.) |
| 803–804 | 2 | field | sceneSetupRound (с коммент.) |
| 806–808 | 3 | field | sceneSetupPlace (с коммент.) |
| 810–811 | 2 | field | sceneSetupPoint (с коммент.) |
| 813–814 | 2 | field | sceneSetupActing (с коммент.) |
| 816–817 | 2 | field | sceneSetupSolved (с коммент.) |
| 819–820 | 2 | field | sceneSetupLastMeanM (с коммент.) |
| 822–824 | 3 | field | sceneSetupCenterX (с коммент.) |
| 826–827 | 2 | field | sceneSetupCenterZ (с коммент.) |
| 829–831 | 3 | field | sceneSetupCenterSamples (с коммент.) |
| 833–835 | 3 | field | sceneSetupZoneSince (с коммент.) |
| 837–839 | 3 | field | sceneSetupPlayerOffsetM (с коммент.) |
| 841–843 | 3 | field | sceneSetupZoneAsked (с коммент.) |
| 845–847 | 3 | field | sceneSetupAccuracyLowOpenedAt (с коммент.) |
| 849–851 | 3 | field | sceneSetupPauseUntil (с коммент.) |
| 853–855 | 3 | field | sceneSetupDoneUntil (с коммент.) |
| 857–858 | 2 | field | sceneSetupTracker (с коммент.) |
| 860–861 | 2 | field | sceneSetupClock (с коммент.) |
| 863–865 | 3 | field | sceneSetupAccept (с коммент.) |
| 867–868 | 2 | field | sceneSetupAcceptedUntil (с коммент.) |
| 870–871 | 2 | field | GestureSceneMissingText (с коммент.) |
| 873–874 | 2 | field | gestureSceneSuppressed (с коммент.) |
| 876–879 | 4 | field | gesturePlaneFromScene (с коммент.) |
| 881–883 | 3 | field | gesturePersonId (с коммент.) |
| 885–887 | 3 | field | NoGestureTargets (с коммент.) |
| 889–889 | 1 | field | gestureDemoPose |
| 890–890 | 1 | field | gesturesFrozen |
| 891–891 | 1 | field | gestureScreen |
| 892–892 | 1 | field | gestureFitsNote |
| 894–895 | 2 | field | tutorialOn (с коммент.) |
| 896–896 | 1 | field | tutorialStep |
| 897–897 | 1 | field | tutorialT |
| 898–898 | 1 | field | tutorialPointSec |
| 899–899 | 1 | field | tutorialFrozen |
| 900–900 | 1 | field | tutorialLastTickUtc |
| 901–901 | 1 | field | sceneLastTickUtc |
| 902–902 | 1 | field | tutorialSpeaker |
| 904–908 | 5 | field | tutorialStopTracker (с коммент.) |
| 910–910 | 1 | field | tutorialStopWallSec |
| 912–914 | 3 | field | tutorialDemoFrame (с коммент.) |
| 916–917 | 2 | field | voice (с коммент.) |
| 919–919 | 1 | field | voiceFrozen |
| 921–922 | 2 | field | profiles (с коммент.) |
| 924–925 | 2 | field | profilesPath (с коммент.) |
| 927–928 | 2 | field | appliedProfileId (с коммент.) |
| 930–931 | 2 | field | stage (с коммент.) |
| 933–934 | 2 | field | cardSeq (с коммент.) |
| 936–939 | 4 | field | takeSelection (с коммент.) |
| 941–944 | 4 | field | shell (с коммент.) |
| 946–948 | 3 | field | playAreaHost (с коммент.) |
| 950–952 | 3 | field | playArea (с коммент.) |
| 954–955 | 2 | field | playRoot (с коммент.) |
| 957–958 | 2 | field | catalog (с коммент.) |
| 959–959 | 1 | field | gameCatalog |
| 961–962 | 2 | field | uiMode (с коммент.) |
| 964–968 | 5 | field | normalMaxWidth (с коммент.) |
| 969–969 | 1 | field | normalMaxHeight |
| 971–972 | 2 | field | uiButton (с коммент.) |
| 974–975 | 2 | field | controls (с коммент.) |
| 977–978 | 2 | field | bars (с коммент.) |
| 979–979 | 1 | field | views |
| 980–980 | 1 | field | sceneView |
| 982–983 | 2 | field | PoseLineFontSize (с коммент.) |
| 984–990 | 7 | field | hud |
| 992–1004 | 13 | field | hudPlate (с коммент.) |
| 1005–1005 | 1 | field | timer |
| 1006–1006 | 1 | field | fallbackClock |
| 1008–1008 | 1 | field | track |
| 1010–1013 | 4 | field | follower (с коммент.) |
| 1015–1016 | 2 | field | camTracks (с коммент.) |
| 1017–1019 | 3 | field | trialParams (с коммент.) |
| 1021–1023 | 3 | prop | scorer (с коммент.) |
| 1024–1024 | 1 | prop | lastScore |
| 1026–1073 | 48 | nested | UserBody (с коммент.) |
| 1075–1076 | 2 | field | soloBody (с коммент.) |
| 1078–1081 | 4 | prop | attemptOpen (с коммент.) |
| 1083–1086 | 4 | field | history (с коммент.) |
| 1088–1090 | 3 | field | historyOwner (с коммент.) |
| 1092–1095 | 4 | field | demoHistory (с коммент.) |
| 1097–1100 | 4 | field | advisor (с коммент.) |
| 1102–1104 | 3 | field | danceRefs (с коммент.) |
| 1106–1106 | 1 | field | danceRefsSource |
| 1108–1110 | 3 | field | recommendations (с коммент.) |
| 1112–1112 | 1 | field | recommendGen |
| 1114–1116 | 3 | field | advisorAskGen (с коммент.) |
| 1118–1119 | 2 | field | advisorEverOpened (с коммент.) |
| 1121–1122 | 2 | field | advisorFallback (с коммент.) |
| 1124–1125 | 2 | field | advisorLast (с коммент.) |
| 1127–1140 | 14 | nested | AdvisorAskOutcome (с коммент.) |
| 1142–1142 | 1 | field | session |
| 1144–1147 | 4 | prop | userHeading (с коммент.) |
| 1149–1149 | 1 | field | mode |
| 1150–1150 | 1 | field | busy |
| 1151–1151 | 1 | field | wantRunning |
| 1153–1155 | 3 | field | TrialDeadFps (с коммент.) |
| 1156–1156 | 1 | field | TrialDeadSeconds |
| 1157–1157 | 1 | field | TrialStartupGraceSec |
| 1158–1158 | 1 | field | TrialRestartLimit |
| 1159–1159 | 1 | field | trialDeadSince |
| 1160–1160 | 1 | field | trialRestarts |
| 1161–1161 | 1 | field | trialRestarting |
| 1162–1162 | 1 | field | trialRestartLimitHit |
| 1163–1163 | 1 | field | paused |
| 1164–1164 | 1 | field | mediaOk |
| 1165–1165 | 1 | field | videoOk |
| 1166–1166 | 1 | field | tick |
| 1168–1170 | 3 | prop | lastScoredT (с коммент.) |
| 1171–1171 | 1 | field | lastUserSeen |
| 1172–1172 | 1 | field | livePose01 |
| 1173–1173 | 1 | field | livePoseValid |
| 1174–1174 | 1 | field | ghostLen |
| 1176–1177 | 2 | field | CalibrationSeconds (с коммент.) |
| 1179–1181 | 3 | field | FloorSampleCap (с коммент.) |
| 1182–1182 | 1 | field | FloorMinSamples |
| 1183–1183 | 1 | field | FloorRecalcTicks |
| 1184–1184 | 1 | field | KinectFloorAlpha |
| 1185–1189 | 5 | field | AnkleNames |
| 1190–1190 | 1 | field | floorAnkleHeights |
| 1191–1191 | 1 | field | ankleFloorYm |
| 1192–1192 | 1 | field | ankleReady |
| 1193–1193 | 1 | field | floorYm |
| 1194–1194 | 1 | field | floorSource |
| 1195–1195 | 1 | field | lastFloorSampleUs |
| 1196–1196 | 1 | field | floorYSync |
| 1197–1197 | 1 | field | rawFloorY |
| 1198–1200 | 3 | prop | calArmLU (с коммент.) |
| 1201–1201 | 1 | prop | calArmLL |
| 1202–1202 | 1 | prop | calArmRU |
| 1203–1203 | 1 | prop | calArmRL |
| 1204–1204 | 1 | prop | calLegLU |
| 1205–1205 | 1 | prop | calLegLL |
| 1206–1206 | 1 | prop | calLegRU |
| 1207–1207 | 1 | prop | calLegRL |
| 1208–1208 | 1 | prop | calibStart |
| 1209–1209 | 1 | prop | lastCalibUs |
| 1210–1210 | 1 | prop | calibrated |
| 1211–1211 | 1 | prop | userBones |
| 1212–1212 | 1 | prop | userLegM |
| 1214–1215 | 2 | field | currentVideoFile (с коммент.) |
| 1216–1216 | 1 | field | currentMusicFile |
| 1217–1219 | 3 | field | musicEnded (с коммент.) |
| 1220–1220 | 1 | field | musicEndSeconds |
| 1221–1221 | 1 | field | musicTailClock |
| 1222–1222 | 1 | field | mediaEndedCount |
| 1223–1223 | 1 | field | mediaGeneration |
| 1224–1224 | 1 | field | pendingRestore |
| 1225–1225 | 1 | field | pendingResume |
| 1226–1226 | 1 | field | speedFactor |
| 1227–1227 | 1 | field | countdownRemaining |
| 1228–1228 | 1 | field | finalShown |
| 1229–1229 | 1 | field | switchingCamera |
| 1230–1230 | 1 | field | lastVideoSeconds |
| 1232–1234 | 3 | field | stopPoseTrackers (с коммент.) |
| 1235–1235 | 1 | field | stopPoseIntervals |
| 1236–1236 | 1 | field | stopPoseDemoFrame |
| 1237–1237 | 1 | field | pauseMenuOpen |
| 1238–1238 | 1 | field | stopPoseRollback |
| 1239–1239 | 1 | field | stopPoseStartClock |
| 1240–1240 | 1 | field | resumeCountdown |
| 1241–1241 | 1 | field | stopPoseWallSec |
| 1242–1242 | 1 | field | stopPoseLastTickUtc |
| 1244–1247 | 4 | field | startGate (с коммент.) |
| 1248–1248 | 1 | field | startGateReadySince |
| 1249–1249 | 1 | field | startGateDemoFrame |
| 1250–1250 | 1 | field | startGateSessionDemo |
| 1251–1252 | 2 | field | previewMode (с коммент.) |
| 1253–1253 | 1 | field | previewOfferShownSeq |
| 1255–1260 | 6 | nested | AppMode (с коммент.) |
| 1262–1289 | 28 | nested | StopwatchLike (с коммент.) |
| 1291–1295 | 5 | field | journal (с коммент.) |
| 1297–1300 | 4 | field | inputOptions (с коммент.) |
| 1301–1301 | 1 | field | userInput |
| 1302–1302 | 1 | field | machine |
| 1303–1303 | 1 | field | actions |
| 1304–1304 | 1 | field | coordinator |
| 1305–1305 | 1 | field | gestureInput |
| 1306–1306 | 1 | field | sessionRecorder |
| 1307–1307 | 1 | field | sessionSkeletonFrames |
| 1308–1308 | 1 | field | lastSensorFrameUtc |
| 1309–1309 | 1 | field | lastGapNoteUtc |
| 1310–1313 | 4 | field | clickHandlerRegistered (с коммент.) |
| 1315–1318 | 4 | ctor | MainWindow (с коммент.) |
| 1320–2090 | 771 | ctor | MainWindow |
| 2092–2118 | 27 | method | RegisterJournalWatchers (с коммент.) |
| 2120–2143 | 24 | method | PeopleWatch (с коммент.) |
| 2145–2172 | 28 | method | JournalSensor (с коммент.) |
| 2174–2179 | 6 | method | PreviewSessionDirCount (с коммент.) |
| 2181–2201 | 21 | method | ReadJournalLines (с коммент.) |
| 2203–2212 | 10 | method | AttemptPlayersText (с коммент.) |
| 2214–2232 | 19 | method | StopSessionRecorder (с коммент.) |
| 2234–2243 | 10 | method | ApplyPlayArea (с коммент.) |
| 2245–2268 | 24 | method | ApplyFullScreen (с коммент.) |
| 2270–2325 | 56 | method | CreateDarkButtonStyle (с коммент.) |
| 2327–2417 | 91 | method | CreateDarkComboBoxStyle (с коммент.) |
| 2419–2459 | 41 | method | CreateDarkComboBoxItemStyle (с коммент.) |
| 2461–2469 | 9 | method | SetStatus (с коммент.) |
| 2471–2490 | 20 | method | OpenRecord (с коммент.) |
| 2492–2509 | 18 | method | TakesOf (с коммент.) |
| 2511–2516 | 6 | method | TakeKey (с коммент.) |
| 2518–2529 | 12 | method | ResolveTake (с коммент.) |
| 2531–2555 | 25 | method | StartFromCard (с коммент.) |
| 2557–2584 | 28 | method | PreviewOfferWanted (с коммент.) |
| 2586–2606 | 21 | method | DismissPreviewOffer (с коммент.) |
| 2608–2632 | 25 | method | BackToLibrary (с коммент.) |
| 2634–2642 | 9 | method | OpenProfiles (с коммент.) |
| 2644–2677 | 34 | method | CreateProfile (с коммент.) |
| 2679–2684 | 6 | method | EditProfile |
| 2686–2728 | 43 | method | SelectProfile (с коммент.) |
| 2730–2736 | 7 | method | DeleteProfile |
| 2738–2762 | 25 | method | ApplyProfiles (с коммент.) |
| 2764–2776 | 13 | method | SaveProfiles |
| 2778–2785 | 8 | method | SayDebug (с коммент.) |
| 2787–2790 | 4 | method | HistoryPath (с коммент.) |
| 2792–2812 | 21 | method | EnsureHistory (с коммент.) |
| 2814–2818 | 5 | prop | AdvisorAutoEnabled (с коммент.) |
| 2820–2842 | 23 | method | RefreshRecommendations (с коммент.) |
| 2844–2871 | 28 | method | EnsureDanceRefs (с коммент.) |
| 2873–2880 | 8 | method | DanceRefCardTitle (с коммент.) |
| 2882–2899 | 18 | method | FindDanceRef (с коммент.) |
| 2901–2913 | 13 | method | AdvisorDebug (с коммент.) |
| 2915–2943 | 29 | method | OnPreGameScreenShown (с коммент.) |
| 2945–2956 | 12 | method | AdvisorOnSectionShown (с коммент.) |
| 2958–2995 | 38 | method | AdvisorOpenAndAsk (с коммент.) |
| 2997–3059 | 63 | method | AdvisorAskAsync (с коммент.) |
| 3061–3069 | 9 | method | AdvisorFailNote (с коммент.) |
| 3071–3074 | 4 | method | TrackDurationSec (с коммент.) |
| 3076–3095 | 20 | method | DeleteHistoryFile (с коммент.) |
| 3097–3104 | 8 | method | AppendAttempt (с коммент.) |
| 3106–3115 | 10 | method | AppendAttempt (с коммент.) |
| 3117–3129 | 13 | method | AppendAttemptsForAll (с коммент.) |
| 3131–3165 | 35 | method | CatalogHistoryFields (с коммент.) |
| 3167–3228 | 62 | method | AppendAttemptCore (с коммент.) |
| 3230–3374 | 145 | method | LoadRecord (с коммент.) |
| 3376–3407 | 32 | method | ApplyVideoLayout (с коммент.) |
| 3409–3482 | 74 | method | UpdateSecondView (с коммент.) |
| 3484–3495 | 12 | method | UpdateSecondViewLabel (с коммент.) |
| 3497–3566 | 70 | method | ApplySecondViewSource (с коммент.) |
| 3568–3597 | 30 | method | SetViewCount (с коммент.) |
| 3599–3635 | 37 | method | EnsureMusicOpenedAsync (с коммент.) |
| 3637–4340 | 704 | method | ApplyStartup (с коммент.) |
| 4342–4353 | 12 | method | OnTick |
| 4355–4431 | 77 | method | TickCore |
| 4433–4457 | 25 | method | LoadCamRoot (с коммент.) |
| 4459–4505 | 47 | method | StepVideoFrame (с коммент.) |
| 4507–4508 | 2 | method | UpdateVideoFrame (с коммент.) |
| 4510–4576 | 67 | method | UpdateLive (с коммент.) |
| 4578–4630 | 53 | method | StepUserBody (с коммент.) |
| 4632–4642 | 11 | method | ResetUserDisplay (с коммент.) |
| 4644–4646 | 3 | method | CoverageOk (с коммент.) |
| 4648–4658 | 11 | method | PoseScore01 (с коммент.) |
| 4660–4687 | 28 | method | ResetBodyCalibration (с коммент.) |
| 4689–4764 | 76 | method | CollectCalibration (с коммент.) |
| 4766–4779 | 14 | method | Median (с коммент.) |
| 4781–4828 | 48 | method | UpdateHud |
| 4830–4860 | 31 | method | UpdateGameChrome (с коммент.) |
| 4862–4896 | 35 | method | LegHudLine (с коммент.) |
| 4898–4937 | 40 | method | CollectFloorSample (с коммент.) |
| 4939–4956 | 18 | method | RecalcFloor (с коммент.) |
| 4958–4966 | 9 | method | TrackFloorY (с коммент.) |
| 4968–4988 | 21 | method | UpdateFloor (с коммент.) |
| 4990–5001 | 12 | method | FloorHudLine |
| 5003–5049 | 47 | method | UpdateScene (с коммент.) |
| 5051–5064 | 14 | method | RootHeight (с коммент.) |
| 5066–5081 | 16 | method | OnModeChanged (с коммент.) |
| 5083–5101 | 19 | method | TitleEntry (с коммент.) |
| 5103–5150 | 48 | method | GameTrackTitle (с коммент.) |
| 5152–5182 | 31 | method | OpenPauseCameraScreens (с коммент.) |
| 5184–5192 | 9 | method | RefreshPauseCameraScreens (с коммент.) |
| 5194–5199 | 6 | method | ClosePauseCameraScreens (с коммент.) |
| 5201–5206 | 6 | method | ShowPreGame (с коммент.) |
| 5208–5220 | 13 | method | ApplyStage (с коммент.) |
| 5222–5241 | 20 | method | ShowLogin (с коммент.) |
| 5243–5272 | 30 | method | ResetDuoLogin (с коммент.) |
| 5274–5296 | 23 | method | UpdateRitual (с коммент.) |
| 5298–5315 | 18 | method | DuoLoginEngaged (с коммент.) |
| 5317–5336 | 20 | method | UpdateLoginMode (с коммент.) |
| 5338–5370 | 33 | method | ApplyLoginPeople (с коммент.) |
| 5372–5394 | 23 | method | SwitchLoginMode (с коммент.) |
| 5396–5515 | 120 | method | UpdateGestures (с коммент.) |
| 5517–5540 | 24 | method | ScreenFits (с коммент.) |
| 5542–5595 | 54 | method | UpdateEdgePager (с коммент.) |
| 5597–5643 | 47 | method | UpdatePauseEdgePager (с коммент.) |
| 5645–5692 | 48 | method | BuildScreenZones (с коммент.) |
| 5694–5723 | 30 | method | CollectPauseGestureTargets (с коммент.) |
| 5725–5801 | 77 | method | NearestPoseForGestures (с коммент.) |
| 5803–5820 | 18 | method | GestureBodyIdForDuo (с коммент.) |
| 5822–5836 | 15 | method | GestureDuoSlotViews (с коммент.) |
| 5838–5844 | 7 | method | CollectGestureTargets (с коммент.) |
| 5846–5875 | 30 | method | CollectGestureTargets |
| 5877–5896 | 20 | method | AnswerHead (с коммент.) |
| 5898–5903 | 6 | method | OnGestureShake (с коммент.) |
| 5905–5911 | 7 | method | ReadFlowState (с коммент.) |
| 5913–5971 | 59 | method | RegisterFlowActions (с коммент.) |
| 5973–5986 | 14 | method | CancelRow (с коммент.) |
| 5988–5993 | 6 | method | TutorialDue (с коммент.) |
| 5995–6002 | 8 | method | TutorialDt (с коммент.) |
| 6004–6014 | 11 | method | SceneDt (с коммент.) |
| 6016–6026 | 11 | method | OpenTutorial (с коммент.) |
| 6028–6031 | 4 | method | OpenTutorialFromHeader |
| 6033–6049 | 17 | method | StartTutorialStep (с коммент.) |
| 6051–6060 | 10 | method | ShowTutorialStep (с коммент.) |
| 6062–6084 | 23 | method | TutorialUserFrame (с коммент.) |
| 6086–6130 | 45 | method | StepTutorial (с коммент.) |
| 6132–6146 | 15 | method | OnGestureActivated (с коммент.) |
| 6148–6166 | 19 | method | NextTutorialStep (с коммент.) |
| 6168–6191 | 24 | method | FinishTutorial (с коммент.) |
| 6193–6203 | 11 | method | ToggleTutorialSpeaker (с коммент.) |
| 6205–6230 | 26 | method | UpdateVoice (с коммент.) |
| 6232–6237 | 6 | method | OnVoiceStatusChanged (с коммент.) |
| 6239–6245 | 7 | method | ToggleVoice (с коммент.) |
| 6247–6359 | 113 | method | OnVoiceCommand (с коммент.) |
| 6361–6390 | 30 | method | StepSpeedVoice (с коммент.) |
| 6392–6413 | 22 | method | ReadWavPcm16 (с коммент.) |
| 6415–6436 | 22 | method | VoiceFixturePath (с коммент.) |
| 6438–6463 | 26 | method | FindButtonByText (с коммент.) |
| 6465–6477 | 13 | method | ButtonContentText (с коммент.) |
| 6479–6502 | 24 | method | FindTextBox (с коммент.) |
| 6504–6549 | 46 | method | GestureScreenPlane (с коммент.) |
| 6551–6556 | 6 | method | GestureAimAt (с коммент.) |
| 6558–6562 | 5 | method | GesturePointAt (с коммент.) |
| 6564–6577 | 14 | method | DriveGestures (с коммент.) |
| 6579–6591 | 13 | method | WithHeadShift (с коммент.) |
| 6593–6612 | 20 | method | ApplyGestureShot (с коммент.) |
| 6614–6632 | 19 | method | ApplyTutorialShot (с коммент.) |
| 6634–6789 | 156 | method | StepRitual (с коммент.) |
| 6791–6942 | 152 | method | StepRitualDuo (с коммент.) |
| 6944–6971 | 28 | method | UpdateDuoLoginPanel (с коммент.) |
| 6973–6995 | 23 | method | DuoSlotButtonsFor (с коммент.) |
| 6997–7018 | 22 | method | DuoPlaceKindFor (с коммент.) |
| 7020–7066 | 47 | method | ApplyDuoAnswer (с коммент.) |
| 7068–7082 | 15 | method | StepDuoHead (с коммент.) |
| 7084–7094 | 11 | method | DriveDuoHead (с коммент.) |
| 7096–7152 | 57 | method | DuoLineText (с коммент.) |
| 7154–7170 | 17 | method | SlotUserFrame (с коммент.) |
| 7172–7196 | 25 | method | CollectBodySpots (с коммент.) |
| 7198–7231 | 34 | method | DemoDuoMatch (с коммент.) |
| 7233–7291 | 59 | method | EnterDuo (с коммент.) |
| 7293–7317 | 25 | method | EnterSolo (с коммент.) |
| 7319–7333 | 15 | method | AcceptDuoSlot (с коммент.) |
| 7335–7342 | 8 | method | OpenDuoSlotProfiles (с коммент.) |
| 7344–7352 | 9 | method | OpenDuoSlotNewProfile (с коммент.) |
| 7354–7360 | 7 | method | SetPlayersCount (с коммент.) |
| 7362–7378 | 17 | method | DuoHeaderText (с коммент.) |
| 7380–7391 | 12 | method | StartDuoDemo (с коммент.) |
| 7393–7412 | 20 | method | FillDemoPlayer (с коммент.) |
| 7414–7415 | 2 | method | DuoAttemptOn (с коммент.) |
| 7417–7437 | 21 | method | AttemptBodySpots (с коммент.) |
| 7439–7446 | 8 | method | SetDuoDemoRightBody (с коммент.) |
| 7448–7451 | 4 | prop | LoginDemoPeople (с коммент.) |
| 7453–7466 | 14 | method | DemoFrameOnFloor (с коммент.) |
| 7468–7486 | 19 | method | FindPlayerByBody (с коммент.) |
| 7488–7489 | 2 | method | OtherPlayer (с коммент.) |
| 7491–7545 | 55 | method | StartDuoAttempt (с коммент.) |
| 7547–7623 | 77 | method | UpdateLiveDuo (с коммент.) |
| 7625–7707 | 83 | method | UpdateDuoLayout (с коммент.) |
| 7709–7748 | 40 | method | UpdateZones (с коммент.) |
| 7750–7822 | 73 | method | UpdateZoneSide (с коммент.) |
| 7824–7837 | 14 | method | DuoDemoProfiles (с коммент.) |
| 7839–7853 | 15 | method | EnterAs (с коммент.) |
| 7855–7869 | 15 | method | FinishRemeasure (с коммент.) |
| 7871–7883 | 13 | method | CloseProfiles (с коммент.) |
| 7885–7890 | 6 | method | ProfileLegM (с коммент.) |
| 7892–7898 | 7 | method | LoginMeasures (с коммент.) |
| 7900–7909 | 10 | method | LegsMissing (с коммент.) |
| 7911–7937 | 27 | method | RitualRootPosition (с коммент.) |
| 7939–7975 | 37 | method | CalibrateSceneFromRitual (с коммент.) |
| 7977–7999 | 23 | method | SaveScene (с коммент.) |
| 8001–8012 | 12 | method | ApplySceneParamsSave (с коммент.) |
| 8014–8025 | 12 | method | DemoSceneParams (с коммент.) |
| 8027–8053 | 27 | method | OpenSceneCheckAfterLogin (с коммент.) |
| 8055–8070 | 16 | method | StartSceneCheck (с коммент.) |
| 8072–8149 | 78 | method | StepSceneCheck (с коммент.) |
| 8151–8184 | 34 | method | FinishSceneCheck (с коммент.) |
| 8186–8196 | 11 | method | SkipSceneCheck (с коммент.) |
| 8198–8204 | 7 | method | UpdateSceneCheckUi (с коммент.) |
| 8208–8209 | 2 | field | SceneSetupHintDiagonal (с коммент.) |
| 8211–8212 | 2 | field | SceneSetupHintReady |
| 8214–8214 | 1 | field | SceneSetupHintPoints |
| 8216–8216 | 1 | field | SceneSetupHintRetry |
| 8218–8220 | 3 | field | SceneSetupPlaceTitleLeft (с коммент.) |
| 8222–8222 | 1 | field | SceneSetupPlaceTitleRight |
| 8224–8224 | 1 | field | SceneSetupPlaceTitleCenter |
| 8226–8226 | 1 | field | SceneSetupPlaceStay |
| 8228–8228 | 1 | field | SceneSetupZoneReturnLeft |
| 8230–8230 | 1 | field | SceneSetupZoneReturnRight |
| 8232–8232 | 1 | field | SceneSetupZoneReturnCenter |
| 8234–8274 | 41 | method | StartSceneSetup (с коммент.) |
| 8276–8281 | 6 | method | OpenScene3d (с коммент.) |
| 8283–8300 | 18 | method | GoSceneSetupNext (с коммент.) |
| 8302–8314 | 13 | method | StepOfCurrentSceneDiagonal (с коммент.) |
| 8316–8337 | 22 | method | GoSceneSetupReady (с коммент.) |
| 8339–8356 | 18 | method | BeginSceneSetupPoints (с коммент.) |
| 8358–8378 | 21 | method | BeginSceneSetupPlace (с коммент.) |
| 8380–8406 | 27 | method | StepSceneSetupPlace (с коммент.) |
| 8408–8418 | 11 | method | UpdateSceneSetupPlaceHint (с коммент.) |
| 8420–8428 | 9 | method | UpdateSceneSetupUi (с коммент.) |
| 8430–8442 | 13 | method | RestartSceneSetupShow (с коммент.) |
| 8444–8450 | 7 | method | SceneSetupPassLine (с коммент.) |
| 8452–8461 | 10 | method | SceneSetupPlaceName (с коммент.) |
| 8463–8472 | 10 | method | SceneSetupPlaceTitle (с коммент.) |
| 8474–8483 | 10 | method | SceneSetupZoneReturnText (с коммент.) |
| 8485–8508 | 24 | method | SceneSetupPlayerPosition (с коммент.) |
| 8510–8527 | 18 | method | SceneSetupPlayerOffset (с коммент.) |
| 8529–8540 | 12 | method | SceneSetupZoneEnter (с коммент.) |
| 8542–8552 | 11 | method | SceneSetupZoneAccept (с коммент.) |
| 8554–8571 | 18 | method | SceneSetupPlaceRemainingM (с коммент.) |
| 8573–8579 | 7 | method | SceneSetupPlaceRemainingText (с коммент.) |
| 8581–8587 | 7 | method | SceneSetupAccuracyLowNodAllowed (с коммент.) |
| 8589–8620 | 32 | method | DriveSceneSetupPass (с коммент.) |
| 8622–8635 | 14 | method | SceneSetupDemoShiftM (с коммент.) |
| 8637–8655 | 19 | method | DriveSceneSetupPlaceWait (с коммент.) |
| 8657–8673 | 17 | method | DriveSceneSetupLowShot (с коммент.) |
| 8675–8707 | 33 | method | RestartSceneSetup (с коммент.) |
| 8709–8725 | 17 | method | KeepSceneSetupAsIs (с коммент.) |
| 8727–8742 | 16 | method | ShowSceneSetupDone (с коммент.) |
| 8744–8795 | 52 | method | StepSceneSetup (с коммент.) |
| 8797–8888 | 92 | method | StepSceneSetupPoints (с коммент.) |
| 8890–9030 | 141 | method | SolveSceneSetup (с коммент.) |
| 9032–9042 | 11 | method | FinishSceneSetup (с коммент.) |
| 9044–9054 | 11 | method | AbandonSceneSetup (с коммент.) |
| 9056–9081 | 26 | method | UpdateScene3d (с коммент.) |
| 9083–9154 | 72 | method | SetUiMode (с коммент.) |
| 9156–9159 | 4 | field | RestartDiagActive (с коммент.) |
| 9161–9175 | 15 | method | RestartDiag (с коммент.) |
| 9177–9211 | 35 | method | ClockSeconds (с коммент.) |
| 9213–9257 | 45 | method | GuardRestartClock (с коммент.) |
| 9261–9331 | 71 | method | UpdateStopPoseTick (с коммент.) |
| 9333–9351 | 19 | method | FireStopPose (с коммент.) |
| 9353–9364 | 12 | method | ResetStopPoseTrackers (с коммент.) |
| 9366–9374 | 9 | method | RecomputeStopPoseIntervals (с коммент.) |
| 9376–9388 | 13 | method | InReferenceStopPose (с коммент.) |
| 9392–9396 | 5 | method | StartGateWanted (с коммент.) |
| 9398–9405 | 8 | method | ResetStartGateHold (с коммент.) |
| 9407–9416 | 10 | field | StartGateLimbs (с коммент.) |
| 9418–9441 | 24 | method | StartGateMismatchedLimbs (с коммент.) |
| 9443–9504 | 62 | method | UpdateStartGateTick (с коммент.) |
| 9506–9507 | 2 | field | StartGateNoPersonHint (с коммент.) |
| 9509–9547 | 39 | method | StartGatePlayerReady (с коммент.) |
| 9549–9564 | 16 | method | PlayOrResume (с коммент.) |
| 9566–9578 | 13 | method | SetPauseMenu (с коммент.) |
| 9580–9633 | 54 | method | ResumeFromPause (с коммент.) |
| 9635–9719 | 85 | method | TogglePlay |
| 9721–9727 | 7 | method | UpdatePlayButton (с коммент.) |
| 9729–9772 | 44 | method | FinishPlayback (с коммент.) |
| 9774–9785 | 12 | method | RestartAttemptCountdown (с коммент.) |
| 9787–9826 | 40 | method | StartAttempt (с коммент.) |
| 9828–9851 | 24 | method | CountdownTick |
| 9855–9879 | 25 | method | StartPreview (с коммент.) |
| 9881–9888 | 8 | method | StopPreviewByButton (с коммент.) |
| 9890–9926 | 37 | method | EndPreview (с коммент.) |
| 9928–9951 | 24 | method | WritePreviewRows (с коммент.) |
| 9953–9986 | 34 | method | WritePreviewRow (с коммент.) |
| 9988–10049 | 62 | method | ShowFinalOverlay (с коммент.) |
| 10051–10097 | 47 | method | ShowFinalOverlayDuo (с коммент.) |
| 10099–10104 | 6 | method | FinalRetry (с коммент.) |
| 10106–10112 | 7 | method | FinalToTracks (с коммент.) |
| 10114–10121 | 8 | method | HideFinalOverlay (с коммент.) |
| 10123–10134 | 12 | method | AngleButtonLabel (с коммент.) |
| 10136–10187 | 52 | method | PopulateAngles (с коммент.) |
| 10189–10209 | 21 | method | AddRingButton (с коммент.) |
| 10211–10216 | 6 | method | StyleRingButton (с коммент.) |
| 10218–10223 | 6 | method | YawRad (с коммент.) |
| 10225–10315 | 91 | method | SwitchAngle (с коммент.) |
| 10317–10339 | 23 | method | CardViewCameras (с коммент.) |
| 10341–10348 | 8 | method | CameraNumber (с коммент.) |
| 10350–10367 | 18 | method | UpdateCardViewCamera (с коммент.) |
| 10369–10376 | 8 | method | PickCardView (с коммент.) |
| 10378–10388 | 11 | method | SetViewsCount (с коммент.) |
| 10390–10404 | 15 | method | PickSecondView (с коммент.) |
| 10406–10420 | 15 | method | SaveAppearance (с коммент.) |
| 10422–10460 | 39 | method | ApplyTuning (с коммент.) |
| 10462–10468 | 7 | method | HoldTicks (с коммент.) |
| 10470–10495 | 26 | method | VoiceViewAngle (с коммент.) |
| 10497–10539 | 43 | method | OnSpeedChanged (с коммент.) |
| 10541–10561 | 21 | method | OnZoomChanged (с коммент.) |
| 10563–10735 | 173 | method | RestartFromZero (с коммент.) |
| 10741–10821 | 81 | method | ApplySpeedSound (с коммент.) |
| 10823–10844 | 22 | method | RemoveSpeedSound (с коммент.) |
| 10846–10898 | 53 | method | TrackSpeedSound (с коммент.) |
| 10900–10914 | 15 | method | SpeedSoundStep (с коммент.) |
| 10916–10918 | 3 | method | SpeedStepDir (с коммент.) |
| 10920–10932 | 13 | method | SpeedSoundName (с коммент.) |
| 10934–10957 | 24 | method | UpdateSoundStatusLine (с коммент.) |
| 10959–10977 | 19 | method | NearestUserId |
| 10979–10980 | 2 | method | IndexOfTracker (с коммент.) |
| 10982–10982 | 1 | prop | SelectedKey |
| 10984–10997 | 14 | method | OnTrackerChanged |
| 10999–11020 | 22 | method | OnSensorButton |
| 11022–11043 | 22 | method | ToggleRecord (с коммент.) |
| 11045–11058 | 14 | method | StopRecorder |
| 11060–11096 | 37 | method | WatchTrialSession (с коммент.) |
| 11098–11140 | 43 | method | RestartTrialSessionAsync (с коммент.) |
| 11142–11145 | 4 | field | replayClockSync (с коммент.) |
| 11146–11146 | 1 | field | replayFirstUs |
| 11147–11147 | 1 | field | replayLastUs |
| 11148–11148 | 1 | field | lastReplayDebugTicks |
| 11150–11166 | 17 | method | TrackReplayFrame |
| 11168–11178 | 11 | method | ReplaySec (с коммент.) |
| 11180–11185 | 6 | field | captureGestures (с коммент.) |
| 11186–11186 | 1 | field | captureSync |
| 11187–11187 | 1 | field | captureEvents |
| 11188–11188 | 1 | field | captureCursorBuffer |
| 11189–11189 | 1 | field | captureCursorFrames |
| 11190–11190 | 1 | field | captureNodSecs |
| 11191–11191 | 1 | field | captureShakeSecs |
| 11192–11192 | 1 | field | captureCursorLastSec |
| 11193–11193 | 1 | field | captureLastFrameTicks |
| 11194–11194 | 1 | field | capturePlane |
| 11195–11195 | 1 | field | captureWidth |
| 11196–11196 | 1 | field | captureHeight |
| 11198–11216 | 19 | nested | CaptureCursorSample (с коммент.) |
| 11218–11230 | 13 | method | SnapshotCapturePlane (с коммент.) |
| 11232–11310 | 79 | method | TrackCaptureGestures (с коммент.) |
| 11312–11464 | 153 | nested | CaptureRegression (с коммент.) |
| 11466–11488 | 23 | method | UpdateReplayDebug (с коммент.) |
| 11490–11564 | 75 | method | StartAsync |
| 11566–11606 | 41 | method | StopAsync |
| 11608–11644 | 37 | method | StopNow |
| 11646–11670 | 25 | method | FindVideo |
| 11672–11685 | 14 | method | FindMusic (с коммент.) |
| 11687–11700 | 14 | method | MusicFromCatalog (с коммент.) |
| 11702–11711 | 10 | method | RepoRoot |
| 11713–11729 | 17 | method | ShotIfRequested (с коммент.) |
| 11731–11856 | 126 | method | ApplyGameStateForShot (с коммент.) |
| 11858–12078 | 221 | method | RunTourAsync (с коммент.) |
| 12080–12109 | 30 | method | SeekTourMomentAsync (с коммент.) |
| 12111–12141 | 31 | method | ImageHash (с коммент.) |
| 12143–12198 | 56 | method | TourZoomStepAsync (с коммент.) |
| 12200–12296 | 97 | method | BuildTourRow (с коммент.) |
| 12298–12315 | 18 | method | MinSceneOpaquePx (с коммент.) |
| 12317–12396 | 80 | method | SaveTourSheet (с коммент.) |
| 12398–12424 | 27 | method | CaptureElement (с коммент.) |
| 12426–12446 | 21 | method | CountOpaquePixels (с коммент.) |
| 12448–12463 | 16 | method | ReadCanonicalSource (с коммент.) |
| 12465–12475 | 11 | method | JoinNums (с коммент.) |
| 12477–12495 | 19 | method | SavePng (с коммент.) |
| 12497–12728 | 232 | method | RunMediaRegression (с коммент.) |
| 12730–13235 | 506 | method | RunMusicRegression (с коммент.) |
| 13237–13327 | 91 | method | TryWriteShortWav (с коммент.) |
| 13329–14443 | 1115 | method | RunUiRegression (с коммент.) |
| 14445–14745 | 301 | method | RunCaptureRegression (с коммент.) |
| 14747–18218 | 3472 | method | RunPreGameRegression (с коммент.) |
| 18220–19494 | 1275 | method | RunDuoRegression (с коммент.) |
| 19496–19532 | 37 | method | OpenStyleFromMenu (с коммент.) |
| 19534–20336 | 803 | method | RunCatalogRegression |
| 20338–20342 | 5 | method | EntryTypeNo (с коммент.) |
| 20344–20364 | 21 | method | CountCardTitles (с коммент.) |
| 20366–20389 | 24 | method | FindTextBlockByText (с коммент.) |
| 20391–20402 | 12 | method | FindCardByTitle (с коммент.) |
| 20404–20419 | 16 | method | WaitFor (с коммент.) |
| 20421–20461 | 41 | method | SendKey (с коммент.) |
| 20463–20464 | 2 | method | Pos (с коммент.) |
| 20466–20469 | 4 | method | Dur (с коммент.) |
| 20471–20482 | 12 | method | RepoPath (с коммент.) |

Поля (по порядку, от–до):
- 48–57 ` string[] TourTsvColumns = `
- 70–70 ` Brush Panel = Frozen(new SolidColorBrush(Color.FromRgb(0x1b, 0x1c, 0x22))) `
- 71–71 ` Brush Text = Frozen(new SolidColorBrush(Color.FromRgb(0xe6, 0xe6, 0xea))) `
- 72–72 ` Brush RingIdle = Frozen(new SolidColorBrush(Color.FromRgb(0x2a, 0x2c, 0x34))) `
- 74–75 ` Brush RingActive = Frozen(new SolidColorBrush(Color.FromRgb(0x42, 0xa5, 0xf5))) `
- 77–78 ` Brush RingActiveText = Frozen(new SolidColorBrush(Color.FromRgb(0x10, 0x11, 0x14))) `
- 80–80 ` Options opts `
- 81–81 ` ComboBox trackerBox = new ComboBox `
- 82–82 ` Button sensorButton = new Button `
- 83–83 ` Button recordButton = new Button `
- 85–86 ` TextBlock modeLabel = new TextBlock `
- 87–87 ` ComboBox modeBox = new ComboBox `
- 89–90 ` SceneCanvas sceneFront = new SceneCanvas(false, "вид спереди (x, y)") `
- 91–91 ` SceneCanvas sceneTop = new SceneCanvas(true, "вид сверху (x, z)") `
- 92–103 ` TextBlock sceneStats = new TextBlock `
- 104–112 ` TextBlock sceneNoSensor = new TextBlock `
- 114–115 ` Button playButton = new Button `
- 116–116 ` Button restartButton = new Button `
- 117–117 ` Button attemptButton = new Button `
- 118–118 ` TextBlock countdownLabel = new TextBlock `
- 119–120 ` ComboBox countdownBox = new ComboBox `
- 122–125 ` double CameraYawStepDeg = 40.0 `
- 127–129 ` string RingArrowToolTip = "Стрелка показывает, куда смотрит танцор: камера у острия видит лицо" `
- 131–137 ` double CameraYawSign = -1.0 `
- 138–138 ` Canvas angleRing = new Canvas `
- 139–139 ` List<Button> ringButtons = new List<Button>() `
- 144–144 ` System.Windows.Shapes.Path ringArrow = null! `
- 145–145 ` string? currentCamera `
- 147–150 ` string? viewCamera `
- 151–151 ` TextBlock speedLabel = new TextBlock `
- 152–152 ` Slider speedSlider = new Slider `
- 153–153 ` TextBlock speedValue = new TextBlock `
- 155–158 ` TextBlock soundValue = new TextBlock `
- 160–162 ` TextBlock zoomLabel = new TextBlock `
- 163–163 ` Slider zoomSlider = new Slider `
- 164–164 ` TextBlock zoomValue = new TextBlock `
- 165–176 ` TextBlock countdownText = new TextBlock `
- 177–177 ` DispatcherTimer countdownTimer = new DispatcherTimer `
- 179–186 ` Brush FinalCardBrush = new SolidColorBrush(Color.FromArgb(0xF0, 0x1b, 0x1c, 0x22)) `
- 187–197 ` Border finalCard = new Border `
- 198–198 ` TextBlock finalTitle = new TextBlock `
- 199–206 ` TextBlock finalTotal = new TextBlock `
- 207–213 ` TextBlock finalStats = new TextBlock `
- 214–214 ` Button finalRetryButton = new Button `
- 215–215 ` Button finalCloseButton = new Button `
- 217–220 ` StackPanel finalSoloStack = new StackPanel() `
- 221–221 ` Grid finalDuoGrid = new Grid `
- 222–226 ` TextBlock[] finalDuoNames = `
- 227–231 ` TextBlock[] finalDuoTitles = `
- 232–236 ` TextBlock[] finalDuoBigs = `
- 237–241 ` TextBlock[] finalDuoStats = `
- 242–242 ` TextBlock finalDuoDuration = new TextBlock `
- 244–244 ` double finalDurationSec `
- 252–252 ` LiveRecorder? recorder `
- 253–253 ` TextBlock status = new TextBlock `
- 254–254 ` ScaleTransform videoZoom = new ScaleTransform(1.0, 1.0) `
- 255–255 ` TranslateTransform videoPan = new TranslateTransform() `
- 256–256 ` MediaElement media = new MediaElement `
- 258–265 ` MediaElement speedMedia = new MediaElement `
- 266–266 ` string? speedSoundFile `
- 267–267 ` double speedSoundStep = 1.0 `
- 268–268 ` bool speedSoundOpened `
- 269–269 ` string? speedSoundFailedFile `
- 270–270 ` double speedSoundFailedStep `
- 271–271 ` string? speedSoundFailMessage `
- 272–272 ` DateTime speedSoundAppliedUtc `
- 273–273 ` string? speedSoundPendingSource `
- 274–274 ` int speedMediaOpenedCount `
- 275–275 ` int speedMediaFailedCount `
- 276–276 ` int speedSoundRetries `
- 277–277 ` double SpeedSoundOpenTimeoutSec = 3.0 `
- 278–278 ` int SpeedSoundOpenRetries = 5 `
- 279–279 ` System.Diagnostics.Stopwatch restartDiagClock = new System.Diagnostics.Stopwatch() `
- 280–280 ` List<string> restartDiagLines = new() `
- 281–281 ` int restartDiagRun `
- 282–282 ` DateTime restartClockGuardUtc `
- 283–283 ` DateTime restartClockStartUtc = DateTime.MinValue `
- 284–284 ` int restartClockFixes `
- 286–287 ` Grid videoPanel = new Grid `
- 288–288 ` GhostCanvas ghost = new GhostCanvas `
- 290–291 ` Grid ghostPanel = new Grid `
- 293–297 ` int viewCount = 1 `
- 299–301 ` string appearancePath `
- 303–306 ` TuningSettings tuning = TuningSettings.Default `
- 308–310 ` string tuningPath `
- 312–314 ` StopPoseParams stopPoseParams = new StopPoseParams() `
- 316–318 ` RitualLeader ritualLeader = new RitualLeader(TuningSettings.DefaultHoldSec) `
- 319–319 ` string secondViewCamera = "c03" `
- 320–320 ` bool media2Ok `
- 321–321 ` int secondViewCorrections `
- 322–322 ` string? currentVideoFile2 `
- 324–326 ` MediaElement media2 = new MediaElement `
- 328–330 ` GhostCanvas secondGhost = new GhostCanvas `
- 332–338 ` Border secondViewBorder = new Border `
- 340–352 ` TextBlock secondViewLabel = new TextBlock `
- 354–363 ` Grid secondViewPanel = new Grid `
- 365–366 ` GameChrome game = new GameChrome() `
- 368–369 ` PreGameChrome preGame = new PreGameChrome() `
- 370–370 ` RitualTracker ritual `
- 371–371 ` double ritualT `
- 372–372 ` double leaderT `
- 373–373 ` ProfileMatch ritualMatch = new ProfileMatch(null, 0.0) `
- 374–374 ` BodyMeasures? ritualMeasures `
- 375–375 ` RitualState lastRitualState = new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false) `
- 376–376 ` bool ritualFinished `
- 377–377 ` bool ritualDemo `
- 378–378 ` bool ritualFrozen `
- 379–379 ` string? remeasureProfileId `
- 380–380 ` DateTime ritualLastTickUtc = DateTime.MinValue `
- 381–381 ` double leaderAbsentSec `
- 382–382 ` double ritualDoneT `
- 383–383 ` bool ritualDemoStand `
- 393–395 ` double RitualTimeoutLimitSec = RitualTracker.TimeoutSec + RitualTracker.GraceSec + 2.0 `
- 399–401 ` bool duo `
- 403–404 ` int playersCount = 1 `
- 406–407 ` PlayerRun[] duoPlayers = `
- 425–426 ` int DuoDemoLeftId = 9001 `
- 428–428 ` int DuoDemoRightId = 9002 `
- 430–431 ` bool duoLoginDemo `
- 433–436 ` bool duoConfirmDeclined `
- 438–439 ` PlayerSlots loginSlots = new PlayerSlots() `
- 441–443 ` PlayerSlots attemptSlots = new PlayerSlots() `
- 445–447 ` RitualTracker[] duoRitual `
- 449–453 ` RitualState[] duoRitualState = `
- 455–459 ` ProfileMatch[] duoRitualMatch = `
- 461–461 ` BodyMeasures?[] duoRitualMeasures = `
- 463–463 ` bool[] duoRitualFinished = `
- 465–468 ` UserProfile?[] duoSlotProfiles = `
- 470–471 ` int? duoSlotChoosing `
- 473–474 ` int? duoSlotCreating `
- 476–478 ` HeadAnswerTracker[] duoHead = `
- 480–483 ` bool[] duoSoloAsked = `
- 497–497 ` DuoDemoMatchKind duoDemoMatchKind = DuoDemoMatchKind.Normal `
- 499–505 ` SlotView[] lastDuoViews = `
- 507–507 ` Dictionary<int, ReconstructedPose> lastDuoPoses = new Dictionary<int, ReconstructedPose>() `
- 509–509 ` double lastDuoFloor `
- 511–511 ` double duoLeaderAbsentSec `
- 515–517 ` Grid mainArea = new Grid() `
- 519–522 ` Grid duoViews = new Grid `
- 524–526 ` Grid duoCenter = new Grid() `
- 528–531 ` Grid duoLeftZone = new Grid() `
- 532–532 ` Grid duoRightZone = new Grid() `
- 533–533 ` GhostCanvas zoneGhostLeft = new GhostCanvas() `
- 534–534 ` GhostCanvas zoneGhostRight = new GhostCanvas() `
- 547–549 ` Canvas duoDividerLayer = new Canvas `
- 550–554 ` System.Windows.Shapes.Rectangle duoLeftDivider = new System.Windows.Shapes.Rectangle `
- 555–559 ` System.Windows.Shapes.Rectangle duoRightDivider = new System.Windows.Shapes.Rectangle `
- 561–563 ` double DuoDemoLagSec = 2.0 `
- 565–567 ` double ZoneSmoothWindowSec = 1.0 `
- 569–571 ` double[] zoneAxisM = new double[2] `
- 572–572 ` bool[] zoneAxisValid = new bool[2] `
- 573–573 ` DateTime zoneAxisUtc = DateTime.MinValue `
- 575–577 ` double DuoLostHintSec = 1.0 `
- 579–582 ` int? duoDemoRightBodyId = DuoDemoRightId `
- 584–586 ` int DuoDemoReturnId = 9003 `
- 588–591 ` double referenceGroundShift `
- 593–595 ` PlayerSlots gestureMenuSlots = new PlayerSlots() `
- 597–598 ` double gestureMenuSec `
- 630–635 ` Action<string>? saySink `
- 637–638 ` double GreetHoldSec = 2.0 `
- 640–642 ` GestureController gestures = new GestureController() `
- 650–653 ` EdgePager edgePager `
- 655–657 ` bool _pauseCameraList `
- 659–660 ` GestureOverlay gestureOverlay = new GestureOverlay() `
- 662–663 ` SceneSettings scene = SceneSettings.Empty `
- 665–666 ` string scenePath = string.Empty `
- 668–670 ` double ritualFacingRad = double.NaN `
- 672–673 ` DanceLab.Core.Scene.Vec3? ritualRootPos `
- 675–676 ` double RitualRestartSec = 1.5 `
- 678–679 ` string RitualRestartHint = "Встаньте в кадр и повторите" `
- 681–683 ` (double U, double V)[] SceneCheckPoints = `
- 685–686 ` double SceneCheckTolM = 0.10 `
- 688–690 ` double SceneCheckDoneSec = 3.0 `
- 692–693 ` bool sceneCheckActive `
- 695–696 ` int sceneCheckIndex `
- 698–699 ` double[] sceneCheckErrors = new double[SceneCheckPoints.Length] `
- 701–703 ` double sceneCheckClock `
- 705–707 ` double sceneCheckDoneUntil = -1.0 `
- 709–711 ` GestureTracker sceneCheckTracker = new GestureTracker() `
- 713–716 ` SceneSetupShowAccept sceneCheckAccept = new(TuningSettings.DefaultHoldSec, SceneSetupHoldDriftDeg) `
- 721–726 ` (double U, double V)[] SceneSetupTargets = `
- 728–732 ` double SceneSetupHoldDriftDeg = 3.0 `
- 734–736 ` double SetupPlaceShiftM = 0.40 `
- 738–740 ` double SetupPlaceHysteresisM = 0.10 `
- 742–744 ` double SetupPlaceSettleSec = 1.0 `
- 746–747 ` int SetupMaxRounds = 2 `
- 749–751 ` double AccuracyLowNodDelaySec = 1.5 `
- 753–754 ` double SceneSetupPauseSec = 4.0 `
- 756–758 ` double SceneSetupDoneSec = 4.0 `
- 789–790 ` bool sceneSetupActive `
- 792–792 ` SceneSetupStage sceneSetupStage = SceneSetupStage.Diagonal `
- 794–795 ` double? sceneSetupDiagonal `
- 797–798 ` List<ScreenAim> sceneSetupAims = new() `
- 800–801 ` List<ScreenAim> sceneSetupPassAims = new() `
- 803–804 ` int sceneSetupRound = 1 `
- 806–808 ` SceneSetupPlace sceneSetupPlace = SceneSetupPlace.Center `
- 810–811 ` int sceneSetupPoint `
- 813–814 ` ScreenPlane? sceneSetupActing `
- 816–817 ` ScreenPlane? sceneSetupSolved `
- 819–820 ` double sceneSetupLastMeanM = double.NaN `
- 822–824 ` double sceneSetupCenterX = double.NaN `
- 826–827 ` double sceneSetupCenterZ = double.NaN `
- 829–831 ` List<(double X, double Z)> sceneSetupCenterSamples = new() `
- 833–835 ` double? sceneSetupZoneSince `
- 837–839 ` double sceneSetupPlayerOffsetM = double.NaN `
- 841–843 ` bool sceneSetupZoneAsked `
- 845–847 ` double sceneSetupAccuracyLowOpenedAt = double.NaN `
- 849–851 ` double sceneSetupPauseUntil = -1.0 `
- 853–855 ` double sceneSetupDoneUntil = -1.0 `
- 857–858 ` GestureTracker sceneSetupTracker = new GestureTracker() `
- 860–861 ` double sceneSetupClock `
- 863–865 ` SceneSetupShowAccept sceneSetupAccept = new(TuningSettings.DefaultHoldSec, SceneSetupHoldDriftDeg) `
- 867–868 ` double sceneSetupAcceptedUntil = -1.0 `
- 870–871 ` string GestureSceneMissingText = "жесты: сцена не настроена" `
- 873–874 ` bool gestureSceneSuppressed `
- 876–879 ` bool gesturePlaneFromScene `
- 881–883 ` int? gesturePersonId `
- 885–887 ` IReadOnlyList<GestureTarget> NoGestureTargets = new GestureTarget[0] `
- 889–889 ` ReconstructedPose? gestureDemoPose = null `
- 890–890 ` bool gesturesFrozen = false `
- 891–891 ` PreGameScreen? gestureScreen `
- 892–892 ` string gestureFitsNote = string.Empty `
- 894–895 ` bool tutorialOn `
- 896–896 ` TutorialStep tutorialStep = TutorialStep.Point `
- 897–897 ` double tutorialT `
- 898–898 ` double tutorialPointSec `
- 899–899 ` bool tutorialFrozen `
- 900–900 ` DateTime tutorialLastTickUtc = DateTime.MinValue `
- 901–901 ` DateTime sceneLastTickUtc = DateTime.MinValue `
- 902–902 ` TutorialSpeaker tutorialSpeaker = new TutorialSpeaker() `
- 904–908 ` StopPoseTracker tutorialStopTracker `
- 910–910 ` double tutorialStopWallSec `
- 912–914 ` CanonicalFrame? tutorialDemoFrame `
- 916–917 ` VoiceController voice `
- 919–919 ` bool voiceFrozen `
- 921–922 ` ProfileStoreState profiles = ProfileStoreState.Empty `
- 924–925 ` string profilesPath = string.Empty `
- 927–928 ` string? appliedProfileId `
- 930–931 ` Stage stage = Stage.Play `
- 933–934 ` string cardSeq = string.Empty `
- 936–939 ` Dictionary<string, string> takeSelection = new Dictionary<string, string>() `
- 941–944 ` Grid shell = new Grid() `
- 946–948 ` Grid playAreaHost = new Grid() `
- 950–952 ` Grid playArea = new Grid() `
- 954–955 ` DockPanel playRoot = new DockPanel() `
- 957–958 ` List<RecordEntry> catalog = new List<RecordEntry>() `
- 959–959 ` List<RecordEntry>? gameCatalog `
- 961–962 ` UiMode uiMode = UiMode.Debug `
- 964–968 ` double normalMaxWidth `
- 969–969 ` double normalMaxHeight `
- 971–972 ` Button uiButton = new Button `
- 974–975 ` StackPanel controls = new StackPanel `
- 977–978 ` StackPanel bars = new StackPanel `
- 979–979 ` Grid views = new Grid() `
- 980–980 ` Grid sceneView = new Grid `
- 982–983 ` double PoseLineFontSize = 21.0 `
- 984–990 ` TextBlock hud = new TextBlock `
- 992–1004 ` Border hudPlate = new Border `
- 1005–1005 ` DispatcherTimer timer = new DispatcherTimer `
- 1006–1006 ` StopwatchLike fallbackClock = new StopwatchLike() `
- 1008–1008 ` CanonicalTrack? track `
- 1010–1013 ` FrameFollower follower = new FrameFollower(new Dictionary<string, CamTrack>()) `
- 1015–1016 ` Dictionary<string, CamTrack> camTracks = new Dictionary<string, CamTrack>() `
- 1017–1019 ` TrialParams trialParams = new TrialParams() `
- 1075–1076 ` UserBody soloBody = new UserBody() `
- 1083–1086 ` IReadOnlyList<TrialAttempt> history = Array.Empty<TrialAttempt>() `
- 1088–1090 ` string historyOwner = string.Empty `
- 1092–1095 ` bool demoHistory `
- 1097–1100 ` AdvisorClient? advisor `
- 1102–1104 ` List<DanceRef>? danceRefs `
- 1106–1106 ` List<RecordEntry>? danceRefsSource `
- 1108–1110 ` IReadOnlyList<Recommendation> recommendations = Array.Empty<Recommendation>() `
- 1112–1112 ` int recommendGen `
- 1114–1116 ` int advisorAskGen = -1 `
- 1118–1119 ` bool advisorEverOpened `
- 1121–1122 ` string advisorFallback = string.Empty `
- 1124–1125 ` AdvisorAskOutcome? advisorLast `
- 1142–1142 ` PlayerSession? session `
- 1149–1149 ` AppMode mode = AppMode.Probe `
- 1150–1150 ` bool busy `
- 1151–1151 ` bool wantRunning `
- 1153–1155 ` double TrialDeadFps = 0.5 `
- 1156–1156 ` double TrialDeadSeconds = 5.0 `
- 1157–1157 ` double TrialStartupGraceSec = 20.0 `
- 1158–1158 ` int TrialRestartLimit = 10 `
- 1159–1159 ` DateTime? trialDeadSince `
- 1160–1160 ` int trialRestarts `
- 1161–1161 ` bool trialRestarting `
- 1162–1162 ` bool trialRestartLimitHit `
- 1163–1163 ` bool paused `
- 1164–1164 ` bool mediaOk `
- 1165–1165 ` bool videoOk `
- 1166–1166 ` int tick `
- 1171–1171 ` DateTime? lastUserSeen `
- 1172–1172 ` double livePose01 `
- 1173–1173 ` bool livePoseValid `
- 1174–1174 ` GhostLengths ghostLen = GhostLengths.FromLeg(0.8) `
- 1176–1177 ` double CalibrationSeconds = 5.0 `
- 1179–1181 ` int FloorSampleCap = 300 `
- 1182–1182 ` int FloorMinSamples = 30 `
- 1183–1183 ` int FloorRecalcTicks = 30 `
- 1184–1184 ` double KinectFloorAlpha = 0.3 `
- 1185–1189 ` string[][] AnkleNames = `
- 1190–1190 ` List<double> floorAnkleHeights = new List<double>() `
- 1191–1191 ` double ankleFloorYm `
- 1192–1192 ` bool ankleReady `
- 1193–1193 ` double floorYm `
- 1194–1194 ` FloorSource floorSource = FloorSource.Estimating `
- 1195–1195 ` long lastFloorSampleUs = -1 `
- 1196–1196 ` object floorYSync = new object() `
- 1197–1197 ` double? rawFloorY `
- 1214–1215 ` string? currentVideoFile `
- 1216–1216 ` string? currentMusicFile `
- 1217–1219 ` bool musicEnded `
- 1220–1220 ` double musicEndSeconds `
- 1221–1221 ` StopwatchLike musicTailClock = new StopwatchLike() `
- 1222–1222 ` int mediaEndedCount `
- 1223–1223 ` int mediaGeneration `
- 1224–1224 ` TimeSpan? pendingRestore `
- 1225–1225 ` bool pendingResume `
- 1226–1226 ` double speedFactor = 1.0 `
- 1227–1227 ` int countdownRemaining `
- 1228–1228 ` bool finalShown `
- 1229–1229 ` bool switchingCamera `
- 1230–1230 ` double lastVideoSeconds `
- 1232–1234 ` StopPoseTracker[] stopPoseTrackers `
- 1235–1235 ` IReadOnlyList<(double FromSec, double ToSec)> stopPoseIntervals = Array.Empty<(double FromSec, double ToSec)>() `
- 1236–1236 ` CanonicalFrame? stopPoseDemoFrame `
- 1237–1237 ` bool pauseMenuOpen `
- 1238–1238 ` bool stopPoseRollback `
- 1239–1239 ` double stopPoseStartClock `
- 1240–1240 ` bool resumeCountdown `
- 1241–1241 ` double stopPoseWallSec `
- 1242–1242 ` DateTime stopPoseLastTickUtc = DateTime.MinValue `
- 1244–1247 ` bool startGate `
- 1248–1248 ` DateTime?[] startGateReadySince = `
- 1249–1249 ` CanonicalFrame? startGateDemoFrame `
- 1250–1250 ` bool startGateSessionDemo `
- 1251–1252 ` bool previewMode `
- 1253–1253 ` string? previewOfferShownSeq `
- 1291–1295 ` SessionJournal? journal `
- 1297–1300 ` InputOptions inputOptions `
- 1301–1301 ` UserInput userInput `
- 1302–1302 ` FlowMachine machine `
- 1303–1303 ` FlowActions actions `
- 1304–1304 ` FlowCoordinator coordinator `
- 1305–1305 ` GestureInput gestureInput `
- 1306–1306 ` LiveRecorder? sessionRecorder `
- 1307–1307 ` int sessionSkeletonFrames `
- 1308–1308 ` DateTime? lastSensorFrameUtc `
- 1309–1309 ` DateTime lastGapNoteUtc = DateTime.MinValue `
- 1310–1313 ` bool clickHandlerRegistered `
- 8208–8209 ` string SceneSetupHintDiagonal = "Выберите диагональ телевизора" `
- 8211–8212 ` string SceneSetupHintReady = "Встаньте на своё место, лицом к телевизору. Показы делаются три раза: отсюда, затем на шаг влево и на шаг вправо." `
- 8214–8214 ` string SceneSetupHintPoints = "Покажите рукой на точку и держите, пока не заполнится кольцо" `
- 8216–8216 ` string SceneSetupHintRetry = "Не получилось, покажите на точки ещё раз" `
- 8218–8220 ` string SceneSetupPlaceTitleLeft = "Сместитесь на шаг влево" `
- 8222–8222 ` string SceneSetupPlaceTitleRight = "Сместитесь на шаг вправо" `
- 8224–8224 ` string SceneSetupPlaceTitleCenter = "Вернитесь в центр" `
- 8226–8226 ` string SceneSetupPlaceStay = "Стойте на месте" `
- 8228–8228 ` string SceneSetupZoneReturnLeft = "Вернитесь на шаг влево" `
- 8230–8230 ` string SceneSetupZoneReturnRight = "Вернитесь на шаг вправо" `
- 8232–8232 ` string SceneSetupZoneReturnCenter = "Вернитесь в центр" `
- 9156–9159 ` bool RestartDiagActive => opts.Regress != null && restartDiagClock.IsRunning && restartDiagClock.Elapsed.TotalSeconds <= 2.0 `
- 9407–9416 ` (string Name, int[] Bones)[] StartGateLimbs = `
- 9506–9507 ` string StartGateNoPersonHint = "Войдите в кадр целиком" `
- 11142–11145 ` object replayClockSync = new object() `
- 11146–11146 ` double replayFirstUs = double.NaN `
- 11147–11147 ` double replayLastUs = double.NaN `
- 11148–11148 ` long lastReplayDebugTicks `
- 11180–11185 ` GestureTracker captureGestures = new GestureTracker() `
- 11186–11186 ` object captureSync = new object() `
- 11187–11187 ` List<string> captureEvents = new List<string>() `
- 11188–11188 ` List<CaptureCursorSample> captureCursorBuffer = new List<CaptureCursorSample>() `
- 11189–11189 ` List<CursorFrameSample> captureCursorFrames = new List<CursorFrameSample>() `
- 11190–11190 ` List<double> captureNodSecs = new List<double>() `
- 11191–11191 ` List<double> captureShakeSecs = new List<double>() `
- 11192–11192 ` double captureCursorLastSec = -1.0 `
- 11193–11193 ` long captureLastFrameTicks `
- 11194–11194 ` ScreenPlane? capturePlane `
- 11195–11195 ` double captureWidth `
- 11196–11196 ` double captureHeight `

### Поля главного файла (остались в MainWindow.cs в исходном порядке)

Полей (field-членов): 382; свойств: 30 (все — состояние и зацепки тестов: пересылки к soloBody, internal-гейты, TourExitCode, LoginDemoPeople с инициализатором; логики поведения в свойствах нет, поэтому все свойства остались в главном файле вместе с полями); конструкторов: 2; вложенных типов: 10.

- 48–57 TourTsvColumns
- 70–70 Panel
- 71–71 Text
- 72–72 RingIdle
- 74–75 RingActive
- 77–78 RingActiveText
- 80–80 opts
- 81–81 trackerBox
- 82–82 sensorButton
- 83–83 recordButton
- 85–86 modeLabel
- 87–87 modeBox
- 89–90 sceneFront
- 91–91 sceneTop
- 92–103 sceneStats
- 104–112 sceneNoSensor
- 114–115 playButton
- 116–116 restartButton
- 117–117 attemptButton
- 118–118 countdownLabel
- 119–120 countdownBox
- 122–125 CameraYawStepDeg
- 127–129 RingArrowToolTip
- 131–137 CameraYawSign
- 138–138 angleRing
- 139–139 ringButtons
- 144–144 ringArrow
- 145–145 currentCamera
- 147–150 viewCamera
- 151–151 speedLabel
- 152–152 speedSlider
- 153–153 speedValue
- 155–158 soundValue
- 160–162 zoomLabel
- 163–163 zoomSlider
- 164–164 zoomValue
- 165–176 countdownText
- 177–177 countdownTimer
- 179–186 FinalCardBrush
- 187–197 finalCard
- 198–198 finalTitle
- 199–206 finalTotal
- 207–213 finalStats
- 214–214 finalRetryButton
- 215–215 finalCloseButton
- 217–220 finalSoloStack
- 221–221 finalDuoGrid
- 222–226 finalDuoNames
- 227–231 finalDuoTitles
- 232–236 finalDuoBigs
- 237–241 finalDuoStats
- 242–242 finalDuoDuration
- 244–244 finalDurationSec
- 252–252 recorder
- 253–253 status
- 254–254 videoZoom
- 255–255 videoPan
- 256–256 media
- 258–265 speedMedia
- 266–266 speedSoundFile
- 267–267 speedSoundStep
- 268–268 speedSoundOpened
- 269–269 speedSoundFailedFile
- 270–270 speedSoundFailedStep
- 271–271 speedSoundFailMessage
- 272–272 speedSoundAppliedUtc
- 273–273 speedSoundPendingSource
- 274–274 speedMediaOpenedCount
- 275–275 speedMediaFailedCount
- 276–276 speedSoundRetries
- 277–277 SpeedSoundOpenTimeoutSec
- 278–278 SpeedSoundOpenRetries
- 279–279 restartDiagClock
- 280–280 restartDiagLines
- 281–281 restartDiagRun
- 282–282 restartClockGuardUtc
- 283–283 restartClockStartUtc
- 284–284 restartClockFixes
- 286–287 videoPanel
- 288–288 ghost
- 290–291 ghostPanel
- 293–297 viewCount
- 299–301 appearancePath
- 303–306 tuning
- 308–310 tuningPath
- 312–314 stopPoseParams
- 316–318 ritualLeader
- 319–319 secondViewCamera
- 320–320 media2Ok
- 321–321 secondViewCorrections
- 322–322 currentVideoFile2
- 324–326 media2
- 328–330 secondGhost
- 332–338 secondViewBorder
- 340–352 secondViewLabel
- 354–363 secondViewPanel
- 365–366 game
- 368–369 preGame
- 370–370 ritual
- 371–371 ritualT
- 372–372 leaderT
- 373–373 ritualMatch
- 374–374 ritualMeasures
- 375–375 lastRitualState
- 376–376 ritualFinished
- 377–377 ritualDemo
- 378–378 ritualFrozen
- 379–379 remeasureProfileId
- 380–380 ritualLastTickUtc
- 381–381 leaderAbsentSec
- 382–382 ritualDoneT
- 383–383 ritualDemoStand
- 393–395 RitualTimeoutLimitSec
- 399–401 duo
- 403–404 playersCount
- 406–407 duoPlayers
- 425–426 DuoDemoLeftId
- 428–428 DuoDemoRightId
- 430–431 duoLoginDemo
- 433–436 duoConfirmDeclined
- 438–439 loginSlots
- 441–443 attemptSlots
- 445–447 duoRitual
- 449–453 duoRitualState
- 455–459 duoRitualMatch
- 461–461 duoRitualMeasures
- 463–463 duoRitualFinished
- 465–468 duoSlotProfiles
- 470–471 duoSlotChoosing
- 473–474 duoSlotCreating
- 476–478 duoHead
- 480–483 duoSoloAsked
- 497–497 duoDemoMatchKind
- 499–505 lastDuoViews
- 507–507 lastDuoPoses
- 509–509 lastDuoFloor
- 511–511 duoLeaderAbsentSec
- 515–517 mainArea
- 519–522 duoViews
- 524–526 duoCenter
- 528–531 duoLeftZone
- 532–532 duoRightZone
- 533–533 zoneGhostLeft
- 534–534 zoneGhostRight
- 547–549 duoDividerLayer
- 550–554 duoLeftDivider
- 555–559 duoRightDivider
- 561–563 DuoDemoLagSec
- 565–567 ZoneSmoothWindowSec
- 569–571 zoneAxisM
- 572–572 zoneAxisValid
- 573–573 zoneAxisUtc
- 575–577 DuoLostHintSec
- 579–582 duoDemoRightBodyId
- 584–586 DuoDemoReturnId
- 588–591 referenceGroundShift
- 593–595 gestureMenuSlots
- 597–598 gestureMenuSec
- 630–635 saySink
- 637–638 GreetHoldSec
- 640–642 gestures
- 650–653 edgePager
- 655–657 _pauseCameraList
- 659–660 gestureOverlay
- 662–663 scene
- 665–666 scenePath
- 668–670 ritualFacingRad
- 672–673 ritualRootPos
- 675–676 RitualRestartSec
- 678–679 RitualRestartHint
- 681–683 SceneCheckPoints
- 685–686 SceneCheckTolM
- 688–690 SceneCheckDoneSec
- 692–693 sceneCheckActive
- 695–696 sceneCheckIndex
- 698–699 sceneCheckErrors
- 701–703 sceneCheckClock
- 705–707 sceneCheckDoneUntil
- 709–711 sceneCheckTracker
- 713–716 sceneCheckAccept
- 721–726 SceneSetupTargets
- 728–732 SceneSetupHoldDriftDeg
- 734–736 SetupPlaceShiftM
- 738–740 SetupPlaceHysteresisM
- 742–744 SetupPlaceSettleSec
- 746–747 SetupMaxRounds
- 749–751 AccuracyLowNodDelaySec
- 753–754 SceneSetupPauseSec
- 756–758 SceneSetupDoneSec
- 789–790 sceneSetupActive
- 792–792 sceneSetupStage
- 794–795 sceneSetupDiagonal
- 797–798 sceneSetupAims
- 800–801 sceneSetupPassAims
- 803–804 sceneSetupRound
- 806–808 sceneSetupPlace
- 810–811 sceneSetupPoint
- 813–814 sceneSetupActing
- 816–817 sceneSetupSolved
- 819–820 sceneSetupLastMeanM
- 822–824 sceneSetupCenterX
- 826–827 sceneSetupCenterZ
- 829–831 sceneSetupCenterSamples
- 833–835 sceneSetupZoneSince
- 837–839 sceneSetupPlayerOffsetM
- 841–843 sceneSetupZoneAsked
- 845–847 sceneSetupAccuracyLowOpenedAt
- 849–851 sceneSetupPauseUntil
- 853–855 sceneSetupDoneUntil
- 857–858 sceneSetupTracker
- 860–861 sceneSetupClock
- 863–865 sceneSetupAccept
- 867–868 sceneSetupAcceptedUntil
- 870–871 GestureSceneMissingText
- 873–874 gestureSceneSuppressed
- 876–879 gesturePlaneFromScene
- 881–883 gesturePersonId
- 885–887 NoGestureTargets
- 889–889 gestureDemoPose
- 890–890 gesturesFrozen
- 891–891 gestureScreen
- 892–892 gestureFitsNote
- 894–895 tutorialOn
- 896–896 tutorialStep
- 897–897 tutorialT
- 898–898 tutorialPointSec
- 899–899 tutorialFrozen
- 900–900 tutorialLastTickUtc
- 901–901 sceneLastTickUtc
- 902–902 tutorialSpeaker
- 904–908 tutorialStopTracker
- 910–910 tutorialStopWallSec
- 912–914 tutorialDemoFrame
- 916–917 voice
- 919–919 voiceFrozen
- 921–922 profiles
- 924–925 profilesPath
- 927–928 appliedProfileId
- 930–931 stage
- 933–934 cardSeq
- 936–939 takeSelection
- 941–944 shell
- 946–948 playAreaHost
- 950–952 playArea
- 954–955 playRoot
- 957–958 catalog
- 959–959 gameCatalog
- 961–962 uiMode
- 964–968 normalMaxWidth
- 969–969 normalMaxHeight
- 971–972 uiButton
- 974–975 controls
- 977–978 bars
- 979–979 views
- 980–980 sceneView
- 982–983 PoseLineFontSize
- 984–990 hud
- 992–1004 hudPlate
- 1005–1005 timer
- 1006–1006 fallbackClock
- 1008–1008 track
- 1010–1013 follower
- 1015–1016 camTracks
- 1017–1019 trialParams
- 1075–1076 soloBody
- 1083–1086 history
- 1088–1090 historyOwner
- 1092–1095 demoHistory
- 1097–1100 advisor
- 1102–1104 danceRefs
- 1106–1106 danceRefsSource
- 1108–1110 recommendations
- 1112–1112 recommendGen
- 1114–1116 advisorAskGen
- 1118–1119 advisorEverOpened
- 1121–1122 advisorFallback
- 1124–1125 advisorLast
- 1142–1142 session
- 1149–1149 mode
- 1150–1150 busy
- 1151–1151 wantRunning
- 1153–1155 TrialDeadFps
- 1156–1156 TrialDeadSeconds
- 1157–1157 TrialStartupGraceSec
- 1158–1158 TrialRestartLimit
- 1159–1159 trialDeadSince
- 1160–1160 trialRestarts
- 1161–1161 trialRestarting
- 1162–1162 trialRestartLimitHit
- 1163–1163 paused
- 1164–1164 mediaOk
- 1165–1165 videoOk
- 1166–1166 tick
- 1171–1171 lastUserSeen
- 1172–1172 livePose01
- 1173–1173 livePoseValid
- 1174–1174 ghostLen
- 1176–1177 CalibrationSeconds
- 1179–1181 FloorSampleCap
- 1182–1182 FloorMinSamples
- 1183–1183 FloorRecalcTicks
- 1184–1184 KinectFloorAlpha
- 1185–1189 AnkleNames
- 1190–1190 floorAnkleHeights
- 1191–1191 ankleFloorYm
- 1192–1192 ankleReady
- 1193–1193 floorYm
- 1194–1194 floorSource
- 1195–1195 lastFloorSampleUs
- 1196–1196 floorYSync
- 1197–1197 rawFloorY
- 1214–1215 currentVideoFile
- 1216–1216 currentMusicFile
- 1217–1219 musicEnded
- 1220–1220 musicEndSeconds
- 1221–1221 musicTailClock
- 1222–1222 mediaEndedCount
- 1223–1223 mediaGeneration
- 1224–1224 pendingRestore
- 1225–1225 pendingResume
- 1226–1226 speedFactor
- 1227–1227 countdownRemaining
- 1228–1228 finalShown
- 1229–1229 switchingCamera
- 1230–1230 lastVideoSeconds
- 1232–1234 stopPoseTrackers
- 1235–1235 stopPoseIntervals
- 1236–1236 stopPoseDemoFrame
- 1237–1237 pauseMenuOpen
- 1238–1238 stopPoseRollback
- 1239–1239 stopPoseStartClock
- 1240–1240 resumeCountdown
- 1241–1241 stopPoseWallSec
- 1242–1242 stopPoseLastTickUtc
- 1244–1247 startGate
- 1248–1248 startGateReadySince
- 1249–1249 startGateDemoFrame
- 1250–1250 startGateSessionDemo
- 1251–1252 previewMode
- 1253–1253 previewOfferShownSeq
- 1291–1295 journal
- 1297–1300 inputOptions
- 1301–1301 userInput
- 1302–1302 machine
- 1303–1303 actions
- 1304–1304 coordinator
- 1305–1305 gestureInput
- 1306–1306 sessionRecorder
- 1307–1307 sessionSkeletonFrames
- 1308–1308 lastSensorFrameUtc
- 1309–1309 lastGapNoteUtc
- 1310–1313 clickHandlerRegistered
- 8208–8209 SceneSetupHintDiagonal
- 8211–8212 SceneSetupHintReady
- 8214–8214 SceneSetupHintPoints
- 8216–8216 SceneSetupHintRetry
- 8218–8220 SceneSetupPlaceTitleLeft
- 8222–8222 SceneSetupPlaceTitleRight
- 8224–8224 SceneSetupPlaceTitleCenter
- 8226–8226 SceneSetupPlaceStay
- 8228–8228 SceneSetupZoneReturnLeft
- 8230–8230 SceneSetupZoneReturnRight
- 8232–8232 SceneSetupZoneReturnCenter
- 9156–9159 RestartDiagActive
- 9407–9416 StartGateLimbs
- 9506–9507 StartGateNoPersonHint
- 11142–11145 replayClockSync
- 11146–11146 replayFirstUs
- 11147–11147 replayLastUs
- 11148–11148 lastReplayDebugTicks
- 11180–11185 captureGestures
- 11186–11186 captureSync
- 11187–11187 captureEvents
- 11188–11188 captureCursorBuffer
- 11189–11189 captureCursorFrames
- 11190–11190 captureNodSecs
- 11191–11191 captureShakeSecs
- 11192–11192 captureCursorLastSec
- 11193–11193 captureLastFrameTicks
- 11194–11194 capturePlane
- 11195–11195 captureWidth
- 11196–11196 captureHeight

### Итог раскладки: файл → строки → члены

| Файл | Строк (после переноса) | Члены (методов) | Методы |
|---|---|---|---|
| Regression/PreGameRegression.cs | 3512 | 1 | RunPreGameRegression@14747 |
| Regression/DuoRegression.cs | 1315 | 1 | RunDuoRegression@18220 |
| Regression/UiRegression.cs | 1155 | 1 | RunUiRegression@13329 |
| Regression/CatalogRegression.cs | 843 | 1 | RunCatalogRegression@19534 |
| Regression/MusicRegression.cs | 639 | 2 | RunMusicRegression@12730, TryWriteShortWav@13237 |
| Regression/MediaRegression.cs | 272 | 1 | RunMediaRegression@12497 |
| Regression/CaptureRegression.cs | 341 | 1 | RunCaptureRegression@14445 |
| Regression/Drivers.cs | 451 | 21 | DismissPreviewOffer@2586, ReadWavPcm16@6392, VoiceFixturePath@6415, FindButtonByText@6438, ButtonContentText@6465, FindTextBox@6479, GestureAimAt@6551, GesturePointAt@6558, DriveGestures@6564, WithHeadShift@6579, DriveDuoHead@7084, HoldTicks@10462, SavePng@12477, OpenStyleFromMenu@19496, EntryTypeNo@20338, CountCardTitles@20344, FindTextBlockByText@20366, FindCardByTitle@20391, WaitFor@20404, SendKey@20421, RepoPath@20471 |
| Shots/GameShots.cs | 858 | 15 | ApplyGestureShot@6593, ApplyTutorialShot@6614, ShotIfRequested@11713, ApplyGameStateForShot@11731, RunTourAsync@11858, SeekTourMomentAsync@12080, ImageHash@12111, TourZoomStepAsync@12143, BuildTourRow@12200, MinSceneOpaquePx@12298, SaveTourSheet@12317, CaptureElement@12398, CountOpaquePixels@12426, ReadCanonicalSource@12448, JoinNums@12465 |
| MainWindow.Startup.cs | 978 | 8 | ApplyStartup@3637, OnTick@4342, TickCore@4355, LoadCamRoot@4433, SceneDt@6004, RestartDiag@9161, ClockSeconds@9177, GuardRestartClock@9213 |
| MainWindow.Input.cs | 977 | 24 | UpdateGestures@5396, ScreenFits@5517, UpdateEdgePager@5542, UpdatePauseEdgePager@5597, BuildScreenZones@5645, CollectPauseGestureTargets@5694, NearestPoseForGestures@5725, GestureBodyIdForDuo@5803, GestureDuoSlotViews@5822, CollectGestureTargets@5838, CollectGestureTargets@5846, AnswerHead@5877, OnGestureShake@5898, ReadFlowState@5905, RegisterFlowActions@5913, CancelRow@5973, OnGestureActivated@6132, UpdateVoice@6205, OnVoiceStatusChanged@6232, ToggleVoice@6239, OnVoiceCommand@6247, StepSpeedVoice@6361, GestureScreenPlane@6504, SetUiMode@9083 |
| MainWindow.Journal.cs | 392 | 17 | RegisterJournalWatchers@2092, PeopleWatch@2120, JournalSensor@2145, PreviewSessionDirCount@2174, ReadJournalLines@2181, AttemptPlayersText@2203, StopSessionRecorder@2214, SayDebug@2778, HistoryPath@2787, EnsureHistory@2792, TrackDurationSec@3071, DeleteHistoryFile@3076, AppendAttempt@3097, AppendAttempt@3106, AppendAttemptsForAll@3117, CatalogHistoryFields@3131, AppendAttemptCore@3167 |
| MainWindow.Advisor.cs | 299 | 10 | RefreshRecommendations@2820, EnsureDanceRefs@2844, DanceRefCardTitle@2873, FindDanceRef@2882, AdvisorDebug@2901, OnPreGameScreenShown@2915, AdvisorOnSectionShown@2945, AdvisorOpenAndAsk@2958, AdvisorAskAsync@2997, AdvisorFailNote@3061 |
| MainWindow.Card.cs | 460 | 12 | SetStatus@2461, OpenRecord@2471, TakesOf@2492, TakeKey@2511, ResolveTake@2518, StartFromCard@2531, PreviewOfferWanted@2557, BackToLibrary@2608, LoadRecord@3230, TitleEntry@5083, GameTrackTitle@5103, OnSpeedChanged@10497 |
| MainWindow.Profiles.cs | 204 | 8 | OpenProfiles@2634, CreateProfile@2644, EditProfile@2679, SelectProfile@2686, DeleteProfile@2730, ApplyProfiles@2738, SaveProfiles@2764, CloseProfiles@7871 |
| MainWindow.Login.cs | 242 | 9 | ShowPreGame@5201, ApplyStage@5208, ShowLogin@5222, ResetDuoLogin@5243, UpdateRitual@5274, DuoLoginEngaged@5298, UpdateLoginMode@5317, ApplyLoginPeople@5338, SwitchLoginMode@5372 |
| MainWindow.Ritual.cs | 458 | 6 | StepRitual@6634, StepRitualDuo@6791, UpdateDuoLoginPanel@6944, DuoSlotButtonsFor@6973, DuoPlaceKindFor@6997, RitualRootPosition@7911 |
| MainWindow.Duo.cs | 947 | 33 | PlayerBySide@409, ApplyDuoAnswer@7020, StepDuoHead@7068, DuoLineText@7096, SlotUserFrame@7154, CollectBodySpots@7172, DemoDuoMatch@7198, EnterDuo@7233, EnterSolo@7293, AcceptDuoSlot@7319, OpenDuoSlotProfiles@7335, OpenDuoSlotNewProfile@7344, SetPlayersCount@7354, DuoHeaderText@7362, StartDuoDemo@7380, FillDemoPlayer@7393, DuoAttemptOn@7414, AttemptBodySpots@7417, SetDuoDemoRightBody@7439, DemoFrameOnFloor@7453, FindPlayerByBody@7468, OtherPlayer@7488, StartDuoAttempt@7491, UpdateLiveDuo@7547, UpdateDuoLayout@7625, UpdateZones@7709, UpdateZoneSide@7750, DuoDemoProfiles@7824, EnterAs@7839, FinishRemeasure@7855, ProfileLegM@7885, LoginMeasures@7892, LegsMissing@7900 |
| MainWindow.SceneCheck.cs | 315 | 10 | CalibrateSceneFromRitual@7939, SaveScene@7977, ApplySceneParamsSave@8001, DemoSceneParams@8014, OpenSceneCheckAfterLogin@8027, StartSceneCheck@8055, StepSceneCheck@8072, FinishSceneCheck@8151, SkipSceneCheck@8186, UpdateSceneCheckUi@8198 |
| MainWindow.SceneSetup.cs | 779 | 34 | StartSceneSetup@8234, OpenScene3d@8276, GoSceneSetupNext@8283, StepOfCurrentSceneDiagonal@8302, GoSceneSetupReady@8316, BeginSceneSetupPoints@8339, BeginSceneSetupPlace@8358, StepSceneSetupPlace@8380, UpdateSceneSetupPlaceHint@8408, UpdateSceneSetupUi@8420, RestartSceneSetupShow@8430, SceneSetupPassLine@8444, SceneSetupPlaceName@8452, SceneSetupPlaceTitle@8463, SceneSetupZoneReturnText@8474, SceneSetupPlayerPosition@8485, SceneSetupPlayerOffset@8510, SceneSetupZoneEnter@8529, SceneSetupZoneAccept@8542, SceneSetupPlaceRemainingM@8554, SceneSetupPlaceRemainingText@8573, SceneSetupAccuracyLowNodAllowed@8581, DriveSceneSetupPass@8589, SceneSetupDemoShiftM@8622, DriveSceneSetupPlaceWait@8637, DriveSceneSetupLowShot@8657, RestartSceneSetup@8675, KeepSceneSetupAsIs@8709, ShowSceneSetupDone@8727, StepSceneSetup@8744, StepSceneSetupPoints@8797, FinishSceneSetup@9032, AbandonSceneSetup@9044, UpdateScene3d@9056 |
| MainWindow.Scene3d.cs | 213 | 7 | CollectFloorSample@4898, RecalcFloor@4939, TrackFloorY@4958, UpdateFloor@4968, FloorHudLine@4990, UpdateScene@5003, RootHeight@5051 |
| MainWindow.Play.cs | 1152 | 29 | StepVideoFrame@4459, UpdateVideoFrame@4507, UpdateLive@4510, StepUserBody@4578, ResetUserDisplay@4632, ResetBodyCalibration@4660, CollectCalibration@4689, Median@4766, UpdateHud@4781, UpdateGameChrome@4830, LegHudLine@4862, OpenPauseCameraScreens@5152, RefreshPauseCameraScreens@5184, ClosePauseCameraScreens@5194, PlayOrResume@9549, SetPauseMenu@9566, ResumeFromPause@9580, TogglePlay@9635, UpdatePlayButton@9721, FinishPlayback@9729, RestartAttemptCountdown@9774, StartAttempt@9787, CountdownTick@9828, ShowFinalOverlay@9988, ShowFinalOverlayDuo@10051, FinalRetry@10099, FinalToTracks@10106, HideFinalOverlay@10114, RestartFromZero@10563 |
| MainWindow.PlayGate.cs | 320 | 10 | UpdateStopPoseTick@9261, FireStopPose@9333, ResetStopPoseTrackers@9353, RecomputeStopPoseIntervals@9366, InReferenceStopPose@9376, StartGateWanted@9392, ResetStartGateHold@9398, StartGateMismatchedLimbs@9418, UpdateStartGateTick@9443, StartGatePlayerReady@9509 |
| MainWindow.Solver.cs | 295 | 5 | CoverageOk@4644, PoseScore01@4648, SolveSceneSetup@8890, SnapshotCapturePlane@11218, TrackCaptureGestures@11232 |
| MainWindow.Media.cs | 543 | 19 | ApplyVideoLayout@3376, EnsureMusicOpenedAsync@3599, StartPreview@9855, StopPreviewByButton@9881, EndPreview@9890, WritePreviewRows@9928, WritePreviewRow@9953, ApplySpeedSound@10741, RemoveSpeedSound@10823, TrackSpeedSound@10846, SpeedSoundStep@10900, SpeedStepDir@10916, SpeedSoundName@10920, UpdateSoundStatusLine@10934, FindVideo@11646, FindMusic@11672, MusicFromCatalog@11687, Pos@20463, Dur@20466 |
| MainWindow.Views.cs | 595 | 19 | UpdateSecondView@3409, UpdateSecondViewLabel@3484, ApplySecondViewSource@3497, SetViewCount@3568, AngleButtonLabel@10123, PopulateAngles@10136, AddRingButton@10189, StyleRingButton@10211, YawRad@10218, SwitchAngle@10225, CardViewCameras@10317, CameraNumber@10341, UpdateCardViewCamera@10350, PickCardView@10369, SetViewsCount@10378, PickSecondView@10390, SaveAppearance@10406, VoiceViewAngle@10470, OnZoomChanged@10541 |
| MainWindow.Capture.cs | 461 | 15 | OnModeChanged@5066, NearestUserId@10959, IndexOfTracker@10979, OnTrackerChanged@10984, OnSensorButton@10999, ToggleRecord@11022, StopRecorder@11045, WatchTrialSession@11060, RestartTrialSessionAsync@11098, TrackReplayFrame@11150, ReplaySec@11168, UpdateReplayDebug@11466, StartAsync@11490, StopAsync@11566, StopNow@11608 |
| MainWindow.Tutorial.cs | 238 | 11 | TutorialDue@5988, TutorialDt@5995, OpenTutorial@6016, OpenTutorialFromHeader@6028, StartTutorialStep@6033, ShowTutorialStep@6051, TutorialUserFrame@6062, StepTutorial@6086, NextTutorialStep@6148, FinishTutorial@6168, ToggleTutorialSpeaker@6193 |
| MainWindow.Settings.cs | 318 | 7 | Frozen@64, ApplyPlayArea@2234, ApplyFullScreen@2245, CreateDarkButtonStyle@2270, CreateDarkComboBoxStyle@2327, CreateDarkComboBoxItemStyle@2419, ApplyTuning@10422 |
| MainWindow.Other.cs | 50 | 1 | RepoRoot@11702 |
| MainWindow.cs (главный) | 2341 | поля, свойства, 2 конструктора, 10 вложенных типов | — |

Проверка сохранности строк: строк исходника 20484; непустых 18667; сумма непустых строк по новым файлам (главный + 30 областей): 19777; строк исходника, не найденных в новых файлах: 0 (0 ожидаемо); тел членов, встречающихся реже, чем в исходнике: 0 (0 ожидаемо); порядок полей в главном файле сохранён: true.
Строка объявления класса изменена единственный раз: добавлен partial (в главном файле и в каждой части).

### Сборка и тесты

- 00:35 — сборка: `dotnet build C:/work/dancelab-wt/t111f5a1/DanceLab.sln -v q -nologo -p:NuitrackNet=…nuitrack.net.dll` — **0 ошибок, 0 предупреждений**; `player_trial.exe` пересобран свежее новых файлов (bin/x64/Debug/net48). Лишних using компилятор не указал — ни один using не убирался.
- 00:36 — тесты одним вызовом: `DOTNET_CLI_UI_LANGUAGE=en dotnet test C:/work/dancelab-wt/t111f5a1/DanceLab.sln --no-build` — **упало 0**. По проектам: DanceLab.Core.Tests — 456 прошло, 1 skip, 0 упало (457); DanceLab.View.Tests — 331 прошло, 0 упало (331); DanceLab.Capture.Tests — 55 прошло, 0 упало (55); DanceLab.Voice.Tests — 9 прошло, 1 skip, 0 упало (10). Итого 851 прошло, 2 skip (старые, не из этой задачи), 0 упало.

### MainWindow.Other.cs (50 строк) — члены без одной области

- `RepoRoot@11702` — сквозной помощник путей к репозиторию; зовётся из 9 областей (Journal, Card, Startup, Media, Capture, Shots, все проверки, ApplyTuning) и из конструктора. Ни одна область не владеет им полностью, целевого файла в брифе нет → `MainWindow.Other.cs`.

### Замечания по составу (всё учтено в раскладке)

- Помощники, перечисленные в брифе как Drivers, но имеющие рабочих вызывающих (по скрипту вызовов): `SayDebug` — 11 вызовов из рабочего кода (Advisor, Journal, SceneCheck, SceneSetup, SolveSceneSetup, WritePreviewRow) → `MainWindow.Journal.cs`; `Pos`/`Dur` — зовутся из FireStopPose и ResumeFromPause → `MainWindow.Media.cs` (позиция носителя для логов); `GestureScreenPlane` — зовётся из UpdateGestures, StepSceneCheck, SnapshotCapturePlane → `MainWindow.Input.cs`. Правило брифа «зовётся только из проверок и снимков» соблюдено.
- `SendKey`, `DriveGestures`, `GesturePointAt`, `GestureAimAt`, `ApplyGestureShot`, `ApplyTutorialShot` дополнительно зовутся из `ApplyStartup` — но только в ветках применения состояний снимков; по явному списку брифа они в `Regression/Drivers.cs` и `Shots/GameShots.cs`.
- `DriveSceneSetupPass/PlaceWait/LowShot` идут в `MainWindow.SceneSetup.cs`, а не в Drivers: `DriveSceneSetupLowShot` зовётся из ApplyStartup (рабочий код).
- `Expect*`/`Say`/`Assert` как отдельные методы верхнего уровня в файле отсутствуют: Expectations/ExpectationsOf живут во вложенном классе CaptureRegression (вложенные типы остаются в MainWindow.cs по брифу), лог проверок — `SayDebug`.
- Область «рекомендации и советчик» собрана в добавленный файл `MainWindow.Advisor.cs` (10 методов, 299 строк) — в списке брифа целевого файла для неё нет, а абстракция отдельная (принцип 6); имя перечислено здесь.
- «Настройка, проверка и параметры сцены» разделена: `MainWindow.SceneSetup.cs` (779) и `MainWindow.SceneCheck.cs` (315, включая CalibrateSceneFromRitual, SaveScene, ApplySceneParamsSave, DemoSceneParams).
- Рабочих файлов больше 1200 строк нет: самый большой — `MainWindow.Play.cs` 1152. `MainWindow.cs` (2341) — поля, конструкторы и вложенные типы, которые переехать нельзя по брифу.
- Свойства (30 шт.) не переносились: все они состояние и зацепки тестов (пересылки к soloBody, internal-гейты GameGhost/SecondGameGhost/DuoZoneGhost*, RingArrowElement, TourExitCode, LoginDemoPeople с инициализатором, RitualDemoLimitSec, AdvisorAutoEnabled, SelectedKey) — по правилу брифа состояние остаётся в главном файле в исходном порядке.

### Не подтверждил / не сделано

- Полный прогон с окном не запускался (запрещён брифом: «регрессии с окном не запускать») — его ведёт другой проект.
- `arch-facts-areas.md` в копии отсутствовал — раскладка сверена по именам, док-комментариям и скрипту вызовов; расхождений с картой `arch-facts.md` (раздел A) не найдено (границы пересчитаны своим парсером: 20484 строки против 20617 в карте).

