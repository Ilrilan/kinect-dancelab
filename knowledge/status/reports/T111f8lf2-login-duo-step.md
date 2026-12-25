# T111f8lf2: фича входа, шаг 2 (счёт и панель вдвоём)

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/lf2-duo (ветка lf2-duo)

## Ход работы

- Прочитаны брифы (общий и частный).
- Создан файл отчёта.
- Прочитан Features/LoginFeature.cs целиком (738 физических строк), LoginSoloStep.cs,
  facts-login-remainders.md (строки «счёт вдвоём», «панель вдвоём», разрез, тип 2).

## Сущности Features/LoginFeature.cs (шаг 2 цепочки)

| сущность | обязанность | члены (строки в файле до задачи) | LOC | зависимости | путь и тип |
| --- | --- | --- | --- | --- | --- |
| счёт и панель вдвоём | тик входа вдвоём и пересчёт блока состояния | StepRitualDuo (343-444), UpdateDuoLoginPanel (446-464) | около 97 | host (ritualT, leaderT, ritualDemo, ritualDemoStand, floorYm, session, profiles, loginSlots, duoRitual, duoRitualState, duoRitualMatch, duoRitualFinished, duoSlotProfiles, duoSoloAsked, saySink, ritualLeader, DuoDemoLeftId, DuoDemoRightId, DemoDuoMatch), duoLogin, preGame, flow, journal; зовёт ApplyDuoAnswer фичи | Features/LoginDuoStep.cs, internal sealed LoginDuoStep |
| остаётся во фиче | каркас (поля, конструктор, поверхность ILoginActions и ILoginRitualCount, host-свойства), ступени (ShowPreGame, ApplyStage), открытие входа (ShowLogin), сбросы (ResetDuoLogin, SwitchLoginMode), тик-маршрутизатор (UpdateRitual, DuoLoginEngaged, UpdateLoginMode, ApplyLoginPeople), переходники к шагам, ответы и места (ApplyDuoAnswer, AskSolo, DuoLost, DuoSlotProfilePinned, StepDuoHead, CollectBodySpots, EnterSolo, AcceptDuoSlot, OpenDuoSlotProfiles, OpenDuoSlotNewProfile, SetPlayersCount, StartDuoDemo), демо и попытка, вход и перезапись | следующие шаги цепочки: LoginDuoAnswers (тип 3), LoginDemo (тип 4), LoginEntry (тип 5) |

Личные хранимые поля нового типа: нет. Перенесённый код состояние не хранит: данные
мест живут в окне (через ILoginHost), счёт мест и виды мест: в переданном объекте
DuoLogin (поле фичи duoLogin остаётся у фичи: его читают ResetDuoLogin, ApplyDuoAnswer,
StepDuoHead, AcceptDuoSlot, EnterSolo, DuoRitualMeasures). Свойства-переходники к хосту
в новом типе перечислены в файле LoginDuoStep.cs (19 имен + DemoDuoMatch).

## Решения и проверки

- Имя LoginDuoStep и файл LoginDuoStepTests.cs свободны (grep и ls до создания).
- EnterDuo фичи: читателей в tools/tests нет, только окно (MainWindow.Duo.cs 312), цели
  таблицы (MainWindow.Flow.Login.cs, ILoginHost.cs) и заглушки тестов. Снимаю (пункт 5).
- DemoDuoMatch фичи: читатель только StepRitualDuo 382 (переезжает). StartDuoDemo его
  НЕ читает (читает FillDemoPlayer и DuoHeaderText): после выноса без читателей, снимаю.
  Замечание к брифу в секции «Неверно или неточно».
- Рефлексия: grep GetField(" по duoLogin/ritualHint/ritualFrameScene в tests и tools: 0 вхождений, править нечего.

## Сделано (код)

- Создан tools/player_trial/Features/LoginDuoStep.cs: internal sealed LoginDuoStep,
  тела StepRitualDuo и UpdateDuoLoginPanel перенесены слово в слово; ApplyDuoAnswer: 
  параметр-делегат Action&lt;int?, bool&gt; (в телах ApplyDuoAnswer(i, yes: true/false) стали
  applyDuoAnswer(i, true/false): у делегата имена параметров arg1/arg2, именованные
  аргументы запрещены). Конструктор: ILoginHost, ILoginView preGame, IPreGameFlow flow,
  SessionJournal? journal, DuoLogin duoLogin.
- LoginFeature.cs: тела заменены переходниками прежних имён и сигнатур
  (StepRitualDuo(dt) => duoStep.StepRitualDuo(dt, ApplyDuoAnswer);
  UpdateDuoLoginPanel() => duoStep.UpdateDuoLoginPanel()); добавлены поле duoStep и
  создание в конструкторе; создание LoginSoloStep без параметра profiles.
- LoginFeature.cs, сняты мёртвые члены (grep -w по файлу после выноса: читателей нет):
  DemoDuoMatch, EnterDuo (мёртвая была и до задачи, пункт 5), floorYm, ritualDemoStand,
  DuoDemoRightId, saySink. Сохранены: DuoDemoLeftId (AttemptBodySpots), DuoHeaderText и
  FillDemoPlayer (StartDuoDemo), ritualLeader (ShowLogin), ritualDemo и session и прочие
  (каркас). dead_fwd2 по трём файлам фичи: unused forwarders 0.
- LoginSoloStep.cs: сняты поле profilesFactory, свойство Profiles и параметр конструктора
  profiles (пункт 6); поправлены обе строки создания в LoginSoloStepTests.cs (больше
  создателей нет: grep new LoginSoloStep по tools и tests).
- Новый tests/DanceLab.View.Tests/LoginDuoStepTests.cs: 4 факта (тик в демо: сцена вдвоём
  и прогресс мест; кивок места доходит до фичи делегатом с теми же аргументами через
  живой путь PlayerSession на подставном источнике кадров; панель ставит заголовок и
  строки по данным мест; после сброса мест строки без данных). Заглушки хоста и вида
  свои: члены ILoginHost, которые читает новый тип: Session, RitualT, LeaderT, RitualT
  запись, RitualDemo, RitualDemoStand, FloorYm, RitualLeader, DuoDemoLeftId, DuoDemoRightId,
  LoginSlots, Profiles, DuoRitual, DuoRitualState, DuoRitualMatch, DuoRitualFinished,
  DuoSlotProfiles, DuoSoloAsked, SaySink, DemoDuoMatch (плюс весь остальной интерфейс
  в заглушке, читают его и другие шаги цепочки).

## Размеры (LOC счётчиком проекта, до и после)

| файл | до | после |
| --- | --- | --- |
| tools/player_trial/Features/LoginFeature.cs | 533 | 437 |
| tools/player_trial/Features/LoginDuoStep.cs | новый | 139 |
| tools/player_trial/Features/LoginSoloStep.cs | 190 | 177 |
| tests/DanceLab.View.Tests/LoginDuoStepTests.cs | новый | 197 |
| tests/DanceLab.View.Tests/LoginSoloStepTests.cs | 196 | 196 |

## Проверка

- bash /c/work/dancelab/.pm/copy_check.sh lf2-duo lf2: build exit 0, ошибок сборки 0
  (строка "grep -c error" = 0), четыре строки Passed!:
  - Core: Passed 1088, Skipped 2 (как в вводных);
  - Capture: Passed 93;
  - Voice: Passed 22, Skipped 1;
  - View: Passed 2286, Failed 0 (до задачи 2282: рост ровно на 4 новых факта).
- Прогон фильтром только LoginDuoStepTests перед полным прогоном: Passed 4.

## Неверно или неточно

- Бриф (пункт 4): «Обязательно проверь DemoDuoMatch (его читает ещё StartDuoDemo)»: 
  не подтвердил: StartDuoDemo читает FillDemoPlayer и DuoHeaderText, DemoDuoMatch он не
  зовёт; единственный читатель DemoDuoMatch в фиче был переезжающий StepRitualDuo
  (grep -w по tools и tests). Член снят; DuoHeaderText и FillDemoPlayer сохранены.
- LoginFeature.cs после задачи: 437 строк кода против ожидаемых «около 400-430»:
  на 7 строк больше верхней границы. Остаток это сущности следующих шагов цепочки
  (ответы мест, демо и попытка, вход и перезапись, сбросы), их по брифу трогать нельзя.
- Первый вариант LoginDuoStepTests.cs был 227 строк кода (лимит 200): ужат до 197
  помощниками Tick и Body без изменения фактов.
- Именованные аргументы в теле тика: ApplyDuoAnswer(i, yes: true) стали
  applyDuoAnswer(i, true): у параметра-делегата имена arg1/arg2, именованная передача
  невозможна (единственное отступление от «слово в слово»).
- Живой путь факта 2 потребовал двух поправок теста: экранное X для kinect зеркалится
  (Topology.ScreenXSign = -1: левое место: сырое X -0,9), и в кадре должны быть локти и
  запястья (GestureTracker считает кадр «человеком» только с ними). Метки времени кадров
  растут по номеру кадра.

## Пропущено

- Нет: сущности «ответы мест», «демо и попытка», «вход и перезапись» и остаток
  LoginFeature.cs назначены следующим шагам цепочки брифом, здесь не тронуты.
  LoginFeature.cs остаётся выше 200 до их выноса.

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка lf2): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2286 (2282 и 4 новых факта), отказов 0.
- `LoginDuoStep.cs` прочитан целиком, добавленные строки диффа фичи и шага 1 прочитаны: тик счёта и пересчёт панели перенесены слово в слово, ответ места приходит параметром-делегатом; фича держит два переходника с прежними именами и сигнатурами; мёртвые члены фичи и шага 1 сняты (замечание ведущего из шага 1 выполнено).
- Техническая правка исполнителя принята: в тике именованные аргументы вызова делегата заменены позиционными (у делегата нет имён параметров), в теле тика именованный аргумент `yes:` стал позиционным.
- Неточности брифа ведущего: `DemoDuoMatch` назван читаемым ещё в `StartDuoDemo`, по коду его читали только выехавшие тела (член снят); ожидание 400-430 строк после задачи, вышло 437.
- Размеры: `LoginFeature.cs` 533 → 437 (минус 96), `LoginSoloStep.cs` 190 → 177, `LoginDuoStep.cs` 139.
- Расход: 83 вызова, около 6,71 миллиона токенов: первый вариант теста вышел за 200 строк и был ужат, живой факт с подставным источником кадров потребовал двух поправок. Для задач цепочки вывод: живые факты с трекером писать последними и не гнаться за ними, если поведение уже покрыто регрессией.
