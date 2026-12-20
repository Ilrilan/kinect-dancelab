# Факты: подтверждение второй рукой в сторону

## Ход

- 2026-12-20: сбор фактов начат. Чтение: src/DanceLab.Core/Gestures, tools/player_trial, specs/player.

## Подтверждено

### 1. Выбор указывающей руки (PointingHand)
- enum `PointingHand { None, Left, Right }` — src/DanceLab.Core/Gestures/GestureTracker.cs:9-19.
- «Рука направлена к экрану» — `Directed(shoulder, wrist)` GestureTracker.cs:857-867: угол над горизонтом в пределах `PointElevMinRad`..`PointElevMaxRad`, длина вектора плечо-запястье >= `ReachMinM`, запястье ближе к сенсору, чем плечо, >= `ForwardMinM`.
- Константы (GestureTracker.cs): `PointElevMinRad = -0.40` (172), `PointElevMaxRad = 0.75` (175), `ReachMinM = 0.45` (178), `ForwardMinM = 0.10` (181), `HoldOnSec = 0.25` (184), `HoldOffSec = 0.40` (187), `CenterHeightM = 1.20` (169).
- Обе руки подняты: курсора нет. Ветвь `dirL != dirR` только (GestureTracker.cs:508-527); при двух направленных руках `hand` остаётся None; спека: «к экрану направлены обе: указывающей нет» (specs/player/trial-gesture-menu.md:201). Обе не направлены — курсор держится `HoldOffSec` на последних значениях (523-527). Потеря руки сбрасывает сглаживание/заморозку/покой (531-546).

### 2. События GestureController и подписки окна
- События (tools/player_trial/GestureController.cs): `Activated(FrameworkElement)` (78), `FreeNod` (82, кивок без выбранного элемента), `Shake` (85), `PointingChanged` (88). События удержаний у контроллера нет.
- Подписки (tools/player_trial/MainWindow.cs): `gestures.Shake += OnGestureShake` (1854), `gestures.FreeNod += ...` (1855-1866, внутри `journal?.Input("nod", ...)` 1857 и `AnswerHead(true)` 1865), `gestures.Activated += OnGestureActivated` (1871). Подписки на `PointingChanged` в MainWindow не найдены.
- Обработчики: `OnGestureShake` MainWindow.cs:5874-5903 (журнал 5876; экран-вопрос `AnswerHead(false)` 5877; «Ракурсы эталона» 5882; экран положений 5888; пауза продолжает танец 5894-5896); `OnGestureActivated` 6095-6107 (журнал 6097; шаг обучения `Nod` → `NextTutorialStep` 6103-6105).
- `StepCount` — свойство-счётчик тиков, не событие (GestureController.cs:57).
- Удержания живут отдельно от контроллера: `EdgePager.Feed` возвращает `EdgePageEvent.Forward/Backward` (src/DanceLab.Core/Gestures/EdgePager.cs:4,76; вызовы MainWindow.cs:5548-5558, 5594-5604); `StopPoseTracker` поллится по тикам (MainWindow.cs:896 tutorialStopTracker, 1225 stopPoseTrackers, 1371-1372 создание с `stopPoseParams`, тик с 9222); `SceneSetupShowAccept` (tools/player_trial/SceneSetupShowAccept.cs, MainWindow.cs:704, 853).

### 3. Кивок и покачивание
- Два пути (GestureTracker.cs): по углам головы, когда `HeadYawDeg`/`HeadPitchDeg` не NaN (642-768); по сдвигу точки головы относительно середины плеч, когда углов нет (769-852).
- Углы: база — экспоненциальное среднее, `BaselineSec = 1.5` (306), обновляется только в покое: размах за `HeadQuietWindowSec = 0.5` (287) <= `HeadQuietRangeDeg = 14.0` (284). Кивок: `basePitch - pitch >= NodPitchDeg = 12.0` (274, фронт 710-729), возврат взвода при <= половины порога (730-733). Покачивание: `ShakeYawDeg = 12.0` (277) в одну сторону, затем в другую в пределах `ShakeWindowSec = 1.4` (268, 738-760). Общий `CooldownSec = 0.8` (312, 646). Без углов: `NodMinM = 0.07` (262), `ShakeMinM = 0.07` (265), `BaselineFreezeM = 0.03` (309).
- Условие с поднятой рукой: гейт кивка действует только ВНЕ наведения (`hand == PointingHand.None`, 712-717): размах yaw за `NodYawGateSec = 0.3` (300) <= `NodYawMovingDeg = 10.0` (297) и `|yaw - baseYaw| <= NodYawOffsetDeg = 15.0` (303). При наведении (рука поднята) гейт пропускается — комментарий 700-708: «при наведении голова повёрнута к кнопке, условие не действует». Положение второй руки на кивок не влияет. Лицо: только наличие углов `hasAngles` (644-645); Face API в жестах не участвует. Кадры без углов: `AngleGraceSec = 0.5` (290). Спека: trial-gesture-menu.md:207, 209.

### 4. «Стоп-поза» / «поза остановки» и ArmsOut
- Поза остановки — src/DanceLab.Core/Canonical/StopPoseTracker.cs (не в Gestures). `StopPoseParams` (10-22): `HoldSec = TuningSettings.DefaultHoldSec` (с 20.12.2026 из настроек, было 4.0), `GraceSec = 0.3`, `ArmMinDeg = 30.0`, `ArmMaxDeg = 65.0`, `ArmSidewaysMin = 0.5`, `OtherArmMaxDeg = 30.0`, `TorsoLeanMaxDeg = 15.0`, `LegsMaxDeg = 25.0`, `StillDeg = 8.0`, `StillRootM = 0.18`.
- Условие `StopPoseCondition.PoseHolds` (172-226): правое плечо uArmR от вертикали мира 30-65°, вбок >= 0.5 длины плеча, |z| < 0.5 (не вперёд/назад); левое плечо <= 30°; торс <= 15°; ноги <= 25°; обязательные кости {1,0,4,5,6,7} (169). Неподвижность `StillnessBroken` (247-267): кость > `StillDeg` или корень > `StillRootM` — счёт заново. Удержание по wallSec, нарушение <= `GraceSec` не сбрасывает, `Fired` ровно один кадр (78-124).
- Спека: specs/player/trial-dance-flow.md:62-72 (числа), 94-96 (правила), S101 (12: правая рука вбок ~45°, пауза), S107 (24: индикатор `GameChrome.SetStopPoseHold`). Пайплайн канонический (CanonicalFrame, система торса) — отдельный от GestureTracker (ReconstructedPose).
- Ритуал ArmsOut — src/DanceLab.Core/Profiles/RitualTracker.cs: `RestMaxDeg = 35.0` (72), `ArmsOutMinDeg = 65.0` (75), `ArmsOutMaxDeg = 115.0` (78), `ArmsUpMinDeg = 125.0` (81), `SideDiffMaxDeg = 25.0` (84), `SettleSec = 1.0` (87), `HoldSec` из настроек (92, 126), `GraceSec = 0.5` (95), `TimeoutSec = 30.0` (100). Переход Settle→ArmsOut: среднее углов обеих рук `(left+right)/2` (231, углы `BodyMeasures.ArmElevationDeg` 176) <= RestMaxDeg в течение SettleSec (234-249). Зачёт ArmsOut: среднее в [65, 115] непрерывно HoldSec (266-278); руки опустились — возврат в стойку (253-257). Кадр человека требует `|left - right| <= 25°` (184-186): ArmsOut засчитывается только ОБЕИМИ руками. Спека: trial-pre-game.md:16 (S59), 186-195 (таблица).

### 5. Признак второй (не указывающей) руки в ядре
- Как признак при указывающей руке — нет. GestureTracker вычисляет `Directed` обеих рук (`dirL`/`dirR`, 509-512) только для выбора указывающей; положение не указывающей руки наружу не выдаётся — в `PointingState` (22-135) такого поля нет.
- Ближайшие существующие механизмы: `StopPoseCondition` проверяет левую («другую») руку у тела <= 30° (212-215) — канонический пайплайн, без связи с наведением; `RitualTracker` считает среднее углов обеих рук (231); `BodyMeasures.ArmElevationDeg` даёт углы каждой руки (trial-pre-game.md:160). Отдельного признака «вторая рука отведена вбок» — не подтвердил.

### 6. Разделы спек
- «Да»/«нет» головой: trial-gesture-menu.md:22 (S76): кивок нажимает выбранный элемент; без элемента — экраны-вопросы, где кивок/покачивание = «да»/«нет»; покачивание = «нет, назад» с перечнем действий по экранам.
- Экраны-вопросы: в trial-gesture-menu.md перечня нет; упоминаются S121 из trial-scene.md (14, 22), вход «Играем вдвоём?» (14), «Точность низка» настройки сцены (22).
- Удержания в игре: trial-gesture-menu.md:200 — правило владельца «Удержание где угодно должно быть уверенным не меньше 3, лучше 4 секунд»; единое время удержания из настроек (по умолчанию 2,5 с, T110ae 20.12.2026); перечень: показ на точку, поза остановки, счёты ритуала, ожидание начальной позы, показ в обучении, листание у края.
- Спокойный курсор: trial-gesture-menu.md:16 (S73) и блок T110h:204-205 (One Euro, заморозка, подтягивание).
- Вариант B (trial-gesture-menu.md:64): «скрещенные руки (отмена) и поднятая рука (подтверждение)» уже рассматривались и отклонены: «Поднятая рука занята наведением, скрещенные руки требуют отпускать наведение». Out of scope (48): «Другие жесты, кроме наведения, кивка и покачивания» — новый жест требует правки.
- «Ввод» журнала: trial-debug-journal.md:132 — новый вид ввода = вызов `journal?.Input(what, details)` в обработчике; существующие: `shake`, `nod` («кивок без выбранного элемента»), `activate` («нажатие цели жестом: <имя>»), `nod`/`shake` («место: слева|справа»), `voice`, `key`, `click`, `voice-toggle`. Реальные вызовы: MainWindow.cs:1857, 5876, 6097. S4 (19): ввод пишется, даже если игра в ответ ничего не сделала.
- Размеры целей: trial-
gesture-targets.md:57-73 — `MinZoneFrac = 0.25`, `GapFrac = 0.10`, `StripGapFrac = 0.011`, `HystFrac = 0.015`, `MaxTargets = 12`.

## Неверно/неточно в брифе
- События `FreeShake` нет — называется `Shake` (GestureController.cs:85).
- RitualTracker.cs и RitualDemo.cs лежат в src/DanceLab.Core/Profiles/, не в Gestures; StopPose-файлы — в src/DanceLab.Core/Canonical/ (StopPoseDemo.cs, StopPoseSearch.cs, StopPoseTracker.cs) и tools/player_trial/StopPoseScan.cs. В src/DanceLab.Core/Gestures файлов с именами StopPose/Hold нет.
- «Удержания» как события окна от gestures нет: у GestureController только Activated/FreeNod/Shake/PointingChanged; удержания — EdgePager.Feed, поллинг StopPoseTracker и SceneSetupShowAccept.

## Пропущено
- Полный список экранов-вопросов — в specs/player/trial-scene.md (S121), файл вне списка брифа, не читал.
- trial-pre-game.md прочитан выборочно (раздел ритуала и мерок, строки 100-220, grep по ArmsOut) — вопрос брифа покрыт контрактом и кодом.
- RaySmoother.cs — только оглавление классов (OneEuroFilter, RaySmoother, CursorFreeze, CursorCalm, StillPointDetector, строки 12-422): вопросы брифа о нём не задавали, константы взяты из GestureTracker.
- data/, credentials.json не читал по правилам.
