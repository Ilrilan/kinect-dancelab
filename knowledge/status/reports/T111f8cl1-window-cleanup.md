# T111f8cl1: зачистка со стороны окна (T111f8cl)

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/cl1-window, ветка cl1-window
Частный бриф: C:/work/dancelab/.pm/briefs/split/T111f8cl1.md

## Ход работы (дополняется)

- Прочитаны оба брифа. Поиски по пп. 1-7 выполнены: SoundValue (строка 192) и Heading (строка 13)
  без док-комментариев; у FinalSoloStack/FinalDuoGrid (строки 113-114) док-комментариев нет, шапка
  типа про карточку итога вдвоём не говорит; в MainWindow*.cs читателей у StartGateWanted
  (MainWindow.PlayGate.cs:56) и StepDuoHead (MainWindow.Duo.cs:40) нет, над обеими строками
  док-комментариев нет; блоки комментариев в MainWindow.Input.cs на строках 209 и 222.
- Внесены правки по всем семи пунктам (8 точечных замен). usings в InputWindowHost.cs: 27 -> 8,
  оставлены System.Collections.Generic, System.Windows, System.Windows.Controls, DanceLab.Capture,
  DanceLab.Core.Flow, DanceLab.Core.Gestures, DanceLab.Core.Play, DanceLab.Core.Scene (проверено
  по определениям типов: Stage, PreGameScreen - Core.Flow; PointingState - Core.Gestures;
  BodySpot, PlayerSlots - Core.Play; ScreenPlane - Core.Scene; SkeletonFrame - Capture;
  VoiceStatus, UiMode, RecordEntry, Options, InputOptions, PlayerSession, SessionJournal,
  VoiceController, VoiceInput, GameChrome, GhostCanvas - сам namespace PlayerTrial).
- Пункт 3, уточнение: у обоих членов док-комментариев не было, поэтому комментарий создан с
  предписанной первой строкой; для FinalSoloStack добавлена вторая строка-уточнение, чтобы
  комментарий был правдой (стек показывается в соло, вдвоём - FinalDuoGrid).
- Первая сборка по неверному имени player_trial.csproj дала MSB1009; правильное имя
  tools/player_trial/PlayerTrial.csproj. Первая сборка после снятия StepDuoHead упала:
  error CS0103 в Regression/Drivers.cs(89) - файл оказался partial class MainWindow (строка 19),
  то есть читателем пересылки. Строка MainWindow.Duo.cs:40 возвращена (правило пункта 7:
  если читатель есть - оставить). StartGateWanted остаётся снятой: пересборка ошибок не дала.
- Пересборка PlayerTrial.csproj: exit 0, ошибок и предупреждений 0. Пары строк для Duo после
  возврата: pairs 0 (дифф пуст). Замеры locfile до/после сняты.
- Самопроверка отступов ведётся против базы 6104e53b (состояние до правок): ПМ фиксирует
  промежуточные коммиты в копии, дифф против HEAD уже пуст.

## Сделано

- Пункт 1, tools/player_trial/DebugPanelView.cs: добавлен док-комментарий над SoundValue
  (строка 192, отступ 8 пробелов, текст брифа без изменений, разбит на 4 строки).
- Пункт 2, tools/player_trial/Attempt/IAttemptBody.cs: добавлен док-комментарий над Heading
  (строка 13, текст брифа без изменений, 3 строки).
- Пункт 3, tools/player_trial/FinalScreenView.cs: созданы док-комментарии FinalSoloStack
  (строка 113) и FinalDuoGrid (строка 114), первая строка предписанная, плюс уточняющая строка.
- Пункт 4, tools/player_trial/Input/InputWindowHost.cs: usings 27 -> 8 строк; оставлены
  System.Collections.Generic, System.Windows, System.Windows.Controls, DanceLab.Capture,
  DanceLab.Core.Flow, DanceLab.Core.Gestures, DanceLab.Core.Play, DanceLab.Core.Scene;
  сборка tools/player_trial/PlayerTrial.csproj без ошибок и предупреждений (exit 0).
- Пункт 5, tools/player_trial/MainWindow.Input.cs: в двух блоках (строки 209 и 222)
  «явные реализации ниже» заменено на «явные реализации в Input/InputWindowHost.cs, T111f8in4»;
  остальной текст блоков, отступы и знаки комментария прежние.
- Пункт 6, tools/player_trial/MainWindow.PlayGate.cs: строка 56 StartGateWanted снята
  (читателей нет; док-комментария над ней не было); из трёх пустых строк вокруг осталась одна.
- Пункт 7, tools/player_trial/MainWindow.Duo.cs: строка 40 StepDuoHead оставлена на месте,
  читатель есть (см. «Неверно или неточно»).

Самопроверка отступов (git diff против базы 6104e53b, пары строк):
- DebugPanelView: pairs 4, same 0, wsonly 0, differs 0, unpaired 4
- IAttemptBody: pairs 3, same 0, wsonly 0, differs 0, unpaired 3
- FinalScreenView: pairs 4, same 0, wsonly 0, differs 0, unpaired 4
- InputWindowHost: pairs 19, same 0, wsonly 0, differs 0, unpaired 19
- MainWindow.Input: pairs 2, same 2, wsonly 0, differs 0, unpaired 0
- MainWindow.PlayGate: pairs 3, same 0, wsonly 0, differs 0, unpaired 3
- MainWindow.Duo: pairs 0 (строка возвращена, дифф против базы пуст)
Требование wsonly 0 выполнено по всем файлам.

Размеры, locfile.cjs (строки кода, до -> после):
- DebugPanelView.cs: 156 -> 156; IAttemptBody.cs: 16 -> 16; FinalScreenView.cs: 143 -> 143
  (док-комментарии счётчик кода не учитывает);
- InputWindowHost.cs: 126 -> 107; MainWindow.Input.cs: 135 -> 135; MainWindow.PlayGate.cs: 44 -> 43.

Полная проверка, bash /c/work/dancelab/.pm/copy_check.sh cl1-window cl1: build exit 0,
строк error 0 (предупреждений 0); четыре строки Passed!: Core 1085 (пропущено 2),
Capture 93, Voice 22 (пропущено 1), View 2475; Failed 0, test exit 0.
Числа до правок (ожидания брифа): Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск).
Дифф против базы содержит только 6 файлов брифа и файл отчёта, тесты не тронуты,
число тестов View правками не менялось.

## Неверно или неточно

- Пункт 7: бриф считал упоминание StepDuoHead в Regression/Drivers.cs однофамильцем из другого
  класса; фактически Drivers.cs - ещё одна часть partial class MainWindow (строка 19), и вызов
  на строке 89 разрешался в снятую пересылку. Сборка без строки падала (error CS0103,
  Drivers.cs(89,17)), поэтому по правилу пункта «если читатель есть, оставь» строка возвращена.
- Пункт 6: пересылка StartGateWanted снята; других ошибок сборка не показала, читателей нет.
- Пункт 3: у обоих членов док-комментариев не было, поэтому предписанная строка добавлена
  созданием комментария; в каждый добавлена вторая короткая строка, чтобы комментарий был
  правдой (соло показывает этот стек, вдвоём FinalDuoGrid).
- Пункт 4: компилятор не помечает неиспользуемые usings, поэтому «каждая оставленная строка
  нужна» подтверждена анализом определений типов и сборкой после снятия 19 строк.
- Самопроверка git diff выполнена против базы 6104e53b, а не против HEAD: ведущий фиксирует
  промежуточные коммиты в копии (чекпойнт 055dd827), дифф против HEAD уже поглощён снимком.
- Первая попытка сборки по имени player_trial.csproj из брифа дала MSB1009; фактическое имя
  файла PlayerTrial.csproj.

## Пропущено

- Нет.


## Первый контур ведущего (20:10 мск)

Проверено по копии cl1-window против базы 6104e53b (контрольные точки хартбита в копии сложены к базе до просмотра).

- Порог по журналам копии: сборка без ошибок и предупреждений, четыре строки прохождений, отказов 0, вида 2475.
- Дифф прочитан целиком: шесть файлов, 13 добавленных и 24 снятые строки, все по пунктам брифа.
- Парность строк: 35 пар, изменившихся только пробелами 0.
- Размеры: InputWindowHost.cs 126 -> 107, MainWindow.PlayGate.cs 44 -> 43, остальные без изменения числа строк кода.

Принятые отклонения

- Пункт 7 снят исполнителем: бриф ведущего ошибочно назвал файл Regression/Drivers.cs посторонним, а это ещё одна часть класса окна, и вызов StepDuoHead на строке 89 читает пересылку. Пересылка оставлена, это правильно.
- В два новых док-комментария FinalScreenView добавлено по второй строке (кто что показывает в соло и вдвоём), чтобы комментарий был полной правдой.
- Имя проекта в брифе было неточным (player_trial.csproj; на деле PlayerTrial.csproj), исполнитель нашёл правильное имя сам.

Замечания критику

- Четыре новых док-комментария стоят внутри ряда свойств без пустой строки сверху; на чтение не влияют.
