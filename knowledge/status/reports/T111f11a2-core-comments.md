# T111f11a2: замечания первого контура T111f11a (только комментарии и отступы)

Дата: 2026-12-26

## Сделано

Все пять замечаний из брифа, правки только в копии C:/work/dancelab-wt/f11a2, ветка f11a2:

1. src/DanceLab.Core/Flow/PlayerFlow.PlayStart.cs: докстринг PlayStartRows переезжает с двенадцати пробелов на восемь, как у соседей.
2. src/DanceLab.Core/Flow/PlayerFlow.PreGame.Record.cs: числа «27 целей, 29 клеток на 10 экранах» убраны из докстринга PreGameRecordRows, текст сведён к виду из брифа.
3. src/DanceLab.Core/Flow/PlayerFlow.Screens.cs: докстринг про «22 экрана» заменён на текст из брифа (Login, Menu и ProfileEdit строк экрана не имеют).
4. tests/DanceLab.Core.Tests/PlayerFlowPreGameRecordRowsTests.cs: в PressKeys_FamilyPrefixes_ColonOnlyAtBuilders тело цикла по row.Keys выровнено (foreach плюс четыре пробела), лишняя пустая строка перед Assert.True(inFamily, ...) убрана.
5. src/DanceLab.Core/Flow/PlayerFlow.cs: оба устаревших комментария про Menu заменены на тексты из брифа (строки меню приносят семейства Record и Profiles, T111f5d2a2); код и массив RowlessStates не тронуты.

Проверка: bash /c/work/dancelab/.pm/copy_test.sh f11a2 f11a21 core PlayerFlow, журнал C:/work/dancelab/.pm/out/f11a21_one.out: сборка без ошибок и предупреждений (0 Warning(s), 0 Error(s)), тесты: Passed! Failed: 0, Passed: 132, Skipped: 0, Total: 132.

git status --short: ровно пять изменённых файлов из списка выше и файл отчёта.

## Неверно или неточно

Расхождений с брифом нет. Замечание: текущий текст докстринга в пункте 2 был трёхстрочным, замена сведена к двухстрочному виду из брифа, как и требовалось.

## Пропущено

Ничего: все пять пунктов брифа выполнены, поведение не менялось, коммитов и других правок нет.

## Первый контур (ведущий, 26.12.2026 07:36)

Дифф против 7eb62e20 прочитан целиком: пять файлов, 18 добавленных и 20 снятых строк, все изменения в комментариях, докстрингах и отступах теста; исполняемый код не менялся. Все пять замечаний закрыты текстами брифа. Прогон тестов Core с именем `PlayerFlow`: 132 из 132.

Замечаний нет.
