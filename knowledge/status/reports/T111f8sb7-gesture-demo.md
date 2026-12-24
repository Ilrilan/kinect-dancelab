# T111f8sb7: дробление src/DanceLab.Core/Gestures/GestureDemo.cs

Дата: 24.12.2026. Копия: C:/work/dancelab-wt/s15-gesturedemo (ветка s15-gesturedemo).

## План

- Прочитать исходный файл, составить перечень сущностей.
- Вынести сущности в новые файлы той же папки.
- Новые тесты в tests/DanceLab.Core.Tests/.
- Проверка: bash /c/work/dancelab/.pm/copy_check.sh s15-gesturedemo <метка>.

## Перечень сущностей (исходник 307 строк, 211 LOC; диапазоны строк исходника)

| Тип / файл | Обязанность | Члены (строки исходника) | LOC | Зависимости |
|---|---|---|---|---|
| DemoStance, internal, Gestures/DemoStance.cs | Стойка демо-человека: суставы, кости, сдвиг | consts UpperArmM 19, ForearmM 21, ArmM 23, ShoulderXM 25, ShoulderYm 27, HeadYm 29, StanceRad 35; Stance 54-57, StanceJoints 249-268, AddArm 271-287, ReplaceHead 289-299, J 301-304 | ~70 | GestureDemo.DepthM (алиас), Reconstruction, Scene (Vec3) |
| DemoPointing, internal, Gestures/DemoPointing.cs | Показ рукой: точка глаз, луч указания, боковая рука | RightArmJoints 37-40, HandTipReachM 109, Point 111-114, Eye 63-70, PointAt 79-106, PointAlongRay 126-141, WithSideArm 183-216 | ~105 | DemoStance, GestureDemo.DepthM, GestureDemo.Scene, PointingRay, Reconstruction, Scene |
| DemoHeadMotions, internal, Gestures/DemoHeadMotions.cs | Кивки и покачивания демо | Nod 144-149, Shake 152-157, NodByPitch 162-165, ShakeByYaw 170-173 | ~28 | DemoStance, Reconstruction, Scene |
| Остаётся в GestureDemo (public, поверхность прежняя) | Фасад: публичные константы, сцена, нога | DepthM 17, SceneDiagonalIn 32, Scene 51 + DemoScene 117-123, RightLegJoints 42, LeftLegJoints 44, WithFootOut 224-246 (тело целиком), делегирующие публичные методы | ~65 | Reconstruction, Scene, System, Collections |

Решение по WithFootOut: одна изолированная публичная правка позы (22 LOC), отдельный
тип из одного метода не заводится, тело остаётся в фасаде слово в слово.
DepthM в фасаде (публичная константа, значение и сигнатура прежние), DemoStance держит
internal алиас, чтобы тела переносились без правок.

## Выполнено

- Написаны Gestures/DemoStance.cs, Gestures/DemoPointing.cs, Gestures/DemoHeadMotions.cs
  (internal, код перенесён слово в слово; менялись только обращения к членам через
  DemoStance.* / GestureDemo.DepthM / GestureDemo.Scene и шапки файлов).
- GestureDemo.cs переписан как фасад: публичные имена, сигнатуры, доступность и доки
  прежние; тела публичных методов делегируют, WithFootOut остался целиком.
- Новые тесты: DemoStanceTests.cs (6 фактов), DemoPointingTests.cs (8 фактов),
  DemoHeadMotionsTests.cs (6 фактов). Итого 20 новых фактов. Прежние тесты не менялись.
- База DanceLab.Core.Tests до задачи: 633 [Fact] + 28 кейсов [InlineData] = 661 тестов.
  Ожидание после: 681.

## Размеры (LOC счётчиком проекта, до и после)

| Файл | До | После |
|---|---|---|
| Gestures/GestureDemo.cs | 211 | 75 |
| Gestures/DemoStance.cs | - | 73 |
| Gestures/DemoPointing.cs | - | 96 |
| Gestures/DemoHeadMotions.cs | - | 28 |
| tests/DemoStanceTests.cs | - | 81 |
| tests/DemoPointingTests.cs | - | 113 |
| tests/DemoHeadMotionsTests.cs | - | 62 |

Все файлы не больше 200 LOC. Методы длиннее 80 строк нет (самый длинный - PointAt, 27 LOC).

## Проверка

- bash /c/work/dancelab/.pm/copy_check.sh s15-gesturedemo t111f8sb7: build exit 0, ошибок в
  сборке 0 (предупреждения-как-ошибки пройдены).
- Строки Passed!: DanceLab.Core.Tests Passed: 681 (Failed 0, Skipped 2), DanceLab.Capture.Tests
  Passed: 57, DanceLab.Voice.Tests Passed: 9 (Skipped 1), DanceLab.View.Tests Passed: 901.
  test exit 0.
- Число тестов DanceLab.Core.Tests: 661 до, 681 после — рост ровно на 20 новых фактов.

## Статус

Задача завершена полностью, отчёт закрыт 24.12.2026.
