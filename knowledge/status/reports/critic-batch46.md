# Критик, партия 46: B7d-1, B7d-1b, B7d-2

Проверка чек-листа ведущего по трём задачам изменения автомата, этап B (specs/player/trial-architecture-change.md; B7d-1 «плей, пауза и продолжение без записи шага» слита 15e16f4, исправление драйвера B7d-1b 6ba412f, B7d-2 «рестарт, отсчёт и поза остановки без записи шага» слита f0aa400). Копия критика C:\work\dancelab-wt\crit46, HEAD f0aa400. Бриф: .pm/briefs/task-crit46.md (13 пунктов, готовые команды и ожидания ведущего: состав трёх коммитов, входы плей/паузы без записи шага, шаг после прямых вызовов драйвера, рестарт без записи шага и снятые совместимые входы, остатки записи шага до этапа C, окно и драйверы, имена фактов, сборка и тесты в копии, концы строк двадцати файлов, оформление трёх отчётов исполнителей, журналы прогона ведущего 117 против 116). Расход критика: 0,17 млн токенов, 20 вызовов инструмента, 2,4 минуты.

Прогоны с окном у ведущего (основная папка): 117 после B7d-2 (все шесть сценариев с окном: проверки 724, 40, 189, 124, 19, 30, отказов 0, окончаний «окно осталось» 0; тесты Core 616, View 875, Capture 57, Voice 10; окончаний «флаги разошлись» 0 во всех шести сценариях против семи в прогоне 116). Прогоны ведущего критиком не повторялись; журналы двух прогонов критик читал по абсолютным путям основной папки.

Разбор замечаний ведущим (23.12.2026, 07:35 мск). Замечаний к коду нет: 13 пунктов подтверждены, пропущенных нет. Одно неточное слово в брифе ведущего (пункт 5: строка 859 начинается с private void, а не с void; смысл проверки выполнен). Независимый прогон в копии критика: сборка без ошибок и предупреждений, Core 616 (614 пройдено, 2 пропущено), View 875, Capture 57, Voice 10, провалов нет.

## Отчёт критика, партия 46

### Подтверждено

1: подтверждено. git show --numstat 15e16f4: 6 файлов, все пары (23/0, 1/3, 9/7, 17/17, 17/52, 3/5) совпали; 6ba412f: 2 файла (22/0, 2/0); f0aa400: 17 файлов, все 17 пар совпали. HEAD = f0aa400 (git log -3: f0aa400, 29abf71, 6ba412f).
2: подтверждено. StepTo/StepByFlags в AttemptPlayback.cs: 0; снятых строк в 15e16f4: 8; SetPauseMenu (строки 69-72) с телом из одной строки SetPauseMenuCore(open); строки 59, 110, 114, 315, 350 совпали.
3: подтверждено. PreGameRegression.cs строки 209, 210, 327, 328, 353; после TogglePlay(); стоит Checks.StagePlay(Playing) (210), после FinishPlayback(); стоит Checks.StagePlay(Final) (328); numstat 6ba412f по файлу: 2/0.
4: подтверждено. AttemptRestart.cs: RestartAttemptCountdown() 0, void CountdownTick() 0, StepTo/StepByFlags 0, PlaySteps. 0, DanceLab.Core.Flow 0; RestartAttemptCountdownCore на 52, 196, 282, 303; RestartFromZero 140-144 (return в показе + вызов ядра), RestartFromZeroCore 150-156 (void, без return).
5: подтверждено. IPlaybackOwner.cs:54 = void RestartFromZeroCore(bool viaStartGate = false); 11 ссылок совпали (AttemptPlayback.cs:350; AttemptRestart.cs:143, 150, 199, 203; IPlaybackOwner.cs:54; RestartMedia.cs:2, 16; AttemptFeature.cs:859, 1084, 1154); строки 859 и 1154 обе возвращают void, без имени шага.
6: подтверждено. Снятые методы и AttemptStart: 0 файлов с вхождениями; void CountdownTick() только MainWindow.Play.cs:208; FinalRetry только GameChrome.cs:279, 644, MainWindow.cs:1742.
7: подтверждено. Остатки StepTo/StepByFlags: IRestartOwner.cs:56, 57; IPlaybackOwner.cs:50, 52; AttemptFeature.cs:559, 567, 569, 1152, 1153, 1197, 1198 (11 строк, ровно как в чек-листе); вызовов через интерфейсы только AttemptFeature.cs:1152, 1153, 1197, 1198.
8: подтверждено. MainWindow.Input.cs:557 Register("Start"); строка 553 про тонкие методы экранов паузы; FinalRetry в MainWindow.Play.cs: 0; PreGameRegression.cs 352-353 = RestartFromZero(); и Checks.StagePlay(Playing); UiRegression: StagePlay(Final) после ShowFinalOverlay 2 раза; AttemptFeature.cs 843-860: B7d-2 = 1.
9: подтверждено. [Fact] сейчас: Restart 14, Feature 23, Step 8; до f0aa400 (29abf71): 16, 23, 9.
10: подтверждено. Все 10 имён фактов найдены, строки AttemptRestartTests 36, 67; AttemptStepTests 52, 95, 112, 133; AttemptPlaybackTests 64; AttemptFeatureTests 163, 183, 238, 442; снятых вызовов в tests 0; AttemptStart в tests 0; заглушка AttemptPlaybackTests.cs:326; MediaState.Manual в AttemptFeatureTests: 2.
11: подтверждено. dotnet build: 0 Warning(s), 0 Error(s); dotnet test: Core Total 616 (Passed 614, Skipped 2), View 875, Capture 57, Voice Total 10 (Passed 9, Skipped 1), строк Failed 0; node .pm/tools/eolchk.cjs .pm/files.txt: files 20, problems 0.
12: подтверждено. Три отчёта: строки 23, 22, 26; "**" 0 в каждом; node-скрипт .pm/dash.cjs: код 8212 = 0 в каждом.
13: подтверждено. Головки 117_*.fails: PASS 724, 40, 189, 124, 19, 30, FAIL 0 во всех шести. _cnt3 116: diverged 0, 3, 3, 1, 0, 0, refused 0, remained 0; 117: diverged 0 везде, refused 0, remained 0. _flowtext 117: 51, 6, 78, 21, 8, 14; 116 те же. diff "^<": pregame 0, catalog 3, ui 3, duo 1, media 0, music 0. _catsig: catalog 95, 108, 115, 117 по одной записи «нет>да [поза остановки танца]»; catalog 91, 99, 100, 103, 104, 107, 109, 113, 114, 116 по две; ui, duo, media, music 116/117 совпадают полностью (36, 6, 6, 10 записей), pregame одно отличие: 116 «часы: отсчёт» против 117 «поза остановки танца».

### Неверно или неточно

5 (формулировка, не результат): «обе строки начинаются со слова void» неточно для AttemptFeature.cs:859: строка начинается с private void RestartFromZeroCore(...), слово void второе. Смысл проверки (обёртка без возврата имени шага, пересылка интерфейса на 1154) выполняется.

### Пропущено

Нет. Все 13 пунктов выполнены командами.

Полный прогон: dotnet build DanceLab.sln (0 Warning(s), 0 Error(s)) и dotnet test --no-build (Core 616/614+2sk, View 875, Capture 57, Voice 10/9+1sk, Failed 0) и eolchk files 20 problems 0, совпадает с ожиданием чек-листа.
