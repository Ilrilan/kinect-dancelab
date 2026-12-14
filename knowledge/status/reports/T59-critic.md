# T59: критик игрового экрана и переключателя
Статус: завершено

1: ✅ Program.cs:162 (умолчание "debug"), 249-253 (--ui только game|debug), 257-262 (--game-state только play|pause|countdown|final|camera), 288-292 (--regress media|ui), WithSeq 209-210,215 (Ui, GameState, Regress в копии).
2: ✅ MainWindow.cs:442 (uiButton.Click → SetUiMode(UiMode.Game)), 610-614 (F4 в PreviewKeyDown, e.Handled = true, Game<->Debug), 587 (game.DebugClick → SetUiMode(UiMode.Debug)).
3: ✅ MainWindow.cs:1562-1603: bars=off (1570), Top/Bottom/Overlay=on (1571-1573), hudPlate=off (1574), ShowLabels=!isGame (1575), views.Margin (16,8,16,8) (1576), videoPanel (0,0,6,0) (1577), ghostPanel (6,0,0,0) (1578), angleRing: Remove из controls + Add в game.CameraHost (1582-1583), modeBox.SelectedIndex=0 в сцене (1563-1566), SetCameraMenu(false) (1591), follower.Reset + ghost.ResetFrame (1602-1603), SetTrack/SetCamera/SetSpeed/SetZoom (1597-1600).
4: ✅ MainWindow.cs:1570-1594 (bars Visible, Top/Bottom/Overlay Collapsed, hudPlate Visible, ShowLabels=true, views 0, videoPanel (10,0,5,10), ghostPanel (5,0,10,10) = инициализаторам полей 186 и 190, Insert(5, angleRing) (1588), HideAllOverlays (1594), фон 0x10,0x11,0x14 (1579) = конструктору 380; исходный индекс кольца в controls — 5 по порядку добавления 448-459).
5: ✅ SetUiMode (1554-1605): вызовов media.Play/Pause/Position, сенсора и присваиваний paused нет; UpdatePlayButton (1657-1662) только читает paused.
6: ✅ MainWindow.cs:1556-1559: if (ui == uiMode) return — до переноса кольца.
7: ✅ MainWindow.cs:582-590: PlayClick→TogglePlay, RestartClick→RestartFromZero, AttemptClick→StartAttempt, FinalRetryClick→StartAttempt, FinalCloseClick→HideFinalOverlay, CameraMenuClick→SetCameraMenu(!cameraMenuOpen), SpeedSelected→speedSlider.Value=v, ZoomSelected→zoomSlider.Value=v.
8: ✅ MainWindow.cs:1660-1661 (SetPlaying(!paused)/SetPaused(paused)), 1673-1674 (в игре countdownText Collapsed + game.ShowCountdown), 1693/1699 (ShowCountdown(число)/ShowCountdown(null)), 1734-1735 (в игре finalCard Collapsed + ShowFinal тех же трёх строк), 1743 (ShowFinal(null,null,null)), 1880 (SetSpeed), 1907 (SetZoom), 1764-1765 и 1847-1848 (SetCamera + SetCameraMenu(false)).
9: ✅ MainWindow.cs:939-943 (tick % 6 == 0 → UpdateHud + UpdateGameChrome), 1281-1284 (в отладке сразу return), 1286-1294 (NaturalDuration видео, иначе TSec последнего кадра), 1297-1299 (hasScore = !opts.NoSensor && session != null && lastScore != null).
10: ✅ GameChrome.cs:714-721 (pill = _pausePaused && _countdown != Visible && _finalCard != Visible), вызовы UpdatePausePill на всех четырёх выходах: 733, 741 (ShowCountdown), 758, 766 (ShowFinal).
11: ✅ GameChrome.cs:691-704 (SetZoom под _zoomUpdateGuard), 784-792 (OnZoomValueChanged: guard → return, иначе ZoomSelected).
12: ✅ GhostCanvas.cs:244 (ShowLabels = true по умолчанию), 716-718 (DrawLabels: if (!ShowLabels) return).
13: ✅ MainWindow.cs:2293 (ApplyGameStateForShot), 2295 (Task.Delay 600 мс), 2296 (SavePng), 2297 (Close).
14: ✅ MainWindow.cs:2395 (if (uiMode != UiMode.Debug) SetUiMode(UiMode.Debug) — в начале тура, до обхода камер).
15: ✅ MainWindow.cs:3041-3142: R (3062), скорость 1.5/Кадр 2.0 слайдерами (3068-3069), F4 с 9 проверками (3082-3090), задержка 1200 мс и delta 0.5..5.0 (3093-3096), снимок data/preview/trial-regress-ui.png (3103), F4 обратно с 9 проверками включая angleRing.Parent==controls && index 5 (3110-3121), ещё 1000 мс и рост позиции (3124-3126), RESULT (3136), лог trial-regress-ui.log (3140), Close (3141).

16: ✅ dotnet build DanceLab.sln — «Ошибок: 0», «Предупреждений: 0».
17: ✅ dotnet test tests/DanceLab.View.Tests — «0 не пройдено, пройдено 54, всего 54».
18: ✅ tasklist перед запуском пуст (grep не нашёл процесс); ./player_trial.exe --no-sensor --regress media, код 0; tail -2 trial-regress-media.log — последняя строка «RESULT: PASS».
19: ✅ tasklist перед запуском пуст; ./player_trial.exe --no-sensor --regress ui, код 0; tail -3 trial-regress-ui.log — последняя строка «RESULT: PASS»; в последнем запуске (строки 39-76 из 76) «ASSERT ... PASS» = 30, FAIL = 0 (30 >= 30).
20: ✅ ls -l: game.png 299861, pause.png 305868, countdown.png 309589, final.png 292815, camera.png 241037, trial-regress-ui.png 376495 байт — все > 100 КБ, время 22:21-22:50 14 декабря (сегодня).

Итог: 20 из 20

Полный прогон: dotnet build DanceLab.sln (0 ошибок); dotnet test tests/DanceLab.View.Tests (54/54); --regress media (RESULT: PASS); --regress ui (RESULT: PASS, 30 ASSERT PASS) — все проверки пройдены.

Подтверждено: 1-20 (все пункты чек-листа).
Неверно или неточно: нет.
Пропущено: нет.
