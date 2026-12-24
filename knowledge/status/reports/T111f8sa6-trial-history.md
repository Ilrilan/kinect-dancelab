# T111f8sa6: дробление src/DanceLab.Core/Profiles/TrialHistory.cs

Дата: 24.12.2026
Копия: C:/work/dancelab-wt/s6-trialhistory

## Перечень сущностей

Исходник: 415 строк кода (счётчик .pm/locfile.cjs). Публичный статический класс TrialHistory
(фасад над операциями истории) и три публичных типа-записи: DanceHistory, StyleTotals,
HistorySummary (уже самостоятельные типы, остаются в исходном файле без изменений).

| Сущность | Обязанность | Члены (строки исходника) | Зависимости | Новый файл / тип |
|---|---|---|---|---|
| Хранилище файла истории | чтение и дополнение файла построчно, формат строки JSON при записи (DTO, конвертеры) | Empty (129), SaveOptions (132-136), Load (143-182), Append (185-206), ToDto (396-416), AttemptDto (498-528), UtcSecondsConverter (531-543), RoundedDoubleConverter (550-566) | TrialAttempt, TrialHistoryLineParser, System.Text.Json, IO | Profiles/TrialHistoryStore.cs, public static class TrialHistoryStore |
| Разбор строки истории | строка JSON в TrialAttempt, битые строки в null | ParseLine (358-394), TryString (431-446), TryNumber (449-464), TryBool (467-482), TryDate (485-496) | TrialAttempt, System.Text.Json | Profiles/TrialHistoryLineParser.cs, public static class TrialHistoryLineParser |
| Показатели и сводка | показатели танца (DanceHistory) и сводка по стилям (HistorySummary) | GrowthThreshold (127), DanceMetrics (234-292), Summary (299-355), MeanOf (419-428) | DanceHistory, HistorySummary, StyleTotals, TrialAttempt | Profiles/TrialStatistics.cs, public static class TrialStatistics |
| Выбор «что танцевать дальше» | есть ли в истории строка с seq (гейт предложения показа, S106) | HasRowWithSeq (213-228) | TrialAttempt | Profiles/TrialSeqLookup.cs, public static class TrialSeqLookup |
| Остаётся в исходном файле | типы-записи и публичный фасад | DanceHistory (16-54), StyleTotals (57-78), HistorySummary (81-118) без изменений; TrialHistory (124-567) — пять публичных методов с прежними именами, сигнатурами и доступностью, тела делегируют новым классам | — | Profiles/TrialHistory.cs (переписан) |

InternalsVisibleTo в DanceLab.Core нет (только в Capture.Kinect), править проекты нельзя, поэтому
новые типы public: добавление новых типов публичную поверхность TrialHistory не меняет.

Новые типы носят собственную узкую поверхность; ParseLine в новом классе public (в исходнике был
private у TrialHistory) — это поверхность нового типа, нужная хранилищу и тестам.

## Ход работы

- 24.12.2026: задача начата, отчёт создан; исходник прочитан, таблица сущностей составлена.
- 24.12.2026: созданы TrialHistoryStore.cs, TrialHistoryLineParser.cs, TrialStatistics.cs, TrialSeqLookup.cs.
- 24.12.2026: TrialHistory.cs переписан (типы-записи слово в слово, публичные методы — делегирование
  с прежними именами, сигнатурами и доступностью); другие файлы не менялись.
- 24.12.2026: написаны тесты новых типов (18 фактов, все [Fact]).
- 24.12.2026: первый прогон — build exit 1 (CS8625: в тесте голый null при включённой nullable-аннотации,
  заменено на null!); второй прогон — 2 падения в моих новых тестах (в сводке строка funk была показом и
  исключалась целиком; в хранилище ожидалось coverage 0.85 при хелпере 0.8), ожидания исправлены.
- 24.12.2026: финальный прогон зелёный.

## Размеры (строки кода, счётчик .pm/locfile.cjs)

| Файл | До | После |
|---|---|---|
| Profiles/TrialHistory.cs | 415 | 94 |
| Profiles/TrialHistoryStore.cs | новый | 136 |
| Profiles/TrialHistoryLineParser.cs | новый | 96 |
| Profiles/TrialStatistics.cs | новый | 120 |
| Profiles/TrialSeqLookup.cs | новый | 23 |
| tests: TrialHistoryStoreTests.cs | новый | 101 |
| tests: TrialHistoryLineParserTests.cs | новый | 68 |
| tests: TrialStatisticsTests.cs | новый | 105 |
| tests: TrialSeqLookupTests.cs | новый | 41 |

## Тесты и проверка

- Новые факты: TrialHistoryStoreTests 5, TrialHistoryLineParserTests 5, TrialStatisticsTests 5,
  TrialSeqLookupTests 3, всего 18, все [Fact] (без Theory). Прежние тесты не менялись.
- DanceLab.Core.Tests: до правок в прогоне было 597 тестов (615 − 18), после 615 Total
  (613 Passed, 2 Skipped как были, 0 Failed), рост ровно на 18 новых фактов.
- Прочие проекты прогона без изменений: Capture 57 Passed, Voice 9 Passed 1 Skipped, View 901 Passed.
- `bash /c/work/dancelab/.pm/copy_check.sh s6-trialhistory sa6`: build exit 0, test exit 0,
  в логе сборки «0 Warning(s)». Строки Passed!:
  - Passed! - Failed: 0, Passed: 613, Skipped: 2, Total: 615 - DanceLab.Core.Tests.dll (net48)
  - Passed! - Failed: 0, Passed: 57, Skipped: 0, Total: 57 - DanceLab.Capture.Tests.dll (net48)
  - Passed! - Failed: 0, Passed: 9, Skipped: 1, Total: 10 - DanceLab.Voice.Tests.dll (net48)
  - Passed! - Failed: 0, Passed: 901, Skipped: 0, Total: 901 - DanceLab.View.Tests.dll (net48)

## Сделано / неверно / пропущено

- Сделано: четыре сущности вынесены, код перенесён слово в слово (единственные изменения — вызов
  ParseLine через имя нового класса, usings, объявления типов и шапки файлов); публичная поверхность
  TrialHistory прежняя; поведение не менялось.
- Неверно или неточно: новые типы public, а не internal — InternalsVisibleTo в DanceLab.Core нет,
  а проекты править нельзя; ParseLine в новом классе public (был private в TrialHistory) — это
  поверхность нового типа. Два первых прогона проверки были красными из-за ошибок в новых тестах,
  исправлены (детали в «Ход работы»).
- Пропущено: нет.

