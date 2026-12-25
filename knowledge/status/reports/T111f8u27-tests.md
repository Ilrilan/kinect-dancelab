# T111f8u27: разборка PlayTableTests.cs и PlayTableContract.cs по группам

Дата: 25.12.2026
Статус: в работе

## Группы

PlayTableTests.cs (исходник 462 строки, 16 Fact):

| Группа | Сценарий | Строки исходника | Fact/Theory |
| --- | --- | --- | --- |
| TableStructure | таблица переходов: сверка строк с контрактом, ключи-состояния, исходы, отсутствие моста, порядок вариантов в клетках | 25-112, 239-257; помощники RowLine, Outcome, TargetView: 424-460 | 5 |
| RestartStart | клетки рестарта, старта и тика отсчёта, семейство 13 шагов (B2) | 114-178; помощник FamilySteps: 417-422 | 3 |
| Guards | имена условий: семейство рестарта/старта и полный набор GuardNames | 228-237, 376-386 | 2 |
| PauseResume | пауза, продолжение с паузы, тик Prepare, плей/пауза под итогами (B1) | 259-374 | 4 |
| PreviewAngles | строки показа (B4) и клетки выбора ракурса (B5) | 180-226, 388-415 | 2 |

PlayTableContract.cs (исходник 275 строк, 0 Fact/Theory): данные таблицы контракта.

| Группа | Сценарий | Строки исходника | Fact/Theory |
| --- | --- | --- | --- |
| CorePlay | шаги ядра WaitStartPose, Countdown, Prepare, Playing | 22-29 (TargetViews), 31, 34-73 | 0 |
| PauseScreens | экраны паузы Paused(.Stop), PauseMenu(.Stop) | 74-157 | 0 |
| AngleScreens | экраны ракурсов PauseCamera(.Stop), PauseViews(.Stop) | 158-253 | 0 |
| FinalPreview | итоги и показ: Final, Preview | 254-272 | 0 |

Сумма Fact/Theory до задачи: PlayTableTests.cs 16, PlayTableContract.cs 0, итого 16.

## Перенос

Выполнен скриптом `C:/work/dancelab-wt/u27/.pm/split_t111f8u27.cjs` (Node, сборка новых файлов из диапазонов строк исходников, ручного набора текстов тестов нет). Исходные файлы разнесены полностью и удалены.

PlayTableTests.cs (было 16 Fact):

| Новый файл | Строк кода | Fact/Theory |
| --- | --- | --- |
| PlayTableTests.TableStructure.cs | 122 | 5 |
| PlayTableTests.RestartStart.cs | 70 | 3 |
| PlayTableTests.Guards.cs | 26 | 2 |
| PlayTableTests.PauseResume.cs | 106 | 4 |
| PlayTableTests.PreviewAngles.cs | 73 | 2 |
| Итого | | 16 |

PlayTableContract.cs (было 0):

| Новый файл | Строк кода | Fact/Theory |
| --- | --- | --- |
| PlayTableContract.CorePlay.cs | 60 | 0 |
| PlayTableContract.PauseScreens.cs | 93 | 0 |
| PlayTableContract.AngleScreens.cs | 105 | 0 |
| PlayTableContract.FinalPreview.cs | 28 | 0 |
| Итого | | 0 |

Сумма Fact/Theory до: 16 (PlayTableTests.cs 16, PlayTableContract.cs 0); после: 16 (5+3+2+4+2 и 0). Совпадает.

Сверка покрытия скриптом: все непустые строки-тел попали ровно в один новый файл (PlayTableTests.cs: 419 строк, PlayTableContract.cs: 248 строк). Допустимые исключения: PlayTableTests.cs:23 (объявление класса, заменено на public partial) и PlayTableContract.cs:20 (объявление класса, заменено на internal static partial), PlayTableContract.cs:32-33 (объявление массива Expected, заменено при разделе) и PlayTableContract.cs:273 (снятая закрывающая строка массива). Префамбулы (usings, namespace, скобки) повторяются в каждом partial-файле по замыслу.

Заголовочные комментарии исходников и документирующие комментарии классов сохранены слово в слово в первых файлах групп (PlayTableTests.TableStructure.cs, PlayTableContract.CorePlay.cs).

## Проверка

`bash /c/work/dancelab/.pm/copy_check.sh u27 T111f8u27`:

- Сборка: exit 0, 0 Warning(s), 0 Error(s).
- Тесты: `Passed!  - Failed:     0, Passed:  1029, Skipped:     2, Total:  1031, Duration: 3 s - DanceLab.Core.Tests.dll (net48)` (Total ровно 1031, отказов 0).
- Остальные проекты зелёные: DanceLab.Capture.Tests 93/93, DanceLab.Voice.Tests 22 passed + 1 skipped из 23, DanceLab.View.Tests 1501/1501; test exit 0.

## Неверно или неточно

- PlayTableContract.CorePlay.cs:32-34: `Expected` в исходнике было readonly-полем с одним массивом (239 строк); один массив нельзя разнести по файлам, поэтому строки разбиты по сценариям на 4 приватных массива (CorePlay, PauseScreens, AngleScreens, FinalPreview) с сохранением порядка, а `Expected` стал выраженным свойством `=> CorePlay.Concat(...).ToArray()` вместо поля. Причина свойства: порядок статических инициализаторов полей между частями partial-класса не гарантирован, поле-инициализатор могло бы прочитать ещё не инициализированные части. Все 239 строк данных слово в слово, потребители (сортировка и перебор) поведение не меняют.
- PlayTableContract.CorePlay.cs:15: добавлен `using System.Linq;` (нужен для Concat/ToArray; в исходном файле директивы не было).
- PlayTableTests.TableStructure.cs:23 и первые строки остальных новых файлов: объявления классов получили `partial`; для PlayTableContract сохранён исходный модификатор `internal static` (шаблон брифа `public partial` применил бы к нему смену видимости).
- PlayTableContract.CorePlay.cs и три других файла контракта: новые док-комментарии на 4 приватных массивах-частях (метки сценариев); новые тесты не добавлялись.

## Пропущено

Нет.
