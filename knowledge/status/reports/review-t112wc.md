# T112w-c: первый контур ревью

Проверен коммит 094f820b копии C:/work/dancelab-wt/t112wc (ветка t112wc, один коммит поверх f9848837, рабочее дерево чистое): дифф tools/player, два тронутых файла целиком, сценарий SW5 и задача T112w-c спеки specs/player/regression-waits-change.md, разделы specs/player/reference-views.md, поиск по specs, tools, tests, src.

Вердикт: блокирующее есть

## Блокирует

1. Раздел, названный в комментариях, расходится с буквой контракта. Сценарий и задача требуют раздел «Игра: вторая сцена»: specs/player/regression-waits-change.md:18 `ссылка ведёт на specs/player/reference-views.md, раздел «Игра: вторая сцена»`; specs/player/regression-waits-change.md:56 `ссылкой на reference-views.md, раздел «Игра: вторая сцена», смысл комментария сохранить`. В коде стоит «Игра: второй вид»: tools/player/Features/SecondViewLayout.cs:3 `(specs/player/reference-views.md, раздел «Игра: второй вид», S5, правки приёмки 29.12.2026)`; tools/player/Features/SecondViewController.cs:73 `Ведение второго вида (specs/player/reference-views.md, раздел «Игра: второй вид», S131, S5, T109zb, T109ze-a)`. По смыслу выбор исполнителя верен (пункт 2 раздела «Подтверждено»), и бриф исполнителя разрешал выбрать раздел по смыслу (C:/work/dancelab/.pm/briefs/t112w-c.md:7 `Какой раздел подходит («Игра: вторая сцена» или «Игра: второй вид»), определи по самому файлу specs/player/reference-views.md и по смыслу комментария`). Но текст спеки остался прежним, и в таком виде сценарий SW5 буквой не выполнен. Решение за ПМ: поправить SW5 и T112w-c на «Игра: второй вид», тогда код менять не нужно; либо вернуть в комментариях «Игра: вторая сцена».

## Стоит поправить

1. Номер S5 в обеих изменённых строках (SecondViewLayout.cs:3, SecondViewController.cs:73) не является сценарием reference-views.md. В этом файле сценарии S130, S131, S132, S133, S134, S135, S137 и S136 (specs/player/reference-views.md:13-27), а команда `git -C C:/work/dancelab-wt/t112wc grep -n -E "(^|[^A-Za-z0-9])S5([^0-9]|$)" -- specs/player/reference-views.md` выводит пусто. Это номер из нумерации удалённой спеки изменения. В действующей спеке окно из двух частей описано сценарием S131 (reference-views.md:15), правило размеров стоит в контракте (reference-views.md:91). Исполнитель сохранил номер по брифу, поэтому это решение ПМ: заменить S5 на S131 или убрать номер.

2. В двух файлах остались прежние упоминания вне диффа, которых нет в действующей спеке или которые указывают не туда (вопрос 4). Задача их не трогала, и бриф запрещал менять смысл остального текста, так что это материал для решения ПМ, а не дефект данного диффа.
   - tools/player/Features/SecondViewLayout.cs:46 `(S5, T109zg)`: в спеках T109zg это задача о другом, specs/player/gesture-menu.md:43 `четыре секунды; правка 19.12.2026, T109zg` (выдержка шага «Остановка танца»); правило двух третей в reference-views.md:91 внесено правкой T109ze (reference-views.md:125).
   - tools/player/Features/SecondViewController.cs:229 `(T109li)`: отдельным номером в specs не найден (git grep с границами номера по specs, 0 строк).
   - tools/player/Features/SecondViewController.cs:1, :5, :70 `T111f8sl1`: отдельным номером в specs не найден; как подстрока входит только в `T111f8sl15-sl23` (specs/player/architecture.md:437), где названа и серия `разборки sl1-sl7`.
   - Номера сценариев из нумерации удалённой спеки: S1, S2, S4, S6, S7 и тот же S5 в других строках. Примеры: SecondViewLayout.cs:11 `(S1, S5, T109ze-a2)`, :12 `(S6, S7, T109ze-a7)`, :37, :41, :56 `(S1)`, :78; SecondViewController.cs:16 `две части S1-S2`, :57 `(S6, T109ze-b)`, :96, :104, :142 `(S4)`, :164-165, :176, :182, :198, :203, :278. В reference-views.md этих номеров нет (grep по файлу пуст); действующие аналоги S131, S133, S135, S137.
   - tools/player/Features/SecondViewController.cs:115 `(смена ракурса, S19)`: в reference-views.md S19 нет; в specs есть S19 другого содержания (specs/player/player.md:56 `Управление ракурсом и воспроизведением единое для эталонного видео и призраков`, specs/player/duel.md:67, specs/core/scoring.md:52). Какой из них имеется в виду, не подтвердил.

## Подтверждено

1. Изменены только строки комментариев, нумерация строк не сдвинулась. `git show HEAD --numstat`: `1 1 tools/player/Features/SecondViewController.cs`, `1 1 tools/player/Features/SecondViewLayout.cs`, `32 0 knowledge/status/reports/T112w-c.md`; третий файл, отчёт исполнителя, лежит вне tools/player. Ханки `@@ -1,6 +1,6 @@` (строка 3) и `@@ -70,7 +70,7 @@` (строка 73) заменяют одну строку одной; в файлах 86 и 284 строки до и после. Концы строк не изменились: в репозитории LF до и после, в рабочем дереве все строки CRLF (86 из 86 и 284 из 284), autocrlf true. Невидимых символов и хвостовых пробелов на изменённых строках нет (grep -P, exit 1 в обоих файлах).

2. Раздел и номера. Заголовок существует дословно: specs/player/reference-views.md:88 `### Игра: второй вид (tools/player/MainWindow.cs, GameChrome.cs)`. По смыслу раздел для обеих ссылок верен: правило размеров окна (32 процента, 16:9, рамка 4 пикселя, предел 90 процентов, две трети средней колонки, обратная формула) стоит в этом разделе, reference-views.md:91, и ведение второго вида (следование за основным носителем, порог 0,1 секунды, счётчик secondViewCorrections, часы остаются media.Position) там же, reference-views.md:93. Раздел «Игра: вторая сцена» (reference-views.md:99-105) описывает холсты и слои игроков, размеров и ведения в нём нет. Номера: S131 есть (reference-views.md:15), T109zb есть (reference-views.md:122), T109ze-a есть (reference-views.md:125), S5 нет («Стоит поправить», пункт 1).

3. Поиск строки second-scene-change. `grep -rnI second-scene-change` по tools/player и tests/DanceLab.View.Tests копии: вывод пустой, exit 1. По specs, tools, tests, src (`git grep -n -F second-scene-change -- specs tools tests src`) осталось три строки, все в спеках и все говорят об удалённом файле или о самом шаблоне поиска: specs/player/reference-views.md:7 `слита спека изменения second-scene-change.md` (запись истории слияния); specs/player/regression-waits-change.md:18 (сценарий SW5) и :49 (пункт «Проверки»: `Поиск second-scene-change по tools/player и tests/DanceLab.View.Tests даёт ноль вхождений после задачи c`). В tools, tests, src пусто.

4. Другие устаревшие упоминания: найденное перечислено в «Стоит поправить», пункты 1 и 2. Прочие номера двух файлов в спеке есть: S130, S131, S132, S133, S136 (reference-views.md:13-27), T106b (specs/player/sound.md:28), T109zc (specs/player/labels.md:200, reference-views.md:95), T109ze-a2, T109ze-a4, T109ze-a7, T109ze-b, T109ze-b2 (reference-views.md:125), T111f5b3-2 (specs/player/architecture.md:340), T111f8z (specs/player/architecture.md:417).

## Заметки

1. После замены комментарии не перенесены заново: SecondViewLayout.cs:3 занимает 109 знаков (остальные строки комментариев файла не длиннее 100), SecondViewController.cs:73 занимает 122 знака (соседние строки того же комментария около 95, прежний максимум комментария в файле 107, строка 151). Формального предела не нашёл: файла .editorconfig в корне копии нет, правила в knowledge не смотрел.

2. Заголовок reference-views.md:88 называет файлы `tools/player/MainWindow.cs` и `GameChrome.cs`, а код размеров и ведения теперь лежит в `Features/SecondViewLayout.cs` и `Features/SecondViewController.cs` (тело раздела, строки 91 и 93, называет их верно). Это устаревание спеки, вне диффа.

3. Сборку и тесты не запускал по брифу; строку отчёта исполнителя о прогоне (0 ошибок сборки, тесты View 7 из 7) не подтверждал.

Просмотрено: tools/player/Features/SecondViewLayout.cs, tools/player/Features/SecondViewController.cs, specs/player/reference-views.md, specs/player/regression-waits-change.md, knowledge/status/reports/T112w-c.md (копия C:/work/dancelab-wt/t112wc), .pm/briefs/t112w-c.md, поиск по specs, tools, tests, src; вызовов инструментов 13.
