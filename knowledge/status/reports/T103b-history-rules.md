# T103b: рекомендации и работа с текстом модели

Статус: завершена
Дата: 2026-12-17
Исполнитель: implementer (ZCode)

## Шаги

1. [x] Прочитать спеку specs/player/trial-history.md (S8, S9, S11, Contract пп. 4, 5, 8)
2. [x] Прочитать TrialAttempt.cs и TrialHistory.cs (стиль, публичные методы)
3. [x] Создать src/DanceLab.Core/Profiles/Recommendations.cs
4. [x] Создать src/DanceLab.Core/Profiles/AdvisorPrompts.cs
5. [x] Записать числа тестов до прогона
6. [x] Создать tests/DanceLab.Core.Tests/RecommendationsTests.cs
7. [x] Создать tests/DanceLab.Core.Tests/AdvisorPromptsTests.cs
8. [x] dotnet build DanceLab.sln (0 предупреждений, 0 ошибок)
9. [x] dotnet test tests/DanceLab.Core.Tests (все зелёные)
10. [x] Итоговый отчёт

## Прогресс (сокращённо)

- Спека, TrialAttempt, TrialHistory прочитаны; базовый прогон: сборка 0/0, тесты Core 167, все зелёные.
- RecordEntry проверен: Advanced/Full — булевы флаги уровня, TypeNo — строка; DanceRef повторяет эти типы.
- Созданы Recommendations.cs, AdvisorPrompts.cs и два файла тестов.
- Попутные исправления сборки: net48 не имеет string.Contains(string, StringComparison) → IndexOf; тесту «материала нет» убран null-вызов (сигнатура Build не-nullable по брифу).
- Финальный прогон: сборка 0 предупреждений / 0 ошибок; тесты Core 196 пройдено, 0 не пройдено (было 167, добавлено 29).

## Итоговый отчёт

### Созданные файлы

- `src/DanceLab.Core/Profiles/Recommendations.cs`
  - строка 12 `DanceRef` — неизменяемый танец каталога: Seq, GenreCode, GenreName, Advanced, Full, TypeNo, DurationSec, Title;
  - строка 53 `RecommendationReason` — enum Progress, Stale, NextStep, ManyErrors, NewStyle;
  - строка 63 `Recommendation` — Seq, Reason, LastTotal01 (NaN, если попыток нет), Attempts;
  - строка 90 `Recommendations`:
    - строка 111 `Build(IReadOnlyList<TrialAttempt>, IReadOnlyList<DanceRef>, DateTime)` — правила 1-5 по порядку раздела 4, не больше трёх вариантов; только оконченные попытки; «сегодня» — местная дата попытки; константа `Mastery01 = 0.85`;
    - строка 295 `RecommendationReasonText(RecommendationReason)` — русские тексты причин из раздела 4.
- `src/DanceLab.Core/Profiles/AdvisorPrompts.cs`
  - строка 9 `AnswerCheck` — Ok и Reason (пустая, если прошло);
  - строка 29 `AdvisorPrompts`:
    - строка 32 `SystemPrompt` — системный образец из раздела 5 дословно;
    - строка 58 `RecommendationName(DanceRef)` — «Базовая связка {N}, {стиль}» / «Продвинутая связка {N}, {стиль}» / «Полный танец, {стиль}»;
    - строка 76 `BuildUserPrompt(HistorySummary, IReadOnlyList<TrialAttempt>, IReadOnlyList<Recommendation>, IReadOnlyList<DanceRef>)` — пользовательский образец по шаблону раздела 5 дословно;
    - строка 197 `ValidateAnswer(string, string, IReadOnlyList<string>)` — проверки раздела 5 (пустой текст, 2-4 предложения, think, латиница, название варианта, числа из образца, 600 знаков);
    - строка 250 `FallbackText(IReadOnlyList<Recommendation>, IReadOnlyList<DanceRef>)` — шаблонная фраза «Начните с танца „…" — причина.» + «Потом возьмите …» (кавычки „ и “).
- `tests/DanceLab.Core.Tests/RecommendationsTests.cs` — 15 фактов.
- `tests/DanceLab.Core.Tests/AdvisorPromptsTests.cs` — 14 фактов.

### Числа тестов

- До: 167 (все зелёные).
- После: 196 (пройдено 196, не пройдено 0), добавлено 29 (RecommendationsTests 15, AdvisorPromptsTests 14).

### Сборка

- dotnet build DanceLab.sln: 0 предупреждений, 0 ошибок (после двух исправлений: net48-несовместимый string.Contains(string, StringComparison) заменён на IndexOf; из теста убран вызов Build(null, …), сигнатура по брифу не-nullable).

### Решения на своё усмотрение (контракт молчит)

1. `DanceRef.Advanced`/`Full` — булевы флаги уровня, как в RecordEntry окна (строки 41, 48 RecordCatalog.cs): basic = оба false.
2. Ничьи внутри правил 1 и 2 (равный прогресс/давность) — по порядку каталога.
3. Правило 3: полный танец-источник не может стать собственной следующей ступенью (target ≠ source по Seq).
4. Правило 2 требует хотя бы одну оконченную попытку; правило 4 — последнюю оконченную попытку продвинутой связки.
5. Правило 5: стили перебираются по первому вхождению в каталог; при пустой истории даёт базовые связки всех стилей каталога (новому игроку).
6. BuildUserPrompt: «сегодня» — DateTime.Now.Date (сигнатура из брифа без todayLocal); тест строит попытки от DateTime.Now. Стиль без оконченных попыток в «Стили:» не входит (нет среднего/последнего); стилей нет — «нет».
7. Проценты — целые, округление середины от нуля (AwayFromZero), CultureInfo.InvariantCulture.
8. Поиск названия варианта в ответе — по словам: название найдено, если в тексте есть хоть одно его слово из 4+ букв («Локинг», «связка»): точная подстрока невозможна, потому что требуемый брифом годный ответ склоняет слова («базовую связку»). У названия без длинных слов — точное вхождение после снятия знаков.
9. Числа ответа сравниваются со числами образца как строки (с точкой/запятой, как написаны).
10. Тег think проверяется без учёта регистра.
11. Вариант без записи в каталоге: имя = Seq (защитный путь, в рабочем потоке не бывает).
12. Сигнатура Build не-nullable (по брифу); внутренние проверки на null оставлены defensively, как в TrialHistory.Summary.
