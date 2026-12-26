# Факты T111f12a: мост нажатия жестом (Click для кнопки без команды)

Дата: 2026-12-26. Разведка, только чтение.

## 1. Мост

- tools/player/GestureController.cs:336-348, метод Activate: строка 338 поднимает Activated всегда; строки 339-342: на элементе с FlowDecl.Kind контроллер останавливается; строки 344-347: кнопке без команды поднимается button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)).
- Вызовы Activate: GesturePressSink.ActivateTarget, tools/player/GestureController.cs:361-362; источник нажатий tools/player/GesturePresses.cs:23 («нажатие цели: событие Activated и мост Click/Action»).
- Подписчики Activated: tools/player/Input/GestureInput.cs:37 (командный путь: там же 73-94, без команды return, комментарий 68-72 «контроллер поднимает Click кнопки без команды»); tools/player/Startup/WindowCommandInput.cs:108 (окно: MainWindow.Input.cs:123-137, строка activate журнала и зачёт шага кивка по ReferenceEquals с учебной кнопкой); tools/player/Features/TutorialFeature.cs:86 (фича обучения: 215-222, правило TutorialActivationRule); tools/player/Regression/PreGameRegression.cs:130 (регрессия считает нажатия кивком). Тесты: см. раздел 4.

## 2. Правило сбора целей

- tools/player/Features/GestureTargetScanner.cs:106-108: цель = видимый элемент, Tag не «no-gesture» и (кнопка с IsEnabled или некнопочный элемент с FlowDecl.GetKind != null). Границы окна: 112-116.
- Корни сканирования паузы и итогов: 64-74 (полоса итогов, экраны паузы, меню паузы), кнопка «Нет» шапки первой: 75-86. Полосы HUD в эти корни не входят; кнопка «Нет» исключение по решению ведущего (комментарий 55-63).
- Обучение: у пре-гейм экранов корень жестов вида, регрессия находит учебную кнопку в нём (tests/DanceLab.View.Tests/../../tools/player/Regression/PreGameTutorialStepsRegression.cs:84-92).

## 3. Таблица элементов

| Элемент | Где строится | Цель жеста | Команда | Кто обрабатывает нажатие |
|---|---|---|---|---|
| Учебная «Нажмите жестом» | tools/player/TutorialView.cs:153-155 (MakeTargetButton, до шага Collapsed) | да (Tag нет) | нет | Click-обработчика в коде нет; зачёт шага через Activated: окно MainWindow.Input.cs:128-136 (кивок) и TutorialFeature.cs:215-222 + TutorialActivationRule.cs:19-36 (вторая рука, нога, удержание). Мост для неё функционально пустой |
| «Пропустить» обучения | tools/player/TutorialView.cs:149-151 | да | да, Press + Target TutorialSkip | таблица команд (GestureInput, GestureInput.cs:86-93) |
| Микрофон шапки | Tag no-gesture: tools/player/HeaderView.cs:108 | нет | нет | свой Click: tools/player/PreGameChrome.cs:364 |
| Звук обучения шапки | Tag no-gesture: HeaderView.cs:118 | нет | нет | свой Click: PreGameChrome.cs:365 |
| Шестерёнка шапки | Tag no-gesture: HeaderView.cs:129 | нет | нет | свой Click: PreGameChrome.cs:367 |
| «Назад» шапки | tools/player/HeaderView.cs:94 | да | да, Back | таблица |
| Профиль шапки | HeaderView.cs:126 | да | да, Press | таблица |
| «Нет» шапки | tools/player/GameChrome.NoButton.cs:55, tools/player/NoButtonPlacement.cs:32 | да | да, Cancel | таблица |
| Кнопки меню паузы | tools/player/PauseMenuBand.cs:124 | да | да (по полосе) | таблица |
| Кнопки полосы итогов игрового оформления | tools/player/FinalBand.cs:95 (корень tools/player/GameChrome.cs:141) | да | да | таблица |
| Подложки затемнения экранов паузы | tools/player/PauseCameraScreens.cs:27-30 | нет (не кнопки) | нет | события PauseScreensCloseClick / PauseViewsCloseClick, подача команды мышью: tools/player/Startup/WindowViewParts.cs:116-117 |
| Кнопки «Старт»/«К трекам» финальной карточки окна (window.final) | tools/player/FinalScreenView.cs:73-74 | нет в сканируемых корнях (FinalBandRoot сканера = window.game.FinalBandRoot, tools/player/InputWindowHost.cs:48; это полоса FinalBand с командами) | нет | свои Click: tools/player/Startup/WindowViewParts.cs:111-112 (подают FlowCommand с источником Pointer) |
| Кнопки кольца ракурсов (AngleRing) | tools/player/Features/AngleRing.cs:113-125 (Tag = код камеры, кнопка строится только если файл камеры есть, 95-100) | зависит от корня: Tag не no-gesture, команды нет; по спеке кольцо видно только в отладке (specs/player/architecture.md:232) | нет | свой Click anglePicked (SwitchAngle, tools/player/Features/ViewsFeature.cs:81); в тестах без файлов камер кнопок нет, поэтому тест команд целей их не видит |
| Отладка «⚙» верхней полосы | tools/player/TopBand.cs:119-120 | нет (Tag no-gesture) | нет | свой Click DebugClick |
| Кнопка ракурса нижней полосы | tools/player/BottomBand.cs:155-156 | нет (Tag no-gesture) | есть Press (156) | таблица (но целью не становится из-за Tag) |
| Кнопки полос Band/ContentRows/PauseBandLayout | tools/player/Band.cs:134-142, ContentRows.cs:163-171, PauseBandLayout.cs:82 | да, если IsTarget | да, если item.Kind задан; ветки без команды у полос сняты (T111f11c, Band.cs:95-96) | таблица |

## 4. Зачёт учебной кнопки

Через событие Activated, не через Click: шаг кивка считает окно (MainWindow.Input.cs:128-136, подписка WindowCommandInput.cs:108), шаги «да» второй руки, ноги и удержания считает фича (TutorialFeature.cs:215-222, TutorialActivationRule.cs:22-35 сверяет LastConfirmSource с шагом). Мост Click на учебную кнопку поднимается, но обработчика Click у неё в tools/player нет: потеря моста её зачёт не меняет.

## 5. Тесты и мост

Сломаются без моста (да):
- tests/DanceLab.View.Tests/GestureInputActivatedTests.cs:113-129, факт (б): кивок на кнопке без команды поднимает Click (счётчик 1), раковина пуста. Прямая проверка моста. Факт (а) 92-111 без моста тоже проходит (Click не поднимается и так).
- tests/DanceLab.View.Tests/GestureHoldTests.Press.cs:54,61,70 и GestureHoldTests.Nod.cs:53,61,70: Assert на leftClicks у кнопок без команды (Helpers 114-134 строит кнопки без SetKind). Да, сломаются.
- tests/DanceLab.View.Tests/TutorialFeatureTests.Practice.cs:97 и 132: Assert.Single(clicks) у учебной кнопки (кнопка с обработчиком счётчика, BuildTarget 144-156). Сами шаги засчитываются через Activated (100, 135), сломается только проверка счётчика кликов. Да для этих фактов.
- tests/DanceLab.View.Tests/GestureSideArmFootInputTests.Helpers.cs:171-181: кнопка-цель без команды со счётчиком Click; факты этих частей, проверяющие счётчик, зависят от моста (тела не все вычитаны: частично подтвердил).

Не сломаются (нет):
- ConfirmMethodsMaskTests (AllEnabled.cs:35, CursorHold.cs:25, Foot.cs:27, Nod.cs:28, SideArm.cs:27): считают только Activated.
- GestureHeadTests.Step.cs:41,112, GestureHeadWithoutHandTests.cs:38, GestureHoldTests.Progress.cs:25,54 и Reset.cs:25,53: только Activated.
- PointerInputTests.cs:6-7,67-128: мышиный путь сам поднимает ClickEvent, моста не касается.
- PointerInputElementTests.cs:98-122: сам RaiseEvent(ClickEvent) на кнопке с командой.
- MainWindowFlowWiringTests.BackButton.cs:68-76: зовёт gestureInput.Activated напрямую; кнопка с командой (HeaderView.cs:94).
- GestureTargetsHaveCommandsTests, GestureTargetsTree, LayoutFitsTargets: проверяют команды целей, мост не трогают. LayoutFitsTargets файл не открыт: не подтвердил.

## 6. Тест «у каждой цели есть команда»

- tests/DanceLab.View.Tests/GestureTargetsHaveCommandsTests.cs:34-46 (24 экрана до игры), 51-55 (варианты полос и рядов), 62-102 (игровое оформление: верх, низ, меню паузы, полоса итогов, страницы положений, «Ракурсы эталона», ряд второго ракурса).
- Перечень исключений (заголовок 3-7): кнопка отладки, сегменты скорости, ползунок кадра, клик по подложке затемнения, учебная кнопка «Нажмите жестом». В факте (в): allowed = отладка и ползунок кадра (77-81), сегменты уже с Press (78), Overlay без команды (80). Проверка в обе стороны (8-9).

## Подтверждено

1. Мост целиком: GestureController.cs:336-348 и 361-362; Activated поднимается до проверки команды.
2. Подписчики Activated: GestureInput.cs:37, WindowCommandInput.cs:108 (окно), TutorialFeature.cs:86, PreGameRegression.cs:130.
3. Правило сбора: GestureTargetScanner.cs:106-108.
4. Учебная кнопка «Нажмите жестом» без команды и без своего Click; зачёт шагов через Activated двумя подписчиками; мост на неё функционально не нужен.
5. Спека прямо называет мост и этот вопрос: specs/player/architecture.md:228 «контроллер поднимает Click (мост; проверка целей жеста на всех экранах и снятие моста: задача T111f12a)», перечень прямых входов 229-239 (кольцо ракурсов 232, микрофон и звук обучения шапки 234).
6. Тесты, падающие без моста: GestureInputActivatedTests (б), GestureHoldTests.Nod/Press (счётчики Click), TutorialFeatureTests.Practice (счётчик Click), часть фактов GestureSideArmFootInputTests.

## Неверно или неточно

1. Бриф предполагал цели без команды среди «кнопки паузы и итогов (GameChrome*, PauseCameraScreens, FinalOverlay)»: пауза и итоги игрового оформления целиком с командами (PauseMenuBand.cs:124, FinalBand.cs:95, GameChrome.NoButton.cs:55), подложки затемнения не кнопки (PauseCameraScreens.cs:27-30). Финальная карточка window.final без команд, но в сканируемые корни не входит (InputWindowHost.cs:48).
2. Переключатели шапки (PreGameChrome.cs:364-367) не цели: Tag no-gesture ставит HeaderView.cs:108,118,129; строки 360-367 это подписки Click, а не цели жеста.

## Пропущено

1. Полные тела GestureSideArmFootInputTests: какие именно факты считают счётчик Click, не вычитаны (бюджет).
2. LayoutFitsTargets.cs не открыт; роль подтверждена по использованию GestureTargetsHaveCommandsTests.cs:120 и комментарию 10-14.
3. Принадлежность кнопок кольца AngleRing к сканируемым корням на живом экране при наличии файлов камер: не подтвердил; единственный найденный в коде кандидат «цель жеста без команды» кроме учебной кнопки, по спеке отладочный (architecture.md:232).
