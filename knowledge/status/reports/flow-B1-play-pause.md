# flow-B1-play-pause: плей/пауза, меню паузы, конец отсчёта и пауза позой остановки

Статус: завершена

Задача B1+B3 изменения specs/player/trial-architecture-change.md (этап B): клетки
«плей/пауза», продолжение с паузы, тик отсчёта «Приготовиться» и поза остановки
переведены на условия строк с одной целью у варианта и действиями по эффекту.

## 1-3. Ядро

- PlayGuards.cs: шесть имён условий: CarrierOpen, CarrierClosed, CarrierAtEnd,
  MusicEnded, CarrierMoving, Rollback (последний: чистый предикат шага
  PlaySteps.HasStopSuffix).
- PlayerFlow.Play.cs: BuildRow снимает требование «безусловный вариант обязателен»:
  клетка может состоять только из условных вариантов (S5, строка отказа); осталось
  требование порядка: безусловный, если есть, последний (InvalidOperationException
  «условный вариант после безусловного»). Обновлены комментарии BuildRow и Plain.
- Новые клетки: PauseCell, FinalPlayPauseCell, ResumeCell(kind, target),
  PrepareTickCell, StopPoseCell: тела по брифу слово в слово.
- Строки таблицы: PlayStart (Playing: PauseCell и StopPoseCell; Prepare:
  PrepareTickCell; Final: FinalPlayPauseCell), PlayPause (Paused, PauseMenu: три
  клетки ResumeCell), PlayScreens (PauseCamera, PauseViews: ResumeCell для
  Press:PlayPause и Resume; Cancel у этих экранов остался своим действием закрытия).
- PlayerFlow.Actions и Guards собираются из таблицы: правка не потребовалась.

## 4-5. Вид

- AttemptPlayback.cs: ядра ResumePrep (internal), ResumeCarrier, ResumeTailCarrier,
  PauseCore, PrepareEndCore (internal): тела прежних веток слово в слово, без
  записи шага; действия по эффекту Pause, PauseFromStopPose, Resume, ResumeTail,
  ResumeWithRollback, PrepareEnd, PrepareEndTail, PrepareEndRestart,
  PrepareEndHalted (по одному эффекту, шаг не пишут). TogglePlay остался
  совместимым входом до B4-B7: охранные возвраты слово в слово, ветки зовут ядра;
  ветка MusicEnded пишет шаг Playing как прежде (поправка 22.12.2026), ветки
  IsAtEnd и продолжения с места пишут шаг как прежде.
- IPlaybackOwner.cs: новый член RestartFromZeroByEffect; явная реализация в
  AttemptFeature: void IPlaybackOwner.RestartFromZeroByEffect() => restart.Restart().
- AttemptFeature.cs: тонкие методы Pause, Resume, ResumeTail, ResumeWithRollback,
  RestartFromEnd, PrepareEnd, PrepareEndTail, PrepareEndRestart, PrepareEndHalted;
  PauseByStopPose(playerIndex): строки прежнего FireStopPose (отметка отката,
  трекеры, диагностика) + строка журнала первой строкой + playback.PauseFromStopPose();
  предикаты CarrierOpen, CarrierClosed, CarrierAtEnd, MusicEnded, CarrierMoving
  (пересылок добавлять не пришлось: media, mediaOk, musicEnded, paused уже были);
  FireStopPose остался прежним телом, summary дополнен.
- MainWindow.Input.cs: сняты регистрации AttemptPlayPause и CancelRow(PauseResume);
  добавлены Resume/ResumeTail/ResumeWithRollback/RestartFromEnd через ResumeRow и
  Pause, PauseByStopPose, PrepareEnd, PrepareEndTail, PrepareEndRestart,
  PrepareEndHalted; помощник ResumeRow (Cancel: сначала «нет» экрана-вопроса);
  RegisterFlowGuards: шесть новых условий теми же строками, что в брифе.

## Таблица действий по эффекту

| Действие | Цель строки | Что читает (данные) | Что пишет | Признаки хода для ветки | Шаг пишет |
|---|---|---|---|---|---|
| Pause | PauseMenu | нет (эффект один) | носитель на паузу, меню, кнопку | нет | нет |
| PauseFromStopPose | PauseMenu.Stop | нет | как Pause + отметка отката | нет | нет |
| Resume | Playing | нет | пуск носителя с места, меню закрыто, кнопку | нет | нет |
| ResumeTail | Playing | нет | часы хвоста, меню закрыто, кнопку | нет | нет |
| ResumeWithRollback | Prepare | StopPoseStartClock, MediaOk, ViewCount, Media2Ok, VideoOk (операция) | откат носителя, отсчёт «Приготовиться» | нет | нет |
| PrepareEnd | Playing | нет | конец отсчёта + пуск с места | нет | нет |
| PrepareEndTail | Playing | нет | конец отсчёта + часы хвоста | нет | нет |
| PrepareEndRestart | Playing | нет | конец отсчёта + RestartFromZeroByEffect | нет | нет |
| PrepareEndHalted | Paused | нет | только конец отсчёта | нет | нет |
| RestartFromEnd | Playing | нет | ResumePrep + restart.Restart() | нет | нет |
| PauseByStopPose | PauseMenu.Stop | HoldStartTrackSec(playerIndex) (операция) | отметка отката, трекеры, диагностика, пауза | нет | нет |

## Совместимые входы (до B4-B7)

PlayOrResume (кнопка playButton, Space вне ступени Play), ResumeFromPause,
TogglePlay, SetPauseMenu, UpdatePlayButton, FinishPlayback, FireStopPose
(строка Preview | StopPoseFired и прямые вызовы проверок), CountdownTick
(строка Preview | CountdownTick), AttemptStart, RestartFromZero,
RestartFromZeroCore. StopPosePause (строка Preview) не тронут.

## Числа таблицы

- Строки ступени Play: 162 -> 228 (вариантов в таблице 211 -> 277; ключей с
  несколькими вариантами 28 -> 50); у всех новых строк AlsoTo равен null.
- PlayerFlow.Guards: девять имён (GateWanted, CountdownRunning,
  CountdownNotLastTick из B2; CarrierOpen, CarrierClosed, CarrierAtEnd,
  MusicEnded, CarrierMoving, Rollback из B1/B3).
- PlayerFlow.Actions: потеряны AttemptPlayPause и PauseResume; приобретены Pause,
  PauseByStopPose, Resume, ResumeTail, ResumeWithRollback, RestartFromEnd,
  PrepareEnd, PrepareEndTail, PrepareEndRestart, PrepareEndHalted; StopPosePause
  остался (строка Preview).

## 6-8. Проверки

- Сборка DanceLab.sln с ключом NuitrackNet: ошибок 0, предупреждений 0 (два
  прогона: до тестов и после правок тестов).
- Тесты: до задачи Core 608 (606 пройдено, 2 пропущено), View 826; после:
  Core 613 (611 пройдено, 2 пропущено), View 850 пройдено, 0 провалено
  (команда из раздела 8, DOTNET_CLI_UI_LANGUAGE=en).
- Добавленные факты Core (5): PauseCell_GuardedByCarrierOpen, ResumeCell_FourVariantsInOrder,
  PrepareTick_FiveVariantsInOrder, FinalPlayPause_ThreeVariants, Guards_NamedByStageB.
- Добавленные факты View (24): AttemptPlaybackTests 7 (Pause_OpensMenu_NoStep,
  Resume_PlaysFromPlace_NoStep, ResumeTail_RestoresTailClock_NoStep,
  ResumeWithRollback_CountdownPrepare_NoStep, PrepareEnd_andTail_andHalted_NoStep,
  RestartFromEnd_CallsRestartByEffect_NoStep, PauseFromStopPose_SetsRollback_NoStep);
  AttemptEventTests 1 (PauseByStopPose_SetsRollback_PausesCarrier_NoEvent);
  FlowCoordinatorPlayPauseFamilyTests 16 (новый файл, образец RestartFamily:
  Pause, отказ CarrierOpen, Resume, ResumeTail, ResumeWithRollback по Cancel,
  Rollback сильнее MusicEnded/CarrierAtEnd, RestartFromEnd, PauseViews.Stop,
  тик Prepare x3, Final x4, PauseByStopPose).
- Изменённые факты вне списка брифа (компилятор/провалы потребовали, минимально):
  PlayTableTests.Guards_AreTheRestartFamilyNames (и): ровно-три -> подмножество
  (полный набор держит новый факт (п)); AttemptStepTests: файл не был в списке
  брифа, поправкой после первого контура два факта возвращены к прежним ожиданиям
  (TogglePlay и FireStopPose пишут шаг, как прежде), изменились только их summary;
  FlowCoordinatorOutcomeTests.Handle_WindowStateInAlsoTo_NoWindowRemainedText:
  строка AttemptPlayPause с AlsoTo исчезла, факт переведён на строку
  Playing | Press PauseCameraOpen (там AlsoTo остался); MainWindowFlowWiringTests
  факт (а2): виды расширены на Press, Resume, Cancel, StopPoseFired (девять
  условий уже проверялись автоматически по таблице).
- Замечание по AttemptPlaybackTests.Run: факты веток с носителем требуют
  ненулевых носителей: Run передаёт настоящие MediaElement без источника
  (LoadedBehavior/UnloadedBehavior = Manual, Play/Pause безопасны, файлы не
  грузятся); в AttemptEventTests факт ставит Manual на host.MediaValue.
  Иначе NotSupportedException «Носителем можно управлять...».
- Прогоны с окном не делал: окно игры не запускать, их делает ведущий после
  слияния.

## Строки изменённых файлов (было -> стало)

- src/DanceLab.Core/Flow/PlayGuards.cs 26 -> 47
- src/DanceLab.Core/Flow/PlayerFlow.Play.cs 248 -> 300
- src/DanceLab.Core/Flow/PlayerFlow.PlayStart.cs 64 -> 67
- src/DanceLab.Core/Flow/PlayerFlow.PlayPause.cs 42 -> 43
- src/DanceLab.Core/Flow/PlayerFlow.PlayScreens.cs 50 -> 50
- tools/player_trial/Attempt/AttemptPlayback.cs 292 -> 455
- tools/player_trial/Attempt/IPlaybackOwner.cs 60 -> 64
- tools/player_trial/Features/AttemptFeature.cs 1167 -> 1232
- tools/player_trial/MainWindow.Input.cs 947 -> 978
- tests/DanceLab.Core.Tests/PlayTableContract.cs 193 -> 260
- tests/DanceLab.Core.Tests/PlayTableTests.cs 287 -> 436
- tests/DanceLab.Core.Tests/FlowMachineRowsFindTests.cs 246 -> 252
- tests/DanceLab.View.Tests/AttemptPlaybackTests.cs 181 -> 307
- tests/DanceLab.View.Tests/AttemptEventTests.cs 122 -> 143
- tests/DanceLab.View.Tests/AttemptStepTests.cs 183 -> 183 (вне списка брифа)
- tests/DanceLab.View.Tests/FlowCoordinatorOutcomeTests.cs 181 -> 182 (вне списка брифа)
- tests/DanceLab.View.Tests/MainWindowFlowWiringTests.cs 359 -> 363
- tests/DanceLab.View.Tests/MainWindowPlayWiringTests.cs 155 -> 155
- tests/DanceLab.View.Tests/FlowCoordinatorPlayPauseFamilyTests.cs новый, 356

## Не подтвердил / оговорки

- Поправка 22.12.2026 сняла оговорку по брифу 4.7: совместимый TogglePlay
  пишет шаг как прежде, ветка «музыка кончилась» вернула StepTo(Playing),
  ветка паузы вернула StepTo(PauseMenu). Проверить прогоном с окном за
  ведущим после слияния.
- RestartFromEnd_CallsRestartByEffect_NoStep в AttemptPlaybackTests проверяет шов
  владельца (owner.RestartFromZeroByEffect -> restart.Restart) через
  PrepareEndRestart: построить фичу в AttemptPlaybackTests нельзя (Run строит
  только AttemptPlayback); сам вызов RestartFromEnd покрыт фактом координатора
  Final | Press PlayPause на конце.
- Сценарии S1-S10 этапов A/C (фазы, идемпотентность, признаки из шага) этой
  задачей полностью не закрываются: этап B продолжается задачами B4-B8.
- Число ключей с несколькими вариантами считал по формуле брифа (50): тест
  FlowMachineRowsFindTests это подтвердил.

## Поправка после первого контура (22.12.2026)

Дефект: совместимый вход TogglePlay перестал писать шаг автомата в двух ветках,
от этого менялся журнал прогона с окном (пропадали строки «Playing → PauseMenu;
Press [PlayPause]» и «Playing → PauseMenu.Stop; StopPoseFired»), а текущий шаг
автомата оставался прежним. Вернул правило этапа B: совместимые входы до B7
пишут шаг как прежде, шаг не пишут только новые действия по эффекту.

Что возвращено:

1. AttemptPlayback.cs, ветка продолжения (MusicEnded): после ResumeTailCarrier()
   снова owner.StepTo(PlaySteps.Playing) (S4, T98c). Отступ 20 пробелов: как в
   оригинале по git diff и как у соседних строк ветки (в брифе было указано 16).
2. AttemptPlayback.cs, ветка паузы (else): после PauseCore(fromStopPose) снова
   owner.StepTo(PlaySteps.PauseMenu) (S103), отступ 16 пробелов.
3. Summary над TogglePlay: вместо «шаг пишут только ветки конца носителя» теперь
   «шаг вход пишет сам, как прежде (пауза, часы хвоста музыки, рестарт с нуля и
   продолжение с места), у действий таблицы шаг пишет автомат».
4. AttemptStepTests: факт обратно назван
   TogglePlay_Pause_WritesPauseMenu_Resume_WritesPlaying, summary одной строкой,
   Assert.Empty удалён, ожидание: сначала PauseMenu, затем Playing.
5. AttemptStepTests: факт назван FireStopPose_WritesPauseMenuStop, summary одной
   строкой, три строки тела (Assert.Empty и два Assert.True) заменены на
   Assert.Equal(new[] { "PauseMenu.Stop" }, flow.Jumps).

Исправлены разделы «4-5. Вид» и «Не подтвердил / оговорки»: там теперь сказано,
что вход пишет шаг, как прежде. Разделы «6-8. Проверки» и «Строки изменённых
файлов» на это же исправил ведущий при первом контуре.

Проверки: сборка DanceLab.sln с ключом NuitrackNet: Build succeeded,
0 Warning(s), 0 Error(s) (первый прогон команды из брифа не дал строк фильтра:
вывод сборки был локализован, повтор с DOTNET_CLI_UI_LANGUAGE=en, EXIT=0).
Тесты: Core 613 (611 пройдено, 2 пропущено), View 850, Capture 57, Voice 10
(9 пройдено, 1 пропущено), Failed 0 (те же числа, что до поправки).
