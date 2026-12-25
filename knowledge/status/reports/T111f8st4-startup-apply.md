# T111f8st4: вынос ApplyStartup в WindowStartup (часть окна «запуск», шаг 4)

Дата: 2026-12-25
Копия: C:/work/dancelab-wt/st4-apply

## Ход работы

- Создан отчёт.
- Фактический размер исходника: MainWindow.Startup.cs = 299 строк кода (locfile.cjs).

## Инвентарь части «запуск» (до правки)

| Кусок | Код, строки | Решение |
|---|---|---|
| ApplyStartup (аргументы старта) | 40-211, 172 строки кода | вынос в Startup/WindowStartup.cs, в окне переходник одной строкой |
| OnTick + TickCore (порядок тика окна) | 214-306 | остаётся: читает около сорока членов окна |
| LoadCamRoot | 309-333 | остаётся |
| переходники часов (SceneDt, RestartDiag, ClockSeconds, GuardRestartClock) | 336-349 | остаётся, тела в TrackClock (T111f8st3) |
| поля части и поверхность ITrackClockHost | 351-411 | остаётся |

Зависимости ApplyStartup: StartupPlan, StartupProfiles, StartupLoginShots/StartupRecordShots/StartupDuoShots/StartupProfileShots, ShotBeams, ShotDrivers, RecordCatalog, StatsTable, SceneStore, StopPoseDemo, PreGameScreen, UiMode, члены окна. Имя WindowStartup уникально (grep по tools/src/tests: 0 вхождений), тестов на player_trial нет. GetMethod("ApplyStartup") поиском не найден, имя метода сохранено.

## Что сделано

- Создан `tools/player_trial/Startup/WindowStartup.cs`: internal static class, метод `internal static async Task Apply(MainWindow window)`, тело ApplyStartup слово в слово, `this` -> `window`, статические члены окна через `MainWindow.` (RepoRoot, DuoDemoProfiles, AppMode).
- В окне: `private async Task ApplyStartup() => WindowStartup.Apply(this);`, док-комментарий прежний с добавкой «Тело в WindowStartup (T111f8st4)». OnTick, TickCore, LoadCamRoot, переходники часов, поля и ITrackClockHost не тронуты.
- Открыты internal (13, по одному Edit на строку, пометка `// internal: WindowStartup (T111f8st4)`): MainWindow.cs: scenePath, mode, enum AppMode; MainWindow.Duo.cs: DuoDemoProfiles (static); MainWindow.Capture.cs: StartAsync, wantRunning; Regression/PreGameRegression.cs: RunPreGameRegression; Regression/CatalogRegression.cs: RunCatalogRegression; Regression/DuoRegression.cs: RunDuoRegression; Regression/UiRegression.cs: RunUiRegression; Regression/MusicRegression.cs: RunMusicRegression. Методы регрессий объявлены в файлах Regression/*.cs, это те же части partial class MainWindow (не файлы MainWindow*.cs по имени), отметка здесь.
- Предполагавшихся «около 18» закрытых членов оказалось 13: остальные читатели (opts, scene, journal, preGame, catalog, profiles, demoHistory, appliedProfileId, videoOk, stopPoseDemoFrame, shotDrivers, SetStatus, SetUiMode, ShowLogin, StartDuoDemo, LoadRecord, ApplyFullScreen, profilesPath, RepoRoot) уже были internal/public.

## Самопроверки

- dead_fwd2.cjs: в MainWindow.Startup.cs пометок unused нет; в дереве player_trial 2 unused-пересылки в чужом PreGameChrome.Card.cs (MakeStars, FormatDuration): файл задачи не касается, не тронут.
- pairs_norm (wsonly должен быть 0): MainWindow.Startup: wsonly 0 (differs 2, unpaired 169: удалённое тело); MainWindow: wsonly 0 (3 строки); MainWindow.Duo: wsonly 0; MainWindow.Capture: wsonly 0 (2 строки); PreGame/Catalog/Duo/Ui/Music Regression: wsonly 0 (по 1 строке). Всего 9 файлов, все wsonly 0.

## Размеры (строк кода, locfile.cjs)

| Файл | До | После |
|---|---|---|
| MainWindow.Startup.cs | 299 | 170 |
| Startup/WindowStartup.cs (новый) | - | 143 |
| MainWindow.cs | 521 | 521 |
| MainWindow.Duo.cs | 126 | 126 |
| MainWindow.Capture.cs | 189 | 189 |
| Regression/PreGameRegression.cs | 192 | 192 |
| Regression/CatalogRegression.cs | 65 | 65 |
| Regression/DuoRegression.cs | 90 | 90 |
| Regression/UiRegression.cs | 176 | 176 |
| Regression/MusicRegression.cs | 156 | 156 |
| Regression/CaptureRegression.cs | 162 | 162 |
| Regression/MediaRegression.cs | 153 | 153 |

Снятых одной строкой пересылок нет (тело унесено целиком, в окне остался переходник ApplyStartup, он читается из MainWindow.cs:904).

Примечание к 170 строкам MainWindow.Startup.cs: оценка брифа была 125-135; фактически 170, потому что в перенесённом методе из 172 исходных строк около 40 приходилось на комментарии и пустые строки. Оставшееся - то, что бриф велел не трогать: OnTick и TickCore (порядок тика), LoadCamRoot, переходники часов, поля и ITrackClockHost. Лимит 200 строк кода соблюдён; вопрос «необходимо ли?» по остатку: TickCore сам по себе около 75 строк кода и по брифу остаётся в окне.

## Проверка в копии

Первый прогон: Voice 22 (1 пропуск) Passed, Core 1085 (2 пропуска) Passed, Capture 93 Passed, View не собрался - мои ошибки: два члена (RunCaptureRegression, RunMediaRegression) не были открыты на первом проходе, и строка-переходник из брифа `private async Task ApplyStartup() => ...` дала CS1998/CS4014 (пустой async, предупреждения считаются ошибками). Исправлено: члены открыты, переходник без async.

Второй прогон (финальный, copy_check.sh st4-apply st4): build exit 0, test exit 0.
- Passed! Core 1085, Skipped 2 (было 1085/2 - совпадает)
- Passed! Voice 22, Skipped 1 (было 22/1 - совпадает)
- Passed! Capture 93, Skipped 0 (было 93 - совпадает)
- Passed! View 2449, Skipped 0 (число фактов прежнее, новых нет)
Сборка без ошибок и предупреждений, отказов 0.

pairs_norm после исправлений: MainWindow.Startup wsonly 0, CaptureRegression wsonly 0, MediaRegression wsonly 0 (плюс прежние 9 файлов, все wsonly 0).

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка st4): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2449 (2369 фактов и 80 строк проверок с данными; новых фактов нет), отказов 0.
- `WindowStartup.cs` прочитан целиком и сверен построчно со старым телом `ApplyStartup` (старый файл читался ранее в этой сессии): комментарии и код те же, изменения только обращения `window.`, передача `window` вместо `this` в четырёх типах снимков и `ShotBeams`, статические члены окна через `MainWindow` (`RepoRoot`, `DuoDemoProfiles`, `AppMode`).
- Сверка строк (split_norm.cjs): 12 строк старого файла, которых нет в новых, это заголовок метода и те самые строки со статическими членами окна и `window`. Сверка отступов (pairs_norm.cjs) по 11 файлам: 0 пар, изменившихся только пробелами; в десяти файлах правки только сменой модификатора в 13 строках.
- Отступление исполнителя принято: переходник без `async` (`private Task ApplyStartup() => WindowStartup.Apply(this);`), потому что пустой асинхронный метод даёт предупреждение, а предупреждения считаются ошибками. Ожидание ведущего 125-135 строк кода было занижено (в теле около 40 строк комментариев и пустых): факт 170, в норме.
- Размер нового файла в норме: 143 строки кода.
- `TickCore`, `OnTick`, `LoadCamRoot` и часы трека остались в окне сознательно: порядок тика читает около сорока членов окна, вынос не даёт выигрыша.
- Расход: один исполнитель, 55 вызовов, около 1,27 миллиона токенов.
