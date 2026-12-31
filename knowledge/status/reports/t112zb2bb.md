# t112zb2bb: довесок по первому контуру T112z-b2-b

Бриф: C:/work/dancelab/.pm/briefs/t112zb2bb.md
Копия: C:/work/dancelab-wt/t112zb2b (ветка t112zb2b, HEAD 4daeb845)

## План
1. Замечание 1: условие LoadRecord в duo (E2eGameDuoGame.cs) и соло (E2eGame.cs).
2. Замечание 2: выбор карточки части «игра» по --seq, строка прямого загруза/отказа, two-views-no-video.
3. Замечание 3: демо-кадр позы остановки в finally (E2eGameDuoPause.cs).
4. Правка отчёта T112z-b2-b.md: file:line, названия методов, раздел T112z-b2-b-b.

## Журнал
- Старт: читаю контекст (review-t112zb2b.md, контракт секция T112z, файлы E2e).
- Код правлен: E2eGameDuoGame.cs OpenCardDuo (карточка по --seq, строгий LoadRecord, строки отказов), E2eGame.cs OpenCard (то же в соло), E2eGameDuoPause.cs (демо-кадр позы остановки в finally).
- Дальше: номера строк, правка отчёта T112z-b2-b.md, ожидание замка window-run.lock, прогон copy_test.
- Отчёт T112z-b2-b.md поправлен: ссылки file:line под фактические строки (включая сдвиги от правок довеска), крупнейший метод OpenCardDuo, добавлен раздел T112z-b2-b-b.
- Проверка: замок window-run.lock на старте отсутствовал; copy_test.sh: error lines in build 0, build exit 0 (TreatWarningsAsErrors: предупреждений нет), тесты View Passed 2592, Failed 0, Skipped 0, exit 0.
- Готово.
