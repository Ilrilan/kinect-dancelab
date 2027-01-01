# SOLID, буква I (разделение интерфейсов), T112s

Вердикт: принять с замечаниями

## Находки

№ | seriously | принцип или правило эталона | доказательство | что не так | направление
1 | важно | ISP, принцип 5 (architecture.md:97: поверхность показа несёт только те методы, которые фича зовёт) | tools/player/Attempt/IAttemptView.cs:10: 44 члена; единственная реализация GameChrome.Attempt.cs:23; потребители 28 файлов. Замер членов по потребителям (grep "game\."): AttemptStartGateOps.cs:55 зовёт 3 из 44 (SetStartGateHint, SetStartGateProgress, ShowStartGate); AttemptFlowCommands.cs:60 зовёт 4; AttemptPlayback.cs:46 зовёт 5; PrepareCountdown.cs:24 зовёт 4; HudTexts.cs:20 зовёт 7 | одна поверхность «весь игровой экран», каждый узкий потребитель видит 40 членов, которые не зовёт | разбить по частям экрана (пауза, HUD, отсчёт, ворота, финал, призрак) вокруг существующих частей
2 | важно | ISP, Single Source of Truth | tools/player/Attempt/IPlaybackOwner.cs:10 (23 члена) и tools/player/Attempt/IRestartOwner.cs:15 (43 члена), оба реализует один адаптер Features/AttemptOwnerHost.cs:20; 14 членов объявлены дважды: MediaOk, Media2Ok, VideoOk, MusicEnded, ViewCount, RestartClockGuardUtc, SpeedSoundFile, SpeedSoundStep, SpeedSoundOpened, UiMode, ClockSeconds, RestartDiag, AppendAttemptsForAll, ClosePauseCameraScreensCore; MusicEnded в одном get, в другом get;set | одно знание (состояние носителя) объявлено в двух поверхностях с расходящимися сигнатурами | общая базовая поверхность состояния носителя либо слияние владельцев
3 | важно | ISP (вопрос «все ли потребители используют все члены») | AttemptPlayback.cs:46 принимает IPlaybackOwner и зовёт 3 из 23 (ClosePauseCameraScreensCore, MenuHintText, RestartFromZeroByEffect); PrepareCountdown.cs:24 зовёт 11 из 23 | потребители чтения носителя тянут действия рестарта и показа | отделить чтение состояния носителя от действий рестарта и показа
4 | важно | правило 9 эталона (architecture.md:265: член Host, пересылающий в чужую фичу, не добавляется) | InputWindowHost.cs:81: IGesturePoseHost.CollectBodySpots => LoginFeature.CollectBodySpots; AttemptOwnerHost.cs:100: AppendAttemptsForAll => History.AppendAttemptsForAll; AttemptOwnerHost.cs:102: SetStatus => Card.SetStatus (через приватные однострочники :94,100,102) | члены интерфейсов реализованы пересылкой в чужие фичи | потребителю отдать узкую поверхность чужой фичи напрямую (образец IRecordCardClock), проходные члены снять
5 | желательно | single writer of state | IRestartOwner.cs:15 несёт set-члены чужого состояния: SpeedSoundAppliedUtc { set; }, SpeedSoundPendingSource { set; }, RestartClockStartUtc { set; }, RestartClockFixes { set; }, MusicEnded { get; set; }, MediaGeneration { get; set; }, RestartDiagRun { get; set; } | потребитель рестарта получает право писать состояние носителя и диагностики | set-члены оставить владельцу состояния носителя, рестарт читает через методы владельца
6 | желательно | Single Source of Truth код и спека | specs/player/architecture.md:240: читатели получают кадр через IViewsState.ZoomValue; замер: в рабочем коде IViewsState упомянут в единственном файле Features/ViewsFeature.cs:25,38,120-123 (объявление и реализация), прямые потребители только в тестах (tests/DanceLab.View.Tests/ViewsFeatureTests.Zoom.cs:22, приведение) | эталонная поверхность без рабочего потребителя: читатели берут значение через унаследованные члены IViewsActions | читателям передавать IViewsState параметром либо поглотить поверхность в IViewsActions

## Нужен ли интерфейс (вопрос владельца, item 2 брифа)

96 уникальных интерфейсов (97 объявлений), в src/DanceLab.Core интерфейсов нет. С одной реализацией: 93 из 96. С одним-двумя рабочими потребителями (замер refs по рабочему коду, тесты отдельно):

- ILoginFlowNode (MainWindow.Flow.Login.cs:25), IProfilesFlowNode (MainWindow.Flow.Profiles.cs:21), ISceneFlowNode (MainWindow.Flow.Scene.cs:35), IRecordFlowNode (MainWindow.Flow.Record.cs:34), IMiscFlowNode (MainWindow.Flow.Misc.cs:22): реализация и потребитель в одном файле, но «нужен»: отделяют регистрации строк таблицы от окна и имеют заглушки в тестах (tests/DanceLab.View.Tests/FlowPreGameActionsStubNode.*.cs).
- IAttemptOpsHost (Features/AttemptOpsHost.cs:29), IAttemptHudHost, IAttemptLiveHost, IAttemptCommandsHost, IAttemptStopPoseHost, IAttemptCoreActions, IDuoAttemptHost, IDuoEntryHost, IDuoAnswersActions, IEdgePagerHost (Features/EdgePagerDriver.cs:18), IGesturePlaneHost, IGesturePoseHost, IGestureScanHost, IRecordsLibraryHost (RecordsLibrary.cs:17), ISceneView (SceneFeature.cs:26), IScreenPagingHost (ScreenPaging.cs:14), ISessionRecorderHost (Features/SessionRecorder.cs:13), ISettingsView и ISettingsActions (SettingsFeature.cs:39,96), ITrackClockHost (TrackClock.cs:19), IVoiceGateHost (Features/VoiceGate.cs:15), IProfileEditorEntryHost (ProfileEditorEntry.cs:18), ISceneSetupSolverHost (SceneSetupSolver.cs:16): «нужен» по принципу 5 и Д21: отделяют чистую часть фичи от нечистого окна/вида, дают тестам шов; второй реализации не требуется и не заводится (YAGNI соблюдён).
- IPoseSource (PlayerSession.cs:21): «нужен»: несколько реализаций (рабочая и заглушки тестов tests/DanceLab.Capture.Tests/FakeSource.cs:7, tests/DanceLab.View.Tests/AttemptHudOpsTests.cs:172).
- IViewsState (ViewsFeature.cs:25): «нужен» как база IViewsActions и поверхность эталона, но прямых рабочих потребителей нет (находка 6).
- IGesturePoseHost: «нужен», но содержит проходной член (находка 4).

## Item 3 брифа: фабрики и события

Членов-событий в интерфейсах: 0 (замер по всем 97 объявлениям). Членов Func<...> в интерфейсах: 0 (после T112a1, известно, строка 11 файла фактов). Func<...> в конструкторах (AttemptFeature.cs:82-87: шесть Func от чужих поверхностей; AttemptHudOps.cs:49, AttemptLiveRun.cs:54) образец правила 9, помечен в коде, не находка.

## Item 4 брифа: проходные члены

Однострочных пересылок вида «I<И>.Член => ...» в рабочем коде 879 (грубый замер, включает ложные срабатывания регулярки). Топ файлов: InputWindowHost.cs 71, Features/AttemptOwnerHost.cs 66, Features/AttemptOpsHost.cs 56, MainWindow.Login.cs 46, CarrierWindowHost.cs 44, MainWindow.Card.cs 43, MainWindow.Media.cs 41. Подавляющая масса это sanctioned-адаптер окна по шаблону выноса (architecture.md:258). Члены, пересылающие в чужие фичи мимо узкой поверхности: находка 4 (три члена). Известно: 39 проходных членов трёх интерфейсов сняты задачей владельца состояния (architecture.md:265), остаток доходит.

## Известно (файл фактов, не переоткрывается)

IMediaHost 39 членов принят (строка 21); ICarrierEventsHost не сужается, потребитель один (строки 11, 50, 70); ILoginHost объединение пяти поверхностей и 10 своих, повтор с new ради однозначности (строки 19, 58, 71); IHistoryHost 10 и семь дублей контекста до переезда владельца (строки 17, 72); семейство IRecordCardHost разделено, фичи получают свои поверхности параметрами (строки 14, 15, 16); ISensorSessionHost сужен членом SetSensorIndicator (строка 9); IGameChecks отклонён как дорогой, проверки читают поля окна (строка 74); MainWindow 27 поверхностей и сужение поверхностей продолжается, принято (строка 25); IAttemptDemoInput контрактом окна (строка 73).

## Метрики

- Интерфейсы: 96 уникальных имён, 97 объявлений; в ядре (src/DanceLab.Core) 0. Измеритель ширины: awk-проход по блокам interface.
- Топ ширины (членов): IAttemptView 44, IRestartOwner 43, IMediaHost 39 (известно), ICarrierEventsHost 39 (известно), ISceneSetupHost 37, IViewsHost 37, ISceneFlowNode 31, IRecordCardLoaderHost 30, ILoginEntryStepHost 29, ISettingsHost 25, IAttemptActions 25, IPlaybackOwner 23, IRecordFlowNode 22, ISensorSessionHost 22, ILoginFlowNode 21.
- Интерфейсов с 10 и более членами: 33 (список замера от 15 членов и выше: 28 позиций, плюс 14-членные IProfilesFlowNode, IUiModeSwitchHost, IRecordCardFeatureHost).
- Корзины потребителей по рабочему коду: refs=1: 10,
 refs=2: 28, refs=3: 11, refs>=4: 58.
- Члены-события в интерфейсах: 0. Члены Func<...> в интерфейсах: 0 (после T112a1).
- Однострочные пересылки «I<И>.Член => ...»: 879 срабатываний (замер грубый), из них проходных в чужие фичи 3 члена (находка 4).
- code_size (предел 200): files 1857, over 200: 0, 151-200: 247, всего строк кода 154135.
- Граница ядра: using System.Windows в src/DanceLab.Core: 0.
- Проверенные соответствия «потребитель: использованные члены»: AttemptStartGateOps 3/44, AttemptFlowCommands 4/44, AttemptPlayback 5/44 (game) и 3/23 (owner), PrepareCountdown 4/44 и 11/23, HudTexts 7/44, AttemptRestart 35/43 (owner).

## Не подтвердил

- По-членное соответствие для остальных широких поверхностей (ISceneSetupHost 37, IViewsHost 37, ISceneFlowNode 31, IRecordCardLoaderHost 30, ILoginEntryStepHost 29, ISettingsHost 25, IAttemptActions 25, ISensorSessionHost 22, IRecordFlowNode 22, ILoginFlowNode 21): какие члены какому потребителю не нужны, замером не проверено, бюджет исчерпан; вердиктов по ним не выдаю.
- Остаток членов IRestartOwner у второго потребителя (RestartMedia) не читал; 35 из 43 подтверждены только по AttemptRestart.cs.
- Члены IPlaybackOwner (Media, Pos, MusicTailClock) проверены только по двум потребителям.
- Замер 879 однострочных пересылок включает ложные срабатывания регулярки, точное число явных реализаций интерфейсов не считал.

Вне буквы: ничего серьёзного.

готово
