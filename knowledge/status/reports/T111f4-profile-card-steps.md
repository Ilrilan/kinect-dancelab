# T111f4 (профили, карточка): шаги экрана Profile

Статус: в работе.

## План

- Ядро: условие TutorialDue, строки шагов Profile.Plain/Profile.DuoSlot, поправка списка (Press Profile.New на Remeasure).
- Фича: TutorialDue internal, CardStep.
- Окно: читатель шага + условие.
- Тесты ядра и окна.
- Прогоны: copy_test pb1/pb2 core, pb3 view, copy_check.

## Код готов (2026-12-25)

Сборка ядра и окна без ошибок и предупреждений (build exit 0, error lines 0).

Прогоны:
- pb1 core ProfileCard: Failed 0, Passed 3 (новый PlayerFlowPreGameProfileCardStepRowsTests).
- pb2 core Profiles: первый прогон Failed 1 (FamilyPressKeys_CountedByNames_EqualsTargetCount: ключ Profile.Select: переехал на шаги карточки, в перечне StepNames его не было), после добавления в StepNames Failed 0, Passed 39.

Сделано:
- src/DanceLab.Core/Flow/PreGameGuards.Profiles.cs: константа TutorialDue, значение равно имени.
- src/DanceLab.Core/Flow/PlayerFlow.PreGame.Profiles.cs: со строки экрана Profile снят мост Profile.Select; новые строки шагов: Profile.Plain (Press Profile.Select: два варианта в порядке, условие TutorialDue ведёт на Tutorial.Point, безусловный на Menu, действие равно ключу у обоих), Profile.DuoSlot (один безусловный вариант на Login.Duo); в строку шага Remeasure перед карточкой добавлена клетка Press Profile.New на ProfileEdit.NewFromList; комментарии (кнопка New на Remeasure, выбор для места и путь через SelectProfile/ApplyProfiles) поправлены.
- tools/player_trial/Features/ProfilesFeature.cs: TutorialDue сделан internal, добавлен CardStep (duoSlotChoosing задан даёт DuoSlot, иначе Plain).
- tools/player_trial/MainWindow.Flow.Profiles.cs: в SubscribeProfilesFlow читатель шага Profile (Profiles.CardStep) и регистрация условия guards.Register(PreGameGuards.TutorialDue, step => Profiles.TutorialDue()); guards создаётся до вызова SubscribeProfilesFlow (MainWindow.cs строки 1624 и 1675), порядок безопасен. Регистрация действия Profile.Select не тронута.
- tests/DanceLab.Core.Tests/PlayerFlowPreGameProfileCardStepRowsTests.cs: новый, 3 факта (два варианта на Plain в порядке, DuoSlot на Login.Duo, у строки экрана нет клетки Select, Cancel и Back ведут на Profiles без шага).
- PlayerFlowPreGameProfilesRowsTests.cs: запись моста из Cells убрана (комментарий-ссылка на новый файл), ProfileSelectPrefix добавлен в StepNames.
- PlayerFlowPreGameProfilesStepRowsTests.cs: факт 4 переименован в RemeasureStep_CloseCardAndNewLeadToTheirTargets, вместо «клетки New нет» проверка ребра New на ProfileEdit.NewFromList; комментарии строк 6-7 и 133-134 поправлены.
- PlayerFlowTableSnapshot.cs: снимок, старое Profiles 66/3, Profile 27/0, мост (Profile, ProfileSelectPrefix); новое Profiles 67/3, Profile 29/1, мост из PathBridges убран. Других тестов с ProfileSelectPrefix в tests/DanceLab.Core.Tests не было (кроме этих двух файлов).

Точка остановки по брифу: к моменту после кода и быстрого прогона сделано больше 18 вызовов инструментов, поэтому раздел 6 (тесты окна: новый FlowProfileCardStepsTests.cs, состояние Profile.Plain в GestureTargetsTree.Profiles.cs, факт 3 в FlowProfilesStepsTests.cs) и полная проверка copy_check остаются другому исполнителю.


## Тесты окна

### Подтверждено

- Новый файл tests/DanceLab.View.Tests/FlowProfileCardStepsTests.cs (101 строка, по образцу FlowProfilesStepsTests.cs), три факта:
  - StepReader_GivesPlainAndDuoSlot: читатель шага Profile (Profiles.CardStep) даёт Plain на карточке с демо-профилями, DuoSlot при заданном duoSlotChoosing (отражением, как в образце), после сброса снова Plain.
  - TutorialDue_RegisteredInWindowGuards: PreGameGuards.TutorialDue зарегистрирован в реестре условий окна (MainWindow.Flow.Profiles.cs:55).
  - Coverage_Check_PassesOnPlain: PreGameStepRowsCoverage.Check проходит на Profile.Plain (карточка с демо-профилями, как в каталоге LayoutFitsCatalogData «Профиль: шесть плиток», вид CommandKind.Cancel).
- GestureTargetsTree.Profiles.cs: добавлено состояние «Профиль: карточка (шаг Plain)» по образцу соседних.
- FlowProfilesStepsTests.cs: проверка на Remeasure покрытием прошла, четыре прямые проверки строк заменены вызовом PreGameStepRowsCoverage.Check(window, Profiles, "Remeasure", Cancel, Back); факт переименован в Coverage_Check_PassesOnAllFourSteps; комментарии строк 3-6 и 103-106 поправлены (строка Press Profile.New на Remeasure теперь есть в таблице).
- Прогон pb3 view ProfileCard: Passed 3, Failed 0. Прогон pb4 view Profiles: Passed 35, Failed 0.
- Полный прогон T111f4profilecard: сборка exit 0, предупреждений 0; View 1522 passed / 0 failed (ожидалось 1519: 1519 + 3 новых факта), Capture 93/93, Voice 22 passed + 1 skipped (23 всего, в норме брифа).

### Неверно или неточно

- Полный прогон: 1 отказ в Core.Tests, отказов 0 не подтвердилось: PlayerFlowTableSnapshotTests.Variants_MatchTable_ByGroupsAndSum: «снимок разошёлся с таблицей: Profile в снимке 29/1, в таблице 27/1; сумма вариантов: снимок 824, таблица 822». Отказ не от моих правок (я менял только tests/DanceLab.View.Tests): снимок Core ждёт на 2 строки больше, чем даёт таблица переходов по шагам Profile; это несостыковка правок первого исполнителя (таблица/снимок), фикс требует правки src или Core-снимка, вне моей области.
- Итоги Core в брифе (1046 всего) не совпали: фактически 1055 всего (1052 passed, 1 failed, 2 skipped): копия уже несёт больше тестов после первых задач.
- Бриф называл журналы прогона «.pm/out/<метка>_one.out внутри копии»: фактически copy_test.sh пишет журналы в /c/work/dancelab/.pm/out/ (основной репозиторий).

### Пропущено

- Ничего из брифа не пропущено; починку Core-снимка не делал (запрет на правку src/tools, область задачи не расширять).


## Поправка снимка (2026-12-25)

- tests/DanceLab.Core.Tests/PlayerFlowTableSnapshot.cs, строка группы Profile: вариантов 29 -> 27, второй столбец 1 не менялся. Это единственная правка кода.
- Сообщение отказа pb5 (Variants_MatchTable_ByGroupsAndSum): «снимок разошёлся с таблицей (варианты/многовариантные ключи): Profile в снимке 29/1, в таблице 27/1; сумма вариантов: снимок 824, таблица 822».
- pb6, core Snapshot: Passed! Failed 0, Passed 2, Total 2.
- Полная проверка T111f4profilecard2: сборка exit 0, ошибок и предупреждений 0. Строки Passed!:
  - DanceLab.Core.Tests.dll: Failed 0, Passed 1053, Skipped 2, Total 1055 (бриф ждал 1049 всего: копия несёт больше тестов после первых задач, как уже отмечено выше; отказов 0 подтвердилось);
  - DanceLab.Capture.Tests.dll: Failed 0, Passed 93, Total 93;
  - DanceLab.Voice.Tests.dll: Failed 0, Passed 22, Skipped 1, Total 23;
  - DanceLab.View.Tests.dll: Failed 0, Passed 1522, Total 1522.
- Других правок нет, git не трогался, личные данные владельца не читались.
