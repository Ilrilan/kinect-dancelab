# T111f8u23: разборка GestureHeadTests.cs по группам сущностей

Статус: готово (25.12.2026)

## Группы исходника GestureHeadTests.cs (320 строк)
- Step контроллера без экрана и с наведением: строки 40-159, Fact 2
- PreGameChrome.HeadAnswer по экранам: строки 161-262, Fact 1
- Пропажа плоскости (PointingChanged): строки 264-307, Fact 1
- Общие константы RootWidth/RootHeight/Step: строки 32-38 (читают 3 группы) -> Helpers
- WithHeadShift: строки 309-318 (читает одна группа) -> едет с группой Step

## Перенос (скрипт .pm/split_T111f8u23.cjs)
- GestureHeadTests.Step.cs: 122 строк кода, Fact/Theory 2 (включая док-комментарий класса и WithHeadShift)
- GestureHeadTests.HeadAnswer.cs: 98 строк кода, Fact/Theory 1
- GestureHeadTests.Plane.cs: 53 строк кода, Fact/Theory 1
- GestureHeadTests.Helpers.cs: 19 строк кода, Fact/Theory 0
- Сумма атрибутов: до 4, после 4
- Сверка скрипта: каждая непустая строка исходника размещена (шапка 1-31 реплицируется в каждый файл по брифу, объявление класса стало partial, закрытия 319-320 пересобраны); исходник удалён
- Все новые файлы в норме 200 строк кода

## Прогон
- bash /c/work/dancelab/.pm/copy_check.sh u23 T111f8u23: build exit 0 (0 Warning(s), 0 errors), test exit 0
- DanceLab.View.Tests: Passed! - Failed: 0, Passed: 1423, Skipped: 0, Total: 1423
- Остальные: Core.Tests 1029 (0 отказов), Capture.Tests 93 (0), Voice.Tests 23 (0)
- LOC после вставки скобки тела класса: Step 123, HeadAnswer 99, Plane 54, Helpers 20

## Отчёт
- Сделано: GestureHeadTests.cs (320 строк, 4 Fact) разобран на 4 файла частичного класса:
  GestureHeadTests.Step.cs 123 строк кода / 2 атрибута, GestureHeadTests.HeadAnswer.cs 99 / 1,
  GestureHeadTests.Plane.cs 54 / 1, GestureHeadTests.Helpers.cs 20 / 0 (константы RootWidth,
  RootHeight, Step общие для трёх групп). WithHeadShift уехал с группой Step (читает только она).
  Док-комментарий класса слово в слово в Step.cs. Сумма атрибутов до 4, после 4. Исходник удалён.
- Неверно или неточно: нет; перенос скриптами .pm/split_T111f8u23.cjs и
  .pm/fix_T111f8u23_class_brace.cjs, сверка покрытия строк пройдена (первый прогон нашёл
  пропущенную открывающую скобку класса, исправлено отдельным скриптом).
- Пропущено: нет.

