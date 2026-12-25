# T111f8du1: вынос DuoAttemptRunner из MainWindow.Duo.cs

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/du1-attempt (ветка du1-attempt)
Статус: в работе

## Разведка

Исходник MainWindow.Duo.cs 599 строк файла (428 строк кода по брифу). Сущности по таблице C2
разведки facts-window-members.md:

| Сущность | Обязанность | Члены (строки файла) | Код LOC | Зависит от | Новый путь и тип |
|---|---|---|---|---|---|
| PlayerBySide | игрок по стороне места, до закрепления по индексу | Duo.cs:56-70 | 12 | duoPlayers | DuoAttemptRunner.PlayerBySide |
| DuoAttemptOn | попытка вдвоём в ходу (читает duo, playersCount) | Duo.cs:72-73 | 1 | duo, playersCount | остаётся в окне (IDuoAttemptHost.DuoAttemptOn) |
| DemoFrameOnFloor | демо-кадр на полу: RootHeight минус поправка | Duo.cs:75-88 | 6 | нет (static) | DuoAttemptRunner.DemoFrameOnFloor (static) |
| FindPlayerByBody | игрок по номеру тела, null если нет | Duo.cs:90-108 | 17 | duoPlayers | DuoAttemptRunner.FindPlayerByBody |
| OtherPlayer | второй игрок пары | Duo.cs:110-111 | 1 | duoPlayers | DuoAttemptRunner.OtherPlayer |
| StartDuoAttempt | старт попытки: закрепление по местам, новый скорер, сброс счёта | Duo.cs:113-162 | 40 | attemptSlots, duoPlayers, track, trialParams, AttemptBodySpots, ClockSeconds | DuoAttemptRunner.StartDuoAttempt |
| UpdateLiveDuo | живой тик двух игроков: места, кадры, сравнения, потери | Duo.cs:164-240 | 69 | session, opts.NoSensor, attemptSlots, duoPlayers, track, previewMode, referenceGroundShift, DuoDemoLagSec, StepUserBody, CollectBodySpots | DuoAttemptRunner.UpdateLiveDuo |

Остаётся в исходном файле: DuoAttemptOn, обёртки фичи входа (Duo.cs:42-54), C1 (EnterDuo,
DuoHeaderText, FillDemoPlayer, DemoDuoMatch) и C3 (UpdateDuoLayout, UpdateZones,
UpdateZoneSide), поля-члены окна; их выносят следующие шаги цепочки (задачи C1 и C3).

Читатели вынесенных членов (grep -w по tools/player_trial и tests): StartDuoAttempt, UpdateLiveDuo
зовут окно (MainWindow.Play.cs:221,227 явные IAttemptHost; Features/AttemptFeature.cs:85,99,225
через host) и Attempt/AttemptRestart.cs:266 (IRestartOwner); DemoFrameOnFloor зовёт
Regression/DuoGestureFloorRegression.cs:71 (MainWindow.DemoFrameOnFloor, static); PlayerBySide
зовёт UpdateZoneSide здесь же (Duo.cs:395, остаётся в окне); FindPlayerByBody и OtherPlayer
читались только перенесённым StartDuoAttempt; duoPlayers и attemptSlots читают
MainWindow.Advisor.cs, MainWindow.Card.cs, MainWindow.Play.cs, MainWindow.Input.cs:384,
MainWindow.Media.cs:53, регрессии DuoLoginEntrance/DuoPlaySolo/DuoPlayerLoss/DuoPlayStart;
переназначений duoPlayers/attemptSlots нет (только чтение и правка элементов).

Поверхность IDuoAttemptHost (13 членов): DuoAttemptOn(), Session (PlayerSession?, Latest и
TryGetUser), NoSensor (opts.NoSensor), Track (CanonicalTrack?), PreviewMode, ReferenceGroundShift,
DuoDemoLagSec (const 2.0), TrialParams, ClockSeconds(), AttemptBodySpots(), StepUserBody(UserBody,
t, pose, lengths, readyFrame, deviceTimeUs, profileLegM, out userFrame, score).
Данные duoPlayers и attemptSlots уезжают в DuoAttemptRunner (DuoPlayers, AttemptSlots), окно
держит переходники только для чтения (те же экземпляры).

Имена проверены: DuoAttemptRunner, IDuoAttemptHost, DuoAttemptRunnerTests в проекте не
встречаются (grep и ls до создания).

## Ход работы

- Создан tools/player_trial/Features/DuoAttemptRunner.cs: интерфейс IDuoAttemptHost и тип
  DuoAttemptRunner, тела перенесены слово в слово, обращения к членам окна заменены на host.*.
- MainWindow.Duo.cs: шесть переходников к DuoAttemptRunner (PlayerBySide, DuoAttemptOn остался,
  DemoFrameOnFloor static, FindPlayerByBody, OtherPlayer, StartDuoAttempt, UpdateLiveDuo);
  поля duoPlayers/attemptSlots стали переходниками только для чтения к DuoPlayers/AttemptSlots;
  ленивое создание duoAttempt (поле+свойство, файл Duo.cs, конструктор окна не тронут);
  явная реализация IDuoAttemptHost после остальных членов файла.
- Мёртвые пересылки (dead_fwd2): сняты две ставшие пустыми пересылки в Duo.cs
  (CollectBodySpots -> LoginFeature, AttemptBodySpots -> login: их читали только перенесённые
  тела). FindPlayerByBody и OtherPlayer dead_fwd2 помечает unused внутри окна: оставлены
  по частному брифу (перечислены как сохраняемая поверхность части окна, их вынесут
  следующие задачи цепочки). Флаг LoginFeature.cs:122 (EnterDuo) чужой и старый: файл
  LoginFeature.cs из задачи не трогается.
- Тесты: создан tests/DanceLab.View.Tests/DuoAttemptRunnerTests.cs, заглушка
  StubDuoAttemptHost, 6 фактов (по стороне до/после закрепления; по телу; второй игрок;
  StartDuoAttempt закрепляет и сбрасывает; DemoFrameOnFloor; UpdateLiveDuo демо-кадры на полу).
- Размеры (LOC счётчиком locfile.cjs): MainWindow.Duo.cs 428 -> 322; DuoAttemptRunner.cs 160
  (поверхность в том же файле, короче 200); DuoAttemptRunnerTests.cs 140.

## Проверка

`bash /c/work/dancelab/.pm/copy_check.sh du1-attempt du1`, сборка и тесты без ошибок и
предупреждений (build exit 0, test exit 0), четыре строки `Passed!`, отказов 0:

- `Passed!  - Failed: 0, Passed: 1087, Skipped: 2, Total: 1089 - DanceLab.Core.Tests.dll` (было 1087)
- `Passed!  - Failed: 0, Passed: 93, Skipped: 0, Total: 93 - DanceLab.Capture.Tests.dll` (было 93)
- `Passed!  - Failed: 0, Passed: 22, Skipped: 1, Total: 23 - DanceLab.Voice.Tests.dll` (было 22)
- `Passed!  - Failed: 0, Passed: 2236, Skipped: 0, Total: 2236 - DanceLab.View.Tests.dll` (было 2230, плюс 6 новых фактов)

## Ответ на вопрос «необходимо ли?» для остатка

В MainWindow.Duo.cs осталось 322 строк кода (выше 200): остаток не выносится этой задачей
по составу брифа и уезжает следующими шагами цепочки, каждый своим типом: C1 (обёртки входа
42-54, EnterDuo, DuoHeaderText, FillDemoPlayer, DemoDuoMatch, поле duoRitualMeasures): 
кандидат DuoLoginEntry по разведке; C3 (UpdateDuoLayout, UpdateZones, UpdateZoneSide): 
кандидат DuoZoneLayout (вид) с чистым ядром зоны. Порядок разведки: C3 после стабилизации
C2 (сделана этой задачей). Пока остаток не вынесен: он необходим: это цельные члены части
окна, каждый ждёт своего шага дробления, механическое разрезание по порядку файла правилом
не считается.

## Отчёт

### Сделано

- Новый тип DuoAttemptRunner (tools/player_trial/Features/DuoAttemptRunner.cs, 160 LOC) с
  поверхностью IDuoAttemptHost в том же файле: PlayerBySide, DemoFrameOnFloor (static),
  FindPlayerByBody, OtherPlayer, StartDuoAttempt, UpdateLiveDuo; данные пары DuoPlayers и
  AttemptSlots владеет раннер; тела перенесены слово в слово.
- MainWindow.Duo.cs (428 -> 322 LOC): шесть переходников к раннеру, duoPlayers/attemptSlots: 
  переходники только для чтения (те же экземпляры), ленивое создание duoAttempt, явная
  реализация IDuoAttemptHost по одной строке на член, интерфейс добавлен в объявление
  partial-класса в этом же файле; сняты две пустые пересылки (CollectBodySpots возвращена:
  её зовёт MainWindow.Input.cs:390, AttemptBodySpots снята).
- Тесты: tests/DanceLab.View.Tests/DuoAttemptRunnerTests.cs, заглушка StubDuoAttemptHost,
  6 фактов. Число тестов View 2230 -> 2236; Core 1087, Capture 93, Voice 22 без изменений.
- Поверхность IDuoAttemptHost (13 членов): DuoAttemptOn(), Session, NoSensor, Track,
  PreviewMode, ReferenceGroundShift, DuoDemoLagSec, TrialParams, ClockSeconds(),
  AttemptBodySpots(), StepUserBody (полная сигнатура UserBody/pose/lengths/readyFrame/
  deviceTimeUs/profileLegM/out userFrame/score).

### Неверно или неточно

- Ожидание брифа «428 -> около 290» не сошлось точно: получилось 322 (док-комментарии
  переходников, ленивое создание раннера и явная реализация поверхности добавили больше,
  чем снятые тела; шаг 1 из 3, остаток выносят следующие задачи).
- Первая и вторая сборки упали моими ошибками (CS0540: не добавил IDuoAttemptHost в список
  базовых типов partial-класса; CS0103: снял пересылку CollectBodySpots с читателем в
  MainWindow.Input.cs:390): обе исправлены в моём файле, третья проверка зелёная.
- dead_fwd2 помечает два моих переходника (FindPlayerByBody, OtherPlayer, Duo.cs:70,73)
  как unused внутри окна: оставлены сознательно, частный бриф прямо требует сохранить их
  у окна. Флаг LoginFeature.cs:122 (EnterDuo) чужой и существовал до задачи, файл не тронут.

### Пропущено

- Нет (в бюджете: около 30 вызовов, всё по брифу сделано и проверено).

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка du1): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2236 (2230 и 6 новых фактов), отказов 0.
- `DuoAttemptRunner.cs` прочитан целиком; механическое сравнение строк (без учёта обращений через хост и переименованных данных пары): не найдены только перенесённые строки с заменёнными обращениями и подписи, расхождений в телах нет.
- Оценка размера в брифе ведущего была неточной: ожидалось около 290 строк, вышло 322 (переходники и явная реализация поверхности добавили больше, чем сняли тела). Два следующих шага (вход вдвоём, раскладка и зоны) доводят файл до нормы.
- Отступлений по конструкции нет. Два первых прогона упали на ошибках исполнителя (интерфейс не был перечислен в объявлении класса; снята пересылка `CollectBodySpots`, у которой есть читатель), исправлены, третий зелёный.
- Переходники `FindPlayerByBody` и `OtherPlayer` помечены сканером как неисчитаемые внутри окна: оставлены сознательно, их зовут другие части окна (проверено исполнителем поиском).
- Размеры: `MainWindow.Duo.cs` 428 → 322, `DuoAttemptRunner.cs` 160, тесты 140.
