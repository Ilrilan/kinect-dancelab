# T111f8sc2: разбить src/DanceLab.Capture/SkeletonRecord.cs на сущности

Дата: 24.12.2026
Копия репозитория: C:/work/dancelab-wt/s20-skeletonrecord (ветка s20-skeletonrecord)

## Перечень сущностей (по коду)

| Сущность | Обязанность | Члены (строки исходника) | LOC | Зависит от | Решение |
|---|---|---|---|---|---|
| RunHeader | заголовок записи, версия формата | FormatVersion, ctor, 7 свойств (13-35) | 20 | SensorInfo | файл RunHeader.cs, public (был public) |
| CaptureBufferOverflowException | остановка записи при переполнении | ctor (38-44) | 7 | Exception | файл CaptureBufferOverflowException.cs, public |
| SkeletonFrameJson (новый) | сериализация кадра в JSON-строку | тело WriteFrame (220-301) | 70 | SkeletonFrame и модели, Utf8JsonWriter | файл SkeletonFrameJson.cs, internal static |
| SkeletonRecordParser (новый) | разбор строк jsonl в заголовок и кадры | ParseSize (334-344), ParseHeader (346-375), ToObject (377-392), ParseFrame (394-462) | 130 | RunHeader, SkeletonFrame, JsonDocument | файл SkeletonRecordParser.cs, internal static |
| SkeletonRecordReader | построчное чтение записи | ctor, Header, ReadFrames, Dispose (305-332) | 30 | SkeletonRecordParser | файл SkeletonRecordReader.cs, public |
| SkeletonRecordWriter (остаток) | очередь, фоновый поток, запись заголовка, flush | поля, ctor, Write, Complete, Dispose, Run, FlushLine, WriteFrameSize, WriteHeaderObject, WriteHeader, тонкий WriteFrame (51-218) | 150 | SkeletonFrameJson, RunHeader, исключение | остаётся в SkeletonRecord.cs, public |

WriteFrameSize и WriteHeaderObject остаются в SkeletonRecordWriter: по внутреннему имени их вызывает src/DanceLab.Capture/ImageRun.cs (строка 230: SkeletonRecordWriter.WriteHeaderObject).
Новые типы internal, для тестов создан src/DanceLab.Capture/InternalsVisibleTo.cs по образцу CoreTestsVisibility.cs (csproj SDK-стиль, явного списка Compile нет: 0 вхождений, новые .cs подхватываются сами).

## Сделано

Исходный файл 396 строк кода разбит на 6 файлов, код перенесён слово в слово (менялись только using, объявления типов и тонкий вызов SkeletonFrameJson.Write вместо тела WriteFrame; публичные и внутренние имена и сигнатуры прежние, в том числе SkeletonRecordWriter.WriteHeaderObject/WriteFrameSize, которые читает ImageRun.cs:230).

| Файл | LOC до | LOC после |
|---|---|---|
| src/DanceLab.Capture/SkeletonRecord.cs | 396 | 164 (только SkeletonRecordWriter) |
| src/DanceLab.Capture/RunHeader.cs | - | 25 |
| src/DanceLab.Capture/CaptureBufferOverflowException.cs | - | 11 |
| src/DanceLab.Capture/SkeletonFrameJson.cs (internal static, новый) | - | 77 |
| src/DanceLab.Capture/SkeletonRecordParser.cs (internal static, новый) | - | 125 |
| src/DanceLab.Capture/SkeletonRecordReader.cs | - | 31 |
| src/DanceLab.Capture/InternalsVisibleTo.cs | - | 1 |
| tests/DanceLab.Capture.Tests/SkeletonFrameJsonTests.cs | - | 88 (5 фактов) |
| tests/DanceLab.Capture.Tests/SkeletonRecordParserTests.cs | - | 77 (6 фактов) |

Новые тесты: SkeletonFrameJsonTests.cs (5 фактов), SkeletonRecordParserTests.cs (6 фактов), итого 11 новых фактов, прежние тесты не менялись.

## Прогнал

`bash /c/work/dancelab/.pm/copy_check.sh s20-skeletonrecord T111f8sc2`: build exit 0, 0 ошибок.
- DanceLab.Core.Tests: Passed! 840, Skipped 2 (без изменений)
- DanceLab.Capture.Tests: Passed! 68 (было 57, выросло ровно на 11 новых фактов)
- DanceLab.Voice.Tests: Passed! 9, Skipped 1 (без изменений)
- DanceLab.View.Tests: Passed! 901 (без изменений)

## Неверно или неточно

- Первый прогон copy_check: 2 упавших факта в новых SkeletonRecordParserTests из-за синтаксической ошибки в моей тестовой JSON-константе (не закрыт объект пользователя). Исправлено, второй прогон полностью зелёный.
- Два промежуточных упавших быстрых build до copy_check: забытые `using System;` в новых файлах reader/parser; исправлено до канонического прогона.

## Пропущено

нет
