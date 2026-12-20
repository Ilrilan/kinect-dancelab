# T110af критик: второй контур

## Ход проверки

- 19:18 — задание прочитано; отчёт создан; проверяю окружение (копия, логи), затем запуск сборки.
- 19:20 — код пунктов 1-6 прочитан; сборка 0/0; тесты: Core 435+1 пропуск, Capture 55, View 301, Voice 10 (9+1); перехожу к журналам регрессий.
- 19:22 — журналы: pregame последний прогон RESULT: PASS, 646 PASS (645 assert + итоговая строка), 0 FAIL; все 26 шагов PASS; числа 0.1211/0.0744/0.1372/16.7/0.1665 найдены. duo 124/0, ui 177/0, оба RESULT: PASS. Снимки не пустые. scene.json mtime 18:53:37 раньше старта последнего прогона 21:13:35. Коммиты: 7, файлы только в src/DanceLab.Core, tests, tools/player_trial. Читаю спеку.

## Итог

1. подтверждено — PointingRay.cs:15,18 (0.10/0.033), 28-39 (Eye: fwd<1e-6 → (0;0;-1), side<1e-6 → без сдвига), 46-64 (Tip: HandTip→Hand→Wrist, Invalid пропускается, null); тесты PointingRayTests.cs:38-62 (числа, допуск 0.001), 71-122, 141-168 (≤3px), 304-354 (SkippableFact 0.100/0.070/0.150); прогон: тест прошёл, фикс в копии нет — SKIP.
2. подтверждено — GestureTracker.cs:91-127 (шесть свойств), 135-150 (переходные), 578,583 (rawTip/rawOrigin), 532-533,881-889 (Directed и выбор руки по плечу и запястью); RaySmoother.cs:92,191,403; GestureMath.cs:41 (FromScreen(…, origin)); GestureDemo.cs:59 (Eye по PointingRay), 75 (PointAt shiftXM=0.0).
3. подтверждено — SceneStore.cs:23 (v2), 110-116+150,159-161 (v1: Screen null/NaN/null, для current и версий), 95-105+45-49 (без formatVersion/чужая версия → Empty), 326 (пишет 2); тесты SceneTests.cs:525,569,595 (три новых), 451-470 (noVersion и version 99 → Empty).
4. подтверждено — PreGameChrome.cs:360-390 (enum), 5667+5785-5789 (Place/Points без полосы, HeadAnswer (null,null)), 1668,1677-1683, 6451-6460 (0.03 SemiBold/0.026/0.026), 6804-6820 (ResolveStatusText), 1534-1536 (счётчик Collapsed), 547-549 (три строки), 218 («Рука: наведите на кнопку»); MainWindow.cs:8984 (SetSceneSetupHint(string.Empty)).
5. подтверждено — MainWindow.cs:674,724,728,732,735,739,742; старые имена: 0 вхождений во всех tools/player_trial/*.cs; 8448-8468, 8473-8487, 8492-8500 (0.40/-0.40/0.30), 8504-8512 (0.30/-0.30/0.40), 8344-8365 (??=, null, ≥1.0 → заметка+BeginSceneSetupPoints), 8768-8800 (первый центр без зоны; иначе Reset/кольцо 0/«Вернитесь…»/return), 8858-8990 (8861 нач. sceneSetupActing; 8892-8896 Retry; 8922-8942 центр; 8948-8954 Center→Left→Right; 8960-8969 Done; 8974-8977 «Поправка внесена…»+пауза; 8981-8989 AccuracyLow), 8744-8748 (round++ и Place(Center)), 8637-8648 (RestartSceneSetup), 1855-1869+8543-8548 (FreeNod: Input затем <1.5 → выход).
6. подтверждено — 8360-8363, 8831-8836, 8863-8868, 2072-2078 (Diagonal/Ready без места), Program.cs:455 (scene-setup-place в PreGameShotStates).
7. подтверждено — сборка: Ошибок 0, Предупреждений 0; тесты: Core 435+1 SKIP (SolverConverges, нет data в копии — штатно), Capture 55, View 301, Voice 9+1 SKIP; LayoutBandSceneTests.cs:345,382,445.
8. подтверждено — последняя строка RESULT: PASS; после предпоследней RESULT: 646 строк с PASS (645 assert + последняя RESULT), 0 FAIL; все 26 шагов по одной строке с PASS; числа 0.1211, 0.0744, 0.1372, «Точность низка (16.7 см)», 0.1665 в последнем прогоне есть.
9. подтверждено — duo: последняя строка RESULT: PASS, 124 PASS (123 assert + RESULT), 0 FAIL; ui: RESULT: PASS, 177 PASS (176 assert + RESULT), 0 FAIL.
10. подтверждено — снимки 103202 / 88623 / 96646 байт, не открывал.
11. подтверждено — scene.json mtime 2026-12-20 18:53:37 +0500; старт последнего прогона 21:13:35 («regress pregame: старт») — файл раньше, содержимое не читал.
12. подтверждено — git show --stat 2a8dd58,039409d,75f861e,7d49370,ed6bfff,1574fa9,ee99717 (7 коммитов): файлов вне src/DanceLab.Core/, tests/, tools/player_trial/ нет.
13. неверно (частично) — расхождения спеки с кодом: (а) Contract «Окно» (стр.142) обещает состояние снимка scene-setup-result — в коде 0 вхождений, есть scene-setup-done (Program.cs:455, T110ac/S126); (б) «Ядро и окно: прочее» (стр.147) — «ошибка центра меньше 0,05 метра» после неточного+точного кругов: в регрессии для этого случая assert < 0,20 м (факт 0,1372 м), а 0,05 в коде только для точных показов (MainWindow.cs:15811). Остальные обещания Contract соответствуют коду (пункты 1-6).

Полный прогон: dotnet build (0 ошибок, 0 предупреждений, 8.2 c) + dotnet test (Core 435+1 пропуск, Capture 55, View 301, Voice 9+1 пропуск; 0 упавших) — pass.
