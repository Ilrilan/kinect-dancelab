# T111f8in4: часть окна «ввод», шаг 4 (шесть поверхностей ввода переходником InputWindowHost)

Дата: 25.12.2026
Статус: в работе

## План

- Перенести явные реализации шести поверхностей (IEdgePagerHost, IGestureScanHost, IGesturePlaneHost, IGesturePoseHost, IVoiceGateHost, IUiModeSwitchHost) из MainWindow.Input.cs в internal sealed class InputWindowHost (tools/player_trial/Input/InputWindowHost.cs).
- В окне снять шесть интерфейсов, снять блок реализаций, добавить ленивое поле inputHost, в шести ленивых полях помощников передавать inputHost вместо this.
- Тест tests/DanceLab.View.Tests/InputWindowHostTests.cs.

## Ход работы

1. Исходник `MainWindow.Input.cs`: 224 строки кода (подтверждено счётчиком, норма не больше 200).
2. Создан `tools/player_trial/Input/InputWindowHost.cs` (internal sealed class, конструктор
   `InputWindowHost(MainWindow window)` хранит окно в закрытом поле, явно реализует все шесть
   поверхностей; строки перенесены слово в слово с `window.` вместо членов окна). Отступления
   слово в слово: четыре статических члена окна (NearestUserId, CollectBodySpots, VoiceQuestionStep,
   GameTrackTitle) зовутся квалификацией `MainWindow.` вместо `window.`, потому что компилятор
   запрещает доступ к статическому члену через экземпляр (CS0176); `AppMode.Scene` записан как
   `MainWindow.AppMode.Scene`, потому что enum вложен в MainWindow.
3. В окне сняты шесть интерфейсов из объявления (осталось `Window, IGameChecks`), сняты шесть
   блоков явных реализаций, добавлены `_inputHostField` и `inputHost`, в шести ленивых полях
   помощников `this` заменён на `inputHost`.
4. Открыты internal (13 закрытых членов, точечными заменами одной строки):
   - MainWindow.Input.cs: gesturePlaneFromScene;
   - MainWindow.cs: loginSlots, gestureMenuSlots, gesturePersonId;
   - MainWindow.Card.cs: TitleEntry, GameTrackTitle;
   - MainWindow.Capture.cs: NearestUserId;
   - MainWindow.Duo.cs: CollectBodySpots;
   - MainWindow.Views.cs: UpdateCardViewCamera, AngleButtonLabel;
   - MainWindow.Login.cs: ApplyStage;
   - MainWindow.Play.cs: ClosePauseCameraScreens, PauseScreensClosedByWindow.
5. Поиск приведения окна к шести поверхностям (grep): ни одного приведения к окну нет; в
   UiModeSwitcherTests приведения к заглушке теста (допустимы). GetField по четырём ставшим
   internal полям в тестах и tools нет.
6. Промежуточная сборка player_trial: Build succeeded без предупреждений.

## Сделано

Сущность одна: тип-переходник InputWindowHost (internal sealed class, tools/player_trial/Input/InputWindowHost.cs),
конструктор `InputWindowHost(MainWindow window)`, закрытое поле `window`, явные реализации шести
поверхностей. В исходном файле остались: переходники методов ввода к помощникам, ReadFlowState,
RegisterFlowActions/Guards, OnGestureActivated, SetUiMode, IGameChecks.SetGesturesFrozen,
ленивые поля помощников и поля-данные окна.

Перенос строк: 89 строк кода шести блоков уехали в тип; в окне на их месте 2 новые строки
(`_inputHostField` и `inputHost`); числа по блокам: IEdgePagerHost 16, IGestureScanHost 10,
IGesturePlaneHost 7, IGesturePoseHost 14, IVoiceGateHost 13, IUiModeSwitchHost 29 (+6 строк
комментариев-заголовков блоков).

Размеры (счётчик locfile, до и после):

| Файл | До | После |
|---|---|---|
| tools/player_trial/MainWindow.Input.cs | 224 | 135 |
| tools/player_trial/Input/InputWindowHost.cs | новый | 126 |
| tests/DanceLab.View.Tests/InputWindowHostTests.cs | новый | 41 |
| tools/player_trial/MainWindow.cs | 467 | 467 (3 строки помечены internal, размер не менялся) |
| tools/player_trial/MainWindow.Card.cs | 119 | 119 |
| tools/player_trial/MainWindow.Capture.cs | 189 | 189 |
| tools/player_trial/MainWindow.Duo.cs | 126 | 126 |
| tools/player_trial/MainWindow.Views.cs | 85 | 85 |
| tools/player_trial/MainWindow.Login.cs | 105 | 105 |
| tools/player_trial/MainWindow.Play.cs | 154 | 154 |

В частях MainWindow*.cs вне Input.cs правки только замена `private` на `internal` с пометкой
`// internal: InputWindowHost (T111f8in4)` в конце строки (по одной строке, 13 членов, список выше);
размеры этих файлов не изменились (замена строка в строку). Эти файлы были длиннее 200 строк кода
до задачи и остаются; их дробление идёт по другим задачам цепочки T111f8, в объём этой задачи
не входит.

Новые тесты: tests/DanceLab.View.Tests/InputWindowHostTests.cs, 2 факта
(HostReadsSameStageAndUiModeAsWindow, HostSeesNewUiModeAfterWindowSwitch), окно создаётся тем же
путём, что CreateWindowInGame из MainWindowFlowWiringTests, поток STA через StaRunner.

Числа тестов: Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск): как в ожидаемых числах;
View после 2468, до правок 2466 (разность 2 = число новых фактов).

Проверка copy_check (вторая, после исправления теста): сборка без ошибок и предупреждений
(build exit 0, ошибок 0), четыре строки Passed!: Core 1085/2 skipped, Voice 22/1 skipped,
Capture 93, View 2468; test exit 0, отказов 0.

Самопроверка отступов (pairs_norm, wsonly должен быть 0):

| Файл | pairs | same | wsonly | differs | unpaired |
|---|---|---|---|---|---|
| MainWindow.Input.cs | 111 | 1 | 0 | 10 | 100 |
| MainWindow.cs | 3 | 0 | 0 | 3 | 0 |
| MainWindow.Card.cs | 2 | 0 | 0 | 2 | 0 |
| MainWindow.Capture.cs | 1 | 0 | 0 | 1 | 0 |
| MainWindow.Duo.cs | 1 | 0 | 0 | 1 | 0 |
| MainWindow.Views.cs | 2 | 0 | 0 | 2 | 0 |
| MainWindow.Login.cs | 1 | 0 | 0 | 1 | 0 |
| MainWindow.Play.cs | 2 | 0 | 0 | 2 | 0 |

dead_fwd2: в исходном файле мёртвых пересылок не появилось; скрипт нашёл 3 ранее существовавшие
unused-пересылки в чужих файлах вне списка разрешённых (MainWindow.PlayGate.cs:56,
PreGameChrome.Card.cs:188 и 190): не тронуты.

## Неверно или неточно

- Слово в слово с оговорками: четыре статических члена окна (NearestUserId, CollectBodySpots,
  VoiceQuestionStep, GameTrackTitle) в типе зовутся квалификацией `MainWindow.` вместо `window.`
  (CS0176: к статическому члену нельзя обращаться через экземпляр); `AppMode.Scene` записан как
  `MainWindow.AppMode.Scene` (enum вложен в MainWindow).
- Первая полная проверка упала на моём тесте: я использовал несуществующее значение
  `UiMode.PreGame` (в enum только Debug и Game); второй факт переключает Game в Debug.
  После правки проверка зелёная (в журнале осталась запись первой проверки in4_build/in4_test,
  затем переписана второй).

## Пропущено

нет.


## Первый контур ведущего (19:30 мск)

Проверено по копии in4-host против базы 4a67101e.

- Порог по журналам копии: сборка без ошибок и предупреждений, четыре строки прохождений, отказов 0, вида 2468 (было 2466, разность 2 равна числу новых фактов).
- Дифф прочитан целиком: часть ввода (89 строк реализаций сняты, шесть построений помощников переведены на переходник), семь строк открытия членов в семи частях окна, новый тип InputWindowHost.cs и тест прочитаны целиком.
- Перенос: 89 строк явных реализаций переехали слово в слово, обращения через window., четыре статических члена и вложенный enum названы через MainWindow (иначе компилятор не пускает: обращение к статике через экземпляр запрещено).
- Переходник читает только те члены окна, которые уже были internal, плюс 13 открытых в этой задаче; ни одна пересылка, снятая задачей T111f8mw4, переходником не читается.
- Размеры: часть ввода 224 -> 135, новый тип 126, тест 52 строки, все в норме.

Принятые отклонения

- Ожидание брифа 130-145 строк сбылось (факт 135).
- Исполнитель попал в несуществующее значение оформления при первом прогоне и сам исправил тест; в итоговом прогоне зелёное.

Замечания критику и в хвост работ

- В новый тип скопированы все 27 строк подключения пространств имён из части ввода; большая часть не нужна.
- Два блока комментария в MainWindow.Input.cs перед построениями помощников всё ещё говорят «явные реализации ниже»; после задачи реализации живут в InputWindowHost.cs.
