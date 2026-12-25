# T111f7a: гигиена по итогам финального аудита архитектуры

Дата: 2026-12-26. Бриф: C:/work/dancelab/.pm/briefs/audit/T111f7a.md. Копия: C:/work/dancelab-wt/f7a (ветка f7a).

## Сделано

- Перенесены два оконных переходника командами git mv: tools/player/Features/CarrierWindowHost.cs -> tools/player/CarrierWindowHost.cs; tools/player/Input/InputWindowHost.cs -> tools/player/InputWindowHost.cs. Пространства имён не менялись.
- Комментарии с прежними путями поправлены (grep нашёл 3 места): tools/player/MainWindow.Input.cs, строки 209 и 222, Input/InputWindowHost.cs -> InputWindowHost.cs; tools/player/MainWindow.cs, строка 95, Features/CarrierWindowHost.cs -> CarrierWindowHost.cs.
- Сняты три мёртвых internal (git grep до правки дал ровно одну строку на каждый):
  - ClickRowButton: tests/DanceLab.View.Tests/LayoutFitsPages.cs, строка 58, снят с телом, без комментария (его не было);
  - AssertPlateCenters: tests/DanceLab.View.Tests/LayoutFitsAsserts.cs, строка 183, снят вместе с док-комментарием (строки 178-183);
  - SceneSetupPlaceTitle: tools/player/Features/SceneSetupFeature.cs, строка 189, снят вместе с док-комментарием (строка 188).
  Пустые строки-разделители не удвоены.
- Настройка сборки: Directory.Build.props включает TreatWarningsAsErrors; unused usings командной строкой компилятора не диагностируются, поэтому using после снятия ClickRowButton не трогал (вне объёма брифа).
- Полная проверка bash /c/work/dancelab/.pm/copy_check.sh f7a f7a прошла, exit 0, сборка без ошибок и предупреждений (счётчик предупреждений 0), четыре строки Passed! с отказов 0:
  - DanceLab.Core.Tests: Passed 1085, Skipped 2, Failed 0;
  - DanceLab.Capture.Tests: Passed 93, Skipped 0, Failed 0;
  - DanceLab.Voice.Tests: Passed 22, Skipped 1, Failed 0;
  - DanceLab.View.Tests: Passed 2480, Skipped 0, Failed 0.
- Числа git status --short | cut -c1-2 | sort | uniq -c: 5 M, 2 R, 1 ??. 2 R: два переноса git mv; 5 M: правки (MainWindow.cs, MainWindow.Input.cs, SceneSetupFeature.cs, LayoutFitsPages.cs, LayoutFitsAsserts.cs); 1 ??: этот файл отчёта.

## Неверно или неточно

(нет)

## Пропущено

(пока нет)

## Дополнение T111f7a2

Дата: 2026-12-26. Бриф: C:/work/dancelab/.pm/briefs/audit/T111f7a2.md.

### Сделано

- Снят метод FindRowButton: tests/DanceLab.View.Tests/LayoutFitsPages.cs, до правки строки 58-73 (док-комментарий 58-59, объявление 60, тело 61-73) плюс пустая строка-разделитель 57. Остальной файл не менялся.
- Строка поиска до правки: git grep -n -w FindRowButton -- src tools tests дал ровно одну строку: tests/DanceLab.View.Tests/LayoutFitsPages.cs:60 (объявление).
- Осиротевшие: осиротел: RootRowOf, tests/DanceLab.View.Tests/LayoutFitsScreen.cs, строка 273. После снятия поиск даёт только объявление. Сверх FindRowButton ничего не снимал, по брифу. Descendants не осиротел: читатели остались (объявления и вызовы в LayoutFitsScreen.cs, LayoutFitsTargets.cs, LayoutBand* и других файлах тестов).
- Проверка bash /c/work/dancelab/.pm/copy_test.sh f7a f7a2 view LayoutFits прошла, exit 0. Сборка: error lines in build: 0, build exit 0 (в копии включён TreatWarningsAsErrors, поэтому exit 0 означает и ноль предупреждений). Тесты: одна строка Passed! - Failed: 0, Passed: 56, Skipped: 0, Total: 56, Duration: 2 s - DanceLab.View.Tests.dll (net48), test exit 0, отказов 0.

### Неверно или неточно

- Бриф описывает пустую строку-разделитель как стоящую после метода; фактически она была перед ним (сразу после метода шла закрывающая скобка класса). Снята строка 57 перед методом; цель брифа достигнута: класс не кончается пустой строкой перед закрывающей скобкой.

### Пропущено

(нет)

## Дополнение T111f7a3

Дата: 2026-12-26. Бриф: C:/work/dancelab/.pm/briefs/audit/T111f7a3.md.

### Сделано

- Снят метод RootRowOf: tests/DanceLab.View.Tests/LayoutFitsScreen.cs, до правки строки 271-288 (док-комментарий 271-272, объявление 273, тело 274-288) плюс пустая строка-разделитель 270 перед ним. Класс кончается сразу после метода ClassifyTargetRow, без пустой строки перед закрывающей скобкой. Соседний метод ClassifyTargetRow (обход с параметром contentPanel) и остальной файл не менялись.
- Строка поиска до правки: git grep -n -w RootRowOf -- src tools tests дал ровно одну строку: tests/DanceLab.View.Tests/LayoutFitsScreen.cs:273 (объявление).
- Проверка bash /c/work/dancelab/.pm/copy_test.sh f7a f7a3 view LayoutFits прошла, exit 0. Сборка: 0 Warning(s), 0 Error(s), build exit 0 (в копии включён TreatWarningsAsErrors, поэтому exit 0 означает и ноль предупреждений). Тесты: одна строка "Passed!  - Failed:     0, Passed:    56, Skipped:     0, Total:    56, Duration: 2 s - DanceLab.View.Tests.dll (net48)", test exit 0, отказов 0. Число тестов прежнее: 56.

### Неверно или неточно

(нет)

### Пропущено

(нет)


## Первый контур (ведущий, 00:05 мск)

- Сверка с брифом: два переноса без смены содержимого (`Features/CarrierWindowHost.cs` и `Input/InputWindowHost.cs` переехали в корень папки игры), три комментария с прежними путями поправлены (`MainWindow.Input.cs` два, `MainWindow.cs` один), три мёртвых члена сняты с комментариями (`ClickRowButton`, `AssertPlateCenters`, `SceneSetupPlaceTitle`); иных правок нет. Поиск прежних путей по коду, спекам и базе знаний пуст.
- Неточность аудита: `ClickRowButton` и `AssertPlateCenters` в отчёте аудита приписаны друг другу; исполнитель поправил по чтению файлов.
- Хвост цепочки: после снятия `ClickRowButton` без читателей остались `FindRowButton` (T111f7a2) и `RootRowOf` (T111f7a3); оба сняты короткими задачами. Аудит и бриф T111f7a этого не видели. `Descendants` читателей не потерял.
- Проверки: полная в копии после первой части (сборка 0 предупреждений, Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск), View 2480, отказов 0); после каждого хвоста сборка и тесты раскладки 56 из 56.
- Расход: три исполнителя, 21, 9 и 9 вызовов, около 0,17, 0,12 и 0,11 миллиона токенов (всего около 0,40 миллиона).
