# Критик, партия 56: второй контур фич, сделанных до рефакторинга

Смысл проверки: фичи были сделаны и проверены ведущим (первый контур) в день сдачи 19-21.12.2026, потом код прошёл рефакторинг (перенос по файлам), а вторым контуром их не проверяли. Критик по сегодняшнему коду (HEAD 40b7509) сверил существенные утверждения отчётов исполнителей и обещанное в текстах задач. Задачи: T110i, T110s, T110s2. Отчёты исполнителей: T110-scene-setup.md.

Как проверял: только чтение кода и поиск по именам. Сборку и тесты критик не запускал: код не менялся с независимого прогона критика партии 52 (сборка без предупреждений и ошибок, тесты Core 597, View 899, Capture 57, Voice 10). Расход критика: 1,46 млн токенов, 40 вызовов, 10,5 минут.

Разбор различий ведущего (24.12.2026): Обещанного текстами задач, чего нет в коде, не найдено. Расхождения: константа выдержки показа SceneSetupRayHoldSec снята, выдержка стала настройкой удержания (T110ae2, выбор владельца 20.12.2026, умолчание 2,5 секунды); минимизация решателя сегодня с аналитическими производными; надпись прохода стала «Круг N из 2» с местом (T110af3b); тестов приёма показа стало семь вместо шести (поздняя задача). Строки задач T110i, T110s2 в спеке с устаревшими числами ведущий сопроводил примечанием при закрытии.

## Отчёт критика, партия 56


Копия C:\work\dancelab-wt\crit56, HEAD 40b7509. Сборка и тесты не запускались (по брифу: код не менялся с независимого прогона критика партии 52). Проверка по именам и значениям в сегодняшнем коде; после рефакторинга код настройки сцены разложен по файлам (Features/SceneSetupFeature.cs, MainWindow.Solver.cs, MainWindow.Input.cs, SceneSetup/*.cs, PreGameChrome.SceneSetup.cs, Regression/*), имена в основном сохранены.

### Подтверждено

T110i: подтверждено 6 из 7 проверенных.
1. StillPointDetector в src/DanceLab.Core/Gestures/RaySmoother.cs:422; окно среднего точки остановки считается от начала остановки через _lowSpeedSince и не длиннее _meanSec: RaySmoother.cs:479-485.
2. Направление точки остановки - среднее по кадрам остановки; начало и длина луча - текущие сглаженные значения кадра (правка T110i4): RaySmoother.cs:414-419, 478-502 (история хранит только азимут/угол, в StillDetection отдаются origin и lengthM кадра, строка 502).
3. Тест Calm_StillAnchor_AveragedFromStopStart: tests/DanceLab.Core.Tests/GestureCalmTests.cs:452-500; поворот 30 градусов за 1 с (460-475), кадр проверки 2,8 с как 0,3 с до Still плюс 0,5 с удержания (453-458, 480), допуск 1,0 градуса (497).
4. Тест правки T110i4 переименован: было Calm_StillAnchor_ShoulderIsCurrentAfterJump, стало Calm_StillAnchor_OriginIsCurrentAfterJump (GestureCalmTests.cs:503); скачок начала луча на 1,5 м, 0,8 с после остановки, допуск 0,02 м (508-509, 540-548). Смысл тот же.
5. Удалены SceneSetupRaySpreadDegMax, sceneSetupHoldDir, SceneSetupAngleDeg: grep по src, tools, tests - 0 попаданий по всем трём именам.
6. StartSceneSetup сбрасывает трекер и часы: tools/player_trial/Features/SceneSetupFeature.cs:158-161 (sceneSetupTracker.Reset(), sceneSetupClock = 0.0, комментарий T110i2 о наследованной остановке).

T110s: подтверждено 6 из 7 проверенных.
1. src/DanceLab.Core/Scene/ScreenAim.cs:7: public readonly record struct ScreenAim(double U, double V, AimRay Ray); namespace DanceLab.Core.Scene.
2. ScreenSolver.SolveByTargets(IReadOnlyList<ScreenAim> aims, double diagonalIn, ScreenPlane? start): src/DanceLab.Core/Scene/ScreenSolver.cs:81.
3. ResidualM(ScreenPlane, ScreenAim): расстояние от plane.Point(U, V) до луча, направление нормализуется, нулевое - расстояние до начала луча: ScreenSolver.cs:112-122, 277-284.
4. Валидация контракта: MinAimCount = 5 (67), MinDistinctPoints = 3 (70), три точки на одной прямой отсеиваются (CollinearEpsilon 64, TargetsDetermineScreen 136-190), иначе (null, NaN, Ok false) (100-103); Ok при сходимости и MeanResidualM не больше MaxResidualM 0,25 (36, 269); старт по умолчанию центр (0; 1,2; 0) и нулевые углы (125).
5. Общая процедура минимизации Minimize с демпфированием: ScreenSolver.cs:199-270, ею пользуется SolveByTargets (109); кламп PitchDeg в пределах PitchLimitDeg ±10 (41, 232). Оговорка по производным в «Неверно или неточно» п.2.
6. 12 тестов «Решатель по точкам» в tests/DanceLab.Core.Tests/SceneTests.cs: 12 методов с именами ByTargets_ и _ResidualM_ (grep), например ScreenSolverByTargets_SwappedTargets_FailsWithBigResidual (264), ScreenSolver_ResidualM_ExactAim_IsZero (292), ScreenSolver_ResidualM_ParallelShiftedRay_IsShiftDistance (304); проверка через MaxResidualM (286-287).
7. Прежний Solve по углам и ScreenCorner оставались до T110s2 и сегодня удалены (это же обещание T110s2): публичные методы ScreenSolver только SolveByTargets (81) и ResidualM (113); файла ScreenCorner.cs нет; SceneTests.cs:110-111 - комментарий об удалении тестов по углам вместе с Solve и ScreenCorner.

T110s2: подтверждено 10 из 10 проверенных.
1. Этапы: enum SceneSetupStage в tools/player_trial/SceneSetup/SceneSetupStage.cs:10-25: Diagonal, Ready, Place, Points, Retry, AccuracyLow, Done; из отчёта на месте Diagonal/Ready/Points/Retry/AccuracyLow/Done, добавлен Place (задел S128/T110af3b); PreGameChrome.SceneSetupStep существует (PreGameChrome.SceneSetup.cs:36, 52); старых ReadyLeft/ReadyRight/CornersLeft/CornersRight/Check нет (grep по src, tools, tests - 0).
2. SceneSetupTargets: tools/player_trial/MainWindow.cs:645-648, ровно (0.5,0.5), (0.15,0.85), (0.85,0.85), (0.85,0.15), (0.15,0.15).
3. SceneSetupHoldDriftDeg = 3.0 (MainWindow.cs:654) и SceneSetupPauseSec = 4.0 (MainWindow.cs:668).
4. Предел кругов: SetupMaxRounds = 2 (MainWindow.cs:661) - известное расхождение спеки SceneSetupMaxPasses 4 из примечания брифа, не расхождение отчёта.
5. Класс приёма tools/player_trial/SceneSetupShowAccept.cs:16: удержание копится только при Still (66-72), в начале запоминается направление точки остановки (81-82), дрейф больше допуска - счёт заново (87-91), приём через NeedHoldSec (93-104), следующий показ ждёт сдвига руки (55-58, 76-79), Reset (46-52), Progress для кольца (40); окно держит порог из настроек (MainWindow.cs:638, 738).
6. Решатель от действующего экрана: SolveSceneSetup зовёт ScreenSolver.SolveByTargets(sceneSetupAims, diagonal, sceneSetupActing) - tools/player_trial/MainWindow.Solver.cs:55-58; acting = scene.Screen ?? scene.AssumedScreen() - SceneSetupFeature.cs:231; образец показа new ScreenAim(u, v, new AimRay(pointing.StillOrigin, (pointing.StillTip - pointing.StillOrigin).Normalized())) - SceneSetupFeature.cs:599-601 (имена StillOrigin/StillTip вместо StillShoulder/StillWrist, смысл тот же).
7. Удаление углового пути: подтверждено пунктом 7 T110s выше; в SceneTests.cs хелперов ExactAims/OwnerTripod нет (ExactAims остался только в новом позднем tests/DanceLab.Core.Tests/SceneSolverMixedTests.cs:52,101,166).
8. Хром: кружки 24 px (PreGameChrome.cs:1383-1384), кольцо 48 px, наружный диаметр вдвое больше кружка (PreGameChrome.SceneSetup.cs:469-470, 493), верхняя полоса 0,12 высоты (434), слой точек поверх площади rows 0-5 (PreGameChrome.cs:1396-1402), счётчик «N из 5» (SceneSetup.cs:131-138), строка круга SetSceneSetupPassLine (140-145), кольцо SetSceneSetupHold (148-152).
9. Курсор спрятан на шаге показов: tools/player_trial/MainWindow.Input.cs:84-104 (pointsStep даёт screenPlane = null, gestures.Step получает пустую плоскость, комментарий «курсор спрятан: шаг показов настройки (S112, T110s2)», строка 85); снимок scene-setup в перечне снимков Program.cs:455.
10. Тесты и регрессия: tests/DanceLab.View.Tests/SceneSetupShowAcceptTests.cs - 7 фактов, шесть из отчёта на месте (Feed_HoldAccumulatesOnlyWhileStill 29, Feed_DriftOverThreeDegrees_RestartsHold 54, Feed_AcceptsExactlyAfterFourSeconds 90, Feed_NextShowWaitsForHandMove 110, Reset_AllowsImmediateHold 131, AngleDeg_BetweenDirections 166); GestureHeadTests.cs:267-273: на Points вопроса нет, на Done только «да»; тесты раскладки: LayoutFitsSceneSetupTests.cs (scene-setup в 61, 79), каталог LayoutFitsCatalogData.cs:145-150; регрессия pregame в tools/player_trial/Regression/PreGameSceneSetupPointsRegression.cs, Answers, Accuracy, Entry, Exit; хелперы SetupDrivePass/SetupWaitPause/SetupEnterPoints (PreGameSceneDemos.cs:15-16, 36 и вызовы); шаги «Не получилось» и «Точность низка»: Retry - MainWindow.Solver.cs:92-100 («Кивните: показать точки ещё раз», «Отклонение N см»), AccuracyLow - 178-186 («Точность низка (N см)», «Повторить настройку», «Сохранить как есть»), «Сцена настроена» с WithCheck и SaveScene (157-166); протокол пишет принятые точки: SceneSetupFeature.cs:614-619 (SayDebug: круг, место, точка N из 5, направление азимут/угол в градусах) и journal Note 621-626, итоги круга Solver.cs:66-70, 142-144, «Принято» и SystemSounds.Asterisk (627-629).

### Неверно или неточно

1. Задачи T110i и T110s2: SceneSetupRayHoldSec (в тексте T110i - 0,5 с, в T110s2 - 4,0 с). Сегодня константы нет: в коде только комментарий об удалении «прежняя константа SceneSetupRayHoldSec удалена» (MainWindow.cs:650-653); порог приёма показа теперь TuningSettings.DefaultHoldSec = 2,5 (src/DanceLab.Core/Settings/TuningSettings.cs:18, «выбор владельца 20.12.2026»), окно меняет его на лету (SceneSetupShowAccept.cs:18-32). Устарело из-за поздних задач T110s2 и T110ae2; на день сдачи отчёта значение 4,0 было верным.
2. Задача T110s: Minimize названа «Гаусс-Ньютон с численными производными» - сегодня «демпфированный Ньютон с аналитическими производными» (ScreenSolver.cs:192-193). Демпфирование, лимит итераций и кламп ±10 на месте (41, 199-270); замена якобиана сделана поздней правкой.
3. Задача T110s2: строка «Проход K из 4» - сегодня «Круг N из 2 · место» (SceneSetupFeature.cs:342, PreGameChrome.SceneSetup.cs:44, 139-145), четыре прохода заменены двумя кругами по трём местам (T110af3b); на день сдачи отчёта верно.
4. Задача T110s2: «новый SceneSetupShowAcceptTests.cs (6 тестов)» - сегодня 7 фактов; седьмой NeedHoldSec_ChangedOnTheFly_KeepsAccumulatedSeconds (SceneSetupShowAcceptTests.cs:147) добавлен поздней задачей T110ae2, шесть из отчёта на месте.

### Пропущено

Нет. Все сущности, обещанные текстами задач, нашлись в коде: приём по Still с удержанием и направлением точки остановки, итеративная калибровка по пяти точкам с кругами и поправками, ScreenAim, SolveByTargets, ResidualM, тесты решателя по точкам, удаление показа по углам вместе с Solve и ScreenCorner, кольцо заполнения и дрейф 3 градуса, шаги «Не получилось» и «Точность низка», спрятанный курсор, снимок scene-setup, тесты раскладки, регрессия, протокол с принятыми точками. Имя SceneSetupMaxPasses 4 из текста T110s2 в коде называется SetupMaxRounds и равно 2 - известное расхождение из примечания брифа, в «пропущенное» не записано.

Полный прогон: не выполнялся, сборка и тесты по брифу запрещены (код не менялся с независимого прогона критика партии 52: Core 597, View 899, Capture 57, Voice 10 - все прошли).
