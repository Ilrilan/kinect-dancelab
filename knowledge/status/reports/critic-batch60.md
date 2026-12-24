# Критик, партия 60: второй контур фич, сделанных до рефакторинга

Смысл проверки: фичи были сделаны и проверены ведущим (первый контур) в день сдачи 19-21.12.2026, потом код прошёл рефакторинг (перенос по файлам), а вторым контуром их не проверяли. Критик по сегодняшнему коду (HEAD 40b7509) сверил существенные утверждения отчётов исполнителей и обещанное в текстах задач. Задачи: T111a, T111b, T111c (закрывает T111d), T106j. Отчёты исполнителей: T111-capture.md; T106j сдана тестовым коммитом cb365fe.

Как проверял: только чтение кода и поиск по именам. Сборку и тесты критик не запускал: код не менялся с независимого прогона критика партии 52 (сборка без предупреждений и ошибок, тесты Core 597, View 899, Capture 57, Voice 10). Расход критика: 0,31 млн токенов, 24 вызова, 5,8 минут.

Разбор различий ведущего (24.12.2026): Пропущенного кода нет. Расхождения в тексте отчёта до поздних задач: метрики курсора переведены в градусы (T110h5, T110h6), пиксельный подсчёт удалён и счёт вынесен в CursorMetrics.cs (T111f8g); в ReplayOptionsTests сегодня пять методов (один из них Theory с четырьмя вариантами) вместо шести тестов в отчёте. Раздел trial-replay.md о спокойном курсоре уже описывает градусы. Пять прогонов подряд без отказа для T106j: сценарий music в полных прогонах 123, 125, 127, 128, 129 (PASS 30, FAIL 0).

## Отчёт критика, партия 60


Копия C:\work\dancelab-wt\crit60, HEAD 40b7509. Сборка и тесты не запускались (по брифу, код не менялся с независимого прогона партии 52).

## Подтверждено

- T111a: 10 из 10 - src/DanceLab.Capture/ReplayPoseSource.cs:17 класс ReplayPoseSource : IPoseSource; :36 сигнатура (path, speed=1.0, loop=false, manualClock=false); :40 ArgumentOutOfRangeException на speed<=0/NaN; :55,:60 InvalidOperationException с путём; :64-67 время кадра (DeviceTimeUs - первый)/1e6; :76-91 свойства TrackerId, Sensor, IsAvailable=true, FrameCount, DurationSec, ManualTime, FrameReceived; :106,:217 настоящие часы: IsBackground-поток и Thread.Sleep(1); :129 Pump(double toSec); tests/DanceLab.Capture.Tests/ReplayPoseSourceTests.cs - 10 тестов (методы :69-263).
- T111b: 10 из 11 - tools/player_trial/Program.cs:519-528 свойства Replay, ReplaySpeed=1.0, ReplayLoop, ParseError; :615-617 WithSeq копирует поля; :771 --replay без пути -> ParseError; :785 --replay-speed не число/NaN/<=0 -> ParseError; :792 --replay + --no-sensor -> ParseError; :23-26 Console.Error.WriteLine(ParseError) и return 2 до окна; tools/player_trial/PlayerSession.cs:129-131 CreateReplay(path, speed, loop), nuitrack -> "nuitrack-ai", иначе "kinect", LastError ()=>null, версия "replay <файл>"; tools/player_trial/MainWindow.Capture.cs:458-460 и :483 ветка CreateReplay в StartAsync и путь ошибки "Сенсор не запустился" (перенесено из MainWindow.cs при разрезке); :405-415 ReplaySec по кадрам записи; :422-440 UpdateReplayDebug "запись: <файл> · <с> с из <д> · людей в кадре: N", троттлинг 2_500_000 тиков (250 мс) по DateTime.UtcNow.Ticks, DurationSec через cast ReplayPoseSource; :314 guard сторожа WatchTrialSession opts.Replay != null; tools/player_trial/InternalsVisibleTo.cs существует.
- T111c: 10 из 10 - Program.cs:836,:840 значение capture у --regress и ParseError без --replay; tools/player_trial/MainWindow.Startup.cs:681-686 диспетчер RunCaptureRegression после старта сессии; tools/player_trial/Regression/CaptureRegression.cs:71 журнал data/preview/trial-regress-capture.log и Environment.Exit(0); :263-270 строка "ожидания: <имя> по пути <путь>"; tools/player_trial/Regression/CaptureMath.cs:45-58 ExpectationsOf по всему пути (kinect_movements/kinect_pointing), регистронезависимо, перенесено из класса окна; CaptureRegression.cs:274-279 кивки 26,3-47,0 >= 5 и 0-26,2 = 0; :280-285 покачивания 47,0-81,9 >= 8 и 0-47,0 = 0; :288-295 пятое ожидание T111c3: кивков 47,0-100,0 = 0; :332 RESULT: PASS/FAIL последней строкой; tests/DanceLab.View.Tests/CaptureRegressTests.cs:18-37 CountEvents_SplitsNodIntervals и CountEvents_NodsTailInterval (57,27 и 79,34 в окне 47,0-100,0), :40 CaptureRegress_RequiresReplayKey, :55-86 четыре теста ExpectationsOf.
- T106j: 5 из 5 - tools/player_trial/Regression/MusicRegression.cs:330-333 "пауза ставит второй элемент на паузу" (Space, |dv|<0,02); :343-346 "продолжение пускает второй за временем трека" (v=t/2, допуск 0,1); :351-364 и :371 ряд замеров "шаг=ступень2-R-ряд" (dt=restartDiagClock, clock, mediaPos, v, защита=restartClockFixes); :382-386 "после «Сначала» защита часов держит время трека на линии"; :392-395 "«Сначала» возвращает второй на ноль" (порог 2.0). В коммите cb365fe блок добавлялся в MainWindow.cs (74 строки добавления, файл ещё не был разрезан), сегодня стоит в MusicRegression.cs текстуально как в диффе.

## Неверно или неточно

- T111b: "новый файл, 6 тестов" (ReplayOptionsTests.cs) - сегодня в файле 5 тестовых методов (ReplayOptionsTests.cs:13,30,44,53,62); BadSpeedIsError - [Theory] с 4 [InlineData] (:39-43), то есть 8 прогонов, а не 6.
- T111c: строка "cursor: спокойных=… p99ШагПкс=…" и 4 утверждения "≤1,0%, ≤8 пкс, ≤1,0 град, ≤2,5 град" - сегодня строка metrics.LogLine() (CaptureRegression.cs:305) и 4 утверждения в градусах (:306-317): p99 шага <= 2,4; доля шагов > 0,36 град <= 36%; размах p90 <= 2,5; отставание p90 <= 5,0. Пиксельный расчёт удалён (CaptureMath.cs:3, T111f8g; метрики в градусах - T110h5). Структура "строка + 4 утверждения" сохранена, значения другие.
- T111c: чистые функции CenteredMeanAzimuthDeg и MeanSpeedsDegPerSec с порогами 3 и 20 град/с - имён нет в tools и tests (grep MeanSpeeds, CenteredMeanAzimuth - пусто); ComputeCursorMetrics и Percentile теперь в tools/player_trial/CursorMetrics.cs (:121,:370,:376-388); CountEvents теперь в CaptureMath.cs:62. Смысл протокола capture сохранён, имена и значения другие.

## Пропущено

- Кода, обещанного текстами задач и отсутствующего сегодня, не найдено. Прогон T111c на записях владельца data/captures/... и "пять прогонов подряд без отказа" T106j - прогоны, не код; по брифу не запускались (закрыты независимым прогоном партии 52 на этом же коде).

Полный прогон: не выполнялся (бриф: сборку и тесты не запускать; независимый прогон партии 52 на этом же коде - сборка 0/0, Core 597, View 899, Capture 57, Voice 10).
