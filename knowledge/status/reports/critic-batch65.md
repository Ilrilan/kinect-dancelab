# Критик, партия 65: второй контур двенадцати задач дробления файлов ядра

Смысл проверки: правило размеров владельца (T111f8): двенадцать длинных файлов ядра разбиты на сущности переносом слово в слово и слиты в основную ветку (перечень с коммитами в строке T111f8sa–T111f8sd спеки trial-architecture.md): RaySmoother (sa8), TrialHistory (sa6), ProfileStore (sb1), AdvisorPrompts (sa5), PoseReconstructor (sa7), Recommendations (sb3), CanonicalTrack (sb4), GestureTracker (sa1), TrackStats (sb6), BodyMeasures (sb8), Canonicalizer (sb5), RitualTracker (sb2). Каждую задачу проверял свой критик по восьми пунктам: размеры, поверхность исходного типа, перенос по отчёту ведущего о несовпавших строках, логика по парам методов, новые тесты, мёртвый код, прогон основной ветки, особый пункт задачи.

Как проверяли: только чтение кода и отчётов, поиск по ASCII-шаблонам, счётчик строк кода ведущего; сборку и тесты критики не запускали. Независимый прогон ведущего в основной ветке после слияния (d79bddc): сборка 0 ошибок и 0 предупреждений, Core 904, View 901, Capture 57, Voice 10, отказов 0. Расход критиков: 2,99 млн токенов, 234 вызова (от 0,14 до 0,40 млн на задачу); исполнители тех же двенадцати задач: 16,94 млн токенов.

Разбор различий ведущего (24.12.2026): замечаний к коду нет, все 96 пунктов подтверждены. Неточности только в брифе ведущего: пункт 1 был написан как «исходный и новые файлы не больше 200 строк», а исходный файл до задачи по определению длиннее; два критика (sb5, sb6) честно отметили это. Попутно найдены старые вещи, не связанные с дроблением: локальная переменная limbJoints в PoseReconstructor не читается (была мёртвой и в старом файле); в GestureTracker появился явный публичный конструктор вместо неявного (поверхность та же); константа LambdaCeiling в ScreenNewtonSolver не используется (была не нужна и в старом файле, партия 64). Задача-поправка по итогам: T111f8se возвращает внутреннюю видимость новым типам sa2, sa4, sa5, sa6, sb1 и sa1 и сводит два файла атрибута доступа тестов в один. Уроки по инструментам: отчёт ведущего о несовпавших строках с этой партии печатается целиком; лог прогона тестов в основной ветке оказался в кодировке UTF-16, и критики тратили вызовы на перекодировку (в следующих брифах ведущий приводит строку Core сам).

## Отчёт критика, партия 65, часть sa1

Проверка завершена. Отчёт по брифу crit-sa1 (T111f8sa1, коммит 7482c48, ветка main).

Подтверждено

1: подтверждено. locfile.cjs, строки кода: GestureTracker 187, PointingState 60, PointingHandTracker 75, CalmRayTracker 181, SideArmTracker 121, HeadAngleGestures 189, HeadPointGestures 119, GestureCooldown 25; тесты: GestureCooldownTests 38, PointingStateTests 79, PointingHandTrackerTests 89, SideArmTrackerTests 88, HeadPointGesturesTests 72, HeadAngleGesturesTests 82, CalmRayTrackerTests 111. Все не больше 200. Для справки: файл до дробления 684 строки кода (1096 строк с комментариями и пустыми).

2: подтверждено. Все 41 публичных константы GestureTracker перенесены с теми же именами и значениями (старый файл строки 196-372 и новый C:/work/dancelab/src/DanceLab.Core/Gestures/GestureTracker.cs:40-216 идентичны), публичные Reset() (старый 436, новый 248) и Update(double, ReconstructedPose?) (старый 539, новый 261) без изменений сигнатур. Типы старого файла PointingHand, PointingState, GestureFrame переехали без изменений деклараций: PointingState.cs (enum и класс, текст совпадает со старым 8-159) и GestureTracker.cs:8-25 (GestureFrame). Единственное добавление: явный публичный конструктор GestureTracker() (GestureTracker.cs:227), раньше был неявный по умолчанию, поверхность не сузилась и не расширилась по смыслу.

3: подтверждено. Все 72 строки из раздела «removed lines with no matching added line» отчёта C:/work/dancelab/.pm/out/c3/_mc_s1-tracker.txt нашли пару в новых файлах; совпадают с точностью до переименований 72 из 72, строк с другой логикой 0. Переименования однотипные: константа стала полем-параметром конструктора (HoldOnSec → _holdOnSec, PointingHandTracker.cs:71 и 78; NodPitchDeg → _nodPitchDeg, HeadAngleGestures.cs:180 и 200; SideArmRestDeg → _sideArmRestDeg, SideArmTracker.cs:105; PullSpeedDegPerSec → _pullSpeedDegPerSec, CalmRayTracker.cs:158; BaselineSec → _baselineSec, HeadAngleGestures.cs:144 и HeadPointGestures.cs:91); состояние члена стало свойством подобъекта (_lastYaw/_lastPitch/_lastOrigin/_lastTip/_lastStill → _calm.YawRad/PitchRad/Origin/Tip/Still, GestureTracker.cs:317-324; _sideArmConfirmCount → _sideArm.ConfirmCount, GestureTracker.cs:329 и 376); присваивание `_lastGestureSec = tSec` стало вызовом _cooldown.Fire (HeadAngleGestures.cs:194 и 226, HeadPointGestures.cs:105 и 124, само присваивание в GestureCooldown.cs:33); ResetAngleState/ResetPointState стали _headAngles.Reset/_headPoints.Reset (GestureTracker.cs:256 и 341); выражение cooled из старого 767 переехало в GestureCooldown.IsCool без изменений (GestureCooldown.cs:27, вызовы HeadAngleGestures.cs:157, HeadPointGestures.cs:64); инициализаторы полей с константами стали телом конструктора CalmRayTracker (CalmRayTracker.cs:54-58); снят знак `!` на аргументах, ставших non-nullable параметрами (старый 581-582 → PointingHandTracker.cs:63-64; старый 715-720 → SideArmTracker.cs:84-89; старый 698 → CalmRayTracker.cs:194); снят static у Directed/ArmAngleDeg/SideArmOut (PointingHandTracker.cs:90, SideArmTracker.cs:120 и 134).

4: подтверждено, во всех семи парах та же логика, порядок вычислений и условия совпадают.
- PointingHandTracker.Update и Reset: старый 581-603 и 440-443 соответствуют PointingHandTracker.cs:58-87 и 46-52 (dirL/dirR, окна _sinceL/_sinceR, выбор руки по HoldOnSec, память HoldOffSec, handPrev, armDirected в том же порядке).
- CalmRayTracker: блок потери руки старый 604-619 равен DropHand (CalmRayTracker.cs:106-121), вызов GestureTracker.cs:287 стоит на той же позиции последовательности, что старый блок; блок успокоения старый 637-699 равен CalmRayTracker.cs:129-196, включая порядок fresh, sample, calm, frozen, issued, still и обе ветки fresh/else.
- SideArmTracker: старый 706-745 равен SideArmTracker.cs:70-117 (окно, взвод, счётчик); сброс окна при отсутствии человека старый 570 равен NoteAbsent (SideArmTracker.cs:58-61), вызывается из AbsentFrame (GestureTracker.cs:373) на прежнем месте.
- HeadAngleGestures: старый 770-889 равен HeadAngleGestures.cs:109-161, DetectNod 174-206, DetectShake 213-248, PeakToPeak 254-272; сброс пути по точке старый 774 стал _headPoints.Reset (GestureTracker.cs:341) перед обновлением углов, как в старом порядке.
- HeadPointGestures: старый 890-973 равен HeadPointGestures.cs:60-146 (заморозка базы, кивок, покачивание, взводы в том же порядке); NoteAnglesAbsent перенесён в GestureTracker.cs:349 на прежнее место.
- GestureCooldown: выражение cooled старого 767 без изменений в GestureCooldown.cs:27, присваивания старых 845/869/934/953 стали Fire (GestureCooldown.cs:31-34), сброс старого 465 стал Reset (37-40); таймер по-прежнему один общий на оба пути (один экземпляр GestureTracker.cs:229, передан в оба конструктора 239 и 241).
- GestureTracker Reset и AbsentFrame: старый Reset 438-469 полностью покрыт новым 248-258 (плюс _lastSec и _absentSince на месте, 250-251); старый блок «человека нет» 554-574 равен AbsentFrame 357-377 с тем же порядком: NoteAnglesAbsent, _absentSince, Reset по GraceSec, сброс окна второй руки, кадр с ConfirmCount.

5: подтверждено. Семь файлов существуют; сумма [Fact] и [Theory] равна 32 (grep: CalmRayTracker 5, SideArmTracker 4, HeadPointGestures 4, PointingHandTracker 5, HeadAngleGestures 6, GestureCooldown 4, PointingState 4; все атрибуты [Fact], [Theory] ноль); GameWindow, new Game, Microsoft.Xna.Framework, Thread, Task.Run, SynchronizationContext: ноль вхождений во всех семи файлах; размеры 38/79/89/88/72/82/111, все не больше 200. Тесты обращаются к публичной поверхности: конструкторы с порогами из GestureTracker.*, Update, IsCool/Fire/Reset, NoteAnglesAbsent, DropHand, свойства ConfirmCount, Origin, Tip, Still, StillOrigin, Hand (например CalmRayTrackerTests.cs:20-25, SideArmTrackerTests.cs:18-20, GestureCooldownTests.cs:22-33); копий внутреннего кода типов нет.

6: подтверждено. Grep нового GestureTracker.cs по именам перенесённых членов (Epsilon, CenterHeightM, DirectionVector, PeakToPeak, ResetAngleState, ResetPointState, _lastGestureSec, _smoother, _freeze, _stillDetector, _cursorCalm, _issuedAz, _calmHand, _baseX, _nodArmed, _sinceL, RaySmoother, CursorFreeze, StillPointDetector, CursorCalm, List) дал ноль строк; неиспользуемых полей нет (все восемь полей 218-225 читаются в 229-376); все три using нужны (System: Math в 281, Reconstruction: 263-313, Scene: Vec3 в 292-301); всех методов достигает вызов (Update 278 и внешний вход, Reset 254 и 367, AbsentFrame 278).

7: подтверждено. C:/work/dancelab/.pm/out/c3/_main_test.out содержит строку Core: «Passed!  - Failed:     0, Passed:   904, Skipped:     0, Total:   904, Duration: 3 s - DanceLab.Core.Tests.dll (net48)». Остальные: View 901, Failed 0; Capture 57, Failed 0; Voice 10, Failed 0; в конце «test exit 0». Совпадает с ожиданием: 904 = 663 прежних + 241 новый факт.

8: подтверждено. Конструктор GestureTracker (GestureTracker.cs:229-244) передаёт ровно те константы, которые читал старый код: PointingHandTracker(PointElevMinRad, PointElevMaxRad, ReachMinM, ForwardMinM, HoldOnSec, HoldOffSec) против старого Directed 986-987 и выдержек 589/596; CalmRayTracker получает 13 параметров в порядке, совпадающем с порядком параметров конструктора (CalmRayTracker.cs:46-51), и присваивает их в тех же комбинациях, что старые инициализаторы 386-396 (RaySmoother, CursorFreeze, StillPointDetector, CursorCalm) плюс PullSpeedDegPerSec из старого 662; HeadAngleGestures(HeadQuietRangeDeg, HeadQuietWindowSec, NodPitchDeg, NodYawGateSec, NodYawMovingDeg, NodYawOffsetDeg, ShakeYawDeg, ShakeWindowSec, BaselineSec, AngleGraceSec, cooldown) против старых 497, 799-815, 831-883; HeadPointGestures(NodMinM, ShakeMinM, ShakeWindowSec, BaselineSec, BaselineFreezeM, cooldown) против старых 918-967; SideArmTracker(шесть параметров) против старых 724, 736, 1009-1032; GestureCooldown(CooldownSec) против старого 767. Порядок операций AbsentFrame соответствует старому блоку 556-573: сначала NoteAnglesAbsent, затем _absentSince, затем Reset по GraceSec, затем сброс окна второй руки, затем кадр (GestureTracker.cs:359-376).

Неверно или неточно

Нет. Расхождений по всем восьми пунктам не найдено.

Пропущено

Нет. Сборку и тесты не запускал по запрету брифа, прогоны проверены только по файлу ведущего (это и требует пункт 7).

## Отчёт критика, партия 65, часть sa5

Проверка завершена. Отчёт по брифу crit-sa5 (партия 65, часть sa5, коммит 5efb546).

Подтверждено:
- П.1: `node .pm/locfile.cjs` по всем файлам, все не больше 200 строк кода. Старый файл на 601576a: 420. Сейчас: AdvisorPrompts 36, AnswerCheck 13, AnswerTextRules 164, AnswerValidator 57, DanceCatalog 18, DanceNames 26, FallbackTextBuilder 55, UserPromptBuilder 138. Тесты: AnswerCheckTests 27, AnswerTextRulesTests 69, AnswerValidatorTests 80, DanceCatalogTests 37, DanceNamesTests 57, FallbackTextBuilderTests 51, UserPromptBuilderTests 91.
- П.2: публичная поверхность прежняя. Старый файл (601576a): SystemPrompt (строка 32), RecommendationName x2 (62, 73), BuildUserPrompt (99), ValidateAnswer (230), FallbackText (288) плюс класс AnswerCheck (9-22). Сейчас те же 6 членов с теми же сигнатурами и доступностью (src/DanceLab.Core/Profiles/AdvisorPrompts.cs:16, 30, 41, 54, 65, 76), каждый делегирует; AnswerCheck сохранён как public sealed с Ok, Reason и конструктором `reason ?? ""` (AnswerCheck.cs:5-18). Замечание без влияния на поверхность: внутренний UserPromptBuilder.Build принял параметры nullable (UserPromptBuilder.cs:30-31), обёртка сохранила прежнюю сигнатуру.
- П.3: все 20 несовпавших удалённых строк из отчёта ведущего (_mc_s5-advisorprompts.txt, строки 25-44) нашли пару. 19 совпадают с точностью до переименований: 14 строк с префиксом AnswerTextRules. (AnswerTextRules.cs:23, 45, 77, 96, 143, 168, 187 и вызовы AnswerValidator.cs:34, 39, 52, 57, 62, 63), 4 строки FindDance/RecommendationName как DanceCatalog.Find и DanceNames.RecommendationName (UserPromptBuilder.cs:153-154, 117; FallbackTextBuilder.cs:53-54), плюс смена private на public у перенесённых методов (DanceCatalog.cs:10, AnswerTextRules.cs:23 и далее). 1 строка `var today = DateTime.Now.Date;` заменена параметром today (объявленное изменение, см. п.8). Строк с отличающейся логикой: 0.
- П.4: все пять пар «та же логика». SystemPrompt: текст константы слово в слово (старый 32-36, новый AdvisorPrompts.cs:16-20). BuildUserPrompt: порядок частей и знаки сохранены (старый 99-223 против Build 30-62 + AppendStyles 65-94 + AppendToday 101-135 + AppendPicks 138-171: строка сводки, « Стили:» с «; » и точкой, « Сегодня танцевали:» с «, », '\n' + VariantsLine + '\n', нумерация «N. имя, причина », скобки с оценкой или «ещё не танцевали», AdviceLine в конце). FallbackTextBuilder: старый 288-337 против Build 23-72, кавычки \u201E/\u201C и лимит 2 на месте. AnswerValidator: старый 230-281 против 26-77, порядок восьми проверок и тексты причин без изменений. DanceNames (старый 62-90 против 19-47) и DanceCatalog (старый 346-357 против 10-21) идентичны.
- П.5: 7 тест-файлов существуют; grep `\[Fact\]|\[Theory\]`: 3+8+8+3+5+4+4 = ровно 35, Theory 0. Grep Window/Thread/Dispatcher/Application/MessageBox: 0 вхождений во всех семи. Размеры до 200 (см. п.1). Тесты зовут поверхность новых типов: AnswerTextRules.*, AnswerValidator.ValidateAnswer, new AnswerCheck (по диффу ведущего), DanceCatalog.Find (DanceCatalogTests.cs:22, 28, 40), DanceNames.RecommendationName (DanceNamesTests.cs:14-61), FallbackTextBuilder.Build (FallbackTextBuilderTests.cs:23-59), UserPromptBuilder.Build (UserPromptBuilderTests.cs:55-105); копий кода в тестах нет.
- П.6: в текущем AdvisorPrompts.cs мёртвого кода нет: файл 81 строка, оба using заняты (System для DateTime.Now.Date на строке 57, System.Collections.Generic для IReadOnlyList в сигнатурах), приватных членов не осталось, все старшие хелперы и константы переехали в новые файлы.
- П.7: файл прогона в UTF-16, декодирован node: `Passed! - Failed: 0, Passed: 904, Skipped: 0, Total: 904 - DanceLab.Core.Tests.dll (net48)`; Capture 57/0, View 901/0, Voice 10/0, все четыре Passed!. 904 = 663 + 241, сходится.
- П.8: подтверждено, AdvisorPrompts.cs:57: `return UserPromptBuilder.Build(summary, history, picks, catalog, DateTime.Now.Date);`.

Неверно или неточно:
- Нет. Единственное сдвиг во времени захвата даты (старый код брал DateTime.Now.Date в середине сборки перед «Сегодня танцевали», строка 156 старого файла; новый берёт на входе обёртки) поведение не меняет и заявлен как параметризация.

Пропущено:
- Нет. Сборку и тесты не запускал по запрету брифа, прогон взят из файла ведущего.

Полный прогон: чтение `.pm/out/c3/_main_test.out` (декодирован из UTF-16), Core 904 passed / 0 failed, Capture 57/0, View 901/0, Voice 10/0, все Passed!.

## Отчёт критика, партия 65, часть sa6

Все пункты проверены, отчёт.

Подтверждено:
1: подтверждено, locfile.cjs, строки кода: старый TrialHistory.cs 415; TrialHistory.cs 94, TrialHistoryStore.cs 136, TrialHistoryLineParser.cs 96, TrialStatistics.cs 120, TrialSeqLookup.cs 23; тесты: LineParserTests 68, StoreTests 101, SeqLookupTests 41, StatisticsTests 105. Все не больше 200.
2: подтверждено, публичная поверхность прежняя: TrialHistory.Load/Append/HasRowWithSeq/DanceMetrics/Summary (старый файл строки 143/185/213/234/299; новый TrialHistory.cs:130,136,146,155,165), те же имена, сигнатуры, public static; типы-записи DanceHistory, StyleTotals, HistorySummary с StylesDancedOn перенесены слово в слово (TrialHistory.cs:12-114 против старого 16-118). Прежние private-члены (GrowthThreshold, Empty, SaveOptions, ParseLine, ToDto, MeanOf, Try*, DTO и конвертеры) из файла ушли; ParseLine стал public, но на новом типе TrialHistoryLineParser.cs:16, это его поверхность, не TrialHistory.
3: подтверждено, по отчёту ведущего (_mc_s6-trialhistory.txt:14-20) удалено 326 строк кода, не совпавших 2: (а) старый 157 `var attempt = ParseLine(line);` совпадает с TrialHistoryStore.cs:45 с точностью до квалификации именем нового класса; (б) старый 358 `private static TrialAttempt? ParseLine` совпадает с TrialHistoryLineParser.cs:16 с точностью до смены private на public (нужно хранилищу и тестам). Итого 324 строки совпали точно, 2 с точностью до этих двух переименований; строк с отличающейся логикой нет.
4: подтверждено, по всем пяти парам та же логика, порядок вычислений и условия идентичны: Store Load/Append (старый 143-206 против TrialHistoryStore.cs:31-94, включая guard-ы, сортировку по t затем по порядку строк, catch в Empty; ToDto/AttemptDto/конвертеры/SaveOptions слово в слово), ParseLine и Try-хелперы (старый 358-496 против TrialHistoryLineParser.cs:16-120), DanceMetrics/Summary/MeanOf/GrowthThreshold=0.03 (старый 127-428 против TrialStatistics.cs:15-154, включая округление тренда до 10 знаков и пороги слов), HasRowWithSeq (старый 213-228 против TrialSeqLookup.cs:19-34), фасад делегирует один в один (TrialHistory.cs:130-168).
5: подтверждено, 4 файла существуют; Fact 5+5+3+5 = 18, Theory 0 (grep -c); окна и потоки интерфейса нет: grep Window|Dispatcher|Thread|Apartment дал единственное попадание «Windows» в комментарии StoreTests.cs:33; размеры 68/101/41/105; тесты зовут поверхность новых типов (ParseLine, Load/Append, HasRowWithSeq, DanceMetrics/Summary), входные данные собирают из сырых JSON-строк и конструктора TrialAttempt, копии логики в тестах нет.
6: подтверждено, в текущем TrialHistory.cs только 2 using (System, System.Collections.Generic, строки 1-2, оба нужны); grep по именам всех старых private-членов (GrowthThreshold, SaveOptions, ParseLine, ToDto, MeanOf, TryString/TryNumber/TryBool/TryDate, AttemptDto, UtcSecondsConverter, RoundedDoubleConverter) дал ноль попаданий; полей и методов вне пяти делегирующих методов нет.
7: подтверждено, лог ведущего _main_test.out (UTF-16, снят через tr): строка Core «Passed! - Failed: 0, Passed: 904, Skipped: 0, Total: 904 - DanceLab.Core.Tests.dll (net48)»; 663+241=904 сходится; View 901, Capture 57, Voice 10, отказов 0 во всех четырёх.

Неверно или неточно: нет.

Пропущено: нет. Замечание вне чек-листа одной строкой: числа в отчёте исполнителя (knowledge/status/reports/T111f8sa6-trial-history.md:40-55) совпадают с моими измерениями; его собственный промежуточный прогон 615 тестов относится к копии до слияния и противоречия с 904 в main не даёт.

Полный прогон: по логу ведущего C:/work/dancelab/.pm/out/c3/_main_test.out, Core 904, View 901, Capture 57, Voice 10, отказов 0 (сборку и тесты не запускал по запрету брифа).

## Отчёт критика, партия 65, часть sa7

Проверка завершена. Отчёт по брифу `C:\work\dancelab\.pm\briefs\crit-sa7.md`.

Подтверждено: 1, 2, 3, 4, 5, 6, 7, 8.

1: подтверждено. LOC (node C:/work/dancelab/.pm/locfile.cjs): старый PoseReconstructor 371; новые: PoseReconstructor.cs 115, V.cs 26, LimbState.cs 64, ElbowSolver.cs 48, JointGate.cs 67, LimbRebuilder.cs 110, InternalsVisibleTo.cs 2; тесты: VTests 53, LimbStateTests 69, ElbowSolverTests 60, JointGateTests 75, LimbRebuilderTests 124. Все не больше 200.

2: подтверждено. Публичные члены совпадают у 601576a (старые строки 53, 64, 82, 94, 105) и текущего C:/work/dancelab/src/DanceLab.Core/Reconstruction/PoseReconstructor.cs (строки 25, 38, 56, 68, 78): конструктор (string, ReconstructionParameters?), свойство BoneLengths, методы SetBoneLengths, Reset, Process. Вложенный private LimbState стал отдельным internal типом, на публичную поверхность не влияет.

3: подтверждено. Из отчёта C:/work/dancelab/.pm/out/c3/_mc_s7-poserecon.txt все 32 несовпавшие удалённые строки получили пару в новых файлах, строк с другой логикой нет (0 из 32). Переименования: IsMissing/MeasuredConfidence/Pos к JointGate.* (пример: старый 148 к PoseReconstructor.cs:121); BaseReliable/SpeedOk/JitterOk/MarkMeasured к gate.* (старый 231 к LimbRebuilder.cs:36); Elbow(s, root, end) к ElbowSolver.Solve(s, root, end, p.MaxFlexionDeg) (старый 273 к LimbRebuilder.cs:78); p.MaxFlexionDeg к параметру maxFlexionDeg (старый 339 к ElbowSolver.cs:22); private к internal у перенесённых членов (старый 168 к JointGate.cs:39, старый 380 к LimbState.cs:8); вызов ProcessLimb к rebuilder.ProcessLimb (старый 137 к PoseReconstructor.cs:110).

4: подтверждено, по каждой паре та же логика, порядок вычислений и условия совпадают.
- ProcessLimb: старый 218-319 = LimbRebuilder.cs 23-124 (все ветки, включая блок отклонения длин 233-242 = 38-47).
- Elbow: старый 331-371 = ElbowSolver.cs 14-54, PerpComponent старый 374-378 = ElbowSolver.cs 57-61.
- JointGate: BaseReliable старый 176-189 = JointGate.cs 47-60; SpeedOk 191-205 = 62-76; JitterOk 207-216 = 78-87; IsMissing 168-169 = 39-40; MeasuredConfidence 171 = 42; Pos 173 = 44; MarkMeasured 321 = 89. Обновление истории из Process (старый 157-161) = Observe (JointGate.cs 26-30), вызов под тем же условием !IsMissing (PoseReconstructor.cs:130-133); очистка history и lastMeasured из Reset (старый 96-97) = Clear (JointGate.cs 34-36).
- LimbState: Learn старый 414-445 = LimbState.cs 44-75; ResetMotion 403-412 = 33-42; константа SampleWindow (старый 44) = LimbState.cs 10.
- Process и Reset: старый 105-166 и 94-103 = новые PoseReconstructor.cs 78-138 и 68-76, отличия только вызовы rebuilder/gate/JointGate.

5: подтверждено. Пять файлов существуют; Fact 5+5+5+6+6 = 27, Theory 0, сумма ровно 27 (grep по [Fact]/[Theory]); grep по Window|Dispatcher|Thread|Application в пяти тестах дал 0 вхождений; тесты зовут поверхность новых типов: ElbowSolver.Solve (ElbowSolverTests.cs:23), JointGate.IsMissing (JointGateTests.cs:24), new LimbRebuilder/LimbState (LimbRebuilderTests.cs:23), V (VTests.cs:12), копий кода в тестах нет.

6: подтверждено. В текущем PoseReconstructor.cs все три using задействованы (System: ArgumentException строка 60; Collections.Generic: Dictionary 22, List 83, HashSet 101; DanceLab.Capture: SkeletonFrame 78, RawJoint 94); поля trackerId, p, gate, rebuilder, limbs, prevTimeUs и константа DefaultDt используются (строки 16-23, обращения 27-30, 70, 87, 93, 104, 110, 132, 136). Оговорка: локальная переменная limbJoints (строка 101, наполнение 105-107) нигде не читается, но она была мёртвой уже в старом файле (601576a, строки 128-134), это не остаток дробления и не поле/метод/using.

7: подтверждено. Файл C:/work/dancelab/.pm/out/c3/_main_test.out (Read его не открыл из-за кодировки, извлечено через PowerShell): строка Core: "Passed!  - Failed:     0, Passed:   904, Skipped:     0, Total:   904, Duration: 3 s - DanceLab.Core.Tests.dll (net48)". Остальные: Capture 57, View 901, Voice 10, везде Failed: 0. Арифметика 663 + 241 = 904 сходится.

8: подтверждено. Оба файла есть: C:/work/dancelab/src/DanceLab.Core/Reconstruction/InternalsVisibleTo.cs строка 6 [assembly: InternalsVisibleTo("DanceLab.Core.Tests")] и C:/work/dancelab/src/DanceLab.Core/Scene/CoreTestsVisibility.cs строка 4 с тем же атрибутом. Тесты зовут внутренние типы: JointGate, ElbowSolver, LimbRebuilder, LimbState, V (см. пункт 5).

Неверно или неточно: нет.

Пропущено: сборку и тесты по брифу не запускал (взят файл прогона ведущего); отчёт исполнителя knowledge/status/reports/T111f8sa7-pose-reconstructor.md не читал, так как утверждения исполнителя доказательством не служат, проверка шла по коду и файлу прогона.

Полный прогон: по файлу ведущего .pm/out/c3/_main_test.out: Core 904/0, View 901/0, Capture 57/0, Voice 10/0, отказов нет.

## Отчёт критика, партия 65, часть sa8

Отчёт по брифу crit-sa8 (партия 65, sa8, коммит 71dd1df, RaySmoother.cs разбит по типам):

Подтверждено:
1. Размеры (node C:/work/dancelab/.pm/locfile.cjs): текущий RaySmoother.cs 60, OneEuroFilter.cs 51, RaySample.cs 18, FrozenRay.cs 16, CursorFreeze.cs 68, CursorCalm.cs 69, StillDetection.cs 21, StillPointDetector.cs 80, тесты 74/83/67/96, все не больше 200 код-строк. Монолит до задачи (601576a) был 354 код-строк, для него требование не применимо.
2. Поверхность исходного типа не изменилась: RaySmoother (C:\work\dancelab\src\DanceLab.Core\Gestures\RaySmoother.cs:15-83), те же конструктор RaySmoother(double,double,double) (строка 25), Started (36), Reset() (39), Filter(...)->RaySample (53), как в старом файле строки 104-172. Все 7 вынесенных типов остались public в том же namespace DanceLab.Core.Gestures, сигнатуры и свойства совпадают со старым файлом построчно.
3. Перенос слово в слово: отчёт ведущего C:\work\dancelab\.pm\out\c3\_mc_s8-raysmoother.txt, строка 18: «unmatched removed: 0», то есть все 294 удалённые код-строки нашли пару. Собственная сверка всего старого файла (521 строка) с новыми файлами: все код-строки совпадают дословно, переименований нет (имена членов не менялись), логика нигде не отличается. Единственные расхождения, служебные: using разъехались по файлам (например, using System; теперь только в OneEuroFilter.cs:1 и StillPointDetector.cs:1, в остатке RaySmoother.cs оставлен только DanceLab.Core.Scene, строка 1) и в каждом новом файле добавлена одна строка-комментарий «Вынесено из RaySmoother.cs...».
4. Логика по парам, все «та же логика»: RaySmoother+RaySample (старый 104-172 и 74-96 против RaySmoother.cs 53-82 и RaySample.cs 8-29: разворот азимута теми же while-циклами, порядок фильтров в new RaySample тот же); OneEuroFilter (старый 7-72 против OneEuroFilter.cs 12-72: init, dt, dx, _dxHat, cutoff, Alpha, порядок и условия 1:1); FrozenRay+StillDetection (старый 174-192 и 380-407 против FrozenRay.cs 8-25, StillDetection.cs 8-34); CursorFreeze (старый 194-285 против CursorFreeze.cs 15-99: calm-ветка, kPull, deadband, полоса начала луча, 1:1); CursorCalm (старый 287-378 против CursorCalm.cs 17-98: enter/exit, _highSpeedSec, lag, 1:1); StillPointDetector (старый 409-520 против StillPointDetector.cs 22-120: скорость, _lowSpeedSince, окно, среднее, HistPoint, 1:1).
5. Новые тесты: все 4 файла существуют; Fact 6+7+5+5 = 23, Theory 0 (grep по [Fact/[Theory); окна игры и потоков нет (grep GameWindow|NativeWindow|new Thread|Run(|OpenTK по четырём файлам, пусто); размеры 74/83/67/96 меньше 200; тесты работают через публичную поверхность (конструкторы, Filter/Feed/Reset/Started/Calm и свойства возвращаемых структур, например C:\work\dancelab\tests\DanceLab.Core.Tests\CursorFreezeTests.cs:22-28), копий внутренностей нет.
6. Мёртвого кода в остатке RaySmoother.cs нет: один using (DanceLab.Core.Scene, нужен для Vec3 на строках 53, 77), все 7 полей используются (строки 17-23, _azimuthUnwrapped на 55-71), публичные члены все рабочие, лишних using System / Collections.Generic после выноса не осталось.
7. Прогон ведущего C:\work\dancelab\.pm\out/c3/_main_test.out (файл в UTF-16, прочитан через iconv): строка Core, «Passed! - Failed: 0, Passed: 904, Skipped: 0, Total: 904, Duration: 3 s - DanceLab.Core.Tests.dll (net48)»; далее Capture 57, View 901, Voice 10, везде Failed: 0. Четыре строки Passed!, строк Failed! нет. Ожиданиям брифа совпадает.

Неверно или неточно:
- нет (по всем семи пунктам расхождений не найдено).

Пропущено:
- нет.

Полный прогон: сборку и тесты не запускал по запрету брифа; проверен готовый итог ведущего _main_test.out, Core.Tests 904/0, Capture 57/0, View 901/0, Voice 10/0, отказов 0.

## Отчёт критика, партия 65, часть sb1

Отчёт по брифу crit-sb1 (партия 65, часть sb1, коммит 01fa2d4).

Подтверждено:

1: подтверждено, locfile: старый файл 313 (до дробления), ProfileStore.cs 28, ProfileStoreReader.cs 188, ProfileStoreWriter.cs 124, ProfileStoreReaderTests.cs 121, ProfileStoreWriterTests.cs 86; каждый новый файл не больше 200.
2: подтверждено, публичная поверхность прежняя: старый файл (601576a) строки 17, 20, 31, 46 (FormatVersion, DefaultPath, Load, Save) и новый ProfileStore.cs:14, 17, 20, 26; имена, сигнатуры и доступность совпадают; ComputeDefaultPath остался приватным (ProfileStore.cs:32).
3: подтверждено, по отчёту ведущего (_mc_s9-profilestore.txt:10-11) удалено 287 строк кода, без пары 3, то есть 284 совпали точно. Все 3 несовпавшие объясняются переименованиями, логика не менялась: old:82 `private ... Parse` стала `public` (ProfileStoreReader.cs:32); old:91 `FormatVersion` стала `ProfileStore.FormatVersion` (ProfileStoreReader.cs:41); old:320 `FormatVersion = FormatVersion` стала `ProfileStore.FormatVersion` (ProfileStoreWriter.cs:99). Строк с отличающейся логикой нет.
4: подтверждено, все три пары «та же логика»: Load и разбор: old:31-43, 82-115, 117-135, 138-193, 196-215, 218-230, 233-279 против ProfileStoreReader.cs:17-29, 32-65, 67-85, 88-143, 146-165, 168-180, 183-229, тела идентичны (кроме двух переименований из п.3); Save и DTO: old:46-79, 281-321, 336-392 против ProfileStoreWriter.cs:25-58, 60-100, 102-157, идентичны; фасад: ProfileStore.cs:20-29 делегирует в Reader/Writer, ComputeDefaultPath old:324-334 = ProfileStore.cs:32-42.
5: подтверждено, оба файла существуют; Fact 6+6, Theory 0, суммарно ровно 12 (grep по `[Fact]`/`[Theory]`); Window/Thread/Dispatcher нет (совпадения grep только слово «Windows» в комментариях, ReaderTests:29, WriterTests:28); 121 и 86 строк кода; тесты зовут публичную поверхность новых типов: ProfileStoreReader.Parse/Load (ReaderTests:36, 117, 129), ProfileStoreWriter.Save (WriterTests:37, 53, 97), копии внутреннего кода нет.
6: подтверждено, в ProfileStore.cs оба using заняты: System для AppDomain (:34), System.IO для DirectoryInfo/File/Path (:34-41); неиспользуемых полей и методов нет (ComputeDefaultPath вызывается из DefaultPath :17).
7: подтверждено, _main_test.out (UTF-16, прочитан через `tr -d '\0' | grep`): строка 20 `Passed!  - Failed: 0, Passed: 904, Skipped: 0, Total: 904 ... DanceLab.Core.Tests.dll (net48)`; также Capture 57 (стр. 30), View 901 (стр. 32), Voice 10 (стр. 34), отказов 0 везде; 904 = 663 + 241, сходится.
8: подтверждено, порча и неизвестные поля покрыты прежними тестами фасада: ProfileStoreTests.cs:124-139 Load_DamagedFile_ReturnsEmpty (пустой файл, битый JSON, formatVersion 99, всё даёт Empty через ProfileStore.Load) и ProfileStoreTests.cs:142-167 Load_IgnoresUnknownFields (лишние поля корня и профиля игнорируются, данные читаются); плюс новый ProfileStoreReaderTests.cs:124-133 Load_DamagedJson_GivesEmpty. Оба файла в прогоне 904, отказов 0.
Дополнительно: 01fa2d4 подтверждён предком main (`git merge-base --is-ancestor`).

Неверно или неточно: нет.

Пропущено: отчёт исполнителя knowledge/status/reports/T111f8sb1-profile-store.md не читал: прямых пунктов о нём в чек-листе нет, все факты проверены по коду и прогонам. Сборку и тесты по запрету брифа не запускал.

Полный прогон: dotnet test по 4 проектам (прогон ведущего, файл C:/work/dancelab/.pm/out/c3/_main_test.out), Core 904/0, View 901/0, Capture 57/0, Voice 10/0, все Passed!.

## Отчёт критика, партия 65, часть sb2

Все проверки выполнены. Итоговый отчёт.

## Подтверждено

1: подтверждено, `node C:/work/dancelab/.pm/locfile.cjs`: исходный (old из d2ccf8d) 295, RitualTracker.cs 72, RitualPhase.cs 13, RitualState.cs 21, RitualFrameAnalysis.cs 49, RitualMeasureSamples.cs 72, RitualTimeoutWatch.cs 37, RitualPhaseEngine.cs 199 (на грани, в пределах), тесты 104 / 96 / 66 / 141. Каждый не больше 200 строк кода.

2: подтверждено, публичная поверхность прежняя. Константы одинаковые по именам и значениям (old:72-103, новые RitualTracker.cs:17-48): RestMaxDeg 35.0, ArmsOutMinDeg 65.0, ArmsOutMaxDeg 115.0, ArmsUpMinDeg 125.0, SideDiffMaxDeg 25.0, SettleSec 1.0, GraceSec 0.5, TimeoutSec 30.0, MinMeasures 5; свойство HoldSec { get; } (old:92, new:37); конструктор `RitualTracker(double holdSec = TuningSettings.DefaultHoldSec)` (old:126, new:57); `Reset()` (old:132, new:64) и `Update(double, ReconstructedPose?, double)` (old:154, new:72). Типы RitualPhase (enum, 7 членов) и RitualState (конструктор + 6 свойств) перенесены дословно в RitualPhase.cs:4-26 и RitualState.cs:4-32, по-прежнему public в namespace DanceLab.Core.Profiles. Вложенных типов у RitualTracker не было и не появилось.

3: подтверждено, отчёт ведущего (`_mc_s10-ritualtracker.txt:16-17`): удалено 247 строк, 216 совпали дословно, несовпавших 31; все 31 нашли пару с точностью до переименований, ни одна логику не меняет. Переименования: `_phase` в `_engine.Phase`; `_count` в `_engine.Count`; `human` в `analysis.Human`; `left`/`right` в `analysis.LeftDeg`/`analysis.RightDeg`; `HoldSec` в `_holdSec` (равно по построению, конструктор передаёт то же holdSec); константы в `RitualTracker.X`; поля списков/медиан в методы `_samples.*` (AddSettle, AddArmsOut, AddAngle, ClearCountSamples, CompleteArmsOut, CompleteArmsUp, CompleteDone, CompleteTimedOut); `_absentSinceSec`/`_firstSeenSec` в методы `_timeoutWatch.*` (MarkAbsent, IsAbsenceExceeded, MarkPresent, IsExpired); private DoneState/TimedOutState стали public методами engine. Примеры пар: report:25 в RitualTracker.cs:91; report:29 в RitualTimeoutWatch.cs:28; report:30 в RitualMeasureSamples.cs:69; report:39 в RitualPhaseEngine.cs:164.

4: подтверждено, по всем парам та же логика, порядок операторов сохранён:
- Step-методы (RitualPhaseEngine.cs:125-226) против old:232-336: ветки Settle/ArmsOut/ArmsUp/ArmsDown совпадают ветка в ветку, включая порядок «добавить образец, затем проверить завершение», возврат ReturnToSettle (engine:229-236 против old:354-362, ClearCountSamples чистит оба списка счётов, samples:40-44), заморозка Freeze (engine:239-245 против old:365-371). ArmsDown: old:325-331 порядок `_count=3` -> мерки -> угол -> visible -> фаза -> DoneState, новый engine:217-221 + Step:99 даёт тот же порядок; fallback мерок `_armsOutMedian ?? (settle>0 ? Median : null)` совпадает (old:326-327, samples:61-62).
- DoneState/TimedOutState: engine:51-60 против old:374-383, те же аргументы (count 3/progress 1.0 для Done; count/0.0/null для TimedOut).
- EnterTimedOut (engine:70-76) против old:224-227: фаза, мерки, visible, возврат состояния в том же порядке.
- Классификация кадра (RitualFrameAnalysis.cs:40-59) против old:168-187 дословно, кроме `SideDiffMaxDeg` в параметр `sideDiffMaxDeg`; Finite перенесён (analysis:64-67 против old:385-388).
- Таймаут и уход: RitualTimeoutWatch.cs:16-44 против old:192-210, 222: сравнения совпадают (`>= TimeoutSec - Epsilon`, `> GraceSec`), MarkAbsent не сдвигает момент, MarkPresent чистит уход и фиксирует первое появление.

5: подтверждено, 4 файла существуют; `grep -c "[Fact]"`: FrameAnalysis 7, MeasureSamples 6, PhaseEngine 7, TimeoutWatch 6, [Theory] по 0, сумма ровно 26; grep по Window|Dispatcher|Application|Thread|StaFact|WpfFact в четырёх файлах: 0 совпадений; размеры 104/96/141/66 не больше 200. Тесты обращаются к реальной поверхности: RitualFrameAnalysis.Analyze (tests:61,73,85,95,106,115,125), RitualMeasureSamples (tests:24-108), RitualPhaseEngine EnterSettle/Step/CurrentState/EnterTimedOut/TimedOutState (PhaseEngineTests:27-179), RitualTimeoutWatch (WatchTests:12-76); копий логики внутри тестов нет, только фабрики поз и мерок.

6: подтверждено, в текущем RitualTracker.cs мёртвого кода нет: using System нужен для Math.Max (строка 107), DanceLab.Core.Reconstruction для ReconstructedPose (строка 72), DanceLab.Core.Settings для TuningSettings.DefaultHoldSec (строка 57); поля `_engine`, `_timeoutWatch`, `_lastFrameSec` используются (строки 60, 66-68, 75-125); старые приватные Finite/Clamp01/MedianOf и поля состояния из файла ушли, не осталось неиспользуемых.

7: подтверждено, `C:/work/dancelab/.pm/out/c3/_main_test.out`: строка Core: `Passed!  - Failed:     0, Passed:   904, Skipped:     0, Total:   904, Duration: 3 s - DanceLab.Core.Tests.dll (net48)`. Остальные: Capture `Passed: 57, Failed: 0`, View `Passed: 901, Failed: 0`, Voice `Passed: 10, Failed: 0`, в конце файла `test exit 0`. 904 = 663 прежних + 241 новый факт (26 из этой партии плюс предыдущие одиннадцать задач), отказов 0.

8: подтверждено, Epsilon продублирован с тем же значением: old:105 `private const double Epsilon = 1e-9;`, RitualPhaseEngine.cs:13 и RitualTimeoutWatch.cs:9 то же `1e-9`.

## Неверно или неточно

Нет. Ни один пункт не расходится с кодом и прогонами.

## Пропущено

Нет. По брифу сборку и тесты в основной папке сам не запускал (запрещено брифом), пункт 7 проверен по файлу прогонов ведущего.

Файлы: C:\work\dancelab\src\DanceLab.Core\Profiles\RitualTracker.cs, RitualPhase.cs, RitualState.cs, RitualFrameAnalysis.cs, RitualMeasureSamples.cs, RitualTimeoutWatch.cs, RitualPhaseEngine.cs; тесты C:\work\dancelab\tests\DanceLab.Core.Tests\RitualFrameAnalysisTests.cs, RitualMeasureSamplesTests.cs, RitualPhaseEngineTests.cs, RitualTimeoutWatchTests.cs; старый файл d2ccf8d:src/DanceLab.Core/Profiles/RitualTracker.cs; отчёты C:\work\dancelab\.pm\out\c3\_mc_s10-ritualtracker.txt, C:\work\dancelab\.pm\out\c3\_main_test.out.

Проверка завершена.

## Отчёт критика, партия 65, часть sb3

Отчёт по брифу crit-sb3 (партия 65, sb3: дробление Recommendations.cs, коммит 5f561d5)

Подтверждено:

1. Размеры (locfile.cjs, строк кода): Recommendations.cs 18, DanceRef.cs 26, Recommendation.cs 17, RecommendationReason.cs 11, RecommendationRules.cs 191, RecommendationSelection.cs 76, RecommendationTexts.cs 24; тесты: Texts 49, Selection 93, Rules 61. Все не больше 200.
2. Поверхность прежняя: Mastery01 = 0.85 (Recommendations.cs:18 = d2ccf8d:93), Build с той же сигнатурой (Recommendations.cs:27-28 = d2ccf8d:111-112), RecommendationReasonText (Recommendations.cs:34 = d2ccf8d:295). DanceRef, Recommendation, RecommendationReason были отдельными публичными типами того же namespace ещё в старом файле и перенесены без изменений (DanceRef.cs:11, Recommendation.cs:6, RecommendationReason.cs:6-13, те же 5 членов в том же порядке).
3. Несовпавшие строки: все 14 удалённые нашли пару, ни одной строки с другой логикой. Разбивка: 3 строки с переименованием Mastery01 в Recommendations.Mastery01 (d2ccf8d:167 → RecommendationRules.cs:108; :204 → :153; :233 → :189); 6 строк вызовов с квалификацией RecommendationSelection. и переносом на две строки (d2ccf8d:180 → RecommendationRules.cs:121-122; :217 → :166-167; :242 → :198-199; :266 → :229-231; :281 → :251; :282 → :252); 5 сигнатур с заменой private на internal (d2ccf8d:319/334/359/389/395 → RecommendationSelection.cs:20/35/60/90/96).
4. Логика по парам: везде та же. Build и правила 1-5: тело Build перенесено, инлайновые блоки стали CollectProgress/Stale/NextStep/ManyErrors/NewStyle, вызванными в том же порядке приоритета (RecommendationRules.cs:77-81 против d2ccf8d:157-284); единственное перемещение, staleBorder вычисляется в CollectStale (RecommendationRules.cs:134) вместо Build (d2ccf8d:151), то же выражение на той же усечённой дате, на поведение не влияет; сортировки, условия и константы (5/7/3) совпадают. AddVariant, HasFinishedOn, NextStepTarget, BasicLink, FindFirst: тела совпадают построчно (RecommendationSelection.cs:20-107 против d2ccf8d:319-406). Тексты причин: switch и все 5 строк совпадают слово в слово (RecommendationTexts.cs:14-28 против d2ccf8d:297-311). Фасад: однострочные делегирование Build и RecommendationReasonText, корректные аргументы (Recommendations.cs:30, 36). Типы данных DanceRef, Recommendation, RecommendationReason совпадают полностью.
5. Тесты: три файла существуют, Fact+Theory ровно 15 (grep -c: Rules 3, Texts 7, Selection 5, Theory 0); grep по Window|Thread|Dispatcher, ни одного вхождения; размеры 61/93/49 строк. Тесты зовут публичную поверхность: RecommendationRules.Build (RecommendationRulesTests.cs:39,55,74), RecommendationSelection.FindFirst/BasicLink/HasFinishedOn/AddVariant (RecommendationSelectionTests.cs:42-43,57-58,73-75,88-89,109-112), RecommendationTexts.RecommendationReasonText и делегат фасада (RecommendationTextsTests.cs:17,58); копии реализации внутри тестов нет.
6. Мёртвого кода в исходном файле нет: using System нужен для DateTime (Recommendations.cs:28), using System.Collections.Generic для IReadOnlyList (:27-28); Mastery01 используется из RecommendationRules.cs:108,153,189, Build и RecommendationReasonText используются в tools/player_trial (HistoryFeature.cs:395, PreGameChrome.Profiles.cs:960, UserPromptBuilder.cs:156, FallbackTextBuilder.cs:55). Неиспользуемых членов нет.
7. Прогон ведущего (.pm/out/c3/_main_test.out, файл UTF-16, строки Passed!/Failed! извлечены): "Passed!  - Failed:     0, Passed:   904, Skipped:     0, Total:   904, Duration: 3 s - DanceLab.Core.Tests.dll (net48)". Остальные: Capture 57, View 901, Voice 10, везде Failed: 0. Совпадает с ожиданием 904 = 663 + 241.

Неверно или неточно:

Нет.

Пропущено:

Нет. Отчёт исполнителя knowledge/status/reports/T111f8sb3-recommendations.md не читал: в чек-листе он значится только как указатель, отдельного пункта проверки для него нет.

## Отчёт критика, партия 65, часть sb4

Все данные собраны. Итоговый отчёт.

Отчёт критика, партия 65, sb4: CanonicalTrack.cs разбит на сущности (коммит 0f670d2 в main)

Подтверждено:
1: подтверждено. locfile.cjs, строк кода: текущий CanonicalTrack.cs 30, CanonicalTrackJson.cs 141, CanonicalFrameSampler.cs 98, CanonicalTrackJsonTests.cs 171, CanonicalFrameSamplerTests.cs 104, все не больше 200. Для справки: файл до дробления имел 254 строки кода (git show d2ccf8d во временную копию + locfile), что и было причиной дробления; это число совпадает с отчётом исполнителя (knowledge/status/reports/T111f8sb4-canonical-track.md:5 и :23).
2: подтверждено. Публичные члены старого файла (d2ccf8d, строки 15, 17, 34, 37, 39, 41, 43, 46, 81) и текущего C:/work/dancelab/src/DanceLab.Core/Canonical/CanonicalTrack.cs (строки 13, 15, 32, 35, 37, 39, 41, 44, 47) совпадают по именам, сигнатурам и доступности: const FormatVersion, конструктор с теми же параметрами и умолчаниями, Fps, LegLengthM, Frames, Sequence, Video, static Load(string), Sample(double). Вложенных типов не было и нет; doc-комментарии сохранены.
3: подтверждено. В отчёте ведущего 4 несовпавшие удалённые строки, все нашли пары с точностью до переименований: old:46 Load (пара: фасад CanonicalTrack.cs:44 + internal CanonicalTrackJson.cs:16, переименование public во internal); old:51 "!= FormatVersion" (CanonicalTrackJson.cs:21, добавлена квалификация CanonicalTrack.); old:81 Sample (фасад CanonicalTrack.cs:47 + internal CanonicalFrameSampler.cs:14, добавлен параметр frames); old:83 "var frames = Frames;" (строковой пары нет, заменена параметром метода сэмплера, фасад передаёт Frames: CanonicalTrack.cs:47). Строк с отличающейся логикой: 0.
4: подтверждено, по каждой паре та же логика. Load: old 46-78 против CanonicalTrackJson.cs:16-48, идентично кроме квалификации FormatVersion (old:51 против Json:21), порядок проверок и тернарники те же. ParseFrame: old 116-202 против Json:50-136, идентично (GetNum, GetIn, проверки torso/roll/basis, порядок аргументов CanonicalFrame). FrameError: old 204-207 против Json:138-141, идентично. TryReadVec: old 209-236 против Json:143-170, идентично. Sample: old 81-114 против Sampler:14-46, идентично (без строки локальной переменной; клампы, бинарный поиск, alpha, вызов Lerp в том же порядке). Copy: old 238-239 против Sampler:48-49, идентично. Lerp: old 241-305 против Sampler:51-115, идентично (ветвление basis, локальная функция L, комментарий S39). Фасад: конструктор с сортировкой old 17-31 против CanonicalTrack.cs:15-29 идентичен; Load и Sample делегируют в одну строку (CanonicalTrack.cs:44, :47).
5: подтверждено. Файлы существуют; Fact: 6 в CanonicalTrackJsonTests.cs (строки 30, 64, 88, 103, 128, 164) и 5 в CanonicalFrameSamplerTests.cs (44, 57, 71, 92, 112), Theory: 0, сумма ровно 11; usings только System, System.IO, System.Text, DanceLab.Core.Canonical, Xunit, окон игры и потоков интерфейса нет; 171 и 104 строки кода; тесты обращаются к поверхности новых типов (CanonicalTrackJson.Load: JsonTests строки 46, 76, 94, 109, 119, 154, 179; CanonicalFrameSampler.Sample: SamplerTests строки 48, 49, 61, 62, 74, 86, 97, 104, 107, 118, 123), ассерты по свойствам CanonicalTrack и CanonicalFrame, копии реализации в тестах нет.
6: подтверждено. В текущем CanonicalTrack.cs оба using нужны: System для ArgumentException (строка 19), System.Collections.Generic для List (строка 22) и IReadOnlyList (строки 15, 37); FormatVersion используется в CanonicalTrackJson.cs:21; неиспользуемых полей, методов и директив нет, приватных членов в фасаде не осталось.
7: подтверждено. Файл C:/work/dancelab/.pm/out/c3/_main_test.out в UTF-16 (потому первый grep молчал), после чистки NUL-байтов строка Core: "Passed! - Failed: 0, Passed: 904, Skipped: 0, Total: 904, Duration: 3 s - DanceLab.Core.Tests.dll (net48)". Core 904 = 663 + 241, отказов 0; Capture 57, View 901, Voice 10, везде Failed: 0.

Неверно или неточно:
Нет. Единственная оговорка к пункту 1: в буквальном прочтении «исходный файл не больше 200» не выполнялось бы для состояния до задачи (там 254 строки кода), но утверждение задачи относится к файлам после дробления, и для них оно верно.

Пропущено: нет.

Полный прогон: сборку и тесты не запускал (запрет брифа); взят итог ведущего C:/work/dancelab/.pm/out/c3/_main_test.out: Core 904/0, Capture 57/0, View 901/0, Voice 10/0, все четыре DLL с "Passed!", отказов 0.

Проверка окончена, дальше не ищу.

## Отчёт критика, партия 65, часть sb5

Проверка завершена, все 7 пунктов закрыты. Отчёт.

Подтверждено:

1. Подтверждено. `node C:/work/dancelab/.pm/locfile.cjs`, строки кода: текущий C:\work\dancelab\src\DanceLab.Core\Canonical\Canonicalizer.cs 53, CanonicalJoints.cs 57, TorsoAxes.cs 94, TorsoMeasures.cs 73; тесты CanonicalJointsTests.cs 73, TorsoAxesTests.cs 124, TorsoMeasuresTests.cs 136. Все файлы после дробления не больше 200.
2. Подтверждено. Старый тип (d2ccf8d:src/DanceLab.Core/Canonical/Canonicalizer.cs:56) имел единственный публичный член ToCanonical; текущий C:\work\dancelab\src\DanceLab.Core\Canonical\Canonicalizer.cs:28 даёт ту же сигнатуру слово в слово (`public static CanonicalFrame ToCanonical(ReconstructedPose, IReadOnlyDictionary<string, LimbLengths>?, double, double floorYm = 0, HeadingUnwrapper? = null)`). Остальные публичные члены не появились: LegLength остался приватным (строка 63), новые типы internal (CanonicalJoints.cs:10, TorsoAxes.cs:11, TorsoMeasures.cs:12).
3. Подтверждено. В отчёте ведущего C:\work\dancelab\.pm\out\c3\_mc_s13-canonicalizer.txt «unmatched removed: 68» (строка 13), все 68 строк из раздела removed (строки 17-84) нашли пару. Совпадение с точностью до переименований: 68 из 68. Переименования: private к public у перенесённых членов (12 констант в CanonicalJoints.cs:12-23, FindAny/Usable/P в CanonicalJoints.cs:54,69,71, Orthogonalized в TorsoAxes.cs:113); вызовы хелперов получили префикс CanonicalJoints./TorsoAxes.; индексы j[ShoulderL] стали j[CanonicalJoints.ShoulderL] и limbs[CanonicalJoints.X]; локальные rootPos/rootOk/up/upOk/side/forward стали полями frame.RootPos/RootOk/Up/UpOk/Side/Forward; параметры fDir к forwardDir, lDir к leftDir, leg к legLength, frameOk к UpOk; 8 вызовов EmitBone потеряли хвостовые аргументы side/up/forward/upOk (стали состоянием приёмника), индексы 0-7 в том же порядке; сборка CanonicalFrame из кортежей measures.*/root.* (старый 217, новый Canonicalizer.cs:60). Строк с отличающейся логикой нет.
4. Подтверждено, «та же логика» по всем парам. CanonicalJoints.cs: ResolveLimbs 43-52 = старый цикл 64-68; FindAny 54-66 = старый 239-251; Usable 69 = старый 254; P 71 = старый 256. TorsoAxes.cs: Build 21-89 = старый 74-139 (корень, вверх с цепочкой плечи/шея/грудь, бок бёдра/плечи/дефолт, forward крестом, вырожденный случай 81-86 = старый 134-139); EmitBone 92-110 = старый 266-284, условие !UpOk = старое !frameOk, пороги 1e-9 те же. TorsoMeasures.cs: HeadingFrame 15-37 = старый 155-170 (ветка !UpOk, raw = Atan2(fh.X, fh.Z) при w > 1e-9, Update(raw, w), fDir/lDir); Compute 40-82 = старый 175-207 (lean, u1, roll, basis построчно side/up/forward, turn, headTilt с guard 1e-9); RootDeltas 85-96 = старый 209-215 (floorYm вычитается только в высоте). ToCanonical в Canonicalizer.cs:28-61 повторяет старую последовательность, аргументы конструктора CanonicalFrame в прежнем порядке.
5. Подтверждено. Три файла существуют; [Fact]: 5 + 7 + 6 = 18 (grep по файлам C:\work\dancelab\tests\DanceLab.Core.Tests\), [Theory]: 0. Окна и потоков интерфейса нет (grep GameWindow|OpenTK|NativeWindow|new Thread|Task.Run|Dispatcher|Application.Current: none). Строки кода 73/124/136, все не больше 200. Тесты бьют по поверхности: CanonicalJointsTests.cs:40-81 зовёт ResolveLimbs/FindAny/Usable/P; TorsoAxesTests.cs:42-46, 59-143 зовёт Build/EmitBone/Orthogonalized и поля структуры; TorsoMeasuresTests.cs:71-153 зовёт HeadingFrame/Compute/RootDeltas. Копии кода в тестах нет.
6. Подтверждено. В текущем Canonicalizer.cs все три using заняты: System (ArgumentNullException строка 32, ArgumentException 79), System.Collections.Generic (IReadOnlyDictionary 28), DanceLab.Core.Reconstruction (ReconstructedPose, LimbLengths 28). Методы: ToCanonical публичный, LegLength вызывается на строке 35. Полей не осталось, мёртвых членов нет.
7. Подтверждено. C:\work\dancelab\.pm\out\c3\_main_test.out (UTF-16, декодировал node, только ASCII-часть строк). Строка Core (строка 20 файла): `Passed!  - Failed:     0, Passed:   904, Skipped:     0, Total:   904, Duration: 3 s - DanceLab.Core.Tests.dll (net48)`. 904 = 663 + 241, сходится. Остальные: Capture 57 (строка 30), View 901 (строка 32), Voice 10 (строка 34), везде Failed: 0.

Неверно или неточно:

1. Неточность формулировки пункта: если «исходный» читать как версию до задачи (d2ccf8d), то она 223 строки кода, больше 200; условие «каждый не больше 200» выполняется только для файлов после дробления. По существу задачи это не дефект: 223 строки и есть причина дробления.

Пропущено:

Нет. Сборку и тесты самостоятельно не запускал по запрету брифа, прогон взят из итога ведущего (пункт 7); restне проверял, не входит в чек-лист.

## Отчёт критика, партия 65, часть sb6

Отчёт по брифу crit-sb6 (партия 65, sb6, коммит cf3fb5b).

Подтверждено:

1: подтверждено для новых файлов и тестов, числа по `node C:/work/dancelab/.pm/locfile.cjs`: TrackStats.cs 39, TrackStatsCompute.cs 130, DifficultyScale.cs 70, MetricLevel.cs 9, TrackStatsComputeTests.cs 85, все не больше 200.
2: подтверждено, поверхность прежняя: константы (TrackStats.cs:14,17), конструктор из 5 аргументов (:20), 5 свойств (:30-42), Difficulty (:48), static Compute(CanonicalTrack) (:60); DifficultyScale: TempoRef/LowPoseRef/TurnsRef/ArmsUpRef/Weights (DifficultyScale.cs:13-25), конструктор (:28), Score (:47), Ratio (:74), Level (:98), Default (:116); MetricLevel Low/Mid/High (MetricLevel.cs:8-13). Единственное изменение тела: Compute делегирует в TrackStatsCompute.Compute (TrackStats.cs:67), что брифом разрешено.
3: подтверждено, 8 несовпавших удалённых строк в отчёте ведущего (_mc_s14-trackstats.txt:15-22), все нашли пару с точностью до переименований: 2 уточнения констант TempoLagSec и TurnSmoothSec через TrackStats. (TrackStatsCompute.cs:43,124), 1 переименование ComputeCore в TrackStatsCompute.Compute со сменой private на public (TrackStats.cs:67, TrackStatsCompute.cs:14), 4 строки вида var X = …; стали return …; при выносе в хелперы: tempo (TrackStatsCompute.cs:86), lowFrac (:111), turnsPerMin (:147), armsFrac (:168). Строк с отличающейся логикой: 0.
4: подтверждено, та же логика по всем парам. Оркестратор Compute: ранний возврат при n == 0, duration, dt и порядок темп, низкие позы, повороты, руки вверх, затем конструктор в том же порядке (оригинал :72-81, :203 против TrackStatsCompute.cs:16-31); Tempo :83-132 против :37-86; LowPoseFrac :134-153 против :92-111; TurnsPerMin :155-185 против :117-147; ArmsUpFrac :187-202 против :153-168, идентично; DifficultyScale.cs и MetricLevel.cs совпадают дословно по коду (отличия только в комментариях-шапках).
5: подтверждено, файл существует, 85 строк кода, ровно 6 атрибутов [Fact] (строки 32, 44, 55, 69, 85, 96), [Theory] нет; usings только System, Collections.Generic, DanceLab.Core.Canonical, Xunit (строки 1-4), окон и потоков интерфейса нет; тесты зовут поверхность TrackStatsCompute.Compute (:30, :36, :65, :81) и TrackStats.TempoLagSec (:52), копии кода нет.
6: подтверждено, в оставшемся TrackStats.cs один using System и он нужен (ArgumentNullException :52,64; Math :55-56); константы используются (TrackStatsCompute.cs:43,124); Compute используется (TrackStatsTests.cs:40 и далее), Difficulty используется (DifficultyScaleTests.cs:36, tools/player_trial/PreGameChrome.Card.cs:450), свойства читает DifficultyScale.cs:54-57 и тесты. Мёртвого кода нет.
7: подтверждено, строка Core из C:/work/dancelab/.pm/out/c3/_main_test.out:20: «Passed!  - Failed: 0, Passed: 904, Skipped: 0, Total: 904 - DanceLab.Core.Tests.dll (net48)»; 663 + 241 = 904 сходится; также Capture 57 (:30), View 901 (:32), Voice 10 (:34), строки Failed! в файле отсутствуют, отказов 0.

Неверно или неточно:

1 (частично): «каждый не больше 200» неверно для исходного файла до задачи: git show d2ccf8d:src/DanceLab.Core/Canonical/TrackStats.cs даёт 218 строк кода тем же locfile.cjs. Это состояние до дробления (тот же размер 218 назван и в отчёте исполнителя, knowledge/status/reports/T111f8sb6-track-stats.md:8), но в формулировке пункта исходник фигурирует, поэтому отмечаю как неточность.

Пропущено: нет.

Полный прогон: сборку и тесты не запускал (запрет брифа); взят итог ведущего C:/work/dancelab/.pm/out/c3/_main_test.out, Core.Tests 904 passed / 0 failed, Capture 57 / 0, View 901 / 0, Voice 10 / 0, отказов 0.

## Отчёт критика, партия 65, часть sb8

Отчёт по брифу crit-sb8 (партия 65, часть sb8, BodyMeasures.cs разбит на сущности).

## Подтверждено

1: подтверждено. Числа из `node C:/work/dancelab/.pm/locfile.cjs` (строк кода): текущий src/DanceLab.Core/Profiles/BodyMeasures.cs 102, Point3.cs 15, MeasureGeometry.cs 36, PoseMeasures.cs 81, Point3Tests.cs 26, MeasureGeometryTests.cs 69, PoseMeasuresTests.cs 112, все меньше 200. Старая версия до дробления (git show d2ccf8d) 207 строк кода: превышение старого лимита и есть причина дробления, к новым файлам претензий нет.

3: подтверждено. В отчёте ведущего `C:/work/dancelab/.pm/out/c3/_mc_s16-bodymeasures.txt` в разделе "removed lines with no matching added line" 25 строк, каждую нашёл в новых файлах: 19 строк совпадают с точностью до переименований вызовов перенесённых членов (Of → MeasureGeometry.Of: 8 строк, PoseMeasures.cs:59-63, 73-74, 96, 99; Dist → MeasureGeometry.Dist и Mid → MeasureGeometry.Mid: 7 строк, PoseMeasures.cs:66-72; ElevationDeg → MeasureGeometry.ElevationDeg: 4 строки, PoseMeasures.cs:73-74, 96, 99; Invalid() → BodyMeasures.Invalid(): 2 строки, PoseMeasures.cs:45, 56; HeadTopM → BodyMeasures.HeadTopM: 1 строка, PoseMeasures.cs:65) и 6 строк совпадают с точностью до смены модификатора private → internal (сигнатуры Invalid, Dist, ElevationDeg, Of, Mid: BodyMeasures.cs:127, MeasureGeometry.cs:13, 22, 37, 42 и struct Point3: Point3.cs:7). Строк с отличающейся логикой: 0.

7: подтверждено. `C:/work/dancelab/.pm/out/c3/_main_test.out` (файл ASCII, 35 строк): строка 20 "Passed! - Failed: 0, Passed: 904, Skipped: 0, Total: 904, Duration: 3 s - DanceLab.Core.Tests.dll (net48)" (663 было + 241 новый = 904, сходится), строка 30 Capture 57, строка 32 View 901, строка 34 Voice 10, все Failed: 0, строка 35 "test exit 0". Сборку и тесты сам не запускал, запрет брифа.

2: подтверждено. Публичная поверхность BodyMeasures прежняя: const HeadTopM (старый файл строка 15, текущий BodyMeasures.cs:15), свойства HeightM, ShoulderM, HipM, ArmM, LegM, TorsoM, ShoulderElevDeg, IsValid (старый 18-39 = текущий 18-39), конструктор (старый 41 = текущий 41), static FromPose (58), static Median (121 → 64), static ArmElevationDeg (160 → 103), Mean (182 → 109): имена, сигнатуры, доступность совпадают. Не-public изменения в пределах допустимого: приватный вложенный struct Point3 (старый 253) стал отдельным internal (Point3.cs:7), Invalid стал internal (BodyMeasures.cs:127), тела FromPose/ArmElevationDeg заменены делегированием с прежними сигнатурами (BodyMeasures.cs:60, 105).

4: подтверждено, все пары "та же логика". FromPose: старый 58-118 против PoseMeasures.cs:17-77, порядок Find-вызовов, два блока проверок (null и Origin), порядок вычислений heightM/shoulderM/hipM/armM/legM/torsoM/elevationDeg 1:1, отличия только квалификация. ArmElevationDeg: старый 160-179 против PoseMeasures.cs:83-102, тернарники и условия те же. Dist (старый 219-225 = MeasureGeometry.cs:13-19), ElevationDeg (228-241 = 22-35), Of (243-246 = 37-40), Mid (248-251 = 42-45): тела слово в слово. Конструктор (41-52), Median (121-154 → 64-97), Mean (182-198 → 109-125), MedianOf (210-217 → 137-144), IsFinite (205-208 → 132-135): идентичны; Invalid (200-203 → 127-130): тело идентично, модификатор private → internal.

5: подтверждено. Файлы существуют; [Fact]: Point3Tests.cs 3 (строки 9, 17, 25), MeasureGeometryTests.cs 8 (11, 20, 28, 40, 49, 58, 67, 75), PoseMeasuresTests.cs 7 (38, 44, 61, 80, 99, 110, 127), в сумме ровно 18, [Theory] нет. Окон и потоков интерфейса нет (using только Xunit, System, System.Collections.Generic, DanceLab.Core.Profiles/Reconstruction; ни Application, ни Thread, ни Dispatcher). Размеры 26/69/112, меньше 200. Тесты обращаются к поверхности: MeasureGeometry.Dist/Mid/ElevationDeg/Of (MeasureGeometryTests.cs:17, 25, 33, 46, 55, 64, 72, 80), PoseMeasures.FromPose/ArmElevationDeg (PoseMeasuresTests.cs:41, 49, 68, 87, 104, 121, 130), Point3 и его X/Y/Z (Point3Tests.cs:12-14 и далее), ожидания заданы числами, копии логики в тестах нет.

6: подтверждено. В текущем BodyMeasures.cs все три using заняты (System: ArgumentNullException строка 113; System.Collections.Generic: IReadOnlyList 64, List 71-77; DanceLab.Core.Reconstruction: ReconstructedPose 58, 103). Неиспользуемых членов нет: HeadTopM используется (PoseMeasures.cs:65; ProfileTests.cs:90, 95; RitualDemoTests.cs:141; SceneHeightTests.cs:168), FromPose (RitualDemo.cs:67, RitualFrameAnalysis.cs:47, player_trial/MainWindow.Capture.cs:175), Median (BuildMatcher.cs:154, RitualMeasureSamples.cs:49, 62, 69), ArmElevationDeg (RitualFrameAnalysis.cs:48), Mean (ProfileTests.cs:159), IsValid и свойства (BuildMatcher.cs:102, 155, UserProfile.cs:116 и др.), Invalid (PoseMeasures.cs:45, 56), приватные IsFinite (строки 50-51) и MedianOf (90-96) используются внутри файла.

## Неверно или неточно

Нет. Единственная оговорка по чтению: строка пункта 7 впервые ищется grep-ом с шаблоном, содержащим "!", в Git Bash такой шаблон искажается, поэтому первый поиск дал пустой результат; перекодировка не понадобилась, файл ASCII, содержимое приведено выше.

## Пропущено

Нет: все семь пунктов проверены. Прогон build/test по запрету брифа не выполнял, верифицирован сохранённый итог ведущего.
