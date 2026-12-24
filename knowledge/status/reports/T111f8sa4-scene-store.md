# T111f8sa4: дробление src/DanceLab.Core/Scene/SceneStore.cs

Дата: 24.12.2026
Статус: в работе

## Исходное состояние

- Файл: `src/DanceLab.Core/Scene/SceneStore.cs`, 370 строк кода без комментариев (по брифу).
- Копия: `C:/work/dancelab-wt/s4-scenestore`.

## Перечень сущностей (по коду SceneStore.cs, 370 строк кода)

| Сущность | Обязанность | Члены (строки файла) | Строк кода | Зависимости | Новый файл / тип |
|---|---|---|---|---|---|
| Чтение файла | Открыть и разобрать scene.json, версии 1 и 2 | Load (37-49), Parse (88-135), ParseSettings (138-164), ParseScreen (166-185), ParseFloor (187-202) | ок. 105 | SceneJson, SceneStore.FormatVersion, SceneStoreState, SceneSettings, ScreenPlane, FloorInfo | SceneFileReader.cs / SceneFileReader (static) |
| Чтение элемента JSON | Узкие доступники к JsonElement: число, null, объект, дата, точка, сенсоры | TryNumber (317-332), OptionalNumber (228-241), OptionalNullableNumber (245-258), OptionalObject (261-270), OptionalDate (273-287), ParseVec3OrNull (205-225), ParseSensors (290-314) | ок. 107 | System.Text.Json, Vec3 | SceneJson.cs / SceneJson (static) |
| Запись файла | Сериализация во временный файл path + ".tmp" и замена целевого | Save (52-85), SaveOptions (29-34), ToDto (334-348), SettingsDtoOf (350-385), StoreDto (400-407), SettingsDto (409-430), ScreenDto (432-447), FloorDto (449-456), VecDto (458-465), UtcSecondsConverter (468-480) | ок. 140 | SceneStore.FormatVersion, SceneStoreState, SceneSettings, System.Text.Json | SceneFileWriter.cs / SceneFileWriter (static) |
| Путь и версия по умолчанию | DefaultPath, FormatVersion, поиск корня по DanceLab.sln | FormatVersion (23), DefaultPath (26), ComputeDefaultPath (388-398) | ок. 12 | AppDomain, Path | остаётся в SceneStore.cs |
| Делегирование | Публичная поверхность SceneStore без изменений | Load (делегирует SceneFileReader), Save (делегирует SceneFileWriter) | ок. 8 | SceneFileReader, SceneFileWriter | остаётся в SceneStore.cs |
| Состояние с версиями | Уже отдельный тип | весь файл | 50 | SceneSettings | уже вынесено: SceneStoreState.cs, в задаче не трогается |

DTO-классы остаются вложенными приватными классами внутри SceneFileWriter, UtcSecondsConverter тоже
(как были вложенными в SceneStore). В переносимом коде меняется только ссылка на константу версии:
`FormatVersion` на `SceneStore.FormatVersion` (единый источник правды), плюс using, объявления типов
и шапки файлов. Публичная поверхность SceneStore (Load, Save, DefaultPath, FormatVersion) прежняя.

## Прогресс

- Прочитаны брифы, создан этот файл.
- Разобран SceneStore.cs (370 строк кода, совпадает с брифом); состояние с версиями уже
  живёт отдельным типом SceneStoreState.cs (в задаче не трогается).
- Написаны новые файлы: SceneJson.cs, SceneFileReader.cs, SceneFileWriter.cs;
  SceneStore.cs уменьшен до фасада (Load и Save делегируют, публичная поверхность прежняя).
  Перенос слово в слово; изменения: ссылки на константу версии как SceneStore.FormatVersion
  (в Parse и ToDto), using-строки, объявления типов, шапки новых файлов.
  В SceneFileReader добавлена строка `using static DanceLab.Core.Scene.SceneJson;`,
  чтобы вызовы доступников остались без квалификации.
- Написаны тесты: SceneJsonTests.cs (7 фактов), SceneFileReaderTests.cs (5 фактов),
  SceneFileWriterTests.cs (5 фактов). Всего 17 новых фактов.
- Исправлена опечатка при переносе: в SceneFileWriter.ScreenDto `get; get;` заменено на `get; set;`.

## Проверка

Команда: `bash /c/work/dancelab/.pm/copy_check.sh s4-scenestore sa4`.

- Сборка: exit 0, `0 Warning(s)`, `0 Error(s)` (предупреждения считаются ошибками, их нет).
- Тесты, строки `Passed!` из `/c/work/dancelab/.pm/out/sa4_test.out`:
  - `Passed!  - Failed:     0, Passed:     9, Skipped:     1, Total:    10, Duration: 2 s - DanceLab.Voice.Tests.dll (net48)`
  - `Passed!  - Failed:     0, Passed:   612, Skipped:     2, Total:   614, Duration: 1 s - DanceLab.Core.Tests.dll (net48)`
  - `Passed!  - Failed:     0, Passed:    57, Skipped:     0, Total:    57, Duration: 8 s - DanceLab.Capture.Tests.dll (net48)`
  - `Passed!  - Failed:     0, Passed:   901, Skipped:     0, Total:   901, Duration: 10 s - DanceLab.View.Tests.dll (net48)`
- DanceLab.Core.Tests: было 595 пройденных (597 всего), стало 612 (614 всего), рост ровно 17 —
  число новых фактов (в существующих тестах факты не менялись; 2 пропуска прежние).

## Таблица размеров (строк кода без комментариев, счётчик проекта)

| Файл | До | После |
|---|---|---|
| src/DanceLab.Core/Scene/SceneStore.cs | 370 | 28 |
| src/DanceLab.Core/Scene/SceneFileReader.cs | новый | 118 |
| src/DanceLab.Core/Scene/SceneFileWriter.cs | новый | 151 |
| src/DanceLab.Core/Scene/SceneJson.cs | новый | 110 |
| tests/DanceLab.Core.Tests/SceneJsonTests.cs | новый | 86 |
| tests/DanceLab.Core.Tests/SceneFileReaderTests.cs | новый | 155 |
| tests/DanceLab.Core.Tests/SceneFileWriterTests.cs | новый | 75 |

## Сделано

- SceneStore.cs (370 строк кода) разбит на три сущности, каждая со своим файлом и тестами:
  - SceneJson (SceneJson.cs, 110): семь узких доступников к JsonElement — TryNumber,
    OptionalNumber, OptionalNullableNumber, OptionalObject, OptionalDate, ParseVec3OrNull,
    ParseSensors; 7 фактов в SceneJsonTests.cs.
  - SceneFileReader (SceneFileReader.cs, 118): чтение scene.json и разбор версий 1 и 2
    (Load, Parse, ParseSettings, ParseScreen, ParseFloor); 5 фактов в SceneFileReaderTests.cs.
  - SceneFileWriter (SceneFileWriter.cs, 151): запись во временный файл path + ".tmp" с заменой
    целевого (Save, SaveOptions, ToDto, SettingsDtoOf, вложенные DTO и UtcSecondsConverter
    остались вложенными приватными классами); 5 фактов в SceneFileWriterTests.cs.
- SceneStore.cs остался фасадом (28): FormatVersion, DefaultPath, ComputeDefaultPath и
  Load/Save, делегирующие новым типам. Публичная поверхность прежняя (Load, Save, DefaultPath,
  FormatVersion), другие файлы не правились, csproj не трогался (SDK-style, новые .cs
  подхватываются сами; System.Text.Json приходит транзитивно из DanceLab.Capture).
- Кандидат «состояние с версиями» уже вынесен отдельным типом SceneStoreState.cs, не тронут.

## Неверно или неточно

- Перенесённый код не дословен в двух местах: ссылка на константу версии `FormatVersion`
  заменена на `SceneStore.FormatVersion` в Parse и ToDto (иначе у константы версии было бы два
  источника правды). Это единственные содержательные правки кода при переносе; кроме того,
  при переносе ScreenDto была сделана и тут же исправлена опечатка `get; get;` (итоговый код
  дословный).

## Пропущено

- нет.
