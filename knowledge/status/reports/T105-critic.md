# Отчёт критика T105

Проверка T105 + T105b (строка «Полный танец · <стиль>» на карточке записи, второй контур),
2026-12-17. Все прогоны выполнены критиком независимо; сборка перед прогонами — моя.

1. ✅ Код карточки, `tools/player_trial/PreGameChrome.cs`: размер строки стиля
   `entry.Full ? 13 : 15` (строка 1902); `TextWrapping.Wrap` только внутри
   `if (entry.Full)` (строки 1905-1910), у связок переноса нет; общий отступ строки стиля
   `head.Margin = new Thickness(0, 0, 0, 6)` (строка 1904, не менялся); отступ под
   названием `genreName.Margin = new Thickness(0, 0, 0, entry.Full ? 6 : 10)` (строка 1919);
   отступ под длительностью `duration.Margin = new Thickness(0, 0, 0, entry.Full ? 6 : 10)`
   (строка 1933). Название полного танца по-прежнему обрезается многоточием с подсказкой:
   `TextTrimming.CharacterEllipsis` + `ToolTip = DanceTitle(entry)` внутри `if (entry.Full)`
   (строки 1920-1926, в диффе — контекст, не менялись). `git diff tools/player_trial/PreGameChrome.cs`
   показывает только эти четыре правки (тернарник размера, блок Wrap, два тернарника отступов)
   и комментарии; прочий код карточки — контекст диффа без изменений.
2. ✅ Спека соответствует коду: `specs/player/trial-catalog.md`, раздел 12 (строка 153):
   «строка „Полный танец · <стиль>“ не обрезается: длинное имя стиля … переносится на вторую
   строку», «строка стиля набирается размером 13, отступы под названием и под длительностью
   равны 6». Совпадает с кодом из пункта 1. Дифф спеки — только это предложение и строка
   задачи T105 в списке задач.
3. ✅ Независимые прогоны (окна по одному, после моей сборки, с `--no-sensor`):
   pregame с `--seq gLO_sBM_cAll_d14_mLO5_ch01` — блок от «[05:08:45.068] regress pregame:
   старт (seq=gLO_sBM_cAll_d14_mLO5_ch01, no-sensor=True)» до «[05:09:03.621] RESULT: PASS»:
   83 ASSERT PASS, 0 FAIL; catalog — запуск завершён с exit=0, блок 457-494 лога
   `data/preview/trial-regress-catalog.log`: 17 ASSERT PASS, 0 FAIL,
   «[05:09:55.383] RESULT: PASS».
4. ✅ Область правок: `git status --short` —
   ` M specs/player/trial-catalog.md`, ` M tools/player_trial/PreGameChrome.cs`,
   `?? knowledge/status/reports/T105-full-style-line.md`; код тронут только в
   PreGameChrome.cs. `git log -3`: ef4920f (HEAD), 6f7f661, b0c71ba — коммитов исполнителей
   нет, ожидаемые ef4920f и 6f7f661 на месте.

Сопутствующие прогоны критика: `dotnet build DanceLab.sln` — 0 ошибок, 0 предупреждений;
`dotnet test DanceLab.sln` — 259 пройдено, 0 не пройдено (56 View + 151 Core + 45 Capture +
7 Voice).

Итог: 4 из 4. Дефектов нет.
