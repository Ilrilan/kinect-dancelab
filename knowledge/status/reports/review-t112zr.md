# Ревью T112z-r1, r2, r3 (первый контур, копия t112zr, коммит d00e2cab)

Статус: готово

Вердикт: блокирующего нет. Вызовов инструментов: 9 (лимит 10). Токены: счётчика у ревьюера нет, грубая оценка по объёму прочитанного: контекст к концу около 70 тыс., суммарно с повторами около 300 тыс. входных.

## Блокирует

Ничего.

## Стоит поправить

1. Отчёт исполнителя содержит длинные тире, требование пункта 5 нарушено. Доказательство: `grep -nP '\x{2014}' knowledge/status/reports/T112z-r.md` в копии выводит две строки: 25 (между «FindBackButton» и «рекурсивный» стоит тире U+2014) и 36 (между «AwaitGame» и «в прогоне 255» стоит тире U+2014).
2. Новый тест закрепляет цель, но не действие. Контракт (specs/player/pregame-states.md:251, колонка «Действие» = `PreviewDone.Library`; поправка на :255 «тем же действием, что кнопка») требует того же действия, что у кнопки карточки. Тест проверяет только экран и состояние автомата: tests/DanceLab.View.Tests/FlowPreviewDoneVoiceTests.cs:48-49 `Assert.Equal(PreGameScreen.Menu, preGame.CurrentScreen); Assert.Equal(FlowState.PreGame(PreGameScreen.Menu), window.machine.State);`. Имени действия в тесте нет, хотя егоsummary на :36 обещает «то же действие, что кнопка «К трекам»». Если строку маршрута переведут на другое действие с той же целью, тест пройдёт.

## Заметки

1. Отчёт T112z-r.md:3 «Статус: выполнено, три коммита», а в копии один коммит d00e2cab на 8 файлов (`git show d00e2cab --stat`). Строка неточна.
2. Спека: абзац поправки 01.01.2027 (specs/player/pregame-states.md:255) вставлен внутрь таблицы «Записи и показ»; после него строки 256-257 (`Players.Count:<n>`, `Record.Dance`) остались без строки заголовка и при рендере выпадут из таблицы. Не из этого коммита, спека не правилась.
3. Уступка диспетчера без предела времени: tools/player/Regression/E2eWalkVoice.Journal.cs:130 `await window.Dispatcher.InvokeAsync(() => { }, DispatcherPriority.Background);` ждёт без тайм-аута, а вызов на E2eGameWalk.cs:133 стоит вне try (try охватывает только FeedFixture). У AwaitApplied предел есть (:93), у уступки нет.
4. VoiceGame теперь зависит от журнала: E2eWalkVoice.Journal.cs:87-91 `if (journal == null) { return false; }`. Без журнала регрессии шаг «голос» игры получит отказ, хотя раньше шёл по факту.
5. Отказ в VoiceGame называет команду через имя шага (E2eGameWalk.cs:135 `label + " «" + phrase + "»"`), сам текст причины общий: E2eWalkVoice.cs:32 «команда не дошла: в журнале нет голосовой строки поданной команды».
6. Номера строк в отчёте чуть съехали: строка PreviewDone в коде на PlayerFlow.PreGame.Record.cs:108-114 (в отчёте :103-113, это комментарий с :103), проверка перехода на E2eWalk.cs:265-272 (в отчёте :260-268).
7. Тело FlowDecl.GetKind сигнатурой не нашлось (grep `static CommandKind GetKind` по tools/player пуст). Ложных срабатываний FindBackButton на кнопках без команды быть не должно: `Back` = 2, а не 0 (FlowModel.cs:56-60, первый член `Confirm`).

## Ответы на вопросы

1. Подтверждено. Клетка лежит в той же строке, третьей: src/DanceLab.Core/Flow/PlayerFlow.PreGame.Record.cs:112-114 `PressCell(Targets.PreviewDoneLibrary, S(PreGameScreen.Menu), Targets.PreviewDoneLibrary), StepCell(CommandKind.ToTracks, null, (null, S(PreGameScreen.Menu), Targets.PreviewDoneLibrary))`: та же цель и то же действие, что у кнопки. Действие: Targets.PreGame.Record.cs:38 `PreviewDoneLibrary = "PreviewDone.Library"`, тело MainWindow.Flow.Record.cs:165 `actions.Register(Targets.PreviewDoneLibrary, step => node.BackToLibrary())`, кнопка PreviewScreens.cs:70 `new BandItem("К трекам", CommandKind.Press, Targets.PreviewDoneLibrary)`. tools/player/Input/VoiceInput.cs в коммите нет (--stat). На PreviewOffer клетки ToTracks нет: grep `ToTracks` по src/DanceLab.Core даёт в PreGame-таблицах только Record.cs:113 (остальное ступень Play). Спека: pregame-states.md:251 `| PreviewDone | ToTracks (голос «к трекам») | | Menu | PreviewDone.Library |`.
2. Подтверждено, с замечанием 2. Тесты tests/DanceLab.View.Tests/FlowPreviewDoneVoiceTests.cs:39-51 (с PreviewDone: экран и автомат на Menu) и :56-68 (с PreviewOffer: экран и автомат не меняются). Существующие тесты не тронуты: под tests/ в коммите только новый файл.
3. Подтверждено по коду. E2eWalk.cs:245-249: `ui.FindBackButton(root) ?? ui.FindButtonStartingWith(root, "‹ ")`, поиск по префиксу остался запасным. CatalogUi.cs:126-148: `if (child is Button button && FlowDecl.GetKind(button) == CommandKind.Back)`. Команду Back ставит только шапка: grep `CommandKind.Back` по tools/player даёт одну установку, HeaderView.cs:109 `FlowDecl.SetKind(_backButton, CommandKind.Back)`. «‹ Предыдущее» имеет команду Press (explore-255-previous.md:7), под новый поиск не попадает. Проверка перехода не тронута и на месте: E2eWalk.cs:265-272 `if (to == from) { ... StepFact(from, "жест", false, string.Empty, cause, "возврат в меню"); SkipNoMenu();`. Нахождение шапки в GestureRoot на Record подтверждено косвенно: PreGameStylesRecordsRegression.cs:196 ищет «‹ Записи» шапки карточки в `window.preGame.GestureRoot`.
4. Подтверждено. E2eWalkVoice.Journal.cs:123-134: `AwaitApplied` и одна уступка `InvokeAsync(..., DispatcherPriority.Background)`. Фиксированных пауз в диффе нет: `git show d00e2cab --format= | grep -nE '^[+-].*(Thread\.Sleep|Task\.Delay|[^a-zA-Z]Delay\()'` пусто. Предел прежний: AwaitApplied на :93 `var deadline = DateTime.UtcNow + VoiceAppliedLimit;`, :22 `VoiceAppliedLimit = TimeSpan.FromSeconds(5.0)`, в диффе этих строк нет. Все четыре подачи фикстур шагомера e2e идут через нового помощника: E2eGameWalk.cs:133, E2eWalkVoice.cs:70, :117, :164; остаточных вызовов `AwaitApplied(` вне помощника нет. Отказ называет команду через имя шага (E2eGameWalk.cs:135).
5. Частично. Лимит строк: `node tools/code_size/code_size.ts 200` из копии: «files: 1853; over 200 code lines: 0; 151-200: 247». Код продукта тронут только в строке маршрута и её комментарии (Record.cs:103-114); остальные семь файлов: тест, каркас Regression, отчёт. Лишних файлов нет: 8 файлов, все названы в брифе. Отчёт без длинных тире: не подтверждено (замечание 1).

## Не подтверждено

1. Достаточность одной уступки для гонки «сначала» и «медленнее» (explore-255-speed.md:17: «подана через 0 мс после применения Restart»). Статически не доказывается, решает прогон e2e 255+.
2. Тела помощников PressCell (PlayerFlow.PreGame.cs:132), StepCell (PlayerFlow.PreGameSteps.cs:65) и RecordPressRow не читал: равенство клетки ToTracks клетке кнопки подтверждено по аргументам, не по телу.
3. Что кнопка возврата шапки на Record действительно стоит в GestureRoot раньше или позже кнопки исполнений: прямо не читал, только косвенно (ответ 3).
4. AwaitApplied ждёт строку `input` голосовой команды (E2eWalkVoice.Journal.cs:103-104), то есть подачу, а не строку применения. Что применение успевает за одну уступку, не проверял.
5. Прочие подачи фикстур вне шагомера e2e (CatalogVoiceTabsRegression.cs:51-70, PreGameVoiceSpeedAngleRegression.cs:76-85 и другие) на ту же гонку не проверял; по отчёту исполнителя они не тронуты.
6. Сборку, тесты и e2e не запускал (запрет брифа); «COPY TEST RESULT: OK» взято из отчёта исполнителя.

Просмотрено: d00e2cab (8 файлов диффа), specs/player/pregame-states.md:225-264, E2eWalk.cs:226-272, E2eWalkVoice.Journal.cs:78-116, CatalogUi.cs:150-180, HeaderView.cs:100-116, FlowModel.cs:54-70, PlayerFlow.Screens.cs:28-64, explore-255-previous.md и explore-255-speed.md (grep) — 9 вызовов.
