# T111f4h: записи и показ, старт попытки строками с условиями

## Шаг 1, код

Статус: в работе. Начало: 2026-12-25.
План: ядро (имена условия/действий, строки таблицы), фича RecordCardFeature,
регистрации окна, заглушка теста, прогон copy_test.sh (core, view).

Ход 1 (осмотр): прочитаны спека (разделы Механизм, Записи и показ, Условия,
Действия, Требования), PlayerFlow.PreGame.Record.cs, Targets.PreGame.Record.cs,
PreGameGuards.cs/.Scene.cs, MainWindow.Flow.Record.cs, RecordCardFeature.cs
(StartFromCard/PreviewOfferWanted/BackToLibrary), StepCell/BridgeCell/PressCell,
FlowActions (повтор имени действия throws), FlowGuards.
Подтверждено: PlayGuards.GateWanted зарегистрирован в MainWindow.Input.cs:607
(attemptFeature.StartGateWanted); строки-мосты в PlayerFlow.PreGame.Record.cs:54,62,63,68;
RegisterRecordFlowGuards пуст и зовётся (MainWindow.cs:1647).
Найдено расхождение с брифом: значение "Record.Dance" уже занято действием строки
меню «Танцевать» (Targets.RecordDance, registration -> ShowScreen(Styles),
PlayerFlow.PreGame.Record.cs:30). Повтор имени действия в FlowActions.Register
бросает InvalidOperationException. Решение: строкам попытки оставить "Record.Dance"
(как в спеке), строке меню сменить имя действия на новое Record.OpenStyles
(цель кнопки Targets.RecordDance не меняется); отметить в отчёте.

Ход 2 (итог): правки готовы, обе проверки прогнаны.

Подтверждено
- PlayGuards.GateWanted = "GateWanted" существует (PlayGuards.cs:18); для ступени Play
  зарегистрирован той же проверкой attemptFeature.StartGateWanted()
  (MainWindow.Input.cs:607, файл не правился). Нового условия GateWanted не заводил.
- Строка Players.Count:<n> уже есть с целью "тот же экран Record"
  (PlayerFlow.PreGame.Login.cs:37) — не тронута.
- Новые файлы: src/DanceLab.Core/Flow/PreGameGuards.Record.cs
  (PreGameGuards.PreviewOfferWanted = "PreviewOfferWanted").
- Targets.PreGame.Record.cs: добавлены RecordOfferPreview = "Record.OfferPreview",
  RecordWatch = "Record.Watch", RecordOpenStyles = "Record.OpenStyles";
  RecordStart ("Record.Start") и RecordDance ("Record.Dance") существуют и служат
  именами действий (переобъявлять нельзя: повтор члена частичного класса).
- PlayerFlow.PreGame.Record.cs: четыре BridgeCell сняты; «Старт» — StepCell с тремя
  вариантами (PreviewOfferWanted -> PreviewOffer/Record.OfferPreview; GateWanted ->
  Play.WaitStartPose/Record.Start; без условия -> Play.Countdown/Record.Start);
  «Посмотреть» — PressCell на Play.Preview/Record.Watch; «Сразу танцевать» и
  «Танцевать» после показа — по два варианта (GateWanted -> WaitStartPose, без
  условия -> Countdown), действие Record.Dance. Варианты в порядке таблицы спеки,
  безусловный последним. Строка меню «Танцевать» — действие Record.OpenStyles.
- RecordCardFeature.cs: CardSeq => cardSeq (internal, только чтение); общий вынос
  LoadCardRecord() (пустая карточка — «окно осталось», false); OfferPreview()
  (бывшая ветка предложения), StartRecord() (бывшая ветка старта);
  PreviewOfferWanted(string seq) — internal, читает переданную запись.
- MainWindow.Flow.Record.cs: IRecordFlowNode — StartFromCard снят, добавлены
  PreviewOfferWanted/OfferPreview/StartRecord с явными реализациями;
  RegisterRecordFlowGuards — guards.Register(PreGameGuards.PreviewOfferWanted,
  step => node.PreviewOfferWanted()); регистрации Record.OfferPreview -> node.OfferPreview,
  Record.Start -> node.StartRecord, Record.Watch -> node.StartPreview (тело прежнее),
  Record.Dance -> node.DancePreview (тело прежнее); сняты регистрации
  Targets.RecordStart/PreviewWatch/PreviewDance/PreviewDoneDance;
  PreviewDoneLibrary, CardBack, HeaderBack не тронуты; machine.State тела не читают.
- Заглушка FlowPreGameActionsStubNode.Record.cs: StartFromCard снят, добавлены
  PreviewOfferWanted (запись строки, false), OfferPreview, StartRecord.

Неверно или неточно в брифе
- Имя действия "Record.Dance" уже занято строкой меню «Танцевать» (PlayerFlow.PreGame.
  Record.cs:30, регистрация MainWindow.Flow.Record.cs:110); FlowActions.Register при
  повторе имени бросает InvalidOperationException. Решение: строкам попытки оставлено
  "Record.Dance" (как в спеке), строке меню имя действия сменено на новое
  RecordOpenStyles = "Record.OpenStyles"; цель кнопки Targets.RecordDance не менялась,
  тело регистрации прежнее (node.ShowScreen(Styles)). Поведение сохранено.
- "Прежний StartFromCard удаляется вместе с последним читателем" — полное удаление
  ломает компиляцию файлов вне моей области: MainWindow.Card.cs:36 (закрытая обёртка
  private void StartFromCard() => recordCard.StartFromCard()) и запрещённый
  MainWindow.Input.cs:779 (голосовой «старт» карточки, VoiceAction.Start) зовут её,
  плюс RecordCardFeatureTests звоят feature.StartFromCard(). Метод оставлен тонкой
  оболочкой (предикат -> OfferPreview/StartRecord) для пути вне таблицы; из таблицы
  и интерфейса он снят (член IRecordFlowNode и регистрация удалены).

Пропущено / не запускалось
- Полная проверка не запускалась (её делает следующий шаг); тесты мостов
  (FlowRecordButtonsTests, FlowRecordExtraButtonsTests и др.) и RecordCardFeatureTests
  не прогонялись и не правились.

Прогон
- copy_test.sh r2 h_code core PlayerFlowPreGame: error lines 0; тесты Failed 4,
  Passed 55: PlayerFlowPreGameRecordRowsTests.RecordCells_OnExpectedScreens_WithTargetActionAndTo,
  PlayerFlowPreGameBridgeTests.WholeTable_MarkedRows_Are29,
  PlayerFlowPreGameBridgeTests.PathBridges_MarkedOneUnconditionalVariantToSameScreen,
  PlayerFlowPreGameRecordRowsTests.EveryCell_ActionEqualsTargetKey_GuardEmpty.
  Ожидаемая причина: тесты держат старые мосты (BridgeCell, 29 помеченных строк)
  и правило «действие равно ключу цели», снятые задачей.
- copy_test.sh r2 h_code view FlowPreGameActions: error lines 0; тесты Failed 2,
  Passed 8: FlowPreGameActionsTests.RegisterRecord_RegistersAllTwentyOneTargets,
  FlowPreGameActionsTests.RecordBuilders_CallNodeWithSameArgument.
  Ожидаемая причина: список регистраций сменился (четыре целевых сняты, пять
  действий добавлены), тест ждёт старые имена и node.StartFromCard.
- Дотнет-сборка Core и PlayerTrial сверх скрипта: предупреждений в этих проектах нет;
  есть предсуществующее предупреждение MSB3245 (сборка nuitrack.net не найдена) в
  DanceLab.Capture.Nuitrack — окружение, к задаче не относится.

Ожидаемые строки журнала (две на действие, п.5 брифа)
- «Старт» (сенсор): строка таблицы PreGame.Record -> Play.WaitStartPose; Press
  (условие GateWanted) и программная строка -> Play.WaitStartPose; Program; попытка:
  ожидание начальной позы (NoteProgram в StartAttempt, AttemptFeature.cs:683).
- «Старт» (без сенсора): PreGame.Record -> Play.Countdown; Press и программная
  -> Play.Countdown; Program; попытка: старт (AttemptFeature.cs:688).
- «Посмотреть»: PreGame.PreviewOffer -> Play.Preview; Press и программная
  -> Play.Preview; Program; показ (AttemptFeature.cs:1037).
- «Сразу танцевать» и «Танцевать» после показа: как у «Старта», из шагов
  PreviewOffer/PreviewDone (WaitStartPose или Countdown по GateWanted).

Статус: шаг 1 (код) завершён.

Ход 5 (повторные прогоны): четыре быстрых — отказов 0: core Flow 99 из 99,
core PlayTable 16 из 16, view Flow 185 из 185, view RecordCard 19 из 19.
Полная copy_check t111f4h_t: сборка без ошибок и предупреждений, отказов 0:
Core 1018 (пропущено 2, всего 1020), Capture 93 из 93, Voice 22 + 1 пропущен = 23,
View 1409 из 1409.

## Шаг 2, тесты. Итог

Подтверждено
- Четыре моста записей сняты: BridgeTests ведёт 10 мостов пути и 20 помеченных строк
  (факты 1 и 6, имя теста WholeTable_MarkedRows_Are20).
- Строки старта попытки сверены с таблицей контракта новым
  PlayerFlowPreGameRecordStartRowsTests: три варианта «Старта» в порядке
  (PreviewOfferWanted в PreviewOffer с Record.OfferPreview; GateWanted в
  Play.WaitStartPose с Record.Start; без условия в Play.Countdown с Record.Start),
  «Посмотреть» в Play.Preview с Record.Watch, по два варианта «Сразу танцевать» и
  «Танцевать» после показа (GateWanted в WaitStartPose, без условия в Countdown,
  действие Record.Dance), «Танцевать» меню ведёт в Styles с Record.OpenStyles,
  мостов с целями RecordStart, PreviewWatch, PreviewDance, PreviewDoneDance нет.
- Условие PreviewOfferWanted зарегистрировано в реестре условий окна
  (новый FlowRecordStartStepsTests, окно без Show); на экранах Record, PreviewOffer,
  PreviewDone общая проверка PreGameStepRowsCoverage.Check проходит.
- Регистрации идут по действиям строк (21 имя, в том числе Record.OfferPreview,
  Record.Start, Record.Watch, Record.Dance, Record.OpenStyles); регистраций по целям
  мостов записей нет (отрицательные проверки); узел зовётся OfferPreview, StartRecord,
  StartPreview, DancePreview, ShowScreen:Styles.
- RecordCardFeatureTests зелёные без правок: фичу и её тесты обновил шаг 1.
- Полная проверка: сборка без ошибок и предупреждений, отказов 0.

Неверно или неточно
- Клетки с целями RecordStart, PreviewWatch, PreviewDance, PreviewDoneDance в таблице
  есть (это клетки с вариантами); нет именно мостов с этими целями. Проверено как
  отсутствие Bridge у всех вариантов этих клеток.
- Числа вариантов бриф не называл; по факту 776 и 61 ключ с несколькими вариантами.

Пропущено
- Два ошибочных дополнения отчёта попали в файл основной папки
  (C:/work/dancelab/knowledge/status/reports/T111f4h-record-start.md) до указания
  ведущего; чистить их не стал (файл основной папки больше не трогается), отчёт шага 2
  ведётся в этом файле.

Числа
| Число | Было | Стало |
|---|---|---|
| Мостов пути (BridgeCell) | 14 | 10 |
| Старых мостов Legacy | 10 | 10 |
| Помеченных строк | 24 | 20 |
| Строка-вариантов в таблице | 772 | 776 |
| Ключей с несколькими вариантами | 58 | 61 |
| Имен условий в реестре Guards | 13 | 14 |
| Тестов core Flow (быстрый h2a) | 96 | 99 |
| Тестов view Flow (быстрый h2c) | 183 | 185 |
Статус шага 2: готов.
