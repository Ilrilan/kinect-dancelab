# T109q — ядро: геометрия комнаты

## Ход работы

- [старт] Задача получена. Читаю спеку `specs/player/trial-scene.md` (раздел Contract, строки 58-144, сценарии S110 и S112), смотрю образец `ProfileStore`.
- Поправка ПМ принята: пределы решателя только из спеки (строка 142) — на точных лучах ошибка центра меньше 0,01 м, азимут/наклон меньше 0,5 градуса; с шумом 1 градус (фиксированное зерно) ошибка центра меньше 0,15 м; один угол без лучей — Ok ложно; два перепутанных угла — MeanResidualM больше MaxResidualM, Ok ложно.
- [19:19] Прочитаны спека (Contract, строки 58-144, сценарии S110/S112), `ProfileStore`/`ProfileStoreState` (образец хранилища), `ProfileStoreTests` (образец тестов с временной папкой). Конвенции: C# 10, net48, nullable, предупреждения как ошибки; System.Text.Json приходит транзитивно из DanceLab.Capture.
- [19:19] Написаны 10 файлов в `src/DanceLab.Core/Scene/` (Vec3, FloorInfo, FloorGeometry, ScreenPlane, AimRay, ScreenCorner, ScreenSolver + ScreenSolveResult, SceneSettings, SceneStoreState, SceneStore) и `tests/DanceLab.Core.Tests/SceneTests.cs` (15 тестов). Запускаю сборку.
- [19:22] Сборка: полный sln падает только в DanceLab.Capture.Nuitrack — в копии нет папки `data/third_party` с nuitrack.net.dll (csproj ищет её рядом с репо). Не мой код; в основной папке с DLL вся сборка зелёная (диагностическая проверка с `-p:NuitrackNet=<путь в основную папку>`, файлы не менялись). Мои правки по сборке: добавлен шим `System.Runtime.CompilerServices.IsExternalInit` (net48 не даёт его для record-типов), using и конфликт имён в SceneStore.
- [19:25] Тесты: первые прогоны дали 3 отказа в новых тестах решателя и хранилища. Разбор через одноразовый диагностический консольный проект вне копии (удалён): у решателя не срабатывал признак сходимости — у численного якобиана (шаг 1e-4 м) есть пол точности, на котором Гаусс-Ньютон «ползёт» бесконечными микро-шагами (в точных данных SSE упирается в ~4e-10, шаги 2.8e-7; в шумовых — блуждание шагами ~6e-4 в шумовой яме). Критерий сходимости переделан на «застой»: 20 итераций подряд, где улучшение SSE меньше 1e-6 относительного или шаг параметров меньше 1e-3 (метров/градусов) — сошлись; лимит итераций на ещё улучшающихся шагах — не сошлись. Второй отказ — моё неверное ожидание в тесте: DiagonalIn выводится из сторон, 1.439 x 0.809 из примера спеки дают 64.993 дюйма, а не ровно 65 (тест исправлен на выводимую формулу).
- [19:30] Финальные прогоны: сборка sln без подстановки — ошибки только Nuitrack (8, CS0246 nuitrack.net, не хватает data/third_party в копии); с подстановкой — 0 предупреждений, 0 ошибок по всему sln. `dotnet test` sln: Core.Tests 234 пройдено (в т.ч. 15 новых), без подстановки прогон обрывается на сборке Nuitrack (exit 1), с подстановкой все четыре тестовых проекта зелёные. Scratch удалён. Пишу «Итог».

## Итог

### Сделал

Новые файлы в `C:\work\dancelab-wt\t109q\src\DanceLab.Core\Scene\` (существующие файлы не тронуты):

- `Vec3.cs` — `readonly record struct Vec3(double X, double Y, double Z)` + операторы `+ −` (унарный и бинарный), `*` на скаляр, `Dot`, `Cross`, `Length`, `Normalized`.
- `FloorInfo.cs` — `sealed record FloorInfo(double SensorHeightM, double PitchDeg, double RollDeg)`.
- `FloorGeometry.cs` — `static FloorInfo FromPlane(double a, double b, double c, double d)`: высота `|d|/‖(a,b,c)‖`, нормаль с неположительной b переворачивается, тангаж `atan2(c, b)` вокруг X, крен `atan2(−a, b)` вокруг Z, градусы. Вырожденная нормаль — ArgumentException.
- `ScreenPlane.cs` — `ScreenPlane(Vec3 center, double yawDeg, double pitchDeg, double widthM, double heightM)`; свойства Center, YawDeg, PitchDeg, WidthM, HeightM, DiagonalIn (выводится из сторон); `Point(u, v)`, `Intersect(origin, direction)` (null при `dir·n ≥ 0`). Оси: U = (cos y, 0, −sin y), V = (sin y·sin p, cos p, cos y·sin p), n = U×V — при нуле углов нормаль +Z на игрока, U = +X (правый край для зрителя, как в числах спеки).
- `AimRay.cs` — `readonly record struct AimRay(Vec3 Origin, Vec3 Direction)`.
- `ScreenCorner.cs` — enum TopLeft=0, TopRight=1, BottomRight=2, BottomLeft=3.
- `ScreenSolver.cs` — `ScreenSolveResult(ScreenPlane? Plane, double MeanResidualM, bool Ok)`; `static ScreenSolver` с `MaxResidualM = 0.25`, `Aspect = 16/9`, `Solve(IReadOnlyList<(ScreenCorner, AimRay)>, double diagonalIn)`.
- `SceneSettings.cs` — неизменяемый, конструктор со всеми полями (`sensors = null` даёт `["kinect"]`), `Empty` (диагональ 65, NaN у FacingDeg/CheckErrorM), `WithDiagonal/WithScreen(utc)/WithFloor/WithFacing/WithCheck`.
- `SceneStoreState.cs` — `Current`, `Versions`, `WithCurrent` (прежний Current дописывается в Versions; пустые настройки в версии не попадают), `Empty`.
- `SceneStore.cs` — `FormatVersion = 1`, `Load`/`Save(path, state)`, `DefaultPath` = `<корень>/data/scene/scene.json` (тот же обход предков, что у ProfileStore). Запись во временный файл + File.Replace/Move; любая неудача чтения даёт Empty; неизвестные поля игнорируются; NaN пишется как null (facingDeg, checkErrorM).

Тесты: `C:\work\dancelab-wt\t109q\tests\DanceLab.Core.Tests\SceneTests.cs` — 15 тестов: пол (высота/наклоны), Point/Intersect по числам спеки, решатель (точные лучи, шум 1° с зерном 20261218, угол без лучей, перепутанные углы), With-методы, хранилище (полный круг, Screen null и NaN, неизвестное поле, битый файл, нет файла, версии копятся).

### Решатель (выбор там, где спека не задаёт шаг)

Гаусс-Ньютон с демпфированием (LM): численные производные центральными разностями (шаг 1e-4 м у центра, 1e-3° у углов), решается (JᵀJ + λI)δ = −Jᵀr методом Гаусса с выбором главного элемента, λ растёт ×10 на отказе шага и падает /10 на принятии; PitchDeg зажат в ±10°, старт (0, 1,2, 0; 0°; 0°). «Сошлись» = устойчивая остановка: 20 итераций подряд улучшение SSE меньше 1e-6 относительного либо шаг параметров меньше 1e-3 (метров/градусов); исчерпание лимита итераций на улучшающихся шагах — не сошлись. Ок = сошлись и MeanResidualM ≤ 0,25.

### Числа

- Точные лучи: сошёлся за 27 итераций, средняя невязка 7,4e-06 м (0,007 мм), центр восстановлен с ошибкой ~1e-04 м (порядка десятых миллиметра, предел теста 0,01), азимут 9,999° вместо 10, наклон 3,000° вместо 3 (предел 0,5°), Ok истинно.
- Шум 1° (зерно 20261218): сошёлся за 42 итерации, средняя невязка 0,023 м, ошибка центра 0,041 м (предел 0,15), Ok истинно.
- Один угол без лучей: Ok ложно, Plane null. Два перепутанных угла: MeanResidualM 0,707 > 0,25, Ok ложно.
- Сборка: `dotnet build DanceLab.sln` без подстановки — 8 ошибок, все в DanceLab.Capture.Nuitrack (CS0246 nuitrack.net: в копии нет `data/third_party`, DLL живёт в данных репо и не копируется в worktree; не мой код). С диагностической подстановкой `-p:NuitrackNet=<DLL из основной папки>` (файлы не менялись, папка только читалась): 0 предупреждений, 0 ошибок на весь sln.
- Тесты: `dotnet test DanceLab.sln` без подстановки — Core.Tests 234/234 пройдено, Voice.Tests 6 + 1 пропуск, дальше прогон обрывается на отказе сборки Nuitrack (exit 1). С подстановкой: Core.Tests 234, Capture.Tests 45, View.Tests 87, Voice.Tests 6 (+1 пропуск) — 0 отказов.

### Расхождения со спекой

- Не расхождение, а уточнение теста: в примере спеки экран 1,439 x 0,809 м имеет вычисленную диагональ 64,993 дюйма, а не ровно 65 (65 дюймов соответствуют 1,4394 x 0,8097 м). DiagonalIn честно считается из сторон; тест хранилища теперь ожидает выводимую величину. Сам ScreenPlane из примера (Point/Intersect) сходится с числами спеки до 1e-9.
- FloorGeometry.FromPlane при нулевой нормали бросает ArgumentException — спека случай не описывает, выбран явный отказ.
- Design-решения в рамках молчания спеки: Empty.DiagonalIn = 65 (значение по умолчанию экрана настройки); WithCurrent не пишет в версии пустые настройки; DiagonalIn не считается фактом калибровки для IsEmpty; неизвестный угол в Solve (вне enum) — ArgumentOutOfRangeException; лучи в Solve нормализуются на входе.

### Не подтвердил

- Сборка DanceLab.Capture.Nuitrack в самой копии: не подтвердил — в worktree нет `data/third_party/nuitrack-sdk` (папка `data` не копируется), ссылка nuitrack.net.dll не разрешается. С DLL из основной папки проект собирается, ошибок и предупреждений нет.

