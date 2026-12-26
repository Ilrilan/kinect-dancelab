# T111f11b: источник голоса без чтения состояния окна, листание командой, снятие старого маршрута голоса

Дата: 2026-12-26
Статус: выполнено

## Сделано

Правки кода (все в копии C:/work/dancelab-wt/f11b, ветка f11b):

1. tools/player/Input/VoiceInput.cs переписан: конструктор с тремя аргументами
   (voice, input, journal), поля legacyRouter/onPlayStage/onRecordCard и параметры сняты;
   новый internal static FlowCommand? Translate(VoiceCommand): одна таблица соответствия
   по таблице брифа (Yes→Confirm, No→Cancel, Back→Back, Start/Resume/Restart/ToTracks/
   PageNext/PagePrev: тот же вид с пустой целью, Style→Press Record.Genre(код),
   три фильтра, OpenType→Press Record.OpenType(n), Profile→Press Profile.Open,
   три скорости, ViewAngle→Press Camera:cNN, ViewsTwo/ViewsOne→Press PauseViewsCount(2/1),
   None и прочее: null); Command пишет строку voice и подаёт перевод в раковину;
   PlayCommandOf снят; докстринги и шапка по правилу T111f11b (S1, S2). 102 строки кода.
2. tools/player/Features/VoiceGate.cs: правило слушания S3 (все экраны до игры, кроме
   Login вне шагов-вопросов и Menu; Play: пауза без отсчёта), чтение
   VoiceQuestionStep(CurrentScreen) снято; докстринги UpdateVoice, VoiceQuestionStep,
   CurrentScreen и шапка переписаны. 67 строк кода.
3. tools/player/Features/EdgePagerDriver.cs: член IEdgePagerHost.TurnPausePage снят,
   TurnPage переосмыслен (листание командой PageNext/PagePrev через общий вход, источник
   Gesture), UpdatePauseEdgePager зовёт host.TurnPage(±1) в обеих ветвях; докстринги
   UpdateEdgePager, UpdatePauseEdgePager и шапка поправлены. 114 строк кода.
4. tools/player/InputWindowHost.cs: TurnPage реализует window.gestureInput.TurnPage(delta),
   строка TurnPausePage снята. 92 строки кода.
5. tools/player/Startup/WindowCommandInput.cs: MakeVoiceInput строит VoiceInput тремя
   аргументами, комментарий переписан. 122 строки кода.
6. tools/player/Startup/WindowVoiceRoute.cs удалён целиком.
7. tools/player/MainWindow.Input.cs: OnVoiceCommand => voiceGate.OnVoiceCommand(command)
   с новым докстрингом; LegacyVoiceCommand и StepSpeedVoice сняты. 130 строк кода.
8. tools/player/MainWindow.VoiceAnswers.cs: VoiceQuestionStep истинна только для Login на
   восьми шагах (Question, Duo, Done.Known, Done.Suggest, Done.None, TimedOut.Known,
   TimedOut.Suggest, TimedOut.None); ветки Settings/SceneSetup/SceneCheck/SceneParams
   сняты; шапка и докстринг переписаны (S3). 13 строк кода.
9. tools/player/Startup/WindowFlowActions.cs: после HeaderBack добавлена регистрация
   Targets.PreGamePage (TurnPage по виду команды PageNext/PagePrev) с комментарием.
   78 строк кода.
10. tools/player/MainWindow.Flow.Record.cs: IRecordFlowNode получил OpenRecordOfType,
    StepSpeed, SetSpeed, CardViewAngle с докстрингами; семь регистраций действий
    (RecordOpenTypePrefix, SpeedDown, SpeedUp, SpeedNormal, SpeedPrefix, RecordViewAngle,
    RecordViewsCount) с комментариями T111f11b; условие PreGameGuards.RecordTypeAvailable
    зарегистрировано в SubscribeRecordPreviewFlow рядом с CameraSecondRowOpen (чтение
    preGame, без расширения узла); явные реализации узла: OpenRecordOfType (тело прежнего
    LegacyVoiceCommand, случай OpenType), StepSpeed (тело прежнего StepSpeedVoice слово в
    слово с заменой window.* на поля окна), SetSpeed (ползок отладочной панели),
    CardViewAngle => VoiceViewAngle(number); шапка дополнена двумя строками T111f11b.
    153 строки кода (лимит 200 не превышен).
11. tools/player/MainWindow.Views.cs: VoiceViewAngle(int number) одним аргументом,
    комментарий «internal: MainWindow.Flow.Record.cs (T111f11b)». 83 строки кода.
12. tools/player/Features/ViewsFeature.cs: VoiceViewAngle(int number) без onPause.
    179 строк кода.
13. tools/player/Features/CardViewController.cs: VoiceViewAngle(int number) без параметра
    onPause и без ветки паузы; докстринг переписан (на паузе ракурс ведёт строка
    SwitchAngle). 115 строк кода.

Тесты (tests/DanceLab.View.Tests):

- VoiceInputTests.cs переписан: стенд с тремя аргументами; факты (а)-(е) по брифу
  (Yes/No/Back/Start, полная таблица Translate 17 действий, перевода нет без аргумента
  и у None, отладочное оформление, Command подаёт ровно результат Translate для Back и
  SpeedDown). 150 строк кода.
- VoiceInputPlayTests.cs переписан: команды паузы и итогов в раковину с Voice теми же
  видами и целями; «старт» и листание вне ступени Play тоже подаются (источник ступень
  не читает); отладочное оформление без команд. 118 строк кода.
- VoiceGateTests.cs: MakeVoiceInput с тремя аргументами и раковиной; новые факты
  PreGame_ListensOnAllScreensExceptLoginAndMenu (перечисление PreGameScreen, Login только
  с шагом-вопросом) и Play_PausesWithoutCountdown_Listen; факт Command_GoesToVoiceInput
  проверяет раковину (Press Record.Genre:waltz, Voice). 200 строк кода (на лимите).
- VoiceQuestionStepTests.cs переписан: истина только Login на восьми шагах; ложь у Login
  на прочих шагах (в том числе Counting, NoSensor, Remeasure) и у всех прочих экранов
  (включая прежние Settings, SceneSetup, SceneCheck, SceneParams). 37 строк кода.
- EdgePagerDriverTests.cs: заглушка реализует один член TurnPage; факт паузы и новый факт
  листания назад проверяют записи одного члена со знаками +1 и -1 на обеих ветвях.
  161 строка кода.
- MainWindowFlowWiringTests.VoiceCardStart.cs: строка flow теперь вида Start без слова
  Press; проверяются Start, Voice и «окно осталось». 28 строк кода.
- MainWindowFlowWiringTests.VoiceYes.cs: правок не требует (конструктор VoiceInput в нём
  не используется).
- Новый MainWindowFlowWiringTests.VoicePaging.cs: (а) Back на Записях ведёт на Стиль со
  строкой flow Back+Voice; (б) Back в Настройках ведёт на Menu; (в) Back на Menu строки
  flow не даёт; (г) gestureInput.TurnPage(1) на Стиле даёт строку flow PageNext+Gesture;
  (д) IsRegistered истинно для Speed.Down, Speed.Up, Speed.Normal, Speed:,
  Record.OpenType:, Record.ViewAngle, Record.ViewsCount, PreGame.Page и
  guards.IsRegistered("RecordTypeAvailable"). 91 строка кода.

Попутные правки сверх списка пункта 13 (разрешены брифом как тесты, читающие снятые
члены или новые смыслы):

- CardViewControllerTests.cs: VoiceViewAngle одним аргументом. 86 строк кода.
- ViewsFeatureTests.CardView.cs: VoiceViewAngle одним аргументом; факт
  VoiceViewAngle_OnPause_SameCamera_ClosesCameraScreensOnly снят вместе с веткой onPause
  (на паузе голосовой ракурс ведёт строка SwitchAngle таблицы). 48 строк кода.
- FlowPreGameActionsStubNode.Record.cs: заглушка NodeStub реализует четыре новых члена
  IRecordFlowNode. 29 строк кода.
- MainWindowPlayWiringTests.cs: Window_Created_AllPlayStageActionsRegistered ждёт 244
  строки (было 239; +5 строк Press цели Speed на шагах танца от T111f11a), комментарий
  дополнен. 117 строк кода.

Прогоны (журналы C:/work/dancelab/.pm/out/f11b1_one.out, f11b2_one.out, f11b3_one.out):

- f11b1 view Voice: Passed! - Failed: 0, Passed: 83, Skipped: 0, Total: 83. Сборка без
  ошибок и предупреждений.
- f11b2 view Flow: Passed! - Failed: 0, Passed: 245, Skipped: 0, Total: 245. Сборка без
  ошибок и предупреждений.
- f11b3 view DanceLab (все тесты окна): Passed! - Failed: 0, Passed: 2506, Skipped: 0,
  Total: 2506 (было 2502, стало больше на новые факты). Сборка без ошибок и предупреждений.

git status --short: 22 изменённых файла, 1 удалённый (tools/player/Startup/
WindowVoiceRoute.cs), 2 новых (файл отчёта и MainWindowFlowWiringTests.VoicePaging.cs).
Ядро src/DanceLab.Core, папки Regression и Shots, спеки не менялись.

## Неверно или неточно

- Отклонений от брифа нет. Уточнения по ходу: (1) в своём новом факте листания назад
  сначала взял 12 тиков вместо 13 (переворот случается на 13-м, как в образце
  CursorHeldAtRightEdge_TurnsForward): исправлено до прогона; (2) VoiceGateTests вырос
  за лимит 200 строк кода (219): ужал два новых факта до ровно 200; (3) тест
  MainWindowPlayWiringTests упал не из-за снятого члена, а из-за счётчика зарегистрированных
  строк таблицы (239 -> 244, рост от строк T111f11a): поправлен в пределах нового смысла,
  перечислен выше.

## Пропущено

- Не пропущено ничего из брифа. «Не подтвердил» нет: все пункты 1-13 выполнены и
  подтверждены тремя зелёными прогонами.

## Первый контур (ведущий, 26.12.2026 07:52)

Прочитан дифф кода целиком (13 изменённых файлов и удалённый `WindowVoiceRoute.cs`) и новый файл тестов `MainWindowFlowWiringTests.VoicePaging.cs`.

Подтверждено:

1. `VoiceInput`: конструктор с тремя аргументами; `Translate` одна таблица соответствия по контракту спеки, состояние окна не читает; `Command` пишет строку ввода, в отладочном оформлении ничего не подаёт; `PlayCommandOf` и параметры `legacyRouter`, `onPlayStage`, `onRecordCard` сняты.
2. `VoiceGate.UpdateVoice`: слушание на ступени PreGame на всех экранах, кроме Menu и Login вне шагов-вопросов; на ступени Play прежнее правило.
3. Листание: `IEdgePagerHost` получил одну операцию `TurnPage` (команда через `gestureInput`), `TurnPausePage` снят, обе ветви `EdgePagerDriver` зовут её.
4. `WindowVoiceRoute.cs` удалён; `MainWindow.Input.cs` потерял `LegacyVoiceCommand` и `StepSpeedVoice`; `WindowCommandInput` строит источник голоса с тремя аргументами.
5. `MainWindow.VoiceAnswers.VoiceQuestionStep` истинен только для Login на восьми шагах.
6. Регистрации: семь действий и условие `RecordTypeAvailable` на месте; тела `OpenRecordOfType`, `StepSpeed`, `SetSpeed`, `CardViewAngle` повторяют прежнюю логику маршрута окна.
7. `VoiceViewAngle` остался без параметра паузы (ветка паузы снята: на паузе голосовой ракурс ведёт строка `SwitchAngle`).
8. Тесты окна: 2506 из 2506, сборка без предупреждений.

Замечания (вынесены в задачу T111f11b2):

1. Обучение жестам должно остаться вне слушания, как было в S84 до правки: там наставник говорит голосом, и микрофон может услышать слово из словаря команд. В этой правке экран Tutorial попал в слушание. Исключить.
2. `VoiceQuestionStep`: условие `screen == PreGameScreen.Login && step is "Question" or …` читается тяжело (шаблон с `or` и оператор `&&` в одной строке); поставить скобки вокруг шаблона.

Попутное расширение (записывается в спеку при слиянии): голосовое «выбрать профиль» теперь действует на всех экранах до игры, где есть кнопка профиля (раньше только на «Записях»); «ракурс N», «два или один ракурс», скорость и листание действуют там, где есть строки таблицы.
