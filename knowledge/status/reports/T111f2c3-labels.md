# T111f2c3 — рабочий код не сравнивает подписи кнопок

Дата: 2026-12-21. Копия: C:/work/dancelab-wt/t111f2c3. Отчётный файл ведётся в копии (указание координатора; в брифе путь «основной папки» записан с задвоением и противоречит запрету трогать основную папку).

## Ход работы

- 00:26 — прочёл бриф и карту arch-facts-press.md (раздел B: четыре рабочих места подтверждены таблицей).
- 00:29 — карта разбивки T111f5d1: SpeedStepOf/SetSpeed/SetTakes — PreGameChrome.Card.cs, RebuildSceneSetup — SceneSetup.cs, ButtonOfContentRow и поля — PreGameChrome.cs (остаток partial-класса), BuildBandItems/угловая — GameChrome.cs + CameraRowsBuilder (PreGameChrome.cs, уровень namespace). Все вызовы помощников сняты: SpeedStepOf — 1 вызов, ApplySetupDiagonalHighlight — 1, ButtonOfContentRow — 2 (оба рабочие), cornerTitle — 1.
- 00:33 — покрытие: скорость — RunPreGameRegression MainWindow.cs:17238 (клик «1,5×», фон акцентом), диагональ — 15606-15640 (по умолчанию 50, клик «65» → 65), исполнения — 19699-19732 и 20016-20018 (клики TakePrev/TakeNext), угловая — LayoutBandFixTests.PauseCameraScreen_CornerButton_ByPage (без окна, Assert.Same) + RunUiRegression 13520. Все четыре места покрыты — новых тестов не требуется по брифу.
- 00:34 — правки: поле recordSpeedButtons → пары «кнопка — ступень»; новое поле setupDiagonalSteps; BuildBandItems возвращает индекс угловой кнопки вместо строки-заголовка.
- 00:34 — все четыре места переведены на значения, сравнения подписей в рабочем коде удалены (grep SpeedStepOf/ButtonOfContentRow/cornerTitle/label.Text == в tools/player_trial — 0 вхождений).
- 00:35 — сборка решения: 0 ошибок, 0 предупреждений (00:00:07). Тесты одним вызовом dotnet test --no-build: Core 460 passed/1 skipped, Capture 55/0, View 331/0, Voice 9 passed/1 skipped, 0 failed — всего 855 passed, 2 skipped, 0 failed.

## Итог

### Что сделано

Все четыре места из брифа переведены с сравнения текста подписи на значения, которые
кнопка получает при создании. Поведение игры не менялось: подписи, внешний вид,
порядок создания и обновления не тронуты; MainWindow.cs не тронут.

1. Ряд скорости карточки (место 1, SpeedStepOf):
   - поле `recordSpeedButtons` (PreGameChrome.cs) стало списком пар «кнопка — ступень»
     `List<(Button Button, double Step)>`; ступень запоминается при создании кнопки в
     RebuildRecord (PreGameChrome.Card.cs, `recordSpeedButtons.Add((bandButtons[i], RecordSpeedSteps[i].Speed))`);
   - ApplySpeedHighlight берёт ступень из пары; Tag не занимался (метки «no-gesture» и
     «band-target» сохранены);
   - `SpeedStepOf(string text)` удалён: с хранимой парой методу нечего искать по подписи,
     а его единственный вызов (ApplySpeedHighlight, снят grep'ом) переведён на хранимое
     значение — выбор в пользу удаления вместо сохранения с новой сигнатурой описан здесь,
     требование «подпись больше не читается для узнавания» выполнено полностью.
2. Диагональ полной настройки (место 2, RebuildSceneSetup):
   - новое поле `setupDiagonalSteps` (PreGameChrome.cs, рядом с selectedSetupDiagonal):
     ступени полосы запоминаются при создании кнопок; Pick зовёт
     `ApplySetupDiagonalHighlight(step)` со значением, а не с текстом;
   - подсветка в RebuildSceneSetup и ApplySetupDiagonalHighlight сравнивает хранимые
     ступени; «Дальше ›» (после ступеней) гасится, как раньше. Поведение то же: старое
     сравнение шло по строке `step.ToString("0", inv)`, но все возможные значения
     selectedSetupDiagonal — точные ступени массива DiagonalSteps {43, 50, 55, 65}
     (StepOfDiagonal возвращает элемент массива при попадании в 0,05 —
     PreGameChrome.SceneParams.cs:212-223; DefaultDiagonalIn = 65.0 — SceneSettings.cs:13),
     поэтому точное сравнение double равнозначно прежнему.
3. Стрелки исполнений «‹»/«›» (место 3, SetTakes):
   - слоты «‹»/«›» запоминаются при построении ряда (prevItemIndex/nextItemIndex);
     PlaceContentRowItems кладёт ровно один элемент ряда на каждый item в его порядке
     (слотов всегда 5, максимум 5 items), поэтому ссылки берутся у созданных кнопок:
     `takePrevButton = contentRowElements[prevItemIndex] as Button` (и для next);
   - `ButtonOfContentRow` удалён: других вызовов нет (grep по всем файлам — только два
     рабочих вызова в SetTakes, оба переведены).
4. Угловая кнопка паузы (место 4, GameChrome.RebuildPauseCameraRows):
   - `CameraRowsBuilder.BuildBandItems` (PreGameChrome.cs, класс уровня namespace) вместо
     строки-заголовка возвращает индекс углового элемента `CornerIndex` (−1 — не последняя
     страница); второй элемент кортежа в PreGameChrome.Camera.cs:118 отбрасывался и до
     правки, других читателей cornerTitle нет;
   - RebuildPauseCameraRows берёт ссылку у созданной кнопки:
     `_pauseCameraCorner = cornerIndex >= 0 && cornerIndex < Count ? buttons[cornerIndex] : null`.
     Все элементы построителя имеют надпись, PlacePauseBand ставит кнопку на каждый item —
     индексы совпадают; проверка границ оставлена защитой.

Второй вызов места 1 из брифа «Tag не занимать» — соблюдён: Tag кнопок остался
«band-target»/«no-gesture» без изменений.

### Изменённые файлы (только разрешённые)

- tools/player_trial/PreGameChrome.cs — тип поля recordSpeedButtons, новое поле
  setupDiagonalSteps, удалены ButtonOfContentRow и SpeedStepOf-поиск (последний — в Card.cs),
  CameraRowsBuilder.BuildBandItems: CornerTitle (string) → CornerIndex (int) + док-комментарий.
  Примечание к границам: правки в самом PreGameChrome.cs потребованы пунктами 1-4 брифа —
  все поля класса и CameraRowsBuilder живут в нём после разбивки T111f5d1; понимал
  маску «PreGameChrome.*.cs» как весь набор partial-файлов класса PreGameChrome.
- tools/player_trial/PreGameChrome.Card.cs — ApplySpeedHighlight по парам, создание
  пар при создании кнопок, удалён SpeedStepOf, SetTakes запоминает ссылки «‹»/«›».
- tools/player_trial/PreGameChrome.SceneSetup.cs — хранение ступеней при создании,
  подсветка по значениям (RebuildSceneSetup + ApplySetupDiagonalHighlight(double)).
- tools/player_trial/GameChrome.cs — угловая кнопка по индексу от построителя,
  сравнение подписи удалено.

### Прогнал

- Сборка: `dotnet build C:/work/dancelab-wt/t111f2c3/DanceLab.sln -v q -nologo -p:NuitrackNet=...`
  — 0 ошибок, 0 предупреждений (00:00:06.66).
- Тесты: `DOTNET_CLI_UI_LANGUAGE=en dotnet test C:/work/dancelab-wt/t111f2c3/DanceLab.sln --no-build`
  (один вызов) — Core.Tests 460 passed / 1 skipped / 0 failed; Capture.Tests 55 / 0 / 0;
  View.Tests 331 / 0 / 0; Voice.Tests 9 / 1 skipped / 0 failed. Итого 855 passed,
  2 skipped, 0 failed.

### Покрытие четырёх мест (новые тесты не требовались)

По брифу — «если существующие тесты уже покрывают, достаточно зелёного прогона»:

- Выбор скорости (место 1): RunPreGameRegression MainWindow.cs:17238 — клик «1,5×» и
  прямая проверка подсветки (`upButton.Background ... == GameStyle.AccentColor`,
  «быстрее даёт скорость 1.5 и подсвечивает 1.5×»); «0,5×» в структуре полосы —
  там же рядом; безоконные тесты хромов строят карточку с SetSpeed (LayoutBandTests.cs:877
  RecordCardInto, LayoutFitsTests.cs:1540/1556, LayoutBandFixTests.cs:456).
- Выбор диагонали (место 2): RunPreGameRegression MainWindow.cs:15606-15640 — 7 целей
  на шаге, по умолчанию 50, клик «65» → SelectedSetupDiagonalStep == 65 («переносит
  подсветку»), «Дальше ›» → Ready; GestureHeadTests.cs:246-252 — шаг Diagonal без окна
  (HeadAnswer «Дальше ›»).
- Перелистывание исполнений (место 3): RunPreGameRegression MainWindow.cs:19699-19732 —
  клики TakeNextButton/TakePrevButton через публичные свойства (ссылки теперь берутся при
  создании), проверка границ и состояний; 20016-20018 и 16839; LayoutBandTests
  RecordCardInto строит ряд в обоих режимах (duo/одиночный).
- Угловая кнопка паузы (место 4): LayoutBandFixTests.PauseCameraScreen_CornerButton_ByPage
  (без окна): страница 1 — null, страница 2 — Assert.Same с кнопкой «Ракурсы ›»;
  LayoutBandFixTests.cs:100-103 — клик по углу открывает «Ракурсы эталона»;
  RunUiRegression MainWindow.cs:13520 — corner совпадает с кнопкой страницы 2.
  Проверки MainWindow читают подписи сами — это код проверок, он остаётся по брифу (п. 5).

### Не подтвердил / проблемы

- Регрессии с окном (RunUiRegression, RunPreGameRegression, RunDuoRegression) не
  запускались — по брифу полный набор прогоняет ведущий проект; их проверки, читающие
  подписи (FindButtonByText), не менялись и по построению должны пройти.
- Визуальная приёмка экранов не делалась — окна не запускались по брифу.
- Отчётный файл ведён в копии (C:/work/dancelab-wt/t111f2c3/knowledge/status/reports/),
  а не в основной папке: бриф в п. про отчёт даёт самопротиворечащий путь
  («основная папка» + задвоенный сегмент knowledge/status/reports), координатор указал
  копию; основная папка по брифу для правок закрыта.
