# Критик, партия 13: калибровка тела — чистый тип BodyCalibration в папке области (T111f8i)

Копия `C:\work\dancelab-wt\crit13` на bd0ba09 («до» — dabf091). Чек-лист ведущего проекта — 20 пунктов; отчёт получен в 17:33 мск. Вердикт: заливать можно. Независимый прогон в копии: сборка 0 ошибок и 0 предупреждений; тесты решения одним вызовом — View 609, Capture 57, Core 513 и 2 штатных пропуска, Voice 9 и 1 штатный пропуск (не пройдено 0).

Прогоны с окном у ведущего проекта (основная папка на bd0ba09, прогон 64): ui 189, duo 124, catalog 40 — отказов 0; строки журнала переходов 18, расхождений 0; тесты решения — Core 515, Capture 57, View 609, Voice 10.

Разбор замечаний ведущим проекта (21.12.2026, 17:33 мск):
- замечания к чек-листу ведущего (пункты 1 и 12): число строк отчёта в чек-листе взято до добавления в отчёт поправки ведущего — фактически 52, а не 50; в пункте 12 перечислены семь областей при словах «в шести местах». Числа кода и тестов верны.
- замечание к отчёту исполнителя (пункты 3 и 18): счёт «Collect до фиксации 50/50» — по строкам с пустыми (непустых 43); «8/8» призрака — восемь совпавших строк из девяти. В отчёт исполнителя (`T111f8i-body-calibration.md`) добавлено уточнение с пометкой.

## Отчёт критика, партия 13 — T111f8i, копия C:\work\dancelab-wt\crit13 на bd0ba09

## подтверждено

1: подтверждено — `git diff --stat dabf091 HEAD`: ровно 7 файлов из списка, файлов проектов нет; numstat 6/15, 208/0, 163/0, 30/144, 4/13, 3/34 совпали (поправка одного числа — в «неточно»)
2: подтверждено — C:\work\dancelab-wt\crit13\tools\player_trial\Attempt\BodyCalibration.cs:14-31 (readonly-структура, 4 readonly-поля, конструктор 4 параметров), :37-62 (const 5.0, 4 свойства get+private set, lastCalibUs=-1, 8 readonly-списков), :66,80,149 (Reset/Collect→CalibrationResult?/static Median); usings ровно три (:7-9), namespace PlayerTrial (:11), WPF/видов/окна нет
3: подтверждено — механическая сверка (.pm/compare.cjs, dabf091 против HEAD): pre-median 30/30, medians+degenerate 13/13, хвост 11→12 (единственное добавление — `return new CalibrationResult(thigh + shin, uArm, lArm, dict);`, BodyCalibration.cs:145); все расхождения — только регистр имён (LastCalibUs→lastCalibUs, ArmLU→armLU и т.п.); ветки призрака в Collect нет — она в StepUserBody
4: подтверждено — Median 12/12, mismatches=0 (BodyCalibration.cs:149-161 против dabf091:865-877, слово в слово)
5: подтверждено — reset-head 7/7, mismatches=0 (BodyCalibration.cs:68-74 против dabf091:761-767, порядок тот же)
6: подтверждено — AttemptFeature.cs:747 `soloBody.Calibration.Reset();`, :748-762 слово в слово с dabf091:768-783
7: подтверждено — AttemptFeature.cs:693 вызов с `DateTime.UtcNow`; :694-702 призрак (FromLeg(done.Value.LegM), UpperArm/LowerArm через done.Value с `> 0`, SetGhostLengths); :704 CollectFloorSample; :705-706 нога и ToCanonical с body.Calibration.Bones; порядок прежний (dabf091:717-720)
8: подтверждено — dabf091: три чтения UtcNow в CollectCalibration (795, 820, 832); HEAD: одно в вызове (AttemptFeature.cs:693), в BodyCalibration.cs UtcNow ноль (grep); между вызовом и местами использования других чтений часов нет — значение идёт параметром nowUtc
9: подтверждено — дифф интерфейса: удалены ровно 13 членов, добавлен `BodyCalibration Calibration { get; }` с XML-комментарием (AttemptFeature.cs:324-326); прочие члены не тронуты
10: подтверждено — grep -rnE по tools/, src/, tests/ (без bin, obj, .pm) по CollectCalibration|calArmLU…calLegRL|userBones|userLegM — 0 совпадений
11: подтверждено — AttemptFeature.cs:854-875 (soloBody.Calibration.Calibrated/CalibStart, BodyCalibration.CalibrationSeconds, soloBody.Calibration.LegM); тексты «нога: калибрую … с» (:872) и «нога: … м, готово» (:875) в диффе не менялись
12: подтверждено — diff -U0: 9 хунков, все в перечисленных областях (317 комментарий интерфейса, 322-323 члены, 474 пересылки, 509 константа, 717+719 StepUserBody, 761 ResetBodyCalibration, 786 CollectCalibration+Median, 957-989 LegHudLine); +30/−144 совпадает с numstat; строк вне этих мест нет
13: подтверждено — MainWindow.cs: два хунка: UserBody −19/+3 (13 полей → 2 строки комментария + `public readonly BodyCalibration Calibration = new BodyCalibration();`) и пересылки −15 (строки 1013-1027 dabf091); всего +3/−34; читателей удалённых имён нет (единственное совпадение — локальная переменная `calibrated` в PreGameChrome.SceneParams.cs:504, как и сказано в отчёте)
14: подтверждено — MainWindow.Play.cs: −13/+4 (пустая строка, 2 комментария, `public BodyCalibration Calibration => body.Calibration;`); numstat 4/13
15: подтверждено — BodyCalibrationTests.cs: 8 [Fact], имена совпадают один в один (:61,87,104,119,143,160,181,196), без STA/WPF; арифметика: (а) медиана {0.40,0.40,0.50}×два списка = 0.40, LegM 0.70; (б) 0.90 не копится (BodyCalibration.cs:82), медиана {0.50,0.70} = 0.60, LegM 1.05; (в) перезапуск на 5 с (:125), кадры 6 и 7 с → null, закрытие на 10 с → 0.95; [Fact] в AttemptFeatureTests 22 до и 22 после, дифф — только шапка и StubAttemptBody
16: подтверждено — .pm/codelines.cjs: AttemptFeature 1305→1205, MainWindow 1214→1189, MainWindow.Play 192→180, AttemptFeatureTests 615→603, BodyCalibration 117, BodyCalibrationTests 149 — все шесть совпали
17: подтверждено — .pm/eolcheck.cjs: все шесть файлов loneLF=0, loneCR=0, BOM=no, utf8=ok, endsCRLF=yes
18: подтверждено — 163/208 физических (wc -l), 117/149 кода, 1305→1205, 1214→1189, 192→180, 615→603, тесты как в п.19 — всё совпало; «Поправка ведущего проекта»: 163/208 верно, члены `internal` верно (BodyCalibration.cs:14,37,40,43,46,49,52,66,80,149), замены в телах только описанные верно
19: подтверждено — `dotnet build`: Ошибок 0, Предупреждений 0; `dotnet test`: Core 513 пройдено / 0 не пройдено / 2 пропущено, View 609/0/0, Capture 57/0/0, Voice 9/0/1 — ровно ожидание ведущего
20: не проверял, данные ведущего (прогон 64 на bd0ba09: ui 189, duo 124, catalog 40, отказов 0; строк журнала переходов 18, расхождений 0; тесты Core 515, Capture 57, View 609, Voice 10)

## неверно или неточно

1 (число): отчёт в numstat — фактически 52/0, в чек-листе 50/0 (git diff --numstat dabf091 HEAD; wc -l отчёта = 52)
3 (число, отражено и в отчёте п.18): «50 непустых строк» — это 50 строк с пустыми (новый Collect 82-131); непустых в этой нарезке 43 (30 до медиан, 54/55 весь метод); «13» хвоста — тоже с пустыми (132-144); «8/8» призрака = 8 совпавших строк из 9 (девятая — условие с `done != null &&`, описанная разница). Существо всех сверок подтверждено механически
12 (формулировка): перечислено семь областей при словах «в шести местах»; по существу все хункы в них

## пропущено

Нет.

Полный прогон: dotnet build DanceLab.sln (0 ошибок, 0 предупреждений) + dotnet test DanceLab.sln --no-build (1188 пройдено, 0 не пройдено, 3 пропущено: Core 513+2, View 609, Capture 57, Voice 9+1) — отказов 0.
