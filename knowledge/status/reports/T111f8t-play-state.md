# T111f8t: держатель состояния хода PlayState

## Ход работы

07:04 — Задача начата. Прочитан бриф, осмотрены `tools/player_trial/Features/AttemptFeature.cs`
(строки 66–76, 141–144), стиль файлов `Attempt/`, тестовый проект
`tests/DanceLab.View.Tests` (InternalsVisibleTo на DanceLab.View.Tests уже есть).

07:08 — Создан `tools/player_trial/Attempt/PlayState.cs`: internal sealed class с двенадцатью
свойствами. В `AttemptFeature.cs` три правки: пять флагов (66–70) и три флага (74–76) стали
свойствами-пересылками к держателю, в блоке «состояние области» добавлено поле
`private readonly PlayState state = new PlayState();` и четыре пересылки (finalDurationSec,
lastUserSeen, livePose01, livePoseValid) с прежними комментариями. Пересылки к узлу
(mediaOk, media2Ok, videoOk) не тронуты.

07:10 — Создан тест `tests/DanceLab.View.Tests/PlayStateTests.cs`: дефолты (false, 0, null),
запись/чтение каждого свойства, независимость двух экземпляров.

07:12 — Проверки скриптом (.pm/t111f8t_checks.cjs): все 4 файла CRLF, UTF-8 без BOM,
конечный перевод строки; LOC: AttemptFeature.cs 1048 → 1049 (ожидалось 1049), PlayState.cs 19,
PlayStateTests.cs 78 (лимит 80). Пункт 4: поиск `ref <имя>` / `out <имя>` / `nameof(<имя>)`
по всем файлам .cs/.ts/.js/.xaml в tools/ и tests/ для всех двенадцати имён — 0 совпадений.

07:13 — Запущена сборка решения (ожидание: ошибок 0, предупреждений 0).

07:15 — Сборка решения: ошибок 0, предупреждений 0 (выход 0, 12 с).

07:20 — Тесты решения одним вызовом: не пройдено 0. DanceLab.Core.Tests — всего 581,
пройдено 579, пропущено 2 (совпало с ожиданием 581); DanceLab.View.Tests — всего 733,
пройдено 733, пропущено 0 (ожидалось 730 + 3 новых = 733); DanceLab.Capture.Tests — всего 57,
пройдено 57; DanceLab.Voice.Tests — всего 10, пройдено 9, пропущено 1. Состав изменённых
файлов по `git status --porcelain` (только чтение) ровно по задаче: 1 изменённый + 3 новых.

## Итог

Сделано: держатель состояния хода PlayState вынесен из фичи; тела методов фичи и все
остальные файлы продукта не менялись, поведение не менялось.

- `tools/player_trial/Attempt/PlayState.cs` — новый: `internal sealed class PlayState`,
  пространство имён `PlayerTrial`, двенадцать открытых свойств чтения и записи
  (Paused, PreviewMode, ResumeCountdown, StopPoseRollback, StartGate, CountdownRemaining,
  FinalShown, PauseMenuOpen, FinalDurationSec, LastUserSeen, LivePose01, LivePoseValid),
  без явных инициализаторов (дефолты false/0/null); `using System;` для `DateTime`;
  комментарий класса про восемь флагов хода и четыре поля показа и этап T111f3c2.
- `tools/player_trial/Features/AttemptFeature.cs` — добавлено поле
  `private readonly PlayState state = new PlayState();` в блоке «состояние области»;
  двенадцать прежних полей стали закрытыми свойствами-пересылками в одну строку
  (`private bool paused { get => state.Paused; set => state.Paused = value; }` и т. д.)
  на прежних местах с прежними комментариями; пересылки к узлу (mediaOk, media2Ok, videoOk)
  и внутренние свойства Paused/PreviewMode/… не тронуты, методы не менялись.
- `tests/DanceLab.View.Tests/PlayStateTests.cs` — новый, без окна, 78 строк кода:
  дефолты всех двенадцати свойств, запись и чтение каждого, независимость двух экземпляров.

Таблица «файл — строки кода» (без комментариев и пустых строк):

| Файл | Строки кода |
| --- | --- |
| tools/player_trial/Features/AttemptFeature.cs | до 1048 → после 1049 (ожидалось 1049) |
| tools/player_trial/Attempt/PlayState.cs | 19 (в брифе «около 25») |
| tests/DanceLab.View.Tests/PlayStateTests.cs | 78 (лимит 80) |

Сборка и тесты:

- Сборка решения: `dotnet build C:/work/dancelab-wt/af5/DanceLab.sln -v q -nologo
  -p:NuitrackNet=…` — ошибок 0, предупреждений 0.
- Тесты решения одним вызовом (`dotnet test C:/work/dancelab-wt/af5/DanceLab.sln -p:…`):
  не пройдено 0. Core: всего 581 (579 пройдено, 2 пропущены — владельческие фикстуры),
  View: всего 733 (730 прежних + 3 новых), Capture: всего 57, Voice: всего 10
  (9 пройдено, 1 пропущен). Совпало с ожиданием брифа.
- Концы строк всех новых и изменённых файлов: CRLF, UTF-8 без BOM, файлы заканчиваются
  переводом строки (проверено скриптом .pm/t111f8t_checks.cjs).

Пункт 4 (проверка ref/out/nameof): поиск `ref <имя>` и `out <имя>` и `nameof(<имя>)` по всем
файлам .cs/.ts/.js/.xaml каталогов `tools/` и `tests/` для всех двенадцати имён —
совпадений 0. Подтверждено: ни одно имя не передаётся с ref/out и не читается через nameof.

Не подтвердил: ничего. Все пункты брифа выполнены и подтверждены числами.

