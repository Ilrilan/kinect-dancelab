# T132. Лицо игрока: углы лица читаются у игрока при любом числе людей в кадре

## Ход работы

- 04:57 — бриф прочитан, отчётный файл создан. Читаю спеки (trial-scene-players.md, capture/index.md), факты t131b/players и код: KinectPoseSource.cs, PlayerSession.cs, MainWindow.Capture.cs.
- 04:58 — факты подтверждены кодом: привязка лица к первому телу KinectPoseSource.cs:287-290 (старые номера); правило T110n в PlayerSession.cs:161 (старые номера); углы пишутся в Scene.Other (faceTracked/faceYawDeg/facePitchDeg, fresh — KinectPoseSource.cs:313-328 старые номера); playerPicker.Update и gesturePersonId — MainWindow.Capture.cs:103-104. Проверяю остальные упоминания T110n и читателей углов.
- 05:00 — правки внесены: KinectPoseSource.cs (свойство FaceBodyId, чистое правило FaceBindsToBody, привязка по номеру тела, пометка тела лица в кадре), PlayerSession.cs (свойство FaceBodyId с передачей источнику, TryReadFaceAngles по номеру тела, TryGetUser только телу игрока), MainWindow.Capture.cs (конец UpdatePlayerPicker).
- 05:02 — новые тесты: tests/DanceLab.View.Tests/PlayerSessionFaceTests.cs (9 фактов), tests/DanceLab.Capture.Tests/FaceBindingTests.cs (2 факта).
- 05:03 — сборка решения: 0 ошибок, 0 предупреждений. Тесты решения одним вызовом (dotnet test --no-build): 0 не пройдено (Voice 9 passed/1 skip, Core 491 passed/2 skip, Capture 57 passed, View 442 passed). Фильтром подтверждено: новые 9 + 2 теста выполнены и зелёные.
- 05:05 — отчёт заполнен.

## Итог

### Сделал (по пунктам брифа)

1. `src/DanceLab.Capture.Kinect/KinectPoseSource.cs`:
   - `FaceBodyId` (int?) — свойство источника, :53-65 (рядом с EnableFace, doc-комментарий EnableFace дополнен ключом faceBodyId); задаётся владельцем сессии в любой момент.
   - Привязка: :305-315 в OnBodyFrame — при заданном `FaceBodyId` лицо привязывается к телу с этим номером по соответствию «номер человека кадра (TrackedUser.Id = unchecked((int)TrackingId)) → TrackingId тела», при любом числе людей; не задан — прежнее правило (первое отслеживаемое тело кадра, `users.Count == 1` сохранено только в этой ветке через параметр firstTracked). Сама перепривязка (IsTrackingIdValid / смена TrackingId) — на месте вызова, как раньше.
   - Чистая функция выбора `FaceBindsToBody(faceBodyId, userId, firstTracked)` — :224-236 (внутренняя, доступна тестам через InternalsVisibleTo("DanceLab.Capture.Tests"), добавлен в файл :6 — единственный файл проекта Kinect в списке брифа).
   - Пометка тела лица в кадр: :346-356 — ключ `faceBodyId` (int, номер тела кадра) пишется тем же способом, что углы (внутри `if (fresh)`, рядом с faceYawDeg/facePitchDeg), только при валидном TrackingId источника лица.
2. `tools/player_trial/PlayerSession.cs`:
   - Свойство `FaceBodyId` (int?, поле :34-35, свойство :49-84): единственный писатель — окно; передаётся источнику проверкой типа `pose is KinectPoseSource` (как соседняя настройка EnableFace); Nuitrack и запись (ReplayPoseSource) её пропускают.
   - `TryReadFaceAngles` :187-236: номер задан — истинно только при пометке лица этим телом (ключ faceBodyId сцены, чтение TryReadFaceBodyId :238-252 — int/double/float/строка, чужое, нечисловое или отсутствие ключа дают ложь); номер не задан — прежнее правило (ровно один человек, :216-222). Параметр `int? faceBodyId = null` сделан необязательным последним, чтобы старый тестовый файл PlayerSessionFaceAnglesTests.cs (не в списке файлов брифа) компилировался без правок и продолжал проверять прежнее правило.
   - `TryGetUser` :162-168: углы подмешиваются только телу игрока (`faceValid && (faceBodyId == null || faceBodyId == id)`); при не заданном номере — прежнее поведение (в кадре один человек).
   - OnSkeleton :300 — передаёт faceBodyId в TryReadFaceAngles под общим замком.
   - Комментарии T110n → S132: :29, :114, :162-163, :187-191.
   - Конструктор private → internal :37-38 — для синтетических тестов без сенсора.
3. `tools/player_trial/MainWindow.Capture.cs` :105 — конец UpdatePlayerPicker: `s.FaceBodyId = playerPicker.PlayerId;` (сессии нет — выход выше по существующей проверке).
4. Правило T110n снято в этих файлах: проверки числа людей ради лица остались только как ветка «номер не задан» (PlayerSession.cs:216-222; KinectPoseSource.cs через firstTracked в FaceBindsToBody), комментарии поправлены (места выше).
5. Воспроизведение старых записей: в записанных кадрах ключа faceBodyId нет — при заданном номере игрока углов нет, TryGetUser отдаёт позу с NaN-углами, грубый способ чтения головы сохраняется. Подтверждено тестом Replay_OldRecordingWithoutMark_NoAngles_CoarseHeadPathStays. Замечание: пока игрок не выбран (FaceBodyId null), запись с одним человеком по-прежнему читает углы по прежнему правилу — сохранённое прежнее поведение (тесты NoBodyId_KeepsOneUserRule, TryGetUser_NoBodyId_SingleUserKeepsAngles).

### Как помечено тело лица в кадре

`Scene.Other` кадра получает ключ `faceBodyId` = int, номер тела кадра (TrackedUser.Id), тот же номер, что приходит игроку в playerPicker; пишется KinectPoseSource рядом с углами при fresh-лице и валидном TrackingId (KinectPoseSource.cs:346-356). Старые кадры и Nuitrack ключа не имеют — читатель (TryReadFaceBodyId) трактует это как «лицо без тела».

### Где правило T110n осталось (не менял, per бриф п. 4)

- `tools/player_trial/Regression/CaptureRegression.cs:273` — упоминание T110n в комментарии к ожиданиям записи «movements» (T110m/T110n), к правилу «один человек — углы лица» не относится.
- `tests/DanceLab.View.Tests/PlayerSessionFaceAnglesTests.cs:10` — doc-комментарий с T110n; файл остался без правок (не в списке файлов) и теперь проверяет ветку прежнего правила (необязательный параметр по умолчанию null). Проверок `Users.Count != 1`/`users.Count == 1` ради лица вне правленных файлов не нашёл: остальные проверки числа людей (MainWindow.Journal.cs:74, MainWindow.Input.cs:393,423, MainWindow.Play.cs:113, Features/LoginFeature.cs:450,452, tools/sensor_view/*) к углам лица не относятся.

### Тесты

- `tests/DanceLab.View.Tests/PlayerSessionFaceTests.cs` (новый, 9 фактов, все зелёные): (а) двое в кадре, лицо помечено телом игрока — истинно, углы те же (double и float); (б) пометка чужим телом — ложь и нули; (в) кадр записи без пометки — ложь и нули; (+) нечисловая пометка — ложь; (г) номер не задан: один человек — истинно, двое — ложь; (д) TryGetUser подмешивает углы только телу игрока (второму — NaN); (+) прежнее правило TryGetUser для одного человека; (+) воспроизведение старой записи без пометки — без углов (NaN, грубый путь); (+) источник без настройки лица не падает, номер читается обратно.
- `tests/DanceLab.Capture.Tests/FaceBindingTests.cs` (новый, 2 факта, зелёные): выбор тела для лица без сенсора — FaceBindsToBody: номер задан — привязка по номеру при любом числе людей; не задан — прежнее правило первого тела.

### Прогон

- Сборка: `dotnet build C:/work/dancelab-wt/t132/DanceLab.sln -v q -nologo -p:NuitrackNet=...` — 0 ошибок, 0 предупреждений.
- Тесты: `dotnet test C:/work/dancelab-wt/t132/DanceLab.sln --no-build -p:NuitrackNet=...` — один вызов: не пройдено 0; пройдено 999, пропущено 3 (Voice 9+1skip, Core 491+2skip, Capture 57, View 442). Новые 11 тестов подтверждены фильтрованным прогоном (9+2, все зелёные).

### Не подтвердил / проверить с сенсором

- Проверить с сенсором: реальная перепривязка FaceFrameSource.TrackingId к телу игрока и сквозной проход FaceBodyId из окна в реальный KinectPoseSource (KinectPoseSource требует живой Kinect SDK: KinectSensor.GetDefault в конструкторе, FaceFrameSource создаётся только на сенсоре) — живьём владельцем; логика выбора тела покрыта тестами чистой функции.
- Не подтвердил (без сенсора невозможно): сам факт привязки лица к телу игрока при двух людях на живом Kinect — тестом не покрывается, см. строку выше.
- Nuitrack: ключи лица не пишет, поведение не менялось (проверка grep faceTracked по src/DanceLab.Capture.Nuitrack — 0 вхождений, как в facts-t131b).
