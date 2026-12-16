# T93b — ряд «Скорость» на карточке записи не наезжает на строку «Сложность»

статус: готово

- Бриф: C:\Users\ilril\AppData\Local\Temp\pg_longdance\t93b_brief.md
- Файлы: tools/player_trial/PreGameChrome.cs, tools/player_trial/MainWindow.cs (одна новая проверка регрессии)

## Сделал

PreGameChrome.cs:
- Ряд «Скорость» карточки записи стал одной строкой (S92, T93b): подпись «Скорость»
  (шрифт 13, DimColor, по центру высоты строки) слева, за ней в той же строке
  четыре кнопки ступеней из GameChrome.SpeedSteps; ряд и подпись держит новая
  панель speedLine, контейнер кнопок speedRow остался как был (подсветка через
  SetSpeed не менялась).
- MakeSpeedSegment: шрифт 15 → 13, высота 36 → 32, радиус 18 → 16, боковые поля
  10 → 6, промежуток 4 сохранён; подсветка ступени и цель жеста — как раньше.
- Отступ кнопки «Старт» от ряда «Скорость»: 10 → 8.
- Новые поля speedLine и difficultyRow + публичные свойства SpeedLineElement и
  DifficultyRowElement (карточки нет — null) для проверки регрессии.

MainWindow.cs:
- В regress pregame добавлен шаг 2a сразу после шага 2 (карточка записи открыта,
  шаг идёт после «связка пять» и выполняется всегда, без зависимости от голосовых
  фикстур): одна проверка — низ строки «Сложность» + 6 <= верх ряда «Скорость»,
  границы обоих элементов через TransformToAncestor к preGame.Root после
  shell.UpdateLayout(). Всего одна новая проверка.

## Прогнал (из корня репозитория)

- dotnet build DanceLab.sln — 0 ошибок, 0 предупреждений.
- --ui game --regress pregame --seq gLO_sBM_cAll_d14_mLO5_ch01 --no-sensor —
  81 ASSERT PASS, FAIL 0, RESULT: PASS (ровно 81, как в брифе). Новая проверка:
  PASS, низ(Сложность)=326.5, верх(Скорость)=333.4, зазор 6.9 px >= 6.
- --no-sensor --regress ui --seq gLO_sBM_cAll_d14_mLO5_ch01 — 30 ASSERT PASS, FAIL 0.
- --ui game --regress media --seq gLO_sBM_cAll_d14_mLO5_ch01 --no-sensor — 13 ASSERT PASS, FAIL 0.
- --ui game --regress music --seq gLO_sFM_cAll_d13_mLO1_ch02 --no-sensor — 8 ASSERT PASS, FAIL 0.
- Снимок data/preview/pre-game/record.png перезаписан (22:01), не читался по брифу.

## Не подтвердил / проблемы

- Суммарная ширина строки «Скорость» измерению в прогоне не подвергалась (бриф
  разрешил ровно одну новую проверку). Оценка по элементам: подпись ~60 px +
  отступ 10 + кнопки ~145 px с промежутками = ~215 px, укладывается в колонку
  240; напрямую число не снято.
