# T111f8u26: разборка tests/DanceLab.Core.Tests/FlowTests.cs по группам сущностей

Дата: 25.12.2026
Статус: готово

## Сделано

Исходник tests/DanceLab.Core.Tests/FlowTests.cs (519 строк, 14 Fact, 0 Theory)
разобран скриптом .pm/split_flowtests.cjs на 8 новых файлов, исходник удалён.
Перенос диапазонами строк, текст слово в слово; первый файл групп (Machine) держит
заголовочный комментарий исходника (строки 1-5) и документирующий комментарий
класса (строка 14) дословно; каждая группа - `public partial class FlowTests`,
пространство имён и using прежние.

Перечень групп (исходные строки, Fact/Theory):

| группа | исходные строки | Fact | Theory |
|---|---|---|---|
| Machine (Send, Jump, пустая таблица) | 95-148, 186-196, 222-237 | 4 | 0 |
| TableClosure (полнота действий и состояний) | 150-185 | 2 | 0 |
| FlowState (равенство, фабрики, Name) | 198-221, 330-339 | 2 | 0 |
| Columns (столбцы команд; помощник AllowedColumns 17-46) | 239-288 | 1 | 0 |
| Bridges (мосты Legacy; помощники Bridges+BuildBridges 48-66) | 290-328 | 1 | 0 |
| Keys (Press по цели, не-Press) | 341-403 | 2 | 0 |
| Back (строки Back; помощник BackTargets 68-93) | 405-502 | 2 | 0 |
| Helpers (помощник Send 504-517) | 504-517 | 0 | 0 |

Таблица новых файлов:

| новый файл | строк кода | Fact | Theory |
|---|---|---|---|
| FlowTests.Machine.cs | 76 | 4 | 0 |
| FlowTests.TableClosure.cs | 42 | 2 | 0 |
| FlowTests.FlowState.cs | 38 | 2 | 0 |
| FlowTests.Columns.cs | 76 | 1 | 0 |
| FlowTests.Bridges.cs | 54 | 1 | 0 |
| FlowTests.Keys.cs | 62 | 2 | 0 |
| FlowTests.Back.cs | 112 | 2 | 0 |
| FlowTests.Helpers.cs | 21 | 0 | 0 |

Сумма Fact+Theory: до 14, после 14. LOC по `node C:/work/dancelab/.pm/locfile.cjs`:
все файлы не больше 200 (максимум Back 112).

Сверка покрытия скриптом: 0 проблем - каждая непустая строка исходника попала
ровно в один новый файл; исключения по брифу: строка 15 (объявление класса,
заменена на partial) и строки 518-519 (снятые закрывающие скобки, добавлены
эпилогом в каждый файл). Первая попытка сверки нашла 13 «непокрытых» строк
пролога (1-14, 16) - это был недочёт самой сверки (пролог первого файла не
считался покрытием), не переноса; сверка исправлена, вторая попытка чистая.

Прогон copy_check.sh (u26, T111f8u26): build exit 0, test exit 0.

Passed!  - Failed:     0, Passed:  1029, Skipped:     2, Total:  1031, Duration: 3 s - DanceLab.Core.Tests.dll (net48)
Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93, Duration: 8 s - DanceLab.Capture.Tests.dll (net48)
Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23, Duration: 922 ms - DanceLab.Voice.Tests.dll (net48)
Passed!  - Failed:     0, Passed:  1501, Skipped:     0, Total:  1501, Duration: 22 s - DanceLab.View.Tests.dll (net48)

DanceLab.Core.Tests Total ровно 1031, отказов 0 - совпадает с ожиданием брифа.

## Неверно или неточно

Перенос слово в слово. Заменены по условиям брифа только: строка 15
(`public class FlowTests` -> `public partial class FlowTests` в каждом новом
файле) и закрывающие скобки класса/неймспейса (518-519), перевставленные в конце
каждого файла. Пустые разделители между тестами внутри файлов взяты из исходника;
между помощником и тестами одной группы добавлена пустая строка (байтово нет
исходной, строка кода не считается). Других замен нет.

## Пропущено

Нет.
