
# T111f5d2zE: оставшиеся кнопки объявляют команды

## Прогресс

- Старт: читаю ядро (Targets/PlayerFlow Login и Scene).
- Готово: ядро (константы LoginPickProfile, SceneParamsHeightDown/Up/BySensor, SceneParamsDiagonalMode; клетки строк Login и SceneParams), вид (AddCommandLoginButton и 4 замены кнопки «Выбрать профиль»; полоса высоты без локальных функций, 4 внутренних метода вида), окно (OpenProfilesFromLogin и 4 метода Scene, 5 регистраций).
- Дальше: тесты (строки ядра, счётчики 69/97/385, FlowLoginButtonsTests, новый FlowSceneParamsHeightButtonsTests, GestureTargetsTree), затем сборка и copy_check.
- Готово: тесты обновлены (строки Login +1 клетка и +1 цель; Scene +4 клетки и +4 цели, счётчики 18/8/20; вариантов 390 в FlowMachineRowsFindTests; FlowLoginButtonsTests (а) и (б) проверяют Login.PickProfile; новый FlowSceneParamsHeightButtonsTests с 4 фактами; состояние полосы высоты в GestureTargetsTree.VariantStates; заглушка NodeStub +5 членов).
- Внимание: числа 69 и 97 литералами в тестах не найдены (grep по обоим каталогам тестов), это суммы по семействам; обновлены те, что записаны: имена/клетки по семьям и 385→390.
- Риск: tests/DanceLab.View.Tests/SceneParamsHeightScreenTests.cs (кликает кнопки полосы, ожидая обработчик Click) и FlowSceneButtonsTests.cs (факт (в): «‹ Диагональ» Assert.Null(FlowDecl.GetKind)) вне перечня брифа, править их запрещено; они проверяют старое поведение и упадут. Отмечаю в отчёте.
- Дальше: сборка View.Tests, затем copy_check.

## Итог

### Подтверждено

- Ядро: Targets.PreGame.Login.cs:26 LoginPickProfile; PlayerFlow.PreGame.Login.cs:33 клетка Login.PickProfile (Login, экран Profiles); Targets.PreGame.Scene.cs:29-38 четыре константы; PlayerFlow.PreGame.Scene.cs:38-41 четыре клетки SceneParams (тот же экран). Мостов не добавлено.
- Вид: PreGameChrome.Login.cs помощник AddCommandLoginButton (рядом с MakeCommandButton), кнопка «Выбрать профиль» в трёх ветках и ветке без сенсора подаёт Press Login.PickProfile, Click и жеста нет; PickProfile осталась для пар HeadAnswer. PreGameChrome.SceneParams.cs: локальные функции Decrease/Increase/BySensor/BackToDiagonal сняты, тела слово в слово в четырёх внутренних методах вида StepSensorHeightDown/StepSensorHeightUp/SelectHeightBySensor/ShowDiagonalBand (рядом с OpenHeightBand), четыре BandItem с командами.
- Окно: MainWindow.Flow.Login.cs ILoginFlowNode.OpenProfilesFromLogin, регистрация Login.PickProfile, явная реализация зовёт OpenProfiles (то же, что подписка ProfileOpened, подписка не тронута); MainWindow.Flow.Scene.cs четыре члена ISceneFlowNode, четыре регистрации, реализации зовут методы вида.
- Тесты: строки Login 14 клеток/13 целей, Scene 20 клеток/18 целей (SceneParams 8); вариантов 390 (FlowMachineRowsFindTests.cs:217); FlowLoginButtonsTests (а) и (б) проверяют Login.PickProfile; новый tests/DanceLab.View.Tests/FlowSceneParamsHeightButtonsTests.cs, 4 факта; состояние «Параметры сцены: полоса высоты» в GestureTargetsTree.VariantStates; NodeStub +5 членов.
- Числа 69 и 97 литералами в тестах не записаны (это суммы по семействам; поиск grep по обоим каталогам тестов, ASCII-шаблоны), обновлены записанные места: имена/клетки по семьям и 385->390.
- Прогон copy_check s52-ze f5d2ze: сборка 0 ошибок 0 предупреждений; Core 985 (983 прошло, 2 skip, отказов 0); Capture 93 (0 отказов); Voice 23 (22 прошло, 1 skip); View всего 1364 (1360 было +4 новых факта), прошло 1361, отказов 3 (см. ниже); новые факты и обход дерева полосы высоты зелёные.

### Неверно или неточно

- Ожидание брифа «отказов 0» не сбылось: два тестовых файла вне перечня задачи проверяют старое поведение кнопок полосы высоты и падают. Править их запретом брифа нельзя.
  - tests/DanceLab.View.Tests/SceneParamsHeightScreenTests.cs: HeightSteps_BySensor_ResetsSelection (строка 323: «выбор <по сенсору> не дошёл до свойства») и HeightSteps_OneCentimetreFromMeasured_ClampedAndCommittedBySave (строка 210: ожидает 1,13 после клика «+ 1 см»), тесты кликают кнопки полосы через Click, обработчиков больше нет: действия ведёт таблица.
  - tests/DanceLab.View.Tests/FlowSceneButtonsTests.cs: SceneParamsDiagonalSteps_DeclareBuilders_OthersKeptAsActions (строка 164): Assert.Null(FlowDecl.GetKind) на «‹ Диагональ», теперь у кнопки Press SceneParams.DiagonalMode, как требует контракт.
  - Исправление: в первом тесте нажимать через подачу команды таблицы (или вызов метода вида), во втором заменить факт на AssertCommand «‹ Диагональ» -> SceneParams.DiagonalMode; файлы, на отдельную задачу.

### Пропущено

- Ничего из перечня брифа; все шесть пунктов выполнены.

## Дополнение: перевод двух старых тестов

- tests/DanceLab.View.Tests/SceneParamsHeightScreenTests.cs:113-119, помощник ClickBandButton переписан: кнопка находится по подписи как прежде, дальше читается цель команды (FlowDecl.GetTarget) и зовётся тот же метод вида, который ведёт действие таблицы: SceneParamsHeightDown -> StepSensorHeightDown, SceneParamsHeightUp -> StepSensorHeightUp, SceneParamsHeightBySensor -> SelectHeightBySensor, SceneParamsDiagonalMode -> ShowDiagonalBand; RaiseEvent(ButtonBase.ClickEvent) убран. Комментарий помощника переписан (нажатие по объявленной команде, T111f5d2ze). Остальные факты файла не тронуты.
- tests/DanceLab.View.Tests/FlowSceneButtonsTests.cs:158-180, факт (д): вместо Assert.Null(FlowDecl.GetKind)/NotNull(Gesture.GetAction) на «‹ Диагональ» стоит AssertCommand(ButtonOf(chrome, "‹ Диагональ")!, Targets.SceneParamsDiagonalMode); комментарий при OpenHeightBand заменён («возврат к диагонали подаёт команду таблицы, T111f5d2ze»); факт переименован в SceneParamsDiagonalSteps_DeclareBuilders_HeightBackDeclaresCommand; комментарий к факту обновлён (T111f5d2g + T111f5d2ze).
- Отклонение от текста брифа: ветка «иная цель» написана через Assert.Fail вместо Assert.True(false, ...), анализатор xUnit2020 запрещает Assert.True(false, ...) и рвёт сборку (замечено на первом прогоне: build exit 1, error xUnit2020, SceneParamsHeightScreenTests.cs(138)). Смысл сообщения сохранён дословно.
- Прогон copy_check s52-ze f5d2ze2 (повторный, финальный): сборка 0 ошибок 0 предупреждений; Core 985 (983 прошло, 2 skip, отказов 0); View 1364 (отказов 0); Capture 93 (отказов 0); Voice 23 (22 прошло, 1 skip). Первый прогон: 3 отказа View и build exit 1, старые тесты из несобравшегося DLL плюс xUnit2020, устранены правками выше. Код игры (src, tools) не менялся, git не тронут.
