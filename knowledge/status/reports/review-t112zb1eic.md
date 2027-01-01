# Ревью T112z-b1-e-i-c (коммит f8332930, копия C:/work/dancelab-wt/t112zb1eic)

Статус: готово

Вердикт: блокирующего нет. Вызовов инструментов: 8 (предел брифа). Токены: счётчика у исполнителя нет, число не приводится. Вопрос 3 по размеру файла не подтверждён: 237 строки кода при пределе 200.

Блокирует
1. Ничего: неверного поведения в диффе не найдено.

Стоит поправить
1. Файл выше предела 200 строк кода, отчёт исполнителя это не упоминает. Команда node tools/code_size/code_size.ts 200 из копии (код возврата 0), строки вывода: «files: 1850; over 200 code lines: 1; 151-200: 246; total code lines: 153763» и «237  tools/player/Regression/E2eWalkVoice.cs  (total 350)». Это единственный файл репозитория сверх предела. По диффу (git show --stat f8332930: 2 файла, +67/-24, из них отчёт +20) в файле добавлено около 26 и удалено около 14 строк кода: до коммита было порядка 225-235 строк кода, предел нарушен раньше, коммит его увеличил.
2. Ложное «команда дошла» при неудачном чтении в отметке. tools/player/Regression/E2eWalkVoice.cs:43 «return lines == null ? 0 : lines.Length;»: неудачное чтение даёт отметку 0. AwaitApplied идёт с этой отметки, :91 «for (var i = mark; i < lines.Length; i++)», и пропускает любую голосовую строку с той же фразой, :94-95. Если в журнале уже есть ранняя строка с той же фразой, ожидание вернёт истину на старой строке, а не отказ. Комментарий :31-32 («факт поданной команды тогда недоступен, AwaitApplied даст отказ») этому случаю противоречит. До коммита отметка 0 возникала только без журнала или без файла (удалённые строки «return journal == null || !File.Exists(journal.Path)», «? 0»), то есть без старых строк. Путь редкий, но новый. Направление правки: «отметка неизвестна» отдельным значением, при нём AwaitApplied сразу отказ.
3. Новое поведение без теста. ReadJournalLines (E2eWalkVoice.cs:53-66) закрытый статический член сценария; по отчёту исполнителя его проверяет только прогон e2e после слияния, в тестах View он не задействован. Дешёвый тест: открыть файл на запись и прочитать его через этот член.

Заметки
1. Бриф говорит «возврат пусто», код возвращает null: E2eWalkVoice.cs:62-65 «catch (IOException)», «return null;». Вызывающие это обрабатывают (:43, :89 «if (lines != null)»), поведение то же, замечания нет.
2. Ссылки на строки в отчёте исполнителя неточны: названы JournalMark 35-51, ReadJournalLines 53-72, предикат 74-87 и 128-134; по заголовкам кусков диффа (@@ +28,52, +85,19, +110,8) это JournalMark 34-44, ReadJournalLines 53-66, чтение 88-89, предикат 94-95.
3. Путь к таблице фраз в брифе неверный: tools/player/Input/VoicePhraseTable.cs не существует (Read: «File does not exist»), файл лежит в src/DanceLab.Voice/VoicePhraseTable.cs (git ls-files). Комментарий :72 и отчёт дают имя без каталога.
4. В присланном отчёте нет итога тестов: строка 3 «проверка copy_test.sh запущена из C:/work/dancelab в фоне», строка 20 «результат в строке COPY TEST RESULT (ожидалась OK)»; числа 2743 в файле нет.
5. Фиксированных пауз не добавлено: в диффе нет Thread.Sleep и нового Task.Delay; :102 «await Task.Delay(30);» это прежний интервал опроса внутри предела :85-86.

Ответы на вопросы 1-3
1. Подтверждено. E2eWalkVoice.cs:57-58 «using var stream = new FileStream(path, FileMode.Open, FileAccess.Read,», «FileShare.ReadWrite | FileShare.Delete);»; :62-65 IOException даёт null, сценарий не падает; :85-86 «var deadline = DateTime.UtcNow + VoiceAppliedLimit;», «while (DateTime.UtcNow < deadline)»; :88-89 чтение и повтор; JournalMark читает тем же способом, :42 «var lines = ReadJournalLines(journal.Path);». Оговорка по слову «пусто»: возвращается null (заметка 1). Побочный эффект отметки 0: стоит поправить 2.
2. Подтверждено частично. Предикат :94-95 «if (line.Kind == "input" && line.What == "voice"», «&& line.Details.IndexOf(phrase, StringComparison.OrdinalIgnoreCase) >= 0)»; мёртвые условия убраны (удалены «if (line.Kind == "press" || line.Kind == "voice"», «|| line.What.IndexOf("Press [", StringComparison.Ordinal) >= 0»). Запись в details: tools/player/Input/VoiceInput.cs:61 «journal?.Input("voice", "«" + command.Text + "»: " + command.Action);». Что command.Text равен канонической фразе (Parse): не подтверждено, файл не прочитан.
3. Код продукта не тронут: подтверждено (git show --stat f8332930: 2 файла, E2eWalkVoice.cs в Regression и отчёт). Файл в пределах 200 строк кода: не подтверждено, 237 (стоит поправить 1). Длинных тире в добавленных строках нет: подтверждено (grep по байтам U+2013 и U+2014 в добавленных строках обоих файлов: 0 и 0). UTF-8: декодером не подтверждено (iconv в Git Bash отсутствует, вывод node-проверки обрезан), косвенно за него: дифф с кириллицей читается корректно.

Не подтверждено
1. Parse в src/DanceLab.Voice/VoicePhraseTable.cs:277-294: Text команды равен основной фразе словаря, услышанный вариант проходит предикат. Видна только :265 «Варианты произношения: основная фраза команды и вариант в нормальной форме».
2. SessionJournal.Input пишет Kind «input», а JournalLine.Parse разбирает Kind, What, Details без изменения текста. Если Kind другой, предикат :94 мёртвый, и каждое ожидание кончится отказом.
3. Все вызовы AwaitApplied в E2eWalkVoice.cs относятся к голосовым командам (член закрытый, :77; после снятия условия press ожидание клавишной строки кончилось бы отказом).
4. Другие чтения журнала в tools/player/Regression (удалённый комментарий ссылался на CheckE2eFlowJournal, E2eRegression.cs:179-190) через File.ReadAllLines: тот же сбой возможен и там.
Выдержки по пунктам 1-4 (Parse, писатель журнала, JournalLine.Parse, файл E2eWalkVoice.cs целиком, итог UTF-8) уже напечатаны и лежат в сыром выводе: C:/Users/ilril/AppData/Local/Temp/zcode-bash-zTUwVJ/sess_subagent_agent_0a5871f4-a82d-41b9-9d54-a4581a7a0759/call_b6a33e658e3c43069f707ebf-stdout.log (36,6 КБ); исполнителю хватит одного чтения.

Просмотрено: .pm/briefs/audit/review-t112zb1eic.md; дифф f8332930 (tools/player/Regression/E2eWalkVoice.cs, knowledge/status/reports/T112z-b1-e-i-c.md); tools/player/Input/VoiceInput.cs:35-89; src/DanceLab.Voice/VoicePhraseTable.cs:260-267; вывод code_size - 8
