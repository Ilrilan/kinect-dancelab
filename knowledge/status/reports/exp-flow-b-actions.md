# Разведка этапа B: карта тел действий ступени Play

Копия репозитория C:/work/dancelab-wt/exp-flowb, ветка main, HEAD 5fb980a (git log -1). Дата: 2026-12-22.
Бриф: .pm/task.md. Спек: specs/player/trial-architecture-change.md, этап B «идемпотентные действия» (Contract (дельта) — строки 71+, Этапы — строки 142-147).

Метод: прочитаны файлы из брифа; grep по tools/player_trial (без Regression/ и Shots/) по 24 именам из вопроса 2; счётчики по tests/DanceLab.View.Tests и tools/player_trial/Regression; карта Emit grep-ом «Emit(»; писателей StartGate grep-ом. Проверено: IRecordCardHost и IViewsHost внутри Features/AttemptFeature.cs не находятся (grep по файлу — 0); их реализации — в MainWindow.Card.cs (интерфейсы чужих фич).

Обозначения вида обращения:
- ЧП — читает признак хода (свойства держателя PlayState: state.Paused, state.PreviewMode, state.FinalShown, state.StartGate, state.CountdownRemaining, state.ResumeCountdown, state.PauseMenuOpen, state.StopPoseRollback; в фиче — закрытые пересылки paused, previewMode и т.д., AttemptFeature.cs:68-78)
- ПП — пишет признак хода
- ЧД — читает данные носителя (MediaOk, Media2Ok, VideoOk, MusicEnded, SpeedSoundFile, SpeedSoundOpened, SpeedSoundStep, media.Position, media.NaturalDuration, countdownTimer.IsEnabled, ViewCount, ClockSeconds(); в фиче — пересылки на carrierState, AttemptFeature.cs:73-89)
- ПД — пишет данные носителя (media.Play/Pause/Stop/Position/Close/Source, speedMedia.*, таймер отсчёта Stop/Start, часы хвоста музыки и резерва, поля RestartClock*/SpeedSound* у владельца)
- В — зовёт вид (IAttemptView game, GameChrome)
- ЧВ — зовёт чужого владельца (owner.* поверхностей IPlaybackOwner/IRestartOwner, host.*, чужие фичи MediaFeature/RecordCardFeature/ViewsFeature/History/Login, журнал)
- Ш — зовёт шаг автомата (StepTo/StepByFlags фичи или owner.StepTo/owner.StepByFlags; внутри — flow.Jump, AttemptFeature.cs:558-562)
- Т — зовёт другое тело (метод семейства или ядро <Имя>Core)

## Вопрос 1. Регистрация действий и тела

Регистрация: MainWindow.Input.cs, RegisterFlowActions (496-584). Отдельно CancelRow-строки (589-600): «нет» головой перехватывает действие (593-596), иначе выполняется код строки.

| Действие | Регистрация | Тело (файл:строки, включая ядра) |
|---|---|---|
| AttemptStart | MainWindow.Input.cs:548 | окно StartAttempt MainWindow.Play.cs:201 → AttemptFeature.cs:665 → AttemptRestart.cs StartAttempt 71-110; внутри: HideFinalOverlayCore (AttemptFeature.cs 778-783), SetPauseMenuCore (AttemptPlayback.cs 73-82), ClosePauseCameraScreensCore (AttemptFeature.cs 502-505), StepByFlags (AttemptFeature.cs 566-574), RestartFromZeroCore (AttemptRestart.cs 155-236), RestartAttemptCountdownCore (AttemptRestart.cs 55-64), RestartMedia.FromZero (RestartMedia.cs 17-101) |
| AttemptRestart | MainWindow.Input.cs:549 | RestartFromZero(viaStartGate:true) MainWindow.Play.cs:215 → AttemptFeature.cs:793 → AttemptRestart.cs RestartFromZero 145-149 → RestartFromZeroCore 155-236 (+ RestartMedia.FromZero 17-101) |
| AttemptPlayPause | MainWindow.Input.cs:550 | PlayOrResume MainWindow.Play.cs:186 → AttemptFeature.cs:602 → AttemptPlayback.cs 47-57 → TogglePlay 146-234 или ResumeFromPause 93-140 |
| PauseResume (CancelRow) | MainWindow.Input.cs:541 | ResumeFromPause MainWindow.Play.cs:190 → AttemptFeature.cs:627 → AttemptPlayback.cs 93-140 |
| PauseCameraOpen | MainWindow.Input.cs:551 | OpenPauseCameraScreens MainWindow.Play.cs:180 → AttemptFeature.cs 452-476 (+ TogglePlay внутрь) |
| PauseCameraClose (CancelRow) | MainWindow.Input.cs:542 | ClosePauseCameraScreens MainWindow.Play.cs:184 → AttemptFeature.cs 493-497 + ядро 502-505 |
| PauseViewsOpen | MainWindow.Input.cs:580 | OpenPauseViewsScreen AttemptFeature.cs 513-517 |
| PauseViewsClose (CancelRow) | MainWindow.Input.cs:543 | ClosePauseViewsToCamera AttemptFeature.cs 522-526 |
| AttemptFinish | MainWindow.Input.cs:552 (напрямую attemptFeature.FinishPlayback, не через Emit — комментарий 552) | AttemptFeature.cs:650 → AttemptPlayback.cs FinishPlayback 253-290 (+ ShowFinalOverlayByMode AttemptFeature.cs 691-694 → ядра 699-718 / 737-746) |
| PreviewEnd | MainWindow.Input.cs:553 | StopPreviewByButton MainWindow.Media.cs:34 → MediaFeature.cs 274-280 → EndPreview 291-320 → IAttemptActions.PreviewEnded (AttemptFeature.cs 1018-1023) |
| CountdownTick | MainWindow.Input.cs:554 | AttemptFeature.cs:670 → AttemptRestart.cs CountdownTick 113-136 |
| CountdownRestart | MainWindow.Input.cs:555 | AttemptFeature.cs:969 → AttemptRestart.cs CountdownRestart 243-255 (+ ядро RestartAttemptCountdownCore 55-64) |
| LeaveAttempt | MainWindow.Input.cs:556 | BackToLibrary MainWindow.Card.cs:37 → RecordCardFeature.cs 420-433 (+ IAttemptActions.LeaveToPreGame AttemptFeature.cs 987-998) |
| LeaveFinal | MainWindow.Input.cs:557-561 (лямбда) | HideFinalOverlay (AttemptFeature.cs 770-774 + ядро 778-783) + BackToLibrary (RecordCardFeature.cs 420-433) |
| SwitchAngle | MainWindow.Input.cs:565 | SwitchAngle MainWindow.Views.cs:52 → ViewsFeature.cs 546-632 (+ ClosePauseCameraScreens → AttemptFeature.cs 493-497) |
| PauseSecondView | MainWindow.Input.cs:566-570 (лямбда) | PickSecondView (ViewsFeature.cs 716-727) + RefreshPauseCameraScreens (AttemptFeature.cs 481-487) |
| PauseViewsCount | MainWindow.Input.cs:571-575 (лямбда) | SetViewsCount (ViewsFeature.cs 705-710) + RefreshPauseCameraScreens (AttemptFeature.cs 481-487) |
| StopPosePause | MainWindow.Input.cs:576 | FireStopPose AttemptFeature.cs 850-865 (+ EndPreview путь, TogglePlay AttemptPlayback.cs 146-234) |
| PauseSecondRowOpen | MainWindow.Input.cs:581 | OpenPauseSecondRow AttemptFeature.cs:530 |
| PauseMainRow | MainWindow.Input.cs:582 | OpenPauseMainRow AttemptFeature.cs:534 |
| PauseCameraPage | MainWindow.Input.cs:583 | TurnPauseCameraPage AttemptFeature.cs:538 (аргумент ±1 из CommandKind.PageNext/PagePrev) |

## Вопрос 4. Линза

ReadFlowState окна дословно (MainWindow.Input.cs:470-488):

```
private FlowState ReadFlowState()
{
    if (stage != Stage.Play)
    {
        return FlowState.PreGame(preGame.CurrentScreen);
    }

    return FlowState.Play(PlayLens.StepOf(new PlayFlags(
        PreviewMode: previewMode,
        FinalShown: finalShown,
        StartGate: startGate,
        CountdownRemaining: countdownRemaining,
        ResumeCountdown: resumeCountdown,
        Paused: paused,
        PauseViewsOpen: game.PauseViewsOpen,
        PauseCameraOpen: game.PauseCameraOpen,
        PauseMenuOpen: pauseMenuOpen,
        StopPoseRollback: stopPoseRollback)));
}
```

Поля окна — пересылки к фиче (MainWindow.Play.cs:59-66); открытость экранов — от вида (game.PauseViewsOpen/PauseCameraOpen, PlayLens.cs принимает их отдельными полями PlayFlags, PlayLens.cs:20-30).

PlayLens.StepOf (PlayLens.cs:42-87), приоритеты сверху вниз (первая подошедшая строка):
1. PreviewMode → Preview (45-48)
2. FinalShown → Final (49-52)
3. StartGate → WaitStartPose (53-56)
4. CountdownRemaining > 0 и ResumeCountdown → Prepare (57-60)
5. CountdownRemaining > 0 → Countdown (61-64)
6. !Paused → Playing (65-68)
7. PauseViewsOpen → PauseViews (69-72)
8. PauseCameraOpen → PauseCamera (73-76)
9. PauseMenuOpen → PauseMenu (77-80)
10. иначе Paused (81-84)
Затем: StopPoseRollback и шаг — шаг паузы → суффикс .Stop через PlaySteps.WithStop (86); IsPauseStep — восемь имён (PlaySteps.cs:70-80, 89-92).

## Вопрос 5. StartGateWanted

Дословно (AttemptFeature.cs:896):

```
internal bool StartGateWanted() => session != null || startGateSessionDemo || startGateDemoFrame != null;
```

Зависит только от сенсора/его суррогатов: session — host.Session (AttemptFeature.cs:64), startGateSessionDemo — host (97), startGateDemoFrame — host (96). Комментарий 892-895: суррогаты — для регрессии и снимков (S104, S105).

Кто зовёт StartGateWanted: AttemptRestart.cs:99 (StartAttempt), AttemptRestart.cs:163 (RestartFromZeroCore), реализация IRestartOwner.StartGateWanted (AttemptFeature.cs:1127). Кто ещё пишет StartGate: AttemptRestart.cs:188 (state.StartGate = gateHere, в RestartFromZeroCore), AttemptRestart.cs:245 (state.StartGate = false, CountdownRestart), AttemptFeature.cs:989 (startGate = false, IAttemptActions.LeaveToPreGame). StagePlay (AttemptFeature.cs:583-593) StartGate не пишет — в switch его нет. Читают: AttemptPlayback.cs:95 (ResumeFromPause), 153 (TogglePlay), AttemptFeature.cs:459 (OpenPauseCameraScreens), AttemptFeature.cs:1029 (IAttemptActions.HoldAtZero), AttemptFeature.cs:920 (UpdateStartGateTick).

## Вопрос 8. События попытки в автомат

Все места Emit( в tools/player_trial без Regression/Shots (grep; в Regression/ и Shots/ — 0):

| Место | Команда и цель | Обработчик |
|---|---|---|
| MainWindow.Play.cs:199 (пересылка окна FinishPlayback) | attemptFlow.Emit(CommandKind.PlaybackEnded, null) | конец видео — обработчик MediaEnded (MainWindow.cs:1370); конец движения у музыки — тик окна (MainWindow.Startup.cs:816). Регистрация AttemptFinish (MainWindow.Input.cs:552) идёт напрямую attemptFeature.FinishPlayback, минуя Emit (комментарий на 552: «событие — циклом было бы») |
| MainWindow.Play.cs:205 (CountdownTick) | attemptFlow.Emit(CommandKind.CountdownTick, null) | тик таймера отсчёта countdownTimer.Tick (MainWindow.cs:1185) |
| AttemptFeature.cs:840 | flow.Emit(CommandKind.StopPoseFired, tick.PlayerIndex...) | тик позы остановки UpdateStopPoseTick (AttemptFeature.cs:811), зовётся из тика окна (MainWindow.Startup.cs:836 через MainWindow.PlayGate.cs:41) |
| AttemptFeature.cs:958 | flow.Emit(CommandKind.StartPoseHeld, null) | тик ожидания начальной позы UpdateStartGateTick (AttemptFeature.cs:918), зовётся из тика окна (MainWindow.Startup.cs:837 через MainWindow.PlayGate.cs:60) |
| AttemptFlow.cs:37-40 | реализация Emit: input.Submit(new FlowCommand(kind, targetId, FlowSource.Program)) | общий вход автомата, источник Program (комментарий 15-17) |
| IAttemptFlow.cs:15 | объявление void Emit(CommandKind, string?) | контракт |

## Вопрос 1 (продолжение). Построчные таблицы тел

AttemptPlayback.cs — PlayOrResume (47-57):
| строка | код | вид |
|---|---|---|
| 49 | if (state.Paused && !state.FinalShown) | ЧП |
| 51 | ResumeFromPause(); | Т |
| 55 | TogglePlay(); | Т |

AttemptPlayback.cs — SetPauseMenu (64-69):
| 66 | SetPauseMenuCore(open); | Т |
| 67 | if (open) { owner.StepTo(PlaySteps.PauseMenu); return; } | Ш |
| 68 | owner.StepByFlags(); | Ш |

AttemptPlayback.cs — SetPauseMenuCore (73-82):
| 75 | state.PauseMenuOpen = open; | ПП |
| 78 | game.SetPauseMenuHint(owner.MenuHintText); | В + ЧВ |
| 81 | game.SetPauseMenu(open); | В |

AttemptPlayback.cs — ResumeFromPause (93-140):
| 95 | if (state.StartGate) | ЧП |
| 97 | return; | выход без шага (ожидание начальной позы) |
| 99 | if (!state.Paused || state.FinalShown || state.CountdownRemaining > 0) | ЧП |
| 101 | return; | выход без шага |
| 104 | if (!state.StopPoseRollback) | ЧП |
| 106 | TogglePlay(); return; | Т |
| 110 | state.StopPoseRollback = false; | ПП |
| 111 | var target = Math.Max(0.0, owner.StopPoseStartClock); | ЧВ (поле PlayState, PlayState.cs:32) |
| 112 | if (owner.MediaOk) | ЧД |
| 114 | media.Position = TimeSpan.FromSeconds(target); | ПД |
| 115 | if (owner.ViewCount == 2 && owner.Media2Ok) | ЧД |
| 117 | media2.Position = TimeSpan.FromSeconds(target); | ПД |
| 120 | if (!owner.VideoOk) | ЧД |
| 124 | owner.RestartClockGuardUtc = DateTime.MinValue; | ПД (restartState.ClockGuardUtc) |
| 128 | owner.RestartDiag("продолжить-откат", "clock=" + owner.Pos() + "s"); | ЧВ |
| 129 | SetPauseMenuCore(false); | Т |
| 130 | owner.ClosePauseCameraScreensCore(); | ЧВ (чужое ядро) |
| 131 | state.ResumeCountdown = true; | ПП |
| 132 | state.CountdownRemaining = 3; | ПП |
| 133 | game.SetCountdown(state.CountdownRemaining); | В + ЧП |
| 134 | game.SetCountdownOverlay(owner.UiMode != UiMode.Game); | В + ЧВ |
| 135 | game.ShowCountdown(state.CountdownRemaining); | В |
| 136 | game.ShowPrepare("Приготовиться"); | В |
| 137 | countdownTimer.Stop(); | ПД |
| 138 | countdownTimer.Start(); | ПД |
| 139 | owner.StepTo(PlaySteps.Prepare); | Ш |

AttemptPlayback.cs — TogglePlay (146-234):
| 148 | if (!owner.MediaOk) | ЧД |
| 150 | return; | выход без шага |
| 153 | if (state.StartGate || state.PreviewMode) | ЧП |
| 155 | return; | выход без шага (S104, S106) |
| 158 | if (state.Paused && state.ResumeCountdown) | ЧП |
| 160 | return; | выход без шага (отсчёт не перебивается) |
| 163 | if (state.Paused) | ЧП (ветка продолжения) |
| 165 | state.StopPoseRollback = false; | ПП |
| 166 | SetPauseMenuCore(false); | Т |
| 167 | owner.ClosePauseCameraScreensCore(); | ЧВ |
| 172 | if (owner.MusicEnded && !state.FinalShown) | ЧД + ЧП |
| 174 | owner.MusicTailClock.SetRate(owner.SpeedFactor); | ПД (часы хвоста) |
| 175 | state.Paused = false; | ПП |
| 176 | owner.StepTo(PlaySteps.Playing); | Ш |
| 177 | UpdatePlayButton(); return; | Т |
| 183 | if (MediaQuirks.IsAtEnd(media.Position, media.NaturalDuration)) | ЧД |
| 185 | owner.StepTo(owner.RestartFromZeroCore()); return; | Ш + Т (шаг из ядра рестарта) |
| 189 | media.Play(); | ПД |
| 190 | state.Paused = false; | ПП |
| 191 | if (owner.ViewCount == 2 && owner.Media2Ok) | ЧД |
| 193 | media2.Position = media.Position; | ПД |
| 194 | media2.Play(); | ПД |
| 197 | if (owner.SpeedSoundFile != null && owner.SpeedSoundOpened) | ЧД |
| 200 | var expectedResume = owner.ClockSeconds() / owner.SpeedSoundStep; | ЧД |
| 201 | speedMedia.Position = TimeSpan.FromSeconds(...); | ПД |
| 202 | owner.RestartDiag("продолжение", ...); | ЧВ |
| 203 | speedMedia.Play(); | ПД |
| 206 | owner.StepTo(PlaySteps.Playing); | Ш |
| 210 | state.StopPoseRollback = fromStopPose; | ПП |
| 211 | media.Pause(); | ПД |
| 212 | state.Paused = true; | ПП |
| 213 | if (owner.ViewCount == 2 && owner.Media2Ok) | ЧД |
| 215 | media2.Pause(); | ПД |
| 218 | if (owner.SpeedSoundFile != null) | ЧД |
| 220 | speedMedia.Pause(); | ПД |
| 223 | if (owner.MusicEnded) | ЧД |
| 225 | owner.MusicTailClock.SetRate(0); | ПД |
| 228 | SetPauseMenuCore(true); | Т |
| 229 | owner.ClosePauseCameraScreensCore(); | ЧВ |
| 230 | owner.StepTo(PlaySteps.PauseMenu); | Ш |
| 233 | UpdatePlayButton(); | Т |

AttemptPlayback.cs — UpdatePlayButton (238-243):
| 240 | game.SetPlayButton(state.Paused); | В + ЧП |
| 241 | game.SetPlaying(!state.Paused); | В + ЧП |
| 242 | game.SetPaused(state.Paused); | В + ЧП |

AttemptPlayback.cs — FinishPlayback (253-290):
| 255 | journal?.Reason("конец трека"); | ЧВ (журнал) |
| 256 | if (state.PreviewMode) | ЧП |
| 258 | owner.EndPreview(done: true, sec: owner.ClockSeconds()); return; | ЧВ (конец показа) + ЧД |
| 262 | journal?.Note("event", "попытка окончена"); | ЧВ |
| 263 | if (owner.MediaOk && !state.Paused) | ЧД + ЧП |
| 265 | media.Pause(); | ПД |
| 268 | if (owner.ViewCount == 2 && owner.Media2Ok) | ЧД |
| 270 | media2.Pause(); | ПД |
| 273 | if (owner.SpeedSoundFile != null) | ЧД |
| 275 | speedMedia.Pause(); | ПД |
| 278 | if (owner.MusicEnded) | ЧД |
| 280 | owner.MusicTailClock.SetRate(0); | ПД |
| 283 | state.Paused = true; | ПП |
| 284 | state.FinalDurationSec = owner.ClockSeconds(); | ПП (поле показа, PlayState.cs:25) + ЧД |
| 285 | owner.AppendAttemptsForAll(done: true, sec: state.FinalDurationSec); | ЧВ (история) |
| 286 | owner.ClosePauseCameraScreensCore(); | ЧВ |
| 287 | owner.ShowFinalOverlayByMode(); | ЧВ (вид + пишет FinalShown, AttemptFeature.cs:717/745) |
| 288 | owner.StepTo(PlaySteps.Final); | Ш |
| 289 | UpdatePlayButton(); | Т |

AttemptRestart.cs — RestartAttemptCountdown (47-51):
| 49 | RestartAttemptCountdownCore(); | Т |
| 50 | owner.StepTo(PlaySteps.Countdown); | Ш |

AttemptRestart.cs — RestartAttemptCountdownCore (55-64):
| 57 | var idx = owner.CountdownIndex; | ЧВ (настройка «Отсчёт») |
| 58 | state.CountdownRemaining = idx == 0 ? 3 : idx == 1 ? 4 : 5; | ПП |
| 59 | game.SetCountdown(state.CountdownRemaining); | В + ЧП |
| 60 | game.SetCountdownOverlay(owner.UiMode != UiMode.Game); | В + ЧВ |
| 61 | game.ShowCountdown(state.CountdownRemaining); | В |
| 62 | countdownTimer.Stop(); | ПД |
| 63 | countdownTimer.Start(); | ПД |

AttemptRestart.cs — StartAttempt (71-110):
| 73 | journal?.Note("event", "попытка: " + ...owner.Seq...owner.AttemptPlayersText()); | ЧВ (журнал) |
| 75 | owner.HideFinalOverlayCore(); | ЧВ |
| 76 | owner.SetPauseMenuCore(false); | ЧВ |
| 77 | owner.ClosePauseCameraScreensCore(); | ЧВ |
| 78 | state.StopPoseRollback = false; | ПП |
| 79 | state.ResumeCountdown = false; | ПП |
| 80 | game.ShowPrepare(null); | В |
| 81 | if (owner.MediaOk && !state.Paused) | ЧД + ЧП |
| 83 | media.Pause(); | ПД |
| 84 | state.Paused = true; | ПП |
| 85 | owner.UpdatePlayButton(); | ЧВ |
| 88 | owner.StepByFlags(); | Ш (промежуточный шаг) |
| 89 | if (owner.ViewCount == 2 && owner.Media2Ok) | ЧД |
| 91 | media2.Pause(); | ПД |
| 94 | if (owner.SpeedSoundFile != null) | ЧД |
| 96 | speedMedia.Pause(); | ПД |
| 99 | if (owner.StartGateWanted()) | ЧВ (сенсор) |
| 104 | owner.StepTo(RestartFromZeroCore(viaStartGate: true)); return; | Ш + Т |
| 108 | RestartAttemptCountdownCore(); | Т |
| 109 | owner.StepTo(PlaySteps.Countdown); | Ш |

AttemptRestart.cs — CountdownTick (113-136):
| 115 | state.CountdownRemaining--; | ПП |
| 116 | if (state.CountdownRemaining > 0) | ЧП |
| 118-119 | game.SetCountdown(...); game.ShowCountdown(...); | В |
| 120 | return; | выход без шага |
| 123 | countdownTimer.Stop(); | ПД |
| 124 | journal?.Reason("часы: отсчёт"); | ЧВ |
| 125 | game.SetCountdownOverlay(false); | В |
| 126 | game.ShowCountdown(null); | В |
| 127 | if (state.ResumeCountdown) | ЧП |
| 129 | state.ResumeCountdown = false; | ПП |
| 130 | game.ShowPrepare(null); | В |
| 131 | owner.TogglePlay(); return; | Т (через владельца) |
| 135 | RestartFromZero(); | Т |

AttemptRestart.cs — RestartFromZero (145-149):
| 147 | if (state.PreviewMode) { return; } | ЧП; выход без шага (показ, S106) |
| 148 | owner.StepTo(RestartFromZeroCore(viaStartGate)); | Ш + Т |

AttemptRestart.cs — RestartFromZeroCore (155-236):
| 160 | var duringCountdown = countdownTimer.IsEnabled; | ЧД |
| 163 | var gateHere = viaStartGate && owner.StartGateWanted(); | ЧВ (сенсор) |
| 164 | var stoppedAtZero = duringCountdown || gateHere; | локальный признак хода |
| 165 | if (owner.Regress != null) | ЧВ (диагностика регрессии) |
| 168-175 | owner.RestartDiagClock.Restart(); owner.RestartDiagRun++; owner.RestartDiagLines.Add(... ClockSeconds() MediaOk VideoOk state.Paused MusicEnded SpeedSoundOpened SpeedSoundStep media.SpeedRatio ...); | ЧВ + ЧД + ЧП |
| 178 | owner.AppendAttemptsForAll(done: false, sec: owner.ClockSeconds()); | ЧВ (история) |
| 179 | owner.HideFinalOverlayCore(); | ЧВ |
| 180 | owner.SetPauseMenuCore(false); | ЧВ |
| 181 | owner.ClosePauseCameraScreensCore(); | ЧВ |
| 182 | state.StopPoseRollback = false; | ПП |
| 183 | state.ResumeCountdown = false; | ПП |
| 184 | game.ShowPrepare(null); | В |
| 185 | owner.ResetStopPoseTrackers(); | ЧВ |
| 186 | owner.MusicEnded = false; | ПД |
| 187 | owner.ResetStartGateHold(); | ЧВ |
| 188 | state.StartGate = gateHere; | ПП |
| 189-192 | if (stoppedAtZero) { state.Paused = true; } | ЧП + ПП |
| 194-196 | else { state.Paused = false; } | ПП |
| 198-200 | owner.SoloBody.LastScore = null; LastScoredT = NaN; CoverageSum = 0; CoverageCount = 0; | ЧВ (сброс счётчиков) |
| 202 | if (owner.Track != null) | ЧВ |
| 204 | owner.SoloBody.Scorer = new TrialScorer(owner.Track, owner.TrialParams); | ЧВ |
| 207 | owner.SoloBody.Heading.Reset(); | ЧВ |
| 209 | if (owner.DuoAttemptOn()) | ЧВ |
| 213 | owner.StartDuoAttempt(); | ЧВ |
| 216 | RestartMedia.FromZero(owner, media, media2, speedMedia, stoppedAtZero); | Т |
| 218 | if (gateHere) | ЧП (ветка ожидания позы) |
| 222 | countdownTimer.Stop(); | ПД |
| 223 | state.CountdownRemaining = 0; | ПП |
| 224 | game.SetCountdownOverlay(false); | В |
| 225 | game.ShowCountdown(null); | В |
| 227 | else if (duringCountdown) | ЧД (ветка перезапуска отсчёта) |
| 231 | RestartAttemptCountdownCore(); | Т |
| 234 | owner.UpdatePlayButton(); | ЧВ |
| 235 | return gateHere ? PlaySteps.WaitStartPose : (duringCountdown ? PlaySteps.Countdown : PlaySteps.Playing); | шаг возвращает вызывающему |

AttemptRestart.cs — CountdownRestart (243-255):
| 245 | state.StartGate = false; | ПП |
| 246 | game.ShowStartGate(false); | В |
| 247 | owner.ResetStartGateHold(); | ЧВ |
| 248 | if (!owner.MediaOk) | ЧД |
| 250 | owner.FallbackClock.Restart(); | ПД (часы резерва) |
| 253 | RestartAttemptCountdownCore(); | Т |
| 254 | owner.StepTo(PlaySteps.Countdown); | Ш |

RestartMedia.cs — FromZero (17-101), тело ядра рестарта:
| 19 | if (owner.MediaOk) | ЧД |
| 21 | if (stoppedAtZero) | ЧП (параметр от ядра) |
| 27-28 | media.Stop(); media.Position = TimeSpan.Zero; | ПД |
| 29 | if (owner.ViewCount == 2 && owner.Media2Ok) | ЧД |
| 31-32 | media2.Stop(); media2.Position = TimeSpan.Zero; | ПД |
| 35 | if (!owner.VideoOk) | ЧД |
| 39 | owner.RestartClockGuardUtc = DateTime.MinValue; | ПД |
| 42 | else if (owner.VideoOk) | ЧД |
| 48-50 | media.Stop(); media.Position = TimeSpan.Zero; media.Play(); | ПД |
| 51 | if (owner.ViewCount == 2 && owner.Media2Ok) | ЧД |
| 53-55 | media2.Stop(); media2.Position = TimeSpan.Zero; media2.Play(); | ПД |
| 58 | else (музыка) | ветка |
| 63 | var restartSource = media.Source; | ЧД |
| 64 | media.Close(); | ПД |
| 65 | owner.RestartDiag("музыка-закрыта", string.Empty); | ЧВ |
| 66-67 | media.Source = restartSource; media.Play(); | ПД |
| 72-74 | owner.RestartClockGuardUtc = UtcNow; RestartClockStartUtc = MinValue; RestartClockFixes = 0; | ПД |
| 77 | if (owner.SpeedSoundFile != null && owner.SpeedSoundOpened) | ЧД |
| 81 | speedMedia.Close(); | ПД |
| 82 | owner.RestartDiag("второй-закрыт", string.Empty); | ЧВ |
| 83-85 | owner.SpeedSoundOpened = false; SpeedSoundAppliedUtc = UtcNow; SpeedSoundPendingSource = owner.SpeedSoundFile; | ПД |
| 88 | else (носителя нет) | ветка |
| 90 | if (owner.CurrentMusicFile != null) | ЧД |
| 93 | owner.MediaGeneration++; | ПД |
| 94-96 | owner.SetStatus("Музыка не открылась..."); | В (строка статуса) + ЧВ |
| 99 | owner.FallbackClock.Restart(); | ПД |

AttemptFeature.cs — FireStopPose (850-865):
| 852 | journal?.Reason("поза остановки танца"); | ЧВ |
| 853 | if (previewMode) | ЧП |
| 855 | EndPreview(done: false, sec: ClockSeconds()); return; | ЧВ (конец показа) |
| 859 | state.StopPoseStartClock = double.IsNaN(stopPose.HoldStartTrackSec(playerIndex)) ? ClockSeconds() : ...; | ПП (поле PlayState) + ЧВ |
| 860 | stopPoseRollback = true; | ПП |
| 861 | ResetStopPoseTrackers(); | Т |
| 862 | RestartDiag("поза-остановки", ...); | ЧВ |
| 864 | TogglePlay(fromStopPose: true); | Т |

AttemptFeature.cs — OpenPauseCameraScreens (452-476):
| 454 | if (uiMode != UiMode.Game || stage != Stage.Play) | ЧВ (режим и ступень) |
| 456 | return; | выход без шага |
| 459 | if (startGate || countdownRemaining > 0) | ЧП |
| 461 | return; | выход без шага |
| 464 | if (!paused) | ЧП |
| 466 | TogglePlay(); | Т |
| 467 | if (!paused) | ЧП |
| 469 | return; | выход без шага (пауза не встала) |
| 473 | game.SetPauseCameraScreens(CardViewCameras(), CameraNumber(currentCamera), viewCount, CameraNumber(secondViewCamera)); | В + ЧВ (Views) |
| 474 | game.OpenPauseCamera(); | В |
| 475 | StepTo(PlaySteps.PauseCamera); | Ш |

AttemptFeature.cs — ClosePauseCameraScreens (493-497) и ядро (502-505):
| 495 | ClosePauseCameraScreensCore(); | Т |
| 496 | StepByFlags(); | Ш |
| 504 | game.ClosePauseCameraScreens(); | В (ядро) |

AttemptFeature.cs — OpenPauseViewsScreen (513-517):
| 515 | game.OpenPauseViews(); | В |
| 516 | StepTo(PlaySteps.PauseViews); | Ш |

AttemptFeature.cs — ClosePauseViewsToCamera (522-526):
| 524 | game.ClosePauseViewsToCamera(); | В |
| 525 | StepTo(PlaySteps.PauseCamera); | Ш |

AttemptFeature.cs — тонкие методы (T111f3b3): OpenPauseSecondRow (530) game.OpenPauseSecondRow() — В; OpenPauseMainRow (534) game.OpenPauseMainRow() — В; TurnPauseCameraPage (538) game.TurnPauseCameraPage(step) — В (аргумент ±1 из CommandKind).

AttemptFeature.cs — служебные: Outcome (548-553): 550 if (previewMode) return Preview — ЧП; 551 if (finalShown) return Final — ЧП; 552 return stopPoseRollback && PlaySteps.IsPauseStep(step) ? WithStop(step) : step — ЧП. StepTo (558-562): 560 if (flow.Step.Length == 0) return — гвард ступени Play; 561 flow.Jump(Outcome(step)) — запись шага (единственный путь). StepByFlags (566-574): 568 StepTo(PlayLens.StepOf(new PlayFlags(...))) — Ш; входы линзы: previewMode, finalShown, startGate, countdownRemaining, resumeCountdown, paused (ЧП), game.PauseViewsOpen, game.PauseCameraOpen (ЧВ вид), pauseMenuOpen, stopPoseRollback (ЧП).

## Вопрос 2. Кто зовёт тела

Код игры (tools/player_trial без Regression/ и Shots/), вызовы с file:line:

- TogglePlay: AttemptPlayback.cs:55 (PlayOrResume), AttemptPlayback.cs:106 (ResumeFromPause), AttemptRestart.cs:131 (CountdownTick, owner.TogglePlay), AttemptFeature.cs:466 (OpenPauseCameraScreens), AttemptFeature.cs:864 (FireStopPose), AttemptFeature.cs:1128 (реализация IRestartOwner.TogglePlay). Регрессия: 2 вызова (UiRegression.cs:1134, PreGameRegression.cs:2192). Тесты (tests/DanceLab.View.Tests): 4 файла, 8 вызовов.
- PlayOrResume: MainWindow.Input.cs:550 (регистрация AttemptPlayPause), MainWindow.cs:1178 (кнопка playButton), MainWindow.cs:1795 (клавиша вне ступени Play), MainWindow.Play.cs:186 (пересылка), AttemptFeature.cs:602 (пересылка). Регрессия: 0. Тесты: 1 файл, 3 вызова.
- ResumeFromPause: MainWindow.Input.cs:541 (CancelRow PauseResume), AttemptPlayback.cs:51 (PlayOrResume), MainWindow.Play.cs:190 и AttemptFeature.cs:627 (пересылки). Регрессия: 0. Тесты: 2 файла, 3 вызова.
- RestartFromZero: MainWindow.Input.cs:549 (регистрация AttemptRestart, viaStartGate:true), MainWindow.cs:1179 (кнопка restartButton), MainWindow.cs:1804 (клавиша «Сначала»), AttemptRestart.cs:135 (CountdownTick), AttemptFeature.cs:1054 (реализация IAttemptActions.RestartFromZero), RecordCardFeature.cs:278 → 562 (LoadRecord), MainWindow.Play.cs:215 и AttemptFeature.cs:793 (пересылки). Регрессия: 1 вызов (PreGameRegression.cs:2333). Тесты: 8 файлов, 12 вызовов.
- RestartFromZeroCore: AttemptRestart.cs:104 (StartAttempt), AttemptRestart.cs:148 (RestartFromZero), AttemptPlayback.cs:185 (TogglePlay, конец трека), AttemptFeature.cs:1012 (BeginPreview), AttemptFeature.cs:800 (пересылка для IPlaybackOwner:1083). Регрессия: 0. Тесты: 2 файла, 4 вызова.
- StartAttempt: MainWindow.Input.cs:548 (регистрация AttemptStart), MainWindow.cs:1180 (attemptButton), MainWindow.cs:1181 (finalRetryButton), MainWindow.cs:1644 (preGame.PreviewDanceSelected), MainWindow.cs:1645 (preGame.PreviewDoneDanceSelected), AttemptFeature.cs:753 (FinalRetry), AttemptFeature.cs:1038 (реализация IAttemptActions.StartAttempt), RecordCardFeature.cs:271 → 387 (открытие карточки). Регрессия: 0. Тесты: 6 файлов, 8 вызовов.
- RestartAttemptCountdown: в коде игры вызовов нет — только определение AttemptRestart.cs:47 и пересылка AttemptFeature.cs:657 (grep по tools/player_trial). RegisterFlowActions его не зовёт. Тесты: 2 файла, 2 вызова.
- RestartAttemptCountdownCore: AttemptRestart.cs:49 (RestartAttemptCountdown), 108 (StartAttempt), 231 (RestartFromZeroCore), 253 (CountdownRestart). Тесты: 0, регрессия: 0.
- FinishPlayback: MainWindow.Input.cs:552 (регистрация AttemptFinish, напрямую фича), MainWindow.cs:1370 (MediaEnded), MainWindow.Startup.cs:816 (тик музыки), MainWindow.Play.cs:199 (пересылка окна → Emit PlaybackEnded), AttemptFeature.cs:650 (пересылка), AttemptPlayback.cs:253 (определение). Регрессия: 1 вызов (PreGameRegression.cs:2309, attemptFeature.FinishPlayback напрямую). Тесты: 4 файла, 6 вызовов.
- FireStopPose: MainWindow.Input.cs:576 (регистрация StopPosePause). Событие приходит Emit-ом StopPoseFired (AttemptFeature.cs:840). Регрессия: 0. Тесты: 2 файла, 2 вызова.
- SetPauseMenu: в коде игры внешних вызовов нет — только определения AttemptPlayback.cs:64, AttemptFeature.cs:610 и пересылка окна MainWindow.Play.cs:188 (GameChrome.cs:902 и 1302 — одноимённый метод вида, не фича). Регрессия: 0. Тесты: 7 файлов, 19 вызовов.
- SetPauseMenuCore: AttemptPlayback.cs:66 (SetPauseMenu), 129 (ResumeFromPause), 166 и 228 (TogglePlay), AttemptRestart.cs:76 (StartAttempt, через owner), AttemptRestart.cs:180 (RestartFromZeroCore, через owner), AttemptFeature.cs:993 (LeaveToPreGame), AttemptFeature.cs:1003 (BeginPreview), AttemptFeature.cs:1122 (реализация IRestartOwner.SetPauseMenuCore). Регрессия: 0. Тесты: 3 файла, 4 вызова.
- ClosePauseCameraScreens: MainWindow.Input.cs:542 (CancelRow PauseCameraClose), MainWindow.Input.cs:901 (смена оформления, комментарий 899-900), MainWindow.cs:1326 (отказ носителя), ViewsFeature.cs:172 → 562, 569, 594, 618 (выбор ракурса), AttemptFeature.cs:1056 (реализация IAttemptActions). Регрессия: 0. Тесты: 6 файлов, 6 вызовов.
- ClosePauseCameraScreensCore: AttemptPlayback.cs:130 (ResumeFromPause), 167 и 229 (TogglePlay), 286 (FinishPlayback), AttemptRestart.cs:77 (StartAttempt), 181 (RestartFromZeroCore), AttemptFeature.cs:495 (ClosePauseCameraScreens), 994 (LeaveToPreGame), реализации 1084 (IPlaybackOwner) и 1123 (IRestartOwner). Регрессия: 0. Тесты: 3 файла, 3 вызова.
- HideFinalOverlay: MainWindow.Input.cs:559 (лямбда LeaveFinal), MainWindow.cs:1182 (finalCloseButton), RecordCardFeature.cs:274 → 467 (LoadRecord), AttemptFeature.cs:1040 (реализация IAttemptActions), AttemptFeature.cs:770 (определение). Регрессия: 2 вызова (MusicRegression.cs:207, 468). Тесты: 5 файлов, 7 вызовов.
- HideFinalOverlayCore: AttemptRestart.cs:75 (StartAttempt), 179 (RestartFromZeroCore), AttemptFeature.cs:762 (FinalToTracks), 772 (HideFinalOverlay), 1002 (BeginPreview), AttemptFeature.cs:1121 (реализация IRestartOwner.HideFinalOverlayCore). Регрессия: 0. Тесты: 2 файла, 2 вызова.
- ShowFinalOverlay: MainWindow.Play.cs:207 (пересылка окна), AttemptFeature.cs:682 (определение); в коде игры внешних вызовов нет. Регрессия: 2 вызова (UiRegression.cs:902, 935). Тесты: 1 файл, 3 вызова.
- ShowFinalOverlayByMode: AttemptPlayback.cs:287 (FinishPlayback, через owner), AttemptFeature.cs:684 (ShowFinalOverlay), AttemptFeature.cs:1085 (реализация IPlaybackOwner). Регрессия: 0. Тесты: 1 файл, 1 вызов.
- ResetForNewRecord: RecordCardFeature.cs:464 (LoadRecord). Регрессия: 0. Тесты: 6 файлов, 7 вызовов.
- BeginPreview: MediaFeature.cs:266 (StartPreview; StartPreview зовёт preGame.PreviewWatchSelected — MainWindow.cs:1643). Регрессия: 0. Тесты: 6 файлов, 7 вызовов.
- EndPreview: AttemptPlayback.cs:258 (FinishPlayback, через owner.EndPreview), AttemptFeature.cs:855 (FireStopPose), MediaFeature.cs:278 (StopPreviewByButton), MediaFeature.cs:163 (реализация IMediaActions.EndPreview), пересылки AttemptFeature.cs:110 и 1078. Регрессия: 0. Тесты: 4 файла, 4 вызова.
- StagePlay: в коде игры — реализация IGameChecks.StagePlay (MainWindow.Play.cs:248-255) и AttemptFeature.cs:583 (определение); зовут водители регрессий через Checks.StagePlay. Регрессия: 7 вызовов (MusicRegression.cs:472, UiRegression.cs:899, PreGameRegression.cs:2152, 2182, 2305, 2341 и ещё один по grep). Тесты: 1 файл, 7 вызовов.
- StepByFlags: AttemptPlayback.cs:68 (SetPauseMenu), AttemptRestart.cs:88 (StartAttempt), AttemptFeature.cs:496 (ClosePauseCameraScreens), 773 (HideFinalOverlay), 984 (ResetForNewRecord), 1022 (PreviewEnded), реализации 1082 (IPlaybackOwner) и 1126 (IRestartOwner). Регрессия: 0. Тесты: 3 файла, 3 вызова.
- StepTo: AttemptPlayback.cs:67, 139, 176, 185, 206, 230, 288; AttemptRestart.cs:50, 104, 109, 148, 254; AttemptFeature.cs:475 (OpenPauseCameraScreens), 516 (OpenPauseViewsScreen), 525 (ClosePauseViewsToCamera), 685 (ShowFinalOverlay), 726 (ShowFinalOverlayDuo), 1015 (BeginPreview); реализации 1081 (IPlaybackOwner.StepTo) и 1125 (IRestartOwner.StepTo). Регрессия: 0. Тесты: 4 файла, 4 вызова.

## Вопрос 3. Ветвления тел

- PlayOrResume (AttemptPlayback.cs:47-57): 49 if (state.Paused && !state.FinalShown) — ЧП; true → ResumeFromPause() (51), false → TogglePlay() (55); шаг пишет выбранный вход.
- ResumeFromPause (93-140): 95 if (state.StartGate) — ЧП, выход (97); 99 if (!state.Paused || state.FinalShown || state.CountdownRemaining > 0) — ЧП, выход (101); 104 if (!state.StopPoseRollback) — ЧП, true → TogglePlay() и выход (106); иначе откат: ПД media/media2.Position, ПП StopPoseRollback=false, ResumeCountdown=true, CountdownRemaining=3, ПД таймер, вид SetCountdown/SetCountdownOverlay/ShowCountdown/ShowPrepare, шаг Prepare (139).
- TogglePlay (146-234): 148 if (!owner.MediaOk) — ЧД, выход (150); 153 if (state.StartGate || state.PreviewMode) — ЧП, выход (155); 158 if (state.Paused && state.ResumeCountdown) — ЧП, выход (160); 163 if (state.Paused) — ЧП, ветка продолжения: 172 if (owner.MusicEnded && !state.FinalShown) — ЧД+ЧП: часы хвоста, ПП Paused=false, шаг Playing (176); 183 if (MediaQuirks.IsAtEnd(media.Position, media.NaturalDuration)) — ЧД: owner.StepTo(owner.RestartFromZeroCore()) (185), шаг из ядра; иначе ПД Play(), шаг Playing (206); ветка else (пауза): ПП StopPoseRollback=fromStopPose (210), ПД Pause(), ПП Paused=true (212), SetPauseMenuCore(true) (228), ядро экранов (229), шаг PauseMenu (230).
- StartAttempt (AttemptRestart.cs:71-110): 81 if (owner.MediaOk && !state.Paused) — ЧД+ЧП, пауза носителя; 89 if (owner.ViewCount == 2 && owner.Media2Ok) — ЧД, media2.Pause; 94 if (owner.SpeedSoundFile != null) — ЧД, speedMedia.Pause; 99 if (owner.StartGateWanted()) — ЧВ, true → owner.StepTo(RestartFromZeroCore(viaStartGate:true)) (104) и выход; false → RestartAttemptCountdownCore() (108) и шаг Countdown (109). Промежуточный StepByFlags (88).
- RestartFromZero (145-149): 147 if (state.PreviewMode) — ЧП, выход без шага; иначе owner.StepTo(RestartFromZeroCore(viaStartGate)) (148).
- RestartFromZeroCore (155-236): 165 if (owner.Regress != null) — ЧВ, диаг-строка; 189 if (stoppedAtZero) — ЧП (duringCountdown || gateHere): Paused=true (191), иначе Paused=false (195); 202 if (owner.Track != null) — ЧВ, новый скорер (204); 209 if (owner.DuoAttemptOn()) — ЧВ, StartDuoAttempt (213); 218 if (gateHere) — ЧП: таймер Stop (222), CountdownRemaining=0 (223), вид без отсчёта (224-225); 227 else if (duringCountdown) — ЧД: RestartAttemptCountdownCore() (231); 235 return gateHere ? WaitStartPose : (duringCountdown ? Countdown : Playing).
- FinishPlayback (253-290): 256 if (state.PreviewMode) — ЧП → owner.EndPreview(done:true, ...) и выход (258); 263 if (owner.MediaOk && !state.Paused) — ЧД+ЧП → media.Pause() (265); 268, 273, 278 — ЧД: media2.Pause, speedMedia.Pause, часы хвоста в 0; далее ПП Paused=true (283), история (285), ядро экранов (286), ShowFinalOverlayByMode (287), шаг Final (288).
- SetPauseMenu (64-69): 67 if (open) — данные аргумента: открытие → шаг PauseMenu и выход; закрытие → owner.StepByFlags() (68).
- FireStopPose (850-865): 853 if (previewMode) — ЧП → EndPreview(done:false) и выход (855); иначе ПП StopPoseStartClock (859), ПП StopPoseRollback=true (860), сброс трекеров (861), TogglePlay(fromStopPose:true) (864) — шаг пишет TogglePlay (PauseMenu).
- OpenPauseCameraScreens (452-476): 454 if (uiMode != UiMode.Game || stage != Stage.Play) — ЧВ, выход; 459 if (startGate || countdownRemaining > 0) — ЧП, выход; 464 if (!paused) — ЧП: TogglePlay() (466) и 467 if (!paused) — ЧП, выход (пауза не встала); иначе вид SetPauseCameraScreens/OpenPauseCamera и шаг PauseCamera (475).
- CountdownTick (113-136): 116 if (state.CountdownRemaining > 0) — ЧП: вид (118-119) и выход; 127 if (state.ResumeCountdown) — ЧП: ПП ResumeCountdown=false (129), ShowPrepare(null) (130), owner.TogglePlay() (131) и выход; иначе RestartFromZero() (135) — шаг от него.
- CountdownRestart (243-255): ветвление одно: 248 if (!owner.MediaOk) — ЧД → owner.FallbackClock.Restart() (250); всегда ПП StartGate=false (245), ядро отсчёта (253), шаг Countdown (254).

Все места, где пишется или возвращается шаг (с условием):
- AttemptPlayback.cs:67 (SetPauseMenu, открытие), 68 (закрытие, шаг по полям), 139 (ResumeFromPause, ветка отката), 176 (TogglePlay, MusicEnded и не финал), 185 (TogglePlay, условие IsAtEnd — шаг из ядра), 206 (TogglePlay, продолжение с места), 230 (TogglePlay, ветка паузы), 288 (FinishPlayback, не показ).
- AttemptRestart.cs:50 (RestartAttemptCountdown, всегда), 88 (StartAttempt, промежуточный по полям), 104 (StartAttempt, условие StartGateWanted — шаг из ядра), 109 (StartAttempt, без гейта), 148 (RestartFromZero, не показ), 235 (возврат шага ядра: WaitStartPose / Countdown / Playing по gateHere / duringCountdown), 254 (CountdownRestart, всегда).
- AttemptFeature.cs:475 (OpenPauseCameraScreens, пауза встала), 516 (OpenPauseViewsScreen), 525 (ClosePauseViewsToCamera), 561 (flow.Jump внутри StepTo; гвард 560 — вне ступени молчит), 568 (StepByFlags → PlayLens.StepOf), 685 (ShowFinalOverlay), 726 (ShowFinalOverlayDuo), 1015 (BeginPreview, всегда Preview).
- Перезапись в Outcome (550-552): PreviewMode → Preview (550), FinalShown → Final (551), StopPoseRollback → суффикс .Stop у шагов паузы (552).

## Вопрос 6. Программные входы фичи

IAttemptActions.ResetForNewRecord (AttemptFeature.cs:976-985), построчно:
| 978 | paused = false; | ПП |
| 979 | SetPauseMenuCore(false); | Т |
| 980 | stopPoseRollback = false; | ПП |
| 981 | resumeCountdown = false; | ПП |
| 982 | countdownTimer.Stop(); | ПД |
| 983 | ResetStopPoseTrackers(); | Т |
| 984 | StepByFlags(); | Ш (на ступени; вне — только данные носителя, комментарий 984) |

Шаг: StepByFlags; Emit — нет. Зовёт: RecordCardFeature.cs:464 (LoadRecord, причина: новая запись — пауза снята, меню, отметка отката и отсчёт сброшены, комментарий на 464).

IAttemptActions.BeginPreview (AttemptFeature.cs:1000-1016), построчно:
| 1002 | HideFinalOverlayCore(); | Т |
| 1003 | SetPauseMenuCore(false); | Т |
| 1004 | stopPoseRollback = false; | ПП |
| 1005 | resumeCountdown = false; | ПП |
| 1006 | countdownTimer.Stop(); | ПД |
| 1007 | countdownRemaining = 0; | ПП |
| 1008 | game.SetCountdownOverlay(false); | В |
| 1009 | game.ShowCountdown(null); | В |
| 1010 | game.ShowPrepare(null); | В |
| 1011 | ResetStopPoseTrackers(); | Т |
| 1012 | RestartFromZeroCore(); | Т (возвращённый шаг отброшен, переход не пишется) |
| 1013 | previewMode = true; | ПП |
| 1014 | game.SetPreview(true); | В |
| 1015 | StepTo(PlaySteps.Preview); | Ш (из библиотеки StepTo молчит, комментарий 1015) |

Шаг: Preview через StepTo; Emit — нет. Зовёт: MediaFeature.cs:266 (StartPreview; StartPreview зовёт preGame.PreviewWatchSelected — MainWindow.cs:1643).

IAttemptActions.PreviewEnded (AttemptFeature.cs:1018-1023), построчно:
| 1020 | previewMode = false; | ПП |
| 1021 | game.SetPreview(false); | В |
| 1022 | StepByFlags(); | Ш (на ступени; вне — данные носителя) |

Шаг: StepByFlags; Emit — нет. Зовёт: MediaFeature.cs:293 (EndPreview, «режим показа выключен»).

EndPreview (MediaFeature.cs:291-320), построчно:
| 293 | Attempt.PreviewEnded(); | Т (чужая фича → команда фичи попытки) |
| 294 | WritePreviewRows(sec, done); | ЧВ (история) |
| 295 | if (host.MediaOk && !Attempt.Paused) | ЧД + ЧП (Attempt.Paused, реализация 974) |
| 297 | media.Pause(); | ПД |
| 298 | Attempt.Hold(); | ЧВ (ПП paused=true внутри фичи, реализация 975) |
| 301 | if (host.ViewCount == 2 && host.Media2Ok) | ЧД |
| 303 | host.Media2.Pause(); | ПД |
| 306 | if (host.SpeedSoundFile != null) | ЧД |
| 308 | host.SpeedMedia.Pause(); | ПД |
| 311 | if (host.MusicEnded) | ЧД |
| 313 | host.SetTailClockRate(0); | ПД |
| 316 | Attempt.UpdatePlayButton(); | ЧВ |
| 317 | game.HideAllOverlays(); | В |
| 318 | Login.ShowPreGame(true); | ЧВ |
| 319 | host.ShowPreviewDoneScreen(); | ЧВ |

Шаг: сама не пишет (шаг даёт PreviewEnded → StepByFlags); Emit — нет. Зовут: MediaFeature.cs:278 (StopPreviewByButton), AttemptFeature.cs:855 (FireStopPose), AttemptPlayback.cs:258 (FinishPlayback через owner.EndPreview, пересылки 1078/110), MediaFeature.cs:163 (реализация IMediaActions).

StopPreviewByButton (MediaFeature.cs:274-280), построчно:
| 276 | if (host.PreviewMode) | ЧП |
| 278 | EndPreview(done: false, sec: host.ClockSeconds()); | Т |

Зовёт: регистрация PreviewEnd (MainWindow.Input.cs:553) → окно MainWindow.Media.cs:34. Emit — нет.

Смежный вход (нужен для LeaveAttempt): IAttemptActions.LeaveToPreGame (AttemptFeature.cs:987-998): 989 startGate=false ПП; 990 ResetStartGateHold() Т; 991 previewMode=false ПП; 992 game.SetPreview(false) В; 993 SetPauseMenuCore(false) Т; 994 ClosePauseCameraScreensCore() Т; 995 stopPoseRollback=false ПП; 996 resumeCountdown=false ПП; 997 countdownTimer.Stop() ПД; шаг не пишет (следом окно меняет ступень, IAttemptActions.cs:28-31). Зовёт: RecordCardFeature.cs:423 (BackToLibrary).

## Вопрос 7. Команды носителя вне строк (IAttemptActions)

Тела (AttemptFeature.cs, явные реализации интерфейса, дословно):
| 974 | bool IAttemptActions.Paused => paused; | чтение признака хода |
| 975 | void IAttemptActions.Hold() => paused = true; | ПП |
| 1025 | void IAttemptActions.ResumeOrHold(bool resume) => paused = !resume; | ПП |
| 1027-1032 | bool IAttemptActions.HoldAtZero(bool previewScreenOpen) { var hold = startGate || previewScreenOpen; paused = hold; return hold; } | ЧП + ПП, возвращает hold |
| 1036 | void IAttemptActions.UpdatePlayButton() => UpdatePlayButton(); | В (тело AttemptPlayback.cs:238-243) |
| 1038 | void IAttemptActions.StartAttempt() => StartAttempt(); | Т |
| 1040 | void IAttemptActions.HideFinalOverlay() => HideFinalOverlay(); | Т |
| 1042 | void IAttemptActions.RecomputeStopPoseIntervals() => RecomputeStopPoseIntervals(); | ЧВ (StopPoseWatcher) |
| 1050 | IReadOnlyList<...> IAttemptActions.StopPoseIntervals => stopPose.Intervals; | ЧВ |
| 1052 | void IAttemptActions.SetStopPoseIntervals(...) => stopPose.SetIntervals(intervals); | ЧВ |
| 1054 | void IAttemptActions.RestartFromZero() => RestartFromZero(); | Т |
| 1056 | void IAttemptActions.ClosePauseCameraScreens() => ClosePauseCameraScreens(); | Т |
| 1058 | void IAttemptActions.ResetBodyCalibration() => ResetBodyCalibration(); | Т |

Кто зовёт из чужих фич и окна (file:line, причина — комментарий строки):
- Hold: RecordCardFeature.cs:378 («пауза — команда хода (T111f3-lite)», предложение показа), RecordCardFeature.cs:424 (BackToLibrary, уход ставит паузу), MediaFeature.cs:298 (конец показа).
- ResumeOrHold: MainWindow.cs:1278 (MediaOpened, ветка pendingRestore: «команда хода вместо прямой записи паузы»; media.Play()/Pause() остаются в обработчике, IAttemptActions.cs:42-44).
- HoldAtZero: MainWindow.cs:1295 (MediaOpened, ветка ожидания: носитель держится на нуле; экран показа считает окно, IAttemptActions.cs:46-49).
- Paused (чтение): RecordCardFeature.cs:378 и 424 (ветки media.Pause), MediaFeature.cs:295 (конец показа).
- UpdatePlayButton: MediaFeature.cs:316 (конец показа); в RecordCardFeature — через окно (RecordCardFeature.cs:381 и 430).
- StartAttempt: RecordCardFeature.cs:271 → 387 (открытие карточки без предложения показа: «Сразу танцевать», S66).
- HideFinalOverlay: RecordCardFeature.cs:274 → 467 (LoadRecord: новый заход — финала быть не должно, T20).
- RestartFromZero: RecordCardFeature.cs:278 → 562 (LoadRecord: «RestartFromZero подходит для свежей записи», комментарий 558-559).
- ClosePauseCameraScreens: ViewsFeature.cs:172 → 562, 569, 594, 618 («выбор ракурса закрывает экраны ракурсов (S55, T109le)»).
- RecomputeStopPoseIntervals: RecordCardFeature.cs:275 → 500 (загрузка записи) и 679 («порог интервалов позы масштабируется скоростью»).
- ResetBodyCalibration: ProfilesFeature.cs:129 → 256 (смена профиля, S67); окно MainWindow.Play.cs:174 → MainWindow.Capture.cs:233 («смена трекера (T19)»).
- ResetForNewRecord / LeaveToPreGame / BeginPreview / PreviewEnded — см. Q6; SetStopPoseIntervals и StopPoseIntervals — пересылки окон для регрессий (комментарий AttemptFeature.cs:1044-1045: Regression/UiRegression.cs, Regression/DuoRegression.cs).

## Итог по семействам (для нарезки B1-B7)

- Семейство плей/пауза и меню паузы: AttemptPlayback.cs целиком (47-243), входы TogglePlay/PlayOrResume/ResumeFromPause/SetPauseMenu; ядра SetPauseMenuCore и ClosePauseCameraScreensCore зовут все остальные семейства.
- Семейство рестарт и старт: AttemptRestart.cs (47-255) + RestartMedia.cs (17-101).
- Поза остановки и конец носителя: FireStopPose (AttemptFeature.cs:850-865) → TogglePlay; FinishPlayback (AttemptPlayback.cs:253-290).
- Показ: BeginPreview/PreviewEnded (AttemptFeature.cs:1000-1023) + EndPreview/StopPreviewByButton (MediaFeature.cs:274-320).
- Экраны паузы: тонкие методы AttemptFeature.cs:513-538 + OpenPauseCameraScreens (452-476).
- Выход из попытки: BackToLibrary (RecordCardFeature.cs:420-433) + LeaveToPreGame (987-998).
- Программные входы: ResetForNewRecord, BeginPreview, PreviewEnded — шаг пишут StepByFlags/StepTo; EndPreview шага не пишет.

## Пропущено

- Точные file:line регрессионных вызовов TogglePlay, HideFinalOverlay, ShowFinalOverlay, StagePlay, RestartFromZero, FinishPlayback сняты grep-ом по Regression (перечислены выше); полная выгрузка вызовов сохранена в .pm/callers.txt (421 строка), Emit — в .pm/emit.txt.
- Прогон сборки и тестов не делал (разведка read-only, ничего не менять).
- AttemptFeature.cs до строки 380 (видовые методы StepVideoFrame/UpdateLive и др.) и после строки 1136 не читал — вне восьми вопросов.
- StepTo-вызовы в тестах даны числом (4 файла, 4 вызова) — по требованию брифа для тестов снимается только счёт.
