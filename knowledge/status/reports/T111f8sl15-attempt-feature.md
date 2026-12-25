# T111f8sl15: tools/player_trial/Features/AttemptFeature.cs

Дата: 25.12.2026. Исполнитель: implementer (sl15-attempt).

## Разбор исходного файла

Исходник: 709 строк кода (счётчик locfile.cjs). Пересылки-однострочники к playback/restart/host/
Scene/Card/Media/Views/History (91-108 и 576-710) по брифу не трогаются. Перечень сущностей:

| Сущность | Обязанность | Члены (строки) | LOC | Зависимости | Новый файл / тип |
| --- | --- | --- | --- | --- | --- |
| Шаг кадра видео | авто-зум и панорама видео, пересчёт рамки сцены, показ через вид | StepVideoFrame 225-260, UpdateVideoFrame 264 | 35 | game, VideoOk/MediaOk (CarrierState), media, follower, Views.CurrentCamera | Features/VideoFrameStep.cs, VideoFrameStep |
| Сброс и показ тела человека | применение калибровки соло к призраку, сброс показа без человека, сброс калибровки сменой трекера; владелец ghostLen | FollowSoloCalibration 358-366, ResetUserDisplay 372-379, ResetBodyCalibration 385-394, поле ghostLen 126 | 16 | game, soloBody, state (LivePose01/Valid), Scene.ResetFloor, track | Features/UserBodyDisplay.cs, UserBodyDisplay |
| Экраны паузы и ракурсов | обновление/открытие/закрытие экранов положений и «Ракурсов эталона», ряды, листание, условия GameUi/CameraScreensOnPlay | RefreshPauseCameraScreens 440-446 … TurnPauseCameraPage 532 (14 методов) | 19 | game, Views, uiMode, stage, MediaOk (CarrierState), playback.Pause | Features/PauseScreensOps.cs, PauseScreensOps |
| Итоговая вуаль | показ итога соло и вдвоём, прятанье, «К трекам» | ShowFinalOverlay 721-724, ByMode 729-732, Core 737-755, DuoCore 766-774, FinalToTracks 781-785, Hide 792-795, HideCore 799-803 | 24 | game, uiMode, soloBody (LastScore/CoverageSum/Count), state.FinalDurationSec, duoPlayers, FinalCardTexts, Card.BackToLibrary | Features/FinalOverlay.cs, FinalOverlay |

Остаётся в исходном файле (не выносится этим шагом): пересылки 91-108 и 576-710 (запрещены
брифом), конструктор и поля-держатели, UpdateLive 271-333 (много входов: host, session, opts,
track, scorer, picker, flags, state: кандидат на следующий шаг цепочки), UpdateHud/
UpdateGameChrome/LegHudLine 397-435, StagePlay 545-567, RestartFromEnd 624-628,
PauseByStopPose 645-652, StartAttempt 679-690, тик позы остановки 839-873, тик ожидания позы
959-1001, условия носителя 914-937, явные реализации IAttemptActions/IPlaybackOwner/
IRestartOwner 1016-1182 (узкие поверхности, не логика).

Имена проверены поиском: VideoFrameStep, UserBodyDisplay, FinalOverlay, PauseScreensOps
свободны; PauseCameraScreens уже занят видом экранов (tools/player_trial/PauseCameraScreens.cs),
поэтому третий тип назван PauseScreensOps (по образцу CarrierOps). ghostLen пишется окном
(MainWindow.cs:957), поэтому на фиче остаётся свойство ghostLen с прежним именем, пересылающее
в UserBodyDisplay.GhostLen.

## Выполнение (ход)

- Созданы файлы сущностей: Features/VideoFrameStep.cs, Features/UserBodyDisplay.cs,
  Features/PauseScreensOps.cs, Features/FinalOverlay.cs (каждый тип internal, один тип в файле).
- AttemptFeature.cs: тела перенесены слово в слово, на месте остались пересылки с прежними
  именами и сигнатурами (включая закрытые ClosePauseCameraScreensCore/OpenPauseCameraCore/
  ShowFinalOverlayByMode/HideFinalOverlayCore/FollowSoloCalibration: их зовут явные реализации
  интерфейсов и UserBodyStep); поле ghostLen заменено свойством с прежним именем (get/set).
- Новые тесты: VideoFrameStepTests.cs (5 фактов), UserBodyDisplayTests.cs (6),
  PauseScreensOpsTests.cs (8), FinalOverlayTests.cs (6): всего 25 новых фактов; прежние тесты
  не менялись.
- Запущена полная проверка copy_check.sh (сборка решения и все тесты); первый запуск был с
  абсолютным путём копии и не состоялся (скрипт ждёт короткое имя), перезапущена верно.

## Размеры (счётчик locfile.cjs, до и после)

| Файл | До | После |
| --- | --- | --- |
| Features/AttemptFeature.cs | 709 | 591 |
| Features/VideoFrameStep.cs (новый) | - | 56 |
| Features/UserBodyDisplay.cs (новый) | - | 52 |
| Features/PauseScreensOps.cs (новый) | - | 82 |
| Features/FinalOverlay.cs (новый) | - | 74 |
| tests/VideoFrameStepTests.cs (новый) | - | 80 |
| tests/UserBodyDisplayTests.cs (новый) | - | 77 |
| tests/PauseScreensOpsTests.cs (новый) | - | 90 |
| tests/FinalOverlayTests.cs (новый) | - | 75 |

Первый прогон copy_check поймал ошибку сборки: в UserBodyDisplay.cs не хватало
`using System;` (Func в параметрах конструктора): CS0246, исправлено. Второй прогон поймал
лишний ноль в неготовой ветке SetGhostFrame шага кадра видео (CS1501, 14 аргументов вместо 13): 
исправлено, проверка перезапущена.

## Итог ведущего

Исполнитель остановлен ведущим на третьем прогоне полной проверки после превышения бюджета (87 вызовов при лимите 70, около 5,19 миллиона токенов, 29 минут): два первых прогона упали на его собственных ошибках сборки (перечислены выше). Повторная проверка ведущего в той же копии (`copy_check.sh sl15-attempt sl15pm`): сборка без ошибок и предупреждений; Core 1067 всего (2 пропуска), View 1812 (было 1787, плюс 25 фактов), Capture 93, Voice 23 всего (1 пропуск), отказов 0. Первый контур: несовпадающие строки старого файла (14 строк без комментариев) равны сигнатурам перенесённых методов, тела на месте. Файл остался 591 строк кода: около 200 строк занимают однострочные пересылки и явные реализации трёх интерфейсов фичи (IAttemptActions, IPlaybackOwner, IRestartOwner), их перенос требует менять поверхность фичи, это отдельное решение.
