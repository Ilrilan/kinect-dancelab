# T111f8u8: разборка длинных файлов тестов по границам сущностей

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/u8, ветка u8

## Ход работы

- Старт: читаю три исходных файла тестов, составляю перечень групп.
- Файлы прочитаны, группы выделены, разбивка сделана сценарием .pm/split_tests.cjs по диапазонам строк.

## Группы (исходные строки, атрибутов Fact+Theory)

TrialHistoryTests.cs (349 строк, 280 кода, 14 атрибутов):
- Load: 33-97 и помощник Line 330-336 (нужен только Load), 4 атрибута, файл TrialHistoryTests.Load.cs
- Append: 99-185, 3 атрибута, файл TrialHistoryTests.Append.cs
- DanceMetrics: 187-282, 5 атрибутов (1 Theory), файл TrialHistoryTests.DanceMetrics.cs
- Summary: 284-328, 2 атрибута, файл TrialHistoryTests.Summary.cs
- общие для групп: конструктор, Dispose, _dir 12-31; A и Utc 338-347, файл TrialHistoryTests.Helpers.cs (A и Utc переведены private static в internal static, тела без изменений)

AdvisorPromptsTests.cs (358 строк, 281 код, 21 атрибут):
- SystemPrompt: 91-98, 1, файл AdvisorPromptsTests.SystemPrompt.cs
- RecommendationName: 100-139 и 196-207, 4, файл AdvisorPromptsTests.RecommendationName.cs
- BuildUserPrompt: 141-194 с помощником TodayLine внутри (нужен только этой группе), 3, файл AdvisorPromptsTests.BuildUserPrompt.cs
- ValidateAnswer: 209-314 и 344-356, 11, файл AdvisorPromptsTests.ValidateAnswer.cs
- FallbackText: 316-342, 2, файл AdvisorPromptsTests.FallbackText.cs
- общие для групп: Catalog, History, A, Fixture, PickNames 15-89, файл AdvisorPromptsTests.Helpers.cs (private static в internal static)

PlayerPickerTests.cs (344 строки, 254 кода, 15 атрибутов):
- Entrance: 76-108, 2, файл PlayerPickerTests.Entrance.cs
- Matching: 110-174 и помощники Noisy 36-48, RunNoisy 65-74 (используются только этой группой, остались private), 4, файл PlayerPickerTests.Matching.cs
- Newcomer: 176-237, 4, файл PlayerPickerTests.Newcomer.cs
- Duo: 239-289, 3, файл PlayerPickerTests.Duo.cs
- Reset: 291-342, 2, файл PlayerPickerTests.Reset.cs
- общие для групп: Dt, M0, M1, P, Run 22-34 и 50-63, файл PlayerPickerTests.Helpers.cs (private в internal)

- Документирующий комментарий класса сохранён слово в слово в первом файле групп: Load, SystemPrompt, Entrance; база `: IDisposable` осталась на части Helpers.
- Сверка сценария: VERIFICATION OK, каждая непустая строка исходника ровно в одном новом файле; вне диапазонов остались только шапка (using, namespace, объявление класса) и закрывающие скобки, они пересобираются в каждом новом файле. Исходные файлы удалены.
- Сумма Fact+Theory: до 14+21+15 = 50, после 14+21+15 = 50 (по каждому файлу совпадает).
- Размеры (node locfile.cjs): наибольший AdvisorPromptsTests.ValidateAnswer.cs 100 строк кода, все новые файлы меньше 200.
- Дальше: полный прогон copy_check (сборка плюс тесты).

## Проверка (bash /c/work/dancelab/.pm/copy_check.sh u8 T111f8u8)

- Сборка: build exit 0, 0 Error(s), 0 Warning(s).
- Тесты, test exit 0:
  - DanceLab.Core.Tests: строка Passed! с Failed: 0, Passed: 1002, Skipped: 2, Total: 1004 (ровно 1004, отказов 0; два пропущенных из-за отсутствия данных владельца, по брифу не сверяем).
  - DanceLab.Capture.Tests: Failed 0, Total 93.
  - DanceLab.Voice.Tests: Failed 0, Total 23 (1 skipped).
  - DanceLab.View.Tests: Failed 0, Total 1399.
- Отчёт готов, задача закрыта исполнителем.
