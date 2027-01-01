# Player: внутренние шаги экранов до игры в таблице переходов

> Status: realisation
> Parent: [architecture.md](architecture.md) (задача T111f4)

Внутренние шаги экранов до игры (стадии настройки сцены, точки быстрой проверки, шаги обучения, страницы настроек и полосы параметров, ряд второго ракурса, ситуации входа, происхождение списков профилей и редактора) описаны именованными шагами экранов в таблице переходов. Строки-мосты сняты: каждую команду экрана ведёт строка таблицы, а переходы по часам, решателю сцены и трекерам идут событиями с источником `Program`. Поведение игры сохраняется.

Сценарии поведения: существующие, новых нет: [scene.md](scene.md), [duel.md](duel.md), [gesture-menu.md](gesture-menu.md), [settings.md](settings.md), [player.md](player.md), [dance-flow.md](dance-flow.md) (S106). Проект контракта составлен ведущим проекта 25.12.2026 по семи разведкам кода (`knowledge/status/reports/facts-t111f4-bridges.md`, `facts-t111f4-scene.md`, `facts-t111f4-tutorial-settings.md`, `facts-t111f4-login-profiles.md`, `facts-t111f4-mechanism.md`, `facts-t111f4-paths2.md`, `facts-t111f4-login-states.md`) с решениями по умолчанию, показан владельцу; разобран архитектурным критиком 25.12.2026 (`knowledge/status/reports/arch-critic-pregame-states.md`, вердикт «принять с замечаниями»): пять обязательных правок внесены, замечания задачам вынесены в раздел «Требования к задачам и брифам».

---

## Механизм

Шаг экрана это `FlowState.Step` при `Stage.PreGame`; в журнале состояние пишется `PreGame.<Экран>.<Шаг>`, экран без шагов пишется как прежде (`PreGame.Styles`). Правила родительского контракта действуют все; ниже только то, что добавляется.

1. Линза читает шаг. Вне ступени `Play` координатор перед командой читает у окна не только экран, но и шаг: читатель шага регистрирует семейство экрана в своём файле окна (`MainWindow.Flow.<семейство>.cs`), читатель берёт шаг из данных фичи или вида, которые уже есть (стадия настройки, номер точки, шаг обучения, страница, состояние ряда, ситуация входа). Экран без читателя даёт пустой шаг. События «состояние изменилось» нет и не заводится: автомат следует за окном, как и прежде. Источник истины один: вне ступени `Play` это данные фичи и вида, автомат их проекция; строки ведут команды, а не данные. Чтение экрана и шага остаётся временной линзой родительского контракта: задача T111f5d снимает её вместе с последним писателем экранов, и тогда шаги читаются у автомата. Читатели шага пользуются только объявленными поверхностями фич и вида, закрытых полей не трогают.
2. Клетки экрана и клетки шага. Строка, объявленная для экрана (пустой шаг), действует на каждом шаге этого экрана. Строка, объявленная для шага, заменяет на этом шаге клетку экрана с тем же ключом. Сборщик таблицы копирует клетки экрана в каждый шаг экрана при сборке, машина и координатор не меняются.
3. Сверка исхода у всех строк. Мостов в таблице нет, поэтому после каждого действия линза читает цель строки: экран всегда; шаг тогда, когда строка его называет и у экрана цели есть читатель шага. Расхождение даёт окончание «; окно осталось: <имя>», как сегодня. Цель без шага на экране с шагами (поправка 25.12.2026, решение ведущего по умолчанию, показано владельцу): шаг цели определяет окно по своим данным (возврат туда, откуда открыли; «тот же шаг»; шаг по данным читателя), автомат принимает шаг окна перед следующей командой молча, строки «шаг догнан» не пишет. Строка называет шаг целью, когда шаг определён самой строкой (кнопка ведёт на конкретный шаг).
4. События до игры. Новые виды команд с единственным источником `Program`: `Elapsed` (истекли часы шага: выдержка на месте, пауза круга, показ итога), `SceneSolved` (решатель полной настройки вычислил исход), `SceneCheckPoint` (принята точка быстрой проверки), `TutorialStepDone` (жест шага обучения выполнен верно), `LoginOutcome` (счёт входа сменил фазу или исход, тела входа вдвоём пропали из кадра). Событие `StopPoseFired` используется повторно на шаге обучения «Стоп». Данные события едут в `TargetId` (исход решателя, номер точки, имя исхода счёта), условия строк их читают. Фича подаёт событие через узкую поверхность по образцу `IAttemptFlow`; источники ввода подать эти виды не могут. Любая смена данных шага, случившаяся без команды (часы, решатель, трекеры), подаётся событием в том же методе, который меняет данные.
5. Действия это существующие методы фич и вида. Каждое действие оставляет окно на шаге-цели строки. Тело действия не пишет шаг автомата. Там, где тело прежде выбирало путь по данным, у строки есть варианты с условиями, и условие с действием читают одни данные через общий именованный предикат.
6. Строки «тот же шаг». На ступени до игры строка, ведущая из шага в тот же шаг, допустима: действие меняет только данные внутри экрана (вкладку, страницу, вопрос места, закрепление профиля за местом). Так сегодня работают строки «тот же экран». Правило «клеток „тот же шаг“ нет» относится к выбору шага хода танца и здесь не нарушается: цель у варианта одна. Граница: в строке «тот же шаг» цель названа явно; действие меняет только данные внутри экрана или подаёт следующую команду, но не показывает другой экран и не выбирает экран по флагам.
7. Ответы головой. Пары ответов вида (`HeadAnswer`) на экранах входа, проверки сцены, параметров сцены, настройки сцены и настроек снимаются: кивок это команда `Confirm`, покачивание это команда `Cancel`, их ведут строки таблицы. На экране без ответа строки для команды нет, команда ничего не делает.
8. Вход вдвоём по местам. Правило ответов мест остаётся чистой функцией ядра (`DanceLoginAnswers.Decide`) и таблицей не дублируется. Исходы трекеров места (кивок и покачивание тела своего места) и голосовой ответ без места фича пропускает через правило и подаёт результат теми же командами, что кнопки места: «Играть вдвоём» (`Duo.Play`), «Войти одному» (`Duo.Solo:<место>`), «Это я» (`Duo.SlotAccept:<место>`), «Выбрать профиль» (`Duo.SlotProfile:<место>`), «Новый профиль» (`Duo.SlotNewProfile:<место>`), вопрос «войти одному?» (`Duo.AskSolo:<место>`, только источник `Program`). Виды мест, флаги вопросов и закреплённые профили остаются данными фичи.

## Шаги экранов

| Экран | Шаг | Что на экране | Откуда линза читает шаг |
|---|---|---|---|
| SceneSetup | `Diagonal` | подсказка диагонали, ступени и «Дальше ›» | стадия настройки |
| SceneSetup | `Ready` | «Повторяйте за призраком», «Готов» | стадия настройки |
| SceneSetup | `Place` | «Встаньте на место», полосы нет | стадия настройки |
| SceneSetup | `Points` | показы точек, полосы нет (номер круга остаётся данным фичи) | стадия настройки |
| SceneSetup | `Retry` | «Повторить показ» | стадия настройки |
| SceneSetup | `AccuracyLow` | «Повторить настройку», «Сохранить как есть» | стадия настройки |
| SceneSetup | `Done` | итог, «Готов» | стадия настройки |
| SceneCheck | `NoScreen` | «Экран телевизора ещё не настроен», «Настроить сцену», «Позже» | флаги проверки |
| SceneCheck | `Point1`, `Point2`, `Point3` | точка N из трёх, кольцо удержания, «Позже» | флаги и номер точки |
| SceneCheck | `Failed` | итог выше допуска, «Настроить сцену», «Позже» | флаги проверки |
| SceneCheck | `Done` | итог «сцена верна», «Позже» | флаги проверки |
| SceneParams | `Diagonal` | ступени диагонали, «Высота сенсора ›», «Сохранить» | режим полосы, наличие сцены |
| SceneParams | `Height` | «− 1 см», «+ 1 см», «по сенсору», «‹ Диагональ», «Сохранить» | режим полосы |
| SceneParams | `NoScene` | «Сцена не настроена», «Настроить сцену» | наличие сцены |
| Tutorial | `Point`, `Nod`, `SideArm`, `Foot`, `Hold`, `Shake`, `Stop` | шаг обучения | шаг обучения фичи |
| Settings | `Hold` | страница «Удержание позы и жеста» | страница настроек |
| Settings | `Methods` | страница «Способы подтверждения» | страница настроек |
| Camera | `Main` | основной ряд положений | признак открытого второго ряда |
| Camera | `Second` | ряд второго ракурса | признак открытого второго ряда |
| Profiles | `Plain` | список «Кто играет», открытый шапкой; адрес возврата остаётся данным вида | флаги мест и перезаписи |
| Profiles | `FromLogin` | список, открытый рядом входа | адрес возврата равен Login |
| Profiles | `DuoSlot` | список для выбора профиля места | выбираемое место |
| Profiles | `Remeasure` | список внутри перезаписи мерок | идентификатор перезаписи |
| Profile | `Plain` | карточка профиля | выбираемое место |
| Profile | `DuoSlot` | карточка профиля для места | выбираемое место |
| ProfileEdit | `New` | создание профиля со входа | идентификатор редактируемого, режим создания |
| ProfileEdit | `DuoNew` | создание профиля для места | режим создания для места |
| ProfileEdit | `NewFromList` | создание профиля из списка | прежний экран редактора |
| ProfileEdit | `Edit` | правка профиля | идентификатор редактируемого |
| Login | `Counting` | счёт входа, ряда кнопок нет | фаза счёта, сенсор, режим входа |
| Login | `Question` | «В кадре двое. Играем вдвоём?», «Да, вдвоём», «Нет, один» | вопрос входа вдвоём |
| Login | `NoSensor` | «Выбрать профиль» без сенсора | признак сенсора |
| Login | `Done.Known`, `Done.Suggest`, `Done.None` | счёт окончен, ряд по совпадению | фаза счёта и совпадение |
| Login | `TimedOut.Known`, `TimedOut.Suggest`, `TimedOut.None` | счёт не окончен по времени, ряд по совпадению | фаза счёта и совпадение |
| Login | `Remeasure` | перезапись мерок, «Отмена» | режим перезаписи |
| Login | `Duo` | вход вдвоём: два места, свои вопросы и кнопки | режим входа вдвоём |

Экраны без шагов: Menu, Styles, Records, Record, Views, ProfileColours, ProfileDelete, History, NextUp, Measures, PreviewOffer, PreviewDone, Scene3d, Stub.

Читатель шага входа считает ситуацию из тех же значений, что ключ ряда кнопок вида (`PreGameChrome.Login.cs`, `loginButtonsKey`): режим перезаписи, режим вдвоём, вопрос входа вдвоём, признак сенсора, фаза счёта, узнано, предложено.

## Таблица переходов

Запись «A → B» в колонке цели: шаг-цель на том же экране. «Вход» в колонке цели: запись четырёх вариантов после входа игрока, которую сборщик таблицы разворачивает в четыре строки в заданном порядке (условие `TutorialDue` ведёт на Tutorial, `SceneCheckNoScreen` на SceneCheck.NoScreen, `SceneCheckWanted` на SceneCheck.Point1, безусловная на Menu идёт последней); в собранной таблице это четыре настоящие строки, у каждой ровно одна цель. В строках самого экрана обучения (кнопка «Пропустить», поза остановки на шаге Stop) вариант с `TutorialDue` отсутствует: обучение только что пройдено или пропущено, окно показывает меню и зовёт быструю проверку сцены; там три варианта: `SceneCheckNoScreen` на SceneCheck.NoScreen, `SceneCheckWanted` на SceneCheck.Point1, безусловная на Menu.

### Настройка сцены (экран SceneSetup)

| Шаг | Команда | Условие | Цель | Действие |
|---|---|---|---|---|
| Diagonal | Confirm | | Ready | SceneSetup.Next |
| Diagonal | Press SceneSetup.Next | | Ready | SceneSetup.Next |
| Ready | Confirm | | Points | SceneSetup.Points |
| Ready | Press SceneSetup.Ready | | Points | SceneSetup.Points |
| Place | Elapsed | | Points | SceneSetup.Points |
| Points | SceneSolved | SceneSolvedRetry | Retry | SceneSetup.Retry |
| Points | SceneSolved | SceneSolvedPlace | Place | SceneSetup.Place |
| Points | SceneSolved | SceneSolvedSaved | Done | SceneSetup.Done |
| Points | SceneSolved | SceneSolvedSecondRound | Points (тот же шаг: пауза круга) | SceneSetup.RoundPause |
| Points | SceneSolved | SceneSolvedAccuracyLow | AccuracyLow | SceneSetup.AccuracyLow |
| Points | Elapsed | SceneSetupPauseOver | Place (второй круг, центр) | SceneSetup.SecondRound |
| Retry | Confirm | | Points | SceneSetup.Points |
| Retry | Press SceneSetup.Retry | | Points | SceneSetup.Points |
| AccuracyLow | Confirm | AccuracyLowNodAllowed | Ready | SceneSetup.Restart |
| AccuracyLow | Press SceneSetup.Restart | | Ready | SceneSetup.Restart |
| AccuracyLow | Cancel | | Done | SceneSetup.Keep |
| AccuracyLow | Press SceneSetup.Keep | | Done | SceneSetup.Keep |
| Done | Confirm | | Menu | SceneSetup.Finish |
| Done | Press SceneSetup.Finish | | Menu | SceneSetup.Finish |
| Done | Elapsed | | Menu | SceneSetup.Finish |
| любой | Back | | Menu | HeaderBack |

Клетка Press SceneSetup.DiagonalStep:<ступень> объявлена строкой шага Diagonal, на остальных шагах её нет (кнопки полосы объявлены на своих шагах, T111f4d, часть a). На Diagonal, Ready, Retry и Done команды Cancel строки не имеют (сегодня покачивание ничего не делает).

Исход решателя едет в `TargetId` события `SceneSolved` одним из пяти имён: `Retry` (показы места не считаются), `Place` (место решено, в круге есть следующее), `Saved` (конец круга в допуске, сцена записана), `SecondRound` (конец круга вне допуска, круг не последний: пауза круга), `AccuracyLow` (конец круга вне допуска, круг последний). Решатель и тики пишут данные (результаты решателя, запись сцены, концы выдержек и пауз) и подают событие; шаг экрана меняет только действие строки. Пока пауза круга идёт, тик ничего не подаёт.

Поправка таблицы 25.12.2026 (сверка с кодом до задач часов и решателя): добавлен вход в шаг `AccuracyLow` (решатель после последнего круга); после паузы круга настройка идёт на шаг места `Place` второго круга (прежде было записано `Points`); пауза круга получила условие `SceneSetupPauseOver`, второй круг и низкая точность получили явные условия; пауза круга получила своё действие `SceneSetup.RoundPause`.

### Быстрая проверка (экран SceneCheck)

| Шаг | Команда | Условие | Цель | Действие |
|---|---|---|---|---|
| NoScreen | Confirm | | SceneSetup.Diagonal | SceneSetup.Requested |
| NoScreen | Cancel | | Menu | SceneCheck.Skipped |
| NoScreen | Press SceneSetup.Requested | | SceneSetup.Diagonal | SceneSetup.Requested |
| NoScreen | Press SceneCheck.Skipped | | Menu | SceneCheck.Skipped |
| Point1 | SceneCheckPoint | | Point2 | SceneCheck.PointTaken |
| Point2 | SceneCheckPoint | | Point3 | SceneCheck.PointTaken |
| Point3 | SceneCheckPoint | SceneCheckPassed | Done | SceneCheck.Passed |
| Point3 | SceneCheckPoint | | Failed | SceneCheck.Failed |
| Failed | Confirm | | SceneSetup.Diagonal | SceneSetup.Requested |
| Failed | Cancel | | Menu | SceneCheck.Skipped |
| Failed | Press SceneSetup.Requested | | SceneSetup.Diagonal | SceneSetup.Requested |
| Failed | Press SceneCheck.Skipped | | Menu | SceneCheck.Skipped |
| Done | Elapsed | | Menu | SceneCheck.Skipped |
| любой | Press SceneCheck.Skipped | | Menu | SceneCheck.Skipped |
| любой | Back | | Menu | HeaderBack |

На Point1, Point2, Point3 и Done команды Confirm и Cancel строки не имеют.

Поправка таблицы 25.12.2026 (08:05, перед задачей быстрой проверки): имена действий приведены к правилу имени цели. Кивок и кнопка «Настроить сцену» зовут действие кнопки (`SceneSetup.Requested`); покачивание, кнопка «Позже» и автоуход итога зовут действие кнопки «Позже» (`SceneCheck.Skipped`). Три действия события точки получают свои имена: `SceneCheck.PointTaken`, `SceneCheck.Passed`, `SceneCheck.Failed`. Кнопка «Настроить сцену» есть только на шагах NoScreen и Failed, «Позже» на всех шагах, строка Back остаётся в строке экрана. Читатель шага читает данные фичи проверки: итог стоит на экране (срок итога задан) даёт Done; проверка не идёт и экрана сцены нет даёт NoScreen; проверка не идёт и итог выше допуска даёт Failed; иначе номер точки даёт Point1, Point2 или Point3. Условие `SceneCheckPassed` читает ту же среднюю ошибку по зафиксированным точкам, что решает итог.

### Параметры сцены (экран SceneParams)

| Шаг | Команда | Условие | Цель | Действие |
|---|---|---|---|---|
| NoScene | Confirm | | SceneSetup.Diagonal | SceneSetup.Requested |
| NoScene | Press SceneSetup.Requested | | SceneSetup.Diagonal | SceneSetup.Requested |
| Diagonal | Press SceneParams.Height | | Height | SceneParams.Height |
| Height | Press SceneParams.DiagonalMode | | Diagonal | SceneParams.DiagonalMode |
| Height | Press SceneParams.HeightDown, HeightUp, HeightBySensor | | Height | одноимённые действия (T111f5d2zE) |
| Diagonal | Press SceneParams.DiagonalStep:<ступень> | | Diagonal | одноимённое действие |
| Diagonal, Height | Press SceneParams.Save | | тот же шаг | SceneParams.Save |
| любой | Cancel | | Menu | ShowMenu |
| любой | Back | | Menu | HeaderBack |
| Menu | Press SceneParams.Open | SceneParamsNoScene, иначе | SceneParams.NoScene, SceneParams.Diagonal | SceneParams.Open |

Поправка 25.12.2026 (07:45, перед задачей полосы параметров): действия строк Press названы по ключу цели, как в коде (`SceneSetup.Requested`, `SceneParams.Height`, `SceneParams.DiagonalMode`); добавлена клетка входа на экран с двумя вариантами (при показе экрана полоса сбрасывается на диагональ). Мост Confirm с действием `LegacyHeadYes` на строке экрана снимается: кивок ведёт строкой шага NoScene.

### Обучение (экран Tutorial)

`X → Y` в таблице ниже читается так: строка действительна на каждом шаге X, где следующий шаг плана Y включён; «иначе Shake» это безусловный вариант, последний в списке.

| Шаг | Команда | Условие | Цель | Действие |
|---|---|---|---|---|
| Point | Elapsed | TutorialNextNod, TutorialNextSideArm, TutorialNextFoot, TutorialNextHold, иначе | Nod, SideArm, Foot, Hold, Shake | Tutorial.Step |
| Nod | TutorialStepDone | TutorialNextSideArm, TutorialNextFoot, TutorialNextHold, иначе | SideArm, Foot, Hold, Shake | Tutorial.Step |
| SideArm | TutorialStepDone | TutorialNextFoot, TutorialNextHold, иначе | Foot, Hold, Shake | Tutorial.Step |
| Foot | TutorialStepDone | TutorialNextHold, иначе | Hold, Shake | Tutorial.Step |
| Hold | TutorialStepDone | | Shake | Tutorial.Step |
| Shake | Cancel | | Stop | Tutorial.Step |
| Stop | StopPoseFired | SceneCheckNoScreen, SceneCheckWanted, иначе | SceneCheck.NoScreen, SceneCheck.Point1, Menu | Tutorial.Finish |
| любой | Press Tutorial.Skip | SceneCheckNoScreen, SceneCheckWanted, иначе | SceneCheck.NoScreen, SceneCheck.Point1, Menu | Tutorial.Finish |
| любой | Back | | Menu | HeaderBack |

`Tutorial.Step` зовёт `StartTutorialStep` с именем шага-цели строки. На шаге Shake покачивание идёт командой Cancel от жеста и голоса, как сегодня.

Поправка таблицы 25.12.2026 (07:20, найдена при подготовке задач семейства профилей): у кнопки «Пропустить» и позы остановки снят вариант `TutorialDue`; в части a он вёл автомат на шаг обучения, когда окно после окончания обучения показывает меню и зовёт быструю проверку сцены (`FinishTutorial`), то есть расхождение с реальным путём. Условия `SceneCheckNoScreen` и `SceneCheckWanted` читаются без требования открытого меню: условие читается до действия, экран команды любой, а после действия окно всегда показывает меню, и проверка открывается из него (в части a требование открытого меню было скопировано из `OpenSceneCheckAfterLogin`, где оно относится к моменту после показа меню). Исправление входит в задачу T111f4f часть b. Шаги Nod, SideArm, Foot и Hold событие `TutorialStepDone` подаёт фича, когда жест на учебной кнопке совпал со способом шага (сегодня она в этом месте зовёт `NextTutorialStep` сама).

Ответ владельца 25.12.2026 (11:55) на вопрос 07:07 о клетке «Пропустить» и позе остановки обучения («один безусловный переход в меню»: да, записать в контракт то, что есть на самом деле). После поправки 07:20 вопрос закрыт без смены поведения: варианты `SceneCheckNoScreen` и `SceneCheckWanted` достижимы, потому что после обучения окно показывает меню и тут же зовёт быструю проверку сцены (`FinishTutorial`, S114, T110d); строки «Пропустить» и позы остановки остаются с тремя вариантами, как записано в таблице, и контракт уже описывает то, что есть на самом деле. Один безусловный переход в меню означал бы отказ от проверки сцены после обучения: это смена поведения, в итоговую зачистку не входит.

### Настройки, ряд ракурса

| Шаг | Команда | Условие | Цель | Действие |
|---|---|---|---|---|
| Settings.Hold | Press Settings.MethodsPage | | Settings.Methods | Settings.MethodsPage |
| Settings.Methods | Press Settings.HoldPage | | Settings.Hold | Settings.HoldPage |
| Settings.Hold | Press Settings.HoldStep:<n> | | Settings.Hold | одноимённое действие |
| Settings.Methods | Press Settings.MethodToggle:<n> | | Settings.Methods | одноимённое действие |
| Settings (оба шага) | Cancel | | Menu | ShowMenu |
| Settings (оба шага) | Back | | Menu | HeaderBack |
| Views | Press Camera.SecondRow | | Camera.Second | Camera.SecondRow |
| Camera.Second | Press Camera.MainRow | | Camera.Main | Camera.MainRow |
| Camera.Second | Back, Cancel | | Camera.Main | Camera.RowBack |
| Camera.Main | Back, Cancel | | Record | Camera.RowBack |
| Camera (оба шага) | Press Camera.Pick:<ракурс> | | Record | одноимённое действие |
| Menu | Press Settings.Open | | Settings.Hold | Settings.Open |
| Record | Press Record.Camera | CameraSecondRowOpen, иначе | Camera.Second, Camera.Main | Record.Camera |
| Views | Cancel | CameraSecondRowOpen, иначе | Camera.Second, Camera.Main | ShowCamera |
| Views | Back | | Camera.Main | HeaderBack |

Вход на экран с шагами называет шаг цели (правило 3 механизма, сверка исхода сравнивает экран и шаг). Экран настроек открывается на странице удержания (показ экрана ставит первую страницу); экран ракурса открывается в том ряду, который был открыт прежде (ряд второго ракурса остаётся данным вида, его читает читатель шага), «Назад» с экрана ракурсов сбрасывает ряд и ведёт в основной ряд, «Отмена» с экрана ракурсов (ShowCamera) ряд не сбрасывает и ведёт в тот ряд, который был открыт (поправка 25.12.2026, 07:50, по наблюдению исполнителя задачи). Поправка 25.12.2026 (07:25): три последние строки таблицы прежде вели на экран без шага, сверка исхода писала бы «окно осталось» на каждом таком переходе; общий тест ядра требует, чтобы шаг, названный строкой цели на экран с шагами, был объявлен; цель без шага допустима, когда шаг определяет окно (правило 3 механизма, поправка 25.12.2026).

### Профили и редактор

| Шаг | Команда | Условие | Цель | Действие |
|---|---|---|---|---|
| Profiles.Plain | Back, Cancel, Press Profile.Close | ProfilesReturn<Экран> (по одному условию на каждый экран вне поддерева профилей, кроме Login) | тот экран | Profile.Close |
| Profiles.Plain | Press Profile.New | | ProfileEdit.NewFromList | Profile.New |
| Profiles.Plain | Press Profile.Card:<id> | | Profile.Plain | Profile.Card:<id> |
| Profiles.FromLogin | Back, Cancel, Press Profile.Close | | Login | Profile.Close |
| Profiles.FromLogin | Press Profile.New | | ProfileEdit.NewFromList | Profile.New |
| Profiles.FromLogin | Press Profile.Card:<id> | | Profile.Plain | Profile.Card:<id> |
| Profiles.DuoSlot | Back, Cancel, Press Profile.Close | | Login | Profile.Close |
| Profiles.DuoSlot | Press Profile.New | | ProfileEdit.NewFromList | Profile.New |
| Profiles.DuoSlot | Press Profile.Card:<id> | | Profile.DuoSlot | Profile.Card:<id> |
| Profiles.Remeasure | Back, Cancel, Press Profile.Close | | Profile.Plain | Profile.Close |
| Profiles.Remeasure | Press Profile.New | | ProfileEdit.NewFromList | Profile.New |
| Profiles.Remeasure | Press Profile.Card:<id> | | Profile.Plain | Profile.Card:<id> |
| Profile.Plain | Press Profile.Select:<id> | TutorialDue | Tutorial.Point | Profile.Select:<id> |
| Profile.Plain | Press Profile.Select:<id> | иначе | Menu | Profile.Select:<id> |
| Profile.DuoSlot | Press Profile.Select:<id> | | Login.Duo | Profile.Select:<id> |
| Profile (оба шага) | Cancel | | Profiles (шаг по данным читателя) | ProfileBack |
| Profile (оба шага) | Back | | Profiles (шаг по данным читателя) | HeaderBack |
| ProfileEdit.New | Press Profile.Save | TutorialDue | Tutorial.Point | Profile.Save |
| ProfileEdit.New | Press Profile.Save | иначе | Menu | Profile.Save |
| ProfileEdit.New | Press Profile.EditCancel, Cancel, Back | | Login | Profile.EditCancel |
| ProfileEdit.DuoNew | Press Profile.Save | | Login.Duo | Profile.Save |
| ProfileEdit.DuoNew | Press Profile.EditCancel, Cancel, Back | | Login.Duo | Profile.EditCancel |
| ProfileEdit.NewFromList | Press Profile.Save | TutorialDue | Tutorial.Point | Profile.Save |
| ProfileEdit.NewFromList | Press Profile.Save | иначе | Menu | Profile.Save |
| ProfileEdit.NewFromList | Press Profile.EditCancel, Cancel, Back | | Profiles (шаг по данным читателя) | Profile.EditCancel |
| ProfileEdit.Edit | Press Profile.Save | | Profile.Plain | Profile.Save |
| ProfileEdit.Edit | Press Profile.EditCancel, Cancel, Back | | Profile.Plain | Profile.EditCancel |
| ProfileEdit (все шаги) | Press Profile.Colours | | ProfileColours | Profile.Colours |
| ProfileColours | Press Profile.Colour:<n> | | ProfileEdit (тот же шаг) | Profile.Colour:<n> |
| ProfileColours | Cancel, Back | | ProfileEdit (тот же шаг) | ShowProfileEdit, HeaderBack |
| ProfileEdit (все шаги) | Press Profile.Open | | Profiles (шаг по данным читателя) | Profile.Open |
| ProfileEdit (все шаги) | Press Ritual.RemeasureMeasures | | Login.Remeasure | Ritual.RemeasureMeasures |

Поправка таблицы 25.12.2026 (08:28, перед задачей редактора профилей): имена действий приведены к правилу имени цели. «Сохранить» на всех четырёх шагах зовёт `Profile.Save`, кнопка «Отмена», покачивание и «Назад» редактора зовут `Profile.EditCancel`: тела сами различают создание, правку и карточку места входа вдвоём. Выбор пятна зовёт своё имя с номером, перезапись мерок зовёт имя своей кнопки. Вход в обучение называет первый шаг Point. Кнопка «Сохранить» при пустом имени недоступна, поэтому отдельной строки для отказа по имени нет.

Создание профиля быструю проверку сцены не открывает (как сегодня: `CreateProfile` зовёт `ApplyProfiles` без `OpenSceneCheckAfterLogin`). Условие `ProfilesReturn<Экран>` читает адрес возврата списка (`ProfileReturnScreen`); адрес остаётся данным вида, автомат стека возврата не ведёт.

Поправка таблицы 25.12.2026 (07:58, перед задачей списка профилей): имена действий списка приведены к правилу имени цели (`Targets.PreGame.Profiles.cs`): имя действия строки равно ключу цели, у карточки это её ключ с двоеточием. Условия `ProfilesReturnLogin` нет: адрес возврата Login читатель даёт шагом FromLogin, безусловная строка которого ведёт на Login. Читатель шага Profiles читает флаги фичи профилей в порядке, одинаковом с закрытием списка (`ProfilesFeature.CloseProfiles`): идентификатор перезаписи мерок даёт Remeasure, иначе выбираемое место даёт DuoSlot, иначе адрес возврата Login даёт FromLogin, иначе Plain. Строка экрана Profiles с мостами Cancel и Back снимается: закрытие списка объявлено на шагах, действие `Profile.Close` уже зарегистрировано и зовёт тот же `CloseProfiles`. Поправка 25.12.2026 (08:51, по второму контуру задачи списка): «Новый профиль» стоит последней карточкой списка на любом шаге, включая Remeasure (вид строит её без условия), поэтому строка Press Profile.New есть и на шаге Remeasure.

Поправка таблицы 25.12.2026 (08:20, перед задачей карточки профиля): имя действия выбора профиля равно ключу цели (одна регистрация `Profile.Select:<id>`, тело само различает выбор для места входа вдвоём); вход в обучение называет первый шаг Point (правило 3); возврат с карточки на список идёт целью без шага: шаг списка определяет окно по данным читателя (правило 3 механизма).

Поправка таблицы 25.12.2026 по сверке с кодом до задачи (решение ведущего по умолчанию, показано владельцу; факты: `knowledge/status/reports/facts-t111f4-profiles-rows.md`): «Новый профиль» списка с любого шага списка открывает редактор с возвратом в список (шаг NewFromList); создание профиля для места вдвоём открывается строкой экрана входа (задача j), в списке такой клетки нет; карточка списка открывает профиль, в том числе при перезаписи мерок (шаг профиля по данным читателя); кнопка перезаписи мерок стоит на редакторе, а не на карточке профиля; отмена редактора, открытого из списка, возвращает в список на шаг по данным читателя. Клетка перезаписи мерок на ProfileEdit сегодня объявлена в файле строк семейства входа: задача семейства профилей переносит её объявление в файл строк профилей, действие остаётся за входом. «Выбрать» на карточке профиля ведёт двумя вариантами, как «Сохранить» редактора: `ApplyProfiles` без открытия быстрой проверки, обучение назначено → Tutorial, иначе Menu (прежняя запись «Вход» обещала проверку сцены, которой на этом пути нет).

### Записи и показ (старт попытки)

| Шаг | Команда | Условие | Цель | Действие |
|---|---|---|---|---|
| Record | Press Record.Start | PreviewOfferWanted | PreviewOffer | Record.OfferPreview |
| Record | Press Record.Start | GateWanted | Play.WaitStartPose | Record.Start |
| Record | Press Record.Start | | Play.Countdown | Record.Start |
| PreviewOffer | Press Preview.Watch | | Play.Preview | Record.Watch |
| PreviewOffer | Press Preview.Dance | GateWanted | Play.WaitStartPose | Record.Dance |
| PreviewOffer | Press Preview.Dance | | Play.Countdown | Record.Dance |
| PreviewDone | Press PreviewDone.Dance | GateWanted | Play.WaitStartPose | Record.Dance |
| PreviewDone | Press PreviewDone.Dance | | Play.Countdown | Record.Dance |
| PreviewDone | Press PreviewDone.Library | | Menu | PreviewDone.Library |
| PreviewDone | ToTracks (голос «к трекам») | | Menu | PreviewDone.Library |
| PreviewOffer, PreviewDone | Cancel | | Record | CardBack |
| PreviewOffer, PreviewDone | Back | | Record | HeaderBack |

Поправка таблицы 01.01.2027 (решение ведущего по умолчанию, показано владельцу; факты и разбор в `specs/player/arch-critic-t109-change.md`, абзац «Разбор неголосовых отказов e2e 255»): голосовое «к трекам» на шаге PreviewDone ведёт в Menu тем же действием, что кнопка «К трекам» карточки (`PreviewDone.Library`); голосовой слой команду по экрану не различает (`VoiceInput` шлёт `ToTracks`, `play-states.md`), строка добавляется в маршруте потока; до поправки команда на этом шаге не применялась.
| Record | Press Players.Count:<n> | | Record | Players.SetCount |
| Menu | Press Record.Dance (кнопка «Танцевать» главного меню) | | Styles | Record.OpenStyles |

Условие `GateWanted` то же, что на ступени Play (сенсорная сессия или её суррогат). Программная запись шага внутри старта попытки (`NoteProgram`) остаётся: она пишет тот же шаг, что и строка, и меняет только лишнюю строку `flow`.

### Вход (экран Login)

| Шаг | Команда | Условие | Цель | Действие |
|---|---|---|---|---|
| Counting, Question | Confirm | DuoConfirmOffer | Login.Duo | Duo.Confirm |
| Counting, Question | Cancel | DuoConfirmOffer | Login.Counting | Duo.Decline |
| Counting, Question | Press Duo.Confirm | | Login.Duo | Duo.Confirm |
| Counting, Question | Press Duo.Decline | | Login.Counting | Duo.Decline |
| Counting, TimedOut.Known, TimedOut.Suggest, TimedOut.None | LoginOutcome | RitualRestart | Login.Counting | Login.RitualRestart |
| Counting, NoSensor | LoginOutcome | RitualDoneKnown, RitualDoneSuggest, RitualDoneNone | Login.Done.Known, Done.Suggest, Done.None | Login.RitualResult |
| Counting, NoSensor | LoginOutcome | RitualTimedOutKnown, RitualTimedOutSuggest, RitualTimedOutNone | Login.TimedOut.Known, TimedOut.Suggest, TimedOut.None | Login.RitualResult |
| Question | LoginOutcome | RitualRestart | Login.Question | Login.RitualRestart |
| Question | LoginOutcome | RitualDoneKnown, RitualDoneSuggest, RitualDoneNone | Login.Done.Known, Done.Suggest, Done.None | Login.RitualResult |
| Question | LoginOutcome | RitualTimedOutKnown, RitualTimedOutSuggest, RitualTimedOutNone | Login.TimedOut.Known, TimedOut.Suggest, TimedOut.None | Login.RitualResult |
| Counting, Question, Done.Known | LoginOutcome | TutorialDue, SceneCheckNoScreen, SceneCheckWanted, иначе | Tutorial.Point, SceneCheck.NoScreen, SceneCheck.Point1, Menu | Login.Enter |
| Counting, Question | Press Duo.Join | | Login.Duo | Duo.Join |
| NoSensor | Press Login.PickProfile | | Profiles.FromLogin | Login.PickProfile |
| Done.Known | Confirm, Press Login.ThisIsMe | | Вход | Login.ThisIsMe |
| Done.Suggest | Confirm, Press Login.ThisIsMe | | Вход | Login.ThisIsMe |
| Done.Suggest | Cancel, Press Login.PickProfile | | Profiles.FromLogin | Login.PickProfile |
| Done.Suggest | Press Login.NewProfile | | ProfileEdit.New | Login.NewProfile |
| Done.None | Confirm, Press Login.NewProfile | | ProfileEdit.New | Login.NewProfile |
| Done.None | Cancel, Press Login.PickProfile | | Profiles.FromLogin | Login.PickProfile |
| TimedOut.Known | Confirm, Press Login.ThisIsMe | | Вход | Login.ThisIsMe |
| TimedOut.Suggest | Confirm, Press Login.ThisIsMe | | Вход | Login.ThisIsMe |
| TimedOut.Suggest | Cancel, Press Login.PickProfile | | Profiles.FromLogin | Login.PickProfile |
| TimedOut.None | Confirm, Cancel, Press Login.PickProfile | | Profiles.FromLogin | Login.PickProfile |
| Done и TimedOut (шесть шагов) | Press Duo.Join | | Login.Duo | Duo.Join |
| Remeasure | Press Login.PickProfile | | Profiles.Remeasure | Login.PickProfile |
| Remeasure | Press Profile.Close | | Profile.Plain | Profile.Close |
| Remeasure | LoginOutcome | RitualRemeasured | Profile.Plain | Login.RemeasureDone |
| Remeasure | LoginOutcome | RitualRestart | Login.Remeasure | Login.RitualRestart |
| Remeasure | LoginOutcome | RitualTimedOutNone | Login.Remeasure | Login.RitualResult |
| Login.Duo | Press Duo.SlotAccept:<место> | | Login.Duo | Duo.SlotAccept |
| Login.Duo | Press Duo.SlotProfile:<место> | | Profiles.DuoSlot | Duo.SlotProfile |
| Login.Duo | Press Duo.SlotNewProfile:<место> | | ProfileEdit.DuoNew | Duo.SlotNewProfile |
| Login.Duo | Press Duo.Solo:<место> | DuoSoloTutorialDue | Tutorial.Point | Duo.Solo |
| Login.Duo | Press Duo.Solo:<место> | DuoSoloSceneCheckNoScreen | SceneCheck.NoScreen | Duo.Solo |
| Login.Duo | Press Duo.Solo:<место> | DuoSoloSceneCheckWanted | SceneCheck.Point1 | Duo.Solo |
| Login.Duo | Press Duo.Solo:<место> | иначе | Menu | Duo.Solo |
| Login.Duo | Press Duo.Play | | Вход | Duo.Play |
| Login.Duo | Press Duo.AskSolo:<место> (Program) | | Login.Duo | Duo.AskSolo |
| Login.Duo | Confirm (голос «да») | | Login.Duo | Duo.VoiceYes |
| Login.Duo | Cancel (голос «нет») | | Login.Duo | Duo.VoiceNo |
| Login.Duo | LoginOutcome | RitualBodiesLost | Login.Counting | Login.DuoLost |

`Duo.VoiceYes` и `Duo.VoiceNo` применяют правило ответов к ответу без места и подают команду результата с источником `Program`; вторая команда ждёт конца перехода в очереди координатора. Правило вернуло «нет действия»: вопрос места снимается, команда не подаётся. Вход одним (`Duo.EnterSolo`) и вход вдвоём (`Duo.Enter`) читают данные мест, как сегодня `EnterSolo` и `EnterDuo`.

Поправка таблицы 25.12.2026 (08:45, перед задачей входа без вдвоём; факты: `knowledge/status/reports/facts-t111f4-login-solo.md`): имена действий строк Press, Confirm и Cancel приведены к правилу имени цели (Confirm на шагах с кнопкой «Это я» зовёт `Login.ThisIsMe`, Cancel и покачивание с «Выбрать профиль» зовут `Login.PickProfile`, Confirm на шаге Done.None зовёт `Login.NewProfile`, вопросы и вход вдвоём зовут имена кнопок `Duo.Confirm`, `Duo.Decline`, `Duo.Join`). Четыре имени действий событий заведены в коде: `Login.RitualRestart`, `Login.RitualResult`, `Login.Enter`, `Login.RemeasureDone`; исход счёта фича кладёт в `TargetId` события (`RitualRestart`, `RitualDone`, `RitualTimedOut`, `RitualGreet`, `RitualRemeasured`), совпадение профиля условия читают из данных. Пары ответов головы вида на входе и строка экрана входа с мостами `LegacyHeadYes` и `LegacyHeadNo` снимаются задачей входа вдвоём и итоговой задачей: до тех пор строка экрана держит мосты для шагов без строк (шаг Question и вход вдвоём).

Поправка таблицы 25.12.2026 (11:20, перед задачей входа вдвоём; сверка с кодом: `LoginFeature.EnterSolo` и пары ответов вида в `PreGameChrome.Login.cs`; решение ведущего по умолчанию, показано владельцу). Первое: строка `Duo.Solo:<место>` получила четыре варианта: с закреплённым за местом профилем вход одним идёт по четырём вариантам входа, без профиля открывается главное меню (S140). У варианта строки одно условие, поэтому четыре варианта входа записаны тремя составными условиями: `DuoSoloTutorialDue` (профиль места закреплён и обучение назрело) ведёт на Tutorial.Point, `DuoSoloSceneCheckNoScreen` (профиль закреплён и экран не настроен) ведёт на SceneCheck.NoScreen, `DuoSoloSceneCheckWanted` (профиль закреплён и проверка сцены запрошена) ведёт на SceneCheck.Point1, иначе (профиля нет или ни одно из трёх условий не выполнено) на Menu. Поправка 25.12.2026 (12:10, первый контур задачи входа вдвоём): прежняя запись двумя вариантами с общим условием `DuoSoloPinned` была ошибочна, у варианта не может быть двух условий. Условие читает место из аргумента цели и спрашивает фичу входа через её поверхность. Второе: голосовые «да» и «нет» на экране входа слушают на шагах, где у таблицы есть строки Confirm или Cancel: Question, Duo, Done.Known, Done.Suggest, Done.None, TimedOut.Known, TimedOut.Suggest, TimedOut.None; на Counting, NoSensor и Remeasure голос не слушает. Так работает и сегодня (вид ставит пару ответов головы ровно на этих шагах, и по ней голос включается), поэтому поведение не меняется; меняется источник перечня: шаги-вопросы голоса в окне (`VoiceQuestionStep`), а не пара ответов вида. Обход таблицы через пару ответов вида на экране входа (`HasHeadAnswer`) снимается задачей входа вдвоём. Третье: имена действий строк Press приведены к правилу имени цели (как у остальных строк входа в поправке 08:45): `Duo.SlotAccept`, `Duo.SlotProfile`, `Duo.SlotNewProfile`, `Duo.Solo`, `Duo.Play`, `Duo.AskSolo`; в проекте таблицы стояли имена `Duo.AcceptSuggested`, `Duo.ChooseProfile`, `Duo.NewProfile`, `Duo.EnterSolo`, `Duo.Enter`.

Поправка таблицы 26.12.2026 (07:10, T111f11a; решение владельца в тот же день, дословно: «делай везде, это реализация команды перехода назад. И если ты упустил где-то в одном месте подобное, проверяй где ещё любые команды (голос, жест, кнопка и т.д.) идут напрямую а не через общий механизм интерфейса с человеком»). Первое: строка экрана Record получила ключ `(Start, null)` с теми же тремя вариантами, что кнопка «Старт» (`PreviewOfferWanted` ведёт на PreviewOffer, `GateWanted` на Play.WaitStartPose, без условия на Play.Countdown; действия `Record.OfferPreview` у первого варианта и `Record.Start` у остальных): голосовой «старт» идёт видом команды `Start`, источник голоса не читает экран. Второе: на Record появились клетки голосовых команд и кнопок скорости, все ведут на Record без условия: `(Press, Speed.Down)`, `(Press, Speed.Up)`, `(Press, Speed.Normal)`, `(Press, Speed:<значение>)`, `(Press, Camera:<cNN>)` действием `Record.ViewAngle`, `(Press, PauseViewsCount:<n>)` действием `Record.ViewsCount`. Третье: на Records появилась клетка-выбор `(Press, Record.OpenType:<n>)` для голосовой «связка N»: под условием `RecordTypeAvailable` ведёт на Record, без условия остаётся на Records, действие одно, `Record.OpenType:`. Четвёртое: листание `(PageNext, null)` и `(PagePrev, null)` действием `PreGame.Page` стоит в строках Styles, Records, History, NextUp, а для Camera и Profiles заведены строки экрана из этих двух клеток (сборщик копирует их в шаги); цель клетки листания на шаге равна экрану без шага (правило 3 механизма), следующая команда подводит автомат к шагу окна. Полный текст изменения и перечень служебных входов, оставшихся прямыми, в [architecture.md](architecture.md), раздел «Переходники», задача T111f11.

Поправка таблицы 25.12.2026 (10:10, первый контур задачи входа без вдвоём): строки события `LoginOutcome` разложены по шагу, на котором экран находится в момент события (читатель шага читает вид, «Механизм», пункт 1). Перезапуск счёта встаёт на срок 1,5 секунды, поэтому событие `RitualRestart` приходит с шагов «время вышло» (цель `Login.Counting`), с вопроса (цель `Login.Question`) и с перезаписи мерок (цель `Login.Remeasure`, перезапись продолжается). Приветствие готово у узнанного профиля, поэтому событие `RitualGreet` приходит и с шага `Done.Known`. Счёт может окончиться по времени после потери сенсора, поэтому результаты счёта приняты и на шаге `NoSensor`. В перезаписи мерок времени не хватило: результат принят на шаге `Remeasure`, цель тот же шаг. Клеток Confirm и Cancel в строке `Remeasure` нет: кивок и покачивание в перезаписи мерок сегодня ничего не делают, кнопка «Отмена» поднимает событие вида. Поправка 25.12.2026 (10:50, по полной проверке задачи): условие `RitualGreet` снято. До вариантов «Вход» в клетке события доходят только события приветствия: остальные исходы выбраны раньше своими условиями, безусловный вариант стоит последним, поэтому отдельная константа не нужна (инвариант «каждая константа условий названа таблицей» нашёл объявленную, но не названную константу).

## Условия

Имена условий собираются из таблицы (`PlayerFlow.Guards`), окно регистрирует их, как условия ступени Play. Условие читает данные и `FlowStep` (источник и цель команды, прежний шаг) и ничего не меняет.

| Условие | Что читает |
|---|---|
| `TutorialDue` | обучение назначено (тот же предикат, что в `ApplyProfiles`) |
| `SceneCheckNoScreen`, `SceneCheckWanted` | сессия есть; сцена без экрана или с экраном (читаются до действия, экран команды любой: после действия окно показывает меню, проверка открывается из него) |
| `PreviewOfferWanted` | предложение показа ещё не показано и попытки этой записи нет в истории |
| `GateWanted` | условие ступени Play, повторяется |
| `AccuracyLowNodAllowed` | источник не жест, либо задержка кивка истекла |
| `SceneSolvedRetry`, `SceneSolvedPlace`, `SceneSolvedSaved`, `SceneSolvedSecondRound`, `SceneSolvedAccuracyLow` | исход решателя из `TargetId` события |
| `SceneSetupPauseOver` | пауза круга назначена и часы настройки дошли до её конца |
| `SceneCheckPassed` | средняя ошибка не выше допуска |
| `TutorialNext<Шаг>` | следующий шаг плана обучения |
| `CameraSecondRowOpen` | ряд второго ракурса открыт (тот же признак вида, что читает читатель шага экрана Camera) |
| `SceneParamsNoScene` | сцены нет (данные вида, тот же источник, что у читателя шага экрана SceneParams). Условие полосы высоты не заводится: ни одна строка таблицы от него не ветвится, высоту читает только читатель шага (поправка 25.12.2026, 08:37, по первому контуру задачи полосы) |
| `RitualRestart`, `RitualDone<Совпадение>`, `RitualTimedOut<Совпадение>`, `RitualRemeasured`, `RitualBodiesLost` | исход счёта из `TargetId` события и совпадение профиля по порогам узнавания |
| `ProfilesReturn<Экран>` | адрес возврата списка профилей: экран вне поддерева профилей, кроме Login |

## Действия

Действия названы по эффекту и зовут существующие методы: фич (`SceneSetupFeature`, `SceneCheckFeature`, `TutorialFeature`, `ProfilesFeature`, `LoginFeature`, `RecordCardFeature`) и вида (`PreGameChrome`), а также методы окна, где их зовут сегодняшние регистрации. Действие `Tutorial.Step` получает шаг-цель из строки. Действия `Profile.Close`, `ProfileEdit.Cancel` и `HeaderBack` ведут на экран, откуда открыты, тем же путём, что сегодня. Действия входа (`Login.Enter`, `Duo.EnterSolo`, `Duo.Enter`) после `ApplyProfiles` и `Show(Menu)` зовут `OpenSceneCheckAfterLogin`, как сегодня.

## Требования к задачам и брифам

1. Действие берёт цель показа из `step.To`, прежний шаг (если нужен) из `step.From` и не читает состояние автомата: после перехода там уже целевой шаг (урок `knowledge/zettel/flow-step-before-action.md`). Сегодня ветвятся сами и переводятся на строки с условиями: старт попытки (`RecordCardFeature`, `AttemptFeature.StartAttempt`), применение профилей и закрытие списка (`ProfilesFeature`), отмена редактора (`PreGameChrome`), решатель настройки (`MainWindow.Solver.cs`), ответы мест (`LoginFeature`).
2. Ветвь по данным, сводимым к шагу, снимается строкой с условием; условие и действие читают один именованный предикат. Ветвь по данным, не сводимым к шагу (профиля нет, носитель не открыт), остаётся в теле.
3. Решатель настройки подаёт `SceneSolved` с исходом в `TargetId` и не зовёт начала шагов сам; тики часов подают `Elapsed`; каждый писатель данных шага подаёт событие в том же методе.
4. Детекторы в задачах: тест окна перечисляет все достижимые шаги читателей и требует строки для видимых команд; читатель шага заявляет `PreGameSteps.Has(экран, шаг)`; в новых файлах `MainWindow.Flow.<семейство>.cs` нет обращений к закрытым полям вида и фич.
5. Регистрации действий и условий семьи кладутся в файл семьи `MainWindow.Flow.<семейство>.cs` (правило «регистрации в MainWindow.Input.cs» на этот этап читается так); файл `MainWindow.Input.cs` правят только задачи a, b и k. Читатели шага семья регистрирует в своих методах подписок того же файла, условия в `Register<семейство>FlowGuards` (крюки заводит задача b). Условие, читающее один готовый признак вида или фичи, можно зарегистрировать лямбдой рядом с читателем шага в том же файле, без нового члена интерфейса узла и заглушки (так зарегистрировано `CameraSecondRowOpen`, T111f4). Регистрации общих действий экранов до игры и мостов `Legacy…` остаются в `MainWindow.Input.cs`, и семья их не трогает: если её строки перестали называть такое действие, регистрация остаётся, а задачу k снимает осиротевшие регистрации и добавляет проверку «каждое зарегистрированное действие до игры названо таблицей».
6. Задачи входа делят файлы: задача i раньше задачи j; j режется на две части, если исполнитель не укладывается в бюджет.
7. Условия исхода счёта опираются на одну чистую функцию ядра (исход и совпадение лежат в `TargetId` и данных), условия остаются тонкими обёртками. Семейство `ProfilesReturn<Экран>` регистрируется одним циклом по перечислению `PreGameScreen`.
8. Старт программы: восстановление состояния при запуске (`ApplyStartup` в `tools/player/MainWindow.Startup.cs`) остаётся инициализацией, строки таблицы управляют командами игрока, событиями шагов и голосом. Исключение установлено ведущим 25.12.2026 по умолчанию и показано владельцу (разведка `knowledge/status/reports/facts-t111f4-table-bypasses.md`, раздел 6).

## Контракт

Контракт вводится в составе родительского контракта автомата состояний (подтверждён владельцем 22.12.2026, задача T111f4), решения по умолчанию показаны владельцу 25.12.2026.

### Ядро (`DanceLab.Core/Flow`)

- `PreGameSteps`: имена шагов по семействам (частичные файлы `PreGameSteps.<семейство>.cs`), `Of(screen)` даёт шаги экрана, `Has(screen, step)`.
- Сборщик таблицы: после слияния семейств клетки экрана копируются в каждый шаг экрана, клетки шага заменяют клетки с тем же ключом; повтор ключа внутри одного шага даёт ошибку сборки. `FlowMachine`, `FlowKey`, `FlowEdge` без изменений, кроме снятия свойства `Bridge` в конце.
- `CommandKind` дополнен видами-событиями `Elapsed`, `SceneSolved`, `SceneCheckPoint`, `TutorialStepDone`, `LoginOutcome`; `UserInput` принимает их только с источником `Program`.
- Новые цели: `Login.PickProfile` (T111f5d2zE), `Duo.AskSolo:` со строителем `DuoAskSolo(side)`.
- Строки-мосты сняты все: помощник `BridgeCell`, пометка строк `Legacy…` и сами имена `Legacy…` исчезают из таблицы.

### Окно (`tools/player`)

- Линза (`ReadFlowState`) вне ступени `Play` возвращает `FlowState.PreGame(экран, шаг)`; читатели шага регистрируются семействами.
- Правило действия строки (поправка 25.12.2026 по прогонам с окном 167 и 168, T111f4m): действие строки переводит окно на шаг цели, то есть показывает новый шаг внутри действия. Сверка исхода читает линзу сразу после действия, поэтому показ, отложенный на конец тика, даёт строку «окно осталось»; тик, подавший событие, вид не показывает, если событие привело к переходу.
- Поверхность подачи событий `IPreGameFlow` (объявлена в файле `tools/player/Flow/PreGameFlow.cs` рядом с `AttemptFlow`, реализует окно классом `PreGameFlow`, передаётся фичам в конструкторах): `Emit(CommandKind kind, string? targetId)`.
- Фичи подают события в точках, где сегодня меняют стадию или шаг сами: решатель настройки (исход в данных, событие `SceneSolved`), тики настройки, проверки и обучения (`Elapsed`, `SceneCheckPoint`, `TutorialStepDone`, `StopPoseFired`), шаг счёта входа и тик входа вдвоём (`LoginOutcome`), обработчики жестов обучения (`TutorialStepDone`).
- Пар вида `HeadAnswer`, `AnswerHead` и обёртки `CancelRow`, `ResumeRow` снимаются вместе с последним читателем.
- Кнопка «Нет» шапки и голос (поправка 25.12.2026, найдена в первых задачах семейств). Кнопка «Нет» видна на экране, если хоть у одного его состояния (строка экрана или строка шага) есть клетка `Cancel`: так и было по строке экрана, пока клетки ответов лежали в ней. Голос слушает на экранах-вопросах по явному перечню шагов (прежде тот же перечень задавали пары ответов вида): настройки (оба шага), настройка сцены (`Diagonal`, `Ready`, `Retry`, `AccuracyLow`, `Done`), быстрая проверка (`NoScreen`, `Failed`), параметры сцены (`NoScene`); вход остаётся на парах ответов вида до задач входа. Перечень не выводится из таблицы: клетка `Cancel` есть и на экранах, где голос не слушает (меню, карточка записи, обучение, ряд ракурса).
- `KeyboardInput`: `Space` и `R` вне ступени `Play` остаются у окна (не команды экранов до игры).
- `GestureInput`, `VoiceInput`, `PointerInput` не меняются: кивок и покачивание уже идут командами `Confirm` и `Cancel`.

### Интеграция

- Журнал: внутренние шаги видны в строках `flow` (`PreGame.SceneSetup.Diagonal → PreGame.SceneSetup.Ready; Confirm; Gesture`; события с источником `Program`); спецификация журнала пополняется в задаче T111f6. Догон шага виден (детектор пропущенного события, замечание 12 архитектурного критика): когда вне ступени `Play` автомат на том же экране отстал от окна по шагу, координатор перед командой пишет отдельную строку `flow` вида `<прежнее состояние> → <новое состояние>; Program; шаг догнан`, тем же способом, что программный переход. Если шаг автомата пуст (строка вела целью без шага), автомат принимает шаг окна без строки журнала.
- Проверки: тесты ядра проходят каждую строку и сверяют шаги с `PreGameSteps`; тест окна: на каждом шаге, который даёт читатель, есть строки для всех видимых команд (обход дерева по каталогу `GestureTargetsTree`); полный прогон с окном всех шести наборов без строк «окно осталось».

### Отличия от поведения до таблицы (сохраняются)

- Ранний кивок на шаге `SceneSetup.AccuracyLow` (первые 1,5 с) пишет строку отказа в журнале; раньше он проходил молча. На экране ничего не меняется.
- Нажатие «Старт» на карточке без записи даёт окончание «окно осталось»; из окна кнопки в этом состоянии нет.
- Голосовой ответ на входе вдвоём пишет в журнале две строки `flow`: ответ без места и команда результата.
- Смена ситуации входа по числу людей в кадре (второй человек появился или ушёл) идёт без события: автомат догоняет окно правилом границы при следующей команде.

### Out of scope

- Голосовое «назад» как общая навигация (до решения владельца).
- Номер круга настройки сцены, сторона места, флаги вопросов мест, закреплённые профили и адрес возврата списка профилей: данные фич и вида, не шаги.
- Кнопки-исключения пункта d контракта T111f5d2 (отладка, сегменты скорости, ползунок кадра, подложка затемнения) и ступени скорости карточки записи.
- Возврат из ступени `Play` на экраны до игры: строки таблицы ступени `Play` уже ведут на экраны.

### Вопросы владельцу (не блокируют: принято «сохранить как есть»)

- Строки «тот же шаг» на ступени до игры допущены для смен данных внутри экрана. Согласны ли вы с таким чтением правила «клеток „тот же шаг“ нет»? Решение записывается в `specs/decisions.md`.
- Ответы мест входа вдвоём (кивок и покачивание тела своего места) идут через таблицу теми же командами, что кнопки места, а адресат остаётся за правилом ядра. Нужно ли, чтобы журнал писал ответ места отдельной строкой до команды?

## Tasks

- [x] T111f4a Ядро: шаги экранов (`PreGameSteps`), копирование клеток экрана в шаги, виды-события, тесты ядра. Строк не меняет. Сделано 25.12.2026 (99f93a7): 48 шагов у 10 экранов (в брифе ведущего ошибочно было 49 у 11), состояний и ключей таблицы 86, вариантов 841; Core 996, View 1365, Capture 93, Voice 23; второй контур подтверждён (партия 76).
- [x] T111f4b Окно: линза с шагом, реестр читателей шага (`PreGameStepReaders`, проверка `PreGameSteps.Has` при чтении), поверхность `IPreGameFlow` (файл `tools/player/Flow/PreGameFlow.cs`), крюки условий семей `Register<семейство>FlowGuards` в файлах `MainWindow.Flow.<семейство>.cs`, проверки проводки и детектор отставания шага (строка журнала «шаг догнан»). Поведение не меняется. Сделано 25.12.2026 (6e3d36f): View 1373; проверка 139 основной ветки: сборка 0 и 0, экраны до игры 730, игровое оформление 197, отказов 0, строк «шаг догнан» нет; второй контур подтверждён (партия 76).
- [x] T111f4b2 Подготовка к задачам семейств: помощники клеток строк шагов (`StepCell`, `AddStepRow`), имена условий до игры (`PreGameGuards`), заглушка узла и каталог состояний тестов по частям семей, общая проверка «на шаге есть строки для видимых команд» (`PreGameStepRowsCoverage`). Поведение не меняется. Сделано 25.12.2026 (ebb45da, два файла довнесены 0522f34; поправка после первого контура 7351caf: общая проверка читает вид до игры напрямую, без отражения): Core 998, View 1376, Capture 93, Voice 23; проверка 141 основной ветки зелёная.
- [x] T111f4b3 Читатели ответов экрана: кнопка «Нет» шапки по любому состоянию экрана (`PlayerFlow.ScreenHasCancel`), перечень шагов экрана-вопроса для голоса (`VoiceQuestionStep`). Поведение не меняется. Сделано 25.12.2026 (d48c24d, доводка тестов 6efa442): второй контур подтверждён (партия 77a, 19 пунктов из 20); по найденному пробелу возвращён факт голосового «да» на входе через строку-мост `LegacyHeadYes` (98334fd), второй контур подтверждён (партия 78a).
- [x] T111f4b4 Общие тесты таблицы держат только правила, не зависящие от содержания: рукописные итоги (число вариантов, ключей, мостов, помеченных строк), перечни мостов и строк `Legacy…`, множества имён условий и набор экранов семейств заменяются правилами, вычисленными из таблицы, общим файлом-снимком с одной строкой на экран и признаком ядра `PreGameSteps.HasDeclaredStepRows`. Поведение игры не меняется. Основание: заключение архитектурного критика от 25.12.2026 (`knowledge/status/reports/arch-critic-family-touchpoints.md`, шаг 1 раздела 5): знание таблицы продублировано в общих тестах вручную, из-за чего каждая задача семейства правит около восьми общих файлов. Сделано 25.12.2026: обе части слиты (4cc9bd6: файл-снимок `PlayerFlowTableSnapshot`, имена условий отражением через `GuardNames.All()`, признак `PreGameSteps.HasDeclaredStepRows`; 4e85049: тест регистраций окна разбит по семьям, числа убраны из имён фактов); проверка 149 без оконных наборов зелёная (Core 1031, View 1423, Capture 93, Voice 23); второй контур подтверждён (партия 78a, `knowledge/status/reports/critic-batch78a.md`).
- [x] T111f4c Настройки, ряд ракурса, полоса параметров сцены: шаги и строки. Сделано 25.12.2026: настройки (670e695, шаги Hold и Methods) и ряд ракурса (35c15d2, шаги Main и Second) слиты, второй контур подтверждён (партия 77a); полоса параметров сцены слита (7018a32: шаги NoScene, Diagonal и Height, восемь кнопок полосы на строках шагов, вход из меню двумя вариантами, мост Confirm строки экрана снят; условие полосы высоты снято 1541d4e, ни одна строка от него не ветвится; Core 1046, View 1514 в копии), второй контур полосы в партии 79.
- [x] T111f4d Настройка сцены: семь шагов, событие решателя и часов. В работе 25.12.2026: часть a (01cf19d, команды строками; партия 77a), часть b1 (f3d215d, часы подают `Elapsed`; партия 77b), часть b2 (3232f01, решатель подаёт `SceneSolved` с исходом в `TargetId`, пять вариантов клетки события шага Points; второй контур подтверждён, партия 78a). Закрыто 25.12.2026: полный прогон с окном 171 зелёный (сборка без предупреждений, 3683 теста, шесть наборов проверок, отказов 0, строки переходов сошлись с базелью).
- [x] T111f4e Быстрая проверка: шесть шагов. Сделано 25.12.2026 (b83d697: шаги NoScreen, Point1, Point2, Point3, Failed и Done; событие точки и событие конца проверки с исходом в `TargetId`, мосты экрана сняты; `PlayerFlowPreGameSceneCheckStepRowsTests` 7 фактов, `FlowSceneCheckStepsTests` 3 факта; снимок SceneCheck 32 и 1); второй контур в партии 79.
- [x] T111f4f Обучение: семь шагов, план в условиях. В работе 25.12.2026: часть a слита (864cf60 и b4e3bc0: читатель шага, семь строк шагов, «Пропустить» и покачивание на Shake строками; Core плюс 6 фактов, View плюс 4 факта; партия 77b); часть b слита (93cb8ec: переходы по таймеру точки, жесту на кнопке и позе остановки идут событиями Elapsed, TutorialStepDone и StopPoseFired; по первому контуру клетка «Пропустить» переведена на три варианта, контракт поправлен 50923fb; хвост: причина журнала «обучение пройдено» возвращена в ba7eeff); второй контур подтверждён (партия 78a). Закрыто 25.12.2026: полный прогон с окном 171 зелёный (сборка без предупреждений, 3683 теста, шесть наборов проверок, отказов 0, строки переходов сошлись с базелью).
- [x] T111f4g Профили и редактор: шаги происхождения, возврат списка условиями. В работе 25.12.2026: список профилей слит (6008755: шаги Plain, FromLogin, DuoSlot и Remeasure; закрытие списка пятнадцатью условиями `ProfilesReturn` по адресу возврата, кроме входа; «Новый профиль» в редактор создания из списка, карточка игрока на карточку профиля; строка экрана Profiles с мостами `LegacyCloseProfiles` снята; View 1516 в копии); карточка профиля слита (612d5d8: «Вход» на карточке двумя вариантами по `TutorialDue`, слот места вдвоём на `Login.Duo`, шаг карточки `CardStep`, поправка кнопки «Перезаписать мерки» на шаге Remeasure списка; `PlayerFlowPreGameProfileCardStepRowsTests` 3 факта, `FlowProfileCardStepsTests` 3 факта); редактор слит (59c9f3b: шаги New, DuoNew, NewFromList и Edit, клетка `RemeasureMeasures` переехала в семейство профилей; `PlayerFlowPreGameProfileEditorStepRowsTests` 5 фактов, `FlowProfileEditorStepsTests` 2 факта); второй контур в партии 79. Закрыто 25.12.2026: полный прогон с окном 171 зелёный (сборка без предупреждений, 3683 теста, шесть наборов проверок, отказов 0, строки переходов сошлись с базелью).
- [x] T111f4h Записи и показ: старт попытки строками с условиями. Сделано 25.12.2026 (f99836c: «Старт» карточки записи тремя вариантами, «Сразу танцевать» и «Танцевать» после показа по два, четыре моста записей сняты, строка меню «Танцевать» получила имя действия `Record.OpenStyles`; Core плюс 3 факта, View плюс 2 факта); второй контур подтверждён (партия 77b). Обход таблицы голосовым «старт» и обёрткой карточки (`StartFromCard`) остаётся до задачи k.
- [x] T111f4i Вход соло и перезапись мерок. Сделано 25.12.2026: код шагов (2e54a9c), поправка строк события с тестами (6544788), снятие условия `RitualGreet` (f0b3d53). Первый контур нашёл дыру таблицы (строки события стояли не на том шаге, на котором экран находится в момент события), контракт поправлен 4b52ca0; вторая поправка 26b50f8: условие `RitualGreet` не называлось таблицей и снято. После слияния Core 1077, View 1952 (проверка 162). Второй контур: партия 79a (запущена).
- [x] T111f4j Вход вдвоём: часть 1, читатель шага Duo и строки кнопок места; часть 2, голос и ответы мест через правило ядра. Сделано 25.12.2026 (8a434997: вход вдвоём строками шага Duo); ответы мест вынесены в `LoginDuoAnswers` (04839a5f, T111f8lf3). Второй контур: партия 79a.
- [x] T111f4k Итог: пары ответов вида и обёртки `CancelRow`, `ResumeRow` сняты (шесть регистраций ступени `Play`, проходивших через обёртки, переписаны прямыми без смены поведения, прогоняются семейства координатора), мостов в таблице нет (тест), `BridgeCell` и свойство `Bridge` сняты, полный прогон. Поправка 25.12.2026 (T111f4k1, T111f4k2): клетки-мосты пути входа вдвоём заменены строками с условиями (T111f4k1); в таблице входа кивок и покачивание на шагах Counting и Question ведут строки Confirm и Cancel с условием `DuoConfirmOffer` (вопрос «Играем вдвоём?» показан: данные фичи входа), кнопки тех же целей идут без условия; без вопроса кивок и покачивание на этих шагах ничего не делают (строка отказана по условию). Код итога сделан 25.12.2026: k3a (1d71bb9d): на экранах быстрой проверки и параметров сцены кивок и покачивание идут командами Confirm и Cancel через общий вход, пары вида `HeadAnswer`, обёртки `CancelRow` и `ResumeRow`, метод окна `AnswerHead` и четыре мёртвые регистрации сняты, события `SceneCheckSkipped` и `SceneSetupRequested` сняты с подписками (единственные подъёмы были в локальных функциях пары; строки тех же целей зовут те же методы окна); k3b (a51a36b6): голосовой «старт» карточки записи подаётся источником голоса строкой Press цели Record:Start с источником Voice, обход `StartFromCard` снят по всей цепочке. Второй контур: партии 80h (k3a) и 80i (k3b), дефектов кода нет. Полный прогон с окном 171 (25.12.2026) зелёный: сборка без предупреждений, 3683 теста, шесть наборов проверок, отказов 0, строки переходов сошлись с базелью (441 строка, расхождений 0). Закрыто 25.12.2026.
- [x] T111f4m Вид входа обновляется на тике исхода счёта. Найдено прогоном с окном 167 (9 отказов и 6 строк «окно осталось», разбор `knowledge/status/reports/facts-pregame-167-fails.md`): код входа соло (2e54a9c) в четырёх ветках исхода подаёт событие и выходит, не показав новое состояние экрану, и линза шага отставала от автомата на один тик. Сделано 25.12.2026 в два шага: показ после подачи события (7b39e578, прогон 168: 9 отказов сняты, 6 строк «окно осталось» остались, потому что сверка исхода читает линзу внутри подачи); показ перенесён в действия строки (1a42a1a4: `Login.RitualResult` показывает результат счёта с подсказкой тика, `Login.RitualRestart` показывает счёт заново, тик с событием вид не показывает). Правило записано в «Механизм»: действие строки переводит окно на шаг цели. Прогон с окном 169: набор «экраны до игры» 730 из 730, строк «окно осталось» 0. Поведение для игрока не меняется. Второй контур: партия 79j.
- [x] T111f4n Быстрая проверка: автоуход итога и порядок шага в линзе. Найдено прогоном с окном 167 (1 отказ и 2 строки «окно осталось»): на сроке итога код сбрасывал срок и только потом подавал `Elapsed`, линза при сброшенном сроке читала NoScreen, автомат догонялся мимо строки шага Done, и команда пропадала; в линзе шага проверка «итог выше допуска» стояла после «экрана сцены нет». Сделано 25.12.2026 (7b39e578): событие подаётся первым, срок сбрасывается после него; Failed читается раньше NoScreen. Тесты: `SceneCheckRunnerTests` плюс 2 факта (Failed без экрана сцены; в момент подачи `Elapsed` линза читает Done). Прогон с окном 169: 730 из 730, строк «окно осталось» 0. Контракт (S126, T110ac, T110s3) не менялся. Второй контур: партия 79j.
- [x] T111f11 Команды через общий вход (спека [architecture.md](architecture.md), строка T111f11): строка `(Start, null)` на карточке записи, клетки голосовых команд и кнопок скорости на карточке, клетка-выбор `Record.OpenType:<n>` с условием `RecordTypeAvailable` на «Записях», листание `PageNext` и `PagePrev` на Styles, Records, History, NextUp и в строках Camera и Profiles действием `PreGame.Page` (цель клетки на шаге равна экрану без шага). Сделано 26.12.2026 (6d0797c0, 96012df8). Прогон с окном 177: экраны до игры 730 из 730, строк «окно осталось» 0.
