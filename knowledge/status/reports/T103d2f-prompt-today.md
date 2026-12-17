# T103d2f: полное название танца в строке «Сегодня танцевали»

Статус: сделано (17.12.2026, с 22:34 до 22:40 МСК; принят первым контуром в 22:43: сборка 0/0, тесты 311). Оба замечания первого контура по T103d2e закрыты,
бюджет 15 минут уложен.

## Сделал

1. `src/DanceLab.Core/Profiles/AdvisorPrompts.cs`, функция `BuildUserPrompt`,
   блок «Сегодня танцевали:». Танец сегодняшнего дня теперь называется тем же
   полным названием, что везде: `RecommendationName(genreName, advanced, full,
   typeNo, title)` по частям попытки — название стиля из собранного в функции
   словаря `genreNames` по коду `attempt.Style` (кода в словаре нет — сам код,
   как в сводке стилей), «продвинутая» при `attempt.Level == "advanced"`,
   «полный танец» при `attempt.Level == "full"`, номер и название —
   `attempt.TypeNo` и `attempt.Title`. Повторы убираются по полному названию
   (было по короткому `attempt.Title`), порядок истории сохранён. Слова
   шаблона («Сегодня танцевали:», «никакой танец») не менялись. Комментарий у
   блока переписан.
2. Там же, перегрузка `RecommendationName` по частям: `typeNo` и `title`
   приводятся `??= ""`, `null` больше не бросает `NullReferenceException`
   (было `title.Length` / `typeNo.Length`); у связки без номера названия
   «{стиль} · {ступень} связка» нет пробела на конце («Локинг · базовая
   связка»). Из-за включённых nullable-аннотаций сигнатура параметров помечена
   `string? typeNo, string? title` — иначе передача буквального `null` даёт
   ошибку CS8625; в файле такой стиль уже используется
   (`ValidateAnswer(IReadOnlyList<string>?)`, `FindDance(DanceRef?)`).
3. `tests/DanceLab.Core.Tests/AdvisorPromptsTests.cs`:
   - `BuildUserPrompt_Fixture_LiteralText` — в строке «Сегодня танцевали»
     теперь «Локинг · базовая связка 3» (сегодняшняя попытка фикстуры — a3,
     базовая связка 3 локинга, т.е. связка);
   - новый `BuildUserPrompt_TodayAttempt_UsesFullName` — сегодняшняя попытка
     названа полным названием, ожидание собрано той же функцией;
   - новый `BuildUserPrompt_SameDanceTwiceToday_OneName` — две попытки одного
     танца сегодня дают одно название (попытки привязаны к
     `DateTime.Now.Date.AddHours(10/11)`, чтобы тест не зависел от времени
     суток);
   - новый `RecommendationName_PartsOverload_NullParts_NoException` — null
     вместо номера и названия: связка без номера без пробела на конце,
     «продвинутая связка» при null-номере, «Локинг · Танец» при null-названии
     и null-номере.

## Прогнал

- `dotnet build-server shutdown` — выполнен.
- `dotnet build DanceLab.sln` — успешно, предупреждений 0, ошибок 0.
- `dotnet test DanceLab.sln` — все проекты зелёные:
  - DanceLab.Core.Tests: 203 из 203 (было 200, +3 новых теста);
  - DanceLab.View.Tests: 56 из 56;
  - DanceLab.Capture.Tests: 45 из 45;
  - DanceLab.Voice.Tests: 7 из 7;
  - всего 311.
- `git status --short` — ровно три файла: `AdvisorPrompts.cs`,
  `AdvisorPromptsTests.cs`, этот отчёт.

## Не подтвердил / проблемы

- Первый прогон тестов упал на моём новом
  `BuildUserPrompt_SameDanceTwiceToday_OneName`: тест писался в 22:37 вечера,
  и `DateTime.Now.AddHours(-2)` попадал во вчерашний день. Исправлено
  привязкой к фиксированным часам сегодняшней даты, повторный прогон — 203
  из 203. Это дефект самого нового теста, не ядра.
- Живая проверка `--advisor-check` не проводилась: запускать
  `player_trial.exe` брифа запрещено. Зашитый текст проверки в окне
  (`tools/player_trial/Program.cs`, строка 198) — константа с «Сегодня
  танцевали: никакой танец», правку шаблонных слов она не задевает; живой
  прогон остаётся за первым контуром.
- Спека `specs/player/trial-history.md` (строка 157 уже требует «те же полные
  названия») и отметка чекбокса T103d2f — вне моей области, не правил.
