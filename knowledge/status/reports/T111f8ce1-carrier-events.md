# T111f8ce1: события носителей уезжают из конструктора окна (CarrierEvents)

Дата: 25.12.2026. Копия: C:/work/dancelab-wt/ce1-carrier-events (ветка ce1-carrier-events).

## Сделано

Сущность: CarrierEvents, обработчики событий носителей. Семь лямбд блока подписок MediaElement
в конструкторе MainWindow (строки 903-1076 до правки) перенесены слово в слово в методы
MediaOpened, MediaFailed, Media2Opened, Media2Failed, MediaEnded, SpeedMediaOpened,
SpeedMediaFailed; сообщение об ошибке (e.ErrorException.Message) приходит параметром в
MediaFailed, Media2Failed, SpeedMediaFailed. Обращения к окну через ICarrierEventsHost,
объявленный в том же файле; MainWindow реализует интерфейс явно (блок реализаций после
конструктора) и объявляет его в списке базовых типов. В окне остались семь однострочных
подписок, поле private readonly CarrierEvents carrierEvents = null! и создание объекта на месте
прежнего блока. Строки сборки панелей носителей (1078-1110) не тронуты.

| Сущность | Обязанность | Члены до правки (строки) | Путь и тип |
|---|---|---|---|
| CarrierEvents | открытие, отказ и конец media, media2, speedMedia | MediaOpened 903-984, MediaFailed 985-997, Media2Opened 998-1015, Media2Failed 1016-1023, MediaEnded 1024-1040, SpeedMediaOpened 1045-1065, SpeedMediaFailed 1066-1076 | tools/player_trial/Features/CarrierEvents.cs, internal sealed class CarrierEvents |
| остаётся в MainWindow.cs | состояние окна, сборка вида, подписки, явные реализации интерфейса | поля и переходники 44-752, конструктор, блок реализаций ICarrierEventsHost, хвостовые поля capture | tools/player_trial/MainWindow.cs |

| Файл | Строк кода до | Строк кода после |
|---|---|---|
| tools/player_trial/MainWindow.cs | 777 | 690 |
| tools/player_trial/Features/CarrierEvents.cs | новый | 199 |
| tests/DanceLab.View.Tests/CarrierEventsTests.cs | новый | 164 |

Остаток MainWindow.cs: поля состояния и переходники (уже делегируют подвидам и фичам:
DebugPanelView, SensorPanelView, FinalScreenView, DuoScreenView, HudShellView, CameraRingView,
ViewsFeature, AttemptFeature, CarrierState, RestartState), конструктор (журнал, настройка,
сборка вида, общий вход команд, подписки), явные реализации ICarrierEventsHost, хвостовые поля
capture. Ответ на вопрос «необходимо ли?» для остатка: блоки конструктора связаны общими
полями окна и порядком инициализации, изолированных сущностей с узкой поверхностью в нём
кроме носителей нет; дальнейшее дробление продолжается следующими шагами цепочки, в объём
этой задачи не входит.

Поверхность ICarrierEventsHost (член окна: читает или пишет телами обработчиков):
media, media2, speedMedia, secondGhost: читают; mediaOk: пишет; media2Ok: читает и пишет;
videoOk, speedFactor, uiMode, currentVideoFile, currentVideoFile2, stage, paused, viewCount,
journal, musicTailClock, speedSoundFile, speedSoundStep: читают; pendingRestore, pendingResume,
mediaEndedCount, speedMediaOpenedCount, speedMediaFailedCount, speedSoundFailedFile: читают
и пишут; switchingCamera, musicEndSeconds, musicEnded, speedSoundOpened, speedSoundRetries,
speedSoundFailMessage, speedSoundFailedStep: пишут; методы SetStatus, RestartDiag,
UpdatePlayButton, ClockSeconds, ClosePauseCameraScreens, PauseScreensClosedByWindow,
FinishPlayback, ApplySpeedSound, ApplyStepToCarrier, ResumeOrHold, HoldAtZero; текущий экран
до игры вынесен как CurrentScreen (окно отдаёт preGame.CurrentScreen). Дополнение к списку
брифа: speedMediaFailedCount, его инкрементирует тело SpeedMediaFailed.

Тесты: tests/DanceLab.View.Tests/CarrierEventsTests.cs, 5 фактов на заглушке
StubCarrierEventsHost (в том же файле, по образцу StubAttemptHost и StubMediaHost):
открытие носителя ставит флаг открытия и скорость; отказ носителя пишет статус с сообщением
и закрывает экраны ракурсов; конец музыки при выключенном видео ставит признак конца музыки
и не зовёт конец носителя; конец видео зовёт FinishPlayback; отказ файла вариантов помечает
цель, пишет статус и зовёт ApplySpeedSound.

Число тестов до и после: Voice 22 (1 пропуск) без изменений; Core 1087 (2 пропуска) без
изменений; Capture 93 без изменений; View 2199 до, 2204 после (ровно плюс 5 новых фактов).

Строки проверки copy_check: build exit 0, ошибок 0; test exit 0; четыре строки Passed!
(Voice 22, Core 1087, Capture 93, View 2204), отказов 0.

Механические проверки: moved_check missing 27, все объяснены: семь шапок лямбд и их
закрывающие строки, параметр message вместо e.ErrorException.Message в пяти строках,
attempt.ApplyStepToCarrier/ResumeOrHold/HoldAtZero, preGame.CurrentScreen и
game.PauseCameraOpen/PauseViewsOpen заменены на методы и свойства хоста, объявление класса
с интерфейсом. dead_fwd2: в моих файлах пометок unused нет; единственная строка
Features/LoginFeature.cs:122 чужая, не тронута. Имена CarrierEvents, ICarrierEventsHost,
CarrierEventsTests проверены поиском до создания: в проекте не встречались.

## Неверно или неточно

- Полный прогон выполнялся трижды, а не один: первые два упали на моих ошибках в новом
  тестовом файле (не хватило using System.Windows.Controls для MediaElement; CS0649 на четыре
  поля заглушки, которые только читаются: добавлены инициализаторы). После правок третий
  прогон зелёный, цифры выше из него.
- CarrierEvents.cs уложен в лимит 200 строк кода (199) форматированием нового кода:
  конструктор на одной строке и четыре пары родственных членов интерфейса на общих строках
  (media/media2, currentVideoFile/currentVideoFile2, PauseCameraOpen/PauseViewsOpen,
  musicEndSeconds/musicEnded). Тела обработчиков и состав поверхности не менялись.

## Пропущено

- Нет.

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка ce1): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2204 (2199 и 5 новых фактов), отказов 0.
- Дифф окна прочитан целиком, новый тип и тесты прочитаны: семь тел перенесены слово в слово, обращения к окну идут через `ICarrierEventsHost` (явная реализация окна после конструктора, по одной строке на член); в окне остались семь однострочных подписок, поле и создание на месте первой подписки; сообщение об ошибке открытия приходит параметром.
- Замечания к стилю (принято, без переделки): интерфейс свёрстан плотно (по два члена в строке), чтобы файл уложился в 200 строк (199); поверхность широка (45 членов), потому что обработчики читают и пишут почти всё состояние носителей окна. Кандидат на следующий вынос: состояние носителей уже держит `CarrierState`, часть членов поверхности дублирует его свойства.
- Размеры: `MainWindow.cs` 777 → 690 (минус 87), `CarrierEvents.cs` 199, тесты 164.
- Полный прогон делался трижды: два первых упали на ошибках в новом тестовом файле (не хватало директивы using, четыре неприсвоенных поля заглушки), исправлены, третий зелёный.
