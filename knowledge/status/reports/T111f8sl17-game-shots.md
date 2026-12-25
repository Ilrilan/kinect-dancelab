# T111f8sl17: tools/player_trial/Shots/GameShots.cs

Дата: 25.12.2026
Исполнитель: implementer (GLM-5.3-Flash)
Копия: C:/work/dancelab-wt/sl17-gameshots, ветка sl17-gameshots

## Разбор исходного файла

GameShots.cs, 666 строк кода (счётчик locfile.cjs), 871 строка всего. partial MainWindow
(namespace PlayerTrial). Вызовы выносимых методов поиском по tools/tests/src: только внутри
самого GameShots.cs.

| Сущность | Обязанность | Члены (строки) | LOC кода | Зависимости | Новый путь / тип |
|---|---|---|---|---|---|
| Проверки растров тура | снимок элемента, хеш кадра, непрозрачные пиксели, минимум sceneOpaquePx | CaptureElement (793-815), CountOpaquePixels (819-838), MinSceneOpaquePx (690-704), ImageHash (501-527) | ~60 | WPF Media/Imaging/Controls; столбцы TSV параметром (MainWindow.TourTsvColumns приватный) | Shots/TourBitmapChecks.cs, internal static TourBitmapChecks |
| Запись листа обзора | PNG-лист «девять ракурсов», формат чисел лога | SaveTourSheet (710-786), JoinNums (860-869) | ~65 | WPF Media/Imaging, IO, Globalization | Shots/TourSheetWriter.cs, internal static TourSheetWriter |
| Чтение канонического источника | поле source из canonical.json | ReadCanonicalSource (842-856) | ~10 | IO, System.Text.Json | Shots/CanonicalSourceReader.cs, internal static CanonicalSourceReader |
| Строка tour.tsv | числовой отчёт шага тура | BuildTourRow (595-684) | ~75 | DanceLab.View (FrameFollower, CamTrack, ScreenBox), WPF Controls (MediaElement, Grid), GhostCanvas | Shots/TourTsvRow.cs, internal static TourTsvRow |

Зависимости окна в BuildTourRow (follower, media, videoPanel, videoOk, mediaOk, camTracks,
ghost, ghostPanel, opts.Seq) передаются параметрами метода; тело слово в слово, только
`opts.Seq` стал параметром `seq`. В MinSceneOpaquePx `TourTsvColumns` стал параметром
`tsvColumns`; вызов из RunTourAsync передаёт TourTsvColumns.

Остаётся в GameShots.cs (оркестрация окна, поля окна напрямую):
ApplyGestureShot, ApplyTutorialShot, ShotIfRequested, ApplyGameStateForShot (media, game,
preGame, Checks, attemptFeature, startGate*), RunTourAsync (timer, uiMode, media, Close,
TourExitCode, TourTsvColumns), SeekTourMomentAsync (media, videoPanel), TourZoomStepAsync
(zoomSlider, follower, ghost, track, StepVideoFrame, UpdateHud, BuildTourRow). Вынос требует
host-абстракции в духе Features/Attempt (конструктор с окном), это следующий шаг цепочки.

## Сделано

Новые типы (в папке исходного файла, internal static, namespace PlayerTrial, код слово в слово):

- tools/player_trial/Shots/TourBitmapChecks.cs, 90 LOC: ImageHash, CaptureElement,
  CountOpaquePixels, MinSceneOpaquePx (массив столбцов TSV передан параметром tsvColumns,
  в вызове RunTourAsync передаётся TourTsvColumns).
- tools/player_trial/Shots/TourSheetWriter.cs, 88 LOC: SaveTourSheet, JoinNums.
- tools/player_trial/Shots/CanonicalSourceReader.cs, 24 LOC: ReadCanonicalSource.
- tools/player_trial/Shots/TourTsvRow.cs, 94 LOC: BuildTourRow; зависимости окна переданы
  параметрами (follower, media, videoPanel, videoOk, mediaOk, camTracks, ghost, ghostPanel,
  seq вместо opts.Seq).

GameShots.cs: перенесённые методы удалены, 12 вызовов переписаны на новые типы, удалён
ставший лишним using System.Text.Json. Публичная и внутренняя поверхность MainWindow не
менялась; имя MainWindow (GameShots.cs) сохранено, порядок остальных методов прежний.

Размеры (счётчик locfile.cjs, до → после):

| Файл | До | После |
|---|---|---|
| tools/player_trial/Shots/GameShots.cs | 666 | 416 |
| tools/player_trial/Shots/TourBitmapChecks.cs | - | 90 |
| tools/player_trial/Shots/TourSheetWriter.cs | - | 88 |
| tools/player_trial/Shots/CanonicalSourceReader.cs | - | 24 |
| tools/player_trial/Shots/TourTsvRow.cs | - | 94 |
| tests/DanceLab.View.Tests/TourBitmapChecksTests.cs | - | 90 |
| tests/DanceLab.View.Tests/TourSheetWriterTests.cs | - | 83 |
| tests/DanceLab.View.Tests/CanonicalSourceReaderTests.cs | - | 74 |
| tests/DanceLab.View.Tests/TourTsvRowTests.cs | - | 82 |

Новые тесты (xunit, без окна, STA где нужен WPF):

| Файл | Фактов |
|---|---|
| tests/DanceLab.View.Tests/TourBitmapChecksTests.cs | 8 |
| tests/DanceLab.View.Tests/TourSheetWriterTests.cs | 4 |
| tests/DanceLab.View.Tests/CanonicalSourceReaderTests.cs | 5 |
| tests/DanceLab.View.Tests/TourTsvRowTests.cs | 5 |

Число тестов DanceLab.View.Tests: 1787 до → 1809 после (+22, ровно число новых фактов).

Прогон: bash /c/work/dancelab/.pm/copy_check.sh sl17-gameshots T111f8sl17. Сборка решения
без ошибок и предупреждений (build exit 0, 0 error), тесты (второй прогон, полный):

- DanceLab.Core.Tests.dll: Passed! - Failed: 0, Passed: 1065, Skipped: 2, Total: 1067
- DanceLab.Capture.Tests.dll: Passed! - Failed: 0, Passed: 93, Skipped: 0, Total: 93
- DanceLab.Voice.Tests.dll: Passed! - Failed: 0, Passed: 22, Skipped: 1, Total: 23
- DanceLab.View.Tests.dll: Passed! - Failed: 0, Passed: 1809, Skipped: 0, Total: 1809

Вопрос «необходимо ли?» по остатку GameShots.cs 416 LOC (>200): остаются ApplyGestureShot,
ApplyTutorialShot, ShotIfRequested, ApplyGameStateForShot, RunTourAsync, SeekTourMomentAsync,
TourZoomStepAsync. Все читают поля окна напрямую (media, mediaOk, game, preGame, Checks,
attemptFeature, ghost, follower, zoomSlider, track, timer, uiMode, TourTsvColumns,
TourExitCode) и вызывают методы окна (Close, SetPauseMenu, UpdatePlayButton, StepVideoFrame,
UpdateHud, UpdateStartGateTick, SetUiMode). Механический вынос без host-абстракции в духе
Features/Attempt (конструктор с окном) невозможен; это новые типы следующего шага цепочки,
в лимит 4 типов этой задачи не помещается.

## Неверно или неточно

- Edit-инструмент не применил правки к GameShots.cs: файл в CRLF, шаблон правки в LF не
  совпал. Удаления сделаны sed по диапазонам строк (номера из единственного прочтения,
  файл до правки не менялся), замены вызовов: perl по ASCII-шаблонам; резервная копия
  /tmp/GameShots.cs.bak. Текст перенесённых методов не менялся.
- Первый полный прогон: 1 упавший тест из моих новых, MinSceneOpaquePx_MissingColumnOrNoNumbers:
  ошибка в моём ожидании, не в коде. Строка "c01\t1" имеет вторую колонку с числом 1, метод
  верно нашёл минимум 1; тест исправлен на действительно неполную строку "c01". Второй прогон
  полный, всё зелёное.

## Пропущено

нет
