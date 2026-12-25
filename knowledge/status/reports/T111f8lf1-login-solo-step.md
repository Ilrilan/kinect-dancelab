# T111f8lf1: фича входа, шаг 1: счёт соло (LoginSoloStep)

Дата: 25.12.2026
Исполнитель: implementer. Копия: C:/work/dancelab-wt/lf1-solo (ветка lf1-solo).

## Ход работы

- Брифы прочитаны (общий task-split-common.md, частный T111f8lf1.md).
- Прочитаны разведка facts-login-remainders.md (разделы 1-2), исходник LoginFeature.cs (652 LOC),
  заглушки LoginFeatureTests.Helpers.cs / LoginFeatureTests.Match.cs, RitualTracker / LoginRitual /
  RitualDemo / RitualLeader (для доводки тика до исхода на заглушках).
- Создан tools/player_trial/Features/LoginSoloStep.cs (internal sealed): тик StepRitual, исходы
  RitualRestart, RitualResult, RitualEnter, RitualRemeasured, MatchKind, статический LoginMatch,
  личные ritualFrameScene и ritualHint; поверхность ILoginRitualCount объявлена в том же файле.
  EnterAs и FinishRemeasure остаются у фичи (шаг 5 цепочки) и передаются шагу параметрами метода:
  RitualEnter(Action<UserProfile, BodyMeasures?>), RitualRemeasured(Action).
- LoginFeature.cs: класс дополнен ILoginRitualCount (явная реализация, две строки), поле
  ritualCount осталось (снят readonly), добавлено поле solo, тела заменены переходниками;
  сняты закрытые члены без читателей: свойства ritualFacingRad и ritualRootPos, пересылка
  CalibrateSceneFromRitual. Мёртвая пересылка EnterDuo не тронута (так вел бриф).
- Тесты: tests/DanceLab.View.Tests/LoginSoloStepTests.cs, факты: тик без сенсора по времени до
  исхода с LoginOutcome (RitualOutcomes.Done) и калибровкой, MatchKind по данным совпадения,
  RitualResult показывает записанное виду, RitualEnter зовёт вход с профилем и мерками,
  пороги статического LoginMatch. Заглушки свои (хост с настоящими RitualTracker и RitualLeader,
  вид, раковина потока, чужие фичи) по образцу LoginFeatureTests.Helpers.cs.
- dead_fwd2: LoginFeature - единственная пометка EnterDuo (старая мёртвая, оставлена по брифу),
  LoginSoloStep чист. moved_check (старый файл против нового): missing 600 (строки, оставшиеся
  у фичи и прежние докомментарии), surplus 36 (шапка, интерфейс, конструктор, свойства
  с одной стороной, две строки вызова делегатов enterAs/finishRemeasure).
- Имя LoginSoloStep и ILoginRitualCount до создания проверены grep по tools, src, tests: не
  заняты. GetField-рефлексии на снятые имена в tests и tools нет.
- Прицельная сборка View.Tests и прогон 5 новых фактов: зелёные (первый вариант факта тика
  падал: в заглушке не стоял RitualDemo = true, без сессии и без демо счёт вечно Waiting;
  исправлено в заглушке теста, код переноса не менялся).

## Итог

### Сделано

- Новый тип LoginSoloStep, C:/work/dancelab-wt/lf1-solo/tools/player_trial/Features/LoginSoloStep.cs
  (internal sealed, 181 LOC): тик StepRitual, исходы события LoginOutcome (RitualRestart,
  RitualResult, RitualEnter, RitualRemeasured), MatchKind, статический LoginMatch; личные данное
  ritualFrameScene и ritualHint. Поверхность ILoginRitualCount (одно свойство RitualCount с
  чтением и записью) объявлена в том же файле, фича реализует её явно. Конструктор запоминает:
  ILoginHost host, ILoginView preGame, IPreGameFlow flow, SessionJournal? journal,
  Func<IProfilesActions> profiles, ISceneCheckActions sceneCheck, ILoginRitualCount state.
  Новый тип получает ILoginHost целиком, как SceneSetupTickRouter получает ISceneSetupHost.
- LoginFeature.cs правлен: класс дополнен ILoginRitualCount (явная реализация, две строки),
  поле ritualCount осталось у фичи (снят readonly), поле solo создаётся в конструкторе; семь
  входов заменены переходниками с прежними именами, сигнатурами и доступностью (статический
  LoginMatch остался статическим переходником: вид PreGameChrome.Login.cs и tests Match не
  менялись). Сняты закрытые члены фичи без читателей: свойства ritualFacingRad, ritualRootPos,
  пересылка CalibrateSceneFromRitual.
- Тесты C:/work/dancelab-wt/lf1-solo/tests/DanceLab.View.Tests/LoginSoloStepTests.cs, 5 фактов
  на заглушках без окна: тик без сенсора идёт по времени и по окончании подаёт LoginOutcome
  (RitualOutcomes.Done) с калибровкой сцены; MatchKind по данным совпадения; RitualResult
  показывает записанные данные виду; RitualEnter зовёт вход фичи с профилем и мерками; пороги
  статического LoginMatch. Прежние тесты не менялись.
- Числа тестов: View 2242 -> 2247 (+5); Core 1088 (2 пропуска), Capture 93, Voice 22 (1 пропуск)
  - без изменений. Полная проверка `bash /c/work/dancelab/.pm/copy_check.sh lf1-solo lf1`:
  build exit 0, error-строк 0, отказов 0, строки Passed!:
  - `Passed!  - Failed:     0, Passed:  1088, Skipped:     2 ... DanceLab.Core.Tests.dll`
  - `Passed!  - Failed:     0, Passed:    93, Skipped:     0 ... DanceLab.Capture.Tests.dll`
  - `Passed!  - Failed:     0, Passed:    22, Skipped:     1 ... DanceLab.Voice.Tests.dll`
  - `Passed!  - Failed:     0, Passed:  2247, Skipped:     0 ... DanceLab.View.Tests.dll`
- Размеры затронутых и новых файлов (LOC счётчиком .pm/locfile.cjs, до -> после):
  | файл | до | после |
  |---|---|---|
  | tools/player_trial/Features/LoginFeature.cs | 652 | 533 |
  | tools/player_trial/Features/LoginSoloStep.cs | 0 | 181 |
  | tests/DanceLab.View.Tests/LoginSoloStepTests.cs | 0 | 199 |
- Механические проверки: moved_check (копия исходника до правок против нового файла): missing
  600 (строки, оставшиеся у фичи, и прежние докомментарии), surplus 36 (шапка, интерфейс,
  конструктор, односторонние свойства-переходники, две строки вызова делегатов); dead_fwd2 по
  tools/player_trial: в LoginFeature помечена только старая мёртвая EnterDuo (оставлена по
  брифу, снимает другая задача), LoginSoloStep чист; снятые строки: 3 (два свойства, одна
  пересылка).

### Неверно или неточно

- RitualEnter и RitualRemeasured в новом типе принимают делегаты параметром метода
  (enterAs, finishRemeasure): EnterAs и FinishRemeasure остаются у фичи до шага 5 цепочки
  (LoginEntry), а состав конструктора из брифа их не включает; разрешено общим брифом
  («обращения к приватным членам через параметры конструктора или метода»). Тела перенесены
  слово в слово, кроме этих двух строк вызова (в moved_check входят в surplus 36).
- Поле ritualCount фичи: снят readonly, чтобы явная реализация ILoginRitualCount писала в него
  (две строки, как вел бриф).
- Ленивая фабрика profiles запомнена новым типом по брифу («как у фичи»), самими телами тика
  пока не читается (тик читает host.Profiles через свойство profiles); хранится с резолвингом
  в момент вызова, как у фичи.
- Число тестов View до правок оказалось 2242, а не 2236 из брифа; в отчёте строки Passed! как
  есть: 2247 = 2242 + 5 новых фактов.

### Пропущено

- Нет по существу задачи. Исходный файл остаётся 533 LOC (норма 200 не достигнута сознательно):
  это шаг 1 цепочки из пяти; остались каркас (поля, конструктор, поверхность ILoginActions,
  host-свойства, пересылки к окну), тик-маршрутизатор UpdateRitual, вопрос «Играем вдвоём?»
  (UpdateLoginMode, ApplyLoginPeople, DuoLoginEngaged), счёт и панель вдвоём (StepRitualDuo,
  UpdateDuoLoginPanel), ответы и места (ApplyDuoAnswer, AskSolo, DuoLost, DuoSlotProfilePinned,
  StepDuoHead, EnterSolo, AcceptDuoSlot, OpenDuoSlotProfiles, OpenDuoSlotNewProfile, места
  сторон, CollectBodySpots, демо и попытка), вход и перезапись (EnterAs, FinishRemeasure,
  ProfileLegM, LoginMeasures), открытие и сбросы (ShowLogin, ResetDuoLogin, SwitchLoginMode),
  ступени (ShowPreGame, ApplyStage) - это шаги 2-5 цепочки, не выносится в этой задаче.
- Временные файлы (копия исходника до правок, логи moved_check и dead_fwd2) удалены после
  проверок; git не трогался.

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка lf1): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2247 (2242 и 5 новых фактов), отказов 0.
- `LoginSoloStep.cs` прочитан целиком, дифф `LoginFeature.cs` прочитан: тик счёта, четыре исхода, `MatchKind` и `LoginMatch` перенесены слово в слово; семь входов остались переходниками с прежними именами, сигнатурами и доступностью; статический `LoginMatch` остался статическим.
- Отступления исполнителя приняты: `RitualEnter` и `RitualRemeasured` принимают делегаты (`EnterAs`, `FinishRemeasure` остаются у фичи до шага входа цепочки); поле `ritualCount` потерял `readonly` ради явной реализации `ILoginRitualCount` (запись через поверхность на самом деле не идёт, шаг только читает счётчик).
- Замечание ведущего для следующего шага цепочки: в `LoginSoloStep` поле `profilesFactory` и свойство `Profiles` не читаются (тик читает `host.Profiles`); снимаются задачей T111f8lf2.
- Неточность брифа ведущего: база View названа 2236, в копии до правок 2242.
- Размеры: `LoginFeature.cs` 652 → 533 (минус 119), `LoginSoloStep.cs` 181, `LoginSoloStepTests.cs` 199.
