# T111f8s: заглушки тестов фичи попытки — в отдельные файлы

## Ход работы

- 07:00 — задача начата: читаю `tests/DanceLab.View.Tests/AttemptFeatureTests.cs` (795 строк), планирую вынос 11 заглушек в 4 новых файлов.
- 07:05 — определены пространства имён всех типов заглушек: интерфейсы IAttempt* и I*Actions, Options, UiMode, PlayerSession, GhostLengths, RecordEntry, BodyCalibration — PlayerTrial; TrialScore/TrialScorer/TrialParams/TrialComparison, CanonicalFrame/Track, StopPose* — DanceLab.Core.Canonical; Stage — DanceLab.Core.Flow; TuningSettings — DanceLab.Core.Settings; FloorSource — DanceLab.Capture; ReconstructedPose — DanceLab.Core.Reconstruction; PlayerPicker — DanceLab.Core.Play; FrameFollower/CamTrack — DanceLab.View (видны без using через окружающее пространство DanceLab.View.Tests). Directory.Build.props: TreatWarningsAsErrors=true.
- 07:08 — снимок оригинала в `.pm/original_AttemptFeatureTests.cs`; скрипт `.pm/split_stubs.cjs` вынес сегменты (вид 84, узел 123, тело 36, действия 70 строк) в 4 новых файла, AttemptFeatureTests.cs теперь 479 строк; границы сегментов проверены якорями по содержимому.
- 07:10 — сборка решения: ошибок 0, предупреждений 0.
- 07:11 — тесты решения одним вызовом: не пройдено 0, числа прежние; скрипт-сверка выноса пройдена без ошибок.

## Итог

Сделано (копия af4, коммит 85da8d1, git не тронут):

- `tests/DanceLab.View.Tests/StubAttemptView.cs` — новый файл: класс `StubAttemptView` целиком, с его комментариями.
- `tests/DanceLab.View.Tests/StubAttemptHost.cs` — новый файл: класс `StubAttemptHost` целиком.
- `tests/DanceLab.View.Tests/AttemptBodyStubs.cs` — новый файл: `StubAttemptBody`, `StubAttemptDuoRun`, `StubAttemptClock` в прежнем порядке.
- `tests/DanceLab.View.Tests/AttemptActionsStubs.cs` — новый файл: `StubAttemptCard`, `StubAttemptMedia`, `StubAttemptHistory`, `StubAttemptLogin`, `StubAttemptViews`, `StubAttemptScene` в прежнем порядке.
- Каждый новый файл: шапка-комментарий `// T111f8s (T111f8, specs/player/trial-architecture.md): заглушки тестов фичи попытки — вынесены из AttemptFeatureTests.cs слово в слово.`, пустая строка, только нужные using, пустая строка, `namespace DanceLab.View.Tests`, затем текст заглушек слово в слово.
- `tests/DanceLab.View.Tests/AttemptFeatureTests.cs` — заглушки и их комментарии удалены; класс фактов, 22 факта, помощники и порядок не тронуты; все 15 using сохранены (компилятор предупреждений не даёт — убирать ничего не потребовалось).

Таблица «файл — строки кода» (код = непустые строки, кроме чисто-комментарных):

| Файл | всего строк | код | из них текст заглушек |
|---|---|---|---|
| AttemptFeatureTests.cs (до) | 795 | 631 | — |
| AttemptFeatureTests.cs (после) | 479 | 363 | — |
| StubAttemptView.cs | 95 | 89 | 81 |
| StubAttemptHost.cs | 139 | 122 | 109 |
| AttemptBodyStubs.cs | 44 | 30 | 25 |
| AttemptActionsStubs.cs | 80 | 60 | 53 |

Все файлы не больше 200 строк. Ожидания: вид — около 85 (89, текст 81), узел — около 120 (122, текст 109), AttemptBodyStubs — меньше 60 (30), AttemptActionsStubs — код 60 (текст заглушек 53 — меньше 60; ровно 60 получается только с болванкой файла: 4 using + namespace + 2 скобки).

Числа сборки и тестов:

- Сборка `dotnet build C:/work/dancelab-wt/af4/DanceLab.sln -v q -nologo -p:NuitrackNet=...` — ошибок 0, предупреждений 0.
- Тесты `dotnet test C:/work/dancelab-wt/af4/DanceLab.sln -p:NuitrackNet=...` одним вызовом, код возврата 0: View.Tests — не пройдено 0, пройдено 730, всего 730; Core.Tests — не пройдено 0, пройдено 579, пропущено 2, всего 581; Capture.Tests — не пройдено 0, пройдено 57, всего 57; Voice.Tests — не пройдено 0, пройдено 9, пропущено 1, всего 10. Числа прежние (View 730, Core 581, Capture 57, Voice 10).

Результат сверки (скрипт `.pm/verify_split.cjs` против снимка оригинала):

- Слово в слово: тело каждого нового файла равно своему сегменту оригинала построчно, расхождений 0 (тела 84/123/36/70 строк).
- Удалённые строки заглушек (код и комментарии, без отступов): 265 строк, отсутствующих в новых файлах — 0, лишних (кроме шапок, using, namespace, скобок и пустых строк) — 0.
- Имена фактов до и после: по 22, списки равны.
- Шапка-комментарий оригинала, класс `AttemptFeatureTests` и 15 using сохранены.
- Все новые и изменённые файлы — CRLF, UTF-8 без BOM (проверено побайтово).

## Поправки ведущего (после второго контура, критик партии 28, 07:33 мск)

- Уточнение к числу выше: по правилу счёта чек-листа (только строки кода, без комментариев и пустых строк) удалено 268 строк кода, и все 268 найдены в новых файлах, добавленных строк в `AttemptFeatureTests.cs` 0; число 265 дали счётчики исполнителя по другой методике. Перенос подтверждён обоими счётчиками и критиком.
