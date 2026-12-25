# T111f8u20: разборка View/TutorialFeatureTests.cs по границам сущностей

Дата: 25.12.2026
Копия репозитория: C:/work/dancelab-wt/u20 (ветка u20)

## Ход работы

- Старт: задача принята, отчёт создан.

## Группы (исходник tests/DanceLab.View.Tests/TutorialFeatureTests.cs, 708 физических строк)

- Lifecycle (жизненный цикл обучения: открытие, шаги, завершение, TutorialDue, TutorialDt), строки 206-381, Fact 11, Theory 0
- Plan (план шагов по включателям, S157), строки 383-468, Fact 3, Theory 0
- StepMask (маски шагов и подсказки, T157, T157b), строки 470-551 и помощник AssertMask 653-661, Fact 3, Theory 0
- Practice (нажатия учебной кнопки), строки 553-651 и помощники 166-173, 177-178, 663-706, Fact 3, Theory 0
- Helpers (общие для 2+ групп): заглушки 27-160 (5 классов, верхний уровень как в исходнике), HoldSec 174-176, MakeFeature и Tuning и HostWithOpenProfile 180-204, Fact 0, Theory 0

Сумма Fact+Theory: до 20 (Fact 20, Theory 0), после 20 (Lifecycle 11, Plan 3, StepMask 3, Practice 3, Helpers 0).

## Результат переноса

- Новые файлы в tests/DanceLab.View.Tests/ (строк кода по locfile.cjs): TutorialFeatureTests.Lifecycle.cs 154, .Plan.cs 89, .StepMask.cs 83, .Practice.cs 138, .Helpers.cs 137; лимит 200 соблюдён; исходный файл удалён.
- Сверка скрипта: непустых строк вне сегментов 0, наложений 0; дословная пост-проверка чтением файлов назад: 13 из 13 сегментов совпали слово в слово.
- Дублируются по устройству частичного класса только: using-блок и закрывающие скобки в каждом файле (using прежние по брифу), строка объявления класса 164 заменена на public partial. Содержательных строк-разделителей не снималось, между сегментами только пустые строки.
- Заголовочный комментарий файла (1-8) и документирующий комментарий класса (162-163) слово в слово в TutorialFeatureTests.Lifecycle.cs.
- Directory.Build.props включает TreatWarningsAsErrors; EnforceCodeStyleInBuild нет, поэтому единые using-блоки предупреждений компилятора не создают.

## Проверка (bash /c/work/dancelab/.pm/copy_check.sh u20 T111f8u20)

- Сборка: build exit 0, без ошибок и предупреждений.
- Прогон: test exit 0.
- Строки Passed!:
  - Passed!  - Failed:     0, Passed:  1419, Skipped:     0, Total:  1419, Duration: 25 s - DanceLab.View.Tests.dll (net48)
  - Passed!  - Failed:     0, Passed:  1024, Skipped:     2, Total:  1026, Duration: 3 s - DanceLab.Core.Tests.dll (net48)
  - Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93, Duration: 8 s - DanceLab.Capture.Tests.dll (net48)
  - Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23, Duration: 1 s - DanceLab.Voice.Tests.dll (net48)
- Total по DanceLab.View.Tests ровно 1419, отказов 0; остальные проекты зелёные; группа без правок кода (Skipped в Core/Voice был и до задачи, владельческие данные в копии отсутствуют, по брифу не сверяется).

Задача выполнена полностью, бюджет не превышен.
