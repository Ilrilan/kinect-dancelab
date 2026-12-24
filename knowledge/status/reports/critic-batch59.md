# Критик, партия 59: второй контур фич, сделанных до рефакторинга

Смысл проверки: фичи были сделаны и проверены ведущим (первый контур) в день сдачи 19-21.12.2026, потом код прошёл рефакторинг (перенос по файлам), а вторым контуром их не проверяли. Критик по сегодняшнему коду (HEAD 40b7509) сверил существенные утверждения отчётов исполнителей и обещанное в текстах задач. Задачи: T110ah1, T110ai1 (закрывает T110ah3 и T110ai2 в части критика). Отчёты исполнителей: T110ah1-core.md, T110ai1-journal.md.

Как проверял: только чтение кода и поиск по именам. Сборку и тесты критик не запускал: код не менялся с независимого прогона критика партии 52 (сборка без предупреждений и ошибок, тесты Core 597, View 899, Capture 57, Voice 10). Расход критика: 0,46 млн токенов, 29 вызовов, 6,2 минуты.

Разбор различий ведущего (24.12.2026): По обеим задачам 10 из 10 утверждений, неверно или неточно: пусто, пропущено: пусто. Часть имён после рефакторинга переехала в GestureController.cs, Input/GestureInput.cs, MainWindow.Journal.cs и Regression/, смысл сохранён.

## Отчёт критика, партия 59


Копия C:\work\dancelab-wt\crit59, HEAD 40b7509. Сборка и тесты не запускались: по брифу код не менялся с независимого прогона критика партии 52 (сборка без ошибок и предупреждений, тесты Core 597, View 899, Capture 57, Voice 10 закрыты им). Проверка - поиском имён по src, tools, tests и чтением строк кода.

## Подтверждено

### T110ah1: 10 из 10

1. Константы SideArmMinDeg = 45.0 и SideArmMaxDeg = 115.0 - src/DanceLab.Core/Gestures/GestureTracker.cs:351,354.
2. SideArmReachMinM = ReachMinM (= 0.45, GestureTracker.cs:202), SideArmOutMin = 0.5, SideArmRestDeg = 35.0, SideArmSettleSec = 0.3 - GestureTracker.cs:357,366,369,372.
3. PointingState: bool SideArmOut (строка 155), int SideArmConfirmCount (158), полный конструктор 14 параметров (69), прежний 12-параметрический в цепочке с (false, 0) (59-60) - src/DanceLab.Core/Gestures/GestureTracker.cs.
4. Правило: Hand None - SideArmOut ложь и окно сброшено (706, 742-744); подтверждение при непрерывном SideArmOut >= SideArmSettleSec - Epsilon и признаке «была опущена» (угол < SideArmRestDeg), после засчёта признак снят (721-740); признак взводится при начале наведения и смене руки по handPrev (601, 709-713); Reset() обнуляет счётчик, окно и признак в исходное «опущена» (436, 466-468); помощник SideArmOut - доля бокового направления, пороги нулевого вектора 1e-6 (1005-1033).
5. Захват handPrev одной строкой перед существующим присваиванием - GestureTracker.cs:601 (использование 709).
6. GestureDemo.WithSideArm(pose, deg): копия позы с сохранением DeviceTimeUs (строка 215), ShoulderLeft не трогается (ветка default), ElbowLeft/WristLeft/HandLeft/HandTipLeft/ThumbLeft на одном луче из плеча под углом deg от вертикали, длины UpperArmM 0.30 (строка 19), ArmM 0.56 (23), кисть +0.08/+0.05/+0.14 - src/DanceLab.Core/Gestures/GestureDemo.cs:183-216.
7. tests/DanceLab.Core.Tests/GestureSideArmTests.cs существует, 10 фактов (9 исходных + SideArm_BackAndSlightlyOut_NotOut из дополнения первого контура, строка 174) - строки 41, 76, 92, 120, 137, 154, 174, 196, 214, 230.
8. Тест-помощник DriveToConfirm ведёт кадры 0..PointingFrame+SettleFrames включительно (цикл до 17, PointingFrame 8 + SettleFrames 9) - GestureSideArmTests.cs:35-38, 255-265.
9. Тик 1/30 с, окно 1320x780, указывающая правая рука в центр (660, 390) - GestureSideArmTests.cs:23-32.
10. Факт SideArm_BackAndSlightlyOut_NotOut: LeftWristAt(SideArmPose(0.0), 0.15, -0.10, 0.42), 20 кадров, ожидания Hand = Right, SideArmOut ложь, счётчик 0 - GestureSideArmTests.cs:173-193 (LeftWristAt на 280-287).

### T110ai1: 10 из 10

1. SessionJournal.Heartbeat возвращает bool: false при выключенном журнале или когда секунда не прошла, true после записи строки sensor - tools/player_trial/SessionJournal.cs:264-280.
2. Тест Heartbeat_ReturnsTrueOnlyWhenLineWritten: первый вызов true и строка, сразу после false и без строки, через секунду true и строка - tests/DanceLab.View.Tests/SessionJournalTests.cs:264-277.
3. JournalCursor(): пиксели и доли окна, «цель …»/«цели нет», «целей N» по HaloBounds.Count, скрытый - «курсор скрыт, целей 0» - tools/player_trial/GestureController.cs:666-680 (после рефакторинга живёт в GestureController.cs вместо MainWindow.cs, имя сохранено).
4. JournalHead(): «голова наклон A°, поворот B°», формат 0.0, инвариантная культура (CultureInfo.InvariantCulture), при NaN - «голова: углов нет» - GestureController.cs:684-694.
5. Наблюдатель hover: journal?.Watch("hover", HoverWatch, "курсор жеста") в AttachJournal, HoverWatch возвращает подпись выбранной цели или «нет» - GestureController.cs:157-161, 718-721.
6. Строки ввода с «; JournalCursor(); JournalHead()»: shake - tools/player_trial/Input/GestureInput.cs:46, nod - GestureInput.cs:59 (после рефакторинга переехали из окна в Input/GestureInput.cs), activate - tools/player_trial/MainWindow.Input.cs:654-656.
7. Такт sensor: вступление «кадров/с …, людей N» в JournalSensor - tools/player_trial/MainWindow.Journal.cs:102-125; часть курсора с «, пикс X,Y» и «цель …»/«цели нет» - GestureController.cs:631-641; часть головы с размахом «наклон A…B, поворот C…D», «, без углов K кадров», «голова: положение головы, углов лица нет», опущена, если кадров с человеком не было - GestureController.cs:646-661; накопители сбрасываются только при Heartbeat == true - 616-625; размах копится только из пробы тика JournalSampleHeadTick, ставится в Step после кадра трекера, человек по LastPointing этого Step, проба потребляется на тике - GestureController.cs:240, 599-615, 708-714.
8. JournalRememberPose вызывается в начале Step до обработчиков жестов (обработчики зовутся из Step) - GestureController.cs:225, 698-702.
9. Шаг 3b регрессии: только при --journal, поза startPointing.WithHeadAngles(3.0, 4.0), удержание >= 1.3 с по системным часам через MainWindow.WaitFor, после ожидания снята; правка первого контура DriveGestures(startPointing, 10) сразу после снятия позы; проверки по журналу: строка sensor с «курсор», «цель Старт», «голова: углы лица» и строка state hover - tools/player_trial/Regression/PreGameRecordCardGesturesRegression.cs:66-106.
10. ReadJournalLines: internal static, FileShare.ReadWrite - tools/player_trial/MainWindow.Journal.cs:139-156; используется в шаге 3b (PreGameRecordCardGesturesRegression.cs:89,134) и в последнем шаге (PreGameRegression.cs:833,897); последний шаг: строка input activate с «курсор» и «цель Старт» (PreGameRegression.cs:855-856, assert 868-869), строгая проверка «нет необъяснённых смен» сохранена (870-871), справка «журнал: строк N, необъяснённых смен M, наведений H» с подсчётом наведений по parsed.Kind == "state" && parsed.What == "hover" (правка первого контура) - PreGameRegression.cs:838-853, 872-874.

## Неверно или неточно

Пусто. Все проверенные утверждения обеих задач совпадают с сегодняшним кодом; расхождение только в размещении после рефакторинга (MainWindow.cs разложен на GestureController.cs, Input/GestureInput.cs, MainWindow.Journal.cs, Regression/*), имена и смысл сохранены.

## Пропущено

Пусто. По текстам задач обещанное найдено: T110ah1 - SideArmOut, SideArmConfirmCount, константы, правило, WithSideArm, GestureSideArmTests; T110ai1 - Heartbeat с возвратом и тест, JournalCursor, JournalHead, строки ввода жестов, наблюдатель hover, такт sensor с головой, шаг 3b, дополнение последнего шага регрессии.

Полный прогон: не запускался (запрет брифа; тот же код уже прогнан критиком партии 52).
