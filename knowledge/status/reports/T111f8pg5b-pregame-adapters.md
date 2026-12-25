# T111f8pg5b: главный файл экрана до игры, шаг 5б (снятие переходников к подвидам)

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/pg5b-adapters (ветка pg5b-adapters)
Исходный файл: tools/player_trial/PreGameChrome.cs

## Ход работы

- Создан отчёт, замер исходного файла: 231 строк кода (locfile).
- Прочитан главный файл и разведка (раздел 4а, таблица устарела частично: сверено свежим grep по 65 именам, выгрузка в .pm/pg5b_names.txt).
- Классификация: читатели в частях класса и внешних типах переносятся на подвид; читатели в тестах: backButton (рефлексия GetProperty), loginDigit, loginDigitCaption (LoginRitualStateTests), PageRingForwardElement/PageRingBackwardElement (LayoutBandTests.Helpers, LayoutBandRecordsTests.Helpers): переходники остаются.
- Главный файл: снято 59 переходников (10 блочных замен), пометки backButton/loginDigit/loginDigitCaption обновлены, band дополнена пометка; открыты internal headerView, tutorialView, loginScenesView, loginStateBlockView, loginDuoPanelView; конструктор и IsBandFrame/SetStatusLine переведены на подвиды.
- Дальше: перевод читателей в частях класса и внешних типах.
- Переведены читатели: части класса (Card, Navigation, SceneCheck, SceneSetup, Tutorial, Header, Login, Scene, Camera, Settings) и внешние типы (ChromeGridMetrics, DuoLoginStateView, LoginBlockUpdater, LoginScenePanels, ProfileScreens). Все правки точечными заменами и replace_all по однозначным именам.
- Самопроверка поиска снятых имён: остались только пометка-переходник loginDigitCaption (главный файл), его тест-читатели (LoginRitualStateTests 88, 104), комментарий-однофамилец в тестах (LayoutFitsScreen.cs 247, упоминание bandPanel в тексте пояснения) и комментарий в ChromeGridMetrics.cs:62, обновлён на band.BandPanel.
- Отступы: wsonly 0 по всем 16 файлам (главный файл проверен диффом от main, правки уже зафиксированы чекпойнтом ведущего 20:03).
- Размеры (locfile, до -> после): PreGameChrome.cs 231 -> 172; Login.cs 222 -> 222 (число строк не менялось, был длиннее 200 ещё на main); остальные в пределах 61-198.

## Сделано

Снято 59 однострочных переходников главного файла к подвидам, 146 вхождений переведено на прямые обращения (в частях класса: `подвид.Имя`, во внешних типах: `chrome.подвид.Имя`). Новых типов нет, прежние тесты не менялись. Поле подвида, читаемое извне, открыто internal точечной заменой с пометкой `// internal: читатели подвида (T111f8pg5b)`: headerView, tutorialView, loginScenesView, loginStateBlockView, loginDuoPanelView; у band дополнена существующая пометка. Пометки оставленных переходников backButton, loginDigit, loginDigitCaption переписаны на фактического читателя. Групповой комментарий «Вход вдвоём…», вводивший снятую группу, удалён вместе с ней.

| Подвид | Снято переходников | Переведено вхождений | Оставленные имена и причина |
|---|---|---|---|
| headerView | 9 | 29 | backButton: рефлексия теста MainWindowFlowWiringTests.BackButton (GetProperty по имени) |
| tutorialView | 9 | 24 | нет |
| sceneSetupScreenView | 11 | 23 | нет |
| sceneCheckMockView | 3 | 3 | нет |
| scene3dView | 1 | 2 | нет |
| loginScenesView | 10 | 14 | нет |
| loginStateBlockView | 1 | 12 | loginDigit, loginDigitCaption: читают тесты LoginRitualStateTests (88, 104 и соседние); их читатели в DuoLoginStateView и LoginBlockUpdater переведены |
| loginDuoPanelView | 12 | 26 | нет |
| band | 3 | 13 | contentRowLabel: не однострочник (свойство с get и set; пишут ProfileScreens и части класса) |
| Итог | 59 | 146 | однострочников осталось 5: backButton, loginDigit, loginDigitCaption, PageRingForwardElement, PageRingBackwardElement (последние два читают тесты LayoutBandTests.Helpers 202 и LayoutBandRecordsTests.Helpers 113) |

Однофамильцы, не тронутые заменами: собственные поля Band.cs, ContentRows.cs, MeasuresScreen.cs, BandFrameGeometry.cs, SceneSetupMarks.cs, ScreenPanelsVisibility.cs, BandFrame.cs, PreviewScreens.cs; параметры HeaderPlateOffsets.cs, NoButtonPlacement.cs, StatusTexts.cs (bandFrame), LoginDuoPanelView.cs (loginState); локальная кнопка TopBand.cs; локальные backButton в NoButtonPlacementTests и SettingsScreenTests; комментарий-упоминание bandPanel в LayoutFitsScreen.cs 247 (тесты не меняются). Комментарий в ChromeGridMetrics.cs 62, ссылавшийся на снятый переходник, обновлён на band.BandPanel (строка, которую он поясняет, переведена этой задачей).

Отступы (pairs_norm): все 16 изменённых файлов wsonly 0. Главный файл проверен диффом от main (правки уже зафиксированы чекпойнтом ведущего 20:03): pairs 205, same 4, wsonly 0, differs 16, unpaired 185; остальные файлы по рабочему diff: wsonly 0 у каждого (pairs 1-18).

Размеры (locfile, строк кода):
| Файл | До | После |
|---|---|---|
| PreGameChrome.cs | 231 | 172 (норма 166-176 выдержана) |
| PreGameChrome.Card.cs | 140 | 140 |
| PreGameChrome.Navigation.cs | 173 | 173 |
| PreGameChrome.SceneCheck.cs | 158 | 158 |
| PreGameChrome.SceneSetup.cs | 198 | 198 |
| PreGameChrome.Tutorial.cs | 145 | 145 |
| PreGameChrome.Header.cs | 101 | 101 |
| PreGameChrome.Login.cs | 222 | 222 |
| PreGameChrome.Scene.cs | 61 | 61 |
| PreGameChrome.Camera.cs | 140 | 140 |
| PreGameChrome.Settings.cs | 194 | 194 |
| ChromeGridMetrics.cs | 77 | 77 |
| DuoLoginStateView.cs | 197 | 197 |
| LoginBlockUpdater.cs | 177 | 177 |
| LoginScenePanels.cs | 98 | 98 |
| ProfileScreens.cs | 100 | 100 |

У 15 файлов правки внутри строк, число строк не изменилось. PreGameChrome.Login.cs (222) был длиннее 200 ещё на main; дробление этого файла вне задачи.

Тесты: новых фактов нет. Числа до правок взяты из брифа, после правок из проверки; совпали: Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск), View 2475. Строки проверки: `Passed! ... DanceLab.Core.Tests`, `Passed! ... DanceLab.Capture.Tests`, `Passed! ... DanceLab.Voice.Tests`, `Passed! ... DanceLab.View.Tests`, `test exit 0`, `build exit 0`.

## Неверно или неточно

- Отдельного прогона тестов до правок не делалось (экономия бюджета): числом «до» считены ожидаемые числа брифа; совпадение с результатом после правок это подтверждает.
- Пары отступов главного файла сняты диффом main...HEAD: рабочий diff на момент проверки пуст, потому что ведущий зафиксировал правки главного файла чекпойнтом 20:03 (пульс). Остальные 15 файлов проверены рабочим diff.
- dead_fwd2.cjs не запускался: снятые имена проверены прямым grep (пусто, кроме однофамильцев и оставленных переходников), что покрывает ту же проверку для этой задачи.

## Пропущено

- нет


## Первый контур ведущего (20:18 мск; в этой строке прежде стояло 20:25, поправка ведущего по часам)

Проверено по копии pg5b-adapters против базы 6104e53b (контрольные точки хартбита в копии сложены к базе до просмотра).

- Порог по журналам копии: сборка без ошибок и предупреждений, четыре строки прохождений, отказов 0, вида 2475.
- Парность строк по шестнадцати файлам: 321 пара, изменившихся только пробелами 0.
- Перевод читателей проверен механически новым скриптом ведущего (fwd_subs.cjs строит правила замены из снятых переходников, pairsub_check.cjs применяет их к старым строкам): 115 изменённых пар в пятнадцати файлах читателей, 106 совпали с новой строкой после подстановки, десять прочитаны вручную: все десять верные (скрипт принял имена публичных свойств за имена переходников, отсюда ложные срабатывания).
- Сверка старых строк главного файла с новыми: 231 строка кода было, 79 не совпали, все объяснены: 59 снятых переходников, пять строк-объявлений полей подвидов со сменой закрытости и пометкой, пять строк конструктора и одной строки состояния, где чтение через переходник заменено прямым обращением к подвиду.
- Размеры подтверждаю: главный файл 231 -> 172, в норме; остальные файлы без роста числа строк кода сверх нескольких строк пометок.

Принятые отклонения

- Прогон тестов до правок исполнитель не делал (экономия бюджета); числа после правок совпали с ожидаемыми.
- Скрипт поиска мёртвых пересылок не запускался; снятые имена проверены прямым поиском.

Замечания критику

- Пять имён остались переходниками ради тестов (backButton, loginDigit, loginDigitCaption, PageRingForwardElement, PageRingBackwardElement): читатели в тестах можно перевести на подвид, тогда переходники снимутся.
- Пометка поля band ссылается на две задачи через точку с запятой.
