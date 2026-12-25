# T111f8u19: разборка View/SceneParamsHeightScreenTests.cs по границам сущностей

Дата: 25.12.2026

## Группы исходного файла

`tests/DanceLab.View.Tests/SceneParamsHeightScreenTests.cs`, 348 строк, 4 Fact:

- Helpers (помощники): строки 24-112 (константы, MeasuredScene, Screen, Capture,
  Build, Arrange) и 155-188 (ChildrenOf, Descendants, HeightRow); Fact/Theory 0.
- HeightRow (сценарий «строка высоты сенсора»): строки 190-222, Fact 2.
- HeightSteps (сценарий «ступени высоты»): строки 224-346 + помощники группы
  ClickBandButton и FindBandButton (113-154); Fact 2.

## Перенос

- `SceneParamsHeightScreenTests.HeightRow.cs`: группа HeightRow, doc-комментарий
  класса слово в слово (строки 14-21 исходника), partial class.
- `SceneParamsHeightScreenTests.HeightSteps.cs`: группа HeightSteps + помощники
  этой группы, partial class.
- `SceneParamsHeightScreenTests.Helpers.cs`: общие помощники, читаемые тестами
  двух групп (MeasuredScene, Screen, Capture, Build, Arrange, Descendants,
  HeightRow, константы), partial class.
- Исходный файл после переноса пуст, удалён.
- Пространство имён и директивы using прежние (копия строк 1-10 исходника).

## Сверка скрипта

`.pm/split_T111f8u19.cjs`: каждая непустая строка исходника попала ровно в один
новый файл; вне диапазонов только строки 22 (объявление класса, заменено на
partial), 23 и 347-348 (скобки обёртки класса/пространства). Сверка пройдена.
Атрибуты Fact+Theory: до 4, после 4 (HeightRow 2 + HeightSteps 2).
Строк кода (locfile): HeightRow 42, HeightSteps 141, Helpers 113, все не больше 200.

## Проверка

`bash /c/work/dancelab/.pm/copy_check.sh u19 T111f8u19`: сборка без ошибок и
предупреждений (build exit 0, 0 Warning(s)); DanceLab.View.Tests: Passed!
Failed: 0, Passed: 1407, Skipped: 0, Total: 1407. Остальные проекты зелёные:
Core.Tests 1017 (2 skipped), Capture.Tests 93, Voice.Tests 23 (1 skipped).

Отличия от слово-в-слово (не текст тестов): строка 22 исходника
`public class SceneParamsHeightScreenTests` заменена на
`public partial class SceneParamsHeightScreenTests` во всех трёх новых файлах;
обёртка (usings 1-10, namespace 12-13, скобки 23/347-348) продублирована в
каждый новый файл по условиям задачи; добавлены заголовочные комментарии групп
и однострочный /// на классе в Helpers. Тела групп перенесены слово в слово.
