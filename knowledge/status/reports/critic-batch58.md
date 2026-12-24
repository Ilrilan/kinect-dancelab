# Критик, партия 58: второй контур фич, сделанных до рефакторинга

Смысл проверки: фичи были сделаны и проверены ведущим (первый контур) в день сдачи 19-21.12.2026, потом код прошёл рефакторинг (перенос по файлам), а вторым контуром их не проверяли. Критик по сегодняшнему коду (HEAD 40b7509) сверил существенные утверждения отчётов исполнителей и обещанное в текстах задач. Задачи: T110af1, T110af3 (части T110af3a, T110af3b, T110af3c), T110af4, T110af5. Отчёты исполнителей: T110af1-pointing-ray.md, T110af3a-chrome.md, T110af3b-window.md, T110af3c-regress.md.

Как проверял: только чтение кода и поиск по именам. Сборку и тесты критик не запускал: код не менялся с независимого прогона критика партии 52 (сборка без предупреждений и ошибок, тесты Core 597, View 899, Capture 57, Voice 10). Расход критика: 0,66 млн токенов, 25 вызовов, 9,1 минуты.

Разбор различий ведущего (24.12.2026): Пропущенного нет. Единственное расхождение T110af1 не ошибка отчёта: переходные свойства PointingState сняты задачей T110af2, сданной позже на этом же коде.

## Отчёт критика, партия 58


Копия: C:\work\dancelab-wt\crit58 (HEAD 40b7509). Сборка и тесты не запускались - запрет брифа; на этом же коде прошёл независимый прогон партии 52.

### Подтверждено

T110af1: 9 из 10.
- EyeForwardM = 0.10, EyeSideM = 0.033 - src/DanceLab.Core/Gestures/PointingRay.cs:15,18.
- Вырожденные случаи, порог 1e-6, fwd (0,0,-1) - PointingRay.cs:20,24-26.
- PointingState Origin/Tip/StillOrigin/StillTip/RawOrigin/RawTip - GestureTracker.cs:103,109,118,125,132,139; конструкторы с параметрами origin/tip - GestureTracker.cs:24-72.
- GestureMath.FromScreen(x, y, screen, origin) - GestureMath.cs:41.
- GestureDemo.Eye() - GestureDemo.cs:63; PointAt(x, y, width, height, double shiftXM = 0.0) - GestureDemo.cs:79-81.
- Переименования RaySmoother (AnchorOrigin) - RaySmoother.cs:389,403; читаются трекером (GestureTracker.cs:687-688) и тестами (GestureCalmTests.cs:547-551).
- PointingRayTests.cs: OwnerRecording_PointingRay_SolverConverges - PointingRayTests.cs:304-305; Xunit.SkippableFact в DanceLab.Core.Tests.csproj:10; [SkippableFact] в тестах (SceneHeightTests.cs:140).
- PointingRayExperiment.cs удалён - ls: No such file or directory.
- One Euro по азимуту/углу/точке глаз/длине луча - GestureTracker.cs:216,244-250,681-692 (Origin + DirectionVector(AzimuthDeg, ElevationDeg) * LengthM).

T110af3a: 10 из 10.
- SceneStore.FormatVersion = 2 - SceneStore.cs:23; legacyV1 в ParseSettings - SceneStore.cs:110,116,130,137-161.
- Тест Store_FormatVersion1_ScreenCheckErrorAndDatesNotRead - SceneTests.cs:525.
- SceneSetupStep.Place между Ready и Points - PreGameChrome.Scene.cs:32-59 (Ready:38, Place:44, Points:48; enum перенесён из PreGameChrome.cs в PreGameChrome.Scene.cs при рефакторинге, смысл тот же).
- SetSceneSetupPlaceHint(string title, string remaining) - PreGameChrome.SceneSetup.cs:202.
- Геттеры SceneSetupPlaceTitleText / SceneSetupPlaceRemainingText - PreGameChrome.SceneSetup.cs:210,212.
- Поля sceneSetupPlacePanel, sceneSetupLowInstructions - PreGameChrome.cs:356,376; пересадка панели в поле содержания - PreGameChrome.SceneSetup.cs:265-271.
- Три строки инструкции AccuracyLow - PreGameChrome.cs:383-385 («Кивок - повторить настройку», «Покачивание головой - сохранить как есть», «Можно голосом: „да“ или „нет“»).
- Тест SceneSetupScreen_Place_NoBand_PlaceHintInField - LayoutBandSceneTests.cs:346.
- Тест SceneSetupScreen_AccuracyLow_TwoBandButtons - LayoutBandSceneTests.cs:415.

T110af3b: 10 из 10.
- SetupPlaceShiftM = 0.40, SetupPlaceHysteresisM = 0.10 - перенесены при рефакторинге в SceneSetupZoneRule.cs:15,19.
- SetupPlaceSettleSec = 1.0 - MainWindow.cs:658, используется SceneSetupFeature.cs:294.
- SetupMaxRounds = 2 - MainWindow.cs:661.
- AccuracyLowNodDelaySec = 1.5 - MainWindow.cs:665.
- Зоны входа/приёма (лево ≥ 0,40 / ≥ 0,30; право ≤ −0,40 / ≤ −0,30; центр ≤ 0,30 / ≤ 0,40) - SceneSetupZoneRule.cs:28-30,40-41; обёртки SceneSetupZoneEnter / SceneSetupZoneAccept - SceneSetupFeature.cs:402,407.
- Перечисление SceneSetupPlace (Center/Left/Right) - SceneSetupPlace.cs:1,9 (вынесено в отдельный файл); поле sceneSetupPlace - SceneSetupFeature.cs:437.
- StepSceneSetupPlace() - SceneSetupFeature.cs:280.
- SceneSetupPlayerPosition() / SceneSetupPlayerOffset() - SceneSetupFeature.cs:358,383.
- Заметки журнала «решатель: круг…», «место: круг…», «точка принята…» - MainWindow.Solver.cs:60, SceneSetupFeature.cs:296,621 (journal?.Note).
- Состояние scene-setup-place - Program.cs:455 (список состояний снимков), case в MainWindow.Startup.cs:480.

T110af3c: 10 из 10.
- Поле sceneSetupPassesDone удалено - grep по src/tools/tests: 0 вхождений.
- Резерв центра при пустых пробах через SceneSetupPlayerPosition() - MainWindow.Solver.cs:135.
- GestureHintArmOnly («Рука: наведите на кнопку») - перенесён при рефакторинге в GestureHints.cs:50, читается StatusTexts.cs:37 и StatusTextsTests.cs:33.
- Тест SceneSetupScreen_Place_ArmOnlyHint_PointsEmpty - LayoutBandSceneTests.cs:383.
- Геттер SceneSetupPointLineText - PreGameChrome.SceneSetup.cs:214, читается регрессией (PreGameSceneSetupPointsRegression.cs:119,132,143).
- setupSoftShiftPx = 0.14 - PreGameSceneSetupAccuracyRegression.cs:59.
- Тест SceneSetupScreen_AccuracyLow_NoPointsCounterOrHint - LayoutBandSceneTests.cs:446.
- Шаг «Круг N из 2» вместо «Проход K из 4» - SceneSetupFeature.cs:342 (SceneSetupPassLine → SceneSetupTexts.PassLine).
- Кивок рано и поздно - PreGameSceneSetupAccuracyRegression.cs:187-205 (комментарий про AccuracyLowNodDelaySec 1,5 с; DriveGestures(GestureDemo.Nod(-0.10), 15) дважды).
- Голос «да»/«нет» и покачивание - PreGameSceneSetupAnswersRegression.cs:110-115,135-140 (VoiceFixturePath + FeedFixture), :55-56 (Shake).

T110af4: 5 из 5.
- Инструкция три строки - PreGameChrome.cs:383-385.
- Кнопки как цели жеста - тест SceneSetupScreen_AccuracyLow_TwoBandButtons, LayoutBandSceneTests.cs:415.
- Задержка кивка без выбранной кнопки - SceneSetupAccuracyLowNodAllowed() - SceneSetupFeature.cs:419-423 (от sceneSetupAccuracyLowOpenedAt, константа 1.5 - MainWindow.cs:665); проверка в обработчике кивка - MainWindow.Input.cs:496.
- Шаги регрессии: кивок рано и поздно - PreGameSceneSetupAccuracyRegression.cs:187-205.
- Шаги регрессии: покачивание и голос - PreGameSceneSetupAnswersRegression.cs:55-56,110-140.

T110af5 (часть «критик», обещания строк 164-165 спеки): подтверждено по сегодняшнему коду - шаг Place, зоны и выдержка, приём только в зоне, круги максимум два (SetupMaxRounds = 2, MainWindow.cs:661), итог после места Right (MainWindow.Solver.cs:145-162: при Right SaveScene, иначе следующий круг или AccuracyLow - :178-180), SceneStore v2, заметки журнала, состояние scene-setup-place (Program.cs:455, MainWindow.Startup.cs:480), снимок scene-setup-low (MainWindow.Startup.cs:500, Program.cs:684), регрессия pregame с тремя местами и двумя кругами (PreGameSceneSetupAccuracyRegression.cs, PreGameSceneSetupAnswersRegression.cs).

### Неверно или неточно

T110af1: переходные свойства Shoulder/Wrist/StillShoulder/StillWrist/RawShoulder/RawWrist в сегодняшнем коде отсутствуют: grep «public Vec3 (Shoulder|Wrist|StillShoulder|StillWrist|RawShoulder|RawWrist)» по src/DanceLab.Core/Gestures/GestureTracker.cs - 0 вхождений; PointingState (GestureTracker.cs:95-159) содержит только Origin/Tip/StillOrigin/StillTip/RawOrigin/RawTip, тесты на новых именах (GestureCalmTests.cs:721-754, RawOrigin/RawTip). Это не ошибка отчёта на день сдачи: удаление переходных свойств - последующая задача T110af2 по спеке (specs/player/trial-scene-change.md:167), выполненная после партии на этом же коде (прогон партии 52 зелёный). Для сегодняшнего кода утверждение неверно, но ожидаемо по спеке.

### Пропущено

Ничего: все обещанные в текстах задач T110af1, T110af3, T110af4 элементы найдены в сегодняшнем коде (с учётом переноса файлов при рефакторинге 21-24.12).

Полный прогон: dotnet build / dotnet test не запускались (запрещены брифом); независимый прогон на этом же коде - партия 52: сборка 0/0, Core 597, View 899, Capture 57, Voice 10.
