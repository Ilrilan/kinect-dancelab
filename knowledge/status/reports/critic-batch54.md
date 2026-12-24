# Критик, партия 54: второй контур фич, сделанных до рефакторинга

Смысл проверки: фичи были сделаны и проверены ведущим (первый контур) в день сдачи 19-21.12.2026, потом код прошёл рефакторинг (перенос по файлам), а вторым контуром их не проверяли. Критик по сегодняшнему коду (HEAD 40b7509) сверил существенные утверждения отчётов исполнителей и обещанное в текстах задач. Задачи: T110a, T110b, T110c, T110d, T110i3 (закрывает T110e, второй контур T110a-T110d). Отчёты исполнителей: T110-lib.md, T110-window.md, T110-voice.md.

Как проверял: только чтение кода и поиск по именам. Сборку и тесты критик не запускал: код не менялся с независимого прогона критика партии 52 (сборка без предупреждений и ошибок, тесты Core 597, View 899, Capture 57, Voice 10). Расход критика: 1,13 млн токенов, 51 вызов, 8,8 минуты.

Разбор различий ведущего (24.12.2026): Все 34 существенных утверждения подтверждены по сегодняшнему коду. Четыре уточнения не про дефекты: колонки кнопок предложения профиля позже заменены полосой рамки (T110y3b); подписка на «да» и «нет» головой и голосом позже идёт через таблицу переходов (T111f2b2, T155); словарь голоса вырос с 55 до 57 фраз (T110x2a); текст одного статуса решателя изменён.

## Отчёт критика, партия 54


### Подтверждено

### Неверно или неточно

### Пропущено

T110a: 7 из 7.
- AssumedDistanceM = 2.5, AssumedCenterHeightM = 1.0: src/DanceLab.Core/Scene/SceneSettings.cs:123,126.
- AssumedScreen(): null при Floor null / PlayerStart null / FacingDeg NaN: SceneSettings.cs:142-145.
- Центр PlayerStart + 2.5*(sin F; 0; cos F), высота -Floor.SensorHeightM + 1.0, наклон 0: SceneSettings.cs:147-157.
- YawDeg = FacingDeg + 180, нормализация v - 360*floor((v+180)/360): SceneSettings.cs:154-156.
- Стороны из DiagonalIn и ScreenSolver.Aspect, Screen не меняется: SceneSettings.cs:151-153 (тест AssumedScreen_DoesNotTouchScene: tests/DanceLab.Core.Tests/SceneTests.cs:684-693).
- Все 7 тестов с заявленными именами: SceneTests.cs:640,647,667,684,697,714,725.

T110b: 10 из 10.
- Step(..., ScreenPlane? screen), ветка screen == null считает кивок и покачивание без курсора: tools/player_trial/GestureController.cs:220,265-282.
- FreeNod: GestureController.cs:177. HandleNodPress: с элементом Activate, без него FreeNod: GestureController.cs:432-448.
- HeadAnswer/HasHeadAnswer: tools/player_trial/PreGameChrome.cs:1197-1200.
- Проверка без сцены: SetSceneCheckNoScreen (PreGameChrome.SceneCheck.cs:76-89), тексты «Экран телевизора ещё не настроен» и «Настройте его один раз рукой, это займёт пару минут» (:241,248), кнопки «Настроить сцену»/«Позже» и HeadAnswer=(OpenSetup, Skip) (:271-281), свойства SceneCheckNoScreen/SceneCheckSetupButton (:41,46).
- Вход: known (Accept, null) PreGameChrome.Login.cs:776, suggest (Accept, PickProfile) :781, подсказка «Кивните: это я. Покачайте головой: другой профиль» :693.
- «Параметры сцены» без сцены: (OpenSetup, null) + SceneParamsEmptyHint: PreGameChrome.SceneParams.cs:141-142, константа PreGameChrome.cs:1211.
- Настройка: Diagonal (GoNext,null) SceneSetup.cs:315, Ready (GoReady,null) :327, Retry (GoRetry,null) :339, AccuracyLow (GoRestart,GoKeep) :358.
- Статусы: «Кивните или нажмите «Дальше ›»» Features/SceneSetupFeature.cs:169, «Кивните или нажмите «Готов», когда встанете» :195, Show до статуса :168-169, «Кивните: повторить настройку / Покачайте головой: сохранить как есть» MainWindow.Solver.cs:186.
- Вход-вопрос шагает Step с null-плоскостью без целей: MainWindow.Input.cs:61-71.
- GestureHeadTests.cs: 3 факта tests/DanceLab.View.Tests/GestureHeadTests.cs:41,113,162.
- Путь «кивок -> да» перенесён (T111f2b2): подписка снята MainWindow.cs:1648; GestureInput.Nod -> Confirm(Gesture) Input/GestureInput.cs:36,57-66; строки LegacyHeadYes/LegacyHeadNo PlayerFlow.Screens.cs:21,39,43,86 и 22,40; действия зовут AnswerHead MainWindow.Input.cs:492-503. Смысл тот же.

T110c: 6 из 6.
- VoiceAction.Yes/No после ViewsOne: src/DanceLab.Voice/VoicePhraseTable.cs:64-70.
- «да»->Yes, «готово»->Yes, «нет»->No без вариантов: VoicePhraseTable.cs:234-236.
- Тест PhraseTable_YesNoPhrasesGiveTheirActions (регистр, пробелы): tests/DanceLab.Voice.Tests/VoiceTests.cs:111-137.
- Слушатель без грамматики: new VoskRecognizer(_model!, 16000.0f) в EnsureRecognizer: src/DanceLab.Voice/VoiceListener.cs:232,243.
- Словарь ныне 57 (PhraseTable_CountIs57: VoiceTests.cs:104-107) после добавления листания T110x2a (PageNext/PagePrev: VoicePhraseTable.cs:72-76); заявленные 55 устарели по сути расширения, не противоречат.
- Регрессия: голос «нет» на «Точность низка» -> «Сохранить как есть» (PreGameSceneSetupAnswersRegression.cs:107-130), голос «да» -> «Повторить настройку» (:132-151).

T110d: 8 из 8.
- gesturePlaneFromScene: MainWindow.cs:749,888; GestureScreenPlane(): MainWindow.Input.cs:856-892, живой запуск без сохранённого экрана берёт scene.AssumedScreen(): :877-883.
- UpdateVoice: preGame.HasHeadAnswer в разрешении PreGame: MainWindow.Input.cs:684.
- Голос «да»/«нет» на экранах-вопросах: cases VoiceAction.Yes/No из OnVoiceCommand убраны рефакторингом (S155/T155: MainWindow.Input.cs:800-801), путь теперь VoiceInput Yes->Confirm(Voice), No->Cancel(Voice) (Input/VoiceInput.cs:65,71) через таблицу к AnswerHead(true/false) (MainWindow.Input.cs:492-503); регрессия зовёт window.OnVoiceCommand(...VoiceAction.Yes/No...): Regression/PreGameSceneCheckRegression.cs:299,306. Поведение сохранено.
- FinishTutorial зовёт OpenSceneCheckAfterLogin после Show(Menu): Features/TutorialFeature.cs:423-424.
- Ветка screen == null сбрасывает курсор, выбор и ореолы с одним PointingChanged: GestureController.cs:265-275.
- 4-й факт Step_PlaneDisappears_AfterCursor_HidesCursor_ClearsSelection_FiresPointingChanged: GestureHeadTests.cs:292.
- Регрессии S120: плоскость == AssumedScreen, центр до 1e-6, yaw/pitch равны, пол 1.2, точка (0;0.95;0): PreGameSceneCheckRegression.cs:315-336; «после „Позже“ курсор идёт по экрану по предположению», 9 тиков: :340-351; пустая сцена -> null: :355-358.
- Retry-статус: отклонение второй строкой, N*100: MainWindow.Solver.cs:99-100.

T110i3: 3 из 3.
- Ветка Hand == None при живой плоскости зовёт HandlePresses (кивок доходит до FreeNod): GestureController.cs:285-303, комментарий называет T110i3.
- Регрессия «кивок на шаге готовности нажимает «Готов»» стойкой с опущенными руками (Stance 26 тиков, затем Nod): Regression/PreGameSceneSetupEntryRegression.cs:108-127.
- Безоконный тест: tests/DanceLab.View.Tests/GestureHeadWithoutHandTests.cs:27 (Step_WithScreen_NodAndShakeWithoutHand_FireSignals_CursorStaysHidden).

Неверно или неточно:
1. T110b: кнопки «Настроить сцену»/«Позже» «колонка 4 ряда 2» и «колонка 5» - раскладка колонок заменена полосой SetBand при T110y3b (PreGameChrome.SceneCheck.cs:271-286), смысл (кнопки и HeadAnswer) сохранён.
2. T110b/T110d: подписка FreeNod -> AnswerHead(true) в MainWindow и cases VoiceAction.Yes/No в OnVoiceCommand - убраны рефакторингом T111f2b2/S155/T155 (MainWindow.cs:1648 комментарий; MainWindow.Input.cs:800-801), путь теперь через GestureInput/VoiceInput и таблицу переходов к тем же AnswerHead; поведение сохранено, имена в отчётах устарели.
3. T110c: «словарь 55» и тест CountIs55 - ныне 57 и PhraseTable_CountIs57 (VoiceTests.cs:104-107), добавлено листание T110x2a.
4. T110d: Retry-статус «показать углы ещё раз» - ныне «показать точки ещё раз» (MainWindow.Solver.cs:99); число и вторая строка на месте.

Пропущено:
- T110c: фикстуры da/gotovo/net.wav и манифест 53 пары в data/voice-fixtures не проверялись: data/ по брифу не читать.
- T110b: состояния снимков login-suggest и scene-check-empty не проверялись: снимки, закрыты независимым прогоном.
- T110b/T110c/T110d: прогоны регрессии pregame и живой путь с сенсором не проверялись: бриф запрещает запуск окна, исполнители сами пометили «не подтвердил».

Полный прогон: сборка и тесты не запускались по брифу (код не менялся с независимого прогона крита партии 52 на HEAD 40b7509); проверка только чтением кода и grep по C:\work\dancelab-wt\crit54.
