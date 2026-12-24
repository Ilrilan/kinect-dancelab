# T111f5d2z, разведка: остатки прежнего механизма «кнопка поднимает событие» (24.12.2026)

Назначение: факты для заключительных задач чистки T111f5d2z. Собрано исполнителем-разведчиком (только чтение кода) 24.12.2026 на основной ветке до слияния задачи T111f5d2i: строки про событие RecordOpened и про Gesture.SetAction карточки записи в PreGameChrome.Styles.cs устарели, задача T111f5d2i их сняла. Итог разведчика: осталось 15 вызовов конструкторов `BandItem` с действием. По контракту исключения (остаются событиями): ступени скорости карточки записи (PreGameChrome.Card.cs:243). Требуют перевода, цели в таблице нет: выбор жанра (PreGameChrome.Styles.cs:198), вкладки класса записей (Styles.cs:228, 233, 238), «Второй ›» экрана ракурсов эталона (PreGameChrome.Camera.cs:99), действие Create ряда профилей (PreGameChrome.Profiles.cs:263), выбор пятна цвета (Profiles.cs:862). Требуют перевода, цель в таблице есть: «Один» и «Вдвоём» карточки записи (Card.cs:267, 268, строитель Players.Count:), карточка профиля в списке (Profiles.cs:308, строитель Profile.Select:), действие Remeasure редактора (Profiles.cs:763, Ritual.RemeasureMeasures), действие Cancel редактора (Profiles.cs:765, Profile.Close), строка рекомендаций (Profiles.cs:637-643, кнопка с Click и Gesture.SetAction, строитель Recommend.Open:). Выключенные кнопки «‹» и «›» ряда исполнений без соседа (Card.cs:285, 288) несут действие, которое за границей ничего не делает. Тексты кнопок с кириллицей разведчик не собрал, ведущий уточняет их в брифах. События без подъёмов: SettingsHoldStepRequested и SettingsMethodToggled (читатели в FlowMiscButtonsTests, держатели в PreGameChrome.Settings.cs:130-131), SceneParamsSaveRequested (держатель SceneParamsSaveRequestedKeep). Мёртвый строитель MakePlayersTarget (PreGameChrome.Login.cs:851-857). Устаревшие комментарии: MainWindow.Flow.Record.cs:86-87, MainWindow.Flow.Misc.cs:91-92, MainWindow.Flow.Profiles.cs:54-55 и 62, Features/RecordCardFeature.cs:353. Файлов базелей строк переходов в репозитории нет: сверку строк ведёт ведущий своими скриптами. Не собрано разведчиком: хвост Program.cs для проверки директивы using, строки вызовов регистраций в MainWindow.cs, источники подъёмов SceneCheckSkipped и SceneSetupRequested, полный список читателей событий в тестах. Ниже отчёт разведчика.

Отчёт разведчика (только чтение, ветка main, без правок и прогонов).

## Подтверждено

### 1. Оставшиеся конструкторы `BandItem` с действием (Action, без CommandKind)

| файл:строка | текст кнопки | экран | действие | цель жеста | почему не команда |
|---|---|---|---|---|---|
| tools/player_trial/PreGameChrome.Card.cs:243 | надпись ступени скорости (0,5×…2×, комментарий :232) | карточка записи | `Pick` → `SpeedSelected?.Invoke(speed)` (:240) | да (IsTarget по умолчанию, Band.cs:133) | исключение контракта, сегменты скорости (MainWindow.Flow.Record.cs:9-11) |
| tools/player_trial/PreGameChrome.Card.cs:267 | «Один» | карточка записи, ряд над карточкой (duoCardOn) | `PlayersCountSelected?.Invoke(1)` | да | строка `Players.Count:` в таблице есть (п.7), кнопка «вне файлов задачи» (MainWindow.Flow.Login.cs:10) |
| tools/player_trial/PreGameChrome.Card.cs:268 | «Вдвоём» | там же | `PlayersCountSelected?.Invoke(2)` | да | там же |
| tools/player_trial/PreGameChrome.Card.cs:285 | «‹» (без соседа) | карточка записи, ряд исполнений | `StepTake(-1)` (:334) | да | соседа нет, цели команды нет, кнопка выключается (комментарий :277-280, :332-334) |
| tools/player_trial/PreGameChrome.Card.cs:288 | «›» (без соседа) | там же | `StepTake(1)` | да | там же |
| tools/player_trial/PreGameChrome.Camera.cs:99 | «Второй ›» | ракурсы эталона | `OpenSecondRow()` + `Show(PreGameScreen.Camera)` (:101-102) | да | «цели в таблице нет, вид сам открывает ряд второго ракурса и экран (S146, T109zc2)» (:93-95) |
| tools/player_trial/PreGameChrome.Profiles.cs:263 | текст не собран (кириллица вырезана в дампе), действие `(Action)Create` | ряд профилей | `Create` | да | цели в таблице нет; регистрации Create нет в реестрах Flow.* |
| tools/player_trial/PreGameChrome.Profiles.cs:308 | имя профиля (`profile.Name`) + содержимое-карточка | список профилей | `Pick` | да | выбор профиля, `ProfileSelect:`-цель существует, но у карточки ряда осталась действие |
| tools/player_trial/PreGameChrome.Profiles.cs:763 | не собран (рядом «Цвет ›», «Сохранить»), `(Action)Remeasure` | редактор профиля | `Remeasure` | да | регистрации Remeasure нет в реестрах (есть `Targets.RemeasureMeasures`, MainWindow.Flow.Login.cs:115, но кнопка не переведена) |
| tools/player_trial/PreGameChrome.Profiles.cs:765 | не собран, `(Action)Cancel` | редактор профиля | `Cancel` | да | цели «отмена редактора» в Targets.PreGame.Profiles нет (есть только ProfileDeleteCancel, :40) |
| tools/player_trial/PreGameChrome.Profiles.cs:862 | пустой текст, содержимое-метка (пятно цвета) | редактор цвета | `Pick` | да | выбор внутри вида, цели нет |
| tools/player_trial/PreGameChrome.Styles.cs:198 | имя жанра (`name`) | записи/стили | `Pick` | да | цели выбора жанра в таблице нет (карточка связки, `RecordOpen:`-команда, тест FlowProfilesButtonsTests.cs:167) |
| tools/player_trial/PreGameChrome.Styles.cs:228 | слово + число базовых карточек (точный текст не собран) | записи, вкладка класса | `() => SetClass(false)` | да | переключение вкладки внутри вида, цели нет |
| tools/player_trial/PreGameChrome.Styles.cs:233 | слово + число продвинутых карточек | там же | `() => SetClass(true)` | да | там же |
| tools/player_trial/PreGameChrome.Styles.cs:238 | слово + число полных карточек | там же | `() => SetClass(false, true)` | да | там же |

Уже переведены на команды (для сведения, action-вариантов не осталось): CameraRowsBuilder.cs:36,44,45,54,56; Card.cs:250,251,377,378,403,404; Menu.cs:49-54; Camera.cs:97,133,138,139; Profiles.cs:400-405,762,764,905,906; SceneCheck.cs:274,275,284; SceneParams.cs:137,248,253,257; SceneSetup.cs:289,297,319,331,349,350,362; Settings.cs:184,185,186,195.

### 2. Ветки действий в `SetBand` / `SetContentRow` (item.Kind пусто)

| файл:строка | ветка | кто строит элементы |
|---|---|---|
| tools/player_trial/Band.cs:142-150 (Click :147, SetAction :148) | else при `item.Kind` null | все `SetBand` из п.1 |
| tools/player_trial/ContentRows.cs:164-181 (Click :178, SetAction :179) | там же | `PreGameChrome.Card.cs:291` (SetContentRow ряда «Один/Вдвоём», «‹/›», подпись) |
| tools/player_trial/PauseBandLayout.cs:90 | SetAction при действии | PlacePauseBand, полоса паузы (упомянут как образец в ContentRows.cs:169) |

### 3. `Gesture.SetAction` / `Gesture.GetAction`

| файл:строка | элемент | что делает/читает |
|---|---|---|
| tools/player_trial/Gesture.cs:12-23 (GetAction :15, SetAction :20) |, | определение attached-свойства |
| tools/player_trial/Band.cs:148 | кнопка полосы | вешает действие: клик и жест зовут одно (S74) |
| tools/player_trial/ContentRows.cs:179 | кнопка ряда содержания | то же |
| tools/player_trial/PauseBandLayout.cs:90 | кнопка полосы паузы | то же |
| tools/player_trial/PreGameChrome.Profiles.cs:641 | кнопка-строка рекомендаций (MakeRowCard, :637-643) | вешает `onClick` = `RecommendationOpened?.Invoke` |
| tools/player_trial/PreGameChrome.Styles.cs:327 | рамка Border карточки записи в списке (:309-328) | вешает `() => RecordOpened?.Invoke(first.Seq)`; мышь, MouseLeftButtonDown :326 |
| tools/player_trial/GestureController.cs:769 | любой не-Button без команды | мост `Activate`: `GetAction(element)?.Invoke()` (ветка :755-771) |
| tools/player_trial/MainWindow.Input.cs:408 | любой элемент | проверка цели: `Button` включён или `GetAction != null` |
| tests/DanceLab.View.Tests/LayoutFitsTargets.cs:168 | любой элемент | та же проверка в тесте сетки |
| tools/player_trial/Regression/PreGameStylesRecordsRegression.cs:166 | карточка связки | регрессия жмёт `GetAction(comboCard)` |
| tools/player_trial/Regression/PreGameStylesRecordsRegression.cs:236 | карточка «Аня» | `GetAction(anyaCard)` invoke |
| tests: BandCommandTests.cs:3,56,94,106; FlowLoginButtonsTests.cs:4,45,146; FlowMenuButtonsTests.cs:80; FlowMiscButtonsTests.cs:60,66,84,90,141; FlowProfilesButtonsTests.cs:85,107,108,127,128,144,167,189; FlowRecordButtonsTests.cs:3,81,89; FlowSceneButtonsTests.cs:6,7,71,179; SettingsSwitchesScreenTests.cs:52 | кнопки/рамки | читатели: `Assert.Null/NotNull(GetAction(...))`, проверяют отсутствие действия у командных кнопок и наличие у кнопок с действием (например FlowRecordButtonsTests.cs:89, FlowSceneButtonsTests.cs:179, FlowProfilesButtonsTests.cs:189) |

### 4. Цели жеста без команды (идут через мост `GestureController.Activate`)

Мост: tools/player_trial/GestureController.cs:755-771, `Activated?.Invoke` :757, выход при `FlowDecl.GetKind != null` :758-761, Button → `RaiseEvent(Button.ClickEvent)` :763-766, иначе `Gesture.GetAction` :769.

| экран | элемент | файл:строка |
|---|---|---|
| карточка записи | ступени скорости | PreGameChrome.Card.cs:243 (через ClickEvent) |
| карточка записи | «Один»/«Вдвоём» | :267, :268 |
| карточка записи | «‹»/«›» без соседа | :285, :288 |
| ракурсы эталона | «Второй ›» | PreGameChrome.Camera.cs:99 |
| профили | ряд «Create», карточка профиля, «Remeasure», «Cancel», пятно цвета | PreGameChrome.Profiles.cs:263, 308, 763, 765, 862 |
| записи | жанры и вкладки класса | PreGameChrome.Styles.cs:198, 228, 233, 238 |
| записи (список) | рамка карточки (не Button, через GetAction :769) | PreGameChrome.Styles.cs:327; hit-test MainWindow.Input.cs:408 |
| «Что потренировать» | строка-карточка рекомендаций (Button) | PreGameChrome.Profiles.cs:637-643 |
| пауза | кнопки полосы паузы с действием | PauseBandLayout.cs:90 |

### 5. События вида в PreGameChrome*.cs

Объявления: PreGameChrome.cs:900 RecordOpened, :903 TakeSelected, :906 SpeedSelected, :909 LibraryRequested, :912 ProfileOpened, :915 ProfileClosed, :918 RitualRequested, :921 LoginAccepted, :924 ProfileCreated, :927 ProfileEdited, :930 ProfileDeleted, :933 DebugRequested, :937 RecommendationOpened, :941 RecommendSectionShown, :945 ScreenShown, :954 DuoConfirmRequested, :958 DuoDeclineRequested, :963 DuoAnswerRequested, :966 PlayersCountSelected, :970 ViewCameraSelected, :1087 VoiceToggled, :1091 SceneCheckSkipped, :1095 SceneParamsSaveRequested, :1099 SceneSetupRequested, :1103 SettingsHoldStepRequested, :1107 SceneSetupNext, :1111 SceneSetupReady, :1114 SceneSetupRetry, :1117 SceneSetupRestart, :1121 SceneSetupKeep, :1125 SceneSetupFinishRequested, :1128 TutorialSpeakerToggled; PreGameChrome.Settings.cs:116 SettingsMethodToggled.

| событие | подъёмы (файл:строка; число) | кто поднимает | подписки MainWindow*.cs | читатели в тестах | держатель `_ =` |
|---|---|---|---|---|---|
| RecordOpened | Styles.cs:326,327 (2) | мышь и жест по карточке списка | Flow.Record.cs:42 | GestureHeadTests и др. через chrome += (не все собраны) |, |
| TakeSelected | Card.cs:343 (1) | StepTake («‹/›» без соседа) | Flow.Record.cs:43 |, |, |
| SpeedSelected | Card.cs:240 (1; вне PreGameChrome ещё GameChrome.cs:299, BottomBand.cs:145) | ступень скорости | Flow.Record.cs:58 | GameBandsWiringTests.cs:36 (другой класс) |, |
| LibraryRequested | Navigation.cs:281 (1) | «Назад» карточки/шапки | Flow.Record.cs:44 |, |, |
| ProfileOpened | Login.cs:779,826 (2) | плашка шапки, «Выбрать профиль» места | Flow.Profiles.cs:34 | GestureHeadTests.cs:187 |, |
| ProfileClosed | Navigation.cs:294; Profiles.cs:958; Login.cs:839 (3) | «Назад» шапки/профиля/места | Flow.Profiles.cs:35 |, |, |
| RitualRequested | Profiles.cs:748 (1) | «Перезаписать мерки» на профиле | Flow.Login.cs:45 |, |, |
| LoginAccepted | Login.cs:774 (1) | «Это я» | Flow.Login.cs:44 | GestureHeadTests.cs:186; LoginDuoAnswerTests.cs:99 |, |
| ProfileCreated / ProfileEdited / ProfileDeleted | Profiles.cs:1020 / :1015 / :932 (по 1) | сохранение редактора, ConfirmProfileDelete (Flow.Profiles.cs:42) | Flow.Profiles.cs:40,41,42 |, |, |
| DebugRequested | PreGameChrome.cs:1248 (1) | шестерёнка шапки | MainWindow.cs:1614 | GameBandsWiringTests.cs:35 (DebugClick, GameChrome) |, |
| RecommendationOpened | Profiles.cs:563 (1) | строка рекомендаций | Flow.Record.cs:64 |, |, |
| RecommendSectionShown | Profiles.cs:573 (1) | код вида после построения раздела | Flow.Profiles.cs:47 |, |, |
| ScreenShown | Navigation.cs:261 (1) | каждый Show | Flow.Profiles.cs:48 | GestureHeadTests.cs:227 |, |
| DuoConfirmRequested / DuoDeclineRequested | Login.cs:756 / :761 (по 1) | кивок / покачивание вопроса входа | Flow.Login.cs:55,56 | LoginDuoAnswerTests.cs:98-99 (DuoAnswer) |, |
| DuoAnswerRequested | Login.cs:535,540 (2) | голос «да/нет» | Flow.Login.cs:54 | LoginDuoAnswerTests.cs:64,98 |, |
| PlayersCountSelected | Card.cs:267,268 (2) | кнопки «Один/Вдвоём» | Flow.Login.cs:61 |, |, |
| ViewCameraSelected | Camera.cs:189 (1) | выбор положения «Ракурса» | Flow.Record.cs:59 |, |, |
| VoiceToggled | PreGameChrome.cs:1223 (1) | кнопка микрофона | MainWindow.cs:1651 |, |, |
| TutorialSpeakerToggled | PreGameChrome.cs:1234 (1) | кнопка звука обучения | Flow.Misc.cs:40 |, |, |
| SceneCheckSkipped | SceneCheck.cs:209 (1) | не собран точно (кнопка «Позже» теперь команда :284; подъём :209, другой путь) | Flow.Scene.cs:49 | GestureHeadTests.cs:277; FlowSceneButtonsTests.cs:136 |, |
| SceneSetupRequested | SceneCheck.cs:214; SceneParams.cs:134 (2) | не собран точно (кнопки уже команды) | Flow.Scene.cs:59 | GestureHeadTests.cs:211; FlowSceneButtonsTests.cs:135 |, |
| SceneSetupNext/Ready/Retry/Restart/Keep/FinishRequested | SceneSetup.cs:294/316/328/340/345/359 (по 1) | пары HeadAnswer (:319,331,349,362, кивок/покачивание шагов) и мосты регистраций | Flow.Scene.cs:64-69 | GestureHeadTests.cs:240-245 |, |
| SettingsHoldStepRequested | подъёмов нет |, | подписка снята (Flow.Misc.cs:48-49) | FlowMiscButtonsTests.cs:55 | PreGameChrome.Settings.cs:130 |
| SettingsMethodToggled | подъёмов нет |, (кнопки подают команды, T111f5d2h :112-115) | подписка снята | FlowMiscButtonsTests.cs:134 (проверка без окна) | PreGameChrome.Settings.cs:131 |
| SceneParamsSaveRequested | подъёмов не найдено |, | подписки нет |, |, |

### 6. Оставшиеся подписки `preGame.<Событие> +=`

Все, в п.5, сводка по файлам: MainWindow.Flow.Profiles.cs:34,35,40,41,42,47,48; MainWindow.Flow.Record.cs:42,43,44,58,59,64; MainWindow.Flow.Scene.cs:49,59,64,65,66,67,68,69; MainWindow.Flow.Login.cs:44,45,54,55,56,61; MainWindow.Flow.Misc.cs:40; MainWindow.cs:1614,1651. Источники подъёмов, колонка «кто поднимает» п.5.

### 7. Кнопки числа игроков, «‹» без соседа, «Второй ›»

| кнопка | файл:строка | что делает | цель в таблице |
|---|---|---|---|
| «Один» / «Вдвоём» | PreGameChrome.Card.cs:267,268 | `PlayersCountSelected?.Invoke(1/2)` | строка-префикс есть: `PlayersCountPrefix = "Players.Count:"`, src/DanceLab.Core/Flow/Targets.PreGame.Login.cs:53, `PlayersCount(int)` :80-83; строки таблицы `PressCell(Targets.PlayersCountPrefix, …Login…)` и `…Record`, src/DanceLab.Core/Flow/PlayerFlow.PreGame.Login.cs:31,36; регистрация действия, MainWindow.Flow.Login.cs:124 |
| «‹» без соседа | PreGameChrome.Card.cs:285 | `StepTake(-1)` (:334, за границей ничего) | команды соседа есть (`Targets.RecordTake(prevSeq)`, регистрация RecordTakePrefix, MainWindow.Flow.Record.cs:92); цели «без соседа» нет |
| «Второй ›» | PreGameChrome.Camera.cs:99 | `OpenSecondRow()` + `Show(Camera)` (:101-102) | цели нет (комментарий :93-95); регистрация CameraSecondPrefix есть (MainWindow.Flow.Record.cs:100) |

### 8. Строка рекомендаций

- Построена как кнопка (не рамка): `MakeRowCard(text, tooltip, Action)`, tools/player_trial/PreGameChrome.Profiles.cs:637-643: `MakeTemplatedButton` (:612) + `button.Click +=` :640 + `Gesture.SetAction(button, onClick)` :641.
- Вызов с действием: :563, `() => RecommendationOpened?.Invoke(pick.Seq)`; подъём события :563, объявление PreGameChrome.cs:937, подписка MainWindow.Flow.Record.cs:64.
- `RecommendOpenPrefix` зарегистрирован: MainWindow.Flow.Record.cs:104 (`actions.Register(Targets.RecommendOpenPrefix, …)`); тест, tests/DanceLab.View.Tests/FlowPreGameActionsTests.cs:131. Вид эту цель на строке не объявляет, комментарий Profiles.cs:633-636: перевод строк, задача семейства d.
- Есть уже переведённый вариант `MakeRowCard(text, tooltip, string target)` с FlowDecl (:626-632).

### 9. Устаревшие комментарии

| файл:строка | содержание |
|---|---|
| tools/player_trial/MainWindow.Flow.Record.cs:86-87 | «Регистрации никто не зовёт: поведение игры не меняется…», при этом вызов есть: MainWindow.cs:1655 |
| tools/player_trial/MainWindow.Flow.Misc.cs:91-92 | то же, вызов есть: MainWindow.cs:1645 |
| tools/player_trial/MainWindow.Flow.Profiles.cs:54-55 | то же (строку вызова RegisterProfilesFlowActions не собрал) |
| tools/player_trial/MainWindow.Flow.Misc.cs:5-13, :52, :58, :104; MainWindow.Flow.Profiles.cs:5, :72; MainWindow.Flow.Login.cs:5-10, :64, :79, :87, :127; MainWindow.cs:1645-1646 | пометки T111f5d2a3 о телах-регистрациях и снятых подписках (тексты в п.5/чтении файлов) |
| tools/player_trial/MainWindow.Flow.Profiles.cs:62 | комментарий регистрации `Targets.ProfileDelete`, «// мост: Show(Profile) после удаления; id знает вид» |
| tools/player_trial/Features/RecordCardFeature.cs:353 | упоминание `RecordOpened` в комментарии ResolveTake («…иначе первое, Seq события RecordOpened») |

### 10. Мёртвые директивы using

| файл:строка | директива | использование |
|---|---|---|
| tools/player_trial/Program.cs:7 | `using DanceLab.Core.Profiles;` | в строках 1-30 типов из этого пространства нет; хвост файла не проверен, не собран |
| tools/player_trial/DoubleList.cs:6 | `using System.Globalization;` | имя используется только полностью квалифицированным: `System.Globalization.NumberStyles.Float` и `System.Globalization.CultureInfo.InvariantCulture` на :27-28, директива не нужна (в видимой части 1-30) |

### 11. Базели регрессий

- Файлов базелей строк переходов по имени (`*baseline*`) в `tools/player_trial` и `tests/DanceLab.View.Tests` не найдено (find, 0 результатов).
- Единственные вхождения «aseline», комментарии о константе порога `BaselineFreezeM`: tools/player_trial/Regression/PreGameSceneSetupEntryRegression.cs:115, tools/player_trial/Regression/PreGameSceneCheckRegression.cs:280.
- Ключ/команда перезаписи базели: grep по `overwrite|update.?baseline|rewrite` в tools/player_trial и tests, 0 результатов.
- Соответствие «набор регрессии → файл базели», не собрано: файлов базелей не обнаружено.

## Неверно или неточно

- В брифе подразумевалось, что базели строк переходов лежат в `tools/player_trial/Regression` или `tests/DanceLab.View.Tests`, по имени файла и по слову baseline не подтверждаются; найден только порог `BaselineFreezeM` в двух комментариях (ссылки в п.11).
- `PreGameChrome.Card.cs:285` («‹» ряда исполнений): при наличии соседа кнопка уже команда (`Targets.RecordTake`); действие осталось только в выключенной ветке без соседа, не «всегда действие».

## Пропущено

- Тексты кнопок (кириллица) для Profiles.cs:263, 763, 765 и точные слова вкладок Styles.cs:228/233/238, вырезаны ASCII-фильтром терминала, отдельным чтением не собраны (бюджет).
- Хвост Program.cs после строки 30, проверка использования `DanceLab.Core.Profiles` не доведена до конца файла.
- Строка вызова `RegisterProfilesFlowActions` и `RegisterLoginFlowActions` в MainWindow.cs (после :1659), не собрана.
- Источники подъёмов SceneCheckSkipped (:209) и SceneSetupRequested (SceneCheck.cs:214, SceneParams.cs:134), подъёмы найдены, кем зовутся (кивок/код) точно не установлено.
- Полный список читателей событий в тестах дан по `chrome.* +=` из одного прохода; исчерпывающий список не собирался.
