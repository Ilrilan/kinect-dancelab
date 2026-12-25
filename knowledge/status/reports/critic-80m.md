# Второй контур, партия 80m

## Независимый прогон

bash /c/work/dancelab/.pm/copy_check.sh c80m t80m: build exit 0, строка "0 Warning(s)", test exit 0, четыре строки Passed!:
- DanceLab.Core.Tests: Passed 1085, Skipped 2, Total 1087
- DanceLab.Capture.Tests: Passed 93, Skipped 0, Total 93
- DanceLab.Voice.Tests: Passed 22, Skipped 1, Total 23
- DanceLab.View.Tests: Passed 2480, Skipped 0, Total 2480
Отказов 0. Все числа совпали с ожиданиями брифа.

## Задача 1, mw7, коммит 70133ef3

1: подтверждено. Новых файлов нет (cc_70133ef3.txt строка 4: added 0); звёздочка только у исходного MainWindow.cs (358 -> 269, строка 29); locfile.cjs на текущей копии даёт MainWindow.cs 194 строк кода, до нормы файл доведён на mw9.
2: подтверждено. Отчёт строка 108: MainWindow.cs 358 | 269, совпадает со строкой 29 отчёта скрипта; остальные строки таблицы отчёта 1:1 со скриптом; числа тестов в отчёте (строка 106) и у ведущего (строка 136) совпадают с моим прогоном; test facts delta 0 (строка 98), новых фактов отчёт не заявляет.
3: подтверждено. cc_70133ef3.txt строка 100: pairs 829, same 0, wsonly 0.
4: подтверждено. Списка MISSING для mw7 нет (строка 102: word-for-word check not run, new types 0). Выборочные строки замен меняют только имя или приёмник: MainWindow.Login.cs (ILoginHost.FloorYm => sceneFeature.FloorYm; Profiles.remeasureProfileId; hudShell.PlayRoot), CatalogBrowseRegression.cs (window.StageForChecks -> window.stage, window.OptsForChecks -> window.opts, window.CurrentMusicFileForChecks -> window.carrierState.CurrentMusicFile). Правки руками по месту подтверждены: в CatalogBrowseRegression.cs из проверки стрелки убрано "is not Button", чтение window.cameraRing.Arrow; в MainWindow.Capture.cs строка 126 параметр floorYm стоит и в сигнатуре CollectPeople, и в теле (=> CapturePeople.Collect(..., floorYm)), вызов на строке 96 передаёт локальную floor.
5: не применимо. Новых типов нет (строка 102: new types 0).
6: не подтвердил (частично: 3 из 5 подпунктов подтверждены).
   - TuningPathForChecks и duoSoloAsked остались после mw7: подтверждено (70133ef3 MainWindow.cs:136 и :222; читатель PreGameMenuRegression.cs:70 и :73 window.TuningPathForChecks; сняты в mw8: cc_bcc2c20f_split.txt строки 2 и 21, git grep -w TuningPathForChecks bcc2c20f даёт 0).
   - historyOwner и demoHistory на строках 451 и 456, сняты в mw8: подтверждено (70133ef3 MainWindow.cs:451 и :456; MISSING в cc_bcc2c20f_split.txt строки 32 и 33).
   - Число "93 строки SUSPECT" вместо "38": не подтвердил. Параметр floorYm в CollectPeople подтверждён (MainWindow.Capture.cs:126), но само число 93 взято из журнала утилиты исполнителя, независимо утилита замен не прогонялась.
   - Возврат чтения параметра floorYm: подтверждено (MainWindow.Capture.cs:126 на 70133ef3 содержит floorYm дважды).
   - Заявление "сборка одного проекта без -p:NuitrackNet падает": не подтвердил, такая сборка не выполнялась (прогон шёл через copy_check.sh с параметром).
7: не применимо. Новых фактов не требовалось по брифу партии; test facts delta 0 (строка 98), новых типов нет.

## Задача 2, mw8, коммит bcc2c20f

1: подтверждено. Новые файлы без звёздочки: WindowLoginState.cs 0 -> 39 (строка 10), WindowRitualState.cs 0 -> 23 (строка 11); звёздочка у MainWindow.cs 226 (строка 21) известное открытое состояние, на mw9 доведено до 194 (locfile на копии).
2: подтверждено. Таблица отчёта (строки 44-51) совпадает с таблицей скрипта: 269 -> 226, MainWindow.Startup.cs 170 -> 167, держатели 23 и 39, VoiceYes 58 -> 57, DuoLoginProfiles и DuoLoginHeadAnswers 191 -> 190, StartupDuoShots 57 -> 56; разбор ведущего (строка 87 отчёта) совпадает; числа тестов в отчёте mw8b (строки 22-25) совпадают с моим прогоном; test facts delta 0 (строка 39).
3: подтверждено. cc_bcc2c20f.txt строка 41: pairs 281, same 0, wsonly 0.
4: подтверждено. 33 строки MISSING классифицированы, класса (г) нет (детали в секции классификации).
5: подтверждено. Строки 44-45: WindowLoginState unique, WindowRitualState unique.
6: подтверждено. Подпункты разбора ведущего:
   - константы вне плана, 7 мест в двух файлах регрессий: подтверждено (mw8b: 7 замен; на bcc2c20f DuoPlayStartRegression.cs:82 и :83, DuoPlayerLossRegression.cs:100, :111, :153 читают WindowLoginState.*; на родителе 70133ef3 ссылки MainWindow.DuoDemo* в этих же файлах были);
   - рефлексия в VoiceYes.cs заменена прямым присваиванием: подтверждено (дифф: typeof(MainWindow).GetField("ritualMatch", ...).SetValue(window, ...) заменено на window.ritualState.RitualMatch = new ProfileMatch(profile, 0.99));
   - 11 обращений к константам через тип держателя: подтверждено (MainWindow.Duo.cs:167, MainWindow.Login.cs:84 и :85 на WindowLoginState.*; StartupLoginShots.cs:45 и PreGameRitualProfilesRegression.cs:48 на WindowRitualState.RitualTimeoutLimitSec; ссылок MainWindow.DuoDemo*Id и MainWindow.RitualTimeout* на bcc2c20f не осталось);
   - три using-псевдонима сняты: подтверждено (три снятые строки "using DuoDemoMatchKind = PlayerTrial.MainWindow.DuoDemoMatchKind");
   - DuoRitual с инициализатором null!: подтверждено (cc_bcc2c20f_split.txt строка 62: public RitualTracker[] DuoRitual { get; set; } = null!);
   - держатели 23 и 39 вместо ожидаемых около 50 и 45: подтверждено (строки 10 и 11 таблицы скрипта).
7: не применимо. Новых фактов не требовалось по брифу партии; test facts delta 0 (строка 39).

## Задача 3, mw9, коммит 18260679

1: подтверждено. Новый файл SceneSetupState.cs 0 -> 35 без звёздочки (строка 23); MainWindow.cs 226 -> 194 без звёздочки (строка 16); locfile на копии даёт 194.
2: подтверждено. Отчёт (строки 126 и 128) и разбор ведущего (строка 164) совпадают с таблицей скрипта: MainWindow.cs 226 -> 194 (строка 16), Solver.cs 56 -> 55 (строка 15), SceneSetupState.cs 35 (строка 23), SceneSetupTexts.cs 54 -> 58 (строка 24); test facts delta 0 (строка 30).
3: подтверждено. cc_18260679.txt строка 32: pairs 327, same 0, wsonly 0.
4: подтверждено. 31 строка MISSING классифицирована, класса (г) нет (детали в секции классификации).
5: подтверждено. Строка 35: SceneSetupState unique.
6: не подтвердил (частично: 5 из 7 подпунктов подтверждены).
   - Помощники SetField и FieldOf без читателей в двух файлах: подтверждено (git grep SetField|FieldOf 18260679 -- tests: FlowSceneSetupClockTests.cs 2 вхождения, FlowSceneSetupSolverTests.cs 2); в третьем файле мёртвый параметр stageField и помощник TypeOfStage: подтверждено (FlowSceneSetupStepsTests.cs:50 TypeOfStage, строки 41-45 содержат stageField).
   - "Первая полная проверка упала пятью тестами": не подтвердил (журналы той проверки вне копии; финальный прогон зелёный).
   - 194 вместо ожидаемых около 185: подтверждено (строка 16 таблицы скрипта).
   - CS0219 и снятая строка "const BindingFlags Private" в SceneSetupNod.cs: подтверждено (на bcc2c20f строка 33 файла содержит const BindingFlags; на 18260679 совпадений по BindingFlags нет).
   - Явный каст (SceneSetupStage) к Enum.Parse в четырёх тестах: подтверждено (ровно 4 файла тестов содержат "(SceneSetupStage)Enum.Parse": FlowSceneSetupClockTests, FlowSceneSetupSolverTests, FlowSceneSetupStepsTests, MainWindowFlowWiringTests.SceneSetupNod; дифф: window.sceneSetupState.Stage = (SceneSetupStage)Enum.Parse(typeof(SceneSetupStage), step)).
   - Рабочие поля решателя остались: подтверждено (MainWindow.Solver.cs:66 sceneSetupAims, :68 sceneSetupPassAims, :70 sceneSetupActing).
   - Правка утилиты plan_subs: не подтвердил (утилита вне копии, не проверялась).
   - 54 строки отражения в четырёх файлах тестов, переписанные на прямое обращение: подтверждено (4 тестовых файла в таблице скрипта, строки 7-10; дифф тестов 109 строк плюс/минус, что соответствует 54 парам; в новых строках присваивание и чтение члена держателя без приведений, кроме заявленного каста к Enum.Parse).
7: не применимо. Новых фактов не требовалось по брифу партии; test facts delta 0 (строка 30).

## Классификация MISSING

mw8, 33 строки (cc_bcc2c20f_split.txt, строки 2-34):
- (а) 28 строк: строки 3-20 и 22-31, объявления, переехавшие в WindowRitualState (добавленные строки 72-86) и WindowLoginState (добавленные строки 56-71) как публичные члены и константы; перечисление DuoDemoMatchKind переехало на уровень namespace (добавленная строка 55).
- (б) 1 строка: строка 34, присваивание duoRitual = WindowSettingsLoader.MakeDuoRitual(this) стало windowLoginState.DuoRitual = ... (добавленная строка 54).
- (в) 4 строки: строка 2 TuningPathForChecks (git grep -w на bcc2c20f по tools tests даёт 0); строка 21 duoSoloAsked (остались только однофамильцы члена LoginDuoAnswers.cs и тесты этого фича-объекта); строки 32 и 33 historyOwner и demoHistory (остались только член HistoryFeature.cs и тесты этого фича-объекта).
- (г) 0 строк.

mw9, 31 строка (cc_18260679_split.txt, строки 2-32):
- (а) 26 строк: строки 3-24, объявления, переехавшие в SceneSetupState (добавленные строки 43-66); строки 25-28, три константы подсказок переехали в SceneSetup/SceneSetupTexts.cs как public const (строки 36, 38, 41 файла на 18260679).
- (б) 1 строка: строка 2, sceneCheckAccept осталась в окне, аргумент константы стал SceneSetupState.SceneSetupHoldDriftDeg (добавленная строка 40).
- (в) 4 строки: строки 29-32, снятые пересылочные константы SceneSetupPlaceTitleLeft/Right/Center и SceneSetupZoneReturnLeft (остались только однофамильцы члена SceneSetupTexts.cs, мок хоста в тесте и читатели SceneSetupTexts.X).
- (г) 0 строк.

mw7: списка MISSING нет, word-for-word check не запускался (new types 0, строка 102 отчёта скрипта); вместо него проверены выборочные строки замен и две правки руками (пункт 4 задачи 1).

## Сторонние находки

- На bcc2c20f осталась статическая пересылка MainWindow.Duo.cs:49 "internal static ProfileStoreState DuoDemoProfiles() => LoginFeature.DuoDemoProfiles()": метод, не константа, в планы mw7-mw9 не входила.
- Других сторонних находок нет.

## Итог

Полный прогон: copy_check.sh c80m t80m (сборка и четыре тестовых проекта) и commit_check.cjs по 70133ef3, bcc2c20f, 18260679: всё зелёное, числа совпали.
Подтверждено: 15 из 21 пунктов. Не применимо: 4 (mw7 п.5, mw7 п.7, mw8 п.7, mw9 п.7: новых фактов не требовалось, новых типов нет). Не подтвердил: 2 (mw7 п.6 частично, mw9 п.6 частично). Неверно: нет. Пропущено по бюджету: нет.


## Второй контур, партия 80m (22:23 мск)

Критик: 21 пункт, подтверждено 15, не применимо 4, не подтвердил 2 (оба частично), неверно 0. Независимый прогон в копии партии: сборка без предупреждений, Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск), View 2480, отказов 0.

Разбор неподтверждённого (ведущий):

- mw7, пункт 6. Число 93 строки SUSPECT в пробном прогоне плана повторено ведущим: утилита замен по плану mw7 на родительском коммите 39d90f50 даёт 87 файлов, 770 замен, 93 строки SUSPECT и 2 строки WARN, что совпадает с журналом исполнителя и с рабочим прогоном (87 файлов, 770 замен). Заявление «сборка одного проекта без параметра NuitrackNet падает» взято из отчёта исполнителя и ведущим не проверялось; на результат задачи оно не влияет.
- mw9, пункт 6. Заявление «первая полная проверка упала пятью тестами» взято из отчёта исполнителя: журнал первого прогона перезаписан вторым прогоном с той же меткой, восстановить его нельзя; правки, которыми исполнитель закрыл падение, сверены ведущим построчно в первом контуре. Правка утилиты ведущего plan_subs (шаблон для секции с двумя приёмниками) сделана вне репозитория и подтверждается повторной сверкой пар строк: 167 пар вместо 148.

Сторонние находки критика разобраны ведущим:

- В MainWindow.Duo.cs осталась статическая пересылка DuoDemoProfiles к LoginFeature: метод, а не член, в планы шагов 3-5 не входил. Вместе с ней ведущий нашёл ещё семь таких же однострочных статических пересылок к фичам (MainWindow.Card.cs, Duo.cs, Advisor.cs, Settings.cs, Views.cs, SceneCheck.cs). Вынесены в отдельную задачу зачистки после cl5.

Дефектов кода партия не нашла. Заголовок раздела классификации в отчёте критика разорван переносом строки, исправлен ведущим.
