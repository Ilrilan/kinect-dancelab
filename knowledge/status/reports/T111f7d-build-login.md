# T111f7d: один помощник входа в тестах (BuildLogin)

Дата: 2026-12-26
Бриф: C:/work/dancelab/.pm/briefs/audit/T111f7d.md
Копия: C:/work/dancelab-wt/f7d, ветка f7d

## Сделано

Таблица различий тел BuildLogin (до правки). Канон принят по LoginPanelFitsTests.Helpers.cs:
корень окна размерами параметрами, обёртка PlayArea.Layout, chrome.Show затем feed,
два прохода разметки, measure(chrome, grid).

| файл | строка | сигнатура | отличия от канона |
| --- | --- | --- | --- |
| LoginPanelFitsTests.Helpers.cs | 21 | (w, h, feed, measure(chrome, Grid)) | канон (тело 1 из пары) |
| LoginDuoConfirmTests.Helpers.cs | 25 | (feed, measure(chrome, Grid)) | то же тело, размер закреплён 1320 на 780 (тело 2 из пары) |
| LoginLayoutTests.cs | 45 | (feed?, measure(chrome, Grid)) | feed до Show (не после), feed может быть null |
| LoginScreenProbeTests.cs | 34 | (feed, measure(chrome), beforeLayout?) | feed до Show, hook до первой разметки, measure без grid, GC.KeepAlive |
| LoginRowStabilityTests.cs | 43 | (feed, measure(chrome)) | два прохода, measure без grid, без KeepAlive |
| LoginRitualStateTests.cs | 32 | (feed, measure(chrome)) | один проход разметки (инлайн), KeepAlive |
| DuoLoginStateViewTests.cs | 30 | (feed, measure(chrome)) | один проход разметки (инлайн), KeepAlive |
| LoginBlockUpdaterTests.cs | 31 | (feed, measure(chrome)) | один проход разметки (инлайн), KeepAlive |
| LoginDuoAnswerTests.cs | 33 | (feed, measure(chrome)) | вызовов нет вообще: метод мёртвый |

Всего совпадений BuildLogin(: 41, из них 9 определений и 32 вызова в 11 файлах.

Решение: текст построения входа живёт в одном месте, новый файл
tests/DanceLab.View.Tests/LoginBuild.Helpers.cs, internal static class LoginBuild
(по образцу StaRunner). Ядро Build(rootWidth, rootHeight, feed, measure(chrome, Grid),
feedBeforeShow, beforeLayout, passes) держит единственное тело; оси различий стали
параметрами: feedBeforeShow (порядок подачи и Show, для LoginLayoutTests и
LoginScreenProbeTests), beforeLayout (hook до первой разметки, только ScreenProbe),
passes (один или два прохода; один проход сохранён у DuoLoginStateViewTests,
LoginBlockUpdaterTests, LoginRitualStateTests, чтобы не менять измеряемое состояние).
Две перегрузки без размеров (1320 на 780) и с measure(chrome) покрывают остальные
сигнатуры. GC.KeepAlive(chromeRoot) в ядре для всех вариантов: на проверяемые факты
не влияет.

Изменённые файлы (все в tests/DanceLab.View.Tests):
- LoginBuild.Helpers.cs: новый, общий строитель и частный Arrange.
- LoginPanelFitsTests.Helpers.cs: удалён (BuildLogin и Arrange были его единственными
  членами); 6 читателей зовут LoginBuild.Build с явными размерами.
- LoginDuoConfirmTests.Helpers.cs: BuildLogin, Arrange, константы сняты; ContentText и
  Descendants остались; 3 читателя зовут LoginBuild.Build.
- LoginLayoutTests.cs, LoginScreenProbeTests.cs: тонкие обёртки (особое поведение:
  подача до показа экрана, hook до разметки), читатели без изменений.
- DuoLoginStateViewTests.cs, LoginBlockUpdaterTests.cs, LoginRitualStateTests.cs,
  LoginRowStabilityTests.cs: тонкие обёртки (один/два прохода), читатели без изменений.
- LoginDuoAnswerTests.cs: мёртвый метод и константы сняты (тестов в файле не менялось).
- Новые проверочные факты не добавлены, старые не сняты, тела проверок (Assert) не менялись.

Прогоны:
- до правки: View 2480 (по брифу);
- bash /c/work/dancelab/.pm/copy_test.sh f7d f7d view "FullyQualifiedName~Login":
  Passed! Failed: 0, Passed: 145, Skipped: 0 (окно игры не открывалось);
- bash /c/work/dancelab/.pm/copy_check.sh f7d f7d: сборка 0 ошибок, 0 Warning(s),
  четыре строки Passed!: Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск),
  View 2480, отказов 0, test exit 0.

Число тестов вида не изменилось: View 2480 до и после.

git diff --stat -- tests | tail -3: 14 files changed, 30 insertions(+), 311 deletions(-)
(плюс новый файл LoginBuild.Helpers.cs, 120 строк, в diff --stat не входит).

## Неверно или неточно

- В док-комментарии LoginScreenProbeTests было «экран показан до подачи», хотя тело
  подавало feed до Show: расхождение было до правки, в обёртке фраза заменена на
  «подача до показа экрана» (поведение не менялось).
- Задвоенных тел в точном смысле было два (PanelFits и DuoConfirm), но одинаковых по
  смыслу копий построения входа оказалось девять; сняты все девять, шесть оставшихся
  локальных методов BuildLogin стали тонкими обёртками над общим (брифом разрешено
  при особом состоянии: порядок подачи, hook, число проходов).

## Пропущено

Нет.


## Первый контур (ведущий, 00:06 мск)

- Сверка с брифом: одно тело построения экрана входа `LoginBuild.Build` (файл `tests/DanceLab.View.Tests/LoginBuild.Helpers.cs`), три перегрузки: размеры по умолчанию с корнем в замере, размеры по умолчанию без корня, явные размеры; параметры `feedBeforeShow`, `beforeLayout`, `passes` повторяют различия девяти прежних тел. Все девять различий сверены по дифу: подача до или после показа, один или два прохода разметки, зацепка до разметки.
- Читатели: тонкие обёртки остались в шести файлах (`DuoLoginStateViewTests`, `LoginBlockUpdaterTests`, `LoginRitualStateTests`: один проход; `LoginLayoutTests`: подача до показа; `LoginScreenProbeTests`: подача до показа и зацепка; `LoginRowStabilityTests`: обёртка без особенностей), пять файлов зовут `LoginBuild.Build` напрямую (девять вызовов), файл `LoginPanelFitsTests.Helpers.cs` удалён, тело снято из `LoginDuoConfirmTests.Helpers.cs`, мёртвый метод в `LoginDuoAnswerTests` снят. Ни один проверяемый факт не менялся: числа тестов прежние.
- Неточность отчёта: новый помощник назван в 120 строк, в файле 87 строк.
- Проверки: Login-тесты 145 из 145; полная в копии: сборка 0 предупреждений, Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск), View 2480, отказов 0.
- Для критика: обёртка в `LoginRowStabilityTests` не несёт особенностей (можно звать напрямую); в новом файле две строки `using` (`DanceLab.Core.Profiles`, `DanceLab.Core.Settings`) не нужны, предупреждений компилятора за это нет.
- Расход: один исполнитель, 45 вызовов, около 0,99 миллиона токенов (дорого для задачи в тестах; бриф требовал прочитать девять тел и решить по прочитанному).
