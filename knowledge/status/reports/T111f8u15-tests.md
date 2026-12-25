# T111f8u15: разборка длинных файлов тестов по границам сущностей

Дата: 25.12.2026. Копия: C:/work/dancelab-wt/u15, ветка u15.
Исходник: tests/DanceLab.Voice.Tests/VoiceTests.cs, 414 строк, 10 тестов.

## Группы исходного VoiceTests.cs (диапазон строк, атрибуты)
- Dictionary (словарь фраз: поле DictionaryCases + тесты EachPhraseMapsToItsAction, CountIs57): строки 13-107, Fact 2, Theory 0
- Parsing (сценарии разбора: да/нет, листание страниц, число ракурсов): строки 109-221, Fact 3, Theory 0
- Variants (варианты произношения, регистр и пробелы, нераспознанный текст): строки 223-317, Fact 3, Theory 0
- Recognition (модель и фикстуры: ModelPresent_ReportsModelDirectory, Fixtures_RecognizedAsTheirPhrases + помощники ReadPcm, FixtureEntry, FindRepoRoot): строки 319-412, Fact 1 + SkippableFact 1, Theory 0
Итого исходник: Fact 9, Theory 0, SkippableFact 1.
Каждый помощник читается тестами только своей группы, общий Helpers.cs не нужен; помощники уехали со своей группой внутри partial-класса.

## Перенос
Скрипт: .pm/split_voice_tests.cjs (Node, диапазоны строк). Тела групп перенесены слово в слово; using и namespace в каждом файле прежние; класс объявлен public partial class VoiceTests в каждом файле, полные имена тестов не изменились; документирующий комментарий к DictionaryCases остался слово в слово в первом файле групп (класса целиком комментария в исходнике не было). Строка 11 (public class VoiceTests) заменена на partial-объявление; строки-скобки 10, 413, 414 пересозданы в каждом файле; строк-разделителей в исходнике нет. Исходный VoiceTests.cs удалён, всё содержимое переехало.
Сверка покрытия скриптом: каждая непустая строка тела (13-412) попала ровно в одну группу; не покрыты только пустые строки 108, 222, 318. Первый прогон скрипта остановился на ошибке собственного окна сверки до записи файлов, файлы тогда не создались; случайно удалённый исходник восстановлен из индекса git (git checkout -- файл, без коммитов и смены ветки).

## Итог: новый файл, строк кода, атрибуты
- VoiceTests.Dictionary.cs | 94 | Fact 2, Theory 0
- VoiceTests.Parsing.cs | 104 | Fact 3, Theory 0
- VoiceTests.Variants.cs | 95 | Fact 3, Theory 0
- VoiceTests.Recognition.cs | 96 | Fact 1 + SkippableFact 1, Theory 0
Сумма атрибутов до: Fact 9, Theory 0, SkippableFact 1. Сумма после: Fact 9, Theory 0, SkippableFact 1. Совпадает.
Все новые файлы не больше 200 строк кода (locfile).

## Прогон copy_check
EXIT=0, ошибок и предупреждений сборки в журнале нет. Строки Passed!:
- Passed!  - Failed: 0, Passed: 22, Skipped: 1, Total: 23 - DanceLab.Voice.Tests.dll (норма по брифу: Total 23, отказов 0)
- Passed!  - Failed: 0, Passed: 1002, Skipped: 2, Total: 1004 - DanceLab.Core.Tests.dll
- Passed!  - Failed: 0, Passed: 93, Skipped: 0, Total: 93 - DanceLab.Capture.Tests.dll
- Passed!  - Failed: 0, Passed: 1399, Skipped: 0, Total: 1399 - DanceLab.View.Tests.dll
