# T111f8o: чистые правила слоя ввода — в ядро с тестами, расчёт зон проверок — из окна в Regression

## Ход работы

### 22:06 — старт
Прочитаны спека (specs/player/trial-architecture.md, задача T111f8 и перечень MainWindow.Input.cs), все точки вызова пяти функций и типы ядра (Zone, GestureTargetsMath, SlotView, FlowStep, Targets). Базовые строки кода: MainWindow.Input 734, Targets 35, CatalogRegression 713, PreGameRegression 3078, DuoRegression 1093, TargetsTests 39, NoButtonTests 274. Других обращений к пяти именам в src/ tools/ tests/ нет. Эквивалентов AfterColon/Number в Targets.cs до задачи не было — добавлены без дублей (FlowMachine делит цель по двоеточию своим внутренним кодом, публичного эквивалента нет).

### 22:13 — перенос сделан, проверки зелёные
Созданы src/DanceLab.Core/Gestures/ScreenFit.cs (Fits), src/DanceLab.Core/Play/DuoGestureBody.cs (IdFor), tools/player_trial/Input/ConfirmSources.cs (Suffix), tools/player_trial/Regression/ScreenZones.cs (Build, размеры — параметры); в Targets.cs добавлены AfterColon и Number. Из окна удалены пять методов с XML-комментариями, обращения заменены в окне, в CatalogRegression, PreGameRegression, DuoRegression и NoButtonTests. Добавлены тесты: ScreenFitTests (5 фактов), DuoGestureBodyTests (3 факта), TargetsTests +4 факта. Сборка решения: ошибок 0, предупреждений 0. Тесты решения одним вызовом: Core 581 (579 пройдено, 2 штатных пропуска, не пройдено 0), Capture 57 (0 не пройдено), View 694 (0 не пройдено), Voice 10 (9 пройдено, 1 штатный пропуск, 0 не пройдено). Сверка тел скриптом против git show HEAD — см. Итог. Все новые файлы и отчёт переведены на CRLF.

## Итог

### Изменения по файлам (строки кода без комментариев и пустых строк, до → после)

| файл | до | после |
| --- | --- | --- |
| tools/player_trial/MainWindow.Input.cs | 734 | 647 (удалены пять методов, −87 строк кода) |
| src/DanceLab.Core/Flow/Targets.cs | 35 | 43 (+AfterColon, +Number; предел 100) |
| src/DanceLab.Core/Gestures/ScreenFit.cs | новый | 23 |
| src/DanceLab.Core/Play/DuoGestureBody.cs | новый | 20 |
| tools/player_trial/Input/ConfirmSources.cs | новый | 16 |
| tools/player_trial/Regression/ScreenZones.cs | новый | 48 |
| tools/player_trial/Regression/CatalogRegression.cs | 713 | 713 (замены в тех же строках) |
| tools/player_trial/Regression/PreGameRegression.cs | 3078 | 3078 (замены в тех же строках) |
| tools/player_trial/Regression/DuoRegression.cs | 1093 | 1093 (замены в тех же строках) |
| tests/DanceLab.Core.Tests/ScreenFitTests.cs | новый | 54 |
| tests/DanceLab.Core.Tests/DuoGestureBodyTests.cs | новый | 40 |
| tests/DanceLab.Core.Tests/TargetsTests.cs | 39 | 79 (+4 факта) |
| tests/DanceLab.View.Tests/NoButtonTests.cs | 274 | 274 (только замена обращений) |

Новые файлы — не больше 150 строк кода. Файлы .csproj не менялись: новые файлы вошли в сборку по маске (подтверждено сборкой и числом тестов: Core 569 + 12 новых = 581).

### Бывшая функция — где теперь — кто зовёт

| была (MainWindow.Input.cs) | стала | кто зовёт |
| --- | --- | --- |
| ScreenFits | ScreenFit.Fits — src/DanceLab.Core/Gestures/ScreenFit.cs | окно UpdateGestures (2), CatalogRegression (3), PreGameRegression AssertScreenFits (1) |
| GestureBodyIdForDuo | DuoGestureBody.IdFor — src/DanceLab.Core/Play/DuoGestureBody.cs | окно NearestPoseForGestures (1), DuoRegression (9) |
| AfterColon | Targets.AfterColon — src/DanceLab.Core/Flow/Targets.cs | окно RegisterFlowActions: SwitchAngle (1); внутри Targets.Number |
| ActionNumber | Targets.Number — src/DanceLab.Core/Flow/Targets.cs | окно RegisterFlowActions: PauseSecondView, PauseViewsCount, StopPosePause (3) |
| ConfirmSourceSuffix | ConfirmSources.Suffix — tools/player_trial/Input/ConfirmSources.cs | окно OnGestureActivated (1), NoButtonTests (5) |
| BuildScreenZones | ScreenZones.Build — tools/player_trial/Regression/ScreenZones.cs | только регрессии: CatalogRegression (1), PreGameRegression (3, строки 97, 132, 2411); размеры окна — параметры width/height |

### Сверка тел (скрипт против git show HEAD, строки кода без комментариев)

| перенос | строк сверено | отличий | неожиданных |
| --- | --- | --- | --- |
| ScreenFits → ScreenFit.Fits | 16 | 1 — сигнатура (private → public, имя) | 0 |
| GestureBodyIdForDuo → DuoGestureBody.IdFor | 13 | 1 — сигнатура | 0 |
| AfterColon → Targets.AfterColon | 4 | 1 — видимость (private → public) | 0 |
| ActionNumber → Targets.Number | 4 | 1 — сигнатура | 0 |
| ConfirmSourceSuffix → ConfirmSources.Suffix | 10 | 1 — сигнатура (internal → public) | 0 |
| BuildScreenZones → ScreenZones.Build | 40 | 3 — сигнатура и две строки shell.ActualWidth/shell.ActualHeight → width/height | 0 |

Всего 87 строк кода, 8 отличий — все ожидаемые (имена, видимость, параметры). Вызов AfterColon внутри Number остался прямым (оба метода теперь в классе Targets). XML-комментарии перенесены с телами.

### Тесты

- ScreenFitTests.cs — 5 фактов: пустой список — истина; целей больше MaxTargets — ложь; зона шапки не считается (сжатая шапка не мешает, та же сжатая зона в основном поле мешает); сжатая зона основного поля — ложь; нормальные зоны основного поля — истина.
- DuoGestureBodyTests.cs — 3 факта: оба места заняты — тело левого; левое пусто — тело правого; оба пусты и пустой список — null.
- TargetsTests.cs — +4 факта: «Camera:c03» → «c03»; «PauseCamera:c03» → «c03»; «PauseViewsCount:2» → 2; «PauseSecond:12» → 12.
- NoButtonTests.ConfirmSourceSuffix_BySource — обращения заменены на ConfirmSources.Suffix, число тестов не изменилось.

### Сборка и тесты (копия, ключ -p:NuitrackNet из основной папки)

- dotnet build DanceLab.sln: успешно, ошибок 0, предупреждений 0.
- dotnet test DanceLab.sln (один вызов):
  - Core: не пройдено 0, пройдено 579, пропущено 2 (штатные владельческие фикстуры), всего 581 = 569 + 12 новых;
  - Capture: не пройдено 0, пройдено 57, всего 57;
  - View: не пройдено 0, пройдено 694, всего 694;
  - Voice: не пройдено 0, пройдено 9, пропущено 1 (штатный пропуск), всего 10.
- GhostCanvasRootTests не падал — повтор не потребовался.
- Регрессии с окном не запускались (их гоняет ведущий в основной папке).

### Отступления от проекта и остаточные вхождения имён

- Отступлений от проекта нет. В Temporary-план уложился: 647 строк кода окна против ожидания «около 647», Core 581 факта против «около 581».
- Остаточные вхождения старых имён (не вызовы): локальная функция AssertScreenFits в PreGameRegression (объявление и 26 вызовов) — собственное имя проверки «экран помещается», существовало до задачи, переименование в список файлов задачи не входит; комментарий PreGameRegression «ScreenFits обязан быть истинным» и комментарии-истории в шапках новых файлов (правило разрешает комментарии об истории); имя теста ConfirmSourceSuffix_BySource в NoButtonTests — имя теста, не вызов (в этом файле разрешены только замены обращений).
- Не подтвердил: поведение в живом окне и регрессиях с окном — не проверялось по условию задачи (запускать игру и регрессии запрещено); компенсировано сборкой, 1339 зелёными тестами решения (579 + 57 + 694 + 9) и пословной сверкой перенесённых тел.

## Поправки ведущего (первый контур, 22:18 мск)

- В пункте «Не подтвердил» было «1330 зелёными тестами» — это сумма без голосового проекта (579 + 57 + 694); всего зелёных 1339 (579 + 57 + 694 + 9). В отчёте исправлено.
- Отчёт был записан с концами строк LF; перед вливом переведён на CRLF (код проекта — CRLF).
- Сверка ведущего удалённых строк кода окна с новыми файлами: из 95 удалённых строк кода 16 не совпали дословно — шесть подписей переносимых методов (в том числе BuildScreenZones), восемь замен обращений в самом окне на новые места и две строки с размерами окна (стали параметрами width и height); тела совпали полностью. Замены обращений в трёх файлах регрессий и в NoButtonTests сверены по диффу: каждая — то же выражение с новым именем.
- 22:32, второй контур (критик партии 26, critic-night26.md): в `DuoRegression.cs` замен обращений 9, а не 6 (в диффе 9 удалённых и 9 добавленных строк); в таблице выше исправлено. Прогоны с окном в основной папке: 78 — duo 124, ui 189, catalog 40, pregame 724 без отказов, расхождений 0.
