# T59b: игровое оформление в окне, часть 2 (S53-S55, S57)

Статус: в работе

План:
- [x] A. Снять маску скругления (MainWindow.cs SetUiMode, GameChrome.cs класс GameClip)
- [x] B. Зеркалирование в игровой слой (MainWindow.cs: UpdatePlayButton, StartAttempt, CountdownTick, ShowFinalOverlay, HideFinalOverlay, OnSpeedChanged, OnZoomChanged, PopulateAngles/SwitchAngle)
- [x] C. Обновление на тике (OnTick -> UpdateGameChrome, метод после UpdateHud)
- [x] D. Состояния для снимков (ShotIfRequested -> ApplyGameStateForShot; Program.cs --game-state camera)
- [x] Проверка 1: dotnet build DanceLab.sln (0 ошибок, 0 предупреждений) + dotnet test tests/DanceLab.View.Tests (54)
  - dotnet build DanceLab.sln: 0 ошибок, 0 предупреждений
  - dotnet test tests/DanceLab.View.Tests: не пройдено 0, пройдено 54, пропущено 0, всего 54
- [x] Проверка 2: пять снимков --shot в data/preview/game-ui/ (коды возврата, размеры PNG)

Итог: задача выполнена, все проверки зелёные.

Лог:
- создан файл статуса
- блок A: SetUiMode — удалены два вызова GameClip.ApplyRounded, XML-комментарий обновлён; GameChrome.cs — класс GameClip удалён целиком с комментарием
- блок B: UpdatePlayButton, StartAttempt, CountdownTick, ShowFinalOverlay, HideFinalOverlay, OnSpeedChanged, OnZoomChanged, PopulateAngles и SwitchAngle зеркалируют состояние в game; в RunTourAsync currentCamera не тронуто
- блок C: OnTick вызывает UpdateGameChrome(t) в ветке tick % 6 == 0; метод добавлен после UpdateHud; TrialScore.Errors — int, вставка без приведения
- блок D: ShotIfRequested вызывает ApplyGameStateForShot перед SavePng; метод добавлен; Program.cs — --game-state принимает camera, комментарий свойства дополнен «или camera» (попутно синхронизирован комментарий разбора)
- проверка 1: dotnet build DanceLab.sln — Предупреждений: 0, Ошибок: 0; dotnet test tests/DanceLab.View.Tests — пройдено 54 / всего 54
- проверка 2 (каталог bin/x64/Debug/net48, все коды возврата 0):
  - game.png — 298 653 байта
  - pause.png — 300 466 байта
  - countdown.png — 295 939 байта
  - final.png — 296 238 байта
  - camera.png — 301 135 байта
