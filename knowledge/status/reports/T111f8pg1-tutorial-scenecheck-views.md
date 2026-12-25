# T111f8pg1: TutorialView и SceneCheckMockView (виды-части экрана до игры, шаг 1)

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/pg1-tutorial-scenecheck

## Сделано

1. Подвид TutorialView, файл tools/player_trial/TutorialView.cs (115 строк кода): куски
   конструктора «экран обучения жестам» (бывшие строки 1022-1069) и «колонка текста шага»
   плюс «кнопки ряда 2» (1071-1091) перенесены слово в слово, в том же порядке, с
   комментариями. Параметры: root, tutorialInfoPanel, tutorialTitle (готовые элементы
   класса), tutorialDotsPanel и делегат Action buildDots (метод окна BuildTutorialDots).
   TargetButtons.MakeTargetButton, FlowDecl, GameStyle, GhostLengths, TuningSettings
   доступны напрямую. Подписок на события в этих кусках не было. Конструктор не длиннее
   80 строк кода, разделения построителями не потребовалось. Элементы открыты свойствами
   только с get: MentorPanel, StageScale, CursorLayer, CursorRing, CursorLine, Caption,
   DotsPanel, StepsLeft, HoldText, SkipButton, PracticeButton, Scene.
2. Подвид SceneCheckMockView, файл tools/player_trial/SceneCheckMockView.cs (56 строк
   кода): кусок «экран быстрой проверки сцены» (1093-1130) перенесён слово в слово.
   Параметры: sceneCheckScreen, sceneCheckView, sceneCheckRing, sceneCheckViewHost.
   Подвид создаёт точку и рамку, свойства Point, RingTrack, Frame только с get. Подписка
   sceneCheckViewHost.SizeChanged осталась в классе, той же строкой сразу после создания
   подвида; порядок детей (рамка в хосте, хост в экране) прежний.
3. Таблица «элемент: уехал или переходник» (читатели: PreGameChrome.Tutorial.cs,
   Navigation.cs, SceneCheck.cs через MockLayout, UpdateGridMetrics в главном файле):

   - tutorialMentorPanel: уехал (MentorPanel), переходник в главном файле;
   - tutorialStageScale: уехал (StageScale), переходник;
   - tutorialCursorLayer / tutorialCursorRing / tutorialCursorLine: уехали
     (CursorLayer / CursorRing / CursorLine), переходники;
   - tutorialCaption: уехал (Caption), переходник;
   - tutorialStepsLeft: уехал (StepsLeft), переходник;
   - tutorialHoldText: уехал (HoldText, с начальным текстом из TuningSettings), переходник;
   - tutorialSkipButton: строится в подвиде (SkipButton), переходник Button? в главном файле;
   - tutorialPracticeButton: строится в подвиде (PracticeButton), объявление в
     PreGameChrome.Tutorial.cs заменено переходником;
   - tutorialScene: строится в подвиде (Scene), объявление в PreGameChrome.Tutorial.cs
     (бывшая строка 218) заменено переходником;
   - tutorialDotsPanel: НЕ уехал, остался полем класса и пришёл параметром (причина в
     разделе «Неверно или неточно»);
   - tutorialSoundButton: в подвид не входит, осталось как было (кусок шапки);
   - TutorialColumnGapFrac: осталась константой класса;
   - sceneCheckPoint: уехал (Point), переходник в главном файле;
   - sceneCheckRingTrack: уехал (RingTrack, с инициализатором 48/6/Hidden), переходник;
   - sceneCheckFrame: строится в подвиде (Frame), переходник;
   - sceneCheckView: НЕ уехал, остался полем класса и пришёл параметром (причина там же);
   - sceneCheckScreen, sceneCheckRing, sceneCheckViewHost: не уезжали, пришли параметрами.

4. Главный файл tools/player_trial/PreGameChrome.cs: 792 строки кода до, 684 после.
   Правки строк объявлений в других частях класса, только на переходники:
   PreGameChrome.Tutorial.cs, бывшая строка 218 `private readonly GhostCanvas
   tutorialScene;` → `private GhostCanvas tutorialScene => tutorialView.Scene;`;
   бывшая строка 235 `private Button? tutorialPracticeButton;` → `private Button?
   tutorialPracticeButton => tutorialView.PracticeButton;`. Прочий код класса и другие
   файлы не менялись.
5. Тесты: tests/DanceLab.View.Tests/TutorialViewTests.cs, 5 фактов (панель наставника
   в корне, ряд 2 span 3, порядок детей подмостков и слоя курсора, текст удержания скрыт,
   порядок детей колонки и вызов делегата точек, кнопка «Пропустить» с командой Press и
   целью TutorialSkip, учебная кнопка скрыта) и SceneCheckMockViewTests.cs, 4 факта
   (три строки и девять колонок, хост в экране, порядок детей макета кольцо-контур /
   кольцо / точка, рамка несёт макет и сидит в хосте, размеры точки и контура кольца).
6. dead_fwd2.cjs: строк моего разбора с пометкой unused нет (единственная unused
   Features/LoginFeature.cs:122, чужая, не тронута).
7. Полный прогон bash /c/work/dancelab/.pm/copy_check.sh pg1-tutorial-scenecheck
   T111f8pg1: build exit 0, error 0; Passed! по всем четырём проектам: Core 1087
   (2 пропуска), Capture 93, Voice 22 (1 пропуск), View 2208, отказов 0. Число вида
   выросло ровно на число новых фактов: 2199 + 9 = 2208.

## Неверно или неточно

1. По брифу поля tutorialDotsPanel и sceneCheckView должны были уехать и стать
   переходниками. У обоих читатели срабатывают ещё во время конструктора подвида:
   BuildTutorialDots (делегат) через свойство Dots читает панель точек, а sceneCheckView
   вычисляется аргументом при создании SceneCheckMockView, при этом поле подвида
   (tutorialView / sceneCheckMockView) присваивается только после конструктора, поэтому
   адаптер в этот момент даёт null. Это падало NullReferenceException в построении
   PreGameChrome: полный прогон давал 264 отказа View; стек снят временным пробником
   (файл удалён после диагностики). Решение: оба элемента остались полями класса и
   пришли подвидам параметрами, как root и tutorialInfoPanel; весь код построения у
   подвида, имена, типы и доступность членов класса прежние, читатели не менялись.
   Отступление от буквы брифа минимальное, но это отступление.
2. В тесте колонок макета первая версия факта ожидала пять звёздных колонок подряд,
   тогда как исходный цикл строит чередование звезда-ноль (5 звёздных на чётных позициях,
   4 нулевых на нечётных); исправлено на проверку по чётности с типами GridUnitType.

## Пропущено

нет

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка T111f8pg1): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2208 (2199 и 9 новых фактов), отказов 0.
- Прочитаны целиком оба подвида и дифф класса (50 строк добавлено, 164 снято): построение перенесено слово в слово, порядок детей прежний; 14 переходников с прежними именами, типами и доступностью (12 в главном файле, 2 в `PreGameChrome.Tutorial.cs`); подписка `SizeChanged` осталась в классе, той же строкой после создания подвида.
- Отступление исполнителя принято: ряд точек обучения (`tutorialDotsPanel`) и макет проверки (`sceneCheckView`) остались полями класса и приходят подвидам параметрами: их читают во время построения подвида, когда поле подвида ещё не присвоено (адаптеры давали 264 отказа). Построение при этом целиком у подвида. Правило записано в общий бриф видов-частей для шагов 2-4.
- Размеры: `PreGameChrome.cs` 792 → 684, `TutorialView.cs` 115, `SceneCheckMockView.cs` 56, тесты 91 и 80 строки кода; все не больше 200.
- Прогон с окном (наборы «экраны до игры» и «вид окна») выполняется ведущим после слияния волны.
