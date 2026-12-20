# # T111f1 ядро: автомат состояний

## Ход работы

- 22:45 — бриф прочитан, копия `C:\work\dancelab-wt\t111f1` на месте. Читаю спеку `specs/player/trial-architecture.md` (Principles 1, 5, 7, 8, 12; Contract «Ядро: автомат состояний»; «Проверки») и `arch-facts.md` раздел B.
- 22:45 — спека и факты прочитаны. Выбор по неясности: спека в разделе Contract содержит `FlowTarget`, стек возврата и `Jump(state, clearReturn)` — бриф прямо запрещает их (принцип 12), реализую по контракту брифа: все цели именованные, `Jump(FlowState)` без стека. `Targets` и `Retry`-строки не ввожу (Retry остаётся в CommandKind без строк таблицы).
- 22:45 — установлено: `Stage` — private enum в классе MainWindow (строка 944), используется только внутри MainWindow.cs; `PreGameScreen` — internal enum в PlayerTrial (PreGameChrome.cs 52-115), используется в MainWindow.cs, PreGameChrome.cs и 12 тестах DanceLab.View.Tests. Конфликтов имён `Stage`/`FlowState`/`CommandKind` в src и tools нет. TreatWarningsAsErrors=true, net48, шим IsExternalInit в Core есть (records уже используются в Scene).
- 22:50 — написаны новые файлы ядра: `src/DanceLab.Core/Flow/Screens.cs` (Stage + 24 члена PreGameScreen в прежнем порядке, док-комментарии членов перенесены как есть), `FlowModel.cs` (FlowState с фабриками, CommandKind 11, FlowSource 5, FlowCommand, FlowEdge, FlowStep — по контракту брифа), `FlowMachine.cs` (чистая машина: Send по паре (состояние, вид команды), Jump без действий), `PlayerFlow.cs` (таблица 22 ключа по брифу, Actions собран из таблицы, States — 24 экрана шагом "").
- 22:50 — правки окна: MainWindow.cs удалён nested enum Stage (вместе с его док-комментарием — он описывал только удаляемое объявление) + using DanceLab.Core.Flow; PreGameChrome.cs удалён enum PreGameScreen (48-115 вместе с док-блоком) + using; в 12 тестов DanceLab.View.Tests добавлен using DanceLab.Core.Flow; — файлы: GestureHeadTests, LoginDuoAnswerTests, LayoutBandRecordsTests, LayoutFitsTests, LoginDuoConfirmTests, LayoutBandSceneTests, SettingsScreenTests, LayoutBandFixTests, LoginPanelFitsTests, LoginRowStabilityTests, LayoutBandTests, LoginLayoutTests. GameChrome.cs и GhostCanvas.cs оказались ложными попаданиями grep (StageFrontOffsetRad, StageCenter) — правок не потребовали.
- 22:50 — написан `tests/DanceLab.Core.Tests/FlowTests.cs`: 8 тестов по буквальным ожиданиям брифа (каждая строка таблицы; строка отсутствует — null и состояние прежнее; Actions замкнуты на таблицу; цели и ключи в States; Jump; равенство FlowState и фабрики; пустая таблица; 24 состояния / 22 ключа / столбцы команд буквально).
- 22:50 — сборка решения: 0 ошибок, 0 предупреждений (первый прогон поймал 4 ошибки CS0246 в FlowMachine.cs — не хватало using System.Collections.Generic, исправлено). `dotnet test` всего решения зелёный: Core.Tests 453 пройдено / 0 не пройдено / 1 пропущено; View.Tests 302/0/0; Capture.Tests 55/0/0; Voice.Tests 9/0/1. Прогоны с окном не запускались (запрещены брифом). Git не трогался, specs не правились.

## Итог

Задача T111f1 выполнена полностью, в бюджете 30 минут (старт 22:45, финиш 22:50).

Сделано:
- Новые файлы `src/DanceLab.Core/Flow/`: `Screens.cs`, `FlowModel.cs`, `FlowMachine.cs`, `PlayerFlow.cs` — контракт брифа соблюдён сигнатурно (без FlowTarget, стека возврата и Targets — принцип 12; Retry в CommandKind есть, строк таблицы для него нет).
- `tools/player_trial/MainWindow.cs`: удалён `private enum Stage` (строка 944 и его док-комментарий 943), добавлен using DanceLab.Core.Flow; больше в файле ничего не менялось.
- `tools/player_trial/PreGameChrome.cs`: удалён `internal enum PreGameScreen` (бывшие строки 48-115, док-блок + 24 члена как есть в том же порядке), добавлен using DanceLab.Core.Flow;.
- Using добавлен в 12 тестовых файлов DanceLab.View.Tests (список в «Ход работы»); других файлов окно и тесты окна не касались.
- Новый `tests/DanceLab.Core.Tests/FlowTests.cs` — 8 тестов, все зелёные.

Проверки:
- `dotnet build C:/work/dancelab-wt/t111f1/DanceLab.sln -v q -nologo -p:NuitrackNet=...`: 0 ошибок, 0 предупреждений.
- `dotnet test C:/work/dancelab-wt/t111f1/DanceLab.sln -p:NuitrackNet=...`: не пройдено 0 по всем четырём проектам тестов (Core 453, View 302, Capture 55, Voice 9; пропущено 2 — вне затронутой области, как и до задачи).

Не подтвердил / проблемы:
- Не запускал (запрещены брифом): прогон с окном (pregame/duo/ui) и player_trial.exe — поведение окна на живой игре остаётся на доказательном слое переноса (T111f2+).
- Спека в Contract расходится с брифом (FlowTarget, стек возврата, Jump(state, clearReturn), ReturnStack): реализовано по букве контракта брифа; в спеке не правилось ничего.

