# T111f4c (настройки): экран Settings по шагам в таблице переходов

Статус: готово

## Подтверждено

1. Ядро `src/DanceLab.Core/Flow/PlayerFlow.PreGame.Misc.cs`: четыре клетки страниц
   ушли из строки экрана Settings на свои шаги (AddStepRow + PressCell):
   шаг Hold ведёт Press Settings.MethodsPage на Settings.Methods (действие
   Settings.MethodsPage) и Press Settings.HoldStep: на Settings.Hold (действие
   цель-имя); шаг Methods ведёт Press Settings.HoldPage на Settings.Hold
   (действие Settings.HoldPage) и Press Settings.MethodToggle: на Settings.Methods
   (действие цель-имя). Строки Cancel (Menu, ShowMenu) и Back (Menu, HeaderBack)
   остались в строке экрана и действуют на обоих шагах (копирует сборщик).
2. Окно `tools/player_trial/MainWindow.Flow.Misc.cs`: в SubscribeMiscSettingsFlow
   зарегистрирован читатель шага Settings:
   `stepReaders.Register(PreGameScreen.Settings, () => preGame.SettingsPage == 2 ? "Methods" : "Hold")`.
   Регистрации действий (item 3 брифа) уже имели имена действий, равные ключам
   целей, с прежними телами (ShowMethodsPage, ShowHoldPage); правок не потребовалось.
   Условий (guards) у экрана нет (RegisterMiscFlowGuards пуст).
3. Вид `tools/player_trial/PreGameChrome.Settings.cs`: пара HeadAnswer (null, GoToMenu)
   снята вместе с локальной функцией GoToMenu; покачивание и «нет» голосом идут
   командой Cancel, которую ведёт строка Cancel экрана (ShowMenu, меню).
4. Новые тесты:
   - `tests/DanceLab.Core.Tests/PlayerFlowPreGameSettingsStepRowsTests.cs` (4 факта:
     таблица пункта 2 построчно; строка экрана с Cancel/Back и без клеток страниц;
     у экрана ровно шаги Hold и Methods);
   - `tests/DanceLab.View.Tests/FlowSettingsStepsTests.cs` (3 факта: читатель даёт
     Hold/Methods по странице; PreGameStepRowsCoverage.Check проходит на обоих
     шагах, вид для проверки Cancel; действия страниц оставляют окно на шаге-цели).
5. Каталог обхода дерева `tests/DanceLab.View.Tests/GestureTargetsTree.Misc.cs`:
   добавлены два состояния (шаг удержания, страница способов; подача: SetTuning +
   Show(Settings), страница: interact ShowMethodsPage).

## Числа тестов (старое -> новое)

| Проверка | Старое | Новое | Причина |
|---|---|---|---|
| FlowMachineRowsFindTests: вариантов строк | 841 | 833 | -8: 4 клетки ушли из строки экрана, в двух шагах прибавилось по 2 |
| FlowMachineRowsFindTests: ключей с несколькими вариантами | 58 | 58 | не менялось |
| Core.Tests всего | 998 | 1002 | +4 новых факта SettingsStepRows |
| View.Tests всего | 1376 | 1379 | +3 новых факта FlowSettingsSteps |
| Capture.Tests | 93 | 93 | не менялось |
| Voice.Tests | 23 | 23 | не менялось (1 пропуск был на старте) |

Обновлённые перечни и проверки (по факту):

- PlayerFlowPreGameMiscRowsTests.cs: тест «клетки страниц мосты на экране» заменён
  на «клеток страниц на строке экрана нет» (ушли на шаги).
- PreGameStepRowsTests.cs, тест 1: снято равенство строки шага со строкой экрана
  (временная посылка «семейства шаги не объявляют» кончилась); остаётся «все ключи
  строки экрана есть в строке шага» (замена клетки шагом: тест 2 того же файла).
- SettingsScreenTests.cs: вместо «HeadAnswer.No ведёт в меню» стоит HasHeadAnswer false
  (ответ головой на настройках снят, Cancel ведёт таблица).
- GestureHeadTests.cs: тот же факт для блока «Настройки».

## Прогон

- Быстрая: core SettingsStep: сборка 0 ошибок, Passed 4, Failed 0;
  view SettingsStep: Passed 3, Failed 0; view GestureTargetsHaveCommands:
  Passed 3, Failed 0.
- Полная: `bash /c/work/dancelab/.pm/copy_check.sh m1 t111f4c_settings2`:
  сборка решения 0 ошибок, 0 предупреждений; Core 1000 passed / 0 failed
  (1002 total, 2 skipped); View 1379 passed / 0 failed; Capture 93 passed;
  Voice 23 (22 passed, 1 skipped); test exit 0, отказов нет.
  (Первый полный прогон t111f4c_settings дал 1 отказ в Core: устаревший тест 1
  PreGameStepRowsTests с временной посылкой; исправлен, второй прогон зелёный.)

## Не подтвердил / пропущено

- Пункт 3 брифа выполнен без правок кода: регистрации целей Settings.MethodsPage
  и Settings.HoldPage уже носили имена действий, равные ключам целей, с прежними
  телами: менять было нечего; подтверждено чтением кода и прогоном.
- Побочный эффект снятия HeadAnswer: голосовое прослушивание на экране настроек
  разрешалось через HasHeadAnswer в UpdateVoice (MainWindow.Input.cs, файл вне
  области задачи). После снятия пары прослушивание на настройках выключается;
  «нет» голосом и покачивание ведёт строка Cancel таблицы, когда команда подана.
  Правка файла запрещена брифом; отмечено для ПМ (решается в задаче k / T111f5d).
