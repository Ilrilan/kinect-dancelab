# T111f8cl6: снятие восьми статических пересылок главного окна к фичам

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/cl6-forwarders (ветка cl6-forwarders)
План замен: C:/work/dancelab/.pm/briefs/plans/cl6.json

## Ход работы

- Брифы прочитаны (общий и частный), файл отчёта создан, дальше пробный прогон плана.
- Пробный прогон: файлов 14, замен 27, SUSPECT 0, WARN 2 (тесты DanceLab.View.Tests с интерполированными строками, замен в них нет), MISSING 0, ERROR 0. Совпадает с ожидаемыми числами брифа.
- Рабочий прогон: APPLIED файлов 14, замен 27.
- Руками сняты восемь строк пересылок с хвостовыми пометками доступа: MainWindow.Duo.cs (CollectBodySpots, DuoDemoProfiles), MainWindow.Card.cs (GameTrackTitle), MainWindow.Advisor.cs (AdvisorFailNote), MainWindow.Settings.cs (CreateDarkComboBoxStyle, CreateDarkComboBoxItemStyle), MainWindow.Views.cs (YawRad), MainWindow.SceneCheck.cs (DemoSceneParams). Док-комментариев только над пересылкой не было ни на одной; заголовки разделов сохранили оставшихся членов. Дальше сборка проекта.
- Промежуточная сборка PlayerTrial.csproj: exit 0, 0 ошибок, 0 предупреждений.

## Сделано

- Утилита замен по плану cl6.json: пробный прогон 14 файлов, 27 замен, SUSPECT 0, WARN 2 (два файла тестов DanceLab.View.Tests с интерполированными строками, замен в них нет), MISSING 0, ERROR 0; рабочий прогон APPLIED 14 файлов, 27 замен. Совпадает с ожидаемыми числами частного брифа.
- Руками (точечная замена, по одной строке) сняты восемь статических пересылок вместе с хвостовыми пометками доступа; док-комментариев только над пересылкой не было ни на одной, заголовки разделов сохранили оставшихся членов. Замечание: утилита заменила голое имя и в объявлении самой пересылки, поэтому каждая строка удалена целиком.

| Имя окна | Читатели | Файл, строка до снятия |
|---|---|---|
| CollectBodySpots(frame, trackerId) | LoginFeature.CollectBodySpots | MainWindow.Duo.cs, 41 |
| DuoDemoProfiles() | LoginFeature.DuoDemoProfiles | MainWindow.Duo.cs, 49 |
| GameTrackTitle(seq, gameForm, entry) | RecordCardFeature.GameTrackTitle | MainWindow.Card.cs, 40 |
| AdvisorFailNote(reason) | HistoryFeature.AdvisorFailNote | MainWindow.Advisor.cs, 35 |
| CreateDarkComboBoxStyle() | SettingsFeature.CreateDarkComboBoxStyle | MainWindow.Settings.cs, 37 |
| CreateDarkComboBoxItemStyle() | SettingsFeature.CreateDarkComboBoxItemStyle | MainWindow.Settings.cs, 39 |
| YawRad(cam) | ViewsFeature.YawRad | MainWindow.Views.cs, 59 |
| DemoSceneParams() | SceneCheckFeature.DemoSceneParams | MainWindow.SceneCheck.cs, 28 |

- Самопроверка отступов (pairs_norm), требование wsonly 0, все 14 изменённых файлов:
  Input/InputWindowHost.cs: pairs 2, same 0, wsonly 0, differs 2, unpaired 0
  MainWindow.Advisor.cs: pairs 1, same 0, wsonly 0, differs 0, unpaired 1
  MainWindow.Card.cs: pairs 1, same 0, wsonly 0, differs 0, unpaired 1
  MainWindow.Duo.cs: pairs 2, same 0, wsonly 0, differs 0, unpaired 2
  MainWindow.SceneCheck.cs: pairs 1, same 0, wsonly 0, differs 0, unpaired 1
  MainWindow.Settings.cs: pairs 2, same 0, wsonly 0, differs 0, unpaired 2
  MainWindow.Views.cs: pairs 1, same 0, wsonly 0, differs 0, unpaired 1
  Regression/CatalogRingCardsRegression.cs: pairs 2, same 0, wsonly 0, differs 2, unpaired 0
  Regression/DuoNoVideoRegression.cs: pairs 4, same 0, wsonly 0, differs 4, unpaired 0
  Regression/PreGameDemoHistoryRegression.cs: pairs 4, same 0, wsonly 0, differs 4, unpaired 0
  Shots/TourRunner.cs: pairs 1, same 0, wsonly 0, differs 1, unpaired 0
  Startup/StartupProfileShots.cs: pairs 3, same 0, wsonly 0, differs 3, unpaired 0
  Startup/WindowChromeSetup.cs: pairs 1, same 0, wsonly 0, differs 1, unpaired 0
  Startup/WindowStartup.cs: pairs 1, same 0, wsonly 0, differs 1, unpaired 0
- Размеры, до и после (locfile; до для файлов окна из чисел частного брифа, после измерено; держатели и MainWindow.cs задача не трогает):
  MainWindow.cs 172 и 172 (не менялся, нет в списке изменённых)
  MainWindow.Duo.cs 126 и 124
  MainWindow.Card.cs 119 и 118
  MainWindow.Advisor.cs 42 и 41
  MainWindow.Settings.cs 48 и 46
  MainWindow.Views.cs 85 и 84
  MainWindow.SceneCheck.cs 36 и 35
  Остальные восемь изменённых файлов число строк кода не изменили (переименования идентификаторов): InputWindowHost 107, CatalogRingCardsRegression 152, DuoNoVideoRegression 133, PreGameDemoHistoryRegression 173, TourRunner 181, StartupProfileShots 193, WindowChromeSetup 65, WindowStartup 143.
- Строк длиннее 200 символов замены не создали (в плюс-строках диффов таких нет); найденные длинные строки в файлах окна существовали до задачи.
- Полная проверка `bash /c/work/dancelab/.pm/copy_check.sh cl6-forwarders cl6`: сборка exit 0, error CS 0, 0 Warning(s), четыре строки Passed!, отказов 0:
  Passed! Core 1085 passed, 2 skipped, total 1087
  Passed! Capture 93, total 93
  Passed! Voice 22 passed, 1 skipped, total 23
  Passed! View 2480, total 2480
- Число тестов до и после одинаковое: Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск), View 2480 (фактическое).

## Неверно или неточно

- Нет. Числа утилиты, размеры файлов и числа тестов совпали с ожидаемыми из частного брифа.

## Пропущено

- Нет.


## Первый контур ведущего (22:37 мск)

Проверено по копии cl6-forwarders против базы 726efac6.

- Порог по журналам копии: сборка без ошибок и предупреждений, четыре строки прохождений, отказов 0, вида 2480.
- Дифф кода: 14 файлов, 18 добавленных и 26 снятых строк; пары строк 26, изменившихся только пробелами 0.
- Перевод читателей объяснён механической заменой по плану: 18 пар строк, добавленных строк без пары нет.
- Остальные строки прочитаны: восемь снятых строк пересылок, по одной на каждый метод из таблицы брифа, с их хвостовыми пометками доступа.
- Сверка списком имён: в MainWindow.cs не осталось ни одного объявленного имени плана; объявления всех восьми пересылок сняты (исполнитель подтвердил по сборке).

Принятые отклонения

- Нет.

Размеры: MainWindow.Duo.cs 126 -> 124, MainWindow.Card.cs 119 -> 118, MainWindow.Advisor.cs 42 -> 41, MainWindow.Settings.cs 48 -> 46, MainWindow.Views.cs 85 -> 84, MainWindow.SceneCheck.cs 36 -> 35 строк кода; MainWindow.cs 172 без изменений.

Расход: один исполнитель, 29 вызовов и около 0,48 миллиона токенов, 5 минут.
