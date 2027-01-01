# Ревью T112s-b5: число ракурсов в одном месте (O2)

Вердикт: блокирующего нет. Поведение по диффу буквально прежнее, пункты контракта 1-6 на названных местах выполнены. Дублирование сужено, но в одно место не сведено: в рабочем коде игрока остаются 16 сравнений числа ракурсов с 2, среди них четвёртая копия зажима, а комментарий нового источника утверждает обратное.

Диапазон 4d2c9818..t112sb5: 5e5e932c (10 файлов задачи, 97 вставок, 12 удалений) и 0138297a (только knowledge/status/reports/T112s-b5.md, +73). Пути ниже относительно копии C:/work/dancelab-wt/t112sb5, номера строк на конце ветки. Где в файл добавлена строка using, номер на 1 больше указанного в брифе.

## Блокирует

1. Ничего: неверного поведения не найдено.

## Стоит поправить

1. Четвёртая копия зажима осталась вне источника: tools/player/PauseCameraScreens.cs:138 `this.viewCount = viewCount == 2 ? 2 : 1;` (git grep -n "viewCount == 2 ? 2 : 1" по tools/player, одно вхождение). Это тот же зажим, что теперь зовёт ViewModes.Clamp в AppearanceStore.cs:28, SecondViewController.cs:262 и RecordCardState.cs:193. В брифе задачи файл не назван, поэтому не блокирует, но «зажим в одном месте» не достигнут.

2. Комментарий источника говорит то, что опровергается кодом: src/DanceLab.Core/Profiles/ViewModes.cs:5 «начальные значения показа читают отсюда; литералы 1 и 2 в игроке не дублируются». Опровержение (git grep по tools/player): SecondViewController.cs:34 `private int viewCount = 1;`, PauseCameraScreens.cs:52 `private int viewCount = 1;`, CameraRowsBuilder.cs:105-106 `makeCountItem(1),` и `makeCountItem(2),`, CameraRowsBuilder.cs:108 `if (viewCount == 2)`, SecondViewController.cs:270 `if (next == 1)`, RecordCardState.cs:194 `if (count == 1)`, плюс 16 сравнений из пункта 3. Рядом ViewModes.cs:3 перечисляет зажим только в AppearanceSettings и SecondViewController.SetViewCount, а RecordCardState.cs:193 тоже зажимает.

3. Оставшиеся сравнения числа ракурсов с 2 в рабочем коде tools/player (вне Regression). Шаблон поиска: (ViewCount|viewCount|ViewsCount|count|next|shownViewCount), оператор, 2.
   - Attempt/AttemptFinalizer.cs:53, Attempt/AttemptRestart.cs:88, Attempt/CarrierOps.cs:42 и :74, Attempt/PrepareCountdown.cs:49, Attempt/RestartMedia.cs:30 и :52: семь одинаковых `if (owner.ViewCount == 2 && owner.Media2Ok)`.
   - Features/CarrierEvents.cs:117 `if (host.ViewCount == 2 && host.Media2Ok && host.VideoOk)`, Features/PreviewFlow.cs:82 `if (host.ViewCount == 2 && host.Media2Ok)`, Features/RecordCardFeature.cs:191, Features/RecordCardSpeed.cs:107, Features/RecordCardStart.cs:88: `viewCount == 2 && media2Ok`.
   - tools/player/CameraRowsBuilder.cs:108 `if (viewCount == 2)` (файл задачи, правилась строка 55).
   - tools/player/PreGameChrome.Camera.cs:132 `var secondRow = shownViewCount == 2 && secondRowOpen;` (файл задачи, правилась строка 109).
   - tools/player/PauseCameraScreens.cs:138 (зажим, пункт 1) и :205 `var secondRow = viewCount == 2 && secondRowOpen;`.
   Итого 16 мест, два из них в тронутых файлах. ViewModes.All в рабочем коде не читает никто: в выходе git grep "ViewModes" единственное использование All это tests/DanceLab.View.Tests/ViewModesTests.cs:38, а ряд кнопок числа ракурсов строится литералами в CameraRowsBuilder.cs:105-106.

## Заметки

1. tests/DanceLab.View.Tests/ViewModesTests.cs лежит в проекте окна, а тесты соседнего типа той же папки лежат в tests/DanceLab.Core.Tests/AppearanceStoreTests.cs. Бриф задачи (строка 11) допускал оба места; в безоконном проекте проверка не зависела бы от сбоя среды окна.
2. src/DanceLab.Core/Profiles/ViewModes.cs:24 `public static readonly IReadOnlyList<int> All = new[] { Min, Max };`: «только чтение» держится на интерфейсе, массив меняется приведением к int[].
3. Label для значений вне 1 и 2 даёт «Один ракурс», прежняя лямбда давала «Два ракурса» для всего, кроме 1. Недостижимо: BuildViewsItems подаёт только 1 и 2 (CameraRowsBuilder.cs:105-106).
4. Надпись кнопки теперь в ядре (ViewModes.Label), тогда как AngleButtonLabel по фактам (раздел b) живёт в tools/player/Features/CameraCodes.cs:48-56. Так предписано брифом задачи, замечание не к исполнителю.
5. В рабочем дереве копии лежат незакоммиченные commit-msg-1.txt и commit-msg-lead.txt (git status --short); в коммитах их нет.
6. Фактические номера строк после правки: SecondViewController.cs:91, :193, :262; RecordCardState.cs:193, :218; MediaFeature.cs:99; CameraRowsBuilder.cs:55; VoiceInput.cs:62-63; без сдвига AppearanceStore.cs:28, PreGameChrome.cs:180, PreGameChrome.Camera.cs:109.

## Ответы по вопросам

1. Подтверждено. ViewModes.cs:18 `public const int Min = 1;`, :21 `public const int Max = 2;`, :24 `All = new[] { Min, Max };`, :29 `return count == Max ? Max : Min;`, :36 `return count == Max ? "Два ракурса" : "Один ракурс";`. Третьего значения нет.

2. Подтверждено для названных мест. AppearanceStore.cs:28 `ViewCount = ViewModes.Clamp(viewCount);` (было `viewCount == 1 || viewCount == 2 ? viewCount : 1`), SecondViewController.cs:262 `var next = ViewModes.Clamp(count);` (было `count == 2 ? 2 : 1`). В RecordCardState.cs:192 зажим был, стал :193 `var count = ViewModes.Clamp(viewCount);`. Для 1, 2 и любого иного значения результат тот же. Сравнений с 2 в этих файлах не осталось: поиск находит только SecondViewController.cs:34 `= 1` и :270 `next == 1`, RecordCardState.cs:194 `count == 1`. Отдельная копия зажима осталась в PauseCameraScreens.cs:138 (Стоит поправить, 1).

3. Подтверждено. CameraRowsBuilder.cs:55 и PreGameChrome.Camera.cs:109: `count => new BandItem(ViewModes.Label(count),`; строки те же (ViewModes.cs:36). Других литералов надписей в рабочем коде tools/player нет: git grep "Два ракурса|Один ракурс" даёт только комментарии и код проверок Regression. using DanceLab.Core.Profiles в PreGameChrome.Camera.cs:18 был до правки.

4. Подтверждено. tools/player/Input/VoiceInput.cs:62 `Targets.PauseViewsCount(ViewModes.Max)`, :63 `Targets.PauseViewsCount(ViewModes.Min)`. Файлов src/DanceLab.Voice в коммите нет.

5. Заменены: MediaFeature.cs:99, SecondViewController.cs:91 и :193, RecordCardState.cs:218 (сравнение с ViewModes.Max). PreGameChrome.cs:180 `private int shownViewCount = ViewModes.Min;` (using в файле был, :43). MainWindow.Duo.cs не менялся (его нет в log --stat); сравнения числа ракурсов с 2 в нём нет: единственный литерал 2 это :59 `playersCount == 2` (число игроков), строка 137 это комментарий к полю secondViewPanel. Оставшиеся 16 мест перечислены в «Стоит поправить», 3. В Regression и тестах литералы 2 остались (код проверок, не трогался).

6. Подтверждено по чтению. ViewModesTests.cs проверяет Clamp (:13-26, включая 0, -1, 3, 9), Label (:28-33), All (:35-39, `Assert.Equal(new[] { 1, 2 }, ViewModes.All)`). В 5e5e932c из тестов только новый файл, старые не тронуты; в добавленных строках нет Skip, pragma, SuppressMessage, Ignore (grep по диффу: none). src тронут только новым файлом и AppearanceStore.cs, Regression в коммите нет. node tools/code_size/code_size.ts 200 из корня копии: «files: 1875; over 200 code lines: 0; 151-200: 248». commit-msg*.txt в коммитах нет. Второй коммит 0138297a содержит только отчёт задачи.

## Не подтверждено

1. Сборка 0 ошибок и 0 предупреждений, ViewModesTests 4 из 4, падение 18 из 29 по среде: ревьюер сборку и тесты не запускал. По чтению ошибок компиляции не видно: во всех файлах, где используется ViewModes, есть using DanceLab.Core.Profiles (PreGameChrome.cs:43 и PreGameChrome.Camera.cs:18 имели его раньше, в остальных пяти добавлен в диффе). Чистота по TreatWarningsAsErrors, Nullable и анализаторам xUnit не проверена.
2. Прохождение старых тестов (VoiceInputTests, SecondViewControllerTests, RecordCardStateTests) без изменения ожиданий: прогоном не проверялось.

Просмотрено: дифф 10 файлов (ViewModes.cs, ViewModesTests.cs, AppearanceStore.cs, CameraRowsBuilder.cs, MediaFeature.cs, SecondViewController.cs, VoiceInput.cs, PreGameChrome.Camera.cs, PreGameChrome.cs, RecordCardState.cs), PauseCameraScreens.cs:132-141, MainWindow.Duo.cs:130-140, .pm/out/explore-viewcount.md, specs/player/architecture.md:14-23, .pm/briefs/t112s-b5.md:6-16, git grep по tools/player и src/DanceLab.Core/Profiles — 12

## Дополнение по a722ffc3

Вердикт по правке: блокирующего нет. Пункт 1 выполнен. Пункт 2 выполнен для списка первого прохода: 16 сравнений с 2 (включая зажим) и оба сравнения с 1 заменены, все они относятся к числу ракурсов, чужие величины, Regression и тесты не тронуты. Пункт 3: Clamp опирается на All.Contains, поведение то же; комментарий стал правдивее, но слово «только» по-прежнему опровергается двумя местами, и одно сравнение числа ракурсов с литералами осталось вне списка первого прохода.

a722ffc3 лежит поверх 0138297a: 16 файлов, +29/-25, из них 15 файлов tools/player со строками один к одному (CarrierOps.cs, RestartMedia.cs, PauseCameraScreens.cs по две) и src/DanceLab.Core/Profiles/ViewModes.cs. Номера строк ниже на a722ffc3.

### Стоит поправить

1. Сравнение числа ракурсов с литералами осталось: tools/player/OptionsParser.cs:60 `&& views >= 1 && views <= 2)` в разборе ключа --views (комментарий :57 «--views 1|2 (specs/player/reference-views.md, S130, T109zb): число ракурсов эталона»). В список первого прохода не попало, потому что величина там названа views, а не viewCount. Подлежит источнику так же, как остальные: ViewModes.All.Contains(views) или границы Min и Max.

2. Комментарий источника говорит «только» там, где есть исключения. src/DanceLab.Core/Profiles/ViewModes.cs:7-9 „Литералы 1 и 2 остаются только в начальных значениях (умолчание «один ракурс») и в аргументах вызовов SetViewCount и SetViewsCount у снимков и регрессий“. Опровержение: tools/player/CameraRowsBuilder.cs:105-106 `makeCountItem(1),` и `makeCountItem(2),` (ряд кнопок числа ракурсов строится литералами, а не из All) и OptionsParser.cs:60 (пункт 1). Там же ViewModes.cs:3-4 называет зажим в AppearanceSettings, SecondViewController.SetViewCount и PauseCameraScreens.SetState, а четвёртое место tools/player/RecordCardState.cs:193 `var count = ViewModes.Clamp(viewCount);` не названо: замечание 2 первого прохода закрыто частично.

### Заметки

1. Две формы имени рядом. Полное `DanceLab.Core.Profiles.ViewModes` в 9 файлах, 12 вхождений: Attempt/AttemptFinalizer.cs:53, AttemptRestart.cs:88, CarrierOps.cs:42 и :74, PrepareCountdown.cs:49, RestartMedia.cs:30 и :52, Features/CarrierEvents.cs:117, Features/RecordCardFeature.cs:191, Features/RecordCardSpeed.cs:107, PauseCameraScreens.cs:138 и :205. Короткое `ViewModes` в шести файлах этой правки: CameraRowsBuilder.cs:108, Features/PreviewFlow.cs:82, Features/RecordCardStart.cs:88, Features/SecondViewController.cs:270, PreGameChrome.Camera.cs:132, RecordCardState.cs:194. Обе формы компилируются: короткой везде сопутствует using DanceLab.Core.Profiles (по счётчику git grep в пяти файлах, RecordCardState.cs:12), типа или пространства имён с именем DanceLab, способного заслонить квалификатор, в дереве нет (grep: none).
2. Литералы, которые комментарий разрешает, на месте: начальные значения Features/SecondViewController.cs:34 и PauseCameraScreens.cs:52 `private int viewCount = 1;`, аргументы снимков Shots/GameScreenShots.cs:162 и Startup/StartupRecordShots.cs:102 `window.SetViewCount(2);`.
3. Конец ветки ушёл дальше: 307072c4 «docs(status): T112s-b5: отчёт задачи дополнен правкой по ревью», только knowledge/status/reports/T112s-b5.md (+51/-1). Кодовых коммитов после a722ffc3 нет, сам 307072c4 не смотрел.

### Ответы по пунктам

1. Подтверждено. tools/player/PauseCameraScreens.cs:138 `this.viewCount = DanceLab.Core.Profiles.ViewModes.Clamp(viewCount);` (было `viewCount == 2 ? 2 : 1`). Для любого целого результат тот же: All равно { 1, 2 }.

2. Подтверждено для списка первого прохода. Заменены 16 сравнений с 2 (Attempt/AttemptFinalizer.cs:53, AttemptRestart.cs:88, CarrierOps.cs:42 и :74, PrepareCountdown.cs:49, RestartMedia.cs:30 и :52, CameraRowsBuilder.cs:108, Features/CarrierEvents.cs:117, Features/PreviewFlow.cs:82, Features/RecordCardFeature.cs:191, Features/RecordCardSpeed.cs:107, Features/RecordCardStart.cs:88, PauseCameraScreens.cs:138 и :205, PreGameChrome.Camera.cs:132) и оба сравнения с 1 (Features/SecondViewController.cs:270 `if (next == ViewModes.Min)`, RecordCardState.cs:194 `if (count == ViewModes.Min)`). Каждое относится к числу ракурсов: слева owner.ViewCount, host.ViewCount, viewCount, next, count или shownViewCount, рядом Media2Ok, media2Ok, VideoOk или secondRowOpen. Чужие величины не тронуты: Features/LoginFeature.cs:248 `playersCount = count == 2 ? 2 : 1;` и MainWindow.Duo.cs:59 `playersCount == 2` остались. Regression и тесты в коммите отсутствуют (git show --stat по tests и tools/player/Regression пуст). Повторный поиск по рабочему коду вне Regression даёт только Features/LoginFeature.cs:248, начальные значения SecondViewController.cs:34 и PauseCameraScreens.cs:52 и OptionsParser.cs:60 (Стоит поправить, 1).

3. Подтверждено частично. Clamp: src/DanceLab.Core/Profiles/ViewModes.cs:33 `return All.Contains(count) ? count : Min;`, using System.Linq добавлен (:12), у All появился рабочий читатель. Комментарий верно перечисляет зажим, надписи, голос и сравнения, но «остаются только» опровергается CameraRowsBuilder.cs:105-106 и OptionsParser.cs:60, а в перечне зажима нет RecordCardState.cs:193 (Стоит поправить, 2).

### Не подтверждено

1. Сборка и тесты после правки не запускались. Тесты в a722ffc3 не тронуты; по чтению ViewModesTests остаётся верным: Clamp(0), Clamp(-1), Clamp(3), Clamp(9) идут мимо All и дают Min, Clamp(1) и Clamp(2) дают себя.
2. code_size повторно не гонял: правка меняет строки одна к одной, кроме ViewModes.cs (+4 строки, всего 43).
3. 307072c4 не смотрел.

Просмотрено: git show a722ffc3 (16 файлов), OptionsParser.cs:54-64, git grep по tools/player и src на a722ffc3 — 4
