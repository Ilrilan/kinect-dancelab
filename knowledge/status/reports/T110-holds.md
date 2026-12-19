# Уверенные удержания

## Ход работы

19:52 T110u: начал. Бриф прочитан.

T110u: 19:57. Прочитаны контракт `specs/player/trial-pre-game.md` (блок RitualTracker, задача T110u), правило удержаний `specs/player/trial-gesture-menu.md` («Удержания в игре»), `RitualTracker.cs`, тесты `RitualTrackerTests.cs` и `RitualDemoTests.cs`. В копии спека уже держит HoldSec 4.0 (пометка T110u), TimeoutSec в спеке ещё 8.0 — по брифу ставлю 30.0. База: тесты ядра 339/339 зелёные. Поиск использований: RitualTracker.HoldSec вне файлов задачи — только тест строка 196 (мой файл); RitualTracker.TimeoutSec вне RitualTracker.cs — нет. Завязанное на старый ритм вне моих файлов: RitualDemoTests.DemoPassesRitualWithLag (демо держит позы 1.2 c, ритуал за 7 c — с HoldSec 4 не завершается), хореография RitualLeader/RitualDemo, окно и регрессия pregame (их правит следующая задача окна). Дальше: правка констант и тестов.

T110u: 20:03. Правки сделаны: RitualTracker.cs — HoldSec 4.0 (комментарий про правило удержаний), TimeoutSec 30.0 (комментарий: ритуал не короче 13 c, было 8). RitualTrackerTests.cs — все времена выражениями через константы (HoldSteps/TimeoutSteps, шаг 1/30 c), тест границы 3,9/4,0 добавлен, тест заморозки усилен (кадр 152/30 без счёта доказывает сдвиг, счёт на 161/30). Быстрый прогон ядра: 339/340 — все тесты ритуала зелёные, единственный красный RitualDemoTests.DemoPassesRitualWithLag (строка 103: первый Done на -1 c, диапазон 4.9..6.5): демо-хореография RitualLeader/RitualDemo держит каждую позу 1.2 c — с удержанием 4 c ритуал не завершается, файл теста демо вне моих файлов, факт без правки хореографии сохранить нельзя. Дальше: полная сборка решения и тесты решения.

T110u: 19:59. Полная сборка `dotnet build C:/work/dancelab-wt/t110win/DanceLab.sln` — зелёная, 0 ошибок, 0 предупреждений. Тесты решения `dotnet test DanceLab.sln`: Core 339/340 (красный только DemoPassesRitualWithLag, см. выше), Capture 55/55, View 199/199, Voice 8 пройдено + 1 пропущен (Fixtures_RecognizedAsTheirPhrases, пропуск по отсутствию фикстур — было и до задачи). Задача завершена.

## Итог (T110u)

- Сделано: `src/DanceLab.Core/Profiles/RitualTracker.cs` — `HoldSec` 0.5 → 4.0, `TimeoutSec` 8.0 → 30.0, комментарии обновлены. `tests/DanceLab.Core.Tests/RitualTrackerTests.cs` — времена переведены на константы (HoldSteps/TimeoutSteps), добавлен тест `HoldJustUnderHoldSec_NotCounted_AtHoldSec_Counted` (3,9 c — не засчитан, 4,0 c — засчитан), тест заморозки дополнен проверкой кадра 152/30.
- Проверено: сборка решения 0/0; тесты ядра до 339/339, после 339/340 (единственный красный — демо-тест вне задачи); Capture 55/55; View 199/199; Voice 8+1 пропуск.
- Не подтверждено / вне задачи: `DemoPassesRitualWithLag` (RitualDemoTests.cs:103) падает с новыми константами — демо-хореография RitualLeader.cs (ключи 1.0..4.7, позы по 1.2 c) и RitualDemo.cs (LagSec 0.3) держит позы короче 4 c; файлы не мои, править нельзя. Окно (tools/player_trial, ритуал на тике, регрессия `--regress pregame`) — времена правит следующая задача окна, по брифу не трогал. В спеке `trial-pre-game.md` в блоке контракта `TimeoutSec` всё ещё 8.0 — по правилу задачи число там должен записать ПМ (спеки мне править запрещено).

## Итог

(заполняется в конце)
