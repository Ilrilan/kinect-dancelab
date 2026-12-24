# T111f8sh3: sensor_view MainWindow.cs, шаг третий (вынос воспроизведения записи)

Дата: 24.12.2026
Копия: C:/work/dancelab-wt/s52-svplay (ветка s52-svplay)

## План

1. Замер исходного файла счётчиком, чтение строк 1-60 и 130-320, факты 49-66.
2. Инвентаризация сущностей, таблица в отчёт.
3. Вынос ReplayController в tools/sensor_view/ReplayController.cs.
4. Тесты tests/DanceLab.View.Tests/ReplayControllerTests.cs.
5. Прогон copy_check, замеры размеров.

## Ход работы

Замер: MainWindow.cs 505 строк кода (счётчик). Файл прочитан (строки 1-60, 130-330, 505-530,
греп по членам). Прецеденты шагов 1-2: RecordingControllerTests.cs, StaRunner.cs.

### Инвентаризация сущности "воспроизведение"

| Член | Строки | Что делает |
|---|---|---|
| поля replay, replayRecon, replayTracker, replayStart, replayFrom, replayName | 239-244 | состояние воспроизведения |
| LoadReplay(path, fromSeconds) | 246-264 | читает jsonl-запись, достраивает кадры, ставит имя, гасит кнопки, пишет status |
| OnReplayTick() | 266-308 | позиция по времени (по кругу), выбор кадра, floor, front/top.SetData, статистика каждый 3-й тик |

Итого около 63 строк кода. Зависимости: SkeletonRecordReader, SkeletonFrame, MultiUserReconstructor,
Topology.Kinect, StatsTextBuilder.AppendUser; члены окна: front, top (SetData), status,
startButton/trackerBox (IsEnabled), reconOn (чтение), lastFloor (чтение и запись), tick (инкремент).

Предлагаемый вынос: tools/sensor_view/ReplayController.cs, internal sealed class ReplayController,
поверхность: Load(path, fromSeconds), Tick(), Active, static FrameIndexAt(frames, pos),
static DurationSeconds(frames) (чистые функции для тестов). Окно трогается через параметры
конструктора: front, top, status, startButton, trackerBox, делегаты reconOn, lastFloor get/set,
takeTick (() => tick++). Остаётся в MainWindow.cs: конструктор, разбор аргументов, запуск/остановка
сенсора, тик, глубина, запись; OnReplayTick остаётся тонкой обёрткой.

### Сделано в копии

- Создан tools/sensor_view/ReplayController.cs (111 строк кода): Load, Tick, Active, статические
  DurationSeconds и FrameIndexAt; тело Load и Tick перенесено слово в слово (только обращения к
  членам окна заменены на поля-параметры и делегаты; два арифметических выражения выбора кадра
  вынесены в статические функции без изменения поведения).
- MainWindow.cs: удалены поля replay* и тела LoadReplay/OnReplayTick; OnReplayTick стал обёрткой
  `replay.Tick()`; OnTick проверяет `replay.Active`; вызов в ApplyCommandLine стал `replay.Load(...)`;
  в конструкторе одна строка создания контроллера; убран ставший ненужным `using System.Text;`.
- Создан tests/DanceLab.View.Tests/ReplayControllerTests.cs: 6 фактов (выбор кадра на границах
  и за концом, длительность, Load на синтетической записи из библиотеки захвата во временном
  каталоге с блокировкой UI, тик со статистикой и полом, пропуск статистики при tick%3 != 0).
- Размеры после правки: MainWindow.cs 448, ReplayController.cs 111 строк кода.

Прогон проверки запущен (copy_check, 5-8 минут).

### Уточнения по ходу

- Первая сборка поймала перенос статуса: в окне два TextBlock (status и stats), контроллеру
  нужны оба; конструктор и тесты поправлены.
- Быстрая сборка решения с ключом -p:NuitrackNet=... прошла: 0 ошибок, 0 предупреждений.
  Найдена и исправлена перегрузка Assert.Equal для массивов double (xunit не берёт precision
  для коллекций) на поэлементную проверку.

## Сделано

- Сущность "воспроизведение записи" вынесена в ReplayController
  (tools/sensor_view/ReplayController.cs, internal sealed): Load(path, fromSeconds), Tick(),
  Active; статические DurationSeconds(frames) и FrameIndexAt(frames, pos) - чистые функции
  времени и списка кадров для тестов. Окно трогается только через параметры конструктора:
  front, top (SetData), status, stats (Text), startButton, trackerBox (IsEnabled), делегаты
  reconOn, lastFloor get/set, takeTick (() => tick++). Тело LoadReplay и OnReplayTick
  перенесено слово в слово, кроме замен обращений к членам окна и выноса двух арифметических
  выражений выбора кадра в статические функции.
- MainWindow.cs: поля replay* удалены, LoadReplay и тело OnReplayTick удалены; OnReplayTick
  остался тонкой обёрткой `replay.Tick()` (зовётся из OnTick), OnTick проверяет replay.Active,
  ApplyCommandLine зовёт replay.Load, в конструкторе одна строка создания; убран
  неиспользуемый using System.Text.
- Размеры (строк кода, счётчик locfile):

| Файл | До | После |
|---|---|---|
| tools/sensor_view/MainWindow.cs | 505 | 447 |
| tools/sensor_view/ReplayController.cs | 0 | 113 |
| tests/DanceLab.View.Tests/ReplayControllerTests.cs | 0 | 155 |

- Новый тест tests/DanceLab.View.Tests/ReplayControllerTests.cs: 6 фактов (FrameIndexAt до
  границы, на границах и за концом, DurationSeconds, Load на синтетической записи, которую
  тест пишет библиотекой захвата во временный каталог, с блокировкой UI; Tick со статистикой
  и полом; пропуск статистики при tick % 3 != 0).
- Число тестов View до: 1341, после: 1347 (ровно +6). Остальные проекты не изменились.

## Прогон

`bash /c/work/dancelab/.pm/copy_check.sh s52-svplay f8sh3`: build exit 0, ошибок сборки 0,
предупреждений 0; тесты:

- DanceLab.Core.Tests: Passed! Failed: 0, Passed: 982, Skipped: 2, Total: 984
- DanceLab.Capture.Tests: Passed! Failed: 0, Passed: 93, Skipped: 0, Total: 93
- DanceLab.Voice.Tests: Passed! Failed: 0, Passed: 22, Skipped: 1, Total: 23
- DanceLab.View.Tests: Passed! Failed: 0, Passed: 1347, Skipped: 0, Total: 1347
- test exit 0, отказов 0.

## Неверно или неточно

- Нет.

## Пропущено

- Нет.
