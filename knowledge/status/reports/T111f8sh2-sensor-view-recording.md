# T111f8sh2: sensor_view MainWindow.cs, шаг второй (запись)

Дата: 24.12.2026. Копия: C:/work/dancelab-wt/s52-svrec (ветка s52-svrec, от main c0bce26).

Задача: из tools/sensor_view/MainWindow.cs вынести логику записи в тип RecordingController
(новый файл tools/sensor_view/RecordingController.cs). Перенос слово в слово, поведение и
публичная поверхность окна прежние. Цель: MainWindow.cs не длиннее ~500 строк кода.

## Инвентаризация

MainWindow.cs до: 606 строк кода (счётчик locfile.cjs). Состав выносимого (диапазоны текущего файла):

| Член | Обязанность | Строки | Зависит от | Новый путь и тип |
|---|---|---|---|---|
| enum RecState | состояния записи | 309-314 | ничего | tools/sensor_view/RecordingController.cs, RecordingController.RecState (public, вложен в internal) |
| RecCountdownSeconds | длина отсчёта | 316 | ничего | private const там же |
| recState, recPhaseStart, recSeconds, recScenario | поля автомата | 317-320 | ничего | private поля там же |
| RepoRoot | корень репо для папки captures | 322-331 | ничего (static) | private static там же |
| OnRecordButton | кнопка записи: старт или отмена | 333-356 | поля, session, busy, recButton/recSecondsBox/recNameBox, status | public метод RecordingController.OnRecordButton |
| StopRecordingNow | остановка с причиной и текстами | 358-387 | поля, session, recButton/recSecondsBox/recNameBox, front/top, status | public метод RecordingController.StopRecordingNow |
| OnRecordTick | тик: отсчёт, старт, остаток секунд | 389-436 | поля, s (LiveSession: Key, StartRecording, Recorder), front/top, status | public метод RecordingController.OnRecordTick |

Отдельной строкой: в MainWindow.cs остаются конструктор и компоновка, трекинг (OnStartStop, StartAsync, StopAsync, OnTick, ApplyDepth, DrawDepth), воспроизведение (LoadReplay, OnReplayTick, ApplyCommandLine, ShotIfRequested: не трогать по брифу), статистика (BuildStats, шаг первый), SetRecon/SetGhost, обёртки OnRecordButton/StopRecordingNow/OnRecordTick.

Поверхность RecordingController: ctor(Button recButton, TextBox recSecondsBox, TextBox recNameBox, TextBlock status, SkeletonCanvas front, SkeletonCanvas top, Func<LiveSession?> session, Func<bool> busy); RecState State; OnRecordButton(); StopRecordingNow(string); OnRecordTick(LiveSession s). Сеанс и busy окно отдаёт провайдерами () => session, () => busy. Внешние точки окна: лямбда Enter (91, 94), условие OnTick (640), вызов OnRecordTick (645), ApplyCommandLine вызывает OnRecordButton (182).

Проверка using DanceLab.Core.Reconstruction (строка 11): критик ошибся для текущего файла? Нет: единственный кандидат MultiUserReconstructor (строка 252, LoadReplay) живёт в DanceLab.View (src/DanceLab.View/MultiUserReconstructor.cs, namespace DanceLab.View), FloorGeometry из DanceLab.Core.Scene в MainWindow не упоминается. Using снимается, сборка подтвердит.

## Правки

- tools/sensor_view/RecordingController.cs создан: enum RecState, константа, 4 поля, RepoRoot, методы OnRecordButton/StopRecordingNow/OnRecordTick перенесены слово в слово; изменены только обращения session -> session(), busy -> busy(), шапка-комментарий. Добавлен ctor с 8 параметрами (элементы окна + провайдеры Func<LiveSession?> и Func<bool>) и свойство RecState State для обёрток окна.
- MainWindow.cs: снят using DanceLab.Core.Reconstruction; добавлены поле recording и одна строка в конструкторе; лямбда Enter и условия в OnTick (тихий сенсор и автостоп, строка 567 была за пределами перечня брифа, найдена grep-ом) используют recording.State; блок записи заменён тремя тонкими обёртками с прежними именами. LoadReplay/OnReplayTick/ApplyCommandLine не тронуты.
- tests/DanceLab.View.Tests/RecordingControllerTests.cs: 7 фактов (покой, подсказка без сеанса, подсказка при busy, вход в отсчёт, тик отсчёта с полотнами и статусом, остановка в отсчёте, остановка из покоя). Без окна (StaRunner) и без сенсора: LiveSession создаётся приватным конструктором через reflection на заглушках IPoseSource/IRawImageSource. Состояние Recording недостижимо без старта записи у живого сеанса (s.StartRecording -> LiveRecorder.Start), по брифу не тестируется.

## Прогон

`bash /c/work/dancelab/.pm/copy_check.sh s52-svrec f8sh2`: сборка exit 0 (предупреждения в проектах считаются ошибками, значит их нет), все тесты зелёные:

- Passed! DanceLab.Core.Tests: 984 (982 passed, 2 skipped) как и ожидалось;
- Passed! DanceLab.Capture.Tests: 93 как и ожидалось;
- Passed! DanceLab.Voice.Tests: 23 (22 passed, 1 skipped) как и ожидалось;
- Passed! DanceLab.View.Tests: 1335, было 1328, рост ровно на 7 новых фактов.

Размеры (счётчик locfile.cjs, строки кода без комментариев и пустых):

| Файл | До | После |
|---|---|---|
| tools/sensor_view/MainWindow.cs | 606 | 505 |
| tools/sensor_view/RecordingController.cs | новый | 143 |
| tests/DanceLab.View.Tests/RecordingControllerTests.cs | новый | 151 |

Методы нового типа длиннее 80 строк кода не превышают (OnRecordTick 48, StopRecordingNow 27, OnRecordButton 22).

## Сделано

- RecordingController (tools/sensor_view/RecordingController.cs, internal sealed, 143): enum RecState (public, вложен), RecCountdownSeconds, поля recState/recPhaseStart/recSeconds/recScenario, RepoRoot, методы OnRecordButton/StopRecordingNow/OnRecordTick, свойство State. Поверхность: ctor(Button recButton, TextBox recSecondsBox, TextBox recNameBox, TextBlock status, SkeletonCanvas front, SkeletonCanvas top, Func<LiveSession?> session, Func<bool> busy). Перенос слово в слово, изменены только session -> session(), busy -> busy() и шапка-комментарий.
- MainWindow.cs: блок записи заменён тремя тонкими обёртками с прежними именами (OnRecordButton, StopRecordingNow, OnRecordTick); поле recording + одна строка в конструкторе; лямбда Enter и оба условия в OnTick обращаются к recording.State; снят using DanceLab.Core.Reconstruction. LoadReplay/OnReplayTick/ApplyCommandLine не тронуты, публичная поверхность окна прежняя.
- Тесты: tests/DanceLab.View.Tests/RecordingControllerTests.cs, 7 фактов: свежий контроллер в покое; кнопка без сеанса (подсказка, покой); кнопка при busy; вход в отсчёт (состояние, текст кнопки, блокировка полей, разбор секунд и имени); тик отсчёта (полотна front/top и статус, покой сохраняется); остановка в отсчёте (текст отмены, сброс UI, снятие полотен); остановка из покоя (полотна сняты, статус не тронут). Окно не создаётся (StaRunner), сенсор не нужен: LiveSession собран приватным конструктором через reflection на заглушках IPoseSource/IRawImageSource.

## Неверно или неточно

- Частный бриф перечислял выносимые строки как 305-432 и «примерно 114 строк кода»; фактически блок 309-436 (128 физических строк). Счётчик брифа даёт иные границы; перенос полный, ничего не потеряно.
- В перечне брифа не было второго использования recState в OnTick: условие автостопа по минутам (теперь строка 567). Найдено grep-ом по всем ссылкам, правится неизбежно, отмечено в разделе Правки.
- Цель частного брифа «не длиннее примерно 500» достигнута (505); правило общего брифа «не больше 200» к этому файлу применится после выноса воспроизведения (следующий шаг цепочки, явно назначен следующему шагу).
- Состояние Recording и путь старта записи не покрыты тестами: вход туда требует s.StartRecording (LiveRecorder.Start пишет файлы у живого источника), что бриф запрещает тестировать. Остальная поверхность (покой, отсчёт, остановка) покрыта; это не «не подтвердил», тесты собираются и проходят.

## Пропущено

Нет. Бюджет не исчерпан (около 25 вызовов инструментов).
