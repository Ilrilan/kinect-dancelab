# T111f8sd9: дробление tools/player_trial/Regression/Drivers.cs

Дата: 24.12.2026. Статус: в работе.

## Перечень сущностей

Исходный файл: 285 строк кода (locfile.cjs). Частичный класс MainWindow, члены зовут
Regression и Shots: внутренние имена и сигнатуры сохранены однострочными обёртками,
тела перенесены слово в слово в новые типы (namespace PlayerTrial, internal).

| Сущность | Обязанность | Члены (строки исходника) | LOC | Зависимости | Новый файл, тип |
|---|---|---|---|---|---|
| Фикстуры голоса, звук | чтение chunk «data» WAV 16 кГц | ReadWavPcm16 (38-59) | 19 | File, BitConverter | Regression/VoiceFixtures.cs, VoiceFixtures.ReadPcm16 |
| Фикстуры голоса, путь | путь фикстуры по manifest.json | VoiceFixturePath (62-83) | 18 | RepoPath, File, JsonDocument | VoiceFixtures.FindPath(repoRoot, phrase) |
| Пути репозитория | полный путь + создание каталога | RepoPath (368-379) | 10 | RepoRoot() (MainWindow.Other.cs:38, не переносится) | Regression/RepoPaths.cs, RepoPaths.Resolve(repoRoot, rel) |
| Поиск контролов | кнопка/поле/заголовки в дереве | FindButtonByText (86-111), ButtonContentText (117-126), FindTextBox (130-152), CountCardTitles (245-264), FindTextBlockByText (268-290), FindCardByTitle (294-304) | 103 | VisualTreeHelper, WPF типы | Regression/ControlSearch.cs, ControlSearch |
| Ожидание условия | опрос с таймаутом 100 мс | WaitFor (308-322) | 14 | Task.Delay | Regression/PollWait.cs, PollWait.Until |
| Правка демо-позы | сдвиг головы для кивка/покачивания | WithHeadShift (187-198) | 11 | ReconstructedPose | Regression/DemoPose.cs, DemoPose.WithHeadShift |
| Снимок PNG | рендер содержимого окна в файл | SavePng (224-241) | 16 | Content, RenderTargetBitmap | Regression/PngSnapshot.cs, PngSnapshot.Save(content, full) |
| Подача клавиши | PreviewKeyDown/KeyDown/TextInput | SendKey (330-365) | 32 | RaiseEvent(this), Keyboard | Regression/KeyInput.cs, KeyInput.Send(window, key) |

Остаётся в исходном файле (привязано к окну, читает его поля и методы):
GestureAimAt (156-160), GesturePointAt (164-167), DriveGestures (174-183),
DriveDuoHead (205-211, private, зовут DuoRegression.cs:538-546), HoldTicks (217-220)
и однострочные обёртки перечисленных членов (их зовут Regression и Shots,
ButtonContentText зовут PreGameRegression.cs:442).

## Изменения

Новые файлы (tools/player_trial/Regression/): VoiceFixtures.cs, RepoPaths.cs,
ControlSearch.cs, PollWait.cs, DemoPose.cs, PngSnapshot.cs, KeyInput.cs.
Переписан Regression/Drivers.cs: тела перенесены слово в слово, члены-потребители
сохранены однострочными обёртками (имена и сигнатуры прежние), остались водители окна:
GestureAimAt, GesturePointAt, DriveGestures, DriveDuoHead (private, зовут DuoRegression),
HoldTicks. Usings исходного файла сохранены без правки (безопасно для сборки).
Новые тесты tests/DanceLab.View.Tests/: VoiceFixturesTests.cs (6 фактов),
RepoPathsTests.cs (3), ControlSearchTests.cs (7, STA без окна), PollWaitTests.cs (3),
DemoPoseTests.cs (3), PngSnapshotTests.cs (2, STA). Для KeyInput тестов нет: нужен
показанное окно (PresentationSource), проверка по влиянию остаётся за ведущим.
Проверка: bash /c/work/dancelab/.pm/copy_check.sh s36-drivers s36drivers.

Первый прогон s36drivers: сборка без ошибок (exit 0, error 0); Core.Tests Passed 922,
Capture.Tests Passed 93, Voice.Tests Passed 22; View.Tests 965 из 966, упал один новый
факт RepoPathsTests.Resolve_BareName_ReturnedUnchanged: ожидал «name.txt» как есть,
а Resolve (как исходный RepoPath) сочетает имя с корнем через Path.Combine. Ошибка была
в ожидании теста, не в коде; тест переписан (Resolve_BareName_CombinesWithRoot),
повторный прогон s36drivers2.

## Размеры до и после (locfile.cjs, строки кода)

| Файл | До | После |
|---|---|---|
| Regression/Drivers.cs | 285 | 76 |
| Regression/VoiceFixtures.cs | новый | 46 |
| Regression/RepoPaths.cs | новый | 18 |
| Regression/ControlSearch.cs | новый | 113 |
| Regression/PollWait.cs | новый | 21 |
| Regression/DemoPose.cs | новый | 19 |
| Regression/PngSnapshot.cs | новый | 27 |
| Regression/KeyInput.cs | новый | 41 |
| tests/VoiceFixturesTests.cs | новый | 102 |
| tests/RepoPathsTests.cs | новый | 47 |
| tests/ControlSearchTests.cs | новый | 120 |
| tests/PollWaitTests.cs | новый | 35 |
| tests/DemoPoseTests.cs | новый | 61 |
| tests/PngSnapshotTests.cs | новый | 79 |

Все затронутые файлы не больше 200 строк кода. Прежние файлы Regression и Shots
не правились: поверхности MainWindow прежние (обёртки).

## Сделано

- Восемь сущностей из таблицы выше вынесены в новые internal-типы (namespace
  PlayerTrial) в tools/player_trial/Regression/: VoiceFixtures.cs (46),
  RepoPaths.cs (18), ControlSearch.cs (113), PollWait.cs (21), DemoPose.cs (19),
  PngSnapshot.cs (27), KeyInput.cs (41). Тела перенесены слово в слово, менялись
  только передачи члена окна через параметры (RepoRoot, Content) и вызовы RepoPath
  на RepoPaths.Resolve.
- Regression/Drivers.cs: 285 → 76 строк кода. Остались водители окна
  (GestureAimAt, GesturePointAt, DriveGestures, DriveDuoHead private, зовут
  DuoRegression.cs:538-546, HoldTicks) и однострочные обёртки прежних имён
  и сигнатур (их зовут Regression и Shots, ButtonContentText зовут
  PreGameRegression.cs:442). Файлы Regression и Shots за пределом задачи не правились.
- Новые тесты tests/DanceLab.View.Tests/ (24 факта): VoiceFixturesTests (6),
  RepoPathsTests (3), ControlSearchTests (7, STA без окна), PollWaitTests (3),
  DemoPoseTests (3), PngSnapshotTests (2, STA).
- Число тестов DanceLab.View.Tests: до 942, после 966 (рост ровно 24 = новые факты).
- Проверка s36drivers2 (bash /c/work/dancelab/.pm/copy_check.sh s36-drivers s36drivers2):
  build exit 0, error 0; строки Passed!:
  DanceLab.Core.Tests: Passed! 922, Skipped 2;
  DanceLab.Capture.Tests: Passed! 93;
  DanceLab.Voice.Tests: Passed! 22, Skipped 1;
  DanceLab.View.Tests: Passed! 966, Failed 0; test exit 0.

## Неверно или неточно

- Первый прогон s36drivers: упал мой факт RepoPathsTests.Resolve_BareName_ReturnedUnchanged.
  Ошибка была в ожидании теста, не в коде: Resolve, как исходный RepoPath, сочетает
  имя файла с корнем через Path.Combine, а не возвращает «как есть». Тест переписан
  (Resolve_BareName_CombinesWithRoot), повторный прогон зелёный.
- Для KeyInput тестов нет: Send нужен показанное окно (PresentationSource.FromVisual),
  безоконная проверка невозможна; проверка по влиянию остаётся за ведущим после слияния.
- В PngSnapshot.Save строка «var content = (FrameworkElement)Content;» заменена
  параметром FrameworkElement content (разрешённая брифом адаптация доступа к члену окна);
  остальные строки тела слово в слово.

## Пропущено

- нет
