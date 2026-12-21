# Критик, партия 5 ночи: правки по снимкам (T157b, T157c) и правки по критику партии 4 (неустойчивый тест, комментарии)

Копия `C:\work\dancelab-wt\crit-night5` на коммите 922b4ae. Чек-лист ведущего проекта — 9 пунктов (`.pm/briefs/task-crit5a.md`), начат в 08:28 мск, бюджет 25 минут. Вердикт: заливать можно; замечаний нет. Независимый прогон в копии: сборка 0 ошибок и 0 предупреждений, тесты решения одним вызовом — 1151 пройдено, 0 упало, 3 прежних ручных пропуска. Второй контур по T111f3-lite (c05c357) — отдельная партия 6 (`critic-night6.md`).

Отчёт критика, партия 5 ночи (копия `C:\work\dancelab-wt\crit-night5`, коммит 922b4ae)

**Правки по снимкам (T157b, T157c)**

1: подтверждено — diff текущего `tools/player_trial/Features/TutorialFeature.cs` против `git show 938569c^` ровно четыре куска: новый член интерфейса `void SetConfirmMethods(ConfirmMethods methods);` (TutorialFeature.cs:49, единственный в ITutorialView), вызов в `StartTutorialStep` (TutorialFeature.cs:213, до `preGame.Show(PreGameScreen.Tutorial)` на :215), вызов в `RestoreMethodsMask` (TutorialFeature.cs:252), модификатор `internal` у `StepMethodsMask` (:229). Против `886f365^` (4c97cfa) — только `private`→`internal` на :229; текущий файл слово в слово равен версии 886f365 (diff пуст при нормализации концов строк).

2: подтверждено — `StepMethodsMask` (TutorialFeature.cs:229-243): Point и Stop возвращают полную маску (:232-234), остальные шаги оставляют один свой флаг (:237-241). Вид: `SetConfirmMethods` пишет `confirmMethods` (PreGameChrome.Settings.cs:290), селектор подсказки PreGameChrome.cs:2671 → `HintTextFor` (:167-170) → `GestureHint` (:147-161: база «Рука: наведите на кнопку», + « · Кивок: да», + « · Покачивание: нет и назад» вне меню). Вывод по коду при всех включённых: Point/Stop — «Рука: наведите на кнопку · Кивок: да · Покачивание: нет и назад»; Nod — «Рука: наведите на кнопку · Кивок: да»; SideArm/Foot/Hold — «Рука: наведите на кнопку»; Shake — «Рука: наведите на кнопку · Покачивание: нет и назад». Совпадает с чек-листом по всем шагам.

3: подтверждено — `BuildMethodTable` (PreGameChrome.Settings.cs:206-245): два столбца (:213-214), подписи `HorizontalAlignment.Right` (:220), кнопки в столбце 1 (:239), `Width = 88` (:232), `Height = 40` (:233), левые края равны (один столбец + одинаковый Margin 18,10,0,0 :234), порядок строк из `MethodRows` (:215, :218; сам массив :51-59, шесть строк). `SettingsMethodToggled` (:228), `Gesture.SetAction` (:237), словарь `settingsMethodButtons` (:241) — дифф файла против `938569c^` показывает ровно замену `AddMethodRow`→`BuildMethodTable`, остальное не тронуто. Тест `SettingsMethodsPage_ButtonsOneColumn_LabelsRightEdge` (SettingsSwitchesScreenTests.cs:240): левые края (:258), ширины (:261), правые края подписей (:271), шесть кнопок из `MethodRows` (:252-254).

4: подтверждено — три новые проверки в PreGameRegression.cs: шаг кивка (:2520-2522, `GestureHint(false, nod: true, shake: false)`), шаг второй руки (:2531-2533, `GestureHintArmOnly`), возврат после обучения (:2624-2626, `GestureHintMenu` с комментарием «маска способов возвращена к настройкам» :2613). Число прогона 724 из 724 — заявка ведущего, мной не проверялось: регрессии с окном в мои границы не входят.

5: подтверждено — GameShots.cs:78 `preGame.SetConfirmMethods(tutorial.StepMethodsMask(step));` до `preGame.Show(PreGameScreen.Tutorial)` (:79); diff против `886f365^` — только эта строка. Второй копии правила нет: grep `StepMethodsMask` по src/tools/tests даёт 3 вхождения — определение (TutorialFeature.cs:229), вызов фичи (:211), делегирование водителя (GameShots.cs:78).

**Правки по критику партии 4 (922b4ae)**

6: подтверждено — diff GhostCanvasRootTests.cs против `922b4ae^`: только поле `FixedUtcNow` (:30), подстановка `canvas.AnchorUtcNow = () => FixedUtcNow;` в BuildScene (:55) и `canvas.UpdateLayout();` (:67; Measure/Arrange :65-66 были и раньше) плюс комментарии; имя теста `Anchor_FirstUserFrame_ThenRootFollowsMovement` (:158), допуск 2.0 (:151, :182, :205) и все проверки не менялись. Диагноз по коду подтверждён: GhostCanvas.cs:323 `UserAnchorResetSec = 0.5`; `SetUser` (:399-428) берёт `now = AnchorUtcNow()` (:405), считает gap между непустыми кадрами (:406-408, lastUserUtc пишется только при непустом кадре :424, при null не трогается :426) и подменяет якорь при `gap > UserAnchorResetSec` (:414-416). Писателей `AnchorUtcNow` вне GhostCanvas.cs нет — только тесты (GhostCanvasRootTests.cs:55, GhostCanvasAnchorResetTests.cs:58).

7: подтверждено — MainWindow.Play.cs:42 «поза остановки» (diff коммита: одно слово «остановка»→«остановки»); MainWindow.cs:760-761 комментарий у `gesturePersonId` по S131, соответствует коду: пишет `UpdatePlayerPicker` (MainWindow.Capture.cs:94, запись `gesturePersonId = playerPicker.PlayerId` :128). `git show 922b4ae --stat`: ровно 4 файла — отчёт night4-fixes.md, тест GhostCanvasRootTests.cs и два файла с комментариями; других правок в коммите нет.

**Независимый прогон**

90: подтверждено — `dotnet build C:/work/dancelab-wt/crit-night5/DanceLab.sln -p:NuitrackNet=...` → «Сборка успешно завершена. Предупреждений: 0, Ошибок: 0». `dotnet test` одним вызовом: View.Tests 577 пройдено / 0 пропущено; Core.Tests 508 пройдено / 2 пропущено (PointingRayTests.OwnerRecording_PointingRay_SolverConverges, SceneHeightTests.OwnerFixture_Height_ManualAddsExactly13_3CmOverOldWay); Capture.Tests 57 / 0; Voice.Tests 9 / 1 пропущено (VoiceTests.Fixtures_RecognizedAsTheirPhrases). Не пройдено: 0.

91: подтверждено — `Anchor_FirstUserFrame_ThenRootFollowsMovement` в сборке View.Tests (GhostCanvasRootTests.cs:158), в моём прогоне View.Tests 577 пройдено / 0 не пройдено / 0 пропущено — тест прошёл.

Полный прогон: dotnet build (0 ошибок / 0 предупреждений); dotnet test DanceLab.sln --no-build одним вызовом — 1151 пройдено / 0 не пройдено / 3 пропущено (View 577, Core 508+2 skip, Capture 57, Voice 9+1 skip).

**Замечания по убыванию серьёзности:** нет. Единственная оговорка вне дефектов: число регрессии pregame 724/724 — заявка ведущего, мной не воспроизводилось (окна и регрессии с сенсором в границы критика не входят).

**Ответ владельцу:** можно заливать — всё уже влито в main, противоречий чек-листу нет: правки T157b/T157c и правки по критику партии 4 соответствуют описанию, независимые сборка и тесты в чистой копии зелёные (1151 тест, 0 упавших, 3 пропущенных — те же, что и раньше).
