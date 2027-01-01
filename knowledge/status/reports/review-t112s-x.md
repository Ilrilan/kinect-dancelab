# Ревью T112s-x, первый контур

Копия C:/work/dancelab-wt/t112sx, ветка t112sx, коммит f36a5f9e (tip). Пути ниже относительные, от корня копии. Ревью read-only: сборку, тесты и player не запускал, папку data не читал.

Вердикт: блокирующего нет. Поведение не меняется, дифф целиком объясняется задачей. Замечания уровня «стоит поправить»: имя неточно для одного метода класса, устаревшая фраза в шапке класса, старое имя в живой карте архитектуры.

Отклонение от порядка брифа: дифф всех девяти файлов одним вызовом (git show -M -U12), а не по файлу за вызов: бюджет 6 вызовов не вмещает 9 файлов.

## Блокирует

Пусто.

## Стоит поправить

1. Имя GhostGeometry неточно для одного из четырёх членов: класс рендерит. Доказательство: tools/player/GhostGeometry.cs:93 «internal static void TextOnPill(DrawingContext dc, FormattedText text, double x, double y)», :95 «dc.DrawRoundedRectangle(LabelPillBrush, null, new Rect(x - 8, y - 4, text.Width + 16, text.Height + 8), 4, 4);», :96 «dc.DrawText(text, new Point(x, y));». Тест это подтверждает: tests/DanceLab.View.Tests/GhostGeometryTests.cs:12 «TextOnPill рисует подложку с полями 8/4 вокруг текста», :68 «GhostGeometry.TextOnPill(dc, text, 20, 10);». Фраза отчёта «ничего не рендерит сам» (knowledge/status/reports/T112s-x.md:6-7) и посылка брифа «сам не рендерит» для этого метода неверны. Состояния показа нет: единственное поле :17 «private static readonly Brush LabelPillBrush», замороженная кисть. Варианты на решение ПМ: перенести TextOnPill в GhostLabelPainter (производственные вызовы только там: tools/player/GhostLabelPainter.cs:30, 36) или оставить имя и поправить формулировки. Заодно tools/player/GhostCanvas.cs:19-20 называет класс по-старому: «чистые помощники отрисовки» (имя заменено, описание оставлено).

2. Устаревшая фраза в шапке переименованного класса. tools/player/GhostGeometry.cs:11-12 «Холст зовёт их через однострочные обёртки с прежними именами и сигнатурами». Обёрток в холсте нет: grep "Quad(" "ConeGeometry(" "MakeText(" "TextOnPill(" в tools/player/GhostCanvas.cs даёт exit=1 (0 строк), единственное упоминание GhostGeometry там это комментарий :20. Класс зовут напрямую GhostFigurePainter.cs:75,138,147,184 и GhostLabelPainter.cs:30,35,36. Фраза старая, но коммит переписал строку 8 этого же комментария и оставил 11-12, а задача именно про гигиену имени и комментариев класса.

3. Старое имя осталось в живой карте архитектуры (вне области grep брифа). grep по копии без папки reports: knowledge/reference/player-architecture-map.md:772 «| `GhostRenderHelpers` | 71 | `GhostRenderHelpers.cs` | Чистые помощники отрисовки GhostCanvas. (из комментария класса) | нет | `GhostFigurePainter`, `GhostLabelPainter` |»: устарели имя, файл, описание и счётчик строк. Исполнитель искал только в tools/player, tests, src (knowledge/status/reports/T112s-x.md:25-26, 35). Рядом specs/player/arch-critic-t109-change.md:588 «- [ ] T112s-x. Мелкая гигиена вне спеки: ...»: галочка не стоит, это учёт ПМ.

## Заметки

1. В корне копии лежит незакоммиченный commit-msg-1.txt (git status --short: «?? commit-msg-1.txt»). В коммите его нет; не должен попасть в следующий.
2. specs/player/architecture.md:424 упоминает старое имя внутри строки «- [x] T111f8sg1, sg2, ... ход 24.12.2026», похоже на историческую запись; контекст после 230 символов не смотрел.
3. Заголовок коммита без префикса типа, у соседних коммитов есть («docs(specs):», «docs(status):»). Правило заголовков не смотрел, вне брифа.
4. Отчёт исполнителя честно показывает перерасход бюджета: 12 вызовов по брифу, факт около 26 (knowledge/status/reports/T112s-x.md:42-44).

## Ответы по вопросам

1. S6. Старое имя в коде: grep -rnI "GhostRenderHelpers" и "RegisterLoginFlowGuards" по tools/player и tests даёт exit=1, ноль вхождений в коде и комментариях. Имя: точно для Quad (GhostGeometry.cs:20, возвращает StreamGeometry) и ConeGeometry (:40, StreamGeometry), приемлемо для MakeText (:83, FormattedText), неточно для TextOnPill (:93-97, рендерит, см. «Стоит поправить» 1). Состояния показа нет (:17, замороженная статическая кисть).
2. Переименование без поведения: да. tools/player/{GhostRenderHelpers.cs => GhostGeometry.cs} similarity 97%, изменены только :8 (первая строка комментария) и :14 (имя класса). tests/DanceLab.View.Tests/{GhostRenderHelpersTests.cs => GhostGeometryTests.cs} similarity 71%, изменены :9 (комментарий), :16 (имя класса) и 7 строк вызовов (:21, 28, 35, 42, 49, 62, 68), в каждой заменён только префикс GhostRenderHelpers. на GhostGeometry.; проверочные Assert не тронуты (:22, 29, 36, 43, 50, 51, 74). Остальные файлы: только квалификатор, GhostCanvas.cs:20 (комментарий), GhostFigurePainter.cs:75,138,147,184, GhostLabelPainter.cs:30,35,36, GhostLabelPainterTests.cs:74. Счёт сходится: 64 вставок и 26 удалений по --stat.
3. L-вне: да. В MainWindow.Flow.Login.cs удалены 5 строк: комментарий «Условия строк семейства Login до игры (T111f4c-j) регистрируются здесь.», сигнатура «internal static void RegisterLoginFlowGuards(FlowGuards guards, ILoginFlowNode node)», пустое тело и пустая строка. В Startup/WindowCommandInput.cs удалена строка «MainWindow.RegisterLoginFlowGuards(window.guards, window);» (была :84), оставшиеся вызовы :80-83 по-прежнему используют window.guards. Неиспользуемых членов не осталось: FlowGuards используется в tools/player/Flow/FlowCoordinator.cs, MainWindow.Flow.Misc.cs, .Profiles.cs, .Record.cs, .Scene.cs (git grep -c), ILoginFlowNode в MainWindow.Flow.Login.cs:25, 82, 184, 210-230. Поведение не меняется: тело было пустым.
4. Отчёт соответствует коду: обоснование имени одной фразой (:5-7), перечень незатронутого есть (:28-31), номера строк всех замен сверены и совпадают (GhostCanvas.cs:20, GhostFigurePainter.cs:75,138,147,184, GhostLabelPainter.cs:30,35,36, GhostLabelPainterTests.cs:74, WindowCommandInput.cs:80-83, MainWindow.Flow.Login.cs:82, 184). Одна неточность: «ничего не рендерит сам» (:6-7), см. «Стоит поправить» 1.
5. Да. node tools/code_size/code_size.ts 200 из корня копии: «files: 1857; over 200 code lines: 0; 151-200: 247; total code lines: 154135». git show --stat -M f36a5f9e: 9 файлов, все файлы задачи (отчёт, два переименования, GhostLabelPainterTests.cs, GhostCanvas.cs, GhostFigurePainter.cs, GhostLabelPainter.cs, MainWindow.Flow.Login.cs, WindowCommandInput.cs), commit-msg*.txt в коммите нет.

## Не подтверждено

- Прогон тестов View.Tests и сборка (TreatWarningsAsErrors, Nullable): не запускал, read-only; в отчёте исполнителя результата нет (:37-38, прогон в фоне).
- knowledge/status/reports/T112s-x.md:30 «FlowCoordinator.cs:36»: файл содержит 3 вхождения FlowGuards, номер строки не сверял.
- Прецеденты имени AxonGeometry.cs и BandFrameGeometry.cs (отчёт :7): не смотрел.
- Контекст упоминания старого имени в specs/player/architecture.md:424: строка обрезана на 230 символах.
- Правило заголовков коммитов (заметка 3).

Просмотрено: дифф 9 файлов коммита (git show -M -U12), целиком tools/player/GhostGeometry.cs и knowledge/status/reports/T112s-x.md, строки по grep в tools/player, tests, knowledge, specs; вызовов инструментов: 6
