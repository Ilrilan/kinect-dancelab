# T109ze-a: второе окно вида из двух частей и вторая сцена с человеком

Статус: готово, ждёт влива

## Итог

### Сделано

1. Компоновка окна второго вида. tools/player/Startup/WindowViewParts.cs:39-50: secondViewHost стал Grid с двумя строками Auto, строка 0 media2, строка 1 secondGhost, обе части во всю ширину. tools/player/MainWindow.cs:114: secondGhost.UserAtReferenceRoot = true (как у игрового холста MainWindow.Duo.cs:125). Флаги ShowFloor, ShowLabels, ShowDirectionArrow прежние (MainWindow.cs:114). Комментарий переписан: MainWindow.cs:111-113, сцена с призраком эталона и человеком, без пола и подписей; сопутствующий комментарий про призраки S123 обновлён (MainWindow.cs:148-151).
2. Источник второго вида. tools/player/Features/SecondViewController.cs:189-252 ApplySecondViewSource больше не выбирает «файл или призрак»: при двух ракурсах secondGhost показан всегда (строка 203); файл второй камеры есть: media2 показан и открыт (строки 227-240); файла нет: media2 закрыт и свёрнут (строки 241-251). SetViewCount (строки 264-288) при возврате к одному ракурсу прячет панель и закрывает media2, как было.
3. Размер. tools/player/Features/SecondViewController.cs:84-163 UpdateSecondView: ширина 45 процентов ghostPanel.ActualWidth (строка 92); высота части 16:9; частей две, когда media2 показан, иначе одна (строка 93); окно не выше 90 процентов ghostPanel.ActualHeight, иначе ширина пропорционально уменьшается (строки 96-111); в парной игре не выше двух третей duoCenter.ActualHeight тем же способом (строки 97-105); высота частей и панели ставится на каждом тике (строки 116-120). Ведение media2 за media не тронуто.
4. Канал человека. tools/player/GameChrome.Attempt.cs:185-188 новый метод AttachSecondScene(GhostCanvas scene); SetGhostUser (строки 190-197) кормит attemptGhost и присоединённый второй холст одними аргументами, включая null (строка 196); не присоединён: поведение прежнее. SetGhostFrame не менялся, IAttemptView не менялся. Вызов добавлен в сборку игрового экрана: tools/player/MainWindow.Play.cs:79 (CreateAttemptFeature, сразу после UseAttemptElements).
5. Тесты tests/DanceLab.View.Tests. SecondViewControllerTests.cs:94 (файл второй камеры есть: media2 и secondGhost Visible), :132 (файла нет: secondGhost Visible, media2 Collapsed и закрыт), :149 (узкая панель сцены 400x100: ширина ужата 180 к 160, высота окна 90, то есть ровно 90 процентов). LoginLayoutTests.cs:195: secondGhost.UserAtReferenceRoot стало True. Новый GameChromeSecondSceneTests.cs: :18 (с присоединённым вторым холстом кормятся оба), :35 (без присоединённого только первый), :51 (null уходит в оба, проверка по UserBounds). Заглушки: ViewsPaneHost (AngleRingTests.cs:132-133) получил живые Media/Media2 с LoadedBehavior Manual, как media2 окна; StubAttemptView не тронут (IAttemptView не менялся).
6. Регрессии (код без прогона). tools/player/Regression/MediaRegression.cs:86-93: при двух ракурсах и записи с видео secondGhost и media2 видимы, высота окна не выше 90 процентов высоты ghostPanel. tools/player/Regression/UiStartGateRegression.cs:115-122: у записи без видео media2 свёрнут и высота окна не выше 90 процентов (secondGhost виден проверял прежний шаг). Прогоны с окном ведёт ведущий в основной папке.

### Неверно или неточно

- Бриф, пункт 5: «заглушка холста записывает вызовы». GhostCanvas запечатан (internal sealed, GhostCanvas.cs:24), записывающей заглушки быть не может; факты кормления проверены по наблюдаемому состоянию реальных холстов: UserAnchor (якорь, тот же экземпляр кадра) и UserBounds (габарит фигуры игрока), internal-поверхность с InternalsVisibleTo.
- Номера строк в брифе (WindowViewParts.cs 38-45, MainWindow.cs 105-121, GameChrome.Attempt.cs 174-186) слегка разошлись с фактическими; содержимое совпадает.

### Пропущено

- Парная игра: канал игроков и DuoLayoutView не тронуты (задача T109ze-b), кроме ограничения высоты в UpdateSecondView (пункт 3), как разрешено брифом.
- Спеки, прочие замечания разведки, git: не трогались; окно игры не запускалось, решение целиком не собиралось.

### Прогон

- bash /c/work/dancelab/.pm/copy_test.sh z109a z109a view Tests: сборка без ошибок (error 0, exit 0), тесты View: прошло 2525, отказов 0 (было 2519, новых фактов 6). Первый прогон до исправления заглушек: 2 отказа, оба в новых тестах, исправлено (см. ход работы).

### Строки кода изменённых файлов (счётчик .pm/locfile.cjs)

- tools/player/MainWindow.cs: 172
- tools/player/Startup/WindowViewParts.cs: 79
- tools/player/Features/SecondViewController.cs: 199
- tools/player/GameChrome.Attempt.cs: 151
- tools/player/MainWindow.Play.cs: 154
- tools/player/Regression/MediaRegression.cs: 159
- tools/player/Regression/UiStartGateRegression.cs: 133
- tests/DanceLab.View.Tests/AngleRingTests.cs: 130
- tests/DanceLab.View.Tests/SecondViewControllerTests.cs: 145
- tests/DanceLab.View.Tests/LoginLayoutTests.cs: 154
- tests/DanceLab.View.Tests/GameChromeSecondSceneTests.cs: 69

## Ход работы

- Прочитан бриф, спека, разведка.
- Прочитаны WindowViewParts.cs, MainWindow.cs, SecondViewController.cs, GameChrome.Attempt.cs, MainWindow.Duo.cs, MainWindow.Play.cs, MainWindow.Startup.cs, тесты (SecondViewControllerTests, LoginLayoutTests, StubAttemptView, ViewsFeatureTests.Helpers, ViewsPaneHost), регрессии MediaRegression, UiStartGateRegression.
- План: 1) MainWindow.cs поле secondGhost UserAtReferenceRoot=true и комментарии; 2) WindowViewParts две Auto-строки (media2 строка 0, secondGhost строка 1); 3) SecondViewController ApplySecondViewSource (призрак всегда, media2 сверху при файле) и UpdateSecondView (высота частей, лимит 90% и 2/3 duoCenter); 4) GameChrome.AttachSecondScene + кормление обоих в SetGhostUser, вызов в MainWindow.Play.CreateAttemptFeature; 5) тесты: 3 факта SecondViewControllerTests (ViewsPaneHost получает живые Media/Media2), LoginLayoutTests True, новый файл теста игрового экрана; 6) регрессии media и ui: проверки видимости и высоты.
- Замечание брифа: GhostCanvas sealed, заглушки холста быть не может; факт кормления проверяю через UserAnchor/UserBounds реальных холстов (internal, InternalsVisibleTo есть).
- Правки сделаны: MainWindow.cs (secondGhost UserAtReferenceRoot=true, комментарии), WindowViewParts.cs (две Auto-строки: media2 строка 0, secondGhost строка 1), SecondViewController.cs (ApplySecondViewSource: призрак всегда виден при двух ракурсах, media2 сверху при файле; UpdateSecondView: высота частей, лимит 90% ghostPanel и 2/3 duoCenter), GameChrome.Attempt.cs (AttachSecondScene, SetGhostUser кормит оба), MainWindow.Play.cs (вызов AttachSecondScene при сборке), тесты (SecondViewControllerTests +3 факта, LoginLayoutTests True, новый GameChromeSecondSceneTests 3 факта, ViewsPaneHost с живыми Media/Media2), регрессии MediaRegression и UiStartGateRegression (видимость и высота).
- Лимит 200 строк: все изменённые файлы проверены счётчиком, максимум SecondViewController.cs 199.
- Первый прогон: сборка без ошибок, тесты 2525 (2519 старых + 6 новых), 2 отказа, оба в новых фактах: (1) MediaElement заглушки без LoadedBehavior Manual бросает NotSupportedException на Pause/Stop, (2) во втором факте ApplySecondViewSource не было ViewCount = 2. Исправлено: ViewsPaneHost носители с Manual/Close (как media2 окна), добавлен ViewCount = 2.
- Перезапуск: bash /c/work/dancelab/.pm/copy_test.sh z109a z109a view Tests
