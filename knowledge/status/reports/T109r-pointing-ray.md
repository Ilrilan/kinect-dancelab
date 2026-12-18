# T109r — ядро: луч руки и курсор по сцене

## Ход работы

- 19:38 — старт: прочитана спека `specs/player/trial-scene.md` (строки 145-151, S115, S119) и текущий код `Gestures/` и `Scene/` в копии `C:\work\dancelab-wt\t109r`.
- 19:41 — правки кода в копии: `GestureTracker.cs` (`PointingState`: перегрузка конструктора + свойства `Vec3 Shoulder`, `Vec3 Wrist`; трекер заполняет их из суставов указывающей руки), `GestureMath.cs` (`ToScreen(AimRay, ScreenPlane, width, height)` с ограничением −0,1..1,1 и null при отсутствии пересечения; `FromScreen(x, y, ScreenPlane, Vec3 shoulder)` — луч из плеча в точку экрана), `GestureDemo.cs` (`Scene` — экран 65", 16:9, центр (0; 1,2; −2,5), нулевые азимут и наклон; `PointAt(x, y, width, height)` — правая рука лучом в точку окна; старый `PointAt(yawRad, pitchRad)` и угловые константы на месте).
- 19:43 — добавлены тесты в `tests/DanceLab.Core.Tests/GestureTests.cs`. Сборка: 0 предупреждений, 0 ошибок.
- 19:45 — первый прогон: 2 падения, оба разобраны. (1) Моя ошибка в clamp-тесте: лишняя проверка 660 вместо 1,1·width = 1452 — код по спеке верен, исправлено ожидание. (2) Сдвинутый игрок: сдвиг всех суставов на 1 м переносит и луч, попадание уходило на x = 1117,32 px (проверено ручным пересчётом) — луч должен строиться из нового плеча; добавлена перегрузка `GestureDemo.PointAt(x, y, width, height, Vec3 shoulderShift)`.
- 19:46 — второй прогон: осталось падение на округлении double при проверке границы −0,1 (−0,1000000000000001); допуск 1e-9 в проверках диапазона теста.
- 19:47 — финальный прогон: все тесты решения зелёные. Итог записан ниже.

## Итог

Добавлено (все правки в копии `C:\work\dancelab-wt\t109r`, старый API не тронут — его снимает T109u):

- `src/DanceLab.Core/Gestures/GestureTracker.cs`: `PointingState` — новый конструктор `PointingState(PointingHand, double, double, bool, Vec3 shoulder, Vec3 wrist)` и свойства `Vec3 Shoulder`, `Vec3 Wrist` (система сенсора, метры; рука не указывает — нулевые; прежний 4-арговый конструктор работает). Трекер заполняет плечо и запястье из суставов указывающей руки; во время удержания курсора после опускания руки (HoldOff) хранит последние направленные значения — как `_lastYaw`/`_lastPitch`.
- `src/DanceLab.Core/Gestures/GestureMath.cs`: `public static (double X, double Y)? ToScreen(AimRay ray, ScreenPlane screen, double width, double height)` — пересечение луча с экраном, `x = U·width`, `y = (1−V)·height`, доли ограничены [−0,1; 1,1], нет пересечения — null; `public static AimRay FromScreen(double x, double y, ScreenPlane screen, Vec3 shoulder)` — луч из плеча в точку экрана.
- `src/DanceLab.Core/Gestures/GestureDemo.cs`: `public static ScreenPlane Scene { get; }` — 65 дюймов, стороны 16:9 как в `ScreenSolver.Aspect` (1,4390 × 0,8094 м), центр (0; 1,2; −2,5), азимут и наклон 0; `public static ReconstructedPose PointAt(double x, double y, double width, double height)` и с сдвигом плеча `PointAt(double x, double y, double width, double height, Vec3 shoulderShift)`; прежний `PointAt(yawRad, pitchRad)` и константы `YawHalfRad`, `PitchUpRad`, `PitchDownRad`, `ScreenCenterHeightM` на месте.
- `tests/DanceLab.Core.Tests/GestureTests.cs`: 7 новых тестов, прежние не тронуты.

Числа тестов (окно 1320 × 780): наведение в центр (660; 390) — курсор в центре, ошибка меньше 3 px (фактически ~0); точка (200; 600) — попадание в неё же, меньше 3 px; игрок со сдвигом плеча на 1 м вбок — та же точка экрана, меньше 3 px; курсор прижат к границам 1,1 ширины (1452 px) и −0,1 высоты (−78 px), луч от экрана даёт null; round-trip `FromScreen` → `ToScreen` по 5 точкам с точностью 1e-9; демо-сцена: центр (0; 1,2; −2,5), диагональ 65,0".

Расхождения с текстом спеки:

- Подпись `FromScreen` в спеке (строка 149) — `(x, y, ScreenPlane, Vec3)` без width/height, а формула говорит `u = x/width, v = 1 − y/height`. Реализована подпись из спеки буквально: `x`, `y` — уже доли окна, перевод пикселей (`u = x/width`, `v = 1 − y/height`) делает вызывающий код (в `GestureDemo.PointAt(x, y, width, height)` это делается там).
- Спека требует тест «игрок, смещённый на метр вбок, показывает в ту же точку экрана», но не задаёт, как демо-человек смещается: сдвиг всех суставов готовой позы переносит и луч (попадание 1117,32 px вместо 200). Добавлена перегрузка `PointAt(…, Vec3 shoulderShift)` — луч строится из смещённого плеча в ту же точку экрана. Демо-человек стоит, как в прежнем коде: плечо (−0,20; 1,42; 2,50), рука 0,56 м (плечо 0,30 + предплечье 0,26).
- Ограничение «−0,1..1,1» применено к долям U и V до перевода в пиксели (эквивалентно ограничению x ∈ [−0,1·width; 1,1·width]).

Сборка и тесты (решение, копия t109r):

- `dotnet build DanceLab.sln` (с `-p:NuitrackNet=…`): успешно, предупреждений 0, ошибок 0.
- `dotnet test DanceLab.sln`: Core 273/273 пройдено (было 266 + 7 новых), View 87/87, Capture 45/45, Voice 6 пройдено + 1 пропущен (фикстурный тест, пропуск без фикстур — прежнее поведение). Не пройденных 0.
- Быстрый прогон `dotnet test tests/DanceLab.Core.Tests/DanceLab.Core.Tests.csproj`: 273/273.
