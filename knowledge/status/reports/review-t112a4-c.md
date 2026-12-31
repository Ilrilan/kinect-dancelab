# Ревью T112a4-c (первый контур)

Вердикт: блокирующего нет

Копия C:/work/dancelab-wt/t112a4c, ветка t112a4c, база ae3a48eb, HEAD 5795c8f9 (один коммит). Незакоммиченных правок нет: git status -sb выдал только строку ветки, git diff HEAD --stat пуст. Пути ниже от корня копии. Сборку и тесты не запускал (запрет брифа), числа прогона взяты из отчёта исполнителя.

## Блокирует

Пусто.

## Стоит поправить

1. Приведение типов в `tools/player/Features/HistoryFeature.cs:54` прячет требование к хосту от компилятора. Строка: `advisorFlow = new NextUpAdvisor((INextUpAdvisorHost)host, view, this);`. Тип host: `HistoryFeature.cs:29` `private readonly IHistoryHost host;`, `HistoryFeature.cs:44` `internal HistoryFeature(IHistoryHost host, IHistoryView view,`. Требование «хост реализует ещё и INextUpAdvisorHost» записано только приведением: новый реализатор IHistoryHost без второй поверхности соберётся без предупреждений и упадёт с InvalidCastException в конструкторе фичи (в окне при первом обращении к ленивому свойству `tools/player/MainWindow.Advisor.cs:20`). Вариант без приведения есть: отдельный параметр конструктора `INextUpAdvisorHost advisorHost` (или поле этого типа), который уходит советнику. Точек сборки три: `tools/player/MainWindow.Advisor.cs:20` (передать this дважды), `tests/DanceLab.View.Tests/HistoryFeatureTests.Helpers.cs:229`, `tests/DanceLab.View.Tests/NextUpAdvisorTests.cs:32` (передать host дважды). Наследование `IHistoryHost : INextUpAdvisorHost` не годится: вернуло бы фиче истории три чужих члена, против решения ведущего, пункт 3. Рекомендация: поправить довеском (одна сигнатура и три точки сборки), блокирующим не считать. Если ведущий держит сигнатуру HistoryFeature замороженной до T111f7, можно принять как есть: на сегодня приведение безопасно и покрыто тестами (вопрос 7).

2. Устаревшая шапка `tools/player/Features/IHistoryHost.cs:1-2`: «интерфейс перенесён из HistoryFeature.cs без изменений». После T112a4-a (четыре члена) и этой задачи (дифф снимает ещё три) утверждение неверно. Файл тронут диффом, шапку не поправили.

3. Число тестов в `knowledge/status/reports/T112a4-c.md`, раздел «Прогон»: «Passed 2585, Failed 0, Skipped 0, Total 2585» и «Новых фактов нет». В диффе тестов новых фактов нет (единственная правка в тестах: объявление класса в строке 64 HistoryFeatureTests.Helpers.cs), по брифу до задачи в основной папке 2584. Разница +1 в отчёте не объяснена, числа «до» отчёт не называет. Поправить отчёт: назвать число до и источник +1. Мне подтвердить нечем, тесты гонять запрещено.

## Подтверждено (по вопросам 1-7)

1. Состав диффа: 7 файлов, 108 добавлено, 19 удалено (git diff --numstat ae3a48eb HEAD):
   - `knowledge/status/reports/T112a4-c.md`: +65, -0
   - `tests/DanceLab.View.Tests/HistoryFeatureTests.Helpers.cs`: +4, -3
   - `tools/player/Features/HistoryFeature.cs`: +1, -1
   - `tools/player/Features/IHistoryHost.cs`: +0, -6
   - `tools/player/Features/INextUpAdvisorHost.cs`: +26, -0 (новый)
   - `tools/player/Features/NextUpAdvisor.cs`: +3, -3
   - `tools/player/MainWindow.Advisor.cs`: +9, -6

   Ожидаемое на месте. Заглушки, через которые строится NextUpAdvisor: `grep -rn "new NextUpAdvisor(" tests/DanceLab.View.Tests` дал одну строку, `NextUpAdvisorTests.cs:34`; тип host там StubHistoryHost (`NextUpAdvisorTests.cs:22`, создаётся в строке 31), это заглушка `HistoryFeatureTests.Helpers.cs:64`. Лишнее: HistoryFeature.cs (одна строка, вне списка брифа и строки задачи в спеке; исполнителем объявлено). Недостающего нет.

2. Контракт К7. `tools/player/Features/INextUpAdvisorHost.cs:10` `internal interface INextUpAdvisorHost`; ровно четыре члена, каждый с XML-комментарием: строка 14 `bool AdvisorAutoEnabled { get; }`, строка 18 `AdvisorClient? Advisor { get; }` (точный тип AdvisorClient, nullable, как в прежнем IHistoryHost), строка 21 `System.Windows.Threading.Dispatcher Dispatcher { get; }`, строка 24 `void SayDebug(string line);`. IHistoryHost (`IHistoryHost.cs:14`): дифф файла это только шесть удалённых строк (три члена AdvisorAutoEnabled, Advisor, Dispatcher и три пустых, сверено с git show ae3a48eb:tools/player/Features/IHistoryHost.cs), других правок нет, типы десяти оставшихся не менялись: SayDebug, Catalog, ProfilesPath, Profiles, Track, UiMode, DuoAttemptOn, DuoPlayers, Opts, SpeedFactor. HistoryFeature принимает свою поверхность: `HistoryFeature.cs:29` и `:44`, оба IHistoryHost.

3. Потребитель. `tools/player/Features/NextUpAdvisor.cs:20` `private readonly INextUpAdvisorHost host;`, строка 39 `internal NextUpAdvisor(INextUpAdvisorHost host, IHistoryView view, HistoryFeature feature)`. В диффе файла ровно три строки: шапка (строка 3, IHistoryHost заменён на INextUpAdvisorHost), 20, 39. Изменений в телах методов нет. Упоминаний IHistoryHost в NextUpAdvisor.cs ноль (grep по tools/player и tests). Пропущенных точек создания NextUpAdvisor нет: их две, HistoryFeature.cs:54 и NextUpAdvisorTests.cs:34, обе в диффе покрыты.

4. Окно. `tools/player/MainWindow.Advisor.cs:15` `internal sealed partial class MainWindow : Window, IHistoryHost, INextUpAdvisorHost`. Строка 52 `bool INextUpAdvisorHost.AdvisorAutoEnabled => AdvisorAutoEnabled;`, строка 54 `AdvisorClient? INextUpAdvisorHost.Advisor => advisor;`, строка 56 `System.Windows.Threading.Dispatcher INextUpAdvisorHost.Dispatcher => Dispatcher;`, тела прежние (в диффе меняется только имя интерфейса). Строка 58 `void IHistoryHost.SayDebug(string line) => SayDebug(line);` несёт тело, строка 60 `void INextUpAdvisorHost.SayDebug(string line) => ((IHistoryHost)this).SayDebug(line);` одна строка. Новых публичных членов окна нет: добавлены только явные реализации и комментарии. Строк кода 42 (node C:/work/dancelab/.pm/locfile.cjs, первое число), предел 200 соблюдён.

5. Тесты К8. NextUpAdvisor строится через единственную заглушку StubHistoryHost, `HistoryFeatureTests.Helpers.cs:64` `internal sealed class StubHistoryHost : IHistoryHost, INextUpAdvisorHost`. Она объявлена на обеих поверхностях, а не только на новой: 13 членов интерфейсов (10 IHistoryHost: строки 88, 90, 94-100, 103; 3 INextUpAdvisorHost: строки 101, 102, 104; SayDebug в строке 88 общий) и собственные члены (Calls 66, двенадцать полей со значениями 69-80, конструктор 82, помощники 84 и 86). Причина: тот же экземпляр идёт и в HistoryFeature (`NextUpAdvisorTests.cs:32`, `Helpers.cs:229`). Дословное ожидание брифа («переходят на INextUpAdvisorHost», «остаётся на IHistoryHost с десятью») не выполнено, исполнителем объяснено (отчёт, «Неверно или неточно», пункты 1 и 2); сужать было нечего: 13 членов было, 13 осталось. Вне классов заглушек изменений в тестах нет: весь дифф тестов это строки 61-64 Helpers.cs (комментарий и объявление класса), утверждения и тела тестов не тронуты. Члена заглушки вне интерфейса, который тесты читают напрямую и который сняли, нет: ни один член не снимался. Публичные поля, которые тесты пишут напрямую: AdvisorAutoEnabledValue (`Helpers.cs:76`), пишут `HistoryFeatureTests.Advisor.cs:49` и `NextUpAdvisorTests.cs:108, 122, 126, 140`, пять мест, совпадает с отчётом. Поля AdvisorValue (строка 77) и DispatcherValue (строка 80) тесты вне заглушки не читают (grep по tests дал только Helpers.cs).

6. Отчёт исполнителя. Числа тестов названы (после: 2585, новых фактов нет), таблица «поверхность, члены, читатели» есть и сходится с кодом (4 и 10 членов, читатели NextUpAdvisor и HistoryFeature), таблица заглушек «было, стало» есть (13 и 13). Размеры названы было и стало; числа «стало» подтверждены locfile: INextUpAdvisorHost.cs 10, IHistoryHost.cs 19, NextUpAdvisor.cs 158, MainWindow.Advisor.cs 42, HistoryFeature.cs 198, Helpers.cs 184, предел 200 соблюдён. Числа «было» не подтвердил (файлы базы через locfile не гонял), косвенно сходятся с диффом (IHistoryHost 22 минус 3 строки кода, MainWindow.Advisor 41 плюс 1). Статус «готово». Жирного и длинных тире в отчёте нет. Расхождение одно, по числу тестов (замечание 3).

7. Приведение `(INextUpAdvisorHost)host`: причина и вариант без него в замечании 1. Безопасность во время выполнения: реализаторов IHistoryHost в копии два, оба объявляют и INextUpAdvisorHost, это MainWindow (`MainWindow.Advisor.cs:15`) и StubHistoryHost (`Helpers.cs:64`); других объявлений классов с IHistoryHost или INextUpAdvisorHost grep по tools/player и tests не нашёл. Для окна и всех заглушек приведение проходит. Проверка только во время выполнения; любая тестовая сборка HistoryFeature идёт через эту строку (`Helpers.cs:229`, `NextUpAdvisorTests.cs:32`), отказ виден с первого теста.

## Заметки

1. Строка задачи в спеке (`specs/player/arch-critic-t109-change.md:253`) и пункт 5 брифа исполнителя говорят о заглушках во множественном числе и о потере членов; фактически заглушка одна и общая. Такой разбор повторяет прецедент решения ведущего, пункт 2 (заглушки остаются на объединении, когда через них идут несколько потребителей). Ведущему подтвердить толкование или поправить формулировку строки задачи.
2. `MainWindow.Advisor.cs:60` идёт к телу через приведение к IHistoryHost, как велел бриф; прямой вызов SayDebug(line) дал бы то же без перехода через интерфейс. Стилистическое, правка не нужна.
3. Шапки `HistoryFeatureTests.Advisor.cs:3`, `.Recommendations.cs:3`, `.AppendAttempt.cs:3`, `.EnsureHistory.cs:3`, `.Helpers.cs:3` называют заглушки только IHistoryHost; дифф их не трогал, утверждение остаётся верным.
4. Сборку, отсутствие предупреждений и прогон тестов не подтверждал: запрет брифа, это сделает критик.

Просмотрено: .pm/briefs/audit/review-t112a4-c.md, .pm/briefs/t112a4-c.md, specs/player/arch-critic-t109-change.md (строки 119-148 и 250-254), knowledge/status/reports/facts-t112a4-attempt-history.md, дифф ae3a48eb..5795c8f9 целиком (7 файлов), tools/player/Features/INextUpAdvisorHost.cs, tools/player/Features/IHistoryHost.cs (база и дифф), tools/player/Features/NextUpAdvisor.cs, tools/player/Features/HistoryFeature.cs (дифф и строки 29, 44, 54), tools/player/MainWindow.Advisor.cs, tests/DanceLab.View.Tests/HistoryFeatureTests.Helpers.cs (строки 58-132), tests/DanceLab.View.Tests/NextUpAdvisorTests.cs (строки 22, 31-34, 108, 122, 126, 140), knowledge/status/reports/T112a4-c.md. Вызовов инструментов: 13.
