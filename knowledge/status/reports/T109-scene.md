# T109, блок «сцена»: ход и итоги задач

## T109u — курсор жеста по лучу руки через сцену

### Ход работы

- 22:16 — старт. Прочитан бриф. Копия репозитория `C:\work\dancelab-wt\t109u` на месте. Дальше: чтение спеки `specs/player/trial-scene.md` и кода (GestureController, MainWindow, Program, ядро жестов).
- 22:21 (записано в 22:21; событие после метки 22:16) — прочитаны спека (S115: курсор по лучу на плоскости экрана, демо-сцена для отладки; S119), ядро (GestureMath, GestureDemo, GestureTracker: прежние угловые ToScreen/FromScreen/PointAt и 4 константы), окно (GestureController.Step считает курсор из углов; MainWindow: 16 мест со старым API; UpdateGestures зовёт Step), тесты GestureTests (4 теста на старый API). План: контроллер получает ScreenPlane и считает курсор лучом; окно грузит сцену в ApplyStartup (в регрессиях и снимках путь data/preview/scene-demo.json, иначе data/scene/scene.json); демо-подмена при --no-sensor и --regress; GestureAimAt отдаёт центр элемента; в регрессию pregame две новые проверки (без сцены курсора нет; центр «Локинг» с точностью 3 пикселя).
- 22:21 (записано в 22:21) — ядро правится: GestureMath (угловые методы удалены), GestureDemo (угловой PointAt удалён), GestureTracker (константы YawHalfRad, PitchUpRad, PitchDownRad, ScreenCenterHeightM удалены, внутренняя высота центра 1.20 осталась приватной для углов наведения), GestureController (Step получает ScreenPlane, курсор по лучу с памятью последнего пересечения). MainWindow: using, поля сцены, загрузка в ApplyStartup, хелперы GestureScreenPlane/GesturePointAt, GestureAimAt отдаёт центр элемента; 7 из 16 мест старого API переведено.
- 22:23 (записано в 22:23) — все 16 мест старого API в MainWindow переведены (grep старых имён по src/tools/tests — пусто), тесты GestureTests переписаны: два теста на угловые ToScreen/FromScreen удалены, угловые PointAt переписаны на точки окна (луч даёт курсор в точке ±3 пикселя), BothArmsPointing и NoPose переведены на новый PointAt. В регрессию pregame добавлены проверки: без сцены и без демо-режима Step не вызывается и курсора нет (+ текст отладочной строки), наведение в центр «Локинг» даёт курсор в центре с погрешностью не больше 3 пикселей. Сборка решения: 0 предупреждений, 0 ошибок. Тесты: Core 297 пройдено, View 87, Voice 6 (+1 пропущен без фикстуры), Capture 45. Дальше: самопроверка диффа, затем итог и отложенные прогоны.
- 22:25 (записано в 22:25) — самопроверка диффа: в GestureTracker исправлен сбитый отступ новых строк (4 пробела вместо 8, правка только комментария и константы). Финальная сборка: 0 предупреждений, 0 ошибок. Финальный прогон тестов: Core 297, View 87, Voice 6 (+1 пропущен — нет файла фикстур, прежнее поведение), Capture 45; не пройденных 0. Задача по коду завершена; прогоны регрессий и снимок отложены (тихий режим, см. Итог).

### Итог

**Сделал** (все правки в копии `C:\work\dancelab-wt\t109u`):

- `tools/player_trial/GestureController.cs` — `Step` получает `ScreenPlane screen`; курсор считается `GestureMath.ToScreen` из луча руки (плечо → запястье, `CursorFromRay`); пересечения нет — последняя точка, где оно было (`rayHitSeen/rayHitX/rayHitY`), или центр окна; сброс в `Reset()`.
- `tools/player_trial/MainWindow.cs` — окно грузит сцену при старте: `ApplyStartup` читает `SceneStore.Load` (регрессии и снимки `--regress`/`--game-state`: `data/preview/scene-demo.json`, иначе `data/scene/scene.json`; файла нет — пустое состояние), хранит `SceneSettings scene`. `GestureScreenPlane()`: экран сцены; при `--no-sensor` или `--regress` без `Screen` — демо-сцена `GestureDemo.Scene`; сцены нет — `Step` не вызывается, курсор не показывается, в строке состояния «жесты: сцена не настроена». `GestureAimAt` отдаёт центр элемента в координатах окна, `GesturePointAt(x, y)` строит позу `GestureDemo.PointAt(x, y, width, height)`; все 16 мест прежних угловых вызовов переведены (ApplyGestureShot, снимок gesture-pause, 1d, 1g, листание стилей, вне ореолов, обучение, карточка «Старт», 4b, пауза «К трекам»). В `RunPreGameRegression` две новые проверки: «без сцены и без демо-режима курсор жеста не показывается» (StepCount не растёт, курсора нет, строка состояния называет причину) и «наведение на „Локинг" по лучу даёт курсор в её центре с погрешностью не больше 3 пикселей». `Program.cs` не потребовался.
- Ядро, только удаление прежнего: `GestureMath.cs` — угловые `ToScreen(yaw, pitch, …)` и `FromScreen(x, y, w, h)` удалены; `GestureDemo.cs` — `PointAt(yawRad, pitchRad)` удалён; `GestureTracker.cs` — константы `YawHalfRad`, `PitchUpRad`, `PitchDownRad`, `ScreenCenterHeightM` удалены; для оставшихся углов наведения `YawRad/PitchRad` (PointingState) высота центра 1.20 стала приватной `CenterHeightM`, поведение не менялось.
- `tests/DanceLab.Core.Tests/GestureTests.cs` — `ToScreen_MapsCenterAndEdges` и `FromScreen_ToScreen_RoundTrip` (угловой API) удалены; `PointAt_HoldOnShowsCursor_HoldOffKeepsThenDrops` переписан на точку окна (950, 280): курсор по лучу в точке ±3 пикселя, удержание и пропажа как раньше; `PointAt_NegativeAngles_GivesNegativeYawAndPitch` переписан в `PointAtScene_LeftLowerPoint_LandsOnPoint` (точка 120, 650); `NoPose_GivesEmptyFramesAndResets` и `BothArmsPointing` переведены на `PointAt(x, y, width, height)`.

**Прогнал:**

- `dotnet build DanceLab.sln -p:NuitrackNet=…` — 0 предупреждений, 0 ошибок.
- `dotnet test DanceLab.sln -p:NuitrackNet=…` — Core.Tests 297 пройдено / 0 не пройдено; View.Tests 87/0; Capture.Tests 45/0; Voice.Tests 6 пройдено, 1 пропущен (нет файла фикстур — прежнее поведение); всего 435 пройдено, 0 не пройдено.
- `dotnet test tests/DanceLab.Core.Tests` отдельно — 297/0.

**Отложено до разрешения окон** (тихий режим: player_trial.exe и окна не запускал):

- `--regress pregame` (`--seq gLO_sBM_cAll_d14_mLO5_ch01 --ui game --regress pregame --no-sensor`) — прежние проверки жестов + две новые (без сцены курсора нет; центр «Локинг» ±3 пикселя).
- `--regress ui` (`--seq gLO_sBM_cAll_d14_mLO5_ch01 --no-sensor --regress ui`).
- `--regress duo` (`--seq gLO_sBM_cAll_d14_mLO5_ch01 --ui game --regress duo --no-sensor --players 2`).
- `--regress catalog` (`--ui game --regress catalog --no-sensor`).
- Снимок через обёртку в `data/preview/pre-game/t109u-gesture-scene.png` (состояние `gesture-point`); снимок по правилам брифа не смотрел бы.

**Не подтвердил / расхождения:**

- Прогон регрессий и снимок не выполнены (тихий режим) — корректность новых проверок регрессии подтверждена только сборкой и модульными тестами.
- `specs/player/trial-gesture-menu.md` (редакция 2, строки 129-130, 162-174) всё ещё описывает старые угловые `ToScreen`, `FromScreen`, `PointAt(yaw, pitch)` и константы `YawHalfRad`/`PitchUpRad`/`PitchDownRad`/`ScreenCenterHeightM`. Спеку не правил (брифа это запрещает): контракт по курсору теперь `specs/player/trial-scene.md`; устаревшие пункты trial-gesture-menu.md требуют обновления контракта ПМ.
- Файл `data/preview/scene-demo.json` не создавался (по брифу не нужно); в регрессиях и снимках сцена отсутствует → демо-сцена `GestureDemo.Scene`.

## T109s — вход: ритуал калибрует сцену, быстрая проверка

### Ход работы

- 22:27 — прочитаны спека `specs/player/trial-scene.md` целиком (S110-S119, контракт ядра и окна), код: MainWindow (ритуал, ApplyStartup, UpdateGestures, регрессия pregame), PreGameChrome (вход, кнопки, Show, крошки), Program (опции, Main), ядро сцены (SceneSettings/SceneStore/FloorGeometry — готово), RitualTracker (Reset есть), RitualDemo (SpineBase (0; 0,95; 0), JointOrigin.Measured), GestureController (курсор по лучу, Reset). scene-demo.json нет ни в копии, ни в основной папке. План: сцена из ритуала (Settle/Done: heading канонического корня + корень позы + пол из FloorPlane), автоперезапуск TimedOut 1,5 с без «Повторить», экран SceneCheck (круг 24, счётчик «1 из 3», «Позже»), Program --scene-check + состояния ritual-timeout/scene-check, 4 новые проверки pregame.
- 22:36 — Program.cs правится: --scene-check [путь] (RunSceneCheck до создания Application, печать параметров, код 1 если файла нет), состояния ritual-timeout и scene-check в --game-state. PreGameChrome.cs: перечисление SceneCheck, экран с заголовком «Покажите рукой на точки», макет 480x270 с кругом 24 AccentColor, счётчик, результат, «Позже» (событие SceneCheckSkipped), SetSceneCheck/SetSceneCheckPoint, крошки «Проверка сцены», «Назад» скрыта, заметка таймаута «Встаньте в кадр и повторите», кнопка «Повторить» удалена с входа. Дальше: MainWindow (поля, ApplyStartup готов: scenePath и оба состояния), StepRitual, машина проверки, регрессия.
- 22:43 — MainWindow правится целиком: поля проверки и стойки; StepRitual запоминает heading канонического корня и корень позы (SpineBase/Waist, иначе середина бёдер) в фазах Settle и Done, на Done зовёт CalibrateSceneFromRitual (WithFacing + WithFloor из SceneInfo.FloorPlane через FloorGeometry.FromPlane, вырожденная плоскость — пропуск) и SaveScene (прежняя версия дописывается в versions); TimedOut: подсказка «Встаньте в кадр и повторите» и автоперезапуск через 1,5 с (ritual.Reset, снова Waiting, часы руководителя с нуля); машина быстрой проверки (точки (0,25; 0,75), (0,75; 0,25), (0,5; 0,5), допуск 60 px, удержание 0,5 с, допуск ошибки 0,10 м, ошибка точки — расстояние по физическим сторонам экрана, успех — WithCheck + SaveScene + меню); OpenSceneCheckAfterLogin в EnterAs (только когда у сцены есть экран и после входа открылось меню, обучение не перебивает); снимок scene-check после ShowPreGame (замечено и исправлено: до ShowPreGame stage ещё Play и жесты не идут); регрессия pregame: шаги 1c-сцена, 1c-проверка (три точки по демо-лучам), 1c-позже, 1d-повтор. Заметка таймаута теперь показывается и при узнавании по стойке (иначе ассерт подсказки в 1d падал бы: в демо-таймауте профиль узнан). Обновлён устаревший комментарий RitualRequested. Сборка 0/0 (после уточнений DanceLab.Core.Scene.Vec3/FloorGeometry — в окне они двусмысленны с Canonical.Vec3 и Capture.FloorGeometry).
- 22:44 — финальные прогоны: сборка решения 0/0; тесты: Core 297/0, View 87/0, Voice 6 пройдено + 1 пропущен (нет файла фикстур, прежнее поведение), Capture 45/0 — всего 435 пройдено, 0 не пройдено. --scene-check проверен без окна: с файлом-образцом во временном каталоге печатает все параметры (versions, diagonalIn, screen: центр/азимут/наклон/стороны, floor: высота/тангаж/крен, facingDeg, playerStart, checkErrorM, даты, sensors), код 0; без файла — «файла нет», код 1, папка data не создаётся. Кириллица в выводе консоли этой среды искажена — ровно так же ведёт себя существующий --scan-stop-pose (проверено тем же способом), вывод в cmd у владельца и в обёртке не хуже прежних инструментов.

### Итог

**Сделал** (все правки в копии `C:\work\dancelab-wt\t109u`, файлы по брифу):

- `tools/player_trial/MainWindow.cs`:
  - хранилище сцены: путь запуска `scenePath` (регрессии и снимки — `data/preview/scene-demo.json`, иначе `data/scene/scene.json`), `SaveScene` пишет `SceneStoreState` с дописыванием прежней версии (S110);
  - ритуал калибрует сцену (S111): в фазах `Settle` и `Done` запоминаются азимут корпуса (heading канонического корня, градусы) и корень позы (`SpineBase`/`Waist`, иначе середина бёдер — как в Canonicalizer); на `Done` — `WithFacing` и, если в кадре есть `SceneInfo.FloorPlane`, `WithFloor(FloorGeometry.FromPlane(...))`; в профиль по-прежнему пишутся только мерки; калибровка также в режиме перезаписи мерок; вырожденная плоскость пола пропускается;
  - таймаут (S111): подсказка «Встаньте в кадр и повторите», через 1,5 с ритуал начинается сам (`ritual.Reset()`, снова `Waiting`, часы руководителя с нуля, узнавание сброшено);
  - быстрая проверка (S114): экран `PreGameScreen.SceneCheck`, три точки (0,25; 0,75), (0,75; 0,25), (0,5; 0,5); курсор от луча в пределах 60 px от точки непрерывно 0,5 с — точка зафиксирована, вне допуска — накопление с нуля; ошибка точки — расстояние между точкой и пересечением луча в метрах по физическим сторонам экрана (`ScreenPlane.WidthM/HeightM`); средняя ошибка ≤ 0,10 м — `WithCheck`, запись в файл сцены, главное меню; иначе результат на экране, «Позже» ведёт в меню без записи (предложение полной настройки — T109t); проверка открывается в `EnterAs` после входа, только когда у сцены есть экран и открылось меню (обучение не перебивает);
  - снимки: `ritual-timeout` (тот же прогон, что `login-timeout`, по новой логике входа) и `scene-check` (проверка открыта, демо-луч на подсвеченной точке, часы стоят);
  - регрессия `pregame`, новые шаги: 1c-сцена (файл сцены сохранён, facingDeg≈0, playerStart≈(0; 0,95; 0), пол в демо не пишется), 1c-проверка (счётчик «1 из 3», каждая точка зафиксирована удержанием, средняя ошибка в допуске и записана, результат «сцена верна», меню открыто), 1c-позже («Позже» пропускает и не пишет результат), 1d-повтор (кнопки «Повторить» нет, подсказка на экране, ритуал сам перезапущен за 1,5 с).
- `tools/player_trial/PreGameChrome.cs`: перечисление `SceneCheck`; экран `SceneCheckRoot` (заголовок «Покажите рукой на точки», счётчик «1 из 3», макет экрана 16:9 480x270 с кругом 24 px `AccentColor`, строка результата, «Позже» с событием `SceneCheckSkipped`); `SetSceneCheck`, `SetSceneCheckPoint`, `SceneCheckCounterText`, `SceneCheckResultText`; крошки «Проверка сцены», «‹ Назад» на проверке скрыта; кнопка «Повторить» удалена из блока таймаута входа (остались «Это я» и «Выбрать профиль»); пояснение таймаута — подсказка «Встаньте в кадр и повторите», в том числе при узнавании по стойке.
- `tools/player_trial/Program.cs`: `--scene-check [путь]` — печать параметров сцены из файла в консоль без окна до создания `Application` (versions, diagonalIn, screen: центр/азимут/наклон/стороны, floor: высота/тангаж/крен, facingDeg, playerStart, checkErrorM, calibratedUtc, checkedUtc, sensors); код 0 — файл прочитан, 1 — файла нет (не создаётся); кодировка вывода — по образцу `StopPoseScan`; состояния снимков `ritual-timeout` и `scene-check` в `--game-state`, комментарий контракта состояний дополнен.

**Прогнал:**

- `dotnet build C:/work/dancelab-wt/t109u/DanceLab.sln -v q -nologo -p:NuitrackNet=…` — 0 предупреждений, 0 ошибок (финальная и все промежуточные).
- `dotnet test C:/work/dancelab-wt/t109u/DanceLab.sln -p:NuitrackNet=…` — Core.Tests 297/0, View.Tests 87/0, Voice.Tests 6 пройдено + 1 пропущен (нет файла фикстур — прежнее поведение), Capture.Tests 45/0; всего 435 пройдено, 0 не пройдено.
- `dotnet test C:/work/dancelab-wt/t109u/tests/DanceLab.Core.Tests/…` отдельно — 297/0.
- `player_trial.exe --scene-check <файл>` (консоль, без окна, файл-образец во временном каталоге, не data/) — печатает все параметры, код 0; `--scene-check` без файла — «файла нет», код 1, `data/` не создаётся.

**Отложено до разрешения окон** (тихий режим: player_trial.exe с окном и обёртка не запускались, снимки не делались):

- `--regress pregame` (`--seq gLO_sBM_cAll_d14_mLO5_ch01 --ui game --regress pregame --no-sensor`) — все проверки, включая четыре новые (ритуал сохраняет направление и точку в файл сцены; таймаут перезапускается сам, «Повторить» нет; быстрая проверка на демо-лучах проходит три точки и пишет среднюю ошибку; «Позже» пропускает).
- `--regress ui` (`--seq gLO_sBM_cAll_d14_mLO5_ch01 --no-sensor --regress ui`).
- `--regress duo` (`--seq gLO_sBM_cAll_d14_mLO5_ch01 --ui game --regress duo --no-sensor --players 2`).
- `--regress catalog` (`--ui game --regress catalog --no-sensor`).
- Снимки через обёртку: `data/preview/pre-game/t109s-ritual-timeout.png` (состояние `--game-state ritual-timeout`) и `data/preview/pre-game/t109s-scene-check.png` (состояние `--game-state scene-check`, запуск с `--no-sensor`); снимки по правилам не смотреть.

**Не подтвердил / расхождения:**

- Регрессии и снимки не выполнены (тихий режим) — новые проверки регрессии подтверждены только сборкой и модульными тестами ядра; первый живой прогон `pregame` покажет их фактический исход.
- Пол сцены из кадра записывается только при наличии `SceneInfo.FloorPlane` в кадре (Kinect); на Nuitrack плоскости пола нет — пол не пишется. Живой прогон с Kinect не проводился (тихий режим).
- При непройденной быстрой проверке экран показывает результат и «Позже»; предложение полной настройки или «Сохранить как есть» по S114 не делается — экраны полной настройки по спеке относятся к задаче T109t.
- Новые надписи («Покажите рукой на точки», «Встаньте в кадр и повторите», «Позже», «Проверка сцены») в `specs/player/trial-labels.md` не вносились — спеки по брифу править запрещено; нужен отдельный шаг ПМ.
- Кириллица в консольном выводе `--scene-check` в текущей Git Bash-среде искажена; поведение идентично существующему `--scan-stop-pose` (проверено тем же способом), поэтому оставлено как есть.
- Файл `data/preview/scene-demo.json` не создавался (по брифу и указанию: если нет — не создавать); в регрессиях и снимках сцены нет, проверка и курсор идут по демо-сцене `GestureDemo.Scene`.

## T109t1

### Ход работы

- 22:53 — старт. Прочитан бриф; git status копии C:\work\dancelab-wt\t109u показал незавершённое слияние (unmerged: tools/player_trial/PreGameChrome.cs). Отчётный файл уже существовал (от T109u/T109s) — раздел «## T109t1» дописан сюда. Конфликт найден: одна позиция, в SetBreadcrumbs обе стороны добавили свой case (HEAD: SceneCheck «Проверка сцены», main: Profiles «Кто играет»), общий break после маркера. Дальше: спеки trial-scene.md и trial-layout-gesture.md, код MainWindow/Program, поиск SceneStore.
