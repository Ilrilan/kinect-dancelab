# T111f8sb5: разбиение src/DanceLab.Core/Canonical/Canonicalizer.cs

Дата: 24.12.2026. Статус: в работе.

## План

1. Прочитать исходный файл целиком.
2. Составить перечень сущностей таблицей.
3. Вынести сущности в новые файлы (код слово в слово, internal/public по правилу брифа).
4. Новые тесты в tests/DanceLab.Core.Tests/.
5. Проверка: bash /c/work/dancelab/.pm/copy_check.sh s13-canonicalizer <метка>.
6. Таблица размеров до/после.

## Перечень сущностей

Исходный файл: один публичный статический класс Canonicalizer (223 строки кода без комментариев):
оркестрация ToCanonical плюс приватные помощники. Публичные имена и сигнатуры не меняются.

| Сущность | Обязанность | Члены (строки исходника) | Строк кода | Зависит от | Новый файл / тип |
|---|---|---|---|---|---|
| Поиск и нормализация суставов | индексы костей, таблица имён (Kinect, Nuitrack, канонические), поиск «любого из имён», достоверность, точка | константы 26-37, Names 39-54, FindAny 239-251, Usable 253-254, P 256 | ~40 | ReconstructedPose, ReconstructedJoint, JointOrigin | Canonical/CanonicalJoints.cs, internal static class CanonicalJoints (+ новый ResolveLimbs) |
| Каноническая система торса | корень, оси вверх/бок/вперёд (S7), ортогонализация, проекция направления кости | блоки корня/вверх/бок/вперёд 74-139, Orthogonalized 258-263, EmitBone 265-284 | ~75 | CanonicalJoints, Vec3 | Canonical/TorsoAxes.cs, internal struct TorsoAxes (Build, EmitBone, Orthogonalized). Имя TorsoFrame занято существующим публичным структуром в том же namespace |
| Производные величины | heading с разворотом по времени (S39), оси взгляда, lean/roll/basis (S39), скрутка, наклон головы, перемещение корня (S9, S15) | 152-166, 168-170, 172-189, 191-197, 199-207, 209-215 | ~50 | TorsoAxes, CanonicalJoints, HeadingUnwrapper, Vec3 | Canonical/TorsoMeasures.cs, internal static class TorsoMeasures (HeadingFrame, Compute, RootDeltas) |
| Остаётся в исходнике | публичная оркестрация ToCanonical, разрешение длины ноги | ToCanonical 56-218 (сокращённый), LegLength 220-237 | ~65 | три сущности выше, CanonicalFrame, LimbLengths | остаётся Canonical/Canonicalizer.cs, public static class без изменений поверхности |

Примечание: имя TorsoFrame для сущности «система торса» нельзя — в том же namespace уже есть
публичный struct TorsoFrame (Canonical/TorsoFrame.cs, оси из CanonicalFrame). Выбрано TorsoAxes.

## Ход работы

- 24.12.2026: исходник прочитан, сущности выделены, 3 новых файла исходников написаны
  (код перенесён слово в слово, менялись только обращения к бывшим приватным членам,
  using и шапки файлов). Публичная поверхность Canonicalizer.ToCanonical не менялась,
  другие существующие файлы не тронуты. Счётчик: Canonicalizer 223 → 53 строк кода,
  новые файлы 57/94/73. Проверка copy_check запущена.

## Таблица размеров (строк кода без комментариев, счётчик .pm/locfile.cjs)

| Файл | До | После |
|---|---|---|
| src/DanceLab.Core/Canonical/Canonicalizer.cs | 223 | 53 |
| src/DanceLab.Core/Canonical/CanonicalJoints.cs | - | 57 |
| src/DanceLab.Core/Canonical/TorsoAxes.cs | - | 94 |
| src/DanceLab.Core/Canonical/TorsoMeasures.cs | - | 73 |
| tests/DanceLab.Core.Tests/CanonicalJointsTests.cs | - | 73 |
| tests/DanceLab.Core.Tests/TorsoAxesTests.cs | - | 124 |
| tests/DanceLab.Core.Tests/TorsoMeasuresTests.cs | - | 135 |

## Новые тесты

- CanonicalJointsTests.cs: 5 фактов (маппинг по индексам, фолбэк имён Nuitrack/канонических,
  первый из имён или null, достоверность, извлечение точки).
- TorsoAxesTests.cs: 7 фактов (единичные оси на прямой фигуре, дефолты без суставов,
  фолбэк вверх на Neck, фолбэк бок на линию плеч, проекция кости, пропуск невалидных
  суставов и разваленного фрейма, ортогонализация).
- TorsoMeasuresTests.cs: 6 фактов (heading без unwrapper, сырой азимут при повороте,
  разваленный кадр не подкармливает unwrapper, нули и единичная basis на прямой фигуре,
  lean при наклоне вперёд и нулевые roll/turn/headTilt, доли корня и вычитание пола).
- Число фактов [Fact] в tests/DanceLab.Core.Tests: до 633, после 651 (+18, ровно новые факты).

## Проверка

- Прогон 1 (copy_check): build exit 1, 2 ошибки компиляции в TorsoMeasuresTests.cs
  (строки 93-94): `HeadingUnwrapper.Current` имеет тип `double?`, у xunit нет перегрузки
  Equal(double?, double, int) с точностью. Тест исправлен: unwrapper предварительно
  подкормлен Update(1.0, 1.0), сравнение Current до/после через Equal(double?, double?),
  значение h против `before ?? 0.0` с точностью. Код исходников правок не требовал
  (0 Warning(s) в самой сборке src не было; ошибки только в новом тесте).
- Прогон 2 (copy_check s13-canonicalizer T111f8sb5): build exit 0, test exit 0, все
  проекты зелёные. Строки Passed!:
  - `Passed!  - Failed:     0, Passed:   679, Skipped:     2, Total:   681 - DanceLab.Core.Tests.dll (net48)`
  - `Passed!  - Failed:     0, Passed:    57, Skipped:     0, Total:    57 - DanceLab.Capture.Tests.dll (net48)`
  - `Passed!  - Failed:     0, Passed:     9, Skipped:     1, Total:    10 - DanceLab.Voice.Tests.dll (net48)`
  - `Passed!  - Failed:     0, Passed:   901, Skipped:     0, Total:   901 - DanceLab.View.Tests.dll (net48)`
- DanceLab.Core.Tests: до 663, после 681 (+18, ровно новые факты; 2 пропущенных были и раньше).

## Сделано

- Сущности и файлы: CanonicalJoints (internal static class, Canonical/CanonicalJoints.cs,
  имена/поиск/достоверность суставов), TorsoAxes (internal struct, Canonical/TorsoAxes.cs,
  корень и оси торса S7, проекция костей, ортогонализация; имя TorsoFrame занято), TorsoMeasures
  (internal static class, Canonical/TorsoMeasures.cs, heading S39, lean/roll/basis, скрутка,
  наклон головы, доли корня S9/S15). В исходнике остались публичный ToCanonical и LegLength;
  публичные имена и сигнатуры не менялись, другие существующие файлы не тронуты.
- Таблица размеров: см. выше, все затронутые файлы 53-135 строк кода, лимит 200 соблюдён.
- Новые тесты: CanonicalJointsTests 5 фактов, TorsoAxesTests 7, TorsoMeasuresTests 6 (+18).
- Числа тестов DanceLab.Core.Tests: 663 до, 681 после; строки Passed! выше.

## Неверно или неточно

- Первая сборка упала на новом тесте (2 ошибки CS1503: Current у HeadingUnwrapper имеет тип
  double?, у xunit нет Equal с точностью для nullable); тест исправлен, исходники не менялись.
  Имя сущности «система торса» пришлось выбрать TorsoAxes вместо напрашивавшегося TorsoFrame
  (коллизия с существующим публичным struct в том же namespace).

## Пропущено

- нет
