# T112z-b1-e-b: довесок по первому контуру набора e2e

Статус: готово (коммит — HEAD ветки t112zb1eb; файл досдан амендом)

Копия: C:/work/dancelab-wt/t112zb1eb (ветка t112zb1eb, из main после слияния T112z-b1-e).
Источник замечаний: C:/work/dancelab/knowledge/status/reports/review-t112zb1e.md.

## План

1. EnsureMenu: выход цикла на нажатии, не сменившем экран; FAIL по достижению меню.
2. VoiceTab и PreGameCard: SKIP по счёту карточек жанра, счёт через путь RecordTabsBuilder.
3. E2ePreGameCard.cs:59-63: SKIP при отсутствии танца вместо молчаливого обрыва.
4. Комментарии E2eWalk.cs:222, :158-160 к факту; SkipNoMenu private.
5. Длина тишины: GraceSec+CooldownSec или GraceSec — выбор с обоснованием в отчёте.

## Ход

1. EnsureMenu (tools/player/Regression/E2eWalk.cs): цикл кончает на нажатии, не сменившем
   экран — один FAIL «нажатие по «X» не меняет экран» / «покачивание не меняет экран» и
   SKIP сегмента; успех — достижением меню (строка OK «возврат в меню: A → B» на
   сменившем экран нажатии); шесть нажатий без меню и без повтора — FAIL «возврат в меню:
   не достигнуто, экран X» и SKIP. С экрана без жестового корня покачивание делается
   один раз (первое же не меняет экран). SkipNoMenu стал private (внешних ссылок нет,
   проверено git grep).
2. VoiceTab (tools/player/Regression/E2eWalkVoice.cs): SKIP по счёту карточек класса.
   Путь BuildCards (PreGameChrome.Styles.cs:238) private — из набора недоступен, код
   продукта не меняется; использован ближайший публичный вход к тому же пути: SetClass +
   RecordsPageCount + ShowLastPage + CardTitles (правило набором не дублируется, класс
   восстанавливается по выделенной вкладке). Счёт больше нуля, а вкладки нет — подача
   команды и FAIL по факту с пометкой «счёт класса N, вкладки нет». То же в
   E2ePreGameCard.cs: карточек нет (CardTitles пуст) — SKIP, карточки есть, а целевой
   нет — FAIL.
3. E2ePreGameCard.cs: «Танцевать» нет — SKIP «кнопки «Танцевать» нет», молчаливого
   обрыва больше нет.
4. Комментарии E2eWalk.cs приведены к факту: тишина — кадры «человека нет»
   (WindowGestureTick.cs:96, GesturePosePicker.cs:85), не возврат головы; «с той же
   паузой» убрано. SkipNoMenu private.
5. Тишина сокращена до GraceSec (15 тиков, 0,5 с): Reset по отсутствию (GestureTracker.cs:365)
   чистит и кулдаун (GestureTracker.cs:254), отдельное ожидание CooldownSec не нужно.

Дальше: проверка размеров (locfile), прогон copy_test, коммит.

## Итог

- Размеры (node .pm/locfile.cjs, первое число): E2eWalk.cs 197, E2eWalkVoice.cs 119,
  E2ePreGameCard.cs 168, E2ePreGameStyles.cs 198 (не тронут) — предел 200 соблюдён.
- Проверка: bash .pm/copy_test.sh t112zb1eb t112zb1eb view Tests — ошибок сборки 0,
  тесты View Passed 2616, Failed 0 (порог брифа 2602 выполнен).
- Код продукта не менялся: в коммите только 3 файла tools/player/Regression/E2e*.cs
  и этот отчёт.
- Пункт 2 брифа: путь счёта BuildCards (PreGameChrome.Styles.cs:238) private — из
  набора недоступен без правки продукта; использован ближайший публичный вход к тому
  же пути (SetClass/RecordsPageCount/ShowLastPage/CardTitles), правило набором не
  дублируется. Сам набор e2e (--regress e2e) гоняет ведущий в основной папке — живой
  прогон с детуром SetClass в этой копии не запускался.

