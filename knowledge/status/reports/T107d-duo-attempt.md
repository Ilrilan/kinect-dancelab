# T107d: режим «Два игрока», ход попытки вдвоём

Статус: сделано (18.12.2026, 00:32-01:00 МСК; принято первым контуром в 01:26: сборка 0/0, тесты 347,
duo 53 из 53, pregame 132, music 9, media 13, ui 30 — повторено ведущим проекта).
Времена в записи хода работы ниже — примерные отметки самого исполнителя, не по часам.
Начало: 18.12.2026, 00:32 МСК

## План по брифу
1. Вынести код одного игрока из UpdateLive в отдельный метод; доказать регрессиями music/media/ui/pregame, что одиночная игра не изменилась.
2. Закрепление игроков по местам на старте попытки (контракт «Ход попытки»).
3. Каждый тик: два игрока через PlayerSlots.Update, пустое место — пропускается.
4. Итог двумя колонками (ShowFinalOverlay / game.ShowFinal + finalCard).
5. История: AppendAttempt вариант с данными игрока, файл по профилю игрока.
6. Демонстрация --players 2 без сенсора: два тела, X ±0.6, Z 2.5, правый с задержкой 0.3 с.
7. Регрессия --regress duo часть 2.

## Ход работы
(пополняется по мере работы)

- 00:05-00:40: прочитаны спека trial-duel.md, факты кода (duo-game-code-facts.md,
  duel-code-facts.md), отчёты T107ab/T107c/T107c3, MainWindow.cs (UpdateLive,
  CollectCalibration, CollectFloorSample, RestartFromZero, ShowFinalOverlay,
  AppendAttempt, StartAttempt/CountdownTick, EnterDuo/FillDemoPlayer,
  StartDuoDemo, RunDuoRegression, ApplyStartup, OnTick), GameChrome.cs целиком,
  PlayerSlots.cs, TrialScorer/TrialParams, Program.cs (Options.Players),
  PreGameChrome (кнопки карточки), StopNow, ClockSeconds, MediaEnded,
  TrialHistory.Append, CanonicalTrack.Sample (кламп t<0 — безопасно).
- План пункта 1: личное состояние одного человека (калибровка, HeadingUnwrapper,
  счётчик, накопители, попытка в ходу) уходит в приватный класс UserBody; окно
  держит экземпляр soloBody и свойства со старыми именами полей (scorer,
  lastScore, lastScoredT, coverageSum, coverageCount, attemptOpen, userHeading,
  calibrated, calibStart, lastCalibUs, userBones, userLegM, буферы калибровки) —
  все места использования, включая регрессию pregame (ручная запись истории),
  остаются текстово теми же. Код одного игрока — метод StepUserBody(body, t,
  pose, lengths, readyFrame, deviceTimeUs, profileLegM, out userFrame): внутри
  калибровка и пол (CollectFloorSample, дедуп по времени кадра), канонизация,
  скоринг по новому t и не на паузе, сравнение для краски; наружу — сравнение и
  канонический кадр. ghost.SetUser/livePose01/livePoseValid остаются у вызова
  (соло).
- 00:40-01:05: пункт 1 сделан: UserBody (Heading, калибровка + буферы, CalibLegM,
  Scorer, LastScore, LastScoredT, AttemptOpen, CoverageSum/Count), soloBody у
  окна, прежние имена полей стали свойствами над soloBody (scorer, lastScore,
  lastScoredT, coverageSum, coverageCount, attemptOpen, userHeading, calibrated,
  calibStart, lastCalibUs, userBones, userLegM, calArmLU..calLegRL); PlayerRun
  наследует UserBody (свои Side/ProfileId/Name/BodyId/Measures/LegM/LostSinceSec,
  унаследованные Scorer/LastScore/Coverage*/AttemptOpen убраны из объявления);
  код одного игрока — StepUserBody (см. план), UpdateLive зовёт его для soloBody
  и дальше как раньше красит ghost.SetUser/livePose01/livePoseValid/lastUserSeen;
  CollectCalibration параметризован body, побочный эффект ghost.SetLengths —
  только для soloBody (ReferenceEquals). Сборка 0/0.
- Доказательство пункта 1 (регрессии по одному окну, журналы читались скриптом
  как UTF-8, проверки после последней строки «regress …: старт»): music 9 PASS,
  media 13 PASS, ui 30 PASS, pregame 132 PASS — все RESULT: PASS, код выхода 0,
  числа как до правки. player_trial.exe/MSBuild.exe в tasklist не остались.
- 01:05-02:00: пункты 2-6 сделаны. PlayerRun наследует UserBody; attemptSlots
  (экземпляр попытки), DuoAttemptOn(), AttemptBodySpots() (сенсор —
  CollectBodySpots, демо — тела 9001/9002, X ±0.6, Z 2.5), StartDuoAttempt()
  (закрепление по местам: чьё BodyId в левом месте — тот левый; не найдены и
  тел два — левым меньший X; одно тело — сторона по знаку X, второй без тела;
  каждому новый TrialScorer(track, trialParams), пустая оценка, накопители и
  AttemptOpen в ноль, Heading.Reset()), UpdateLiveDuo() (кадр через
  attemptSlots.Update; занятое место — session.TryGetUser → StepUserBody(run,
  …); демо — левой track.Sample(t), правой track.Sample(t-0.3) готовыми
  каноническими кадрами; пустое место — пропуск; ghost.SetUser в duo не
  зовётся). PlayerBySide теперь ищет игрока по совпадению Side (после
  закрепления стороны переносятся с игроком). UpdateLive: ветка DuoAttemptOn →
  UpdateLiveDuo. RestartFromZero: после соло-сброса при DuoAttemptOn зовёт
  StartDuoAttempt. Итог: ShowFinalOverlay при DuoAttemptOn → ShowFinalOverlayDuo
  (две колонки: имя, «Трек пройден»/«Трек закончен», процент, «Грубые ошибки»,
  «Покрытие» по накопителям игрока, без оценки — «Игрока не видели»; длительность
  общая) + game.ShowFinalDuo (GameChrome: DuoFinalColumn, две звезды-колонки,
  шрифты карточки соло, длительность общей строкой; ShowFinal переключает
  соло/дуо варианты внутри _finalCard) + отладочная карточка finalCard теми же
  двумя колонками (finalSoloStack/finalDuoGrid). История: AppendAttemptCore
  (прежнее ядро с теми же правилами), AppendAttempt(done, sec) — соло с теми же
  полями окна, AppendAttempt(done, sec, PlayerRun) — профиль/оценка/накопители/
  AttemptOpen игрока, AppendAttemptsForAll — вдвоём по игроку каждому; заменены
  4 точки вызова (FinishPlayback, BackToLibrary, RestartFromZero, StopNow).
  Сборка 0/0.
- 02:00-02:55: пункт 7 — RunDuoRegression часть 2 (шаги 11-12): вход «Играть
  вдовоём» → библиотека → карточка → LoadRecord+ShowPreGame(false) (те же шаги,
  что «Старт» карточки, без отсчёта) → R → проверки с нуля (сразу после R:
  счётчики новые, оценки/накопители/AttemptOpen пустые, clock<1), стороны
  закреплены (Аня/тело 9001 слева, Гость/9002 справа), 6 с — у обоих есть
  оценка и итоги различаются, финал перемоткой к последнему кадру эталона
  (как в регрессии music) → карточка итога содержит «Аня»/«Гость» и два
  различающихся итога (game.DuoColumnName/DuoColumnBig + HasText оверлея и
  отладочной карточки), выход кнопкой «К трекам» финала → в истории два файла
  <id>.jsonl по одной записи с id профилей Ани и Гость; переключатель «1» →
  соло-попытка: счётчики пары не заводятся (те же ссылки Scorer/LastScore),
  история не растёт. Локальная HasText по образцу pregame.
- Два дефекта первого прогона регрессии сняты: (1) проверки «с нуля» стояли
  после Task.Delay(300) — демо-счёт уже шёл; перенесены сразу после R;
  (2) лишняя запись «прерванной попытки» от «Сначала» в конце отсчёта: в демо
  носитель к «Старту» не открыт (пауза не ставится, MediaOpened потом снимает
  paused), счёт шёл во время отсчёта; вход в игру переведён на те же шаги, что
  StartFromCard, без отсчёта, попытка стартует по R — как в music/ui.

## Прогон и результаты (финальные, на итоговой сборке)

- `dotnet build-server shutdown`; `dotnet build DanceLab.sln` — 0 предупреждений,
  0 ошибок.
- `dotnet test DanceLab.sln` — все проекты: Core 219, View 76, Capture 45,
  Voice 7, не пройдено 0 (числа как до правки).
- Регрессии (по одному окну, журналы читались скриптом как UTF-8, проверки
  после последней строки «regress …: старт», итог по последней строке RESULT,
  код выхода всех прогонов 0):
  - duo (`--seq gLO_sBM_cAll_d14_mLO5_ch01 --ui game --regress duo --no-sensor
    --players 2`): 53 проверки, 53 PASS, 0 FAIL, RESULT: PASS (было 35, +18);
  - pregame: 132 PASS, 0 FAIL, RESULT: PASS (как до правки);
  - music: 9 PASS, 0 FAIL, RESULT: PASS (как до правки);
  - media: 13 PASS, 0 FAIL, RESULT: PASS (как до правки);
  - ui: 30 PASS, 0 FAIL, RESULT: PASS (как до правки).
- Оценки демонстрационных игроков (шаг «через 6 секунд»): левый «Аня» 100,0 %,
  правый «Гость» 98,3 % (в прогоне 21:53 — 98,3 %; в более раннем 99,4 % —
  зависит от темпа тиков, устойчиво различаются). Итоговые колонки: Аня 100 %,
  Гость 98 %.
- `tasklist`: player_trial.exe и MSBuild.exe не остались.
- `git status --short`: изменены только tools/player_trial/MainWindow.cs и
  tools/player_trial/GameChrome.cs плюс этот файл статуса; ядро, слой вида,
  GhostCanvas.cs, PreGameChrome.cs, Program.cs, спеки не тронуты. Не коммитить.

## Решения на своё усмотрение

- Личное состояние человека вынесено в приватный класс UserBody (Heading,
  калибровка + буферы, CalibLegM, Scorer, LastScore, LastScoredT, AttemptOpen,
  CoverageSum/Count); окно держит soloBody и даёт к нему прежние имена полей
  как свойства (scorer, lastScore, lastScoredT, coverageSum, coverageCount,
  attemptOpen, userHeading, calibrated, calibStart, lastCalibUs, userBones,
  userLegM, буферы calArmLU..calLegRL) — все места использования, включая
  ручную запись истории в pregame-регрессии, остались текстово теми же.
  PlayerRun наследует UserBody; его прежние поля Scorer/LastScore/Coverage*/
  из объявления убраны (теперь унаследованные), флаг калибровочной ноги назван
  CalibLegM, чтобы не путать с LegM профиля игрока.
- Метод одного игрока: `TrialComparison? StepUserBody(UserBody body, double t,
  ReconstructedPose? pose, IReadOnlyDictionary<string, LimbLengths>? lengths,
  CanonicalFrame? readyFrame, long deviceTimeUs, double profileLegM,
  out CanonicalFrame? userFrame)` — body-параметр несёт личное состояние, пол
  (CollectFloorSample с дедупом по времени кадра) общий на окне; readyFrame —
  путь демонстрации (калибровка и пол пропускаются). Вызов из соло:
  UpdateLive → StepUserBody(soloBody, …, ProfileLegM(), …), затем как раньше
  ghost.SetUser/livePose01/livePoseValid/lastUserSeen; из duo — UpdateLiveDuo.
- Побочный эффект калибровки (ghostLen + ghost.SetLengths) оставлен только для
  soloBody (ReferenceEquals): в игре вдвоём центральный призрак эталона не
  должен менять пропорции от калибровки игроков (зоны — T107e).
- PlayerBySide раньше возвращал игрока по индексу (0 — левый); после
  закрепления стороны переносятся с игроками, поэтому поиск идёт по совпадению
  run.Side, с прежним fallback по индексу до первого закрепления.
- «Найдено одно тело» при закреплении: сторона тела определяется самим
  PlayerSlots (правило 2 — по знаку X), игрок узнанного тела занимает эту
  сторону, второй остаётся с BodyId null; если тела игроков не узнаны,
  игроки остаются на своих индексных сторонах и забирают тела мест.
- Демонстрационные тела попытки (AttemptBodySpots) подаются и на тике, и на
  закреплении — один источник; X ±0.6, Z 2.5, идентификаторы 9001/9002 из
  входа (DuoDemoLeftId/DuoDemoRightId), чтобы закрепление по BodyId совпадало
  с телами входа вдвоём.
- Шаг регрессии «через 6 секунд»: правый игрок догоняет сдвиг (ShiftRate 0.1
  с/с, окно 0.35 с), поэтому разница итогов небольшая (1-2 %), но устойчивая;
  порог проверки 1e-6.
- Итог вдвоём: у игрока без оценки в колонке «Трек закончен» и «Игрока не
  видели» вместо процента, строка статистики пустая; длительность — общая
  строка под колонками (в игровых колонках и в отладочной карточке одинаково).
- Шрифты/отступы колонок итога: имя 20 (semiBold), титул 32, процент 72
  (ScoreColor, bold), статистика 18, длительность 18 (Dim в GameChrome, Text в
  отладочной карточке) — зеркально карточке соло (32/88-72/18); колонки —
  две звезды-колонки Grid по 28 px полей, налезание исключено разметкой. Вид
  по снимку оценивает ведущий проекта (снимки — T107e).
- Проверка истории в регрессии читает файлы временного хранилища напрямую
  (%TEMP%\player_trial_regress_duo\history\<id>.jsonl); файлы прошлых прогонов
  там копятся (у каждого прогона свои GUID профилей), на проверки не влияют.

## Не подтвердил / проблемы

- Живой прогон с сенсором не проводился (сенсора нет): закрепление по реальным
  телам кадра (пункт 2) и подача поз занятых мест через session.TryGetUser
  (пункт 3) проверены только демо-режимом; знак горизонтали в CollectBodySpots
  не проверялся вовсе (живой прогон — по контракту задача ведущего проекта).
- «Итог вызывается так, как это делает регрессия ui» — в RunUiRegression вызова
  итога нет (30 проверок про F4/скорость/кадр/ракурс); итог в duo-регрессии
  вызван реальным путём конца движения — перемоткой к последнему кадру эталона,
  как это делает регрессия music (MediaEnded → FinishPlayback).
- В игре вдвоём процент в шапке (game.SetScore) и HUD паузы остаются
  соло-полями и без сенсора показывают «—»/«нужен сенсор»: строки «имя +
  процент над зонами» — контракт T107e (экран на три части), вне этого брифа.
- При «Сначала» посреди вдвоём-попытки прерванная попытка пишется в историю
  обоим игрокам (та же последовательность, что у соло) — по брифу «во всех
  точках AppendAttempt»; отдельной проверки регрессии для этого нет.

