# T111f8sc6: дробление src/DanceLab.Capture/ImageRun.cs

Дата: 24.12.2026. Копия: C:/work/dancelab-wt/s24-imagerun (ветка s24-imagerun от main).

## Ход работы

- Прочитаны брифы (частный и общий).
- Исходник прочитан, размер подтверждён счётчиком: 207 строк кода (лимит 200).
- Использование типов извне: src/DanceLab.Capture/CaptureSession.cs, tests/DanceLab.Capture.Tests/FakeSource.cs, PreflightAndImageTests.cs. Публичные имена и сигнатуры не меняются.

## Сущности

| Тип | Обязанность | Члены (строки исходника) | Строк кода | Зависит от | Файл |
|---|---|---|---|---|---|
| PreflightResult (public, был public) | DTO результата проверки памяти | ctor 13-19; Ok/NeedBytes/FreeBytes/ToFreeBytes 21-26 | ~13 | нет | PreflightResult.cs |
| MemoryPreflight (public, был public) | оценка байт кадров и свободной физической памяти (P/Invoke) | DefaultFactor 32; BytesPerPixel 34-49; FrameBytes 51; EstimateBytes 53-54; Check 56-61; GetFreePhysicalBytes 63-73; GlobalMemoryStatusEx 75-77; MemoryStatusEx 79-91 | ~55 | PreflightResult, FrameSize | MemoryPreflight.cs |
| ImageRunRecorder (public, был public) | потокобезопасное накопление кадров в памяти | поля 100-104; ctor 106-112; DepthCount 114-123; ColorCount 125-134; IsFull 136-145; AddDepth 147-156; AddColor 158-167; Save 170-186 | ~75 | ImageFrame, RunHeader, ImageRunWriter | ImageRunRecorder.cs |
| ImageRunWriter (новый, internal) | изолированная запись файлов прогона: каталог, бины, времена, run.json | Save (перенос строк 180-185); WriteBin 188-197; WriteTimes 199-208; WriteStreamInfo 210-223; WriteRunJson 225-238 | ~55 | ImageFrame, RunHeader, SkeletonRecordWriter | ImageRunWriter.cs |

Остаётся в исходном файле: ничего; ImageRun.cs удаляется (один тип в файле). Дополнительно создаётся InternalsVisibleTo.cs (образец CoreTestsVisibility.cs), новые типы internal.

- Файлы записаны: PreflightResult.cs, MemoryPreflight.cs, ImageRunRecorder.cs, ImageRunWriter.cs, InternalsVisibleTo.cs, тест ImageRunWriterTests.cs (5 фактов). ImageRun.cs удалён.
- Запущена проверка copy_check.sh (сборка решения и все тесты), метка t111f8sc6.

## Размеры (строк кода, счётчик locfile.cjs)

| Файл | До | После |
|---|---|---|
| src/DanceLab.Capture/ImageRun.cs | 207 | удалён |
| src/DanceLab.Capture/PreflightResult.cs | - | 17 |
| src/DanceLab.Capture/MemoryPreflight.cs | - | 60 |
| src/DanceLab.Capture/ImageRunRecorder.cs | - | 80 |
| src/DanceLab.Capture/ImageRunWriter.cs | - | 66 |
| src/DanceLab.Capture/InternalsVisibleTo.cs | - | 1 |
| tests/DanceLab.Capture.Tests/ImageRunWriterTests.cs | - | 122 |

Тесты DanceLab.Capture.Tests до изменения: 57 кейсов (статически: 53 Fact + 4 InlineData-строки), ожидание после: 62 (плюс 5 новых фактов).

- Проверка copy_check.sh завершена: ошибок сборки 0, build exit 0, test exit 0.
- Итоговый счёт тестов DanceLab.Capture.Tests: было 57, стало 62 (ровно +5 новых фактов).

## Итог

- Сделано: ImageRun.cs (207 строк кода) разбит на PreflightResult.cs (17), MemoryPreflight.cs (60), ImageRunRecorder.cs (80) и новый internal ImageRunWriter.cs (66); создан InternalsVisibleTo.cs (1); ImageRun.cs удалён; код перенесён слово в слово, публичные имена и сигнатуры прежние. Новый тест tests/DanceLab.Capture.Tests/ImageRunWriterTests.cs (122 строки, 5 фактов).
- Прогнано: bash copy_check.sh s24-imagerun t111f8sc6; ошибок сборки 0; все тестовые проекты зелёные, строки Passed!: DanceLab.Core.Tests 902 (Skipped 2), DanceLab.Capture.Tests 62, DanceLab.Voice.Tests 9 (Skipped 1), DanceLab.View.Tests 901.
- Неверно или неточно: нет.
- Пропущено: нет.

