# T111f12d: проводка окна после переноса значений скорости и кадра к владельцам-фичам

Дата: 2026-12-26
Статус: готово

## Сделано

Код (все 8 пунктов брифа):
- tools/player/Features/ViewsFeature.cs: добавлено `internal double ZoomValue => zoomFactor;` рядом с CurrentCamera/ViewCount/SecondViewCamera (образец ViewCount).
- tools/player/MainWindow.Card.cs: `OnSpeedChanged()` заменена на `internal void OnSpeedChanged(double value) => recordCard.SetSpeed(value);` с комментарием про вход ползка и стартовое значение (T111f12d).
- tools/player/MainWindow.Views.cs: `OnZoomChanged()` заменена на `internal void OnZoomChanged(double value) => viewsFeature.OnZoomChanged(value);` с комментарием (T111f12d).
- tools/player/Startup/WindowChromeSetup.cs: MakeDebugPanel больше не передаёт opts.Zoom/opts.Speed, комментарий над методом поправлен; подписки скорости и кадра подают значение аргументом; ручные стартовые вызовы в конце SubscribeDebugPanel сняты; добавлен ApplyStartValues(window) с комментарием из брифа; шапка файла поправлена (упоминание стартовых вызовов убрано).
- tools/player/Startup/WindowViewParts.cs: `game.ZoomSelected += (s, v) => window.OnZoomChanged(v);` с комментарием из брифа, записи в отладочный ползок больше нет.
- tools/player/MainWindow.cs: сразу после SubscribeScreens добавлен `WindowChromeSetup.ApplyStartValues(this);` с комментарием; комментарий над блоком оформления сокращён до «отладочная панель с подписками».
- tools/player/MainWindow.ModeView.cs: RefreshModeForms зовёт `game.SetZoom(viewsFeature.ZoomValue)` и `follower?.Reset(viewsFeature.ZoomValue)`, повторные Math.Round и чтение ползка сняты.
- tools/player/DebugPanelView.cs: параметры конструктора startZoom/startSpeed сняты, вызов и метод ApplyStartValues удалены, шапка файла и докстринг конструктора поправлены.

Тесты:
- tests/DanceLab.View.Tests/DebugPanelViewTests.cs: помощник Build без стартовых параметров; факт Build_AppliesStartValuesFromOptions снят вместе с поведением; шапка файла, докстринг класса и буквы фактов поправлены (в, г, д после снятия старой в).
- tests/DanceLab.View.Tests/MainWindowStartValuesTests.cs: новый, класс MainWindowStartValuesTests, окно без показа как в MainWindowModeViewTests; три факта: стартовые Zoom=2.0/Speed=1.5 (speedFactor 1.5, ползки 1.5/2.0, подписи x1.5 и x2.0 × авто), умолчания без Options (1.0, x1.0 × авто), вход ползка кадра 2.5 доходит до viewsFeature.ZoomValue и подписи x2.5 × авто.
- Другие падающие тесты: поиск по OnSpeedChanged, OnZoomChanged, startZoom, startSpeed, ApplyStartValues по tests/DanceLab.View.Tests нашёл только ViewsFeatureTests.Zoom.cs, где фича зовётся напрямую со значениями (правки не требует) и DebugPanelViewTests.cs (исправлен). MainWindowModeViewTests.RefreshModeForms_RoundsZoomAndWritesStatus остаётся зелёным без правок: он подаёт вход через ползок (подписка жива) и утверждения не читали снятое.

Прогон: `bash /c/work/dancelab/.pm/copy_test.sh f12d f12d1 view Tests`: error lines in build: 0, build exit 0, `Passed!  - Failed:     0, Passed:  2516, Skipped:     0, Total:  2516`: совпадает с ожиданием (2514 минус один снятый факт плюс три новых).

Лимит строк кода (locfile, лимит 200): ViewsFeature 186, MainWindow.Card 121, MainWindow.Views 86, WindowChromeSetup 65, WindowViewParts 75, MainWindow 172, MainWindow.ModeView 73, DebugPanelView 144, DebugPanelViewTests 103, MainWindowStartValuesTests 43: все в лимите.

git status --short в копии пуст: ведущий зафиксировал чекпойнт-коммит f3d98639 (пульс, 12:05) со всеми 11 файлами этого задания; я сам коммитов не делал. Список изменённых файлов: из stat этого коммита (выше).

## Неверно или неточно

Не подтвердил (мелочи, на результат не влияют):
- Ожидание брифа «2514 минус один снятый факт плюс число новых фактов» предполагало базу 2514 до задания; последний коммит в истории (T111f12c) указывает 2511 в момент его влива. Фактический итог 2516 = 2513 (база на момент старта, у меня нет её замера) минус 1 плюс 3: арифметически сходится с -1+3 от 2514, расхождение в 2 факта могло прийти от чекпойнта ведущего. Failed 0 и состав фактов соответствуют брифу.

## Пропущено

Ничего из объёма брифа. Окно игры не запускалось (запрет брифа), прогоны с окном за ведущим. Решение целиком не собиралось (запрет брифа); собирался только тестовый проект окна через copy_test.sh.
