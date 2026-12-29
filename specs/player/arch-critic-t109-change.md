# Изменение T112a: замечания архитектурного критика к итогу рефакторинга

> Status: realisation
> Revision of: [architecture.md](architecture.md) (раздел Tasks, строка T112a-T112h)

Причина. Разбор итога рефакторинга архитектурным критиком (`knowledge/status/reports/arch-critic-t109.md`, вердикт: принять с замечаниями) назвал семь нарушений правила зависимостей, размеров файлов и одного владельца видимости слоёв второй сцены. Они закрываются задачами T112a1-T112a8, малые первыми (решения ведущего 29.12.2026, строка T112a-T112h в Tasks). Правила спеки не меняются: код приводится к действующим правилам. Секции сценариев добавляются по мере готовности фактов, до запуска задачи каждой.

Факты: `knowledge/status/reports/facts-t112a2-sensor-indicator.md` (T112a2).

## Scenarios (изменения)

### T112a2: интерфейс сенсорной сессии не отдаёт класс вида и класс сцены

Сегодня `ISensorSessionHost` отдаёт контроллеру сенсорной сессии класс вида `PreGameChrome` (член `preGame`, `tools/player/Features/ISensorSessionHost.cs:43`) и класс сцены `SceneFeature` (член `sceneFeature`, строка 44). Контроллер читает их в пяти местах: три раза `host.preGame.SetSensor(...)` (индикатор сенсора и доступность кнопки «Перезаписать мерки», `tools/player/Features/SensorSessionController.cs:173, 193, 215`) и один раз `host.sceneFeature.ClearRawFloor()` (строка 221), которого нет в `ISceneActions` (`tools/player/Features/SceneFeature.cs:65-78`). Член `sceneFeature` больше никто не читает. Вызовы `preGame.SetSensor(false)` и `sceneFeature.ClearRawFloor()` в самом окне (`tools/player/MainWindow.Capture.cs:233-234`, метод StopNow) остаются: окно владеет обоими объектами, нарушение касалось фичи.

Решение: член `preGame` снимается, вместо него операция `void SetSensorIndicator(bool running)`; член `sceneFeature` заменяется членом `ISceneActions sceneActions`; в `ISceneActions` добавляется `void ClearRawFloor()` (метод класса уже есть, `SceneFeature.cs:105-108`).

| № | Сценарий | Ожидание |
|---|---|---|
| У1 | Сенсор запускается (`StartAsync`), запуск удался | Индикатор сенсора выключен на время запуска и включается, когда сенсор работает; контроллер сообщает это операцией интерфейса хоста и класса вида не получает |
| У2 | Сенсор останавливается (`StopAsync`) | Индикатор выключается; сырой пол сбрасывается через `ISceneActions`; контроллер не получает класс `SceneFeature` |
| У3 | Запуск сенсора обрывается до того, как сенсор заработал | Индикатор остаётся выключенным |
| У4 | Сессию останавливает само окно (`StopNow`) | Поведение прежнее: индикатор выключен, сырой пол сброшен |
| У5 | Другие потребители `ISceneActions` (попытка, проверки пола) | Поведение прежнее; новый член интерфейса их не трогает |

### Out of scope

Виджет индикатора сенсора и кнопка «Перезаписать мерки» (класс `PreGameChrome`, его метод `SetSensor` не переименовывается). Оценка пола (`SceneFloorEstimator`). Заглушки и тесты, не связанные с `ISensorSessionHost` и `ISceneActions`.

### Tasks

### T112a6: суррогаты регрессий на рабочих поверхностях операций попытки

Факты (`knowledge/status/reports/facts-t112a6-demo-input.md`). `IAttemptDemoInput` (`tools/player/Attempt/IAttemptDemoInput.cs:15-19`) состоит из трёх членов только для чтения. Окно реализует их над внутренними полями (`tools/player/MainWindow.Play.cs:240-242`, поля `tools/player/MainWindow.cs:234-240`) и отдаёт контракт фиче через `IAttemptHost.DemoInput`. `AttemptOpsHost` пересылает их на рабочие поверхности операций: `StopPoseDemoFrame` в `IAttemptStopPoseHost` (`tools/player/Features/AttemptOpsHost.cs:142`), `StartGateDemoFrame` и `StartGateSessionDemo` в `IAttemptStartGateHost` (строки 163-164). Читают операции фичи: `AttemptStopPoseOps.cs:105` (синтетический кадр вместо кадров игроков) и `AttemptStartGateOps.cs:68, 97, 104, 110` (условие «ждать начальную позу» и подстановка `demo ?? кадр игрока`). Водители регрессий интерфейс не зовут: семь драйверов, снимки (`tools/player/Shots/GameScreenShots.cs:239-240`) и старт (`tools/player/Startup/WindowStartupDirect.cs:26`) пишут поля окна напрямую. Тесты пишут суррогаты заглушке в семи файлах.

Решение ведущего (29.12.2026, по фактам). Задача не мала, как предполагалось при разбиении. Снять суррогаты с рабочих поверхностей, не меняя поведение драйверов, можно только перенеся подстановку демонстрационных кадров на границу хоста, а это операции, хост операций, наблюдатели и семь тестовых файлов. Поэтому T112a6 выполняется после T112a1, T112a3 и T112a8 (правило «малые первыми»), а до её запуска архитектурный критик готовит варианты устройства демонстрационного входа (`knowledge/status/reports/design-t112a6-demo-input.md`). Сценарии записываются по выбранному варианту до запуска задачи. До того времени владелец суррогатов назван здесь: окно (поля `MainWindow.cs:234-240`), пишут только драйверы регрессий, снимки и стартовый сценарий, читает фича попытки.

### Tasks

- [ ] T112a2-a. Файлы: `tools/player/Features/ISensorSessionHost.cs` (снять `preGame`, добавить `SetSensorIndicator(bool running)`, заменить тип члена `sceneFeature` на `ISceneActions` с именем `sceneActions`), `tools/player/Features/SceneFeature.cs` (`ISceneActions`, строки 65-78: добавить `void ClearRawFloor();`), `tools/player/MainWindow.Capture.cs` (явные реализации, строки 282 и 284), `tools/player/Features/SensorSessionController.cs` (строки 173, 193, 215, 221 идут через новые члены, комментарии сохраняются), `tests/DanceLab.View.Tests/SensorSessionControllerTests.cs` (заглушка строк 24, 70-71 записывает вызовы; новые факты по У1-У3). Заглушки `ISceneActions` в тестах, если есть, получают новый член; они перечисляются в отчёте. Проверки: сборка решения и тесты View в копии. Предел 200 строк кода: `MainWindow.Capture.cs` сейчас 188, `PreGameChrome.cs` не трогается.
