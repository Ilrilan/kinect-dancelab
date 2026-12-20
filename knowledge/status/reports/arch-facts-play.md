# Арх-факты: карта ступени Play в окне игрока (T111f3)

Дата: 2026-12-21. Только чтение. Факты с file:line, без выводов и предложений.

Объём: MainWindow.cs 20440 строк, GameChrome.cs 2233 строки на момент снятия (2026-12-21).
Готовые карты — ссылаться, не дублировать: `arch-facts.md` разделы A (карта MainWindow) и B (ввод);
`arch-facts-press.md` разделы D (клавиатура) и E (подписки на хромы). Номера строк обеих карт
устарели: файл сместился на ~−180..−230 строк; здесь — текущие.

## A. Флаги ступени Play

### A1. Объявления (MainWindow.cs)

| Флаг | Строка | Комментарий в объявлении |
|---|---|---|
| `paused` | 1152 | без комментария (рядом `mediaOk` 1153) |
| `countdownRemaining` | 1216 | без комментария |
| `finalShown` | 1217 | «итоговая карточка показана: жесты на паузе не читаются (S72, T77)» |
| `pauseMenuOpen` | 1226 | «меню паузы открыто (S103): открыто на любой паузе трека» |
| `resumeCountdown` | 1229 | «идёт отсчёт „Приготовиться“ после отката, а не старт попытки» |
| `startGate` | 1236 | «идёт ожидание начальной позы (S104)» |
| `previewMode` | 1241 | «идёт показ записи (S106, T109o2): без оценки и призрака игрока» |

Соседние поля хода (тот же кластер): `musicEnded` 1208, `musicEndSeconds` 1209,
`musicTailClock` 1210, `mediaEndedCount` 1211, `mediaGeneration` 1212, `pendingRestore` 1213,
`pendingResume` 1214, `speedFactor` 1215, `switchingCamera` 1218, `lastVideoSeconds` 1219;
поза остановки: `stopPoseTrackers` 1223, `stopPoseIntervals` 1224, `stopPoseDemoFrame` 1225,
`stopPoseRollback` 1227 («отметка отката: пауза пришла от позы остановки (S102)»),
`stopPoseStartClock` 1228, `stopPoseWallSec` 1230, `stopPoseLastTickUtc` 1231;
ожидание позы: `startGateReadySince` 1237, `startGateDemoFrame` 1238, `startGateSessionDemo` 1239;
показ: `previewOfferShownSeq` 1242.

### A2. Присваивания — рабочий код

| Строка | Метод | Присваивание | Комментарий рядом |
|---|---|---|---|
| 1534 | лямбда `media.MediaOpened` (ctor) | `paused = !resume;` | восстановление прежней паузы при смене ракурса (S13), pendingRestore |
| 1554 | лямбда `media.MediaOpened` (ctor) | `paused = holdAtZero;` | holdAtZero = startGate или экран PreviewOffer/PreviewDone (1550–1553): носитель стоит на нуле |
| 2511 | StartFromCard | `if (mediaOk && !paused) { media.Pause(); paused = true; }` | носитель за экраном предложения показа |
| 2580 | BackToLibrary | `startGate = false;` | «К трекам» — выход из ожидания начальной позы (S104) |
| 2582 | BackToLibrary | `previewMode = false;` | «К трекам» закрывает и режим показа (S106, T109o2) |
| 2587 | BackToLibrary | `resumeCountdown = false;` | — |
| 2589 | BackToLibrary | `paused = true` (при mediaOk && !paused) | уход в библиотеку |
| 3226 | LoadRecord | `paused = false;` | новая запись |
| 3229 | LoadRecord | `resumeCountdown = false;` | рядом 3227 SetPauseMenu(false), 3228 stopPoseRollback=false |
| 9450 | UpdateStartGateTick | `startGate = false;` | условие выполнено: обычный отсчёт попытки (S104) |
| 9527 | SetPauseMenu | `pauseMenuOpen = open;` | единственный писатель pauseMenuOpen |
| 9581 | ResumeFromPause | `resumeCountdown = true;` | отсчёт «Приготовиться» после отката |
| 9582 | ResumeFromPause | `countdownRemaining = 3;` | — |
| 9620 | TogglePlay | `paused = false;` | ветка musicEnded && !finalShown: пуск часов с места конца файла |
| 9634 | TogglePlay | `paused = false;` | продолжение с места паузы |
| 9654 | TogglePlay | `paused = true;` | постановка на паузу |
| 9722 | FinishPlayback | `paused = true;` | конец трека |
| 9735 | RestartAttemptCountdown | `countdownRemaining = idx == 0 ? 3 : idx == 1 ? 4 : 5;` | из «Отсчёт» (countdownBox) |
| 9753 | StartAttempt | `resumeCountdown = false;` | старт попытки перебивает отсчёт «Приготовиться» |
| 9758 | StartAttempt | `paused = true;` | носитель стоит до конца отсчёта |
| 9800 | CountdownTick | `resumeCountdown = false;` | конец отсчёта «Приготовиться» → TogglePlay |
| 9824 | StartPreview | `resumeCountdown = false;` | показ перебивает отсчёт |
| 9826 | StartPreview | `countdownRemaining = 0;` | — |
| 9832 | StartPreview | `previewMode = true;` | — |
| 9854 | EndPreview | `previewMode = false;` | — |
| 9860 | EndPreview | `paused = true;` | конец показа |
| 10004 | ShowFinalOverlay | `finalShown = true;` | — |
| 10052 | ShowFinalOverlayDuo | `finalShown = true;` | — |
| 10076 | HideFinalOverlay | `finalShown = false;` | — |
| 10558 | RestartFromZero | `resumeCountdown = false;` | рестарт перебивает отсчёт «Приготовиться» |
| 10563 | RestartFromZero | `startGate = gateHere;` | рестарт и пуск по концу отсчёта гейт закрывают |
| 10566 | RestartFromZero | `paused = true;` | трек стоит на нуле до конца отсчёта/ожидания |
| 10570 | RestartFromZero | `paused = false;` | — |
| 10679 | RestartFromZero (gateHere) | `countdownRemaining = 0;` | отсчёт отменён: началось ожидание позы |

Ложное срабатывание grep: 10548 (`" paused=" + paused` в diag-строке RestartFromZero) — чтение, не присваивание.

### A3. Присваивания — код снимков/проверок

| Строка | Метод | Присваивание |
|---|---|---|
| 11697, 11707, 11719, 11734, 11760 | ApplyGameStateForShot (cases pause, pause-menu, camera-view-pause, two-views, gesture-pause) | `paused = true;` |
| 11741 | ApplyGameStateForShot (case countdown) | `countdownRemaining = 3;` |
| 11749 | ApplyGameStateForShot (case final) | `paused = true;` |
| 11784 | ApplyGameStateForShot (case stop-pose) | `paused = false;` |
| 11796–11797 | ApplyGameStateForShot (case start-gate) | `startGateSessionDemo = true; startGateDemoFrame = track!.Sample(...)` |
| 11806 | ApplyGameStateForShot (case preview) | `previewMode = true;` |
| 11876 | RunTourAsync | `paused = true;` (тур ставит носитель на паузу) |

### A4. Чтения (приблизительные счётчики, grep по слову)

| Флаг | Всего | Присваиваний (раб./снимок/регресс.) | Чтений в рабочем коде | Чтений в регресс-регионе (12465+) |
|---|---|---|---|---|
| paused | 304 | 13 / 7 / 6 | 39 | 63 |
| countdownRemaining | 57 | 4 / 1 / 0 | 15 | 17 |
| finalShown | 41 | 0 / 0 / 0 (только 10004/10052/10076 раб.) | 9 | 9 |
| pauseMenuOpen | 32 | 1 / 0 / 0 | 2 | 13 |
| startGate | 28 | 3 / 0 / 0 | 6 | 7 |
| previewMode | 24 | 3 / 1 / 0 | 11 | 5 |
| resumeCountdown | 22 | 6 / 0 / 0 | 3 | 8 |

Счётчики чтений приблизительны (эвристика «внутри кавычек» на строке). Рабочие строки-чтения
(не присваивания, не строки лога, до 12465; включая объявления), полный список номеров:
1152 1216 1217 1229 1236 1241 1550 1567 1595 3418 3437 4363 4388 4515 4516 4583 4769 4822
4823 5132 5137 5140 5384 5890 6179 6187 6216 6217 7563 7570 9142 9234 9294 9415 9512 9545
9549 9583 9585 9598 9603 9608 9617 9680 9681 9682 9695 9702 9736 9738 9755 9786 9787 9789
9790 9798 9840 9857 10250 10484 10527 10831 11694 11704 11716 11731 11746 11757 11781 12460.
Ключевые: TickCore 4363 (`!paused && !finalShown` — конец движения у музыки), OnGestureShake 5890,
OnVoiceCommand 6216–6217 (onPause/onFinal), OpenPauseCameraScreens 5132/5137, UpdateStopPoseTick 9234,
UpdateStartGateTick 9415, PlayOrResume 9512, ResumeFromPause 9545/9549, TogglePlay 9598/9603/9608/9617.

## B. Поверхности GameChrome.cs

| Член | Строка | Определение |
|---|---|---|
| `PauseCameraOpen` | 529 | `=> _pauseCameraMenu.Visibility == Visibility.Visible;` |
| `PauseViewsOpen` | 532 | `=> _pauseViewsMenu.Visibility == Visibility.Visible;` |
| `PauseMenuOpen` | — | в GameChrome НЕТ (grep 0); меню отражают `SetPauseMenu(bool)` 1536 и поле окна `pauseMenuOpen` |
| `PauseCameraRoot` / `PauseViewsRoot` | ~519/523 | корни экранов для целей жестов |
| `SetPreview(bool)` | 1442 | надпись «Показ» |
| `SetPlaying(bool)` / `SetPaused(bool)` | 1470 / 1506 | — |
| `SetPauseMenu(bool open)` | 1536 | показывает/прячет планшет меню паузы |
| `ShowPrepare(string?)` | 1600 | «Приготовиться» |
| `ShowStartGate(bool)` / `SetStartGateHint` / `SetStartGateProgress` | 1608 / 1616 / 1625 | ожидание начальной позы |
| `SetStopPoseHold(bool, int)` | 1752 | плашка удержания позы |
| `ShowCountdown(int?)` | 1764 | отсчёт |
| `ShowFinal(string?, string?, string?, double=88)` | 1793 | итоговый оверлей; `ShowFinal(null,null,null)` — прятать |
| `ShowFinalDuo(columns, duration)` | 1846 | итог вдвоём |
| `OpenPauseCamera()` | 1890 | открыть экран положений |
| `ClosePauseCameraScreens()` | 1914 | закрыть оба экрана паузы |
| `ClosePauseViewsToCamera()` | 1925–1930 | `_pauseViewsMenu.Visibility = Collapsed; _pauseCameraMenu.Visibility = Visible; UpdatePausePill(); UpdatePauseIndicatorPresence();` |
| `TurnPauseCameraPage(int delta)` | 1998–2007 | граница страницы → `_pauseCameraPage = page; RebuildPauseCameraRows(); UpdatePauseCameraLayout();` |

Окно: `RefreshPauseCameraScreens` (MainWindow 5152–5158) — при `game.PauseCameraOpen || game.PauseViewsOpen`
перездаёт `game.SetPauseCameraScreens(CardViewCameras(), ...)`. `ClosePauseCameraScreens` окна
5162–5165 — одна строка `game.ClosePauseCameraScreens();`. `OpenPauseCameraScreens` 5125–5148.
`HideFinalOverlay`/`ShowFinalOverlay` — методы окна (C).

## C. Методы-переходы (MainWindow.cs), ключевые строки

- **PlayOrResume 9510–9520**: `if (paused && !finalShown) ResumeFromPause(); else TogglePlay();` (9512–9518).
- **SetPauseMenu 9525–9534**: `pauseMenuOpen = open;` (9527); при open — `game.SetPauseMenuHint(preGame.MenuHintText)` (9530); `game.SetPauseMenu(open)` (9533). Единственный писатель pauseMenuOpen.
- **ResumeFromPause 9543–9589**: гарды `startGate → return` (9545–9548); `!paused || finalShown || countdownRemaining > 0 → return` (9549–9552); без отката → `TogglePlay()` (9556); с откатом: `stopPoseRollback = false` (9560), `media.Position = target` (9564, media2 9567), `restartClockGuardUtc = DateTime.MinValue` (9574), `RestartDiag` (9578), `SetPauseMenu(false)` (9579), `ClosePauseCameraScreens()` (9580), `resumeCountdown = true; countdownRemaining = 3` (9581–9582), `game.ShowCountdown(countdownRemaining)` (9585), `game.ShowPrepare("Приготовиться")` (9586), перезапуск `countdownTimer` (9587–9588).
- **TogglePlay 9591–9675**: гарды `!mediaOk` (9593–9596); `startGate || previewMode → return` (9598–9601); `paused && resumeCountdown → return` (9603–9606). Продолжение (paused): `stopPoseRollback = false` (9610), `SetPauseMenu(false)` (9611), `ClosePauseCameraScreens()` (9612); `musicEnded && !finalShown` → `musicTailClock.SetRate(speedFactor); paused = false` (9617–9622); `MediaQuirks.IsAtEnd` → `RestartFromZero()` (9627–9631); иначе `media.Play(); paused = false` (9633–9634) + media2 (9635–9639) + speedMedia (9641–9648). Пауза (else): `stopPoseRollback = fromStopPose` (9652), `media.Pause(); paused = true` (9653–9654), media2 (9657), speedMedia (9662), `musicEnded → SetRate(0)` (9667), `SetPauseMenu(true)` (9670), `ClosePauseCameraScreens()` (9671); `UpdatePlayButton()` (9674).
- **UpdatePlayButton 9678–9683**: `playButton.Content = paused ? "▶ Плей" : "⏸ Пауза"; game.SetPlaying(!paused); game.SetPaused(paused);`
- **FinishPlayback 9692–9728**: `Reason("конец трека")` (9694); `previewMode → EndPreview(done:true)` (9695–9699); `Note("event", "попытка окончена")` (9701); паузы media/media2/speedMedia (9702–9715); `musicEnded → SetRate(0)` (9717–9720); `paused = true` (9722); `finalDurationSec` + `AppendAttemptsForAll(done:true)` (9723–9724); `ClosePauseCameraScreens()` (9725); `ShowFinalOverlay()` (9726); `UpdatePlayButton()` (9727).
- **RestartAttemptCountdown 9732–9741**: `countdownRemaining = idx==0 ? 3 : idx==1 ? 4 : 5` (9735), тексты, `game.ShowCountdown`, перезапуск countdownTimer (9739–9740).
- **StartAttempt 9745–9782**: журнал (9747); `HideFinalOverlay()` (9749); `SetPauseMenu(false)` (9750); `ClosePauseCameraScreens()` (9751); `stopPoseRollback = false` (9752); `resumeCountdown = false` (9753); `ShowPrepare(null)` (9754); пауза носителя `paused = true` (9755–9759); media2/speedMedia (9762–9770); `if (StartGateWanted()) { RestartFromZero(viaStartGate: true); return; }` (9772–9779); иначе `RestartAttemptCountdown()` (9781).
- **CountdownTick 9784–9807**: см. D.
- **ShowFinalOverlay 9953–10005**: `DuoAttemptOn() → ShowFinalOverlayDuo()` (9955–9959); тексты по score==null: «Трек закончен» / «Трек пройден» (9965–9992); `game.ShowFinal(...)` (9994–10002); `finalShown = true` (10004). **ShowFinalOverlayDuo 10014–10053**: колонки duoPlayers, `game.ShowFinalDuo(columns, duration)` (10051), `finalShown = true` (10052).
- **FinalRetry 10057–10060**: `StartAttempt();` **FinalToTracks 10064–10068**: `HideFinalOverlay(); BackToLibrary();` **HideFinalOverlay 10072–10077**: `finalCard.Collapsed; game.ShowFinal(null, null, null); finalShown = false;`
- **RestartFromZero 10525–10690+**: `previewMode → return` (10527–10530); `duringCountdown = countdownTimer.IsEnabled` (10535); `gateHere = viaStartGate && StartGateWanted()` (10538); diag-строка при Regress (10540–10551); `AppendAttemptsForAll(done:false)` (10553); `HideFinalOverlay()` (10554); `SetPauseMenu(false)` (10555); `ClosePauseCameraScreens()` (10556); `stopPoseRollback = false` (10557); `resumeCountdown = false` (10558); `ShowPrepare(null)` (10559); `ResetStopPoseTrackers()` (10560); `musicEnded = false` (10561); `ResetStartGateHold()` (10562); `startGate = gateHere` (10563); `paused = true` при stoppedAtZero, иначе `false` (10564–10571); сброс оценки/скорера (10573–10580); `StartDuoAttempt()` при duo (10584–10589); media: Stop+Position=Zero (10593–10612), видео Stop+Play (10614–10628), музыка переоткрытием (10630–10647), speedMedia переоткрытие (10649–10658); без media — `fallbackClock.Restart()` (10671); `gateHere` → `countdownTimer.Stop(); countdownRemaining = 0` (10678–10681); ветка duringCountdown 10683+ (до конца метода не дочитано).
- **BackToLibrary 2577–2598**: `AppendAttemptsForAll(done:false)` (2579); `startGate = false` (2580); `ResetStartGateHold()` (2581); `previewMode = false` (2582); `game.SetPreview(false)` (2583); `SetPauseMenu(false)` (2584); `ClosePauseCameraScreens()` (2585); `stopPoseRollback/resumeCountdown = false` (2586–2587); `countdownTimer.Stop()` (2588); `paused = true` (2589); media2/speedMedia пауза (2590–2591); `mediaGeneration++` (2593); `game.HideAllOverlays()` (2594); `UpdatePlayButton()` (2595); `preGame.Show(Menu)` (2596); `ShowPreGame(true)` (2597).
- **OpenPauseCameraScreens 5125–5148**: гарды `uiMode != Game || stage != Play` (5127–5130); `startGate || countdownRemaining > 0` (5132–5135); `!paused → TogglePlay()` (5137–5144); `game.SetPauseCameraScreens(...)` (5146); `game.OpenPauseCamera()` (5147).
- **StartFromCard 2500–2516**: `LoadRecord` (2504); `PreviewOfferWanted()` → пауза носителя `paused = true` (2511) и `preGame.Show(PreviewOffer)` (2515).
- **LoadRecord 3199–…**: сброс хода: `paused = false` (3226), `SetPauseMenu(false)` (3227), `stopPoseRollback = false` (3228), `resumeCountdown = false` (3229), `countdownTimer.Stop()` (3230), `ResetStopPoseTrackers()` (3231).

### Подписки-обработчики (ctor)

Панель Play: 1434 `playButton.Click → PlayOrResume`; 1435 `restartButton.Click → RestartFromZero(viaStartGate: true)`;
1436 `attemptButton.Click → StartAttempt`; 1437 `finalRetryButton.Click → StartAttempt` («Старт» с финала = попытка);
1438 `finalCloseButton.Click → { HideFinalOverlay(); BackToLibrary(); }`.
Полоса GameChrome: 1964 `game.PlayClick → PlayOrResume`; 1965 `game.RestartClick → RestartFromZero(true)`;
1966 `game.AttemptClick → StartAttempt`; 1967 `game.FinalRetryClick → FinalRetry`; 1968 `game.FinalCloseClick → FinalToTracks`;
1969 `game.DebugClick → SetUiMode(Debug)`; 1970 `game.BackClick → BackToLibrary`; 1971 `game.CameraMenuClick → OpenPauseCameraScreens`;
1977 `game.PauseResumeClick → ResumeFromPause`; 1978 `game.PauseRestartClick → RestartFromZero(true)`;
1979 `game.PauseCameraClick → OpenPauseCameraScreens`; 1980 `game.PauseBackClick → BackToLibrary`;
1981 `game.PreviewStopClick → StopPreviewByButton` («Остановить показ»); 1986–1995 `PauseSecondPicked`/`PauseViewsCountSelected` → Pick/SetViewsCount + `RefreshPauseCameraScreens()`.

## D. Переходы по времени (OnTick 4308 → TickCore 4321)

| Что | Где | Условие | Действие |
|---|---|---|---|
| Конец трека (музыка без видео) | TickCore 4363–4367 | `mediaOk && !videoOk && !paused && !finalShown && track.Frames.Count > 0 && t >= track.Frames[^1].TSec` | `FinishPlayback()` → пауза, итог через ShowFinalOverlay |
| Тик позы остановки | 4386 `UpdateStopPoseTick(t)`; тело 9227–9287 | guard 9234: `track == null || paused || countdownRemaining > 0 || finalShown` → ResetStopPoseTrackers | сработавший трекер → `FireStopPose(i)` (9254, 9261) |
| Пауза позой | FireStopPose 9291–9307 | StopPoseState.Fired | `Reason("поза остановки танца")` (9293); previewMode → EndPreview (9294–9298); `stopPoseStartClock = tracker.HoldStartTrackSec` (9301); `stopPoseRollback = true` (9302); `TogglePlay(fromStopPose: true)` (9306) → пауза + `SetPauseMenu(true)` (9670) |
| Снятие startGate | UpdateStartGateTick 9413–9460 (вызов 4387) | `!startGate || track == null → return` (9415); все в позе Sample(0); `heldSec >= tuning.HoldSec` (9448) | `startGate = false` (9450); `game.ShowStartGate(false)` (9451); `ResetStartGateHold()` (9452); `fallbackClock.Restart()` при !mediaOk (9455); `RestartAttemptCountdown()` (9458) |
| Уменьшение отсчёта | CountdownTick 9784–9807 (таймер countdownTimer) | `countdownRemaining--` (9786); ноль → `countdownTimer.Stop()` (9794), `Reason("часы: отсчёт")` (9795) | `resumeCountdown` → `resumeCountdown = false; ShowPrepare(null); TogglePlay()` (9798–9802); иначе `RestartFromZero()` (9806) |
| Таймер «итог настройки ушёл в меню через 4 с» | НЕ на ступени Play — PreGame: `SceneSetupDoneSec = 4.0` (747); ShowSceneSetupDone 8688–8699: `sceneSetupDoneUntil = sceneSetupClock + SceneSetupDoneSec` (8698); StepSceneSetup 8719–8723 | `sceneSetupStage == Done && sceneSetupClock >= sceneSetupDoneUntil` (8719) | `Reason("часы: итог настройки")` (8721); `FinishSceneSetup()` (8722) |

## E. Входы → методы (ступень Play)

| Вход | Строка | Метод |
|---|---|---|
| playButton.Click | 1434 | PlayOrResume |
| restartButton.Click | 1435 | RestartFromZero(viaStartGate: true) |
| attemptButton.Click | 1436 | StartAttempt |
| finalRetryButton.Click | 1437 | StartAttempt |
| finalCloseButton.Click | 1438 | HideFinalOverlay + BackToLibrary |
| game.PlayClick | 1964 | PlayOrResume |
| game.RestartClick | 1965 | RestartFromZero(true) |
| game.AttemptClick | 1966 | StartAttempt |
| game.FinalRetryClick | 1967 | FinalRetry |
| game.FinalCloseClick | 1968 | FinalToTracks |
| game.BackClick | 1970 | BackToLibrary |
| game.CameraMenuClick | 1971 | OpenPauseCameraScreens |
| game.PauseResumeClick | 1977 | ResumeFromPause |
| game.PauseRestartClick | 1978 | RestartFromZero(true) |
| game.PauseCameraClick | 1979 | OpenPauseCameraScreens |
| game.PauseBackClick | 1980 | BackToLibrary |
| game.PreviewStopClick | 1981 | StopPreviewByButton |
| Space | 2021–2025 | PlayOrResume |
| R | 2026–2030 | RestartFromZero(viaStartGate: true) |
| голос Start (карточка) | 6250–6252 | StartFromCard |
| голос Resume (onPause) | 6285–6287 | ResumeFromPause |
| голос Restart (onPause) | 6288–6290 | RestartFromZero(true) |
| голос Start (onPause) | 6291–6293 | StartAttempt |
| голос ToTracks (onPause) | 6294–6296 | BackToLibrary |
| голос Start (onFinal) | 6297–6299 | FinalRetry |
| голос ToTracks (onFinal) | 6300–6302 | FinalToTracks |
| голос PageNext/PagePrev (pauseCameraList) | 6309–6314 | game.TurnPauseCameraPage |
| покачивание, Play + PauseViewsOpen | 5878–5882 | game.ClosePauseViewsToCamera |
| покачивание, Play + PauseCameraOpen | 5884–5888 | ClosePauseCameraScreens |
| покачивание, Play + paused && !finalShown | 5890–5894 | ResumeFromPause |
| жест по кнопке | arch-facts-press.md A2 | GestureController.Activate → RaiseEvent(Click) — тот же путь, что клик |

Условия голоса: `onPause = stage == Stage.Play && paused && countdownRemaining <= 0 && !finalShown` (6216);
`onFinal = stage == Stage.Play && finalShown` (6217);
`pauseCameraList = stage == Stage.Play && onPause && game.PauseCameraOpen && !game.PauseViewsOpen` (6223–6224).
Гард обработчика: `uiMode != UiMode.Game → return` (6208–6211). Клавиатура: фокус-гард 2007–2012,
журнал клавиш 2015–2019, подписка PreviewKeyDown 2003.

## F. Прямые записи флагов из проверок/снимков (не через методы-переходы)

| Строка | Метод | Цитата |
|---|---|---|
| 11694–11700 | ApplyGameStateForShot «pause» | `if (mediaOk && !paused) { media.Pause(); paused = true; }` + `SetPauseMenu(true)` (11700) |
| 11704–11710 | «pause-menu» | то же под явным именем |
| 11716–11723 | «camera-view-pause»/«camera» | пауза + SetPauseMenu(true) + `OpenPauseCameraScreens()` (11723) |
| 11731–11734 | «two-views» | `paused = true` после SetViewCount(2) |
| 11741 | «countdown» | `countdownRemaining = 3;` |
| 11746–11749 | «final» | `paused = true` |
| 11757–11760 | «gesture-pause» | `paused = true` |
| 11781–11784 | «stop-pose» | `if (mediaOk && paused) ... paused = false;` |
| 11796–11797 | «start-gate» | `startGateSessionDemo = true; startGateDemoFrame = track!.Sample(TrackDurationSec() * 0.5);` |
| 11806 | «preview» | `previewMode = true;` |
| 11875–11877 | RunTourAsync | `media.Pause(); paused = true; UpdatePlayButton();` |
| 13118–13120 | RunMusicRegression | `mediaOk = false; fallbackClock.Restart(); paused = false;` |
| 14120–14123 | RunUiRegression | `media.Pause(); paused = true;` («итог показывают на паузе») |
| 17468–17471, 17498–17501, 17659–17662, 17695–17698 | RunPreGameRegression | `media.Pause(); paused = true; UpdatePlayButton();` (4 места) |

## G. Тесты tests/DanceLab.View.Tests

| Имя | Вхождения |
|---|---|
| `paused`, `finalShown`, `startGate`, `previewMode`, `resumeCountdown`, `countdownRemaining` | 0 во всех файлах |
| `ResumeFromPause`, `RestartFromZero`, `BackToLibrary`, `PlayOrResume`, `StartAttempt` | 0 во всех файлах |
| `TogglePlay` | 1 — MediaQuirksTests.cs |

Вне списка брифа: в каталоге есть файлы, которых не было при снятии arch-facts.md —
FlowActionsTests.cs, FlowCoordinatorTests.cs, UserInputTests.cs (T111f2b1, «Переходники:
один вход команд», DanceLab.Core.Flow, «окно не создаётся») и StartGateProgressTests.cs —
по именам брифа вхождений не дают.

## Неверно/неточно (против старых карт)

- Подписки из брифа «1460–1467» и «1990–2027» устарели: панель Play — 1434–1438; блок GameChrome — 1964–1995.
- PreviewKeyDown — 2003 (arch-facts-press: 2027), Space — 2021, R — 2026.
- OnVoiceCommand — 6205 (не 6382); onPause — 6216.
- Методы сместились: PlayOrResume 9687→9510, SetPauseMenu 9702→9525, ResumeFromPause 9720→9543,
  TogglePlay 9768→9591, FinishPlayback 9869→9692, StartAttempt 9922→9745, CountdownTick 9961→9784,
  ShowFinalOverlay 10130→9953, FinalRetry 10234→10057, FinalToTracks 10241→10064, HideFinalOverlay 10249→10072,
  RestartFromZero 10702→10525, BackToLibrary 2747→2577, LoadRecord 3369→3199, StartFromCard 2670→2500,
  OpenPauseCameraScreens 5295→5125, Refresh/ClosePauseCameraScreens 5322/5332→5152/5162,
  UpdateStopPoseTick 9404→9227, FireStopPose 9468→9291, UpdateStartGateTick 9590→9413,
  OnTick 4478→4308, TickCore 4491→4321, ApplyGameStateForShot 11865→11688.
- 10548 — не присваивание paused (строка diag-лога), grep-ложное срабатывание.

## Не подтвердил / пропущено

- Хвост RestartFromZero после 10683 (ветка duringCountdown) и контекст строк 3418, 3437, 4515–4516,
  4583, 4769, 4822–4823, 5384, 6179, 6187, 7563, 7570, 9142, 10250, 10484, 10831, 12460 из списка
  рабочих чтений — поимённо не вскрывал (номера даны списком в A4).
- StartGateWanted 9352: `session != null || startGateSessionDemo || startGateDemoFrame != null`;
  тело ResetStartGateHold 9355 не читал.
- Тела GameChrome.SetPauseMenu/ShowFinal/ShowCountdown/ShowStartGate не читал — только номера определений.
- Наблюдатели журнала RegisterJournalWatchers (MainWindow:2060, вызов 1336) — не вскрывал:
  в вопросах A–G журнала нет.
- Счётчики чтений в A4 — приблизительные (эвристика «строка с кавычкой»).
