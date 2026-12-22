# Критик, партия 29: вторая волна выносов из AttemptFeature.cs — T111f8w (AttemptPlayback, управление воспроизведением)

Коммит основной ветки: 80e4096 (T111f8w: семь методов `PlayOrResume`, `SetPauseMenu`, `SetPauseMenuCore`, `ResumeFromPause`, `TogglePlay`, `UpdatePlayButton`, `FinishPlayback` вынесены в класс `AttemptPlayback` с контрактом `IPlaybackOwner`, который реализует фича). Копия критика `C:\work\dancelab-wt\crit29` на e772666; чек-лист ведущего — 14 пунктов, задание лежало файлом `.pm/task.md` в копии критика.

Прогоны с окном у ведущего (основная папка): прогон 81 на 80e4096 (22.12.2026, около 07:36–07:44 мск): сборка 0 ошибок, 0 предупреждений; тесты: Core 581, View 748, Capture 57, Voice 10, не пройдено 0; четыре прогона с окном: duo 124 проверки, отказов 0; ui 189, отказов 0; catalog 40, отказов 0; pregame 724, отказов 0; строк журнала хода 145, расхождений 0; итог OK.

Разбор замечаний ведущим (22.12.2026, 08:01 мск). Все 14 пунктов подтверждены, замечаний к коду нет. Уточнения критика к числам чек-листа ведущего: разбиение 179 удалённых строк кода по точному сравнению — 114 дословно, 63 после таблицы замен, 2 ожидаемые несовпавшие (строка класса и подпись `SetPauseMenuCore`); числа 131 и 46 в первом контуре ведущего дал счётчик с мультимножеством строк (часть строк с целями замен совпала «как есть» с такими же строками в других местах), в сообщении коммита 80e4096 они остались прежними, коммит не переписывается; поля и конструктор `AttemptPlayback` — 18 строк кода, а не около 10. Незакрытое: размер `AttemptPlayback.cs` 235 строк кода при норме 150–200: контракт `IPlaybackOwner` переезжает в свой файл задачей T111f8x1 (станет около 211), остальное снимается на T111f3c2 и T111f8ae; до того файл записан временным исключением с этим ответом (спека trial-architecture, строка T111f8t–T111f8x). Вердикт ведущего: задача принята.

## Отчёт критика, партия 29 — T111f8w, копия C:\work\dancelab-wt\crit29 на e772666

## Подтверждено

1: подтверждено — `git diff --numstat 77f9fcc 80e4096`: ровно 4 файла — отчёт 62/0, AttemptPlaybackTests.cs 181/0, AttemptPlayback.cs 347/0, AttemptFeature.cs 53/214.
3: подтверждено — 63 строки совпали только после таблицы (замены: flag paused=12, call StepTo(=7, flag countdownRemaining=4, flag stopPoseRollback=4, member media2Ok=4, member viewCount=4, call ClosePauseCameraScreensCore(=4, flag finalShown=3, member mediaOk=3, member musicEnded=3, member musicTailClock=3, member speedSoundFile=3, call ClockSeconds(=3, flag startGate=2, call RestartDiag(=2, flag resumeCountdown=2, flag previewMode=2, flag finalDurationSec=2, остальные по 1, host.MenuHintText=1); спец-строка `StepTo(RestartFromZeroCore())` — 2 замены (AttemptPlayback.cs:240); своих групп и game/media/Math/TimeSpan/CultureInfo/PlaySteps — без замен; дословных строк с целями замен: 0; комментарии 13/13 дословно, XML 7 методов в playback идентичны старым.
4: подтверждено — 24 члена контракта (AttemptPlayback.cs:19-68), все употреблены (min 1, StepTo=7), `owner.X` вне контракта 0, без употреблений 0.
5: подтверждено — 24 строки явной реализации (AttemptFeature.cs:1323-1346), все цели существуют «до» и «после» без изменений (mediaOk→host.MediaOk и т.д., AttemptFeature.cs:60-142), MenuHintText→host.MenuHintText, RestartFromZeroCore(bool viaStartGate)=>RestartFromZeroCore(viaStartGate), цепочки двухступенчатые сходятся.
6: подтверждено — 7 пересылок одной строкой `=> playback.<Имя>(аргументы)` с прежними сигнатурами; SetPauseMenuCore private→internal; XML прежние + фраза «Тело — в AttemptPlayback (T111f8w)» (в 5 случаях `</summary>` перенесён на строку фразы, текст сохранён); прочих изменений нет — удаления в диапазоне old 605-849 + строка класса old:30, все 53 добавленные строки классифицированы.
7: подтверждено — реализации IAttemptHost в MainWindow.Play.cs:229-271 читают/пишут простые поля окна (MainWindow.cs:250-252, 266, 281, 304, 800, 911-912, 940, 947, 955); ClockSeconds() (MainWindow.Startup.cs:914-938) пишет только lastVideoSeconds (поле окна), вызовов вида нет; MenuHintText → preGame.MenuHintText = GestureHints.GestureHintPause (константа, записей нет, PreGameChrome.Menu.cs:37).
8: подтверждено — поле AttemptFeature.cs:163, создание :213 после запоминания переданного (:188-212); конструктор AttemptPlayback (AttemptPlayback.cs:84-95) — только присваивания, вызовов owner/game нет.
9: подтверждено — 8 [Fact], 0 [Theory], отражений 0, STA через StaRunner, RecordingOwner реализует 24 члена, носители null! и journal null, носители не трогаются (охраны MediaOk=false либо Paused). Факты: UpdatePlayButton_ReflectsPaused, SetPauseMenuCore_SetsFlagHintAndView, SetPauseMenu_StepsViaOwner, TogglePlay_Guards_Quiet, PlayOrResume_RoutesByState, ResumeFromPause_WithoutRollback_IsQuiet, FinishPlayback_InPreview_EndsPreviewOnly, FinishPlayback_OnPause_WritesFinalViaOwner.
10: подтверждено — AttemptFeature.cs 878 после / 1023 до; AttemptPlayback.cs 235; AttemptPlaybackTests.cs 150.
12: подтверждено — build: ошибок 0, предупреждений 0; тесты: Core 581 (579+2 skipped), View 748, Capture 57, Voice 10 (9+1 skipped), не пройдено 0, EXIT=0.
13: подтверждено — все 4 файла: CRLF (bareLF=0, bareCR=0), BOM нет, UTF-8 валиден, заканчиваются переводом строки.
14: подтверждено — числа отчёта сходятся: 114/63 совпали с моим скриптом; 178 = регион seven методов (old 601-850) без строки класса, у меня 179 с ней; «1 несовпавшая» = SetPauseMenuCore внутри региона, вторая (строка класса) вне региона; baseline dad9ad8 ≡ 77f9fcc по tools/ и tests/ (git diff пуст); сборка/тесты/числа строк отчёта = моим прогонам; честно отмечен перерасход 235>200.

11: известно, данные ведущего: AttemptPlayback.cs — 235 строк кода при норме 150-200 (раздел «Размеры и размещение» спеки); решение записано: контракт IPlaybackOwner переезжает в свой файл следующей задачей, блоки носителей склеиваются позже.

## Неверно или неточно

2: ожидание ведущего «131 дословно / 46 после таблицы» не подтвердилось: фактически 114 дословно / 63 после таблицы / 2 несовпадения (скрипт против `git show 77f9fcc:tools/player_trial/Features/AttemptFeature.cs`; точное сравнение без крайних пробелов). Сумма 179 и оба ожидаемых несовпадения сходятся (old:30 строка класса с `, IPlaybackOwner`, old:632 `private void SetPauseMenuCore(bool open)`); расхождение 131↔114 = 17 строк: при точном сравнении ни одна из 63 табличных строк дословной быть не может (0 дословных строк содержат цели замен), конкретные 17 из скрипта ведущего назвать нельзя — их нет в моих данных; мои числа совпадают с числами исполнителя (114/63).
10: «поля и конструктор около 10» — фактически 18 строк кода (поля 6, AttemptPlayback.cs:76-81; конструктор 12, :84-95); «контракт 24» — это 24 строки членов, весь блок интерфейса 27 (с объявлением и закрывающей скобкой).
7 (уточнение, поведение корректно): ClockSeconds() читает startGate не как поле окна, а через read-only цепочку MainWindow.Play.cs:64 `startGate => attemptFeature.StartGate` → AttemptFeature.cs:156 → state.StartGate (только чтение); MusicTailClock — адаптер AttemptClockForward (MainWindow.Play.cs:148-157) над StopwatchLike окна; записей чужого состояния и вызовов вида нет.

## Пропущено

Нет — все 14 пунктов выполнены.

Промежуточные материалы: `C:\work\dancelab-wt\crit29\.pm\` (progress.md, item2_summary.txt, item3_posttable.txt, chain_targets.txt, usage.txt, build.log, test.log).
