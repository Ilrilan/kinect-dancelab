# T111f8fx3: сборка игры после нарезок сценариев

Статус: завершено. Полная проверка пройдена: сборка решения без ошибок и предупреждений, четыре строки Passed!, отказов 0.

## Сделано

Все правки в папке tools/player_trial/Regression/ копии C:/work/dancelab-wt/int1. Тела проверок не менялись, менялись только директивы using, подписи двух методов Run и их вызовы, и две ссылки на член окна.

Таблица правок (строки по исходному журналу сборки до правок):

| файл | строка | что было | что стало |
| --- | --- | --- | --- |
| DuoLoginConfirmRegression.cs | 15 (usings) | нет using | добавлен using System.Windows.Media.Media3D; (ошибка CS0246 Visual3D, строка 162) |
| DuoLoginEntranceRegression.cs | 15 (usings) | нет using | добавлен using DanceLab.Core.Flow; (CS0103 PreGameScreen 109, Stage 110) |
| DuoLoginHeadAnswersRegression.cs | 19 (usings) | нет using | добавлены using DanceLab.Core.Flow; и using System.Windows.Media.Media3D; (CS0103 PreGameScreen, 12 мест; CS0246 Visual3D, 249) |
| DuoLoginHeadAnswersRegression.cs | 42 | public async Task Run(double step) без await (CS1998) | public void Run(double step) |
| DuoLoginHeadAnswersRegression.cs | 15 (usings) | using System.Threading.Tasks; | удалён: после синхронного Run в файле Task не используется, лишний using не оставлен |
| DuoLoginProfilesRegression.cs | 17 (usings) | нет using | добавлен using DanceLab.Core.Flow; (CS0103 PreGameScreen, 8 мест) |
| DuoLoginProfilesRegression.cs | 38 | public async Task Run(double step) без await (CS1998) | public void Run(double step) |
| DuoLoginProfilesRegression.cs | 14 (usings) | using System.Threading.Tasks; | удалён по той же причине |
| DuoRegression.cs | 119 | await duoPlaces.Run(step); | duoPlaces.Run(step); (Run стал синхронным) |
| DuoRegression.cs | 122 | await duoHeadAnswers.Run(step); | duoHeadAnswers.Run(step); |
| PreGameDemoHistoryRegression.cs | 15 (usings) | нет using | добавлены using DanceLab.Core.Canonical; (CS0246 TrialScore, 55) и using DanceLab.Core.Flow; (CS0103 PreGameScreen, 7 мест) |
| PreGameHistoryAttemptsRegression.cs | 40 | public void Run(string historyPath) с await внутри (CS4033, строка 113) | public async Task Run(string historyPath) |
| PreGameHistoryAttemptsRegression.cs | 11 (usings) | нет using | добавлен using System.Threading.Tasks; (после смены подписи нужен Task) |
| PreGameRegression.cs | 182 | historyAttempts.Run(historyPath); | await historyAttempts.Run(historyPath); (порядок шагов сохранён) |
| PreGameHistoryTailRegression.cs | 17 (usings) | нет using | добавлен using DanceLab.Core.Flow; (CS0103 PreGameScreen, 3 места) |
| PreGameNewcomerJournalRegression.cs | 10 (usings) | нет using | добавлен using DanceLab.Core.Flow; (CS0103 PreGameScreen, 4 места) |
| PreGameNewcomerJournalRegression.cs | 147 | window.PreviewSessionDirCount() (CS0176: член статический) | MainWindow.PreviewSessionDirCount() |
| PreGamePlaybackRegression.cs | 156 | "state=" + WindowState (CS0119: это тип) | "state=" + window.WindowState |
| PreGamePlaybackRegression.cs | 170 | "state=" + WindowState (CS0119) | "state=" + window.WindowState |
| UiPauseVoiceViewsRegression.cs | 16 (usings) | нет using | добавлен using DanceLab.Core.Profiles; (CS0103 AppearanceStore 51, 61, 78; CS0246 AppearanceSettings 78) |

Счётчики Assert( до и после (число не изменилось ни в одном файле):

| файл | до | после |
| --- | --- | --- |
| DuoLoginConfirmRegression.cs | 9 | 9 |
| DuoLoginEntranceRegression.cs | 12 | 12 |
| DuoLoginHeadAnswersRegression.cs | 20 | 20 |
| DuoLoginProfilesRegression.cs | 27 | 27 |
| PreGameDemoHistoryRegression.cs | 22 | 22 |
| PreGameHistoryAttemptsRegression.cs | 17 | 17 |
| PreGameHistoryTailRegression.cs | 13 | 13 |
| PreGameNewcomerJournalRegression.cs | 13 | 13 |
| PreGamePlaybackRegression.cs | 22 | 22 |
| UiPauseVoiceViewsRegression.cs | 7 | 7 |
| DuoRegression.cs | 63 | 63 |
| PreGameRegression.cs | 6 | 6 |

Строки Passed! полной проверки (bash /c/work/dancelab/.pm/copy_check.sh int1 fx3, build exit 0, test exit 0):

- Passed!  - Failed:     0, Passed:  1081, Skipped:     2, Total:  1083, Duration: 3 s - DanceLab.Core.Tests.dll (net48)
- Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93, Duration: 8 s - DanceLab.Capture.Tests.dll (net48)
- Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23, Duration: 1 s - DanceLab.Voice.Tests.dll (net48)
- Passed!  - Failed:     0, Passed:  2185, Skipped:     0, Total:  2185, Duration: 27 s - DanceLab.View.Tests.dll (net48)

Быстрая проверка в цикле правок (dotnet build tools/player_trial/PlayerTrial.csproj) в конце тоже без ошибок и предупреждений.

## Неверно или неточно

- В брифе нет пункта про using System.Threading.Tasks; в PreGameHistoryAttemptsRegression.cs: после смены void Run на async Task Run компилятор потребовал Task (CS0246), а using в файле не было. Добавлен.
- CS0176 в PreGameNewcomerJournalRegression.cs (147) отнесён к третьему роду (потерянная ссылка на член окна): член PreviewSessionDirCount() статический, восстановлен квалификацией MainWindow., как требует компилятор; в шапке соседнего UiPauseVoiceViewsRegression.ts тот же приём описан как обращение к статическим помощникам окна через MainWindow. Это решение исполнителя, брифом род не назван прямо.
- Числа из брифа чуть расходятся с фактом: PreGameScreen в DuoLoginHeadAnswersRegression.cs 12 мест (бриф: 11), в PreGameDemoHistoryRegression.cs 7 мест (бриф: 6). Вид окна (бриф: View около 2186): фактически 2185.
- В UiCountdownRestartRegression.cs и UiStartGateRegression.cs ошибок не оказалось, правки туда не потребовались.

## Пропущено

Ничего из объёма брифа не пропущено. Чужие файлы вне папки Regression/ не менялись (в остатках DuoRegression.cs и PreGameRegression.cs правлены только строки вызовов, названные в брифе). Git не трогался, окно игры не запускалось, личные данные владельца и credentials.json не читались.

## Итог ведущего (первый контур)

- Порог по журналам ведущего (скрипт check_log.cjs): ошибок сборки 0, предупреждений 0, четыре строки `Passed!` (Voice, Core, Capture, View 2185), отказов 0. Отчёт исполнителя журналом подтверждён.
- Независимая сверка: число `Assert(` в каждом из 12 изменённых файлов то же, что до правки (9, 12, 20, 27, 63, 22, 17, 13, 13, 22, 6, 7); изменены только файлы папки `Regression/`.
- Причина поломки записана ведущим: две нарезки (T111f8sr10, T111f8sr11) приняты в основную ветку по отчёту исполнителей без строки тестов вида; с этой задачи приём идёт только по журналу (порог выше), в общие брифы добавлены правила переноса директив using, async без await и поведения на сломанной базе.
- Расход: 46 вызовов при бюджете 45, около 6 минут.
