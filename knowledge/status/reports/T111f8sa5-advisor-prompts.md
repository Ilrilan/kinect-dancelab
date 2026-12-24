# T111f8sa5: дробление src/DanceLab.Core/Profiles/AdvisorPrompts.cs

Дата: 24.12.2026
Копия: C:/work/dancelab-wt/s5-advisorprompts (ветка s5-advisorprompts от main)
Исходный файл: src/DanceLab.Core/Profiles/AdvisorPrompts.cs, 420 строк кода (по брифу).

## Перечень сущностей

Исходник: 420 строк кода, два типа: AnswerCheck (класс-результат, строки 9-22) и
AdvisorPrompts (статический класс, строки 29-560).

| Сущность | Обязанность | Члены в исходнике (строки) | LOC кода | Зависимости | Файл / тип |
|---|---|---|---|---|---|
| Результат проверки | Ok и причина ответа модели | AnswerCheck, класс 9-22 | 12 | нет | AnswerCheck.cs / AnswerCheck |
| Название танца | полное название для экранов истории и советов | RecommendationName x2 (62-90) | 20 | DanceRef | DanceNames.cs / DanceNames |
| Поиск по каталогу | танец по seq | FindDance (346-357) | 10 | List<DanceRef> | DanceCatalog.cs / DanceCatalog |
| Текстовые правила ответа | конец предложения, число предложений, латиница, название варианта, числа текста | EndsWithSentenceEnd (364-379), CountSentences (386-415), HasLatinLetters (418-429), ContainsVariantName (437-481), WordTokens (484-506), Normalize (509-521), ExtractNumbers (528-559), const MinNameWordLength | 135 | string | AnswerTextRules.cs / AnswerTextRules |
| Проверка ответа | политика допуска ответа модели | ValidateAnswer (230-281), consts ThinkTag, MinSentences, MaxSentences, MaxAnswerLength | 45 | AnswerTextRules, AnswerCheck | AnswerValidator.cs / AnswerValidator |
| Пользовательский образец | сводка, танцы дня, варианты с числами, совет | BuildUserPrompt (99-223), PercentText (340-343), consts VariantsLine, AdviceLine, NotDancedHint, NoDanceTodayHint, NoStylesHint | 110 | HistorySummary, TrialAttempt, Recommendation, DanceRef, DanceNames, DanceCatalog, Recommendations | UserPromptBuilder.cs / UserPromptBuilder |
| Шаблонная фраза | текст совета без модели | FallbackText (288-337), consts QuoteOpen, QuoteClose (39-40) | 40 | Recommendation, DanceRef, DanceNames, DanceCatalog, Recommendations | FallbackTextBuilder.cs / FallbackTextBuilder |
| Остаток в исходном файле | публичная поверхность раздела 5: SystemPrompt и пять делегирующих методов | SystemPrompt (32-36), 5 обёрток | 35 | все новые типы | AdvisorPrompts.cs (поверхность не менялась) |

Примечания: BuildUserPrompt длиннее 80 строк кода, поэтому внутри UserPromptBuilder
разрезан на Build + приватные AppendStyles, AppendToday, AppendPicks (тела слово в слово,
today стал параметром DateTime; AdvisorPrompts передаёт DateTime.Now.Date, поведение то же).
FindDance общий для двух сборщиков, поэтому вынесен в DanceCatalog.

## Ход работы

- 24.12.2026: файл прочитан, план составлен.
- 24.12.2026: 7 новых файлов сущностей, AdvisorPrompts.cs стал фасадом, 7 файлов тестов (35 фактов).
- 24.12.2026: первый прогон copy_check — ошибка сборки (в FallbackTextBuilderTests.cs не было
  using System.Collections.Generic); исправлено, повторный прогон зелёный.

## Размеры (строки кода, счётчик locfile.cjs)

| Файл | До | После |
|---|---|---|
| src/DanceLab.Core/Profiles/AdvisorPrompts.cs | 420 | 36 |
| src/DanceLab.Core/Profiles/AnswerCheck.cs (новый) | - | 13 |
| src/DanceLab.Core/Profiles/DanceNames.cs (новый) | - | 26 |
| src/DanceLab.Core/Profiles/DanceCatalog.cs (новый) | - | 18 |
| src/DanceLab.Core/Profiles/AnswerTextRules.cs (новый) | - | 164 |
| src/DanceLab.Core/Profiles/AnswerValidator.cs (новый) | - | 57 |
| src/DanceLab.Core/Profiles/UserPromptBuilder.cs (новый) | - | 138 |
| src/DanceLab.Core/Profiles/FallbackTextBuilder.cs (новый) | - | 55 |
| tests/DanceLab.Core.Tests/AnswerCheckTests.cs (новый) | - | 27 |
| tests/DanceLab.Core.Tests/DanceNamesTests.cs (новый) | - | 57 |
| tests/DanceLab.Core.Tests/DanceCatalogTests.cs (новый) | - | 37 |
| tests/DanceLab.Core.Tests/AnswerTextRulesTests.cs (новый) | - | 69 |
| tests/DanceLab.Core.Tests/AnswerValidatorTests.cs (новый) | - | 80 |
| tests/DanceLab.Core.Tests/UserPromptBuilderTests.cs (новый) | - | 91 |
| tests/DanceLab.Core.Tests/FallbackTextBuilderTests.cs (новый) | - | 51 |

Исходный файл больше 200 строк кода не остаётся, ответ на «необходимо ли?» не нужен.

## Проверка

`bash /c/work/dancelab/.pm/copy_check.sh s5-advisorprompts sa5`, итог: build exit 0, test exit 0.

- DanceLab.Core.Tests.dll: Passed! - Failed: 0, Passed: 630, Skipped: 2, Total: 632
- DanceLab.Capture.Tests.dll: Passed! - Failed: 0, Passed: 57
- DanceLab.Voice.Tests.dll: Passed! - Failed: 0, Passed: 9, Skipped: 1
- DanceLab.View.Tests.dll: Passed! - Failed: 0, Passed: 901

Число тестов DanceLab.Core.Tests: до правок 597 (632 - 35), после 632; рост 35 = число новых
фактов (3+5+3+8+8+4+4). Прежние тесты не менялись.

## Отчёт

### Сделано

- Сущности AdvisorPrompts.cs (420 строк кода) вынесены в 7 файлов той же папки
  src/DanceLab.Core/Profiles/: AnswerCheck (класс результата, слово в слово), DanceNames
  (два перегруженных RecommendationName), DanceCatalog (FindDance, общий для двух сборщиков),
  AnswerTextRules (семь чистых текстовых функций проверки ответа), AnswerValidator
  (политика допуска ValidateAnswer), UserPromptBuilder (BuildUserPrompt; метод длиннее 80 строк
  кода разрезан на Build + приватные AppendStyles/AppendToday/AppendPicks, тела слово в слово,
  дата «сегодня» стала параметром DateTime), FallbackTextBuilder (FallbackText).
- AdvisorPrompts.cs остался публичной поверхностью раздела 5: SystemPrompt и пять методов с
  прежними именами, сигнатурами и доступностью, каждый делегирует новой сущности. Другие
  существующие файлы не менялись (csproj SDK-стиль, новые файлы подхватываются сами).
- Новые тесты: 7 файлов в tests/DanceLab.Core.Tests/, 35 фактов (AnswerCheckTests 3,
  DanceNamesTests 5, DanceCatalogTests 3, AnswerTextRulesTests 8, AnswerValidatorTests 8,
  UserPromptBuilderTests 4, FallbackTextBuilderTests 4). UserPromptBuilderTests детерминированы:
  дата «сегодня» передаётся параметром, время попыток местное.
- Проверка copy_check зелёная: build exit 0, test exit 0, все четыре тест-проекта Passed! с
  нулём неудач; Core.Tests 630 passed / 2 skipped из 632, рост ровно на 35 новых фактов.

### Неверно или неточно

- Первый прогон copy_check упал: в FallbackTextBuilderTests.cs отсутствовал
  using System.Collections.Generic (ошибка сборки CS0246). Исправлено, повторный прогон зелёный.
- Тела перенесены слово в слово с двумя вынужденными, но неизменяющими поведение отличиями:
  BuildUserPrompt разрезан на четыре метода (правило «метод не длиннее 80 строк кода») и вызов
  DateTime.Now.Date перенесён из логики в обёртку AdvisorPrompts (в новую сущность дата входит
  параметром). Публичная поверхность и поведение не менялись.

### Пропущено

- нет.
