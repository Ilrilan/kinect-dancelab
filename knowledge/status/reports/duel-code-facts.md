# Разведка кода для спеки «Два игрока» (specs/player/trial-duel.md) и изменения звука на скорости (trial-sound-change.md)

Статус: ГОТОВО (2026-12-17, 18:30). Только чтение, код не менялся. Пути от корня репозитория `C:\work\dancelab`; номера строк — на момент разведки (`MainWindow.cs` — 6805 строк, после T103c сдвинутся).

## 1. Несколько человек в кадре

- Кадр захвата: `SkeletonFrame.Users` — список `TrackedUser`, все люди кадра сразу (`src/DanceLab.Capture/Frames.cs:62-72,132-145`); кадры приходят на потоке трекера (`Frames.cs:209`).
- Kinect: до 6 тел (`BodyFrameSource.BodyCount`), в список попадают только `body.IsTracked`; `TrackedUser.Id = (int)body.TrackingId` — постоянный идентификатор Kinect, живёт между кадрами, пока тело трекается (`src/DanceLab.Capture.Kinect/KinectPoseSource.cs:265-291`).
- Достройка на каждого человека — свой `PoseReconstructor` по идентификатору (`src/DanceLab.View/MultiUserReconstructor.cs:26-57`), `TryGetUser(id, …)` (`:61`); пропавший человек удаляется вместе со своим состоянием (`:50-55`).
- Окно: сессия — `PlayerSession` (`tools/player_trial/PlayerSession.cs:17-135`), владелец — поле `session` (`MainWindow.cs:3821-3834`).
- Выбор «своего»: `NearestUserId` — минимум |Z| корня, заново на каждый кадр, без привязки к идентификатору (`MainWindow.cs:3796-3814`); вызовы: игра `UpdateLive` (`:1899`), ритуал (`:3139`), жесты (`:2582`).
- Потеря: `frame.Users.Count == 0` или выбор не удался → `ResetUserDisplay()` (`MainWindow.cs:1892-1904,1944-1950`); возврат автоматически ближайшим.
- Подсказка «в кадре двое»: только на ритуале входа, условие `frame.Users.Count > 1` (и трое тоже), поза ритуалу не подаётся (`MainWindow.cs:3131-3145`).

## 2. Узнавание по пропорциям

- Мерки: `BodyMeasures` (`src/DanceLab.Core/Profiles/BodyMeasures.cs`, `FromPose(pose, floorYm)`); версии — `UserProfile.Versions` (`src/DanceLab.Core/Profiles/UserProfile.cs:10`), дописываются при входе (`MainWindow.cs:3218-3230`).
- Расстояние: `ProfileMatcher.Similarity` — 6-мерный вектор (рост и 5 отношений), `exp(−d²/2)`; пороги `KnownAt = 0.50`, `SuggestAt = 0.15` (`src/DanceLab.Core/Profiles/ProfileMatcher.cs:25-28,82-109`).
- `RitualTracker` (`src/DanceLab.Core/Profiles/RitualTracker.cs:68`): `Update(tSec, pose, floorYm)` — привязан к потоку поз, не к идентификатору; «человека нет» = pose null (`:143-192`). Для двух людей нужен экземпляр на каждого.
- Текущий профиль: `appliedProfileId` (`MainWindow.cs:257`), `ApplyProfiles(bool openLibrary)` (`:1190-1195`), вход `EnterAs` (`:3218`), перезапись `FinishRemeasure` (`:3233`).

## 3. Игровой экран и раскладка

- Корень `shell` = `playRoot` (DockPanel) + `preGame.Root` + `gestureOverlay.Root` (`MainWindow.cs:709-714`). В `playRoot`: сверху `game.Top` (64 px), снизу `game.Bottom` (88 px), в центре `main`.
- `main`: сетка `views` из двух колонок 1\* — `videoPanel` (колонка 0) и `ghostPanel` (колонка 1) (`MainWindow.cs:666-671`); поверх — `sceneView` (режим «Сцена сенсора», `:674-689`) и `game.Overlay` (`:694-695`).
- Призраки эталона и пользователя рисует один `GhostCanvas ghost` (`MainWindow.cs:192`): `SetReference`, `SetUser`, `SetFrame`, `SetStaticView` (`tools/player_trial/GhostCanvas.cs:338-391`); скелет пользователя — из `UpdateLive` → `ghost.SetUser` (`MainWindow.cs:1929`), эталон — `ghost.SetReference` (`:1381`).
- Следящий кадр: `FrameFollower` читает `<seq>.cams.json` и даёт `ScreenBox` (`src/DanceLab.View/FrameFollower.cs:10-16`, `ScreenBox.cs:9-20`); `MainWindow.StepVideoFrame` пересчитывает рамки в пиксели панели сцены (`MainWindow.cs:1836-1874`); масштаб и пол сглаживает `SceneFollower` (`src/DanceLab.View/SceneFollower.cs:8-33`). «Кадр» — слайдер 1..3 (`GameChrome.cs:528-543`), множитель `sliderZoom` и трансформ на `MediaElement` (`MainWindow.cs:640-643`).
- Кольцо камер: `CameraRing.Layout` (`src/DanceLab.View/CameraRing.cs:12-30`), в игре — `game.CameraHost` (`MainWindow.cs:3613-3620`).
- Полный экран: `ApplyFullScreen` (`MainWindow.cs:821-838`).
- Для двух зон меняются: колонки `views` (`:666-671`), второй и третий `GhostCanvas` со своими `SceneFollower` (сейчас поля единственные: `MainWindow.cs:192,338`), выбор пользователя в `UpdateLive` (`:1899`), ритуале (`:3139`) и жестах (`:2582`), `SceneFollower.Update` (принимает одну позу).

## 4. Счёт и ход попытки

- `TrialScorer.Update` вызывается в `UpdateLive` (`MainWindow.cs:1912-1919`), раз на новый момент времени и не на паузе; там же копится покрытие. Поля `scorer`, `lastScore` (`:345-346`), `lastScoredT` (`:376`).
- `ShowFinalOverlay` (`MainWindow.cs:3516-3560`): «Трек закончен» / «Трек пройден», итог, грубые ошибки, покрытие, длительность; карточку рисует `game.ShowFinal`.
- Отсчёт: `StartAttempt` (`MainWindow.cs:3470-3489`), `countdownTimer`, `CountdownTick` (`:3491-3505`). Пауза: `TogglePlay` (`:3390-3432`). Рестарт: `RestartFromZero` (`:3755`, сброс оценки `:1358-1359`).
- Скорость: слайдер 0,2-2,0 в отладке (`:121`), игровые ступени `GameChrome.SpeedSteps` — 0,5×, 1×, 1,5×, 2× (`GameChrome.cs:286-292`); `OnSpeedChanged` (`MainWindow.cs:3703-3729`); скорость с карточки — `preGame.SpeedSelected` (`:729`).
- Привязка к одному игроку: `UpdateLive` берёт одного ближайшего; калибровка ноги, пол, заголовок взгляда — одиночные поля (`:1971-1979`, `:2202-2240`); оценка и итог — один.

## 5. Экраны до трека

- `PreGameScreen` и показ `Show(screen)` (`PreGameChrome.cs:1313`), кейсы Login / Library / Record / Tutorial / Profile (`:1452-1467`). Выбор записи: `RecordOpened`, `TakeSelected` → `OpenRecord`; `StartRequested` → `StartFromCard` (`MainWindow.cs:725-728`); «Старт» — `StartAttempt` (`:1107`).
- Экран входа: `SetRitualScene(leader, user, count, caption)` (`PreGameChrome.cs:924`), `SetRitual(state, match, hint)` (`:938`); вход — «Это я» (`LoginAccepted`, `MainWindow.cs:737-748`), автовход узнанного через `GreetHoldSec` (`:3206-3212`).
- Жесты: один курсор на окно (`gestureOverlay.Root`, `MainWindow.cs:713`); рука правая (`src/DanceLab.Core/Gestures/GestureTracker.cs:165-169`); тело — `NearestPoseForGestures` требует ровно одного человека в кадре (`MainWindow.cs:2573-2584`); на входе жесты выключены (`PreGameChrome.cs:413`).

## 6. Тесты и регрессии

`tests/DanceLab.View.Tests`: `CameraRingTests` (75), `FrameFollowerTests` (598), `FramingPlanTests` (238), `MediaQuirksTests` (36), `SceneFollowerTests` (280), `ScreenBoxTests` (51), `TourScheduleTests` (52).

Регрессии окна: `--regress media` (`MainWindow.cs:4900-4998`), `music` (`RunMusicRegression`, `:5011-5150+`), `ui` (`:5375-5440`), `pregame`, `catalog`. Состояния `--game-state`: login, login-count, login-known, login-new, login-timeout, login-timeout-new, login-remeasure, library, library-advanced, library-full, library-full-last, record, gesture-point, gesture-dwell, profile, voice-heard, tutorial-point, tutorial-dwell, tutorial-nod, tutorial-shake (`MainWindow.cs:1532-1541`); игрового состояния среди них нет.

## 7. Спеки (для ссылок)

- `specs/player/trial.md`: S1-S57; S2 «Экран делится…», S3 «Сцена показывает двух призраков…», S17 «Скорость воспроизведения…», S22 «Пауза — режим подгонки…», S26 «Кадр един для обеих половин…», S50-S57 игровой экран; разделы Contract, Tasks, Drill-down.
- `specs/player/trial-pre-game.md`: S58-S71; S59 «Вход проходит через короткий ритуал…», S60 «На ритуале известный пользователь узнаётся сразу…», S61 «Мерки тела для узнавания…», S63 «Ритуал не застревает…: в кадре двое — подсказка оставить одного».
- `specs/player/trial-ghost-sides.md`: S1-S5. `specs/player/trial-catalog.md`: S1-S10. `specs/capture/index.md`: S1-S6 (число тел напрямую не задано; верхняя граница — кодом, Kinect v2 — 6).
- `specs/player/trial-sound.md`: разделы Contract 1-8; раздел 4 «Скорость»: «Скорость применяется к музыке так же, как к видео: при открытии носителя и при смене».

## 8. Скорость и музыка

- Скорость действует на видео, призрак эталона и часы оценки одновременно (S17): `speedFactor` (`MainWindow.cs:430`) → `media.SpeedRatio` при открытии и на лету (`:577`, `:3722`), `fallbackClock.SetRate(v)` (`:3725`), `musicTailClock.SetRate` (`:3729`).
- Компенсации высоты тона в коде нет: меняется только `SpeedRatio` носителя — темп и тон меняются вместе средствами звукового тракта Windows.
- Задержка применения скорости Windows 0,2-0,5 с; замер в регрессии `music` начинается через 0,7 с (`MainWindow.cs:5102-5105`), шаг 7 (`:5102-5131`): «скорость 0,5 действует: за 1 с позиция носителя растёт на 0,5 с»; тон не проверяется.
- Масштаб времени оценки — время трека: `ClockSeconds()` (`MainWindow.cs:3369-3388`) — позиция носителя; резервные часы масштабированы `SetRate(v)`; `TrialScorer.Update(t, userFrame)` получает это `t` (`:1912-1914`), так что при 0,5× эталон и трек продвигаются согласованно, точка старта не ломается.

## Не-цели `spec/00-overview.md` (дословно, `:32-47`)

Поддержка других сенсоров глубины; межтрековая агрегация прогресса; распознавание людей (выбор профиля при старте — явный); детекция контакта; база данных как источник истины; датасеты в репозитории; групповые танцы (в AIST++ не аннотированы); прогрессивные танцы с перемещением по залу.
