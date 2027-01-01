# SOLID второй круг, буква S (единственная ответственность), T112s
Статус: готово

Вердикт: принять с замечаниями

Объём: tools/player (окно, вход, поток, фичи, виды, голос, регрессии) и src/DanceLab.Core. Слой захвата не входил. Только чтение и поиск; сборка и прогоны запрещены брифом (сбой среды с 08:36 01.01.2027). Main на момент чтения: вершина 9d1cf103, последний слитый шаг волны T112s-b12-a; T112s-b12-b сливалась во время чтения.

## Новые находки

| № | Серьёзность | Принцип или правило эталона | Доказательство | Что не так | Направление |
| --- | --- | --- | --- | --- | --- |
| 1 | желательно | Правило 10 эталона (architecture.md:266): владелец группы носителей MediaFeature; один писатель состояния | Features/RecordCardLoader.cs:50-63: media2Ok, mediaOk, videoOk, pendingRestore, pendingResume, musicEnded, currentMusicFile, mediaGeneration плюс media2.Stop/Close/Source пишутся загрузчиком карточки записи через host | Загрузчик записи (сущность RecordCardFeature, создаётся в RecordCardFeature.cs:91) сбрасывает состояние чужой области в десяток строк; сброс попытки рядом уже идёт одной операцией Attempt.ResetForNewRecord (RecordCardLoader.cs:66) | Одна операция сброса носителей на владельце (media.ResetForNewRecord), вызов из LoadRecord |
| 2 | желательно | Single Source of Truth: метка команды живёт в одном месте | «Старт»: BottomBand.cs:105, FinalBand.cs:84, FinalScreenView.cs:73, RecordSpeedBand.cs:37; «Танцевать»: PreGameChrome.Menu.cs:51, PreviewScreens.cs:69, ProfileContentBuilder.cs:90 | Метки одной команды собраны видами независимо; поверхности кнопок знает specs/player/labels.md:66; образец одной таблицы уже в ядре (ScreenTable и подписи кнопки назад, T112s-b3) | Таблица меток команд рядом с Targets, виды читают метку из неё |
| 3 | желательно | Один писатель состояния; эталон допускает переходно (architecture.md:255) | host.Profiles пишут DuoEntryOps.cs:145, LoginReturn.cs:48, LoginFeature.cs:106, TutorialFeature.cs:50; host.History пишет PreviewFlow.cs:154 | Хранилище профилей и историю пишут несколько фич через host | После переезда общего контекста под владельца оставить по одному писателю на поле |
| 4 | заметка | Предел метода 80 строк (architecture.md:286) | Детектор длинных методов по продукту без Regression/Shots: 20 методов длиннее 80; крупнейшие: CursorMetrics.cs 123 (конструктор), LoginBlockUpdater.cs 122 (UpdateLoginState), Startup/WindowGestureTick.cs 121 (Update), StopPoseScan.cs 119 (Run), GestureController.cs 118 (Step) | Методы длинные, но однозначные по имени (Build, Parse, Step, Run); первый круг принял 18 таких как известные | Дробить при следующих правках этих методов; отдельную задачу не заводить |

Вне чек-листа: Features/LoginReturn.cs:24 и :39 держит FlowCoordinator и зовёт coordinator.Program, а эталон запрещает фичам зависеть от координатора (architecture.md:96, К7); это буква D, передать её критику.

## Состояние находок первого круга (solid-s.md)

| Находка первого круга | Состояние | Доказательство по текущему коду |
| --- | --- | --- |
| 1 (важно) правило подмены кода камеры в трёх файлах | снята, T112s-b1 | Features/CarrierFiles.cs:28 WithCameraCode единственный владелец; Regex и Remove/Insert в CameraCodes.cs, RecordCardLoader.cs, SecondViewController.cs не остались (grep пуст); абзац задачи arch-critic-t109-change.md:336 |
| 2 (важно) имя демо-профиля в трёх местах | снята, T112s-b2 | DemoProfiles.cs:25, :28, :31 константы DemoProfileName, GuestProfileName, DemoModeProfileName; других литералов «Аня», «Гость», «Демо» в рабочем коде нет; абзац :320 |
| 3 (важно) HistoryFeature: четыре причины меняться | снята, T112s-b8 | пути истории через CarrierFiles.HistoryPath и DeleteHistoryFile (HistoryFeature.cs:75, :140-144, :231); советчик отдельный владелец NextUpAdvisor.cs:21, :30, :33, :58; Stopwatch и AdvisorAsk в HistoryFeature нет; абзац :342 |
| 4 (желательно) этап настройки сцены пишется в восьми местах | снимается задачей T112s-b12 | часть A слита: единственный писатель EnterStep, SceneSetupFeature.cs:139-144, SceneSetupStartSteps чист; часть B сливается во время чтения: на момент чтения писали SceneSetupPlaceStep.cs:42 и SceneSetupRoundSteps.cs:62, :97, :142; абзац :356 |
| 5 (желательно) поиск носителей внутри сущностей фич | частично, T112s-b1 | пути носителей у адаптера CarrierFiles; поиск остался именованной сущностью MediaFiles.cs:28-40 с одним зовущим (Features/MediaFeature.cs); прямые File.Exists вне адаптера: MediaFiles.cs:61, :76 и SpeedSoundController.cs:62, всего 6 IO-мест в Features вне CarrierFiles |
| 6 (желательно) имя GhostRenderHelpers | снята, T112s-x | tools/player/GhostGeometry.cs:14 class GhostGeometry; старого имени нет (grep даёт 0 строк); абзац :316 |
| 7 (желательно) метки «Старт» и «Танцевать» | осталась | находка 2 настоящего отчёта |
| 8 (желательно) host.Profiles и host.History пишут несколько фич | осталась | находка 3 настоящего отчёта |

## Метрики

- node tools/code_size/code_size.ts 200: files: 1883; over 200 code lines: 0; 151-200: 250; total code lines: 156005. Файлов продукта больше 200 строк кода нет, предел эталона (architecture.md:283) соблюдён.
- Файлов .cs в объёме (tools/player и src/DanceLab.Core): 804.
- Прямые File. и Directory. в Features вне CarrierFiles: 6 мест в 2 файлах (MediaFiles.cs 5, SpeedSoundController.cs 1).
- Файлы, пишущие строки журнала, вне Regression: 28; каждый пишет строки своей области, чужих писателей строк о курсоре нет: курсор пишут GestureController.cs:46 и :304 через свою сущность GestureJournalState.
- Детектор длинных методов (больше 80 строк): 20 в продукте без Regression и Shots; у первого круга было 18.
- Дубли литералов в рабочих видах: «Старт» в 4 файлах, «Танцевать» в 3.
- Писатели флагов хода: paused, resumeCountdown, previewMode, stopPoseRollback, mediaOk по 0-1 рассеянному месту; gesturesFrozen 2 (поле окна MainWindow.Startup.cs:241 и единственный писатель через IGameChecks, MainWindow.Input.cs:183); musicEnded 2 (одно место пересылка свойства AttemptOwnerHost.cs:157); startGate рассеянных писателей нет (совпадения по имени класса StartGate и поля ChromeWiring.cs:45).
- Чтения DateTime вне Regression и SystemClock: 17 мест, все сентинелы DateTime.MinValue (сбросы и сравнения), стеночных чтений нет: результат T112s-a9 подтверждён.
- Патч-маркеры (костыль, правка по прогону, TODO, HACK, FIXME) вне Regression: 0.
- Поля чужих фич как собственные поля фичи: не найдены, доступ идёт через host и поверхности (grep по Features).
- Ядро без WPF: using System.Windows в src/DanceLab.Core: 0 строк.

## Проверено и чисто

- Предел размера файлов (счётчик выше); крупнейшие классы: AttemptFeature (93 однострочных делегации к частям, шаблон эталона architecture.md:250), GameChrome, PreGameChrome, PreGameChrome.Profiles, GestureTracker, GhostCanvas, GestureController, LoginFeature, PreGameChrome.SceneParams, PreGameChrome.SceneSetup, PauseCameraScreens, AttemptRestart: по одной обязанности, двойных перечисление не показало.
- ChromeWiring.cs: сборка подвидов игрового экрана, одна обязанность, заголовок по правде.
- MediaFiles: один зовущий (MediaFeature), пути у CarrierFiles.
- Файлы волны T112s по существу находок: CarrierFiles.cs, DemoProfiles.cs, NextUpAdvisor.cs, ScreenTable.cs, GhostGeometry.cs, SceneSetupFeature.cs, HistoryFeature.cs, RecordCardLoader.cs.
- Дубли правил состояний между жестами и голосом: S-замеры сигнала не дали; предметная проверка остаётся за буквами O и L.

## Не подтвердил

- divergent change по git log --stat не проверял: бюджет ушёл на сверку восьми находок первого круга и детекторы.
- Построчного чтения GestureTracker.cs, PreGameChrome.cs, GameChrome.cs не делал: обязанность взята из карты эталона, детекторы нарушений не показали.
- Файлы SceneSetupPlaceStep.cs и SceneSetupRoundSteps.cs прочитаны до слияния T112s-b12-b; перепроверки после слияния нет: находка 4 первого круга снимает задача, не этот отчёт.
- Сборка, тесты и прогоны запрещены брифом (сбой среды); верификация только чтением, поиском и счётчиком строк.
