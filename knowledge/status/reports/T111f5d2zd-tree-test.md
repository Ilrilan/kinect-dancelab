
# T111f5d2zD: заключительные проверки перевода кнопок

Задача: тест обхода дерева экранов (у каждой цели жеста есть объявленная команда, кроме явных исключений), переименование метода теста, вынос заглушки узла, отчётные факты об остатках.

## Ход работы

- [x] Контракт прочитан (строки 340-349): zD это тест обхода дерева, исключения пункта d
  (кнопка отладки, сегменты скорости, ползунок кадра, клик по подложке затемнения).
- [x] Правило цели жеста: MainWindow.Input.cs CollectGestureTargets (399): включённая кнопка,
  или Gesture.GetAction, или FlowDecl.GetKind, IsVisible, Tag != no-gesture, границы в окне.
  Дубль правила в тестах уже есть: LayoutFitsTargets.CollectTargets (видимость по Visibility
  вдоль предков, без окна).
- [x] Образцы прочитаны: LayoutFitsScreen.BuildScreen (экраны без окна), LayoutFitsCatalogData
  (NarrowScreens: 34 состояния с фидами), GameChromeCommandsTests (GameChrome без сенсора:
  SetPauseMenu(true), ShowFinal, OpenPauseCamera/OpenPauseViews/OpenPauseSecondRow,
  TurnPauseCameraPage), FlowRecordButtonsTests, FlowMiscButtonsTests (Settings: ShowMethodsPage),
  FlowLoginButtonsTests (Login: «Выбрать профиль» осталась событием ProfileOpened, команды нет).
- [x] Остатки Gesture.SetAction (4 вызова): Band.cs 2, ContentRows.cs 1, PauseBandLayout.cs 1;
  читатели Gesture.GetAction (2): GestureController.cs (мост Activate), MainWindow.Input.cs
  (CollectGestureTargets). Разбор мест: Band.SetBand строит кнопку с действием из BandItem.
- [x] Пишу тест обхода дерева: tests/DanceLab.View.Tests/GestureTargetsHaveCommandsTests.cs
  (113 строк кода) + GestureTargetsTree.cs (82): факт (а) все 24 значения PreGameScreen по
  одному состоянию, факт (б) варианты полосы и рядов (NarrowScreens 34 + 5 дополнений), факт (в)
  игровое оформление без сенсора: верхняя и нижняя полосы, меню паузы, полоса итогов, страницы
  положений паузы, ракурсы эталона паузы, ряд второго ракурса (8 слоёв); исключения пункта d
  явным перечнем, проверяются в обе стороны (команда у цели есть; у исключения команды нет).
- [x] Переименование: WholeTable_MarkedRows_Are28 -> WholeTable_MarkedRows_Are29
  (tests/DanceLab.Core.Tests/PlayerFlowPreGameBridgeTests.cs, комментарий уже говорил про 29).
- [x] Вынос заглушки узла: tests/DanceLab.View.Tests/FlowPreGameActionsStubNode.cs (74 строки
  кода), FlowPreGameActionsTests.cs ужался до 143 строк кода; лишние using сняты
  (в проекте TreatWarningsAsErrors).
- [x] Классификация new BandItem( (скрипт .pm/banditem_zd.cjs, аргумент 2: CommandKind -> команда,
  null -> пустой слот, остальное -> действие): действия остались только в двух файлах:
  PreGameChrome.Card.cs:237-244 - 5 ступеней скорости карточки ((Action)Pick), и
  PreGameChrome.SceneParams.cs:237-240 - 4 кнопки полосы высоты («− 1 см», «+ 1 см», «по сенсору»,
  «‹ Диагональ»); полоса высоты открывается только по «Высота сенсора ›», в обход по умолчанию
  не входит. Прочие 70 конструкций: команды или пустые слоты (Card.cs ещё 4 null-слота).
  Остатки Gesture.SetAction: Band.cs 2 вызова (SetBand для BandItem с действием), ContentRows.cs 1,
  PauseBandLayout.cs 1; читатели Gesture.GetAction: GestureController.cs 1 (мост Activate),
  MainWindow.Input.cs 1 (CollectGestureTargets).
- [x] Прогон новых тестов: сначала сборка падала без -p:NuitrackNet (nuitrack.net.dll вне гита,
  путь даёт copy_check.sh); затем отказ «FlowDecl.GetKind вне потока элемента» (DependencyObject.GetValue
  требует STA-поток), проверка команд перенесена внутрь STA-блока (GestureTargetsTree.CheckState
  строит состояние и там же обходит дерево; BuildScreen вызывать нельзя, он сам внутри StaRunner).
  Уточнения правила: экран Login у окна целей жеста не собирает (GestureRoot null), не отказ;
  «Полная настройка» в активных шагах (шаг места, показы точек, повтор, точность низка) прячет
  все кнопки вида, целей нет, штатно (в обходе допущено только для shows SceneSetup).
- [x] Итог прогона класса GestureTargetsHaveCommandsTests: факт (в) игровое оформление, прошёл;
  факт (а) 24 экрана, 4 отказа: ступени скорости карточки записи «0,5×», «1×», «1,5×», «2×»
  (цели жеста с действием, команды нет; PreGameChrome.Card.cs:237-244, (Action)Pick);
  факт (б) варианты, те же 4 кнопки в трёх состояниях карточки (12 отказов). Прочие цели всех
  24 экранов, вариантов и восьми слоёв игрового оформления имеют команды. Ступени скорости
  карточки не входят в перечень исключений пункта d, по брифу не перевожу, это находка для
  отдельной задачи; два факта остаются красными до её выполнения.
- [x] Прогон copy_check.sh: bash /c/work/dancelab/.pm/copy_check.sh s52-zd f5d2zd.
  Build exit 0. Тесты: Core 985 (983 passed, 2 skipped, 0 failed), Capture 93 (0 failed),
  Voice 23 (22 passed, 1 skipped, 0 failed), View 1360 = 1357 + 3 новых факта (1358 passed,
  2 failed). Отказов 2, оба мои: ступени скорости карточки записи, остаток вне перечня
  исключений пункта d (см. выше). Переименование и вынос заглушки ошибок не дали.

## Итоговые факты

- Размеры файлов (node .pm/locfile.cjs): GestureTargetsHaveCommandsTests.cs 99,
  GestureTargetsTree.cs 123, FlowPreGameActionsTests.cs 143 (было 213 строк кода),
  FlowPreGameActionsStubNode.cs 74, PlayerFlowPreGameBridgeTests.cs 154.
- Остатки Gesture.SetAction (4 вызова): Band.cs 2 (SetBand строит кнопку из BandItem с
  действием), ContentRows.cs 1, PauseBandLayout.cs 1. Читатели Gesture.GetAction (2):
  GestureController.cs 1 (мост в Activate), MainWindow.Input.cs 1 (CollectGestureTargets).
- new BandItem( с действием: PreGameChrome.Card.cs 5 (строки 237-244, ступени скорости
  «0,5×» «1×» «1,5×» «2×», (Action)Pick), PreGameChrome.SceneParams.cs 4 (строки 237-240,
  полоса высоты «− 1 см» «+ 1 см» «по сенсору» «‹ Диагональ»; в обходе по умолчанию не
  видна, открывается командой «Высота сенсора ›»). Пустые слоты (null): PreGameChrome.Card.cs 4.
  Прочие конструкции (61 из 70) несут команды. Классификация скриптом .pm/banditem_zd.cjs.
- Отличия обхода от CollectGestureTargets окна: видимость по свойству Visibility вдоль
  предков до корня (окно не показано, IsVisible недоступен); без проверки границ к окну;
  проверка FlowDecl.GetKind выполняется в STA-потоке (GetValue требует поток элемента);
  экран Login у окна целей не собирает (GestureRoot null), то же в обходе.

## Дополнение по решению ведущего (25.12.2026)

Решение: ступени скорости карточки записи (PreGameChrome.Card.cs:237-244) относятся к
исключению пункта d «сегменты скорости», тот же переключатель скорости, что на игровом
экране, командой таблицы не становится.

Сделано:
- Для экранов до игры введён явный перечень исключений (GestureTargetsTree.cs,
  RecordSpeedExceptions + константа RecordSpeedStepCount = 4). Проверка в обе стороны в
  CheckState: цель без команды вне перечня, отказ; у исключения объявлена команда, отказ
  (исключение больше не исключение). В заголовке теста перечень дополнен (решение ведущего
  25.12.2026).
- Кнопку «Выбрать профиль» на входе не трогал (GestureRoot на входе пуст, отдельная задача
  ведущего).

Как найдены элементы исключения (структурно, без подписей):
- панель полосы, прямой потомок корневой сетки chrome в строке 3 (ряд полосы, T110y2);
  исключение, первые 4 кнопки этой панели (RecordSpeedSteps.Length, PreGameChrome.cs:475-481;
  массив приватный, тестам не виден, число держится константой в тесте: при изменении ряда в
  production новая ступень всплывёт отказом «цель без команды»);
- исключение действует только на экране Record (chrome.CurrentScreen == Record), полоса
  карточки всегда несёт ступени, «Ракурс ›» и «Старт» (Card.cs:232-251);
- проверка «у исключения появилась команда» смотрит те же 4 элемента по ссылке.
- Хрупких мест два: привязка к строке 3 корневой сетки (перестановка полосы в разметке
  уведёт исключение, тогда ступени всплывут отказом «цель без команды», тихого пропуска нет)
  и константа 4 (изменение RecordSpeedSteps ловится тем же отказом). По подписи искать не
  пришлось.

Числа прогонов:
- GestureTargetsHaveCommandsTests: 3 факта прошли, отказов 0 (было 2 отказа на ступенях).
- Весь проект View: Passed 1360, Failed 0, Total 1360 (ожидание View 1360, сошлось).
- Проект Core: Passed 983, Skipped 2, Total 985, Failed 0 (ожидание Core 985, сошлось).
  Замечание: первый проектный запуск Core был пустым (сборка уровня решения кладёт
  Core.Tests в bin/x64/Debug, проектный запуск ищет bin/Debug; пересобран проект, прогоны
  повторены).
