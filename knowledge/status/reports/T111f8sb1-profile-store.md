# T111f8sb1: дробление src/DanceLab.Core/Profiles/ProfileStore.cs

Дата: 24.12.2026. Копия: C:/work/dancelab-wt/s9-profilestore. Статус: в работе.

## Перечень сущностей

Исходник: ProfileStore, public static class, 313 LOC. Публичная поверхность: FormatVersion,
DefaultPath, Load(path), Save(path, state). Разбор по коду:

| Сущность | Обязанность | Члены (строки) | LOC | Зависимости | Новый файл / тип |
|---|---|---|---|---|---|
| Чтение и разбор JSON | Load c гашением любой ошибки в Empty; разбор корня, профиля, версий, хелперы TryString/TryDate/TryNumber | Load 31-43, Parse 82-115, CurrentIdOf 117-135, ParseProfile 138-193, ParseVersion 195-215, RestoreProfile 217-230, TryString 232-248, TryDate 250-262, TryNumber 264-279 | ~168 | UserProfile, ProfileStoreState, BodyMeasures, FormatVersion | Profiles/ProfileStoreReader.cs, ProfileStoreReader |
| Запись JSON | Save: каталог, временный файл path+".tmp", Replace/Move; ToDto; DTO StoreDto/ProfileDto/MeasuresDto; SaveOptions; UtcSecondsConverter | Save 46-79, ToDto 281-321, SaveOptions 23-28, StoreDto 336-343, ProfileDto 345-360, MeasuresDto 362-377, UtcSecondsConverter 379-392 | ~115 | ProfileStoreState, FormatVersion | Profiles/ProfileStoreWriter.cs, ProfileStoreWriter |
| Остаток в исходнике | Публичный фасад и путь по умолчанию | FormatVersion 17, DefaultPath 20, ComputeDefaultPath 324-334, Load-делегирование, Save-делегирование | ~40 | Reader, Writer | остаётся ProfileStore.cs, ProfileStore |

Примечание: «состояние с версиями» из брифа это существующий отдельный тип ProfileStoreState
(файл вне исходника), в данном файле его нет; дроблению не подлежит.

## Таблица размеров до и после

| Файл | LOC до | LOC после |
|---|---|---|
| src/DanceLab.Core/Profiles/ProfileStore.cs | 313 | 28 |
| src/DanceLab.Core/Profiles/ProfileStoreReader.cs | - | 188 |
| src/DanceLab.Core/Profiles/ProfileStoreWriter.cs | - | 124 |
| tests/DanceLab.Core.Tests/ProfileStoreReaderTests.cs | - | 121 |
| tests/DanceLab.Core.Tests/ProfileStoreWriterTests.cs | - | 86 |
| tests/DanceLab.Core.Tests/ProfileStoreTests.cs | 274 | 274 (не менялся) |

## Сделано

- Исходник 313 LOC разбит на три сущности (перечень выше): чтение и разбор JSON
  (ProfileStoreReader.cs, 188 LOC), запись через временный файл с заменой (ProfileStoreWriter.cs,
  124 LOC, включает вложенные StoreDto/ProfileDto/MeasuresDto и UtcSecondsConverter), публичный
  фасад с путём по умолчанию остался в ProfileStore.cs (28 LOC). Код перенесён слово в слово;
  содержательные замены только две: FormatVersion в reader/writer заменён на
  ProfileStore.FormatVersion, Load/Save в фасаде делегируют в новые типы. Публичная поверхность
  ProfileStore прежняя (FormatVersion, DefaultPath, Load, Save), сигнатуры не менялись, поведение
  не менялось, другие существующие файлы не правились.
- Новые тесты: tests/DanceLab.Core.Tests/ProfileStoreReaderTests.cs (6 фактов),
  tests/DanceLab.Core.Tests/ProfileStoreWriterTests.cs (6 фактов). Прежние тесты не менялись.
- Число тестов DanceLab.Core.Tests: до 597, после 609 (рост ровно на 12 новых фактов: 607 passed,
  2 skipped до и после; skipped прежние).
- Проверка: bash /c/work/dancelab/.pm/copy_check.sh s9-profilestore sb1, build exit 0,
  «0 Warning(s)», строки Passed! по всем проектам:
  - DanceLab.Core.Tests: Passed! Failed: 0, Passed: 607, Skipped: 2, Total: 609
  - DanceLab.Capture.Tests: Passed! Failed: 0, Passed: 57, Skipped: 0, Total: 57
  - DanceLab.Voice.Tests: Passed! Failed: 0, Passed: 9, Skipped: 1, Total: 10
  - DanceLab.View.Tests: Passed! Failed: 0, Passed: 901, Skipped: 0, Total: 901
  Логи: /c/work/dancelab/.pm/out/sb1_build.out, /c/work/dancelab/.pm/out/sb1_test.out.

## Неверно или неточно

- Число тестов «до» (597) не прогонялось отдельно: получено вычитанием 12 добавленных фактов из
  609. Основание: я добавил ровно 12 методов с [Fact] и не менял существующие тестовые файлы.

## Пропущено

- нет

## Неверно или неточно

(итог)

## Пропущено

(итог)
