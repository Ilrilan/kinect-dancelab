# T111f4 (профили, список): шаги экрана Profiles

Статус: остановлен по бюджету (команда ведущего, 56/55 вызовов). Код ядра и окна готов, ядро собирается, один тест ядра падает по известной причине; тесты окна и прогоны pl2/pl3/pl4 и полная проверка не сделаны.

## Сделано
1. `src/DanceLab.Core/Flow/PreGameGuards.Profiles.cs` (новый): пятнадцать констант `ProfilesReturn<Экран>` (Menu, Styles, Records, Record, Camera, Views, PreviewOffer, PreviewDone, Tutorial, SceneCheck, SceneParams, SceneSetup, Scene3d, Settings, Stub), значения равны именам; `internal static string? ProfilesReturn(PreGameScreen screen)`: восемь экранов поддерева профилей и Login дают null, остальные свою константу.
2. `src/DanceLab.Core/Flow/PlayerFlow.PreGame.Profiles.cs`: строка экрана Profiles оставлена только с клеткой `Profile.Open` (мост `BridgeCell(Targets.ProfileClose, ...)` убран, клетки New и Card убраны); добавлены строки шагов через `AddStepRow`/`StepCell`:
   - Plain: Cancel, Back, Press `Profile.Close` с 15 условными вариантами (помощник `PlainCloseVariants()`, порядок перечисления `PreGameScreen`), New на `ProfileEdit.NewFromList`, Card на `Profile.Plain`;
   - FromLogin: те же три клетки закрытия одним безусловным вариантом на Login; New и Card как на Plain;
   - DuoSlot: закрытие на Login; Card на `Profile.DuoSlot`;
   - Remeasure: закрытие и Card на `Profile.Plain`, клетки New нет;
   - шапка файла приведена в соответствие (закрытие списка больше не мост).
3. `src/DanceLab.Core/Flow/PlayerFlow.Screens.cs`: строка `[S(PreGameScreen.Profiles)]` с двумя мостами `LegacyCloseProfiles` убрана (в брифе названы строки 57-59, фактически 67-69). Верхний комментарий (строки 1-16) не тронут по брифу.
4. `tools/player_trial/Features/ProfilesFeature.cs`: добавлен `internal string ListStep(PreGameScreen returnScreen)` рядом с `CloseProfiles`, порядок проверки как у CloseProfiles (remeasureProfileId, duoSlotChoosing, Login, Plain).
5. `tools/player_trial/MainWindow.Flow.Profiles.cs`: в `IProfilesFlowNode` добавлен `PreGameScreen ProfileReturnScreen { get; }`; явная реализация через `preGame.ProfileReturnScreen`; в `SubscribeProfilesFlow` зарегистрирован читатель шага Profiles; `RegisterProfilesFlowGuards` регистрирует в цикле все 15 условий (`node.ProfileReturnScreen == экран`, экран в локальную до лямбды); шапка дополнена (T111f4).
6. `tests/DanceLab.Core.Tests/PlayerFlowPreGameProfilesStepRowsTests.cs` (новый, 6 фактов: покрытие ProfilesReturn и имена в GuardNames.All(); Plain 3x15 вариантов + New/Card; FromLogin и DuoSlot; Remeasure без New; строка экрана без шага с одной клеткой).
7. `tests/DanceLab.Core.Tests/PlayerFlowPreGameProfilesRowsTests.cs`: из массива `Cells` убраны три записи (ProfileClose на Profiles, ProfileNew, ProfileCardPrefix) с комментарием-ссылкой; запись моста Profile.Close на Login оставлена.
8. `tests/DanceLab.Core.Tests/PlayerFlowTableSnapshot.cs`: Variants Profiles было `new("Profiles", 30, 0)`, стало `new("Profiles", 66, 3)`; из `PathBridges` убрано `new(PreGameScreen.Profiles, Targets.ProfileClose)`; из `LegacyBridges` убрана строка `new(PreGameScreen.Profiles, "Cancel:LegacyCloseProfiles; Back:LegacyCloseProfiles")`.

## Код готов
Сборка ядра и тестов без ошибок (pl1: build exit 0, error lines 0). Упавший тест один:
- `DanceLab.Core.Tests.PlayerFlowPreGameProfilesRowsTests.FamilyPressKeys_CountedByNames_EqualsTargetCount` — тест считает ожидание из массива `Cells`, из которого убраны три имени, но в таблице имена `Profile.Close`, `Profile.New`, `Profile.Card:` остались (на шагах). Правка не внесена: бюджет остановлен ведущим. Лечение: ожидание числа имён брать из объединения `Cells` и трёх перенесённых имён (или сравнивать с фиксированным числом 16).

## Прогоны (фактические)
- `copy_test.sh p1a pl1 core Profiles`: сборка без ошибок; тесты по фильтру Profiles: Total 38, Passed 37, Failed 1 (тест выше).
- pl2 (core Bridge), pl3 (core SteppedTargets), pl4 (view Profiles), полная `copy_check.sh p1a T111f4profileslist`: НЕ ПРОГОНЯЛИСЬ (остановка по бюджету). Базовые числа Core 1040 / View 1511 / Capture 93 / Voice 22-23 не сняты.

## Не сделано
- Тесты окна (пункт 6 брифа): правка `GestureTargetsTree.Profiles.cs` (Plain и FromLogin), `FlowPreGameActionsStubNode.Profiles.cs` (член `ProfileReturnScreen`), `FlowPreGameActionsTests.Profiles.cs` (регистрация 15 условий; реестр FlowGuards позволяет вычисление без окна: можно построить свой FlowGuards, зарегистровать через RegisterProfilesFlowGuards на заглушке и вычислить Pass по FlowStep с именем условия), новый `FlowProfilesStepsTests.cs` по образцу `FlowCameraStepsTests.cs`.
- Фикс упавшего `FamilyPressKeys_CountedByNames_EqualsTargetCount`.
- Прогоны pl2/pl3/pl4 и полная проверка.

## Примечания для следующего исполнителя
- Читатель шага: `window.stepReaders.Read(PreGameScreen.Profiles)`; флаги для DuoSlot: закрытое свойство `duoSlotChoosing` окна (отражением, оно делегирует в `Profiles.duoSlotChoosing`), Remeasure: `window.RemeasureProfileIdForChecks`.
- `ProfileReturnScreen` вида инициализирован `PreGameScreen.Records` (PreGameChrome.cs:513), ставится в Show при входе в поддерево профилей (PreGameChrome.Navigation.cs:92); для шага FromLogin в тесте: `preGame.Show(PreGameScreen.Login)`, затем `preGame.OpenProfiles()`.
- Регистрация `LegacyCloseProfiles` в `MainWindow.Input.cs` (строка 515) не тронута, как вел бриф; строка экрана Login с мостом `Profile.Close` (PlayerFlow.PreGame.Profiles.cs) не тронута.

## Шаг второй

Статус: в работе (исполнитель 2, бюджет 50 вызовов / 25 минут).
- Ядро: тест FamilyPressKeys ожидание взято из объединения Cells и StepNames (три имени шагов отдельным перечнем со ссылкой на StepRowsTests); qa1 core Profiles 38/38, qa2 core Bridge 11/11, qa3 core SteppedTargets 2/2, сборка без ошибок.
- Окно: GestureTargetsTree.Profiles (Plain и FromLogin, экран входа показывается явно), NodeStub.ProfileReturnScreen, факт регистрации 15 условий с вычислением в FlowPreGameActionsTests.Profiles, новый FlowProfilesStepsTests.cs (4 факта) созданы; идут прогоны.
- qa4 view Profiles: при первом прогоне сборка PlayerTrial упала: окно зовёт internal ProfilesReturn, а Core открывает internals только Core.Tests (скрытая ошибка первого исполнителя, окно до этого не строилось). Правка по правилу брифа (сборка не проходит): метод стал public, как его константы. Повтор qa4b: сборка без ошибок, тесты Profiles 35/35.
- Тестов окна, задетых сменой мостов (LegacyCloseProfiles, ProfileClose), кроме новых, не нашлось.
- Полная проверка запущена.

## Шаг второй, итог (исполнитель 2)

Подтверждено:
1. Фикс теста ядра: ожидание FamilyPressKeys считается из объединения Cells и StepNames (три имени шагов отдельным перечнем, клетки шагов не возвращались в проверки). Прогоны: qa1 core Profiles 38/38, qa2 core Bridge 11/11, qa3 core SteppedTargets 2/2, сборка без ошибок.
2. Тесты окна: GestureTargetsTree.Profiles даёт Plain и FromLogin (экран входа показан явно перед списком), NodeStub.ProfileReturnScreen добавлен, факт регистрации 15 условий с вычислением по Menu в FlowPreGameActionsTests.Profiles, новый FlowProfilesStepsTests.cs (4 факта, 162 строки). Прогон qa4b view Profiles: 35/35, сборка без ошибок.
3. Тестов окна, задетых сменой мостов (LegacyCloseProfiles, ProfileClose), кроме новых, нет.
4. Полная проверка copy_check.sh: сборка без ошибок и предупреждений (0 и 0), отказов 0; Core 1044 из 1046 (2 пропущены, база 1040), View 1516 из 1516 (база 1511), Capture 93 из 93, Voice 22 из 23 (1 пропущен).

Правка кода игры (одна, разрешена брифом только потому, что сборка не проходила): src/DanceLab.Core/Flow/PreGameGuards.Profiles.cs, ProfilesReturn internal -> public. Причина: окно зовёт метод из RegisterProfilesFlowGuards, а Core открывает internals только Core.Tests; PlayerTrial не собирался (CS0117), первый прогон qa4 упал на сборке. До этой правки окно никто не строил, ошибка оставалась скрытой со шага первого исполнителя.

Неверно или неточно:
- Бриф: журналы copy_test.sh лежат не внутри копии, а в /c/work/dancelab/.pm/out/ (это чтение, не запись).
- Бриф: цикл Enum.GetValues через PreGameGuards.ProfilesReturn(screen) в тестах окна невозможен, метод был internal; перечень сделан публичными константами (массив FlowPreGameActionsTests.ProfileReturnScreens, 15 пар экран-условие).
- Отчёт первого исполнителя: "сборка ядра и тестов без ошибок" верна только для ядра; окно не собиралось.
- Бриф: "проверка покрытия проходит на Remeasure" не подтвердилось по таблице: кнопка "Новый профиль" видима, строки у неё на шаге Remeasure нет (спека, строки 202-203, так и задумано). Coverage.Check на Remeasure не запускался; шаг проверен строками напрямую (Cancel, Back и Card есть, строка New пуста, Assert.Empty). Цель без строки на шаге: Profile.New (кнопка "Новый профиль" на шаге Remeasure). Строку не добавлял.

Пропущено: пунктов брифа нет.
