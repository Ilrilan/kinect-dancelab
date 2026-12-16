# T84 — отчёт критика (второй контур, 2026-12-16)

Итог: подтверждено 14 из 14, дефектов 0.

Числа независимых прогонов:
- `dotnet build DanceLab.sln`: предупреждений 0, ошибок 0.
- `dotnet test tests/DanceLab.Core.Tests`: пройдено 146, не пройдено 0.
- Регрессия `player_trial --ui game --regress pregame --seq gLO_sBM_cAll_d14_mLO5_ch01 --no-sensor`: exit 0; лог `data/preview/trial-regress-pregame.log` после последнего «regress pregame: старт» (строка 1262, 16:04:27): RESULT: PASS, ASSERT 74 (все с PASS), FAIL 0.

По пунктам:

1. подтверждено — src/DanceLab.Core/Gestures/GestureLeader.cs:37-38: `public const double TurnRad = Math.PI / 4;` сразу после ShowPeriodSec (:35), док-комментарий «Поворот наставника от зрителя: три четверти, правым боком (S81, T84; решение владельца 2026-12-15)».
2. подтверждено — GestureLeader.cs:84, единственный return в PoseAt: `new CanonicalFrame(tSec, bones.ToArray(), valid, 0.0, 0.0, 0.0, 0.0, 0.0, RootHeightM, Math.PI + TurnRad)`; численно 3.92699…; по диффу остальные аргументы конструктора не менялись.
3. подтверждено — GestureLeader.cs:160 Point: `Dir((PointLateralRad * Math.Sin(2.0 * Math.PI * tSec / PointPeriodSec)) - TurnRad, ArmUpRad)`; :163 Dwell: `Dir(0.05 - TurnRad, ArmUpRad)`; ветка default (:165-168) в диффе не менялась — `(-sin, -cos, 0.0)`.
4. подтверждено — независимый расчёт по CanonicalFrame.cs:109-134 (lean=0, roll=0, HeadingRad=π+π/4): Left=(−0.70711, 0, 0.70711), Forward=(−0.70711, 0, −0.70711); взгляд к зрителю −Forward.Z = 0.70711; правое плечо (−Left).Z = −0.70711, то есть к зрителю правый бок; перевод Left*X + Up*Y + Forward*Z для руки: Point минимум за весь период 0.96518, Dwell 0.9975 — обе ≥ 0.9. Те же числа дала проверка тестом в моём прогоне (п. 6, 8).
5. подтверждено — доки GestureLeader.cs:24-27 (три четверти, правым боком, рука −TurnRad в системе торса), :153, :159, :172. Grep «лицом к зрителю|стоит лицом» по src, tools/player_trial, tests — единственные попадания RitualLeader.cs:11,59 (другой призрак, ритуальный лидер, взгляд π там корректен). В соседних файлах GestureDemo.cs, Gesture.cs, TutorialSpeaker.cs, PreGameChrome.cs, GestureController.cs упоминания наставника без старых формулировок.
6. подтверждено — tests/DanceLab.Core.Tests/GestureTests.cs:275 Leader_PoseAt_BonesUnitValidAndHeadingThreeQuarter (все шаги, 3.92699 ± 0.00001, кости единичные и валидные), :296 Leader_Point_RightArmTowardViewer (Point и Dwell, uArmR/lArmR, мир через TorsoFrame, −world.Z ≥ 0.9), :314 Leader_BodyTurnedThreeQuarters_RightSideToViewer (два литерала 0.70711 ± 0.0001). Старого Leader_PoseAt_BonesUnitValidAndHeadingPi нет — в диффе переименован. Числа буквальные (:281, :320, :323), не вычислены из TurnRad.
7. подтверждено — мой прогон `dotnet build DanceLab.sln`: «Предупреждений: 0, Ошибок: 0».
8. подтверждено — мой прогон `dotnet test tests/DanceLab.Core.Tests`: «не пройдено 0, пройдено 146, всего 146» (было 145; в диффе ровно один новый тест).
9. подтверждено — мой прогон регрессии: exit 0; в логе после последнего старта (строка 1262) 83 строки: RESULT: PASS, строк с ASSERT 74, все PASS, FAIL 0.
10. подтверждено — все четыре снимка существуют, дата изменения 16.12.2026: tutorial-point.png 15:56:19, tutorial-dwell.png 15:56:55, tutorial-nod.png 15:57:31, tutorial-shake.png 15:58:14 (окно 15:56–15:58). Содержимое не смотрел (по правилам — снимки смотрит ПМ).
11. подтверждено (с оговоркой) — specs/player/trial-gesture-menu.md: дословная цитата «Наставника разверни на 3/4» (стр. 7); S81 дополнена три четвертями (стр. 31); в контракте TurnRad и правило PoseAt: взгляд π + TurnRad, рука в системе торса −TurnRad (стр. 141, 160); T84 в списке задач не отмечена (стр. 269 «- [ ] T84 …»); текст спеки коду не противоречит. Оговорка: имена трёх тестов в спеке не поименованы — список тестов (стр. 171) содержит их ожидания с точными числами (3.92699 ± 0.00001; 0.70711 и −0.70711 ± 0.0001; ≥ 0.9); стиль списка одинаковый для всех тестов спеки (ожидания, не имена методов).
12. подтверждено — knowledge/status/reports/T84-leader-turn.md: A–F отмечены все; числа совпали с моими прогонами: сборка 0/0, тесты 146/146, регрессия PASS 74/0, снимки 95884/99528/94538/90301 Б (совпало байт в байт с ls), 15:56–15:58.
13. подтверждено — `git status --short` до создания моего отчёта: ровно 4 строки (M specs/player/trial-gesture-menu.md, M src/DanceLab.Core/Gestures/GestureLeader.cs, M tests/DanceLab.Core.Tests/GestureTests.cs, ?? knowledge/status/reports/T84-leader-turn.md); data/ вне гита — .gitignore:24 «data/», проверено `git check-ignore` по обоим файлам.
14. подтверждено — все три диффа просмотрены целиком (46 вставок, 13 удалений): отладочной печати, заглушек и закомментированного кода нет; док-комментарии TurnRad, PoseAt, RightArmDir, Dir соответствуют коду.

Полный прогон: dotnet build DanceLab.sln — 0 предупреждений / 0 ошибок; dotnet test tests/DanceLab.Core.Tests — 146 пройдено / 0 не пройдено; player_trial --regress pregame --no-sensor — RESULT: PASS, 74/74 ASSERT PASS, 0 FAIL.

Прогресс по времени: проверки выполнены одним проходом (сборка 10 с, тесты 2 с, регрессия 18 с, остальное — чтение кода и расчёты); отдельные 10-минутные отметки не потребовались.
