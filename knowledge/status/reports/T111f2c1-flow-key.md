# T111f2c1 — ядро: ключ строки и строки «назад»

## Ход работы

- 00:09 (по `date`) — старт: прочитан бриф, создан отчёт, прочитаны контракт «Ядро: автомат состояний»
  (specs/player/trial-architecture.md:91-141), таблица PlayerFlow.cs, FlowTests.cs, мосты и раздел C
  arch-facts-press.md (полный GoBack(), PreGameChrome.cs:4404-4456).
- Сверка строк Back с GoBack(): все цели `To` в таблице совпадают с ветками GoBack() (включая Record через
  LibraryRequested → Records и Views с secondRowOpen=false → Camera) — правки целей не потребовались,
  менялись только действия. Окно команд Back в раковину не подаёт и действий строк Back не регистрирует
  (MainWindow.cs:5911-5916 «Строки Back и прочие источники приходят в T111f2c — здесь не регистрируются») —
  поведение игры не меняется. FlowCoordinator.cs знает только `machine.Send(command)` — правка ему не нужна.
- Обнаружено вне списка файлов: tests/DanceLab.View.Tests/FlowCoordinatorTests.cs (строки 164-170) и
  MainWindowFlowWiringTests.cs (строка 121) строят/читают таблицу со старым типом ключа CommandKind — после
  смены ключа не компилировались. Сделал минимальную механическую правку типа ключа (поведение тестов не
  менялось; во FlowCoordinatorTests заодно ключ стал `(Press, "Start")` — ровно та цель, что и подаётся в
  команде). Отклонение от списка файлов обосновано: без него проверка брифа «сборка решения 0 ошибок»
  невыполнима; тот же триггер «перестал компилироваться из-за смены ключа», что бриф допускает для
  FlowCoordinator.cs.
- Написан код: FlowKey в FlowModel.cs; FlowMachine (Send по ключу (Kind, TargetId) для Press, (Kind, null)
  для остальных); PlayerFlow — partial-класс, сборка Table из частей в статическом конструкторе, Actions и
  States собираются по всем частям (+ состояние без строк Menu); новые файлы PlayerFlow.Screens.cs (23 экрана)
  и PlayerFlow.Play.cs (корень Play); FlowTests — 15 фактов, включая новые (а)-(г).
- Первый прогон: сборка 0/0; тесты решения — 2 падения в моих же новых фактах, обе — ошибки ожиданий теста,
  не таблицы: (1) факт (в) требовал 19 строк Back, а строк Back всего 22 (19 безусловных + 3 моста) — счётчик
  вёл все строки; (2) факт (г) требовал исчезновения CardBack, но CardBack остался действием строк Cancel
  экранов PreviewOffer/PreviewDone, которые по брифу не меняются. Исправлены ожидания теста, таблица не трогалась.
- 00:15 (по `date`) — финальный прогон: сборка 0 ошибок / 0 предупреждений; тесты решения одним вызовом
  `dotnet test <копия>/DanceLab.sln --no-build`: Core.Tests 460 прошло / 1 пропуск / 0 упало; View.Tests 331
  прошло / 0 упало; Capture.Tests 55 прошло / 0 упало; Voice.Tests 9 прошло / 1 пропуск / 0 упало. Итого
  855 прошло, 2 пропуска (до задачи: те же два), 0 упало. Дополнительный прогон одного Core.Tests по csproj
  с --no-build не состоялся («test source file ... not found») — известная особенность одиночного проекта,
  авторитетен прогон по решению.

## Итог

Сделано (все пути в копии C:/work/dancelab-wt/t111f2c1):

1. src/DanceLab.Core/Flow/FlowModel.cs — добавлен `public readonly record struct FlowKey(CommandKind Kind,
   string? TargetId)` по контракту (в файле его не было).
2. src/DanceLab.Core/Flow/FlowMachine.cs — таблица и конструктор на
   `IReadOnlyDictionary<FlowState, IReadOnlyDictionary<FlowKey, FlowEdge>>`; `Send` строит ключ
   `new FlowKey(command.Kind, command.Kind == CommandKind.Press ? command.TargetId : null)`. `Jump` и `State`
   не менялись.
3. src/DanceLab.Core/Flow/PlayerFlow.cs — `public static partial class`; сборка Table из частей один раз при
   первом обращении (статический конструктор), Actions из таблицы, States по всем частям плюс состояние без
   строк Menu (24 PreGame-экрана + корень Play = 25, внешний список не менялся). Помощник `Row(...)` принимает
   те же клетки; для не-Press ключ — (вид, null). Press-клеток в таблице нет (цели нажатия — T111f5b, там же
   расширение помощника).
4. src/DanceLab.Core/Flow/PlayerFlow.Screens.cs — новый файл, словарь строк 23 экранов до игры. Строки Back:
   19 безусловных экранов — действие HeaderBack, цели To по GoBack() (все совпали с прежними: Styles, SceneCheck,
   SceneParams, Settings, SceneSetup, Scene3d, Stub, Tutorial → Menu; Records → Styles; Record → Records;
   Views → Camera; Profile → Profiles; ProfileColours → ProfileEdit; ProfileDelete, History, NextUp, Measures →
   Profile; PreviewOffer, PreviewDone → Record); 3 условных — мосты с целью «то же состояние»: Camera →
   LegacyCameraRowBack, Profiles → LegacyCloseProfiles, ProfileEdit → LegacyCancelEditor. Строки Cancel,
   Confirm не менялись.
5. src/DanceLab.Core/Flow/PlayerFlow.Play.cs — новый файл, часть со строкой корня Play (Cancel → LegacyShake,
   без изменений).
6. tests/DanceLab.Core.Tests/FlowTests.cs — 15 фактов: прежние 11 переписаны под ключ FlowKey и 15 мостов,
   новые: (а) учебная таблица — (Press, "A") и (Press, "B") одного состояния ведут в разные состояния, третья
   цель строки не находит; (б) на всей таблице не-Press с непустой целью в команде находит ту же строку, что
   с пустой; (в) 19 безусловных Back — HeaderBack и цель буквально по GoBack() (словарь BackTargets), 3
   условных — мосты Legacy; (г) прежние имена строк Back исчезли, ProfileBack остался только строками Cancel
   (5 штук), CardBack остался строками Cancel экранов показа.
7. tests/DanceLab.View.Tests/FlowCoordinatorTests.cs и MainWindowFlowWiringTests.cs — вне списка файлов,
   механическая правка типа ключа (причина выше).

Пункт (г) брифа — судьба имён после правки:
- исчезли из таблицы: LibraryFromCard, CloseProfiles, CancelEditor, AbandonSceneSetup, LeaveSceneCheck
  (в брифе опечатка «LeaveSceneSetup» — в таблице было LeaveSceneCheck), CameraRowBack;
- остались в таблице строками Cancel (по брифу Cancel не менялись): ProfileBack — Cancel экрана Profile и
  четырёх его подвэкранов (ProfileDelete, History, NextUp, Measures); CardBack — Cancel экранов
  PreviewOffer/PreviewDone.

tools/player_trial/Flow/FlowCoordinator.cs — НЕ трогался: он зовёт `machine.Send(command)` и про ключ не
знает, компилируется без правок.

Прогнал (только в копии; build-server shutdown не выполнялся, git не трогался):
- `dotnet build C:/work/dancelab-wt/t111f2c1/DanceLab.sln -v q -nologo -p:NuitrackNet=...` — успешно,
  предупреждений: 0, ошибок: 0.
- `DOTNET_CLI_UI_LANGUAGE=en dotnet test C:/work/dancelab-wt/t111f2c1/DanceLab.sln --no-build` — одним
  вызовом: 855 прошло, 0 упало, 2 пропуска (DanceLab.Core.Tests 460/1s, DanceLab.View.Tests 331/0,
  DanceLab.Capture.Tests 55/0, DanceLab.Voice.Tests 9/1s). Пропуска — до задачи (скип-атрибуты по
  отсутствующим записям владельца).

Не подтвердил / проблемы:
- Отклонение от списка файлов брифа: правка двух тестовых файлов DanceLab.View.Tests (причина и объём —
  в «Ходе работы»; обе правки — только тип ключа, ни одного изменения поведения).
- Одиночный прогон Core.Tests по csproj с --no-build технически не состоялся («test source file not found»);
  числа приведены из прогона по решению, как требует бриф.
- Точки выше бюджета 40 минут: задача выполнена примерно за 7 минут работы (00:09-00:15).
