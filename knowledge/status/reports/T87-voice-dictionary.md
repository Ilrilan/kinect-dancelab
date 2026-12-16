# T87 — словарь голоса по единому словарю действий

статус: готово

Задача: словарь VoicePhraseTable под единый словарь действий (убрать Done,
пересборка основных фраз/вариантов), тесты под 25/26, два места в MainWindow.cs
(pregame-фикстура tip_pyat.wav → новая основная фраза «связка пять»), пересборка
фикстур data/voice-fixtures (25 WAV + manifest.json).

Ход работы:
- прочитан бриф, файл статуса создан
- прочитаны VoicePhraseTable.cs (сейчас 26 команд, 17 вариантов, есть Done), VoiceTests.cs,
  спека trial-labels.md разделы 1 и 6, два места MainWindow.cs (OnVoiceCommand, шаг 1g на строке 4719)
- фикстуры data/voice-fixtures: 29 wav (26 в манифесте + старые balet.wav, pop.wav, tip_shest.wav)
- поиск по tools/ и tests/: старые имена wav-файлов встречаются только как tip_pyat.wav в MainWindow.cs:4719
- voice_probe: имена файлов = транслитерация фразы, манифест = пары файл-фраза в порядке словаря
- правки сделаны: VoicePhraseTable.cs (без Done, 25 фраз/26 вариантов, док-комментарии),
  VoiceTests.cs (таблица 25 случаев, счётчики 25/26, явные проверки «дальше»→Resume/«продолжить»
  и «заново»→Restart/«сначала»), MainWindow.cs ровно два места (ветка Done убрана из OnVoiceCommand,
  шаг 1g читает имя фикстуры «связка пять» из manifest.json)
- dotnet build DanceLab.sln: 0 ошибок, 0 предупреждений
- dotnet test DanceLab.sln до пересборки фикстур: Voice 1 падение (Fixtures_RecognizedAsTheirPhrases,
  старый манифест с «готово») — ожидаемо; Core 146, View 56, Capture 45 прошли
- фикстуры пересобраны: удалены все wav и manifest.json, voice_probe --tts создал 25 wav
  (svyazka_*.wav, vybrat_profil.wav, prodolzhit.wav, snachala.wav; старых имён нет) + manifest.json
- dotnet test DanceLab.sln после пересборки: всё прошло — Core 146, View 56, Capture 45, Voice 7
  (фикстуры 25 из 25 узнаны)
- регрессия pregame: RESULT: PASS, ASSERT PASS 74 из 74, ASSERT FAIL 0;
  шаг голоса «фраза „связка пять“ открывает карточку записи связки 5» — PASS

Итог.

Сделано по пунктам брифа:
1. VoicePhraseTable.cs: убраны VoiceAction.Done и запись «готово»; «выбрать профиль» (вариант
   «профиль»); «связка ноль»…«связка пять» с вариантами «тип ноль»…«тип пять», TypeNumber 0..5 те же;
   «продолжить» (вариант «дальше»); «сначала» (вариант «заново»); остальные записи и порядок не тронуты;
   25 основных фраз и 26 вариантов; док-комментарии класса и Variants обновлены («25 команд»,
   «26 измеренных»); нормализация «типа » → «тип » оставлена.
2. VoiceTests.cs: таблица DictionaryCases под новый словарь (25 случаев); проверки 25 и 26;
   ссылок на VoiceAction.Done нет; добавлены явные проверки: «дальше» → Resume с Text «продолжить»,
   «заново» → Restart с Text «сначала»; «старт и дальше» не команда — проверка осталась;
   тесты CaseAndSpaces («связка   пять» с пробелами) и VariantsMapToTheirCommand (полный новый
   список вариантов, включая «типа один» на нормализацию) не ослаблены.
3. MainWindow.cs, ровно два места: в OnVoiceCommand убрана ветка `case VoiceAction.Done when profile:`
   (профили закрывает только `case VoiceAction.Back when profile:`); шаг регрессии pregame (бывший
   tip_pyat.wav) теперь берёт имя файла основной фразы «связка пять» из data/voice-fixtures/manifest.json,
   смысл проверки не менялся — фраза открывает карточку записи выбранного стиля со связкой 5.
4. Фикстуры: поиском подтверждено, что старые имена wav в tools/ и tests/ нигде не записаны, кроме
   tip_pyat.wav; удалены все *.wav и manifest.json (29 файлов, включая лишние balet.wav, pop.wav,
   tip_shest.wav), пересобрано voice_probe --tts: 25 wav + manifest.json, старых имён нет;
   фикстура «связка пять» = svyazka_pyat.wav.

Числа проверок:
- dotnet build DanceLab.sln: 0 ошибок, 0 предупреждений.
- dotnet test DanceLab.sln: Core.Tests 146/146, View.Tests 56/56, Capture.Tests 45/45,
  Voice.Tests 7/7 (включая Fixtures_RecognizedAsTheirPhrases: 25 фикстур из 25 узнаны), все прошли.
- Регрессия tools/player_trial --ui game --regress pregame --seq gLO_sBM_cAll_d14_mLO5_ch01
  --no-sensor: код выхода 0; в data/preview/trial-regress-pregame.log после последней строки
  «regress pregame: старт» (строка 1511, прогон 18:49:59) ASSERT PASS = 74 (ожидалось 74),
  ASSERT FAIL = 0, RESULT: PASS. Шаг голоса прошёл (фраза «связка пять» открыла карточку связки 5).

Изменённые файлы:
- src/DanceLab.Voice/VoicePhraseTable.cs
- tests/DanceLab.Voice.Tests/VoiceTests.cs
- tools/player_trial/MainWindow.cs (два места)
- data/voice-fixtures/ (вне git: 25 wav + manifest.json пересобраны)

Не подтвердилось / особенности:
- Журнал регрессии на деле в UTF-8, а не в 1251, как сказано в брифе: байты «старт» в строке старта
  d181 d182 d0b0 d180 d182 (UTF-8). Числа (ASSERT, RESULT) ASCII, подсчёт надёжный; по кракозябрам
  выводов не делал.
- Комментарий над связками в VoicePhraseTable.cs поправлен со «номера типов» на «номера связок» —
  он стоит над правлеными записями, оставлять старую формулировку было бы неверно.
