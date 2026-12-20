# T110af2 критик: второй контур

## Ход проверки

- 19:30 — прочёл задание; копия C:/work/dancelab-wt/t110afcrit на месте, HEAD 628ce8d, код T110af2 — 6d3ee11 в истории; рабочее дерево чистое, код src/tests/tools между 6d3ee11 и HEAD не менялся (git diff 6d3ee11 HEAD --stat пуст).
- 19:31 — пп.1-5 проверены по коду и git show (детали ниже).
- 19:32 — сборка копии: 0 ошибок, 0 предупреждений (10,4 с).
- 19:33 — тесты копии: Core 435 пройдено + 1 пропуск (всего 436), Capture 55, View 301, Voice 9 пройдено + 1 пропуск (всего 10), провалов 0. Пропуски штатные (PointingRayTests.OwnerRecording_PointingRay_SolverConverges, VoiceTests.Fixtures_RecognizedAsTheirPhrases — нет data/ в копии).

## Вердикты по чек-листу

1: подтверждено — src/DanceLab.Core/Gestures/GestureTracker.cs:22 класс PointingState; публичные свойства только Origin (91), Tip (97), StillOrigin (106), StillTip (113), RawOrigin (120), RawTip (127); grep Shoulder|Wrist по файлу даёт лишь строки 476-481 (pose?.Find("ShoulderLeft"/"ShoulderRight"/"WristLeft"/"WristRight") — имена суставов).
2: подтверждено с оговоркой — grep -rnE "\.Shoulder|\.Wrist|StillShoulder|StillWrist|RawShoulder|RawWrist" (без bin/obj/knowledge) по копии: 51 строка, из них относящихся к PointingState в коде — 0. Код (43 строки): измерения профиля/ритуала ShoulderM/ShoulderElevDeg — ProfileMatcher.cs:117, ProfileStore.cs:299,304, UserProfile.cs:159,164, BodyMeasures.cs:137,142,191,196, ProfileTests.cs:65,70,76,81,96,101,110,114,123,255,260,266,271,322,326, RitualTrackerTests.cs:131,132,308, ProfileStoreTests.cs:65,70,72,77,197, RitualDemoTests.cs:134,142, PreGameChrome.cs:6933,7158; имена суставов — PoseReconstructorTests.cs:183 ("ShoulderLeft"/"WristLeft"), GhostCanvas.cs:549,550,700,701,1252,1253 (j.WristL/j.WristR); поле фиксатора — Synth.Shoulder в PoseReconstructorTests.cs:183. Оговорка: остальные 8 строк — не комментарии кода, а проза в specs/*.md: trial-replay.md:82, trial-scene.md:227, trial-gesture-menu.md:204,205,226,227,278, trial-scene-change.md:109 (последняя — сама change-spec описывает удалённые переходные свойства «до задачи T110af2»).
3: подтверждено — diff --strip-trailing-cr(git show 6d3ee11^:tools/player_trial/CursorMetrics.cs, текущий файл): только замены имён (Shoulder→Origin, Wrist→Tip, RawShoulder→RawOrigin, RawWrist→RawTip) и правки doc-комментариев; конструктор CursorFrameSample — 9 параметров (double, PointingHand, bool, Vec3 x4, double, double), типы и порядок те же; AzimuthDeg/ElevationDeg — private static double (Vec3, Vec3), AngleBetweenDeg — private static double (Vec3 x4), как и раньше; использования (строки 117, 180, 263-266, 281) — только переименованные обращения.
4: подтверждено — git show 6d3ee11 --stat: ровно 7 файлов (GestureTracker.cs, GestureCalmTests.cs, CursorMetricsTests.cs, CursorMetrics.cs, GestureController.cs, MainWindow.cs, SceneSetupShowAccept.cs), 48+/71-. Просмотрены все ханки: GestureTracker.cs — 23 удалённые строки (шесть переходных свойств с комментариями, только минусы); GestureCalmTests.cs:378,455 — комментарии; CursorMetricsTests.cs:19,43-44,53-54 — переименование поля фикстуры Shoulder→Origin с тем же значением Vec3(0.0,1.5,0.0); CursorMetrics.cs — имена и комментарии; GestureController.cs:300 — имена; MainWindow.cs:8078,8095,8775,8811 — имена, 8821-8823 — переименование локальной переменной wrist→tip с неизменными формулами Atan2, 11216-11219, 11240-11241 — имена; SceneSetupShowAccept.cs:10,63 — комментарии. Строк с изменением логики, порядка операций, чисел или условий нет.
5: подтверждено — tools/player_trial/GestureController.cs:300: var ray = new AimRay(pointing.Origin, (pointing.Tip - pointing.Origin).Normalized()); MainWindow.cs:8078, 8095 (быстрая проверка), 8775, 8811, 8821 (показы настройки) — StillOrigin/StillTip; 11216, 11219, 11240-11241 (--regress capture) — Origin, Tip, RawOrigin, RawTip.
6: подтверждено — dotnet build (с -p:NuitrackNet=...): «Сборка успешно завершена. Предупреждений: 0, Ошибок: 0» (10,4 с); dotnet test --no-build: Core — не пройдено 0, пройдено 435, пропущено 1 (всего 436); Capture — 0/55/0 (55); View — 0/301/0 (301); Voice — 0/9/1 (10).

## Оговорка (не влияет на вердикты)

- К п.2: формулировка «проза в комментарии» неточна для 8 из 51 строки — это проза в docs-файлах specs/*.md (перечислены выше), а не комментарии в коде; среди них 5 строк контракта (trial-gesture-menu.md:204,205,226,227, trial-scene.md:227) и trial-replay.md:82 используют старые имена в историческом тексте. Суть пункта (0 вхождений, относящихся к PointingState, в коде) выполнена.

## Полный прогон

dotnet build C:/work/dancelab-wt/t110afcrit/DanceLab.sln -v q -nologo -p:NuitrackNet=... — 0 ошибок, 0 предупреждений; dotnet test ... --no-build -p:NuitrackNet=... — провалов 0; Core 435+1 пропуск, Capture 55, View 301, Voice 9+1 пропуск.
