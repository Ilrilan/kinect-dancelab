# T111f8du3: часть окна «вдвоём», шаг 3 (вход вдвоём и демо-игроки)

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/du3-entry
Статус: в работе

## Перечень сущностей

(заполняется после чтения исходного файла)

## Перечень сущностей (MainWindow.Duo.cs, 216 строк кода до задачи)

| Сущность | Обязанность | Члены (строки файла) | Строк кода | Зависит от | Новый файл, тип |
|---|---|---|---|---|---|
| DemoDuoMatch(int side) | узнавание демо-входа: слева всегда «Аня», справа по варианту duoDemoMatchKind | метод, 114-147 | 34 | profiles, duoDemoMatchKind; ProfileMatch, ProfileMatcher | Features/DuoEntryOps.cs, DuoEntryOps |
| EnterDuo() | «Играть вдвоём»: закрепление профилей и мерок за игроками пары, мерки правого места в его профиль, сброс входа, плашка и переключатель, вход левого или главное меню | метод, 149-207 | 59 | duoSlotProfiles, duoRitualMeasures, duo, playersCount, duoPlayers, loginSlots, track, profiles, SaveProfiles, preGame, ResetDuoLogin, EnterAs, remeasureProfileId, ShowPreGame | Features/DuoEntryOps.cs, DuoEntryOps |
| DuoHeaderText() | текст плашки шапки «Аня и Гость», с пустой стороной одно имя | метод, 209-225 | 17 | duoPlayers | Features/DuoEntryOps.cs, DuoEntryOps |
| FillDemoPlayer(index, side, profile) | заполнение демо-игрока пары из профиля: сторона, профиль, имя, мерки, обнуление счёта | метод, 227-246 | 20 | duoPlayers, track | Features/DuoEntryOps.cs, DuoEntryOps |
| остаётся в файле | пересылки к login / DuoAttemptRunner / DuoLayoutView / DuoZoneRenderer, поля окна (videoPanel, ghost, playersCount, duoPlayers, attemptSlots, duoSlotProfiles, duoCenter, views, track, ghostLen и др.), явная реализация IDuoAttemptHost | 35-113, 249-299 | ~130 | окно, сенсор | MainWindow.Duo.cs, MainWindow |

Четыре тела выносятся одним типом DuoEntryOps (в пределах лимита четыре новых типа) с поверхностью IDuoEntryHost; экран до игры ILoginView передаётся конструктором.

## Поверхность IDuoEntryHost (по чтению перенесённых тел)

| Член | Назначение |
|---|---|
| UserProfile?[] DuoSlotProfiles { get; } | профили мест входа (0 левое, 1 правое) |
| BodyMeasures?[] DuoRitualMeasures { get; } | мерки мест входа |
| bool Duo { set; } | запись признака «вдвоём» |
| int PlayersCount { get; set; } | число игроков (тело пишет 2 и позже читает для переключателя) |
| PlayerRun[] DuoPlayers { get; } | массив игроков пары |
| PlayerSlots LoginSlots { get; } | места входа (идентификаторы тел) |
| CanonicalTrack? Track { get; } | трек: запасная длина ноги |
| ProfileStoreState Profiles { get; set; } | чтение и запись хранилища профилей |
| MainWindow.DuoDemoMatchKind DuoDemoMatchKind { get; } | вариант демо-совпадения справа |
| string? RemeasureProfileId { set; } | запись идентификатора перезаписи (сброс null) |
| void SaveProfiles() | сохранение профилей |
| void SetProfiles(ProfileStoreState) | показ списка профилей на виде: ILoginView не несёт SetProfiles (он у PreGameChrome), файл ILoginView.cs вне списка разрешённых |
| void ResetDuoLogin() | сброс входа вдвоём |
| void EnterAs(UserProfile, BodyMeasures?) | вход одного игрока |
| void ShowPreGame(bool) | показ экранов до игры |

## Ход работы

- создан файл отчёта (первое действие)
- прочитаны исходный файл, образец DuoAttemptRunner, ILoginView, тестовые образцы; имена DuoEntryOps / IDuoEntryHost / DuoEntryOpsTests свободны; рефлексии GetField по duoPlayers/playersCount нет (пункт 6 брифа выполнен, записи нет)
- Surface: preGame окна это PreGameChrome (MainWindow.Startup.cs:876), в DuoEntryOps передаётся как ILoginView; SetProfiles у вида идёт через член хоста
- DuoEntryOps.cs создан: 4 тела перенесены слово в слово, в телах заменены только обращения к членам окна (через host) и квалификация вложенного enum (MainWindow.DuoDemoMatchKind)
- MainWindow.Duo.cs: IDuoEntryHost в списке интерфейсов класса, четыре тела заменены переходниками с прежними именами, сигнатурами и доступностью, явная реализация поверхности по одной строке на член, ленивый экземпляр duoEntryOps
- сняты осиротевшие закрытые пересылки (dead_fwd2, только свой файл): duoRitualMeasures (читатель был только в перенесённом теле), FindPlayerByBody и OtherPlayer (без читателей во всём проекте; тесты зовут те же методы раннера). Снято 3 строки кода пересылок и их док-комментарии
- первая сборка упала: CS0103 PreGameScreen в DuoEntryOps.cs (тип живёт в DanceLab.Core.Flow, а не в PlayerTrial); добавлен using, пересборка зелёная. Других правок не потребовалось
- DuoEntryOpsTests.cs создан: 6 фактов на заглушках хоста и вида (собственные, в новом файле); прежние тесты не менялись

## Итог

### Сделано

Сущности и файлы: DuoEntryOps (internal sealed, tools/player_trial/Features/DuoEntryOps.cs) с поверхностью IDuoEntryHost в том же файле: DemoDuoMatch, EnterDuo, DuoHeaderText, FillDemoPlayer (тела слово в слово, док-комментарии перенесены). Окно реализует IDuoEntryHost явно в MainWindow.Duo.cs, переходники DuoDuoMatch/EnterDuo/DuoHeaderText/FillDemoPlayer с прежними именами сохранены; зовущие их MainWindow.Flow.Login.cs и ILoginHost не менялись.

Размеры (строк кода, счётчик проекта):

| Файл | До | После |
|---|---|---|
| tools/player_trial/MainWindow.Duo.cs | 216 | 126 |
| tools/player_trial/Features/DuoEntryOps.cs | нет | 144 |
| tests/DanceLab.View.Tests/DuoEntryOpsTests.cs | нет | 167 |

Новые тесты: tests/DanceLab.View.Tests/DuoEntryOpsTests.cs, 6 фактов (демо-вход слева «Аня»; справа по варианту RightNoMatch/RightSuggest/Normal; плашка «Аня и Гость» и одно имя при пустой стороне; FillDemoPlayer берёт мерки профиля и обнуляет счёт; EnterDuo ставит «вдвоём», двух игроков, зовёт сброс, плашку, переключатель и вход левого; без профиля слева открывает главное меню).

Числа тестов (до / после): Core 1088 (2 пропуска) / 1088 (2 пропуска); Capture 93 / 93; Voice 22 (1 пропуск) / 22 (1 пропуск); View 2290 / 2296 (до правок прогон не дошёл из-за первой сборки, число 2290 выведено как 2296 минус 6 новых фактов). Рост ровно на 6 новых фактов.

Строки Passed! (copy_check du3-entry du3):

- Passed! - Failed: 0, Passed: 1088, Skipped: 2 - DanceLab.Core.Tests.dll
- Passed! - Failed: 0, Passed: 93, Skipped: 0 - DanceLab.Capture.Tests.dll
- Passed! - Failed: 0, Passed: 22, Skipped: 1 - DanceLab.Voice.Tests.dll
- Passed! - Failed: 0, Passed: 2296, Skipped: 0 - DanceLab.View.Tests.dll
- build exit 0 (без предупреждений), test exit 0, отказов 0

### Неверно или неточно

- SetProfiles: в перенесённом теле остался вызов preGame.SetProfiles(...), но ILoginView не несёт SetProfiles (он у вида PreGameChrome, Features/IProfilesView.cs), а файл Login/ILoginView.cs вне списка разрешённых. Член заведён на поверхности IDuoEntryHost (void SetProfiles(ProfileStoreState)), окно реализует строкой preGame.SetProfiles(profiles). Отступление от «вид через ILoginView» ровно на один член, поведение не менялось.
- Число тестов View до правок не измерено первым прогоном (первая сборка упала на моём CS0103, до тестов View прогон не дошёл): 2290 выведено из 2296 минус 6 новых фактов.
- Скрипт dead_fwd2 пометил unused также Features/LoginFeature.cs:123 (private void EnterDuo() => host.EnterDuo();): чужой файл вне разрешённого списка, не тронут, для следующего шага цепочки.

### Пропущено

- Нет. Пункт брифа о рефлексии: grep GetField по duoPlayers/playersCount в tests и tools пуст, чтений полей, которых касается вынос, нет. Всё из разрешённого списка файлов сделано, бюджет не исчерпан.

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка du3): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2296 (2290 и 6 новых фактов), отказов 0.
- `Features/DuoEntryOps.cs` прочитан целиком, добавленные строки диффа `MainWindow.Duo.cs` прочитаны: четыре тела перенесены слово в слово, обращения к членам окна заменены поверхностью хоста; окно реализует `IDuoEntryHost` явно, по одной строке на член; четыре переходника с прежними именами, сигнатурами и доступностью.
- Отступление исполнителя принято: `SetProfiles` вынесен на поверхность хоста (его нет в `ILoginView`), окно реализует одной строкой.
- Сняты три пересылки окна, оставшиеся без читателей: `duoRitualMeasures`, `FindPlayerByBody`, `OtherPlayer`; сборка без ошибок это подтверждает.
- Размеры: `MainWindow.Duo.cs` 216 → 126 (минус 90), `Features/DuoEntryOps.cs` 144. Часть окна в норме.
- Расход: 33 вызова, около 1,32 миллиона токенов.
