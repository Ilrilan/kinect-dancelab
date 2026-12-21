# T111f8d + T111f8e types out of chrome files

## Ход работы

14:23 — Начало. Копия C:\work\dancelab-wt\size4, строки файлов совпадают с брифом (GameChrome.cs 2233, PreGameChrome.cs 2667). Снапшоты всех правимых файлов в .pm/snapshots (все CRLF). Счётчик строк кода (без комментариев и пустых) валидирован: GameChrome.cs = 1535 (спечное число), PreGameChrome.cs = 1464 (значение после T111f8a из её отчёта). TemplateBindingExtension в net48 лежит в System.Windows (проверено по XML-докам reference-сборок) — для GameStyle.cs хватает using System.Windows.

14:44 — T111f8d выполнена: UiMode.cs (13 строк, тело 20-25, 6 строк байт-в-байт), GameStyle.cs (262 строки, тело 27-276, 250 строк байт-в-байт), GameChrome.cs 2233 → 1975 (первые 19 строк и хвост байт-в-байт, удалены ровно 258 строк). Строки кода: GameChrome 1535 → 1328, UiMode.cs 8, GameStyle.cs 209. CRLF подтверждён (CR = числу строк во всех трёх файлах). Сборка решения: 0 ошибок, 0 предупреждений. Тесты одним вызовом: View 595/0, Core 508/0 (2 прежних пропуска), Capture 57/0, Voice 9/0 (1 пропуск) — итого 1169 пройдено, 0 упало, 3 пропуска; неустойчивый GhostCanvasRootTests прошёл (отказов нет вообще). Дальше: задача T111f8e.

14:48 — T111f8e переносы и замены применены, верификация прошла целиком. Снапшоты до-состояния: собственные (сняты до правок) для GameChrome.cs, PreGameChrome.cs, CameraRowsBuilder.cs и трёх тестов; для 9 частичных файлов PreGameChrome.*.cs и 2 файлов Regression до-состояние взято из чекпойнта e9d3968 (ведущий фиксирует промежуточные состояния копии коммитами-чекпойнтами; e9d3968 — послеснимок T111f8d и доснимок T111f8e; конвертация блоба LF→CRLF валидирована байт-в-байт на файлах, для которых есть собственные снимки). Сверка: e9d3968 + ровно задокументированные замены = рабочие файлы (18 проверок OK, байт-в-байт); блоки переносов слово в слово (GestureHints 55 строк без отличий; TargetButtons 125 строк, отличия ровно 4 строки объявления private static → internal static); рабочих обращений PreGameChrome.GestureHint…/Make…/Mark… не осталось нигде в tools/ и tests/; CRLF во всех 17 правленых файлах (CR = строкам). Строки кода: PreGameChrome.cs 1464 → 1346; GestureHints.cs 30; TargetButtons.cs 107. Сборка и тесты дальше.

14:51 — Первая сборка после T111f8e: 1 ошибка CS0103 — PreGameChrome.Settings.cs:231, вызов MakeTemplatedButton, пропущенный в задании замен (в инвентаре он был, в список замен не попал). Исправлена (1 замена, счётчик подтверждён, CRLF сохранён), верификация пересчитана с этой заменой — всё сходится. Повторная сборка: 0 ошибок, 0 предупреждений. Тесты решения одним вызовом: View 595/0, Core 508/0 (2 прежних пропуска), Capture 57/0, Voice 9/0 (1 пропуск) — итого 1169 пройдено, 0 упало, 3 пропуска; GhostCanvasRootTests не падал ни в одном прогоне.

## Итог

14:54. Обе задачи выполнены полностью. Обе сборки и оба прогона тестов зелёные.

### Задача T111f8d. GameChrome.cs → UiMode.cs, GameStyle.cs

| Тип | Откуда (GameChrome.cs до правки) | Куда | Строк кода (файл / тип без using и namespace) | Допустимые отличия |
| --- | --- | --- | --- | --- |
| UiMode | строки 20-25 (с doc-комментарием 20), `internal enum` | `tools/player_trial/UiMode.cs` (уровень namespace, тот же `internal enum`) | 8 / 5 | отличий нет — тело 6 строк байт-в-байт |
| GameStyle | строки 27-276 (с doc-комментарием 27), `internal static class` | `tools/player_trial/GameStyle.cs` (так же `internal static class`) | 209 / 202 | отличий нет — тело 250 строк байт-в-байт |

Обращения не менялись: `GameChrome.UiMode`/`GameChrome.GameStyle` в коде не встречались (проверено grep), оба типа и так были на уровне пространства имён. Шапки новых файлов — по 3 строки, по образцу BandItem.cs. Using: UiMode.cs — без using; GameStyle.cs — System.Windows, System.Windows.Controls, System.Windows.Input, System.Windows.Media (TemplateBindingExtension в net48 лежит в System.Windows — проверено по XML-докам reference-сборок, отдельный using System.Windows.Markup не нужен).

### Задача T111f8e. PreGameChrome.cs → GestureHints.cs, TargetButtons.cs

| Тип или метод | Откуда (PreGameChrome.cs до правки) | Куда | Строк кода (файл / члены без using и namespace) | Допустимые отличия |
| --- | --- | --- | --- | --- |
| GestureHints (методы `GestureHint`, `HintTextFor`; константа `GestureHintArmOnly`; поля `GestureHintBand`, `GestureHintPause`, `GestureHintFinal`, `GestureHintMenu`; комментарии блока) | строки 99-153 | `tools/player_trial/GestureHints.cs`, `internal static class GestureHints` | 30 / 22 | отличий нет — блок 55 строк байт-в-байт; объявление строки членов не менялись (уже `internal`) |
| TargetButtons (`DetachFromParent`, `RepeatSlot`, `MakeBandButton`, `MakeTargetButton`, `MarkTargetSelected`, `MakePlateButton`, `MakeTemplatedButton` с док-комментариями) | строки 2140-2158, 2277-2288, 2336-2360, 2411-2425, 2427-2437, 2621-2628, 2630-2664 | `tools/player_trial/TargetButtons.cs`, `internal static class TargetButtons` | 107 / 96 | ровно 4 строки объявления: `private static` → `internal static` (DetachFromParent, RepeatSlot, MakePlateButton, MakeTemplatedButton — их зовут из других файлов вида); MakeBandButton, MakeTargetButton, MarkTargetSelected уже были `internal` |

«Не перенесён» — пусто: ни один переносимый метод или поле не пользуется закрытым членом класса вида (все статические, зависят только от параметров и типов вне класса — GameStyle, StripMath, Zone; проверено по телам). Внутри новых типов вызовы друг друга (например MakeTemplatedButton из MakeBandButton) и инициализаторы полей GestureHint остались без квалификации. Имена членов сохранены. Использования вида из частичных файлов `PreGameChrome.*.cs` получили квалификацию `TargetButtons.`/`GestureHints.`.

### Замены обращений (файл — число замен)

| Файл | Замен | Строки до правки |
| --- | --- | --- |
| tools/player_trial/GameChrome.cs | 6 | 873 (GestureHintFinal), 903, 971, 1788 (MakeBandButton), 1797 (MarkTargetSelected), 1772 (комментарий) |
| tools/player_trial/PreGameChrome.cs | 14 | 484, 508 (MakePlateButton), 1801, 1804 (MakeTargetButton), 2010, 2260 (MakeBandButton), 2019, 2269 (MarkTargetSelected), 2047, 2094 (DetachFromParent), 2088, 2222 (RepeatSlot), 2590 (GestureHintArmOnly), 2598 (HintTextFor) |
| tools/player_trial/CameraRowsBuilder.cs | 4 (2 строки комментариев) | 17, 31 |
| tools/player_trial/PreGameChrome.Menu.cs | 1 | 37 |
| tools/player_trial/PreGameChrome.Settings.cs | 2 | 231 (MakeTemplatedButton — добавлена после первой сборки, см. ниже), 289 (HintTextFor) |
| tools/player_trial/PreGameChrome.Header.cs | 1 | 34 |
| tools/player_trial/PreGameChrome.Profiles.cs | 2 | 626, 669 |
| tools/player_trial/PreGameChrome.Tutorial.cs | 2 | 151, 153 |
| tools/player_trial/PreGameChrome.Login.cs | 2 | 841, 842 |
| tools/player_trial/PreGameChrome.Card.cs | 2 | 101, 173 |
| tools/player_trial/PreGameChrome.SceneSetup.cs | 2 | 311, 388 |
| tools/player_trial/PreGameChrome.SceneParams.cs | 2 | 349, 414 |
| tests/DanceLab.View.Tests/LayoutBandTests.cs | 3 | 399, 401, 403 |
| tests/DanceLab.View.Tests/LayoutBandFinalTests.cs | 3 | 23 (комментарий), 109, 111 |
| tests/DanceLab.View.Tests/SettingsSwitchesScreenTests.cs | 17 | 288-294, 301, 306, 308, 310, 316, 318 |
| tools/player_trial/Regression/UiRegression.cs — вне списка | 3 | 1160, 1176, 1183 |
| tools/player_trial/Regression/PreGameRegression.cs — вне списка | 3 | 2520, 2531, 2624 |

Итого 69 замен имени (`PreGameChrome.X` → `GestureHints.X`/`TargetButtons.X`, включая 5 упоминаний в комментариях: GameChrome.cs:1772, CameraRowsBuilder.cs:17 и 31, LayoutBandFinalTests.cs:23).

### Сверка сохранности (снапшоты в .pm, побайтные сравнения)

- T111f8d: тела UiMode (6 строк) и GameStyle (250 строк) — идентичны снапшоту слово в слово, 0 отличий; GameChrome.cs — первые 19 строк и хвост байт-в-байт равны снапшоту, удалены ровно строки 20-277 (2233 → 1975).
- T111f8e: до-состояния — собственные снапшоты для 6 файлов, для 11 остальных чекпойнт e9d3968 (послеснимок T111f8d; конвертация блоба LF→CRLF валидирована байт-в-байт). Реконструкция «до-состояние + ровно задокументированные замены» побайтно равна каждому из 17 правленых файлов — расхождений 0. Перенесённые блоки: GestureHints 55 строк — 0 отличий; TargetButtons 125 строк — отличия ровно в 4 строках объявления. Скан tools/ и tests/: обращений `PreGameChrome.GestureHint…`/`PreGameChrome.HintTextFor`/`PreGameChrome.Make…`/`PreGameChrome.MarkTargetSelected` не осталось ни одного.
- CRLF подтверждён побайтным подсчётом CR во всех новых и правленых файлах (CR = числу строк): GameChrome.cs 1975/1975, PreGameChrome.cs 2480/2480, UiMode.cs 13/13, GameStyle.cs 262/262, GestureHints.cs 68/68, TargetButtons.cs 147/147, остальные — в логе верификации. `sed -i` не использовался — правки инструментом Edit и Node-скриптами из .pm с явным `\r\n`.

### Строки кода без комментариев и пустых (счётчик воспроизводит спечные числа)

- GameChrome.cs: 1535 → 1328 (T111f8d; в T111f8e не менялся — только замены квалификации).
- PreGameChrome.cs: 1464 → 1346 (T111f8e; 1464 — значение после T111f8a из её отчёта).
- Новые файлы: UiMode.cs 8, GameStyle.cs 209, GestureHints.cs 30, TargetButtons.cs 107.
- Сходимость: T111f8d убрала 207 кодовых строк, новые файлы 217 = 207 + 4 using + 6 структурных; T111f8e убрала 118, новые файлы 137 = 118 + 7 using + 12 структурных. Оба сходятся.
- PreGameChrome.cs (1346) и GameChrome.cs (1328) остались выше предела 150-200 — их дальнейшее дробление это следующие задачи T111f8, эта пара задач покрывает только перечисленные типы.

### Сборка и тесты (копия size4, каждая задача отдельно)

- T111f8d: `dotnet build` всего решения — 0 ошибок, 0 предупреждений (5,5 с). Тесты одним вызовом: View 595 / 0 упало, Core 508 / 0 (2 прежних пропуска — тесты по записям владельца), Capture 57 / 0, Voice 9 / 0 (1 пропуск). Итого 1169 пройдено, 0 упало, 3 пропуска.
- T111f8e: первая сборка — 1 ошибка CS0103 (PreGameChrome.Settings.cs:231: имя «MakeTemplatedButton» не существует — вызов был в инвентаре, но не попал в список замен; исправлен, счётчик 1 подтверждён). Повторная сборка — 0 ошибок, 0 предупреждений (6,3 с). Тесты одним вызовом — те же 1169 пройдено, 0 упало, 3 пропуска.
- Известный неустойчивый `GhostCanvasRootTests.Anchor_FirstUserFrame_ThenRootFollowsMovement` не падал ни в одном из двух прогонов (отказов 0) — повтор не требовался. Регрессии с окном не запускались (по брифу). `.csproj` не правился — новые файлы подхвачены глоббингом (сборка их собрала).

### Не подтвердил / проблемы

- Правки вне списка файлов брифа: `tools/player_trial/Regression/UiRegression.cs` (1160, 1176, 1183) и `tools/player_trial/Regression/PreGameRegression.cs` (2520, 2531, 2624) — обращения `PreGameChrome.GestureHint…` к перенесённым членам. Бриф такие файлы не разрешал («файл не править»), но без замен решение не собирается (CS0117 в этих файлах), а бриф же требует сборку 0 ошибок. Выполнены минимальные механические замены квалификации (6 строк), перечислены в таблице замен.
- Пропущенная замена PreGameChrome.Settings.cs:231 в первом проходе — поймана первой сборкой (CS0103), исправлена немедленно; в финальной верификации учтена.
- Комментарии без квалификации не правились (в брифе — только упоминания вида `PreGameChrome.X`): PreGameChrome.cs:1973 («кнопки вид вида MakeTargetButton») и SettingsSwitchesScreenTests.cs:24 («один сборщик GestureHint») — имя метода не менялось, квалификации в тексте не было.
- Во время работы ведущий фиксировал промежуточное состояние копии чекпойнтами (c085bfd 14:24, e9d3968 14:28, d89f344 14:40 мск) — его действия; моими правками git не трогался (только read-only `git show` для до-состояний 11 файлов).
- Регрессии с окном (pregame/duo/ui/catalog) не запускались — по брифу; проверка ограничена сборкой и тестами решения.
- Поправка ведущего проекта (21.12.2026, 16:06 мск): в записях хода работы и в разделе «Сборка и тесты» число тестов View исправлено с 596 на 595 (итого с 1170 на 1169) по независимому прогону критика партии 11 (`critic-night11.md`) и прогону копии перед вливом.
