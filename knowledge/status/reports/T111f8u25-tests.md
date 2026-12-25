# T111f8u25 — разборка DuoLoginAnswersTests.cs по группам сущностей

Статус: в работе
Исполнитель: implementer
Дата: 2026-12-25

## План
1. Прочитать бриф и целевой файл тестов.
2. Определить группы сущностей и границы разбиения.
3. Разнести тесты по новым файлам (чистый перенос, без изменения тестов).
4. Прогнать dotnet test tests/DanceLab.Core.Tests.
5. Отчёт.

## Прогресс
- Прочитан бриф.

## Группы исходника DuoLoginAnswersTests.cs (263 строки, 28 Fact, 0 Theory)
- помощники (Counting/Ready/Suggest/NoMatch/Decide/PlaceOf): строки 17-32, читаются всеми группами -> DuoLoginAnswersTests.Helpers.cs
- Ответ места «да»: строки 34-81, 6 Fact -> DuoLoginAnswersTests.PlaceYes.cs (сюда же док-комментарий класса, строки 8-14)
- Ответ места «нет»: строки 83-122, 5 Fact -> DuoLoginAnswersTests.PlaceNo.cs
- Правое место: строки 124-140, 2 Fact -> DuoLoginAnswersTests.PlaceRight.cs
- Приоритет вопроса «войти одному?»: строки 142-150, 1 Fact -> DuoLoginAnswersTests.SoloQuestionPriority.cs
- Голос «да» без места: строки 152-213, 8 Fact -> DuoLoginAnswersTests.VoiceYes.cs
- Голос «нет» без места: строки 215-261, 6 Fact -> DuoLoginAnswersTests.VoiceNo.cs

## Прогресс
- Скрипт переноса: .pm/split_T111f8u25.cjs, сверка покрытия: ok (каждая непустая строка исходника ровно в одном новом файле; исключения: строка 15 - объявление класса стало public partial, скобки 16/262/263 структурные, заголовок using/namespace 1-7 повторён в каждом файле дословно).
- Итог по атрибутам: было 28 Fact / 0 Theory, стало 28 Fact / 0 Theory.
- Исходный файл удалён.

## Итог (25.12.2026)
- Сделано: DuoLoginAnswersTests.cs (263 строки) разобран на 7 файлов частичного класса; тесты перенесены слово в слово, полные имена тестов не изменились; исходный файл удалён.
- copy_check.sh u25 T111f8u25: build exit 0, test exit 0; DanceLab.Core.Tests: Passed!  - Failed:     0, Passed:  1027, Skipped:     2, Total:  1029; Capture 93/0, Voice 22/1/23, View 1423/0 - все зелёные.
- Задача завершена.

### Таблица по файлам (строк кода по locfile.cjs; Fact/Theory)
| файл | строк кода | Fact | Theory |
|---|---|---|---|
| DuoLoginAnswersTests.Helpers.cs | 21 | 0 | 0 |
| DuoLoginAnswersTests.PlaceYes.cs | 51 | 6 | 0 |
| DuoLoginAnswersTests.PlaceNo.cs | 44 | 5 | 0 |
| DuoLoginAnswersTests.PlaceRight.cs | 24 | 2 | 0 |
| DuoLoginAnswersTests.SoloQuestionPriority.cs | 17 | 1 | 0 |
| DuoLoginAnswersTests.VoiceYes.cs | 62 | 8 | 0 |
| DuoLoginAnswersTests.VoiceNo.cs | 50 | 6 | 0 |
| Сумма | 269 | 28 | 0 |

Было: 28 Fact / 0 Theory. Стало: 28 Fact / 0 Theory. Изменение текста: только строка объявления класса (public class -> public partial class) во всех файлах, требование брифа.
