# T111f8sd1: дробление tools/player_trial/AdvisorClient.cs

Дата: 24.12.2026
Статус: в работе

## План

1. Прочитать исходный файл, составить перечень сущностей.
2. Вынести сущности в новые файлы (internal, код слово в слово).
3. Тесты в tests/DanceLab.View.Tests/.
4. Прогон copy_check, замер размеров.

## Сущности (анализ 24.12.2026)

Исходник: tools/player_trial/AdvisorClient.cs, 525 строк кода (подтверждено счётчиком .pm/locfile.cjs).

| Сущность | Строки в исходнике | Члены и обязанность | Зависимости | Новый файл / тип |
|---|---|---|---|---|
| AdvisorStatus | 15-29 | enum состояний модели | нет | AdvisorStatus.cs / AdvisorStatus |
| AdvisorAnswer | 31-49 | Text, Ok, Reason | нет | AdvisorAnswer.cs / AdvisorAnswer |
| HTTP-транспорт | 63-65, 69, 74-75, 100-105, 414-431, 433-478 | Port, URL, константы разогрева, HttpClient и Expect100Continue, SendWarmupAsync, PostChatAsync, HealthOkAsync | HttpClient, System.Text.Json, AdvisorPrompts | AdvisorHttp.cs / AdvisorHttp |
| Процесс llama-server | 78-90, 264-405, 407-412, 480-497, 499-517 | process, externalProcess, stopping, StartFlowAsync, MarkReady, OnProcessExited, остановка своего процесса | AdvisorHttp, ProcessStartInfo, общий lock-объект | AdvisorServer.cs / AdvisorServer |
| Операции над процессом | 480-483, 598-658 | OnServerOutput, SafeId, SafeExitCode, DisposeQuietly, TryKill | Process | AdvisorProcessUtil.cs / AdvisorProcessUtil (static) |
| Статусная машина | 112-116, 520-552 | Status, StatusChanged, SetStatus: дедупликация, защита после Dispose, маршалинг в UI-поток | Dispatcher, общий lock | AdvisorStatusChannel.cs / AdvisorStatusChannel |
| Таймер выгрузки | 70, 90, 566-591 | UnloadDelay, StartUnloadTimer, CancelUnloadTimer, OnUnloadTimerTick | DispatcherTimer, колбэк остановки | AdvisorUnloadTimer.cs / AdvisorUnloadTimer |
| Остаётся в AdvisorClient | 61-107, 122-255, 554-564, 593-596 | публичная поверхность прежняя: Open, Close, StopNow, AskAsync, Dispose, Installed, Status, StatusChanged; readinessTask, disposed, sync, RunOnDispatcher, Fail | новые типы | AdvisorClient.cs / AdvisorClient |

StartFlowAsync (120 строк кода) разбит на StartAsync, SpawnServer, WaitForServerAsync и
MarkForeignServer, каждый меньше 80 строк кода. Он связан одним состоянием
(process/externalProcess/stopping/sync), поэтому весь остаётся в AdvisorServer.

Ограничения соблюдены: публичные имена и сигнатуры AdvisorClient не меняются; новый ctor
подмены только у AdvisorHttp (internal), new type internal. Блокировки идут по общему объекту
sync, переданному в AdvisorServer и AdvisorStatusChannel, порядок и объём lock-секций как в
исходнике. Тестовая сборка DanceLab.View.Tests (net48, UseWPF, ссылка на player_trial).
Риск на проверку пробой: в тестовом проекте нет явной ссылки System.Net.Http (в player_trial
есть); подменный HttpMessageHandler в тестах возможен, только если типы System.Net.Http
доступны при компиляции тестов.

## Ход работы (дополнение 1)

Файлы записаны: AdvisorStatus.cs, AdvisorAnswer.cs, AdvisorHttp.cs, AdvisorProcessUtil.cs,
AdvisorStatusChannel.cs, AdvisorUnloadTimer.cs, AdvisorServer.cs, AdvisorClient.cs (переписан).
Размеры после первого прогона счётчика: AdvisorClient 174 (после возврата тела StopNowCore
ожидается 190), AdvisorServer 203 - превышал лимит 200, тело остановки возвращено в
AdvisorClient.StopNowCore с прямым доступом к внутренним полям server.stopping/server.process.

Проба System.Net.Http в тестовом проекте: CS1069, типов нет, ссылку добавлять нельзя.
Решение: заглушка транспорта AdvisorHttpStubHandler (internal) создана в tools/player_trial
(ссылка System.Net.Http там есть, internals открыты тестам). В продакшн-коде не используется.

Базовый прогон до добавления тестов: dotnet build tests/DanceLab.View.Tests - 0 ошибок
(все продакшн-файлы собираются, warnings-as-errors чисто); dotnet test - 901 тест,
Passed! - Failed: 0, Passed: 901.

Записаны тесты: AdvisorHttpTests (8 фактов), AdvisorServerTests (4), AdvisorStatusChannelTests (5),
AdvisorUnloadTimerTests (3), AdvisorProcessUtilTests (5), AdvisorClientTests (4) - 29 фактов.
Ожидаемое число после: 930.

## Итог (24.12.2026)

### Сделано

Сущности и их файлы (tools/player_trial/, все новые типы internal):

| Файл | Тип | Строк кода (до/после) | Обязанность |
|---|---|---|---|
| AdvisorClient.cs | AdvisorClient | 525 / 187 | фасад: публичная поверхность прежняя (Open, Close, StopNow, AskAsync, Dispose, Installed, Status, StatusChanged), StopNowCore, Fail, RunOnDispatcher |
| AdvisorServer.cs | AdvisorServer | новый / 186 | процесс llama-server: StartAsync (бывший StartFlowAsync, разбит на StartAsync/SpawnServer/WaitForServerAsync/MarkForeignServer), MarkReady, OnProcessExited, поля process/externalProcess/stopping |
| AdvisorHttp.cs | AdvisorHttp | новый / 106 | транспорт: PostChatAsync, HealthOkAsync, SendWarmup (разогрев), Port/URL, HttpClient, Expect100Continue |
| AdvisorStatusChannel.cs | AdvisorStatusChannel | новый / 51 | статусная машина: Status, StatusChanged, Set (бывший SetStatus) |
| AdvisorUnloadTimer.cs | AdvisorUnloadTimer | новый / 41 | одноразовый таймер выгрузки (бывшие StartUnloadTimer/CancelUnloadTimer/OnUnloadTimerTick) |
| AdvisorProcessUtil.cs | AdvisorProcessUtil (static) | новый / 65 | OnServerOutput, SafeId, SafeExitCode, DisposeQuietly, TryKill |
| AdvisorStatus.cs | AdvisorStatus | новый / 10 | enum статусов (перенос) |
| AdvisorAnswer.cs | AdvisorAnswer | новый / 15 | ответ модели (перенос) |
| AdvisorHttpStubHandler.cs | AdvisorHttpStubHandler | новый / 48 | подменный транспорт для тестов (продакшн-кодом не используется) |
| AdvisorHttpTestFactory.cs | AdvisorHttpTestFactory (static) | новый / 11 | фабрика заглушки для тестов |

Тесты (tests/DanceLab.View.Tests/, xunit, без сети и окна): AdvisorHttpTests 8 фактов,
AdvisorServerTests 4, AdvisorStatusChannelTests 5, AdvisorUnloadTimerTests 3,
AdvisorProcessUtilTests 5, AdvisorClientTests 4 - всего 29 новых фактов, все файлы до 200 строк.

Число тестов DanceLab.View.Tests: до 901, после 930 (ровно +29). Остальные проекты не изменились.

Прогон copy_check (bash /c/work/dancelab/.pm/copy_check.sh s25-advisorclient t111f8sd1):
- build exit 0, строк с "error" в сборке: 0 (предупреждения-как-ошибки чисто);
- test exit 0; строки Passed!: DanceLab.Core.Tests 904 (902 passed, 2 skipped), DanceLab.Capture.Tests 57,
  DanceLab.Voice.Tests 10 (9+1 skipped), DanceLab.View.Tests 930.

Ответ на вопрос «необходимо ли?» по исходному правилу: AdvisorClient.cs (187) и AdvisorServer.cs
(186) чуть выше идеала 80-180, но в лимите 200. Остаток AdvisorClient - публичный API и
координация, его части (readinessTask, disposed, общий lock, RunOnDispatcher) пронизывают
всё API и не выносятся без изменения публичной поверхности, которую менять запрещено.

### Неверно или неточно

- В тестовом проекте DanceLab.View.Tests нет ссылки System.Net.Http (CS1069/CS0012 на любые
  типы над HttpMessageHandler, включая инстанцирование заглушки). Менять csproj бриф запрещает,
  поэтому подменный транспорт сделан типами AdvisorHttpStubHandler и AdvisorHttpTestFactory в
  tools/player_trial (папка новых .cs файлов брифом разрешена, ссылка System.Net.Http там есть,
  internals открыты InternalsVisibleTo.cs). Продакшн-код их не использует.
- AdvisorServer.StartAsync (бывший StartFlowAsync, 120 строк) разбит на четыре метода - это
  изменение структуры, потребованное правилом брифа «метод не длиннее 80 строк кода».
- Тело остановки осталось в AdvisorClient.StopNowCore (с прямым доступом к внутренним полям
  AdvisorServer), а не в AdvisorServer.Stop: первая версия с Stop дала AdvisorServer 203 строки
  кода, превышение лимита 200.

### Пропущено

- Тик таймера выгрузки через 5 минут не проверяется тестом: без окна нет насоса сообщений
  Dispatcher, DispatcherTimer не тикает; проверены Start/Cancel/перезапуск.
- Поведение под конкурентными потоками (гонки Open/StopNow/AskAsync) тестами не покрыто:
  порядок и объём lock-секций сохранены слово в слово на общем объекте sync, переданном в
  AdvisorServer и AdvisorStatusChannel.
