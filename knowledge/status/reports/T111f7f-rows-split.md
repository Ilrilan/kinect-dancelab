# T111f7f-e: два строителя строк таблицы режутся по экранам и группам шагов

Дата: 2026-12-26

## Сделано

Копия: C:/work/dancelab-wt/f7fe, ветка f7fe. Коммитов нет, спеки и тесты не тронуты.

Файл 1: src/DanceLab.Core/Flow/PlayerFlow.PreGame.Login.cs (было 105 строк кода в PreGameLoginRows, строки 22-198):

- PreGameLoginRows(): internal static, строит варианты (LoginVariantLists), строит строки экранов (LoginScreenRows), зовёт четыре метода шагов в прежнем порядке (Counting, Outcome, Remeasure, Duo), возвращает rows.
- private sealed class LoginVariants: закрытый носитель с семью членами только для чтения (ThisIsMe, RitualResults, LoginEnter, RestartCounting, RestartQuestion, DuoPlayEnter, DuoSoloEnter; тип каждого (string? Guard, FlowState To, string Action)[]).
- private static LoginVariants LoginVariantLists(): строки 24-63 слово в слово с комментариями.
- private static Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> LoginScreenRows(LoginVariants v): строки 65-83, возвращает rows.
- private static void LoginCountingStepRows(Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> rows, LoginVariants v): строки 85-105 (шаги Counting, Question, NoSensor).
- private static void LoginOutcomeStepRows(...): строки 107-148 (шесть шагов исходов).
- private static void LoginRemeasureStepRow(...): строки 150-163.
- private static void LoginDuoStepRow(...): строки 165-195.
- Хелперы AfterLogin, Joined, LoginRow не тронуты.

Файл 2: src/DanceLab.Core/Flow/PlayerFlow.PreGame.Profiles.cs (было 107 строк кода в PreGameProfilesRows, строки 20-163):

- PreGameProfilesRows(): строит строки экранов (ProfileScreenRows), зовёт три метода шагов в прежнем порядке (List, Card, Editor), возвращает rows.
- private static Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> ProfileScreenRows(): строки 22-76 слово в слово, возвращает rows.
- private static void ProfileListStepRows(Dictionary<...> rows): строки 78-112, локальные closeVariants, profileEditNewFromList, profilePlain остались внутри.
- private static void ProfileCardStepRows(Dictionary<...> rows): строки 114-124, шаг Plain карточки той же формулой PreGameSteps.State(PreGameScreen.Profile, "Plain").
- private static void ProfileEditorStepRows(Dictionary<...> rows): строки 126-161, шаг Plain той же формулой.
- Хелперы PlainCloseVariants, PressRow не тронуты.

Счёт (строки кода: без пустых строк и комментариев; правило аудита, тем же способом получались исходные 105 и 107, значит сигнатура и скобки считаются):

- Login: PreGameLoginRows 10, LoginVariants 23, LoginVariantLists 32, LoginScreenRows 19, LoginCountingStepRows 14, LoginOutcomeStepRows 33, LoginRemeasureStepRow 10, LoginDuoStepRow 14. Файл: 199.
- Profiles: PreGameProfilesRows 8, ProfileScreenRows 47, ProfileListStepRows 30, ProfileCardStepRows 10, ProfileEditorStepRows 29. Файл: 155.

Проверка copy_check.sh f7fe (полный прогон): сборка exit 0, 0 Warning(s), 0 Error(s). Четыре строки Passed!:

- Passed!  - Failed:     0, Passed:  1085, Skipped:     2, Total:  1087 - DanceLab.Core.Tests.dll
- Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93 - DanceLab.Capture.Tests.dll
- Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23 - DanceLab.Voice.Tests.dll
- Passed!  - Failed:     0, Passed:  2480, Skipped:     0, Total:  2480 - DanceLab.View.Tests.dll

Совпадает с требованием: Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск), View 2480, отказов 0.

## Неверно или неточно

- PreGameLoginRows(): 10 строк кода по правилу счёта аудита при ожидании «не больше 8». Причина: бриф предписывает строителю 7 операторов (варианты, строки экранов, четыре вызова шагов, return), плюс сигнатура и две скобки дают минимум 10. Без сигнатуры и скобок это 7 операторов. Структура ровно как в брифе, убрать строки без её нарушения нельзя.
- Ожидание «каждый новый метод не больше 60» и «каждый файл меньше 200» выполнено (максимум 33, файлы 199 и 155).

## Пропущено

Нет.


## Первый контур (ведущий, 00:45 мск)

- Сверка с брифом: `PreGameLoginRows` (общие списки вариантов в закрытом носителе `LoginVariants`, строки экранов, четыре метода строк шагов) и `PreGameProfilesRows` (строки экранов, шаги списка, шаги карточки, шаги редактора) стали перечнями вызовов: 10 и 8 строк кода со скобками; новые методы от 10 до 47 строк кода; клетка `profilePlain` в шагах карточки и редактора заменена той же формулой. Диф сверен построчно: изменены только приёмник `v.` у общих списков, границы методов и `return rows`; состав и порядок клеток прежние. Хелперы не тронуты, циклов и перечней экранов не введено.
- Проверки в копии: сборка 0 предупреждений; Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск), View 2480, отказов 0; тесты строк таблицы (22 файла) не менялись.
- Для критика: файл `PlayerFlow.PreGame.Login.cs` после разреза 199 строк кода по счётчику, у самого предела 200 (вырос на носитель вариантов и подписи методов); в `ProfileEditorStepRows` формула шага `Plain` повторена четыре раза подряд (можно вынести в локальную).
- Неточность брифа: ожидание «не больше 8 строк кода» не учитывало сигнатуру и скобки.
- Расход: один исполнитель, 16 вызовов, около 0,64 миллиона токенов.
