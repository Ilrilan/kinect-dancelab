# Ревью T112z-e3-b (компоновка экранов до игры)

Вердикт: блокирующего нет.

Все пути ниже относительно C:/work/dancelab-wt/t112ze3b (коммит c82a3ff5), если не указана другая папка.

## Стоит поправить

1. Титул «Второй ракурс» не обновляется на голосовом пути. Титул зависит от secondRowOpen: tools/player/PreGameChrome.Navigation.cs:253-257 `if (CurrentScreen == PreGameScreen.Camera && secondRowOpen) { ... headerView.Breadcrumbs.Text = "Второй ракурс"; }`. Вызов SetBreadcrumbs() добавлен только в три места: tools/player/PreGameChrome.Camera.cs:42, :57, :192 (полный список вызовов по grep: Navigation.cs:170, Camera.cs:42/:57/:192, RecordCardState.cs:127, последний только в SetRecord). Голос «один ракурс» / «два ракурса» идёт иначе: tools/player/RecordCardState.cs:195 `host.SecondRowOpen = false; // один ракурс: ряда второго вида нет`, сеттер только присваивает (tools/player/PreGameChrome.Card.cs:234), затем RebuildCamera (PreGameChrome.Camera.cs:66-69) `BuildCameraPositionRows(); UpdateRecordStatusLine();`, без SetBreadcrumbs. Итог: на экране «Ракурс» после голосовой смены числа ракурсов ряд перестроен, титул остаётся прежним («Второй ракурс» над закрытым рядом или «Ракурс» над открытым). Что голосовая команда обрабатывается именно на экране Camera, не подтвердил. Лечится одной строкой (host.SetBreadcrumbs() из SetViewsState либо из RebuildCamera) и тестом.

2. Тест таблицы параметров не доказывает «крупнее» (пункт 4 брифа). Было: tests/DanceLab.View.Tests/LayoutFitsSceneParamsTests.cs:70-71 `Math.Abs(layout.SceneParamsValueFontSize - (0.023 * height)) < 0.1`. Стало (:73-74): `layout.SceneParamsValueFontSize >= (0.02 * height) - 0.1 && layout.SceneParamsValueFontSize <= (0.028 * height) + 0.1`. Полоса 0,02..0,028 включает прежние 0,023 и меньшее значение; шрифт подбирается по ширине (tools/player/SceneParamsTableContent.cs:47 «шрифт подбирает FitSceneParamsFonts»), поэтому при подборе вниз тест зелёный, а таблица не крупнее прежней. Фактическое подобранное значение при 1265 и 1320 не подтвердил (гонять запрещено). Нижняя граница должна быть выше 0,023.

3. Индикатор страницы «Ракурса» проверен на подставном значении, а не на расчёте. tests/DanceLab.View.Tests/RecordCardStateTests.cs:27 `public string CameraPageText { get; set; } = "1 из 2";`, новый тест :146-159 (`var host = new StubHost { Screen = PreGameScreen.Camera, CameraPageText = string.Empty };`, затем `"2 из 2"`) проверяет только склейку префикса. Сам tools/player/PreGameChrome.Camera.cs:79-86 (`return pages > 1 ? (cameraPage + 1).ToString(inv) + " из " + pages.ToString(inv) : string.Empty;`) и смена после TurnCameraPage тестом не покрыты: grep CameraPageLabel по tests/DanceLab.View.Tests даёт 0 строк, TurnCameraPage есть только в FlowRecordButtonsTests.cs:150, :168. Новые тесты на плитку 9 (tests/DanceLab.View.Tests/CameraRowsTileNineTests.cs:14-37) и заливку включателя (tests/DanceLab.View.Tests/FlowMiscButtonsTests.cs:162-182) проверяют факт поведения, а не константу.

4. Потерянная и отсутствующие проверки:
   a) tests/DanceLab.View.Tests/RecordCardStateTests.cs:140-143: после `state.SetViewsState(3, "c09");` прежнее `Assert.Equal("Положений: 9 · основной: Ракурс c01", state.RecordStatusText);` убрано без замены, строка подсказки при одном ракурсе больше не проверяется.
   b) Порядок «результат над инструкцией» (главная правка пункта 3): tools/player/PreGameChrome.SceneSetup.cs:92 `MoveTo(sceneSetupScreenView.LowInstructions, sceneSetupScreenView.Texts);` тестом не покрыт; LowInstructions в тестах есть только в проверках построения (tests/DanceLab.View.Tests/SceneSetupViewTests.cs:106 `Assert.Same(view.LowInstructions, view.Texts.Children[3]);`) и SceneSetupStepPanelsTests.cs:73.
   c) Скрытие точки на вопросе без сцены: tools/player/PreGameChrome.SceneCheck.cs:181-183 тестом не покрыто, RingTrack в тестах встречается только в SceneCheckMockViewTests.cs:67 `Assert.Equal(Visibility.Visible, view.RingTrack.Visibility);` (вид без хрома).
   d) RecordsPageHint (tools/player/PreGameChrome.Styles.cs:210-220), ViewsVoiceHint (:224-228), титул «Второй ракурс» (Navigation.cs:253-257) и видимость HeardPhrase (tools/player/PreGameChrome.Header.cs:119-121): в tests/DanceLab.View.Tests нет ни одной строки с этими именами, кроме HeaderViewTests.cs:42 (порядок детей шапки).

5. Устаревшие тексты:
   a) tests/DanceLab.View.Tests/LayoutFitsSceneParamsTests.cs:152-153: утверждение сменено на `(0.032 * height)`, сообщение осталось `"«Сцена не настроена» не 0,028 H: "`.
   b) tools/player/PreGameChrome.Card.cs:58: комментарий `«Положений: N» и регрессия считают весь список` описывает строку, которой больше нет (tools/player/RecordCardState.cs:239-240).

6. Подписи трёх кнопок входа: проверки влезания нет. Ширины 95/165/145 (tools/player/LoginBlockUpdater.cs:195-197), текст 18 px полужирный (tools/player/GameButtons.cs:113-114 `FontSize = 18, FontWeight = FontWeights.SemiBold`), TextTrimming не задан (GameButtons.cs:110-116). Тест tests/DanceLab.View.Tests/LoginPanelFitsTests.SuggestLogin.cs:48-73 проверяет наличие трёх кнопок, равенство верхов (0,5 px) и вхождение кнопок в блок состояния; влезание текста «Выбрать профиль» (15 знаков) в 165 px и «Новый профиль» (13 знаков) в 145 px не проверено ничем. По прикидке (около 9 px на знак плюс поля кнопки) обе подписи близки к ширине кнопки. Само влезание не подтвердил: измерять запрещено. Нужен снимок или проверка ширины текста в тесте.

## Подтверждено (по вопросам 1-5)

1. Пункты отчёта против брифа и контракта (C:/work/dancelab/specs/player/arch-critic-t109-change.md:129, перечисление T112z-e3: три кнопки в один ряд, услышанная фраза крупнее, строка точности над инструкцией и крупнее, таблица крупнее и ярче, пустое состояние как на «Проверке сцены», включатель заливкой, стрелки крупнее, индикатор страницы у списка и у ракурсов, подпись ряда второго ракурса, подсказка голоса на «Ракурсах эталона»).
   - п. 1: tools/player/LoginBlockUpdater.cs:195-197, ряд 95 + 12 + 165 + 12 + 145 = 429; подписи по C:/work/dancelab/specs/player/labels.md:70-72 («Это я», «Выбрать профиль», «Новый профиль») не менялись. Соответствует.
   - п. 2: tools/player/HeaderView.cs:86-96, :148; PreGameChrome.Header.cs:119-121. Соответствует контракту, размещение см. заметку 6.
   - п. 3: tools/player/SceneSetupMetrics.cs:36 (0,026 -> 0,03), PreGameChrome.SceneSetup.cs:92. Соответствует.
   - п. 4: tools/player/SceneParamsTableContent.cs:54 (по центру поля), :67 (TextColor вместо DimColor), ChromeGridMetrics.cs:53 (0,023 -> 0,028). Соответствует, доказательство «крупнее» слабое (замечание 2).
   - п. 5: tools/player/PreGameChrome.SceneParams.cs:107 (белым полужирным), ChromeGridMetrics.cs:55 (0,028 -> 0,032). Соответствует.
   - п. 6: без правки, корректно. По таблице переходов Cancel на шаге AccuracyLow ведёт в Done с целью SceneSetupKeep: src/DanceLab.Core/Flow/PlayerFlow.PreGame.Scene.cs:104 `StepCell(CommandKind.Cancel, null, (null, SceneSetupStep("Done"), Targets.SceneSetupKeep)),`. Голосовое «нет» и есть «Сохранить как есть», табличка «Нет» действию не противоречит. По GameChrome.NoButton.cs не подтвердил: имён AccuracyLow, SceneSetup, scene-setup в файле 0.
   - п. 7: входит в бриф (пункт 7: «нет показа: нет точки»). Шаг NoScreen клетки SceneCheckPoint не имеет: PlayerFlow.PreGame.Scene.cs:63-66 (Confirm, Cancel, Press). Для игрока: на вопросе без сцены больше не рисуются подсвеченная точка и контур кольца, PreGameChrome.SceneCheck.cs:181 `var showPoint = !sceneCheckNoScreen;`, :182-183 ставят Visibility Visible либо Hidden; при настроенной сцене точка видна как прежде. Видимость ставится в том же методе построения, где присваивается sceneCheckNoScreen (:67); других записей видимости точки и кольца в tools/player нет (grep: только :182, :183). Логика переходов не тронута.
   - п. 8: tools/player/AxonGeometry.cs:90 (0,7 -> 0,9) действует на все рисунки 3D, включая реальный, это и есть «увеличить» из брифа. Перенос точки игрока демо-сцены (tools/player/Features/SceneParamsCalc.cs:27, `(0.0, 0.95, -1.25)`) расчёт для реальных данных сенсора не меняет: SceneParamsCalc.Demo зовётся только через tools/player/Features/SceneCheckFeature.cs:147 (DemoSceneParams), а та только из tools/player/Startup/StartupProfileShots.cs:130, :178, :201 (лестница снимков).
   - п. 9: tools/player/CameraRowsBuilder.cs:42, :145 (`case 9: return "Ракурс 9";`), :171; PreGameChrome.Camera.cs:79-86, :146, :42/:57/:192; PreGameChrome.Navigation.cs:155-159, :253-257; RecordCardState.cs:239-240; PreGameChrome.Card.cs:238-239. Соответствует, с оговоркой замечания 1.
   - п. 10: tools/player/PreGameChrome.Settings.cs:209 `TargetButtons.MarkTargetSelected(button, MethodOn(method));`, текст «вкл»/«выкл» на :205 прежний. Конфликта с подсветкой наведения нет: MarkTargetSelected зовётся только для выбора (Band.cs:144, ContentRows.cs:175, PauseBandLayout.cs:86, все по item.Selected).
   - п. 11: PreGameChrome.Styles.cs:198, :210-220; Navigation.cs:157. Соответствует.
   - п. 12: tools/player/RecordCardRow.cs:54, :57, команды Targets.RecordTake прежние. Соответствует.
   - п. 13: tools/player/PlayerCardFactory.cs:44-45 `GameStyle.Solid(isCurrent ? GameStyle.AccentTextColor : GameStyle.DimColor)`. Соответствует.
   Таблица PlayerFlow и обработчики кнопок не менялись: в диапазоне изменений в src/ нет (только tests, tools/player, knowledge, specs).

   Строка состояния «Ракурса»: кто её читает.
   - tools/player/Regression/E2ePreGameCard.cs:126 `window.preGame.RecordStatusText.Contains("Ракурс " + number.ToString(inv))` с ожидаемым экраном PreGameScreen.Record: строка карточки, не экрана «Ракурс».
   - tools/player/Regression/PreGameVoiceSpeedAngleRegression.cs:117, :162, :191, :196, :219, :225 через CardStatus() (PreGameUiChecks.cs:171): «Ракурс N» на карточке.
   - CatalogBrowseRegression.cs:112-148, CatalogRingCardsRegression.cs:107-113, PreGameHistoryAttemptsRegression.cs:137-142, PreGameStylesRecordsRegression.cs:175-179: «Связка», «Сложность», «Танцор» на карточке.
   - CatalogCameraRegression.cs:54: только запись в журнал (`" состояние=" + window.preGame.RecordStatusText`).
   - Строки «Положений:» в tools и tests нет нигде, кроме комментария PreGameChrome.Card.cs:58.
   Ветка карточки в RecordCardState.UpdateRecordStatusLine не менялась, регрессии и e2e опору не теряют. С экрана сведения «Положений: 9 · основной: …» ушли: игрок их в строке подсказки больше не видит, число положений и выбор показывают плитки и карточка записи.

2. Тесты, 13 файлов tests/DanceLab.View.Tests (11 приведённых, 1 новый файл, 1 с новым фактом), по каждому изменению «было, стало»:
   - AxonGeometryTests.cs:76-80: было масштаб 7, точки (30,30) и (170,170); стало масштаб 9, точки (10,10) и (190,190). Свойство (доля меньшей стороны, центр 100,100) сохранено.
   - CameraRowsTileNineTests.cs (новый): два факта, подпись и содержимое плитки 9.
   - FlowMiscButtonsTests.cs:162-182 (новый): заливка и текст включателя по состоянию.
   - FlowRecordButtonsTests.cs:188-189, :209, :212: «‹» и «›» -> «‹ Предыдущее» и «Следующее ›»; команды и выключение на краях сохранены.
   - FlowRecordExtraButtonsTests.cs:167, :171, :186, :189: то же.
   - HeaderViewTests.cs:39-42: детей шапки 3 -> 4, HeardPhrase на месте 3.
   - LayoutBandTests.RecordCardScreens.cs:58: имена ряда «‹», «›» -> новые тексты, слоты прежние.
   - LayoutFitsSceneParamsTests.cs:73-74: точный шрифт 0,023 -> полоса 0,02..0,028 (ослабление, замечание 2); :125-126: верх полосы 0,023 -> 0,028; :152: 0,028 -> 0,032.
   - LayoutFitsSceneSetupTests.cs:144: результат 0,026 -> 0,03.
   - LoginPanelFitsTests.SuggestLogin.cs:48-73: RowWrapsInsideStateBlock («Новый профиль» на второй строке) -> SingleRowInsideStateBlock (три кнопки в один ряд, верха равны с точностью 0,5 px, целиком в блоке состояния). Обратный тест заменён корректно.
   - RecordCardRowTests.cs:75-76: тексты пунктов ряда.
   - RecordCardStateTests.cs:27-28 (новые члены подставного хоста), :138-139 («Положений: 9 · основной: …» -> «1 из 2 · Рука: …»), :143 (убрано без замены, замечание 4a), :146-159 (новый факт).
   - SceneSetupMetricsTests.cs:86: результат 0,026 -> 0,03.

3. Размеры (node C:/work/dancelab/.pm/locfile.cjs, первое число): максимум 199, tools/player/PreGameChrome.SceneSetup.cs; далее tools/player/Startup/StartupProfileShots.cs 193, PreGameChrome.Settings.cs 186, PreGameChrome.SceneParams.cs 183, PreGameChrome.Styles.cs 181, RecordCardState.cs 179, LoginBlockUpdater.cs 177, PreGameChrome.Navigation.cs 177, Shots/GameScreenShots.cs 178; тесты не выше 170. Все изменённые файлы не длиннее 200. Методы: locfile даёт только число строк файла; по диффу ни в один существующий метод не добавлено больше 5 строк (SetBreadcrumbs, Navigation.cs:253-257), новые методы не длиннее 11 строк (RecordsPageHint, Styles.cs:210-220), самый длинный новый тест около 21 строки (FlowMiscButtonsTests.cs:162-182). Полную длину прежних методов независимо не мерил.

4. Внутренний ввод не появился: в добавленных строках tools/player имена Press, RaiseEvent, SendKey встречаются только как `CommandKind.Press` в конструкторах BandItem (RecordCardRow.cs:54, :57), это объявления команд. Спеки исполнителем не менялись (заметка 1). Подписи трёх кнопок входа по labels.md:70-72 в коде те же.

5. Не подтверждённое исполнителем: пункт 6 без правки оставлен корректно (см. выше, п. 6). Сдвиг 3D в угол: центрирование подтверждено на уровне геометрии тестом AxonGeometryTests.cs:76-80 (отрезок с габаритом 20 в холсте 200 остаётся центрирован в 100,100); размещение холста на экране тестом не покрыто, оставление без правки допустимо, проверить по снимку 3D.

## Заметки

1. Диапазон e785bfd1..HEAD показывает 45 файлов, а не 35. Копия ответвлена от 23878c28 (родитель c82a3ff5 и merge-base с e785bfd1), main ушёл вперёд на три коммита: 8bf7d607 (docs specs), f5d93cef (T112z-e2), e785bfd1 (T112z-e2b). Десять «лишних» файлов диапазона (specs/player/arch-critic-t109-change.md, knowledge/status/reports/T112z-e2.md, Shots/GameScreenShots.cs, Shots/GameScreenShotsCarrier.cs, Shots/ShotBeams.cs, ShotStates.cs, Startup/StartupPlan.cs, StartupProfileShots.cs, StartupProfiles.cs, StartupRecordShots.cs) выглядят в диапазоне как отмена T112z-e2 и правка спеки, но это отсутствующие в копии коммиты main: сам коммит относительно родителя меняет 35 файлов (git diff --stat HEAD^ HEAD: 35 files changed), по составу и счёту 45 - 10 = 35 эти десять в него не входят. Рабочее дерево копии чистое (git status: 0 строк). При слиянии копия на три коммита позади main.
2. Услышанная фраза стоит в одной ячейке сетки шапки с титулом: _breadcrumbs 26 px, по центру по обеим осям (tools/player/HeaderView.cs:26-33), _heardPhrase 30 px, по центру и прижата к низу (HeaderView.cs:86-96), Grid.Row и Grid.Column не заданы, добавлена в header (HeaderView.cs:148). Пересечение титула и фразы не подтвердил: высота строки шапки задана вне HeaderView.cs, снимок запрещён. Проверить по снимку voice-heard.
3. ViewsVoiceHint (tools/player/PreGameChrome.Styles.cs:224-228) добавляет «Голос: один ракурс, два ракурса» без условия на включённый голос, в отличие от подсказки жестов; по спеке не проверял.
4. Заполнение 3D 0,9 (tools/player/AxonGeometry.cs:90): подписи в габарит фигур не входят (AxonGeometry.cs:54), запас по меньшей стороне 5 %; обрезка подписи «Сенсор» не подтверждена, смотреть снимок 3D.
5. «‹ Предыдущее» и «Следующее ›» занимают прежние слоты 2 и 3 ряда (tools/player/RecordCardRow.cs:54, :57): влезание текста в слот тестом не проверено.
6. Пункт 2 брифа просит «не в шапке между кнопками»; фраза оставлена в шапке (HeaderView.cs:148), но по центру и у нижней кромки. Годится ли такое размещение, решает ведущий по снимку.
7. Ссылки в отчёте исполнителя сдвинуты относительно файла на 2-7 строк (примеры: PreGameChrome.SceneCheck.cs:177-183 против :181-183; Navigation.cs:245-253 против :253-257; Styles.cs:193-222 против :206-228; PlayerFlow.PreGame.Scene.cs:66-70 и :108-113 против :63-66 и :101-105).

Просмотрено: бриф ревью, бриф задачи, отчёт исполнителя, дифф e785bfd1..HEAD целиком (tools/player, tests, specs, Shots, Startup), arch-critic-t109-change.md:129, labels.md:68-73, 242-246, 254-257, PlayerFlow.PreGame.Scene.cs:60-116, PreGameChrome.Camera.cs:28-78, RecordCardState.cs:119-178, HeaderView.cs:24-152, PreGameChrome.SceneCheck.cs:150-200, SceneParamsTableContent.cs:20-75, grep по tools и tests (RecordStatusText, CameraStatusLine, SetBreadcrumbs, MarkTargetSelected, имена новых методов). Вызовов инструментов: 19.
