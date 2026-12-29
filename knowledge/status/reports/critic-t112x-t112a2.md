# Критик: второй контур T112x (a, b, c) и T112a2 (a, b), 29.12.2026

Вердикт: все пункты PASS

1. PASS. Правило повтора в TrackClock.RestartDiag: tools/player/TrackClock.cs:109-113, условие сравнения `diagLineWritten && diagLineRun == run && diagLineWho == who && diagLineExtra == extra`, при совпадении выход без записи; память в четырёх приватных полях (строки 70-73), строка 73 прямо говорит «время dt в память не входит»; при иной строке строки 115-118 записывают память и строка 119 кладёт строку в канал.

2. PASS. Закрытый канал: tools/player/TrackClock.cs:102-106, `if (!host.RestartDiagActive) { diagLineWritten = false; return; }`, строку не пишет и очищает память. Условие активности: tools/player/MainWindow.cs:351-352 (Regress != null и DiagForced либо часы рестарта в окне 2 с).

3. PASS. Строка «нажатие»: tools/player/Attempt/AttemptRestart.cs:226, `owner.RestartDiagLines.Add("диаг R#" + ... + " нажатие clock=" + ...)`, кладётся в накопитель напрямую, RestartDiag не вызывается, правило повтора на неё не действует.

4. PASS. `git diff 7eb4de69 HEAD -- tools/player/Features/SpeedSoundController.cs` пуст: вывода нет, код возврата 0, контроллер не менялся.

5. PASS. Все семь фактов найдены в tests/DanceLab.View.Tests/TrackClockTests.cs: RestartDiag_SameStateManyTicksWritesOnce (строка 137), RestartDiag_StateChangeWritesEachNewName (149), RestartDiag_ClosedChannelClearsMemoryAndReopenWritesAgain (161), RestartDiag_NewRestartNumberWritesWithSameNameAndExtra (175), RestartDiag_EventLineDifferentFromPreviousWrites (186), RestartDiag_AlternatingStatesWriteEveryTime (196), RestartDiag_ClosedFromStartWritesOnFirstOpenCall (208). Имена и номера строк совпадают с отчётом knowledge/status/reports/T112x-a.md (строка 12 отчёта).

6. PASS. node .pm/locfile.cjs: tools/player/TrackClock.cs = 121 строк кода (предел 200), tests/DanceLab.View.Tests/TrackClockTests.cs = 200 ровно.

7. PASS. После собственного прогона (пункт 15) скрипт .pm/out/critic-last-run-check.mjs (Node, чтение UTF-8) по data/preview/trial-regress-ui.log: строк RESULT 199 (мой прогон стал 199-м). Последний завершённый прогон (между предпоследней и последней RESULT): 299 строк журнала, 68 строк канала формата «диаг R#N dt=число имя дополнение», строк с именем «тик-пауза-второго» 12, пар подряд с одинаковыми номером рестарта, именем и дополнением 0 (скрипт печатает «consecutive duplicate pairs: 0», VERDICT: no consecutive duplicates). Гистограмма имён: музыка-открыта 9, тик-пуск-второго 14, второй-открыт 13, тик-пауза-второго 12, второй-вид-открыт 1, продолжение 2, тик-поправка 6, второй-закрыт 9, музыка-закрыта 2. Строки паузы единицы-десятки (12), не сотни; соответствует прогону 198 из фактов (около 70 строк канала, 10 паузы, 0 пар) и не соответствует прежним 150-159 строкам паузы.

8. PASS. specs/player/restart-diag-dedupe-change.md, Contract (строка 30): правило повтора по номеру рестарта, имени и дополнению без dt соответствует коду пункта 1 (строки 109-113 и 70-73); закрытый канал очищает память соответствует пункту 2 (строки 102-106); граница правила (память сохраняется, пока к закрытому каналу никто не обратился) соответствует коду: память чистится только внутри ветки неактивного канала; строка «нажатие» мимо канала соответствует пункту 3 (AttemptRestart.cs:226); слив накопителя регрессией память не чистит: в TrackClock.cs нет кода очистки памяти при сливе, накопитель только читается. Противоречий текста Contract с кодом нет.

9. PASS. tools/player/Features/ISensorSessionHost.cs:45 `void SetSensorIndicator(bool running);` и :48 `ISceneActions sceneActions { get; }`; членов preGame и sceneFeature в интерфейсе нет (весь файл 54 строки прочитан); классов PreGameChrome и SceneFeature интерфейс не отдаёт, единственный тип фичи в интерфейсе ISceneActions.

10. PASS. tools/player/Features/SceneFeature.cs: в ISceneActions есть `void ClearRawFloor();` (строка 82) и явная реализация `void ISceneActions.ClearRawFloor() => ClearRawFloor();` (строка 162). Сводка интерфейса (строки 63-65) называет «сброс сырого пола», сводка метода (строки 80-82) называет «Сенсор остановлен... зовёт контроллер сеанса сенсора»; замечание 1 отчёта review-t112a2-a закрыто.

11. PASS. tools/player/Features/SensorSessionController.cs:173 `host.SetSensorIndicator(false)`, :193 `host.SetSensorIndicator(true)`, :215 `host.SetSensorIndicator(false)`, :221 `host.sceneActions.ClearRawFloor()`. Команда grep -rnE "host\.preGame|host\.sceneFeature" по tools/player и tests даёт 0 строк (код возврата 1).

12. PASS. tools/player/MainWindow.Capture.cs:233-234 StopNow по-прежнему зовёт `preGame.SetSensor(false)` и `sceneFeature.ClearRawFloor()`; явные реализации `void ISensorSessionHost.SetSensorIndicator(bool running) => preGame.SetSensor(running)` на строке 282 и `ISceneActions ISensorSessionHost.sceneActions => sceneFeature` на строке 284.

13. PASS. tests/DanceLab.View.Tests/SensorSessionControllerTests.cs: SensorIndicator_StartAsyncSuccess_EnablesIndicatorWhenRunning (строка 155), SensorIndicator_StopAsync_TurnsOffAndClearsRawFloorOnce (186), SensorIndicator_StartAsyncFailure_LeavesIndicatorOff (200). Декоратор CountingSceneActions (строки 31-35) держит внутренний объект как ISceneActions: поле `private readonly ISceneActions inner;` (строка 34), конструктор принимает ISceneActions (строка 35), создаётся как `new CountingSceneActions((ISceneActions)SceneValue)` (строка 70); замечание 2 закрыто.

14. PASS. git diff 1adf4909 HEAD --stat -- tools/player перечисляет ровно 5 файлов: Features/ISensorSessionHost.cs, Features/SceneFeature.cs, Features/SensorSessionController.cs, MainWindow.Capture.cs (четыре файла задачи T112a2) и TrackClock.cs (задача T112x). Других потребителей ISceneActions в диффе нет, У5 выполнено.

15. PASS. Независимый прогон в основной папке: перед запуском .pm/out/window-run.lock отсутствовал, tasklist по пяти плеерам дал пустой вывод. bash .pm/main_check.sh 203 ui завершился кодом 0; в .pm/out/_main_203.out: 0 Warning(s), строк ошибок нет, итоговая строка CHECK RESULT: OK. Тесты: DanceLab.Core.Tests 1094 прошло, DanceLab.Capture.Tests 93, DanceLab.Voice.Tests 23, DanceLab.View.Tests 2561; всего 3771 прошло, 0 упало, 0 пропущено.

Полный прогон: bash .pm/main_check.sh 203 ui: сборка 0 предупреждений и 0 ошибок, тесты 3771 прошло / 0 упало, CHECK RESULT: OK.

## Заметки

- Пункт 7 выполнен после пункта 15, последний прогон журнала это прогон критика (199-й); числа прогона (68 строк канала, 12 строк паузы, 0 пар подряд) согласуются с прогоном 198 из knowledge/status/reports/facts-t112x-live-path.md.
- Скрипт проверки журнала: .pm/out/critic-last-run-check.mjs (создан критиком, read-only по отношению к коду).
- Бюджет соблюдён: около 18 вызовов инструментов, прогон занял большую часть времени.
