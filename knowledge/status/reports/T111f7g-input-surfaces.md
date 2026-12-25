# T111f7g: фичи не держат переходники ввода

Дата: 2026-12-26
Исполнитель: implementer (бриф `.pm/briefs/audit/T111f7g.md`)
Копия: `C:/work/dancelab-wt/f7g`, ветка `f7g`

## Ход работы

- Создан отчёт; файлы из п. 2 брифа прочитаны.
- П. 3: в TutorialFeature.cs рядом с ITutorialHost объявлен `internal interface ITutorialGestures`
  (Activated, Reset, Methods, LastConfirmSource, CursorVisible) с док-комментарием;
  в GestureController.cs интерфейс дописан в список базовых, тела не менялись;
  типы поля и параметров конструкторов `gestures` в TutorialFeature.cs и TutorialStepTicker.cs
  заменены на ITutorialGestures (члены `gestures.*` в коде: Activated, Reset, Methods,
  LastConfirmSource, CursorVisible: все пять в интерфейсе).
- П. 4: комментарий о Methods в GestureController.cs поправлен (маску собирает окно,
  временно сужают фичи обучения через ITutorialGestures и настроек напрямую).
- П. 5: в IVoiceGateHost член `VoiceInput` снят, объявлен `void SendVoiceCommand(VoiceCommand command);`
  с док-комментарием; тело фичи зовёт `host.SendVoiceCommand(command)`; в InputWindowHost.cs
  явная реализация заменена на пересылку `window.voiceInput.Command(command)`.
- П. 6: в VoiceGateTests.cs у HostStub и JournalHost член `VoiceInput` снят; у HostStub добавлен
  `public void SendVoiceCommand(VoiceCommand command) => InputInstance.Command(command);`
  (настоящий VoiceInput остаётся в стабе), у JournalHost: пересылка во внутренний хост.
  Числа проверок не менялись.
- П. 7: проверка остатков выполнена (результат ниже).
- П. 8: первая полная проверка упала (CS0246 `VoiceCommand` в InputWindowHost.cs: тип живёт
  в namespace DanceLab.Voice, этого using в файле не было); исправление в рамках шестёрки
  файлов: добавлен `using DanceLab.Voice;` в InputWindowHost.cs (строка 15, по алфавиту после
  DanceLab.Core.Scene). Повторная проверка: сборка без ошибок и предупреждений (0 Warning(s),
  0 Error(s)), четыре строки Passed!, отказов 0.

## Результаты проверок

- `git grep -n -w "GestureController" -- tools/player/Features/TutorialFeature.cs
  tools/player/Features/TutorialStepTicker.cs`: пусто (совпадает с ожиданием; даже
  комментариев с этим словом не осталось).
- `git grep -n -w "VoiceInput" -- tools/player/Features/VoiceGate.cs tools/player/InputWindowHost.cs`
: пусто (0 строк). Ожидание брифа «одна строка: пересылка плюс using» не выполняется
  буквально: строка пересылки содержит `window.voiceInput.Command(command)` в camelCase, а
  `-w "VoiceInput"` регистрозависим и в camelCase-имени не совпадает; строка `using
  DanceLab.Voice;` тоже не содержит слова VoiceInput. Факт проверен без `-w`: единственная
  строка с voiceInput/VoiceInput в этих двух файлах: пересылка в InputWindowHost.cs:96.
- Полная проверка `bash /c/work/dancelab/.pm/copy_check.sh f7g f7g`: build exit 0
  (0 Warning(s), 0 Error(s)), test exit 0, четыре строки Passed!:
  - Core 1085, Skipped 2, Failed 0 (DanceLab.Core.Tests)
  - Capture 93, Skipped 0, Failed 0 (DanceLab.Capture.Tests)
  - Voice 22, Skipped 1, Failed 0 (DanceLab.Voice.Tests)
  - View 2480, Skipped 0, Failed 0 (DanceLab.View.Tests)

## Итог (2026-12-26)

Сделано:
- `ITutorialGestures` объявлен в tools/player/Features/TutorialFeature.cs строки 84-103
  (сам интерфейс на строке 87), рядом с ITutorialHost, по образцу GesturePressSink, с
  док-комментарием о нуждах фич обучения: сброс на шаге, маска способов на шаг и её
  возврат, источник последнего нажатия, видимость курсора, событие нажатия цели.
- Замены типа с GestureController на ITutorialGestures: TutorialFeature.cs строка 129
  (поле `gestures`) и строка 169 (параметр конструктора TutorialFeature);
  TutorialStepTicker.cs строка 20 (поле) и строка 36 (параметр конструктора). Тела и
  вызовы членов не менялись; комментарии над полями контроллер не называли.
- GestureController.cs: интерфейс дописан в список базовых на строке 40
  (`: GesturePressSink, ITutorialGestures`), тела членов не менялись; комментарий
  строки 33-34 поправлен (окно собирает маску из настроек, временно сужают её фичи
  обучения через ITutorialGestures и настроек напрямую).
- Голос: IVoiceGateHost в VoiceGate.cs строка 41 теперь `void SendVoiceCommand(VoiceCommand command);`
  (член `VoiceInput` снят), тело строки 114 зовёт `host.SendVoiceCommand(command)`;
  InputWindowHost.cs строка 96: явная реализация `void IVoiceGateHost.SendVoiceCommand(VoiceCommand command) => window.voiceInput.Command(command);`
  плюс добавлен `using DanceLab.Voice;` (строка 15, потребовался сборке: тип VoiceCommand
  живёт в namespace DanceLab.Voice).
- Тесты VoiceGateTests.cs: HostStub строка 47 `public void SendVoiceCommand(VoiceCommand command) => InputInstance.Command(command);`
  (настоящий VoiceInput остаётся в стабе), JournalHost строка 212: пересылка во
  внутренний хост `inner.SendVoiceCommand(command)`. Числа проверок не менялись.
- Оба поиска из п. 7 и полная проверка из п. 8: см. «Результаты проверок» выше.

Неверно или неточно:
- Ожидание брифа для второго поиска («одна строка VoiceInput в InputWindowHost.cs: 
  пересылка плюс using») не выполняется буквально: фактический вывод с `-w "VoiceInput"`
  пуст, потому что строка пересылки содержит `window.voiceInput` в camelCase, а
  регистрозависимый `-w` в нём слова VoiceInput не видит; using-строки слова тоже не
  содержат. Без `-w` подтверждено: единственная строка с voiceInput в двух файлах: 
  пересылка (InputWindowHost.cs:96). Цель поиска (остатков члена нет) достигнута.
- Первая полная проверка упала на отсутствии `using DanceLab.Voice;` в InputWindowHost.cs;
  исправление в рамках шестёрки файлов брифа, поведение не менялось.

Пропущено: нет.


## Первый контур (ведущий, 00:33 мск)

- Сверка с брифом: объявлена узкая поверхность `ITutorialGestures` (пять членов: событие нажатия цели, сброс, маска способов, источник последнего нажатия, видимость курсора), её реализует `GestureController` без смены тел; типы поля и параметров фич обучения заменены, вызовы членов не менялись. У голоса член-переходник `VoiceInput` снят, заменён операцией `SendVoiceCommand`; переходник окна пересылает её в общий вход одной строкой (пришлось добавить `using DanceLab.Voice;`: тип команды живёт в другом пространстве имён). Стабы теста голоса переведены на новую операцию, числа проверок прежние. Комментарий `GestureController.cs:33-34` о писателях маски поправлен.
- Остатки: `GestureController` в двух фичах обучения не упоминается; `VoiceInput` в фиче голоса не упоминается, в переходнике окна одна строка пересылки.
- Проверки в копии: сборка 0 предупреждений; Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск), View 2480, отказов 0.
- Неточности: ожидание брифа «одна строка пересылки плюс using» считалось без учёта регистра (поиск по слову не видит `window.voiceInput` в верблюжьем регистре), цель достигнута; исполнитель сделал 37 вызовов при бюджете 35.
- Расход: один исполнитель, 37 вызовов, около 0,77 миллиона токенов.
