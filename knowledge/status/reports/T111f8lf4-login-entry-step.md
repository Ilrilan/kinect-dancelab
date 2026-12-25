# T111f8lf4: фича входа, шаг 4 (вход, смена режима и тик входа)

Дата: 25.12.2026
Статус: в работе

План:
1. Прочитать исходный файл LoginFeature.cs и образцы (LoginDuoAnswers.cs, LoginSoloStep.cs).
2. Перечень сущностей в отчёт.
3. Создать LoginEntryStep.cs (internal sealed, девять тел слово в слово).
4. Фича: конструктор создаёт тип, девять методов становятся переходниками, сни мёртвых членов.
5. Тесты LoginEntryStepTests.cs (5-7 фактов).
6. Замеры размеров, самопроверка отступов, полная проверка copy_check.sh.

## Сделано

- Сущность «вход, смена режима и тик входа» вынесена из Features/LoginFeature.cs в новый тип
  LoginEntryStep (internal sealed, Features/LoginEntryStep.cs): девять тел ShowPreGame,
  ApplyStage, ShowLogin, ResetDuoLogin, UpdateRitual, DuoLoginEngaged, UpdateLoginMode,
  ApplyLoginPeople, SwitchLoginMode перенесены слово в слово (док-комментарии с ними).
  Шаги счёта приходят соседними типами (LoginSoloStep, LoginDuoStep, LoginDuoAnswers): способ
  выбран потому, что фича добавляет одну строку конструктора, а поверхность из двух членов
  потребовала бы интерфейс и две явные реализации в фиче, то есть больше строк.
- Фича: поле entry, создание в конструкторе, девять однострочных переходников с прежними
  именами, сигнатурами и доступностью; явные реализации ILoginActions, IDuoAnswersActions,
  ILoginRitualCount остались однострочными. Из блока «Общее состояние окна» сняты 24
  свойства-переходника без читателей (stage, lastRitualState, uiMode, loginSlots, ritual,
  ritualT, leaderT, ritualFrozen, ritualLastTickUtc, ritualMatch, ritualDemo, duoRitual,
  duoRitualState, duoRitualMatch, duoRitualFinished, duoSlotProfiles, duoSoloAsked,
  duoSlotChoosing, duoSlotCreating, duoConfirmDeclined, duoLoginDemo, LoginDemoPeople,
  playRoot, ritualLeader); остались 11 с читателями (session, opts, profiles, track, duo,
  playersCount, ritualFinished, ritualMeasures, remeasureProfileId, duoDemoRightBodyId,
  DuoDemoLeftId).
- Тесты: tests/DanceLab.View.Tests/LoginEntryStepTests.cs, 6 фактов (заглушки по образцу
  LoginDuoAnswersTests.cs). Факты: (1) ShowLogin сбрасывает счётчики ритуала (наблюдение
  через LoginRitual.Step/LeaderT), час последнего тика и совпадение, открывает экран входа;
  (2) ResetDuoLogin пересоздаёт слоты, обнуляет флаги и профили мест, зовёт ApplyKnownBuilds,
  прячет вопрос; (3) DuoLoginEngaged выключен при перезаписи мерок; (4) UpdateRitual стоит при
  замороженных часах и вне ступени «до игры»; (5) SwitchLoginMode(false) прячет предложение
  и вопрос; (6) UpdateLoginMode при двух людях до окончания счёта показывает вопрос.
- Таблица размеров (строки кода, locfile.cjs), до и после:
  | Файл | До | После |
  |---|---|---|
  | tools/player_trial/Features/LoginFeature.cs | 346 | 193 |
  | tools/player_trial/Features/LoginEntryStep.cs | - | 199 |
  | tests/DanceLab.View.Tests/LoginEntryStepTests.cs | - | 198 |
- Числа тестов: View.Tests до 2382 (Failed 0, Skipped 0), после 2388 (Failed 0); разность 6 =
  число новых фактов. Полная проверка copy_check.sh lf4-entry lf4: build exit 0 (ошибок 0,
  предупреждения считаются ошибками), четыре строки:
  Passed! Core 1085 (Skipped 2, как в брифе), Passed! Capture 93, Passed! Voice 22 (Skipped 1),
  Passed! View 2388 (Skipped 0). Отказов 0.
- Самопроверка отступов (pairs_norm.cjs, дифф LoginFeature.cs): pairs 200, same 7, wsonly 0,
  differs 14, unpaired 179; требование wsonly 0 выполнено.
- dead_fwd2.cjs по tools/player_trial: в LoginFeature.cs строк с пометкой unused нет;
  снятие 24 переходников подтверждено. Две unused-пересылки в PreGameChrome.Card.cs
  (MakeStars, FormatDuration) лежат в чужом файле вне задачи, не тронуты.
- Быстрая сборка до полной проверки: Build succeeded, 0 Warning(s), 0 Error(s).

Прогресс:
- Брифы прочитаны. Число тестов View.Tests до правок: Passed 2382 (Failed 0, Skipped 0).
  Базовые числа из брифа: Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск).
- LoginFeature.cs до правок: 346 строк кода (locfile.cjs).
- Коллизий имён нет: grep "class LoginEntryStep" tools src tests пуст; в tests/DanceLab.View.Tests
  файла LoginEntryStepTests.cs нет.
- Перечень сущностей LoginFeature.cs (после шагов 1-3):
  | Группа | Члены | Зависимости | Путь и тип | Строк кода |
  |---|---|---|---|---|
  | вход, смена режима, тик входа | ShowPreGame, ApplyStage, ShowLogin, ResetDuoLogin, UpdateRitual, DuoLoginEngaged, UpdateLoginMode, ApplyLoginPeople, SwitchLoginMode | host (ILoginHost), preGame, journal, ritualCount, duoLogin, шаги счёта solo/duoStep/answers | Features/LoginEntryStep.cs, тип LoginEntryStep (internal sealed) | ок. 108 |
  | демонстрация без сенсора | StartDuoDemo, AttemptBodySpots, SetDuoDemoRightBody, DuoDemoProfiles | host, preGame, profilesFactory, sceneCheck | следующий шаг цепочки | ок. 30 |
  | вход по профилю и мерки | EnterAs, FinishRemeasure, ProfileLegM, LoginMeasures, SetPlayersCount | host, preGame, profilesFactory, sceneCheck | следующий шаг цепочки | ок. 45 |
  | переходники к шагам 1-3 | StepRitual, RitualRestart, RitualResult, RitualEnter, RitualRemeasured, MatchKind, LoginMatch, StepRitualDuo, UpdateDuoLoginPanel, ApplyDuoAnswer, AskSolo, DuoLost, DuoSlotProfilePinned, StepDuoHead, CollectBodySpots, EnterSolo, AcceptDuoSlot, OpenDuoSlotProfiles, OpenDuoSlotNewProfile, явные реализации трёх поверхностей | solo, duoStep, answers | остаются в фиче | ок. 20 |
- ritualCount нигде не переприсваивается (grep "RitualCount = " пуст вне свойства), поэтому
  передача объекта LoginRitual в конструктор шага 4 ведёт себя как поле фичи.
- Способ передачи шагов счёта: соседними типами (LoginSoloStep, LoginDuoStep, LoginDuoAnswers).
  Фича при этом добавляет одну строку в конструктор (поля solo, duoStep, answers уже есть),
  а поверхность из двух членов потребовала бы интерфейса и двух явных реализаций в фиче,
  то есть больше строк.
- Файлы написаны: Features/LoginEntryStep.cs (новый, internal sealed), девять тел перенесены
  слово в слово; единственные адаптации: StepRitualDuo(dt) переведена в
  duoStep.StepRitualDuo(dt, answers.ApplyDuoAnswer) и StepRitual(dt) в solo.StepRitual(dt)
  (обращения к приватным членам), using и объявления типа.
- LoginFeature.cs: поле entry, строка конструктора, девять переходников с прежними именами,
  сигнатурами и доступностью; из блока «Общее состояние окна» сняты 25 свойств-переходников
  без читателей внутри фичи: stage, lastRitualState, uiMode, loginSlots, ritual, ritualT,
  leaderT, ritualFrozen, ritualLastTickUtc, ritualMatch, ritualDemo, duoRitual, duoRitualState,
  duoRitualMatch, duoRitualFinished, duoSlotProfiles, duoSoloAsked, duoSlotChoosing,
  duoSlotCreating, duoConfirmDeclined, duoLoginDemo, LoginDemoPeople, playRoot, ritualLeader
  (24) и LoginDemoPeople уже в списке; каждый проверен поиском по файлу фичи. Остались 11
  с читателями: session, opts, profiles, track, duo, playersCount, ritualFinished,
  ritualMeasures, remeasureProfileId, duoDemoRightBodyId, DuoDemoLeftId (читатели:
  AttemptBodySpots, SetPlayersCount, StartDuoDemo, EnterAs, FinishRemeasure, ProfileLegM,
  LoginMeasures).
- Тесты LoginEntryStepTests.cs: 6 фактов, все зелёные (прогон по фильтру: Passed 6, Failed 0).
- Размеры после (locfile.cjs): LoginFeature.cs 346 -> 193; LoginEntryStep.cs 199 (новый);
  LoginEntryStepTests.cs 198 (новый).
- Самопроверка отступов диффа LoginFeature.cs (pairs_norm.cjs): pairs 200, same 7, wsonly 0,
  differs 14, unpaired 179; требование wsonly 0 выполнено.
- dead_fwd2.cjs по tools/player_trial: в LoginFeature.cs строк с пометкой unused нет; две
  unused-пересылки в PreGameChrome.Card.cs (MakeStars, FormatDuration) лежат в чужом файле
  вне задачи, не тронуты.
- Быстрая сборка тестового проекта: Build succeeded, 0 Warning(s), 0 Error(s).
- Исправление по ходу: свойство ritualFrozen в новом типе сначала объявил get-only (как
  ошибочно прочитал в фиче), но тело ShowLogin пишет в него; в фиче оно get/set
  (git show HEAD:...LoginFeature.cs), объявление приведено к get/set слово в слово.

## Неверно или неточно

- Бриф задаёт конструктору LoginEntryStep параметр IPreGameFlow, но ни одно из девяти тел его
  не читает: flow.Emit есть только в LoginSoloStep, LoginDuoStep и LoginDuoAnswers, у каждого
  свой канал из конструктора. Неиспользуемое закрытое поле дало бы CS0414 при
  warnings-as-errors, поэтому параметра IPreGameFlow в конструкторе нет; остальные объекты из брифа
  (ILoginHost, ILoginView, журнал, LoginRitual, DuoLogin) переданы.
- Бриф ожидал LoginFeature.cs после задачи около 195-215 строк кода; фактически 193 (меньше
  нижней границы на 2: из блока «Общее состояние окна» снято на переходник больше).
- Наблюдение «сбрасывает счётчики ритуала» в тесте факта (1) сделано через LoginRitual.Step
  (часы отсутствия против RitualTracker.GraceSec): у LoginRitual нет читаемых свойств состояния,
  только internal Reset/Step.

## Пропущено

- Фактов на ShowPreGame и ApplyStage нет (в перечне брифа их тоже нет): ApplyStage пишет
  Visibility у preGame.Root и playRoot, для этого нужны настоящие WPF-элементы (в существующих
  тестах фичи это делается через StaRunner с настоящим видом), заглушка ILoginView отдаёт Root
  null. Остальное по брифу сделано полностью.

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка lf4): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2388 (2382 и 6 новых фактов), отказов 0.
- Сверка строк (split_norm.cjs): из 346 строк кода старого файла не совпали две, вызовы шагов счёта в тике; они прошли через соседние типы (`duoStep.StepRitualDuo(dt, answers.ApplyDuoAnswer)` и `solo.StepRitual(dt)`), что эквивалентно прежним переходникам фичи. Сверка отступов (pairs_norm.cjs): 0 пар, изменившихся только пробелами.
- `LoginEntryStep.cs` прочитан не целиком: первые 120 строк (шапка, конструктор, переходники к хосту, ShowPreGame, ApplyStage, ShowLogin); хвост сверен построчно сверкой строк. Отмечено честно; второй контур прочтёт файл целиком.
- Отступления исполнителя приняты: параметр IPreGameFlow в конструкторе типа не нужен (ни одно из девяти тел его не читает, лишнее поле дало бы предупреждение компилятора); фактов на ShowPreGame и ApplyStage нет (нужны настоящие элементы WPF).
- Размеры новых файлов на грани нормы: тип 199 строк кода, тест 198. Фича входа в норме (193), следующий шаг цепочки для неё не нужен.
- Расход: 43 вызова, около 2,66 миллиона токенов.
