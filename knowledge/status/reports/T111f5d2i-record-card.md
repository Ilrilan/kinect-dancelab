# T111f5d2i: некнопочный элемент с командой (карточка записи)

Статус: в работе

## Лог

- Прочитан бриф, контракт (trial-architecture.md:343), все файлы задачи.
- Ключевой факт: MouseLeftButtonDownEvent в WPF — прямой (Direct) маршрут, от потомка к
  корню не идёт; при реальном клике корень получает своё поднятие с OriginalSource = лист.
  Поэтому поднятия в тестах и регрессии идут на корень (окно/сетка) с Source = элемент:
  тот же путь, что реальная мышь. Это расходится с буквой брифа «MouseLeftButtonDown на
  нём» для теста (а) — отмечу в отчёте.
- Схема правок готова: карточка (Styles:326-327) получает SetKind/SetTarget; PointerInput
  слушает MouseLeftButtonDown корня и идёт вверх от OriginalSource (Button на пути —
  стоп); CollectGestureTargets учитывает FlowDecl.GetKind; RecordOpened снимается
  (подписка MainWindow.Flow.Record.cs:42, объявление PreGameChrome.cs:900); OpenCard
  (CatalogUi.cs:101) поднимает то же событие на окне с Source карточки; comboCard в
  PreGameStylesRecordsRegression.cs:166 переводится на ui.OpenCard + проверку FlowDecl.
  LayoutFitsTargets.cs:168 (дубль правила целей) дополняется GetKind. anyaCard (:236) и
  FlowProfilesButtonsTests:189 — карточки профиля, не трогаю.
- Карточные факты идут в новый файл RecordCardCommandTests.cs (FlowRecordButtonsTests
  уже 224 строк), факты мыши в новый PointerInputElementTests.cs (PointerInputTests
  134 строк, четыре факта не влезают в норму 200).
- Правки выполнены: Styles (карточка: SetKind/SetTarget вместо обработчика и жеста),
  PointerInput (второй слушатель на корне + подъём по родителям, кнопка на пути — стоп,
  логические родители после визуальных), MainWindow.Input (цель = кнопка включённая или
  действие или команда), MainWindow.Flow.Record (подписка снята, комментарии поправлены),
  PreGameChrome (объявление RecordOpened удалено), CatalogUi.OpenCard (то же событие на
  окне с Source карточки), PreGameStylesRecordsRegression (comboCard: проверка FlowDecl +
  ui.OpenCard), LayoutFitsTargets (дубль правила целей дополнен GetKind),
  FlowRecordButtonsTests (комментарий о карточке поправлен). Новые файлы тестов написаны.
- Прогон copy_check.sh запущен (фон).
- Первый прогон: сборка упала на трёх ошибках компиляции (в PointerInput не хватало
  using System.Windows.Media и System.Windows.Documents; в регрессии ui оказался
  PreGameUiChecks, без OpenCard — заменил на new CatalogUi(window).OpenCard). View-тесты
  в том прогоне не шли (сборка тестов не удалась); Core 984, Voice 23, Capture 93 прошли.
- Заодно норма строк: PreGameChrome.Styles вернул 393, MainWindow.Input 979 (убрал одну
  пустую строку), LayoutFitsTargets 226, FlowRecordButtonsTests 224; PreGameStylesRecordsRegression
  254 (было 252: перевод читателя карточки добавил две строки, файл-водитель, не «файл задачи»).
- Второй прогон: одна ошибка CS7036 (RegressionChecks.Assert требует третий аргумент
  detail; при сжатии строки потерял) — вернул detail, файл регрессии стал 255 строк
  (было 252, +3, файл-водитель). Третий прогон запущен (фон).

## Итог

- Третий прогон: сборка и все тесты прошли. Core 984 (982+2 skip), Capture 93, Voice 23
  (22+1 skip), View 1286 = 1280 + 6 новых фактов, build exit 0, test exit 0, script exit 0.
- Размеры файлов: Styles 393, MainWindow.Input 979, MainWindow.Flow.Record 126,
  PreGameChrome 2006, CatalogUi 151, PointerInput 117, LayoutFitsTargets 226,
  FlowRecordButtonsTests 224, регрессия 255 (было 252), новые 139 и 110.
- Расхождение с брифом: маршрут MouseLeftButtonDown прямой (Direct), RaiseEvent на
  карточке до корня не доходит; тесты и OpenCard поднимают то же событие на корне с
  Source = карточка (как реальный клик, где корень получает поднятие с
  OriginalSource = лист). Поведение сохранено.
