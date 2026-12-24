# T111f5d2a2 misc: имена целей и строки Press семейства Misc

Статус: готово.

## Подтверждено

Число целей: 7. Новых фактов: 6. Файлы и размеры (node locfile.cjs, строк кода):

- src/DanceLab.Core/Flow/Targets.PreGame.Misc.cs: 36
- src/DanceLab.Core/Flow/PlayerFlow.PreGame.Misc.cs: 31
- tests/DanceLab.Core.Tests/PlayerFlowPreGameMiscRowsTests.cs: 98

Цели и клетки (экран кнопки, экран после действия):

| Цель | Экран кнопки | Экран после действия |
|---|---|---|
| Tutorial.Open («Обучение») | Menu | Tutorial |
| Settings.Open («Настройки») | Menu | Settings |
| Tutorial.Skip («Пропустить») | Tutorial | мост: тот же экран |
| Settings.MethodsPage («›») | Settings | мост: тот же экран |
| Settings.HoldPage («‹») | Settings | мост: тот же экран |
| Settings.HoldStep: («−», «+», строитель от int) | Settings | мост: тот же экран |
| Settings.MethodToggle: (вкл/выкл, строитель от аргумента-строки) | Settings | мост: тот же экран |

Мосты, отдельная таблица:

| Мост | Основание |
|---|---|
| Tutorial.Skip | FinishTutorial: Show(Menu) безусловный (TutorialFeature.cs:423), затем тот же метод зовёт OpenSceneCheckAfterLogin, тот при сессии и экране Menu показывает SceneCheck (SceneCheckFeature.cs:362-378): переход не один, путь решает действие |
| Settings.MethodsPage | ShowMethodsPage перестраивает страницу внутри вида, без Show (PreGameChrome.Settings.cs:148-152, BandItem в 179) |
| Settings.HoldPage | ShowHoldPage, без Show (PreGameChrome.Settings.cs:154-158, BandItem в 188) |
| Settings.HoldStep: | подписка зовёт ApplyTuning(tuning.StepHold(steps)), показа нет (MainWindow.Flow.Misc.cs:22) |
| Settings.MethodToggle: | ApplyMethodToggle показа не делает, только ShowSettingsError (SettingsFeature.cs:471-491) |

Ключи Confirm, Cancel, Back не повторены: у Menu строки не было, сборщик её создал; на Tutorial и Settings клетки Press добавлены к существующим строкам, повторов сборщик не насчитал (сборка таблицы прошла). Имена соблюдены по правилу: первый сегмент Tutorial или Settings; ключи строителей оканчиваются двоеточием (Settings.HoldStep:, Settings.MethodToggle:); строитель отвергает пустой аргумент и аргумент с двоеточием (ArgumentException, Targets.PreGame.Misc.cs, Prefixed). SettingsHoldStep(int) даёт Settings.HoldStep:-1 и Settings.HoldStep:1; SettingsMethodToggle принимает готовый аргумент без двоеточий (метод и новое значение одним куском, образец Settings.MethodToggle:NodOn): тип PreGameChrome.SettingsMethod объявлен в окне и в ядре недоступен.

Проверено дополнительно: TutorialRequested поднимается только кнопкой «Обучение» главного меню (PreGameChrome.Menu.cs:46, поиск всех подъёмов); остальные события списка поднимаются кнопками; TutorialSpeakerToggled не входит (кнопка оформления окна, как в брифе).

Проверка копии (bash copy_check.sh s46-misc a2misc): build exit 0; Core 956 всего: 951 прошло, 3 упали, 2 пропущены; View 1203: 1202 прошло, 1 упал; Capture 93: все прошли; Voice 23: 22 прошло, 1 пропущен. Первая попытка упала на сборке (string.Contains(char) недоступен на net48), исправлено на IndexOf, после этого сборка 0 ошибок.

## Неверно или неточно

1. Ожидание брифа «отказов 0» не подтвердилось: 4 старых теста падают из-за роста таблицы, не правлены (правило брифа):
   - PlayTableTests.Counts_38States_37TableKeys_14StepsPresent (PlayTableTests.cs:62): ждал 37 ключей таблицы, стало 38: у Menu, у которого строк не было, появилась строка Press.
   - FlowTests.Counts_And_ColumnsMatchSpec (FlowTests.cs:251): то же расхождение, 37 против 38.
   - FlowMachineRowsFindTests.StageB_RealTable_VariantAndGuardCounts (FlowMachineRowsFindTests.cs:215): ждал 288 вариантов строк, стало 295: плюс 7 клеток семейства.
   - View, MainWindowFlowWiringTests.Window_Created_AllGuardsAndRestartFamilyActionsRegistered (MainWindowFlowWiringTests.cs:145): «действие не зарегистрировано: PreGame.Settings, Press, Settings.HoldPage»: строки объявлены, а регистрации действий окна появляются в T111f5d2h. Бриф предусматривал падение старого теста ядра от роста таблицы; тест View того же класса (проверка реестра по строкам таблицы).
2. Отступление от процедуры брифа для Tutorial.Skip: по процедуре («внутри метода один Show без условий») строку следовало бы вести на Menu; объявлена мостом, потому что в том же методе за Show(Menu) следует условный вызов OpenSceneCheckAfterLogin (настройка сцены, по контракту T111f5d2a2 идёт мостом). Для Tutorial.Open экран указан: Show(Tutorial) в пути кнопки один и безусловный (TutorialFeature.cs:215); ранний выход OpenTutorial (TutorialFeature.cs:184-187) это инвариант режима и ступени, у видимой кнопки всегда выполнен.
3. Комментарии кода называют источник TutorialRequested кнопкой шапки (MainWindow.Flow.Misc.cs:14, TutorialFeature.cs:180): по фактам и по поиску подъёмов кнопка одна, «Обучение» главного меню (PreGameChrome.Menu.cs:46). С фактами не расходится, устарела только формулировка комментария.

## Пропущено

Нет.
