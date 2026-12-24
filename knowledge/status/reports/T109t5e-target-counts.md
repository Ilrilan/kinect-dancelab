# T109t5e: регрессия проверяет число целей жеста после входа через предыдущий экран

## Ход работы

- Начало: читаю файлы задачи по строкам из брифа.
- PreGameUiChecks.cs: AssertScreenFits получила третий необязательный аргумент int? expectedTargets; при заданном значении после Fits проверяется число целей, текст «{label}: целей N, ожидалось M». Существующие вызовы не тронуты.
- CatalogBrowseRegression.cs: локальный uiChecks (PreGameUiChecks на общем checks); две проверки после входа на «Ракурсы эталона» из «Ракурса»: 5 при одном ракурсе (после утверждения «один ракурс выбран») и 6 при двух (после утверждения «Два ракурса»).
- PreGameProfileEditorRegression.cs: проверка после «Изменить» открывает экран правки. Число 7, рамочные 7 (брифовое число). Первая попытка ставила 6 с отводом «без сенсора кнопка «Перезаписать мерки» выключена»: это была ошибка исполнителя, в регрессии вход идёт через демо-ритуал и флаг сенсора включён; исправлено после прогона с окном (см. раздел «Правка после прогона с окном»).
- UiRegression.cs: локальные RegressionChecks и PreGameUiChecks на том же журнале, обёртка AssertScreenFits сливает отказы помощника в список отказа прогона; две проверки «показ закончен» с 5 целями: после «Остановить показ» и после конца показа по позе остановки.
- «Проверка сцены»: без изменений, вход не через кнопку предыдущего экрана (без сенсора живой вход не открывается, комментарий PreGameSceneCheckRegression 228-232), числа уже проверены (PreGameLoginRegression 4, PreGameSceneCheckRegression 5, 5).
- Комментарии тестов: LayoutFitsSceneCheckTests «целей три» -> «целей четыре»; LayoutFitsViewsTests «целей пять с шапкой» -> «целей жеста шесть (шапка и три кнопки)».
- Сборка 0 Warning(s), 0 Error(s); тесты: Core 597 (595 прошло, 2 пропуска, 0 отказов), Capture 57, View 899, Voice 9 и 1 пропуск; eolchk: files 6, problems 0.

## Итог

### Сделал

- tools/player_trial/Regression/PreGameUiChecks.cs: AssertScreenFits(string label, bool assert = true, int? expectedTargets = null); когда expectedTargets задан, после проверки Fits идёт проверка targets.Count == expectedTargets с текстом «{label}: целей N, ожидалось M». Существующие вызовы не менялись; комментарий помощника дополнен строкой про expectedTargets (T109t5e).
- tools/player_trial/Regression/CatalogBrowseRegression.cs: вход на «Ракурсы эталона» из «Ракурса» теперь проверяет число целей: 5 при одном ракурсе (после утверждения об открытии экрана с одним выбранным ракурсом) и 6 при двух (после утверждения «Два ракурса», видна «Второй ›»). Числа из тестов рамки LayoutFitsViewsTests (TotalCount 5 и 6).
- tools/player_trial/Regression/PreGameProfileEditorRegression.cs: после входа кнопкой «Изменить» проверка числа целей; поставил 7 (брифовое число). Первая версия с 6 и отводом про выключенную кнопку была ошибкой исполнителя, исправлена после прогона с окном.
- tools/player_trial/Regression/UiRegression.cs: после «Остановить показ» и после конца показа по позе остановки проверки «показ закончен» на 5 целей (число из LayoutFitsPreviewTests). Помощник подключён через локальные RegressionChecks + PreGameUiChecks на журнале прогона ui, отказы сливаются в список отказа, чтобы FAIL падением завершал прогон.
- tests/DanceLab.View.Tests/LayoutFitsSceneCheckTests.cs: комментарий «целей три» исправлен на «целей четыре» (проверка Assert.Equal(4, TotalCount) не менялась).
- tests/DanceLab.View.Tests/LayoutFitsViewsTests.cs: комментарий «целей пять с шапкой» исправлен на «целей жеста шесть (шапка и три кнопки)» (проверка Assert.Equal(6, TotalCount) не менялась).

### Прогнал

- dotnet build DanceLab.sln -v q -nologo -p:NuitrackNet=... : 0 Warning(s), 0 Error(s).
- dotnet test DanceLab.sln --no-build -p:NuitrackNet=... : Voice 9 прошло, 1 пропуск; Core 597 всего (595 прошло, 2 пропуска, 0 отказов); Capture 57; View 899; строк Failed нет.
- node .pm/tools/eolchk.cjs .pm/files.txt: files 6, problems 0 (CRLF сохранены).
- Концы строк отчёта LF, проверено file: UTF-8 text.

### Не подтвердил / проблемы

- Брифовое «7 целей» было верным; отвод с числом 6 был ошибкой исполнителя, исправленной после прогона с окном. Регрессия pregame входит через демо-ритуал: tools/player_trial/Features/LoginFeature.cs:164 (ShowLogin зовёт SetSensor(ritualDemo || session != null)), а Regression/PreGameProfileEditorRegression.cs:48 и 73 ставит RitualDemoForChecks = true, и сброс флага после второго ShowLogin флаг сенсора в виде не трогает; «Перезаписать мерки» доступна, целей семь.
- Проверить фактические числа целей прогоном с окном из копии нельзя (регрессии с окном идут только в основной папке, их сделает ведущий); числа взяты из тестов рамки с проверкой правил сборщика целей по коду.
- Поблизости от правленых комментариев остались два, не названные в брифе и не правленные: LayoutFitsSceneCheckTests.cs (тест OverTolerance) «целей жеста четыре» при проверке 5; LayoutFitsViewsTests.cs (тест OneView) «целей четыре с шапкой» при проверке 5.

## Правка после прогона с окном (24.12.2026)

Начал: правка числа 6 на 7
- Прогон 130 в основной папке, сценарий pregame, 24.12.2026: один отказ «ASSERT «изменение профиля»: целей 7, ожидалось 6: FAIL (целей=7, ожидалось=6)»; остальные 728 проверок сценария прошли, остальные пять сценариев без отказов.
- Причина: отвод числа 7 был неверен. Вход в регрессии идёт через демо-ритуал: tools/player_trial/Features/LoginFeature.cs:164 (ShowLogin зовёт SetSensor(ritualDemo || session != null)); Regression/PreGameProfileEditorRegression.cs:48 и 73 ставит RitualDemoForChecks = true, и сброс флага после второго ShowLogin флаг сенсора в виде не трогает. Кнопка «Перезаписать мерки» доступна, целей семь, брифовое число 7 верно.
- Поправлено в коде: tools/player_trial/Regression/PreGameProfileEditorRegression.cs:87-89, expectedTargets: 6 заменено на 7, комментарий переписан. Три места этого отчёта с числом 6 исправлены. Прогон с окном делает ведущий в основной папке.

