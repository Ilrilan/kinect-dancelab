# T111f8sl38b: игровой экран, исправление разборки (без файлов-частиц)

Дата: 2026-12-25
Исполнитель: implementer (sl38b-chrome)

## План

1. Вернуть содержимое трёх файлов-частиц (PauseMenu, Layout, Overlays) в GameChrome.cs, удалить частицы.
2. Снять мёртвые поля _windowWidth/_windowHeight.
3. Вынести ChromeWiring (сборка подвидов и слоя наложений), слово в слово.
4. Оставить подписки на события в GameChrome, переходники-свойства.
5. Тесты ChromeWiringTests.cs, полная проверка copy_check.sh.

## Ход работы

- Базовые размеры (locfile.cjs): GameChrome.cs 195, PauseMenu.cs 37, Layout.cs 29, Overlays.cs 31, NoButton.cs 43: совпадают с брифом.
- Мёртвые поля: grep -w _windowWidth/_windowHeight по tools и tests: только объявление и два присваивания в GameChrome.Layout.cs, читающих нет. Сняты.
- Три частицы удалены (rm), члены возвращены в GameChrome.cs тремя группами в конце класса с прежними комментариями членов; using дополнять не пришлось (System.Windows и System.Windows.Controls уже есть).
- ChromeWiring.cs создан: тело конструктора GameChrome и BuildOverlay перенесены слово в слово; замены только по брифу (делегаты pauseMenuRequested()/pausePaused(), countdown.Root и finalOverlay.Card в лямбдах, StopPoseHoldRoot стал StopPoseRoot у сборщика). Порядок создания подвидов и детей оверлея прежний.
- GameChrome.cs: поле wiring, конструктор создаёт ChromeWiring с шестью делегатами, пять строк подписок на события подвидов сразу после создания, Top/Bottom/Overlay от сборщика, StopPoseHoldRoot = wiring.StopPoseRoot, PauseMenuRoot = wiring.PauseMenuRoot; 15 переходников-свойств (14 подвидов + _countdown) с прежними именами, типами и доступностью.
- dead_fwd2.cjs: unused 1, строка Features/LoginFeature.cs:122 (чужая, была до задачи); в GameChrome и ChromeWiring неиспользованных переходников нет.
- Размеры после: GameChrome.cs 228 LOC (было 195; расчёт ведущего около 240, длиннее 200), ChromeWiring.cs 97 LOC (лимит 200).
- Тесты: tests/DanceLab.View.Tests/ChromeWiringTests.cs, 5 фактов (Top/Bottom/Overlay построены; порядок десяти детей оверлея; PauseMenuRoot и StopPoseRoot в слое; ShowCountdown зовёт updatePausePill; меню паузы изначально скрыто).
- Проверка copy_check.sh: первый прогон упал на моём же новом тесте (пропущен using System.Windows.Controls в ChromeWiringTests.cs, 3 строки error CS0246/CS0019 в моём файле, чужих ошибок нет); после добавления using второй прогон: build exit 0, test exit 0.

## Сделал

- Вернул содержимое трёх файлов-частиц в tools/player_trial/GameChrome.cs (слово в слово, члены в конце класса тремя группами с прежними комментариями членов: меню паузы, размер окна и скрытие наложений, пересылки к подвидам наложений) и удалил частицы: GameChrome.PauseMenu.cs, GameChrome.Layout.cs, GameChrome.Overlays.cs. Объявление класса осталось `internal sealed partial class GameChrome` (NoButton.cs остаётся); using дополнять не понадобилось.
- Снял мёртвые поля _windowWidth/_windowHeight и два присваивания в SetWindowSize (grep по tools и tests: читающих нет).
- Создал tools/player_trial/ChromeWiring.cs (internal sealed class, 97 LOC, лимит 200): тело конструктора GameChrome и BuildOverlay перенесены слово в слово, подвиды стали закрытыми полями и открыты свойствами только с get (TopBand, BottomBand, ProgressTrack, ZoomControl, FinalOverlay, StartGate, PausePill, Countdown, PreviewPill, VoicePill, StopPose, ZoneViews, Screens, PauseMenu), плюс Top, Bottom, Overlay, StopPoseRoot, PauseMenuRoot, GameUiShown. Делегаты конструктора: countdownFillColor, hideStopPose, updatePausePill, updateBottomVisibility, pauseMenuRequested, pausePaused. Порядок создания подвидов и десяти детей оверлея прежние, строка в строку.
- GameChrome.cs: поле `private readonly ChromeWiring wiring = null!;`; конструктор создаёт сборку с делегатами, затем пять строк подписок на события подвидов (DebugClick, ZoomSelected, SpeedSelected, PauseScreensCloseClick, PauseViewsCloseClick), Top/Bottom/Overlay от сборщика, StopPoseHoldRoot = wiring.StopPoseRoot, PauseMenuRoot = wiring.PauseMenuRoot, AttachNoButton((Grid)Top) та же строка; 15 переходников-свойств (14 подвидов + _countdown) с прежними именами, типами и доступностью. Публичная поверхность прежняя, прочий код (включая частицы NoButton/Attempt/Media/RecordCard/Views) не менялся.
- Таблица «элемент: уехал или переходник»: topBand, bottomBand, progressTrack, zoomControl, finalOverlay, startGate, pausePill, countdown, previewPill, voicePill, stopPose, zoneViews, screens, pauseMenu: построение уехало в ChromeWiring, в окне остался переходник каждый; _countdown: переходник => countdown.Root; _finalCard: переходник => finalOverlay.Card (вернулся из частицы как был); _pausePaused, _pauseMenuRequested: поля остались в окне; StopPoseHoldRoot, PauseMenuRoot: свойства окна, присваиваются из wiring.StopPoseRoot/wiring.PauseMenuRoot.
- Строки кода: GameChrome.cs до 195, после 228 (расчёт ведущего около 240: совпало по порядку); ChromeWiring.cs новый 97. Необходимо ли: файл остаётся фасадом: 15 новых переходников по семьям (верхняя полоса 1: topBand; нижняя полоса 3: bottomBand, progressTrack, zoomControl; ожидание позы 1: startGate; меню паузы 1: pauseMenu; экраны ракурсов 1: screens; наложения 7: finalOverlay, pausePill, countdown, previewPill, voicePill, stopPose, zoneViews) плюс кольцо и карточка для кнопки «Нет» (_countdown, _finalCard); остальное: прежние члены публичной поверхности (~40 пересылок к подвидам, события, SpeedSteps, конструктор 25 строк), их нельзя сжимать, не правя чужие файлы.
- Тесты: tests/DanceLab.View.Tests/ChromeWiringTests.cs, 5 фактов, образец PausePillViewTests (STA через StaRunner, окно не создаётся). Число тестов View: до 2225, после 2230 (ровно +5). Прогоны: `Passed! ... Passed: 1087, Skipped: 2 ... DanceLab.Core.Tests.dll`, `Passed! ... Passed: 93 ... DanceLab.Capture.Tests.dll`, `Passed! ... Passed: 22, Skipped: 1 ... DanceLab.Voice.Tests.dll`, `Passed! ... Passed: 2230 ... DanceLab.View.Tests.dll`; build exit 0, test exit 0, отказов 0.
- dead_fwd2.cjs: `classes 357; unused forwarders 1`: единственная строка Features/LoginFeature.cs:122, чужая и была до задачи; в GameChrome и ChromeWiring пометок unused нет.

## Неверно или неточно

- В брифе тип параметра `Color countdownFillColor`, но конструкторы подвидов принимают `string` (CountdownView(string, Action), StopPoseHoldView(string)), а константа CountdownFillColor: строка; параметр сделан `string countdownFillColor`, иначе перенос слово в слово не компилируется без правки чужих файлов.
- Комментарии-заголовки трёх файлов-частиц (ссылки на удалённые файлы) в GameChrome.cs не переносились; вместо них три строки-заголовка групп («возвращено из ..., T111f8sl38b»); комментарии самих членов сохранены слово в слово.
- Строка BuildOverlay `StopPoseHoldRoot = stopPose.Root;` стала `StopPoseRoot = stopPose.Root;` (свойство сборщика называется StopPoseRoot по брифу): единственная замена вне перечисленных в брифе.
- Первый прогон copy_check упал на пропущенном using в моём новом тесте (3 ошибки CS в ChromeWiringTests.cs); прогон повторён после фикса, чужих ошибок не было.

## Пропущено

Нет.

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка sl38b): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2230 (2225 и 5 новых фактов), отказов 0.
- `ChromeWiring.cs` прочитан целиком и сверен со старым конструктором: порядок создания подвидов и десять детей слоя наложений те же, лямбды читают состояние вида через делегаты, обращения к соседним подвидам идут к собственным полям (те же объекты). Конструктор окна прочитан: пять подписок перенесены после сборки теми же лямбдами, `AttachNoButton` остался на месте.
- Отступление исполнителя принято: цвет отсчёта передан строкой (подвиды принимают строку), а не цветом, как писал бриф.
- Замечание по порядку: `AttachNoButton` теперь выполняется после сборки всех подвидов (прежде часть подвидов ещё не была создана); подписки и построение дерева от этого не зависят, прежние тесты кнопки «Нет» зелёные; окончательно проверяется прогоном с окном.
- Размеры: `GameChrome.cs` 195 → 228 (три части вернулись, конструктор и слой наложений уехали), `ChromeWiring.cs` 97, тесты 87. Файл остаётся длиннее 200: в нём фасад переходников, которые зовут окно, фича попытки, регрессии и тесты; до нормы его доведёт перевод зовущих к подвидам отдельной задачей.
- Первый полный прогон упал на отсутствии директивы using в новом тестовом файле, исправлено, второй зелёный.
