# T54b-3: правка двух тестов кадра по плану

Файл: tests/DanceLab.View.Tests/FrameFollowerTests.cs (код src/DanceLab.View не трогать).

## План

1. [ ] Тест RootCentred_FeetOnBottomEdge: заменить строку трека на `Cam(new[] { 1.0, 900, 700, 800, 350, 1120, 950 })`, переписать комментарий под новые данные (ожидания 309/549/309 не меняются).
2. [ ] Тест ScreenBox_UnionAndCurrentBySameMapping: тик Update на t = 0.9 вместо 1.0, комментарий дополнить «t = 0.9: ближайший кадр 0.6» (ожидания не меняются).
3. [ ] Прогон `dotnet test tests/DanceLab.View.Tests` (без --no-build), дословный вывод в этот файл, ожидается 54 зелёных.

## Ход работы

- [x] Шаг 1: RootCentred_FeetOnBottomEdge — трек заменён на `Cam(new[] { new[] { 1.0, 900.0, 700.0, 800.0, 350.0, 1120.0, 950.0 } })`, комментарий переписан («танцор bbox 800..1120 x 350..950, корень u = 900: ...»), в формуле rootScreen 300.0 → 900.0; ожидания 309/549/RootX 309 не менялись.
- [x] Шаг 2: ScreenBox_UnionAndCurrentBySameMapping — тик `f.Update(0.9, ...)`, комментарий дополнен «тик на t = 0.9: ближайший кадр 0.6»; ожидания не менялись.
- [x] Шаг 3: прогон `dotnet test tests/DanceLab.View.Tests` (без --no-build) — все зелёные: не пройдено 0, пройдено 54, пропущено 0, всего 54.

## Вывод тестов (дословно, хвост)

```
  DanceLab.View -> C:\work\dancelab\src\DanceLab.View\bin\Debug\net48\DanceLab.View.dll
  PlayerTrial -> C:\work\dancelab\tools\player_trial\bin\Debug\net48\player_trial.exe
  DanceLab.View.Tests -> C:\work\dancelab\tests\DanceLab.View.Tests\bin\Debug\net48\DanceLab.View.Tests.dll
Тестовый запуск для C:\work\dancelab\tests\DanceLab.View.Tests\bin\Debug\net48\DanceLab.View.Tests.dll (.NETFramework,Version=v4.8)
Программа Microsoft (R) Test Execution Command Line Tool версии 17.3.3 (x64)
(с) Корпорация Майкрософт (Microsoft Corporation). Все права защищены.

Запуск выполнения тестов; подождите...
Общее количество тестовых файлов (1), соответствующих указанному шаблону.

Пройден!   : не пройдено     0, пройдено    54, пропущено     0, всего    54, длительность 86 ms. - DanceLab.View.Tests.dll (net48)
```

## Итог

Оба теста исправлены по плану, код src/DanceLab.View не тронут, 54/54 зелёные.


