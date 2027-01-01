# Ревью T112s-b10-a: сужение IAttemptView, шаг 1 (I1, I3)

Объект: копия C:/work/dancelab-wt/t112sb10a, коммит 6afda5eb (родитель 0c9eb15e), диапазон `git diff main...t112sb10a`: 10 файлов, 238 вставок, 162 удалений.

Вердикт: блокирующего нет. Коммит в точности соответствует брифу исполнителя: семь поверхностей, 43 члена с сигнатурами буквально с main, семь потребителей переведены, SetZoom убран, места сборки и шесть остальных потребителей не тронуты, code_size в лимите. Сборку и тесты не запускал, они не подтверждены независимо. Правило architecture.md:97 на уровне фичи выполнено (из IAttemptView ушёл единственный член, которого фича не зовёт, это SetZoom). Но для 4 из 7 переведённых потребителей их новые поверхности шире их вызовов; так задано самим брифом исполнителя, это вопрос к ПМ по шагу 2, а не ошибка исполнителя.

## Блокирует

Замечаний нет.

## Стоит поправить

1. Правило 97 не достигнуто для четырёх из семи переведённых потребителей. Доказательство: по телу каждого файла выполнено `grep -o -E "\bgame\s*[?!]?[.]\s*[A-Za-z_][A-Za-z0-9_]*" <файл> | sort -u`.
   - tools/player/Features/AttemptStopPoseOps.cs (поле :60, IAttemptStageView, 9 членов): только `game.SetStopPoseHold`, 1 из 9.
   - tools/player/Features/UserBodyDisplay.cs (:18, IAttemptStageView): `game.SetGhostUser`, `game.SetGhostLengths`, 2 из 9.
   - tools/player/Features/VideoFrameStep.cs (:19, IAttemptStageView): `game.SetVideoZoom`, `game.SetVideoPan`, `game.SetGhostFrame`, `game.VideoPanelHeight`, `game.GhostWidth`, `game.GhostHeight`, 6 из 9.
   - tools/player/Features/PauseScreensOps.cs (:21, IAttemptPauseView, 12 членов): 10 вызовов; `SetPauseMenu` и `SetPauseMenuHint` в файле отсутствуют (`git grep -n "SetPauseMenu" -- tools/player/Features/PauseScreensOps.cs`: пусто). По фактам (explore-solid-b.md, раздел 3) их зовёт только AttemptPlayback.
   Результат совпадает с фактами. Состав поверхностей задан пунктом 1 брифа исполнителя, исполнитель ему следовал. Если шаг 2 (T112s-b10-b) не разделит IAttemptStageView по потребителю и не отдаст SetPauseMenu и SetPauseMenuHint тому, кто их зовёт, эти четыре потребителя останутся с чужими членами и после всей серии.
2. Неточный комментарий в новом файле. tools/player/Attempt/AttemptViewParts.cs:2: "// Каждая поверхность ровно с членами, которые зовёт её потребитель; сигнатуры из IAttemptView.cs". Для IAttemptPauseView и IAttemptStageView это не так (пункт 1). Для IAttemptHudView тоже: по фактам AttemptHudOps напрямую зовёт только ShowCountdown (его в этой поверхности нет), а SetPlayButton зовёт AttemptPlayback. Комментарий стоит переписать нейтрально (часть экрана и список потребителей).
3. Устаревшие комментарии в шести переведённых файлах: поле уже имеет тип части экрана, а шапки и doc-комментарии по-прежнему говорят про IAttemptView (`git grep -n -w IAttemptView` по семи файлам: 9 строк).
   - tools/player/Features/AttemptStartGateOps.cs:7 "ведёт через IAttemptView."; :43 "через IAttemptView (принцип 11,"
   - tools/player/Features/AttemptStopPoseOps.cs:6 "ведёт через IAttemptView"; :56 "через IAttemptView (принцип 11,"; :87 "(IAttemptView.SetStopPoseHold)."
   - tools/player/Features/FinalOverlay.cs:5 "через IAttemptView,"
   - tools/player/Features/PauseScreensOps.cs:7 "через IAttemptView, данные ракурсов"
   - tools/player/Features/UserBodyDisplay.cs:6 "через IAttemptView, личное состояние человека"
   - tools/player/Features/VideoFrameStep.cs:4 "через IAttemptView,"
   Исполнитель поправил только комментарий поля в AttemptStartGateOps.cs:49 ("поверхность ворот"). В PrepareCountdown.cs упоминаний нет.
4. Мёртвый член заглушки. tests/DanceLab.View.Tests/StubAttemptView.cs:52 `public void SetZoom(double zoom)`: после ухода SetZoom из IAttemptView это просто публичный метод заглушки, и его никто не зовёт. `git grep -n "SetZoom" -- tests`: заглушка Views (ViewsFeatureTests.Helpers.cs:56), проверки её журнала (ViewsFeatureTests.Zoom.cs:25,40,41), ZoomControl (ZoomControlTests.cs:52 `zoom.SetZoom(2.5)`), комментарий HudTextsTests.cs:6; вызова по заглушке попытки нет. Бриф разрешал заглушку не трогать, поэтому не блокирует; убрать можно в шаге 2 вместе с полем LastZoom (:54), читается ли оно в тестах, не проверял.

## Заметки

1. Две поверхности в этом коммите без потребителей: IAttemptHudView и IAttemptPreviewView. `git grep` новых имён по tools, tests, src: вне AttemptViewParts.cs только IAttemptView.cs:9-10 и семь потребителей. Так задумано брифом (потребители шага 2), до того это неиспользуемый код.
2. Формулировка брифа ревью про «явные реализации» с кодом не совпадает: реализаций вида IAttemptView.X в tools/player и tests нет (только комментарии AttemptFeature.cs:410 и AttemptStopPoseOps.cs:87), члены GameChrome публичные, например tools/player/GameChrome.Attempt.cs:81 `public void SetHud(string text)` и tools/player/GameChrome.cs:115 `public bool PauseCameraOpen => screens.CameraOpen;`. На сборку не влияет: публичные члены закрывают и члены базовых поверхностей.
3. Блочный комментарий T111f5e (происхождение членов отладочного слоя и призрака) из IAttemptView.cs при переносе пропал, в AttemptViewParts.cs его нет. История остаётся в tools/player/GameChrome.Attempt.cs:6 и :25, потери знания нет.
4. Служебный файл commit-msg-1.txt в коммите отсутствует, но лежит нетрекнутым в корне копии (`git status --short`: "?? commit-msg-1.txt"). Не должен попасть в следующие коммиты.
5. Место передачи, не названное в брифах: tools/player/Attempt/AttemptPlayback.cs:61 `new PrepareCountdown(game, ...)` передаёт поле IAttemptView в параметр IAttemptCountdownView; компилируется неявным приведением, файл не тронут. Комментарии tests/DanceLab.View.Tests/AttemptPauseScreensTests.cs:3 ("вида через IAttemptView"), tests/DanceLab.View.Tests/AttemptFeatureTests.Hud.cs:26 ("показ через IAttemptView") и tools/player/Features/AttemptFeature.cs:5 ("узкие поверхности: IAttemptView") теперь неточны; файлы по брифу не трогались.
6. main ушёл вперёд на 11 коммитов (0047d3b1 против точки ответвления 0c9eb15e), но ни один из 10 файлов коммита на main не менялся (`git diff --quiet 0c9eb15e main -- <файл>` для каждого: отличий нет); IAttemptView.cs, GameChrome.cs, GameChrome.Attempt.cs и StubAttemptView.cs на main без изменений; держатели IAttemptView на main те же 12 полей и 2 параметра сборки. Конфликтов по этим файлам не ожидается.

## Ответы по вопросам 1-6

1. Да. Семь поверхностей, состав и порядок членов совпадают с пунктом 1 брифа исполнителя: IAttemptGateView 3, IAttemptHudView 8, IAttemptCountdownView 4, IAttemptPauseView 12, IAttemptFinalView 6, IAttemptPreviewView 1, IAttemptStageView 9; всего 43. Сигнатуры сверены с `git show main:tools/player/Attempt/IAttemptView.cs` (44 члена): совпадают буквально, включая типы, `string?`, `CanonicalFrame?`, `double bigFontSize = 88`, переносы строк и doc-комментарии; отличий не нашёл. SetZoom в новом файле нет. Дублей нет: имена из строк вида `(void|bool|double) Name(` или `Name {` в AttemptViewParts.cs дают 43 уникальных.
2. Да, с оговоркой из заметки 2. tools/player/GameChrome.Attempt.cs:23 `internal sealed partial class GameChrome : IAttemptView`; tools/player/Attempt/IAttemptView.cs:9-10 наследует все семь поверхностей, тело пустое. Для каждого из 43 имён в GameChrome*.cs найден публичный член `public void|bool|double Name` (проверка перебором, отсутствующих 0). Заглушка tests/DanceLab.View.Tests/StubAttemptView.cs:12 `internal sealed class StubAttemptView : IAttemptView` не менялась (её нет в `git diff --name-status main...t112sb10a`).
3. Да. В IAttemptView.cs SetZoom нет. Объявления: tools/player/GameChrome.cs:246 `public void SetZoom(double zoom) => zoomControl.SetZoom(zoom);`, tools/player/Features/IViewsView.cs:15 `void SetZoom(double zoom);`. Вызовы: tools/player/MainWindow.ModeView.cs:96 `game.SetZoom(viewsFeature.ZoomValue);`, где game это `internal readonly GameChrome game = new GameChrome();` (tools/player/MainWindow.Input.cs:211); tools/player/Features/ViewsFeature.cs:292 `game.SetZoom(v);`, где `private readonly IViewsView game;` (ViewsFeature.cs:62). Других вызовов в tools/player и tests нет; число строк с SetZoom там: на main 23, на ветке 22 (разница: убранное объявление в IAttemptView.cs). Ничего не появилось и не пропало.
4. Да. В каждом из семи файлов дифф меняет ровно две строки (тип поля и тип параметра конструктора), тел методов не касается; добавлен комментарий поля в AttemptStartGateOps.cs:49. Соответствие: AttemptStartGateOps.cs:49,58 → IAttemptGateView; PrepareCountdown.cs:16,24 → IAttemptCountdownView; PauseScreensOps.cs:21,29 → IAttemptPauseView; FinalOverlay.cs:18,27 → IAttemptFinalView; VideoFrameStep.cs:19,27, AttemptStopPoseOps.cs:60,71, UserBodyDisplay.cs:18,33 → IAttemptStageView. Места сборки AttemptFeature.cs:68 и AttemptParts.cs:97 в коммите отсутствуют (обе строки `IAttemptView game,` приводятся к каждой поверхности). Шесть остальных в коммите отсутствуют и остаются на IAttemptView (число строк с ним: AttemptPlayback.cs 2, AttemptRestart.cs 2, HudTexts.cs 2, AttemptFlowCommands.cs 5, AttemptHudOps.cs 4, AttemptLiveRun.cs 4).
5. По диффу да: меняются только типы; файлов из tests/, src/ и Regression в коммите нет; в добавленных строках нет Skip, pragma, SuppressMessage, NoWarn, #nullable (`git diff main...t112sb10a | grep -E "^\+.*(Skip|pragma|SuppressMessage|#nullable|NoWarn)"`: пусто). Что тесты проходят, не подтверждено (см. ниже).
6. Да. Regression и src не тронуты. `node tools/code_size/code_size.ts 200` из корня копии: код возврата 0, "files: 1869; over 200 code lines: 1", единственный сверх лимита tests/DanceLab.View.Tests/PlayerSessionFaceTests.cs (206), в коммит не входит; AttemptViewParts.cs 173 строки физически. В коммите 10 файлов (отчёт задачи, AttemptViewParts.cs, IAttemptView.cs, семь потребителей), commit-msg*.txt среди них нет.

## Не подтверждено

- Сборка (заявлено 0 ошибок и 0 предупреждений) и прогон тестов: по правилам ревью не запускал. Статически ошибок не вижу: все 43 члена закрыты, все 17 мест конструирования семи потребителей (AttemptPlayback.cs:61, AttemptParts.cs:131-138, 10 тестовых) передают IAttemptView, GameChrome или заглушку, которые приводятся к новым поверхностям неявно.
- Настройка TreatWarningsAsErrors в проекте не смотрел; заявленные 0 предупреждений не подтверждены.
- Тип переменной view в 10 тестовых местах конструирования не вычитывал (по комментариям тестов это StubAttemptView).
- Читается ли LastZoom в тестах.
- Вывод одного вызова пришёл в неправильной кодировке (сам обрезал строки по байтам); цитаты взяты из повторного вывода без обрезки.
- Порядок «по одному файлу за вызов» не выдержан: при бюджете 12 вызовов на 10 файлов диффы сгруппированы (2 + 7 файлов), как и остальные проверки.

Просмотрено: 10 файлов диффа (AttemptViewParts.cs и IAttemptView.cs целиком, 7 потребителей по диффу), IAttemptView.cs на main, explore-solid-b.md 133-210, бриф исполнителя, отчёт исполнителя, architecture.md:97; вызовов инструментов: 10.
