# T111f8vw2: игровой экран вдвоём и игровое оформление (вынос подвидов окна)

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/vw2-duohud (ветка vw2-duohud)

## План

- Подвид 1: DuoScreenView (tools/player_trial/DuoScreenView.cs) из секции «игровой экран вдвоём (trial-duel, S4, T107e)».
- Подвид 2: HudShellView (tools/player_trial/HudShellView.cs) из секции «игровое оформление (S52)» + блок «размеры меню паузы от площади (S148, T109m5)».
- Тесты: tests/DanceLab.View.Tests/DuoScreenViewTests.cs, HudShellViewTests.cs.
- Проверка: bash /c/work/dancelab/.pm/copy_check.sh vw2-duohud <метка>.

## Ход работы

Прочитаны диапазоны конструктора: duo 1211-1255 (комментарий «игровой экран вдвоём (trial-duel, S4, T107e)»), hud 1264-1291 (комментарий «игровое оформление (S52)» до «Общий вход команд (T111f2b2»), блоки полей: duo-поля 351-394, playAreaHost/playArea/playRoot 596-605. Окно: partial: Regression/*.cs и MainWindow.*.cs содержат части того же класса MainWindow (DuoRegression.cs:35), поэтому приватные переходники-свойства покрывают всех читателей.

Таблица читателей (вне главного файла окна):

| Элемент | Кто читает вне секции | Уезжает / переходник |
|---|---|---|
| duoViews | MainWindow.Duo.cs (Visibility, Layout), MainWindow.Input.cs:948 (запись Margin), MainWindow.Views.cs:66 (IViewsHost) | уезжает, переходник `duo.DuoViews` |
| duoLeftZone, duoRightZone | MainWindow.Duo.cs, Regression/DuoRegression.cs (ширины, видимость) | уезжают, переходники |
| zoneGhostLeft, zoneGhostRight | MainWindow.Duo.cs, MainWindow.Card.cs:78-79 (IRecordCardHost), Features/RecordCardLoader.cs | уезжают, переходники; internal DuoZoneGhostLeft/Right форвардятся в подвид |
| duoDividerLayer, duoLeftDivider, duoRightDivider | MainWindow.Duo.cs:316-322 (позиции на тике) | уезжают, переходники |
| duoCenter | MainWindow.Duo.cs:594 (поле), MainWindow.Views.cs:68, Features/SecondViewController.cs, Regression | остаётся полем окна (объявлен в MainWindow.Duo.cs, чужой файл), параметр подвида |
| views | MainWindow.Duo.cs:595 (поле), MainWindow.Input.cs:948 | остаётся полем окна, параметр Margin |
| mainArea | весь код окна (sceneView, overlay, playRoot) | остаётся полем окна, родитель-параметр |
| game (GameChrome) | MainWindow.Input.cs:990 (поле), многие части | остаётся полем окна, параметр (ZoneScoreElement/ZoneHintElement/Top/Bottom/SetWindowSize) |
| playRoot | MainWindow.Login.cs (ILoginHost), MainWindow.Input.cs, Features/LoginFeature.cs, Regression (К16-d) | уезжает, переходник internal `playRoot => hudShell.PlayRoot` |
| playArea | MainWindow.Settings.cs (ISettingsHost), Features/SettingsWindowChrome.cs | уезжает, переходник |
| playAreaHost | MainWindow.Settings.cs (ISettingsHost), Regression/DuoRegression.cs:160 | уезжает, переходник |
| shell | MainWindow.Input.cs:1028 (поле, чужой файл), MainWindow.SceneCheck.cs, MainWindow.Input.cs, Regression (К16-b) | остаётся полем окна, параметр подвида |
| sceneView, game.Overlay (строки 1257-1259 между секциями) | sceneView: SensorPanelView-переходник; Overlay: GameChrome | остаются в окне: элементы других частей, не duo-элементы |
| bars (строки 1261-1262: пришивка к playRoot) | MainWindow.cs:626 (поле), MainWindow.Input.cs, Regression | поле остаётся в окне; пришивка уехала в HudShellView параметром (bars): иначе playRoot читался окном до создания подвида, NRE в 69 тестах |
| preGame.Root, gestureOverlay.Root | поля MainWindow.Startup.cs / MainWindow.Input.cs | остаются полями окна, параметры подвида |
| playAreaHost.SizeChanged (ApplyPlayArea) | метод окна | делегат Action в конструктор подвида |
| shell.SizeChanged (game.SetWindowSize) | читает только game и shell (параметры) | уезжает в подвид целиком |
| preGame.DebugRequested (SetUiMode) | метод окна | остаётся в окне, строка не менялась |

Строки кода MainWindow.cs до: 917.

Перенос выполнен:

- `tools/player_trial/DuoScreenView.cs` (80 строк кода): конструктор строит duoViews с тремя колонками, зоны игроков, призраки зон, слой разделителей (код перенесён слово в слово, имена элементов с подчёркиванием); параметры views, mainArea, duoCenter, game. Конструктор 45 строк (лимит 80 не превышен). Свойства get: DuoViews, LeftZone, RightZone, ZoneGhostLeft, ZoneGhostRight, DividerLayer, LeftDivider, RightDivider.
- `tools/player_trial/HudShellView.cs` (37 строк кода): конструктор строит playAreaHost, playArea, playRoot, пришивает панели отладки (bars, параметр) и полосы game.Top/game.Bottom/mainArea, собирает ступени в shell, обёртку площади, подписывает shell.SizeChanged на game.SetWindowSize; делегат Action playAreaChanged пришит к playAreaHost.SizeChanged (образец CountdownView). Параметры: game, mainArea, shell, preGameRoot, gestureOverlayRoot, bars, playAreaChanged. Свойства get: PlayAreaHost, PlayArea, PlayRoot.
- `tools/player_trial/MainWindow.cs` 917 -> 852 строк кода (минус 65: блоки полей duo и playAreaHost/playArea/playRoot, две секции построения с пришивкой bars; взамен 2 поля подвидов, 2 строки создания, 11 переходников, Content и подписка preGame.DebugRequested на месте). Поле подвида duo названо duoScreen: имя duo занято полем bool (MainWindow.Startup.cs:1008). shell остался полем окна (объявлен в MainWindow.Input.cs, чужой файл не правился) и передан параметром.
- Тесты: `tests/DanceLab.View.Tests/DuoScreenViewTests.cs` (5 фактов) и `tests/DanceLab.View.Tests/HudShellViewTests.cs` (4 факта: порядок слоёв корня bars, game.Top, game.Bottom, mainArea; ступени shell; обёртка площади; делегат окна по SizeChanged: событие поднимается через внутренний конструктор SizeChangedEventArgs, без окна раскладкой оно не срабатывает). Всего 8 новых фактов.
- Точечный прогон 8 фактов: Passed 8, Failed 0. Сборка PlayerTrial и View.Tests: 0 ошибок, 0 предупреждений.
- dead_fwd2 по tools/player_trial: classes 314; unused 1: Features/LoginFeature.cs:121 `private void EnterDuo() => host.EnterDuo();`. Строка чужая, существовала до задачи (тот же unused и в основной папке C:/work/dancelab без моих правок, classes 325; unused 1); строк подвидов и окна с пометкой unused нет, чужие строки не трогал.

Полный прогон copy_check запущен (метка T111f8vw2).

Итог полного прогона (метка T111f8vw2, до фикса): build exit 0, 0 ошибок и предупреждений, но View.Tests Failed 69 из 2135 (итого 2135 = 2127 базы + 8 новых). Диагноз временным пробным фактом (удалён): NullReferenceException на get_playRoot: строка `playRoot.Children.Add(bars)` (1210-1211) оставалась в окне до создания HudShellView, у которого playRoot теперь строится. Прогон с ошибкой не завис: зависание второго точечного прогона было следствием упавшего тестового хоста, полный прогон после фикса прошёл нормально.

Фикс: пришивка bars уехала в конструктор HudShellView параметром StackPanel bars, порядок детей playRoot сохранён (bars, game.Top, game.Bottom, mainArea). Тесты HudShellView обновлены под новый порядок и параметр.

## Итог (25.12.2026)

### Сделано

- Подвид `DuoScreenView` (T111f8vw2, игровой экран вдвоём, S4-S6): `C:/work/dancelab-wt/vw2-duohud/tools/player_trial/DuoScreenView.cs`, 80 строк кода; конструктор 45 строк строит duoViews с тремя колонками, зоны игроков duoLeftZone/duoRightZone, призраки зон, слой разделителей (код перенесён слово в слово, параметры views, mainArea, duoCenter, game); открытые свойства get: DuoViews, LeftZone, RightZone, ZoneGhostLeft, ZoneGhostRight, DividerLayer, LeftDivider, RightDivider.
- Подвид `HudShellView` (T111f8vw2, игровое оформление, S52): `C:/work/dancelab-wt/vw2-duohud/tools/player_trial/HudShellView.cs`, 37 строк кода; конструктор строит playAreaHost, playArea, playRoot, пришивает bars (параметр), game.Top, game.Bottom, mainArea, собирает ступени в shell и обёртку площади, подписывает shell.SizeChanged на game.SetWindowSize, playAreaHost.SizeChanged на делегат окна (Action playAreaChanged, образец CountdownView).
- Окно `C:/work/dancelab-wt/vw2-duohud/tools/player_trial/MainWindow.cs`: 917 -> 852 строки кода (минус 65). Таблица «уехал или переходник» выше; 11 переходников-свойств с прежними именами, типами и доступностью; поле подвида duo названо duoScreen (duo занято bool-полем в MainWindow.Startup.cs); shell остался полем окна (чужой файл MainWindow.Input.cs не правился), передан параметром; внутренние DuoZoneGhostLeft/Right и переходники IRecordCardHost/ILoginHost/ISettingsHost/IViewsHost читают подвиды без правок своих файлов.
- Тесты: `tests/DanceLab.View.Tests/DuoScreenViewTests.cs` (5 фактов) и `tests/DanceLab.View.Tests/HudShellViewTests.cs` (4 факта). Без окна, STA через StaRunner.
- Числа тестов DanceLab.View.Tests: 2127 до, 2135 после (ровно +8). Полный прогон copy_check (метка T111f8vw2b): build exit 0, ошибок и предупреждений 0, все зелёные:

```
Passed!  - Failed:     0, Passed:  1081, Skipped:     2, Total:  1083 - DanceLab.Core.Tests.dll
Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93  - DanceLab.Capture.Tests.dll
Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23  - DanceLab.Voice.Tests.dll
Passed!  - Failed:     0, Passed:  2135, Skipped:     0, Total:  2135 - DanceLab.View.Tests.dll
test exit 0
```

- dead_fwd2 по `tools/player_trial/*.cs`: classes 314; unused 1: Features/LoginFeature.cs:121 `private void EnterDuo() => host.EnterDuo();`, строка чужая и существовала до задачи (тот же unused в основной папке без моих правок); строк подвидов и окна с пометкой unused нет.

### Неверно или неточно

- Бриф говорит «Здесь создаются GameChrome и корень оформления (shell)»: в текущем коде оба создаются инициализаторами полей в чужих файлах (MainWindow.Input.cs:990, 1028), не в секции 1264-1291; перенести их без правки чужого файла нельзя, поэтому они остались полями окна и переданы параметрами подвида.
- Бриф задаёт секцию duo «до комментария игровое оформление (S52)»: по этому диапазону в секцию попадали строки 1257-1262 (sceneView, game.Overlay, bars): элементы других частей, не duo-элементы; они оставлены в окне, кроме пришивки bars, которая уехала в HudShellView параметром из-за порядка детей playRoot (см. фикс ниже).
- Первый полный прогон (T111f8vw2) поймал мой дефект порядка: окно читало playRoot (пришивка bars) до создания HudShellView: 69 отказов NRE в тестах окна. Диагностировано временным пробным фактом (исходный стек исключения), исправлено переносом пришивки bars в конструктор подвида; прогон T111f8vw2b полностью зелёный.
- Строки duoViews и zoneGhost-и оказались с читателями вне секции во всех 8 случаях: все уехали с переходниками, «переезжает целиком» не случилось ни для одного duo-элемента.

### Пропущено

Нет.

## Итог ведущего (первый контур)

- Сравнение строк: старый файл (снимок 918782ae, 917 строк кода) против MainWindow.cs и двух подвидов, после возврата новых имён полей подвида к прежним не найдено 6: две пересылки к призракам зон (теперь через подвид), два объявления разделителей (в подвиде короткие имена типов с подключением пространства имён), объявление корня игрового экрана (теперь пересылка, доступность internal сохранена) и строка Content окна (теперь через подвид). Все шесть объяснены, поведение то же.
- Переходники окна сохранили имена и доступность: duoViews, duoLeftZone, duoRightZone, zoneGhostLeft, zoneGhostRight, duoDividerLayer, duoLeftDivider, duoRightDivider, DuoZoneGhostLeft, DuoZoneGhostRight, playRoot (internal, читает Regression/PreGameLoginRegression), playArea, playAreaHost.
- Чужие файлы не менялись: в разнице копии только MainWindow.cs, два подвида, два файла тестов и отчёт. Числа тестов: 2127 до, 2135 после (ровно 8 новых фактов: 4 и 4; в отчёте исполнителя 5 и 4, по атрибутам Fact в файлах 4 и 4). Первый прогон исполнителя дал 69 отказов (пришивка полос стояла раньше создания корня), после исправления порядок детей корня прежний, повторный прогон зелёный; это найдено и исправлено исполнителем до отчёта, ведущий проверил по описанию и по разнице.
- Расход выше бюджета (110 вызовов, около 6,94 миллиона токенов): два полных прогона и разбор 69 отказов. Найденное показывает, что вынос корня окна трогает порядок сборки: следующие шаги окна (звук, носители, затемнения, панель отладки) идут с явным требованием сохранять порядок детей корня и с проверкой тестов окна до и после.
