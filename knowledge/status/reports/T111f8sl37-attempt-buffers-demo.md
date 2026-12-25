# T111f8sl37: AttemptFeature.cs: буферы тика в наблюдатели (T111f8ad) и суррогаты регрессий вне поверхности узла

Дата: 25.12.2026
Статус: в работе

## План

1. Буферы тика: массивы stopPoseFrames / startGateFrames / startGateNames переходят во владение наблюдателей StopPoseWatcher / StartGateWatcher; конструктор фичи теряет три поля.
2. Суррогаты регрессий: новый узкий контракт чтения IAttemptDemoInput (3 свойства), окно реализует явно, члены StopPoseDemoFrame / StartGateDemoFrame / StartGateSessionDemo снимаются из IAttemptHost и пересылок фичи; заглушки тестов дополняются.
3. Тесты: StopPoseWatcherTests, StartGateWatcherTests, тесты контракта IAttemptDemoInput; прежние тесты зелёные.

## Лог

### Решение по передаче контракта (пункт 2 брифа)

Через уже переданного узла-владельца: в IAttemptHost вместо трёх членов состояния введено
свойство `IAttemptDemoInput DemoInput { get; }`. Почему: соседние контракты того же файла
(IAttemptClock MusicTailClock/FallbackClock, «живут в окне») следуют этому образцу; сигнатура
конструктора фичи не меняется (ограничение брифа), окно и все 11 мест создания фичи
(MainWindow.Play.cs:79 и 10 в тестах) остаются без правок вызова. Поверхность узла сужается:
три члена чтения-записи заменены одним доступом к контракту только для чтения.

### Перечень сущностей (шаг 2 общего брифа)

| Что | Было | Стало |
|---|---|---|
| Буфер кадров позы остановки | поле AttemptFeature.stopPoseFrames (стр. 48, 190; тик 692-704) | StopPoseWatcher.TickFrames, создаётся в конструкторе наблюдателя, размер trackers.Length |
| Буферы кадров/имён ожидания | поля AttemptFeature.startGateFrames/startGateNames (стр. 50-51, 192-193; тик 822-832) | StartGateWatcher.TickFrames и TickNames, по два игрока, как прежде |
| Суррогаты регрессий | IAttemptHost: StopPoseDemoFrame/StartGateDemoFrame/StartGateSessionDemo (стр. 45-47) + три пересылки фичи (стр. 88-90) | новый контракт Attempt/IAttemptDemoInput.cs (3 свойства чтения); окно реализует явно (MainWindow.Play.cs); фича читает через host.DemoInput |
| Остаток в AttemptFeature.cs | тики и решения о ходе танца (порядок и формулы не менялись) | без изменений по обязанностям |

### Правки (выполнено)

- tools/player_trial/Attempt/IAttemptDemoInput.cs: новый контракт (создан).
- tools/player_trial/Attempt/IAttemptHost.cs: сняты 3 члена, добавлен DemoInput.
- tools/player_trial/Attempt/StopPoseWatcher.cs: буфер TickFrames в собственности наблюдателя.
- tools/player_trial/Attempt/StartGateWatcher.cs: буферы TickFrames/TickNames.
- tools/player_trial/Features/AttemptFeature.cs: потерял 3 поля массивов и 3 пересылки; тики
  заполняют буферы наблюдателей как прежде, суррогаты читаются через demoInput.
- tools/player_trial/MainWindow.Play.cs: окно реализует IAttemptDemoInput явно поверх полей
  stopPoseDemoFrame/startGateDemoFrame/startGateSessionDemo (сами поля окна не тронуты).
- tests/DanceLab.View.Tests/StubAttemptHost.cs: реализует IAttemptDemoInput теми же свойствами.

### Новые тесты

| Файл | Фактов | Что проверяет |
|---|---|---|
| tests/DanceLab.View.Tests/StopPoseWatcherBufferTests.cs | 2 | владение буфером кадров: тот же экземпляр от тика к тику, длина по трекерам, null в начале; заполнение только тиком |
| tests/DanceLab.View.Tests/StartGateWatcherBufferTests.cs | 2 | те же экземпляры кадров и имён от тика к тику, по два игрока; наблюдатель читает свои буферы (кадр и имя в подсказке) |
| tests/DanceLab.View.Tests/AttemptFeatureTests.DemoInput.cs | 3 | узел потерял членов суррогатов; контракт только для чтения; реализация поверх свойств окна/заглушки; фича читает суррогаты через контракт |

Итого новых фактов: 7. Прежние тесты не менялись.

### Сканер пересылок

`node .pm/dead_fwd2.cjs` после правок: `classes 312; unused forwarders 1`. Единственная
неиспользуемая пересылка: `Features/LoginFeature.cs:121: private void EnterDuo() =>
host.EnterDuo();`, файл этой задачей не менялся (git status: 6 изменённых файлов,
LoginFeature среди них нет): остаток прежних шагов, вне объёма брифа («чужие файлы не
трогать»). Снятые пересылки фичи сканером не отмечены.

### Размеры (лок, счётчик .pm/locfile.cjs)

| Файл | До | После |
|---|---|---|
| tools/player_trial/Features/AttemptFeature.cs | 584 | 577 (стал короче) |
| tools/player_trial/Attempt/IAttemptHost.cs | 34 | 32 |
| tools/player_trial/Attempt/IAttemptDemoInput.cs |: | 10 (новый) |
| tools/player_trial/Attempt/StopPoseWatcher.cs | 102 | 104 |
| tools/player_trial/Attempt/StartGateWatcher.cs | 83 | 87 |
| tools/player_trial/MainWindow.Play.cs | 153 | 154 |
| tests/DanceLab.View.Tests/StubAttemptHost.cs | 79 | 80 |
| tests/DanceLab.View.Tests/StopPoseWatcherBufferTests.cs |: | 39 (новый) |
| tests/DanceLab.View.Tests/StartGateWatcherBufferTests.cs |: | 50 (новый) |
| tests/DanceLab.View.Tests/AttemptFeatureTests.DemoInput.cs |: | 48 (новый) |

AttemptFeature.cs остаётся больше 200 лок: ответ на вопрос «необходимо ли?»: это исходный
файл цепочки дробления (план третьей волны, строка T111f8y-T111f8af), из него вынесены части
предыдущими шагами (584 лок до этой задачи, 866-строчный LoginFeature в другой цепочке);
оставшееся: тики, решения о ходе танца и входы фичи, разбор по плану продолжается
следующими задачами цепочки.

### Проверка (bash .pm/copy_check.sh sl37-attempt t111f8sl37, один прогон)

Сборка без ошибок и предупреждений (build exit 0), все проекты зелёные (test exit 0):

- Core: Passed! 1081, пропущено 2, всего 1083: совпадает с ожиданием.
- Capture: Passed! 93, всего 93: совпадает.
- Voice: Passed! 22, пропущено 1, всего 23: совпадает.
- View: Passed! 2134, всего 2134: база 2127, прирост ровно 7 = число новых фактов.

## Итог ведущего (первый контур)

Правка сверена по диффу контрактов и наблюдателей: три буфера тика создаются в конструкторах наблюдателей (`StopPoseWatcher.TickFrames` длиной по трекерам, `StartGateWatcher.TickFrames` и `TickNames` по два игрока) и отдаются тику свойствами только для чтения; порядок вычислений тика фичи не менялся. Суррогаты регрессий вынесены из узла `IAttemptHost` в узкий контракт чтения `IAttemptDemoInput`, окно реализует его явно поверх прежних свойств, поля окна и код регрессий не менялись; заглушки тестов дополнены. Новые факты: 2 (буфер позы остановки), 2 (буфер ожидания), 3 (чтение суррогатов через контракт). Числа тестов в копии (база 918782ae): View 2134 (рост на 7), Core 1083 (2 пропуска), Capture 93, Voice 22 (1 пропуск), отказов 0. Сканер пересылок по всем файлам находит одну неиспользуемую пересылку `EnterDuo` в `LoginFeature.cs` (остаток входа вдвоём, снимается задачей T111f4k). `AttemptFeature.cs` 584 → 577 строк кода.

Расход: один исполнитель, 58 вызовов, около 1,42 миллиона токенов, 13 минут.
