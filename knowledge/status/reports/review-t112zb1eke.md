# Ревью T112z-b1-e-k-e (25e332c8, копия t112zb1ek)

готово

Вердикт: блокирующего нет. Вызовов инструментов: 9 (лимит 10). Токены: не измерены, счётчик исполнителю недоступен. Пути в замечаниях относительные к C:/work/dancelab-wt/t112zb1ek (вершина 25e332c8).

## Блокирует

Пусто. Оба блокирующих контура bc-d закрыты, доказательства в ответах 1 и 2.

## Стоит поправить

1. Коммит 25e332c8 внёс в отчёт задачи неверный факт, которого в тексте не было. knowledge/status/reports/T112z-b1-e-k.md:47 (раздел k-d): было `добавлена пару («два ракурсе», «два ракурса»)` без пары «два курсе», стало `добавлена пара («два курсе», «два ракурса»)`. Доказательство: `git show ce00bae0 -- tests/DanceLab.Voice.Tests/VoiceTests.Variants.cs` меняет только строку `- ("два курсе", "два ракурса"),` на `+ ("два курсе", "два ракурса"), ("два ракурсе", "два ракурса"),`, то есть k-d добавил в список пару «два ракурсе», пара «два курсе» была раньше. Правка этой строки отчёта в брифе задачи не значилась.
2. Переключатель ставится только на экземпляр, который создал сам FeedFixture. tools/player/VoiceController.cs:123 `if (listener == null)` и :128 `loaded.FixtureFeedRetry = true;`. Живой путь создаёт слушатель иначе: :193 `loaded = new VoiceListener(modelDir, VoicePhraseTable.Default);` и :212 `listener = loaded;` (запись без условия). Если живой слушатель создан раньше, FeedFixture подаёт фикстуру без повторов; если позже, он заменяет слушатель с переключателем на экземпляр без него. Для e2e без устройства, судя по :148 и :152 (устройство входит в набор фактов статуса), живой слушатель не создаётся. Не подтверждено: VoiceStateResolver не читался, порядок на реальном прогоне не проверялся.
3. Выключенное состояние повтора (умолчание библиотеки, путь voice_probe) не покрыто ни одним тестом, а включённое состояние тестов опирается на устаревшую посылку. tests/DanceLab.Voice.Tests/VoiceTests.Recognition.cs:42 и :105 `// FixtureFeedRetry: повторы как в FeedFixture игры, без них подачи нестабильны (T112z-b1-e-k-e)`. Нестабильность измерена до k-d (T112z-b1-e-k.md:38 `2 раза «два ракурсе» (в словаре нет)`); после k-d эта форма даёт команду (VoicePhraseTable.cs:234 по ревью bc-d, в этом контуре сверялся только дифф теста вариантов). Прогон тестов без переключателя не делался. Отсрочка ведущего (замечание 7 bc-d) относилась к тесту повтора; ветка одногоattempt `maxAttempts = 1` (src/DanceLab.Voice/VoiceListener.Utterance.cs:40) появилась только в этом коммите.

## Заметки

4. У типа два XML-summary: src/DanceLab.Voice/VoiceListener.cs:12-20 (настоящее) и src/DanceLab.VoiceListener.Utterance.cs:6-11 (`Часть VoiceListener: подача байтов в распознаватель (Pump, AcceptFeedChunk),`). Второе описывает раскладку файлов, а не тип; обычным комментарием было бы чище.
5. Строка статуса отчёта устарела: T112z-b1-e-k.md:3 `Статус: правки внесены, коммит выполняется, прогоны copy_test идут`, при этом :64 `Passed 25, Failed 0, Skipped 0, Total 25, COPY TEST RESULT: OK`.
6. Даты 2026 в комментариях кода (дополнение брифа). Все три места по словам исполнителя подтверждены, измерение шло 01.01.2027 (VoiceListener.Utterance.cs:30 `диагностический прогон 01.01.2027`, дата коммита `Fri Jan 1 07:50:03 2027`): src/DanceLab.Voice/VoicePhraseTable.cs:125 `измерение 01.01.2026 (T112z-b1-e-k)`; :233 `измерение 01.01.2026, задача T112z-b1-e-k: 2 из 8 подач`; :272 `пробы 01.01.2026, T112z-b1-e-k)`. Бриф задачи просил править дату только в отчёте, поэтому отступлением от задания это не является. Прочие даты 2026 в коде голоса другие по смыслу и выглядят верными: VoicePhraseTable.cs:115, :119, :121, :123, :124, :183, :209, :213, :231, :236, :244, :269, :270; VoiceListener.Utterance.cs:85 `2026-12-15`; tests/DanceLab.Voice.Tests/VoiceTests.Variants.cs:38, :42. В tools/player/VoiceController.cs, tools/player/Input и tools/voice_probe вхождений 2026 нет.
7. Из заметок bc-d 9-14 не закрыты (и не требовались): умножение событий Heard при повторе; FeedUtteranceCore ничего не возвращает; избыточный Stop в tools/player/VoiceController.cs:139 `listener.Stop();`; устаревший комментарий tests/DanceLab.Voice.Tests/VoiceTests.Recognition.cs:65 `финальный текст не должен зависеть от предыдущих подач` (текст тестом не утверждается); «той же пробы» в VoicePhraseTable.cs:125 и :271 (проба T112z-e1 датирована 31.12.2026, :124).
8. В копии 5 незакоммиченных файлов: `git status --short` даёт `?? commit-msg.txt` и `commit-msg-2.txt` до `commit-msg-5.txt`. В коммит не вошли.

## Ответы на вопросы 1-5

1. Подтверждено. `public bool FixtureFeedRetry { get; set; }` (src/DanceLab.Voice/VoiceListener.Utterance.cs:17), умолчание false; :40 `var maxAttempts = FixtureFeedRetry ? FixtureFeedMaxAttempts : 1;`. `git grep -n "FixtureFeedRetry"` по копии: включают только tools/player/VoiceController.cs:128 (внутри FeedFixture, :123-131) и tests/DanceLab.Voice.Tests/VoiceTests.Recognition.cs:43, :106; в tools/voice_probe вхождений нет. Оба вызова voice_probe подают файл целиком одной подачей и без Start: tools/voice_probe/FixtureChecker.cs:49 `WavReader.ReadWavPcm16Mono(wavPath, out var error)`, :56-57 `listener.Feed(data, data.Length); listener.Stop();`; tools/voice_probe/MicrophoneListener.cs:30, :44-45 то же. Живой путь voice_probe идёт через Start (MicrophoneListener.cs:73 `listener.Start(devicePart);`), ветка Feed при захвате в диффе не тронута. Оговорка: замечание 2.
2. Подтверждено. `node tools/code_size/code_size.ts 200` из папки копии: `files: 1849; over 200 code lines: 0; 151-200: 246; total code lines: 153561`, код выхода 0. `wc -l`: 242 (VoiceListener.cs) и 92 (VoiceListener.Utterance.cs), совпадает с числами total в отчёте. Граница естественная: переключатель, константа, FeedUtteranceCore, Pump, AcceptFeedChunk, EnsureRecognizer отдельно от жизненного цикла, событий и захвата. Сравнение перенесённых строк (минус старого файла против плюса нового, отсортировано): из кода различаются только строки maxAttempts (:40) и условие цикла (:41), остальное комментарии, `partial` и шапка файла.
3. Подтверждено. Дифф теста: три правки, :42-43 и :105-106 (переключатель с комментарием), :118 (текст сообщения). Ассерты не тронуты: :118 `Assert.True(commands.Count == 1, ...`, :119 проверка действия. Тесты по-прежнему проверяют распознавание и последовательность. Оговорки: замечание 3.
4. Подтверждено. Проценты убраны (прежний summary `около 99.6 процента` удалён, новый summary константы :19-20 без чисел; T112z-b1-e-k.md:42 `(2/8)^6 = 0.024 процента`, расчёт верен); осиротевший summary над константой удалён, остался один; «в словаре нет» заменено на VoiceListener.Utterance.cs:32-34 `до k-d этой формы в словаре не было и Parse давал null без команды; вариантом T112z-b1-e-k-d форма «два ракурсе» добавлена в словарь`; VoiceTests.Recognition.cs:118 `(commands.Count == 0 ? "ничего" : ...`; дата отчёта T112z-b1-e-k.md:46 `измерение 01.01.2027 (дата исправлена в правках e, было 01.01.2026 по формулировке брифа)`; длинных тире в отчёте 0 (`grep -c "—"` и `grep -cP "[\x{2013}]"` дают 0). Отклонение: замечание 1; даты 2026 в комментариях кода остались (замечание 6).
5. Подтверждено. `git show --name-status 25e332c8`: M knowledge/status/reports/T112z-b1-e-k.md, A src/DanceLab.Voice/VoiceListener.Utterance.cs, M src/DanceLab.VoiceListener.cs, M tests/DanceLab.Voice.Tests/VoiceTests.Recognition.cs, M tools/player/VoiceController.cs. Пять файлов, лишних нет.

## Не подтверждено

- Сборка и тесты запрещены брифом. Строка COPY TEST RESULT: OK и 25 из 25 взяты из T112z-b1-e-k.md:64.
- Компиляция правки tools/player/VoiceController.cs: по отчёту (T112z-b1-e-k.md:64) сборка tools/player в копии не завершается из-за nuitrack.net. Строка :128 по чтению корректна (public свойство с set), но компилятором не проверена. Требование брифа задачи «сборка решения обязана пройти» в копии не выполнено по независящей от правки причине.
- Сборка с TreatWarningsAsErrors и два XML-summary у одного partial-типа (замечание 4): выдаёт ли предупреждение, не проверено.
- Числа строк кода 167 и 53 из отчёта: независимо не считались, подтверждены только предел (over 200: 0) и общее число строк файлов.
- Числа диагностического прогона (6 из 8, тишина 1 c).
- Живой микрофонный путь не прогонялся.
- Порядок создания слушателя в tools/player/VoiceController.cs на прогоне с устройством (замечание 2).
- Полный список дат 2026 по репозиторию обрезан до 80 строк выдачи; полноценно проверена только область голоса (замечание 6).

Просмотрено: git show 25e332c8 (целиком), git show ce00bae0 -- tests/DanceLab.Voice.Tests/VoiceTests.Variants.cs, tools/player/VoiceController.cs (строки 100-225), tools/voice_probe/MicrophoneListener.cs и FixtureChecker.cs (контекст вызовов Feed), tests/DanceLab.Voice.Tests/VoiceTests.Recognition.cs (дифф и строки 42, 43, 65, 105, 106, 118), knowledge/status/reports/T112z-b1-e-k.md (целиком), knowledge/status/reports/review-t112zb1ekbcd.md (целиком), .pm/briefs/t112zb1eke.md (первые 70 строк), вызовов инструментов: 9.

## Поправка ведущего

Опечатки ревьюера (бюджет ревьюера был исчерпан на черновике): в замечании 4 путь к первому файлу src/DanceLab.Voice/VoiceListener.cs, ко второму src/DanceLab.Voice/VoiceListener.Utterance.cs; в замечании 1 слова «без пары «два курсе»» неточны: было `добавлена пару («два ракурсе», «два ракурса»)`; в замечании 3 «ветка одногоattempt» читается как «ветка одной попытки». Компиляция правки tools/player/VoiceController.cs подтверждена ведущим прогоном тестов View в копии (2741 из 2741, COPY TEST RESULT: OK). Замечания 1 и 5 отчёта задачи исправлены ведущим.
