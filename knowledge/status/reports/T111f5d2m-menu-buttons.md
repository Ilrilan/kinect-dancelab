# T111f5d2m, часть menu: кнопки семейства подают команды напрямую

Статус: готово

## Подтверждено

| Кнопка | Файл:строка | Цель | Было | Стало |
|---|---|---|---|---|
| Танцевать | PreGameChrome.Menu.cs:49 | Record.Dance | лямбда Show(Styles) (обработчик Click + Gesture.SetAction от SetBand) | BandItem(Press, Record.Dance), без Click и жеста |
| Обучение | PreGameChrome.Menu.cs:50 | Tutorial.Open | лямбда TutorialRequested?.Invoke() | BandItem(Press, Tutorial.Open) |
| Настройка сцены | PreGameChrome.Menu.cs:51 | SceneSetup.Requested | лямбда SceneSetupRequested?.Invoke() | BandItem(Press, SceneSetup.Requested) |
| Параметры сцены | PreGameChrome.Menu.cs:52 | SceneParams.Open | лямбда SceneParamsRequested?.Invoke() | BandItem(Press, SceneParams.Open) |
| 3D сцена | PreGameChrome.Menu.cs:53 | Scene3d.Open | лямбда Scene3dRequested?.Invoke() | BandItem(Press, Scene3d.Open) |
| Настройки | PreGameChrome.Menu.cs:54 | Settings.Open | лямбда SettingsRequested?.Invoke() | BandItem(Press, Settings.Open) |

Подписки сняты (подъёмов не осталось ни в tools/player_trial, ни в tests/DanceLab.View.Tests):
- MainWindow.Flow.Misc.cs: TutorialRequested, SettingsRequested;
- MainWindow.Flow.Scene.cs: SceneParamsRequested, Scene3dRequested.
Подписка осталась: SceneSetupRequested (MainWindow.Flow.Scene.cs) — остались подъёмы кивков
вне меню (PreGameChrome.SceneCheck.cs:214, PreGameChrome.SceneParams.cs:134) и подписки в
тестах (FlowSceneButtonsTests.cs:135, GestureHeadTests.cs:211).
Объявления сняты вместе с подписками (CS0067 при TreatWarningsAsErrors): TutorialRequested,
SceneParamsRequested, Scene3dRequested, SettingsRequested (PreGameChrome.cs); объявление
SceneSetupRequested осталось. Объявления были не «около 900-1020», а в блоке 1095-1190.
Новых фактов: 6 (tests/DanceLab.View.Tests/FlowMenuButtonsTests.cs, 172 строки кода).
Тесты-читатели: правок не потребовалось (перечень в ходе работы).
Размеры (locfile.cjs): Menu.cs 35, Flow.Scene.cs 106, Flow.Misc.cs 74, PreGameChrome.cs 981
(до задачи был длиннее нормы, стал короче на 15), FlowMenuButtonsTests.cs 172.
Итог copy_check (bash /c/work/dancelab/.pm/copy_check.sh s50-menu f5d2mmenu2, второй прогон):
build exit 0, ошибок 0; Core 978 (976 прошло, 2 пропущено, отказов 0); Capture 93, отказов 0;
Voice 23 (22 прошло, 1 пропущен); View 1270, отказов 0; test exit 0. Первый прогон
(f5d2mmenu) падал на 4 моих фактах (двойное прикрепление Root), исправлено, см. ход работы.
Регистрации T111f5d2a3 не менялись (git diff: правки только строк подписок, комментариев
и объявлений; Register...FlowActions и реализации узлов вне диффа).

## Неверно или неточно

- Бриф (строка 21): объявления событий «около строк 900-1020» — фактически блок объявлений
  в PreGameChrome.cs:1095-1190 (файл разросся с даты фактов), сняты объявления на 1107-1134.
- Подписка TutorialRequested несла устаревший комментарий «✋ Обучение» в шапке (S80, T78):
  единственным подъёмом события была кнопка меню (поиск по имени события), шапка его не
  поднимала; комментарий поправлен при снятии подписки.
- Ожидание брифа «View 1264» относится к числу до задачи: с 6 новыми фактами стало 1270,
  отказов 0, противоречия нет.
- Случаев смены поведения не найдено: мышь (ClickEvent, в том числе подъёмы регрессий
  PreGameMenuRegression.cs:63 и :150) идёт через PointerInput и ту же команду таблицы
  (маршалер на UI-потоке исполняет сразу, MainWindow.cs:1630; строки Press всех шести целей
  есть, гардов нет); жест в игровом оформлении ведёт та же таблица. Разница только в
  строках журнала flow (базели перезаписывает задача z) и в жесте по командным кнопкам в
  отладочном оформлении: раньше мост поднимал Click, теперь ничего (К3, решено владельцем
  по умолчанию в контракте). Прогон с окном (pregame) не запускал: это приёмка ПМ после
  слияния партии, брифом не заказан.

## Пропущено

Нет.

## Сделанные правки

- tools/player_trial/PreGameChrome.Menu.cs: шесть кнопок меню переведены на конструктор
  BandItem с командой (CommandKind.Press + цель из Targets.PreGame): Танцевать →
  Record.Dance, Обучение → Tutorial.Open, Настройка сцены → SceneSetup.Requested,
  Параметры сцены → SceneParams.Open, 3D сцена → Scene3d.Open, Настройки → Settings.Open.
  Лямбды Show/TutorialRequested и пр. сняты (обработчик Click и Gesture.SetAction ставит
  Band.SetBand только кнопкам с действием).
- tools/player_trial/MainWindow.Flow.Scene.cs: подписки SceneParamsRequested и
  Scene3dRequested сняты (подъёмов не осталось); подписка SceneSetupRequested осталась.
- tools/player_trial/MainWindow.Flow.Misc.cs: подписки TutorialRequested и
  SettingsRequested сняты (подъёмов не осталось); TutorialSkipRequested и
  TutorialSpeakerToggled остались; тела действий (OpenTutorialFromHeader,
  ShowSettingsScreen и пр.) сохранены для регистраций.
- tools/player_trial/PreGameChrome.cs: сняты объявления TutorialRequested,
  SceneParamsRequested, Scene3dRequested, SettingsRequested (ни подъёмов, ни читателей,
  иначе CS0067); SceneSetupRequested остался. Файл только в части объявлений.
- Новый тест tests/DanceLab.View.Tests/FlowMenuButtonsTests.cs, 6 фактов: (а) шесть кнопок
  несут Press нужных целей без действия жеста; (б) «Танцевать» даёт ровно одну команду
  Record.Dance через PointerInput; (в) «Настройки» дают Settings.Open, экран без окна не
  меняется; (г) три кнопки сцены дают по одной команде; (д) «Обучение» даёт Tutorial.Open;
  (е) без входа и таблицы шесть нажатий экран не меняют.
- Первый прогон View упал на 4 новых фактах: BuildChrome прикреплял Root, а SetupInput
  прикреплял второй раз («уже является логическим дочерним»). Исправлено: факты с
  PointerInput строят хром без BuildChrome (как FlowSceneButtonsTests). Перегон фильтром:
  6 из 6 прошли. Тесты-читатели не потребовались: в tests/DanceLab.View.Tests подписки
  есть только на оставшееся событие SceneSetupRequested (FlowSceneButtonsTests.cs:135,
  GestureHeadTests.cs:211), через ClickEvent кнопки меню в тестах не нажимаются
  (MenuSettingsButton читает только SettingsScreenTests.cs:46 на NotNull).
- Регистрации T111f5d2a3 не менялись: git diff показывает правки только строк подписок,
  комментариев и объявлений; блоки Register...FlowActions и явные реализации узлов не
  входят в дифф. Тела-заглушки a3 к целям меню не относились (замены g/h уже слиты).
- Размеры (строк кода, без комментариев): PreGameChrome.Menu.cs 35, MainWindow.Flow.Scene.cs
  106, MainWindow.Flow.Misc.cs 74, PreGameChrome.cs 981 (был длиннее нормы до задачи,
  стал короче на 15), FlowMenuButtonsTests.cs 172.

## Ход работы

- Прочитан бриф; контракт (trial-architecture.md:341, пункт d, задача m); факты raise
  (разделы 1 и 3) и gesture-paths; регистрации a3 (MainWindow.Flow.Scene.cs / Misc.cs,
  образец FlowSceneButtonsTests.cs от задачи g).
- Состояние к началу задачи: задачи d, f, g, h слиты. Задача g уже сняла подписку
  SceneParamsSaveRequested; её комментарий называет пункты меню «другой задачей» — это моя.
- Подъёмы пяти событий (поиск по ASCII-именам tools/player_trial + tests): все пять
  поднимаются только на кнопках меню (Menu.cs:45-50), у SceneSetupRequested есть ещё
  кивки SceneCheck.cs:214 и SceneParams.cs:134. Читатели: подписки окна Scene.cs:50,54,55
  и Misc.cs:31,38. В tests подписки только на SceneSetupRequested (FlowSceneButtonsTests.cs:135,
  GestureHeadTests.cs:211) — событие остаётся, тесты не задеты.
- Вывод: после перевода у TutorialRequested, SceneParamsRequested, Scene3dRequested,
  SettingsRequested не останется ни подъёмов, ни читателей — подписки и объявления снять;
  у SceneSetupRequested подъёмы остаются — подписка и объявление остаются.
- Регрессии жмут кнопки меню подъёмом ClickEvent: PreGameMenuRegression.cs:63 («Настройки»),
  :150 («Параметры сцены»). Кнопка с командой кормит PointerInput (handledEventsToo),
  маршалер UserInput на UI-потоке исполняет сразу (MainWindow.cs:1630), строки Press всех
  шести целей в таблице есть (PlayerFlow.PreGame.Record.cs:23, Misc.cs:36-37, Scene.cs:27-29),
  гардов на эти цели нет. Тот же путь уже проверен на слитых задачах g/h.
- Тела-заглушки a3 (MethodsPage, HoldPage, Height, DiagonalStep, Profile.Save, Profile.Delete,
  Ritual.Remeasure) к целям меню не относятся: у шести целей меню тела настоящие (замены
  заглушек g/h уже слиты), для меню замен заглушек не требуется.

## План

1. Прочитать контракт (specs/player/trial-architecture.md, пункт d, T111f5d2), факты raise и gesture-paths, отчёты a2-menu и a3-integration.
2. Прочитать файлы задачи: PreGameChrome.Menu.cs, образцы Band.cs / GameChrome.NoButton.cs, объявления PreGameChrome.cs (~900-1020), окна MainWindow.Flow.Scene.cs / MainWindow.Flow.Misc.cs.
3. Перевести кнопки на команды, снять обработчики.
4. Новый тест FlowMenuButtonsTests.cs.
5. Прогнать copy_check.sh s50-menu f5d2mmenu.
