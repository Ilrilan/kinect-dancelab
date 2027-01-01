Текущее состояние: после правок 7a3c9b26 и e14a605b вердикт в разделе «Дополнение по e14a605b» в конце файла.

Вердикт: блокирующее есть, одно (Блокирует 1). Поведение продукта не меняется, замечание типовое: нескольким полям даны общие поверхности шире вызовов класса, чего бриф не разрешал. Остальные вопросы подтверждены.

Блокирует:

1. Требование 2 брифа не выполнено в двух местах: «если в назначенной поверхности есть члены, которых класс не зовёт, и их зовёт кто-то ещё из этого списка, выдели общую меньшую поверхность» и «Статические параметры HudTexts.ShowHud и HudTexts.ShowChrome получают поверхности, которых требует тело». Кроме IAttemptPlayMenuView (требование 1), меньшие поверхности для потребителей шага 2 не выделены; в отчёте исполнителя (раздел «Что не получилось») отклонение не названо.
   1.1 tools/player/Attempt/AttemptPlayback.cs:32 `private readonly IAttemptHudView game;`. Класс зовёт только SetPlayButton, SetPlaying, SetPaused (:235-237). В IAttemptHudView восемь членов (tools/player/Attempt/AttemptViewParts.cs:29-51); SetHud, SetPauseHud, SetTime, SetScore, SetSpeed зовёт HudTexts.cs:28,34,48,52,64,65,68, то есть потребитель из списка.
   1.2 tools/player/Features/AttemptHudOps.cs:45 `private readonly IAttemptCountdownView countdown;`. Единственный вызов :120 `countdown.ShowCountdown(null);`. ShowPrepare, SetCountdown, SetCountdownOverlay зовут AttemptRestart.cs:64-66,85 и AttemptFlowCommands.cs:101-103.
   1.3 tools/player/Features/AttemptFlowCommands.cs:56 `private readonly IAttemptCountdownView game;`. Зовёт ShowCountdown, ShowPrepare, SetCountdownOverlay (:101-103); SetCountdown не зовёт, его зовёт AttemptRestart.cs:64,108.
   1.4 tools/player/Features/AttemptHudOps.cs:44 `private readonly IAttemptHudView game;`. Объект уходит только в HudTexts.ShowHud (:88) и ShowChrome (:123), вместе они не зовут SetPlayButton (AttemptViewParts.cs:51); его зовёт AttemptPlayback.cs:235.
   1.5 tools/player/Attempt/HudTexts.cs:20 `internal static void ShowHud(IAttemptHudView game, ...)` телом зовёт два члена из восьми, SetHud и SetPauseHud (:28,34,48,52); HudTexts.cs:61 `internal static void ShowChrome(IAttemptHudView game, ...)` зовёт пять (:64-68).
   Вид исправления: развести IAttemptHudView и IAttemptCountdownView на поверхности по потребителю, IAttemptView наследует все; вызовы и их порядок не меняются.

Стоит поправить:

1. tools/player/Attempt/AttemptViewParts.cs:3 `// поверхность с несколькими потребителями делится по потребителям.` не соответствует коду: у четырёх поверхностей по-прежнему несколько потребителей, :12 IAttemptGateView (AttemptStartGateOps, AttemptRestart), :25 IAttemptHudView (трое), :54-55 IAttemptCountdownView (четверо), :173-174 IUserBodyView (двое). Формулировку задало требование 4 брифа, но для кода она ложна.
2. tests/DanceLab.View.Tests/StubAttemptView.cs:20 `public double? LastZoom;` мёртвое поле: единственный писатель (SetZoom) удалён этим коммитом, других упоминаний LastZoom в tools, tests, src нет (grep дал одну строку, само объявление). Исполнитель оставил поле сознательно.

Заметки:

1. AttemptRestart не зовёт SetPlaying и SetPaused: подтверждено. В tools/player эти члены зовут только AttemptPlayback.cs:236-237 и HudTexts.cs:66-67. Все вызовы вида в AttemptRestart: :64-66, :85, :108-109, :120-121, :133-134, :240, :273-274 и :294 `gate.ShowStartGate(false);`. Отказ от поля IAttemptHudView соответствует указанию брифа сверять список членов с кодом.
2. AttemptRestart.cs:31 `gate` (IAttemptGateView) и AttemptLiveRun.cs:48 `game` (IUserBodyView) тоже содержат члены, которых класс не зовёт (SetStartGateHint, SetStartGateProgress; SetGhostLengths), но их другие потребители (AttemptStartGateOps, UserBodyDisplay) вне списка требования 2, условие выделения из брифа не наступает. По букве брифа не нарушение, по правилу :97 поля шире вызовов.
3. tools/player/Features/AttemptFeature.cs:410 `(IAttemptView.SetStopPoseHold)` оставлен без правки: для корня сборки это верно, IAttemptView наследует IAttemptStopPoseView. Тот же адрес в AttemptStopPoseOps.cs:87 обновлён.
4. tests/DanceLab.View.Tests/HudTextsTests.cs:6 упоминает SetZoom в шапке: устарело ещё до этой задачи, вне диффа.
5. Main после базы меняет AttemptRestart.cs (T112s-b11: поля history и card после owner, вторая строка сигнатуры, две строки тела). Строки ветки (:30-31, :45, :294) эти правки не задевают, конфликта слияния не ожидаю; слияние не делал.
6. Бриф внутренне противоречив: требование 2 оставляет параметр конструктора IAttemptView, требование 3 пишет, что параметров IAttemptView вне корня не остаётся. В коде пять таких параметров (вопрос 4).

Ответы по вопросам:

1. Подтверждено. IAttemptStageView удалена, имя осталось только в трёх исторических комментариях AttemptViewParts.cs:147,173,184, потребителей нет. IAttemptStopPoseView (:186-190, SetStopPoseHold); IUserBodyView (:175-182, SetGhostUser, SetGhostLengths); IVideoFrameView (:149-171, шесть членов); IAttemptPlayMenuView (:73-80, SetPauseMenuHint, SetPauseMenu); IAttemptPauseView (:84-115, десять членов: восемь методов и два свойства). IAttemptView.cs:9-11 наследует десять поверхностей, своих членов нет. SetZoom в IAttemptView и AttemptViewParts нет; оставшиеся SetZoom относятся к IViewsView (IViewsView.cs:15) и ZoomControl. Каждый член каждой поверхности кем-то зовётся, мёртвых членов нет. Списки потребителей в шапках поверхностей соответствуют коду, кроме общего предложения :3 (Стоит поправить 1).
2. По полям (grep всех членов поля, не только с префиксом Set/Show):
   - AttemptPlayback: menu (IAttemptPlayMenuView) 2 из 2, чисто; game (IAttemptHudView) 3 из 8 (1.1).
   - AttemptRestart: game (IAttemptCountdownView) 4 из 4, чисто; gate (IAttemptGateView) 1 из 3 (Заметки 2).
   - AttemptHudOps: game (IAttemptHudView) напрямую 0, через HudTexts 7 из 8 (1.4); countdown (IAttemptCountdownView) 1 из 4 (1.2).
   - AttemptFlowCommands: preview (IAttemptPreviewView) 1 из 1, чисто; game (IAttemptCountdownView) 3 из 4 (1.3).
   - AttemptLiveRun: game (IUserBodyView) 1 из 2 (Заметки 2).
   - HudTexts: ShowHud 2 из 8, ShowChrome 5 из 8 (1.5).
   Параметр конструктора остался IAttemptView и присваивается каждому полю: AttemptPlayback.cs:47, :50-51; AttemptRestart.cs:41, :44-45; AttemptHudOps.cs:56, :60-61; AttemptFlowCommands.cs:61, :64-65. AttemptLiveRun.cs:60: параметр IAttemptView, присваивание вне диффа.
3. Девять комментариев подтверждены, в диффе каждый заменён с «через IAttemptView» на имя поверхности: AttemptStartGateOps.cs:7,43; AttemptStopPoseOps.cs:6,56,87; FinalOverlay.cs:5; PauseScreensOps.cs:7; UserBodyDisplay.cs:6; VideoFrameStep.cs:4. Остальные упоминания IAttemptView в комментариях tools/player (AttemptFeature.cs:5,32,66; MainWindow.Play.cs:52; GameChrome.Attempt.cs:10) относятся к корню сборки и стыковке, где тип действительно IAttemptView. Шапка AttemptViewParts.cs:1-5 верна, кроме предложения :3. StubAttemptView.SetZoom удалён, зовущих нет: в tests SetZoom остался у заглушки IViewsView (ViewsFeatureTests.Helpers.cs:56) и у ZoomControl; осталось поле LastZoom.
4. Полей типа IAttemptView в tools/player вне Regression не осталось (grep -w по ветке t112sb10b). Параметры остались в пяти конструкторах: AttemptPlayback.cs:47, AttemptRestart.cs:41, AttemptHudOps.cs:56, AttemptFlowCommands.cs:61, AttemptLiveRun.cs:60; это предписано требованием 2 брифа. Прочие вхождения: корень AttemptFeature.cs:68 и AttemptParts.cs:97, объявление GameChrome.Attempt.cs:23, комментарии. HudTexts.ShowHud (HudTexts.cs:20) и ShowChrome (:61) получили IAttemptHudView; «которых требует тело» строго не выполнено (1.5).
5. Подтверждено по диффу: меняются типы полей и параметров, новые поля получают тот же объект (AttemptPlayback.cs:50-51, AttemptRestart.cs:44-45, AttemptHudOps.cs:60-61, AttemptFlowCommands.cs:64-65), правятся комментарии; аргументы и порядок вызовов не менялись. Тесты тронуты только в StubAttemptView.cs (удаление SetZoom). Skip, pragma и SuppressMessage в диффе нет.
6. code_size из копии (HEAD 18850792, ветка t112sb10b): `files: 1870; over 200 code lines: 0; 151-200: 248; total code lines: 154827`. Коммит один, 18850792; база 08749e5d совпадает с merge-base с main; 16 файлов, stat совпадает с `git diff 08749e5d..t112sb10b --stat`. commit-msg*.txt в коммите нет; в копии лежит неотслеживаемый commit-msg-1.txt.

Не подтверждено:

- Сборка тестового проекта (0 ошибок, 0 предупреждений) и прогон тестов: по брифу не запускал.
- Отсутствие в тестах прямых реализаций узких поверхностей: по tests искал только IAttemptStageView, SetZoom, LastZoom.
- Присваивание this.game = game в конструкторе AttemptLiveRun.cs:60: строка вне диффа.
- Файл фактов explore-solid-b.md (раздел 3) и ревью шага 1 не читал, сверял по коду ветки.
- Результат слияния с main не проверял.

Дополнение по 7a3c9b26

Вердикт по правке: блокирующее замечание первого прохода (Блокирует 1) снято, проверка (1) выполнена у всех шести потребителей и обоих статических методов HudTexts. Найдено новое блокирующее: заявленная проверка (2) не выполнена, четыре члена в AttemptViewParts.cs объявлены дважды. Поведение продукта не меняется.

Блокирует:

1. Повторные объявления членов в tools/player/Attempt/AttemptViewParts.cs на 7a3c9b26:
   - ShowCountdown: :41 `void ShowCountdown(int? seconds);` в IAttemptCountdownView и :191 та же строка в ICountdownShowView;
   - ShowPrepare: :44 в IAttemptCountdownView и :239 в IAttemptFlowCommandsView;
   - SetCountdownOverlay: :50 в IAttemptCountdownView и :242 в IAttemptFlowCommandsView;
   - SetPreview: :127 в IAttemptPreviewView и :245 в IAttemptFlowCommandsView.
   Доказательство командой: `git show 7a3c9b26:tools/player/Attempt/AttemptViewParts.cs | grep -E '^\s+(void|bool|double) [A-Za-z]+' | awk '{print $2}' | sort | uniq -d` выводит `ShowCountdown(int?`, `ShowPrepare(string?`, `SetCountdownOverlay(bool`, `SetPreview(bool`. Причина: IAttemptCountdownView (:38-51) и IAttemptPreviewView (:123-128) не наследуют узкие поверхности и объявляют члены сами; объединениями стали только IAttemptGateView (:20 `internal interface IAttemptGateView : IStartGateShowView`), IAttemptHudView (:32) и IUserBodyView (:159). По моему чтению сборке это не мешает (реализации публичные, по типу IAttemptView члены напрямую не зовутся), сборку не запускал. Возможный вид исправления: IAttemptCountdownView наследует ICountdownShowView и общую поверхность ShowPrepare и SetCountdownOverlay, IAttemptFlowCommandsView наследует IAttemptPreviewView вместо повторного объявления SetPreview.

Стоит поправить:

1. IAttemptPreviewView осталась без потребителя. На 7a3c9b26 имя встречается только в объявлении (AttemptViewParts.cs:123) и в базовом списке IAttemptView.cs:13; AttemptFlowCommands.cs:56 теперь `private readonly IAttemptFlowCommandsView game;`. Её единственный член продублирован (:245), summary :121-122 «потребитель: AttemptFlowCommands через узкую IAttemptFlowCommandsView» неверен. По правилу брифа шага 1 (поверхность убирается, если у неё нет потребителей) её нужно убрать либо наследовать, а не дублировать.
2. Шапка AttemptViewParts.cs снова разошлась с кодом: :6-8 «Части экрана остались объединениями» (две части не объединения); :5-6 «узкие поверхности наследуют их» (IAttemptCountdownView не наследует ICountdownShowView); :186-187 «ICountdownShowView ... зовут AttemptHudOps, AttemptFlowCommands, AttemptRestart, PrepareCountdown» (AttemptRestart и PrepareCountdown зовут ShowCountdown через собственное объявление :41). В IAttemptView.cs:10-11 «объединение десяти частей экрана и пяти узких поверхностей»: в базовом списке (:12-14) напрямую две узкие, IAttemptHudOpsView и IAttemptFlowCommandsView, остальные три приходят через части.

Подтверждено:

- Проверка (1): тип каждого поля содержит ровно вызываемые классом члены.
  AttemptPlayback.cs:32 IAttemptPlaybackView (SetPlayButton, SetPlaying, SetPaused), вызовы :235-237; :33 IAttemptPlayMenuView, вызовы :97, :100.
  AttemptRestart.cs:30 IAttemptCountdownView (4 члена), вызовы :64-66, :85, :108-109, :120-121, :133-134, :240, :273-274; :31 IStartGateShowView (ShowStartGate), вызов :294.
  AttemptHudOps.cs:45 IAttemptHudOpsView (IShowHudView, IShowChromeView, ICountdownShowView, 8 членов): напрямую :119 `game.ShowCountdown(null);`, через параметр :87 `HudTexts.ShowHud(game, ...)` и :122 `HudTexts.ShowChrome(game, ...)`.
  AttemptFlowCommands.cs:56 IAttemptFlowCommandsView (ShowCountdown, ShowPrepare, SetCountdownOverlay, SetPreview), вызовы :83, :99-101, :104, :111.
  AttemptLiveRun.cs:48 IGhostUserView (SetGhostUser), вызовы :132, :145.
  HudTexts.cs:20 `internal static void ShowHud(IShowHudView game, ...)` зовёт SetHud и SetPauseHud (:28,34,48,52); :61 `internal static void ShowChrome(IShowChromeView game, ...)` зовёт SetTime, SetScore, SetPlaying, SetPaused, SetSpeed (:64-68).
  Потребители шага 1 чистые: PrepareCountdown (4 из 4), AttemptStartGateOps (3 из 3), UserBodyDisplay (2 из 2), VideoFrameStep (6 из 6), AttemptStopPoseOps, FinalOverlay, PauseScreensOps (10 из 10).
- Параметры конструкторов остались IAttemptView (AttemptPlayback.cs:47, AttemptRestart.cs:41, AttemptFlowCommands.cs:60, AttemptHudOps.cs:56, AttemptLiveRun.cs:60), решение ведущего учтено.
- IAttemptView.cs:12-16 пустое объединение. Ни один член не потерян: все 43 на месте (38 методов и 5 свойств), сигнатуры прежние. Число 43 исправлено в дополнении по e14a605b, прежде здесь стояло 38 по моей ошибке счёта.
- (3) StubAttemptView.LastZoom удалён: grep LastZoom по tools, tests, src на 7a3c9b26 пуст.
- (4) В коммите меняются типы полей и параметров и комментарии; AttemptFlowCommands.cs:83,104,111 `game.SetPreview(...)` вместо `preview.SetPreview(...)` и AttemptHudOps.cs:119 `game.ShowCountdown(null)` вместо `countdown.ShowCountdown(null)` идут тому же объекту. Тесты тронуты только в StubAttemptView.cs (удаление одной строки). Skip, pragma и SuppressMessage в диффе нет. В тестах объединение реализует только StubAttemptView.cs:12 `internal sealed class StubAttemptView : IAttemptView`, прямых реализаций узких поверхностей нет.
- code_size из копии (HEAD 7a3c9b26): `files: 1870; over 200 code lines: 0; 151-200: 248; total code lines: 154854`. В коммите 10 файлов, commit-msg*.txt нет (в копии лежат неотслеживаемые commit-msg-1.txt и commit-msg-2.txt).

Не подтверждено:

- Сборка и тесты после правки: не запускал.
- Присваивание this.game = game в конструкторе AttemptLiveRun.cs:60: строка вне обоих диффов, не сверял.

Дополнение по e14a605b

Вердикт: блокирующее замечание дополнения по 7a3c9b26 снято. Проверки (1)-(4) подтверждены, блокирующего нет. Поведение продукта не меняется: в коммите меняются только два файла поверхностей и отчёт исполнителя.

Поправка к предыдущему дополнению: там было написано «все 38 на месте», это моя ошибка счёта (не учёл пять свойств). Членов 43: 38 методов и 5 свойств; в тексте выше число исправлено, вывод не меняется.

Подтверждено:

- (1) Дублей нет, ничего не потеряно. `git show e14a605b:tools/player/Attempt/AttemptViewParts.cs | grep -E '^\s+(void|bool|double) [A-Za-z]+' | awk '{print $2}' | sort | uniq -d` пуст. Мультимножество строк тел (без комментариев, без учёта порядка) совпадает с коммитом 18850792, diff пуст: те же 43 члена с прежними сигнатурами. Все 43 доступны через IAttemptView (IAttemptView.cs:14-17, 15 прямых баз): восемь частей дают 34 члена, IShowHudView 2, IShowChromeView 5, IAttemptPlaybackView добавляет SetPlayButton, IAttemptFlowCommandsView добавляет SetPreview.
- (2) Мёртвых поверхностей нет. У восьми частей и у всех пяти узких поверхностей потребителей есть поля или параметры с этим типом: IAttemptGateView (AttemptStartGateOps.cs:49), IAttemptCountdownView (AttemptRestart.cs:30, PrepareCountdown.cs:16), IAttemptPlayMenuView (AttemptPlayback.cs:33), IAttemptPauseView (PauseScreensOps.cs:21), IAttemptFinalView (FinalOverlay.cs:18), IVideoFrameView (VideoFrameStep.cs:19), IUserBodyView (UserBodyDisplay.cs:18), IAttemptStopPoseView (AttemptStopPoseOps.cs:60), IShowHudView (HudTexts.cs:20), IShowChromeView (HudTexts.cs:61), IAttemptHudOpsView (AttemptHudOps.cs:45), IAttemptPlaybackView (AttemptPlayback.cs:32), IAttemptFlowCommandsView (AttemptFlowCommands.cs:56), IStartGateShowView (AttemptRestart.cs:31), IGhostUserView (AttemptLiveRun.cs:48). IAttemptHudView и IAttemptPreviewView убраны, упоминаний в коде tools и tests нет, осталась только историческая шапка IAttemptView.cs:6-7.
- (3) Файлы потребителей коммитом не тронуты, типы полей прежние, состав каждой поверхности сверен по наследованию (AttemptViewParts.cs:20, :33, :136, :196, :210, :216, :224):
  AttemptPlayback.cs:32 IAttemptPlaybackView (SetPlaying, SetPaused, SetPlayButton), вызовы :235-237; :33 IAttemptPlayMenuView, вызовы :97, :100.
  AttemptRestart.cs:30 IAttemptCountdownView (ShowCountdown, ShowPrepare, SetCountdownOverlay, SetCountdown), вызовы :64-66, :85, :108-109, :120-121, :133-134, :240, :273-274; :31 IStartGateShowView, вызов :294.
  AttemptHudOps.cs:45 IAttemptHudOpsView (IShowHudView, IShowChromeView, ICountdownShowView, 8 членов): напрямую :119 `game.ShowCountdown(null);`, через параметр в ShowHud и ShowChrome (:87, :122), достигаются все восемь.
  AttemptFlowCommands.cs:56 IAttemptFlowCommandsView (ShowCountdown, ShowPrepare, SetCountdownOverlay, SetPreview), вызовы :83, :99-101, :104, :111.
  AttemptLiveRun.cs:48 IGhostUserView, вызовы :132, :145.
  HudTexts.cs:20 `internal static void ShowHud(IShowHudView game, ...)` зовёт SetHud и SetPauseHud (:28,34,48,52); :61 `internal static void ShowChrome(IShowChromeView game, ...)` зовёт SetTime, SetScore, SetPlaying, SetPaused, SetSpeed (:64-68).
  Потребители шага 1 чистые: PrepareCountdown (4 из 4), AttemptStartGateOps (3 из 3), UserBodyDisplay (2 из 2).
- (4) Шапки истинны, кроме одной неточности (Стоит поправить 1). AttemptViewParts.cs:3-5 перечисляет три общие поверхности с верным составом; :6-8 перечисляет восемь частей, и у каждой есть потребитель, зовущий её целиком; :163-164 и :171-172 теперь верно называют, кто через что зовёт ShowCountdown, ShowPrepare, SetCountdownOverlay. IAttemptView.cs:18-19 пустое объединение.
- В двух изменённых файлах нет Skip, pragma, SuppressMessage. code_size из копии (HEAD e14a605b): `files: 1870; over 200 code lines: 0; 151-200: 248; total code lines: 154847`. Тесты коммитом не тронуты. В копии лежат неотслеживаемые commit-msg-1.txt, commit-msg-2.txt, commit-msg-3.txt, в коммит они не входят.

Стоит поправить:

1. AttemptViewParts.cs:2-3 «поля и параметры потребителей типизированы узкими поверхностями ровно из вызываемых членов»: параметры конструкторов пяти потребителей остались IAttemptView (AttemptPlayback.cs:47, AttemptRestart.cs:41, AttemptFlowCommands.cs:60, AttemptHudOps.cs:56, AttemptLiveRun.cs:60), узкие типы получили только параметры HudTexts.ShowHud и ShowChrome. На 7a3c9b26 шапка говорила это точно, сейчас она шире факта; правда есть в IAttemptView.cs:4-5.

Заметки:

1. У трёх общих меньших поверхностей нет ни одного поля или параметра с их типом: IHudStateView, ICountdownShowView, IPrepareOverlayView существуют только как базы (AttemptViewParts.cs:196, :216; :33, :210, :224; :33, :224). Это не мёртвый код: без них члены пришлось бы объявить повторно. Но критерий «потребителей типа не осталось», по которому убрана IAttemptHudView, в строгом виде относится и к ним; терминологию стоит зафиксировать.
2. IAttemptView.cs:14-17 перечисляет 15 баз напрямую; IAttemptHudOpsView, IStartGateShowView и IGhostUserView уже доступны через части, в списке они избыточны. Вреда нет: теперь каждый член объявлен один раз, путей к разным объявлениям одного члена не осталось.

Не подтверждено:

- Сборка и тесты после правки: не запускал.

Просмотрено: первый проход: дифф 08749e5d..t112sb10b (16 файлов), целиком AttemptViewParts.cs и IAttemptView.cs, grep по tools/player, tests, src, specs/player/architecture.md:88-103, брифы review-t112s-b10-b.md и t112s-b10-b.md, отчёт исполнителя T112s-b10-b.md; дополнение по 7a3c9b26: коммит 7a3c9b26 (10 файлов), AttemptViewParts.cs и IAttemptView.cs на 7a3c9b26, grep по tools/player и tests, code_size; дополнение по e14a605b: коммит e14a605b (3 файла), AttemptViewParts.cs и IAttemptView.cs на e14a605b, grep по tools/player и tests, code_size (вызовов инструментов: 14 + 6 + 4, всего 24)
