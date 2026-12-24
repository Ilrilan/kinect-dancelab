# T111f8si1: tools/voice_probe/Program.cs, шаг первый (чтение звука, имена файлов, буфер печати)

Дата: 24.12.2026
Копия: C:/work/dancelab-wt/s51-voice (ветка s51-voice)

## Ход работы

- Старт: прочитать брифы, создать отчёт (этот файл).
- Замер исходника: Program.cs = 551 строк кода (счётчик), 632 физические строки.
- Program.cs прочитан целиком; Internal static class VoiceProbe.Program, все члены статические;
  хелперы Line/FindRoot/OpenLog/DefaultModelPath в конце файла (590-629).

## Перечень сущностей Program.cs (до разбиения)

| Сущность | Обязанность | Члены (физ. строки) | Строк кода | Зависимости | Новый файл / тип |
|---|---|---|---|---|---|
| Чтение звука | Ручной разбор WAV: RIFF/WAVE, chunk fmt (PCM 1, моно, 16000 Гц, 16 бит), данные из data | ReadWavPcm16kMono (465-528) | ~63 | File, Encoding | tools/voice_probe/WavReader.cs, internal static WavReader |
| Имена файлов | Имя файла из фразы: латиница, пробел в _, прочее пропускается | Transliterate (531-546), TransliterateLetter (549-588) | ~56 | StringBuilder | tools/voice_probe/PhraseTransliterator.cs, internal static PhraseTransliterator |
| Буфер печати | Пара Heard/Command: фраза ждёт команду, печать при Command, следующей фразе или конце | поля _pendingText/_pendingConfidence/_pendingCommand (32-34), OnHeard (399-408), OnCommand (410-417), FlushPending (419-450) | ~48 | VoiceCommand, CultureInfo, делегат печати (бывший Line) | tools/voice_probe/PendingPrintBuffer.cs, internal sealed PendingPrintBuffer |

Остаётся в Program.cs: Main (39-131), PrintHelp, ListDevices, SynthesizeFixtures,
ManifestEntry, SynthesizeNewFixtures, CheckFixtures, RecognizeFile, ListenMicrophone,
OnLevel (452-459), DefaultModelPath, FindRoot, OpenLog, Line. Цель: не длиннее ~380 строк кода.

- Созданы файлы: WavReader.cs, PhraseTransliterator.cs, PendingPrintBuffer.cs (код перенесён
  слово в слово; в буфере StateLock стал полем экземпляра _stateLock, Line передаётся делегатом
  Action<string> через конструктор). Program.cs: вызовы переведены на новые типы
  (WavReader.ReadWavPcm16kMono, PhraseTransliterator.Transliterate, локальный
  new PendingPrintBuffer(Line) в RecognizeFile и ListenMicrophone); перенесённые члены удалены.
- Созданы тесты: PhraseTransliteratorTests.cs (6 фактов), PendingPrintBufferTests.cs (5 фактов),
  WavReaderTests.cs (5 фактов, WAV собирается в памяти и пишется во временный файл).
  csproj тестов уже ссылается на VoiceProbe.csproj (сделано предыдущим шагом цепочки),
  правки csproj не потребовались.
- Замер после: Program.cs 382, WavReader.cs 71, PhraseTransliterator.cs 63, PendingPrintBuffer.cs 67.
- Запуск проверки: bash /c/work/dancelab/.pm/copy_check.sh s51-voice f8si1.
- Первый прогон: build exit 1, ошибка CS0103 в WavReader.cs (BitConverter, Buffer без
  using System;). Исправлено: добавлен using System;. Второй прогон зелёный.

## Итог

Таблица размеров (строки кода, счётчик locfile), до и после:

| Файл | До | После |
|---|---|---|
| tools/voice_probe/Program.cs | 551 | 382 |
| tools/voice_probe/WavReader.cs | - | 72 |
| tools/voice_probe/PhraseTransliterator.cs | - | 63 |
| tools/voice_probe/PendingPrintBuffer.cs | - | 67 |
| tests/DanceLab.View.Tests/PhraseTransliteratorTests.cs | - | 41 |
| tests/DanceLab.View.Tests/PendingPrintBufferTests.cs | - | 69 |
| tests/DanceLab.View.Tests/WavReaderTests.cs | - | 131 |

Новые тесты: PhraseTransliteratorTests 6 фактов, PendingPrintBufferTests 5 фактов,
WavReaderTests 5 фактов (итого 16).

Числа тестов до и после (прогон f8si1): Core 984 (982 passed, 2 skipped), Capture 93,
Voice 23 (22 passed, 1 skipped), View 1296 = 1280 + 16 новых фактов, отказов 0.
Строки проверки: `Passed!  - Failed:     0, Passed:   982, Skipped:     2, Total:   984, Duration: 2 s - DanceLab.Core.Tests.dll (net48)`;
`Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93, Duration: 8 s - DanceLab.Capture.Tests.dll (net48)`;
`Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23, Duration: 286 ms - DanceLab.Voice.Tests.dll (net48)`;
`Passed!  - Failed:     0, Passed:  1296, Skipped:     0, Total:  1296, Duration: 13 s - DanceLab.View.Tests.dll (net48)`;
`test exit 0`, `build exit 0`.

## Сделано

- Из Program.cs (voice_probe) вынесены три сущности, по одной в файл, код перенесён слово в слово:
  WavReader.cs (internal static, ReadWavPcm16kMono), PhraseTransliterator.cs (internal static,
  Transliterate + приватная TransliterateLetter), PendingPrintBuffer.cs (internal sealed, поля
  _pendingText/_pendingConfidence/_pendingCommand, OnHeard, OnCommand, FlushPending; печать через
  делегат Action<string>, передаваемый в конструкторе, StateLock стал полем экземпляра).
- Program.cs: публичная поверхность не менялась, правлены только обращения (префиксы новых типов,
  локальный new PendingPrintBuffer(Line) в RecognizeFile и ListenMicrophone). Main и поведение
  командной строки не менялись. Точка осталась 382 строки кода (цель ~380).
- Тесты: три новых файла в tests/DanceLab.View.Tests/, 16 фактов, без устройств и без модели.

## Неверно или неточно

- Первый прогон сборки упал (CS0103: BitConverter, Buffer в WavReader.cs): при переносе не был
  добавлен using System;, который в исходном файле давал Program.cs. Исправлено, второй прогон зелёный.
- Program.cs после шага 382 строки кода против целевого «примерно 380»: остальные методы
  (синтез фикстур, режимы проверки и прослушивания) по брифу выносятся следующими шагами цепочки.

## Пропущено

- Нет.
