# Ревью T112s-a5, первый контур

Коммит 55363839 в копии C:/work/dancelab-wt/t112sa5 (ветка t112sa5).
Вердикт: блокирующих замечаний нет. Статика убрана корректно, коды возврата по чтению диффа прежние. Два замечания уровня «поправить» (устаревший комментарий, мёртвое возвращаемое значение).

Блокирует: находок нет.

Стоит поправить:

1. Устаревший док-комментарий. tools/player/Shots/ShotDrivers.cs:41, строка начинается с `/// TourReport.ExitCode: 0 ` (хвост строки опущен): называет удалённое статическое свойство. Доказательство: `git grep -n -E 'TourReport\.ExitCode|TourRunner\.ExitCode' 55363839 -- '*.cs' '*.ts' '*.ps1' '*.cmd' '*.json'` даёт единственную строку `55363839:tools/player/Shots/ShotDrivers.cs:41`. Исполнитель остаток признал в отчёте (T112s-a5.md, «Известный остаток»).

2. Результат RunTourAsync никем не читается, вердикт живёт в двух каналах. Единственный вызов: tools/player/Startup/WindowStartupDirect.cs:69 `await window.shotDrivers.Tour.RunTourAsync();` (значение отброшено). Читатели берут свойство: tools/player/Program.cs:82 `var tourCode = window.opts.Tour != null ? window.shotDrivers.Tour.ExitCode : 0;` и :134 `if (window.shotDrivers.Tour.ExitCode != 0)`. Доказательство: `grep -rn RunTourAsync` по tools/player даёт определение tools/player/Shots/TourRunner.cs:52 `public async Task<int> RunTourAsync()` и один вызов в WindowStartupDirect.cs:69. Возвращаемое значение мёртвое, это второй источник одного знания (AGENTS.md, п. 7). Комментарий tools/player/Shots/TourReport.cs:2 «Код возврата тура переведён на» (следующая строка: «результат RunTourAsync (T112s-a5, D4): изменяемой статики нет») описывает канал, которого читатель не использует. Решение за ПМ: либо вернуть Task и оставить свойство, либо сделать результат единственным каналом.

Заметки:

3. Точка публикации вердикта в пути исключения сдвинулась. Было в catch сразу: `TourReport.ExitCode = 1;` до записи в лог. Стало: tools/player/Shots/TourRunner.cs:120 `exit = 1;` (локальная переменная), :121 `Say("RESULT: FAIL: " + ...)`, свойство получает значение только на :133 `ExitCode = exit;`. Если Say на :121 бросит (File.AppendAllLines на :242), свойство останется 0, прежняя статика была бы 1. Сегодня на код процесса это не влияет: пуск идёт через `Loaded += async (s, e) => await ApplyStartup();` (tools/player/MainWindow.cs:350), обработчик DispatcherUnhandledException только журналирует, «Handled не меняется» (tools/player/Startup/WindowJournal.cs:37, :43), исключение роняет процесс с ненулевым кодом в обеих версиях, читателей нет. Дешёвая страховка: в catch рядом с :120 писать и `ExitCode = 1;`, там же, где была прежняя запись.

4. Побочный эффект в --tour-set: прежняя статика «прилипала» (отказ записи N оставлял 1 для следующего окна), теперь у каждого окна свой TourRunner со значением 0 по умолчанию: tools/player/MainWindow.Startup.cs:254 `internal ShotDrivers shotDrivers => _shotDrivers ??= new ShotDrivers(this);`, tools/player/Program.cs:130 `var window = new MainWindow(opts, seq);`, tools/player/Shots/TourRunner.cs:32 `public int ExitCode { get; private set; }`. Отличие возможно только для записи, чей тур не дошёл до публикации вердикта, и только строкой `seq: FAIL` в tour-set.log. Код процесса не меняется: `exit` в RunTourSet только растёт (Program.cs:136 `exit = 1;`). Такого пути не подтвердил.

5. Теста на код возврата тура нет ни до, ни после правки: `grep -rn ExitCode` по tests даёт только CaptureExitCode (tests/DanceLab.Capture.Tests) и SafeExitCode (tests/DanceLab.View.Tests/AdvisorProcessUtilTests.cs). Исполнитель отказ описал в отчёте. Поведение по чтению кода не меняется.

6. Служебный файл в копии: `git status --short` даёт `?? commit-msg-1.txt`. В коммит не попал, но лежит в рабочем дереве некоммиченным.

7. Неточность брифа ревью (не коммита): файлы лежат в tools/player/Shots/, а не tools/player/Regression/Shots; читатели Program.cs:82 и :134, а не :80 и :130.

Ответы на вопросы 1-5:

1. Да. `grep -rn --include='*.cs' ExitCode` по tools/player даёт 15 строк. Член тура: tools/player/Shots/TourRunner.cs:32 (свойство экземпляра), :133 и :143 (запись), tools/player/Program.cs:82 и :134 (чтение); ещё комментарии TourRunner.cs:25, :51, Program.cs:78, :91, :133 и устаревший ShotDrivers.cs:41 (пункт 1). Остальные совпадения: `p.ExitCode` у Process (tools/player/AdvisorProcessUtil.cs:31, :35, AdvisorServer.cs:196). static в затронутых файлах: Program.cs:10, :13, :93, :152 (класс и методы), TourReport.cs:7 и :10 `internal static readonly string[] TsvColumns =` (только чтение). Изменяемых static полей нет.

2. Да, построчно по диффу (старая запись, новая запись, точка публикации):
   - успех и отказ шага: `TourReport.ExitCode = failures.Count == 0 ? 0 : 1;` стало `exit = failures.Count == 0 ? 0 : 1;` (TourRunner.cs:115), публикация `ExitCode = exit;` (:133), `return exit;` (:135);
   - исключение в теле тура: `TourReport.ExitCode = 1;` стало `exit = 1;` (:120), публикация :133;
   - лог не записался: `TourReport.ExitCode = 1;` стало `exit = 1;` (:130), публикация :133;
   - эталон не загрузился: `TourReport.ExitCode = 1;` стало `ExitCode = 1;` (:143) до `window.Close();` (:147), затем `return 1;` (:74);
   - --tour: старое `return TourReport.ExitCode != 0 ? TourReport.ExitCode : code;` и новое `return tourCode != 0 ? tourCode : code;` (Program.cs:83) при tourCode из свойства (Program.cs:82); значение по умолчанию 0, как у прежней статики.
   Пути, где вердикт не публикуется (исключение до try, TourRunner.cs:55-66, или Say в catch, :121): свойство остаётся 0, как и прежняя статика в --tour; процесс падает в обеих версиях (пункт 3). Пути «отказ даёт 0 вместо отказа» не нашёл.

3. Да. --tour: Program.cs:82 читает код явно, условие `window.opts.Tour != null`; `window.opts` тот же объект, что opts (tools/player/MainWindow.cs:269 `opts = options;`). --tour-set: Program.cs:134 читает свойство окна записи, :136 `exit = 1;`, сброса нет, `return exit;` в конце RunTourSet. Значение успевает записаться до закрытия окна (TourRunner.cs:133 раньше :134, :143 раньше :147). Свойство Tour ленивое и не бывает null (tools/player/Shots/ShotDrivers.cs:42). Потери кода нет.

4. `node tools/code_size/code_size.ts 200` из корня копии: «files: 1857; over 200 code lines: 0; 151-200: 247; total code lines: 154139», код выхода 0. Тестов, задевавших статический член, не было (пункт 5), коммит тесты не трогает. Skip, Disable, Ignore и #if в диффе .cs нет: `git show --format= 55363839 -- '*.cs' | grep -n -i -E 'skip|Disable|Ignore|#if'` даёт 0 строк.

5. Да. `git show --name-status --format= 55363839`: A knowledge/status/reports/T112s-a5.md, M tools/player/Program.cs, M tools/player/Shots/TourReport.cs, M tools/player/Shots/TourRunner.cs. Файлов commit-msg*.txt в коммите нет; в рабочем дереве копии есть некоммиченный commit-msg-1.txt (пункт 6).

Не подтверждено:

- Прогон сборки и тестов: строку COPY TEST RESULT в журнале не читал, сборку и тесты по правилам ревью не запускал.
- Путь в --tour-set, где окно записи закрывается без публикации вердикта (пункт 4): не подтвердил.
- Бросок Say в catch (пункт 3) на практике: по коду возможен, воспроизведения нет.

Просмотрено: tools/player/Program.cs, tools/player/Shots/TourReport.cs, tools/player/Shots/TourRunner.cs, tools/player/Shots/ShotDrivers.cs, tools/player/Startup/WindowStartupDirect.cs, tools/player/Startup/WindowJournal.cs, tools/player/MainWindow.cs, tools/player/MainWindow.Startup.cs, knowledge/status/reports/T112s-a5.md; вызовов инструментов: 8.
