# T80: библиотека распознавания голоса DanceLab.Voice

Статус: завершена
Исполнитель: implementer (flash)
Бриф: C:\Users\ilril\AppData\Local\Temp\t80_brief.txt
Спека: specs/player/trial-voice-menu.md, ## Contract → «Библиотека распознавания»

## Пункты

- [x] A. проекты в решении (DanceLab.Voice, DanceLab.Voice.Tests, dotnet sln add)
- [x] B. VoicePhraseTable
- [x] C. VoiceListener
- [x] D. тесты
- [x] E. сборка (dotnet build DanceLab.sln): 0 предупреждений, 0 ошибок
- [x] F. тесты голоса (dotnet test tests/DanceLab.Voice.Tests): 5 пройдено, 1 пропущен (фикстур нет), 0 провалено
- [x] G. тесты Core (dotnet test tests/DanceLab.Core.Tests): 145/145
- [x] H. libvosk в выходном каталоге (tests/DanceLab.Voice.Tests/bin/x64/Debug/net48/libvosk.dll, рядом libgcc_s_seh-1, libstdc++-6, libwinpthread-1)

## Ход работы

- Прочитаны бриф, спека (## Contract, «Библиотека распознавания»), образец стиля
  GestureTracker.cs, Directory.Build.props (net48 наследует x64, nullable,
  предупреждения=ошибки).
- Рефлексия Vosk.dll 0.3.38: `Vosk.Vosk.SetLogLevel(Int32)` — перечисления
  LogLevel в сборке НЕТ (по брифу передаю целое -1); `VoskRecognizer(Model, Single,
  string)` — double-константа 16000.0 в C# 10 не преобразуется, скомпилировалось
  с литералом 16000.0f; Result/FinalResult декодируются UTF-8 кастомным хелпером.
- data/models/vosk-model-small-ru-0.22: am/final.mdl и ivector/final.ie на месте.
  data/voice-fixtures/manifest.json: отсутствует (файл создаёт T81 voice_probe) —
  тест Fixtures_RecognizedAsTheirPhrases показан как пропущенный (SkippableFact).
- dotnet sln add: диф DanceLab.sln — только два новых проекта, конфигурации,
  вложение в папки src и tests.
- Первая сборка: 2 ошибки CS1503 (double→float, string→SpkModel: выбор
  перегрузки) — исправлено литералом 16000.0f (правка из брифа: минимально под
  реальный API пакета).
- Живой прогон вне репозитория (временный exe): ACP=1251; грамматика строкой
  через пакет приходит в libvosk искажённой: «Ignoring word missing in
  vocabulary: 'срыхЄ'» на каждую фразу (старт→срыхЄ и т.д.). Исполнителю
  совпало с независимой проверкой ПМ.
- Поправка ПМ (в ходе задачи): распознаватель без грамматики —
  `new VoskRecognizer(model, 16000.0f)` + `SetWords(true)`; фразы словаря
  отбирает `VoicePhraseTable.Parse` по итоговому тексту. Внесено в
  VoiceListener.EnsureRecognizer; комментарий в коде объясняет, почему без
  грамматики.
- Повторный прогон после правки: сборка 0/0, тесты голоса 5/1 пропущен/0,
  Core 145/145; лог искажённых слов исчез, JSON итога разбирается (временный exe
  с binding redirect), тишина не даёт событий. Распознавание живой речи без
  грамматики подтверждал ПМ («старт» синтезированным голосом узнаётся).
- Передискретизация захвата: буквальное прочтение брифа («целые позиции i от
  pos до pos+n-1») даёт неверную частоту выхода для устройств не 16 кГц;
  реализован стандартный линейный передискретизатор: позиция следующего
  выходного отсчёта хранится между вызовами, шаг 16000/частота устройства,
  интерполяция между соседними отсчётами, прежний отсчёт остаётся соседом.
- Мои файлы: src/DanceLab.Voice/{csproj, VoicePhraseTable.cs, VoiceListener.cs},
  tests/DanceLab.Voice.Tests/{csproj, VoiceTests.cs}, DanceLab.sln (dotnet sln add).
  Спеку и другие файлы не трогал (правка спеки в дереве — правка ПМ).

## Отклонения от брифа (реальный API пакета)

1. `Vosk.Vosk.SetLogLevel(...)`: перечисления LogLevel в пакете нет, метод
   принимает Int32 — передан -1 (случай, предусмотренный брифом).
2. `VoskRecognizer(model, 16000.0, grammarJson)`: параметр частоты Single,
   double-константа в C# 10 не проходит — литерал 16000.0f.
3. Грамматика JSON не собирается и не передаётся (поправка ПМ от 15.12.2026,
   подтверждена моим прогоном: ANSI-маршалинг cp1251 искажает кириллицу);
   распознаватель `new VoskRecognizer(model, 16000.0f)` без грамматики,
   `SetWords(true)` после создания (метод есть в пакете, сигнатура Boolean).
4. Передискретизация: стандартная схема с позицией на выходной отсчёт
   (см. ход работы) вместо буквального «целые позиции i».
