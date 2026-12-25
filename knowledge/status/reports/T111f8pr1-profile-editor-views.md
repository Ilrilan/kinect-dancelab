# T111f8pr1: вынос ProfileEditorView и ProfileDeleteView из PreGameChrome.Profiles.cs

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/pr1-editor (ветка pr1-editor)
Статус: готово (полная проверка зелёная)

## Итог проверки

build exit 0 (0 строк error, предупреждения считаются ошибками - их нет).
Строки Passed! из copy_check:
- Passed! - Failed: 0, Passed: 1088, Skipped: 2, Total: 1090 - DanceLab.Core.Tests.dll
- Passed! - Failed: 0, Passed: 93, Skipped: 0, Total: 93 - DanceLab.Capture.Tests.dll
- Passed! - Failed: 0, Passed: 22, Skipped: 1, Total: 23 - DanceLab.Voice.Tests.dll
- Passed! - Failed: 0, Passed: 2260, Skipped: 0, Total: 2260 - DanceLab.View.Tests.dll
Число фактов выросло на 9 (6 редактор + 3 удаление): база View была 2251, стало 2260
(в брифе ожидание было 2239 + 9; пишу как есть).

Итоговые размеры: PreGameChrome.Profiles.cs 586 > 483; ProfileEditorView.cs 197 > 199;
ProfileDeleteView.cs 0 > 88; ProfileEditorViewTests.cs 0 > 196; ProfileDeleteViewTests.cs 0 > 109.

## Неверно или неточно

1. BuildEditorContent остался в классе, хотя бриф перечислял его среди уезжающих тел.
   При его переносе ProfileEditorView.cs был 243 строки кода (лимит 200 не сходился даже
   с уплотнением конструктора). Его данные (editorNameField, LayoutHeight) и так живут в
   классе; вид получает его делегатом buildEditorContent по образцу MakeRowCard у
   адаптеров. Следствие: PreGameChrome.Profiles.cs осел на 483 строк кода, а не на
   ожидаемые 400-430; до нормы доводит следующий шаг цепочки.
2. loginDuoCreateMode передан только чтением (Func<bool>), бриф писал «чтение и запись»:
   среди уезжающих тел его никто не пишет; неиспользуемый делегат записи дал бы
   CS0414 (в проекте предупреждения считаются ошибками). Пишут поле только Login.cs
   и конструктор класса.
3. Минимальные правки перенесённых тел: setBand теперь делегат Action<bool, BandItem[]>
   без params - набор BandItem[] передаётся массивом; двойной вызов getEditingProfileId
   в тернарнике заменён локальной переменной (CS8604, предупреждения = ошибки);
   в SaveEditor и UpdateSaveAvailability проверка editorNameField на null заменена на
   null-условный оператор. Поведение во всех случаях прежнее.

## Пропущено

Нет: списки, страницы и поверхность IProfilesView остаются следующему шагу цепочки по
плану; чужих правок (включая три чужие unused-пересылки из dead_fwd2) не делал.


## Размеры до и после (locfile, строки кода)

| Файл | До | После |
|---|---|---|
| tools/player_trial/PreGameChrome.Profiles.cs | 586 | 483 |
| tools/player_trial/ProfileEditorView.cs (новый) | 0 | 197 |
| tools/player_trial/ProfileDeleteView.cs (новый) | 0 | 87 |
| tests/DanceLab.View.Tests/ProfileEditorViewTests.cs (новый) | 0 | 195 |
| tests/DanceLab.View.Tests/ProfileDeleteViewTests.cs (новый) | 0 | 109 |

Решение по размеру: BuildEditorContent (45 строк кода) остался в классе, а не уехал в
ProfileEditorView: его данные (editorNameField, LayoutHeight) живут в классе по брифу,
и при его переносе новый файл выходил за 200 строк кода даже при компактном
конструкторе. Вид получает его делегатом buildEditorContent по образцу MakeRowCard у
адаптеров NextUpList/HistoryList. Поэтому остаток 483 вместо ожидаемых 400-430.
Ответ на вопрос «необходимо ли?» для остатка: да, до следующего шага: оставшееся -
это SetProfiles/SetHistory/SetRecommendations/SetAdvice, регрессионные свойства,
действия Open* и EditorStep, обёртки списков и карточек (RebuildProfiles, RebuildProfile,
BuildProfileCard, ProfileById, MakeRowCard, RebuildHistory/NextUp/Measures), DanceRefTitle,
ColorBrush и поля списков/страниц; их выносит следующий шаг цепочки (списки и страницы).

dead_fwd2 по tools/player_trial: мои переходники не помечены unused; скрипт отметил 3
чужие (LoginFeature.cs:122, MainWindow.Duo.cs:71,74) - вне задачи, не трогал.

Новые тесты: ProfileEditorViewTests.cs - 6 фактов (полоса «Изменить» и поле имени через
PreGameChrome без окна; доступность «Сохранить» по имени; палитра «Цвета» с рамкой
акцента; выбор пятна меняет индекс и показывает «Изменить»; отмена со входа зовёт
закрытие; отмена правки ведёт на «Профиль» и сбрасывает id). ProfileDeleteViewTests.cs -
3 факта (полоса и текст подтверждения; подтверждение зовёт ProfileDeleted с id;
отмена ведёт на «Профиль» без события). Ожидаю: View 2239 + 9 = 2248.


## Перечень сущностей (шаг 2 общего брифа)

Исходник: tools/player_trial/PreGameChrome.Profiles.cs, 586 строк кода.

| Члены (диапазоны строк файла) | Обязанность | Зависит от | Куда |
|---|---|---|---|
| RebuildProfileEdit 417-453, BuildEditorContent 456-509 | экран «Изменить»: поле имени, полоса из 4 кнопок, доступность «Сохранить» и «Перезаписать мерки» | SetBand, ProfileById, sensorRunning, LayoutHeight, bandButtons, editorNameField, editorName, editingProfileId, editorSaveButton, profileCancelButton, contentPanel, ряды рамки | ProfileEditorView.cs |
| RebuildProfileColours 513-542, SelectedSpotLabel 544-551 | экран «Цвет»: 6 пятен палитры, рамка акцента, строка состояния | SetBand, SetStatusLine, ProfilePalette, ColorBrush, editorColorIndex, editingProfileId, ProfileById, bandButtons | ProfileEditorView.cs |
| SaveEditorFromBand 608-611, PickEditorColour 614-618, CancelEditor 622-632, SaveEditor 644-663, UpdateSaveAvailability 665-672 | действия кнопок: сохранение, выбор цвета, отмена, доступность «Сохранить» | ProfileById, editingProfileId (ч/з делегаты), editorNameField, ProfilePalette, editorColorIndex, editBack, editBackCloses, loginDuoCreateMode, Show, ProfileCreated/Edited/Closed, editorSaveButton | ProfileEditorView.cs |
| RebuildProfileDelete 554-585 | экран «Удалить»: текст подтверждения, полоса «Удалить»/«Отмена» | SetBand, ProfileById, LayoutHeight, bandButtons, deleteProfileId, contentPanel | ProfileDeleteView.cs |
| ConfirmProfileDelete 589-598, CancelProfileDelete 601-605 | действия подтверждения: событие ProfileDeleted, показ экрана | deleteProfileId, Show, ProfileDeleted | ProfileDeleteView.cs |
| Остаётся в исходнике: SetProfiles, SetHistory, SetRecommendations, SetAdvice, регрессионные свойства, Open* и EditorStep, список/карточки (RebuildProfiles, RebuildProfile, BuildProfileCard, ProfileById), история/варианты/мерки (обёртки адаптеров), MakeRowCard, DanceRefTitle, ColorBrush, ленивые адаптеры T111f8sl25, поля списков и страниц; новые переходники и ленивые profileEditor/profileDelete | | | |

Состав конструкторов (итог, сверено по коду):
- ProfileEditorView: contentPanel, contentRowElements, contentRowButtons, setContentRowLabel, setBand, setStatusLine, bandButtons (Func), layoutHeight (Func), sensorRunning (Func), profileById (Func), profilePalette (string[]), colorBrush (Func, класс держит ColorBrush), editorNameField (Func), editorName (Func), setProfileCancelButton (Action), getEditingProfileId/setEditingProfileId (Func/Action), loginDuoCreateMode (Func, только чтение: пишут только Login.cs и конструктор), show (Action), profileCreated, profileEdited, profileClosed.
- ProfileDeleteView: contentPanel, contentRowElements, contentRowButtons, setContentRowLabel, setBand, bandButtons (Func), layoutHeight (Func), profileById (Func), show (Action), profileDeleted (Action); deleteProfileId уехал с экраном (читателей вне методов нет, пишет OpenProfileDelete через внутреннее поле).

Читатели переходников (grep -w): RebuildProfileEdit/Colours/Delete: Navigation.cs 61-63; ConfirmProfileDelete: MainWindow.Flow.Profiles.cs 121, тесты; CancelProfileDelete: MainWindow.Flow.Profiles.cs 125; SaveEditorFromBand: 122; PickEditorColour: 128, FlowProfileExtraButtonsTests 130; CancelEditor: Navigation.cs 206, FlowProfileExtraButtonsTests 122,127; UpdateSaveAvailability: конструктор PreGameChrome.cs 714; editBack/editBackCloses: Navigation.cs 337, EditorStep 211; SaveEditor: только вынесенные тела, уезжает без переходника; GetField по этим именам в tests/tools нет (только preGame).

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка pr1): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2260 (2251 и 9 новых фактов), отказов 0.
- `ProfileEditorView.cs` прочитан целиком, дифф `PreGameChrome.Profiles.cs` прочитан строка к строке: экраны «Изменить», «Цвета», «Удалить» и их действия перенесены; три технические правки тел сверены с прежними строками (делегат полосы принимает массив, локальная переменная вместо двойного чтения идентификатора, null-условный оператор): поведение прежнее.
- Отступление исполнителя принято, неточность брифа ведущего: `BuildEditorContent` назван среди уезжающих, но с ним новый файл выходил за 200 строк кода; он остался в классе и приходит делегатом, поэтому часть осела на 483, а не на 400-430.
- Переходники `editBack` и `editBackCloses` читают внутренние поля подвида и строят его лениво при первом чтении: построение подвида только запоминает делегаты, пустой ссылки не бывает.
- Неточность брифа ведущего: база View названа 2239, в копии до правок 2251.
- Размеры: `PreGameChrome.Profiles.cs` 586 → 483 (минус 103), `ProfileEditorView.cs` 199, `ProfileDeleteView.cs` 88.
- Расход: 73 вызова, около 5,13 миллиона токенов (один прогон, зелёный).
