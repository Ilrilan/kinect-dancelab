# T59a: переключатель Отладка/Игра, часть 1 (S50-S52)

## План
- [x] Блок A: GhostCanvas.cs — свойство ShowLabels, выход в DrawLabels
- [x] Блок B: Program.cs — Options.Ui и Options.GameState, разбор --ui и --game-state, WithSeq
- [x] Блок C: GameChrome.cs — класс GameClip в конец
- [x] Блок D: MainWindow.cs — поля, конструктор, ветка F4, ApplyStartup, методы, RunTourAsync
- [x] Проверка: dotnet build DanceLab.sln — 0 ошибок, 0 предупреждений
- [x] Проверка: dotnet test tests/DanceLab.View.Tests — 54 из 54, пропущено 0
- [x] Проверка: снимки debug.png и game.png (размеры, коды возврата)

## Ход работы
- Статус-файл создан, GhostCanvas.cs, GameChrome.cs (GameClip), GameChrome.cs (Ui/GameState) прочитаны.
- Блоки A, B, C применены точно по брифу. MainWindow.cs прочитан (2851 строк), правки блока D начаты.
- Блок D применён: поля game/uiMode/cameraMenuOpen/uiButton/controls/bars, кнопка uiButton в bar,
  Overlay в main, полосы HUD в root, 9 подписок game.*, ветка F4, ApplyStartup (--ui game),
  GameTrackTitle/SetCameraMenu/SetUiMode после OnModeChanged, выход в отладку в RunTourAsync.
- Запущена сборка dotnet build DanceLab.sln.

## Результаты проверок (дословно)

1. dotnet build DanceLab.sln:
   Сборка успешно завершена.
       Предупреждений: 0
       Ошибок: 0
   Прошло времени 00:00:02.46

2. dotnet test tests/DanceLab.View.Tests (без --no-build):
   Пройден! : не пройдено 0, пройдено 54, пропущено 0, всего 54, длительность 320 ms. - DanceLab.View.Tests.dll (net48)

3. Снимки (из tools/player_trial/bin/x64/Debug/net48; относительный --shot резолвится
   от корня репозитория, файлы в C:\work\dancelab\data\preview\game-ui\):
   - ./player_trial.exe --no-sensor --shot data/preview/game-ui/debug.png --shot-after 6
     код возврата 0; debug.png создан, 325413 байт
   - ./player_trial.exe --no-sensor --ui game --shot data/preview/game-ui/game.png --shot-after 6
     код возврата 0; game.png создан, 67841 байт
   Оба окна отработали до конца, без падений. Картинки не открывались (по правилам брифа).

## Итог
Все четыре файла изменены строго по брифу; сборка, 54 теста и оба снимка — без ошибок.
