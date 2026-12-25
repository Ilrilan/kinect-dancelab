# T111f8af2: AttemptFeature -> AttemptStartGateOps (ожидание начальной позы)

Дата: 25.12.2026
Статус: в работе

## Разбор исходного файла

Файл tools/player_trial/Features/AttemptFeature.cs, 993 строки файла (544 строк кода по брифу).
Часть сущностей уже вынесена своими файлами (AttemptPlayback, AttemptRestart, VideoFrameStep,
UserBodyDisplay, PauseScreensOps, FinalOverlay, AttemptFlags, AttemptStopPoseOps); в этой задаче
выносится группа Г3 разведки (facts-attempt-members.md, раздел 2 Г3, вынос 5).

| Сущность | Обязанность | Члены (строки файла) | Строк кода | Зависимости | Путь и тип |
|---|---|---|---|---|---|
| Ожидание начальной позы | тик ожидания (кадры игроков в буфер наблюдателя, решение, показ вида, событие StartPoseHeld), условие включения, сброс удержания; владелец наблюдателя StartGateWatcher | UpdateStartGateTick (748-791), StartGateWanted (699-703), ResetStartGateHold (729-733), поле startGateWatcher (46, конструктор 181) | 48 | StartGateWatcher, flags.StartGate, track, demoInput, DuoAttemptOn, duoPlayers/soloBody, trialParams, tuning, CoverageOk, game (3 метода вида), flow.Emit | Features/AttemptStartGateOps.cs, internal sealed AttemptStartGateOps + interface IAttemptStartGateHost (в том же файле) |
| Остаток фичи | ход танца: входы-переходники к вынесенным сущностям, явные реализации поверхностей, конструктор, HUD, StagePlay | всё остальное | 496 | хост, вынесенные сущности, IAttemptView | остаётся в Features/AttemptFeature.cs |

Одна сущность в этой задаче (лимит 4 не превышен). Отмечено по коду: тик ожидания НЕ зовёт
сброс трекеров позы остановки (ResetStopPoseTrackers), поэтому член поверхности для него не нужен.
Свойство-переходник tuning (строка 61) после выноса остаётся без читателей, снимается по dead_fwd2.

## Поверхность IAttemptStartGateHost (реализует AttemptFeature явно)

| Член | Реализация у фичи | Для чего перенесённым телам |
|---|---|---|
| bool DuoAttemptOn() | DuoAttemptOn() | ветка соло/дуо в тике |
| IAttemptDuoRun[] DuoPlayers | duoPlayers | LastFrame и Name игроков |
| IAttemptBody SoloBody | soloBody | LastFrame соло |
| CanonicalTrack? Track | track | Sample(0) и гейт null |
| bool StartGate | flags.StartGate | тик работает только в ожидании |
| TrialParams TrialParams | trialParams | мёртвая зона условия |
| TuningSettings Tuning | host.Tuning | время удержания (полоса, событие) |
| PlayerSession? Session | session | условие StartGateWanted |
| CanonicalFrame? StartGateDemoFrame | demoInput.StartGateDemoFrame | суррогат кадра регрессий |
| bool StartGateSessionDemo | demoInput.StartGateSessionDemo | суррогат сессии регрессий |
| void EmitStartPoseHeld() | flow.Emit(CommandKind.StartPoseHeld, null) | событие попытки (команду ставит фича, как EmitStopPoseFired в шаге 1) |

Правило покрытия (CoverageOk) наблюдатель получает параметром конструктора сущности (метод-группа
фичи), как прежде: new StartGateWatcher(CoverageOk). Игровой экран IAttemptView (SetStartGateHint,
ShowStartGate, SetStartGateProgress) передаётся параметром конструктора.

## Ход работы

- Создан Features/AttemptStartGateOps.cs (тип internal sealed + interface IAttemptStartGateHost
  в том же файле); тела UpdateStartGateTick, ResetStartGateHold, StartGateWanted и наблюдатель
  startGateWatcher переехали слово в слово; сменены только обращения к приватным членам фичи
  на хост (session -> host.Session, flags.StartGate -> host.StartGate, track -> host.Track,
  demoInput.X -> host.X, DuoAttemptOn() -> host.DuoAttemptOn(), duoPlayers -> host.DuoPlayers,
  soloBody -> host.SoloBody, trialParams -> host.TrialParams, tuning -> host.Tuning) и
  flow.Emit(StartPoseHeld) -> host.EmitStartPoseHeld() (команду в автомат ставит фича, как
  EmitStopPoseFired в шаге 1). CoverageOk передаётся параметром конструктора.
- AttemptFeature.cs: поле startGateWatcher заменено на startGateOps; в конструкторе
  new AttemptStartGateOps(CoverageOk, this, game); три входа остались у фичи
  однострочниками-переходниками (UpdateStartGateTick, ResetStartGateHold, StartGateWanted,
  их зовут окно, автомат, регрессии и прежние тесты); класс реализует IAttemptStartGateHost
  явно (11 членов). Публичная поверхность фичи прежняя.
- Мёртвое свойство-переходник tuning (строка 61) снято: после выноса читателей нет
  (grep -w tuning: только объявление); dead_fwd2 его не пометил (эвристика, в файле появились
  члены IAttemptStartGateHost.Tuning), решает сборка и тесты. Чужих файлов это не касается.
- Имена проверены до создания: class AttemptStartGateOps и файл AttemptStartGateOpsTests.cs
  в проекте не встречались (grep/ls: 0 вхождений).
- moved_check (снапшот исходника до правок против нового файла): new non-empty 124,
  совпали слово в слово 67 строк переноса; surplus 57, все из разрешённых категорий: шапка
  и док-комментарии нового файла, объявление IAttemptStartGateHost с членами, конструктор,
  и перенесённые строки с заменой приватных членов на хост (список выше) и строка комментария
  «CountdownRestart (ниже)» -> «CountdownRestart».
- dead_fwd2 по всем файлам tools/player_trial: unused 3 (LoginFeature.cs:122,
  MainWindow.Duo.cs:71, MainWindow.Duo.cs:74): чужие файлы, не трогал. В моём исходном файле
  пометок unused нет.
- Тесты: tests/DanceLab.View.Tests/AttemptStartGateOpsTests.cs, заглушка StubStartGateOpsHost
  (ровно члены IAttemptStartGateHost) + существующие StubAttemptView, StubAttemptBody,
  StubAttemptDuoRun, StopPoseDemo.Pose. 5 фактов: тик вне ожидания не трогает вид и не подаёт
  событие; тик без позы не подаёт событие, показывает подсказку «Войдите в кадр целиком» и
  пустую полосу; удержание позы ведёт полосу видом (доля больше нуля) и подаёт StartPoseHeld;
  сброс ожидания снимает удержание (сразу после сброса нового события нет); StartGateWanted
  истинно на суррогатах сессии/кадра регрессий и ложно без сенсора.

## Размеры (счётчик locfile, до -> после)

| Файл | До | После |
|---|---|---|
| tools/player_trial/Features/AttemptFeature.cs | 544 | 514 |
| tools/player_trial/Features/AttemptStartGateOps.cs (новый) | - | 77 |
| tests/DanceLab.View.Tests/AttemptStartGateOpsTests.cs (новый) | - | 120 |

AttemptFeature.cs остаётся 514 строк кода, больше 200: это шаг 2 цепочки дробления фичи
(шаг 1 поза остановки слит, следующие выносы отдельными задачами по разведке, раздел 4:
гарды условий, живой пользователь, HUD, команды IAttemptActions, затем перевод зовущих).
Осталось: около 130 строк однострочных пересылок и переэкспортов, входы окна и тестов,
явные реализации IPlaybackOwner/IRestartOwner/IAttemptActions, конструктор из 23 параметров,
UpdateLive и StagePlay. Выносить их одним шагом бриф запрещает (не больше четырёх новых типов,
здесь один), поэтому ответ на «необходимо ли?»: остаток уходит в следующие шаги цепочки.

## Сделано

- Сущность «ожидание начальной позы» вынесена из tools/player_trial/Features/AttemptFeature.cs
  в новый тип AttemptStartGateOps (tools/player_trial/Features/AttemptStartGateOps.cs, 77 строк
  кода, internal sealed + узкая поверхность IAttemptStartGateHost в том же файле): тик
  UpdateStartGateTick, условие StartGateWanted, сброс ResetStartGateHold, наблюдатель
  StartGateWatcher переехали слово в слово; владелец наблюдателя теперь сущность. Поверхность
  хоста: таблицей выше (11 членов), CoverageOk параметром конструктора, событие StartPoseHeld
  подаёт фича через EmitStartPoseHeld.
- AttemptFeature.cs: публичная поверхность прежняя; три входа (UpdateStartGateTick,
  ResetStartGateHold, StartGateWanted) остались однострочниками-переходниками; класс явно
  реализует IAttemptStartGateHost. Снято мёртвое свойство tuning. Размер: 544 -> 514 строк кода.
- Новый тест tests/DanceLab.View.Tests/AttemptStartGateOpsTests.cs: 5 фактов (тик вне ожидания,
  тик без позы, удержание с событием StartPoseHeld и полосой вида, сброс удержания,
  StartGateWanted на суррогатах). Прежние тесты не менялись.
- Проверка копии одной командой (bash /c/work/dancelab/.pm/copy_check.sh af2-startgate af2):
  сборка без ошибок и предупреждений (build exit 0, строк error/warning в журнале нет),
  четыре строки Passed!, отказов 0:
  - Passed!  - Failed:     0, Passed:  1088, Skipped:     2, Total:  1090 - DanceLab.Core.Tests (бриф: 1088, 2 пропуска)
  - Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93 - DanceLab.Capture.Tests (бриф: 93)
  - Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23 - DanceLab.Voice.Tests (бриф: 22, 1 пропуск)
  - Passed!  - Failed:     0, Passed:  2247, Skipped:     0, Total:  2247 - DanceLab.View.Tests (моих фактов 5)
- Механические проверки: moved_check (67 строк переноса совпали слово в слово, 57 surplus из
  разрешённых категорий), dead_fwd2 (в моём файле пометок нет, 3 пометки в чужих не тронуты),
  размеры (таблица выше).

## Неверно или неточно

- Число тестов View до задачи: бриф называл 2236 плюс мои факты, фактически база была 2242
  (2247 после минус 5 моих фактов, отказов 0). По брифу строки Passed! приведены как есть;
  рост равен числу новых фактов.
- dead_fwd2 не пометил свойство tuning в AttemptFeature.cs (эвристика скрипта), хотя читателей
  после выноса нет (grep -w tuning: только объявление). Снял его по собственной проверке grep,
  а не по пометке скрипта; сборка и все тесты это подтверждают.
- Форма вызова moved_check в частном брифе (два аргумента) не соответствует usage скрипта
  (второй аргумент это список instances); вызывал с пустым списком: moved_check.cjs <снапшот> "" <новый файл>.

## Пропущено

- Нет. Остаток AttemptFeature.cs (514 строк кода, больше 200) уходит в следующие шаги цепочки
  дробления (гарды, живой пользователь, HUD, команды IAttemptActions, перевод зовущих) -
  одним шагом это запрещено брифом; перечень в разделе «Размеры».

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка af2): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2247 (2242 и 5 новых фактов), отказов 0.
- `AttemptStartGateOps.cs` прочитан целиком; дифф `AttemptFeature.cs` прочитан: три тела и наблюдатель переехали, обращения к закрытым членам фичи заменены поверхностью хоста, три входа остались однострочными переходниками.
- Сверка строк переноса скриптом split_norm: строки тел совпадают с прежними с точностью до замен `host.`; прочее в списке расхождений относится к каркасу (объявление поверхности, конструктор, подписи явных реализаций) и к артефактам таблицы замен.
- Снятое свойство-переходник `tuning`: после выноса читателей нет, сборка без ошибок это подтверждает.
- Неточность брифа ведущего: база View названа 2236, в копии до правок 2242.
- Размеры: `AttemptFeature.cs` 544 → 514 (минус 30), `AttemptStartGateOps.cs` 77, `AttemptStartGateOpsTests.cs` 120.
- Остаток фичи 514 строк кода уходит следующими шагами цепочки (гарды условий, живой пользователь, HUD, команды, перевод зовущих).
