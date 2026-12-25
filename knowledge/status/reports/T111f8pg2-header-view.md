# T111f8pg2: HeaderView (шапка экрана до игры)

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/pg2-header (ветка pg2-header)

## Ход работы

- Прочитаны оба брифа, образцы (TutorialView.cs, TutorialViewTests.cs, отчёт T111f8pg1), кусок конструктора «шапка» (бывшие строки 586-642) и все 11 объявлений.
- Создан tools/player_trial/HeaderView.cs: построение шапки перенесено слово в слово, родители root и header параметрами, 11 свойств только с get; конструктор около 37 строк кода.
- В PreGameChrome.cs: поле `private readonly HeaderView headerView = null!;`, 11 переходников с прежними именами, типами и доступностью (все объявления были в главном файле, другие части класса не тронуты), кусок заменён созданием подвида и пятью подписками в прежнем порядке (backButton.SizeChanged, voiceButton.Click, tutorialSoundButton.Click, profileButton.SizeChanged, headerGearButton.Click).
- Создан tests/DanceLab.View.Tests/HeaderViewTests.cs: 6 фактов.
- Строки кода: PreGameChrome.cs 684 → 624; HeaderView.cs 96; HeaderViewTests.cs 87.
- dead_fwd2.cjs: строки моего разбора чисты; единственная unused Features/LoginFeature.cs:122, чужая (как и в шаге 1), не тронута.

## Таблица «элемент: уехал или переходник» (читатели: PreGameChrome.Header.cs, Navigation.cs, Tutorial.cs, HeaderPlateOffsets.cs, NoButtonPlacement.cs)

| Элемент | Читает кроме куска | В подвиде | В классе |
|---|---|---|---|
| backButton | Navigation 317/333/336, Header 76/125/127/159, HeaderPlateOffsets, NoButtonPlacement | BackButton | переходник `private Button backButton => headerView.BackButton;` |
| breadcrumbs | Header 130/132, Navigation 77/341 | Breadcrumbs | переходник `private TextBlock breadcrumbs => headerView.Breadcrumbs;` |
| profileButton | Header 77/92/140/142/159, HeaderPlateOffsets | ProfileButton | переходник `private Button profileButton => headerView.ProfileButton;` |
| headerRightPanel | Header 159, HeaderPlateOffsets | RightPanel | переходник `private StackPanel headerRightPanel => headerView.RightPanel;` |
| headerGearButton | Header 135/137/153/159, HeaderPlateOffsets | GearButton | переходник `private Button headerGearButton => headerView.GearButton;` |
| tutorialSoundButton | Navigation 323, Tutorial 129 | TutorialSoundButton | переходник `private Button tutorialSoundButton => headerView.TutorialSoundButton;` |
| voiceButton | Navigation 329, Header 56/85/112/116 | VoiceButton | переходник `private Button voiceButton => headerView.VoiceButton;` |
| voiceText | Header 111 | VoiceText | переходник `private TextBlock voiceText => headerView.VoiceText;` |
| voiceLevelTrack | нет читателей вне куска (заполнение держит внутри подвида) | VoiceLevelTrack | переходник `private Border voiceLevelTrack => headerView.VoiceLevelTrack;` |
| voiceLevelFill | Header 113 | VoiceLevelFill | переходник `private Border voiceLevelFill => headerView.VoiceLevelFill;` |
| voiceBox | Navigation 330 | VoiceBox | переходник `private StackPanel voiceBox => headerView.VoiceBox;` |

## Сделано

1. Подвид HeaderView, файл tools/player_trial/HeaderView.cs (96 строк кода): кусок
   конструктора «шапка» (бывшие строки 586-642) перенесён слово в слово, в том же
   порядке, с комментариями построения (строки подписок и их комментарии остались
   в классе). Параметры: root (корневая сетка) и header (сетка шапки): оба остаются
   полями класса и приходят подвиду. Делегаты не потребовались: методов класса кусок
   не зовёт. Конструктор около 37 строк кода, разделения построителями не потребовалось.
   Элементы открыты свойствами только с get: BackButton, Breadcrumbs, ProfileButton,
   RightPanel, GearButton, TutorialSoundButton, VoiceButton, VoiceText, VoiceLevelTrack,
   VoiceLevelFill, VoiceBox.
2. tools/player_trial/PreGameChrome.cs: 684 → 624 строк кода. Поле
   `private readonly HeaderView headerView = null!;`, создание подвида на месте бывшего
   куска, пять подписок в классе сразу после создания подвида в прежнем порядке:
   backButton.SizeChanged, voiceButton.Click, tutorialSoundButton.Click,
   profileButton.SizeChanged, headerGearButton.Click. Правки строк объявлений в других
   частях класса: не потребовались, все 11 объявлений были в главном файле
   (PreGameChrome.Header.cs, Navigation.cs, Tutorial.cs не тронуты).
3. Тесты: tests/DanceLab.View.Tests/HeaderViewTests.cs, 6 фактов: «‹ Назад» и хлебные
   крошки в шапке в этом порядке; правый ряд содержит пять элементов по порядку
   (микрофон, блок голоса, звук обучения, плашка профиля, отладка); блок голоса держит
   текст и полосу уровня, полоса держит заполнение; начальные видимости (микрофон,
   блок голоса, звук обучения скрыты); команда «назад» Back, у плашки профиля Press и
   цель ProfileOpen; шапка в ряду 0 корневой сетки и единственная в корне. Прежние
   тесты не менялись.
4. dead_fwd2.cjs: строки моего разбора чисты; единственная unused
   Features/LoginFeature.cs:122, чужая (была и в шаге 1), не тронута.
5. Полный прогон bash /c/work/dancelab/.pm/copy_check.sh pg2-header pg2: build exit 0,
   error 0; Passed! Core 1087 (2 пропуска), Passed! Capture 93, Passed! Voice 22
   (1 пропуск); View: Passed 2227, Failed 4, всего 2231 = 2225 прежних + 6 новых фактов
   (см. «Неверно или неточно» п. 1). Отдельно новые факты зелёные: HeaderViewTests
   6 из 6 (Passed! - Failed: 0, Passed: 6).

## Неверно или неточно

1. Требование «прежние тесты зелёные, отказов 0» не подтверждено: в View 4 отказа,
   все в tests/DanceLab.View.Tests/MainWindowFlowWiringTests.BackButton.cs
   (HeaderBackButton_OnStyles_Click_LeadsToMenu_FlowLineWithPointer,
   HeaderBackButton_OnRecords_Click_LeadsToStyles, GestureInputActivated_OnSettings_LeadsToMenu,
   HeaderBackButton_OnCamera_LeadsWhereGoBackLeads): System.NullReferenceException.
   Причина: хелпер BackButtonOf (строки 22-23) берёт кнопку рефлексией
   `typeof(PreGameChrome).GetField("backButton", BindingFlags.Instance | BindingFlags.NonPublic)`.
   По брифу поле стало свойством-переходником `private Button backButton => headerView.BackButton;`,
   GetField возвращает null, отсюда NRE. Файл теста чужой (не из списка файлов брифа),
   по пункту 6 общего брифа не правлен. Правка для ведущего: одно слово в хелпере:
   GetField → GetProperty (та же видимость BindingFlags).
2. Отступление от буквы частного брифа по одному элементу: voiceLevelTrack вне
   перенесённого куска не читает никто, но по частному брифу «каждый из одиннадцати
   становится переходником» переходник и свойство подвида оставлены; dead_fwd2 их не
   пометил (проверка остатка чиста).

## Пропущено

- правка рефлексивного хелпера в tests/DanceLab.View.Tests/MainWindowFlowWiringTests.BackButton.cs
  не сделана: файл чужой, описана в «Неверно или неточно» п. 1; остальное нет.

## Доводка T111f8pg2b

Дата: 25.12.2026

Шаг 1: tests/DanceLab.View.Tests/MainWindowFlowWiringTests.BackButton.cs, хелпер
BackButtonOf (строки 22-23): GetField заменён на GetProperty
("backButton", BindingFlags.Instance | BindingFlags.NonPublic), чтение значения у объекта
и «!» проверки прежние; using System.Reflection; уже был (строка 6), не добавлялся.
Шаг 2: поиск других поисков поля рефлексией по 11 именам (GetField("<имя>" по tests,
tools, src): кроме правленого хелпера совпадений нет; поиски переменной
(FlowLoginSoloStepsTests.cs:42, FlowSceneSetupSolverTests.cs:79/84) получают другие
имена (preGame, guards, sceneSetupStage, sceneSetupActive, journal и др.); литералы
11 имён вне player_trial: только правленая строка 22; в tools и src GetField нет вовсе.
Чужие поиски других имён не тронуты. Список правок: один файл
tests/DanceLab.View.Tests/MainWindowFlowWiringTests.BackButton.cs (GetField -> GetProperty).
Шаг 3: другие файлы не менялись (код подвида и класса не тронут).
Запущена полная проверка: bash /c/work/dancelab/.pm/copy_check.sh pg2-header pg2b.

## Итог доводки

Сделано:
- tests/DanceLab.View.Tests/MainWindowFlowWiringTests.BackButton.cs: хелпер BackButtonOf
  (строки 22-23) ищет кнопку поиском свойства GetProperty("backButton",
  BindingFlags.Instance | BindingFlags.NonPublic) вместо GetField; чтение значения у
  объекта и «!» проверки прежние; using System.Reflection; уже был (строка 6).
- Шаг 2: других поисков поля рефлексией по 11 именам нет (grep по tests, tools, src:
  backButton, breadcrumbs, profileButton, headerRightPanel, headerGearButton,
  tutorialSoundButton, voiceButton, voiceText, voiceLevelTrack, voiceLevelFill,
  voiceBox); поиски переменной в FlowLoginSoloStepsTests.cs:42 и
  FlowSceneSetupSolverTests.cs:79/84 получают другие имена, не тронуты; в tools и src
  GetField нет вовсе. Список правок: один файл, одна строка логики.
- Шаг 3: другие файлы не менялись (код подвида HeaderView и класса PreGameChrome не
  тронут).
- Проверка pg2b: build exit 0, ошибок 0, test exit 0; Passed! Core 1087 (2 пропуска,
  всего 1089); Passed! Capture 93; Passed! Voice 22 (1 пропуск, всего 23); Passed! View
  2231 (отказов 0; 2225 прежних + 6 фактов задачи T111f8pg2). Четыре строки Passed!,
  числа совпали с требованиями частного брифа.

Неверно или неточно: нет.

Пропущено: нет.

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка pg2b, после доводки): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2231 (2225 и 6 новых фактов), отказов 0.
- `HeaderView.cs` прочитан целиком, дифф класса прочитан: построение перенесено слово в слово, порядок детей прежний; одиннадцать переходников с прежними именами, типами и доступностью; пять подписок остались в классе теми же лямбдами в прежнем порядке. Объявлений в других частях класса не трогали: все одиннадцать полей были в главном файле.
- Первый полный прогон дал четыре отказа: помощник `MainWindowFlowWiringTests.BackButton` искал кнопку «назад» рефлексией по полю, а поле стало свойством-переходником. Исполнитель правильно остановился (чужой тестовый файл вне брифа); доводка отдельным исполнителем: одна строка, поиск свойства. Поиски по полю для остальных десяти имён в тестах и коде отсутствуют.
- Неточность брифа ведущего: не было правила проверять чтение полей рефлексией. Правило добавлено в три общих брифа (виды-части экрана до игры, виды-части окна, разборка на сущности).
- Размеры: `PreGameChrome.cs` 684 → 624 (минус 60), `HeaderView.cs` 96, тесты 87.
- Прогон с окном (наборы «экраны до игры» и «вид окна») выполняется ведущим после слияния волны.
