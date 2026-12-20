# T131b1 — окно: выбор игрока через PlayerPicker (подача кадров, чтение игрока, известные сложения)

## Ход работы

01:27 — начато: прочитан бриф, `PlayerPicker.cs`, спеки и факты.

01:35 — правки кода сделаны по пунктам 1-7 брифа:
- `MainWindow.Capture.cs`: поле `playerPicker`, методы `UpdatePlayerPicker()`,
  статические `CollectPeople(...)` и `KnownBuilds(...)`, метод `ApplyKnownBuilds()`.
- `MainWindow.Startup.cs` (`TickCore`): вызов `UpdatePlayerPicker()` сразу после блока пола,
  до раннего `return` режима Scene и до `UpdateRitual()`.
- `MainWindow.Ritual.cs:77` и `MainWindow.Play.cs:119`: чтение `playerPicker.PlayerId`
  вместо `NearestUserId`, комментарий у каждого места.
- `MainWindow.Input.cs` (`NearestPoseForGestures`, ветка «без duo»): `NearestUserId` и
  `GesturePerson.Pick` убраны, обе дороги читают поле `gesturePersonId`; док-комментарий обновлён.
- `GesturePerson.cs` и его тесты `GesturePersonTests.cs` удалены (после правки п.4 в рабочем
  коде не зовутся; остался только док-комментарий в `MainWindow.cs:860` — файл вне списка брифа).
- `MainWindow.Profiles.cs` (`ApplyProfiles`) и `MainWindow.Login.cs` (`ResetDuoLogin`):
  вызовы `ApplyKnownBuilds()`.
- `MainWindow.Journal.cs` (`PeopleWatch`): дописаны выходы пикера — «игрок …; второй …;
  потерян …; новичок …».

01:36 — написан тест `tests/DanceLab.View.Tests/PlayerPickerWiringTests.cs` (п. 8):
демо-согласованность (сходство с `RitualDemo.StanceMeasures()` не меньше
`PlayerPicker.PlayerBuildMatchAt` = 0,50), сборка `PersonAt` (глубина/смещение как в
`NearestUserId`, без позы — null мерки, без корня человека нет, корень Nuitrack — Waist),
`KnownBuilds` — соло с профилем, соло без действительных мерок, вдвоём.

Дальше: сборка решения, тесты решения.

01:40 — сборка решения: 0 ошибок, 0 предупреждений; тесты решения (один вызов
`dotnet test DanceLab.sln --no-build`): зелёные. Отчёт завершён.

## Итог

Сделано, по пунктам брифа:

1. `tools/player_trial/MainWindow.Capture.cs` — поле `playerPicker` (строка 79), метод
   `UpdatePlayerPicker()` (строка 85): по `session.Latest` собирает людей через
   статический `CollectPeople` (строка 112: на каждого человека корень сырого кадра
   `Topology.Root(s.TrackerId)`, `DepthM` — модуль Z, `X`/`Y` — сырые координаты корня;
   `Measures` — `BodyMeasures.FromPose(поза, пол)` по `s.TryGetUser`, нет позы — null;
   нет корневого сустава — человек в кадр пикера не идёт, как в `CollectBodySpots`);
   пол мерок — `ritualDemo ? 0.0 : floorYm`, тот же, что в ритуале (`MainWindow.Ritual.cs:46`);
   время — `session.Elapsed.TotalSeconds` (перезапуск сессии — время назад, пикер сам сбросит
   наблюдения); дальше `playerPicker.Update(t, people)` и `gesturePersonId = playerPicker.PlayerId`.
   Там же `ApplyKnownBuilds()` (строка 145) и чистая `KnownBuilds(...)` (строка 154): вдвоём
   (оба `duoSlotProfiles` не null) — мерки каждого профиля с валидным `Reference`, иначе соло —
   `profiles.Current?.Reference` если валидны; нет действительных — пустой список.
2. `tools/player_trial/MainWindow.Startup.cs:771` — `UpdatePlayerPicker()` сразу после блока
   пола (`UpdateFloor`/`RecalcFloor`) и до раннего `return` режима Scene (строка 778) и до
   `UpdateRitual()` (строка 784).
3. `tools/player_trial/MainWindow.Ritual.cs:76` (соло-ритуал) и
   `tools/player_trial/MainWindow.Play.cs:119` (соло-игра) — читают `playerPicker.PlayerId`
   вместо `NearestUserId`, у каждого однострочный комментарий; дальше `s.TryGetUser` как было.
4. `tools/player_trial/MainWindow.Input.cs:431-436` (`NearestPoseForGestures`, ветка «без duo»):
   `NearestUserId` и `GesturePerson.Pick` убраны; обе дороги (поток интерфейса и `hold == false`)
   читают поле `gesturePersonId` (строка 434); док-комментарий и примечание про `hold` обновлены.
   Ветка вопроса «Играем вдвоём?» (строка 402), ветки duo и мест — не тронуты.
5. Удалены `tools/player_trial/GesturePerson.cs` и его тест
   `tests/DanceLab.View.Tests/GesturePersonTests.cs`: после правки п. 4 в рабочем коде
   (`tools/`, `src/`) его не зовёт никто — только тесты. Остался один док-комментарий с
   упоминанием `GesturePerson.Pick` в `MainWindow.cs:860` — файл вне списка брифа, не правил.
6. `tools/player_trial/MainWindow.Profiles.cs:159` (`ApplyProfiles`) и
   `tools/player_trial/MainWindow.Login.cs:101` (`ResetDuoLogin`) — вызовы `ApplyKnownBuilds()`.
7. `tools/player_trial/MainWindow.Journal.cs:67-95` — наблюдатель `people` дописывает выходы
   пикера. Итоговый вид строки:
   `люди <номера через запятую>, ближайший <номер|нет>, жесты <номер|нет>, игрок <номер|нет>; второй <номер|нет>; потерян <да|нет>; новичок <номер|нет>`
   (продолжение строки наблюдателя `people`, причина `сенсор`; кадров нет — «нет кадров», как было).
   Возврат в начало по новичку не делается (следующая задача): `NewcomerId` только пишется.
8. Новый `tests/DanceLab.View.Tests/PlayerPickerWiringTests.cs`, 6 тестов, все зелёные:
   - демо-согласованность: `CollectPeople` из демонстрационных поз (`RitualDemo.PoseAt`,
     7 моментов времени) даёт валидные мерки; минимальное
     `ProfileMatcher.Similarity(мерки, RitualDemo.StanceMeasures())` = **1.0000**
     (порог `PlayerPicker.PlayerBuildMatchAt` = 0,50) — позы демо меняют только поворот рук,
     вектор мерок не меняется;
   - сборка `PersonAt`: человек без позы — `Measures` null; глубина — модуль Z и «ближайший»
     совпадает с правилом `NearestUserId` на том же кадре (Z = −2,5 против 1,8 → ид 2);
     X — сырой, без знака экрана; без корневого сустава — человека нет; корень Nuitrack — `Waist`;
   - `KnownBuilds` по трём случаям: соло с профилем — один набор, соло без действительных
     мерок (новый профиль с NaN-Reference и null) — пустой список, вдвоём — два набора
     в порядке мест.

Прогон:

- Сборка: `dotnet build C:/work/dancelab-wt/t131b/DanceLab.sln -v q -nologo -p:NuitrackNet=...` —
  0 ошибок, 0 предупреждений.
- Тесты: `dotnet test C:/work/dancelab-wt/t131b/DanceLab.sln` — зелёные одним вызовом;
  финальная проверка `--no-build`: Voice.Tests 9 пройдено / 1 пропущен (0 не пройдено),
  Core.Tests 491 / 2 пропущено (0), Capture.Tests 55 (0), View.Tests 370 (0) — всего
  925 пройдено, 3 пропущено, 0 не пройдено. Пропущенные — прежние (owner-фикстуры, голос).
- Отдельный прогон `--filter FullyQualifiedName~PlayerPickerWiringTests`: 6 из 6.

Где остались `NearestUserId` (рабочий код):

- `MainWindow.Scene3d.cs:181` — режим Scene, диагностика (разрешено брифом);
- `MainWindow.Input.cs:402` — вопрос «Играем вдвоём?» (разрешено брифом);
- `MainWindow.Journal.cs:87` — наблюдатель `people`: бриф п. 7 требует сохранить в строке
  «список номеров и ближайшего» — «ближайший» остаётся вызовом `NearestUserId`;
- `MainWindow.Capture.cs:56` — само определение (общий помощник), `:109` — упоминание в
  док-комментарии `CollectPeople`.

Не подтвердил / проблемы:

- Число сходства демо-позы 1.0000 — порог 0,50 подтверждён с запасом (см. выше).
- Поведенческие следствия по букве контракта (в отчёт, без правок кода):
  - на входе (сложения не заданы) игрок теперь появляется через 2 с стояния в зоне
    (`PlayerEnterSec`), а не мгновенно, и только при |X| ≤ 0,80 м — это правило входа
    из контракта ядра; до тех пор `PlayerId` пуст и ритуал/игра ждут;
  - после `ResetDuoLogin` (экран входа) `ApplyKnownBuilds` оставляет соло-сложение текущего
    профиля (у брифа: «иначе соло — `profiles.Current?.Reference`»), поэтому при повторном
    входе под тем же профилем пикер опознаёт человека по меркам, а не по правилу входа;
  - человек кадра без корневого сустава не подаётся пикеру (глубины и места нет) — решение
    по образцу `CollectBodySpots`, отмечено в док-комментарии `CollectPeople` и в тесте;
- Док-комментарий `MainWindow.cs:858-861` (поле `gesturePersonId`) упоминает удалённый
  `GesturePerson.Pick` — файл `MainWindow.cs` вне списка брифа, не правил (одна строка
  комментария, на сборку и тесты не влияет).
- Регрессии с `--journal` не запускались (запрещены брифом): строки `people` сравнит
  ведущий проект.

## Микродополнение (перенос на основную папку с выносом профилей)

01:40 — причина: в основной папке влит вынос фичи «Профили», тело `ApplyProfiles` переехало
в `tools/player_trial/Features/ProfilesFeature.cs`; правка `MainWindow.Profiles.cs`
при переносе конфликтовала. git-команды не выполнялись, правились только файлы.

- `tools/player_trial/Features/ProfilesFeature.cs`:
  - `IProfilesHost` — новый член `void ApplyKnownBuilds();` (строка 54, комментарий
    «Сложения игроков — пикеру выбора игрока (S131, T131b1)»);
  - `ApplyProfiles` (строка 224) — вызов `host.ApplyKnownBuilds()` (строка 238) в том же
    месте, где был в первой правке: безусловно, сразу после ветки `currentChanged`
    (`ResetBodyCalibration`) и до блока `openLibrary`. Место выбрано так, потому что в первой
    правке вызов стоял именно безусловно на этом месте — и правка тела `ApplyProfiles`
    в фиче слово в слово повторяет прежнее состояние метода; смена текущего профиля меняет
    мерки (ритуал дописал версию), поэтому вызов нужен при каждом `ApplyProfiles`, не только
    при смене текущего.
- `tools/player_trial/MainWindow.Profiles.cs:50` — явная реализация
  `void IProfilesHost.ApplyKnownBuilds() => ApplyKnownBuilds();` рядом с остальными
  (метод окна `ApplyKnownBuilds` с телом в `MainWindow.Capture.cs` пережил перенос без правок).
- Вызов в `MainWindow.Login.cs:101` (`ResetDuoLogin`) — остался как был.
- `tests/DanceLab.View.Tests/ProfilesFeatureTests.cs` — записывающая заглушка
  `RecordingHost` дополнена: счётчик `ApplyKnownBuildsCalls` (строка 296) и метод
  `ApplyKnownBuilds()` (строка 328).
- Ссылки окна на `duoSlotProfiles` (`MainWindow.cs:446`, пересылка в `Profiles.duoSlotProfiles`)
  и `profiles` (`MainWindow.cs:894`) после выноса фичи ведут к тем же данным —
  `KnownBuilds(...)` в `MainWindow.Capture.cs` правок не потребовал.

Прогон: сборка решения — 0 ошибок, 0 предупреждений; `dotnet test DanceLab.sln --no-build`
одним вызовом — зелёные: Voice.Tests 9 / 1 пропущен, Core.Tests 491 / 2 пропущено,
Capture.Tests 55, View.Tests 381 (после переноса в наборе новые тесты основной папки;
`PlayerPickerWiringTests` и `ProfilesFeatureTests` зелёные).
