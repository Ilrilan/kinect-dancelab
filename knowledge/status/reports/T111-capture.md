# T111a: захват, источник «из записи»

## Ход работы

16:05 — читаю спеку `specs/player/trial-replay.md`, `Frames.cs`, `SkeletonRecord.cs`, тесты.

16:07 — написаны `src/DanceLab.Capture/ReplayPoseSource.cs` (класс целиком: конструктор с чтением записи, реальные часы на фоновом потоке, ручные часы с `Pump`/`ManualTime`, loop кругами) и `tests/DanceLab.Capture.Tests/ReplayPoseSourceTests.cs` (10 тестов).

16:08 — первая сборка: 1 ошибка nullable в тестах (CS8602, цепочка `Scene.Other` через индексатор), поправил `!`. Сборка: 0 предупреждений, 0 ошибок.

16:09 — прогон тестов решения: Core 306/306, View 153/153, Voice 8 прош. + 1 пропуск (как ожидалось), Capture 54/55 — упал мой тест Pump: создал источник с настоящими часами вместо manualClock:true и фоновый поток подал кадр. Правка теста (manualClock: true во всех Pump-тестах), перегон.

16:11 — перегон: Capture 55/55.

16:12 — финальный прогон тестов решения: Core 306, Capture 55, View 153 — все пройдены, 0 упавших; Voice 8 пройдено + 1 пропуск (ожидаемо без папки data). Сборка 0 предупреждений, 0 ошибок.

## Итог

Сделано (только файлы из брифа, только в копии `C:\work\dancelab-wt\t111lib`):
- `src/DanceLab.Capture/ReplayPoseSource.cs` — новый файл, класс `ReplayPoseSource : IPoseSource` по контракту спеки `specs/player/trial-replay.md`, блок «Захват».
- `tests/DanceLab.Capture.Tests/ReplayPoseSourceTests.cs` — новый файл, 10 тестов.
- Другие файлы не трогал, игру не трогал (ключи --replay — T111b).

Итоговая сигнатура своими словами:
- `ReplayPoseSource(string path, double speed = 1.0, bool loop = false, bool manualClock = false)`: читает skeleton.jsonl целиком (File.OpenRead + SkeletonRecordReader), кадры в памяти в исходном порядке. Файла нет/запись не читается/0 кадров — InvalidOperationException с путём в сообщении и InnerException; speed <= 0 или NaN — ArgumentOutOfRangeException. Время кадра = (DeviceTimeUs − DeviceTimeUs первого кадра)/1e6; FrameCount, DurationSec (время последнего кадра).
- Свойства: TrackerId и Sensor из заголовка записи, IsAvailable всегда true, событие FrameReceived.
- Настоящие часы: Start запускает фоновый IsBackground-поток, который по Stopwatch с шагом Thread.Sleep(1) (меньше 2 мс) подаёт кадры с временем записи не больше elapsed*speed, по одному, тем же объектом кадра (HostTimeUtcTicks/Scene/FloorY как записаны); Stop останавливает поток и ждёт его; повторный Start — с первого кадра; без loop поток по конце записи заканчивается, с loop — играет снова с первого кадра без сброса часов (время кадра = (lap*DurationSec + sec)/speed); Dispose зовёт Stop.
- Ручные часы (manualClock: true): Start/Stop — пустые; `int Pump(double toSec)` синхронно подаёт все ещё не поданные кадры с временем воспроизведения (lap*DurationSec + sec)/speed не больше toSec и возвращает число поданных (кадр с временем 0 подаётся первым Pump(0)); `double ManualTime` — время воспроизведения последнего поданного кадра (0, пока ничего не подано).

Проверка:
- Сборка решения: 0 предупреждений, 0 ошибок.
- Тесты решения: Core.Tests 306 пройдено / 0 упало; Capture.Tests 55 пройдено / 0 упало (было 45 + 10 новых); View.Tests 153 пройдено / 0 упало; Voice.Tests 8 пройдено + 1 пропуск Fixtures_RecognizedAsTheirPhrases (ожидаемо в копии без папки data).

Не подтвердил / проблемы:
- Шаг опроса реальных часов — Thread.Sleep(1); фактическая гранулярность зависит от системного таймера Windows и может превышать 2 мс, но кадры никогда не приходят раньше своего времени (подача — по elapsed), тест реальных часов укладывается в границы брифа (31 кадр быстрее 1,5 с, Stop быстрее 1 с).
- Один ложный провал по пути: мой первый вариант теста Pump создавал источник с настоящими часами и звал Start — после явного manualClock: true всё зелёное; класс в этом месте ведёт себя как задумано.
