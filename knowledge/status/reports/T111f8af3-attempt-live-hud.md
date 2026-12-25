# T111f8af3: фича попытки, шаг 3 (живой тик и надписи экрана)

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/af3-live (ветка af3-live)
Источник: tools/player_trial/Features/AttemptFeature.cs

## Разбор исходного файла

tools/player_trial/Features/AttemptFeature.cs: 514 строк кода (locfile). Перечень выносимых
сущностей (группы Г4 и Г5 разведки facts-attempt-members.md):

| Тип | Обязанность | Члены (строки файла до правки) | Зависимости | Файл |
| --- | --- | --- | --- | --- |
| AttemptLiveRun (internal sealed) | живой тик одного игрока: калибровка, канонизация, скоринг, краска костей с гейтом покрытия, мгновенный процент позы, сброс показа тела, сброс калибровки | UpdateLive 220-282, StepUserBody 296-302, FollowSoloCalibration 304-307, ResetUserDisplay 310-313, ResetBodyCalibration 316-318 (около 54 строк кода с доками) | IAttemptLiveHost (session, opts, track, DuoAttemptOn, UpdateLiveDuo, CoverageOk, PoseScore01, ProfileLegM), IAttemptView game, PlayState, AttemptFlags, IAttemptBody soloBody, UserBodyDisplay, PlayerPicker, Func<ISceneActions> | tools/player_trial/Features/AttemptLiveRun.cs |
| AttemptHudOps (internal sealed) | надписи экрана: табло отладки и паузы, игровой экран, строка калибровки ног | UpdateHud 321-327, UpdateGameChrome 335-355, LegHudLine 358-359 (около 23 строк кода с доками) | IAttemptHudHost (uiMode, session, opts, track, MediaOk, SpeedFactor), MediaElement media, IAttemptView game, PlayState, AttemptFlags, IAttemptBody soloBody, Func<ISceneActions> | tools/player_trial/Features/AttemptHudOps.cs |

Отдельной строкой: в AttemptFeature.cs остаются гарды, команды автомата и перевод зовущих
(следующие шаги цепочки), переходники к новым сущностям с прежними именами и явные
реализации IAttemptLiveHost/IAttemptHudHost.

Поверхность IAttemptLiveHost (только то, что читают перенесённые тела): Session, Opts,
Track, DuoAttemptOn(), UpdateLiveDuo(double), CoverageOk(TrialComparison), PoseScore01(double),
ProfileLegM(). Поверхность IAttemptHudHost: UiMode, Session, Opts, Track, MediaOk, SpeedFactor;
носитель media передан конструктором (тело UpdateGameChrome читает NaturalDuration напрямую),
сцена: ленивая фабрика Func<ISceneActions> (resolving в момент вызова).

## Сделанные правки

- tools/player_trial/Features/AttemptLiveRun.cs (новый, 113 строк кода): тела UpdateLive,
  StepUserBody, FollowSoloCalibration, ResetUserDisplay, ResetBodyCalibration слово в слово
  с док-комментариями; узкая поверхность IAttemptLiveHost в том же файле; закрытые имена
  прежнего окружения (session, opts, track, scorer, lastUserSeen, livePose01, livePoseValid,
  DuoAttemptOn, UpdateLiveDuo, CoverageOk, PoseScore01, ProfileLegM, CollectFloorSample, Scene)
  сохранены пересылками к переданным поверхностям, тела не менялись.
- tools/player_trial/Features/AttemptHudOps.cs (новый, 77 строк кода): тела UpdateHud,
  UpdateGameChrome, LegHudLine слово в слово; узкая поверхность IAttemptHudHost; media
  передан конструктором, сцена: ленивая фабрика.
- tools/player_trial/Features/AttemptFeature.cs: вместо перенесённых тел переходники с
  прежними именами, сигнатурами и доступностью (UpdateLive, StepUserBody, ResetUserDisplay,
  ResetBodyCalibration, UpdateHud, UpdateGameChrome, LegHudLine); FollowSoloCalibration уехал
  без переходника (вне перенесённого кода звавших нет); фича явно реализует IAttemptLiveHost
  и IAttemptHudHost; собраны поля liveRun и hudOps в конструкторе.
- Снятые закрытые члены фичи без читателей после выноса (каждый проверен grep -n -w по файлу):
  UpdateLiveDuo (читал только UpdateLive), CollectFloorSample (только StepUserBody),
  FloorHudLine (только UpdateHud), PoseScore01 (только UpdateLive), ProfileLegM (только
  UpdateLive), scorer (только UpdateLive), lastScore (только UpdateHud и UpdateGameChrome),
  userHeading (читателей не было: телоStepUserBody уехал в UserBodyStep ещё в T111f8u),
  lastUserSeen, livePose01, livePoseValid (только перенесённые тела), свойство Scene
  (читали только CollectFloorSample, FloorHudLine и лямбда () => Scene.FloorYm в StepUserBody).
  Свойства session, opts, track, uiMode, mediaOk, speedFactor, DuoAttemptOn, CoverageOk и
  свойство Login остались: их читают явные реализации поверхностей, StagePlay, гарды и
  конструктор.
- Проверка рефлексии: grep GetField(" по tests и tools с фильтром scorer/lastScore/livePose
  дал пустой вывод, чтений переезжающих полей по полю нет.
- dead_fwd2.cjs по tools/player_trial: в AttemptFeature.cs и новых файлах неиспользуемых
  пересылок нет (3 пометки в чужих файлах LoginFeature.cs, MainWindow.Duo.cs не тронуты).
- Имена проверены поиском до создания: class AttemptLiveRun и class AttemptHudOps в проекте
  только в новых файлах; тестов с такими именами не было.

## Тесты

- tests/DanceLab.View.Tests/AttemptLiveRunTests.cs (новый, 144 строки кода, 4 факта):
  Tick_NoSession_ResetsDisplay_NoScore, Tick_PreviewMode_DoesNotScore, Tick_DuoAttempt_TicksToHost,
  ResetBodyCalibration_ReachesBodyDisplay. Хост: локальная заглушка StubLiveRunHost, вид и
  сцена: существующие StubAttemptView и StubAttemptScene, тело: StubAttemptBody.
- tests/DanceLab.View.Tests/AttemptHudOpsTests.cs (новый, 122 строки кода, 4 факта):
  LegHudLine_FromSettingsSessionAndCalibration, UpdateHud_NoSession_ShowsSensorOffHud,
  UpdateGameChrome_OpenCarrier_ShowsTrackData, UpdateGameChrome_DebugUi_NothingShown.
  Хост: локальная заглушка StubHudOpsHost; носитель и вызовы в одном STA-потоке (как в
  AttemptPlaybackTests). Заглушки существующих файлов не правились.

## Проверка

bash /c/work/dancelab/.pm/copy_check.sh af3-live af3: сборка exit 0 (без ошибок и
предупреждений), четыре строки Passed!, отказов 0:

- DanceLab.Core.Tests: Passed 1088, Skipped 2, Failed 0
- DanceLab.Capture.Tests: Passed 93, Skipped 0, Failed 0
- DanceLab.Voice.Tests: Passed 22, Skipped 1, Failed 0
- DanceLab.View.Tests: Passed 2290, Skipped 0, Failed 0

Числа совпали с ожидаемыми из брифа (Core 1088/2 пропуска, Capture 93, Voice 22/1 пропуск).

## Размеры до и после (locfile, строки кода без комментариев)

| Файл | До | После |
| --- | --- | --- |
| tools/player_trial/Features/AttemptFeature.cs | 514 | 445 |
| tools/player_trial/Features/AttemptLiveRun.cs | 0 (новый) | 113 |
| tools/player_trial/Features/AttemptHudOps.cs | 0 (новый) | 77 |
| tests/DanceLab.View.Tests/AttemptLiveRunTests.cs | 0 (новый) | 144 |
| tests/DanceLab.View.Tests/AttemptHudOpsTests.cs | 0 (новый) | 122 |

AttemptFeature.cs остался 445 строк кода (норма не больше 200 не достигнута): в нём остались
гарды (Г10), команды автомата IAttemptActions, StagePlay, плей/пауза, отсчёт и рестарт, финал,
экраны паузы, входы-однострочники Г6-Г8 и явные реализации четырёх поверхностей владельца
(IPlaybackOwner 23 члена, IRestartOwner 41) плюс новые переходники и реализации
IAttemptLiveHost/IAttemptHudHost. Всё перечисленное не выносится этой задачей: гарды, команды
автомата и перевод зовущих названы брифом следующими шагами цепочки, однострочные входы
удаляются только переводом зовущих (шаг 7 разведки). Ответ на вопрос «необходимо ли»: нет,
остаток распределён по следующим шагам цепочки.

## Числа тестов вида

До правок отдельного прогона не было (первый прогон сделан уже после выноса): новых фактов 8
(4 + 4), после 2290, вычисленный до-числитель 2282. Ровный рост на число новых фактов
подтверждается сборкой тестового проекта и составом фактов, но отдельным прогоном до правок
не зафиксирован.

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка af3): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2290 (2282 и 8 новых фактов), отказов 0.
- `AttemptLiveRun.cs` и `AttemptHudOps.cs` прочитаны целиком, добавленные и снятые строки диффа `AttemptFeature.cs` прочитаны: тела живого тика, кода одного игрока и трёх надписей перенесены слово в слово; внутри типов чтение прежних имён идёт через короткие закрытые переходники к хосту и переданным объектам; фича реализует обе поверхности явно; семь входов остались переходниками с прежними именами и сигнатурами.
- Сняты закрытые члены фичи, оставшиеся без читателей (переходники к хосту и держателям, свойство `Scene`, `FollowSoloCalibration`); сборка без ошибок это подтверждает.
- Остаток фичи 445 строк кода: гарды условий, команды автомата, однострочные входы к вынесенным сущностям и явные реализации поверхностей владельца; их выносят следующие шаги цепочки, до нормы файл доводит перевод зовущих.
- Неточность брифа ведущего: ожидание 400-430 строк после задачи, вышло 445.
- Размеры: `AttemptFeature.cs` 514 → 445 (минус 69), `AttemptLiveRun.cs` 113, `AttemptHudOps.cs` 77.
- Расход: 59 вызовов, около 4,33 миллиона токенов (один полный прогон, зелёный).
