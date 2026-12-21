# Критик, партия 17: клавиатура и кнопки окна через общий вход (T111f3b1)

Копия `C:\work\dancelab-wt\crit17` на 11a18de («до» — 54071ed, «после» — 5fc60e3, отчёт с поправкой ведущего — 11a18de). Чек-лист ведущего проекта — 12 пунктов; отчёт получен в 18:53 мск. Вердикт: заливать можно. Независимый прогон в копии: сборка 0 ошибок и 0 предупреждений; тесты решения одним вызовом — Core 555 и 2 штатных пропуска, View 619, Capture 57, Voice 9 и 1 штатный пропуск (не пройдено 0). Независимая сверка критика по собранной таблице: `Restart` на 13 шагах (нет только на `Preview`), `Start` и `ToTracks` на всех 14, `Press: PlayPause` на `Playing`, четырёх паузах и `Final`, `Press: PauseCameraScreen` на `Playing`, `Paused` и `PauseMenu`, `Resume` на четырёх паузах, `Retry` и `Press: StopPreview` по одному шагу; на шагах, где нажатие сегодня молчит, строк нет.

Прогоны с окном у ведущего проекта (основная папка на 5fc60e3, прогон 69): ui 189, duo 124, catalog 40 — отказов 0; строки журнала переходов 48 (до задачи было 18: нажатия кнопок и клавиш теперь пишут строку перехода), расхождений 0; тесты решения — Core 557, Capture 57, View 619, Voice 10.

Разбор замечаний ведущим проектом (21.12.2026, 18:53 мск): замечаний нет — 12 из 12 пунктов подтверждены.

## Отчёт критика, партия 17 — T111f3b1, копия C:\work\dancelab-wt\crit17 на 11a18de

## Подтверждено

1: подтверждено — `git diff --stat 54071ed 5fc60e3` ровно 4 файла; numstat: отчёт 25/0, KeyboardInputTests.cs 165/0, KeyboardInput.cs 52/0, MainWindow.cs 31/17; `git show --numstat 11a18de` — один файл (отчёт) 9/1; .csproj среди изменённых нет
2: подтверждено — KeyboardInput.cs:19 `internal sealed class KeyboardInput`, без IDisposable и подписок; :24-28 конструктор с `ArgumentNullException(nameof(input))` (:26), журнал присваивается без проверки (null допустим); :34 `journal?.Input("key", "Space")` до `if (command)`, :37 `input.Press(Targets.PlayPause, FlowSource.Keyboard)`; :45/:48 — `Restart` аналогично с `new FlowCommand(CommandKind.Restart, null, FlowSource.Keyboard)`; режима оформления не проверяет, строку key пишет всегда
3: подтверждено — MainWindow.cs:1081 поле рядом с pointerInput (1079) и voiceInput (1080); создание :1678 сразу после `pointerInput = new PointerInput(...)` (:1677); условие журнала :1835-1836 — только F4, F11, (G, V при UiMode.Game), Space/R убраны (видно в диффе); Space: `e.Handled` :1843 → `keyboardInput.PlayPause(stage == Stage.Play)` :1844 → `if (stage != Stage.Play) PlayOrResume()` :1845-1848; R: :1852 → :1853 → RestartFromZero(viaStartGate: true) :1854-1857; F4/F11/G/V и фокус-гард :1825-1830 диффом не тронуты
4: подтверждено — ровно 12 подписок, MainWindow.cs:1782-1799: PlayClick → Press(PlayPause), RestartClick → Submit(Restart), AttemptClick → Submit(Start), FinalRetryClick → Submit(Retry), FinalCloseClick → Submit(ToTracks), BackClick → Submit(ToTracks), CameraMenuClick → Press(PauseCameraScreen), PauseResumeClick → Submit(Resume), PauseRestartClick → Submit(Restart), PauseCameraClick → Press(PauseCameraScreen), PauseBackClick → Submit(ToTracks), PreviewStopClick → Press(StopPreview); все `new FlowCommand(..., null, FlowSource.Pointer)` / Press с Pointer
5: подтверждено — DebugClick :1787, SpeedSelected/ZoomSelected :1790-1791 (в диффе без изменений); PauseCameraPicked → SwitchAngle :1803, PauseSecondPicked → PickSecondView + RefreshPauseCameraScreens :1804-1807, PauseViewsCountSelected → SetViewsCount + RefreshPauseCameraScreens :1809-1812; playButton/restartButton :1235-1236 не тронуты
6: подтверждено — таблица собрана по PlayerFlow.PlayStart.cs / PlayPause.cs / PlayScreens.cs: Restart на 13 шагах из 14 (нет только в строке Preview, PlayStart.cs:49-54); Start и ToTracks на всех 14 (паузные строки удваиваются AddPauseRow, Play.cs:81-90); Press: PlayPause на Playing (:35), Final (:47), 4 паузах ×2 суффикса (PlayPause.cs:19,29; PlayScreens.cs:20,36); Press: PauseCameraScreen только Playing (PlayStart:38), Paused (PlayPause:23), PauseMenu (PlayPause:33) ×2 суффикса; Resume на 4 паузах ×2 (PlayPause:20,30; PlayScreens:21,37); Retry ровно 1 вхождение (PlayStart:43, Final); Press: StopPreview ровно 1 (PlayStart:52, Preview); молчащие — строк нет (WaitStartPose :17-21, Countdown :22-27, Prepare :28-33, Preview :49-54 без Press PlayPause; Final :42-48 и обе строки PlayScreens без Press PauseCameraScreen)
7: подтверждено — KeyboardInputTests.cs: 4 факта с точными именами (:83, :100, :117, :135); окна/WPF нет, журнал `SessionJournal.Start(root, ...)` во временной папке (:26, :69)
8: подтверждено — скрипт `.pm/count-code.cjs` (правило счёта соблюдено): KeyboardInput.cs 31, KeyboardInputTests.cs 126, MainWindow.cs 1199, на 54071ed — 1189; новые файлы ≤150
9: подтверждено — отчёт «Поправка ведущего проекта», строки 30-32: 4 файла; 31, 126, 1189 → 1199; «в записи 18:37 сказано "11 подписок", а перечислено и сделано 12 обработчиков» с перечнем 12; TogglePlay выходит по охране previewMode — AttemptFeature.cs:1027-1029 `if (startGate || previewMode) { return; }`
10: подтверждено — `dotnet build DanceLab.sln -v q -nologo -p:NuitrackNet=...`: «Ошибок: 0, Предупреждений: 0»; `dotnet test DanceLab.sln --no-build -p:NuitrackNet=...`: Core 555 пройдено/2 пропущено/0 не пройдено, View 619/0/0, Capture 57/0/0, Voice 9/1/0
11: подтверждено — `.pm/check-eol.cjs` по трём файлам: crlf=52/165/1965, loneLf=0, loneCr=0, bom=false, endsWithNewline=true, utf8clean=true
12: не проверял, данные ведущего (прогон 69 на 5fc60e3: duo 124, ui 189, catalog 40, отказов 0; строк журнала переходов 48, расхождений 0 — по указанию не запускал)

## Неверно или неточно

— (нет)

## Пропущено

— (нет)

Полный прогон: `dotnet build DanceLab.sln -v q -nologo -p:NuitrackNet=C:/work/dancelab/data/third_party/nuitrack-sdk/Nuitrack/lib/csharp/nuitrack.net.dll` — 0 ошибок / 0 предупреждений; `dotnet test DanceLab.sln --no-build -p:NuitrackNet=...` — Core 555+2 skip, View 619, Capture 57, Voice 9+1 skip, не пройдено 0. 12 из 12 пунктов подтверждено.
