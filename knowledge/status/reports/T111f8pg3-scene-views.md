# T111f8pg3: виды-части экрана до игры, шаг 3: настройка сцены, параметры сцены, 3D сцена

Дата: 25.12.2026
Статус: в работе

## План

1. Прочитать куски конструктора PreGameChrome и объявления полей.
2. Вынести SceneSetupView, SceneParamsView, Scene3dView.
3. Переходники в классе, тесты, полная проверка.

## Ход работы

- Прочитаны куски конструктора: строки 579-590 (параметры), 592-675 (настройка), 677-683 (3D);
  объявления полей строк 112-208. PreGameChrome.cs до: 624 строк кода.
- Созданы SceneSetupView.cs, SceneParamsView.cs, Scene3dView.cs.
- В PreGameChrome.cs: 12 полей стали переходниками (sceneSetupScreen, sceneSetupView, sceneSetupFrame,
  sceneSetupTexts, sceneSetupPointsLayer, sceneSetupDots, sceneSetupRingTrack, sceneSetupRing,
  sceneSetupPlacePanel, sceneSetupLowInstructions, sceneSetupLowInstructionLines, scene3dCaption);
  добавлены поля подвидов sceneParamsView, sceneSetupScreenView, scene3dView; куски конструктора
  заменены созданием подвидов на прежних местах; sceneSetupPair = sceneSetupScreenView.Pair.
- Отклонение: имя поля подвида SceneSetupView не sceneSetupView (коллизия с переходником Canvas
  с прежним именем), выбрано sceneSetupScreenView; читатели не менялись.
- Рефлексия: grep GetField по всем 12 именам в tests и tools: совпадений нет, правок не нужно.

## Сделано

Подвиды (все в tools/player_trial/, namespace PlayerTrial):

- SceneSetupView.cs, 124 строки кода: экран настройки, макет, колонка текста, рамка, панель
  пары (свойство Pair), шаг места, шаг показов. Параметры: root, sceneSetupHint, sceneSetupCounter,
  sceneSetupResult, sceneSetupPlaceTitle, sceneSetupPlaceRemaining, sceneSetupTopStrip.
- SceneParamsView.cs, 22 строки кода: колонки таблицы; параметр sceneParamsTable.
- Scene3dView.cs, 17 строк кода: подпись Caption; параметры scene3dScreen, scene3dCanvas.

Таблица «элемент: уехал или переходник» (все переходники в PreGameChrome.cs, прежние имя,
тип, доступность):

- sceneSetupScreen: уехал (Screen), переходник;
- sceneSetupView: уехал (Layout), переходник;
- sceneSetupFrame: уехал (Frame), переходник;
- sceneSetupTexts: уехал (Texts), переходник;
- sceneSetupPointsLayer: уехал (PointsLayer), переходник;
- sceneSetupDots: уехал (Dots), переходник;
- sceneSetupRingTrack: уехал (RingTrack), переходник;
- sceneSetupRing: уехал (Ring), переходник;
- sceneSetupPlacePanel: уехал (PlacePanel), переходник;
- sceneSetupLowInstructions: уехал (LowInstructions), переходник;
- sceneSetupLowInstructionLines: уехал (LowInstructionLines), переходник;
- scene3dCaption: уехал (Caption), переходник;
- SceneSetupTargetFractions: осталась константой класса;
- sceneSetupHint, sceneSetupCounter, sceneSetupResult, sceneSetupPlaceTitle,
  sceneSetupPlaceRemaining, sceneSetupTopStrip, sceneParamsTable, scene3dScreen,
  scene3dCanvas: не уезжали, пришли параметрами;
- sceneSetupPair: осталось полем класса, присваивается sceneSetupScreenView.Pair.

Строки кода главного файла класса: до 624, после 534.

Правки строк объявлений в других частях класса: нет (все части не менялись, читатели
PreGameChrome.SceneSetup.cs, PreGameChrome.Scene.cs, PreGameChrome.Navigation.cs прежние).

Тесты: tests/DanceLab.View.Tests/SceneSetupViewTests.cs (7 фактов), SceneParamsViewTests.cs
(2 факта), Scene3dViewTests.cs (2 факта); всего 11 новых фактов.

Числа проверки: Core Passed! 1088 (2 пропуска), Capture Passed! 93, Voice Passed! 22
(1 пропуск), View Passed! 2247 (0 пропусков); сборка без ошибок и предупреждений
(build exit 0, test exit 0). Число View до моих фактов в копии было 2236 (2236 + 11 = 2247),
бриф ждал 2231: основная ветка ушла вперёд.

## Неверно или неточно

- Имя поля подвида SceneSetupView: бриф велел `sceneSetupView.Pair`, но Canvas-переходник
  обязан сохранить прежнее имя sceneSetupView; поле и свойство с одним именем в одном классе
  невозможны, поэтому поле подвида названо sceneSetupScreenView, читатели не менялись.
- В тесте SceneParamsViewTests нулевые колонки проверяются как GridUnitType.Pixel
  (`new GridLength(0)` даёт Pixel): первый прогон ловил мои ошибки сборки теста
  (GridUnitType без using System.Windows; члена Absolute в перечислении нет), исправлено,
  третий прогон полный зелёный.

## Пропущено

нет

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка pg3): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2247 (2236 и 11 новых фактов), отказов 0.
- `SceneSetupView.cs` прочитан (построение сверен с прежним куском конструктора: слово в слово, порядок детей прежний); дифф класса прочитан: куски конструктора заменены созданием подвидов на прежних местах, между вторым и третьим куском остались подписки корня, экран «Мерки» и поле имени.
- Отступление исполнителя принято, неточность брифа ведущего: бриф предлагал поле подвида с именем `sceneSetupView`, но это имя занято переходником к макету экрана (прежнее поле `sceneSetupView`); поле подвида названо `sceneSetupScreenView`.
- Поиск по полю рефлексией для двенадцати имён-переходников: совпадений нет.
- Размеры: `PreGameChrome.cs` 624 → 534 (минус 90), `SceneSetupView.cs` 124, `SceneParamsView.cs` 22, `Scene3dView.cs` 17.
- Два первых прогона падали на ошибках в новом тесте (директива using, несуществующий член перечисления), третий зелёный. Прогон с окном (набор «экраны до игры») выполняется ведущим после слияния волны.
