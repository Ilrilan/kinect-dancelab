# T110af1 ядро: луч указания

## Ход работы

- 17:40 — начал. Создан отчётный файл. Читаю спеку и текущий код в копии `C:\work\dancelab-wt\t110af`.
- 17:47 — спека (шапка, S127, Contract «Ядро: луч указания», «Ядро: состояние наведения») и код прочитаны: GestureTracker, RaySmoother, GestureMath, GestureDemo, тесты жестов, разовый эксперимент PointingRayExperiment. Фикстура записи `C:\work\dancelab\data\preview\pointing-fixture-20261220.json` на месте (40 показов, два круга). Окно player_trial пользуется переходными именами Shoulder/Wrist и 4-аргументным PointAt — переходные свойства их закроют.
- 17:48 — пишу PointingRay.cs, затем трекер, GestureMath, GestureDemo, тесты (новый PointingRayTests + правка старых на новые имена).
- 17:57 — ядро готово: PointingRay.cs (Eye с формулой и вырожденными случаями, Tip по запасу), PointingState (Origin/Tip/StillOrigin/StillTip/RawOrigin/RawTip + переходные Shoulder/Wrist/StillShoulder/StillWrist/RawShoulder/RawWrist, конструкторы на прежних местах), трекер ведёт луч от точки глаз (One Euro по азимуту, углу, трём координатам точки глаз и длине луча; Directed и удержания по плечу и запястью без изменений), GestureMath.FromScreen(…, origin), GestureDemo.Eye() и PointAt(…, shiftXM = 0.0) с решением неподвижной точки (кончик на луче «глаз → точка экрана» на расстоянии вытянутой руки от плеча). Внутренние имена RaySmoother/CursorFreeze/StillPointDetector переименованы «плечо → начало луча», поведение не менялось. Дальше тесты.
- 17:52 — PointingRayTests.cs написан (формула Eye по трём числам спеки, запас Tip с пропуском Invalid, PointAt из трёх сдвигов с проверкой Directed, инвариант записи на SkippableFact; разбор JSON перенесён из удалённого PointingRayExperiment.cs; в csproj добавлен Xunit.SkippableFact 1.4.13, как в Voice.Tests). Старые тесты жестов переведены на новые имена, ожидания не ослаблялись: хелпер Pointing в GestureCalmTests перестроен обратной задачей (кончик на луче «точка глаз → направление» на расстоянии вытянутой руки), чтобы углы сырого луча совпадали с заданными — после перехода на луч от глаз направление луча больше не равно направлению плечо → запястье.
- 17:54 — сборка решения: 0 ошибок, 0 предупреждений. Первый прогон Core-тестов дал 6 сбоев в GestureCalmTests по причине выше; после перестройки хелпера: 432 пройдено, 1 пропуск, 0 сбоев.
- 17:56 — инвариант записи проверен по-настоящему: фикстура временно скопирована в копию (папка data/preview), тест OwnerRecording_PointingRay_SolverConverges пройден (1/1), копия удалена. В обычных прогонах по копии тест пропускается (папки data в копии нет) — как и задумано; в основной папке его прогонит ПМ.
- 17:58 — dotnet test всего решения: Core 432/0/1 проп., View 298/0, Capture 55/0, Voice 9/0/1 проп. (нет голосовых фикстур). Финальная пересборка: 0 ошибок, 0 предупреждений. Окно player_trial не правилось, собралось на переходных свойствах.

## Итог

Сделано (всё в копии C:\work\dancelab-wt\t110af):

- src/DanceLab.Core/Gestures/PointingRay.cs — новый: EyeForwardM 0.10, EyeSideM 0.033; Eye по формуле спеки с вырожденными случаями (горизонталь < 1e-6 → fwd (0,0,−1); боковой сдвиг < 1e-6 → не делается); Tip по запасу HandTip → Hand → Wrist, первый с происхождением не Invalid; null-поза и None-рука дают null.
- src/DanceLab.Core/Gestures/GestureTracker.cs — PointingState: новые Origin/Tip/StillOrigin/StillTip/RawOrigin/RawTip; переходные Shoulder/Wrist/StillShoulder/StillWrist/RawShoulder/RawWrist (комментарий «переходные, удалить в T110af2», без Obsolete); конструкторы — те же число/порядок/типы, параметры переименованы origin/tip. Трекер: сырой луч = PointingRay.Tip → PointingRay.Eye, One Euro по азимуту/углу/трём координатам точки глаз/длине луча, заморозка, покой и точка остановки на луче «Origin → Tip»; Yaw/Pitch от Origin и Tip; Directed, выбор руки, удержания, кивок/покачивание, сбросы — без изменений; нет указывающей руки — все шесть свойств нулевые.
- src/DanceLab.Core/Gestures/RaySmoother.cs — внутренние имена «плечо → начало луча» (RaySample.Origin, FrozenRay.Origin, StillDetection.AnchorOrigin, параметры origin), поведение не менялось.
- src/DanceLab.Core/Gestures/GestureMath.cs — FromScreen(u, v, screen, origin), расчёт тот же.
- src/DanceLab.Core/Gestures/GestureDemo.cs — Eye() (точка глаз стойки); PointAt(x, y, width, height, shiftXM = 0.0): сдвиг всех суставов по X, неподвижная точка «кончик на луче глаз → точка экрана» на расстоянии вытянутой руки от плеча; прежний перегруз с Vec3-сдвигом удалён (в окне не использовался).
- tests/DanceLab.Core.Tests/PointingRayTests.cs — новый: числа формулы Eye (допуск 0.001), вырожденные случаи, запас Tip (+ пропуск Invalid, левая рука, null), PointAt при сдвигах 0/−0.6/+0.6 (курсор в пределах 3 пикселей, Directed: правая истина, левая ложь — по порогам трекера), инвариант записи владельца на SkippableFact с разбором JSON из удалённого эксперимента.
- tests/DanceLab.Core.Tests/GestureTests.cs, GestureCalmTests.cs, GestureHeadAngleTests.cs — на новые имена; тест «RawShoulder/RawWrist равны суставам» заменён на «RawOrigin/RawTip равны PointingRay.Eye/Tip позы»; хелпер Pointing в GestureCalmTests перестроен под луч от точки глаз.
- tests/DanceLab.Core.Tests/PointingRayExperiment.cs — удалён (разбор JSON перенесён в PointingRayTests.cs).
- tests/DanceLab.Core.Tests/DanceLab.Core.Tests.csproj — Xunit.SkippableFact 1.4.13 (тем же способом пропуска, что в Voice.Tests).

Прогнано (в копии, с ключом NuitrackNet из основной папки):

- dotnet build DanceLab.sln: 0 ошибок, 0 предупреждений (окно не правилось, собралось на переходных свойствах).
- dotnet test DanceLab.sln: Core.Tests 432 пройдено / 0 сбоев / 1 пропуск (инвариант записи — нет data в копии), View.Tests 298/0, Capture.Tests 55/0, Voice.Tests 9/0/1 пропуск (голосовые фикстуры).
- Инвариант записи по фикстуре data/preview/pointing-fixture-20261220.json проверен отдельным прогоном с временной копией фикстуры: тест пройден (пороги: среднее прохода 2 после k=2 ≤ 0,100 м; MeanResidualM после k=4 ≤ 0,070 м; луч «плечо → запястье» после k=4 ≥ 0,150 м — фактические значения вошли в допуски, как в брифе: 0,080/0,060, 0,052/0,059, 0,160/0,172). Копия фикстуры после прогона удалена; в основной папке тесты Core не прогонялись.

Не подтвердил / проблемы:

- Порог «Спокойный курсор» из Integration (граница 5,0 градуса по 90-му процентилю отставания на записи 20261219-173636_kinect_pointing с новым лучом) — вне задачи: спека прямо относит перемер к отдельной задаче после сборки.
- Ветку «Tip вернул null при наведении» в трекере отдельно не проверял: при человеке в кадре запястье всегда валидно, поэтому запас кончика не пуст; ветка закрыта проверкой HasValue в коде.

