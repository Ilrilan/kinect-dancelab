# T111f8sl5: разбор tools/player_trial/MainWindow.Capture.cs

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/sl5-capture, ветка sl5-capture (от main)
Статус: выполнено

## Порядок

1. Создан файл отчёта.
2. Прочитан исходный файл целиком (596 строк с комментариями, 465 строк кода).
3. Проверено использование членов из других файлов: NearestUserId зовут MainWindow.Input.cs:337,
   MainWindow.Scene3d.cs:40, MainWindow.Journal.cs:87; IndexOfTracker зовёт MainWindow.cs:1166;
   ToggleRecord зовёт MainWindow.cs:1169; CollectPeople и KnownBuilds зовут тесты
   (PlayerPickerWiringTests); поля recorder/session/trial-поля/replay-поля объявлены в MainWindow.cs
   (частичный класс, не здесь).
4. csproj PlayerTrial SDK-style: новые .cs в tools/player_trial подхватываются без правки csproj.
   tests/DanceLab.View.Tests уже ссылается на PlayerTrial; InternalsVisibleTo открывает internals.

## Перечень сущностей исходного файла

| Сущность | Члены (строки) | Строк кода | Зависимости | Решение |
|---|---|---|---|---|
| Люди кадра для пикера | NearestUserId (56-74), CollectPeople (153-180) | ~46 | SkeletonFrame, Topology, PersonAt, BodyMeasures, ReconstructedPose | ВЫНЕСТИ: CapturePeople (static) |
| Известные сложения | KnownBuilds (195-215) | ~20 | UserProfile, BodyMeasures | ВЫНЕСТИ: PlayerKnownBuilds (static) |
| Выбор сенсора по --tracker | IndexOfTracker (219) | 1 | нет | ВЫНЕСТИ: TrackerKeys (static) |
| Строка отладки --replay | формат в UpdateReplayDebug (422-440) | ~6 | CultureInfo | ВЫНЕСТИ: ReplayDebugText (static), формат-функция |
| Режим окна | OnModeChanged (39-53) | ~12 | modeBox, views, sceneView, mode, opts | ОСТАЁТСЯ: поля окна в MainWindow.cs |
| Пикер игрока (подключение) | playerPicker (79), playerPickerFeed (83), returningToStart (87), UpdatePlayerPicker (97-146), ApplyKnownBuilds (186-189) | ~60 | session, ritualDemo, floorYm, gesturePersonId, ReturnToStart | ОСТАЁТСЯ: поля окна в MainWindow.cs |
| Запись сессии | ToggleRecord (263-283), StopRecorder (286-299) | ~33 | recorder, recordButton, session, opts, RepoRoot, SetStatus | ОСТАЁТСЯ: recorder объявлен в MainWindow.cs:238 |
| Сторож триала | WatchTrialSession (311-338), RestartTrialSessionAsync (344-383) | ~55 | trialRestarts, trialRestartLimitHit, trialDeadSince, trialRestarting (MainWindow.cs:944-947), busy, wantRunning, session, opts, StopAsync/StartAsync | ОСТАЁТСЯ: поля окна в MainWindow.cs |
| Часы записи --replay | TrackReplayFrame (386-402), ReplaySec (407-415), Reset в StartAsync (501-505) | ~22 | replayClockSync/replayFirstUs/replayLastUs (MainWindow.cs:1838-1840), TrackCaptureGestures | НЕ ВЫНОСИТСЯ: после выноса поля в MainWindow.cs станут неиспользуемыми (предупреждение = ошибка), а править MainWindow.cs нельзя |
| Запуск/остановка сенсора | OnTrackerChanged (222-235), OnSensorButton (238-259), StartAsync (443-517), StopAsync (520-557), StopNow (560-593) | ~130 | session, busy, wantRunning, trackerBox, sensorButton, preGame, ghost, sceneFeature, journal, advisor, opts, recorder, media2, таймеры | ОСТАЁТСЯ: поверхность из ~30 приватных полей окна |

Четыре новых типа: CapturePeople, PlayerKnownBuilds, TrackerKeys, ReplayDebugText (лимит 4).
MainWindow сохраняет прежние имена NearestUserId, CollectPeople, KnownBuilds, IndexOfTracker
(форвардеры, их зовут другие partial-файлы и тесты) и формат строки UpdateReplayDebug.

## Прогресс

- Базовый прогон copy_check ДО правок: сборка exit 0 (0 ошибок), все тесты зелёные.
  DanceLab.View.Tests: Passed 1567 (Total 1567). Core.Tests 1050, Capture.Tests 93, Voice.Tests 22.
- Созданы 4 файла типов: tools/player_trial/CapturePeople.cs, PlayerKnownBuilds.cs,
  TrackerKeys.cs, ReplayDebugText.cs (internal static, тела перенесены слово в слово).
- В MainWindow.Capture.cs 5 правок: NearestUserId, CollectPeople, KnownBuilds, IndexOfTracker
  стали форвардерами (прежние имена и сигнатуры сохранены, их зовут другие partial-файлы и
  тесты); в UpdateReplayDebug формат строки заменён вызовом ReplayDebugText.Format.
- Созданы 4 файла тестов: CapturePeopleTests (5 фактов), PlayerKnownBuildsTests (5),
  TrackerKeysTests (4), ReplayDebugTextTests (3). Всего 17 новых фактов, ожидаемо 1567+17=1584.
- Запускаю итоговую проверку.

## Сделано

Четыре новых типа (internal static, тела перенесены слово в слово, MainWindow сохраняет прежние
имена и сигнатуры форвардерами):

| Тип | Файл | Строк кода | Поверхность |
|---|---|---|---|
| CapturePeople | tools/player_trial/CapturePeople.cs | 56 | NearestUserId, CollectPeople |
| PlayerKnownBuilds | tools/player_trial/PlayerKnownBuilds.cs | 28 | Collect (бывший KnownBuilds) |
| TrackerKeys | tools/player_trial/TrackerKeys.cs | 7 | IndexOf (бывший IndexOfTracker) |
| ReplayDebugText | tools/player_trial/ReplayDebugText.cs | 14 | Format (формат строки отладки --replay) |

Форвардеры в MainWindow.Capture.cs: NearestUserId, CollectPeople, KnownBuilds, IndexOfTracker: 
прежние имена, сигнатуры и доступность; их зовут MainWindow.Input.cs, MainWindow.Scene3d.cs,
MainWindow.Journal.cs, MainWindow.cs и тесты, эти файлы не редактировались.

Новые тесты (tests/DanceLab.View.Tests/):

| Файл | Фактов |
|---|---|
| CapturePeopleTests.cs | 5 |
| PlayerKnownBuildsTests.cs | 5 |
| TrackerKeysTests.cs | 4 |
| ReplayDebugTextTests.cs | 3 |

Числа тестов до и после (copy_check sl5base и sl5sl5b): DanceLab.View.Tests 1567 → 1584
(+17 = ровно новые факты); Core.Tests 1050, Capture.Tests 93, Voice.Tests 22: без изменений.

Строки проверки (итоговый прогон sl5sl5b):
- Passed!  - Failed: 0, Passed: 1050, Skipped: 2, Total: 1052 - DanceLab.Core.Tests.dll (net48)
- Passed!  - Failed: 0, Passed: 93, Skipped: 0, Total: 93 - DanceLab.Capture.Tests.dll (net48)
- Passed!  - Failed: 0, Passed: 22, Skipped: 1, Total: 23 - DanceLab.Voice.Tests.dll (net48)
- Passed!  - Failed: 0, Passed: 1584, Skipped: 0, Total: 1584 - DanceLab.View.Tests.dll (net48)
- build exit 0 (0 ошибок), test exit 0.

Размеры до и после (строк кода без комментариев):

| Файл | До | После |
|---|---|---|
| tools/player_trial/MainWindow.Capture.cs | 465 | 402 |
| tools/player_trial/CapturePeople.cs | 0 | 56 |
| tools/player_trial/PlayerKnownBuilds.cs | 0 | 28 |
| tools/player_trial/TrackerKeys.cs | 0 | 7 |
| tools/player_trial/ReplayDebugText.cs | 0 | 14 |
| tests/DanceLab.View.Tests/CapturePeopleTests.cs | 0 | 76 |
| tests/DanceLab.View.Tests/PlayerKnownBuildsTests.cs | 0 | 53 |
| tests/DanceLab.View.Tests/TrackerKeysTests.cs | 0 | 29 |
| tests/DanceLab.View.Tests/ReplayDebugTextTests.cs | 0 | 26 |

Исходный файл остался 402 строк кода, больше 200. Ответ на вопрос «необходимо ли?»: оставшееся
не выносится без правки чужих файлов. Остаток по группам (см. таблицу сущностей выше): режим
окна, проводка пикера, запись сессии, сторож триала, часы записи --replay, запуск/остановка
сенсора и StopNow. Каждая группа держится на приватных полях, объявленных в MainWindow.cs
(частичный класс): recorder (238), session (927), trial-поля (944-947), ritualDemo (379),
gesturePersonId (744), replay-поля и lastReplayDebugTicks (1838-1841), плюс UI-контролы
(trackerBox, sensorButton, recordButton) и методы других частей (SetStatus, StartAsync/StopAsync,
ReturnToStart, TrackCaptureGestures). Вынос требует либо правки MainWindow.cs и соседних
partial-файлов (запрещено брифом), либо огромного контекста-параметра: это не изолированная
сущность с узкой поверхностью.

## Неверно или неточно

- Первый итоговый прогон (sl5sl5) упал на сборке: 2 ошибки компиляции в моих новых тестах
  (CS0103 RitualDemo не найден: не хватало using DanceLab.Core.Profiles; CS8625: передача
  голого null в параметр UserProfile?[], массив сам не допускает null). Исправлено тем же
  способом, что и существующие тесты: добавлен using, факт с null-массивом заменён на граничный
  случай «второе место без профиля возвращается к соло». Повторный прогон (sl5sl5b) зелёный,
  1584 = 1567 + 17. Остальное по брифу: ни один существующий файл кроме MainWindow.Capture.cs
  не правлен, поведение не менялось, csproj не тронуты.

## Пропущено

- Часы записи --replay (TrackReplayFrame/ReplaySec + Reset в StartAsync) не вынесены: их поля
  replayFirstUs/replayLastUs/replayClockSync объявлены в MainWindow.cs:1838-1840, после выноса
  они стали бы неиспользуемыми, предупреждение = ошибка сборки; править MainWindow.cs нельзя.
  Кандидат на следующий шаг цепочки (тип ReplayClock + правка MainWindow.cs).
- Остальные группы в таблице сущностей выше (запись сессии, сторож триала, запуск/остановка
  сенсора, проводка пикера): на следующий шаг цепочки, каждая требует правки MainWindow.cs
  или соседних partial-файлов.
- Сборка/тесты в основной папке C:\work\dancelab не запускались, git не трогался.
