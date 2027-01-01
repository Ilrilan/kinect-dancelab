# SOLID, второй круг, буква I (разделение интерфейсов), T112s

Статус: готово

Вердикт: принять с замечаниями

Объём: tools/player и src/DanceLab.Core: интерфейсы и их потребители по текущему main.
Во время обхода дорабатывалась задача T112s-b12 (часть A слита): файлы tools/player/SceneSetup/,
MainWindow.Flow.Scene.cs и MainWindow.SceneSetup.cs меняются, по-членно их не проверял.

## Находки

N | серьёзность | принцип или правило эталона | доказательство | что не так | направление
1 | желательно | ISP, правило эталона architecture.md:97 (потребитель видит только вызываемые члены) | AttemptPlayback.cs:47, AttemptRestart.cs:46, AttemptFlowCommands.cs:60, AttemptLiveRun.cs:60, AttemptHudOps.cs:56, AttemptParts.cs:97, AttemptFeature.cs:72: конструкторы принимают IAttemptView; поля сужены: AttemptPlayback.cs:32-33,40 (IAttemptPlaybackView, IAttemptPlayMenuView, IPlaybackOwner), AttemptRestart.cs:30-31,38, AttemptFlowCommands.cs:55-56, AttemptLiveRun.cs:47-48, AttemptHudOps.cs:44-45, AttemptStartGateOps.cs:48-49, PrepareCountdown.cs:16,20 | потребители получают объединение 15 поверхностей (IAttemptView.cs:14-17) и сужают его внутри класса, а не в точке сборки | передавать узкие поверхности параметрами конструкторов (продолжение нарезки T112s-b10)
2 | желательно | Single Source of Truth, границы чтения и записи (база принципов, слои b9) | ICarrierDiagnostics.cs:16: RestartClockGuardUtc { set; } в слое чтения; пишут потребители чтения PrepareCountdown.cs:58 и RestartMedia.cs:41,70; тот же член состояния объявлен ещё в четырёх поверхностях: ICarrierEventsHost.cs:25 (get), IRecordCardSpeedHost.cs:21 (get;set), IViewsHost.cs:52 (get;set), ITrackClockHost.cs:42 (get) | слой, заявленный как чтение, несёт установщик состояния владельца; факт «час guard рестарта» размазан по пяти поверхностям с разными формами доступа | установку перенести в метод владельца, читателям оставить get
3 | желательно | single writer of state, один владелец состояния носителя | IRestartOwner.cs:26,28,29,30-33,35: MusicEnded get;set, MediaGeneration get;set, SpeedSoundOpened get;set, SpeedSoundAppliedUtc set, SpeedSoundPendingSource set, RestartClockStartUtc set, RestartClockFixes set, RestartDiagRun get;set; пишут AttemptRestart.cs:250 (owner.MusicEnded = false), RestartMedia.cs:87 (owner.SpeedSoundOpened = false); поле carrierState.MusicEnded пишут пять поверхностей: CarrierEvents.cs:197, AttemptRestart.cs:250, MainWindow.Card.cs:71, MainWindow.Media.cs:80 (SpeedSoundOpened), MainWindow.Media.cs:92 (SetMusicEnded) | рестарт-потребители сохраняют право писать состояние носителя и диагностики (решение b9 оставило set-члены в IRestartOwner, IRestartOwner.cs:5-7) | рестарт читает состояние и зовёт методы владельца; set-члены уходят владельцу
4 | заметка | ISP, YAGNI | MainWindow.Flow.Scene.cs: ISceneFlowNode 35 членов (первый круг: 31), MainWindow.Flow.Record.cs: IRecordFlowNode 25 членов (первый круг: 22); рабочий потребитель один, реализация в том же файле, заглушки тестов есть | поверхности узлов потока растут при одном рабочем потребителе | при следующей нарезке делить по потребителям, не расширять объединения

## Состояние находок первого круга (solid-i.md)

Находка 1 (IAttemptView 44 члена, потребители видят лишнее) | частично снята | T112s-b10-a, T112s-b10-b, T112s-p1 (журнал, arch-critic-t109-change.md:647, :637): поверхность разрезана на 15 узких поверхностей частей экрана (IAttemptView.cs:14-17), потребители держат узкие поля (доказательства в находке 1); остался приём объединения в конструкторах | переехала в находку 1 этого отчёта
Находка 2 (дубли 14 членов IPlaybackOwner и IRestartOwner) | снята | T112s-b9 (arch-critic-t109-change.md:646): общие get-члены в одном слое ICarrierReader.cs:12-28, наследование ICarrierDiagnostics.cs:12, ICarrierPlaybackReader.cs:10, IPlaybackOwner.cs:14, IRestartOwner.cs:22; каждый член объявлен один раз; MusicEnded и SpeedSoundOpened пере-объявлены с set сознательно (IRestartOwner.cs:26,29) | остаток права записи в находке 3
Находка 3 (AttemptPlayback 3 из 23, PrepareCountdown 11 из 23) | снята | AttemptPlayback.cs:32-33,40: узкие поля показа и отдельный IPlaybackOwner; PrepareCountdown.cs:16,20: IAttemptCountdownView и ICarrierDiagnostics; CarrierOps получает чтение без действий рестарта (ICarrierPlaybackReader.cs:3)
Находка 4 (проходные члены в чужие фичи) | снята | T112s-b11 (arch-critic-t109-change.md:648): IGesturePoseHost.CollectBodySpots заменён швом (GesturePosePicker.cs:7, «шов вместо члена IGesturePoseHost»); AppendAttemptsForAll и SetStatus в AttemptOwnerHost.cs отсутствуют (grep 0 вхождений); снятие зафиксировано IRestartOwner.cs:8-10
Находка 5 (set-члены чужого состояния в IRestartOwner) | частично, решение владельца учтено | T112s-b9 оставил set-члены рестарта в поверхности (IRestartOwner.cs:5-7); носитель всё ещё доступен рестарту на запись (находка 3 этого отчёта) | направление прежнее
Находка 6 (IViewsState без рабочих потребителей) | снята | T112s-b7 (arch-critic-t109-change.md:644): упоминаний IViewsState в tools/player, src и tests 0 (grep) | интерфейс удалён

## Проверено и чисто

- IAttemptActions (37 членов, 28 файлов рабочего кода), IViewsHost (37, 7 файлов), ISceneSetupHost (37, 12 файлов): по-членный замер grep по ".Член" показал 0 мёртвых членов, минимальное использование члена 2 файла; широкие, но живые. Вердиктов по каждому потребителю не выдаю (см. Не подтверждено).
- Слои T112s-b9 (ICarrierReader 9 get-членов, ICarrierDiagnostics 6, ICarrierPlaybackReader 2): назначение узкое, каждый член объявлен один раз; вопросы владельца к каждому: интерфейсы нужны, отделяют чистых потребителей чтения от нечистого владельца (AttemptFeature, явные реализации одной строкой).
- События и Func-члены в интерфейсах: 0 (grep по tools/player, файлы I*.cs, после T112a1) - сохранилось.
- Список интерфейсов с одним-двумя файлами рабочего кода (34 из 119) поимённо совпадает с признанными «нужен» первого круга (шов для заглушек тестов, отделение чистой части фичи от окна); новые за волной: INextUpAdvisorHistory, ISceneSetupDriverHost - тот же шаблон.
- Граница ядра: интерфейсов в src/DanceLab.Core 0.
- code_size (предел 200): files 1883, over 200: 0, 151-200: 250, всего строк кода 156005.
- SceneSetup перестроен в папку tools/player/SceneSetup/ (SceneSetupStage.cs, SceneSetupState.cs, SceneSetupZoneRule.cs, SceneSetupPlace.cs, SceneSetupTexts.cs плюс четыре поверхности); находка S4 первого круга (S-буква) снимается задачей T112s-b12, заново не выдаётся.

## Метрики

- Интерфейсы: 119 объявлений, 119 уникальных имён (первый круг: 96 уникальных, 97 объявлений); в ядре 0.
- Топ ширины (членов): IMediaHost 40 (принят, файл фактов), ICarrierEventsHost 39 (принят), IViewsHost 37, ISceneSetupHost 37, IAttemptActions 37, ISceneFlowNode 35, IRecordCardLoaderHost 30, IRestartOwner 29 плюс слои 9/6/2, ILoginEntryStepHost 29, ISettingsHost 25, ISensorSessionHost 25, IRecordFlowNode 25, ISceneSetupSolverHost 22, ILoginFlowNode 22, IAttemptHost 21.
- Потребители (файлы рабочего кода): IAttemptActions 28, ISceneSetupHost 12, IPlaybackOwner 11, IAttemptHost 9, IViewsHost 7, IRestartOwner 6, ICarrierDiagnostics 6, IRecordCardLoaderHost 6, IMediaHost 6, ICarrierReader 5, ICarrierEventsHost 5.
- Интерфейсов с 2 и менее файлами рабочего кода: 34 из 119.
- Мёртвых членов в трёх замеренных широких поверхностях: 0; членов с одним файлом-потребителем: 0 (минимум 2).
- Замер ширины: awk-проход по блокам interface (глубина скобок, строки с ";"); замер потребителей: grep -rl по имени интерфейса, рабочие файлы без Regression и Shots.

## Не подтверждено

- По-членное потребление IAttemptActions, IViewsHost и ISceneSetupHost каждым файлом-потребителем в отдельности: посчитано только суммарно по членам (минимум 2 файла на член); выводов «потребитель X использует k из 37» нет.
- SceneSetup: часть B задачи T112s-b12 дорабатывалась во время обхода, число мест записи этапа настройки не замерял, строки переходов не сверял.
- Остальные широкие поверхности из списка «не подтвердил» первого круга (IRecordCardLoaderHost 30, ILoginEntryStepHost 29, ISensorSessionHost 25, ILoginFlowNode 22, IAttemptHost 21): по-членный замер не проводил, бюджет исчерпан.
- 34 интерфейса с 2 и менее файлами сверены со списком «нужен» первого круга поимённо, но повторной проверки необходимости каждого не делал.

Вне чек-листа: ничего серьёзного.
