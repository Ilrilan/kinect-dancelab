# Ревью T112z-b1-e-k (первый контур)

Статус: готово.

Вердикт: блокирующего нет. Вызовов инструментов: 10 (лимит 10). Токены: точного счётчика у исполнителя нет.

Пути ниже относительные, корень копии C:/work/dancelab-wt/t112zb1ek. Сборка и тесты не запускались; из запусков только счётчик строк кода (один раз, как разрешено брифом). Цифры 24/1 и 2741 взяты из брифа, не перепроверялись.

Блокирует

Замечаний нет.

Стоит поправить

1. Причина нестабильности в отчёте и комментарий в коде кодом не подтверждаются. Отчёт (knowledge/status/reports/T112z-b1-e-k.md:24) и комментарий tools/player/VoiceController.cs:130-133 объясняют сбой переносом состояния распознавателя и «хвостом буфера подачи» между подачами. Но финальный Stop после каждой подачи был и до правки: в диффе c27d383a строка `listener.Stop();` после `listener.Feed(pcm16kMono, length);` контекстная, без знака плюс. Этот Stop освобождает распознаватель (src/DanceLab.Voice/VoiceListener.cs:192-194: `HandleResult(_recognizer.FinalResult());`, `_recognizer.Dispose();`, `_recognizer = null;`), а Feed создаёт новый (src/DanceLab.Voice/VoiceListener.cs:146 `EnsureRecognizer();`). Без живого захвата добавленная строка tools/player/VoiceController.cs:134 `listener.Stop();` ничего не делает: условия src/DanceLab.Voice/VoiceListener.cs:168 `if (_capture != null)` и :183 `if (_recognizer != null)` ложны, `_feedFill` уже 0 (:189). Фактический эффект правки один: остановить живой захват микрофона перед подачей и дораспознать его остаток. Для сеанса со статусом NoDevice, с которого началась задача, правка ничего не меняет; отчёт это признаёт (:24). Шаг 166 e2e исправленным не показан. Комментарий в VoiceController.cs:130-133 и раздел «Причина нестабильности» отчёта нужно переписать под фактический эффект.

2. Отчёт закоммичен до результатов прогонов. knowledge/status/reports/T112z-b1-e-k.md:3 «Статус: правки внесены, коммит выполняется, прогон copy_test идут». В разделе «Тесты» (:33-34) числа выполнившихся тестов нет, только отсылка к чату, а бриф задачи требует привести его в отчёте. Нет и записи, воспроизвелась ли нестабильность в новом тесте до правки (пункт 3 брифа; в отчёте :27 «прогон выполняется, итог (воспроизвелась или нет) в чате ведущего»).

3. Пропущенный тест не назван. По чтению пропуститься могут только два теста с [SkippableFact]: tests/DanceLab.Voice.Tests/VoiceTests.Recognition.cs:29 Fixtures_RecognizedAsTheirPhrases (Skip.IfNot на :34, :36, :40) и :72 FixtureSequence_ThroughOneListener_RecognizesEachFeed (Skip.IfNot на :77, :79, :101). Если пропущен новый тест с причиной :101 «нет фикстур для фраз: ...», последовательность реально не проверена. Причина видна только в строке пропуска вывода прогона; её нужно записать в отчёт.

4. Строка журнала «голос услышал: ...» осталась без теста. git show --stat c27d383a: три файла, среди тестов тронут только VoiceTests.Recognition.cs, ссылок на VoiceInput или HeardPhrase в диффе нет. Бриф теста не требовал, решение за ПМ. Минимальный тест: Heard с текстом вне таблицы даёт Note("event", ...), Heard с фразой таблицы строки не даёт.

Заметки

1. Добавленный Stop перед подачей дораспознаёт накопленный звук микрофона отдельным итогом: src/DanceLab.Voice/VoiceListener.cs:192 ведёт к :249 `Heard?.Invoke(...)` и :252 `Command?.Invoke(command);`. При активном микрофоне команда от живой речи может прийти непосредственно перед командой фикстуры; раньше оба звука шли в один итог. В отчёте не отмечено.

2. Новый тест не охраняет правку: он вызывает Feed и Stop слушателя напрямую, а не VoiceController.FeedFixture, и прошёл бы до правки (Stop и так освобождал распознаватель, см. пункт 1).

3. Отчёт (:18) говорит «файл целиком переписан», дифф VoiceTests.Recognition.cs: 97 строк, 89 добавлено и 8 удалено.

Ответы на вопросы 1-4

1. Подтверждено, с оговоркой пункта 1. Живой путь не в диффе: в tools/player/VoiceController.cs изменены только строки 130-134, UpdateState (:147-165, `listener?.Stop();` на :155, `listener.Start();` на :163) нетронут. Чистое состояние на подачу: Stop освобождает распознаватель (src/DanceLab.Voice/VoiceListener.cs:193-194), Feed создаёт новый (:146, :211-224). Утечек нет: захват освобождается в finally (:171-180), распознаватель на :193, потоков правка не создаёт, повторный Stop безвреден (:160-162). Паузы нет: Sleep и Join поиском в src/DanceLab.Voice/VoiceListener.cs не найдены, в диффе их нет. Лимит строк: `node tools/code_size/code_size.ts 200` из копки дал «files: 1848; over 200 code lines: 0; 151-200: 246; total code lines: 153525».

2. Подтверждено. tools/player/Input/VoiceInput.cs:52 `journal?.Note("event", "голос услышал: «" + text + "» (уверенность "`, тот же канал, что tools/player/Features/VoiceGate.cs:90 `host.Journal?.Note("event", "голос: " + status);`. Решение «команда или нет» совпадает со слушателем: tools/player/Input/VoiceInput.cs:47 `VoicePhraseTable.Default.Parse(text, confidence, 0.0) != null`, слушатель решает той же таблицей и той же уверенностью (src/DanceLab.Voice/VoiceListener.cs:250), endSec на решение не влияет (в src/DanceLab.Voice/VoicePhraseTable.cs он только кладётся в команду, :86 и :289). Command (:59-72) в диффе не тронут, подписка снята в Dispose (tools/player/Input/VoiceInput.cs:151 `voice.Heard -= HeardPhrase;`). Окно и таблица фраз не тронуты: в c27d383a только три файла.

3. Подтверждено, кроме имени пропущенного теста: оно не подтверждено (пункт 3). DANCELAB_VOSK_FIXTURES: в tests/DanceLab.Voice.Tests/VoiceTests.Recognition.cs метод ResolveFixturesDir читает только `Environment.GetEnvironmentVariable("DANCELAB_VOSK_FIXTURES")`, по образцу ResolveModelDir, записи нет. Новый тест (:72) подаёт { "пауза", "два ракурса", "один ракурс", "два ракурса", "пауза", "два ракурса" } (:62-67) через один `using (var listener = new VoiceListener(modelDir!, VoicePhraseTable.Default))`, на каждую подачу `Assert.True(commands.Count == 1, ...)` и `Assert.Equal(expected!.Action, commands[0].Action)`. Проверка не слабая: действия разные (src/DanceLab.Voice/VoicePhraseTable.cs:232 `new Entry("два ракурса", VoiceAction.ViewsTwo, ...)`, :233 `new Entry("один ракурс", VoiceAction.ViewsOne, ...)`). Порядок совпадает с примером брифа задачи (.pm/briefs/t112zb1ek.md:16). Тесты не ослаблены: в существующем тесте заменено только определение каталогов, ассерты в дифф не входят.

4. Подтверждено. git show --stat: c27d383a затрагивает tests/DanceLab.Voice.Tests/VoiceTests.Recognition.cs, tools/player/Input/VoiceInput.cs, tools/player/VoiceController.cs; 3dc3efa3 только knowledge/status/reports/T112z-b1-e-k.md; git log 9473cc65..3dc3efa3 ровно два коммита. Новых литералов раскладки нет: добавленные строки в player только текст журнала. Отчёт: U+2014 найден 0 раз, U+2013 найден 0 раз, строк с неверным UTF-8 нет (grep -axv '.*' вернул код 1).

Не подтверждено

- Какой именно тест пропущен и почему: по чтению не определить, нужна строка пропуска из прогона голоса.
- Атрибуты вида Skip = "..." в остальных файлах tests/DanceLab.Voice.Tests: последний поиск завершился ошибкой, не проверено.
- Реальный порядок набора e2e в tools/player/Regression/E2eGameWalk.cs: файл вне диффа, сверял с примером брифа задачи.
- Влияние правки на шаг 166 e2e и число тестов: player и тесты не запускались.

Просмотрено: git show c27d383a и 3dc3efa3; tools/player/VoiceController.cs; tools/player/Input/VoiceInput.cs; src/DanceLab.Voice/VoiceListener.cs; src/DanceLab.Voice/VoicePhraseTable.cs (отдельные строки); tools/player/Features/VoiceGate.cs:90; tests/DanceLab.Voice.Tests/VoiceTests.Recognition.cs; .pm/briefs/t112zb1ek.md; .pm/briefs/audit/review-t112zb1ek.md; knowledge/status/reports/T112z-b1-e-k.md - 10 вызовов
