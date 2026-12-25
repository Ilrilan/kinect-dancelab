# T111f8fx2: using-alias DuoDemoMatchKind

## Сделано

- `C:/work/dancelab-wt/fx1-duo-enum/tools/player_trial/Regression/DuoLoginHeadAnswersRegression.cs`: добавлена строка 22 `using DuoDemoMatchKind = PlayerTrial.MainWindow.DuoDemoMatchKind;` (после `using DanceLab.Voice;` на строке 21, до `namespace PlayerTrial`). Строки с использованием имени не менялись.
- `C:/work/dancelab-wt/fx1-duo-enum/tools/player_trial/Regression/DuoLoginProfilesRegression.cs`: добавлена строка 17 с той же строкой псевдонима (после `using System.Windows.Controls;` на строке 16, до `namespace PlayerTrial`).
- Другие файлы не менялись, в том числе `tools/player_trial/MainWindow.cs` с чужой правкой T111f8fx1.
- Исходные ошибки CS0246 `DuoDemoMatchKind` из брифа (14 мест) после правки в логе сборки не встречаются, то есть основной дефект задачи устранён.

## Неверно или неточно

- Ожидание брифа «сборка без ошибок» не выполнилось: `copy_check.sh` дал `build exit 1` и `test exit 1`. В логе сборки `/c/work/dancelab/.pm/out/fx2_build.out` осталось 40 уникальных ошибок (каждая продублирована в логе дважды, всего 80 строк), все в проекте `tools/player_trial/PlayerTrial.csproj`, вне зон правки этой задачи. По правилу брифа остановился и выписываю их целиком, ничего не правя.

Ошибки в файлах `tools/player_trial/Regression/Duo*Regression.cs` (дословно, из `fx2_build.out`, путь к csproj у всех один: `C:\work\dancelab-wt\fx1-duo-enum\tools\player_trial\PlayerTrial.csproj`):

```
Regression\DuoLoginEntranceRegression.cs(109,101): error CS0103: The name 'PreGameScreen' does not exist in the current context
Regression\DuoLoginEntranceRegression.cs(110,40): error CS0103: The name 'Stage' does not exist in the current context
Regression\DuoLoginConfirmRegression.cs(162,50): error CS0246: The type or namespace name 'Visual3D' could not be found (are you missing a using directive or an assembly reference?)
Regression\DuoLoginProfilesRegression.cs(77,102): error CS0103: The name 'PreGameScreen' does not exist in the current context
Regression\DuoLoginProfilesRegression.cs(134,59): error CS0103: The name 'PreGameScreen' does not exist in the current context
Regression\DuoLoginProfilesRegression.cs(141,59): error CS0103: The name 'PreGameScreen' does not exist in the current context
Regression\DuoLoginProfilesRegression.cs(148,59): error CS0103: The name 'PreGameScreen' does not exist in the current context
Regression\DuoLoginProfilesRegression.cs(160,59): error CS0103: The name 'PreGameScreen' does not exist in the current context
Regression\DuoLoginProfilesRegression.cs(210,59): error CS0103: The name 'PreGameScreen' does not exist in the current context
Regression\DuoLoginProfilesRegression.cs(218,59): error CS0103: The name 'PreGameScreen' does not exist in the current context
Regression\DuoLoginProfilesRegression.cs(38,27): error CS1998: This async method lacks 'await' operators and will run synchronously. Consider using the 'await' operator to await non-blocking API calls, or 'await Task.Run(...)' to do CPU-bound work on a background thread.
Regression\DuoLoginHeadAnswersRegression.cs(59,59): error CS0103: The name 'PreGameScreen' does not exist in the current context
Regression\DuoLoginHeadAnswersRegression.cs(80,59): error CS0103: The name 'PreGameScreen' does not exist in the current context
Regression\DuoLoginHeadAnswersRegression.cs(88,59): error CS0103: The name 'PreGameScreen' does not exist in the current context
Regression\DuoLoginHeadAnswersRegression.cs(95,59): error CS0103: The name 'PreGameScreen' does not exist in the current context
Regression\DuoLoginHeadAnswersRegression.cs(99,59): error CS0103: The name 'PreGameScreen' does not exist in the current context
Regression\DuoLoginHeadAnswersRegression.cs(114,56): error CS0103: The name 'PreGameScreen' does not exist in the current context
Regression\DuoLoginHeadAnswersRegression.cs(120,114): error CS0103: The name 'PreGameScreen' does not exist in the current context
Regression\DuoLoginHeadAnswersRegression.cs(127,102): error CS0103: The name 'PreGameScreen' does not exist in the current context
Regression\DuoLoginHeadAnswersRegression.cs(138,101): error CS0103: The name 'PreGameScreen' does not exist in the current context
Regression\DuoLoginHeadAnswersRegression.cs(146,101): error CS0103: The name 'PreGameScreen' does not exist in the current context
Regression\DuoLoginHeadAnswersRegression.cs(154,101): error CS0103: The name 'PreGameScreen' does not exist in the current context
Regression\DuoLoginHeadAnswersRegression.cs(170,102): error CS0103: The name 'PreGameScreen' does not exist in the current context
Regression\DuoLoginHeadAnswersRegression.cs(190,59): error CS0103: The name 'PreGameScreen' does not exist in the current context
Regression\DuoLoginHeadAnswersRegression.cs(206,104): error CS0103: The name 'PreGameScreen' does not exist in the current context
Regression\DuoLoginHeadAnswersRegression.cs(249,50): error CS0246: The type or namespace name 'Visual3D' could not be found (are you missing a using directive or an assembly reference?)
Regression\DuoLoginHeadAnswersRegression.cs(42,27): error CS1998: This async method lacks 'await' operators and will run synchronously. Consider using the 'await' operator to await non-blocking API calls, or 'await Task.Run(...)' to do CPU-bound work on a background thread.
```

Для полноты: те же 40 уникальных ошибок включают ещё и файлы вне набора `Duo*Regression.cs` (править их бриф запрещал):

```
Regression\PreGameDemoHistoryRegression.cs(55,44): error CS0246: The type or namespace name 'TrialScore' could not be found (are you missing a using directive or an assembly reference?)
Regression\PreGameDemoHistoryRegression.cs(89,67): error CS0103: The name 'PreGameScreen' does not exist in the current context
Regression\PreGameDemoHistoryRegression.cs(92,41): error CS0103: The name 'PreGameScreen' does not exist in the current context
Regression\PreGameDemoHistoryRegression.cs(148,41): error CS0103: The name 'PreGameScreen' does not exist in the current context
Regression\PreGameDemoHistoryRegression.cs(155,67): error CS0103: The name 'PreGameScreen' does not exist in the current context
Regression\PreGameDemoHistoryRegression.cs(209,67): error CS0103: The name 'PreGameScreen' does not exist in the current context
Regression\PreGameDemoHistoryRegression.cs(212,41): error CS0103: The name 'PreGameScreen' does not exist in the current context
Regression\PreGameHistoryAttemptsRegression.cs(113,34): error CS4033: The 'await' operator can only be used within an async method. Consider marking this method with the 'async' modifier and changing its return type to 'Task'.
Regression\PreGameHistoryTailRegression.cs(101,45): error CS0103: The name 'PreGameScreen' does not exist in the current context
Regression\PreGameHistoryTailRegression.cs(137,41): error CS0103: The name 'PreGameScreen' does not exist in the current context
Regression\PreGameHistoryTailRegression.cs(144,67): error CS0103: The name 'PreGameScreen' does not exist in the current context
Regression\PreGamePlaybackRegression.cs(156,100): error CS0119: 'WindowState' is a type, which is not valid in the given context
Regression\PreGamePlaybackRegression.cs(170,100): error CS0119: 'WindowState' is a type, which is not valid in the given context
```

## Пропущено

- Четвёртая строка `Passed!` проекта View не получена: из-за ошибок сборки player_trial тесты View не запускались. Три строки `Passed!` из `/c/work/dancelab/.pm/out/fx2_test.out` дословно:

```
Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23, Duration: 347 ms - DanceLab.Voice.Tests.dll (net48)
Passed!  - Failed:     0, Passed:  1081, Skipped:     2, Total:  1083, Duration: 2 s - DanceLab.Core.Tests.dll (net48)
Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93, Duration: 8 s - DanceLab.Capture.Tests.dll (net48)
```

- Итог прогона: Voice 22 (1 пропуск), Core всего 1083 (2 пропуска), Capture 93, View не запускался, отказов в запущенных проектах 0. Повторный прогон не делал по запрету брифа.
- Поведение игры правкой не менялось: добавлены только две строки псевдонима.
