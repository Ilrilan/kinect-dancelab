# Критик, партия 55: второй контур фич, сделанных до рефакторинга

Смысл проверки: фичи были сделаны и проверены ведущим (первый контур) в день сдачи 19-21.12.2026, потом код прошёл рефакторинг (перенос по файлам), а вторым контуром их не проверяли. Критик по сегодняшнему коду (HEAD 40b7509) сверил существенные утверждения отчётов исполнителей и обещанное в текстах задач. Задачи: T110h, T110h3, T110m, T110m2, T110n. Отчёты исполнителей: T110-gesture.md.

Как проверял: только чтение кода и поиск по именам. Сборку и тесты критик не запускал: код не менялся с независимого прогона критика партии 52 (сборка без предупреждений и ошибок, тесты Core 597, View 899, Capture 57, Voice 10). Расход критика: 0,43 млн токенов, 14 вызовов, 7,0 минут.

Разбор различий ведущего (24.12.2026): Замечаний по коду нет. Все расхождения имён и чисел объясняются поздними задачами того же списка (переименование StillShoulder и StillWrist в StillOrigin и StillTip в T110af2, порог покачивания 12 градусов в T110m2, значения T110h3 вместо исходных T110h). Числа повтора правила головы на записи владельца «movements» закрыты прогонами по записи (прогон 129: 6 проверок без отказа). Живой прогон T110n ждёт владельца (T4).

## Отчёт критика, партия 55


Код: копия C:\work\dancelab-wt\crit55, HEAD 40b7509. Сборка и тесты по брифу не запускались (код не менялся с независимого прогона партии 52). Все пути ниже от корня копии.

### Подтверждено

T110h: 8 из 8.
1. One Euro фильтр луча: класс OneEuroFilter, src/DanceLab.Core/Gestures/RaySmoother.cs:12 - подтверждено.
2. Разворот азимута через 180: RaySmoother.cs:150-155 - подтверждено.
3. Константы StillDeadbandDeg, StillSpeedDegPerSec, StillHoldSec, StillMeanSec, SmoothMinCutoffHz, SmoothBeta, StillDeadbandM: GestureTracker.cs:233-254 - подтверждено (сегодняшние значения по T110h3: 0,3 / 12,0 / 0,30 / 1,5 / 0,3 / 0,15 / 0,02; исходные 5,0 и 0,02 из T110h заменены T110h3, как и обещано).
4. Признаки остановки в PointingState: сегодня Still, StillOrigin, StillTip (GestureTracker.cs:115, 118, 125, доки T110h3); в отчёте T110h имена StillShoulder/StillWrist - переименованы, смысл тот же (начало и конец луча точки остановки) - подтверждено с новым именем.
5. Успокоенные суставы наружу, первый кадр равен сырому, сброс ступеней при новом наведении и смене руки: GestureTracker.cs:637-675 - подтверждено.
6. Тесты GestureCalmTests.cs, тесты Calm_StillHandWithNoise_StepsSmallAndNearTrueSway, Calm_SlowDrift_StepsSmall, Calm_RealMove_TracksLagStepsAndSettles, Calm_PointingStart_FirstFrameEqualsRaw, Calm_StillFlag_FalseDuringTurnTrueAfterStop: tests/DanceLab.Core.Tests/GestureCalmTests.cs:203, 239, 267, 349, 376 - подтверждено.
7. Класс StillPointRegulator из отчёта T110h удалён в T110h3 (grep по src, tools, tests - нет), заменён StillPointDetector: RaySmoother.cs:422 - подтверждено как эволюция по T110h3.

T110h3: 9 из 9.
1. Полоса заморозки 0,3 вместо 5: StillDeadbandDeg = 0.3, GestureTracker.cs:233 - подтверждено.
2. SmoothBeta = 0.15: GestureTracker.cs:248 - подтверждено.
3. SmoothDerivativeCutoffHz = 0.25: GestureTracker.cs:251 - подтверждено.
4. StillDeadbandM = 0.02: GestureTracker.cs:254 - подтверждено.
5. OneEuroFilter(minCutoffHz, beta, derivativeCutoffHz): RaySmoother.cs:27, RaySmoother(...): 114, прокидывание в трекере: GestureTracker.cs:386 - подтверждено.
6. CursorFreeze(deadbandDeg, deadbandM) и формула выданное += (вход - выданное) * (d - deadband) / d, начало луча по полосе deadbandM: RaySmoother.cs:210, 269-281 - подтверждено.
7. StillPointDetector(speedDegPerSec, holdSec, meanSec): RaySmoother.cs:433, питание сглаженным до заморозки: GestureTracker.cs:665-666 - подтверждено.
8. Still и точка остановки не правят выданный луч: GestureTracker.cs:678-683, комментарий строки 680 - подтверждено.
9. Тесты 5 штук с новыми именами: GestureCalmTests.cs:203, 239, 267, 349, 376 - подтверждено.

T110m: 10 из 10.
1. HeadYawDeg: Types.cs:63 - подтверждено.
2. HeadPitchDeg: Types.cs:66 - подтверждено.
3. Публичный конструктор даёт NaN: Types.cs:46-49 - подтверждено.
4. WithHeadAngles(yawDeg, pitchDeg), тот же DeviceTimeUs и тот же объект Joints: Types.cs:73-76 - подтверждено.
5. NodPitchDeg = 12.0: GestureTracker.cs:298 - подтверждено.
6. ShakeYawDeg: в T110m было 15, сегодня 12.0 (GestureTracker.cs:301) - значение заменено T110m2 по его отчёту и тексту задачи - подтверждено с эволюцией.
7. HeadAnglesFreezeDeg 5.0 из T110m: сегодня константы нет (grep - нет), удалена в T110m2 вместе с заморозкой по расстоянию (GestureTracker.cs:804, комментарий) - подтверждено как история.
8. GestureDemo.NodByPitch и ShakeByYaw: GestureDemo.cs:162, 170 - подтверждено.
9. Попутная правка T110h3: потеря указывающей руки сбрасывает ступени успокоения (_smoother, _freeze, _stillDetector, _cursorCalm): GestureTracker.cs:604-619 - подтверждено.
10. Порог теста Still 0,50 с и новый файл GestureHeadAngleTests.cs: GestureCalmTests.cs:431 (stillBackSec - 2.0 <= 0.5, с той же оговоркой про абсолютное время, что в отчёте); GestureHeadAngleTests.cs существует, 14 тестов - подтверждено.

T110m2: 10 из 11 (одно не подтвердил, см. ниже).
1. HeadQuietRangeDeg = 14.0: GestureTracker.cs:308 - подтверждено.
2. HeadQuietWindowSec = 0.5: GestureTracker.cs:311 - подтверждено.
3. AngleGraceSec = 0.5: GestureTracker.cs:314, механизм NoteAnglesAbsent: 489-497 - подтверждено.
4. NodYawMovingDeg = 10.0: GestureTracker.cs:321 - подтверждено.
5. NodYawGateSec = 0.3: GestureTracker.cs:324 - подтверждено.
6. NodYawOffsetDeg = 15.0: GestureTracker.cs:327 - подтверждено.
7. ShakeYawDeg = 12.0: GestureTracker.cs:301 - подтверждено.
8. ShakeWindowSec = 1.4: GestureTracker.cs:292 - подтверждено.
9. База обновляется только при размахе окна не больше HeadQuietRangeDeg, заморозки по расстоянию нет: GestureTracker.cs:796-815 - подтверждено.
10. Тесты: FastTurn_BaseDoesNotFollow_OppositeShakeFires (154), TurnHeld_BaseCatchesUp_NodFires (187), TurnAndDip_NoPointing_NoNod (230), TurnAndDip_Pointing_OneNod (274), AnglesAbsent_02s_ArmingKept_ShakeFires (319), AnglesAbsent_07s_ArmingDropped_NoShake (367), SlowTurn_ThreeDegPerSec_FourSec_NoGestures (415), всего в классе 14 тестов - подтверждено.

T110n: 8 из 9 (одно не подтвердил, см. ниже).
1. EnableFace = true для Kinect в игре: PlayerSession.cs:115 - подтверждено.
2. internal static TryReadFaceAngles: PlayerSession.cs:195 - подтверждено.
3. Углы подставляются в позу игрока в TryGetUser: PlayerSession.cs:162-167 - подтверждено.
4. Правка S132/T132: углы читаются у игрока при любом числе людей, когда лицо привязано к телу (ветка faceBodyId): PlayerSession.cs:210-217, TryReadFaceBodyId: 241 - подтверждено.
5. Запасное правило «ровно один человек» для кадров без пометки лица: PlayerSession.cs:218-223 - подтверждено.
6. faceTracked как boxed true (tracked is not true): PlayerSession.cs:225 - подтверждено.
7. Углы как double, float, строки и отсев NaN: PlayerSession.cs:230, 259 плюс тесты AnglesAsFloats_AndAsStrings_True_SameValues (61), NanYaw_OrNanPitch_False_Zeros (101) в PlayerSessionFaceAnglesTests.cs - подтверждено.
8. Безоконный тест, 6 тестов с именами из отчёта: tests/DanceLab.View.Tests/PlayerSessionFaceAnglesTests.cs:53, 61, 73, 85, 101, 113 - подтверждено.

### Неверно или неточно

Пусто. Расхождения имён и значений (StillShoulder/StillWrist переименованы в StillOrigin/StillTip; ShakeYawDeg 15 стал 12 в T110m2; HeadAnglesFreezeDeg удалена в T110m2; константы T110h заменены T110h3) объясняются более поздними задачами из этого же списка и их отчётами, противоречий нет.

### Пропущено

- T110m2: числа реплея на записи владельца (кивков 7 в 26,3-47,0 с, покачиваний 9 в 47,0-81,9 с, ложных 0) и скрипт replay_head_rule.js: искал find tools -iname "*replay*" -o -iname "*head_rule*" - пусто; содержимое data/ по запрету не читаю, прогоны по брифу не проверяю - не подтвердил.
- T110n: пункт задачи «подтверждение живым прогоном владельца» - вне кода, не проверяемо; в отчёте исполнителя прямо сказано, что игру и окна не запускал, живой путь подтверждён только кодом и юнит-тестами.

Полный прогон: не запускался по брифу (сборка и тесты запрещены: код не менялся с независимого прогона критика партии 52 на этом же коде).
