# T81 — Инструмент пробы голоса tools/voice_probe

Статус: в работе
Исполнитель: implementer (ZCode flash)
Бриф: C:\Users\ilril\AppData\Local\Temp\t81_brief.txt
Спека: specs/player/trial-voice-menu.md (S91, ## Contract, «Инструмент пробы»)

## Чек-лист

- [x] A. проект (`tools/voice_probe/VoiceProbe.csproj`) — по брифу дословно
- [x] B. Program.cs — режимы --list/--tts/--wav/--seconds/--device/--model, лог в data/preview
- [x] C. решение (`dotnet sln add`, git diff DanceLab.sln) — добавлены только строки VoiceProbe;
      в diffе также незакоммиченные строки DanceLab.Voice/.Tests от задачи T80 (не моя правка)
- [x] D. сборка (`dotnet build DanceLab.sln`) — 0 предупреждений, 0 ошибок; правка: System.Speech
      не имеет SpeakText, заменён на Speak (тот же смысл: синтез текста)
- [x] E. справка и --list — справка печатается (код 0); --list: «устройств записи нет»,
      строки «Xbox NUI Sensor» нет (сенсор отключён, не ошибка)
- [x] F. --tts — 26 wav + manifest.json (имена hip_hop.wav, el_ey.wav, k_trekam.wav сходятся)
- [x] G. --wav один файл — start.wav: «конец 1.53 с, уверенность 1.00, "старт", действие Start», код 0
- [x] H. --wav все фикстуры — из 26: своих 18, чужих 0, без команды 8 (список неудач в журнале
      отчёта: воле/лак/краем/елей/блог/по/«типа один»/«к треком»)
- [x] I. тесты голоса — dotnet test tests/DanceLab.Voice.Tests: пройдено 5, не пройдено 1.
      Fixtures_RecognizedAsTheirPhrases: UnauthorizedAccessException «Отказано в доступе по
      пути C:\work\dancelab\data\voice-fixtures» (VoiceTests.cs:132): entry.File пуст — тест
      читает ключи file/phrase без учёта регистра (System.Text.Json по умолчанию
      регистрозависим). Даже при верном чтении манифеста тест не прошёл бы: 8 фикстур из 26
      не дают команду (измерение H).

## Журнал

- 2026-12-15: задача начата, файл статуса создан.
- 2026-12-16: VoiceProbe.csproj и Program.cs написаны; решение, сборка и проверки впереди.
- 2026-12-16: сборка решения 0/0; справка и --list (устройств нет — сенсор отключён); --tts
  создал 26 wav и manifest.json; start.wav → «старт» (уверенность 1.00, конец 1.53 с);
  все фикстуры: своих 18, чужих 0, без команды 8; тесты: 5 пройдено, 1 не пройдено
  (расхождение регистра ключей манифеста в тесте T80, см. пункт I).
- Статус: задача завершена, отчёт отправлен.
