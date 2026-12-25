# T111f8af5: фича попытки, шаг 5 (входы попытки и держатель поверхностей)

Дата: 25.12.2026. Копия: C:/work/dancelab-wt/af5-adapter (ветка af5-adapter).

## План

1. Прочитать AttemptFeature.cs целиком, facts-attempt-members.md.
2. Таблица сущностей в отчёт.
3. AttemptOwnerHost (IPlaybackOwner, IRestartOwner), AttemptOpsHost (5 поверхностей).
4. AttemptStageOps (StagePlay, StartAttempt, RestartFromEnd, PauseByStopPose).
5. Правка конструкторов сущностей и заглушек тестов.
6. Удалить мёртвые пересылки фичи.
7. Тест AttemptStageOpsTests.cs.
8. copy_check, размеры, отчёт.

## Ход работы

- Прочитаны брифы (общий и частный), AttemptFeature.cs (409 строк кода), facts-attempt-members.md,
  семь сущностей-потребителей поверхностей, оба интерфейса владельца, заглушки тестов.
- Разбор: семь поверхностей уходят в два держателя; AttemptStageOps получает IAttemptOpsHost
  (4 новых члена: Stage, StartGateWanted, StartHeld, Start) и поля flow, state, carrierState,
  playback, restart, stopPoseOps, поэтому четыре тела переезжают слово в слово.
- Проверка имён: AttemptOwnerHost, AttemptOpsHost, AttemptStageOps, IAttemptOpsHost нигде не
  заняты (grep по tools src tests). Новых типов три, лимит четыре не превышен.

## Сущности

Имя | Обязанность | Новая поверхность | Тела
AttemptOwnerHost | явные реализации владельца для AttemptPlayback и AttemptRestart | IPlaybackOwner, IRestartOwner (24 + 44 однострочника) | строки фичи 755-826
AttemptOpsHost | явные реализации хостов пяти сущностей шагов 1-4 + входы попытки | IAttemptStopPoseHost, IAttemptStartGateHost, IAttemptLiveHost, IAttemptHudHost, IAttemptCommandsHost (52 однострочника) + IAttemptOpsHost | строки фичи 685-753
AttemptStageOps | входы попытки: StagePlay, StartAttempt, RestartFromEnd, PauseByStopPose | IAttemptOpsHost (хост) | строки фичи 304-337, 391-398, 412-416, 438-454
В AttemptFeature.cs остаются: IAttemptActions (16 явных реализаций), входы-переходники, гарды, ленивые поверхности.

## Новые члены IAttemptOpsHost (только то, чего нет среди пяти поверхностей и что читают четыре тела)

Член | Читает | Источник в OpsHost
Stage Stage { get; } | StagePlay | окно host.Stage
bool StartGateWanted() | StartAttempt | делегат фичи
void StartHeld() | StartAttempt | делегат фичи (restart.StartHeld)
void Start() | StartAttempt | делегат фичи (restart.Start)

Остальные данные четырёх тел переданы AttemptStageOps конструктором: flow (IAttemptFlow), state
(PlayState), carrierState (CarrierState), playback, restart, stopPoseOps: как у sibling-сущностей.

## Ход работы (продолжение)

- Созданы AttemptOwnerHost.cs, AttemptOpsHost.cs (+IAttemptOpsHost), AttemptStageOps.cs: строки
  явных реализаций перенесены слово в слово, тела входов слово в слово; доступа к приватным членам
  меняются через пересылки-аксессоры с прежними именами.
- AttemptFeature.cs: класс больше не перечисляет семь поверхностей (остался IAttemptActions);
  конструктор создаёт ownerHost и opsHost и передаёт их сущностям вместо this; StagePlay,
  StartAttempt, RestartFromEnd, PauseByStopPose остаются переходниками с прежними именами,
  сигнатурами и доступностью (тело в AttemptStageOps, док-комментарии сохранены).
- Сняты 33 закрытых пересылки фичи без читателей (проверены поиском по файлу: каждое имя после
  удаления встречается только в док-комментариях или не встречается вовсе). Остались с
  читателями: mediaOk (CarrierOpen/CarrierClosed), musicEnded (MusicEnded), countdownRemaining
  (CountdownRemaining, CountdownNotLastTick), CoverageOk (конструктор startGateOps).
- dead_fwd2 по всему player_trial: 2 пометки, обе в PreGameChrome.Card.cs (чужой файл задачи,
  существовали до правки, не тронуты). В моих файлах пометок нет.
- Новый тест tests/DanceLab.View.Tests/AttemptStageOpsTests.cs: 6 фактов (шаги паузы и Playing
  ставят данные носителя, Countdown на ступени Play ставит остаток 3, StartAttempt с ожиданием
  позы и без, RestartFromEnd пишет шаг в диаг и закрывает экраны, PauseByStopPose ставит отметку
  отката через хост позы).

## Проверка

- Правка после первого прогона: две лямбды в конструкторе фичи (restart.Restart,
  playback.PauseFromStopPose) потребовали null-forgiving (поля присваиваются ниже по
  конструктору, nullable-анализ не видит отложенное чтение; поведение не изменилось).
- Итог copy_check (bash /c/work/dancelab/.pm/copy_check.sh af5-adapter af5): build exit 0,
  предупреждений 0, четыре строки Passed!:
  Core 1085 (пропусков 2), Capture 93, Voice 22 (пропуск 1), View 2357, отказов 0.
- Число тестов: Core 1085 до и после, Capture 93 до и после, Voice 22 до и после,
  View 2351 до, 2357 после (разность 6 = новые факты).
- Шаг 5 (поиск упоминаний поверхностей вне Features/Attempt*): файлы объявлений
  Attempt/IPlaybackOwner.cs, Attempt/IRestartOwner.cs, Features/AttemptStopPoseOps.cs;
  потребители-сущности AttemptPlayback.cs, AttemptRestart.cs, RestartMedia.cs, CarrierOps.cs,
  AttemptFinalizer.cs, PrepareCountdown.cs, PlayEntries.cs, RestartState.cs (комментарий) и их
  тесты; посторонних упоминаний нет.

## Размеры (строки кода, счётчик locfile.cjs)

Файл | До | После
tools/player_trial/Features/AttemptFeature.cs | 409 | 234
tools/player_trial/Features/AttemptOwnerHost.cs | 0 | 166
tools/player_trial/Features/AttemptOpsHost.cs | 0 | 158
tools/player_trial/Features/AttemptStageOps.cs | 0 | 70
tests/DanceLab.View.Tests/AttemptStageOpsTests.cs | 0 | 115

## Сделано

- AttemptOwnerHost (Features/AttemptOwnerHost.cs): явные реализации IPlaybackOwner (24 члена)
  и IRestartOwner (44 члена) перенесены из фичи слово в слово; объекты (окно, restartState,
  carrierState, state, soloBody, ленивые фабрики чужих фич) конструктором, десять методов
  фичи делегатами (лямбды по полям).
- AttemptOpsHost (Features/AttemptOpsHost.cs, вместе с интерфейсом IAttemptOpsHost): явные
  реализации IAttemptStopPoseHost (16), IAttemptStartGateHost (11), IAttemptLiveHost (8),
  IAttemptHudHost (6), IAttemptCommandsHost (13) слово в слово; новые члены IAttemptOpsHost:
  Stage, StartGateWanted, StartHeld, Start (таблица выше).
- AttemptStageOps (Features/AttemptStageOps.cs, internal sealed): StagePlay, StartAttempt,
  RestartFromEnd, PauseByStopPose с док-комментариями слово в слово; переходники с прежними
  именами, сигнатурами и доступностью остались во фиче.
- AttemptFeature.cs: класс не перечисляет семь поверхностей (остался IAttemptActions);
  конструктор создаёт держатели и передаёт их сущностям; снята 33 закрытая пересылка без
  читателей (список в ходе работы; каждая проверена поиском). Новых типов три, лимит 4 не
  превышен. Тест: AttemptStageOpsTests.cs, 6 фактов, все зелёные.

## Неверно или неточно

- Частный бриф: «файлы сущностей, которым меняется тип хоста в конструкторе». Не подтвердилось:
  держатели реализуют те же интерфейсы, поэтому тип параметра конструктора и тип поля хоста у
  семи сущностей менять не пришлось; все семь файлов сущностей не тронуты. Из-за этого в их
  шапках остались комментарии «(реализует AttemptFeature)»: правка их не входит в разрешённые
  изменения этих файлов.
- Ожидание «AttemptFeature.cs после задачи около 250-280 строк кода»: фактически 234.
- Прежние тесты не менялись совсем: ни одна заглушка не реализует несколько из семи поверхностей
  одним классом, поэтому пункт брифа про правку списка интерфейсов заглушки не применился.

## Пропущено

- Нет. dead_fwd2 показал две мёртвые пересылки в PreGameChrome.Card.cs, но это чужой файл вне
  задачи и пометки существовали до правки (не тронуты).

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка af5): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2357 (2351 и 6 новых фактов), отказов 0.
- `AttemptStageOps.cs` прочитан целиком; в `AttemptOwnerHost.cs` прочитаны конструктор, пересылки и все явные реализации двух поверхностей; в `AttemptOpsHost.cs` прочитаны конструктор (хвост), пересылки и явные реализации пяти поверхностей; первые 95 строк этого файла (объявления полей и начало конструктора) не читались.
- Сверка строк (split_norm.cjs): 14 строк старого файла, которых нет в новых, это объявление класса (сняты семь интерфейсов), семь строк конструктора (держатели вместо `this`), четыре снятых мёртвых пересылки и две строки, перешедшие на делегаты (пауза по позе остановки; пуск с нуля действием рестарта). Сверка отступов (pairs_norm.cjs): 0 пар, изменившихся только пробелами.
- Эквивалентность проверена ведущим: прежний вызов `RestartFromZeroCore()` без аргумента шёл с умолчанием `viaStartGate = false`; в держателе та же строка зовёт делегат с `false`.
- Отступления исполнителя приняты: файлы семи сущностей не менялись (держатели реализуют те же интерфейсы, поэтому тип параметра конструктора остался прежним); в шапках сущностей остались комментарии «реализует AttemptFeature» (правка вне задачи, замечание на будущее).
- Замечание ведущего для второго контура и архитектурного критика: конструктор `AttemptOwnerHost` принимает 20 аргументов, `AttemptOpsHost` больше десяти; это широкий держатель, вопрос о его дроблении открыт.
- Ожидание брифа 250-280 строк кода выше факта (234): снятые мёртвые пересылки уменьшили файл сильнее, чем ожидал ведущий.
- Расход: 60 вызовов, около 4,72 миллиона токенов.
