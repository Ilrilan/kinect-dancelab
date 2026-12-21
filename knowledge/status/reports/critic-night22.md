# Критик, партия 22: проверки ставят шаг и сверка перед командой (T111f3c1b, часть 1); счёт «три счёта» и вход вдвоём в своих типах (T111f8k)

Копия `C:\work\dancelab-wt\crit22` на c88b959 (T111f3c1b часть 1 — коммит 958bb15, «до» 82513c8; T111f8k — коммит c88b959, «до» 958bb15). Чек-лист ведущего — 20 пунктов: 1–7 T111f3c1b часть 1, 8–15 T111f8k, 16–20 общие.

Прогоны с окном у ведущего (основная папка, после влива обеих задач — прогон 74 на c88b959): duo 124, ui 189, catalog 40, pregame 724 — отказов 0; строк flow 145, окончаний «флаги разошлись» и «окно осталось» — 0; тесты: Core 569, Capture 57, View 675, Voice 10; сборка 0 ошибок, 0 предупреждений.

Разбор замечаний ведущим просмотром (21.12.2026, 21:34 мск). Замечаний к коду нет — все 20 пунктов подтверждены независимыми командами и скриптами. Неточности только в числах отчётов исполнителей: в отчёте T111f3c1b часть 1 «FlowCoordinatorMismatchTests 90 → 143» (до задачи 92), а числа AttemptFeature.cs и тестов даны от копии на старой базе (в слитой ветке 1308 и View 675); в отчёте T111f8k итоговая таблица не обновлена после поправки первого контура (LoginFeature.cs 720 и DuoLogin.cs 147 против фактических 721 и 153). Оба отчёта поправлены ведущим. Поправки первого контура (до критика): имя метода фичи `StagePlay` вместо `Stage` (закрывал имя перечисления ступеней), слово «staged» в комментариях заменено русскими словами, `AttemptFlowTests` сокращён до 149 строк кода; в T111f8k восстановлен прежний порядок запоминания последних видов и поз мест (`DuoLogin.Remember` после ответов мест, перед пересчётом панели).

## Отчёт критика, партия 22 — T111f3c1b часть 1 и T111f8k, копия C:\work\dancelab-wt\crit22 на c88b959

## Подтверждено

**1** — `git diff --numstat 82513c8 958bb15`: ровно 13 файлов, все числа совпали (87/0 отчёт; 9/3 AttemptFlowTests; 122/0 AttemptStageTests; 62/0 FlowCoordinatorMismatchTests; 3/3 GameChecksTests; 19/0 AttemptFeature; 17/7 FlowCoordinator; 13/6 MainWindow.Play; 9/10 GameChecks; 1/1, 4/4, 1/1 регрессии; 10/10 GameShots).
**2** — GameChecks.cs:22,25,28,31 — ровно 4 члена; grep `Checks.SetPaused|Checks.SetPreviewMode|Checks.SetCountdownRemaining|SetPreviewMode(|SetCountdownRemaining(` в tools/ и tests/ — 0 (exit 1); SetPaused — член IAttemptView (AttemptFeature.cs:72, интерфейс с :24).
**3** — numstat 19/0: ни одна прежняя строка не тронута (включая `stage != Stage.Play`), using не добавлены; switch: Playing→paused=false, Paused→paused=true, Countdown→countdownRemaining=3, Preview→previewMode=true, прочие — ArgumentException (AttemptFeature.cs:1055-1063); носители/вид/журнал/шаг автомата не пишутся.
**4** — MainWindow.Play.cs:278-285 ровно как в чек-листе; дифф 13/6 — сняты три установщика, добавлен метод, остальное комментарии.
**5** — grep: 16 мест, состав точный (GameShots 115,125,137,152,167,178,301 Paused; 202 Playing; 159 Countdown; 224 Preview; UiRegression 899; PreGame 3023,3053,3214,3250; MusicRegression 472); дифф подтверждает карту SetPaused(true)→Paused ×12, SetPaused(false)→Playing ×2, SetCountdownRemaining(3)→Countdown, SetPreviewMode(true)→Preview.
**6** — FlowCoordinator.Handle: `var lens = readState()`, сверка оба-Play-и-неравны → `NoteFlagMismatch(lens.Step)`, затем `machine.Jump(lens)`; дальше без изменений; NoteProgram/NoteFlagMismatch вне диффа.
**7** — AttemptStageTests 5 фактов; FlowCoordinatorMismatchTests 4 факта (строка 146: «…флаги разошлись: Paused» на Play; 174: без окончания вне Play); AttemptFlowTests 5 фактов, факт изменён (`actions.Register("PauseResume", _ => lens = pauseMenu)`, строка «тот же шаг»); GameChecksTests: карта `{ StagePlay, SetMediaOk, SetMusicEnded, SetGesturesFrozen }`, `Assert.Equal(4, ...)`.
**8** — numstat 958bb15→c88b959: ровно 9 файлов, все числа совпали, .csproj не менялись.
**9** — тела RitualRootPosition (18 строк тела) и LegsMissing (6) извлечены из 958bb15 скриптом — слово в слово, отличие только private→public; тип знает лишь DanceLab.Core.Reconstruction/Scene; LoginRitualRuleTests — 12 фактов.
**10** — LoginRitual.Step:102-194 — сверено с прежним StepRitual (старые строки 502-608) больше двадцати строк: ritual.Update, try/catch канон, Settle/Done→азимут+корень, часы с RitualTracker.GraceSec, три подсказки, Finished через ProfileMatcher.Match; GreetHoldSec=2.0 (:73), RitualRestartSec=1.5 (:76).
**11** — LoginFeature.cs:426-527: сбор входных слово в слово (428-470 = старые 458-500), ritualCount.Step, SetRitualScene, RemeasureFinished→CalibrateSceneFromRitual+FinishRemeasure+return, Finished — калибровка только на Done + те же строки saySink/журнала, GreetReady — «часы: приветствие»+EnterAs(Profile!), RestartDue — сброс полей и `new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false)` (:523), в конце SetRitual(:526).
**12** — DuoLogin.Step:111-184 = счётная часть старого StepRitualDuo (651-720): loginSlots.Update, часы (демо → обнуление :121-124, живой вход → SwitchedSolo :126-131), смотрители голов, duoRitual[i].Update, окончание места (мерки/совпадение/pin), SlotUserFrame кадров (:179-180); Remember зовётся обвязкой на LoginFeature.cs:631 — после SetRitualSceneDuo (:625) и перед UpdateDuoLoginPanel (:632), как старые 753-758 после ответов (:728-744).
**13** — пять методов DuoLoginText слово в слово против старых (DuoLineText 47, DuoSlotButtonsFor 14, DuoPlaceKindFor 16, SlotUserFrame 13, CollectBodySpots 16 строк тела); отличия — параметры вместо полей, LegsMissing→LoginRitualRule.LegsMissing (:114), параметр side удалён у обоих кнопочных/родовых.
**14** — интерфейсы ILoginView/ILoginHost/ILoginActions (старые строки 38/65/119) вне хунков диффа (первый хунк — старые 1-7, второй начинается со 146); файлы окна в numstat отсутствуют; пересылка CollectBodySpots — LoginFeature.cs:735-737; DuoRitualMeasures — :152; lastDuoFloor в старом: объявление :172 + единственная запись :760, чтений 0, в новом удалён.
**15** — LoginRitualRuleTests 12 фактов; DuoLoginTextTests 8 фактов, StaRunner/MainWindow — 0 вхождений; LoginFeatureTests — ровно 4 хунка диффа = 4 названных факта, остальные не менялись.
**16** — замер скриптом (пустые + целые-комментарии исключены): AttemptFeature 1308 (1297); FlowCoordinator 70 (65); MainWindow.Play 186 (181); GameChecks 14 (16); AttemptStageTests 99; FlowCoordinatorMismatchTests 143 (92); AttemptFlowTests 149 (145); LoginFeature 721 (944); LoginRitual 135; DuoLogin 153; DuoLoginText 123; LoginRitualRule 37; LoginRitualRuleTests 98; DuoLoginTextTests 129 — все 14 чисел совпали.
**17** — grep «Staged|staged» tools/+tests/ = 0; «using PlayStage» = 0; `void Stage(` = 0.
**18** — build: 0 ошибок, 0 предупреждений; тесты: Core 569 (567 пройдено, 2 пропущено), View 675 (0 не пройдено), Capture 57, Voice 10 (9 пройдено, 1 пропущено) — не пройдено 0, ожидание совпало.
**19** — все 22 файла: CRLF (0 голых LF/CR), UTF-8 без BOM (roundtrip-проверка), концевой перевод строки — OK.
**20** — подтверждено: отчёт T111f3c1b говорит AttemptFeature 1304 (строка 86) и View 666 (строка 66); его «до» = 1293 — это размер на 93f4536 (замер: 93f4536 = 1293, 82513c8 = 1297), т.е. числа копии checks1 на старой базе; в слитой ветке 1308 (замер) и View 675 (мой прогон). Остальные числа отчётов против фактических: строки кода (см. п.16), факты (12/8/5/4/2), состав файлов — сходятся.

Полный прогон: `dotnet build DanceLab.sln` — 0/0; `dotnet test --no-build` — Core 569 (2 skip), View 675, Capture 57, Voice 10 (1 skip), не пройдено 0.

## Неверно или неточно

- **20 (отчёт T111f3c1b, строка 27)**: «FlowCoordinatorMismatchTests 90 → 143» — фактически до было 92 кодовых строки (замер на 82513c8; коммит 93f4536 тоже пишет 92). 143 — верно.
- **20 (отчёт T111f8k, итоговая таблица строки 100 и 102)**: «LoginFeature.cs 720», «DuoLogin.cs 147 / всего 214» — устаревшие числа до поправки первого контура; в разделе поправки (строка 92) 721 и 153 — что и подтверждено замером (721/153, всего 916? нет: всего 225 по numstat для DuoLogin). Само несоответствие внутри отчёта: таблица не обновлена после поправки.

## Пропущено

Нет — все 20 пунктов проверены.

Скрипты проверки — в `C:\work\dancelab-wt\crit22\.pm\` (extract_old.cjs, extract_ranges.cjs, count_code.cjs, count_base.cjs, check_eol.cjs).
