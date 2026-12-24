# T111f8sb3: разбивка src/DanceLab.Core/Profiles/Recommendations.cs

Дата: 24.12.2026
Статус: в работе

## Перечень сущностей (исходник 289 строк кода, строки по исходному файлу)

| Сущность | Обязанность | Члены (строки) | Код, строк | Зависимости | Файл и тип |
|---|---|---|---|---|---|
| DanceRef (public) | данные танца каталога для правил | 8 свойств, ctor (12-50) | 33 | нет | DanceRef.cs, DanceRef |
| RecommendationReason (public enum) | код причины рекомендации | 5 значений (53-60) | 8 | нет | RecommendationReason.cs, RecommendationReason |
| Recommendation (public) | один вариант рекомендации | 4 свойства, ctor (63-84) | 13 | RecommendationReason | Recommendation.cs, Recommendation |
| Правила рекомендаций | группировка истории, правила 1-5, отсечение до трёх | константы (96-102), Build (111-292) | ~175 | все типы выше, TrialAttempt | RecommendationRules.cs, internal RecommendationRules |
| Отбор и поиск вариантов | годность варианта, следующая ступень, базовая связка, первый подходящий | AddVariant (319-331), HasFinishedOn (334-351), NextStepTarget (359-386), BasicLink (389-392), FindFirst (395-406) | ~70 | DanceRef, TrialAttempt, Recommendation | RecommendationSelection.cs, internal RecommendationSelection |
| Тексты | русский текст причины | RecommendationReasonText (295-312) | 16 | RecommendationReason | RecommendationTexts.cs, internal RecommendationTexts |
| Остаётся в Recommendations | публичная поверхность: Mastery01, Build, RecommendationReasonText | делегаты | ~15 | новые внутренние типы | Recommendations.cs (facade) |

Решение по сортировке вариантов: сортировки внутри правил 1 и 2 (по величине прогресса по убыванию,
по давности по возрастанию) остаются в RecommendationRules в своих правилах: comparators привязаны
к локальным спискам кортежей правила, отдельный тип был бы искусственным. Build разобран на пять
правил-методов (каждое короче 80 строк кода), общее состояние передаётся параметрами.

## Размеры файлов (строк кода без комментариев, до и после)

| Файл | До | После |
|---|---|---|
| src/DanceLab.Core/Profiles/Recommendations.cs | 289 | 18 |
| src/DanceLab.Core/Profiles/DanceRef.cs (новый) | - | 26 |
| src/DanceLab.Core/Profiles/RecommendationReason.cs (новый) | - | 11 |
| src/DanceLab.Core/Profiles/Recommendation.cs (новый) | - | 17 |
| src/DanceLab.Core/Profiles/RecommendationRules.cs (новый, internal) | - | 191 |
| src/DanceLab.Core/Profiles/RecommendationSelection.cs (новый, internal) | - | 76 |
| src/DanceLab.Core/Profiles/RecommendationTexts.cs (новый, internal) | - | 24 |
| tests/DanceLab.Core.Tests/RecommendationTextsTests.cs (новый) | - | 49 |
| tests/DanceLab.Core.Tests/RecommendationSelectionTests.cs (новый) | - | 93 |
| tests/DanceLab.Core.Tests/RecommendationRulesTests.cs (новый) | - | 61 |

## Тесты

- RecommendationTextsTests.cs: 7 фактов (пять текстов причин, неизвестная причина — пустая
  строка, публичный Recommendations.RecommendationReasonText передаёт в RecommendationTexts).
- RecommendationSelectionTests.cs: 5 фактов (FindFirst первый/нет, BasicLink по стилю и номеру
  без продвинутых и полных, HasFinishedOn только совпадение местной даты, AddVariant добавляет
  с последней оценкой и числом попыток, AddVariant отклоняет null/повтор/попытку сегодня).
- RecommendationRulesTests.cs: 3 факта (null история и каталог — пустой список, порядок правил
  Progress → Stale → NewStyle, отсечение до трёх вариантов).

## Проверка

bash /c/work/dancelab/.pm/copy_check.sh s11-recommendations sb3, вторая попытка:

- build exit 0 (без ошибок и предупреждений; первая попытка падала на двух ошибках
  анализаторов в моих новых тестах, исправлены: null! вместо null, Assert.Single вместо
  Assert.Equal(1, Count); сами исходники собрались с первого раза).
- DanceLab.Core.Tests: Passed! Failed: 0, Passed: 676, Skipped: 2, Total: 678 (было 663,
  рост ровно 15 новых фактов).
- DanceLab.Capture.Tests: Passed! 57 (без изменений).
- DanceLab.View.Tests: Passed! 901 (без изменений).
- DanceLab.Voice.Tests: Passed! 9, Skipped: 1, Total: 10 (без изменений).

## Статус: готово
