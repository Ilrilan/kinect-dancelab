# T111f8mw8: главное окно, держатели состояния, шаг 4 (ритуал до трека и вход)

Дата: 25.12.2026

## Ход работы

- Отчёт создан первым действием.
- MainWindow.cs до задачи: 269 строк кода (замер locfile.cjs).
- Свойство для сборки из copy_check.sh: `-p:NuitrackNet=C:/work/dancelab/data/third_party/nuitrack-sdk/Nuitrack/lib/csharp/nuitrack.net.dll`.
- Пробный прогон плана mw8.json: DRY files 26, replacements 194, строк SUSPECT 31 (MainWindow.cs 28, MainWindow.Startup.cs 3), строк WARN 0, MISSING/ERROR нет. Совпало с ожидаемыми числами брифа.
- Рабочий прогон: APPLIED files 26, replacements 194.
- Держатели созданы: Features/WindowRitualState.cs (15 членов), Features/WindowLoginState.cs (16 членов + enum DuoDemoMatchKind). Отличие от брифа: у DuoRitual поставил инициализатор `= null!`, потому что в Directory.Build.props Nullable enable + TreatWarningsAsErrors true, без него CS8618 ломает сборку; в конструкторе окна свойство присваивается (MakeDuoRitual).
- MainWindow.cs: сняты 11 объявлений ритуала, 17 входа (включая блок перечисления DuoDemoMatchKind), 4 мёртвых члена (historyOwner, demoHistory, duoSoloAsked, TuningPathForChecks) с док-комментариями; поля держателей добавлены рядом с settingsState.
- MainWindow.Startup.cs: сняты lastRitualState, ritualDemo, ritualDemoStand. Тест VoiceYes.cs: рефлексия заменена на `window.ritualState.RitualMatch = ...`. Сняты using-псевдонимы в DuoLoginProfilesRegression.cs, DuoLoginHeadAnswersRegression.cs, StartupDuoShots.cs.
- Сборка 1: 13 ошибок. Правки по месту в файлах из перечня (константы держателей статические):
  - StartupLoginShots.cs:45 `MainWindow.RitualTimeoutLimitSec` -> `WindowRitualState.RitualTimeoutLimitSec`
  - MainWindow.Duo.cs:99 `windowLoginState.DuoLostHintSec` -> `WindowLoginState.DuoLostHintSec`
  - MainWindow.Duo.cs:167 `windowLoginState.DuoDemoLagSec` -> `WindowLoginState.DuoDemoLagSec`
  - PreGameRitualProfilesRegression.cs:48 `MainWindow.RitualTimeoutLimitSec` -> `WindowRitualState.RitualTimeoutLimitSec`
  - MainWindow.Login.cs:84-85 `windowLoginState.DuoDemoLeftId/RightId` -> `WindowLoginState.DuoDemoLeftId/RightId`
- Сборка 2: остались только 7 ошибок CS0117 в двух файлах ВНЕ перечня разрешённых: DuoPlayStartRegression.cs:82,83 (MainWindow.DuoDemoLeftId/DuoDemoRightId) и DuoPlayerLossRegression.cs:100,111,153 (MainWindow.DuoDemoReturnId/DuoDemoRightId). По брифу (пункт «Разрешённые файлы») файлы вне перечня не правлю: для зелёной сборки нужны правки вне перечня, останавливаюсь, это результат «не подтвердил». Полная проверка copy_check.sh не запускалась: сборка проекта красная только по этим двум файлам.

## Сделано

Перенос по брифу выполнен целиком, кроме сборки (см. следующую секцию).

Таблица «окно: держатель и член»:
- ritualState (Features/WindowRitualState.cs, internal sealed class, namespace PlayerTrial): RitualLeader (свойство с установщиком, начальное new RitualLeader(TuningSettings.DefaultHoldSec)), Ritual (= null!), RitualT, LeaderT, RitualMatch (= new ProfileMatch(null, 0.0)), RitualMeasures (null), RitualFinished, RitualLastTickUtc (= DateTime.MinValue), const RitualTimeoutLimitSec (= RitualTracker.TimeoutSec + RitualTracker.GraceSec + 2.0), RitualFacingRad (= double.NaN), RitualRootPos (null), LastRitualState (изначальное слово в слово из MainWindow.Startup.cs), RitualDemo, RitualDemoStand. Итого 15 имён.
- windowLoginState (Features/WindowLoginState.cs): const DuoDemoLeftId (9001), DuoDemoRightId (9002), DuoDemoReturnId (9003), DuoConfirmDeclined, LoginSlots (= new PlayerSlots()), DuoRitual (свойство с установщиком, присваивается в конструкторе окна), DuoRitualState (только чтение, инициализатор слово в слово), DuoRitualMatch (только чтение, слово в слово), DuoRitualFinished (= { false, false }, только чтение), DuoDemoMatchKind (= DuoDemoMatchKind.Normal), const DuoDemoLagSec (2.0), DuoLostHintSec (1.0), DuoDemoRightBodyId (= DuoDemoRightId), GestureMenuSlots (только чтение, = new PlayerSlots()), SaySink (null), LoginDemoPeople (публичное свойство, = -1). Итого 16 имён.
- Перечисление DuoDemoMatchKind переехало в WindowLoginState.cs как internal enum на уровне namespace: значения Normal, RightNoMatch, RightSuggest и док-комментарий слово в слово.
- cardSeq осталась в окне. Гейты XForChecks не трогались (в этой задаче снимался только мёртвый TuningPathForChecks). Элементы экрана, службы и объекты-фичи в окне остались.

Числа утилиты: 26 файлов, 194 замены, 31 SUSPECT (MainWindow.cs 28, MainWindow.Startup.cs 3), WARN 0, MISSING/ERROR нет; рабочий прогон APPLIED files 26, replacements 194. Совпало с ожидаемыми числами брифа.

Правки руками:
- MainWindow.cs: два поля держателей рядом с settingsState (строки 123-125 после вставки, с пометкой // internal: читатели держателя (T111f8mw8)); сняты 11 объявлений ритуала, 17 входа (включая блок перечисления), 4 мёртвых члена (historyOwner, demoHistory, duoSoloAsked, TuningPathForChecks) с их док-комментариями; шапки блоков оставлены.
- MainWindow.Startup.cs: сняты lastRitualState, ritualDemo, ritualDemoStand.
- tests/DanceLab.View.Tests/MainWindowFlowWiringTests.VoiceYes.cs, бывшие строки 61-62: рефлексия заменена на window.ritualState.RitualMatch = new ProfileMatch(profile, 0.99); комментарий оставлен.
- Сняты using-псевдонимы DuoDemoMatchKind: Regression/DuoLoginProfilesRegression.cs (строка 17), Regression/DuoLoginHeadAnswersRegression.cs (строка 23), Startup/StartupDuoShots.cs (строка 5).
- Правки по месту ошибок сборки (5 мест, перечислены в «Ход работы», сборка 1): StartupLoginShots.cs 45, MainWindow.Duo.cs 99 и 167, PreGameRitualProfilesRegression.cs 48, MainWindow.Login.cs 84-85; в каждом случае доступ к константе переведён на тип держателя (WindowRitualState / WindowLoginState), строки и аргументы не менялись.

Размеры (locfile.cjs, строки кода):
| файл | до | после |
| MainWindow.cs | 269 | 226 (бриф ждал около 224) |
| MainWindow.Startup.cs | 170 | 167 |
| Features/WindowRitualState.cs | новый | 23 (бриф ждал около 50; счётчик не берёт док-комментарии) |
| Features/WindowLoginState.cs | новый | 39 (бриф ждал около 45) |
| MainWindowFlowWiringTests.VoiceYes.cs | 58 | 57 |
| Regression/DuoLoginProfilesRegression.cs | 191 | 190 |
| Regression/DuoLoginHeadAnswersRegression.cs | 191 | 190 |
| Startup/StartupDuoShots.cs | 57 | 56 |
Остальные 20 изменённых файлов: число строк не менялось (замены имён в тех же строках и правки констант 1:1); значения после: DuoEntryOpsTests.cs 167, DuoEntryOps.cs 144, InputWindowHost.cs 107, MainWindow.Capture.cs 189, MainWindow.Duo.cs 126, MainWindow.Flow.Login.cs 134, MainWindow.Journal.cs 165, MainWindow.Login.cs 105, MainWindow.SceneCheck.cs 36, MainWindow.Settings.cs 49, CaptureRegression.cs 162, CaptureRunRegression.cs 138, DuoLoginConfirmRegression.cs 123, PreGameLoginRegression.cs 188, PreGameMenuRegression.cs 176, PreGameProfileEditorRegression.cs 125, PreGameRegression.cs 192, PreGameRitualProfilesRegression.cs 156, StartupLoginShots.cs 85, WindowSettingsLoader.cs 61, WindowStartup.cs 143.

Самопроверка отступов (pairs_norm.cjs): во всех 27 изменённых файлах wsonly 0. Ключевые строки: MainWindow.cs: pairs 117, same 0, wsonly 0, differs 1, unpaired 116; MainWindow.Login.cs: pairs 24, same 0, wsonly 0; PreGameRitualProfilesRegression.cs: pairs 25, same 0, wsonly 0; PreGameLoginRegression.cs: pairs 23, same 0, wsonly 0; остальные тоже wsonly 0 (полные строки в журнале вызова).

Числа тестов: до и после не снимались, полная проверка не запускалась (причина в следующей секции). Регрессии с окном в копии не гонялись по брифу.

## Неверно или неточно

- Не подтвердил: зелёная сборка невозможна без правок в двух файлах вне перечня разрешённых: tools/player_trial/Regression/DuoPlayStartRegression.cs (строки 82 и 83: MainWindow.DuoDemoLeftId / MainWindow.DuoDemoRightId, 4 ошибки CS0117) и tools/player_trial/Regression/DuoPlayerLossRegression.cs (строки 100, 111, 153: MainWindow.DuoDemoReturnId / MainWindow.DuoDemoRightId, 3 ошибки CS0117). План замен эти файлы не содержит (приёмник MainWindow. утилита не заменяет). По пункту «Разрешённые файлы» частного брифа такие файлы не правил. Ожидаемая правка: MainWindow.DuoDemoLeftId -> WindowLoginState.DuoDemoLeftId (аналогично RightId, ReturnId) либо windowLoginState-приёмники там, где есть экземпляр.
- DuoRitual получил инициализатор = null! вопреки «без начального значения»: Nullable enable и TreatWarningsAsErrors в Directory.Build.props дают CS8618; значение присваивает конструктор окна, поведения не меняет.
- Из-за красной сборки полная проверка (сборка решения и 4 тестовых проекта, строки Passed!) не выполнялась; все файлы из перечня и оба держателя компилируются (вторая сборка показывает только 7 ошибок из двух файлов вне перечня).

## Пропущено

- Полная проверка copy_check.sh, строки Passed!, фактические числа тестов до и после, замер размеров на полное решение.
- Остальное: нет.


## Первый контур ведущего (21:46 мск)

Проверено по копии mw8-ritual-login против базы 70133ef3. Задачу делали два исполнителя: первый остановился на ошибках сборки вне перечня плана, второй довёл (T111f8mw8b).

- Порог по журналам копии: сборка без ошибок и предупреждений, четыре строки прохождений, отказов 0, вида 2480.
- Дифф кода: 29 файлов, 160 добавленных и 279 снятых строк; пары строк 281, изменившихся только пробелами 0.
- Перевод читателей объяснён механической заменой имён по двум планам: 153 пары строк, из них 2 строки с подписями внутри строковых литералов.
- Остальные строки прочитаны: снятые объявления (11 ритуала, 17 входа с блоком перечисления, 4 мёртвых члена после шага 3, 3 в MainWindow.Startup.cs) с док-комментариями; два поля держателей; правки руками: две строки рефлексии в тесте VoiceYes.cs заменены прямым присваиванием, 11 обращений к константам через экземпляр или со ссылкой на класс окна переписаны на обращение через тип держателя, три using-псевдонима сняты.
- Оба держателя прочитаны целиком: 15 и 16 членов с прежними типами, начальными значениями и док-комментариями; перечисление DuoDemoMatchKind перенесено слово в слово; хвостовых пометок доступа в держателях нет.
- Сверка списком имён: в MainWindow.cs и MainWindow.Startup.cs не осталось ни одного объявленного имени плана.

Принятые отклонения

- План ведущего не покрыл константы, записанные со ссылкой на класс окна (MainWindow.DuoDemoLeftId и соседние, 7 мест в двух файлах регрессий): ошибка плана ведущего. Первый исполнитель остановился по правилу брифа, второй довёл по отдельному плану. Перед шагом 5 константы и статические члены внесены в план в обеих формах записи.
- Член DuoRitual получил инициализатор null!: при включённом Nullable и предупреждениях как ошибках свойство без инициализатора не собиралось. Значение присваивает конструктор окна, поведение прежнее.
- Ожидание брифа «держатели около 50 и 45 строк кода» было завышено: счётчик кода даёт 23 и 39, док-комментарии он не считает. Код верен.

Размеры: MainWindow.cs 269 -> 226, WindowRitualState.cs 23, WindowLoginState.cs 39, MainWindow.Startup.cs 170 -> 167 строк кода.

Расход: первый исполнитель 59 вызовов и около 1,39 миллиона токенов (полную проверку не завершил), второй 14 вызовов и около 0,21 миллиона.
