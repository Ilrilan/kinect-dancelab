# T111f5d2b: полоса кнопок несёт команду вместо действия

Дата: 24.12.2026
Рабочая папка: C:\work\dancelab-wt\s43-bandcommand

## Сделано

1. tools/player_trial/BandItem.cs: добавлены using DanceLab.Core.Flow; два конструктора
   `BandItem(string text, CommandKind kind, string target, bool selected = false, bool isTarget = true)`
   и `BandItem(string text, CommandKind kind, string target, FrameworkElement? view, bool selected = false)`;
   свойства `CommandKind? Kind` и `string? Target`. Старые конструкторы пишут Kind = null,
   Target = null; их поведение и свойства Text, Click, Selected, IsTarget, View не менялись.
2. tools/player_trial/Band.cs, SetBand: ветка `if (item.Kind is CommandKind kind)` ставит
   `FlowDecl.SetKind(button, kind)` и `FlowDecl.SetTarget(button, item.Target!)` и не
   присоединяет ни button.Click, ни Gesture.SetAction; для кнопки с действием всё как раньше.
   Строка с button.Tag = item.IsTarget ? "band-target" : "no-gesture" осталась общей.
3. tests/DanceLab.View.Tests/BandCommandTests.cs: 6 фактов в StaRunner без окна
   (команда: GetKind/GetTarget, без Gesture.GetAction, клик не зовёт обработчиков;
   действие: GetKind null, GetAction возвращает действие, клик зовёт обработчик;
   конструкторы: старые дают Kind/Target null, новые несут вид и цель).

Проверка (bash /c/work/dancelab/.pm/copy_check.sh s43-bandcommand f5d2b): сборка без ошибок
и предупреждений; Core 924 (922 passed, 2 skipped), Capture 93, Voice 23 (22 passed, 1
skipped), View 1139 (1133 прежних + 6 новых), отказов 0.

## Неверно или неточно

- В брифе вызов `FlowDecl.SetTarget(button, item.Target)` дословно не компилируется:
  свойство Target объявлено string? по брифу, параметр SetTarget принимает string,
  TreatWarningsAsErrors включён (CS8604). Добавлен оператор `!` (цель конструктора команды
  всегда не null), вызов иначе тот же.
- Попутные правки тестов по итогам прогонов: using System.Windows.Controls.Primitives для
  ButtonBase.ClickEvent; факт про конструкторы завёрнут в StaRunner.Run, так как создаёт
  TextBlock (WPF требует STA, падение 1-го прогона).

## Пропущено

(нет)
