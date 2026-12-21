# Критик, партия 27: первая волна выносов из AttemptFeature.cs — T111f8r (FinalCardTexts), T111f8q (HudTexts), T111f8p (семь контрактов)

Коммиты основной ветки: 9497588 (T111f8r — тексты итоговой карточки), ced5f8c (T111f8q — тексты показа), 37cc67b (T111f8p — семь контрактов по одному файлу). Копия критика `C:\work\dancelab-wt\crit27` на 37cc67b; чек-лист ведущего — 24 пункта, задание лежало файлом `.pm/task.md` в копии критика.

Прогоны с окном у ведущего (основная папка): прогон 79 на 37cc67b — duo 124, ui 189, catalog 40, pregame 724 — отказов 0; строка flow 145, расхождений 0; сборка 0/0; тесты Core 581 (579 и 2 пропуска), View 730, Capture 57, Voice 10 (9 и 1 пропуск).

Разбор замечаний ведущим (21.12.2026, 22:50 мск). Замечаний к коду нет: все 24 пункта подтверждены, независимый прогон критика совпал с ожиданием (сборка 0/0; Core 581 — 579 и 2 пропуска; View 730; Capture 57; Voice 10 — 9 и 1 пропуск; не пройдено 0). Неточность одна — формулировка чек-листа ведущего в пункте 2: в перенесённом теле Duo три отличия, а не одно (строка чтения игрока стала параметром; строка `var isGame = uiMode == UiMode.Game;` осталась в фиче; добавлен возврат кортежа) — с дизайном задачи согласуется и исполнителем задокументирована. Файлы трёх задач — 16 уникальных (`AttemptFeature.cs` входит в три диффа). Отчёты исполнителей против факта — расхождений нет; отклонения от ожиданий заданий (73 строки кода вместо «около 60» в T111f8r; 1154 вместо «около 920» в T111f8p — ошибка инвентаризации ведущего, считавшей физические строки; округление зума 1,26 → 1,3, а не 1,2, как было в примере задания T111f8q) исполнителями задокументированы сами. Порядок вычисления в T111f8q (главное место задачи) критик проверил по коду: `HudTexts.LegLine` — только чтение; `SceneFeature.FloorHudLine` — выбор по источнику пола без записей; `IAttemptHost.SpeedFactor` — чтение поля окна.

## Отчёт критика, партия 27 — T111f8r, T111f8q, T111f8p, копия C:\work\dancelab-wt\crit27 на 37cc67b

## Подтверждено

1 — `git diff --numstat cce5911 9497588`: ровно 4 файла — 58/0, 6/57, 97/0, 128/0; посторонних нет
3 — показ в фиче без изменений: SetFinalCard (AF 9497588:1451), SetFinalCardVisible:1452, ветка isGame&&score==null с двумя ShowFinal:1453–1460, finalShown:1462; DuoCore 1486–1490; var isGame в обоих (1448, 1484); в диффе ровно 2 хунка, оба в этих методах
4 — UserBody.cs:33,35 — `public double CoverageSum;` / `public int CoverageCount;`; MainWindow.Play.cs:128–129,142–143 — чистые проходы; вызов Solo с накопителями вне guard оценки (AF:1449), ветка score==null их не читает
5 — 8 `[Fact]`, Theory/STA/Reflection 0; StubAttemptDuoRun — AttemptFeatureTests.cs:271 (в r-диффе старых тестов нет)
6 — count.cjs: AF 1311→1260, FinalCardTexts 73, FinalCardTextsTests 99
7 — 9 файлов; AF 0/368 (добавленных строк 0, using не убирался — grep `^+` = 0); 7 интерфейсов + отчёт 93/0
8 — cmp 7 блоков (XML-коммент → закрывающая скобка): missing=0 extra=0 у всех семи; `internal interface` сохранён
9 — AF_p.diff additions=0; шапка класса на месте (AF_head.cs:23–30, прямо перед `internal sealed class AttemptFeature`)
10 — usings каждого файла сверены по типам: все используются (в т.ч. DanceLab.Core.Flow в IAttemptHost нужен для `Stage` — src/DanceLab.Core/Flow/Screens.cs:8); сборка 0 предупреждений
11 — AF@37cc67b 1048 (до 1205); интерфейсы 56/64/24/10/8/16/12; все ≤200
12 — ровно 5 файлов; AttemptFeatureTests: 3 хунка, все внутри StubAttemptView; добавлены TimeArgs, ScoreArgs, LastSpeed, LastZoom, ZoomValueValue; SetTime/SetScore/SetSpeed/SetZoom пишут поля, строки Calls прежние; ZoomValue `=> ZoomValueValue`
13 — cmp (старое 809–846 против ShowHud 23–56): missing=5, extra=1 — ровно 4 удалённые строки (floorLine, seen, legLine, score) и условие `if (opts.NoSensor || session == null)` → `if (sensorOff)`; SetPauseHud с теми же шестью аргументами (HudTexts.cs:48 = старое 838); тексты и форматы «0», «0.00», mm\:ss прежние
14 — cmp: SetTime/SetPlaying/SetPaused/SetZoom без изменений; отличия только hasScore и SetSpeed(speed)
15 — cmp: отличия только `if (sensorOff || !seen)` и `calibration`; строки «нога: калибрую N с» / «нога: X.XX м, готово» прежние
16 — AF@ced5f8c: UpdateHud 809–812, UpdateGameChrome 823–840 (охрана, duration, var score, ShowChrome с `!opts.NoSensor && session != null && score != null`), LegHudLine 844–845 — как заявлено; в диффе 2 хунка, additions=6 строк
17 — чистота: HudTexts.LegLine (HudTexts.cs:77–106) — только чтение; SceneFeature.cs:257–268 — switch по floorSource без записей; MainWindow.cs:947 `private double speedFactor = 1.0;`, MainWindow.Play.cs:238 `=> speedFactor`; seen — чтение lastUserSeen (AF:810)
18 — 13 `[Fact]`, окна/STA/Reflection 0; покрыты все пункты списка (без сенсора, «не вижу» с пустой и непустой ногой, «поза: —»/«поза: NN%», Бегущий, ShowChrome все шесть вызовов с округлением зума, LegLine 4 случая)
19 — AF@ced5f8c 1205; HudTexts 75; HudTextsTests 145; ≤150
20 — build: ошибок 0, предупреждений 0 (EXIT=0); test: Core 581 = 579 + 2 skip; View 730; Capture 57; Voice 10 = 9 + 1 skip; не пройдено 0 — совпадает с ожиданием ведущего
21 — AF@HEAD 1048; в Attempt/ ровно 12 файлов (3 прежних + 7 контрактов + FinalCardTexts + HudTexts); максимум 117 (BodyCalibration), все ≤200
22 — 16 уникальных файлов трёх задач (18 с повтором AttemptFeature в трёх диффах): все CRLF, UTF-8 без BOM, конец файла с переводом строки (eolcheck: OK × 16)
23 — расхождений нет: 1260/73/99 (r), 56/64/24/10/8/16/12 и «157 код-строк» (p: 1205−1048=157), 75/145/631 (q) — совпали с моими подсчётами; View 717+13=730 сходится с HEAD; отклонения от ожиданий брифов (73 vs ~60; 1154 vs ~920; зум 1,26→1,3) исполнителями задокументированы сами

## Неверно или неточно

2 — Solo: missing=0 extra=0, слово в слово — подтверждено. Duo — «единственное отличие» неверно: фактических отличий три. Кроме заявленного `var run = duoPlayers[i];` → `var run = runs[i];`, из диапазона 1511–1536 выпала строка `var isGame = uiMode == UiMode.Game;` (старое 1512, в FinalCardTexts.Duo отсутствует) и добавлен `return (columns, duration);` (.pm/snap/FCT_r.cs:94). Это согласуется с дизайном (isGame осталась во фиче, см. п. 3) и задокументировано самим исполнителем в отчёте r (строки 9 и 28), но формулировка чек-листа «единственное отличие» не соответствует действительности.

## Пропущено

24 — не проверял, данные ведущего.

Полный прогон: `dotnet build DanceLab.sln -v q -nologo -p:NuitrackNet=...` — 0 ошибок, 0 предупреждений; `dotnet test DanceLab.sln --no-build -p:NuitrackNet=...` — Core 579+2 skip / 581, View 730/730, Capture 57/57, Voice 9+1 skip / 10, не пройдено 0.
