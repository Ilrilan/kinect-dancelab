# T111f4, разведка 2: настройка сцены и быстрая проверка (24.12.2026)

Назначение: факты для подпунктов контракта T111f4 «внутренние шаги экранов как шаги состояний» (`specs/player/trial-architecture.md`) по областям настройки сцены и быстрой проверки; дополняет общий список `facts-t111f4-bridges.md`. Собрано исполнителем-разведчиком (только чтение кода) 24.12.2026 на основной ветке 84431bb. Итог разведчика: перечисление стадий из 7 значений с таблицей входов и выходов и таймерами; пары ответов «да» и «нет» по шагам и дословный мост кивка; писатели полей быстрой проверки, ошибка, успех и условие самостоятельного открытия; открытие и закрытие параметров сцены и экрана 3D; пять неясных пунктов. Не собрано: кто вызывает тик полной настройки по сенсору, полный список зовущих отказа от настройки, контекст вызова быстрой проверки в MainWindow.Startup.cs. Ведущий принял отчёт как собрание фактов; сверка формулировок с кодом делается при написании подпунктов. Ниже отчёт разведчика.

# T111f4: разведка 2, настройка сцены и быстрая проверка (факты)

Дата: 24.12.2026. Только чтение кода tools/player_trial, без правок и рекомендаций.

## 1. Настройка сцены: стадии

Перечисление SceneSetupStage: tools/player_trial/SceneSetup/SceneSetupStage.cs:10-25, значения по порядку: Diagonal, Ready, Place, Points, Retry, AccuracyLow, Done.

Поля: MainWindow.cs:666 (sceneSetupActive), MainWindow.cs:669 (sceneSetupStage = SceneSetupStage.Diagonal). Читаются/пишутся фичей через ISceneSetupHost (Features/SceneSetupFeature.cs:101-102, get/set на host.SceneSetupActive / host.SceneSetupStage).

Константы таймингов: MainWindow.cs:649 SetupPlaceSettleSec = 1.0; MainWindow.cs:659 SceneSetupPauseSec = 4.0; MainWindow.cs:663 SceneSetupDoneSec = 4.0; MainWindow.cs:656 AccuracyLowNodDelaySec = 1.5; SetupMaxRounds = 2 (MainWindow.cs:652).

Таблица стадий. Все методы в Features/SceneSetupFeature.cs, кроме решателя (MainWindow.Solver.cs). Тик, StepSceneSetup (SceneSetupFeature.cs:496), зовётся из SceneSetupDriver (Regression/SceneSetupDriver.cs:29, 70-78) через ISceneSetupDriverHost.Step (SceneSetupFeature.cs:87).

| Стадия | Вводит метод (файл:строка) | Из какой стадии | Чем выводит | В какую стадию |
|---|---|---|---|---|
| Diagonal | StartSceneSetup (SceneSetupFeature.cs:134-137) | старт (извне) | кивок или кнопка «Дальше» (GoSceneSetupNext, guard 183) | Ready (190) |
| Ready | GoSceneSetupNext (SceneSetupFeature.cs:181-190) | Diagonal | кивок или кнопка «Готов» (GoSceneSetupReady, guard 217) | Points через BeginSceneSetupPoints (232, 237-239) |
| Place | BeginSceneSetupPlace (SceneSetupFeature.cs:257-260) | Points (из SolveSceneSetup, MainWindow.Solver.cs:149) | тик: выдержка SetupPlaceSettleSec в зоне (StepSceneSetupPlace, 280-302) | Points через BeginSceneSetupPoints (300) |
| Points | BeginSceneSetupPoints (SceneSetupFeature.cs:237-239) | Ready, Place, Retry | тик: 5 принятых показов, затем SolveSceneSetup (637); пауза круга SceneSetupPauseSec, потом второй круг с места центра (530-542) | Place или Retry или AccuracyLow (решатель) |
| Retry | SolveSceneSetup (MainWindow.Solver.cs:92) | Points (решатель не сошёлся) | кнопка «Повторить показ» (RestartSceneSetupShow, guard 330) | Points через BeginSceneSetupPoints (337) |
| AccuracyLow | SolveSceneSetup (MainWindow.Solver.cs:179) | Points (кругов больше SetupMaxRounds) | кнопка/кивок «Повторить настройку» (RestartSceneSetup, guard 429-449) или «Сохранить как есть» (KeepSceneSetupAsIs, guard 463) | Ready (449) или Done (483 через ShowSceneSetupDone 481) |
| Done | ShowSceneSetupDone (SceneSetupFeature.cs:481-483) | AccuracyLow (KeepSceneSetupAsIs 472) и успех решателя | таймер: тик Done и clock >= doneUntil (512-516) зовёт FinishSceneSetup (641), кивок/голос/кнопка «Готов» тоже | FinishSceneSetup: Show(Menu) (648) |

Show экрана: только в StartSceneSetup, preGame.Show(PreGameScreen.SceneSetup) (SceneSetupFeature.cs:168); остальные шаги меняют содержимое экрана без Show. FinishSceneSetup, Show(Menu) (SceneSetupFeature.cs:648) при условии CurrentScreen == SceneSetup (646).

Стадия Done, кто и через сколько ведёт в меню: автоматический уход по таймеру SceneSetupDoneSec = 4.0 с (MainWindow.cs:663) из тика StepSceneSetup (SceneSetupFeature.cs:512-516) через FinishSceneSetup (641-649); раньше, кивок, голос или кнопка «Готов» (комментарий 479-480).

## 2. Настройка сцены: ответы «да» и «нет»

Пары HeadAnswer (да, нет) ставит окно шага в PreGameChrome.SceneSetup.cs (метод построения полосы шага). На шагах Points и Place пары нет: HeadAnswer остаётся (null, null), кивок и покачивание ничего не делают (PreGameChrome.SceneSetup.cs:368-372).

| Шаг | Пара | Что делает «да» | Что делает «нет» |
|---|---|---|---|
| Diagonal | (GoNext, null), строка 308 | GoNext (определён выше в том же методе, строит полосу с кнопкой «Дальше», PreGameChrome.SceneSetup.cs:295-298); покачивание, как прежде, ведёт в меню (комментарий 308) | null: ничего (комментарий 308) |
| Ready | (GoReady, null), строка 320 | GoReady вызывает SceneSetupReady (316) | null: ничего (320) |
| Retry | (GoRetry, null), строка 332 | GoRetry вызывает SceneSetupRetry (328) | null: ничего (332) |
| AccuracyLow | (GoRestart, GoKeep), строка 351 | GoRestart вызывает SceneSetupRestart (340) | GoKeep вызывает SceneSetupKeep (345) |
| Done | (GoDone, null), строка 364 | GoDone вызывает SceneSetupFinishRequested (359) | null: ничего (364) |

Подписи кнопок полосы: Diagonal «Дальше ›» (297), Ready «Готов» (319), Retry «Повторить показ» (331), AccuracyLow «Повторить настройку» и «Сохранить как есть» (348-350), Done «Готов» (362).

Мост кивка: MainWindow.Input.cs:492-502, действие "LegacyHeadYes":
    actions.Register("LegacyHeadYes", step =>
    {
        if (step.Command.Source == FlowSource.Gesture
            && sceneSetupActive && sceneSetupStage == SceneSetupStage.AccuracyLow
            && !SceneSetupAccuracyLowNodAllowed())
        {
            return; // в первые AccuracyLowNodDelaySec шага кивок ничего не делает (S130, T110af3b); голосовое «да» задержки не имеет и сегодня, различие живёт в мосте до T111f4
        }

        AnswerHead(true);
    });
Читает: step.Command.Source (сравнение с FlowSource.Gesture), sceneSetupActive, sceneSetupStage, результат SceneSetupAccuracyLowNodAllowed(). «Нет» без условия: MainWindow.Input.cs:503, actions.Register("LegacyHeadNo", step => AnswerHead(false)).

SceneSetupAccuracyLowNodAllowed (Features/SceneSetupFeature.cs:419-423): true, если sceneSetupAccuracyLowOpenedAt не NaN и sceneSetupClock - sceneSetupAccuracyLowOpenedAt >= AccuracyLowNodDelaySec; читает поля sceneSetupAccuracyLowOpenedAt и sceneSetupClock, константа AccuracyLowNodDelaySec = 1.5 (MainWindow.cs:656). Момент открытия шага пишется в MainWindow.Solver.cs:178 при входе в AccuracyLow.

## 3. Быстрая проверка

Файл: tools/player_trial/Features/SceneCheckFeature.cs (класс SceneCheckFeature, строка 153). Три точки: SceneCheckPoints = { (0.25, 0.75), (0.75, 0.25), (0.5, 0.5) } (строка 179), допуск SceneCheckTolM = 0.10 м (182), итог на экране SceneCheckDoneSec = 3.0 с (186).

Поля (строки 189-195): sceneCheckActive (189), sceneCheckIndex (192), sceneCheckErrors = new double[3] (195).

| Поле | Кто пишет | Где |
|---|---|---|
| sceneCheckActive = true | StartSceneCheck | SceneCheckFeature.cs:386 |
| sceneCheckActive = false | FinishSceneCheck (после третьей точки) | SceneCheckFeature.cs:494 |
| sceneCheckActive = false | SkipSceneCheck («Позже») | SceneCheckFeature.cs:515 |
| sceneCheckIndex = 0 | StartSceneCheck | SceneCheckFeature.cs:387 |
| sceneCheckIndex++ | StepSceneCheck после принятой точки | SceneCheckFeature.cs:466 |
| sceneCheckErrors[i] | StepSceneCheck: ScreenSolver.ResidualM по GestureScreenPlane(), вне плоскости NaN | SceneCheckFeature.cs:462-464 |
| sceneCheckErrors (сброс) | StartSceneCheck: Array.Clear | SceneCheckFeature.cs:392 |

Переход на следующую точку, тик сенсора StepSceneCheck (строка 408): часы sceneCheckClock идут (437), трекер руки sceneCheckTracker.Update (439), приём через sceneCheckAccept.Feed (445, тот же SceneSetupShowAccept, что в полной настройке); принятая точка пишет ошибку (462), сигнал Asterisk (465), sceneCheckIndex++ (466); третья точка зовёт FinishSceneCheck (473).

При ошибке (средняя выше допуска): FinishSceneCheck (480-509) ставит SetSceneCheckOverTolerance(true) (507) и результат (508); запись проверки в файл сцены не делается (комментарий 478-479); дальше предложение «Настроить сцену» и «Позже» теми же кнопками, что на варианте без экрана (504-506): «Настроить сцену» идёт в StartSceneSetup через цель SceneSetupRequested (MainWindow.Flow.Scene.cs:101), «Позже» в SkipSceneCheck через цель SceneCheckSkipped (MainWindow.Flow.Scene.cs:96). Итог не принят и не записан: sceneCheckActive уже false (494), экран остаётся SceneCheck.

При успехе (средняя не больше допуска): результат пишется в сцену WithCheck и SaveScene (498-499), sceneCheckDoneUntil = clock + SceneCheckDoneSec (500); тик сам открывает меню по таймеру (410-420: Show(Menu) в 419).

SkipSceneCheck (513-521): sceneCheckActive = false, SetSceneCheckOverTolerance(false), Show(Menu) если экран SceneCheck (517-519). Мост: MainWindow.Flow.Scene.cs:96 (Targets.SceneCheckSkipped), окно: MainWindow.SceneCheck.cs:33.

Открытие само после входа: OpenSceneCheckAfterLogin (362-378), условие строка 364: session == null или CurrentScreen != Menu, выход, т.е. открывается только при session != null && CurrentScreen == Menu (экран SceneCheck, 372, без экрана сцены; иначе StartSceneCheck, 377). Зовут: Features/LoginFeature.cs:746 (после входа) и Features/TutorialFeature.cs:424 (после обучения), методы-обёртки LoginFeature.cs:123 и TutorialFeature.cs:125. Ещё один вызов StartSceneCheck(): MainWindow.Startup.cs:191 (контекст не читал).

## 4. Параметры сцены и экран 3D

Файлы: тело фичи параметров, Features/SceneCheckFeature.cs (в классе той же фичи, докстринг 150-152: «Быстрая проверка сцены и параметры сцены»); файл Features/SceneFeature.cs, данные сцены и пола (UpdateScene 315, TrackFloorY 259, CollectFloorSample 198), экраны он не показывает. Экран строит PreGameChrome: Show(SceneParams) → RebuildSceneParams (PreGameChrome.Navigation.cs:213-214), Show(Scene3d) → RebuildScene3d (Navigation.cs:219-220).

| Экран | Открытие | Закрытие |
|---|---|---|
| SceneParams | цель Targets.SceneParamsOpen → node.OpenSceneParams() (MainWindow.Flow.Scene.cs:97); тело OpenSceneParams (MainWindow.Flow.Scene.cs:74-78): SetScene(scene), Show(PreGameScreen.SceneParams) | «‹ Назад» шапки: HeaderBack → preGame.GoBack() (MainWindow.Input.cs:520), GoBack для SceneParams ведёт Show(Menu) (PreGameChrome.Navigation.cs:270-275). Кнопки полосы экран не закрывают |
| Scene3d | цель Targets.Scene3dOpen → node.OpenScene3d() (MainWindow.Flow.Scene.cs:102); тело OpenScene3d (Features/SceneSetupFeature.cs:173-177): SetScene(scene), Show(PreGameScreen.Scene3d); тик людей UpdateScene3d (SceneSetupFeature.cs:666-689) | та же шапка: GoBack, case Scene3d → Show(Menu) (PreGameChrome.Navigation.cs:273-275) |

Команды полосы SceneParams (BuildSceneParamsBand, PreGameChrome.SceneParams.cs:203-287):
- режим диагонали: ступени «43/50/55/65» с целями Targets.SceneParamsDiagonalStep(:ступень) (248); «Высота сенсора ›» с целью Targets.SceneParamsHeight (253); «Сохранить» с целью Targets.SceneParamsSave (257).
- Confirm = «Сохранить»: мост Targets.SceneParamsSave → node.ApplySceneParamsSave() (MainWindow.Flow.Scene.cs:98, комментарий «мост: без Show») → окно MainWindow.SceneCheck.cs:28 → фича ApplySceneParamsSave (Features/SceneCheckFeature.cs:303-337): пишет выбранную диагональ (306-310) и/или высоту сенсора (312-329) в сцену, затем SaveScene (336, тело 277-297). Show нет: экран SceneParams остаётся открытым, закрытие только шапкой.
- Cancel как кнопки в полосе нет. Вариант «Сцена не настроена» (SceneKnown == false, 117-143): текст «Сцена не настроена» (123-130), кнопка «Настроить сцену» с целью Targets.SceneSetupRequested (137) → StartSceneSetup (тот же пункт главного меню); HeadAnswer = (OpenSetup, null) (141), OpenSetup зовёт SceneSetupRequested (132-135).
- На параметрах с известной сценой HeadAnswer = (null, null) (PreGameChrome.SceneParams.cs:93): кивок и покачивание ничего не делают.
- Режим высоты (211-242): «− 1 см», «+ 1 см», «по сенсору», «‹ Диагональ», прямые Action без целей таблицы (237-240), «‹ Диагональ» возвращает режим полосы на диагональ (231-235).

## 5. Что непонятно

1. Regression/SceneSetupDriver.cs, класс, который ведёт тик полной настройки через ISceneSetupDriverHost (поверхность объявлена в Features/SceneSetupFeature.cs:76-87), лежит в папке Regression: по коду однозначно не сказать, игровой это компонент или только драйвер регрессий.
2. Регистрации MainWindow.Flow.Scene.cs:103-107 (SceneSetupNext/Ready/Retry/Restart/Keep) в комментариях названы «мост», но зовут методы фичи, а не Legacy…: какие строки T111f4 считает снимаемыми строками-мостами, из кода не определяется.
3. Кто вызывает тик StepSceneSetup по сенсору (вызов driver/host.Step), в перечитанных файлах не найдено; найден только член поверхности ISceneSetupDriverHost.Step (SceneSetupFeature.cs:87).
4. AbandonSceneSetup (SceneSetupFeature.cs:656-662) ничего не показывает, «ведёт тот, кто зовёт» (652-655); полный список зовущих не собирался.
5. Отдельной Cancel-цели у Scene3d и SceneParams в перечитанных файлах нет, выход только шапкой; полнота списка выходов не проверялась.
