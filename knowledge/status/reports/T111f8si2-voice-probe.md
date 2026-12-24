# T111f8si2: tools/voice_probe/Program.cs, шаг второй (пробы и режимы проверки и прослушивания)

Дата: 24.12.2026
Копия: C:/work/dancelab-wt/s52-voice2

## План

- Вынести три типа: FixtureSynthesizer, FixtureChecker, MicrophoneListener (internal static).
- Снять мёртвое поле StateLock, поправить отступ строк 282-283.
- Program.cs: не длиннее 200 строк кода.
- Тесты в tests/DanceLab.View.Tests/.

## Ход работы

### Инвентаризация Program.cs (до 382 строк кода, замерено счётчиком)

| Сущность | Обязанность | Члены (строки файла) | LOC | Зависит от | Новый путь и тип |
|---|---|---|---|---|---|
| Main | разбор аргументов, вызов режимов | Main (32-124) | ~90 | FindRoot, OpenLog, Line, все режимы, VoiceListener.DefaultDevicePart | остаётся в Program |
| PrintHelp, ListDevices | справка, устройства | (126-152) | ~25 | Line, VoiceListener.Devices | остаётся в Program |
| Синтез фикстур | WAV фраз + манифест | SynthesizeFixtures (159), ManifestEntry (199), SynthesizeNewFixtures (213) | ~80 | SpeechSynthesizer, VoicePhraseTable, PhraseTransliterator, Line | tools/voice_probe/FixtureSynthesizer.cs, internal static |
| Проверка фикстур | WAV из манифеста в слушатель, итог N из M | CheckFixtures (258) | ~60 | VoiceListener, WavReader, VoicePhraseTable.Parse, ManifestEntry, DefaultModelPath, Line | tools/voice_probe/FixtureChecker.cs, internal static |
| Прослушивание | распознавание файла и микрофона | RecognizeFile (328), ListenMicrophone (367), OnLevel (395), LevelClock (30) | ~70 | VoiceListener, WavReader, PendingPrintBuffer, DefaultModelPath, Line | tools/voice_probe/MicrophoneListener.cs, internal static |
| DefaultModelPath | каталог модели по умолчанию | (404) | 3 | Path, Directory | остаётся в Program, private -> internal: им пользуются и проверка, и оба режима прослушивания |
| FindRoot, OpenLog, Line | корень, лог, печать | (410-442) | ~25 | _log, WriteLock | остаётся в Program |

StateLock (24): мёртвое поле, читателей нет (grep по копии: только объявление). Отступ строк 282-283 поправлен при переносе в FixtureChecker.

### Сделанные правки

- tools/voice_probe/FixtureSynthesizer.cs: новый internal static класс, SynthesizeFixtures, SynthesizeNewFixtures, вложенный internal sealed ManifestEntry; печать через Action<string>.
- tools/voice_probe/FixtureChecker.cs: новый internal static класс, CheckFixtures; манифест читается как FixtureSynthesizer.ManifestEntry, модель через Program.DefaultModelPath.
- tools/voice_probe/MicrophoneListener.cs: новый internal static класс, RecognizeFile, ListenMicrophone, OnLevel, поле LevelClock; OnLevel подписывается лямбдой (level => OnLevel(level, line)), событие VoiceListener.Level имеет тип Action<double>.
- tools/voice_probe/Program.cs: сняты StateLock и LevelClock, убраны перенесённые члены, вызовы режимов идут в новые классы с аргументом Line, usings сокращены до используемых; DefaultModelPath остался в Program (им пользуются и проверка, и оба режима прослушивания), доступность private -> internal.
- tests/DanceLab.View.Tests/FixtureSynthesizerTests.cs: 5 фактов (имена ключей манифеста, разбор ручного манифеста, круг списка, пустые значения по умолчанию, DefaultModelPath).

### Размеры (счётчик locfile, строк кода)

| Файл | До | После |
|---|---|---|
| tools/voice_probe/Program.cs | 382 | 159 |
| tools/voice_probe/FixtureSynthesizer.cs | нет | 98 |
| tools/voice_probe/FixtureChecker.cs | нет | 77 |
| tools/voice_probe/MicrophoneListener.cs | нет | 79 |
| tests/DanceLab.View.Tests/FixtureSynthesizerTests.cs | нет | 63 |

### Проверка

copy_check s52-voice2 f8si2: сборка и все тесты зелёные, test exit 0, build exit 0.

- Passed! Core 984 (ожидалось 984), Capture 93 (93), Voice 23 (23), View 1333 (1328 + 5 новых фактов).
- Отказов 0.

## Отчёт

### Сделано

- Вынесены три типа из tools/voice_probe/Program.cs, код перенесён слово в слово, отличия только в разрешённых местах (using, объявления, печать через Action<string> вместо Program.Line, вызовы Program.DefaultModelPath):
  - FixtureSynthesizer (internal static, tools/voice_probe/FixtureSynthesizer.cs): SynthesizeFixtures, SynthesizeNewFixtures, вложенный internal sealed ManifestEntry; 98 строк кода.
  - FixtureChecker (internal static, tools/voice_probe/FixtureChecker.cs): CheckFixtures; 77 строк кода.
  - MicrophoneListener (internal static, tools/voice_probe/MicrophoneListener.cs): RecognizeFile, ListenMicrophone, OnLevel, поле LevelClock; 79 строк кода. OnLevel подписывается лямбдой level => OnLevel(level, line), так как делегату печати нужен параметр (событие Level имеет тип Action<double>).
- Program.cs: 382 -> 159 строк кода. Остались Main, PrintHelp, ListDevices, FindRoot, OpenLog, Line, поля _log и WriteLock. DefaultModelPath остался в Program: по коду им пользуются и проверка, и оба режима прослушивания (по правилу частного брифа он не переезжает с проверкой), доступность private -> internal.
- StateLock снят: grep по всей копии нашёл только объявление, читателей нет. Сбитый отступ строк 282-283 (по 20 пробелов вместо 24) исправлен в переносе.
- Тесты tests/DanceLab.View.Tests/FixtureSynthesizerTests.cs: 5 фактов по чистой поверхности (контракт JSON манифеста ManifestEntry: имена ключей, разбор ручного манифеста, круг списка, значения по умолчанию; Program.DefaultModelPath). Файл 63 строки кода.
- Числа тестов: Core 984, Capture 93, Voice 23 (без изменений); View было 1328, стало 1333 (ровно +5 новых фактов).
- Проверка copy_check s52-voice2 f8si2: Passed! по всем четырём проектам, Failed: 0, build exit 0, test exit 0 (предупреждений нет, в проекте они считаются ошибками).

### Неверно или неточно

- Subscription OnLevel: слово в слово не сохраняется (listener.Level += OnLevel), заменено на лямбду с тем же телом и поведением: единственный способ передать делегат печати в обработчик события. Записано в отчёте.
- DefaultModelPath перешёл из private в internal в Program: требуется обоим новым типам, разрешено общим брифом (внутренние члены как способ доступа к бывшим приватным).

### Пропущено

- Нет: для FixtureChecker и MicrophoneListener тестов не создано, чистой поверхности без файлов проб, модели и устройств у них нет (пустых тестов не добавлял, как требует частный бриф).

