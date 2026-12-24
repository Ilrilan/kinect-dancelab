# T111f8sc4: разбить src/DanceLab.Voice/VoiceListener.cs на сущности

Дата: 24.12.2026. Копия: C:/work/dancelab-wt/s22-voicelistener. Статус: в работе.

## Перечень сущностей

| Сущность | Обязанность | Члены (строки исходника) | LOC | Зависимости | Файл, тип |
|---|---|---|---|---|---|
| CaptureResampler (internal sealed) | Обработка звука захвата: микс каналов в моно, линейная передискретизация к 16 кГц, кламп + Int16, куски до 6400 байт, уровень (RMS x 4, кламп, не чаще 20/с) | CaptureChunkBytes L28-29; _pending L78-79; _resamplePos L81-82; _resampleStep L84-85; _captureBuffer/_captureFill L87-88; _levelStopwatch/_levelSum/_levelCount L90-92; OnDataAvailable (тело обработки) L312-352; AppendCaptureSample L354-368; RaiseLevel L370-383 | ~90 | System (BitConverter, Math, Stopwatch); колбэки feed (= VoiceListener.Feed) и onLevel (= событие Level) | src/DanceLab.Voice/CaptureResampler.cs |
| VoskResultParser (internal static) | Разбор JSON итога распознавателя: text, уверенность как среднее conf по массиву result; битый JSON: null | HandleResult (часть разбора, до проверки пустого текста) L257-303 | ~50 | System.Text.Json | src/DanceLab.Voice/VoskResultParser.cs |
| Остаток в VoiceListener (public, поверхность прежняя) | Жизненный цикл, устройства, модель, порционный Feed, распознаватель, события | DefaultDevicePart/FeedChunkBytes/TargetRate/BytesPerSec L22-35; Start L94-131; Devices L133-143; ModelPresent L145-150; Feed L152-177; Stop L179-219; Dispose L221-230; EnsureRecognizer L232-245; AcceptFeedChunk L247-255; HandleResult (разбор перенесён, остались события и EndSec) L303-310; OnDataAvailable (оболочка с проверкой _capture) L312-319 | ~176 | NAudio, Vosk, VoicePhraseTable, CaptureResampler, VoskResultParser | src/DanceLab.Voice/VoiceListener.cs |

Решения: CaptureChunkBytes целиком переезжает в CaptureResampler (все три использования — там), приватный const, публичная поверхность не тронута. Start заменяет прямые сбросы на _resampler.Begin(), Stop в finally на _resampler.Reset(); шаг передискретизации _resampler.SetStep(16000/частота устройства). События Level/Heard/Command остаются в VoiceListener, преобразователь получает их колбэками в конструкторе.

## Ход работы

- 24.12.2026: исходник прочитан (289 LOC, счётчик подтверждает), тестов в DanceLab.Voice.Tests до задачи 9 фактов. Файлы созданы.
- 24.12.2026: созданы src/DanceLab.Voice/CaptureResampler.cs, VoskResultParser.cs, InternalsVisibleTo.cs; VoiceListener.cs переписан; тесты CaptureResamplerTests.cs (6 фактов), VoskResultParserTests.cs (7 фактов). Запущена проверка copy_check.sh.
- 24.12.2026: первый прогон: сборка 0 ошибок; View/Capture/Core зелёные; в Voice.Tests 1 провал: ожидание теста Process_HalfRateStep не учитывало кламп 1.5 до 1.0 в AppendCaptureSample (в тесте, не в коде). Ожидание исправлено, перезапуск T111f8sc4b. До задачи в проекте 10 тестов (9 [Fact] + 1 [SkippableFact], он skipped), после первого прогона 23.
- 24.12.2026: перезапуск T111f8sc4b: сборка без ошибок и предупреждений, все четыре тестовых проекта зелёные. Задача готова.

## Сделано

Сущности и файлы:

- src/DanceLab.Voice/CaptureResampler.cs, internal sealed CaptureResampler: обработка звука захвата NAudio (микс каналов в моно, линейная передискретизация к 16 кГц, кламп и Int16, куски до 6400 байт, уровень RMS x 4 с клампом и троттлингом 20/с). Код из OnDataAvailable/AppendCaptureSample/RaiseLevel перенесён слово в слово; подача в распознаватель и событие Level идут колбэками конструктора; Begin/Reset/SetStep соответствуют прежним сбросам в Start и Stop. const CaptureChunkBytes переехал целиком (все использования были там).
- src/DanceLab.Voice/VoskResultParser.cs, internal static VoskResultParser: разбор JSON итога Vosk (text, уверенность как среднее conf); битый JSON даёт null.
- src/DanceLab.Voice/InternalsVisibleTo.cs: InternalsVisibleTo("DanceLab.Voice.Tests") по образцу CoreTestsVisibility.cs.
- src/DanceLab.Voice/VoiceListener.cs переписан: публичная и внутренняя поверхность прежняя (Start, Stop, Dispose, Feed, Devices, ModelPresent, DefaultDevicePart, события), код перенесён слово в слово, менялись только обращения к перенесённым членам (_resampler.Begin/Reset/SetStep/Process, VoskResultParser.TryParse).

Размеры (LOC, счётчик locfile.cjs):

| Файл | До | После |
|---|---|---|
| src/DanceLab.Voice/VoiceListener.cs | 289 | 185 |
| src/DanceLab.Voice/CaptureResampler.cs | нет | 103 |
| src/DanceLab.Voice/VoskResultParser.cs | нет | 47 |
| src/DanceLab.Voice/InternalsVisibleTo.cs | нет | 2 |
| tests/DanceLab.Voice.Tests/VoiceTests.cs | 350 | 350 (не менялся) |

Новые тесты: tests/DanceLab.Voice.Tests/CaptureResamplerTests.cs (6 фактов), VoskResultParserTests.cs (7 фактов), всего +13. Число тестов DanceLab.Voice.Tests: до 10 (9 [Fact] + 1 [SkippableFact]), после 23: рост ровно на 13 новых фактов; прежние факты не менялись.

Прогон copy_check.sh (метка T111f8sc4b): сборка без ошибок и предупреждений (grep error = 0, build exit 0):

- Passed!  - Failed: 0, Passed: 840, Skipped: 2, Total: 842 - DanceLab.Core.Tests.dll
- Passed!  - Failed: 0, Passed: 57, Skipped: 0, Total: 57 - DanceLab.Capture.Tests.dll
- Passed!  - Failed: 0, Passed: 22, Skipped: 1, Total: 23 - DanceLab.Voice.Tests.dll
- Passed!  - Failed: 0, Passed: 901, Skipped: 0, Total: 901 - DanceLab.View.Tests.dll

## Неверно или неточно

- VoiceListener.cs после дробления 185 LOC: в пределах правила владельца (до 200), но выше идеала 80-180. Остались связанные на _gate/_model/_recognizer жизненный цикл, устройства, модель, порционный Feed, распознаватель и события; вынос следующей части (порционный Feed или EnsureRecognizer) требует передачи модели и обработчиков событий в новый тип без выигрыша в связности, поэтому не стал дробить дальше.
- Первый прогон проверки провалился по одному факту: неверное ожидание в моём новом тесте (не учёл кламп 1.5 до 1.0), исправлено ожидание теста, код сущностей не менялся.

## Пропущено

Нет.
