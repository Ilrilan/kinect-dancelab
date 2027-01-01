# Ревью T112s-b7: судьба IViewsState (I6)

Вердикт: блокирующего нет. Дифф main...t112sb7 (база 4d2c9818, кончик 0eaf56fe, один коммит, два файла) минимальный и внутренне согласованный. Вопросы 1-4 подтверждены. Одно замечание уровня «стоит поправить» относится к документам, а не к коду.

## Блокирует

1. Ничего.

## Стоит поправить

1. Имя IViewsState осталось в живых документах, а не только в исторических отчётах: specs/player/architecture.md:240 и :419, knowledge/reference/player-architecture-map.md:3, :482, :627, :656. Доказательство: `git grep -n IViewsState t112sb7 -- specs/player/architecture.md knowledge/reference/player-architecture-map.md`, шесть строк вывода. В карте строка 482 приписывает `ViewsFeature` явный шов `IViewsState` (4), строка 627 называет `IViewsState` прочим швом с реализацией `ViewsFeature`, строка 656 включает его в список из восьми прочих швов. После слияния эти строки перестанут соответствовать коду. Карта привязана к коммиту 10c88eeb (строка 3), то есть это снимок, ей нужна пересборка. По строкам спеки 240 и 419 решение за ПМ (смысл строк не подтверждён, раздел «Не подтверждено», пункт 3). Отчёты в knowledge/status/reports/ (11 файлов, 23 вхождения) и specs/player/arch-critic-t109-change.md (2 вхождения, не смотрел) исторические, не в счёт.

## Заметки

1. Нумерация фактов сдвинута на строку. В базе 4d2c9818 и на main 32e84e62 объявление IViewsState занимало ViewsFeature.cs:24-32, наследование стояло в :37, явная реализация в :119-122 (заголовки ханков диффа `-18,10` и `-116,10`; `git grep -n IViewsState main` даёт ViewsFeature.cs:24,37,119-122). В брифе и в explore-views.md:37-38 указаны 25-33, 38, 120-123. Строки теста (22, 34, 38, 53, 64) совпадают.
2. `string SecondViewCamera { get; }` без знака вопроса (ViewsFeature.cs:31, явная реализация :118) рядом с `string? CurrentCamera` (:29, :116). Так было и до правки: строка 31 вне ханков, тип реализации в диффе не менялся. Правкой не вводилось.
3. Комментарии согласованы с кодом: шапка (ViewsFeature.cs:2) и summary IViewsActions (:21-26) упоминают только IViewsActions, текст про чтение состояния (правило 10, T111f8z) перенесён в summary интерфейса, комментарий :115 про явную реализацию поверхности чтения точен для строк 116-119. Принцип 7 (architecture.md:22, единый источник истины) не нарушен: четыре члена объявлены один раз.

## Ответы по вопросам

1. Подтверждено.
   - Интерфейс убран: `-    internal interface IViewsState` и `-    internal interface IViewsActions : IViewsState` уходят, приходит `+    internal interface IViewsActions` (ViewsFeature.cs:27 после правки).
   - Четыре члена с прежними сигнатурами: ViewsFeature.cs:29 `string? CurrentCamera { get; }`, :30 `int ViewCount { get; }`, :31 `string SecondViewCamera { get; }`, :34 `double ZoomValue { get; }`. В диффе строки 29, 30, 34 контекстные, без знаков плюс и минус, строка 31 вне ханков: текст тот же, что был в IViewsState.
   - Явная реализация одна на член: ViewsFeature.cs:116-119, все с квалификатором IViewsActions. `git grep -n IViewsActions t112sb7 -- tools/player` для этих четырёх имён даёт только строки 116-119.
   - Имени не осталось: `git grep -n IViewsState t112sb7 -- tools/player tests/DanceLab.View.Tests` пусто, exit=1.
2. Подтверждено.
   - Дифф ViewsFeatureTests.Zoom.cs: 10 строк (5 удалено, 5 добавлено), ханки `@@ -19,7 +19,7 @@`, `@@ -31,11 +31,11 @@`, `@@ -50,7 +50,7 @@`, `@@ -61,7 +61,7 @@`. Меняется только тип каста, например `-            Assert.Equal(1.2, ((IViewsState)feature).ZoomValue, 10);` на `+            Assert.Equal(1.2, ((IViewsActions)feature).ZoomValue, 10);` (строка 22). Строки 34, 38, 53, 64 аналогично, сверены по файлу после правки.
   - Ожидания не менялись: числа, допуск 10 и соседние Assert в изменённых строках совпадают слева и справа.
   - Ничего не отключено: `git grep -n -E 'Skip|pragma|SuppressMessage|Conditional|#if' t112sb7 -- tests/DanceLab.View.Tests/ViewsFeatureTests.Zoom.cs` пусто, exit=1. Прочие файлы тестов и csproj в диффе отсутствуют.
3. Подтверждено по диффу.
   - `git diff --name-status main...t112sb7`: только `M tests/DanceLab.View.Tests/ViewsFeatureTests.Zoom.cs` и `M tools/player/Features/ViewsFeature.cs`. Файлов Regression в диффе нет.
   - Потребители идут через IViewsActions: AttemptFeature.cs:86, AttemptParts.cs:115, AttemptOwnerHost.cs:32,48,124, PauseScreensOps.cs:22,29,42 (grep). IViewsState в них не было. Набор членов IViewsActions тот же, поверхность потребителей не изменилась. Заглушки тестов `StubAttemptViews` (AttemptActionsStubs.cs:62), `StubViews` (RecordCardFeatureTests.Stubs.cs:148), `SplitViews` (RecordCardLoaderTests.Fakes.cs:33) наследуют IViewsActions и IViewsState не упоминают.
   - Тела SwitchAngle (ViewsFeature.cs:158-248) и OnZoomChanged (:264-286) в дифф не входят. В ViewsFeature.cs правка касается только шапки (:1-3), объявления интерфейса (:21-27) и квалификаторов явной реализации (:116-119).
4. Подтверждено.
   - `node tools/code_size/code_size.ts 200` из корня копии: `files: 1873; over 200 code lines: 0; 151-200: 248; total code lines: 155015`. Физических строк (wc -l): ViewsFeature.cs 288, ViewsFeatureTests.Zoom.cs 67, кода у обоих не больше 200.
   - `git log --name-status main..t112sb7`: один коммит 0eaf56fe, две строки M, commit-msg*.txt нет.

## Не подтверждено

1. Сборку и тесты не запускал (запрет брифа). Исполнитель тесты тоже не запускал: в T112s-b7.md записано, что тесты окна не запускались по брифу из-за сбоя среды с 08:36 01.01.2027, прохождение подтверждено только сборкой тестового проекта. Прохождение четырёх тестов ViewsFeatureTests.Zoom после правки прогоном не подтверждено никем.
2. Предупреждения компилятора и режим TreatWarningsAsErrors не проверял: csproj вне диффа, у исполнителя записано лишь «строк с error нет».
3. Смысл строк specs/player/architecture.md:240 и :419 не подтверждён: строки длинные, вывод обрезан до 600 знаков, имя в видимой части отсутствует. Строка 419 начинается как отметка о выполненной волне T111f8y-T111f8af, строка 240 как абзац про `RecordCardSpeed.SetSpeed`. Предписывает ли спека IViewsState как границу, не знаю. Кириллица в этом выводе шла в каверзной кодировке, читал по ASCII-частям строк.
4. Сборку слияния с main не проверял. Main ушёл вперёд (32e84e62 против базы 4d2c9818): с базы в названных каталогах изменены 19 файлов, среди них потребители AttemptOwnerHost.cs и AttemptParts.cs. Новых употреблений IViewsState на main нет: `git grep -n IViewsState main` даёт только прежний набор (ViewsFeature.cs:3,24,37,119-122 и ViewsFeatureTests.Zoom.cs:22,34,38,53,64). Два файла ветки на main не менялись.
5. Прямой тест явных реализаций CurrentCamera, ViewCount, SecondViewCamera (ViewsFeature.cs:116-118) через каст к IViewsActions не искал. По explore-views.md:39 имя IViewsState в тестах было только в ViewsFeatureTests.Zoom.cs, значит таких проверок, вероятно, не было и раньше. Правка их не добавила и не убрала.

Просмотрено: tools/player/Features/ViewsFeature.cs; tests/DanceLab.View.Tests/ViewsFeatureTests.Zoom.cs; specs/player/architecture.md:20-24; .pm/out/explore-views.md:36-46; knowledge/status/reports/T112s-b7.md; дифф main...t112sb7; вызовов инструментов: 8
