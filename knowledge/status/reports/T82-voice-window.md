# T82: голосовые команды в player_trial

Статус: завершена (2026-12-16, ~18 мин)

Пункты:
- [x] A. PreGameChrome (часть 1: поля, конструктор, SetBreadcrumbs, SetLevelFilter/RecordOfType/SetVoice)
- [x] B. GameChrome (часть 2: _voicePill, ShowVoicePhrase)
- [x] C. VoiceController (часть 3: новый файл целиком)
- [x] D. MainWindow (часть 4: поле, конструктор, клавиша V, UpdateVoice в OnTick, voice-heard, методы, using, шаг регрессии)
- [x] E. Program.cs и csproj (части 5 и 6)
- [x] F. VoiceListener (часть 7: _gate, Start, Devices, Feed, Stop, HandleResult)
- [x] G. словарь и тесты (часть 8: VoicePhraseTable целиком по 8а, тесты Б1-Б5)
- [x] H. фикстуры (26 файлов + манифест перегенерированы --tts; старые balet.wav, pop.wav остались)
- [x] I. сборка и тесты (сборка 0/0; Core 145, View 56, Capture 45; Voice 6 из 7)
- [x] J. регрессии (ui PASS, media PASS; pregame FAIL на голосовом шаге: 73 PASS + 1 FAIL)
- [x] K. снимки (3 файла созданы; voice-heard.png байт-в-байт совпал с library.png)

## Итоги проверок

1. dotnet build DanceLab.sln: 0 предупреждений, 0 ошибок.
2. voice_probe --tts data/voice-fixtures: создано 26 файлов, манифест; balet.wav и pop.wav остались.
3. dotnet test DanceLab.sln: Core 145, View 56, Capture 45 — все пройдены; Voice 6 из 7:
   Fixtures_RecognizedAsTheirPhrases упал на el_ey.wav («эль эй», пришло 0 команд);
   воспроизвелось при повторе. voice_probe --wav data/voice-fixtures/el_ey.wav:
   «конец 1.34 с, уверенность 0.68, "елей", действие Style LH» — вариант из словаря.
4. Регрессия pregame: шаг голоса НЕ пропущен (модель и фикстура есть), но команда не дошла:
   ASSERT «фраза «тип пять» открывает карточку записи типа 5»: FAIL (screen=Library,
   cardSeq=, genre=LO); RESULT: FAIL; счёт 74 ASSERT: 73 PASS + 1 FAIL.
   voice_probe --wav data/voice-fixtures/tip_pyat.wav: «конец 1.53 с, уверенность 1.00,
   "тип пять", действие OpenType тип 4» — вне окна распознавание работает; внутри
   player_trial команда не пришла за 3 с (последующий шаг 2 OpenRecord работает нормально).
5. --regress ui: RESULT: PASS.
6. --regress media: RESULT: PASS.
7. Снимки: voice-heard.png 121674, library.png 121674 (md5 совпадают: 1c62a4e4...),
   record.png 114076. Совпадение voice-heard с library: состояние «услышал: старт»
   в снимке не видно — вероятная причина: первый тик UpdateVoice → SetAllowed →
   StatusChanged → OnVoiceStatusChanged перезаписывает текст на «нет микрофона».

## Не подтверждено

- Голосовая команда не доходит до окна ни в тесте фикстур (el_ey.wav), ни в регрессии
  pregame (tip_pyat.wav), хотя тот же файл в voice_probe --wav распознаётся и даёт
  команду. Код перенесён дословно; причина не установлена, правки сверх брифа не делались.

## T82b (правки первого контура)

- [x] A. номера типов (VoicePhraseTable.cs: тип ноль..тип пять, «тип шесть» удалена)
- [x] B. тест без заголовка WAV (VoiceTests.cs: ReadPcm, данные chunk data)
- [x] C. заморозка индикатора (MainWindow.cs: voiceFrozen, гвард в UpdateVoice, установка в voice-heard)
- [x] D. фикстуры (--tts: 26 файлов + манифест, tip_nol.wav создан, tip_shest.wav остался, всего 29 wav)
- [x] E. сборка и тесты (сборка 0/0; Core 145, View 56, Capture 45; Voice 6 из 7: PhraseTable_CaseAndSpacesDoNotMatter Assert.Equal(4, TypeNumber) на строке 85 — правки брифа строку не трогают, «тип пять» теперь 5; тест фикстур прошёл реально за 2 мин)
- [x] F. регрессии (pregame: 74 ASSERT PASS + 0 FAIL, RESULT: PASS, шаг «тип пять»→тип 5 PASS; ui PASS; media PASS)
- [x] G. снимки (voice-heard.png 121766, library.png 121674 — размеры разные, совпадения байт-в-байт больше нет)


## Итоги T82b (2026-12-16, ~12 мин)

- Правки по t82b_fix.txt дословно: VoicePhraseTable.cs (тип ноль..тип пять),
  VoiceTests.cs (DictionaryCases + ReadPcm без заголовка WAV), MainWindow.cs
  (voiceFrozen: поле, гвард в UpdateVoice, установка в voice-heard).
- Проверки: сборка 0/0; voice_probe --tts 26 файлов + манифест (tip_nol.wav есть,
  tip_shest.wav остался вне манифеста); pregame RESULT: PASS, 74 ASSERT PASS,
  0 FAIL, «фраза «тип пять» открывает карточку записи типа 5» PASS
  (screen=Record, cardSeq=gLO_sBM_cAll_d14_mLO5_ch01, genre=LO); ui PASS; media PASS.
- Снимки: voice-heard.png 121766, library.png 121674 — разные, дефект T82 «снимок
  совпадал с library» устранён.
- Voice 6 из 7: упал PhraseTable_CaseAndSpacesDoNotMatter, Assert.Equal(4,
  spacedType.TypeNumber) на VoiceTests.cs:85 (ожидается 4, фактически 5).
  Файл правки t82b_fix.txt строку 85 не меняет («тип пять» оставался со старым
  числом 4 из нумерации до правки), править её не имел права — за пределами
  частей 1-3. Тест фикстур Fixtures_RecognizedAsTheirPhrases прошёл реально
  (2 мин, 0 пропущено). В dotnet test DanceLab.sln те же числа: Core 145,
  View 56, Capture 45, Voice 6 из 7, код возврата 1.
