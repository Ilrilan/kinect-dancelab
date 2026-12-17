# T105 — строка «Полный танец · <стиль>» на карточке записи переносится, а не обрезается

статус: начато

- Начато: 2026-12-17, 02:57 МСК
- Файл правки: `tools/player_trial/PreGameChrome.cs` (строка над названием на карточке записи, ~1895-1905)
- План: правка переноса строки для `entry.Full` → сборка → тесты → регрессии pregame/catalog → снимки в `data/preview/music/`

## Прогресс

- 03:00 МСК: правка внесена (после `head.Margin = ...` условный блок `if (entry.Full)` с
  `head.TextWrapping = TextWrapping.Wrap;`, комментарий про T105; margin снизу 6 сохранён,
  связки не тронуты). Запущена сборка `dotnet build DanceLab.sln`.
- 03:00 МСК: сборка — 0 ошибок, 0 предупреждений.
- 03:00 МСК: `dotnet test DanceLab.sln` — 259/259 (151 Core + 56 View + 45 Capture + 7 Voice), 0 не пройдено.
- 03:02 МСК: регрессия pregame (seq gLO_sBM_cAll_d14_mLO5_ch01) — блок от 04:59:18 локального
  времени: 83 ASSERT PASS + RESULT: PASS, 0 FAIL (лог `data/preview/trial-regress-pregame.log`).
- 03:04 МСК: регрессия catalog — блок от 05:00:31 локального: 17 ASSERT PASS + RESULT: PASS,
  0 FAIL (лог `data/preview/trial-regress-catalog.log`).
- 03:05 МСК: делаю три снимка в `data/preview/music/` (по одному окну за раз).
- 03:06 МСК: снимки сделаны, все три файла на месте (EXIT=0 у каждого запуска).

## Итог

Задача выполнена. В `tools/player_trial/PreGameChrome.cs` после `head.Margin = new Thickness(0, 0, 0, 6);`
добавлен условный блок `if (entry.Full) { head.TextWrapping = TextWrapping.Wrap; }` с комментарием
про T105; отступ снизу 6 сохранён, связки («Базовая/Продвинутая связка N») остались одной строкой,
другой код не менялся. Сборка 0 ошибок / 0 предупреждений; тесты 259/259; регрессии pregame
(83 ASSERT PASS) и catalog (17 ASSERT PASS) — PASS, 0 FAIL. Снимки:
`data/preview/music/record-jazz-t105.png`, `data/preview/music/record-cc-t105.png`,
`data/preview/music/record-basic-t105.png` (снимки исполнителем не оценивались — вердикт за ПМ).
Незакрытых пунктов нет.

## T105b — промежутки на карточке полного танца после переноса строки стиля

статус: начато

- Начато: 2026-12-17, ~03:03 МСК
- Файл правки: `tools/player_trial/PreGameChrome.cs` (правая колонка карточки записи, ~1895-1932)
- План: только для `entry.Full` — размер строки «Полный танец · <стиль>» 13, отступ под
  названием 6, отступ под строкой длительности 6 (у связок 15/10/10) → сборка → тесты →
  регрессии pregame/catalog → три снимка в `data/preview/music/`

### Прогресс

- ~03:04 МСК: правки внесены (три условных значения для `entry.Full`), сборка запущена.
- 03:04 МСК: сборка `dotnet build DanceLab.sln` — 0 ошибок, 0 предупреждений.
- 03:05 МСК: `dotnet test DanceLab.sln` — 259/259 (151 Core + 56 View + 45 Capture + 7 Voice),
  0 не пройдено.
- 03:05 МСК: регрессия pregame (seq gLO_sBM_cAll_d14_mLO5_ch01) — блок от 05:04:36 локального:
  83 ASSERT PASS + RESULT: PASS, 0 FAIL (лог `data/preview/trial-regress-pregame.log`).
- 03:06 МСК: регрессия catalog — блок от 05:05:18 локального: 17 ASSERT PASS + RESULT: PASS,
  0 FAIL (лог `data/preview/trial-regress-catalog.log`).
- 03:06 МСК: три снимка сделаны, EXIT=0 у каждого запуска.

### Итог T105b

Задача выполнена. В `tools/player_trial/PreGameChrome.cs` только для `entry.Full`:
размер строки «Полный танец · <стиль>» 13 вместо 15 (строка ~1902, `entry.Full ? 13 : 15`);
отступ под названием `genreName.Margin` снизу 6 вместо 10 (строка ~1922, `entry.Full ? 6 : 10`,
с комментарием про T105b); отступ под строкой длительности `duration.Margin` снизу 6 вместо 10
(строка ~1933). Перенос строки стиля (`TextWrapping = Wrap`, T105) сохранён, у связок
15/10/10 не тронуты, другой код не менялся (`git diff` по файлу — только T105 + T105b;
правка `specs/player/trial-catalog.md` в рабочем дереве сделана не исполнителем T105b).
Сборка 0 ошибок / 0 предупреждений; тесты 259/259; регрессии pregame (83 ASSERT PASS) и
catalog (17 ASSERT PASS) — PASS, 0 FAIL. Снимки (исполнителем не оценивались — вердикт за ПМ):
`data/preview/music/record-jazz-t105b.png`, `data/preview/music/record-cc-t105b.png`,
`data/preview/music/record-basic-t105b.png`. Незакрытых пунктов нет.

