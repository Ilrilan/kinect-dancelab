# Второй контур, партия 80i

Дата: 25.12.2026. Копия: C:/work/dancelab-wt/c80i, HEAD 1f471cc4 (совпадает с брифом).
Числа коммитов: node C:/work/dancelab/.pm/commit_check.cjs, отчёты в C:/work/dancelab-wt/c80i/.pm/cc_коммит.txt и cc_коммит_split.txt.

## Задача 1, a51a36b6, T111f4k3b (голосовой старт карточки записи)

1: подтверждено. Новых файлов в tools/ нет; добавленный тест 0 -> 29 без звёздочки (cc_a51a36b6.txt:7). Звёздочка у MainWindow.Input.cs (471 -> 468) закрыта поздними задачами цепочки: locfile на HEAD даёт 135 (git log файла: in4 9dd09213, cl1 a514ce3e).
2: неверно. Числа до -> после отчёта совпали с таблицей скрипта по всем 10 изменённым файлам, дельта фактов 4 совпала (cc:19), но строк кода нового тестового файла: в отчёте 28, в таблице скрипта 29 (cc_a51a36b6.txt:7); locfile на HEAD: 29, файл после коммита не менялся (git log: один коммит).
3: подтверждено. cc_a51a36b6.txt:21 «wsonly 0».
4: не применимо. Переноса типов в задаче нет: word-for-word check not run, new types 0 (cc_a51a36b6.txt:23); строк MISSING нет.
5: не применимо. Новых типов нет (cc_a51a36b6.txt:23).
6: подтверждено. Правка одной строки WindowCommandInput.cs: диф коммита меняет одну строку, .pm/wci_a51.cs:118 добавлен шестой аргумент (лямбда: stage == Stage.PreGame и CurrentScreen == PreGameScreen.Record). Необязательный делегат: .pm/vi_a51.cs:45 (Func<bool>? onRecordCard = null) и :51 (onRecordCard ?? (() => false)). Снятый мёртвый член CardSeq: в родителе .pm/rcs_parent.cs:66-68 свойство internal string CardSeq => cardSeq с доком, в коммите удалено вместе с читателем StartFromCard; остался только живой строчный forwarder cardSeq (.pm/rcs_a51.cs:47, его читает LoadCardRecord, родитель :93-94); RecordCardFeature.CardSeq не тронута (grep -w CardSeq на коммите: RecordCardFeature.cs 2 вхождения, MainWindow.Flow.Record.cs 1). Размер 468 в разборе ведущего совпал с таблицей (cc:15).
7: не применимо. Новых типов нет; добавленный тест .pm/mwfvcs_a51.cs это 1 факт проводки окна (строка flow Press Record.Start Voice), не тест нового типа.

## Задача 2, 32d87179, T111f8lg1 (DuoLoginStateView)

1: не подтверждено. Новые файлы без звёздочки (cc_32d87179.txt:7-8), но звёздочка исходного PreGameChrome.Login.cs (659 -> 496) не закрыта: locfile на HEAD даёт 222, больше 200 (после lg1 файл правили lg2 418b9dd0 и pg5b 1f471cc4, до нормы не довели). Звёздочка PreGameChrome.cs (370 -> 370) закрыта: на HEAD 172.
2: подтверждено. Числа отчёта совпали с таблицей: Login.cs 659 -> 496, DuoLoginStateView 197, тест 97 (cc:9-10), факты 0 -> 4, дельта 4 (cc:12).
3: подтверждено. cc_32d87179.txt:14 «wsonly 0».
4: подтверждено. MISSING 35, все классифицированы: (а) 13, (б) 11, (в) 0, (г) 11; необъяснённых нет (перечень в секции «Классификация»).
5: подтверждено. cc_32d87179.txt:17 «DuoLoginStateView: unique».
6: подтверждено, кроме двух процессных пунктов. Переходники без static: .pm/cc_32d87179_split.txt:69 (private void BuildDuoSideRow(...) => DuoLoginStateView.BuildDuoSideRow(...);) и :71 (private Border MakeDuoBar() => DuoLoginStateView.MakeDuoBar();), в типе internal static (:100, :105). Вызов делегатом не менялся: строка 609 PreGameChrome.cs на коммите: loginDuoPanelView = new LoginDuoPanelView(loginState, BuildDuoSideRow, MakeDuoBar);. leaderCount и leaderCaption открыты: split:83-84 internal с пометкой. Не подтвердил: «первая сборка была красной по трём ошибкам» и «база копии 2448 сходится по атрибутам»: история сборок и чужая копия по коду коммита не проверяются.
7: подтверждено. DuoLoginStateViewTests: 4 факта (cc:7, в коридоре 3-8), 97 строк кода, меньше 200; факты идут через публичную поверхность держателя к типу: .pm/dlsvt_32d.cs:57-124 зовут SetLoginDuo, SetRitualDuo, LoginDuoMode, LoginDuoLeftLine, LoginDuoRowsBounds, LoginDuoLeftSoloButton.

## Задача 3, 6b4563db, T111f8pg5a (таблицы, RecordCard, пересылки полосы)

1: подтверждено. Новые файлы без звёздочки (cc_6b4563db.txt:7-8, 22); звёздочка PreGameChrome.cs (370 -> 297) закрыта поздней задачей цепочки pg5b: locfile на HEAD 172.
2: подтверждено. Таблица отчёта совпала со скриптом: PreGameChrome.cs 370 -> 297, PreGameTargetTables 20, RecordsLibrary 97 -> 105, SceneParamsFontFit 41 -> 55, тесты 43 и 39 (cc:21-25); дельта 8 = 5 + 3 (cc:27); View 2450 -> 2458 (cc:2).
3: подтверждено. cc_6b4563db.txt:29 «wsonly 0».
4: подтверждено. MISSING 63, все классифицированы: (а) 6, (б) 2, (в) 21, (г) 34; необъяснённых нет (перечень в секции «Классификация»). Проверки класса (в) на коммите: voiceLevelTrack 0 вхождений; sceneParamsView 1 вхождение, строка комментария о снятии (split surplus:67); FindBandButton в FlowSceneParamsHeightButtonsTests это свой хелпер (.pm/fsph_6b4.cs:76, private static Button? FindBandButton(DependencyObject root, string title)), в SceneParamsHeightScreenTests.HeightSteps аналогично; PlaceCardsRow в RecordsCardFactory.cs:19 это строка комментария; живые совпадения девяти полосных имён это читатели band.X и члены Band/BandFrame/ContentRows (однофамильцы).
5: подтверждено. cc_6b4563db.txt:32 «PreGameTargetTables: unique». RecordCard перенесён в существующий RecordsLibrary.cs (тело на коммите: grep GenreCode и RecordEntry> Takes: 3 вхождения), ApplyTableFonts в SceneParamsFontFit.cs (2 вхождения).
6: подтверждено, кроме одного процессного пункта. Вызов без присваивания: split surplus:67 (new SceneParamsView(sceneParamsTable);). voiceLevelTrack снят: grep 0. Дубль константы снят из главного файла (split missing:13), в таблицах internal const (surplus:74). stubTitle оставлен с читателем: grep -w: Navigation.cs 1, PreGameChrome.cs 1, ScreenTitles.cs 4. MakeStars и FormatDuration мёртвые в Card.cs: grep -w по 1 вхождению (только определение), остальные совпадения в RecordCardStars.cs и его тестах (другой тип). Устаревшие комментарии: в PreGameChrome.cs на коммите 2 вхождения UseBandFrame и 6 вхождений ApplyBandFrameMetrics; код один (.pm/pgc_6b4.cs:654, band.ApplyBandFrameMetrics();), строки 456, 463, 475, 636, 730 комментарии. Не подтвердил: «первый прогон дал один отказ, исправлен до отчёта»: история прогонов по коду не проверяется.
7: подтверждено. PreGameTargetTablesTests: 5 фактов, 43 строки, через PreGameTargetTables.X (.pm/pgtt_6b4.cs:16-49); RecordCardTests: 3 факта, 39 строк, через new RecordCard() (.pm/rct_6b4.cs:15-43).

## Задача 4, b2e9e616, T111f8in3 (WindowGestureTick, WindowVoiceRoute, WindowFlowActions)

1: не подтверждено. Новые файлы без звёздочки (cc_b2e9e616.txt:12-14). MainWindow.Input.cs (468 -> 224) доведён поздними задачами цепочки до 135 на HEAD (git log: in4 9dd09213, cl1 a514ce3e), но звёздочка MainWindow.cs (467 -> 467) не закрыта: на HEAD 399, больше 200.
2: подтверждено. Таблица отчёта совпала: MainWindow.Input.cs 468 -> 224, новые файлы 77/107/97, MainWindow.cs 467 -> 467, Play 154, Media 69, Views 85 без изменений (cc:7-14); дельта 0 (cc:16); View 2454 (cc:2); числа разбора ведущего (107, 97, 77, 224) совпали.
3: подтверждено. cc_b2e9e616.txt:18 «wsonly 0».
4: подтверждено. MISSING 16, все классифицированы: (а) 5, (б) 4, (в) 0, (г) 7; необъяснённых нет (перечень в секции «Классификация»).
5: подтверждено. cc_b2e9e616.txt:21-23: WindowFlowActions, WindowGestureTick, WindowVoiceRoute, у каждого «unique».
6: подтверждено, с уточнением. Состояние тика осталось полями окна: split surplus:54-55 gestureScreen и gestureFitsNote остались полями части ввода (internal с пометкой), тела зовут WindowGestureTick.Update(this) (surplus:34-35). Реализации поверхностей не тронуты: среди 16 строк MISSING их нет. Уточнение к разбивке ведущего: фактически 5 заголовков-переходников, 4 строки статических членов окна, 2 вызова StepSpeedVoice, 5 строк со сменой доступности (у ведущего «шесть заголовков» и «три строки с открытой доступностью»); сумма 16 сходится, все строки объяснены. Пункты «dead_fwd2 unused 0» и расход токенов по коду коммита не проверяются.
7: не подтверждено. Три новых типа, новых тестовых файлов в коммите нет (cc_b2e9e616.txt:6-14, под tests/ добавленных строк нет). Отчёт задачи ссылается на пункт частного брифа «тестов с новыми фактами не требуется», но требование чек-листа «новый тест каждого нового типа» коммитом не выполнено.

## Классификация строк MISSING

Задача 2 (32d87179, источник PreGameChrome.Login.cs, 35 строк).
(а) 13: UpdateLogin, UpdateLoginState, MakeCommandButton, loginHeading, loginNote, loginProgress, loginButtons, duoLeftLine, duoRightLine, leaderCount, leaderCaption (private -> internal, 11 строк); BuildDuoSideRow и MakeDuoBar (static снят у пересылок, 2 строки).
(б) 11: LoginDuoPlayButton, LoginDuoLeftSoloButton, LoginDuoMode, LoginDuoConfirmOffer, «if (!duoLoginOn)», два «host.Children.Add», «if (CurrentScreen ... !duoLoginOn)», «if (duoLoginOn)», строка ключа var key с duoJoinOffer, «if (duoJoinOffer && !remeasureMode)»: все читатели duoLoginOn/duoJoinOffer переведены на duoLoginView.LoginOn / duoLoginView.JoinOffer, префикс host. снят.
(в) 0.
(г) 11: квалификация вложенного перечисления DuoSlotButtons -> PreGameChrome.DuoSlotButtons (9 строк: два присваивания полей, две пары Visibility-строк, row.Margin, if Confirm, else if Choose, объявления полей duoLeftButtons и duoRightButtons, заголовок RebuildDuoExtraRow с параметром) в DuoLoginStateView.cs; UpdateLoginDuo: тело переехало в тип, осталась пересылка «private void UpdateLoginDuo() => duoLoginView.UpdateLoginDuo();» (split surplus:68).

Задача 3 (6b4563db, источник PreGameChrome.cs, 63 строки).
(а) 6: поле band (private -> internal с пометкой), DiagonalSteps, SceneSetupTargetFractions, RecordSpeedSteps, TutorialColumnGapFrac (internal static в PreGameTargetTables), класс RecordCard (private nested -> internal тип верхнего уровня в RecordsLibrary.cs).
(б) 2: var area = band.FrameAreaSize(); и band.ApplyBandFrameMetrics(); в UpdateGridMetrics (split surplus:68-69).
(в) 21: мёртвое поле sceneParamsView (объявление и присваивание), мёртвое voiceLevelTrack, снятая пересылка FindBandButton с телом, девять пересылок полосы с телами band.X (18 строк: UseBandFrame, ApplyBandFrameMetrics, SetBand, SetBandButtons, PlaceCardsRow, SetContentRow, PlaceContentRowItems, FrameAreaSize, у каждой заголовок и тело).
(г) 34: тело RecordCard переехало в RecordsLibrary.cs (5 строк: GenreCode, Full, Advanced, TypeNo, Takes; файл вне списка сверки); ApplyTableFonts переехал в SceneParamsFontFit.cs (7 строк кода; файл вне списка сверки); 22 скобочные строки тел снятых пересылок и переехавших методов.

Задача 4 (b2e9e616, источник MainWindow.Input.cs, 16 строк).
(а) 5: UpdateEdgePager, NearestPoseForGestures, voiceGate, gestureScreen, gestureFitsNote (private -> internal с пометкой).
(б) 4: VoiceQuestionStep, NoGestureTargets, GestureSceneMissingText в двух строках (квалификация MainWindow. в телах, переехавших в статические типы; split surplus:61-64).
(в) 0.
(г) 7: заголовки пяти методов, ставших пересылками с прежней доступностью internal (UpdateGestures -> WindowGestureTick.Update(this); RegisterFlowActions -> RegisterActions(this); RegisterFlowGuards -> RegisterGuards(this); OnVoiceCommand и LegacyVoiceCommand -> WindowVoiceRoute); два вызова StepSpeedVoice(-1) и StepSpeedVoice(1), адаптированные к сигнатуре StepSpeedVoice(window, direction) (split surplus:68-69).

## Сторонние находки

- В разборе ведущего T111f8lg1 названо 33 строки сверки строк, скрипт критика даёт missing 35: разные скрипты, на вердикты не влияет.
- В T111f4k3b строк кода нового тестового файла в отчёте исполнителя 28, фактически 29.

## Независимый прогон

bash /c/work/dancelab/.pm/copy_check.sh c80i t80i: числа дописываются ниже после прогона.
build exit 0, test exit 0, ошибок сборки 0 (первая строка вывода: 0). Четыре строки Passed!:
- DanceLab.Core.Tests: Passed 1085, Skipped 2, Total 1087 (ожидание: 1085 всего, 2 пропуска): совпало.
- DanceLab.Capture.Tests: Passed 93, Total 93 (ожидание 93): совпало.
- DanceLab.Voice.Tests: Passed 22, Skipped 1, Total 23 (ожидание: 22 всего, 1 пропуск): совпало.
- DanceLab.View.Tests: Passed 2475, Total 2475 (ожидание 2475): совпало.
Отказов 0. Все числа совпали с ожиданием брифа.

## Итог

Подтверждено: 21 пункт (1.1, 1.3, 1.6; 2.2, 2.3, 2.4, 2.5, 2.6, 2.7; 3.1, 3.2, 3.3, 3.4, 3.5, 3.6, 3.7; 4.2, 4.3, 4.4, 4.5, 4.6).
Неверно: 1 (1.2: строк кода нового тестового файла в отчёте 28, фактически 29).
Не подтверждено: 3 (2.1: звёздочка PreGameChrome.Login.cs, на HEAD 222 больше 200; 4.1: звёздочка MainWindow.cs, на HEAD 399 больше 200; 4.7: у трёх новых типов нет новых тестов в коммите).
Не применимо: 3 (1.4, 1.5, 1.7: в задаче 1 новых типов нет).
Пропущено: нет. Процессные подпункты внутри пунктов 2.6, 3.6, 4.6 по коду коммита не проверяемы, перечислены в строках этих пунктов.


## Разбор ведущего (20:43 мск)

Отчёт критика прочитан целиком. Независимый прогон в копии партии зелёный: Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск), View 2475, отказов 0. Дефектов кода не найдено. По неверным и неподтверждённым пунктам:

- 1.2 (k3b): размер нового тестового файла в отчёте исполнителя 28 строк кода, фактически 29. Неточность старого отчёта, записана в список неточностей итогового отчёта.
- 2.1 (lg1): звёздочка части входа PreGameChrome.Login.cs на базе партии 222 строки кода. Закрыта после базы партии задачей T111f8lg3 (коммит 4212cb42, 159 строк кода). Звёздочка PreGameChrome.cs закрыта задачей T111f8pg5b (172).
- 4.1 (in3): звёздочка главного окна не закрыта нормой, на главной ветке 399 строк кода. Известное открытое состояние: цепочка держателей T111f8mw5-mw10 доводит окно до нормы (решение ведущего 20:11 мск). Звёздочка MainWindow.Input.cs закрыта задачей T111f8in4 (135).
- 2.6, 3.6 (lg1, pg5a): процессные подпункты (первая сборка красная, сходимость числа тестов вида с другой копией, первый прогон с одним отказом) по коду коммита не проверяются. Верно: история сборок и прогонов доказывается журналами исполнителя, а не коммитом.
- 4.6 (in3): уточнение критика к разбивке ведущего (пять заголовков-переходников, четыре строки статических членов, два вызова StepSpeedVoice, пять строк со сменой доступности вместо «шести заголовков и трёх строк») принято: сумма 16 строк сходится, все строки объяснены.
- 4.7 (in3): у трёх новых типов нет новых тестов. Принятое отклонение: частный бриф освободил от новых фактов (типам нужно настоящее окно), их поведение гоняют регрессии окна в основной папке после слияния волны.
- Сторонняя находка (33 строки сверки в разборе ведущего против 35 у скрипта критика для lg1): разные инструменты подсчёта, на вердикты не влияет.

Расход критика: 52 вызова, около 2,58 миллиона токенов.

Вывод: партия 80i принята, исправлений кода не требуется.
