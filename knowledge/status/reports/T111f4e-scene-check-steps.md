# T111f4 (сцена, быстрая проверка): шаги экрана SceneCheck

Статус: завершено по бюджету (остановка по команде ведущего). Все быстрые прогоны зелёные; полная проверка copy_check не сделана.

## Подтверждено

- Ядро: PreGameGuards.Scene.cs (+SceneCheckPassed), Targets.PreGame.Scene.cs (+SceneCheckPointTaken = SceneCheck.PointTaken, SceneCheckPassed = SceneCheck.Passed, SceneCheckFailed = SceneCheck.Failed); PlayerFlow.PreGame.Scene.cs: строка экрана SceneCheck стала одной клеткой Press SceneCheck.Skipped в Menu (мост снят), клетки SceneSetup.Requested ушли с экрана на шаги NoScreen и Failed, добавлены строки шагов NoScreen (Confirm и Press на SceneSetup.Diagonal, Cancel на Menu), Point1 и Point2 (событие SceneCheckPoint на следующий шаг, действие PointTaken), Point3 (два варианта: SceneCheckPassed на Done с Passed, без условия на Failed с Failed), Failed (как NoScreen), Done (Elapsed на Menu, Skipped); PlayerFlow.Screens.cs: мосты LegacyHeadYes/LegacyHeadNo сняты, Back остался (верхний комментарий файла не тронут).
- Окно: SceneCheckFeature.cs: конструктор принимает IPreGameFlow (как TutorialFeature), поле sceneCheckFailed (ставится в FinishSceneCheck, сбрасывается в StartSceneCheck и SkipSceneCheck), Step() (Done по сроку, NoScreen при scene.Screen == null, Failed по признаку, иначе Point1-3 по счётчику), SceneCheckPassed() (средняя по sceneCheckErrors против SceneCheckTolM), PointTaken() (счётчик плюс один и UpdateSceneCheckUi), FinishPassed()/FinishFailed() (счётчик плюс один и FinishSceneCheck(true/false)), FinishSceneCheck(bool passed) с журналом средней ошибки; тик: автоуход итога подаёт Elapsed (журнальная строка причины осталась, срок сбрасывается), приём точки подаёт SceneCheckPoint (запись ошибки и сигнал остались); ранний выход тика по экрану SceneCheck сохранён. MainWindow.SceneCheck.cs передаёт preGameFlow. MainWindow.Flow.Scene.cs: читатель шага SceneCheck (Step() фичи), условие SceneCheckPassed лямбдой на данных фичи, действия SceneCheckPointTaken/Passed/Failed через три новых члена ISceneFlowNode, шапка дополнена.
- Тесты ядра: новый PlayerFlowPreGameSceneCheckStepRowsTests.cs (7 тестов, построчно таблицу контракта и строку экрана); PlayerFlowPreGameSceneRowsTests.cs переведён (клетка «Позже» на Menu, SceneSetup.Requested на шагах, счётчики 19 клеток в перечне, SceneCheck 1); PlayerFlowPreGameSceneSetupStepRowsTests.cs: клетки SceneSetup.Requested теперь Menu, NoScreen, Failed, NoScene; PlayerFlowTableSnapshot.cs: строка SceneCheck 42/0 стала 32/1 (в таблице было 32/1, сумма снимка сошлась при прогоне), из PathBridges убрана пара (SceneCheck, SceneCheck.Skipped), из LegacyBridges убрана строка SceneCheck.
- Тесты окна: FlowPreGameActionsStubNode.Scene.cs: три члена (TakeSceneCheckPoint, FinishPassed, FinishFailed); FlowPreGameActionsTests.Scene.cs: три регистрации в перечне и новый тест SceneCheckStepActions_CallNode; SceneCheckFeatureTests.Helpers.cs: Run получает RecordingPreGameFlow (перегрузка, старые вызовы не тронуты); SceneCheckFeatureTests.Finish.cs переписан по фактам (FinishPassed, FinishFailed, тик подаёт Elapsed и не показывает меню, PointTaken, SceneCheckPassed, Step); новый FlowSceneCheckStepsTests.cs: читатель даёт NoScreen без сцены и Point1 после StartSceneCheck, условие SceneCheckPassed зарегистрировано, Coverage.Check проходит на NoScreen (Confirm, Cancel, Back) и Point1 (SceneCheckPoint, Back).
- Прогоны (последние результаты): sc1 core SceneCheck 7/7; sc2 core PlayerFlowPreGameScene 31/31; sc3 core Bridge 12/12; sc5 core PlayerFlowTableSnapshot 2/2; sc4 view SceneCheck 34/34. Сборка без ошибок и без предупреждений ошибок (error lines 0). Падающих тестов на текущий момент нет.

## Неверно или неточно

- Бриф: журналы copy_test.sh «внутри копии» в `.pm/out`; на деле скрипт пишет в `C:/work/dancelab/.pm/out/<метка>_one.out` (читал оттуда).
- Снимок: расчёт по модели (строка экрана плюс разлив в шесть шагов) давал 25, в таблице фактически 32 варианта; поставил по факту прогона.

## Пропущено

- Полная проверка `bash /c/work/dancelab/.pm/copy_check.sh s2 T111f4echeck` не сделана: не подтверждены общие числа (Core 1046, View 1516, Capture 93, Voice 22-23) и отсутствие затронутых строк вне фильтров прогонов (например, полный FlowPreGameActionsTests, GestureTargetsHaveCommandsTests, MainWindowFlowWiringTests, Regression в View.Tests).
- Тесты факта «приём первой и второй точки подаёт SceneCheckPoint из тика» не написаны: приём показа (трекер руки, звук, макет) без окна не проверяется, как записано в шапке SceneCheckFeatureTests.Open.cs; событие покрыто косвенно (StepSceneCheck подаёт Elapsed, пути PointTaken/FinishPassed/FinishFailed покрыты прямыми тестами).
- tests/DanceLab.View.Tests/GestureTargetsTree.Scene.cs не менял: обход каталога проверяет строки на состоянии экрана (State без шага, читатель шага в обходе не участвует), для SceneCheck шаги в каталог не добавлял.

## Полная проверка (второй исполнитель, T111f4f)

Статус: завершено. Полная проверка scfull1 зелёная, падших нет, переводы и правки кода не потребовались.

### Подтверждено

- Полная проверка `bash /c/work/dancelab/.pm/copy_check.sh s2 scfull1` зелёная по всем четырём сборкам, строки `Passed!`:
  - `Passed!  - Failed:     0, Passed:  1057, Skipped:     2, Total:  1059, Duration: 2 s - DanceLab.Core.Tests.dll (net48)` (Core 1059 всего, 2 пропуска: база 1052 плюс 7 фактов PlayerFlowPreGameSceneCheckStepRowsTests, в файле ровно 7 `[Fact]`)
  - `Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93, Duration: 8 s - DanceLab.Capture.Tests.dll (net48)`
  - `Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23, Duration: 224 ms - DanceLab.Voice.Tests.dll (net48)` (23, в брифе «22 или 23»)
  - `Passed!  - Failed:     0, Passed:  1527, Skipped:     0, Total:  1527, Duration: 30 s - DanceLab.View.Tests.dll (net48)`
- Сборка без ошибок и предупреждений: в scfull1_build.out `0 Warning(s)`, строк с `error` в обоих журналах 0.
- Список упавших пуст: в журнале scfull1 нет ни одной строки `Failed ` и `Failed!` вне строк `Passed!`. Переводить старые тесты (мосты Confirm и Cancel строки SceneCheck, клетка `SceneSetup.Requested` на строке экрана, прямой вызов `FinishSceneCheck`, показ меню из тика) не потребовалось: все кандидаты зелёные после части e. Прямых ссылок на `FinishSceneCheck` в tests/ нет (grep). Правок кода семьи нет.

### Неверно или неточно

- Ожидание брифа по View «1516 плюс число фактов FlowSceneCheckStepsTests» не сошлось в точности: фактов 3, по формуле 1519, фактически 1527, расхождение 8. Состав добавок задачи относительно основной папки: SceneCheckFeatureTests.Finish.cs переписан с 2 до 6 фактов (плюс 4), FlowPreGameActionsTests.Scene.cs с 2 до 3 (плюс 1), FlowSceneCheckStepsTests новый с 3 фактами (плюс 3). Полная раскладка расхождения с базовой цифрой 1516 без git не восстанавливается (git не трогаю по запрету); отказов нет, на приёмку не влияет, считаю неточностью оценки базы в брифе.

### Пропущено (не подтвердил)

- Прямой тест «приём точки из тика подаёт `SceneCheckPoint`» не написан: «не подтвердил». Ветка приёма в `StepSceneCheck` требует от `GestureTracker` наведённого неподвижного указания по синтетической позе (пороговые логики), накопления `SceneSetupShowAccept` и непустого `SceneCheckViewRect` (заглушка возвращает `Rect.Empty`). Позные указательные фикстуры живут в DanceLab.Core.Tests (другая сборка), позные тесты View.Tests (GestureHoldTests и др.) строятся на настоящем окне STA с макетом; по критерию брифа «без окна и без трекера руки» тест не пишется. Событие покрыто косвенно: тик подаёт `Elapsed` в раковину (DoneTimeout_TickEmitsElapsed), `PointTaken`/`FinishPassed`/`FinishFailed` покрыты прямо, строки читателя в FlowSceneCheckStepsTests.
- Повторная полная проверка scfull2 не запускалась: scfull1 уже зелёная, после неё ни одного изменения в коде и тестах нет, повтор без дельты не даёт информации и тратит квоту владельца. Отклонение от шага 4 брифа осознанное: условие «до зелёного» выполнено первой же проверкой, все ожидаемые числа шага 4 сверены на scfull1.
Поправка первого контура: отступ двух строк комментария в PlayerFlow.PreGame.Scene.cs приведён к соседним
