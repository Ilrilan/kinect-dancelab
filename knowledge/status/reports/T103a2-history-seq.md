# T103a2: seq — строковый идентификатор записи каталога

Статус: готово (2026-12-17)

## Сделано

- `src/DanceLab.Core/Profiles/TrialAttempt.cs`: `Seq` int → string («Идентификатор записи
  каталога»), конструктор `int seq` → `string seq`, `Seq = seq ?? ""` (строки 14-15, 47-51).
- `src/DanceLab.Core/Profiles/TrialHistory.cs`:
  - `ParseLine`: `seq` читается `TryString`, нет поля — пустая строка (строка 352);
  - `ToDto`: `Math.Round(x, 4)` для total, coverage, sec, speed (строки 383-387);
  - `AttemptDto.Seq`: `string Seq { get; set; } = ""` (строка 476);
  - добавлен `RoundedDoubleConverter` (строки 519-535), подключён в `SaveOptions` (строка 135):
    double пишется округлённым до 4 знаков короткой десятичной формой. Отклонение от брифа
    с обоснованием — ниже.
- `tests/DanceLab.Core.Tests/TrialHistoryTests.cs`:
  - помощники `Line()`/`A()`: seq 7 → "fd052" (строковый);
  - `Append_CreatesDirectoryAndFile_LineRoundTrips`: seq 12 → строка-пример
    kthstreet_gLO_sFM_cAll_d02_mLO_ch01_boogiewonderland_001 + проверка `"seq":"..."` в файле;
  - новый тест `Append_StringSeqRoundTrip_NumbersWrittenShort` (~строки 137-165): обе
    строки-примеры контракта туда и обратно, проверка короткой записи `"total":0.72`.

## Прогоны

- `dotnet build DanceLab.sln` — 0 предупреждений, 0 ошибок.
- `dotnet test tests/DanceLab.Core.Tests` — было 166, стало 167 (+1 тест), не пройдено 0.

## Отклонение от брифа (обоснование)

Бриф предписывал для короткой записи числа только `Math.Round(x, 4)`. Проверка показала:
`Math.Round(0.72, 4)` возвращает тот же double (биты совпадают — подтверждено прогоном), а
net48 System.Text.Json 8.0.5 пишет double в 17-значной форме (G17): фактическая строка файла
была `"total":0.71999999999999997,"coverage":0.84999999999999998`. Округление значения без
смены формы записи текст в файле не меняет. Поэтому добавлен `RoundedDoubleConverter`:
значение округляется (`Math.Round(value, 4)`) и пишется строкой «0.####» в инвариантной
культуре через `WriteRawValue` — в файле теперь `"total":0.72,"coverage":0.85`. Показатели
(DanceMetrics, сводка) по-прежнему считаются по прочитанным из файла значениям.

## Запреты соблюдены

Коммитов нет, git не тронут; файлы вне трёх указанных не менялись; `tools/player_trial/`
`TrialAttempt` не использует (проверено grep), сборка всего решения зелёная.
