# T111f8cl5: зачистка после цепочки держателей главного окна

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/cl5-cleanup (ветка cl5-cleanup, от main)
План замен: C:/work/dancelab/.pm/briefs/plans/cl5.json

## Ход работы

- Отчёт создан.
- Пробный прогон плана: 7 файлов, 39 замен, SUSPECT 3 (объявления в MainWindow.Solver.cs), WARN 0.
  Совпадает с ожиданиями ведущего (7 файлов, 39 замен, SUSPECT 3, WARN нет).
- Рабочий прогон --apply: APPLIED files 7, replacements 39.
- Часть А: члены Aims, PassAims, Acting добавлены в конец SceneSetupState.cs (док-комментарии
  перенесены слово в слово, хвостовые пометки доступа не переносились); три объявления и их
  док-комментарии сняты в MainWindow.Solver.cs (маркер блока T111f8mw оставлен над preGameFlow).
- Часть Б: в MainWindow.cs сняты блоки по пунктам 1-9. Замечание: в диапазоне строк 372-381
  кроме трёх названных заголовков стоял четвёртый, «Показ перед первым прохождением» (строка 376);
  снят тоже, иначе не выполняется требуемый конец класса (RestartDiagActive, скобка класса).
- Часть В: FieldOf и SetField сняты в FlowSceneSetupClockTests.cs и FlowSceneSetupSolverTests.cs
  (док-комментариев у них не было); в FlowSceneSetupStepsTests.cs у SetupAt снят четвёртый
  параметр, строка присваивания заменена на заданную, TypeOfStage снят целиком.
- Часть Г: CarrierState.cs строки 57-67 начала комментариев выровнены (два пробела после самого
  длинного объявления блока, StopwatchLike MusicTailClock); DebugPanelView.cs пустая строка
  добавлена перед док-комментарием SoundValue.
- Сборка проекта (PlayerTrial.csproj, свойства из copy_check.sh): exit 0, ошибок и предупреждений нет,
  ручных правок по ошибкам сборки не потребовалось.
- Полная проверка copy_check.sh cl5-cleanup cl5: build exit 0, error 0, четыре Passed!:
  Core 1085 (2 skipped), Capture 93 (0), Voice 22 (1 skipped), View 2480 (0); test exit 0, отказов 0.
  Числа тестов прежние, фактические совпали с ожиданиями ведущего.

## Сделано

Утилита замен (план cl5.json): пробный прогон 7 файлов, 39 замен, SUSPECT 3 (три объявления в
MainWindow.Solver.cs, по одному на правило), WARN 0; рабочий прогон --apply: 7 файлов, 39 замен.
Читатели: window.sceneSetupAims -> window.sceneSetupState.Aims, window.sceneSetupPassAims ->
window.sceneSetupState.PassAims, window.sceneSetupActing -> window.sceneSetupState.Acting; в частях
окна голые имена стали sceneSetupState.Aims, sceneSetupState.PassAims, sceneSetupState.Acting.
Поверхности ISceneSetupSolverHost.SceneSetupAims и host.SceneSetupAims утилита не тронула.

Таблица «окно: держатель и член» (часть А):
- MainWindow.Solver.cs sceneSetupAims -> SceneSetupState.Aims: public List<ScreenAim> Aims { get; } = new();
- MainWindow.Solver.cs sceneSetupPassAims -> SceneSetupState.PassAims: public List<ScreenAim> PassAims { get; } = new();
- MainWindow.Solver.cs sceneSetupActing -> SceneSetupState.Acting: public ScreenPlane? Acting { get; set; }
Док-комментарии переехали слово в слово, хвостовые пометки доступа не переносились; члены добавлены
в конец держателя перед скобкой класса, по пустой строке перед каждым док-комментарием.

Часть Б (MainWindow.cs): сняты пункты 1-9 частного брифа: заголовок «Два игрока» с пустыми строками,
блок «Листание у края экрана» с пустыми строками, осиротевший док-комментарий «До каких часов
проверки итог простоя», два заголовка «Полная настройка сцены», комментарий «музыка короче движения»
(две строки), три заголовка в конце класса («Поза остановки», «Ожидание начальной позы», «Подготовленный
звук игровых ступеней скорости») с пустыми строками, блок «--regress capture», сдвоенные пустые строки
у cardSeq сведены к одной. Конец класса теперь: скобка конструктора, одна пустая строка,
RestartDiagActive с своим комментарием, скобка класса.

Часть В (тесты): FlowSceneSetupClockTests.cs и FlowSceneSetupSolverTests.cs: сняты помощники FieldOf
и SetField (без док-комментариев, читателей нет, константа Private оставлена);
FlowSceneSetupStepsTests.cs: у SetupAt снят параметр string? stageField = null, строка присваивания
записана как window.sceneSetupState.Stage = (SceneSetupStage)Enum.Parse(typeof(SceneSetupStage), step);,
помощник TypeOfStage снят целиком.

Часть Г: CarrierState.cs строки 57-67: начала хвостовых комментариев выровнены в один столбец, два
пробела после самого длинного объявления блока (StopwatchLike MusicTailClock), текст не менялся;
DebugPanelView.cs: пустая строка перед док-комментарием SoundValue.

Размеры (строк кода, до -> после): MainWindow.cs 172 -> 172 (требование брифа выполнено);
SceneSetup/SceneSetupState.cs 35 -> 38; MainWindow.Solver.cs 55 -> 52; MainWindow.SceneSetup.cs
70 -> 70; Regression/PreGameMenuRegression.cs 176 -> 176; Regression/PreGameSceneDemos.cs 114 -> 114;
Regression/PreGameSceneSetupAnswersRegression.cs 191 -> 191; Regression/PreGameSceneSetupExitRegression.cs
130 -> 130; Regression/PreGameSceneSetupPointsRegression.cs 169 -> 169; FlowSceneSetupClockTests.cs
186 -> 178; FlowSceneSetupSolverTests.cs 170 -> 162; FlowSceneSetupStepsTests.cs 166 -> 162;
Features/CarrierState.cs 34 -> 34; DebugPanelView.cs 156 -> 156. Для файлов утилиты и оформления
число кодовых строк не меняется по смыслу правок; «до» для тестов посчитано из снятых строк (8, 8, 4).

Самопроверка отступов (pairs, same, wsonly, differs, unpaired), требование wsonly 0 у всех 14 файлов:
MainWindow.cs 45,0,0,0,45; MainWindow.Solver.cs 9,0,0,3,6; MainWindow.SceneSetup.cs 3,0,0,3,0;
SceneSetupState.cs 9,0,0,0,9; CarrierState.cs 10,10,0,0,0; DebugPanelView.cs 1,0,0,0,1;
PreGameMenuRegression 4,0,0,4,0; PreGameSceneDemos 5,0,0,5,0; PreGameSceneSetupAnswersRegression
6,0,0,6,0; PreGameSceneSetupExitRegression 2,0,0,2,0; PreGameSceneSetupPointsRegression 14,0,0,14,0;
FlowSceneSetupClockTests 10,0,0,0,10; FlowSceneSetupSolverTests 10,0,0,0,10; FlowSceneSetupStepsTests
7,0,0,2,5.

## Неверно или неточно

- Бриф, часть Б пункт 7, называет три заголовка, но в диапазоне строк 372-381 стоял четвёртый,
  «Показ перед первым прохождением» (строка 376); снят тоже, иначе не выполняется требуемый брифом
  конец класса (RestartDiagActive, затем скобка класса).
- Бриф, часть Б пункт 1, говорит о пяти пустых строках под заголовком «Два игрока»; фактически их
  было шесть (строки 139-144), сняты все шесть по диапазону 138-144.
- Ожидание ведущего «SceneSetupState около 39, Solver около 50»: фактически 38 и 52 (посчитано тем же
  счётчиком locfile.cjs; было 35 и 55).
- Бриф оценивал View как «запиши фактические»: фактически 2480, совпало с ожиданием.

## Пропущено

Нет.


## Первый контур ведущего (22:31 мск)

Проверено по копии cl5-cleanup против базы 3c1a9c33.

- Порог по журналам копии: сборка без ошибок и предупреждений, четыре строки прохождений, отказов 0, вида 2480.
- Дифф кода: 14 файлов, 59 добавленных и 125 снятых строк; пары строк 135, изменившихся только пробелами 0.
- Перевод читателей трёх полей решателя объяснён механической заменой имён по плану: 54 пары строк.
- Остальные строки прочитаны: снятые помощники отражения в двух файлах тестов (по восемь строк); упрощение помощника SetupAt в третьем (снят мёртвый параметр и тривиальный помощник TypeOfStage); три объявления в MainWindow.Solver.cs и три новых члена держателя с теми же док-комментариями, типами и начальными значениями; в MainWindow.cs сняты только комментарии и пустые строки (добавленных строк нет, 172 строки кода прежние): заголовки разделов без членов, осиротевшие док-комментарии и блок про листание у края; в CarrierState.cs выровнены начала хвостовых комментариев (текст прежний); в DebugPanelView.cs добавлена пустая строка перед док-комментарием.
- Сверка списком имён: в MainWindow.Solver.cs не осталось ни одного объявленного имени плана.

Принятые отклонения

- В брифе часть Б, пункт 7 называла три заголовка разделов в конце файла, по факту в названном диапазоне строк стояло четыре: исполнитель снял все четыре, как требует описанный конец класса. В пункте 1 названо пять пустых строк, по факту было шесть. Ошибки описания ведущего, на код не влияют.
- Ожидание «держатель около 39, Solver около 50» не совпало: по счётчику 38 и 52.

Размеры: MainWindow.cs 172 -> 172, SceneSetupState.cs 35 -> 38, MainWindow.Solver.cs 55 -> 52, FlowSceneSetupClockTests.cs 186 -> 178, FlowSceneSetupSolverTests.cs 170 -> 162, FlowSceneSetupStepsTests.cs 166 -> 162 строк кода.

Расход: один исполнитель, 51 вызов и около 0,98 миллиона токенов, 12 минут.
