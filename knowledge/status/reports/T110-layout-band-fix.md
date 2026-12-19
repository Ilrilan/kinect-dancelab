# T110y2f. Правки первого контура T110y2: один индикатор листания на все экраны и мелочи

## Ход работы

- 22:33 Задача начата. Копия C:\work\dancelab-wt\t110win, csproj SDK-стиль — новый файл попадает в сборку автоматически.
- 22:40 Базовый прогон (до правок): dotnet test решения — 0 провалов; View.Tests 227 (в брифе ожидалось 225 — в копии уже 227), Core.Tests 377, Capture.Tests 55, Voice.Tests 9 + 1 skip.
- Дополнения от ведущего: пункт 10 (отвязка поля имени в BuildEditorContent от Border/ContentControl + тест), пункт 11 (подсказка главного меню по словарю без «и назад»), пункт 12 (catalog-регрессия: покачивание с «Ракурсов эталона» ведёт на страницу 1 «Ракурса»), пункты 13-14 (ряд целей вверх 0,180 H и карточка вниз; «Изменить»: подсказка видна, строка «Имя» убрана).
- 22:47 PageIndicator.cs создан; PreGameChrome переведён на него; GameChrome: PausePageIndicator удалён, угловая кнопка по надписи из CornerTitle, показ индикатора ставит построение полосы, SetPausePageIndicator без полной раскладки; MainWindow: сброс edgePager на входе-выходе экрана положений, catalog-проверка на страницу 1.
- 22:55 Тесты: новые в tests/DanceLab.View.Tests/LayoutBandFixTests.cs (3 теста), правлены существующие RecordScreen_DuoRow_ByStripMathRow (0,180 H) и подсказка меню в LayoutBandTests.cs.
- 23:05 Сборка 0 ошибок 0 предупреждений; View.Tests: 227 из 230, провал — 3 теста правила плашек шапки в LayoutFitsTests (NarrowRoot990_PlayAreaRule, RecordCard_OneTake_Duo_MainFieldFits, RecordCard_MultipleTakes_Duo_MainFieldFits): верх ряда 0,180 H (решение ведущего, пункт 13) нарушает инвариант «зазор между зоной плашки и зоной ряда 1 не меньше 0,10 H» — зазор −14,1 (< 78): зона плашки до 121, зона ряда с 106,9. Для соблюдения правила верх ряда должен быть ≈0,30 H. Конфликт решения ведущего с инвариантом — на арбитраж, тесты не ослаблял.
- Финальный прогон решения выполняется.
- 23:25 Правка по решению ведущего: верх ряда 0,295 H (RowTopFrac, «Считалка»), карточка от 0,475 H (0,321 внутри поля), зазор 0,016 H; тест RecordScreen_DuoRow_ByStripMathRow на новые числа. Сборка 0/0; View.Tests по-прежнему 227/230: правило плашек даёт зазор 75,6 и 75,1 при требуемых 78 — дефицит 2,4 px. Расчёт по числам отказов: верх зоны ряда = верх кнопок − 33,5 (константа), низ зоны плашки = 121, требуемый зазор 78 → верх кнопок ≥ 232,5 px = 0,29807 H. При 0,295 H (230,1 px) зазор 75,6 < 78. Три теста LayoutFitsTests остаются красными; ожидания не ослаблял.

- 23:40 Финальная привязка по решению ведущего: верх ЗОНЫ жеста ряда (0,25 H, по центру кнопки) = 0,295 H (RowTopFrac); rowCenter = (RowTopFrac + 0,125 − 0,154)·H в обоих местах; кнопки верх 0,338 H, низ 0,502 H; карточка от 0,518 H (0,364 внутри поля, зазор 0,016 H, центр ≈0,622 H). Тест duo — на числа 0,338/0,518. Прогон: сборка 0/0; решение зелёное целиком, View.Tests 230 из 230 — три теста LayoutFitsTests зелёные на обоих корнях (1320x780 и узкий 990) без ослабления ожиданий; поднимать зону выше 0,295 H не понадобилось.

## Итог

Сборка решения: 0 ошибок, 0 предупреждений. Тесты: Voice 9 + 1 skip, Core 377, Capture 55, View.Tests 230 из 230 (было 227 из 227; +3 новых) — все зелёные.

Изменённые файлы (копия C:\work\dancelab-wt\t110win):
- tools/player_trial/PageIndicator.cs — новый (общий индикатор, T110y1b-правило).
- tools/player_trial/PreGameChrome.cs — индикатор на PageIndicator; SetContentRow чистит contentRowButtons; пункты 10, 11, 13, 14; комментарии.
- tools/player_trial/GameChrome.cs — PausePageIndicator удалён; угловая кнопка по CornerTitle; показ индикатора от построения полосы; SetPausePageIndicator без UpdatePauseCameraLayout; свойства для тестов; «Размеры шрифтов»; висячий summary убран.
- tools/player_trial/MainWindow.cs — сброс edgePager на входе-выходе экрана положений; catalog-проверка «страница 1».
- tests/DanceLab.View.Tests/LayoutBandFixTests.cs — новый (3 теста).
- tests/DanceLab.View.Tests/LayoutBandTests.cs — RecordScreen_DuoRow_ByStripMathRow на зону 0,295 H / кнопки 0,338 H + карточка ниже 0,518 H (+CardRect в BandLayout/MeasureTargets); проверка GestureHintMenu по словарю.


## Итог

(заполняется в конце)
