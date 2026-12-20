# T110af факты: луч плечо → запястье

Дата: 2026-12-20. Explorer, только чтение. Бюджет: перечисленные брифом файлы.

## Подтверждено

### 1. Спеки: луч руки «плечо → запястье»

specs/player/trial-scene.md:
- :5 (слово владельца в шапке) «Луч должен быть целой рукой от плеча до запястья конечно».
- :21 S112 полная настройка: «…по очереди показывает вытянутой рукой (луч от плеча до запястья) на точки…»; там же «запоминаются направление и плечо точки остановки».
- :25 S114 быстрая проверка: дословно «плечо/запястье» не содержит; приём тот же: «показ принимается той же остановленной… рукой, что и в полной настройке».
- :27 S115 курсор по сцене: «Курсор жеста идёт по лучу руки на плоскость экрана» (без слов «плечо→запястье»; конкретизация в trial-gesture-menu.md:278).
- :117 контракт AimRay(Vec3 Origin, Vec3 Direction): «луч руки: плечо и направление на запястье (единичное)».
- :176 тест решателя (S112): «игрок с плечом (0,1; 1,35; 2,7) показывает точные лучи из плеча на пять точек калибровки».
- :182 «PointingState получает Vec3 Shoulder и Vec3 Wrist в системе сенсора (плечо и запястье указывающей руки, на кадре)».
- :184 GestureMath.FromScreen: «луч AimRay из плеча в точку экрана».
- :185 демо-рука: «правая рука демо-человека направлена лучом из плеча в точку экрана» (GestureDemo.PointAt(x, y, …)).
- :193 полная настройка (окно): «запоминаются направление и плечо точки остановки вместе с долями точки (ScreenAim)».
- :213 T109r: «PointingState с плечом и запястьем»; :227 T110h4: «наружу выдаются сырые плечо и запястье указывающей руки (RawShoulder, RawWrist)»; :231 T110i: «запоминаются плечо и направление точки остановки».

specs/player/trial-gesture-menu.md:
- :68 «Направление руки (углы плечо → запястье относительно направления на экран)».
- :107 PointElevMinRad «угол плечо → запястье над горизонтом не ниже»; :109 ReachMinM «плечо → запястье не короче»; :110 ForwardMinM «запястье ближе к сенсору, чем плечо».
- :114-:120 One Euro по «азимуту и углу над горизонтом, плечу и длине руки»; :134 StillDeadbandM «плечо ушло от выданного дальше этого».
- :198-:199 PersonVisible и направленность: «угол вектора плечо → запястье над горизонтом… длина этого вектора не меньше ReachMinM… запястье ближе к сенсору, чем плечо».
- :202 «d от плеча указывающей руки до центра экрана…, v от плеча до запястья».
- :204 спокойный курсор: «сырой луч плечо → запястье…»; выдаются «успокоенное плечо и запястье… восстановленное по выданному направлению и сглаженной длине руки»; «StillShoulder и StillWrist — луч точки остановки (плечо и запястье точки остановки)»; RawShoulder/RawWrist.
- :210 GestureDemo.PointAt: «правая рука длиной 0.56 направлена лучом из плеча в точку экрана»; :226 тесты «StillShoulder → StillWrist смотрит не дальше 0,50 градуса…»; :227 «RawShoulder и RawWrist равны суставам позы кадра».
- :278 курсор меню (S115): «положение считается по лучу руки GestureMath.ToScreen(AimRay, ScreenPlane, …) из Pointing.Shoulder и Pointing.Wrist».

specs/player/trial-gesture-targets.md:
- :36 «луч от плеча до запястья 0,33 роста, около 61 сантиметра» (пропорции тела).

specs/player/trial-layout-gesture.md: :8, :80, :83 — только «рука ниже/выше плеча» (эргономика раскладки), луч не задают.
specs/player/trial-replay.md: :80 раздел «Спокойный курсор по записи владельца „pointing“ (T111c)»; :82 «отставание выданного направления от сырого луча (RawShoulder → RawWrist) не больше 5,0 градуса по 90-му процентилю»; :88-:89 прогон --regress capture на записи 20261219-173636_kinect_pointing.

### 2. Суставы
- JointOrigin — src/DanceLab.Core/Reconstruction/Types.cs:7-19: Measured («измерен трекером и признан надёжным»), Reconstructed («достроен по опоре»), Extrapolated («удержан или продолжен»), Invalid («Нет данных», confidence 0 — Types.cs:19, :40). Метки Inferred нет.
- GestureTracker читает по имени: src/DanceLab.Core/Gestures/GestureTracker.cs:466-472 — Find("Head"), Find("ShoulderLeft"/"ShoulderRight"), Find("ElbowLeft"/"ElbowRight"), Find("WristLeft"/"WristRight"); человек есть, если все семь найдены и Origin != JointOrigin.Invalid (:473-:478).
- HandTipLeft/Right: строка "HandTip" в Types.cs, PoseReconstructor.cs, KinectPoseSource.cs — 0 вхождений (grep). В спеке есть: specs/core/canonical-pose.md:68 «Kinect v2 (JointType, 25): … Shoulder/Elbow/Wrist/Hand Left и Right, … SpineShoulder, HandTip и Thumb Left и Right»; у Nuitrack (:70) — «Fingertip». Kinect-провайдер кладёт все суставы перебором без списка имён (KinectPoseSource.cs:283 joints.Add(new RawJoint(kv.Key.ToString(), …))), то есть HandTip приходит в сырых суставах, но код жестов его не читает.
- Kinect-провайдер суставы не фильтрует: KinectPoseSource.cs:196-203 StateName переводит TrackingState.Tracked и TrackingState.Inferred в строки — сохраняются оба.
- Head, Neck, SpineShoulder в списке Kinect есть (canonical-pose.md:68); GestureTracker из них читает только Head (:466), Neck/SpineShoulder не читает.

### 3. Код: места чтения Shoulder/Wrist и построения луча
- tools/player_trial/GestureController.cs:298-310 — курсор меню (S115): CursorFromRay: new AimRay(pointing.Shoulder, (pointing.Wrist - pointing.Shoulder).Normalized()) (:300), GestureMath.ToScreen (:301); пересечения нет — последняя точка или центр окна (:309).
- tools/player_trial/MainWindow.cs:7942-8002 — быстрая проверка (S114): луч точки остановки (pointing.StillWrist - pointing.StillShoulder).Normalized() (:7984), new ScreenAim(…, new AimRay(pointing.StillShoulder, …)) (:7998-:8001), плоскость GestureScreenPlane() (:8002), ошибка ScreenSolver.ResidualM (:7946).
- tools/player_trial/MainWindow.cs:8373-8402 — полная настройка (S112): StepSceneSetupPoints, new ScreenAim(u, v, new AimRay(pointing.StillShoulder, (pointing.StillWrist - pointing.StillShoulder).Normalized())) (:8398-:8399); демо-рука gestureDemoPose ?? NearestPoseForGestures() (:8383).
- tools/player_trial/MainWindow.cs:10729-10770 — метрики курсора --regress capture (T110h5): new AimRay(frame.Pointing.Shoulder, v.Normalized()) (:10748), GestureMath.ToScreen (:10749), CursorFrameSample(sec, …, frame.Pointing.Shoulder, frame.Pointing.Wrist, frame.Pointing.RawShoulder, frame.Pointing.RawWrist, uFrac, vFrac) (:10768-:10770).
- tools/player_trial/MainWindow.cs:5305, 5331, 5344 — gestures.Step(…, gestureDemoPose ?? NearestPoseForGestures(), …); :5326 «прочие экраны до игры» → GestureScreenPlane(); :6379 сама GestureScreenPlane(); :14572, :14847 — регрессия pregame (FromScreen «как в PointAt», AssumedScreen).
- tools/player_trial/CursorMetrics.cs:11-51 — CursorFrameSample (Shoulder, Wrist, RawShoulder, RawWrist); метрики: :117 AzimuthDeg(frames[i].Shoulder, frames[i].Wrist), :180 поворот между кадрами по парам плечо-запястье, :263-:266 сырые RawShoulder→RawWrist.
- src/DanceLab.Core/Gestures/GestureTracker.cs — чтение суставов :467-:472; raw :540-:548; фильтр :566-:580; восстановление выданного и still лучей :595-:603; Direction(_lastShoulder, _lastWrist, …) :612; сборка PointingState :618-:626.
- Листание у края: константа PageEdgeZone — GestureTracker.cs:250 («константы читают окно и тесты EdgePager, S149»); прямого чтения плеча/запястья пейджингом не найдено (зона по курсору).

### 4. Внутри GestureTracker: константы и формулы на плече
- :161 CenterHeightM = 1.20 (цель d в Direction); :164/:167 PointElevMinRad = -0.40 / PointElevMaxRad = 0.75; :170 ReachMinM = 0.45; :173 ForwardMinM = 0.10.
- :200/:206/:209 StillDeadbandDeg = 0.3, StillHoldSec = 0.30, StillMeanSec = 1.5; :212-:218 One Euro (SmoothMinCutoffHz, SmoothBeta, SmoothDerivativeCutoffHz); :221 StillDeadbandM = 0.02.
- :229-:241 подтягивание (PullSpeedDegPerSec 10, PullEnterSpeedDegPerSec 12, PullExitSpeedDegPerSec 20, PullExitHoldSec 0.15, PullExitLagDeg 0.5); :250 PageEdgeZone = 0.03.
- Directed :845-:854 — elev и длина из вектора s→w, пороги ReachMinM/ForwardMinM: len >= ReachMinM && (s.Z - w.Z) >= ForwardMinM.
- Direction :861-:897 — «Направление плечо → запястье против направления на центр экрана» (d к (0, CenterHeightM, 0)), знак yaw через положение плеч (:883-:892).
- DirectionVector :909-:914 — единичный вектор по азимуту/углу.
- :321 CursorFreeze(StillDeadbandDeg, StillDeadbandM); :566 var v = rawWrist - rawShoulder; :570 _smoother.Filter(tSec, rawAz, rawEl, rawShoulder, v.Length); :580 шаг по sample.Shoulder, sample.LengthM; :595-:597 _lastWrist = frozen.Shoulder + DirectionVector(…) * sample.LengthM; :601-:603 still: AnchorShoulder + DirectionVector(…) * still.AnchorLengthM.
- src/DanceLab.Core/Gestures/RaySmoother.cs: :81-:92 sample.Shoulder; :180-:190 второй сэмпл; :383-:402 StillPoint.AnchorShoulder/AnchorLengthM.

### 5. Тесты (подстроки Shoulder|Wrist|HandTip, число строк)
tests/DanceLab.Core.Tests: GestureCalmTests.cs 50, PoseReconstructorTests.cs 24, CanonicalTests.cs 22, ProfileTests.cs 22, SceneTests.cs 15, GestureTests.cs 11, GestureHeadAngleTests.cs 10, CanonicalizerTests.cs 7, RitualTrackerTests.cs 7, ProfileStoreTests.cs 5, SceneSolverMixedTests.cs 3, RitualDemoTests.cs 2. tests/DanceLab.View.Tests: CursorMetricsTests.cs 5. Строка "HandTip" только в GestureCalmTests.cs (1) и GestureTests.cs (1).

### 6. tools/sensor_view
Луч и PointingState не читает: grep Pointing|GestureTracker|GestureMath по tools/sensor_view/*.cs — 0 вхождений. Только скелет-силуэт: SkeletonCanvas.cs:322 if (endJoint.Contains("Wrist")), :361-:362 Topology.LeftShoulder/RightShoulder(trackerId); MainWindow.cs:828-:832 Topology.LeftShoulder/RightShoulder. Перевод луча на «голова → кончик пальца» sensor_view не затронет.

## Неверно или неточно
- «Калибровка сцены считает луч от плеча через запястье»: точнее — и полная настройка (S112), и быстрая проверка (S114) строят показ из точки остановки StillShoulder → StillWrist (MainWindow.cs:7984, :8001, :8398-:8399), где запястье восстановлено из сглаженного направления и длины руки (GestureTracker.cs:595-:603), а не из сырого запястья кадра; сырая пара идёт в RawShoulder/RawWrist и метрики.
- Фразы «плечо → запястье» дословно в S114/S115 (trial-scene.md:25, :27) нет — она в шапке :5, в S112 :21 и в trial-gesture-menu.md (:68, :107-:110, :199, :204, :278); S114 ссылается на приём полной настройки.
- HandTip в позе есть (Kinect отдаёт в сырых суставах, список canonical-pose.md:68), но ни один код жестов/курсора его не читает: перевод на «голова → кончик пальца» добавит чтение HandTipLeft/Right (у Nuitrack Fingertip) в GestureTracker.cs:466-:472 и во все места вопроса 3; Neck/SpineShoulder трекер сейчас не использует вовсе.
- trial-debug-journal.md: совпадений по плеч/запяст/Shoulder/Wrist — 0 (луч там не упоминается).

## Пропущено
- Реализации GestureMath.ToScreen/FromScreen (GestureMath.cs) и демо-рука GestureDemo.PointAt (GestureDemo.cs) — файлы вне списка брифа; взят только спечный контракт (trial-scene.md:183-:185).
- Критерий надёжности Kinect-сустава в PoseReconstructor.cs (ветка Measured/Invalid, :141-:165) прочитан не до конца: точное условие, при котором Inferred-сустав считается надёжным, не выписано.
- Контекст строк тестов (п.5) не читался — только подсчёт подстрок, как и велено брифом.
