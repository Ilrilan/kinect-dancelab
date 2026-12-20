# Факты: выбор игрока среди людей в кадре, влияние посторонних (T110n) — S131–S132

Сбор фактов, только чтение. Дата: 2026-12-21. Формат: файл:строка + короткая цитата.

## A. Выбор игрока («ближайший»)

| Что | Где | Цитата/суть |
|---|---|---|
| Выбор ближайшего для игры | `tools/player_trial/MainWindow.cs:10959-10977` (`NearestUserId`) | перебор `frame.Users`, для каждого берётся корневой сустав `Topology.Root(trackerId)`, выигрывает минимальный `Math.Abs(j.Z)`; `var root = Topology.Root(trackerId); ... if (j.Name == root && Math.Abs(j.Z) < bestZ) { bestZ = Math.Abs(j.Z); best = u.Id; }` |
| Память/гистерезис | тот же метод | НЕТ: пересчёт каждый раз заново от текущего кадра, без запоминания прежнего Id и без гистерезиса. При смене «кто ближе» игрок мгновенно переключается на нового ближайшего |
| Применение для живой игры | `MainWindow.cs:4510,4538-4539` | `/// Живой пользователь: ближайший к сенсору (минимум \|z\| корня)...` → `var userId = NearestUserId(frame, s.TrackerId); if (userId < 0 \|\| !s.TryGetUser(userId, out var pose, out var lengths))` |
| Поза для жестов до игры | `MainWindow.cs:881,5741` | `NearestPoseForGestures`: `/// ...ближайший к сенсору` — отдельная логика (см. раздел C) |

## B. Правило T110n

| Что | Где | Цитата/суть |
|---|---|---|
| Что отбрасывает при втором человеке | `tools/player_trial/PlayerSession.cs:157-164` (`TryReadFaceAngles`) | `if (frame == null \|\| frame.Users.Count != 1) { return false; }` — при 2+ людях углы лица НЕ попадают в позу вообще |
| Где живёт признак «есть другой человек» | `PlayerSession.cs:161` | Никаких полей `Others`/`PeopleCount`/`SecondPerson` НЕТ — условие считается прямо из `frame.Users.Count` (число людей в текущем кадре) |
| Хранение углов последнего кадра | `PlayerSession.cs:29-32` | `// T110n: углы лица последнего кадра (TryReadFaceAngles); TryGetUser подмешивает их в позу.` — поля `faceValid`, `faceYaw`, `facePitch` |
| Выставление | `PlayerSession.cs:227-232` (`OnSkeleton`) | `latest = rebuilt ?? f; ... faceValid = TryReadFaceAngles(f, out faceYaw, facePitch);` — каждый кадр сенсора |
| Подмешивание в позу | `PlayerSession.cs:119-136` (`TryGetUser`) | `if (faceValid) { pose = pose.WithHeadAngles(faceYaw, facePitch); }` — иначе поза без углов |
| Дополнительные условия валидности | `PlayerSession.cs:166-184` | нужна сцена `Scene.Other` с `faceTracked == true` и конечными `faceYawDeg`/`facePitchDeg`; NaN/бесконечность — ложь (`TryReadAngle`, строки 188-213) |
| Включение лица только у Kinect | `PlayerSession.cs:80-82` | `// T110n: лицо Kinect нужно в игре...` `var k = new KinectPoseSource("viewer") { EnableFace = true };` (Nuitrack без лица) |

## B2. Кивок/покачивание: два пути чтения головы (T110m/T110n вместе)

| Путь | Где | Цитата/суть |
|---|---|---|
| Выбор пути | `src/DanceLab.Core/Gestures/GestureTracker.cs:763-766` | `// 2. Кивок и покачивание (T110m): когда у позы есть оба угла головы — только по углам; хотя бы одного угла нет — прежний путь по сдвигу точки относительно середины плеч.` `hasAngles = pose != null && !double.IsNaN(pose.HeadYawDeg) && !double.IsNaN(pose.HeadPitchDeg)` |
| Углы (точный) | `GestureTracker.cs:770-888` | кивок по `nodDrop = basePitch - pitch >= NodPitchDeg`, покачивание по yaw от базы; база — экспоненциальное среднее в покое |
| Грубый (сдвиг точки) | `GestureTracker.cs:890-973` | `// Углов нет (T110m2)... работает путь по сдвигу точки`; кивок `dy <= -NodMinM` (голова относительно середины плеч, метры) |
| Связь с T110n | цепочка | `frame.Users.Count != 1` → `TryReadFaceAngles` ложь → поза без углов (`HeadYawDeg`/`HeadPitchDeg` NaN) → `hasAngles` ложь → грубый путь. Т.е. при втором человеке кивки читаются по сдвигу точки |

## C. Все места, где поведение зависит от числа людей в кадре

| Файл:строка | Цитата/суть | На что влияет |
|---|---|---|
| `tools/player_trial/PlayerSession.cs:161` | `frame.Users.Count != 1 → false` | углы лица в позе (T110n) → точность кивка/покачивания |
| `MainWindow.cs:4532` | `if (frame == null \|\| frame.Users.Count == 0) return;` | живой пользователь игры: никого — шаг пропущен; при 2+ берётся `NearestUserId` (4538) |
| `MainWindow.cs:6664-6668` | `Users.Count > 1 → hint = "В кадре двое, пусть останется один"`, поза ритуалу не даётся | вход по позе (ритуал): при 2+ людях счёт входа не идёт вообще |
| `MainWindow.cs:5335,5343-5370` (`ApplyLoginPeople`) | `people >= 2` → вопрос «В кадре двое. Играем вдвоём?» или «Войти вдвоём»; `people < 2` → скрыть, сброс отказа | вход: показ вопроса входа вдвоём (T110z1); считает ВСЕХ в кадре |
| `MainWindow.cs:5745,5752-5755` | на вопросе «Играем вдвоём?» — `NearestUserId` заново каждый раз | чью голову читают для ответа на вопрос |
| `MainWindow.cs:5761-5773` | вход вдвоём/экраны профилей места: поза тела места (`loginSlots.Slots[slot].Id`) | чей курсор на экранах профилей вдвоём |
| `MainWindow.cs:5775-5781` | `if (duo && frame.Users.Count >= 2)` → тело занятого места | жесты в игре вдвоём |
| `MainWindow.cs:5783-5800` + `GesturePerson.cs:17-30` | без duo: `GesturePerson.Pick(ids, nearestId, gesturePersonId)` — удерживаемый держится, пока в кадре; пропал — ближайший из оставшихся | кто управляет жестами до игры (память по Id есть ЗДЕСЬ, в отличие от игры) |
| `MainWindow.cs:7182` | `var spots = new List<BodySpot>(frame.Users.Count);` | список тел для мест входа вдвоём (PlayerSlots) |
| `MainWindow.cs:2120-2142` (`PeopleWatch`) | `люди id..., ближайший id, жесты id` | журнал (наблюдатель people, T110ad2), на поведение не влияет |
| `MainWindow.cs:2169-2171` | `", людей " + people` | строка sensor журнала, на поведение не влияет |
| `MainWindow.cs:11482` | `var people = s.Latest?.Users.Count ?? 0;` | (уточняется ниже) |
| `MainWindow.cs:5008-5046` | экран калибровки: `nearest = NearestUserId(frame, s.TrackerId)`, вывод «ближайший: id N» | отладочный экран состояния |
| `src/DanceLab.Core/Play/PlayerSlots.cs:78,135,257` | `места пустые и тел два и больше, берутся два ближайших по Z` / `Z по возрастанию, при равенстве — меньший Id` | закрепление мест в игре вдвоём |
| `MainWindow.cs:11482` | `var people = s.Latest?.Users.Count ?? 0;` → «людей в кадре: N» | отладочная строка режима записи (T111b), на поведение не влияет |

## D. Слой захвата и достройка: выбор тела из кадра

| Слой | Где | Цитата/суть |
|---|---|---|
| Kinect: тела из кадра | `src/DanceLab.Capture.Kinect/KinectPoseSource.cs:265-291` | `frame.GetAndRefreshBodyData(bodies)` по всем слотам `BodyFrameSource.BodyCount`; фильтр только `if (body == null \|\| !body.IsTracked) continue;` (274); каждый отслеживаемый корпус → `TrackedUser(unchecked((int)body.TrackingId), joints)` (286). Фильтра «одно тело» НЕТ — передаются все tracked |
| Kinect: confidence | `KinectPoseSource.cs:283` | состояние сустава сохраняется строкой `StateName(j.TrackingState)`, confidence = null; фильтра по доле tracked в слое захвата не нашёл (не подтвердил) |
| Nuitrack | `src/DanceLab.Capture.Nuitrack/NuitrackPoseSource.cs:271-282` | все `data.Skeletons` без фильтра → `new TrackedUser(s.ID, joints)`, у суставов `j.Confidence` передаётся (281). Фильтра «одно тело» нет |
| Достройка: раздача по людям | `src/DanceLab.View/MultiUserReconstructor.cs:26-58` | `// Достройка рассчитана на одного человека: свой реконструктор на каждый id` — кадр режется на однокорпусные кадры (`new SkeletonFrame(..., new[] { u }, ...)`, строка 37), у каждого свой `PoseReconstructor`; люди, пропавшие из кадра, удаляются (50-55). Память по Id есть, гистерезиса по близости нет |
| Достройка: один человек за вызов | `src/DanceLab.Core/Reconstruction/PoseReconstructor.cs:107-114` | `if (frame.Users.Count == 0) { Reset(); ... } var user = frame.Users[0];` — состояние на одного человека (докстринг, строка 38) |

## E. Kinect Face API: чьё лицо читается

| Что | Где | Цитата/суть |
|---|---|---|
| Один FaceFrameSource | `KinectPoseSource.cs:84-91` | `faceSource = new FaceFrameSource(sensor, 0, ...RotationOrientation...)` — создаётся один при `EnableFace` |
| Привязка к телу | `KinectPoseSource.cs:287-290` | `if (faceSource != null && users.Count == 1 && (!faceSource.IsTrackingIdValid \|\| faceSource.TrackingId != body.TrackingId)) { faceSource.TrackingId = body.TrackingId; }` — лицо привязывается к ПЕРВОМУ отслеживаемому телу в слот-порядке массива Kinect (порядок слотов, не близость!). При двух телах лицо ведётся за тем, кто стоит в первом tracked слоте; перепривязка — каждый раз, когда id первого тела изменился |
| Распознанный поворот | `KinectPoseSource.cs:238-242` | `faceTracked = Math.Abs(q.X) + Math.Abs(q.Y) + Math.Abs(q.Z) > 1e-6;` (пустой кватернион = лица нет) |
| Углы в сцену кадра | `KinectPoseSource.cs:313-327` | `var fresh = users.Count > 0 && faceTracked && (DateTime.UtcNow.Ticks - faceAtTicks) < TimeSpan.TicksPerSecond / 2;` → ключи `faceTracked`, `faceLookingAway`, `faceEngaged`; углы `faceYawDeg`/`facePitchDeg` пишутся только при fresh. Углы в Scene.Other общие на кадр — чьё тело, не проверяется |
| Существенное для S132 | следствие | углы лица и поза игрока могут принадлежать разным людям: лицо — «первый слот», игрок — «ближайший корень». Правило T110n (`Users.Count != 1`) сейчас это маскирует, отбрасывая углы при любом втором человеке |

## F. Тесты

| Файл | Имена фактов |
|---|---|
| `tests/DanceLab.View.Tests/GesturePersonTests.cs` | `Pick_EmptyFrame_ReturnsNull`, `Pick_SingleBody_ReturnsIt`, `Pick_TwoBodiesNoHold_ReturnsNearest`, `Pick_HeldBodyStays_EvenWhenOtherIsCloser`, `Pick_HeldBodyGone_ReturnsNearestOfRest`, `Pick_NearestBelowZeroNoHold_ReturnsNull` |
| `tests/DanceLab.View.Tests/PlayerSessionFaceAnglesTests.cs` | `SingleUser_BoolTracked_DoubleAngles_True_SameValues`, `AnglesAsFloats_AndAsStrings_True_SameValues`, `TwoUsers_AndZeroUsers_False_Zeros`, `TrackedFalse_NoTracked_NoAngles_False_Zeros`, `NanYaw_OrNanPitch_False_Zeros`, `NullFrame_AndNullScene_False_Zeros` — правило T110n покрыто «двое → ложь» |
| `tests/DanceLab.Core.Tests/GestureHeadAngleTests.cs` | `Nod_ByAngles_FiresOnceThenAgainAfterRecovery`, `Shake_ByAngles_TwoSidesWithinWindow_FiresOnce`, `Shake_ByAngles_SingleSide_NeverFires`, `FastTurn_BaseDoesNotFollow_OppositeShakeFires`, `TurnHeld_BaseCatchesUp_NodFires`, `TurnAndDip_NoPointing_NoNod` |
| Прямых тестов `NearestUserId` нет | функция private static в MainWindow.cs — не покрыта напрямую (не подтвердил) |

## Итог: ответы на открытый вопрос спеки (trial-scene-players.md:31-33)

- «Ближайший с удержанием» уже есть только у жестов до игры (`GesturePerson.Pick`, MainWindow.cs:5795-5800). У живой игры (UpdateLive, 4532-4539), ритуала входа (6672) и ответа на вопрос «Играем вдвоём?» (5754) удержания НЕТ — переключение на нового ближайшего мгновенное.
- Смена Id телом: Id = TrackingId Kinect (286) / s.ID Nuitrack (281) — трекер может сменить номер, «память» жестов при этом теряется (тело с новым Id не в `presentIds` удерживаемого).
- Лицо с телом связывается по TrackingId первого tracked слота (287-290), не по близости — при двух людях лицо может идти на постороннего; сейчас это скрыто правилом T110n.

## Пропущено / не подтвердил

- Фильтр по confidence или «доле tracked» в слое захвата — не нашёл (Kinect передаёт состояние сустава строкой, Nuitrack — Confidence, но никто его не отсекает; отсечения по длине кости/дрожанию выключены по решению pose_eval — см. AGENTS.md, код не проверял).
- `trial-debug-journal-change.md` и `trial-gesture-menu-change.md`: упоминаний «T110n» в этих файлах не нашёл (grep пуст); T110n живёт в `specs/player/trial-scene.md:235` и `specs/player/trial-replay.md:67`.
- Поле `SessionJournal` не смотрел (по брифу не нужен).
