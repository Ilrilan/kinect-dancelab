# Разведка кода для задач T107d и T107e «Два игрока» (игровой экран, ход попытки, потеря игрока, жесты)

Статус: ГОТОВО (2026-12-17, 20:30 МСК). Только чтение, код не менялся, сборки и окно не запускались. Пути от корня репозитория `C:\work\dancelab`. Номера строк `MainWindow.cs`, `PreGameChrome.cs`, `Program.cs` примерные (файлы правил исполнитель T103d2a); для остальных файлов точные на момент чтения. Дополняет `duel-code-facts.md` (пункты 1, 3, 4, 5, 6 там).

## 1. Положение пользователя в мире (`Canonicalizer.ToCanonical`)

- `src/DanceLab.Core/Canonical/Canonicalizer.cs:56`: `public static CanonicalFrame ToCanonical(ReconstructedPose pose, IReadOnlyDictionary<string, LimbLengths>? boneLengths, double legLengthM, double floorYm = 0, HeadingUnwrapper? heading = null)`. Поза НЕ остаётся в метрах в мировых координатах. На выходе: направления 8 костей (единичные, в системе торса, `EmitBone`, `:266-284`), углы торса, heading и корень в долях длины ноги (`:209-215`):
  - `rootForward = Vec3.Dot(rootPos, fDir) / leg;`
  - `rootSide = Vec3.Dot(rootPos, lDir) / leg;`
  - `rootHeight = (rootPos.Y - floorYm) / leg;` (над полом сцены, S15)
  - Оси проекции корня по heading: `fDir = (sin h, 0, cos h)`, `lDir = Y × fDir` (`:168-170`). «Где человек стоит» сохраняется (включая высоту над полом), но в долях ноги; мировой X/Z в метрах не хранятся.
- `legLengthM` — знаменатель корневых долей (`LegLength`, `:220-237`); `floorYm` вычитается из Y корня; `heading` (`HeadingUnwrapper`) разворачивает сырой азимут по времени.
- Корень позы: `SpineBase/Waist`, иначе середина бёдер (`:74-87`).
- `RootOf` в `tools/player_trial/GhostCanvas.cs:845-851` (горизонтальный корень в мировых метрах):
  ```csharp
  var leg = Math.Max(len.LegLength, 0.1);
  var fwdH = new GhostVec(Math.Sin(f.HeadingRad), 0, Math.Cos(f.HeadingRad));
  var leftH = new GhostVec(fwdH.Z, 0, -fwdH.X);
  return (fwdH * (f.RootForward * leg)) + (leftH * (f.RootSide * leg));
  ```
  Высота добавляется в `Solve` (`GhostCanvas.cs:921`): `root = RootOf(f, len) + (new GhostVec(0, (f.RootHeight + rootShiftU) * leg, 0))`. Единицы мира призрака — метры.
- Вывод ведущего проекта: горизонталь корня игрока в мире призрака равна горизонтали корня в координатах трекера (два поворота на heading взаимно сокращаются), так что `RootOf(кадр игрока, длины игрока).X` даёт положение игрока в метрах.

## 2. Проекция в `GhostCanvas`

- `sceneFrame` — `SceneFollower.Frame` (`src/DanceLab.View/SceneFollower.cs:163-189`): `ScalePxPerM`, `FloorScreenY`, `CenterScreenX`, `TargetXm`, `TargetZm`. `Update` (`:64-148`): масштаб = высота рамки танцора / рост призрака (допуск 30 px), пол = линия обуви танцора, `centerScreenX = rootXpx`, запасной вид: панель / 3,2 м, пол на 0,86 высоты; `TargetXm/TargetZm` = корень эталона (`:147`).
- Вход кадра: `SetFrame` (`GhostCanvas.cs:368-383`) кладёт `sceneFrame` и `lastRoot = RootOf(reference, lengths)` как цель камеры.
- Формула проекции: `private Point Project(double x, double y, double z, double cx, double cy, double scale)` (`GhostCanvas.cs:769-780`):
  ```
  x -= targetXm; z -= targetZm;
  th = cameraYawRad + StageFrontOffsetRad;   // StageFrontOffsetRad = π (:261)
  px = x·cos(th) − z·sin(th);
  pz = −(x·sin(th) + z·cos(th));             // глубина
  f = CameraDistanceM / (CameraDistanceM + pz);   // CameraDistanceM = 4.0 (:251)
  экранX = cx + px·f·scale;
  экранY = cy − (y − SceneCenterYm)·f·scale;      // SceneCenterYm = 0.9 (:254)
  ```
  `cx/cy` в `OnRender` (`:735-736`): `cx = sceneFrame.CenterScreenX; cy = sceneFrame.FloorScreenY − SceneCenterYm·scale`. Перспективный множитель радиусов: `DepthFactor` (`:783-791`). При `th = π` получается `px = −x`: вид от сенсора без зеркала (сенсор слева: `x > 0` на экране слева), как в `SceneCanvas` и `Topology.ScreenXSign`.
- `SetStaticView(scalePxPerM, floorScreenY, centerScreenX)` (`:391-398`): без `SceneFollower`, `sceneFrame = new SceneFollower.Frame(scalePxPerM, floorScreenY, centerScreenX, root.X, root.Z)` (цель камеры: корень позы эталона); сделан для миниатюр.
- `UpdateCameraTarget` (`:757-761`): `targetXm = sceneFrame.TargetXm; targetZm = sceneFrame.TargetZm;` вызывается из `OnRender` и `SetStaticView`.
- Элементы: `ShowFloor` (`:283`, по умолчанию истина): сетка 4×4 м и зелёная линия пола (`DrawFloor`, `:794-814`); `ShowLabels` (`:280`): подписи (в игре выключены); `ShowDirectionArrow` (`:286`): стрелка на полу от корня по heading (`DrawGhost`, `:1006-1016`, 0,35 ноги, прозрачность 0,55).
- Цвета и прозрачность: `DrawGhost(dc, f, baseColor, skin, deviation, opacity, cx, cy, scale, rootShiftU, headShiftXM = 0, headShiftYM = 0)` (`:951`); `dc.PushOpacity(opacity)` (`:1018`). Вызовы в `OnRender` (`:744`, `:749`):
  - эталон: `DrawGhost(dc, reference, ReferenceColor, ReferenceSkin, null, 1.0, cx, cy, scale, -groundShiftU, headShiftXM, headShiftYM)`;
  - пользователь: `DrawGhost(dc, user, UserBaseColor, UserSkin, userDeviation, 0.85, cx, cy, scale, 0.0)`.
  - Цвета: эталон `ReferenceColor` #B39DDB, `ReferenceSkin` (#64B5F6 / #FFC85C, слои 1.0, `:212-216`); пользователь `UserBaseColor` #E0E0E0, `UserSkin` (#7CC0F4 / #FFB74D, слои 0.75, `:223-227`); отклонение красится в `DeviationColor` #E53935.
- Свойств для чтения текущих `ScalePxPerM` и `FloorScreenY` у `GhostCanvas` нет: для зон их нужно добавить.

## 3. Состояние одного игрока в `UpdateLive`

- `UpdateLive(double t)` (`MainWindow.cs`, около `:1881-1940`): `NearestUserId(frame, s.TrackerId)`, `s.TryGetUser(...)`, `CollectCalibration(lengths, frame.DeviceTimeUs)`, `CollectFloorSample(pose, frame.DeviceTimeUs)`, `legM = calibrated && userLegM > 0 ? userLegM : ProfileLegM()`, `Canonicalizer.ToCanonical(pose, userBones, legM, floorYm, userHeading)`.
- Поля (около `:356`, `:383-416`): `userHeading` (`HeadingUnwrapper`, `:356`), `floorYm` (`:399`), буферы калибровки `calArmLU..calLegRL` (`:404-411`), `calibStart`, `lastCalibUs`, `calibrated` (`:414`), `userBones` (`:415`), `userLegM` (`:416`).
- `CollectCalibration(lengths, deviceTimeUs)` (около `:1998-2067`): копит длины костей раз на кадр, после `CalibrationSeconds` (5,0 с) медианы, `calibrated = true; userLegM = thigh + shin;` (около `:2050-2052`), строит `userBones` и `ghostLen = GhostLengths.FromLeg(userLegM)`.
- `CollectFloorSample(pose, deviceTimeUs)` (около `:2202-2240`): минимум высот валидных лодыжек, окно 300 значений; итог `UpdateFloor` (около `:2273-2291`): `FloorY` Kinect приоритетен, сглаживание 0,3, запас: второй перцентиль лодыжек (`RecalcFloor`, около `:2244-2259`).
- `HeadingUnwrapper` (`src/DanceLab.Core/Canonical/HeadingUnwrapper.cs`): `Update(double rawHeadingRad, double reliability)` (`:36`), `Reset()` (`:76`), свойства `Current`, `LastRaw`. `Reset` вызывается в `ResetUserDisplay` и `RestartFromZero`.
- `ProfileLegM()` (около `:3258-3262`): мерка профиля `Reference.LegM`, иначе `track!.LegLengthM`.
- Общее на кадр и сессию: `floorYm`, `floorSource`, `scorer` (сейчас один), `ghostLen`. Личное для человека: `userBones`, `userLegM`, `calibrated`, `userHeading`, буферы калибровки.

## 4. Оценка

- `src/DanceLab.Core/Canonical/TrialScorer.cs:84-88`: `public TrialScorer(CanonicalTrack reference, TrialParams? parameters = null)`; `:60-62`: «Состояние на одного человека, Update вызывается по порядку времени». `public TrialScore Update(double tSec, CanonicalFrame user)` (`:90-178`): поиск сдвига сеткой 14 шагов в ±`ShiftWindow`, ограничение скорости `ShiftRate`, мёртвая зона и насыщение, гейт `MinCoverageBones`, дебаунс ошибок.
- `TrialScore` (`:32-57`): `Running01`, `Total01`, `Errors`, `Coverage` (доля костей последнего сравнения), `ShiftSec`.
- Создание: `LoadRecord` (около `:1355` сброс, около `:1377` `scorer = new TrialScorer(track, trialParams);`). Сброс «Сначала»: `RestartFromZero` (около `:3755-3768`): `AppendAttempt(done: false, ...)`, `lastScore = null; lastScoredT = NaN; coverageSum = 0; coverageCount = 0;`, новый `TrialScorer`. «Попытка» идёт через `StartAttempt` (около `:3470`), отсчёт, `CountdownTick`, `RestartFromZero` (около `:3504`).
- `coverageSum`, `coverageCount` (около `:181-182`): копятся в `UpdateLive`, читаются в `AppendAttempt` (около `:1331`) и `ShowFinalOverlay` (около `:3543`).

## 5. Итог

- `ShowFinalOverlay` (около `:3516-3560`): без оценки «Трек закончен», в игре «Подключите сенсор…» (32 pt), иначе «без оценки» (40 pt); с оценкой «Трек пройден», итог `N%` (72 pt), строка «Грубые ошибки: N / Покрытие: NN% / Длительность: mm:ss» (`finalDurationSec`). Отладочная карточка `finalCard` видна вне игры; всегда `game.ShowFinal(finalTitle.Text, finalTotal.Text, finalStats.Text, ...)`, `finalShown = true`.
- `game.ShowFinal` (`GameChrome.cs:831`): `public void ShowFinal(string? title, string? bigText, string? stats, double bigFontSize = 88)`; `title` null прячет карточку. Карточка `_finalCard = GameStyle.MakePlate()` (`:656`) в overlay (дети `:591`, `:603`, `:628`, `:662`, `:685`): `_pausePill`, `_voicePill`, `_countdown`, `_finalCard`, `_cameraMenu`; строки карточки: `StackPanel` (заголовок, крупный текст, статистика, кнопки «Повторить», «К трекам»).
- Процент в шапке: `public void SetScore(bool hasScore, double running01, double total01, int errors)` (`GameChrome.cs:725-738`): `_scoreValue.Text = Math.Round(running01 * 100) + "%"`; `_scoreDetail.Text = "итог N% · ошибки E"`. Вызов: `UpdateGameChrome(double t)` (около `:2194`, вызов около `:2214-2215`).
- `game.Overlay` (`GameChrome.cs:332`, `BuildOverlay()` `:365`): пауза, отсчёт, карточка результатов, меню ракурса. `game.Top` (`:326`, `BuildTop()` `:368`): название трека, ракурс, процент, кнопка пуска, время, прогресс. `game.Bottom` (`:329`): скорости, «Кадр», кнопка ракурса. Добавляются в `DockPanel playRoot` (`MainWindow.cs`, около `:697-707`).

## 6. Раскладка

- `views` (около `:304`): `Grid` из двух колонок 1\* (около `:666-667`), `videoPanel` в колонке 0, `ghostPanel` в колонке 1 (около `:668-671`). `videoPanel` (около `:191`), `ghostPanel` (около `:195`) содержит `ghost`, `hudPlate`, `countdownText`, `finalCard` (около `:646-664`).
- `main` (около `:691`): порядок детей `views` (около `:692`), `sceneView` (около `:693`), `game.Overlay` (около `:695`). `sceneView` (около `:305`, скрыт): `sceneFront`/`sceneTop` и строка статистики (около `:674-689`). Переключение: `views.Visibility = scene ? Collapsed : Visible` (около `:2379`).
- `playRoot` (`DockPanel`, около `:277`): `bars` (сверху, отладка), `game.Top` (сверху, скрыт в отладке), `game.Bottom` (снизу), `main` последним. `shell` (около `:274`): `playRoot`, `preGame.Root`, `gestureOverlay.Root` (около `:710-713`).
- Обработчиков `SizeChanged` в `MainWindow.cs` нет (единственный: `GameChrome.cs:493`, прогресс). Перекладка на звёздочных размерах; следящий кадр пересчитывается на тике по `ActualWidth/ActualHeight`.
- `ApplyFullScreen(bool on)` (около `:821-839`): без рамки, во весь экран; вызовы F11 (около `:797`), `--fullscreen` (около `:1704`, `:1750`).

## 7. Кадр и пользователь

- `src/DanceLab.Capture/Frames.cs:62-72`: `TrackedUser { int Id; IReadOnlyList<RawJoint> Joints; }`; `SkeletonFrame` (`:132-171`): `DeviceTimeUs`, `HostTimeUtcTicks`, `Users`, `Scene`, `FloorY` (`:154`).
- `tools/player_trial/PlayerSession.cs:96`: `public bool TryGetUser(int id, out ReconstructedPose pose, out IReadOnlyDictionary<string, LimbLengths> lengths)`; `Latest` (около `:84-93`). `MultiUserReconstructor` (`src/DanceLab.View/MultiUserReconstructor.cs`): `Process(f)`, `TryGetUser`, `Reset`.
- Зеркальный вид: явной смены знака X в `MainWindow.cs` и `GhostCanvas.cs` нет; проекция с `th = π` даёт вид от сенсора без зеркала (`x > 0` на экране слева, у Kinect ось x направлена влево от сенсора: `src/DanceLab.View/Topology.cs:60-65`, `ScreenXSign`: Kinect −1, Nuitrack +1; так же рисует `SceneCanvas`, `tools/player_trial/SceneCanvas.cs:84-85`). Комментарий у вызова `P()` в `DrawGhost` (`GhostCanvas.cs:957`, «зеркало внутри Project») телу `Project` противоречит, устарел.
- `NearestUserId(SkeletonFrame frame, string trackerId)` (около `:3796-3814`): перебирает `frame.Users`, ищет сустав `Topology.Root(trackerId)` с минимальным `Math.Abs(j.Z)`; возвращает `u.Id` или −1.

## 8. Регрессии без сенсора

- Диспетчер `ApplyStartup` (около `:1528`): `playDirectly` (около `:1543-1545`), `LoadRecord(opts.Seq)` (около `:1712`), `--no-sensor` пропускает `StartAsync`, по `opts.Regress` вызываются `RunMediaRegression()`, `RunUiRegression()`, `RunMusicRegression()` (около `:1728-1739`). Попытка стартует без сенсора через `SendKey(Key.R)`.
- Инфраструктура: локальные `Say(string)` и `Assert(bool ok, string name, string detail)` (пример около `:4898-4906`, пишут «ASSERT name: PASS/FAIL (detail)»); `WaitFor(Func<bool> condition, TimeSpan timeout)` (около `:6761-6775`, опрос раз в 100 мс); `SendKey(Key)` (около `:6778-6782`, `RaiseEvent(PreviewKeyDown)`). Состояние читается из полей окна напрямую (`paused`, `media.Position`, `ClockSeconds()`, `track.Sample(...)`, `uiMode`, `game.Top.Visibility`). Лог: `File.AppendAllLines(RepoPath("data/preview/trial-regress-<имя>.log"), log)` (около `:5447-5448`).
- `gestureDemoPose` (около `:232`): синтетический человек вместо сенсора (снимки, регрессия); используется в `gestures.Step(1.0/30.0, gestureDemoPose ?? NearestPoseForGestures(), targets, ...)` (около `:2546`); ставится в `DriveGestures(pose, ticks)` (около `:3041-3050`).
- `--shot`: `ShotIfRequested()` (около `:4173-4188`): `await Task.Delay(ShotAfterSec)`, `ApplyGameStateForShot()`, ещё 600 мс, `SavePng(full)`, `Close()`. `SavePng` (около `:4862-4879`): `RenderTargetBitmap` по `Content`. Вызывается в конце обеих веток `ApplyStartup` (около `:1707`, `:1753`).
- `--game-state`: применение в `ApplyGameStateForShot()` (около `:4191-4244`). Пример: `case "countdown": StartAttempt(); countdownRemaining = 3; ...` (около `:4203-4208`), затем `UpdateGameChrome(ClockSeconds())` (около `:4243`). Экраны до трека разбираются раньше, в `ApplyStartup` (около `:1532-1665`).

## 9. Жесты в меню

- `UpdateGestures()` (около `:2521-2562`), вызывается из `OnTick` (около `:1773`) и `DriveGestures` (около `:3046`). Условие: `gestures.Enabled && uiMode == UiMode.Game && (preGameRoot != null || onPause)`; `preGameRoot = preGame.GestureRoot` (`PreGameChrome.cs:420`): все экраны до трека, кроме входа. `onPause = stage == Stage.Play && paused && countdownRemaining <= 0 && !finalShown`.
- `NearestPoseForGestures()` (около `:2573-2584`): `if (s == null || frame == null || frame.Users.Count != 1) return null;` людей в кадре не один: жесты стоят. Вызовы: около `:2546` и около `:2709` (`TutorialUserFrame`).

## 10. История попыток (T103c)

- `AppendAttempt(bool done, double sec)` (около `:1274-1340`): берёт `lastScore`, `profiles.CurrentId`, `attemptOpen`; выходы: нет попытки в ходу; прерванная раньше трети танца; нет оценки или профиля. Название: `entry = TitleEntry(opts.Seq)` (около `:1298-1311`), иначе разбор имени записи (около `:1316-1328`). Запись: `coverage = coverageCount > 0 ? coverageSum / coverageCount : 0.0; TrialHistory.Append(historyFile, new TrialAttempt(DateTime.UtcNow, opts.Seq, style, level, typeNo, title, score.Total01, score.Errors, coverage, sec, speedFactor, done));` (около `:1331-1334`). Вызовы: финиш `done: true` (около `:3463`), `BackToLibrary` (около `:1115`), `RestartFromZero` (около `:3757`), `StopNow` (около `:4078`).
- `HistoryPath(string profileId)` (около `:1237-1238`): `Path.Combine(Path.GetDirectoryName(profilesPath), "history", profileId + ".jsonl")`.
- `DeleteHistoryFile(string profileId)` (около `:1247-1261`). Вызывается при удалении профиля (около `:1183`).

## Не найдено и отступления

- Обработчиков `SizeChanged` при смене размера окна в `MainWindow.cs` нет.
- `MultiUserReconstructor.cs` просмотрен только по сигнатурам (`Process`, `TryGetUser`, `Reset`).
- Знак горизонтали для «зеркального вида» (`BodySpot.X` в спеке) ведущий проекта задал формулой `-Topology.ScreenXSign(trackerId) * x корня` (записано в контракт, раздел «Окно»): игра рисует вид от сенсора без зеркала, а игрок, стоящий слева от напарника (смотря на экран), стоит справа от сенсора, у Kinect `x < 0`.
