# T111f8mw1: главный файл окна, шаг 1 (журнал запуска и клавиши окна)

Дата: 25.12.2026. Статус: в работе.

План:
1. Прочитать брифы (сделано), исходный файл MainWindow.cs целиком.
2. Таблица сущностей и план переноса.
3. Создать Startup/WindowJournal.cs, Startup/WindowKeys.cs, правки конструктора.
4. Открыть internal нужные члены окна точечными заменами.
5. Проверка размеров, dead_fwd2, самопроверка отступов.
6. Полная проверка copy_check, отчёт.

## Сделано

Сущности и файлы:

- WindowJournal (internal static, tools/player_trial/Startup/WindowJournal.cs, 56 строк кода):
  Start(MainWindow window) - кусок конструктора "отладочная запись сеанса" (бывшие строки 763-799,
  включая комментарий); RegisterClickHandler() - кусок "общий обработчик кликов" (бывшие 801-817);
  поле clickHandlerRegistered переехало в тип закрытым статическим (с своим трёхстрочным комментарием).
- WindowKeys (internal static, tools/player_trial/Startup/WindowKeys.cs, 65 строк кода):
  OnPreviewKeyDown(MainWindow window, KeyEventArgs e) - тело лямбды PreviewKeyDown (бывшие 1068-1132),
  с комментариями, слово в слово, обращения через window.
- В MainWindow.cs конструктор: WindowJournal.Start(this); затем WindowJournal.RegisterClickHandler();
  подписка PreviewKeyDown += (s, e) => WindowKeys.OnPreviewKeyDown(this, e); порядок остальных строк не менялся.

Открытые члены окна (точечные замены одной строки, инструмент Edit):

- MainWindow.cs: keyboardInput, private -> internal readonly; ...; internal: WindowKeys (T111f8mw1)
- MainWindow.Journal.cs: RegisterJournalWatchers(), private -> internal; // internal: WindowJournal (T111f8mw1)
- MainWindow.Input.cs: ToggleVoice(), private -> internal; // internal: WindowKeys (T111f8mw1)
- MainWindow.Play.cs: PlayOrResume(), private -> internal; // internal: WindowKeys (T111f8mw1)
- MainWindow.Settings.cs: ApplyFullScreen(bool on), private -> internal; // internal: WindowKeys (T111f8mw1)
- Уже были internal (правок не требуют): opts, gestures, stage, SetUiMode, RestartFromZero, RepoRoot,
  journal, uiMode, inputOptions.
- clickHandlerRegistered снят с окна (объявление и комментарий удалены), живёт в WindowJournal закрытым статическим.

Таблица переноса строк конструктора (строки по исходному файлу до правок):

- 763-769 комментарий, 770-799 код (37 строк) -> WindowJournal.Start; в конструкторе осталась 1 строка вызова.
- 801-804 комментарий, 805-817 код (17 строк) -> WindowJournal.RegisterClickHandler; в конструкторе 1 строка.
- 750-753 (комментарий и поле clickHandlerRegistered, 4 строки) -> поле в WindowJournal; с окна сняты.
- 1068-1132 подписка (65 строк), тело лямбды 1070-1131 (62 строки) -> WindowKeys.OnPreviewKeyDown;
  в конструкторе осталась 1 строка подписки-обёртки.
- Итог по числам: в WindowJournal уехало 58 строк старого файла, в WindowKeys 62, снято с окна ещё 4 (поле),
  в конструкторе осталось 3 новых строки-вызова вместо 119 старых.

Размеры (locfile.cjs, до -> после):

| файл | до | после |
|---|---|---|
| tools/player_trial/MainWindow.cs | 689 | 595 |
| tools/player_trial/Startup/WindowJournal.cs | - | 56 |
| tools/player_trial/Startup/WindowKeys.cs | - | 65 |
| tools/player_trial/MainWindow.Journal.cs | 165 | 165 |
| tools/player_trial/MainWindow.Input.cs | 576 | 577 |
| tools/player_trial/MainWindow.Play.cs | 154 | 154 |
| tools/player_trial/MainWindow.Settings.cs | 49 | 49 |

Тесты: новых фактов не заводилось (оба типа работают только с настоящим окном, пункт 5 частного брифа);
число фактов проектов не менялось.

Самопроверка отступов (pairs_norm, wsonly должен быть 0):

- MainWindow.cs: pairs 124, same 0, wsonly 0, differs 4, unpaired 120
- MainWindow.Journal.cs: pairs 1, same 0, wsonly 0, differs 1, unpaired 0
- MainWindow.Input.cs: pairs 1, same 0, wsonly 0, differs 1, unpaired 0
- MainWindow.Play.cs: pairs 1, same 0, wsonly 0, differs 1, unpaired 0
- MainWindow.Settings.cs: pairs 1, same 0, wsonly 0, differs 1, unpaired 0

dead_fwd2 по tools/player_trial: в MainWindow.cs пометок unused нет (в других файлах 3 старых пометки,
файлы вне задачи, не тронуты). Отражения по открытым именам: grep GetField в tests и tools
по keyboardInput, RegisterJournalWatchers, ToggleVoice, PlayOrResume, ApplyFullScreen,
clickHandlerRegistered не дал ни одной строки - правки поиска не потребовались.

Проверка copy_check (второй прогон; в первом было 2 ошибки компиляции новых файлов, см. секцию
"Неверно или неточно", после правки всё зелёное):

- build exit 0, test exit 0, отказов 0.
- DanceLab.Core.Tests: Passed! Failed: 0, Passed: 1085, Skipped: 2 (было 1085, 2 пропуска - совпадает).
- DanceLab.Capture.Tests: Passed! Failed: 0, Passed: 93 (было 93 - совпадает).
- DanceLab.Voice.Tests: Passed! Failed: 0, Passed: 22, Skipped: 1 (было 22, 1 пропуск - совпадает).
- DanceLab.View.Tests: Passed! Failed: 0, Passed: 2400, Skipped: 0 (без изменений, новых фактов нет).

Итоговые размеры после правок компиляции: MainWindow.cs 595, WindowJournal.cs 56, WindowKeys.cs 66.

## Неверно или неточно

- Частный бриф предлагал обращения вида window.RepoRoot(), но RepoRoot() оказался статическим членом
  окна (MainWindow.Other.cs: internal static string RepoRoot()): доступ через экземпляр даёт CS0176.
  В WindowJournal.Start обращения заменены на MainWindow.RepoRoot() (единственное отступление от
  дословного префикса window.; поведение не меняется).
- В новом WindowKeys.cs не хватило using DanceLab.Core.Flow для enum Stage (CS0103): строка добавлена
  с пометкой. Первый прогон copy_check падал на этих двух ошибках, второй зелёный.
- Общий бриф требует "каждый затронутый файл не больше 200 строк кода": MainWindow.Input.cs (577 строк)
  и MainWindow.Journal.cs (165) тронуты однострочной заменой доступности по прямому разрешению частного
  брифа; уменьшать их в этой задаче нельзя (файлы вне списка правок). MainWindow.cs после задачи 595 -
  в верхней границе ожидаемых 575-595, дальнейшее дробление не входит в шаг 1.

## Пропущено

- Нет. Новые тесты не заводились по пункту 5 частного брифа; число фактов всех проектов прежнее.

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка mw1): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2400 (без новых фактов), отказов 0.
- `WindowJournal.cs` и `WindowKeys.cs` прочитаны целиком; тела совпадают с прежними кусками конструктора (сверены с исходными строками главного файла). Сверка строк (split_norm.cjs, префиксы `window.` и `MainWindow.`): не совпали три, объявление поля клавиатурного ввода (стало внутренним) и две строки обёртки лямбды. Сверка отступов (pairs_norm.cjs): в главном файле и в четырёх частях окна 0 пар, изменившихся только пробелами.
- Отступление исполнителя принято: `RepoRoot()` статический член окна, поэтому обращение `MainWindow.RepoRoot()` вместо `window.RepoRoot()`.
- Ожидание 575-595 строк кода: факт 595, на верхней границе.
- Поведение проверяется прогоном с окном после слияния волны (клавиши и журнал сеанса).
- Расход: 38 вызовов, около 1,43 миллиона токенов.
