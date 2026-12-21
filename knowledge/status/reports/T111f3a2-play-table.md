# T111f3a этап 2: строки ступени Play в таблице переходов ядра

Запущен: 17:34 MSK

## Ход работы

- 17:34 создан отчётный файл; читаю спеку, машинные списки и текущий код ядра.
- 17:40 прочитаны спека, rows74, rows118, PlayerFlow.*.cs, PlaySteps, Targets, FlowMachine, FlowModel, тесты FlowTests/FlowMachineTargetsTests/FlowEdgeTests/MainWindowFlowWiringTests/NoButtonTests, RegisterFlowActions окна.
- 17:40 расхождение брифа с rows74: в группировке файлов брифом не упомянут шаг Playing (7 описаний) и у Prepare брифом 4 при 5 в списке (4+5+4+6+5+18+25=67 < 75); решение: Playing кладу в PlayerFlow.PlayStart.cs, отступление опишу в отчёте.
- 17:40 пишу в .pm проверочный скрипт разворота rows74 в канонический вид и сверки с rows118.
- 17:43 проверочный скрипт: rows74 разворачивается ровно в 118 строк rows118, 0 расхождений — грамматика токенов подтверждена до кода.
- 17:43 написаны ядро (PlayerFlow.Play.cs переписан, PlayStart/PlayPause/PlayScreens новые), комментарии PlayerFlow.cs и PlaySteps.cs, тесты (PlayTableTests сгенерирован с дословным массивом, FlowTests тест 8, факт 6 в FlowMachineTargetsTests), окно (3 CancelRow).
- 17:43 концы строк всех файлов CRLF; запускаю сборку решения.
- 17:44 сборка: 1-й прогон — 2 ошибки CS1503 (nullable FlowState? после проверки на null в AlsoTo), исправлено через .Value; 2-й прогон — 0 ошибок 0 предупреждений. Запущены тесты решения.
- 17:45 первый прогон тестов: падение — AddRow вызывался по одной строке таблицы, дубли ключей шага (ArgumentException); переструктурировано: один вызов AddRow/AddPauseRow на шаг со всеми клетками; сборка 0/0; тесты перезапущены.
- 17:45 перезапуск тестов идёт; посчитаны строки кода файлов; жду результат.

## Итог

- 17:47 задача выполнена. Сборка решения: 0 ошибок, 0 предупреждений. Тесты решения одним вызовом: DanceLab.Core.Tests 0 не пройдено / 537 пройдено / 2 пропущено (владельческие записи, пропускались и до задачи), DanceLab.Capture.Tests 0 / 57, DanceLab.View.Tests 0 / 609; GhostCanvasRootTests не падал. Новые тесты в листинге присутствуют (4 факта PlayTableTests + 1 факт FlowMachineTargetsTests).
- Перенос: 75 описаний rows74 (32 PlayStart + 18 PlayPause + 25 PlayScreens), разворот ровно в 118 строк ядра; проверочная цепочка: .pm/check_rows.mjs rows74→118 канонических строк, 0 расхождений с rows118-cs.txt; тест PlayStepRows_MatchContract сверяет таблицу с 118 дословными строками — зелёный, расхождений 0.
- Отступление: шаг Playing (7 описаний) брифом в группировке файлов не назван (24+18+25=67 из 75; у Prepare брифом 4 при 5 в списке) — положен в PlayerFlow.PlayStart.cs в порядке rows74.
- PlayTableTests.cs превышает лимит 150 строк кода (234) — 118 дословных строк и 4 заполнителя предписаны брифом дословно; логика тестов 112 строк.
- 17:52 первый контур: по замечанию ведущего массивы Expected (118 строк дословно) и TargetViews перенесены из PlayTableTests.cs в новый tests/DanceLab.Core.Tests/PlayTableContract.cs (internal static class PlayTableContract); в тесте остались только логика и ссылки PlayTableContract.Expected / PlayTableContract.TargetViews; шапка-комментарий теста обновлена.
- 17:52 строки кода: PlayTableContract.cs — 135 (118 дословных строк контракта), PlayTableTests.cs — 106 (было 234). Сборка решения 0 ошибок 0 предупреждений; тесты решения запущены.
- 17:53 прогон после разноса: сборка 0 ошибок 0 предупреждений; тесты решения одним вызовом: Core.Tests 0/537 (2 пропущено — владельческие фикстуры), Capture.Tests 0/57, View.Tests 0/609; GhostCanvasRootTests не падал. Правка первого контура завершена.

Поправка ведущего проекта (21.12.2026, 17:54 мск, первый контур): перенос сверен независимым скриптом ведущего — разбор описаний трёх файлов строк, развёртка суффиксов и сверка с машинным списком контракта: 118 строк из 118, расхождений 0; буквальный список теста — 118 строк на месте. Числа строк кода совпали: PlayerFlow.Play.cs 124, PlayerFlow.PlayStart.cs 48, PlayerFlow.PlayPause.cs 30, PlayerFlow.PlayScreens.cs 37, PlayerFlow.cs 85 (код без изменений), PlayTableTests.cs 106, PlayTableContract.cs 135, FlowMachineTargetsTests.cs 146. Отступление о шаге Playing принято: группировка файлов в брифе ведущего была неполной.
