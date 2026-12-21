# Критик, партия 26: чистые правила слоя ввода вынесены из окна (T111f8o)

Копия `C:\work\dancelab-wt\crit26` на 8e9558b (задача — коммит 8e9558b, «до» 8d1860d). Чек-лист ведущего — 12 пунктов.

Прогоны с окном у ведущего (основная папка): прогон 78 на коде 8e9558b — duo 124, ui 189, catalog 40, pregame 724 — отказов 0; строка flow 145, расхождений 0; сборка 0/0; тесты Core 581 (579 и 2 пропуска), View 709, Capture 57, Voice 10 (9 и 1 пропуск). Прогон 77 прерван остановкой сессии: duo 124, catalog 40, pregame 724 без отказов, ui прерван.

Разбор замечаний ведущим (21.12.2026, 22:32 мск). Замечаний к коду нет: пункты 1–3, 5–10 подтверждены, независимый прогон критика совпал с ожиданием (сборка 0/0; Core 581 — 579 и 2 пропуска; View 709; Capture 57; Voice 10 — 9 и 1 пропуск; не пройдено 0). Неточности — в числах ведущего и исполнителя, не в коде: в `DuoRegression.cs` замен обращений 9, а не 6 (в чек-листе ведущего, пункт 4, и в отчёте исполнителя); в отчёте исполнителя число исправлено. Постоянные пропуски названы критиком: PointingRayTests (запись владельца) и SceneHeightTests (фикстура владельца) в ядре, Fixtures_RecognizedAsTheirPhrases в голосовом проекте. Происшествие: ведущий удалил копию критика во время его работы (при остановке сессии 22:23); критик воссоздал копию клоном из основной папки на 8e9558b (основная папка читалась) и закончил проверку; измерения пунктов 1–8, 10, 11 сделаны до удаления и воспроизводимы из git. Урок ведущему: перед удалением слитых копий убеждаться, что в них не работает критик (в реестре исполнителей критиков нет).

## Отчёт критика, партия 26 — T111f8o, копия C:\work\dancelab-wt\crit26 на 8e9558b

## Подтверждено

1: подтверждено — `git diff --numstat 8d1860d 8e9558b`: ровно 14 файлов, сумма 452/157; каждый файл совпал (85/0 отчёт, 16/0 Targets, 36/0 ScreenFit, 30/0 DuoGestureBody, 50/0 DuoGestureBodyTests, 71/0 ScreenFitTests, 48/0 TargetsTests, 5/5 NoButtonTests, 24/0 ConfirmSources, 8/135 MainWindow.Input, 4/4 Catalog, 9/9 Duo, 4/4 PreGame, 62/0 ScreenZones); `.csproj` и прочих файлов нет.
2: подтверждено — скрипт-сверка тел против `git show 8d1860d:...MainWindow.Input.cs`: тела 17/14/3/3/9/44 строк, отличий 0, кроме ровно двух строк в ScreenZones.cs:47-48 (`shell.ActualWidth/ActualHeight` → `width, height`); XML-комментарии перенесены (в ConfirmSources.cs:9-10 одна строка адаптирована «внутренний помощник» → «класс», в Targets.cs:78-79 и 86-87 добавлена пометка «T111f8o: слово в слово» — в комментариях, не в телах).
3: подтверждено — мой подсчёт: удалённых строк кода окна 95 (сырых 135); дословно не встретились ровно 16: 6 подписей + 8 замен обращений в окне + 2 строки `shell.ActualWidth/ActualHeight` (список совпал построчно).
5: подтверждено — по всему src/tools/tests: `GestureBodyIdForDuo(`, `BuildScreenZones(`, `ActionNumber(`, `ConfirmSourceSuffix(` = 0; `ScreenFits(` = 27 — все внутри AssertScreenFits (27 и до задачи) + комментарий PreGameRegression.cs:114; шапки-истории новых файлов; `AfterColon(` — 3 как `Targets.AfterColon(` + 2 внутри самого Targets.cs:80,90 (определение и вызов из Number, дословное тело); имя теста NoButtonTests.cs:54.
6: подтверждено — скрипт по правилу строк кода: 23/20/43(до 35)/16/48/647(до 734)/54/40/79(до 39)/274(без изм.)/713/3078/1093; новые файлы максимум 54.
7: подтверждено — ScreenFitTests 5 фактов, DuoGestureBodyTests 3; TargetsTests 7 = 3 прежних (имена сохранены) + 4 новых (AfterColon c03 ×2, Number 2 и 12); отражений (BindingFlags/GetField/GetMethod/GetProperty/Activator) в двух новых файлах 0; других тестовых файлов в диффе нет.
8: подтверждено — ScreenFit: DanceLab.Core/Gestures, только `using System.Collections.Generic`, Zone и GestureTargetsMath в том же namespace; DuoGestureBody: Core/Play, SlotView из PlayerSlots.cs:37 (DanceLab.Core.Play); Targets: Core/Flow; ConfirmSources: tools/player_trial/Input, без using; ScreenZones: Regression, зовут только CatalogRegression (стр. 165) и PreGameRegression (97, 132, 2411), в MainWindow*.cs обращений 0; `System.Windows` в четырёх файлах ядра = 0.
9: подтверждено — независимый прогон в копии: `dotnet build` — Ошибок 0, Предупреждений 0 (exit 0); `dotnet test --no-build` — exit 0: Core 581 = 579 пройдено + 2 пропуска (PointingRayTests.OwnerRecording…, SceneHeightTests.OwnerFixture…), View 709, Capture 57, Voice 10 = 9 + 1 пропуск (Fixtures_RecognizedAsTheirPhrases); не пройдено 0 — совпало с ожиданием ведущего.
10: подтверждено — все 14 файлов: без BOM, ни одного голого LF (сплошь CRLF), файл кончается CRLF, валидный UTF-8.

## Неверно или неточно

4: частично неверно — DuoRegression.cs замен 9, а не 6: в диффе 9 удалённых и 9 добавленных строк, каждая с одним вызовом (grep -o по файлу: старое имя 9, новое 9). Остальное пункта верно: окно 8 (ScreenFit.Fits — MainWindow.Input.cs:149,155 в UpdateGestures; DuoGestureBody.IdFor — :360 в NearestPoseForGestures; Targets.AfterColon — :565, Targets.Number — :568,573,576 в RegisterFlowActions; ConfirmSources.Suffix — :611 в OnGestureActivated); Catalog 1+3; PreGame 3+1; NoButtonTests 5.
11: расхождение — в отчёте (knowledge/status/reports/T111f8o-input-pure-rules.md, таблица «кто зовёт») «DuoRegression (6)», фактически 9. Остальные числа отчёта сходятся с фактическими (734→647, −87 = 95−8 замен, 35→43, 23/20/16/48, 54/40/79, 274, 713/3078/1093, строки 97/132/2411, Core 581 = 569+12, поправка «1339 = 579+57+694+9» внесена; «View 694» — база копии исполнителя, в основной ветке мой прогон дал 709 — как и указано в поправке ведущего).

## Пропущено

12: не проверял, данные ведущего (прогон 77 на 8e9558b ведущего: сборка 0/0, Core 581, View 709, Capture 57, Voice 10, duo 124 без отказов — из коммита bc7831a).

Полный прогон: `dotnet build DanceLab.sln -p:NuitrackNet=...` (0 ошибок / 0 предупреждений), `dotnet test DanceLab.sln --no-build` — Core 581 (579 пройдено / 2 пропуска / 0 не пройдено), View 709 (0 не пройдено), Capture 57 (0 не пройдено), Voice 10 (9 пройдено / 1 пропуск / 0 не пройдено).

Вне чек-листа, одна строка: исходная копия `C:\work\dancelab-wt\crit26` была удалена извне во время задачи (после завершения моего первого прогона сборки); я воссоздал её `git clone` из `C:\work\dancelab` (исходный репозиторий только читался) на detached 8e9558b — измерения пунктов 1-8, 10, 11 сделаны в исходной копии до удаления и воспроизводимы из git, прогон пункта 9 выполнен в воссозданной копии.
