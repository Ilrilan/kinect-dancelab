# Критик, партия 57: второй контур фич, сделанных до рефакторинга

Смысл проверки: фичи были сделаны и проверены ведущим (первый контур) в день сдачи 19-21.12.2026, потом код прошёл рефакторинг (перенос по файлам), а вторым контуром их не проверяли. Критик по сегодняшнему коду (HEAD 40b7509) сверил существенные утверждения отчётов исполнителей и обещанное в текстах задач. Задачи: T110f, T110g, T110j, T110u, T110u2, T110p. Отчёты исполнителей: T110-ghost.md, T110-holds.md, T110-indicator.md.

Как проверял: только чтение кода и поиск по именам. Сборку и тесты критик не запускал: код не менялся с независимого прогона критика партии 52 (сборка без предупреждений и ошибок, тесты Core 597, View 899, Capture 57, Voice 10). Расход критика: 0,55 млн токенов, 27 вызовов, 9,5 минут.

Разбор различий ведущего (24.12.2026): Кода, обещанного задачами и отсутствующего сегодня, нет. Числа удержаний в текстах задач T110u, T110u2 и T110p устарели: 20.12.2026 владелец выбрал удержание настройкой (T110ae), умолчание 2,5 секунды, ритуал от 8,5 секунды, LeaderHoldSec 3,0, DurationSec 11,3; задачи сделаны, примечание записано при закрытии.

## Отчёт критика, партия 57


## Подтверждено

T110f: 8 из 8.
1. Свойство UserAtReferenceRoot (public, без инициализатора, то есть false): tools/player_trial/GhostCanvas.cs:316.
2. Чистая функция DisplayRoot, формула reference + (user − anchor) по обеим осям: GhostCanvas.cs:951-955.
3. Якорь userAnchor в SetUser (первый непустой кадр или перерыв больше порога, null-кадр якорь не трогает), сброс в ResetFrame: GhostCanvas.cs:405-426, 592-593.
4. DrawnUserFrame копия кадра игрока с корнем из DisplayRoot: GhostCanvas.cs:962-977.
5. UserBounds и общий BoundsOf (с ReferenceBounds на одном расчёте): GhostCanvas.cs:611-622, 601-603.
6. Тесты tests/DanceLab.View.Tests/GhostCanvasRootTests.cs: все 5 имён на месте (строки 92, 107, 137, 158, 188).
7. Числа теста DisplayRoot: (0.3, -0.2), (-2.78, 0.06), (-2.60, 0.10) → (0.12, -0.24): GhostCanvasRootTests.cs:94-101.

T110g: 10 из 10.
1. Три колонки Auto/Star/Auto: tools/player_trial/PreGameChrome.cs:1462-1464.
2. loginLeaderScene/loginUserScene с UserAtReferenceRoot = true, настройки прежней сцены 420x520: PreGameChrome.cs:1472-1473, PreGameChrome.Login.cs:209-227.
3. Подписи «Эталон» и «Вы» шрифтом 24: PreGameChrome.cs:1492-1493, PreGameChrome.Login.cs:249.
4. Текст «Встаньте перед сенсором» (15, DimColor): PreGameChrome.Login.cs:234.
5. UpdateLoginPanelSizes: потолок 420, блок состояния 440 + 48 полей: PreGameChrome.Login.cs:267-301.
6. ApplyLoginSceneView: масштаб (H*0.84)/1.9, пол 0.92, ось корня по центру ширины: PreGameChrome.Login.cs:305-316.
7. SetRitualScene: руководитель в оба холста, SetUser(null, null) слева, человек только справа, текст виден без кадра: PreGameChrome.Login.cs:326-341.
8. SetLoginDuo прячет обе панели: PreGameChrome.Login.cs:365-366.
9. Акцессоры LoginLeaderScene/LoginUserScene/LoginStandTextVisibility/LoginColumnCount: PreGameChrome.Login.cs:166-173; GameGhost/SecondGameGhost/DuoZoneGhostLeft/DuoZoneGhostRight: MainWindow.cs:509-515; ghost с UserAtReferenceRoot = true: MainWindow.cs:284; tutorialScene с флагом: PreGameChrome.cs:1676.
10. Тесты tests/DanceLab.View.Tests/LoginLayoutTests.cs: 3 имени (строки 113, 184, 207); loginScene/loginSceneFrame удалены (поиск по tools и tests пустой).

T110j: 7 из 7.
1. UserAnchorResetSec = 0.5: GhostCanvas.cs:323.
2. AnchorUtcNow (часы, тесты подставляют свои): GhostCanvas.cs:362.
3. Поле lastUserUtc: GhostCanvas.cs:359.
4. Порог userAnchor == null || gap > UserAnchorResetSec: GhostCanvas.cs:414-416.
5. ResetFrame обнуляет якорь и время: GhostCanvas.cs:592-593.
6. Акцессор UserAnchor: GhostCanvas.cs:365.
7. Тесты tests/DanceLab.View.Tests/GhostCanvasAnchorResetTests.cs: все 6 имён (строки 91, 132, 159, 190, 219, 255).

T110p: 9 из 10.
1. SetStopPoseHold(bool, int): GameChrome.cs:1113-1119.
2. StopPoseSecondsLeft: Ceiling(holdSec − heldSec), минимум 1, NaN или holdSec <= 0 дают 1: GameChrome.cs:1098-1107.
3. Свойства StopPoseHoldVisible/StopPoseHoldSeconds/StopPoseHoldRoot: GameChrome.cs:232-238.
4. Плашка 220x140, фон CountdownFillColor, рамка акцент толщиной 2: GameChrome.cs:483-498.
5. MakeStopPoseIcon, число шрифтом 100 акцентом: GameChrome.cs:363, 502-509.
6. Скрытие в ShowFinal, ShowFinalDuo, HideAllOverlays: GameChrome.cs:1156, 1209, 1301.
7. ResetStopPoseTrackers зовёт SetStopPoseHold(false, 0): tools/player_trial/Features/AttemptFeature.cs:889-894.
8. Лидер по наибольшему HeldSec, при Holding SetStopPoseHold(true, StopPoseSecondsLeft(...)): tools/player_trial/Attempt/StopPoseWatcher.cs:142-155, AttemptFeature.cs:872.
9. Состояние снимка stop-pose: tools/player_trial/Program.cs:469, 484.
10. Тесты tests/DanceLab.View.Tests/StopPoseIndicatorTests.cs: теория из 8 случаев плюс 2 факта (grep: 8 InlineData, один [Theory] и два [Fact]); проверки индикатора в Regression/UiRegression.cs:378-414, 485, 785.

T110u2 (частично, см. «Неверно или неточно»): формула LeaderHoldSec = holdSec + 0.5 (src/DanceLab.Core/Profiles/RitualLeader.cs:54); границы StepAt: 1 до OutHoldEndSec, 2 до UpHoldEndSec, 3 до DurationSec (RitualLeader.cs:105-115); метки как суммы с LeaderHoldSec (RitualLeader.cs:55-59); тест DemoPassesRitualWithLag с диапазоном [UpHoldEndSec + LagSec + HoldSec, TimeoutSec − 2] (tests/DanceLab.Core.Tests/RitualDemoTests.cs:105, 127-130).

T110u (частично): TimeoutSec = 30.0 (src/DanceLab.Core/Profiles/RitualTracker.cs:100); тест HoldJustUnderHoldSec_NotCounted_AtHoldSec_Counted (tests/DanceLab.Core.Tests/RitualTrackerTests.cs:137); времена тестов через HoldSteps/TimeoutSteps (RitualTrackerTests.cs:28, 34); упоминание кадра 152/30 в тесте заморозки (RitualTrackerTests.cs:382); границы pregame-регрессии привязаны к константам ядра: RitualDemoLimitSec (MainWindow.cs:390-391) и RitualTimeoutLimitSec = TimeoutSec + GraceSec + 2.0 (MainWindow.cs:395), используются в Regression/PreGameRitualProfilesRegression.cs:48, 97, 123, 175.

## Неверно или неточно

T110u: «HoldSec 4 секунды вместо 0,5» - в сегодняшнем коде умолчание удержания 2.5: src/DanceLab.Core/Settings/TuningSettings.cs:18 (DefaultHoldSec = 2.5, комментарий «выбор владельца 20.12.2026»), конструктор RitualTracker по умолчанию берёт его (RitualTracker.cs:126), тесты ядра тоже (RitualTrackerTests.cs:25, RitualDemoTests.cs:25). Это последующее решение владельца, не потеря правки: комментарии в коде согласованы.
T110u: «ритуал стал длиться не меньше 13 секунд» - комментарий в коде: при умолчании 2,5 с ритуал длится 8,5 секунд (RitualTracker.cs:97-99).
T110u2: «DurationSec 15,8 секунды» и «LeaderHoldSec 4,5» - сегодня DurationSec = 11.3 при умолчании 2.5 (RitualLeader.cs:42, формула строки 59 даёт 1.4 + 3L при L = 3.0); метки отчёта 5.9/6.3/10.8/11.3 сместились (теперь 4.4/4.8/7.8/8.3). Сама формула привязки к удержанию подтверждена.
T110p: «выдержка остаётся 4 секунды» - StopPoseParams.HoldSec = TuningSettings.DefaultHoldSec = 2.5 (src/DanceLab.Core/Canonical/StopPoseTracker.cs:12), окно ставит tuning.HoldSec (MainWindow.cs:1113).

## Пропущено

T110u: «заполнение удержания показывается, как прежде» - дословно не проверял (утверждение об отсутствии изменений). Формула заполнения в ядре на месте (RitualTracker.cs:347), полоса ожидания начальной позы считается от HeldSec / tuning.HoldSec (AttemptFeature.cs:993).

Полный прогон: не запускался по брифу (сборка и тесты запрещены, код не менялся со времён независимого прогона критика партии 52).
