# T111f8a. PreGameChrome.cs: соседние и вложенные типы — в свои файлы

## Ход работы

- 12:29 — отчётный файл создан. Спека прочитана (specs/player/trial-architecture.md, «Размеры и размещение», T111f8a в списке T111f8).
- 12:33 — границы типов сверены по файлу: BandItem 61-100 (вложен), RootGrid 2480-2510 с комментарием (вложен), CameraRowsBuilder 2740-2944 (уже на уровне namespace, internal static), PlayArea 2946-2971 (там же). Замены `PreGameChrome.BandItem`: 10 в CameraRowsBuilder (2763-2837), 1 в GameChrome.cs:2032. `PreGameChrome.RootGrid`/`PreGameChrome.PlayArea` в коде не встречаются; единственное упоминание — doc-комментарий Features/SettingsFeature.cs:180 (файл вне разрешённого списка, комментарий — на компиляцию не влияет, не правлю, см. Итог). RecordCard (998-1005) не трогаю. Коллизий имён RootGrid/BandItem/PlayArea/CameraRowsBuilder в namespace PlayerTrial нет.
- 12:36 — снапшоты блоков и исходников в .pm (snap-BandItem/RootGrid/CameraRowsBuilder/PlayArea-before.txt, PreGameChrome-before.cs, GameChrome-before.cs). CRLF исходника подтверждён (file: CRLF).
- 12:37 — созданы 4 новых файла (BandItem.cs 50 строк, RootGrid.cs 43, CameraRowsBuilder.cs 218, PlayArea.cs 34; все CRLF, заголовочный комментарий с «вынесен из PreGameChrome.cs, задача T111f8a, правило о размерах файлов», using только нужные). Из PreGameChrome.cs удалены строки 61-101, 2480-2511, 2740-2971 (2972 → 2667 строк); в GameChrome.cs заменена ровно строка 2032. Попутный инцидент: MSYS sed -i перевёл оба правленых файла на LF — восстановлено unix2dos, проверено tr-подсчётом CR (2667/2667 и 2233/2233).
- 12:38 — сверка слову в слово побайтно (cmp): BandItem 40 строк — идентично (допустимые отличия: объявление public→internal, сдвиг влево на 4 пробела); RootGrid 31 строка — идентично (private→internal, сдвиг); CameraRowsBuilder 205 строк — идентично (10 замен PreGameChrome.BandItem→BandItem, ровно 10 по строгой проверке); PlayArea 26 строк — идентично без единого отличия. Итого сверено 302 строки, расхождений вне допустимого: 0. PreGameChrome.cs побайтно равен «до» минус три диапазона; GameChrome.cs — ровно одна изменённая строка (2032).
- 12:39 — строки кода без комментариев и пустых (счётчик воспроизводит спечное 1670 у исходника): PreGameChrome.cs 1670 → 1464; BandItem.cs 29; RootGrid.cs 26; CameraRowsBuilder.cs 156; PlayArea.cs 16. Сходится: 206 убрано, 227 в новых = 206 перенесённых + 9 using + 12 структурных строк namespace. CRLF во всех 6 файлах подтверждён (CR=строкам). Блочных комментариев нет (счётчик точен). RecordCard не тронут; .csproj не правился (SDK-глоббинг).

## Итог

12:49. Задача выполнена полностью.

| Тип | Откуда (PreGameChrome.cs до правки) | Куда | Строк кода (файл / тип без using и namespace) | Допустимые отличия |
| --- | --- | --- | --- | --- |
| BandItem | строки 61-100, вложен в PreGameChrome, `public readonly struct` | `tools/player_trial/BandItem.cs` (уровень namespace, `internal readonly struct`) | 29 / 24 | объявление public→internal; блок сдвинут влево на 4 пробела (вложенный → уровень namespace) |
| RootGrid | строки 2480-2510 (с комментарием 2480-2484), вложен, `private sealed class` | `tools/player_trial/RootGrid.cs` (`internal sealed class RootGrid : Grid`) | 26 / 20 | private→internal; сдвиг влево на 4 |
| CameraRowsBuilder | строки 2740-2944 (с комментарием 2740-2746), соседний, уровень namespace, `internal static class` | `tools/player_trial/CameraRowsBuilder.cs` (так же `internal static class`) | 156 / 149 | 10 замен `PreGameChrome.BandItem` → `BandItem` |
| PlayArea | строки 2946-2971 (с комментарием 2946-2953), соседний, `internal static class` | `tools/player_trial/PlayArea.cs` | 16 / 13 | отличий нет ни одного |

Сверка сохранности (снапшоты до правки в `.pm`, побайтное cmp): сверено 302 строки (40+31+205+26), расхождений вне допустимого — 0. Строгая проверка против сырого снапшота: у BandItem и RootGrid ровно по одной отличающейся строке (объявление модификатора), у CameraRowsBuilder ровно 10 строк с заменой `PreGameChrome.BandItem`, у PlayArea — 0. Тела (конструкторы, члены, комментарии типов) — слово в слово.

Строки кода без комментариев и пустых строк (счётчик воспроизводит спечное 1670 у исходного файла): PreGameChrome.cs 1670 → 1464; новые файлы: BandItem.cs 29, RootGrid.cs 26, CameraRowsBuilder.cs 156, PlayArea.cs 16. Сходимость: из вида убрано 206 кодовых строк, в новых файлах 227 = 206 перенесённых + 9 using + 12 структурных строк namespace. PreGameChrome.cs остался длиннее предела (1464) — его дальнейшее дробление задачами T111f8b/T111f8c и следующими шагами, эта задача покрывает только четыре указанных типа.

Сборка: `dotnet build` всего решения — 0 ошибок, 0 предупреждений (28,4 с). Тесты: `dotnet test` всего решения одним вызовом — DanceLab.View.Tests 589 пройдено / 0 упало, DanceLab.Core.Tests 508 / 0 (2 пропуска — прежние, тесты по записям владельца), DanceLab.Capture.Tests 57 / 0, DanceLab.Voice.Tests 9 / 0 (1 пропуск). Итого 1163 пройдено, 0 упало, 3 пропуска. Известный неустойчивый `GhostCanvasRootTests.Anchor_FirstUserFrame_ThenRootFollowsMovement` прошёл с первого раза — повтор не требовался. CRLF во всех шести файлах подтверждён побайтным подсчётом CR (равен числу строк). `.csproj` не правился — новые файлы подхвачены глоббингом (сборка их собрала). RecordCard (998-1005) не тронут.

Не подтвердил / проблемы:
- Найдено, но не исправлено: doc-комментарий `Features/SettingsFeature.cs:180` — «считает PreGameChrome.PlayArea». Файл не входит в разрешённый брифом список («только эти»), упоминание в комментарии на компиляцию не влияет. Требует правки на простое имя в следующей задаче, трогающей этот файл.
- Инцидент инструмента (устранён): MSYS `sed -i` перевёл оба правленых файла на LF; восстановлено `unix2dos`, проверено подсчётом CR-байтов. Новые файлы писались сразу в CRLF.
- Регрессии с окном не запускались (по брифу).

## Дополнение после возобновления

13:55. Выполнено разрешённое дополнение из пункта «не исправлено».

- `tools/player_trial/Features/SettingsFeature.cs`, строка 180, только комментарий: «считает PreGameChrome.PlayArea.» → «считает PlayArea.» (тип теперь на уровне namespace, `tools/player_trial/PlayArea.cs`). Правка тулом Edit, не sed; против HEAD отличается ровно одна строка (180), других изменений нет.
- Концы строк: CRLF сохранён — CR-байтов 493 при 493 строках (до правки тоже 493/493).
- Сборка решения: `dotnet build C:/work/dancelab-wt/size1/DanceLab.sln -p:NuitrackNet=...` — 0 ошибок, 0 предупреждений (10,3 с).
- Тесты: `dotnet test tests/DanceLab.View.Tests/DanceLab.View.Tests.csproj -p:NuitrackNet=...` (сразу после сборки решения) — пройдено 589, не пройдено 0, пропущено 0, всего 589. Строка «журнал регрессии не записан» в выводе — штатное сообщение теста, не отказ.
- Перенос четырёх типов, правка GameChrome.cs и концы строк подтверждены ведущим до возобновления, переделок не было; готовые файлы не переписывались.
