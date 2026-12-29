# Ревью первого контура T109ze-a4 и T109ze-b2 (коммиты 06d1956c и b124f3f2)

29.12.2026. Только чтение: сборку, тесты, регрессии и окно не запускал. Пути от корня C:/work/dancelab. Обе задачи уже в дереве HEAD, после них изменённых файлов в tools/player и tests нет (git diff --stat b124f3f2 HEAD даёт ровно 7 файлов кода задачи a4, git status по этим папкам пуст), поэтому счётчики строк сняты с рабочей папки. Номера строк новых фактов посчитаны по диффу.

Блокирует

1. Задача a4: подтверждённых блокирующих замечаний нет. Формулы сходятся арифметически с числами тестов: tools/player/Features/SecondViewLayout.cs:54 `var part = (width - FrameBorderPx) * 9.0 / 16.0;`, :60 `width = (heightLimit - FrameBorderPx) * 16.0 / 9.0 / parts + FrameBorderPx;`, нули при пределе до 4 пикселей даёт :64 `if (!Positive(width) || !Positive(part))` (предел 2 даёт часть минус 1). Все 8 файлов внутри брифа.
2. Задача b2: подтверждённых блокирующих замечаний нет. Слои показываются вместе с призраком (tools/player/Features/CarrierEvents.cs:208), помощник ShowSecondScene повторяет прежние шесть строк, массив стал полем. Все 8 файлов внутри брифа.

Стоит поправить

1. a4, пункт 1: ветка «предел ниже рамки» осталась без факта. Поведение новое (SecondViewLayout.cs:60-64, цитаты выше), а в диффе tests/DanceLab.View.Tests/SecondViewLayoutTests.cs только заменены числа трёх фактов (:13-39); факта с пределом меньше 4 пикселей в диффе нет. Часть файла после :41 не смотрел: если такой факт уже есть, пункт снимается.
2. a4, пункты 2-5: tools/... новый тест ждёт задачу без границы по времени. tests/DanceLab.View.Tests/SensorSessionControllerTests.cs:92 `while (!task.IsCompleted)` с :94-95 `Dispatcher.CurrentDispatcher.Invoke(...)` и `Thread.Sleep(1);`. Если StopAsync перестанет завершаться без окна, набор тестов зависнет вместо отказа. Лечение: предел итераций с падением факта.
3. b2, пункт 4: факт потери игрока не может упасть на левых холстах. tests/DanceLab.View.Tests/SecondSceneDuoTests.cs:117 `h.RightPlayer.LastFrame = Frame(1.0); // слева кадра нет: игрок пропал, справа на месте`: левый игрок в факте кадра не получает вовсе, поэтому :121 `Assert.Null(h.ZoneGhostLeft.UserBounds());` и :122 `Assert.Null(h.SecondUserLeft.UserBounds());` верны и без строк очистки (левые холсты пусты с начала). Факт доказывает «не кормятся», а не «очищены»; содержательны только :123-124 для правого игрока. Лечение: сначала Update с двумя кадрами, затем убрать кадр слева и Update снова.

Заметки

Задача a4

1. Сверх буквы брифа, но необходимо и раскрыто в отчёте исполнителя: формула факта одной части tests/DanceLab.View.Tests/SecondViewControllerTests.cs:182 `(host.SecondGhost.ActualWidth - SecondViewLayout.FrameBorderPx) * 9.0 / 16.0` и сходимость в регрессии tools/player/Regression/DuoPlayStartRegression.cs:179-181. Без них факт падал бы на 2,25 пикселя.
2. Числа согласованы: 256, 141,75, 287,5 (SecondViewLayoutTests.cs:17-19), одна часть 145,75 (:27-29), ужатие 80,444, часть 43, окно 90 (SecondViewControllerTests.cs:221-223), одна часть 69,75 и окно 73,75 (:177-184). 120,444 стоит только в комментарии SecondViewLayoutTests.cs:38, сам факт проверяет неравенства (:38-39). Числа 178,222 в тестах диффа нет, оно только в отчёте исполнителя.
3. Журнал заглушки: tests/DanceLab.View.Tests/RecordCardLoaderTests.Fakes.cs:55 пишет `SetGhostUser кадр пуст, отклонения пусты` (или «кадр есть», «есть»), tests/DanceLab.View.Tests/RecordCardLoaderTests.cs:152 `Assert.Contains("SetGhostUser кадр пуст, отклонения пусты", gameLog);` сверяет точный элемент. Вызов подтверждён: tools/player/Features/RecordCardLoader.cs:75 `game.SetGhostUser(null, null);`. using DanceLab.Core.Canonical на Fakes.cs:9, короткое имя на :55.
4. Факт сенсора: SensorSessionControllerTests.cs:104, вызов подтверждён tools/player/Features/SensorSessionController.cs:233 `host.SetGhostUser(null, null);`, контроллер создан без окна и сенсора (:89 `new SensorSessionController()`). Покрыт только путь без сессии (заголовок файла :6-7 говорит это прямо), остановка работающего сенсора без устройства не проверяется.
5. Регрессия: DuoPlayStartRegression.cs:164 `var sceneHeight`, сообщение зависит от него (:168-170), в диагностике :174 «панель сцены=». Прогон с окном ведёт ведущий.
6. Отчёт исполнителя (knowledge/status/reports/T109ze-a4.md) говорит, что строки задачи в спеке нет; в основной папке она есть: specs/player/second-scene-change.md:77 (b2 на :76), S7 на :28. Утверждение отчёта устарело.
7. Строки кода (node .pm/locfile.cjs), все не длиннее 200: SecondViewLayout.cs 45, SecondViewLayoutTests.cs 50, SecondViewControllerTests.cs 199, RecordCardLoaderTests.cs 135, RecordCardLoaderTests.Fakes.cs 45, DuoPlayStartRegression.cs 177, SensorSessionControllerTests.cs 89.

Задача b2

1. Пункт 1 сделан: CarrierEvents.cs:207-208 показывают три холста, члены интерфейса на :21, реализация tools/player/CarrierWindowHost.cs:30-31, факт tests/DanceLab.View.Tests/CarrierEventsTests.cs:206 проверяет видимость настоящих GhostCanvas заглушки. Члены нужны: CarrierEvents видит окно только через ICarrierEventsHost (он упомянут в четырёх файлах: CarrierWindowHost.cs, MainWindow.cs, Features/CarrierEvents.cs, CarrierEventsTests.cs), мост RecordCardHostBridge недоступен, у загрузчика свой список tools/player/Features/RecordCardLoader.cs:128. Более короткий путь без роста интерфейса один: не показывать сцену в Media2Failed вообще (при двух ракурсах контроллер уже показал все три), но это меняет S133 и вне брифа.
2. Других мест показа в tools/player (*.cs) нет: записи secondGhost вне контроллера остались только в тике (tools/player/MainWindow.Startup.cs:110 условие, :144 цикл по полю) и в CarrierEvents.cs:207; высоту ставит только tools/player/Features/SecondViewController.cs:102; SetLengths и SetGroundShift для трёх холстов идут только через RecordCardLoader.cs:92-104. Остальное чтение в регрессиях (MediaRegression.cs:86, UiStartGateRegression.cs:101-114, DuoPlayStartRegression.cs:189-198, DuoNoVideoRegression.cs:81-102). XAML и папку tests не искал.
3. Помощник ShowSecondScene (SecondViewController.cs:167) повторяет прежние шесть строк, порядок и видимость не изменились; в ветке сворачивания :171 `canvas.CameraYawRad = yawRad ?? canvas.CameraYawRad;` записывает тот же угол обратно, безвредно.
4. Массив полем: tools/player/MainWindow.cs:122 объявление, :270 присваивание в конструкторе, тик использует поле (MainWindow.Startup.cs:144). Число конструкторов MainWindow не проверял.
5. Факты на настоящих холстах: порядок наложения SecondSceneDuoTests.cs:38-41 (IndexOf по дочерней коллекции Grid), выключение парного вида на настоящем окне (:155-174, window.OnTick); duoScreen присваивается в конструкторе (MainWindow.cs:308), до OnTick пустых ссылок нет.
6. Факт одиночной игры: SecondSceneDuoTests.cs:137 `_ = window.attemptFeature;`: tools/player/MainWindow.Play.cs:53 `internal AttemptFeature attemptFeature => _attemptFeature ??= CreateAttemptFeature();`, :79 `game.AttachSecondScene(secondGhost);`. Неинициализированной сцены нет, но факт держится на побочном эффекте ленивого свойства.

7. Список трёх холстов определён в трёх местах: MainWindow.cs:270, SecondViewController.cs:168, RecordCardLoader.cs:128. Пропуск в одном месте пройдёт незаметно.
8. В факте DuoLayoutOff предусловие проверено у одного холста из четырёх (SecondSceneDuoTests.cs:165).
9. В основной папке коммит задачи b2 имеет другой хеш (fa905b74 по git log -6), смотрел дифф b124f3f2; тождество деревьев не проверял.
10. Не подтвердил: сборку и тесты (2538 и 2540 по отчётам исполнителей), регрессии с окном; текст S5 и раздел Contract спеки (вывод обрезан); тело SetGhostUser окна (MainWindow.Capture.cs:283, поиск по сигнатуре дал 0 строк, видимо явная реализация интерфейса) и GameChrome.Attempt.cs:195-196; где TickCore зовёт UpdateDuoLayout (видел только MainWindow.Startup.cs:44-66); XAML и тесты на записи secondGhost; другие факты с точной строкой журнала «SetGhostUser» заглушки.

Просмотрено: git show 06d1956c и b124f3f2 (по 8 файлов), .pm/briefs/audit/T109ze-a4.md, .pm/briefs/audit/T109ze-b2.md, knowledge/status/reports/review-z109a3.md, knowledge/status/reports/review-z109b.md, отчёты исполнителей внутри диффов, specs/player/second-scene-change.md (заголовки, строки 24-28, 76-77), поиск secondGhost, SetLengths, SetGroundShift, ICarrierEventsHost по tools/player, счётчики строк 14 файлов, вызовов инструментов 10.
