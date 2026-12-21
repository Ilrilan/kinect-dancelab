# T111f8i. Сущность «калибровка тела»: чистый тип BodyCalibration в папке области

## Ход работы

- 16:50 — отчётный файл создан; копия на dabf091, чистая. Прочитаны спека trial-architecture (T111f8i), S61 (trial-pre-game.md), код: AttemptFeature.cs (IAttemptBody, пересылки, ResetBodyCalibration 759-783, CollectCalibration 787-861, Median 865-877, StepUserBody 699-740, LegHudLine 961-990), MainWindow.cs (UserBody 899-939, мёртвые пересылки 1013-1027), MainWindow.Play.cs (AttemptBodyForward 107-134), AttemptFeatureTests.cs (заглушка StubAttemptBody 225-248, шапка).
- 16:55 — проверка читателей мёртвых пересылок окна (13 имён): в MainWindow.cs вне строк 1013-1027 читателей нет; по всем MainWindow*.cs частям и остальному player_trial — нет (единственное совпадение `calibrated` — локальная переменная в PreGameChrome.SceneParams.cs:504, не связь). Удалять можно.
- 16:55 — создан tools/player_trial/Attempt/BodyCalibration.cs.
- 17:00 — правки: AttemptFeature.cs (IAttemptBody — 13 членов заменены Calibration; удалены 13 пересылок и CalibrationSeconds; StepUserBody, ResetBodyCalibration, LegHudLine; CollectCalibration и Median удалены), MainWindow.cs (UserBody — одно поле Calibration; удалены 13 мёртвых пересылок), MainWindow.Play.cs (AttemptBodyForward — один член), AttemptFeatureTests.cs (заглушка и шапка). Три правки `done.Value` — nullable-структура не разворачивается проверкой != null (CS1061, отклонение по требованию кода).
- 17:05 — сборка решения: 0 ошибок, 0 предупреждений. Тесты решения одним вызовом: View 609 (8 новых BodyCalibrationTests), Core 513+2 skip, Capture 57, Voice 9+1 skip — 0 отказов; GhostCanvasRootTests прошёл с первого раза.
- 17:05 — CRLF: у всех шести файлов кода и отчётного файла bareLF=0, loneCR=0 (новые файлы Write создал с LF, переведены скриптом .pm/eol_fix.cjs).
- 17:06 — сверка тел с исходным коммитом dabf091 (HEAD ушёл вперёд чекпойнтом ведущего 5085b54, поэтому в сверке коммит указан явно): Collect до фиксации 50/50 строк — 0 расхождений (из них 3 разрешённых `return;` → `return null;`), хвост фиксации 13/13 — 0, Median 12/12 — 0 (слово в слово), Reset 7/7 — 0 (после замен имён буферов/членов), ветка призрака 8/8 — 0 (единственная описанная разница — условие с добавкой `done != null &&`).
- 17:06 — числа строк кода (свой скрипт .pm/code_lines.cjs) перепроверены арифметикой диффа (.pm/diff_check.cjs): AttemptFeature 1305→1205 (дифф +18/−118 = −100), MainWindow 1214→1189 (+1/−26 = −25), MainWindow.Play 192→180 (+1/−13 = −12), AttemptFeatureTests 615→603 (+1/−13 = −12) — дельты диффа совпали с разностью абсолютных чисел.
- 17:06 — финальная сборка на файлах с CRLF: 0/0; финальный прогон тестов одним вызовом: View 609, Core 513 (2 skip), Capture 57, Voice 9 (1 skip) — 0 отказов.

## Итог

### Состав BodyCalibration (tools/player_trial/Attempt/BodyCalibration.cs, 163 строки всего, 117 кода без комментариев и пустых)
- `CalibrationResult` — readonly-структура: поля `LegM` (бедро + голень), `UpperArm`, `LowerArm` (0, если руки не выучились), `Bones`; конструктор вместо инициализатора (как StartGateTick).
- `BodyCalibration` — sealed-класс: константа `CalibrationSeconds = 5.0` (T18); свойства `Calibrated`, `CalibStart`, `Bones` (медианы длин), `LegM` (метры); приватное состояние `lastCalibUs` (старт −1) и восемь буферов длин `armLU/armLL/armRU/armRL/legLU/legLL/legRU/legRL`; методы `Reset()`, `Collect(длины, время кадра, сейчас) → CalibrationResult?`, статический `Median(List, List)`.

### Отступления от эскиза брифа (по требованию кода)
- В открытой поверхности типа (все члены `internal`) дополнительно к эскизу открыты `CalibStart` и `CalibrationSeconds` — их читает оставшаяся во фиче HUD-строка ноги (бриф сам велит LegHudLine читать CalibStart; без константы «калибрую N с» не ограничить сверху).
- `done.Value` в трёх строках ветки призрака и в тестах: `CalibrationResult?` — nullable-структура, доступ к членам без `.Value` не компилируется (CS1061, эскиз брифа предполагал ссылочный тип).
- `DateTime.UtcNow` в теле `Collect` был не в двух, а в трёх местах (старт окна, проверка окна, перезапуск вырожденного окна) — все три заменены параметром `nowUtc`.

### Что осталось во фиче (применение результата и пол — не калибровка тела)
- `StepUserBody`: вызов `body.Calibration.Collect(...)` и сразу за ним прежняя ветка призрака (GhostLengths.FromLeg по LegM, руки при >0, `game.SetGhostLengths` — тот же порядок относительно CollectFloorSample и `Canonicalizer.ToCanonical`); выбор ноги через `body.Calibration.Calibrated`/`LegM`; канонизация с `body.Calibration.Bones`.
- `ResetBodyCalibration`: первая строка `soloBody.Calibration.Reset();` + сброс пола слово в слово (rawFloorY под lock, буферы лодыжек, ankleReady, ankleFloorYm, lastFloorSampleUs, floorSource, floorYm, возврат пропорций призрака от track.LegLengthM).
- `LegHudLine`: читает `soloBody.Calibration` (CalibStart, Calibrated, LegM) и `BodyCalibration.CalibrationSeconds`; тексты строк прежние.
- Удалены из фичи: `CollectCalibration`, `Median`, константа `CalibrationSeconds`, 13 пересылок к личному состоянию (8 буферов, lastCalibUs, calibStart, calibrated, userBones, userLegM — все четыре оставшиеся проверены поиском: читателей нет, удалены по правилу брифа), тринадцать членов `IAttemptBody` заменены одним `BodyCalibration Calibration { get; }`.

### Что удалено из окна
- `MainWindow.UserBody`: 13 полей калибровки заменены одним `public readonly BodyCalibration Calibration = new BodyCalibration();`; `PlayerRun` (наследует UserBody) правок не потребовал.
- `MainWindow.cs` (главный файл): удалены 13 мёртвых пересылок (строки 1013-1027 у dabf091: calArmLU…calLegRL, calibStart, lastCalibUs, calibrated, userBones, userLegM); перед удалением каждая проверена поиском по tools/player_trial — читателей вне самих строк нет (совпадение `calibrated` в PreGameChrome.SceneParams.cs — локальная переменная, не связь).
- `MainWindow.Play.cs` `AttemptBodyForward`: 13 членов заменены одним `public BodyCalibration Calibration => body.Calibration;`.

### Тесты
- Новый `tests/DanceLab.View.Tests/BodyCalibrationTests.cs` (208 строк всего, 149 кода), без окна и без STA, 8 фактов: Reset очищает и следующий сбор заново (LegM 0.70, не 0.75 от старых буферов); до окна результата нет, длины копятся (медиана 0.40 по трём кадрам, не 0.50); кадр с тем же deviceTimeUs не копится (медиана 0.60, не 0.70); после окна — LegM = бедро + голень, словарь из четырёх конечностей, Calibrated; руки не выучились — в словаре только ноги (2), в результате 0; вырожденное окно — результата нет, сбор перезапущен (кадр через секунду не закрывает окно); после готовности Collect пуст и ничего не меняет (Assert.Same словаря); Median — нечётное, чётное, пустые списки.
- `AttemptFeatureTests.cs`: заглушка StubAttemptBody теряет 13 членов и получает `public BodyCalibration Calibration { get; } = new BodyCalibration();` (факты, читавшие калибровку заглушки, не читали её — правок фактов не потребовалось); шапка файла приведена в соответствие (CollectCalibration и Median убраны из списка непроверяемых, указан BodyCalibrationTests).

### Проверки (все в копии C:\work\dancelab-wt\calib1)
- Сборка: `dotnet build ... DanceLab.sln` — 0 ошибок, 0 предупреждений (дважды: до и после перевода новых файлов в CRLF).
- Тесты: `dotnet test ... DanceLab.sln` одним вызовом — DanceLab.View.Tests 609 пройдено / 0 не пройдено (8 новых), DanceLab.Core.Tests 513 / 0 (2 пропущено — файлы владельца), DanceLab.Capture.Tests 57 / 0, DanceLab.Voice.Tests 9 / 0 (1 пропущен). Известный неустойчивый GhostCanvasRootTests.Anchor_FirstUserFrame_ThenRootFollowsMovement прошёл в обоих прогонах с первого раза.
- CRLF: все шесть файлов кода — bareLF=0, loneCR=0.
- Сверка тел перенесённых методов против dabf091: 90 сравненных строк (50+13+12+7+8), вне описанных замен 0 расхождений.
- Числа строк кода перепроверены диффом: расхождений между разностью абсолютных чисел и (+добавленные/−удалённые) нет.
- Регрессии с окном не запускались.

### Не подтвердил / проблемы
- Ничего незакрытого. Замечание вне задачи: во время работы ведущий сделал чекпойнт-коммит 5085b54 в этой копии (фиксация статусов), поэтому сверка шла от явного коммита dabf091 — состояния на момент выдачи задачи; git-операций я не выполнял.

Поправка ведущего проекта (21.12.2026, 17:11 мск, первый контур): исправлены два числа физических строк (в файлах 163 и 208, было 164 и 209), неточность «public-поверхности» (члены типа `internal`) и опечатка «бри». Сверка ведущим по диффу против dabf091: тело сбора, медиана, сброс и ветка призрака перенесены без отличий, кроме описанных замен имён и одного параметра времени вместо трёх чтений часов; числа строк кода совпали (1305 → 1205, 1214 → 1189, 192 → 180, 615 → 603; новые файлы 117 и 149); читателей удалённых имён в трёх правленых файлах 0.

Уточнение по замечанию критика партии 13 (21.12.2026, 17:36 мск): в строке хода работы о сверке тел «Collect до фиксации 50/50» счёт ведётся по строкам с пустыми (непустых 43); «8/8» призрака — восемь совпавших строк из девяти (девятая — условие с добавкой `done != null &&`, описанная выше). Существо сверки подтверждено критиком механически.
