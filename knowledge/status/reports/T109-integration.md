# T109: объединение потоков, ход и итоги задач

## T109li

Старт 23:32. Бриф прочитан. Дела: три красные регрессии ui, duo, pregame на объединённой ветке main.

23:47. Причины найдены по коду и журналам (числа из журналов 01:27-01:29):
1. ui, поза остановки: HoldSec 4,0 с реального времени не успевает до конца видео. Запись 7 с на ступени 1.5 с часов 3.038: до конца 2,6 с. Носитель кончается, пауза приходит от конца записи (paused=True, откат=False, начало=0.000), трекер сбрасывается по finalShown (S101: вне идущего трека распознавание стоит). Дальше падения каскадом (меню паузы, четыре цели, интервалы, R в отсчёте, история). Код распознавания и проводка тика корректны: UpdateStopPoseTick зовётся каждый тик (строка тика), единицы времени согласованы. Чиню проверку: перед каждой позой ступень 1.0 и носитель с нуля (7 с запаса), после срабатывания ступень 1.5 возвращается.
2. ui, голос «два ракурса»: media2Ok=False за 15 с ожидания. ApplySecondViewSource зовёт Play только при идущем треке; на паузе носитель с заданным Source не открывается вовсе (квирк MediaElement из T106b: без Play ни MediaOpened, ни MediaFailed). Чиню код: Play после Source всегда, MediaOpened сам ставит паузу. Ожидание media2Ok в проверке уже есть (15 с).
3. duo: «Играть вдвоём» открывает быструю проверку сцены (screen=SceneCheck). OpenSceneCheckAfterLogin смотрит только на экран в сцене; pregame оставляет в data/preview/scene-demo.json экран, и все входы без сенсора открывают проверку. По S114 проверка после ритуала, ритуал только с сенсором. Чиню условие: сенсорная сессия (session != null) обязательна. Шаги T109s/T109t1 в pregame и снимок scene-check открывают проверку явно (StartSceneCheck), их не трогаю.
4. pregame: «наведение выбирает „Локинг“» с курсором (0.0, 0.0) и затем InvalidOperationException «элемент Visual не является предком». Шаг «без сцены» делал повторный preGame.Show(Styles): экран пересобран, найденная кнопка «Локинг» вне дерева. ZoneAim не находит её в свежих целях и даёт точку (0;0), GestureAimAt (TransformToAncestor) бросает. Чиню проверку: повторный Show убран (экран уже показан). Плюс правило детерминированности: GestureScreenPlane в --regress и --game-state с --no-sensor всегда отдаёт GestureDemo.Scene, а не файл сцены.
5. ui попутно: «Продолжить» без отметки не перематывает падал от дрейфа носителя за 300 мс задержки (0.59 против 0.00 при допуске 0.1): чтение позиции сразу после продолжения (50 мс, допуск 0.2).

23:48. Сборка решения: 0 предупреждений, 0 ошибок. Тесты: Core 297, Capture 45, Voice 8, View 123 (плюс один ожидаемый пропуск). Все пройдены.

Файлы: tools/player_trial/MainWindow.cs (GestureScreenPlane, OpenSceneCheckAfterLogin, ApplySecondViewSource, RunUiRegression, RunPreGameRegression). Правку T106j (музыка) не трогал.

00:10. Ход прогонов.
Первый прогон ui после правок: 3 отказа вместо 20. Все секции позы прошли, media2 открылся (media2Ok=True за ожидание). Остались два вопроса, оба починены:
- «Продолжить» без отметки не перематывает: чтение позиции у играющего носителя сразу после продолжения отдаёт устаревший ноль (0.000 при реально идущих 0.4-0.6 с), дальше чтение скачет на 0.626. Точку паузы читаю после паузы: на паузе позиция достоверна.
- история попыток пуста (строк=0): прерванная попытка пишется только если протанцована треть танца (trial-history, раздел 2), а секция T109m5 стартовала с нуля, и откат возвращал на ноль. Секция стартует с трети танка плюс 0,1 с (на ступени 1.0 поза срабатывает к 6,4 с, до конца записи 7 с).
Второй прогон pregame: один отказ «в демо-прогоне пол из кадра не пишется (floor=есть)» — прежний прогон T109t1 оставил в scene-demo.json пол, проверка читает файл. Чиню проверку: на старте pregame файл сцены сбрасывается в пустое состояние; курсору жеста это не мешает (в регрессии без сенсора он всегда по демо-сцене), шаги T109s и T109t1 дают файлу своё сами.

Итог. Сборка решения: 0 предупреждений, 0 ошибок (финальное состояние). Тесты решения: Core 297, Capture 45, Voice 8, View 123 плюс один ожидаемый пропуск (NarrowRoot990), не пройдено 0. Регрессии через обёртку, по одной, итог по последней строке RESULT:
- ui: PASS (89 проверок)
- duo: PASS (84)
- pregame: PASS (271)
- catalog: PASS (37)
- media: PASS (20)
- music: PASS (31)
После работы player_trial.exe и MSBuild.exe в tasklist нет.

Не подтвердил: поведение OpenSceneCheckAfterLogin на живом сенсоре (сессия с ритуалом) не проверялось: сенсорных прогонов в брифе нет, проверка открывается только там по условию session != null. Машинные margins удержания позы: ступень 1.0 даёт запас 3 с на секциях от нуля и 0,5-0,6 с на секции от трети танка; нестабильность не проявилась в двух прогонах, но остаётся зависимой от скорости машины.

## T109lj

### Ход работы

00:20. Старт. Копия `C:/work/dancelab-wt/t109u`, ветка `wt/t109u`, рабочее дерево чистое (status пуст). Читаю смежные отчёты (T109-dance-flow T109n/T109o2, T109-layouts T109ze, T109-scene) и далее слияние `main`.

00:21. Слияние `main` прошло автослиянием без конфликтов (MainWindow.cs слился сам; отчёты и спеки добавлены).

00:23. Слияние `wt/t109b`: два конфликта.
1. `tools/player_trial/MainWindow.cs`, одна позиция — список состояний снимков в preGameState: HEAD добавил `tutorial-stop`, wt/t109b — `preview-offer`/`preview-done`. Объединено: обе строки остались в списке.
2. `tools/player_trial/PreGameChrome.cs`, позиция 1 — switch перестроения в Show: HEAD добавил case SceneParams/SceneSetup/Scene3d/Tutorial, wt/t109b — PreviewOffer/PreviewDone. Объединено: все шесть case с собственными break.
3. `tools/player_trial/PreGameChrome.cs`, позиция 2 — switch перестроения в UpdateGridMetrics: те же стороны. Объединено: все пять case (Scene3d здесь HEAD не добавлял — так и осталось).
Остальное автослияние. Сверка сопряжения после слияния: в `RunUiRegression` блоки позы с правками main (StopPoseRunwayAsync, чтение точки паузы после паузы) идут раньше, блок T109n (ожидание позы) и блок показа T109o2 после; в `RunPreGameRegression` остались помощник `HandlePreviewOffer` (T109o2, два вызова) и проверки обучения с шагом остановки T109ze (1g-обучение, «обучение-остановка», StopPoseDemo.Pose() в трекер); Program.cs содержит состояния обеих сторон (start-gate, preview-offer/preview/preview-done, tutorial-stop); PreGameScreen содержит все значения обеих веток; LayoutFitsTests содержит тесты обеих сторон (PreviewOffer/PreviewDone, TutorialScreen_Point/Nod/Shake/StopStep, SceneSetup/Scene3d, NarrowRoot990 Skip); FireStopPose/FinishPlayback ведут ветки показа перед общим путём; UpdateGestures держит и плоскость T109t3/main, и гашение зон в показе. Завершено `git commit --no-edit`, коммит fbab1a7.

00:24. Сборка решения `dotnet build C:/work/dancelab-wt/t109u/DanceLab.sln -v q -nologo -p:NuitrackNet=...` — 0 предупреждений, 0 ошибок (инкрементальная, 3,4 с; пересборку не делал). Тесты решения `dotnet test C:/work/dancelab-wt/t109u/DanceLab.sln -p:NuitrackNet=...` — не пройдено 0 по всем проектам:
- DanceLab.Core.Tests: 299 пройдено, 0 не пройдено, 0 пропущено (HEAD 297 + 2 теста T109y2 из TrialScorerInvariantTests — числа сходятся);
- DanceLab.View.Tests: 132 пройдено, 0 не пройдено, 1 пропуск (NarrowRoot990 — ожидаемый, узкий корень; HEAD 130+1 + 2 теста показа T109o2 = 133 всего — сходится);
- DanceLab.Capture.Tests: 45 пройдено, 0 не пройдено;
- DanceLab.Voice.Tests: 7 пройдено, 0 не пройдено, 1 пропуск (голосовые фикстуры — штатный).
Итого 483 пройдено, 0 не пройдено, 2 ожидаемых пропуска.

00:25. Пошлины после слияния (повторное объявление, потерянный вызов, устаревшее имя) — не обнаружены: сборка и тесты прошли без правок кода сверх разрешения трёх конфликтов. Контрольный поиск маркеров `<<<<<<<`/`>>>>>>>` по tools/src/tests копии — 0 находок. Регрессии и снимки не запускались (окна разрешены только в основной папке). Команды прогонов и снимков для ПМ — в «Итоге».

### Итог

Слияния выполнены в копии `C:/work/dancelab-wt/t109u` (ветка `wt/t109u`): `merge main --no-edit` — без конфликтов; `merge wt/t109b --no-edit` — три конфликтные позиции в двух файлах, все разрешены объединением обеих сторон, слияние завершено `git commit --no-edit` (коммит fbab1a7).

Конфликты:
1. `tools/player_trial/MainWindow.cs`, список состояний снимков (preGameState): HEAD добавил `tutorial-stop` (T109ze), wt/t109b — `preview-offer`/`preview-done` (T109o2). Разрешено: обе строки в списке.
2. `tools/player_trial/PreGameChrome.cs`, switch перестроения экранов в Show: HEAD — case SceneParams/SceneSetup/Scene3d/Tutorial, wt/t109b — case PreviewOffer/PreviewDone. Разрешено: все шесть case, каждый со своим break.
3. `tools/player_trial/PreGameChrome.cs`, switch в UpdateGridMetrics: те же стороны (HEAD здесь без Scene3d — так и осталось). Разрешено: все пять case.

Сопряжение веток проверено чтением кода после слияния: в `RunUiRegression` — блоки позы остановки с правками main (StopPoseRunwayAsync, чтение точки паузы после паузы, допустим 0,2) раньше, затем T109m5, T109n (ожидание начальной позы) и блок показа T109o2; шаг «1g-без-сцены» — версия main (повторный Show(Styles) не вернулся). В `RunPreGameRegression` — сброс файла демо-сцены на старте (main), помощник `HandlePreviewOffer` с двумя вызовами (T109o2) и проверки обучения с шагом остановки («обучение-остановка», StopPoseDemo.Pose() в трекер, «Держите 2 секунды») T109ze. Program.cs, PreGameScreen, ApplyGameStateForShot и LayoutFitsTests несут обе стороны. Чинить после слияния не пришлось.

Сборка решения: 0 предупреждений, 0 ошибок. Тесты решения: 483 пройдено, 0 не пройдено, 2 ожидаемых пропуска (View NarrowRoot990, Voice фикстуры). По проектам: Core 299, View 132 (+1 пропуск), Capture 45, Voice 7 (+1 пропуск).

Не подтвердил: поведение объединённого кода в регрессиях живым прогоном — регрессии `ui`/`pregame`/`catalog` и снимки в копии не запускались (окна только в основной папке); порядок блоков в объединённой ui-регрессии (позы main → T109n → показ T109o2) и совместное прохождение проверок подтверждены только чтением кода, сборкой и юнит-тестами. Сборка инкрементальная: чистая пересборка не выполнялась.

Команды прогонов и снимков для ПМ (из отчётов T109o2, T109ze, T109t2, T109t3; основная папка, где есть data/):

Регрессии:
- `C:\work\dancelab\tools\player_trial\bin\x64\Debug\net48\player_trial.exe --seq gLO_sBM_cAll_d14_mLO5_ch01 --no-sensor --regress ui` (T109o2, T109ze)
- `C:\work\dancelab\tools\player_trial\bin\x64\Debug\net48\player_trial.exe --seq gLO_sBM_cAll_d14_mLO5_ch01 --no-sensor --regress pregame` (T109o2)
- `C:\work\dancelab\tools\player_trial\bin\x64\Debug\net48\player_trial.exe --no-sensor --regress catalog` (T109o2)
- `C:\work\dancelab\tools\player_trial\bin\x64\Debug\net48\player_trial.exe --seq gLO_sBM_cAll_d14_mLO5_ch01 --ui game --regress pregame --no-sensor` (T109ze)
- `dotnet run --project tools/player_trial -- --seq gLO_sBM_cAll_d14_mLO5_ch01 --ui game --regress pregame --no-sensor` (T109t2, T109t3)
- `dotnet run --project tools/player_trial -- --ui game --regress catalog --no-sensor` (T109t3)

Снимки:
- `C:\work\dancelab\tools\player_trial\bin\x64\Debug\net48\player_trial.exe --ui game --no-sensor --game-state preview-offer --shot data/preview/pre-game/t109o-preview-offer.png` (T109o2)
- `... --game-state preview --shot data/preview/pre-game/t109o-preview.png` (T109o2; носитель идёт примерно 8 с от нуля — стандартный --shot-after)
- `... --game-state preview-done --shot data/preview/pre-game/t109o-preview-done.png` (T109o2)
- `C:\work\dancelab\tools\player_trial\bin\x64\Debug\net48\player_trial.exe --seq gLO_sBM_cAll_d14_mLO5_ch01 --ui game --no-sensor --game-state tutorial-point --shot data/preview/pre-game/t109z-tutorial-point.png` (T109ze)
- `... --game-state tutorial-nod --shot data/preview/pre-game/t109z-tutorial-nod.png` (T109ze)
- `... --game-state tutorial-shake --shot data/preview/pre-game/t109z-tutorial-shake.png` (T109ze)
- `... --game-state tutorial-stop --shot data/preview/pre-game/t109z-tutorial-stop.png` (T109ze)
- `dotnet run --project tools/player_trial -- --seq gLO_sBM_cAll_d14_mLO5_ch01 --ui game --no-sensor --game-state scene-setup --shot data/preview/pre-game/t109t-scene-setup.png` (T109t2)
- `dotnet run --project tools/player_trial -- --seq gLO_sBM_cAll_d14_mLO5_ch01 --ui game --no-sensor --game-state scene-3d --shot data/preview/pre-game/t109t-scene-3d.png` (T109t2)

