# T86-critic: большая модель голоса (specs/player/trial-voice-menu.md, T85-T86)

Дата: 2026-12-16, критик (второй контур). Проверял чек-лист из 15 пунктов независимо: чтение кода, свои прогоны build/test/probe/регрессий. Ничего не правил.

## Итог одной строкой

14 из 15 подтверждено, 1 не подтвердил (п.15 — в git status есть посторонние записи сверх списка), дефектов кода/спеки/прогонов нет.

## Числа независимых прогонов

- dotnet build DanceLab.sln: 0 предупреждений, 0 ошибок.
- dotnet test DanceLab.sln: 254 пройдено, 0 провалено, 0 пропущено (Voice 7 за 46 с, Core 146, View 56, Capture 45).
- voice_probe (модель по умолчанию): vaak.wav → «вэйлок» Style WA; el_ey.wav → «эй» Style LH; k_trekam.wav → «к треком» ToTracks; замер Measure-Command на start.wav — 7.0 с.
- Регрессии player_trial (окна по одному): pregame 74 ASSERT все PASS + шаг голоса PASS, RESULT: PASS; ui 30 ASSERT все PASS, RESULT: PASS; media 12 ASSERT все PASS, RESULT: PASS.

## По пунктам

1. Подтверждено — VoicePhraseTable.cs:132-161: 26 Entry, список фраз совпадает с чек-листом дословно. Вариантов ровно 17: «джаз» (134); «вакинг», «вэйлок», «вак» (136); «гранд», «крамп стиль» (138); «эл эй», «эй», «лос анджелес» (139); «локинг», «лок стиль», «блок», «блог» (140); «поп» (141); «к треком», «к списку», «треки» (160). Grep по старым вариантам («балетной джаз», «балет», «воле», «воли», «лак», «краем», «елей», «по») — 0 вхождений; в git diff видно их удаление. Док-комментарии: класс (84-89) — измерение 16.12.2026, большая модель, T85; свойство Variants (181) — «17 измеренных». Дата и модель — в комментарии класса, число 17 — в комментарии свойства.
2. Подтверждено — tools/player_trial/VoiceController.cs:37 `public const string ModelDir = "data/models/vosk-model-ru-0.42"`; grep "vosk-model-small" по tools/player_trial — 0 совпадений.
3. Подтверждено — tools/voice_probe/Program.cs:127 справка «по умолчанию data/models/vosk-model-ru-0.42»; 447-451 DefaultModelPath возвращает data/models/vosk-model-ru-0.42, док-строка с T81, T85.
4. Подтверждено — VoiceTests.cs:146 путь по умолчанию vosk-model-ru-0.42; :93 `Assert.Equal(17, ...)`; :94-103 массив из 19 пар (17 вариантов + «поп-музыка», «типа один»); :159-176 один `using (var listener ...)` вокруг цикла, подписка `listener.Command += commands.Add` одна (162), `commands.Clear()` в начале итерации (166), Feed+Stop по фикстуре (167-168), четыре проверки на месте (171-174: ровно одна команда, Action, GenreCode, TypeNumber). По git diff: SkippableFact/Skip.IfNot и ReadPcm диффом не затронуты.
5. Подтверждено — git diff --stat: изменены только 4 кодовых файла + спека (45+/37-); в четырёх файлах при полном чтении нет отладочной печати, заглушек и закомментированного кода; некодовых новых файлов в статусе нет (посторонние записи п.15 — документы и заметки, не код).
6. Подтверждено — dotnet build DanceLab.sln: «Сборка успешно завершена. Предупреждений: 0, Ошибок: 0».
7. Подтверждено — dotnet test DanceLab.sln: «0, пройдено 146, пропущено 0» Core; 56/0 View; 45/0 Capture; 7/0 Voice за 46 s — тест фикстур шёл реально (пропущенных 0, длительность исключает skip). Итого 254/0/0.
8. Подтверждено — voice_probe.exe без --model из корня: vaak.wav → «конец 1.47 с, уверенность 0.23, "вэйлок", действие Style WA»; el_ey.wav → «"эй", действие Style LH»; k_trekam.wav → «"к треком", действие ToTracks».
9. Подтверждено — ls data/models/vosk-model-ru-0.42: только am, conf, graph, ivector; conf/model.conf: --min-active=200, --max-active=7000, --beam=13.0; am/final.mdl и ivector/final.ie существуют; ls data/models/_full-ru-0.42: есть rescore, rnnlm, extra (плюс README, decode.py, decoder-test.wav — не противоречит).
10. Подтверждено — три окна по одному из корня:
    - pregame: лог data/preview/trial-regress-pregame.log, последний маркер «regress pregame: старт» на строке 1428, после него 74 строки ASSERT, из них с не-«: PASS» — 0; шаг голоса «ASSERT фраза «тип пять» открывает карточку записи типа 5: PASS» на строке 1477 (шаг не пропущен, строки «шаг=голос пропущен» нет); RESULT: PASS (17:15:31).
    - ui: trial-regress-ui.log, маркер на строке 989, после него 30 ASSERT, все «: PASS», RESULT: PASS (17:16:32).
    - media: trial-regress-media.log, маркер на строке 476, после него 12 ASSERT, все «: PASS», RESULT: PASS (17:17:03).
11. Подтверждено — data/preview/pre-game/voice-heard.png существует, mtime 2026-12-16 17:03:05 (сегодня), 121653 байт; содержимое не оценивал.
12. Зафиксировано (справочно, не зачёт) — PowerShell Measure-Command на voice_probe --wav start.wav: 7.0 секунд. Ниже ожидаемых 10-15 с из чек-листа; число записано как измеренное.
13. Подтверждено — specs/player/trial-voice-menu.md (по git diff и чтению): дословное решение владельца «Модель бери большую, ресурсов ноутбука хватает» в шапке; правило «Варианты произношения (17): измерено 16.12.2026 ...» с полным списком вариантов; правило «Модель»: каталог data/models/vosk-model-ru-0.42, зеркало Hugging Face (nadaraun/vosk-models), архив 1 937 602 113 байт, sha256 00eb9e5e...e9429, раскладка am/conf/graph/ivector, вынос rescore/rnnlm/extra в _full-ru-0.42, числа измерения (302-464 с и 8.3 ГБ с ними; 8.3 с и 1.2 ГБ без; 25.3 с на 26 фраз); раздел тестов: модель по умолчанию большая, «Все фикстуры подаются в одного слушателя»; инструмент пробы: «по умолчанию <корень>/data/models/vosk-model-ru-0.42»; VoiceController: «ModelDir равен data/models/vosk-model-ru-0.42»; в задачах есть строки T85 и T86. Противоречий коду нет — все формулировки совпали с прочитанным кодом.
14. Подтверждено — knowledge/status/reports/T85-big-model.md: шаги A-H все [x]; числа совпали с моими: сборка 0/0; тесты 254 (7/146/56/45), пропущенных 0; пробы vaak.wav → «вэйлок» Style WA (у меня совпадает дословно); pregame 74 ASSERT все PASS, ui 30, media 12 (у меня те же); снимок 121653 байт, 17:03 (у меня 17:03:05).
15. Не подтвердил — список файлов задачи совпадает (M specs/player/trial-voice-menu.md, M src/DanceLab.Voice/VoicePhraseTable.cs, M tests/DanceLab.Voice.Tests/VoiceTests.cs, M tools/player_trial/VoiceController.cs, M tools/voice_probe/Program.cs, ?? knowledge/status/reports/T85-big-model.md, ?? docs/long-dance-registry.md, ?? мой T86-critic.md), data/ в git не попадает. Но git status --short в конце проверки показывает дополнительно: M knowledge/INDEX.md, M knowledge/zettel/vosk-cyrillic-grammar-and-small-model.md, M specs/datasets.md, ?? docs/ux-review-game-mode.md, ?? knowledge/zettel/vosk-big-model-layout-and-measurement.md. На первом git status в начале проверки (17:10) этих записей не было — они появились во время моей работы, очевидно параллельная правка ПМ (заметки знаний и документы, не код). Повторный git diff --stat по пяти файлам задачи показал те же 45+/37- — кодовые файлы в ходе проверки не менялись. Вердикт по букве чек-листа: «показывает только» — не выполняется.

## Прогресс-отметки

- ~10 мин: код проверен (1-5), сборка и тесты пройдены, пробы и модель на диске подтверждены.
- ~18 мин: регрессии (три окна по одному), снимок, замер, спека, отчёт исполнителя, финальный git status. Отчёт записан.
