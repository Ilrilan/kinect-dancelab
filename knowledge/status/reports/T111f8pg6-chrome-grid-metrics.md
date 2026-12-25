# T111f8pg6: главный файл экрана до игры, шаг 6 (размеры по окну вынесены в статический тип)

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/pg6-metrics (ветка pg6-metrics)
Исходный файл: tools/player_trial/PreGameChrome.cs

## Ход работы

- Создан отчёт; файл прочитан целиком, 297 строк кода (счётчик, совпадает с брифом).
- Имя ChromeGridMetrics свободно (grep по tools, src, tests).
- Создан tools/player_trial/ChromeGridMetrics.cs: internal static class, методы
  Update(PreGameChrome chrome) и ContentFieldTop(PreGameChrome chrome), код перенесён
  слово в слово, обращения к членам класса через chrome.
- В PreGameChrome.cs методы заменены переходниками с прежними док-комментариями
  и добавкой «Тело в ChromeGridMetrics (T111f8pg6)».
- Открыты internal с пометкой «// internal: ChromeGridMetrics (T111f8pg6)»:
  PreGameChrome.cs: root, bandPanel, bandFrame, scene3dCanvas, sceneCheckHintPx,
  sceneCheckInfoPx, sceneParamsEmptyPx, sceneParamsEmptyText, backButton, profileButton,
  tutorialMentorPanel, tutorialStageScale (12 строк);
  PreGameChrome.Header.cs: UpdatePlateOffsets;
  PreGameChrome.SceneParams.cs: ApplySceneFieldColumns, FitSceneParamsFonts, sceneParamsTable, sceneParamsFontPx;
  PreGameChrome.SceneSetup.cs: UpdateSceneSetupMetrics;
  PreGameChrome.Tutorial.cs: PlaceTutorialColumn, MentorPanelGeometry;
  PreGameChrome.SceneCheck.cs: UpdateSceneCheckMockSize, sceneCheckScreen, sceneCheckCounter, sceneCheckResult, sceneCheckHint.
  Уже были internal (строки не трогались): LayoutHeight (Card.cs), loginHeading и loginNote (Login.cs).
- Тесты: новые факты не требуются брифом (раскладку гоняют прежние регрессии с окном),
  число фактов проектов не меняется.
- Урок сборки: первая компиляция нашла 25 ошибок CS0122 и одну CS0103. Причина первой:
  в 16 строках пометка была дописана, а слово private не заменено на internal (12 в
  PreGameChrome.cs, sceneParamsFontPx в SceneParams.cs, sceneCheckCounter/sceneCheckResult/
  sceneCheckHint в SceneCheck.cs); исправлено точечными заменами тех же строк. Причина
  CS0103: в ChromeGridMetrics.cs не хватало using DanceLab.Core.Flow (тип PreGameScreen).
  После правок player_trial собирается: 0 ошибок, 0 предупреждений.
- Размеры после задачи (счётчик): PreGameChrome.cs 231, ChromeGridMetrics.cs 76.
- dead_fwd2: 3 неиспользуемые пересылки, все до задачи и вне разрешённых файлов
  (MainWindow.PlayGate.cs:56 StartGateWanted, PreGameChrome.Card.cs:188 MakeStars,
  :190 FormatDuration); моих выносом они не порождены, строки не трогал.
- Самопроверка отступов (wsonly): все шесть правленых файлов 0 (повторю после финальных правок).
- Далее: полная проверка копии copy_check.sh pg6-metrics pg6.

## Итог

### Сделано

- Вынесена одна сущность: ChromeGridMetrics (internal static class,
  tools/player_trial/ChromeGridMetrics.cs, 77 строк кода), два метода:
  Update(PreGameChrome chrome) с телом UpdateGridMetrics (слово в слово, 81 строка файла
  исходника, строки 634-718) и ContentFieldTop(PreGameChrome chrome) с телом ContentFieldTop
  (13 строк файла, строки 728-746); обращения к членам класса через chrome., к константе
  полосы, CameraRowsBuilder, SceneParamsFontFit-подобным статикам и enum PreGameScreen напрямую.
- В PreGameChrome.cs остались переходники с прежними именами, сигнатурами, доступностью и
  док-комментариями (с добавкой «Тело в ChromeGridMetrics (T111f8pg6)»):
  `private void UpdateGridMetrics() => ChromeGridMetrics.Update(this);` и
  `private double ContentFieldTop() => ChromeGridMetrics.ContentFieldTop(this);`.
  Таблица «строка старого метода»: уехали в тип 66 строк кода (тела двух методов),
  остались 2 строки-переходника.
- Открыто internal точечными заменами строк-объявлений с пометкой «// internal:
  ChromeGridMetrics (T111f8pg6)»: в PreGameChrome.cs root, bandPanel, bandFrame, scene3dCanvas,
  sceneCheckHintPx, sceneCheckInfoPx, sceneParamsEmptyPx, sceneParamsEmptyText, backButton,
  profileButton, tutorialMentorPanel, tutorialStageScale; в Header.cs UpdatePlateOffsets;
  в SceneParams.cs ApplySceneFieldColumns, FitSceneParamsFonts, sceneParamsTable, sceneParamsFontPx;
  в SceneSetup.cs UpdateSceneSetupMetrics; в Tutorial.cs PlaceTutorialColumn, MentorPanelGeometry;
  в SceneCheck.cs UpdateSceneCheckMockSize, sceneCheckScreen, sceneCheckCounter, sceneCheckResult,
  sceneCheckHint. Итого 25 строк в 6 файлах. Уже были internal без правок: LayoutHeight
  (Card.cs), loginHeading, loginNote (Login.cs).
- Таблица размеров (строки кода счётчиком):
  файл | до | после
  PreGameChrome.cs | 297 | 231
  ChromeGridMetrics.cs | новый | 77
  PreGameChrome.Header.cs | 101 | 101 (менялось только слово private на internal в строке)
  PreGameChrome.SceneParams.cs | 183 | 183 (то же)
  PreGameChrome.SceneSetup.cs | 198 | 198 (то же)
  PreGameChrome.Tutorial.cs | 145 | 145 (то же)
  PreGameChrome.SceneCheck.cs | 158 | 158 (то же)
- Самопроверка отступов, wsonly (до финальных правок и после них, оба раза 0):
  PreGameChrome 0, Header 0, SceneParams 0, SceneSetup 0, Tutorial 0, SceneCheck 0.
- Тесты: новые факты не заводились; числа проектов прежние. Полная проверка
  `bash /c/work/dancelab/.pm/copy_check.sh pg6-metrics pg6`: build exit 0, ошибок сборки 0,
  четыре строки Passed!: Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск),
  View 2466. Ожидаемые числа брифа совпали, отказов 0.

### Неверно или неточно

- Первая компиляция дала 25 CS0122 и 1 CS0103: в 16 строках пометка была дописана, а слово
  private не заменено на internal; в новом файле не хватало using DanceLab.Core.Flow
  (тип PreGameScreen). Исправлено точечными заменами тех же строк и добавкой using;
  после этого player_trial собирается 0 ошибок, 0 предупреждений.
- Одиночная сборка без -p:NuitrackNet падала на чужом проекте DanceLab.Capture.Nuitrack
  (в копии нет nuitrack.net.dll): это не ошибка задачи, copy_check.sh передаёт путь к dll
  свойством, сборка решения зелёная.

### Пропущено

- dead_fwd2 показал 3 неиспользуемые пересылки до задачи и вне разрешённых файлов задачи
  (MainWindow.PlayGate.cs:56 StartGateWanted, PreGameChrome.Card.cs:188 MakeStars,
  :190 FormatDuration): не трогал, выносом их не порождено.
- PreGameChrome.cs остался 231 строка кода при норме 200 (бриф ждёт 225-235 на этом шаге).
  Необходимо ли? Остаток: поля и переходники к подвидам, конструктор с подписками событий,
  события и публичная поверхность, 2 новых переходника. Их снятие с переводом читателей
  названо в брифе следующим шагом части и в эту задачу не входит.


## Первый контур ведущего (19:28 мск)

Проверено по копии pg6-metrics против базы caa39361.

- Порог по журналам копии: сборка без ошибок и предупреждений, четыре строки прохождений, отказов 0, вида 2466 (прежнее число).
- Прочитаны целиком: новый тип ChromeGridMetrics.cs (77 строк кода), дифф пяти частей (13 строк открытия членов), изменения главного файла (16 добавленных строк: 12 открытий и два переходника).
- Сверка старых строк главного файла с новыми файлами: 297 строк кода было, 14 не совпали, все объяснены: 12 объявлений сменили закрытость на внутреннюю, два заголовка методов стали заголовками переходников.
- Поведение: тело двух методов то же, порядок вызовов тот же, состояние размеров остаётся полями класса и пишется через chrome.
- Размеры подтверждаю: главный файл 297 -> 231, новый тип 77.

Принятые отклонения

- Ожидание брифа 225-235 строк не сбылось точно: факт 231, внутри ожидаемого коридора.
- Исполнитель в первом проходе дописал пометки в 16 строках, не сменив закрытость, и забыл одну строку подключения пространств имён; найдено первой сборкой и исправлено точечными заменами тех же строк.

Замечания критику и в хвост работ

- Пять док-комментариев в частях ScreenCheck, SceneParams, SceneSetup и Tutorial называют читателем «PreGameChrome.cs» со старыми номерами строк; после задачи читатель ChromeGridMetrics.cs.
- В двух строках пометка внутренности стоит внутри разбитого на строки вызова, после открывающей скобки первой строки.
