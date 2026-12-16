# T85: большая модель голоса

Статус: в работе (исполнитель, 2026-12-16)
Бюджет: 25 минут. Спека не трогается, фикстуры data/voice-fixtures не пересоздаются.

Шаги:
- [x] A. Правка 1: src/DanceLab.Voice/VoicePhraseTable.cs (записи словаря, 2 док-комментария)
- [x] B. Правка 2: tools/player_trial/VoiceController.cs (ModelDir на vosk-model-ru-0.42)
- [x] C. Правка 3: tools/voice_probe/Program.cs (справка и DefaultModelPath)
- [x] D. Правка 4: tests/DanceLab.Voice.Tests/VoiceTests.cs (modelDir, 17 вариантов, 19 пар, один слушатель)
- [x] E. dotnet build DanceLab.sln — ОК: 0 предупреждений, 0 ошибок (12.9 с)
- [x] F. dotnet test DanceLab.sln — ОК: пройдено 254 (Voice 7, Core 146, View 56, Capture 45), провалено 0, пропущено 0. Тест фикстур голоса прошёл реально (24 с), пропущенных 0.
- [x] G. Пробы voice_probe (модель по умолчанию): vaak.wav -> «вэйлок», действие Style WA (сходится); tip_pyat.wav -> «тип пять», действие OpenType тип 5 (сходится)
- [x] H. Регрессии player_trial (окна по одному, ввод не трогался):
      - pregame: RESULT: PASS, 74 строк ASSERT после последнего маркера «regress pregame: старт» (17:01:36), все PASS (0 не-PASS)
      - ui: RESULT: PASS, 30 ASSERT (после маркера 17:02:18), все PASS
      - media: RESULT: PASS, 12 ASSERT (после маркера 17:02:32), все PASS
      - снимок: data/preview/pre-game/voice-heard.png создан, 121653 байт (17:03); содержимое не смотрел

Итог: все шаги A-H выполнены, расхождения с ожиданиями брифа нет.
Статус: завершено 2026-12-16.
