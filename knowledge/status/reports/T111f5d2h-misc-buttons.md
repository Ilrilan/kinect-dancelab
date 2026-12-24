# T111f5d2h misc: кнопки семейства подают команды напрямую

Статус: готово (продолжение: читатели-тесты переведены, второй прогон copy_check).

## Продолжение: перевод читателей-тестов (файлы добавлены в задачу)

Четыре факта переведены на новый путь: команды читаются как их читает PointerInput
(FlowDecl.GetKind/GetTarget), страницы ведутся действиями таблицы (внутренние методы
вида ShowMethodsPage/ShowHoldPage), по образцу читателей T111f5d2p (BottomBandTests).
Число фактов сохранено, суть проверок сохранена.

| Факт | Файл | Было | Стало |
|---|---|---|---|
| SettingsScreen_ValueText_StepsAndBackToMenu | SettingsScreenTests.cs | подписка SettingsHoldStepRequested + ClickEvent на «−»/«+» | GetKind/GetTarget: Press, Settings.HoldStep:-1 и Settings.HoldStep:1 |
| SettingsMethodsPage_SixRows_Values_ToggleEvent_AndBack (переименован: ToggleCommands) | SettingsSwitchesScreenTests.cs | подписка SettingsMethodToggled + ClickEvent на «›», двух включателях и «‹» | GetKind/GetTarget включателей: Press, Settings.MethodToggle:NodOff и VoiceOff; «›» и «‹» через ShowMethodsPage/ShowHoldPage |
| SettingsScreen_BothPages_FitContentField_AndTargetLimit | SettingsSwitchesScreenTests.cs | ClickEvent на «›» | ShowMethodsPage |
| SettingsMethodsPage_ButtonsOneColumn_LabelsRightEdge | SettingsSwitchesScreenTests.cs | ClickEvent на «›» | ShowMethodsPage |

Локальный прогон трёх классов (SettingsScreenTests, SettingsSwitchesScreenTests,
FlowMiscButtonsTests): 15 фактов, все прошли. Факт SettingsError_ShownUntilNextPress
не переводился (в списке продолжения его нет): его Click без окна ничего не делает,
проверки текста ошибки от кнопки не зависят, факт прошёл. Объявление
SettingsMethodToggled и два бездействующих чтения в RebuildSettings оставлены
как есть (снимает заключительная задача).

Второй прогон: copy_check s49-misc f5d2h2: build exit 0; Core 978: 976 прошло, 2 пропущены, 0 отказов; Capture 93: все прошли; Voice 23: 22 прошло, 1 пропущен; View 1242: 1242 прошло, 0 отказов. Ожидание брифа (Core 978, View 1242, Capture 93, Voice 23, отказов 0) подтвердилось.


## Подтверждено

| Кнопка | Файл:строка | Цель | Было | Стало |
|---|---|---|---|---|
| «−» | PreGameChrome.Settings.cs:184 | Settings.HoldStep:-1 | Click поднимал SettingsHoldStepRequested(-1) (строки до правки 140) | BandItem с Press |
| «+» | PreGameChrome.Settings.cs:185 | Settings.HoldStep:1 | Click поднимал SettingsHoldStepRequested(+1) (145) | BandItem с Press |
| «›» | PreGameChrome.Settings.cs:186 | Settings.MethodsPage | Click звал ShowMethodsPage внутри вида (148-152) | BandItem с Press |
| «‹» | PreGameChrome.Settings.cs:195 | Settings.HoldPage | Click звал ShowHoldPage внутри вида (154-158) | BandItem с Press |
| включатели «вкл»/«выкл», 6 шт | PreGameChrome.Settings.cs:238-239 | Settings.MethodToggle:<метод>On|Off | Click + Gesture.SetAction (236-237) поднимали SettingsMethodToggled (228) | FlowDecl.SetKind(Press) + FlowDecl.SetTarget |

Подписки (MainWindow.Flow.Misc.cs): сняты SettingsHoldStepRequested (была строка 37) и SettingsMethodToggled (38), причина: подъёмов не осталось, поиск по tools/player_trial и tests/DanceLab.View.Tests дал только переведённые кнопки и подписки старых тестов без окна. Остались: SettingsRequested, TutorialRequested, TutorialSkipRequested, TutorialSpeakerToggled (пункты меню и кнопка пропуска обучения: другие задачи). Заглушки тел ShowSettingsMethodsPage/ShowSettingsHoldPage заменены вызовами внутренних методов вида (MainWindow.Flow.Misc.cs:98-99, вид: ShowMethodsPage 138, ShowHoldPage 146, без Show). Регистрации RegisterMiscFlowActions не менялись (подтверждено git diff). Тела ApplyHoldStep, ParseMethodState, ApplyMethodToggle остаются: их зовут регистрации.

Подъёмы вне файлов задачи: не нашлись, у обоих событий единственные подъёмы были на переведённых кнопках; кивки, покачивания, голос, регрессии и снимки этих событий не поднимают. PreGameChrome.Tutorial.cs существует, кнопок из списка задачи нет (0 вхождений Click/SetAction/Gesture), файл не правлен.

Новых фактов: 6 (FlowMiscButtonsTests.cs, все прошли: команды шагов, страниц и включателей, отсутствие обработчика Click и действия жеста, вид сам страницу не переключает, цель включателя следует подаче окна).

Размеры (строк кода, locfile.cjs): PreGameChrome.Settings.cs 199, MainWindow.Flow.Misc.cs 76 (было 77), FlowMiscButtonsTests.cs 136.

copy_check s49-misc f5d2hmisc: build exit 0; Core 978: 976 прошло, 2 пропущены, 0 отказов; Capture 93: все прошли; Voice 23: 22 прошло, 1 пропущен; View 1242: 1238 прошло, 4 отказа. View 1242 = ожидание 1236 плюс 6 новых фактов; отказы старые, см. ниже.

CS0067 (предупреждения как ошибки): после снятия подъёмов оба события стали для компилятора неиспользуемыми. Объявление SettingsHoldStepRequested (PreGameChrome.cs:1165) снимать нельзя: файл не из списка задачи (снимает z); объявление SettingsMethodToggled (PreGameChrome.Settings.cs:116) снимать нельзя: на него подписан неправляемый тест SettingsSwitchesScreenTests.cs:109, снятие ломает сборку всего тестового проекта View. В RebuildSettings оставлены два бездействующих чтения объявлений (строки 130-131) с комментарием; задача z снимает их вместе с объявлениями.

## Неверно или неточно

1. Отчёт T111f5d2a3-integration.md в копии не дописан: статус «в работе», раздела «Неверно или неточно» с перечнем заглушек в нём нет. Заглушки найдены по коду: MainWindow.Flow.Misc.cs:97-98, обе страницы вели через preGame.Show(Settings), то есть строили страницу удержания вместо нужной; заменены настоящими телами.
2. Ожидание «отказов 0» не подтвердилось: 4 старых теста без окна падают, их файлы не из списка задачи и не правлены (нажимают переведённые кнопки подъёмом ClickEvent и подписаны на события, подъёмы которых сняты): SettingsScreenTests.SettingsScreen_ValueText_StepsAndBackToMenu (ожидал [-1,1], получено пусто), SettingsSwitchesScreenTests.SettingsMethodsPage_SixRows_Values_ToggleEvent_AndBack (ожидал страницу 2, осталось 1), SettingsSwitchesScreenTests.SettingsScreen_BothPages_FitContentField_AndTargetLimit, SettingsSwitchesScreenTests.SettingsMethodsPage_ButtonsOneColumn_LabelsRightEdge. Прочие факты этих файлов прошли: SettingsError_ShownUntilNextPress, Hints_AssembledBySwitches_ThreeCases, Accessors_GiveNullAfterLeavingScreen, SettingsScreen_HeaderBackButton_SaysBackToMenu_AndDeclaresBack.
3. Возможная смена поведения рассмотрен и отклонён: включатель раньше вычислял новое значение в момент нажатия, теперь цель фиксируется при построении кнопки; после каждой подачи окна экран перестраивается (SetTuning), цель всегда актуальна, расхождений нет.
4. Мелочь в фактах (facts-t111f5d2-raise.md, раздел 1): элемент SettingsHoldStepRequested записан как «BandItem (ПК.Settings.cs:179)», по факту строка 179 содержала весь SetBand из трёх кнопок; по сути верно, сместились только номера строк после правки.

## Пропущено

Нет.
