# SOLID критик O, второй круг: принцип открытости и закрытости (T112s)

Статус: готово

Объём: tools/player (окно, вход, поток, фичи, виды, голос) и src/DanceLab.Core. База: SKILL.md и три references, specs/player/architecture.md (SA1-SA12), specs/decisions.md (Д21-Д23), отчёт первого круга knowledge/status/reports/solid-o.md, абзацы «Первый контур T112s» от 01.01.2027 в specs/player/arch-critic-t109-change.md (a1-a9, b1-b12a, p1, x). Среда сбойная: запускались только поиск, чтение и счётчик node tools/code_size/code_size.ts.

## Вердикт

принять с замечаниями

## Состояние находок первого круга (solid-o.md)

№ | состояние | доказательство по текущему main
1 | снята задачами T112s-a2 и T112s-b3; остаток видимости панелей выделен в находку 2 этого отчёта | таблица дескрипторов src/DanceLab.Core/Flow/ScreenTable.cs:123-199, 24 записи: подпись, листаемость, маршрут назад, подпись кнопки, видимые панели; grep -rc "case PreGameScreen": ScreenPaging.cs 0, BackRoutes.cs 0, BackButtonLabels.cs 0, ScreenPanelsVisibility.cs 0; остаток ScreenTitles.cs:27-37, четыре динамических case, принят абзацем T112s-a2
2 | снята задачей T112s-b5 в числовой части; структурные члены второго вида приняты решением о заделе (в All два значения, абзац T112s-b5) | источник src/DanceLab.Core/Profiles/ViewModes.cs:24-44 (Min, Max, All, Clamp, Label); зажим ViewModes.Clamp: AppearanceStore.cs:28, RecordCardState.cs:198, PauseCameraScreens.cs:138, SecondViewController.cs:262; голос VoiceInput.cs:62-63 читает Min и Max; ViewModes. в 21 рабочем файле (19 player, 2 core); остаточные литералы в умолчаниях, снимках и регрессиях перечислены как принятые в ViewModes.cs:8-12
3 | снята задачей T112s-b4 | VoiceInput.cs:31-64 таблица Handlers по VoiceAction, перевод через TryGetValue :119-124, действия без записи дают null; тест полноты по абзацу T112s-b4
4 | осталась (находка 3 этого отчёта) | AttemptStageOps.cs:64-78 switch по именам PlaySteps, 9 case; улучшение против первого круга: default :77 бросает ArgumentException, шаг не пропускается молча, но проверка только времени выполнения
S4 | снимается задачей T112s-b12 (по заданию диспетчера, не переоткрывал) | часть A слита: строки шага настройки сцены в таблице ядра, фабрика SceneSetupStep(...) в PlayerFlow.PreGame.Scene.cs:45 и далее

## Находки

№ | серьёзность | принцип или правило | доказательство | что не так | направление
1 | желательно | OCP: реестр по строковому ключу с правкой в нескольких файлах | Band.cs:134, :173; ContentRows.cs:163, :215; FinalBand.cs:94; PauseMenuBand.cs:124; PauseBandLayout.cs:75; HaloLayout.cs:31 (чтение по Tag) | литерал "band-target" написан в 8 местах 8 рабочих файлов, сопутствующий "no-gesture" в 2; новый класс целей жестов или переименование ключа правит 8 файлов; детектор: grep -rn '"band-target"' tools/player без Regression = 8 | одна константа (например Band.TargetTag) в строителях и в HaloLayout
2 | желательно | OCP: ручной список панелей, остаток первого круга 1 | ScreenPanelsVisibility.cs:22-56 (10 полей и 10 параметров конструктора), :65-74 (10 строк panels.Contains) | новая панель или экран с панелью требует член PanelId (ScreenTable.cs:51-62), поле, параметр конструктора, строку Show и построение панели в PreGameChrome, итого 4 правки в файле сверх таблицы; детектор: grep -c "panels.Contains(PanelId" ScreenPanelsVisibility.cs = 10 | словарь PanelId → UIElement, регистрация каждой панели в одном месте
3 | желательно | OCP: полнота по списку шагов, остаток первого круга 4 | AttemptStageOps.cs:64-78 | новое имя шага правит PlaySteps.cs, строки PlayerFlow.Play*.cs, этот switch и условия PlayGuards.cs; имена шагов строки, компилятор исчерпываемость switch не проверяет | тест полноты: StagePlay для каждого имени PlaySteps не бросает, по образцу теста полноты таблицы VoiceInputTests

## Таблица потока как точка расширения (по заданию)

- Новый экран до трека: Screens.cs:18 (член enum), ScreenTable.cs (одна запись), строки в PlayerFlow.PreGame.<семейство>.cs (клетки переходов); условия в PreGameGuards.<семейство>.cs только если строке нужно условие; если поддерево профилей может вернуться на новый экран, ещё switch в PreGameGuards.Profiles.cs:74-88 (15 case, имя-условие на экран). Базовый экран: 3 рабочих файла; с фиксированными панелями: 5-6. Против 8-9 правок первого круга.
- Новый шаг хода: PlaySteps.cs (имя), строки PlayerFlow.Play*.cs, условия PlayGuards.cs, switch AttemptStageOps.cs:64-78 (находка 3).
- Новая голосовая фраза: VoicePhraseTable.cs (фраза и член VoiceAction), запись в Handlers VoiceInput.cs:31-64. Три правки, switch снят.
- Новый ракурс: ViewModes.cs единственный источник значений и надписей, все зажимы и сравнения через Min, Max, All; структурные члены второго вида (SecondViewPanel и другие) остаются, принят критерий задела из абзаца T112s-b5.

## Смежные правила в пределах буквы

- Единый источник: список экранов один (Screens.cs:8, :18; среди рабочих enum tools/player второго списка экранов нет); подписи, маршруты и панели в ScreenTable; пути носителей и коды камер в CarrierFiles (T112s-b1); имена демо-профилей константами (T112s-b2). Параллельных перечислений не найдено: SceneSetupStep в ядре это фабрика состояния (PlayerFlow.PreGame.Scene.cs:45), сам enum остался один (tools/player/SceneSetupStep.cs:8).
- Явное состояние: находка S4 снимается T112s-b12, заново не выдавалась.
- Один владелец на занятие и необходимость каждого интерфейса: буквы S и I, не проверялись этим кругом.

## Проверено и чисто

- ScreenPaging, BackRoutes, BackButtonLabels, ScreenPanelsVisibility: переключателей по экрану нет (grep case PreGameScreen = 0 в четырёх файлах).
- ScreenTitles: четыре динамические подписи (:27-37), принято абзацем T112s-a2.
- ViewModes: остаточных сравнений с литералами 1 и 2 в рабочих файлах нет (grep "viewCount == 2", MakeCountItem(1), MakeCountItem(2): 0).
- Источники записей: RecordSetReader.cs, RecordCatalog.cs, RecordsLibrary.cs, RecordOrder.cs: switch и ручных списков источников нет.
- Жесты: GestureController.cs, GesturePresses.cs, GestureHoldState.cs без switch; 4 switch в GestureLeader.cs внутри ядра, принято первым кругом.
- PreGameGuards.Profiles.cs:74-88 и ProfilesLibrary.IsProfileScreen:253-267: каждое знание о поддереве профилей в одном месте, дубля списка экранов нет.
- BandFrameGeometry.cs:141-143: геометрия индикатора трёх листаемых экранов, default покрывает прочие; не дубль списка.
- Лимит размера: node tools/code_size/code_size.ts 200: files 1883; over 200: 0; 151-200: 250.

## Не подтвердил

- Прогоны: среда сбойная, сборку, тесты и player не запускал; полнота таблицы экранов подтверждается тестами по абзацу T112s-b3 (23 теста без окна), моим прогоном не подтверждена.
- T112s-b12 часть B сливается во время чтения: числа по SceneSetup*.cs, MainWindow.Flow.Scene.cs и MainWindow.SceneSetup.cs могли измениться после моих чтений.
- Структурные члены второго вида (MainWindow.cs, DuoLayoutView.cs) после b5 построчно не перечитывал: часть принята решением о заделе.

## Вне буквы

нет
