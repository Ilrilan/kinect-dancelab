# T111f5d2d, часть record: кнопки семейства подают команды напрямую

Копия: C:/work/dancelab-wt/s49-record, ветка s49-record. Дата: 24.12.2026.
Шаг 1 (три внутри-видовых перехода «Ракурс ›», «Ракурсы ›», «Основной ›» и ветка
инфраструктуры CameraRowsBuilder) влит в основную ветку; ниже итог всей задачи вместе
с продолжением (снятие противоречия брифа ведущим).

## Подтверждено

Таблица шага 2 (кнопка, цель, было, стало):

| Кнопка | Цель | Было | Стало |
|---|---|---|---|
| «Старт» | Record.Start | BandItem с действием (Begin: StartRequested?.Invoke), Card.cs:251 | BandItem Press, обработчик снят |
| «Посмотреть» | Preview.Watch | BandItem с действием (PreviewWatchSelected), Card.cs:388 | BandItem Press |
| «Сразу танцевать» | Preview.Dance | тот же блок, Card.cs:389 | BandItem Press |
| «Танцевать» («Показ закончен») | PreviewDone.Dance | BandItem с действием (PreviewDoneDanceSelected), Card.cs:414 | BandItem Press |
| «К трекам» («Показ закончен») | PreviewDone.Library | BandItem с действием (PreviewDoneLibrarySelected), Card.cs:415 | BandItem Press |
| «Один ракурс» / «Два ракурса» | Views.Count:1 / Views.Count:2 | BandItem с действием (ViewsCountSelected), Camera.cs:98 через BuildViewsItems | BandItem Press, строитель Targets.ViewsCount |
| Положения второго ряда | Camera.Second:n | BandItem с действием (SecondViewSelected), Camera.cs:135 | BandItem Press, строитель Targets.CameraSecond |
| Положения основного ряда | Camera.Pick:n | BandItem с действием (ViewCameraSelected + Show(Record)), Camera.cs:135 | BandItem Press; регистрация CameraPickPrefix переведена на новый метод узла PickCardViewAndClose (MainWindow.Flow.Record.cs:98) |
| «‹» / «›» исполнений с соседом | Record.Take:Seq | BandItem с действием (StepTake), Card.cs:285-290 | BandItem Press, строитель Targets.RecordTake; цель есть сосед на момент сборки ряда |
| «‹» без соседа | нет | BandItem с действием StepTake | осталось прежним действием: кнопка выключена (ApplyTakeSteps), StepTake за границей ничего не делает |

Пункт 3 продолжения: в IRecordFlowNode добавлен PickCardViewAndClose(int)
(MainWindow.Flow.Record.cs:33, явная реализация :116 зовёт вид), регистрация
CameraPickPrefix переведена на него; внутренний метод вида PickCardViewAndClose
(PreGameChrome.Camera.cs:187) исполняет прежний обработчик кнопки целиком, тело и
порядок прежние: ViewCameraSelected?.Invoke(number), затем Show(PreGameScreen.Record)
(S146). Продолжение выбора идёт через живую подписку ViewCameraSelected окна.

Пункт 4: ContentRows.cs добавлен в файлы задачи; в SetContentRow добавлена ветка команд
по образцу PauseBandLayout.PlacePauseBand (T111f5d2p): FlowDecl.SetKind и SetTarget без
своего обработчика Click и Gesture.SetAction; using DanceLab.Core.Flow добавлен.

Пункт 1: сняты объявления семи событий в PreGameChrome.cs, у которых не осталось ни
подъёмов, ни читателей: StartRequested, PreviewWatchSelected, PreviewDanceSelected,
PreviewDoneDanceSelected, PreviewDoneLibrarySelected, ViewsCountSelected,
SecondViewSelected. ViewCameraSelected и TakeSelected не снимались: их подъёмы живы
(PickCardViewAndClose вида и заглушка StepTake).

Пункт 6: сняты подписки тех же семи событий в MainWindow.Flow.Record.cs. Остались:
RecordOpened, TakeSelected, LibraryRequested, SpeedSelected, ViewCameraSelected,
RecommendationOpened (подъёмы живы). Тела регистраций a3, кроме CameraPickPrefix
(переведён по пункту 3), не менялись.

Пункт 5: карточка записи на «Записях» (PreGameChrome.Styles.cs:326-327, Border, не
кнопка) остаётся событием, её переводит отдельная задача ввода.

Читатели-тесты: среди tests/DanceLab.View.Tests подписчиков снятых событий и нажатий
переведённых кнопок подъёмом Click не нашлось (проверка поиском по ASCII-именам и по
подписям кнопок; попадания только в комментариях и в геометрических тестах). Переведён
единственный реальный читатель FlowPreGameActionsTests (заглушка узла a3): добавлен член
PickCardViewAndClose в NodeStub, ожидание вызова в факте RecordBuilders_CallNodeWithSameArgument
переведено с PickCardView:3 на PickCardViewAndClose:3; суть проверки и число фактов
сохранены. FlowRecordButtonsTests переписан на 8 фактов: команды всех переведённых
кнопок (полоса, показ, число ракурсов, положения обоих рядов, ряд исполнений с соседями),
случай «‹» без соседа (действие и выключена), цели совпадают с Targets. Чтение команды
в фактах такое же, как у PointerInput (FlowDecl.GetKind/GetTarget), плюс отсутствие
жест-действия.

Размеры (строки кода, locfile.cjs): PreGameChrome.Card.cs 456 (до задачи 461, не вырос),
PreGameChrome.Camera.cs 137, ContentRows.cs 149 (было 140), PreGameChrome.cs 985 (было
992), MainWindow.Flow.Record.cs 76, FlowRecordButtonsTests.cs 173,
FlowPreGameActionsTests.cs не вырос (199).

Проверка копии: bash /c/work/dancelab/.pm/copy_check.sh s49-record f5d2d2, дважды
(до и после уложки Card.cs в норму размеров): build exit 0, ошибок 0; Core: Total 978,
Failed 0 (Skipped 2, прежние); Voice: Total 23, Failed 0 (Skipped 1, прежний); Capture:
Total 93, Failed 0; View: Total 1244, Failed 0 (1236 прежних плюс 8 фактов
FlowRecordButtonsTests); test exit 0. Точечный прогон FlowRecordButtonsTests и
FlowPreGameActionsTests: 18 из 18.

## Неверно или неточно

1. Регистрация CameraPickPrefix изменена (разрешено пунктом 3 продолжения): тело звало
node.PickCardView, теперь зовёт node.PickCardViewAndClose. Прочие регистрации T111f5d2a3
не менялись (git diff).
2. ViewCameraSelected и TakeSelected остались объявленными и подписанными (подъёмы живы),
хотя в списке разрешённых к снятию строк их нет: критерий «не осталось ни подъёмов, ни
читателей» к ним не применим.
3. «Второй ›» экрана «Ракурсы эталона» остаётся действием (OpenSecondRow + Show(Camera)):
цели в таблице нет, в списке продолжения его нет.
4. Санкционированные смены пути: жест по командным кнопкам в отладочном оформлении ничего
не делает (К3), строки журнала flow меняются (базели регрессий перезаписывает z).
Регрессии CatalogRingCardsRegression.cs:100-115 и CatalogBrowseRegression.cs поднимают
Click на «Старт» и «‹»/«›»: подъём Click на командной кнопке доходит до таблицы через
PointerInput (handledEventsToo) и исполняет то же действие, на выключенной «‹» остаётся
без действия, как прежде; прогоны регрессий остаются на слиянии у ведущего.
5. Ожидание продолжения «View 1243 плюс новые факты» сошлось как 1244: прежние 7 фактов
шага 1 заменены 8 новыми (число изменилось из-за переработки файла теста).

## Пропущено

Нет. Карточка записи на «Записях» не пропуск, а решение ведущего: её переводит отдельная
задача ввода (пункт 5 продолжения).
