# T111f8u2: разборка длинных файлов тестов по границам сущностей

Дата: 25.12.2026
Исполнитель: implementer (GLM-5.3-Flash)

Задача: чистый перенос тестов из 4 длинных файлов tests/DanceLab.Core.Tests в новые файлы по группам (сущность/сценарий), без изменения текста и числа тестов.

## Группы (заполняется по ходу чтения)

Разбиение выполнено (атрибуты Fact/SkippableFact сохранены, всего 53):

- GestureCalmTests.cs (12 Fact) -> GestureCalmTests.Helpers.cs (134), Calm.Tracking (159, 4 Fact), Calm.Still (152, 3 Fact), Pull (172, 5 Fact).
- PointingRayTests.cs (5 Fact + 1 SkippableFact) -> Helpers (22), Eye (40, 3), Tip (56, 1), PointAt (59, 1), OwnerRecording (150, 1 SkippableFact), JsonNode (67) + JsonNode.Parsing (145), два partial: парсер сам больше 200 строк.
- GestureTests.cs (21 Fact) -> Helpers (25), PointAt (124, 3), Pointing (78, 5), Screen (64, 3), Gestures (138, 5), Leader (97, 5).
- GestureHeadAngleTests.cs (14 Fact) -> Helpers (9), ByAngles (99, 3), Base (119, 4), Base.Absence (100, 3), Pose (123, 4).
- Исходные 4 файла удалены (пустые). Проверка locfile: максимум 172 строки кода на файл.

## Прогон

copy_check: финальный прогон зелёный (build exit 0, test exit 0), сборка 0 Warning(s) / 0 Error(s).

Строки Passed!:
- Passed!  - Failed: 0, Passed: 994, Skipped: 2, Total: 996 - DanceLab.Core.Tests.dll (net48)
- Passed!  - Failed: 0, Passed: 93, Skipped: 0, Total: 93 - DanceLab.Capture.Tests.dll (net48)
- Passed!  - Failed: 0, Passed: 22, Skipped: 1, Total: 23 - DanceLab.Voice.Tests.dll (net48)
- Passed!  - Failed: 0, Passed: 1365, Skipped: 0, Total: 1365 - DanceLab.View.Tests.dll (net48)

Оба пропуска в Core.Tests были и до задачи (SkippableFact по отсутствующим файлам фикстур в worktree).

Два промежуточных прогона упали: 1) не хватало using System.Collections.Generic в PointingRayTests.JsonNode.cs (исправлено); 2) SceneHeightTests.cs:179 ссылался на удалённый класс PointingRayTests (квалификатор снят, JsonNode теперь тип верхнего уровня): правка вне списка файлов задачи, вынужденная, отмечена в отчёте.

## Статус: задача выполнена, отчёт отправлен ПМ.

Поправка ведущего после первого контура: в файле GestureHeadAngleTests.ByAngles.cs возвращена строка проверки `Assert.Equal(0, shakes);` второго цикла факта `Nod_ByAngles_FiresOnceThenAgainAfterRecovery` (была потеряна при переносе).

Сверка с исходником по диапазону пустая; прогон 14 из 14.
