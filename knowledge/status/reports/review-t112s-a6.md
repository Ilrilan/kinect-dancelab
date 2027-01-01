# Ревью T112s-a6: устройство часов, часть A (коммит f233731e)

Копия C:/work/dancelab-wt/t112sa6, HEAD = f233731e, отслеживаемых изменений в рабочем дереве нет.
Вердикт: блокирующего нет. Поведение в продукции не меняется, все чтения части A идут через устройство, лимит 200 строк выдержан. Шесть замечаний уровня «стоит поправить»: три новых параметра часов никем не передаются, два комментария обещают больше сделанного, интервалы считаются показаниями разных устройств, тест с подставными часами покрывает одно место из 21.

Блокирует

1. Пусто.

Стоит поправить

1. Три новых параметра часов мертвы: их не передаёт ни один вызов в продукции и тестах.
   Объявления: tools/player/Attempt/HudTexts.cs:76 `..., BodyCalibration calibration, IClock? clock = null)`; tools/player/Attempt/RestartMedia.cs:17 `..., bool stoppedAtZero, IClock? clock = null)`; tools/player/Attempt/UserBodyStep.cs:35 `out CanonicalFrame? userFrame, IClock? clock = null)`.
   Вызовы: tools/player/Features/AttemptHudOps.cs:127 `HudTexts.LegLine(inv, opts.NoSensor || session == null, seen, soloBody.Calibration);` (в том же классе есть Clock, строка 52, но до LegLine он не доходит); tools/player/Attempt/AttemptRestart.cs:263 `RestartMedia.FromZero(owner, media, media2, speedMedia, stoppedAtZero);`; вызов UserBodyStep.Step в tools/player/Features/AttemptLiveRun.cs:174 не менялся (в файле только хэнки @@ -53,6 +53,9 @@ и @@ -148,7 +151,7 @@); тесты tests/DanceLab.View.Tests/HudTextsTests.cs:132-159, RestartMediaTests.cs:43-142, UserBodyStepTests.cs:71 и :177 часов не передают.
   Итог: для 4 чтений из 21 (HudTexts.cs:90, UserBodyStep.cs:51, RestartMedia.cs:69 и :87) подставить часы снаружи нельзя, параметр только добавлен. Либо передать Clock из вызывающих (AttemptRestart тогда нужен свой источник), либо убрать параметры.

2. Комментарии нового файла утверждают то, что станет правдой только после части B.
   tools/player/Clock.cs:5 `// свои часы. Прямых чтений DateTime.UtcNow/DateTime.Now в рабочих классах больше нет.` и tools/player/Clock.cs:19 `/// <summary>Рабочая реализация часов: читает DateTime.UtcNow. Единственное место продукта`.
   Факт (grep `DateTime\.(UtcNow|Now|Today|Offset)\b` по tools/player вне Regression): tools/player/TrackClock.cs:87 `var now = DateTime.UtcNow;`, tools/player/Features/HistoryFeature.cs:251 `DateTime.UtcNow, host.Opts.Seq, style, level, typeNo, title,`, tools/player/Features/NextUpAdvisor.cs:53 `DateTime.Now);`, ещё около 17 файлов части B.

3. Комментарий у часов окна обещает раздачу времени фичам и службам, которой нет.
   tools/player/MainWindow.Journal.cs:37-38 `/// <summary>Устройство часов окна (T112s-a6, D2): единый источник всемирного времени` / `/// для фич и служб; по умолчанию рабочие часы, тесты подставляют свои.</summary>`.
   Факт: в коммите 12 отдельных свойств `internal IClock Clock { get; set; } = SystemClock.Instance;` (AttemptHudOps.cs:52, AttemptLiveRun.cs:57, AttemptSessionWatchdog.cs:31, AttemptStartGateOps.cs, AttemptStopPoseOps.cs, CaptureGestureTracker.cs, LoginEntryStep.cs, LoginFeature.cs, SensorSessionController.cs, SpeedSoundController.cs, MainWindow.Journal.cs:39, VoicePhraseWindow.cs); окно своё Clock использует только само (MainWindow.Journal.cs:109), ни один класс чужие часы не получает. Комментарий надо сузить до «часы строки gap».

4. Интервалы считаются показаниями разных устройств, что противоречит собственному правилу устройства (tools/player/Clock.cs:14 `/// <summary>Устройство часов (T112s-a6, D2): одно свойство всемирного времени, только` ... строка 16 `/// чтение. Интервалы и дедлайны считаются разностью показаний одних и тех же часов.</summary>`).
   Пары «запись в одном устройстве, чтение в другом»: tools/player/Features/SensorSessionController.cs:185 `created.Source.FrameReceived += t => host.LastSensorFrameUtc = Clock.UtcNow;` читается tools/player/MainWindow.Journal.cs:109 `var nowUtc = Clock.UtcNow;`; tools/player/Features/AttemptLiveRun.cs:154 `lastUserSeen = Clock.UtcNow;` читается tools/player/Features/AttemptHudOps.cs:85 `var seen = lastUserSeen.HasValue && (Clock.UtcNow - lastUserSeen.Value).TotalSeconds <= 1.0;`; tools/player/Attempt/RestartMedia.cs:87 `owner.SpeedSoundAppliedUtc = now;` читается tools/player/Features/SpeedSoundController.cs:97 `&& (Clock.UtcNow - host.SpeedSoundAppliedUtc).TotalSeconds > SpeedSoundOpenTimeoutSec)`.
   В продукции все устройства равны SystemClock.Instance, значения те же. В тесте, подставившем часы только окну или только одной фиче, интервал станет бессмысленным. Для таких пар нужен один разделяемый экземпляр.

5. Тест с подставными часами покрывает одно место из 21.
   tests/DanceLab.View.Tests/ClockTests.cs:41-52 `VoicePhraseWindow_FakeClock_Interval` проверяет чтение из подставных часов надёжно (фиксированный момент 2027-01-01 12:00 UTC: при чтении системного времени упал бы первый или последний Assert). Для остальных 20 чтений (сторож AttemptSessionWatchdog.cs:73-74, таймаут SpeedSoundController.cs:87/:97/:104, dt ритуала LoginEntryStep.cs:160, ворота AttemptStartGateOps.cs:113, поза остановки AttemptStopPoseOps.cs:106, строка gap MainWindow.Journal.cs:109, тики CaptureGestureTracker.cs:68 и остальные) теста с подставными часами нет; у трёх статических шагов он невозможен, пока не закрыт пункт 1.

6. Помощник LocalStamp добавлен без единого потребителя в продукции.
   tools/player/Clock.cs:36-50; grep `LocalStamp\.` по tools/player и tests даёт только tests/DanceLab.View.Tests/ClockTests.cs:57 и :60. Часть A целиком состояла из UTC-чтений, мест локального времени в ней не было. Тест ClockTests.cs:56-61 сравнивает помощник с той же формулой (`utc.ToLocalTime()`), то есть с самим собой. Если это задел части B (SessionJournal.cs:69, SessionRecorder.cs:41, RegressionLog.cs:49), это стоит сказать в комментарии файла прямо.

Заметки

1. В списке брифа 21 чтение, а не 22 (1+1+2+2+1+1+1+1+3+1+1+1+2+1+1+1); по диффу заменено 21 в 16 файлах, все места списка закрыты. В отчёте исполнителя записано «22 вхождения, 15 файлов», расходятся оба числа (по stat 16 тронутых файлов плюс новый Clock.cs).

2. tools/player/Attempt/RestartMedia.cs:19 `var now = (clock ?? SystemClock.Instance).UtcNow;` одно показание идёт и в :69 `owner.RestartClockGuardUtc = now;`, и в :87 `owner.SpeedSoundAppliedUtc = now;`. Раньше второе бралось после закрытия и переоткрытия носителей; теперь на длительность переоткрытия раньше. Для окон 2 с и 3 с несущественно, решение помечено комментарием.

3. tools/player/GhostUserAnchor.cs:23 `internal Func<DateTime> UtcNow { get; set; } = () => SystemClock.Instance.UtcNow;` источник времени один, дубля чтения нет, но рядом с IClock остался второй механизм подстановки (делегат). Довести до IClock или осознанно оставить.

4. В tests/DanceLab.View.Tests уже есть три подкладки с именем FakeClock (GestureControllerJournalTests.cs:56, GhostCanvasAnchorResetTests.Helpers.cs:65, SessionJournalTests.Helpers.cs:16), ни одна не реализует IClock; новая (ClockTests.cs:13) четвёртая. К части B имеет смысл одна общая подкладка IClock.

5. tools/player/Regression/CaptureRunRegression.cs:151 `var idleSec = (DateTime.UtcNow.Ticks - window.tracker.captureLastFrameTicks) / 1e7;` читает системное время против тиков, записанных через Clock (CaptureGestureTracker.cs:68). Согласовано, пока у трекера умолчание; Regression не тронут, как и требуется.

Ответы по вопросам 1-6

1. Да. Во всех 16 файлах части A grep `DateTime\.(UtcNow|Now|Today|Offset)\b` даёт ноль; единственное прямое чтение в них tools/player/Clock.cs:31 `public DateTime UtcNow => DateTime.UtcNow;`, это реализация устройства. Файлы части B (HistoryFeature.cs, TrackClock.cs, NextUpAdvisor.cs, PreviewFlow.cs, ProfilesFeature.cs и другие) в stat коммита отсутствуют, их чтения на месте.
2. Да, с оговорками пунктов 3, 4 и 6. tools/player/Clock.cs:13-17 `internal interface IClock` с единственным свойством `DateTime UtcNow { get; }`; tools/player/Clock.cs:25 `internal static readonly SystemClock Instance = new SystemClock();`, конструктор приватный, статического изменяемого поля нет; умолчания в хвостовых параметрах и свойствах; помощник местных штампов один (LocalStamp). Второго источника времени коммит не добавляет (оговорка о Func в GhostUserAnchor в заметке 3).
3. Да. В каждом месте тип времени, единицы и условия прежние: везде было и осталось всемирное время, секунды и тики те же, пороги те же (AttemptSessionWatchdog.cs:73-74 читает часы дважды, как раньше). Локального времени в части A не было, помощник не потребовался. Единственное отличие в порядке показаний описано в заметке 2. GhostUserAnchor.cs:23 читает SystemClock.Instance, без дубля.
4. По диффу: да, сборкой не подтверждено. Сигнатуры расширены только хвостовыми необязательными параметрами, существующие вызовы не менялись, новых using и зависимостей нет. Но три параметра часов никем не используются (пункт 1).
5. Частично. Нового только tests/DanceLab.View.Tests/ClockTests.cs (63 строки, 3 теста); старые тесты не тронуты (в stat это единственный файл tests, удалений в тестах 0), ничего не отключено (без Skip и pragma). Тест часов проверяет чтение из подставных часов для одного места, VoicePhraseWindow (пункт 5).
6. Да. `node tools/code_size/code_size.ts 200` из корня копии: `files: 1859; over 200 code lines: 0; 151-200: 247; total code lines: 154229`. В stat 18 файлов, только tools/player (без Regression) и tests/DanceLab.View.Tests; src не тронут; commit-msg*.txt и прочего мусора нет.

Не подтверждено

1. Сборка и прогон тестов: не запускал (правила ревьюера и бриф). Отчёт исполнителя C:/work/dancelab-wt/t112sa6/knowledge/status/reports/T112s-a6.md в статусе «в работе», результатов прогона в нём нет. TreatWarningsAsErrors и Nullable оценены только по диффу на глаз.
2. Тела тестов HudTextsTests.cs:132-159, RestartMediaTests.cs:43-142, UserBodyStepTests.cs:71 и :177 и файл tools/player/Attempt/AttemptRestart.cs вне диффа, не читал; вывод «часы не передаются» сделан по grep и по отсутствию этих строк в диффе.
3. Точное число свойств Clock и строки в AttemptStartGateOps.cs, AttemptStopPoseOps.cs, CaptureGestureTracker.cs, LoginEntryStep.cs, LoginFeature.cs, SensorSessionController.cs, SpeedSoundController.cs, VoicePhraseWindow.cs не сверял: по одному свойству на класс видно в диффе.

Просмотрено: дифф f233731e целиком, 18 файлов (tools/player/Clock.cs, Attempt/HudTexts.cs, Attempt/RestartMedia.cs, Attempt/UserBodyStep.cs, Features/AttemptHudOps.cs, Features/AttemptLiveRun.cs, Features/AttemptSessionWatchdog.cs, Features/AttemptStartGateOps.cs, Features/AttemptStopPoseOps.cs, Features/CaptureGestureTracker.cs, Features/LoginEntryStep.cs, Features/LoginFeature.cs, Features/SensorSessionController.cs, Features/SpeedSoundController.cs, GhostUserAnchor.cs, MainWindow.Journal.cs, VoicePhraseWindow.cs, tests/DanceLab.View.Tests/ClockTests.cs), бриф ревью, отчёт исполнителя; grep по tools/player и tests; code_size — 9 вызовов
