# T111f3c2b: держатель PlayState — признаки хода танца читаются из записанных данных и шага автомата

Статус: выполнено (ветка c2b1, HEAD 6c843a7; коммит не делался — запрещено заданием).

## Сделано (по разделам задания)

1. `tools/player_trial/Attempt/PlayState.cs` — переписан (30 → 58 физических строк): поля
   `IAttemptFlow flow` и `Func<bool>? onPlay` с конструктором; `Step` с учётом ступени окна;
   признаки «данные или шаг» (`PreviewMode`, `FinalShown`, `StartGate`, `Paused`); признаки
   «только из шага» (`ResumeCountdown`, `StopPoseRollback`, `PauseMenuOpen`); данные попытки
   (`CountdownRemaining`, `Held`, `Gate`, `PreviewOn`, `FinalOn` + прежние четыре поля);
   `Flags(pauseViewsOpen, pauseCameraOpen)`. Заголовок и XML-комментарий класса сохранены,
   дописаны фразой T111f3c2b.
2. `tools/player_trial/Features/AttemptFeature.cs` (1153 → 1163): пересылки-флаги — сеттеры
   четырёх данных пишут `Held`/`PreviewOn`/`Gate`/`FinalOn`; у трёх снятых признаков сеттер
   снят (get только); внутренние свойства `ResumeCountdown`/`StopPoseRollback` — без сеттера;
   `state` создаётся в конструкторе с читателем `() => stage == Stage.Play`; `Outcome` —
   показ/итог читают данные держателя (отклонение, см. «Расхождения»); `Now()` +
   `StepByFlags(PlayFlags)`; вызовы `ClosePauseCameraScreens`/`HideFinalOverlay`/
   `ResetForNewRecord`/`PreviewEnded` переведены (у `HideFinalOverlay` пометка
   `FinalShown = false`, у `PreviewEnded` — `PreviewMode = false`: отклонение, см. ниже);
   записи снятых признаков сняты со строками-комментариями со знанием (`FireStopPose`,
   `ResetForNewRecord`, `LeaveToPreGame`, `BeginPreview`); явные реализации
   `IPlaybackOwner.StepByFlags(PlayFlags)`, `IRestartOwner.StepByFlags(PlayFlags)`,
   `IRestartOwner.ResumeAfterPrepareCountdown()`.
3. Контракты: `IPlaybackOwner.StepByFlags(PlayFlags)`; `IRestartOwner.StepByFlags(PlayFlags)`
   и `ResumeAfterPrepareCountdown()` вместо `TogglePlay()`; добавлены
   `using DanceLab.Core.Flow;`.
4. `tools/player_trial/Attempt/AttemptPlayback.cs` (292 → 301): `SetPauseMenu` — переход по
   пометкам `with { PauseMenuOpen = false }`; `SetPauseMenuCore` — запись снята;
   `ResumeFromPause` — строки-комментарии вместо записей; `TogglePlay` → тело в
   `TogglePlayCore(fromStopPose, afterPrepareCountdown)` с новым входом
   `ResumeAfterPrepareCountdown()` (обход охраны отсчёта), записи `Held`, явный
   `WithStop(PauseMenu)` при `fromStopPose`; `FinishPlayback` — `Held`.
5. `tools/player_trial/Attempt/AttemptRestart.cs` (257 → 254): `StartAttempt` — строки 78-79
   заменены комментарием, `Held`, переход по пометкам (плюс `FinalShown = false`: группа
   зовёт `HideFinalOverlayCore`; отклонение); `CountdownTick` — запись снята, зовёт
   `ResumeAfterPrepareCountdown()`; `RestartFromZeroCore` — комментарий вместо двух записей,
   `Gate`/`Held`; `CountdownRestart` — `Gate`.
6. Тесты: `StubAttemptFlow.Jump` запоминает шаг (как настоящий автомат); `PlayStateTests`
   переписаны — 8 фактов (≤150 строк кода): «данные или шаг» для Paused, для
   StartGate/PreviewMode/FinalShown, «только из шага», пустой шаг, вне ступени (onPlay
   false), Flags на десять значений, данные, дефолты; `AttemptPlaybackTests` — Run с
   потоком и параметром `withMedia`, замены данных, факт 4 разделён: охрана отсчёта через
   шаг `Prepare` + новый факт `ResumeAfterPrepareCountdown_OnPrepare_PassesGuard`
   (настоящий MediaElement с Manual); `AttemptRestartTests` — Run с потоком, факт 4 — шаг
   `Prepare` и проверка `ResumeAfterPrepareCountdown`, факты 5/10 — данные `PreviewOn`/`Gate`;
   `RestartOwnerStub` и частная заглушка `RestartMediaTests` — новые сигнатуры;
   `AttemptFeatureTests` — перегрузка Run с потоком, шаги у заглушки вместо записей
   (факты 1, 6, 7, 14, 16), проверка вида вместо чтения снятого признака в факте 6;
   `AttemptStepTests` — запись отката снята (суффикс несёт шаг), шаги факта `HideFinalOverlay`
   согласованы с новым чтением слоя меню; `AttemptProgramStepTests` — проверка меню по виду
   (файл указал не компилятор, а отказ факта: см. «Расхождения» п. 5).

## Прогнал

- Сборка решения: `dotnet build DanceLab.sln -p:NuitrackNet=C:/work/dancelab/data/third_party/nuitrack-sdk/Nuitrack/lib/csharp/nuitrack.net.dll`
  — ошибок 0, предупреждений 0 (дважды: до тестов и после).
- `dotnet test tests/DanceLab.View.Tests` — не пройдено 0, пройдено 771 (до задачи 765;
  +6: PlayStateTests 3 → 8 фактов и новый факт ResumeAfterPrepareCountdown). Повторный
  прогон после пересборки — 0/771.
- `dotnet test tests/DanceLab.Core.Tests` — не пройдено 0, пройдено 588, пропущено 2,
  всего 590 (как до задачи). Повторный прогон — тот же итог.
- Поиск по `tools/player_trial`: присваиваний `ResumeCountdown`/`StopPoseRollback`/
  `PauseMenuOpen` через `state.`, пересылки фичи и свойства фичи не осталось (свойства —
  get-only; единственное совпадение — строка диагностики UiRegression «pauseMenuOpen=» —
  чтение); `StepByFlags()` без аргумента — 0; `TogglePlay` из `AttemptRestart` — 0 (только
  упоминание в XML-комментарии), `owner.TogglePlay`/`IRestartOwner.TogglePlay` — 0.
- Концы строк и кодировка всех изменённых файлов (git status): CRLF, UTF-8 без BOM,
  перевод строки в конце — проверено скриптом, 16/16 OK.
- Строки кода (физические, до → после): PlayState.cs 30 → 58; AttemptPlayback.cs 292 → 301;
  AttemptRestart.cs 257 → 254; AttemptFeature.cs 1153 → 1163; PlayStateTests.cs 90 → 205.

## Расхождения задания с кодом/поведением — решено в пользу сегодняшнего поведения

Трассировка всех переходов с шагов Final/Preview показала: если `Outcome` и линза в
`StepByFlags` читают признаки «данные или шаг», то на переходе, где группа уже сняла данные
(`FinalOn`/`PreviewOn`), ещё старый шаг возвращает снятый признак истинным, и целевой шаг
перехода меняется против сегодняшнего. Проверено на конкретных путях (сегодня → по буквам
задания): Space на конце трека (`TogglePlay`, ветка IsAtEnd) — Playing → Final; R на финале —
WaitStartPose/Countdown → Final; «Старт» итоговой карточки (`FinalRetry` → `StartAttempt`) —
промежуточный Paused и Countdown → Final (машина навсегда на Final, отсчёт не срабатывает);
конец показа (`PreviewEnded`) — Playing → Preview (это фиксирует тест
`PreviewEnded_OnPlayStage_WritesStep`); `ResetForNewRecord` на шаге `.Stop` — суффикс
возвращался бы устаревшим чтением и ломал бы последующее «Продолжить» (задание прямо
обещает: «утверждения 313–314 останутся верными» — это выполняется только без возврата
суффикса). Спека (строка T111f3c2b) обещает «прежний шаг на всех сегодняшних состояниях» и
«целевые шаги переходов те же, что сегодня»; разбор критика, раздел (в): «линза от значений
на момент перехода даёт те же шаги, что сегодняшняя линза по данным». Поэтому:

1. `Outcome` не менял по форме правила, но показ/итог читают данные держателя
   (`state.PreviewOn`/`state.FinalOn`) — ровно сегодняшняя семантика (сегодня он читает
   данные); правило суффикса .Stop читает производный признак (суффикс с текущего шага —
   как в разборе критика). На всех устойчивых состояниях (карточка показана/показ включён)
   данные истинны, и правило «показ и итог сильнее» работает, как сегодня.
2. `StepByFlags(PlayFlags)` пишет итог линзы без повторного `Outcome` (guard ступени тот же,
   запись тем же единственным `flow.Jump`): линза сама покрывает правила «показ, итог,
   суффикс» по переданным флагам (строки 1-2 и 86 `PlayLens.StepOf`), а повторное чтение по
   ещё старому шагу возвращало бы устаревший Final/Preview/.Stop. На сегодняшних данных
   Outcome на путях линзы был тождественным преобразованием (все его правила уже покрыты
   линзой), поэтому поведение то же; явные пометки `with` честно доходят до перехода.
3. Пометки `with` дополнены против буквального текста задания по правилу пометок спеки
   («помечаются члены, заданные группой в этом же методе»): `HideFinalOverlay` —
   `FinalShown = false`, `PreviewEnded` — `PreviewMode = false`, промежуточный шаг
   `StartAttempt` — плюс `FinalShown = false`.
4. Факт 14 (`AttemptFeatureTests.ResetForNewRecord`): проверка «пауза снята» переведена на
   переход (`Assert.Contains("Paused", flow.Jumps)`) — производный `Paused` на шаге, где
   носитель стоит, сам не сбросится (документированное отличие 1 спеки).
5. `AttemptProgramStepTests.LeaveToPreGame_OnPlayStage_NoStep` — единственный отказ первого
   прогона (770/771): факт читал снятый признак `PauseMenuOpen`; проверка заменена на вызов
   вида (`SetPauseMenu False`) по тому же правилу, что и остальные записи снятых признаков.
6. Факт 7 (`AttemptFeatureTests.CountdownTick_AttemptRestart_ResetsAndPlays`): зеркало
   кнопки обновляется в ядре рестарта до перехода, когда шаг ещё Final — по документированному
   отличию 1 производный `Paused` там истинен (сегодняшние данные давали «флаги разошлись»);
   три проверки кнопки переведены на новое ожидание с комментарием.
7. Факт 4a (`AttemptPlaybackTests`): задание ожидало «owner.Calls содержит SetPauseMenuCore
   False» — `SetPauseMenuCore` не входит в `IPlaybackOwner`; достижение ветки продолжения
   проверено вызовами, которые есть в контракте: `SetPauseMenu False` (вид) и
   `StepTo Playing` (владелец), плюс `Held = false`.

## Поправка после первого контура

Найдено одно расхождение с сегодняшним поведением: в ядре рестарта `owner.UpdatePlayButton()`
стоял до перехода и после T111f3c2b читал признак паузы по старому шагу (на Countdown,
Paused, PauseMenu, WaitStartPose, Final носитель «стоит» — признак истинен, хотя ядро уже
записало `Held = false`). После рестарта с немедленным пуском (конец отсчёта попытки,
«Сначала» на паузе, Space на конце трека) кнопка оставалась «пауза» на идущем треке; сегодня
она «пауза» только до пуска и «плей/идёт» после него. Исправлено — обновление кнопки
перенесено после перехода, во входы (как в исходном проекте ведущего):

1. `AttemptRestart.cs`, `RestartFromZeroCore`: последний `owner.UpdatePlayButton();` снят,
   на месте — строка-комментарий «кнопка обновляется после перехода во входах (T111f3c2b)...».
2. Там же, `RestartFromZero`: после `owner.StepTo(RestartFromZeroCore(viaStartGate));`
   добавлен `owner.UpdatePlayButton();`.
3. Там же, `StartAttempt`, ветка ожидания позы: после
   `owner.StepTo(RestartFromZeroCore(viaStartGate: true));` добавлен
   `owner.UpdatePlayButton();` (перед `return;`).
4. `AttemptPlayback.cs`, `TogglePlayCore`, ветка конца трека (IsAtEnd): после
   `owner.StepTo(owner.RestartFromZeroCore());` добавлен `UpdatePlayButton();`
   (перед `return;`).
5. `AttemptFeature.cs`, `IAttemptActions.BeginPreview`: после `StepTo(PlaySteps.Preview);`
   добавлен `UpdatePlayButton();`.
6. Тесты: факт `CountdownTick_AttemptRestart_ResetsAndPlays` (`AttemptFeatureTests`) — три
   прежних утверждения возвращены (`SetPlaying True`, `SetPaused False`,
   `SetPlayButton False`) с комментарием «кнопка обновляется после перехода на Playing
   (T111f3c2b)». Проверены счётчики и перечни: `AttemptRestartTests` факт 3
   (`UpdatePlayButton` один раз — теперь зовёт вход `RestartFromZero`, ровно один) остался
   верным без правок; факты 8, 9, 10 и факты `BeginPreview` (`AttemptFeatureTests` факт 16,
   `AttemptProgramStepTests`) не считают вызовы кнопки и остались верными без правок.
   Другие утверждения не менялись.

Прогнал: сборка решения — ошибок 0, предупреждений 0; View — не пройдено 0, пройдено 771;
Core — не пройдено 0, пройдено 588, пропущено 2 (всего 590). Концы строк изменённых файлов —
CRLF, UTF-8 без BOM, перевод в конце (скрипт: ALL OK).

## Не подтвердил / проблемы

- Прогоны с окном (ui/duo/media/pregame/music по спеке) не делались: окно игры запускать
  запрещено заданием. Поведенческие выводы — из трассировки кода и безоконных тестов.
- Кратковременные чтения производных признаков между записью и переходом (окно
  `ReadFlowState`, водители, тики) не проверялись живыми прогонами — по коду совпадают с
  сегодняшними на устойчивых состояниях; отличия — только задокументированное отличие 1
  (`Paused` на шаге, где носитель стоит) и краткое окно зеркала кнопки в ядре рестарта
  (см. п. 6 расхождений).
- Число «строки кода» в задании трактовано как физические строки файла (wc -l); отдельно
  не считались непустые строки без комментариев.

После отчёта — остановка.
