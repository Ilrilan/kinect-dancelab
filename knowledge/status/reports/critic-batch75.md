# Критик, партия 75: второй контур поправки палитры, двух партий кнопок, двух чисток, теста обхода дерева целей и третьего шага окна просмотра сенсора (25.12.2026)

Смысл проверки: семь задач, каждая проверена своим критиком. za2: поправка клетки палитры (7226320). zb1: кнопки записи объявляют команды (4d7c76b). zb2: кнопки профилей объявляют команды (6f44c43). zc2: чистка после перевода кнопок, часть 2 (4f5921a). sh3: окно просмотра сенсора, шаг третий, воспроизведение записи (b7ccb3f). zd: тест обхода дерева целей жеста (294d03f). ze: оставшиеся кнопки объявляют команды (e9bbd15).

Как проверяли: чтение кода, диффы git, поиск по ASCII-шаблонам, пересчёт строк кода; сборку и тесты критики не запускали. Прогон ведущего в основной ветке на e9bbd15: сборка 0 ошибок и 0 предупреждений, Core 985, View 1364, Capture 93, Voice 23, отказов 0. Полный прогон с окном 137 по шести наборам после слияния: экраны до игры 730, игровое оформление 197, каталог целей 44, вход вдвоём 124, носители 19, музыка 30; 1144 проходов, отказов 0; в журналах шести сессий строк расхождения («окно осталось») нет. Расход критиков: около 1,99 млн токенов, 159 вызовов (от 0,14 до 0,46 млн на задачу; большая часть этого чтение кеша контекста).

Разбор различий ведущего (25.12.2026): по коду замечаний нет, все семь задач приняты. Неточности брифов и отчётов ведущего:

- za2: числа 97 клеток и 385 вариантов названы в брифе текущими; они относятся к моменту задачи zA (сейчас 102 и 390); в перечне клеток строки ProfileEdit пропущена клетка `ProfileColours` («Цвет ›»); файл `FlowMachineRowsFindTests.cs` отнесён к тестам окна, он лежит в тестах ядра.
- zb2: имя `RitualRequested` после снятия осталось в двух комментариях (`MainWindow.Flow.Login.cs:13, 82`), поэтому слова брифа «поиск даёт 0» неверны для текста (кодовых вхождений нет); регистрация `RemeasureMeasures` лежит в `MainWindow.Flow.Login.cs:118`, а не в файлах записей или профилей, как перечислял бриф; длина `PreGameChrome.Profiles.cs` на момент коммита 641 строка кода, как в отчёте, сейчас 648 (правки задач zC2 и zE).
- zb1: неточностей нет.
- zc2: числа в отчёте задачи zC2 и в сообщении коммита 4f5921a неточные: в таблице отчёта 27 событий, с живыми подъёмами 25, а написано 26 и 24; в коде 25 объявлений событий, набор совпадает с таблицей.
- zd: узких состояний каталога 37, а не 34 (то же неверное число стоит в комментарии `tests/DanceLab.View.Tests/GestureTargetsTree.cs:71`, поправить в ближайшей задаче, задевающей файл); после задачи zE дополнений к каталогу шесть, всего 43 варианта, а не 39; «перенесено слово в слово» для заглушки узла неточно: модификатор стал internal (позже задача zE добавила пять членов); заглушка узла сейчас 79 строк кода (в отчёте написано 74); `GestureTargetsTree.cs` сейчас 157 строк (в отчёте написано 123); вызовов `Gesture.SetAction` в окне три (Band.cs:148, ContentRows.cs:179, PauseBandLayout.cs:90; второе вхождение в Band.cs это комментарий), ступени скорости карточки идут одним циклом (Card.cs:243) по четырём ступеням.
- sh3: неточностей нет.
- ze: `FlowMachineRowsFindTests.cs` лежит в тестах ядра, а не в тестах окна.

Числа после партии (сверены с кодом): целей Press до игры 74, клеток 102, вариантов 390, мостов пути 15, старых мостов 14, помеченных строк 29; вариантов полосы и рядов в каталоге теста обхода 43 (37 узких состояний и 6 дополнений). Кандидаты на вынос из окна просмотра сенсора (`tools/sensor_view/MainWindow.cs`, 447 строк кода): `ShotIfRequested` (около 22 строк), жизненный цикл сессии (`StartAsync`, `StopAsync`, `OnStartStop`, `OnTrackerChanged`, `StopNow`, около 120 строк), `ApplyCommandLine` (около 80 строк); отнесены к разбору реестра файлов после рефакторинга.

## Отчёт критика, партия 75, часть za2

Бюджет исчерпан (24 вызова). Итоговый отчёт.

Подтверждено:

- П.1: подтверждено. Клетка в строке ProfileColours: `src/DanceLab.Core/Flow/PlayerFlow.PreGame.Profiles.cs:51-53`, вторая клетка строки. Помощник: `PressCell(string target, FlowState to, string action, string? guard = null)` в `src/DanceLab.Core/Flow/PlayerFlow.PreGame.cs:132-140`; вызов `PressCell(Targets.ProfileColourPrefix, S(PreGameScreen.ProfileEdit), Targets.ProfileColourPrefix)`, имя действия равно ключу цели. Значение префикса `Profile.Colour:` в `src/DanceLab.Core/Flow/Targets.PreGame.Profiles.cs:74`. В строке ProfileEdit (`PlayerFlow.PreGame.Profiles.cs:45-49`) клетки с этим ключом нет; подбор по префиксу делает `FlowMachine.RowsByPrefix` (`src/DanceLab.Core/Flow/FlowMachine.cs:92-109`: цель до последнего двоеточия включительно).
- П.2: подтверждено. Метод `RebuildProfileColours()` в `tools/player_trial/PreGameChrome.Profiles.cs:821-835`, пятна строятся в цикле как `BandItem(string.Empty, CommandKind.Press, Targets.ProfileColour(index), ...)` на строке 833; метод зовётся только из `case PreGameScreen.ProfileColours` (строки 53-54). В `RebuildProfileEdit()` (строки 725-742) пятен нет, других `BandItem` с `Targets.ProfileColour(` в видах нет.
- П.3: подтверждено. `tools/player_trial/MainWindow.Flow.Profiles.cs:75`: `actions.Register(Targets.ProfileColourPrefix, step => node.PickProfileColour(Targets.Number(step)))`; `Targets.Number` в `src/DanceLab.Core/Flow/Targets.cs:88`. Регистрация не менялась: `git show --stat 7226320` содержит только 3 файла, этого файла в коммите нет.
- П.4: подтверждено. Ожидаемая клетка в списке `Cells` на строке 44: `(Targets.ProfileColourPrefix, PreGameScreen.ProfileColours, PreGameScreen.ProfileEdit)` (`tests/DanceLab.Core.Tests/PlayerFlowPreGameProfilesRowsTests.cs:44`). Новый факт `ProfileColourPress_FindsRowOnColoursScreen_LeadsToEdit` на строках 131-145: Press `Profile.Colour:1` в ProfileColours даёт единственный вариант с `To = ProfileEdit` и `Guard = null`, в ProfileEdit список пуст. Сравнение с `7226320^`: имена тестов, добавлен только новый факт, удалений нет; Assert-строки в диффе только добавленные; заменена ровно одна строка списка (старая строка 44 была `(ProfileColourPrefix, ProfileEdit, ProfileEdit)`), файл 139 строк стал 155, совпадает со статом коммита.
- П.5 (частично): мосты пути 15 подтверждены: `tests/DanceLab.Core.Tests/PlayerFlowPreGameBridgeTests.cs:17-34`, ровно 15 записей; помеченные строки 29: строка 191 `Assert.Equal(PathBridges.Length + 14, marked)` = 15 + 14, legacy 14 на строке 135. Сам коммит файлов суммарных чисел не менял.
- П.6: подтверждено. `git show --stat 7226320`: ровно 3 файла (отчёт 19+, ядро 4+/2-, тесты 17+/1-), других нет.

Неверно или неточно:

- П.5: суммарные числа 97 и 385 не находятся. Файла `tests/DanceLab.View.Tests/FlowMachineRowsFindTests.cs` не существует (ugrep: No such file or directory); реальный файл в `tests/DanceLab.Core.Tests/FlowMachineRowsFindTests.cs`, и в нём другие числа: строка 217 `Assert.Equal(390, variants)` (комментарий: 377 + 8 от zA = 385, затем +5 от ze = 390), строка 218 `Assert.Equal(58, multiVariantKeys)`. Число 385 отсутствует во всём дереве tests (grep "385" пусто). Число 97 в этом файле тоже нет. По смыслу «этот коммит числа не менял» верно (файл не в коммите), но заявленная пара 97/385 не сверяется с текущим main.
- П.1 (мелочь): перечисление клеток строки ProfileEdit в брифе неполное: кроме `ProfileOpen`, `ProfileEditCancel`, `ProfileSave` там есть ещё клетка `ProfileColours` («Цвет ›», `PlayerFlow.PreGame.Profiles.cs:49`). Главная часть (клетки `Profile.Colour:` в строке нет) верна.

Пропущено:

- П.7: прогон ведущего не проверялся, бриф прямо помечает его «готовые строки, сверять не нужно»; дополнительно сборка и тесты по запрету брифа не запускались. Контекст спеки (`specs/player/trial-architecture.md:345-380`) не читал, бюджет ушёл на пункты чек-листа; на вердикты не влияет.

## Отчёт критика, партия 75, часть zb2

Проверка завершена, 22 вызова инструментов. Отчёт.

Подтверждено

- П.1 подтверждено. C:/work/dancelab/tools/player_trial/PreGameChrome.Profiles.cs: «Новый профиль» строка 264 `new BandItem("Новый профиль", CommandKind.Press, Targets.ProfileNew)`; карточка игрока строки 305-306 `Targets.ProfileCard(profile.Id)` с видом PlayerCardContent; «Перезаписать мерки» строка 740 `Targets.RemeasureMeasures`; «Отмена» редактора строка 742 `Targets.ProfileEditCancel`; пятно палитры строка 833 `Targets.ProfileColour(index)`. Обработчиков Click и Gesture.SetAction в файле нет (файл прочитан целиком, 1015 строк).
- П.2 подтверждено. Строка рекомендаций PreGameChrome.Profiles.cs:561 `MakeRowCard(rowText, ..., Targets.RecommendOpen(pick.Seq))`; перегрузка с Action была в 6f44c43^ (строка 638), в текущем файле остались только перегрузки 608 и 624 (со string target); все call sites передают цель: 499 (Targets.RecordOpen), 561 (Targets.RecommendOpen), 626 внутренний делегат.
- П.3 подтверждено. grep `RecommendationOpened` по tools/player_trial и tests: 2 вхождения, оба в комментариях (MainWindow.Flow.Record.cs:14, FlowProfilesButtonsTests.cs:175). В PreGameChrome.cs и MainWindow*.cs кода нет: ни объявления, ни подписки, ни подъёмов.
- П.4 подтверждено. grep `MakePlayersTarget`: 0. Счётчик: 641 строка кода на коммите 6f44c43 (проверил дампом `git show 6f44c43:...` через locfile), как в отчёте. Сейчас 648: файл позже правили 4f5921a и e9bbd15, отчёт точен на момент коммита.
- П.5 подтверждено (с оговоркой, см. ниже). Соответствие «цель, регистрация, прежнее тело»:
  - Profile.New: MainWindow.Flow.Profiles.cs:73, реализация :89 preGame.OpenNewProfileFromList(); прежняя кнопка звала тот же метод (6f44c43^:264).
  - Profile.Card: Profiles.cs:74, :90 preGame.SelectProfileRow(id); прежний локальный Pick звал SelectProfileRow(profile.Id) (6f44c43^:304-307).
  - Ritual.RemeasureMeasures: MainWindow.Flow.Login.cs:118, :134 RemeasureMeasures(preGame.EditingProfileId), тело :84-88 remeasureProfileId=id; ShowLogin(); прежнее: подписка 6f44c43^:45 `+= id => RemeasureMeasures(id)`, то же тело.
  - Profile.EditCancel: Profiles.cs:76, :92 preGame.CancelEditor(); прежний Cancel звал CancelEditor() (6f44c43^:752-755).
  - Profile.Colour: Profiles.cs:75, :91 preGame.PickEditorColour(index); прежний Pick звал PickEditorColour(index) (6f44c43^:855-858).
  - Recommend.Open: MainWindow.Flow.Record.cs:116 RecommendOpenPrefix, :121 и :73-76 OpenRecordFromLibrary(ResolveTake(seq)); прежняя подписка 6f44c43^:71 `RecommendationOpened += OpenRecordFromLibrary`, тот же метод, аргумент pick.Seq в цели.
- П.6 подтверждено. FlowProfileExtraButtonsTests.cs: 133 строки кода, 4 факта (строки 65, 87, 114, 141), проверяют Press и точные цели, Gesture.GetAction null, окно не создаётся (StaRunner). FlowProfilesButtonsTests.cs: 190 строк кода; диф 6f44c43^..6f44c43 меняет только шапку и факты (б) и (е): (б) переписан на RemeasureMeasures и ProfileEditCancel (текущие строки 102-107), (е) переименован в NextUpRow_DeclaresRecommendOpenTarget с проверкой Press + RecommendOpen (178-194), остальные факты прежние, ослабления нет.
- П.7 подтверждено. PreGameStylesRecordsRegression.cs:239 `anyaCard!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent))` с пометкой T111f5d2zb2; в Regression читателей RecommendationOpened нет (grep: 0).
- П.8 подтверждено. MainWindow.Flow.Record.cs:14-16 заявляет снятие подписки и путь через RecommendOpenPrefix, что соответствует коду (строка 116); RecordCardFeature.cs:352-353 называет Seq целью команды Record.Open, живое событие не упоминает; MainWindow.Flow.Profiles.cs:6-8 и 55-58 соответствуют текущим подпискам (36-53) и регистрациям.
- П.10 подтверждено. `git show --stat 6f44c43`: ровно 10 файлов, 249 вставок, 89 удалений, других нет.

Неверно или неточно

- П.9 неточно. В текущем main grep `RitualRequested` по tools/player_trial и tests даёт 2 вхождения в комментариях MainWindow.Flow.Login.cs:13 и :82; `HasRitualRequestedSubscribers` даёт 0. Кодовых вхождений 0, снятие коммитом 4f5921a подтверждено (git show --stat 4f5921a: PreGameChrome.Login.cs, MainWindow.Flow.Login.cs и др.), но дословное «поиск даёт 0» не выполняется из-за комментариев.
- П.5 оговорка к брифу: регистрация RemeasureMeasures лежит в MainWindow.Flow.Login.cs:118, а не в Profiles.cs или Record.cs, как перечислено в пункте 5; суть (тот же метод, тот же аргумент) выполняется.
- П.4 замечание: счётчик сейчас 648, а не 641 из отчёта; на коммите 641 подтверждено, расхождение создано более поздними коммитами 4f5921a и e9bbd15.

Пропущено

- П.11 не проверял: бриф помечает его «сверять не нужно», сборку и тесты по запрету брифа не запускал.
- Другого пропущенного нет: все пункты 1-10 проверены по коду и git.

## Отчёт критика, партия 75, часть zb1

Отчёт по партии 75zb1, коммит 4d7c76b (проверка по текущему main, HEAD e9bbd15; 4d7c76b подтверждён предком HEAD).

Подтверждено:

1. Подтверждено. C:\work\dancelab\tools\player_trial\PreGameChrome.Styles.cs:195: BandItem(name, CommandKind.Press, Targets.RecordGenre(code), selected); вкладки класса: :225 RecordClassBasic, :230 RecordClassAdvanced, :235 RecordClassFull. Grep "Click|Gesture.SetAction" по Styles.cs, Camera.cs, Card.cs: 0 совпадений.
2. Подтверждено. C:\work\dancelab\tools\player_trial\PreGameChrome.Camera.cs:98: BandItem("Второй ›", CommandKind.Press, Targets.CameraSecondRow).
3. Подтверждено. C:\work\dancelab\tools\player_trial\PreGameChrome.Card.cs:269 "Один" PlayersCount(1), :270 "Вдвоём" PlayersCount(2); :287 и :290 без соседа BandItem("‹", null) и BandItem("›", null) (нет команды и нет действия); ApplyTakeSteps :324-325 и :330-331 выключает (IsEnabled=false, Opacity 0.4).
4. Подтверждено. C:\work\dancelab\tools\player_trial\MainWindow.Flow.Record.cs:94 RecordGenrePrefix → node.SetGenre(AfterColon(step)); :95-97 RecordClassBasic/Advanced/Full → node.SetClass(false,false)/(true,false)/(false,true); :110-114 CameraSecondRow → node.OpenSecondRow() + node.ShowScreen(PreGameScreen.Camera) (метод вида PreGameChrome.Camera.cs:35); Players.Count не в этом файле: C:\work\dancelab\tools\player_trial\MainWindow.Flow.Login.cs:127 PlayersCountPrefix → node.SetPlayersCount(Number(step)), :142 явная реализация ведёт в SetPlayersCount, тот же метод, что была подписка (дифф: preGame.PlayersCountSelected += SetPlayersCount), регистрация в дифф коммита не входит.
5. Подтверждено. Grep PlayersCountSelected по tools/player_trial и tests: единственное совпадение MainWindow.Flow.Login.cs:10, комментарий "подписка PlayersCountSelected снята". Объявлений, подписок, подъёмов и читателей нет.
6. Подтверждено. git diff 4d7c76b^ 4d7c76b по Login.cs, 28 строк, показан целиком: правка шапки-комментария (строки 6-13) и замена подписки на 3 строки комментария; регистраций и тел действий коммит не трогал.
7. Подтверждено. C:\work\dancelab\tests\DanceLab.View.Tests\FlowRecordExtraButtonsTests.cs: 6 фактов (:88, :107, :128, :143, :158, :177), StaRunner без окна, AssertCommand :74-77 (Press + цель + Gesture.GetAction null), AssertNoCommandAndAction :80-85; 156 строк кода. FlowRecordButtonsTests.cs факт 8 (:196-216): GetKind null, GetTarget null, GetAction null, IsEnabled false, "›" → RecordTake; дифф коммита 55 строк, показан целиком: изменены шапка, удалён хелпер AssertAction и факт 8, факты 1-7 не тронуты; 169 строк кода. Оба файла меньше 200 строк кода.
8. Подтверждено. git show --stat 4d7c76b: ровно 8 файлов (отчёт, 2 теста, Login, Camera, Card, Styles, PreGameChrome.cs), других нет.

Неверно или неточно: нет.

Пропущено: пункт 9 не проверялся: бриф помечает строки как готовые («сверять не нужно»), сборка и тесты запускать запрещено. Прогон: не выполнялся (запрет брифа), ведущий заявил Core 985, View 1364, Capture 93, Voice 23, отказов 0. Уточнение масштаба: пункты 1-5 и 7 сверены по текущему дереву main (HEAD уже на e9bbd15, партия слита целиком), пункты 6-8 по диффу самого коммита.

## Отчёт критика, партия 75, часть zc2

Проверка завершена (16 вызовов). Отчёт.

Подтверждено:

1: подтверждено. `git grep -nE "RitualRequested|TakeSelected|HasRitualRequestedSubscribers" -- tools/player_trial tests` даёт только 4 строки комментариев (MainWindow.Flow.Login.cs:13,82; MainWindow.Flow.Record.cs:11). Объявлений в PreGameChrome.cs нет, подписок в MainWindow*.cs нет, подъёмов и читателей нет, HasRitualRequestedSubscribers 0 вхождений.

2: подтверждено. `git grep -n StepTake 4f5921a^ -- tools tests`: единственное вхождение - определение PreGameChrome.Card.cs:336, вызывающих нет. Подъёмы TakeSelected в дереве до задачи: только PreGameChrome.Card.cs:345 (`TakeSelected?.Invoke`) внутри StepTake; остальные вхождения - объявление (PreGameChrome.cs:900), подписка (MainWindow.Flow.Record.cs:52), два комментария.

3: подтверждено. В main обоих имён 0. До задачи: вызовы ровно два, MainWindow.cs:1672 и 1678; тела SubscribeLoginPlayersFlow (бывш. MainWindow.Flow.Login.cs:61-66) и SubscribeRecordRecommendFlow (бывш. MainWindow.Flow.Record.cs:71-75) содержали только комментарий.

4: подтверждено. Было: `preGame.RitualRequested += id => RemeasureMeasures(id);` (4f5921a^ MainWindow.Flow.Login.cs:47), тело метода `remeasureProfileId = id; ShowLogin();` (там 85-89). Стало: то же тело в MainWindow.Flow.Login.cs:84-88, мост `void ILoginFlowNode.RemeasureMeasures() => RemeasureMeasures(preGame.EditingProfileId);` (строка 134).

5: подтверждено, по каждому файлу «только снятие и комментарии»: MainWindow.Flow.Record.cs - переписан заголовочный комментарий, снята строка подписки TakeSelected (была 52) и пустой метод (был 71-75); PreGameChrome.Card.cs - правка док-комментария ApplyTakeSteps и удаление StepTake; PreGameChrome.Login.cs - только док-комментарий EditingProfileId (80-82); RecordCardFeature.cs - только хвост одной строки-комментария (326). Исполняемый код действий не менялся.

6: подтверждено по существу с поправкой на числа. Живые подъёмы найдены для 12 событий из таблицы отчёта: SpeedSelected (PreGameChrome.Card.cs:240, BottomBand.cs:145, GameChrome.cs:299), ViewCameraSelected (PreGameChrome.Camera.cs:184), DuoAnswerRequested (PreGameChrome.Login.cs:535,540), LoginAccepted (784), ProfileOpened (789), ProfileClosed (849; Navigation.cs:294; Profiles.cs:934), ScreenShown (Navigation.cs:261), LibraryRequested (Navigation.cs:281), RecommendSectionShown (Profiles.cs:571), ProfileDeleted (901), ProfileEdited (991), ProfileCreated (996). Числа в утверждении неточные: в таблице отчёта 27 событий, из них с живыми подъёмами 25 (не 26 и 24); текущих объявлений событий 25 (PreGameChrome.cs:900-1104), набор совпадает с таблицей.

7: подтверждено. FlowLoginButtonsTests.cs: изменена одна строка док-комментария (150-151), проверка RemeasureAction_TakesProfileIdFromView не тронута. PreGameProfileEditorRegression.cs: изменён один комментарий в строке 44, кодовая строка `window.RemeasureProfileIdForChecks = ...` прежняя.

8: подтверждено. Комментарии соответствуют коду: MainWindow.Flow.Login.cs:12-14 («RitualRequested снята: подъёмов нет») и 81-83 верны; MainWindow.Flow.Record.cs:11 («единственный подъём был в мёртвом StepTake») подтверждён пунктом 2; утверждений о снятых событиях как о живых нет.

9: подтверждено. `git show --stat 4f5921a`: ровно 10 файлов, других нет.

Неверно или неточно:

6: числа «26 событий, у 24 живые подъёмы» не совпадают с отчётом и кодом: в таблице отчёта 27 строк, с живыми подъёмами 25 (knowledge/status/reports/T111f5d2zc2-cleanup2.md:25-51), объявлений в коде 25.

Пропущено:

10: не проверял: прогон ведущего, по брифу готовые строки, сверка не требуется; сборку и тесты запускать запрещено.

Полный прогон: не запускал (запрет брифа; прогон ведущего в main заявлен: Core 985, View 1364, Capture 93, Voice 23, отказов 0).

## Отчёт критика, партия 75, часть zd

Отчёт по партии 75/zd (коммит 294d03f).

Подтверждено:

1: подтверждено. Ровно 3 факта [Fact] (tests/DanceLab.View.Tests/GestureTargetsHaveCommandsTests.cs:31, 48, 59). Факт «а»: обход SingleStates, требование покрыть каждый экран (строки 36-39) и равенство числа состояний числу значений enum (строка 41); PreGameScreen = 24 значения (src/DanceLab.Core/Flow/Screens.cs:20-80, посчитал: Login...Stub). Факт «б» на вариантах (строка 49). Факт «в»: GameChrome без сенсора, исключения: кнопка отладки (71, 75), сегменты скорости (73, 76), ползунок кадра (74, 77), подложка затемнения chrome.Overlay (78); в обе стороны: Assert.Null у каждого исключения плюс отказ целям без команды вне перечня (117-132).
3: подтверждено. RecordSpeedExceptions структурно: прямой потомок корневой сетки в строке 3 (tests/DanceLab.View.Tests/GestureTargetsTree.cs:112-114), первые RecordSpeedStepCount кнопок (117), только экран Record (106); RecordSpeedStepCount = 4 (95). В CheckState: цель без команды вне перечня даёт отказ (172-174), команда на исключении даёт отказ (180-185). Хрупкие места описаны в отчёте (knowledge/status/reports/T111f5d2zd-tree-test.md:103-106, «тихого пропуска нет»); механика сходится: при смене ряда перечень пуст, ступени остаются целями с действием без команды (Band.cs:148 ставит Gesture.SetAction) и всплывают отказом «цель без команды» (169-175).
4: подтверждено. Тест идёт через LayoutFitsTargets.CollectTargets (GestureTargetsHaveCommandsTests.cs:119; GestureTargetsTree.cs:161); правило совпадает с окном: включённая кнопка или Gesture.GetAction или FlowDecl.GetKind, Tag != "no-gesture" (tests/DanceLab.View.Tests/LayoutFitsTargets.cs:160-178 против tools/player_trial/MainWindow.Input.cs:399-429), отличия прописаны (LayoutFitsTargets.cs:149-152). Login: GestureRoot => Login ? null : root (tools/player_trial/PreGameChrome.cs:1107); окно: preGameRoot = preGame.GestureRoot (MainWindow.Input.cs:57), при null pregame-цели не собираются (81); комментарий «GestureRoot пуст» (343); тест тоже пропускает Login (GestureTargetsTree.cs:156-159).
5 (частично): подтверждено. Файл тестов 213 -> 143 строк кода (node .pm/locfile.cjs: старый 213, текущий 143); проверки фактов не тронуты: в диффе коммита по FlowPreGameActionsTests.cs нет ни одной изменённой строки с Assert (git show 294d03f, grep по Assert: пусто).
6: подтверждено. Переименование: WholeTable_MarkedRows_Are28 (294d03f^, строка 174) -> Are29 (tests/DanceLab.Core.Tests/PlayerFlowPreGameBridgeTests.cs:174); PathBridges = 15 элементов (строки 19-33), Assert.Equal(PathBridges.Length + 14, marked) = 29 (191).
7 (частично): подтверждено. Читатели Gesture.GetAction: 2 файла по 1 вхождению (GestureController.cs, MainWindow.Input.cs:407). Пустые слоты null в PreGameChrome.Card.cs ровно 4 (строки 274, 287, 288, 290).
8: подтверждено. git show --stat 294d03f: 6 файлов (отчёт, 2 тестовых файла View, BridgeTests, 2 новых тестовых файла), файлов в src и tools нет.

Неверно или неточно:

2: числа не сходятся. NarrowScreens фактически 37 состояний (tests/DanceLab.View.Tests/LayoutFitsCatalogData.cs:112-152, 37 живых yield, закомментированных нет), в комментарии теста (GestureTargetsTree.cs:71) и отчёте (report:15, 24) заявлено 34. Дополнений в VariantStates 6, не 5: шестое «Параметры сцены: полоса высоты» (GestureTargetsTree.cs:86); итого 43, не 39. Состав дополнений по содержанию совпадает (81-86).
5: «слово в слово» неверно. Модификатор private -> internal (294d03f^, строка 20 против FlowPreGameActionsStubNode.cs:14) и 5 новых членов, которых в старом файле нет вообще (grep по 294d03f^: пусто): OpenProfilesFromLogin, StepSensorHeightDown, StepSensorHeightUp, SelectHeightBySensor, ShowDiagonalBand (FlowPreGameActionsStubNode.cs:49, 66-69). «74 строки кода» неточно: locfile по текущему файлу даёт 79. Попутно: «GestureTargetsTree.cs 123» из отчёта (report:66) против фактических 157.
7: счётчики SetAction и Card.cs не сходятся. Фактических вызовов Gesture.SetAction 3, а не 4: Band.cs:148, ContentRows.cs:179, PauseBandLayout.cs:90; четвёртое вхождение «Band.cs 2» это doc-комментарий Band.cs:95. «Card.cs 5» неточно: с действием 4 кнопки, одна textual site в цикле (Card.cs:243) по RecordSpeedSteps, а там 4 ступени (PreGameChrome.cs:475-481; подписи в Card.cs:232). «SceneParams.cs 4 (237-240)» верно только на состоянии 294d03f (git show 294d03f: строки 237-240, 4 конструкции с (Action); в текущем дереве их уже нет: переведены в команды задачей zE, PreGameChrome.SceneParams.cs:216-219, что бриф и оговаривает).

Пропущено:

Пункт 9 (числа прогона ведущего) по брифу не сверяется. Остального пропусков нет; сборку и тесты не запускал по запрету брифа.

## Отчёт критика, партия 75, часть sh3

Проверка закончена, все пункты закрыты. Отчёт.

Подтверждено

1: подтверждено, locfile: MainWindow.cs 447 (норма 200 превышена, как заявлено), ReplayController.cs 113, ReplayControllerTests.cs 155. Оценка выноса: остались кандидатами ShotIfRequested (MainWindow.cs:217-238, около 22 строк, зависит только от делегата Opt, Content, Close), жизненный цикл сессии StartAsync/StopAsync/OnStartStop/OnTrackerChanged/StopNow (MainWindow.cs:285-414, около 120 строк, тот же паттерн, что RecordingController), ApplyCommandLine (135-215, около 80 строк). Без следующих шагов цепочки файл остаётся классом окна, это осознанный остаток.
2: подтверждено, старый и новый файл: internal sealed class MainWindow : Window, единственный публичный член public MainWindow(). Все члены совпали по именам и инициализаторам (старый 17-41 против нового 16-41, минус группа replay*, вместо неё readonly ReplayController replay, MainWindow.cs:41). Все методы с теми же сигнатурами: ApplyCommandLine, ShotIfRequested, OnReplayTick, три обёртки записи, SetRecon, SetGhost, SelectedKey, IndexOfTracker, OnStartStop, OnTrackerChanged, StartAsync, StopAsync, StopNow, ApplyDepth, LimitMinutes, OnTick. Вложенных типов нет ни там, ни там. LoadReplay удалён как перенесённый.
3: подтверждено, в отчёте ведущего 9 несовпавших удалённых строк (_mc_s52-svplay.txt:13-21); 9 из 9 нашли пары, 0 с другой логикой. Переименования: LoadReplay(path, from) → replay.Load (MainWindow.cs:147); private void LoadReplay → public void Load (ReplayController.cs:56); replay[i] → frames[i] в статических функциях (ReplayController.cs:119, 120, 128); reconOn → reconOn() (ReplayController.cs:88); lastFloor = floor → setLastFloor(floor) (92); tick++ % 3 → takeTick() % 3 (98); replay != null → replay.Active (MainWindow.cs:449, эквивалентно: Active это get replay != null, ReplayController.cs:52).
4: подтверждено, все три пары та же логика. Load: старый 246-264 против ReplayController.cs:56-74, построчно совпадает (чтение reader, список, реконструктор, цикл Process, replayStart, имя, две кнопки, status.Text). Tick: старый 266-308 против 76-114: guard, позиция с модулем (84-85 против 275-276), выбор кадра (86 против 277-281), floor, два SetData, статистика каждый третий тик (98-113 против 292-307), все строки текста и аргументы AppendUser совпали. Остаток окна: конструктор совпадает плюс одна строка создания контроллера (MainWindow.cs:51), ApplyCommandLine совпадает кроме replay.Load (147), OnTick совпадает кроме replay.Active (449), OnReplayTick тонкая обёртка replay.Tick() (240-243), ApplyDepth и запись без изменений.
5: подтверждено, ReplayControllerTests.cs существует, 155 строк кода, Fact=6, Theory=0 (grep по файлу). Без окна и сенсора: контролы создаются напрямую на STA через StaRunner (строки 102, 126, 154; StaRunner.cs существует в проекте тестов), запись синтетическая через SkeletonRecordWriter (41-57). Тесты бьют по поверхности нового типа (FrameIndexAt 77-89, DurationSeconds 95-96, Load 108-114, Tick 131-142, 159-163) и не пустые: проверяются индексы, длительность 2.0, элементы плоскости пола с допуском 1e-9, префиксы текста статуса, пропуск статистики при tick % 3 != 0.
6: подтверждено, по полному чтению файла: неиспользуемых полей и методов нет, у каждого метода есть точка вызова; директивы using все живые, using System.Text отсутствует (grep: 0), StringBuilder в файле не встречается.
7: подтверждено, все пять подпунктов. а) параметры конструктора: front, top (ReplayController.cs:96-97), status (73), stats (112), startButton и trackerBox (71-72), reconOn (88), getLastFloor и setLastFloor (92, 95), takeTick (98), окно передаёт их в MainWindow.cs:51. б) формулы совпали со старым телом: DurationSeconds (ReplayController.cs:117-121) против старого 273-274, FrameIndexAt (124-134) против старого 277-281, поведение то же. в) два TextBlock подтверждены: status.Text (73) и stats.Text (112), окно передаёт оба. г) using System.Text снят в MainWindow и переехал в ReplayController.cs:3. д) тест Load: запись пишется библиотекой захвата во временный каталог с Guid-именем, удаление в finally (тесты 43, 116-119), UI-поток через StaRunner. Оценка хрупкости: умеренно хрупко, приемлемо; реальные точки риска это файловый ввод-вывод во %TEMP% и зацепка за литерал kinect-sdk-2 (тест 142), падения будут громкими, а не тихими.
8: принято как готовые строки ведущего по условию брифа, не проверял (прогон запрещён).

Неверно или неточно

Нет. Единственное уточнение к пункту 2: строго говоря набор приватных членов изменился (минус шесть полей replay* и LoadReplay, плюс поле replay), но это и есть предмет переноса; публичная и внутренняя поверхность не тронута.

Пропущено

Нет.

## Отчёт критика, партия 75, часть ze

Отчёт по партии 75ze (коммит e9bbd15, рабочее дерево чистое по проверенным путям, HEAD 2a32552).

Подтверждено:

1. Подтверждено. Targets.PreGame.Login.cs:26 LoginPickProfile = "Login.PickProfile"; PlayerFlow.PreGame.Login.cs:33 PressCell(LoginPickProfile, S(Profiles), LoginPickProfile); Targets.PreGame.Scene.cs:30,33,36,39 четыре константы с верными значениями; PlayerFlow.PreGame.Scene.cs:38-41 четыре PressCell с экраном SceneParams. PlayerFlowPreGameBridgeTests.cs:19-33 ровно 15 мостов пути в списке, :135 Assert.Equal(14, legacyRows), :191 PathBridges.Length + 14 = 29; новые клетки в списках мостов отсутствуют.
2. Подтверждено. PreGameChrome.Login.cs:592-598 AddCommandLoginButton: Margin (0,0,12,0) как AddLoginButton (:855), FlowDecl.SetKind(Press), SetTarget, без Click и без действия жеста; четыре кнопки «Выбрать профиль» на :804, 813, 832, 836 с Targets.LoginPickProfile; PickProfile (:787) поднимается только парами HeadAnswer на :802, 811, 823, 829.
3. Подтверждено. PreGameChrome.SceneParams.cs:396-421 четыре internal метода, тела совпадают со старыми локальными функциями e9bbd15^ (старые строки 213-235: StepSensorHeight(-1), StepSensorHeight(1), четыре строки BySensor, две строки BackToDiagonal) слово в слово; дифф удаляет 4 локальные функции и 4 приведения (Action); новые BandItem на :216-219 объявляют Press с четырьмя целями.
4. Подтверждено. MainWindow.Flow.Login.cs:45 член OpenProfilesFromLogin, :128 регистрация по Targets.LoginPickProfile, :144 зовёт OpenProfiles(); тот же метод зовёт подписка ProfileOpened в MainWindow.Flow.Profiles.cs:38. MainWindow.Flow.Scene.cs:36-39 четыре члена ISceneFlowNode, :107-110 четыре регистрации, :145-148 реализации зовут preGame.StepSensorHeightDown/Up, SelectHeightBySensor, ShowDiagonalBand.
5. Подтверждено. Объявление PreGameChrome.cs:906, подписка MainWindow.Flow.Profiles.cs:38; подъём ровно один: PreGameChrome.Login.cs:789 внутри PickProfile (по grep "ProfileOpened" по tools/player_trial и tests других Invoke нет; в tests только подписка GestureHeadTests.cs:187).
6. Подтверждено по существу. PlayerFlowPreGameLoginRowsTests.cs:30 клетка ("Login.PickProfile", Profiles) и :40 в перечне целей (13 вместо 12, дифф это подтверждает); PlayerFlowPreGameSceneRowsTests.cs:38-41 четыре новые клетки; 390 вариантов: Assert.Equal(390, variants); FlowSceneParamsHeightButtonsTests.cs: 4 факта (:48, 55, 62, 69), окна нет (Grid + StaRunner, :31-36); GestureTargetsTree.cs:86 состояние полосы высоты; FlowPreGameActionsStubNode.cs:49, 66-69 пять новых членов. FlowLoginButtonsTests против e9bbd15^: факты в-з не тронуты, а и б усилены (:58, :76 AssertCommand c LoginPickProfile вместо Assert.Null), ничего не удалено.
7. Подтверждено. SceneParamsHeightScreenTests.cs:115-140 ClickBandButton читает FlowDecl.GetTarget и зовёт тот же метод вида, что действие таблицы, иная цель даёт Assert.Fail (:138); дифф меняет только помощник, вызовы и тела фактов HeightSteps_OneCentimetre... (:229) и HeightSteps_BySensor_ResetsSelection (:327) прежние; FlowSceneButtonsTests.cs:162 факт переименован в SceneParamsDiagonalSteps_DeclareBuilders_HeightBackDeclaresCommand, :177 проверяет SceneParams.DiagonalMode у «‹ Диагональ».
8. Подтверждено. git show --stat e9bbd15: ровно 18 файлов (посчитал построчно), других нет.

Неверно или неточно:

6 (частично, неточность брифа, не кода): FlowMachineRowsFindTests.cs лежит в tests/DanceLab.Core.Tests/, а не в tests/DanceLab.View.Tests/ (find: tests/DanceLab.Core.Tests/FlowMachineRowsFindTests.cs; число 390 на строке 217 верное).

Пропущено:

9. Не проверял и не должен по брифу («сверять не нужно»), плюс сборка и тесты в основной папке запрещены брифом. Строка брифа о прогоне принята как есть.

Полный прогон: не запускал (запрещено брифом); проверка выполнена чтением кода, git diff/git show и grep.
