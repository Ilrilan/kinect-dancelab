# K16-r7: путь по новому дереву: стиль, записи, карточка записи, кто играет

Статус: выполнена

- Бриф прочитан, отчёт заведён.
- Снимок корня сделан (.pm/PreGameRegression.before.cs), строки 124-330 вырезаны скриптом в .pm/old_r7.cs (207 строк).
- Сверено по grep: Gesture в пространстве PlayerTrial (using не нужен), GestureDemo в DanceLab.Core.Gestures, File.Exists требует System.IO. К каркасным using добавлены System.IO и DanceLab.Core.Gestures.
- Новый файл PreGameStylesRecordsRegression.cs записан, правка корня (строки 124-330 заменены вызовом сегмента, PagerState остался) и две правки видимости (Drivers.cs 217, MainWindow.Profiles.cs 25) сделаны.
- Первая сборка упала на ставшей неиспользуемой локальной функции TabSelected в корне (CS8321, CS8602, строка 69); строка удалена, пересборка и тесты зелёные.

Подтверждено

- Новый файл tools/player_trial/Regression/PreGameStylesRecordsRegression.cs: класс PreGameStylesRecordsRegression по каркасу брифа; тело группы (корень, строки 124-330) перенесено слово в слово с разрешёнными заменами; 34 проверки Assert стали checks.Assert, 6 AssertScreenFits стали ui.AssertScreenFits, 2 Say стали checks.Say, 2 await WaitFor стали MainWindow.WaitFor; строка 156 (локальная PagerState) в тело не вошла, PagerState остался в корне перед вызовом сегмента, вызовы PagerState() внутри тела сохранены.
- Корень tools/player_trial/Regression/PreGameRegression.cs: строки 124-330 заменены тремя строками с отступом 16 (PagerState, var stylesRecords = new PreGameStylesRecordsRegression(this, checks, ui, inv);, await stylesRecords.Run();), пустая строка после сохранена.
- Правки видимости: Drivers.cs строка 217 HoldTicks private на internal с комментарием internal: Regression/PreGameStylesRecordsRegression (К16-j); MainWindow.Profiles.cs строка 25 OpenProfiles private на internal с тем же комментарием; К кириллическая.
- eol_crlf: новый файл приведён к CRLF (255 строк).
- moved_check: missing 0; surplus 43 строки, все из оболочки класса (шапка, using, namespace, summary, поля, конструктор, Run, скобки), строк тела там нет.
- names_ms: before 270 (222/17/31), after 270 (222/17/31), состав имён совпадает.
- code_lines: корень 1323 код после (было 1492), новый файл 201 код.
- Сборка: Build succeeded, 0 Warning(s), 0 Error(s).
- Тесты: Core 613 (Passed 611, Skipped 2), View 850, Capture 57, Voice 10 (Passed 9, Skipped 1), Failed 0; числа те же, что до задачи.

Неверно или неточно

- names_ms: ожидалось only before 0, only after 0, фактически 1 и 1. Обе записи это одна и та же проверка Say("шаг=карточка-состояние...") из строки 253 корня: пара не сошлась только из-за предписанной замены preGame. на window.preGame. внутри строки контекста. Потери имён нет: состав 270 = 270, moved_check missing 0.
- code_lines: ожидалось не выше 200 строк кода в новом файле, фактически 201. Две добавленные строки using (System.IO для File.Exists, DanceLab.Core.Gestures для GestureDemo) в оценку каркаса не входили; без них было бы 199.
- «Больше в корне ничего не менять» противоречит ожиданию зелёной сборки: локальная функция корня bool TabSelected(string title) => ui.TabSelected(title); (была строка 69) звалась только перенесённой группой, после переноса стала неиспользуемой, и CS8321 под WarningsAsErrors валит сборку (там же CS8602). Строка удалена как минимальная правка, без неё сборка не проходит.

Пропущено

- Прогон с окном игры не делался: по брифу его делает ведущий после слияния.
- Визуальное перечитывание записанных файлов после правок не делалось: верификация скриптами из брифа (eol, names_ms, moved_check, code_lines, сборка, тесты).
