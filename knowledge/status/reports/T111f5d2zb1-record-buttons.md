# T111f5d2zB1: кнопки-выборы семейства записи объявляют команды таблицы

Статус: в работе.

## План
- Спека: specs/player/trial-architecture.md, строки 345 (T111f5d2z1) и 346 (T111f5d2z, хвосты).
- Файлы: PreGameChrome.Styles.cs, PreGameChrome.Camera.cs, PreGameChrome.Card.cs, новый тест FlowRecordExtraButtonsTests.cs.
- Проверка читателей Gesture.GetAction перед переводом каждой кнопки.

## Прогресс
- Создан файл отчёта.
- Прочитан контракт (строки 345-346) и файлы вида; размеры до правки (locfile): Styles 305, Camera 137, Card 456 строк кода.
- Проверка читателей GetAction: в Regression один читатель (PreGameStylesRecordsRegression.cs:239, карточка профиля «Аня», не кнопка этой задачи); в тестах факт 8 FlowRecordButtonsTests читал GetAction стрелки без соседа, переведён; LayoutFitsTargets.cs:168 учитывает и команды FlowDecl (не ломается); в Shots читателей нет; DuoRegression жмёт «Один»/«Вдвоём» через Click (путь PointerInput, работает и для командных кнопок, образец: «Танцевать» в PreGameStylesRecordsRegression.cs:245-248).
- Правки сделаны: Styles.cs (кнопки стилей, три вкладки класса), Camera.cs («Второй ›», комментарий переписан), Card.cs («Один»/«Вдвоём», «‹»/«›» без соседа строится как new BandItem("‹", null), комментарий поправлен), FlowRecordButtonsTests.cs (факт 8 переведён, помощник AssertAction удалён), новый FlowRecordExtraButtonsTests.cs (6 фактов).
- Запущена проверка копии copy_check.sh s52-zb1 f5d2zb1 (первый запуск упал: не было каталога .pm в копии, создан, запуск повторён).
- Размеры после правки (locfile): Styles 301 (было 305), Camera 133 (было 137), Card 456 (не вырос), FlowRecordExtraButtonsTests 156 (новый, до 200), FlowRecordButtonsTests 169.
- DuoRegression.cs:333-336, 956, 1009, 1194: жмут «Один»/«Вдвоём» через RaiseEvent(Click) и проверяют итог (playersCount), не механизм: путь тот же через PointerInput и таблицу.

## Итог проверки копии (не пройдена по одной причине)

- Сборка: exit 1, error CS0067, PreGameChrome.cs(963): событие PlayersCountSelected никогда не используется. Причина: правки Card.cs сняли последние подъёмы события, TreatWarningsAsErrors=true (Directory.Build.props:8) делает предупреждение ошибкой. Событие и подписка (MainWindow.Flow.Login.cs:61, упоминание в комментарии строки 9) лежат в файлах, названных брифом чужими (чистка zC по контракту, строка 345): не тронуты.
- Из-за этого DanceLab.View.Tests.dll не собрана, тесты View не запускались (в out: файл DLL not found).
- Прошли без отказов: Voice 23 (22 passed, 1 skipped), Core 984 (982 passed, 2 skipped), Capture 93 (93 passed).
- Ожидание брифа (View 1334 плюс новые факты, отказов 0) не подтверждено по этой причине.

## Снятие события PlayersCountSelected (по разрешению ведущего)

- Поиск по ASCII-имени PlayersCountSelected: три места, читателей в tests/DanceLab.View.Tests нет, читателей в Regression/Shots нет.
- PreGameChrome.cs: объявление события и его комментарий сняты (были строки 962-963).
- MainWindow.Flow.Login.cs: подписка снята, метод SubscribeLoginPlayersFlow оставлен с комментарием (его зовёт MainWindow.cs:1672, файл чужой); шапка (строки 8-12) поправлена: событие убрано из списка живых, добавлена пометка про T111f5d2z1.
- RitualRequested (подписка строка 45) не тронут, как указано.
- Событие DuoAnswerRequested, DuoConfirmRequested, DuoDeclineRequested, LoginAccepted, ViewCameraSelected не тронуты.
- Запущен повтор copy_check.sh s52-zb1 f5d2zb1.

## Итог проверки копии (повтор, всё зелёное)

- Сборка: exit 0 (замечаний нет), тесты: exit 0.
- Core 984 (982 passed, 2 skipped), Voice 23 (22 passed, 1 skipped), Capture 93 (93 passed), View 1340 (1340 passed, 0 failed): базовые 1334 плюс 6 новых фактов FlowRecordExtraButtonsTests, отказов 0 (базель основной ветки 25262d2).

Статус: выполнено.




