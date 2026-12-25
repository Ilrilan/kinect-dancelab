# T111f8sl35b: снимки состояний, исправление разборки (без файлов-частиц)

НЕ ПОДТВЕРДИЛ: сборка копии сломана ошибками в файле вне брифа (4 строки CS0117 в
tests/DanceLab.View.Tests/TourStepsTests.cs; правка не авторизована, детали ниже).

Дата: 25.12.2026. Копия: C:/work/dancelab-wt/sl35b-shots (ветка sl35b-shots).

## Ход работы

## Сущности (шаг 2 общего брифа)

| Тип (файл) | Обязанность | Члены и диапазоны строк файла | LOC | Зависимости |
|---|---|---|---|---|
| GameScreenShots (Shots/GameScreenShots.cs, становится верхнеуровневым) | прогон --shot и состояний --game-state | конструктор (24-27), ShotIfRequested (31-46), ApplyGameStateForShot (50-90), 9 методов-случаев (95-232) | 163 | window, IGameChecks, MainWindow.FindButtonByText, RepoRoot, SavePng, ClockSeconds, UpdateGameChrome |
| PreGameShots (Shots/PreGameShots.cs, становится верхнеуровневым) | снимок жеста и шага обучения | конструктор (20-23), ApplyGestureShot (31-45), ApplyTutorialShot (54-71) | 49 | window.preGame, window.tutorial, IGameChecks, GestureLeader, StopPoseDemo |
| TourRunner (Shots/TourRunner.cs, становится верхнеуровневым) | тур ракурсов: подготовка, обход камер, вердикт | конструктор (38-42), RunTourAsync (48-129), RefMissing (134-141), PauseForTour (146-157), RunCamerasAsync (163-207), RunNoVideoAsync (212-228), FlushLog (231-238), Say (240-247) | 184 | window, TourSteps, CanonicalSourceReader, MainWindow statics (RepoPath, RepoRoot, YawRad, WaitFor, TourTsvColumns, TourExitCode) |
| TourSteps (Shots/TourSteps.cs, становится верхнеуровневым) | шаги тура: камеры, перемотка, шаг зума, листы | конструктор (27-30), BuildCameraFiles (35-64), BuildCameraVideoName (70-74), SeekTourMomentAsync (83-106), TourZoomStepAsync (112-163), SaveSheets (168-180) | 126 | window, TourBitmapChecks, TourTsvRow, TourSheetWriter |
| ShotDrivers (Shots/ShotDrivers.cs, новый) | ленивый состав водителей снимков | PreGame, Screen, Tour (get-only, ??=) | ~15 | три водителя, MainWindow |

Отдельной строкой: в исходном файле Shots/GameShots.cs (57 строк файла) не остаётся ничего, файл удаляется; ленивые поля и пять переходников заменяются членом `shotDrivers` в MainWindow.Startup.cs (пять точек вызова, строки 577, 654, 697, 742, 751).

Члены окна с private, требуемые водителям через `window.` (план: private → internal): FindVideo (MainWindow.Media.cs:38), SetPauseMenu (MainWindow.Play.cs:185), SetStatus (MainWindow.Card.cs:32), SetViewCount (MainWindow.Views.cs:49), ShowFinalOverlay (MainWindow.Play.cs:208), UpdateStartGateTick (MainWindow.PlayGate.cs:59), UpdateGameChrome (MainWindow.Play.cs:177), UpdateHud (MainWindow.Play.cs:175), camTracks (MainWindow.Card.cs:158), countdownText (MainWindow.cs:135), follower (MainWindow.cs:656), timer (MainWindow.cs:626), tutorialFrozen (MainWindow.cs:557), tutorial (MainWindow.Tutorial.cs:22), StepVideoFrame (MainWindow.Play.cs:161), TourTsvColumns (MainWindow.cs:49, static). Остальные использованные члены уже internal или публичные.

## Прогресс

- Обёртка `internal sealed partial class MainWindow` снята в четырёх файлах Shots/ вместе с
  открывающей и закрывающей скобками; висячих комментариев-документации прежних методов окна в
  них не было (первый doc-комментарий в каждом файле описывает сам класс, оставлен). Классы
  стали верхнеуровневыми `internal sealed class` в пространстве PlayerTrial, тела перенесены
  с уменьшением отступа на один уровень, тела методов не менялись. Шапки поправлены: тип
  верхнего уровня, не вложенный в окно.
- GameShots.cs удалён (rm). Создан Shots/ShotDrivers.cs: `internal sealed class ShotDrivers`,
  конструктор запоминает окно, свойства только с get PreGame / Screen / Tour, приём `??=`;
  документирующие комментарии переходников из GameShots.cs перенесены на свойства слово в слово.
- MainWindow.Startup.cs: добавлены `private ShotDrivers? _shotDrivers;` и
  `private ShotDrivers shotDrivers => _shotDrivers ??= new ShotDrivers(this);` с заданным
  комментарием (в конце класса, рядом с закрытыми полями части); заменены пять точек вызова:
  строки 577 (ApplyGestureShot), 654 (ApplyTutorialShot), 697 и 751 (ShotIfRequested),
  742 (RunTourAsync).
- 16 членов окна открыты private -> internal (список в разделе «Сущности» выше; проверено
  grep-ом по строкам после правки).
- dead_fwd2.cjs по всем файлам tools/player_trial: в моих файлах строк с пометкой unused нет;
  единственная unused в проекте: Features/LoginFeature.cs:122 (чужой файл, не трогал).

## Размеры (счётчик locfile.cjs, до -> после, LOC без комментариев и пустых строк)

| Файл | До | После |
|---|---|---|
| Shots/GameScreenShots.cs | 163 | 160 |
| Shots/PreGameShots.cs | 49 | 46 |
| Shots/TourRunner.cs | 184 | 181 |
| Shots/TourSteps.cs | 126 | 123 |
| Shots/ShotDrivers.cs | нет | 17 |
| MainWindow.Startup.cs | 754 | 756 |
| Shots/GameShots.cs | 12 | снят |

«До» взято из ожидаемых размеров брифа; разница «после» против ожидания брифа = минус 3 LOC на
файл: снята обёртка (её объявление и скобки считались LOC). Имена типов проверены поиском до
создания: `class ShotDrivers` в проекте не было (grep вернул пусто).

## Проверка (copy_check.sh sl35b-shots sl35b, два прогона: первый упал, исправлено, второй финальный)

- Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23 - DanceLab.Voice.Tests.dll (net48)
- Passed!  - Failed:     0, Passed:  1087, Skipped:     2, Total:  1089 - DanceLab.Core.Tests.dll (net48)
- Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93 - DanceLab.Capture.Tests.dll (net48)
- DanceLab.View.Tests: не собирается, сборка решения без него проходит. Все ошибки (8 вхождений,
  4 уникальные строки, компиляция дважды в журнале):
  - tests/DanceLab.View.Tests/TourStepsTests.cs(18,28): error CS0117: 'MainWindow' does not contain a definition for 'TourSteps'
  - tests/DanceLab.View.Tests/TourStepsTests.cs(26,28): error CS0117: та же
  - tests/DanceLab.View.Tests/TourStepsTests.cs(34,28): error CS0117: та же
  - tests/DanceLab.View.Tests/TourStepsTests.cs(42,28): error CS0117: та же
- Причина: тест зовёт `MainWindow.TourSteps.BuildCameraVideoName` по прежнему вложенному имени;
  тип стал верхнеуровневым. Нужная правка (файл вне брифа, не сделана): в TourStepsTests.cs
  строки 18, 26, 34, 42 заменить `MainWindow.TourSteps` на `TourSteps` и поправить упоминание
  в комментарии строки 3. Новых фактов тест не получает, число тестов вида не меняется,
  после правки должен пройти как View 2225.
- Первый прогон проверки упал на `MainWindow.TourExitCode` (CS0272, private set у static
  свойства, MainWindow.cs:46): вложенный класс мог писать, верхнеуровневый нет. Сеттер открыт
  private -> internal (то же разрешение брифа), вторым прогоном подтверждено: ошибок в коде
  задачи не осталось.
- Итоговый список открытых членов окна (private -> internal, 17): FindVideo (MainWindow.Media.cs:38),
  SetPauseMenu (MainWindow.Play.cs:185), SetStatus (MainWindow.Card.cs:32), SetViewCount
  (MainWindow.Views.cs:49), ShowFinalOverlay (MainWindow.Play.cs:208), UpdateStartGateTick
  (MainWindow.PlayGate.cs:59), UpdateGameChrome (MainWindow.Play.cs:177), UpdateHud
  (MainWindow.Play.cs:175), camTracks (MainWindow.Card.cs:158), countdownText (MainWindow.cs:135),
  follower (MainWindow.cs:656), timer (MainWindow.cs:626), tutorialFrozen (MainWindow.cs:557),
  tutorial (MainWindow.Tutorial.cs:22), StepVideoFrame (MainWindow.Play.cs:161), TourTsvColumns
  (MainWindow.cs:49, static), set-аксесс TourExitCode (MainWindow.cs:46, static).
- dead_fwd2.cjs по всем файлам tools/player_trial: в файлах задачи строк с пометкой unused нет;
  единственная unused в проекте чужая (Features/LoginFeature.cs:122), не тронута.

## Доводка T111f8sl35b2 (25.12.2026)

Задача: тесты зовут бывшие вложенные классы снимков по имени с префиксом MainWindow, типы теперь верхнего уровня.

- Правка 1: tests/DanceLab.View.Tests/TourStepsTests.cs, MainWindow.TourSteps заменено на TourSteps в 5 местах: комментарий строки 3 и вызовы в строках 18, 26, 34, 42. Логика фактов не менялась. using PlayerTrial; уже была (строка 4).
- Поиск grep -rn "MainWindow.(GameScreenShots|PreGameShots|TourRunner|TourSteps)" tests tools --include=*.cs: других обращений нет, правок больше не требуется.
- Проверка: запущена copy_check.sh sl35b-shots sl35b2.
- Результат проверки copy_check.sh sl35b-shots sl35b2: build exit 0, test exit 0. Passed! Core 1087 (2 пропуска), Capture 93, Voice 22 (1 пропуск), View 2225. Отказов 0.
- Число тестов View в брифе ожидалось «число вида 2230», фактически 2225; новых фактов задача не добавляет, счётчик прежний.
- Итог: готово, всё подтверждено.

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка sl35b2, после доводки): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2225 без изменений, отказов 0.
- `ShotDrivers.cs` прочитан целиком; механическое сравнение строк четырёх файлов водителей (без учёта отступа): не найдены только три строки обёртки в каждом файле (объявление частицы окна и две скобки), тела совпали слово в слово.
- Дифф оконных файлов прочитан: помимо пяти переписанных вызовов в нём только открытие доступности (private → internal) для членов, которых читают водители, и два новых члена в `MainWindow.Startup.cs`.
- Первый полный прогон остановился на тесте `TourStepsTests`, который звал класс по прежнему вложенному имени (файл вне брифа); исполнитель правильно остановился. Доводка отдельным исполнителем: пять замен имени. Других обращений к четырём бывшим вложенным классам нет.
- Неточность брифа ведущего: в брифе было число вида 2230, в копии 2225 (копия создана до слияния задачи ChromeWiring).
- Размеры: `GameScreenShots.cs` 160, `TourRunner.cs` 181, `TourSteps.cs` 123, `PreGameShots.cs` 46, `ShotDrivers.cs` 17, `MainWindow.Startup.cs` 754 → 756, `GameShots.cs` снят.
- Снимки и тур гоняются только с окном: ведущий проверяет их прогоном снимков после слияния волны.
