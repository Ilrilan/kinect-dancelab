# flow-B4: показ и конец носителя

Статус: выполнено

- Задача: строки PlaybackEnded шагов Countdown, Prepare, Playing, Final и все строки шага Preview в автомате (specs/player/trial-architecture-change.md, этап B).
- Ход работы: правки ядра (PlayerFlow.PlayStart.cs), вида (AttemptPlayback, AttemptFeature, AttemptRestart, MainWindow.Input), тестов ядра, тесты вида (новые факты), проверки.
- Точки правок найдены (grep): строки контракта Final/Preview в PlayTableContract.cs 258-264; метод CountdownEnd в AttemptRestart.cs 173-181; факт 8 в AttemptPlaybackTests.cs 137-152; стенд координатора изучен (Handle при отсутствии строки не пишет ничего - факт (г) совместим).
- Все правки внесены: ядро (Final без PlaybackEnded, Preview 8 клеток), вид (ShowFinalCore/AttemptFinish/PreviewEndByCarrier/FinishPlayback, PreviewEndByPose, PreviewCountdownEnd, реестр окна), тесты ядра (контракт 235 строк, факт (р), числа 284/58/235), новые факты вида (2+1+1) и новый файл FlowCoordinatorPreviewCarrierFamilyTests.cs (11 фактов). Далее: eol, сборка, тесты.
- Проверки: eol ok (новый файл нормализован, 253 строки), строк контракта 235 (ждано 235), сборка Build succeeded, 0 Warning(s), 0 Error(s); тесты: Core 616 (Passed 614, Skipped 2), View 877 (Failed 0), Capture 57, Voice 10 (Passed 9, Skipped 1). SameStep в PlayerFlow.Play*.cs: 2 (константа и ветка в Play.cs). Старые факты не падали, правок ожиданий старых фактов не потребовалось.

## Подтверждено

- Ядро `src/DanceLab.Core/Flow/PlayerFlow.PlayStart.cs`: у Final строка PlaybackEnded снята (идемпотентность), у Preview восемь клеток: PreviewEndByCarrier, PreviewEndByPose, PreviewEnd, LeaveAttempt, Choice Start (GateWanted StartHeld / Start) и Choice CountdownTick (CountdownNotLastTick CountdownTickStep / PreviewCountdownEnd), все остаются в Preview. Шапка дополнена строкой про B4.
- Вид: `AttemptPlayback.cs` - метод FinishPlayback разбит на ShowFinalCore (тело бывших строк 425-450 дословно, шага не пишет), AttemptFinish, PreviewEndByCarrier и совместимый FinishPlayback до B7; правка слов в строке 194. `AttemptFeature.cs` - пересылки AttemptFinish, PreviewEndByCarrier, PreviewCountdownEnd, новое действие PreviewEndByPose, обновлены summary CountdownTick и FireStopPose. `AttemptRestart.cs` - действие PreviewCountdownEnd (минус остатку, таймер стоит, оверлей скрыт, рестарта нет), слово в строке 116. `MainWindow.Input.cs` - AttemptFinish зовёт AttemptFinish, регистрация CountdownTick заменена на PreviewCountdownEnd, добавлены PreviewEndByCarrier и PreviewEndByPose; PreviewEnd и условия не тронуты.
- Числа таблицы: строки ступени Play 235, варианты 284, ключи с несколькими вариантами 58, имён условий 12; контракт 235 строк (grep -c 235).
- Тесты: факт (р) PreviewRows_OneTargetByCondition в PlayTableTests (все клетки показа и отсутствие Final|PlaybackEnded); числа в FlowMachineRowsFindTests (284/58/235) и MainWindowPlayWiringTests (235); summary «двенадцать имён» в трёх файлах; комментарий AttemptEventTests про действия PauseByStopPose и PreviewEndByPose. Новые факты: AttemptFinish_SameCallsAsFinishPlayback_WritesNoStep и PreviewEndByCarrier_CallsOwnerEndPreviewDone_WritesNoStep (AttemptPlaybackTests), PreviewEndByPose_CallsMediaEndPreview_WritesNoStep (AttemptStepTests), PreviewCountdownEnd_StopsClock_HidesOverlay_NoRestart (AttemptRestartTests), новый файл FlowCoordinatorPreviewCarrierFamilyTests.cs - 11 фактов (а)-(и) через настоящий автомат.
- Прогон: eol-скрипт ok; dotnet build: Build succeeded, 0 Warning(s), 0 Error(s); dotnet test: Core Total 616 (Passed 614, Skipped 2), View Total 877, Failed 0, Capture 57, Voice Total 10 (Passed 9, Skipped 1).
- Поправка после первого контура (дефект брифа ведущего): в ядро итога ShowFinalCore возвращена причина журнала «конец трека». В брифе ядро начиналось со строки заметки «попытка окончена», причина была вынесена только в конец показа; без правки причина пропала бы из журнала обычного конца носителя.

## Неверно или неточно

- Бриф для факта AttemptFinish_SameCallsAsFinishPlayback_WritesNoStep требует Assert.Empty(flow.Jumps), но у AttemptPlaybackTests в стенде двойника потока нет (Run без flow, AttemptPlayback потока не держит). Сделан равнозначный Assert.Empty(owner.Steps) - «шага нет» в этом стенде.
- Бриф ждал «шесть фактов действий и десять фактов координатора» (View больше 862). Фактически добавлено 4 факта действий (2+1+1) и 11 фактов координатора, итого View 877; ожидание «больше 862» и Failed 0 выполнены.
- В summary PlayStart.cs (счётчик клеток по шагам) поправил Final (6) на (5) и Preview (6) на (8) - бриф этого не называл, но старые числа стали бы неверными; файл из брифа.
- Для факта в AttemptStepTests заводская фабрика Run `() => new StubAttemptMedia()` недоступна снаружи: факт строит фичу сам внутри StaRunner с захваченной заглушкой media; сигнатура Run не менялась.

## Пропущено

- Ничего из брифа не пропущено; прогон с окном игры не делался (по брифу его делает ведущий после слияния).
