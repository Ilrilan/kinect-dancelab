# T111f4 (поправка строк): у целей на экраны с шагами назван шаг

Дата: 2026-12-25. Статус: завершено, полная проверка зелёная.

## Подтверждено

1. Проверки по коду перед правкой: показ экрана настроек ставит первую страницу (`tools/player_trial/PreGameChrome.Settings.cs:118`, `settingsPage = 0`); «Назад» с «Ракурсов эталона» сбрасывает ряд второго ракурса перед показом (`tools/player_trial/PreGameChrome.Navigation.cs:286-288`).
2. Клетка «Настройки» меню ведёт на `Settings.Hold` (`src/DanceLab.Core/Flow/PlayerFlow.PreGame.Misc.cs`).
3. Новое условие `CameraSecondRowOpen` (`src/DanceLab.Core/Flow/PreGameGuards.Record.cs`, значение равно имени), зарегистрировано в окне лямбдой `step => preGame.SecondRowOpen` рядом с читателем шага экрана Camera (`tools/player_trial/MainWindow.Flow.Record.cs`, `SubscribeRecordPreviewFlow`), без новых членов `IRecordFlowNode` и заглушки тестов.
4. Клетка «Ракурс ›» карточки: `StepCell` с двумя вариантами в порядке: `CameraSecondRowOpen` ведёт на `Camera.Second`, без условия на `Camera.Main`; действие прежнее `RecordCamera` (`src/DanceLab.Core/Flow/PlayerFlow.PreGame.Record.cs`).
5. Клетки Cancel и Back экрана Views ведут на `Camera.Main`, действия прежние (`src/DanceLab.Core/Flow/PlayerFlow.Screens.cs`).
6. Новый общий факт и четыре клетки поимённо: `tests/DanceLab.Core.Tests/PlayerFlowSteppedTargetsTests.cs` (2 факта, 140 строк).
7. Существующие тесты переведены: `PlayerFlowPreGameMiscRowsTests.cs` (Settings на Settings.Hold), `PlayerFlowPreGameRecordRowsTests.cs` (клетка Record.Camera убрана из списка безусловных, добавлена в исключения контракта, смысл проверок сохранён), `tests/DanceLab.Core.Tests/FlowTests.cs` (тест 14: цель Back экрана Views теперь с шагом Camera.Main; найден полной проверкой, не поиском по именам действий).
8. Снимок `PlayerFlowTableSnapshot.cs`: старое и новое:

| Группа | Было вариантов/многоключей | Стало |
|---|---|---|
| Record | 9 / 1 | 10 / 2 |
| Menu | 7 / 0 | 7 / 0 (без изменений) |
| Views | 5 / 0 | 5 / 0 (без изменений) |

9. Тест регистраций условий окна (`tests/DanceLab.View.Tests/FlowRecordStartStepsTests.cs`): добавлен факт `CameraSecondRowOpen_RegisteredInWindowGuards`.
10. Хвост T111f4f часть b: строка причины журнала `journal?.Reason("обучение пройдено");` с комментарием про T110ad4 перед `CommandKind.StopPoseFired` в ветке шага Stop тика обучения (`tools/player_trial/Features/TutorialFeature.cs`).
11. Поведение игры не менялось: правки только целей строк, одно новое условие, журнал и тесты; запрещённые файлы (`MainWindow.Input.cs`, `MainWindow.cs`, `PreGameChrome*.cs`) не тронуты; git не тронут.

## Прогоны

- Быстрые: `copy_test.sh f1 st1 core SteppedTargets`: 2/2 passed; `st2 core PlayerFlowPreGame`: 78 passed, отказов 0; `st3 view FlowRecord`: 17 passed, отказов 0; `st4 core FlowTests`: 17 passed, отказов 0.
- Полная `copy_check.sh f1 T111f4steptargets`: сборка 0 ошибок, 0 предупреждений; Core 1038 passed, 0 failed, 2 skipped (было 1038 всего, вырос на 2 новых факта); Capture 93 passed; Voice 22 passed, 1 skipped; View 1505 passed, 0 failed (было 1504 всего, вырос на 1 новый факт).
- Первая полная проверка дала 1 отказ (`FlowTests.BackRows_UnconditionalHeaderBackByGoBack_ConditionalAreLegacyBridges`, прежняя цель Views Back без шага): переведён, повтор полной проверки зелёный.

## Неверно или неточно / проблемы

- Замечание вне объёма задачи: действие Cancel экрана Views (`ShowCamera`, `tools/player_trial/MainWindow.Input.cs:530`) ряд второго ракурса не сбрасывает, сбрасывает только ветка Back. Ряд может остаться открытым при входе на Views (с шага Camera.Second через «Ракурсы ›», только Show): тогда после Cancel окно на Camera.Second, а цель строки Camera.Main. Правка `MainWindow.Input.cs` брифом запрещена; цель строки дана спекой (строка 179 таблицы контракта). Записано как наблюдение для ПМ.
- «Не подтверждено» по существу нет: все пункты брифа выполнены.
