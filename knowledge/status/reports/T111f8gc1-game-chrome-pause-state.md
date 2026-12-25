# T111f8gc1: GameChrome, шаг 1 (состояние паузы в подвиды, SpeedStepTable, пересылки одной строкой)

Дата: 25.12.2026
Статус: в работе

## План

1. Прочитать GameChrome.cs, GameChrome.NoButton.cs, PausePillView.cs, PauseMenuBand.cs, ChromeWiring.cs.
2. Таблица сущностей в отчёт.
3. Состояние паузы в PausePillView и PauseMenuBand, ChromeWiring читает подвиды.
4. SpeedStepTable (новый файл) + строка-пересылка в фасаде.
5. Пересылки одной строкой.
6. Снятие мёртвых членов (grep по каждому).
7. Новый тест PauseMenuStateTests.cs.
8. Самопроверка отступов (pairs_norm, wsonly 0).
9. Полная проверка copy_check.sh gc1-pause-state gc1.
10. Таблица размеров до и после.

## Сущности исходного файла (GameChrome.cs, 228 строк кода)

Фасад игрового экрана: почти все члены однострочные пересылки к подвидам через wiring (ChromeWiring). Частица GameChrome.NoButton.cs остаётся как есть.

| Что | Обязанность | Куда идёт | Строк кода до |
|---|---|---|---|
| SpeedSteps (статический массив, строки 28-37) | таблица ступеней скорости | новый SpeedStepTable.cs, тип internal static SpeedStepTable, свойство All | ~8 |
| _pausePaused (строка 416) | признак паузы | свойство Paused у PausePillView (меньше строк, чем метод SetPaused) | 1 |
| _pauseMenuRequested (строка 420) + правило «полоса только при смене состояния» (тело SetPauseMenu, строки 448-462) | запрошенное состояние меню паузы | PauseMenuBand: поле + свойство MenuRequested + метод SetOpen(bool, Action) | ~8 |
| Остаётся в GameChrome.cs | фасад: пересылки к подвидам, SetPaused/SetPauseMenu с прежними сигнатурами, конструктор с wiring | GameChrome.cs | ~211 |

Имена проверены поиском: SpeedStepTable и PauseMenuStateTests в проекте не встречаются. PlayerTrial.csproj собирает .cs по глобу, новый файл подхватится без правки csproj. InternalsVisibleTo("DanceLab.View.Tests") в tools/player_trial/InternalsVisibleTo.cs есть.

## Ход работы

- Правки внесены: GameChrome.cs (таблица, конструктор, поля сняты, SetPaused и SetPauseMenu через подвиды, 22 пересылки слиты в одну строку; 5 пересылок остались двухстрочными: SetScore 149, SetZoneScore 150, SetPauseCameraScreens 195, SetPausePageIndicator 218, ShowFinal 159 символов, все длиннее 140), PausePillView.cs (свойство Paused, делегат паузы снят), PauseMenuBand.cs (поле, MenuRequested, SetOpen), ChromeWiring.cs (два делегата сняты, чтение pauseMenu.MenuRequested и pausePill.Paused), GameChrome.NoButton.cs (pausePill.Paused).
- Тело SetPauseMenu перенесено в PauseMenuBand.SetOpen слово в слово, кроме последнего вызова UpdatePausePill(): он остался в фасаде SetPauseMenu после SetOpen, порядок действий прежний. Вызов UpdateBottomVisibility(bottomBand.GameUiShown) заменён параметром onChanged.
- Созданы: tools/player_trial/SpeedStepTable.cs, tests/DanceLab.View.Tests/PauseMenuStateTests.cs (4 факта).
- Известный блокер: бриф требует снять два делегата из конструктора ChromeWiring, но существующие тесты ChromeWiringTests.cs (строки 32-33, именованные аргументы pauseMenuRequested и pausePaused) и PausePillViewTests.cs (строки 25-32, первый аргумент () => paused) зовут старые сигнатуры. Оба файла вне разрешённого списка, не правлены. Сборка DanceLab.View.Tests без их правки падает.
- Мёртвые члены: _pausePaused снят, читателей нет (grep -w: 0 вхождений). _pauseMenuRequested снят из фасада, остался только как поле PauseMenuBand (его читают MenuRequested и SetOpen). dead_fwd2 по tools/player_trial: в GameChrome unused 0; вне задачи показаны 3 чужие unused-пересылки (MainWindow.Input.cs:171, PreGameChrome.Card.cs:188 и 190) - они остались от других задач, не тронуты.
- Пересылки, слитые в одну строку (22, схема одна: строка подписи и строка тела "=> ...;" стали одной строкой "подпись => тело;" без изменения текста): SetTrack, SetCamera, SetTime, SetDuoScreen, SetZoneLost, SetPlaying, SetSpeed, SetZoom, UpdateBottomVisibility, ShowFinalDuo, OpenPauseCamera, ClosePauseCameraScreens, ClosePauseViewsToCamera, PauseCameraPagesCount, TurnPauseCameraPage, OpenPauseViews, OpenPauseSecondRow, OpenPauseMainRow, ShowPrepare, ShowVoicePhrase, StopPoseSecondsLeft, ShowCountdown.
- Самопроверка отступов (pairs_norm, в порядке GameChrome, GameChrome.NoButton, PausePillView, PauseMenuBand, ChromeWiring): "pairs 77, same 1, wsonly 0, differs 26, unpaired 50"; "pairs 1, same 0, wsonly 0, differs 1, unpaired 0"; "pairs 12, same 5, wsonly 0, differs 2, unpaired 5"; "pairs 28, same 1, wsonly 0, differs 0, unpaired 27"; "pairs 9, same 5, wsonly 0, differs 3, unpaired 1". wsonly 0 везде; differs и unpaired это сознательные слияния, снятые поля и правки комментариев.

## Итог: размеры (счётчик locfile.cjs, до и после)

| Файл | До | После |
|---|---|---|
| tools/player_trial/GameChrome.cs | 228 | 190 |
| tools/player_trial/GameChrome.NoButton.cs | 43 | 43 |
| tools/player_trial/PausePillView.cs | 50 | 49 |
| tools/player_trial/PauseMenuBand.cs | 102 | 115 |
| tools/player_trial/ChromeWiring.cs | 97 | 96 |
| tools/player_trial/SpeedStepTable.cs | новый | 13 |
| tests/DanceLab.View.Tests/PauseMenuStateTests.cs | новый | 62 |

## Итог: проверка copy_check gc1

- build exit 1: ровно 2 уникальные ошибки, обе в DanceLab.View.Tests, обе о снятых параметрах:
  - ChromeWiringTests.cs(32,21): error CS1739, параметр pauseMenuRequested больше не существует;
  - PausePillViewTests.cs(25,32): error CS1729, у PausePillView нет конструктора с 7 аргументами.
- Voice.Tests: Passed! - Failed: 0, Passed: 22, Skipped: 1 (бриф: 22, 1 пропуск - совпало).
- Core.Tests: Passed! - Failed: 0, Passed: 1085, Skipped: 2 (бриф: 1085, 2 пропуска - совпало).
- Capture.Tests: Passed! - Failed: 0, Passed: 93 (бриф: 93 - совпало).
- View.Tests: строки Passed! нет, тесты не запускались (сборка упала на двух файлах вне списка).
- Число тестов до: в View.Tests 2333 факта [Fact] плюс 15 атрибутов [Theory]. Новых фактов 4 (PauseMenuStateTests.cs). После починки двух вызовов ожидаемый рост View.Tests ровно на 4.

## Неверно или неточно

- Бриф противоречит сам себе: пункт 1 требует «два делегата pauseMenuRequested и pausePaused из конструктора ChromeWiring снимаются», и одновременно «существующие тесты этих типов не меняются» и список разрешённых файлов без ChromeWiringTests.cs и PausePillViewTests.cs. Эти два тестовых файла зовут старые сигнатуры, без их правки сборка View.Tests не зелёная. По правилу брифа «файл вне списка - не подтвердил» я их не правил.
- Пункт «с прежним телом слово в слово» для SetOpen выполнен с одним исключением: последний вызов UpdatePausePill() не переносится (это приватная логика фасада), он остался в SetPauseMenu фасада после вызова SetOpen; порядок действий прежний.
- Заголовочные комментарии PausePillView.cs, PauseMenuBand.cs и ChromeWiring.cs подправлены по факту нового места состояния паузы (правки только в комментариях, на код и отступы не влияют).

## Пропущено

- Зелёная строка Passed! для DanceLab.View.Tests: не получена, причина выше. Нужные правки (оба файла вне моего списка, по одной небольшой правке каждый):
  1. tests/DanceLab.View.Tests/ChromeWiringTests.cs, строки 32-33: снять два именованных аргумента pauseMenuRequested и pausePaused, закрыв вызов на строке 31.
  2. tests/DanceLab.View.Tests/PausePillViewTests.cs, строки 25-32: снять первый аргумент () => paused из вызова конструктора и после конструктора добавить pill.Paused = paused; (факты б, в, г, д продолжают работать без изменений).
- Всё остальное из брифа сделано.

## Доделка T111f8gc1b

План: прочитать новые сигнатуры, снять два именованных аргумента в ChromeWiringTests.cs, снять первый аргумент и поставить Paused свойством в PausePillViewTests.cs, самопроверка отступов (wsonly 0), полная проверка copy_check.sh gc1-pause-state gc1b.

## Доделка T111f8gc1b: Сделано

- ChromeWiringTests.cs, строки 27-33 (помощник Run): сняты два именованных аргумента pauseMenuRequested и pausePaused из вызова конструктора ChromeWiring, вызов закрыт на updateBottomVisibility. Строка 21, комментарий Run: «состояние вида подставлено замыканиями» заменено на «состояние паузы и меню у подвидов» (правда о новом источнике состояния, тексты фактов не тронуты). Факты прежние: ни один факт файла не проверял правило таблетки или меню через снятые делегаты (оба были константой false), факт (д) «меню скрыто» читает PauseMenuRoot.Visibility, который ставит Build подвида PauseMenuBand; число и имена фактов прежние (5).
- PausePillViewTests.cs, строки 25-33 (помощник Run): снят первый аргумент () => paused из вызова конструктора PausePillView, после конструктора добавлена строка pill.Paused = paused;. Строка 18, комментарий Run: уточнён («состояние паузы - свойство»). Сигнатура помощника Run и все вызовы фактов не тронуты, число и имена фактов прежние (5).
- Самопроверка отступов (pairs_norm по git diff двух файлов, временные файлы .pm/gc1b_ws.diff и .pm/gc1b_ws.out): ChromeWiringTests.cs «pairs 7, same 2, wsonly 0, differs 1, unpaired 4»; PausePillViewTests.cs «pairs 7, same 2, wsonly 0, differs 1, unpaired 4». wsonly 0 в обоих; differs и unpaired это снятые аргументы, закрытие вызова и новая строка pill.Paused.
- Код игры (tools/player_trial) не тронут, правки только в двух тестовых файлах.

## Доделка T111f8gc1b: Проверка copy_check gc1b

- build exit 0, test exit 0, четыре строки Passed!, отказов 0.
- Core.Tests: Passed! - Failed: 0, Passed: 1085, Skipped: 2 (бриф: 1085, 2 пропуска - совпало).
- Voice.Tests: Passed! - Failed: 0, Passed: 22, Skipped: 1 (бриф: 22, 1 пропуск - совпало).
- Capture.Tests: Passed! - Failed: 0, Passed: 93 (бриф: 93 - совпало).
- View.Tests: Passed! - Failed: 0, Passed: 2417, Skipped: 0 (бриф ожидал 2337, см. «Неверно или неточно»).

## Доделка T111f8gc1b: Неверно или неточно

- Ожидание брифа «View 2337» против числа прогона 2417: 2337 это число атрибутов [Fact] в файлах проекта (проверено grep по копии: 2337 фактов и 15 атрибутов [Theory]; в отчёте gc1 до задачи было 2333 факта, рост ровно 4 новых факта PauseMenuStateTests, как требовал бриф), а dotnet test в отчёте прогона считает выполненные кейсы, включая 80 строк из [Theory]. Числа брифа по атрибутам сошлись, расхождения по существу нет.

## Доделка T111f8gc1b: Пропущено

- Ничего: оба пункта брифа выполнены, проверка зелёная (сборка без ошибок и предупреждений, четыре строки Passed!, отказов 0).

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка gc1b): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2417 (2413 и 4 новых факта), отказов 0.
- Прочитаны целиком: `GameChrome.cs`, `ChromeWiring.cs`, `PauseMenuBand.cs`, новые `SpeedStepTable.cs` и `PauseMenuStateTests.cs`. Сверка пар строк диффа (pairs_norm.cjs) по семи файлам: 0 пар, изменившихся только пробелами.
- 26 сознательно изменённых строк `GameChrome.cs`: таблица ступеней скорости (1), 22 пересылки, слитые из двух строк в одну (по парам сверено: заголовок и тело соединены без изменения текста), присваивание и вызов состояния паузы (2), строка конструктора (1).
- Тело `SetPauseMenu` перенесено в `PauseMenuBand.SetOpen` слово в слово (вызов правила нижней полосы стал параметром); обновление таблетки осталось в фасаде после вызова, порядок действий прежний.
- Размеры новых файлов в норме: `SpeedStepTable.cs` 13, `PauseMenuStateTests.cs` 62 строки кода. Остаток фасада 190 строк кода, в норме.
- Отступления исполнителя приняты: признак паузы у таблетки свойством, а не методом; пять пересылок остались двухстрочными (длиннее 140 символов); заголовочные комментарии трёх файлов подправлены под новое место состояния.
- Ошибка ведущего: бриф запрещал править два тестовых файла, которые зовут изменённые сигнатуры, поэтому первый исполнитель остановился на сборке тестов. Правка вынесена в малую задачу свежему исполнителю. Урок записан: в брифе на смену сигнатур разрешать правку тестов, которые их зовут.
- Число тестов вида в брифах: впредь базу не обещать, просить разность до и после (исполнитель объяснил расхождение: число атрибутов против числа выполненных проверок).
- Расход: два исполнителя, 63 вызова, около 1,51 миллиона токенов и 16 вызовов, около 0,27 миллиона.
