# T111f8k: LoginFeature.cs — счёт «три счёта» и вход вдвоём вынесены в свои типы (LoginRitual, DuoLogin, DuoLoginText, LoginRitualRule)

## Ход работы

- 20:53 — прочитаны LoginFeature.cs (1221 строки), спека T111f8, образцы T111f8h/T111f8i
  (StartGateWatcher, StartGateRule + тесты), LoginFeatureTests.cs, ядерные типы
  (RitualTracker/RitualState, RitualLeader — StepAt/PoseAt чистые, RitualDemo, PlayerSlots,
  DuoLoginAnswers, ProfileMatcher, Reconstruction.Types). Внешние вызовы фичи — только
  пересылки окна (MainWindow.Login/Ritual/Duo.cs, ProfilesFeature) и тесты LoginFeatureTests;
  CollectBodySpots/DuoSlotButtonsFor/DuoPlaceKindFor/DuoLineText вне фичи зовут только тесты.

### Перечень полей фичи, которые StepRitual читает и пишет

| Поле | Читает | Пишет | Владелец после выноса |
|---|---|---|---|
| ritualT (host.RitualT) | StepRitual, ShowLogin, SwitchLoginMode | StepRitual (`+= dt`), ShowLogin, SwitchLoginMode | окно (поверхность ILoginHost не меняется); в Step — параметр |
| leaderT (host.LeaderT) | StepRitual, ShowLogin, SwitchLoginMode | StepRitual (0 или `+= dt`), ShowLogin, SwitchLoginMode | окно; в Step — параметр и в результате |
| leaderAbsentSec | только StepRitual | StepRitual, ShowLogin (0), SwitchLoginMode (0) | **LoginRitual** (переезжает) |
| ritualDoneT | только StepRitual | StepRitual, ShowLogin (0), SwitchLoginMode (0) | **LoginRitual** (переезжает) |
| lastRitualState (host) | StepRitual, ApplyLoginPeople | StepRitual, ShowLogin, SwitchLoginMode | окно; пишется из результата Step |
| ritual (host.RitualTracker) | StepRitual, ShowLogin | Update/Reset внутри StepRitual | окно; объект передаётся в Step параметром |
| ritualFinished (host) | StepRitual, LoginMeasures | StepRitual, ShowLogin, SwitchLoginMode | окно; в Step — параметр, из результата |
| ritualMeasures (host) | StepRitual, FinishRemeasure, LoginMeasures | StepRitual, ShowLogin, SwitchLoginMode | окно; из результата Step |
| ritualMatch (host) | StepRitual, ShowLogin, SwitchLoginMode | StepRitual, ShowLogin, SwitchLoginMode | окно; в Step — параметр и из результата |
| ritualFacingRad, ritualRootPos (host) | окно (EnterDuo и др.) | StepRitual, ShowLogin, SwitchLoginMode | окно; из результата Step |
| remeasureProfileId (host) | StepRitual, DuoLoginEngaged, EnterAs, FinishRemeasure | ShowLogin, EnterAs, FinishRemeasure | окно; в Step — параметр (remeasure) |
| ritualDemo, ritualDemoStand, LoginDemoPeople, floorYm, session, host.PlayerId, ritualLeader | StepRitual (входные) | — | окно; обвязка собирает входные |
| profiles.Profiles | StepRitual (узнавание) | EnterAs, FinishRemeasure | окно; в Step — параметр |
| preGame (вид), journal, saySink, CalibrateSceneFromRitual, FinishRemeasure, EnterAs | StepRitual | — | остаются во фиче (показ/журнал/действия) |

Константы GreetHoldSec, RitualRestartSec, RitualRestartHint — только StepRitual → **LoginRitual**.
Решение по остальным полям: поля, читаемые только счётом (leaderAbsentSec, ritualDoneT),
переезжают в тип; всё, что читает остальная фича или окно, остаётся в окне и передаётся
в Step параметрами либо возвращается результатом (число обращений остальной фичи — от 2
и больше у каждого, поэтому не параметры конструктора, а параметры тика и результат).

- 21:00 — часть 1 готова: `src/DanceLab.Core/Play/LoginRitualRule.cs` (RitualRootPosition,
  LegsMissing — тела слово в слово), `tests/DanceLab.Core.Tests/LoginRitualRuleTests.cs`
  (12 фактов), `tools/player_trial/Login/LoginRitual.cs` (состояние leaderAbsentSec/ritualDoneT,
  константы GreetHoldSec/RitualRestartSec/RitualRestartHint, тик Step → результат LoginRitualStep
  с исходом Counting/Finished/RemeasureFinished/GreetReady/RestartDue), StepRitual фичи —
  обвязка (входные сессии/демо → ritualCount.Step → записи в поля окна → показ → действия).
  ShowLogin/SwitchLoginMode зовут ritualCount.Reset(). Сборка 0 ошибок 0 предупреждений;
  тесты решения одним вызовом: Core 569 (567 пройдено, 2 пропущено — ручные по записи
  владельца), View 644 (0 не пройдено), Capture 57, Voice 10 (1 пропущен — нет фикстур).
  Отступление 1 (код требует): в обвязке GreetReady вызов EnterAs(ritualMatch.Profile!) —
  проверка «профиль не null» переехала внутрь LoginRitual.Step, компилятору нужна подсказка
  `!`; поведение то же (исход GreetReady выдаётся только при узнанном профиле).
  Отступление 2 (временное, часть 2): вызов LegsMissing в DuoLineText фичи переквалифицирован
  на LoginRitualRule.LegsMissing; в части 2 DuoLineText целиком переедет в DuoLoginText.

### Перечень полей фичи, которые duo-методы читают и пишут

| Поле | Читают | Пишут | Владелец после выноса |
|---|---|---|---|
| duoHead (смотрители голов) | StepRitualDuo, StepDuoHead | ResetDuoLogin | **DuoLogin** |
| lastDuoViews, lastDuoPoses | StepRitualDuo, DuoLineText, UpdateDuoLoginPanel | StepRitualDuo | **DuoLogin** |
| duoLeaderAbsentSec | только StepRitualDuo | StepRitualDuo, ResetDuoLogin (0) | **DuoLogin** |
| duoRitualMeasures | StepRitualDuo, EnterSolo, окно (свойство DuoRitualMeasures) | StepRitualDuo, ResetDuoLogin (null) | **DuoLogin**; окно читает через свойство фичи (поверхность та же) |
| loginSlots (host.PlayerSlots) | StepRitualDuo (Update), ResetDuoLogin (new) | — | окно; объект передаётся в Step параметром |
| duoRitual (host, RitualTracker[]) | StepRitualDuo, ResetDuoLogin | Update внутри StepRitualDuo | окно; массив передаётся в Step параметром |
| duoRitualState, duoRitualMatch, duoRitualFinished (host-массивы) | StepRitualDuo, DuoLineText, DuoSlotButtonsFor, DuoPlaceKindFor, UpdateDuoLoginPanel, ResetDuoLogin | StepRitualDuo, ResetDuoLogin | окно; читаются обвязкой, пишутся из результата DuoLoginTick |
| duoSlotProfiles, duoSoloAsked (host-массивы) | StepRitualDuo, DuoLineText, DuoSlotButtonsFor, DuoPlaceKindFor, ApplyDuoAnswer, AcceptDuoSlot, EnterSolo, ResetDuoLogin | StepRitualDuo, ApplyDuoAnswer, AcceptDuoSlot, ResetDuoLogin | окно; пишутся обвязкой по результатам тика и решения |
| lastDuoFloor | никто (только запись в StepRitualDuo) | StepRitualDuo | удалён как мёртвый (прецедент T111f8j: только писавшиеся поля снимаются) |
| ritualDemo, floorYm, session, ritualDemoStand, leaderT, DuoDemoLeftId, DuoDemoRightId | StepRitualDuo (входные) | leaderT пишет ResetDuoLogin, StepRitualDuo | окно; обвязка собирает входные, leaderT — из результата |
| preGame (вид), journal, saySink, DemoDuoMatch, SwitchLoginMode, EnterDuo, EnterSolo, OpenDuoSlot*, UpdateDuoLoginPanel, profiles.Profiles | duo-методы | — | остаются во фиче (показ, журнал, действия) |

- 21:08 — часть 2 готова и обе части проверены. Сборка решения 0 ошибок 0 предупреждений;
  тесты решения одним вызовом: Core 569 (567 пройдено, 2 пропущено — ручные по записи
  владельца), Capture 57, View 652 (644 + 8 новых фактов DuoLoginTextTests), Voice 10 (1 пропущен).
  Всего добавлено 20 фактов: LoginRitualRuleTests 12, DuoLoginTextTests 8.

### Поправка первого контура (21:16)

Замечание: DuoLogin.Step запоминал последние виды и позы мест до цикла ответов мест, тогда
как прежний StepRitualDuo — после ответов и после SetRitualSceneDuo, перед пересчётом панели.
Ответ места внутри тика (вопрос «войти одному?», снятие вопроса) зовёт UpdateDuoLoginPanel →
DuoLineText, которая читает эти виды и позы: прежде — предыдущего тика, после выноса —
текущего. Наблюдаемый порядок восстановлен:

- `DuoLoginTick` несёт новое поле `Views` (виды мест тика от loginSlots.Update);
- `DuoLogin.Step` больше не пишет `lastDuoViews`/`lastDuoPoses`;
- новый метод `DuoLogin.Remember(views, poses)` — те же строки запоминания слово в слово;
- обвязка StepRitualDuo зовёт `duoLogin.Remember(tick.Views, poses)` после SetRitualSceneDuo
  и перед UpdateDuoLoginPanel — прежняя позиция строк в тике;
- `LastView`/`LastPoses` без изменений; вычисление кадров мест (SlotUserFrame) чистое,
  место в порядке не меняло.

Прогоны после поправки (21:16): сборка решения — 0 ошибок 0 предупреждений; тесты решения
одним вызовом — 0 не пройдено (Core 569: 567 + 2 пропуска, View 652, Capture 57, Voice
9 + 1 пропуск; процесс тестов завершился с кодом 0). Концы строк CRLF. Размеры после поправки:
LoginFeature.cs 720 → 721 строка кода, DuoLogin.cs 147 → 153 строки кода (214 → 225 всего).

## Итог

### Изменения по файлам (строки кода без комментариев и пустых строк)

| Файл | Код до | Код после | Всего строк после |
|---|---|---|---|
| tools/player_trial/Features/LoginFeature.cs | 944 | 721 | 917 |
| tools/player_trial/Login/LoginRitual.cs | — | 135 | 197 |
| tools/player_trial/Login/DuoLogin.cs | — | 153 | 225 |
| tools/player_trial/Login/DuoLoginText.cs | — | 123 | 169 |
| src/DanceLab.Core/Play/LoginRitualRule.cs | — | 37 | 52 |
| tests/DanceLab.Core.Tests/LoginRitualRuleTests.cs | — | 98 (12 фактов) | 136 |
| tests/DanceLab.View.Tests/DuoLoginTextTests.cs | — | 129 (8 фактов) | 167 |
| tests/DanceLab.View.Tests/LoginFeatureTests.cs | 536 строк всего | 4 факта переведены на DuoLoginText | 545 |

### Сверка перенесённых тел (бывший член фичи → где живёт)

| Бывший член фичи | Где теперь | Сверено строк тела | Отличия (только имена) |
|---|---|---|---|
| RitualRootPosition (закрытый статический) | `LoginRitualRule.RitualRootPosition` (ядро) | 18 | имя владельца; Vec3 тот же — DanceLab.Core.Scene |
| LegsMissing (закрытый статический) | `LoginRitualRule.LegsMissing` (ядро) | 6 | `private` → `public` |
| StepRitual, счётная часть | `LoginRitual.Step` | 52 | `lastRitualState` → `state`; `RitualRootPosition(pose)` → `LoginRitualRule.RitualRootPosition(pose)`; записи в поля окна → поля результата (LoginRitualStep), ранние выходы → исходы RemeasureFinished/GreetReady/RestartDue |
| GreetHoldSec, RitualRestartSec, RitualRestartHint | константы `LoginRitual` | 3 | — |
| leaderAbsentSec, ritualDoneT | поля `LoginRitual` | 2 | — |
| StepRitualDuo, счётная часть | `DuoLogin.Step` | 55 | `duoHead`, `duoLeaderAbsentSec`, `lastDuoViews`, `lastDuoPoses` → поля типа; `duoRitualFinished` → параметр `finished`; записи в массивы окна и `lastDuoFloor` → поля результата (DuoLoginTick); `DemoDuoMatch(i)` → параметр-функция `demoMatch` |
| ApplyDuoAnswer, решение | `DuoLogin.Answer` | 2 | в типе — строка `side` и `DuoLoginAnswers.Decide` слово в слово; журнал, построение состояний мест (через DuoLoginText.DuoPlaceKindFor) и исполнение действий — обвязка фичи (см. отступление 4) |
| StepDuoHead, смотритель | `DuoLogin.StepDuoHead` | 1 | возвращает (Nod, Shake); исполнение ответа — обвязка |
| AcceptDuoSlot, совпадение места | `DuoLogin.AcceptDuoSlot` | 3 | возвращает профиль места; записи duoSlotProfiles/duoSoloAsked и панель — обвязка |
| DuoSlotButtonsFor | `DuoLoginText.DuoSlotButtonsFor` | 14 | параметр `side` удалён (стал не нужен); состояние места — параметры finished/pinned/match |
| DuoPlaceKindFor | `DuoLoginText.DuoPlaceKindFor` | 16 | тот же |
| DuoLineText | `DuoLoginText.DuoLineText` | 47 | state/finished/soloAsked/pinned/match/slot/poses — параметры; `LegsMissing` → `LoginRitualRule.LegsMissing` |
| SlotUserFrame | `DuoLoginText.SlotUserFrame` | 13 | `private` → `internal static` |
| CollectBodySpots | `DuoLoginText.CollectBodySpots` (+ пересылка на фиче) | 16 | тело слово в слово; на фиче осталась пересылка — статический член фичи зовёт окно (MainWindow.Duo.cs:44, окно править нельзя) |
| lastDuoFloor | удалён | 2 | мёртвое поле: только писалось, ни разу не читалось (прецедент T111f8j — только писавшиеся поля снимаются) |

Механической сверки одной командой не было — тела переносились копией из файла перед правкой
и сверялись построчно при переносе; итог проверен сборкой 0/0 и полным прогоном тестов.

### Поля: читатели — писатели — владелец после выноса

Таблицы по частям — в «Ход работы» выше (StepRitual и duo-методы). Осталось во фиче
и почему: сбор входных (сессия, демо, зацепки — читает хост); записи в поля окна
(поверхность ILoginHost и её реализация в MainWindow.Login.cs не менялись); строки
журнала и saySink (журнал не переезжает); действия окна (EnterAs, FinishRemeasure,
CalibrateSceneFromRitual, EnterDuo, SwitchLoginMode, OpenDuoSlot*, OpenProfiles);
показ (SetRitual, SetRitualScene, SetRitualSceneDuo, SetRitualDuo); команды
UpdateDuoLoginPanel, EnterSolo, OpenDuoSlotProfiles, OpenDuoSlotNewProfile (зовут вид,
окно и фичу профилей); тонкая пересылка CollectBodySpots (зовёт окно); демо-вход
и мерки (DuoDemoProfiles, StartDuoDemo, SetPlayersCount, SetDuoDemoRightBody,
AttemptBodySpots, EnterAs, LoginMeasures, ProfileLegM) — вне перечня сущностей T111f8k.

### Отступления от проекта

1. Ожидение «LoginFeature.cs около 944 → 450–500» не достиглось: 944 → 721. Причина: обвязка
   по проекту задачи обязана держать сбор входных (чтения хоста и сессии), записи в поля окна
   (результат значением), строки журнала/saySink и исполнение действий — по замеру это
   ~450 строк кода фичи. Все четыре новых файла — в лимите 200 (135, 147, 123, 37).
2. `CollectBodySpots` оставлен на фиче пересылкой: его статически зовёт окно
   (MainWindow.Duo.cs:44), файлы окна в список правок не входят. Вычисление — DuoLoginText.
3. В обвязке GreetReady вызов `EnterAs(ritualMatch.Profile!, ...)`: проверка «профиль не null»
   переехала в LoginRitual.Step (исход GreetReady выдаётся только при узнанном профиле),
   компилятору нужна подсказка `!`; поведение то же.
4. Тело ApplyDuoAnswer разделено: решение — DuoLogin.Answer, исполнение (журнал, switch
   с действиями, записи duoSoloAsked) — обвязка; иначе обращения к виду/окну переехали бы
   в тип, что запрещено проектом.
5. ResetDuoLogin: `duoLogin.Reset()` стоит на месте бывшей записи duoRitualMeasures (до
   host.ApplyKnownBuilds()); сброс смотрителей голов и часов отсутствия теперь на несколько
   строк раньше прежнего — между этими строками эти состояния никто не читает (приватные),
   поведение то же.

### Прогоны

- Сборка решения: 0 ошибок, 0 предупреждений (финальная, 21:06).
- Тесты решения одним вызовом (финальный, 21:07): Core 569 — 567 пройдено, 2 пропущено
  (ручные по записи владельца); Capture 57 — 0 не пройдено; View 652 — 0 не пройдено
  (644 + 8 новых); Voice 10 — 9 пройдено, 1 пропущен (нет фикстур). Фильтр по новым и
  затронутым: LoginRitualRuleTests 12/12, DuoLoginTextTests + LoginFeatureTests 27/27.
- В одном промежуточном прогоне (21:05) DanceLab.Capture.Tests дал 1 отказ из 57 (имя теста
  в сводку не попало); повторные прогоны 21:06 и 21:07 — 57/57. Файлы DanceLab.Capture
  задача не меняла (правки только в PlayerTrial, DanceLab.Core, тестах View/Core).
- GhostCanvasRootTests.Anchor_FirstUserFrame_ThenRootFollowsMovement (известный
  неустойчивый): падений ни в одном прогоне, View.Tests 652/652.
- Регрессии с окном (pregame/duo/ui) не запускались — по брифу их гоняет ведущий; это не подтверждено.

### Тесты

- `tests/DanceLab.Core.Tests/LoginRitualRuleTests.cs` — 12 фактов: корень по SpineBase,
  пропуск невалидного SpineBase → Waist, третье имя «root», середина бёдер, альтернативные
  имена LeftHip/RightHip, одно бедро невалидно → null, без корня → null; «ноги не видно»:
  полная поза, лодыжек нет, лодыжка невалидна, головы нет, голова невалидна.
- `tests/DanceLab.View.Tests/DuoLoginTextTests.cs` — 8 фактов: нуль занятых мест (обе строки
  «встаньте на место»), одно занятое (счёт 2 из 3 + пустое соседнее), два занятых в стойке
  («повторяйте за призраком»), два занятых без ног («отойдите на шаг назад»), вопрос
  «войти одному?», тексты результата (закреплён, узнан, «похоже, вы», «выберите профиль»),
  род занятия места (5 состояний), кнопки места (5 состояний). Без окна и без STA.
- `tests/DanceLab.View.Tests/LoginFeatureTests.cs` — минимальная правка 4 фактов, обращавшихся
  к перенесённым закрытым членам: DuoSlotButtonsFor_ByPlaceStates, DuoPlaceKindFor_ByPlaceStates,
  DuoLineText_WaitingPlace, DuoLineText_AskedSolo переведены на DuoLoginText с состоянием из
  заглушки окна; остальные факты (ApplyDuoAnswer, AcceptDuoSlot, EnterSolo, ResetDuoLogin,
  SwitchLoginMode, ApplyLoginPeople, DuoLoginEngaged) прошли без изменений.

## Поправка ведущего (критик партии 22 и прогон 74, 21.12.2026)

- Итоговая таблица раздела «Итог» обновлена после поправки первого контура (по замечанию критика): `LoginFeature.cs` — 721 строка кода (917 строк файла), `DuoLogin.cs` — 153 (225 строк файла).
- Прогон ведущего с окном после влива (прогон 74): duo 124, ui 189, catalog 40, pregame 724 — отказов 0. Тесты: Core 569 (567 и 2 пропуска), View 675, Capture 57, Voice 10.

