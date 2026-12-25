# T111f8u9: разборка длинных файлов тестов по границам сущностей

Дата: 25.12.2026. Копия: C:/work/dancelab-wt/u9 (ветка u9, от main).
Скрипт разбора: C:/work/dancelab-wt/u9/.pm/split_T111f8u9.cjs (Node .cjs, сборка новых
файлов из диапазонов строк, сверка покрытия, подсчёт атрибутов, удаление исходника при успехе).

## Сделано

Сверка скрипта по всем трём исходникам: OK. Каждая непустая строка исходника попала ровно
в один новый файл; вне покрытие остались только строка объявления класса (заменена на
public partial class) и дублируемые обёртки (using, объявление namespace, скобки), которые
по заданию есть в каждом новом файле. Сиротских строк нет. Исходники удалены.

GestureTargetsTests.cs (было 278 строк кода, 22 Fact):
- GestureTargetsTests.Helpers.cs, 22 строк кода, 0 атрибутов (константы окна 14-20, AssertZone 22-28)
- GestureTargetsTests.Build.cs, 57, 5 (контракт и построение зон, 30-91)
- GestureTargetsTests.Pick.cs, 52, 3 (выбор курсором, 93-148)
- GestureTargetsTests.Fits.cs, 81, 5 (размещение в окне, 150-237)
- GestureTargetsTests.Push.cs, 54, 3 (расталкивание зон, 239-295)
- GestureTargetsTests.BuildStrip.cs, 67, 6 (зоны кнопок полосы, 297-377)

GestureSideArmTests.cs (было 274 строк кода, 10 Fact):
- GestureSideArmTests.Helpers.cs, 61, 0 (константы 22-38, SideArmPose 248-252,
  WithLeftArmJoints 289-320, Point 362-365, J 367-370)
- GestureSideArmTests.Confirm.cs, 95, 4 (подтверждение через окно, 40-117, 229-246,
  DriveToConfirm 254-265)
- GestureSideArmTests.Thresholds.cs, 67, 3 (пороги угла и длины, 119-151, 195-211,
  BentLeftArm 267-277, Dir 355-360)
- GestureSideArmTests.Direction.cs, 90, 3 (направление к экрану, 153-193, 213-227,
  LeftWristAt 279-287, BothArmsDirected 322-353)

ProfileStoreTests.cs (было 274 строк кода, 12 Fact):
- ProfileStoreTests.Helpers.cs, 33, 0 (_dir, конструктор, Dispose 11-30; Utc 312-315)
- ProfileStoreTests.SaveLoad.cs, 84, 2 (круг Save -> Load, 32-81, 225-241, M 306-310,
  AssertDate/Seconds 317-327)
- ProfileStoreTests.LoadInvalid.cs, 148, 6 (повреждённые и неполные файлы, 83-223,
  ProfileJson 285-304)
- ProfileStoreTests.State.cs, 44, 4 (ProfileStoreState и DefaultPath, 243-283)

Сумма Fact+Theory до: 22 + 10 + 12 = 44. Сумма после: 22 + 10 + 12 = 44 (Theory 0 и там и там).
Максимальный новый файл: 148 строк кода (LoadInvalid), норма 150-200 соблюдена.
Помощники двух и более групп вынесены во внутренние статические классы верхнего уровня
(GestureTargetsHelpers, GestureSideArmHelpers, ProfileStoreHelpers), групповые файлы видят их
через using static, конвенция существующих разбиений проекта. Помощники одной группы переехали
вместе с ней. Документирующие комментарии классов сохранены слово в слово в первых групповых
файлах (Build.cs, Confirm.cs, SaveLoad.cs).

Прогон copy_check (build exit 0, test exit 0, 0 Warning(s), 0 Error(s)):
- Passed!  - Failed:     0, Passed:  1002, Skipped:     2, Total:  1004, Duration: 3 s - DanceLab.Core.Tests.dll (net48)
- Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93, Duration: 8 s - DanceLab.Capture.Tests.dll (net48)
- Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23, Duration: 302 ms - DanceLab.Voice.Tests.dll (net48)
- Passed!  - Failed:     0, Passed:  1399, Skipped:     0, Total:  1399, Duration: 18 s - DanceLab.View.Tests.dll (net48)
DanceLab.Core.Tests Total ровно 1004, отказов 0. Пропуск 2 тестов в копии без данных владельца,
по брифу не сверяется.

## Неверно или неточно

- Первый прогон упал: скрипт перенёс помощников в верхнеуровневые классы с исходными
  модификаторами private, error CS0122. Исправлено правкой трёх Helpers-файлов: члены
  GestureTargetsHelpers и GestureSideArmHelpers private -> internal, ProfileStoreHelpers.Utc
  private -> internal (это и требует бриф: «внутренние классы и методы»). Поле _dir осталось
  private в partial-части. Тексты тестов не менялись; единственные отличия от исходных строк:
  модификаторы помощников и добавленная строка using static в групповых файлах.
- Contract_NumbersMatchSpec размещён в группе Build (Build.cs), а не отдельным файлом:
  группа «контракт чисел» из одного теста объединена со сценарием построения зон.
- В первом прогоне журнал показывал «1 warning» только как строку сводки MSBuild
  «0 Warning(s)»: фактических предупреждений нет.

## Пропущено

нет
