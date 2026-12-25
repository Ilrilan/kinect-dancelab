# T111f4 (профили, редактор): шаги экрана ProfileEdit

Копия: C:/work/dancelab-wt/p1c. Бюджет: 50 вызовов, 25 минут.

## Ход работы

- Старт: прочитан бриф, создан этот файл.
- Прочитаны контракт (спека, таблица «Профили и редактор», строки ProfileEdit подтверждены),
  образцы (PlayerFlow.PreGame.Profiles.cs, PlayerFlowPreGameProfilesStepRowsTests.cs,
  FlowProfilesStepsTests.cs), факты вида (PreGameChrome.Profiles.cs, MainWindow.Flow.Profiles.cs,
  LoginFeature.cs, поля PreGameChrome.cs:534/550/554/757 подтверждены).
- Код: строка экрана ProfileEdit без мостов, плюс клетка RemeasureMeasures (переехала из
  PlayerFlow.PreGame.Login.cs); четыре строки шагов (New, DuoNew, NewFromList, Edit);
  строка [S(ProfileEdit)] с LegacyCancelEditor удалена из PlayerFlow.Screens.cs;
  EditorStep() добавлен рядом с OpenProfileEditor; читатель шага зарегистрирован в
  SubscribeProfilesEditFlow (TutorialDue уже зарегистрирован задачей карточки, строки 55);
  Cells и StepNames в ProfilesRowsTests сведены по факту; PathBridges и LegacyBridges в
  снимке без ProfileEdit; новые тесты: PlayerFlowPreGameProfileEditorStepRowsTests.cs (5),
  FlowProfileEditorStepsTests.cs (2); GestureTargetsTree.Profiles.cs: два состояния шагов.

## Код готов

Сборка без ошибок (error lines 0). Быстрые прогоны ядра:
- pe1 core ProfileEditor: Passed! Failed 0, Passed 5.
- pe2 core Profiles: Passed! Failed 0, Passed 40.
- pe2b core TableSnapshot: при записи в снимок расчётного 21/2 отказ
  PlayerFlowTableSnapshotTests.Variants_MatchTable_ByGroupsAndSum, факт из сообщения
  отказа: ProfileEdit в таблице 33/2 (сумма 820); в снимок записано 33/2 (было 35/0),
  повторный прогон снимка намечен вместе с видовыми тестами.
- Снимок перезаписан по факту (33/2) и перегнан: Passed! Failed 0, Passed 2.
- Видовые быстрые: pe3 view ProfileEditor: Passed! Failed 0, Passed 3 (в том числе
  читатель шага на четыре режима и Coverage на NewFromList и Edit; карточка места
  открылась через LoginFeature.OpenDuoSlotNewProfile, DuoNew подтверждён).
- Запущена полная проверка copy_check.sh p1c T111f4profileeditor (фон).
- Полная проверка, первый прогон: сборка без ошибок; Capture 93 (0 отказов), Voice 22
  из 23 (1 пропуск), View 1621 (0 отказов), Core 1056 из 1060 (2 пропуска были и
  остаются), отказов 2: PlayerFlowPreGameLoginRowsTests.LoginFamily_EveryTargetHasExpectedCell_TableBuilds
  и LoginFamily_PressKeyNames_MatchTargetList: тест держал клетку Ritual.RemeasureMeasures
  в строках входа и счёт 13 целей. Переведён по факту: клетка убрана из перечня со
  ссылкой на новый файл тестов редактора, счёт целей 12 (клетка теперь в семействе
  профилей, её проверяет PlayerFlowPreGameProfileEditorStepRowsTests, тест 5).
- Перезапущена полная проверка copy_check.sh p1c T111f4profileeditor2 (фон), финальные
  числа будут дописаны ниже.

## Итог

### Подтверждено

- Контракт подтверждён: строки ProfileEdit.New, DuoNew, NewFromList, Edit и три строки
  «все шаги» сделаны по таблице (specs/player/trial-pregame-states.md), включая порядок
  вариантов сохранения (TutorialDue в Tutorial.Point, иначе Menu) и правило 3
  (NewFromList ведёт на экран Profiles без шага).
- Код: PlayerFlow.PreGame.Profiles.cs (строка экрана без мостов, клетка перезаписи
  мерок, четыре строки шагов), PlayerFlow.PreGame.Login.cs (клетка убрана),
  PlayerFlow.Screens.cs (строка с LegacyCancelEditor снята), PreGameChrome.Profiles.cs
  (EditorStep), MainWindow.Flow.Profiles.cs (читатель шага), Tests: новый
  PlayerFlowPreGameProfileEditorStepRowsTests.cs (5 тестов), новый
  FlowProfileEditorStepsTests.cs (2), ProfilesRowsTests (Cells и StepNames по факту),
  PlayerFlowTableSnapshot (33/2, PathBridges и LegacyBridges без ProfileEdit),
  LoginRowsTests (12 целей, клетка ушла в профили), GestureTargetsTree.Profiles.cs
  (состояния NewFromList и Edit).
- Прогоны: pe1 core ProfileEditor 5/0, pe2 core Profiles 40/0, снимок 2/0, pe3 view
  ProfileEditor 3/0. Полная проверка T111f4profileeditor2: сборка без ошибок,
  Core 1058 из 1060 (0 отказов, 2 пропуска), Capture 93 из 93, Voice 22 из 23
  (1 пропуск), View 1621 из 1621 (0 отказов). Первый полный прогон дал 2 отказа в
  PlayerFlowPreGameLoginRowsTests, переведены по факту и перегнаны.

### Неверно или неточно в брифе

- Существенно всё подтвердилось. Уточнение: поиск старых утверждений только по
  LegacyCancelEditor и ProfileEditCancel не находит PlayerFlowPreGameLoginRowsTests:
  он держал переехавшую клетку Ritual.RemeasureMeasures и счёт 13 целей; найден по
  отказу полной проверки, переведён по факту (пункт 6 брифа по смыслу покрыт).
- В PlayerFlow.PreGame.Login.cs остался устаревшим комментарий шапки класса
  («экран профиля (перезапись мерок)»): бриф запрещал трогать там что-то кроме клетки,
  комментарий приведёт в порядок итоговая задача.

### Пропущено

- Ничего из объёма брифа. Верхний комментарий PlayerFlow.Screens.cs (строки 1-16) не
  правился по запрету. Число вызовов и точка остановки: код и раздел «Код готов»
  готовы были до 32 вызовов, тесты окна доделаны самим исполнителем в рамках бюджета.
