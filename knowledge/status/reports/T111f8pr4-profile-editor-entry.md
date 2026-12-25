# T111f8pr4: часть «профили», шаг 4 (открытие экранов редактора)

Дата: 2026-12-25
Статус: в работе

## Таблица разведки: члены и поля группы

Член (доступность), где объявлен: кто читает или пишет вне группы. Куда уезжает:

- OpenNewProfileScreen() public, Profiles.cs:82: MainWindow.Flow.Login.cs:226, Features/LoginDuoAnswers.cs:224, тесты. Тело в тип, переходник public.
- OpenProfileEditor(id, back, closes) private, Profiles.cs:96: вне группы не зовут (только тела группы, строки 84, 130, 137). Тело в тип, переходника нет.
- EditorStep() internal, Profiles.cs:112: MainWindow.Flow.Profiles.cs:64 (stepReaders.Register), тесты FlowProfileEditorStepsTests. Тело в тип, переходник internal.
- OpenProfileEdit() public, Profiles.cs:128: MainWindow.Flow.Profiles.cs:126, Startup/StartupProfileShots.cs:59,63, тесты. Тело в тип, переходник public.
- OpenNewProfileFromList() internal, Profiles.cs:135: MainWindow.Flow.Profiles.cs:129, тесты. Тело в тип, переходник internal.
- OpenProfileColours() public, Profiles.cs:141: StartupProfileShots.cs:64, тесты. Тело в тип, переходник public.
- OpenProfileDelete() public, Profiles.cs:146: MainWindow.Flow.Profiles.cs:127, StartupProfileShots.cs:68, тесты. Тело в тип, переходник public.
- editingProfileId private поле, Profiles.cs:387: ленивый вид profileEditor читает и пишет (строки 356-357), PreGameChrome.Login.cs:84 (свойство EditingProfileId) и :207. Поле уезжает в тип (EditingProfileId); в классе свойство-переходник private get/set.
- editorName private поле, PreGameChrome.cs:269: пишет PreGameChrome.cs:609 и группа (:102), читает ленивый вид (:353). Остаётся в классе, на поверхность set EditorName.
- loginDuoCreateMode private поле, PreGameChrome.cs:339: пишет PreGameChrome.Login.cs:89, читает :80 и ленивый вид (:358). Остаётся, на поверхность get LoginDuoCreateMode.
- selectedProfileId private свойство, Profiles.cs:455 (живёт в ProfilesLibrary): пишут Show и листание, читают RebuildMeasures, PreGameChrome.Login.cs. Остаётся, на поверхность get SelectedProfileId.
- ProfileById private метод, Profiles.cs:176: зовут ленивые виды profileEditor, profileDelete, MeasuresTable (:349, :373, :328). Остаётся, на поверхность метод ProfileById.
- Show: метод класса в другом партиале. Остаётся, на поверхность метод Show.
- ProfilePalette private static, PreGameChrome.cs:366: читает группа (:104-105) и ленивый вид (:350). Остаётся, на поверхность get ProfilePalette (string[]).
- profileEditor.editBack internal поле, ProfileEditorView.cs:57: читает Navigation.cs:250 через свойство класса editBack. Вид остаётся в классе, на поверхность set EditBack.
- profileEditor.editBackCloses internal, ProfileEditorView.cs:60: читают Navigation.cs:250 (через свойство editBackCloses) и сам вид. На поверхность get/set EditBackCloses.
- profileEditor.editorColorIndex internal, ProfileEditorView.cs:54: читает сам вид. На поверхность set EditorColorIndex.
- profileDelete.deleteProfileId internal, ProfileDeleteView.cs:37: читает сам вид. На поверхность set DeleteProfileId.

## Выбор способа передачи

Поверхность IProfileEditorEntryHost (10 членов), не делегаты: делегатов было бы тоже 10, но каждый дал бы поле в типе и аргумент в вызове конструктора; поверхность даёт 10 строк явной реализации в классе и один аргумент (this). Образец T111f8pr3.

## Ход работы

- Брифы прочитаны, исходник и разведка сделаны, таблица выше.
- Базовый прогон View: 2407 тестов, пропусков 0 (первый прогон без свойства NuitrackNet падал на сборке DanceLab.Capture.Nuitrack, повтор с `-p:NuitrackNet=...` зелёный; это не чужая ошибка копии, а параметр скрипта copy_check).
- Тип ProfileEditorEntry.cs написан (77 строк кода), поверхность IProfileEditorEntryHost в том же файле, 10 членов.
- Тест ProfileEditorEntryTests.cs написан (138 строк кода), 7 фактов.
- PreGameChrome.Profiles.cs: добавлен IProfileEditorEntryHost в список интерфейсов, 7 тел заменены переходниками (OpenProfileEditor удалён целиком: вне группы его не зовут), поле editingProfileId стало свойством-переходником, добавлены ленивый экземпляр и 10 строк явной реализации поверхности.
- Самопроверка отступов (pairs_norm, diff Profiles.cs): pairs 104, same 7, wsonly 0, differs 11, unpaired 86: требование wsonly 0 выполнено.
- Рефлексия: GetField("editingProfileId") в tests и tools: 0 вхождений, правки чужих тестовых файлов не нужны.
- Dead-скан (dead_fwd2): unused forwarders 3, все чужие (PreGameChrome.Card.cs:188,190 MakeStars/FormatDuration, одна в MainWindow); строк этой задачи в списке нет. Закрытые члены без читателей не появились: editBack/editBackCloses класса читает Navigation.cs:250, editorName/loginDuoCreateMode читают ленивые виды и Login-партиал.
- Размеры: PreGameChrome.Profiles.cs 273 -> 241 строк кода (норма не больше 200 не достигнута, в брифе ожидалось 225-245; осталось: ленивые экраны ProfilesListScreen/HistoryScreen/NextUpScreen/MeasuresScreen, ленивые виды ProfileEditorView/ProfileDeleteView и переходники к ним: их выносит следующий шаг); ProfileEditorEntry.cs 77; тест 138.
- Запущена полная проверка copy_check: первая попытка упала: в новых файлах не хватало `using DanceLab.Core.Flow;` (PreGameScreen живёт в DanceLab.Core.Flow), using добавлены в ProfileEditorEntry.cs и тест, больше правок не было.
- Повторная полная проверка: сборка 0 ошибок (exit 0), тесты exit 0, четыре строки Passed:
  - DanceLab.Core.Tests: Passed 1085, Skipped 2 (совпало с ожиданием брифа);
  - DanceLab.Voice.Tests: Passed 22, Skipped 1 (совпало);
  - DanceLab.Capture.Tests: Passed 93 (совпало);
  - DanceLab.View.Tests: Passed 2414, Skipped 0.
- Числа тестов вида: до 2407 (пропусков 0), после 2414 (пропусков 0), разность 7: ровно число новых фактов.
- Финальные размеры (строк кода): PreGameChrome.Profiles.cs 273 -> 241; ProfileEditorEntry.cs 78; ProfileEditorEntryTests.cs 139.
- Итог: сделано, проверки зелёные.

## Сделано

- Новый тип PlayerTrial.ProfileEditorEntry (internal sealed, файл tools/player_trial/ProfileEditorEntry.cs, 78 строк кода): семь тел перенесены слово в слово с док-комментариями: OpenNewProfileScreen, OpenProfileEditor (без переходника: вне группы не зовут), EditorStep, OpenProfileEdit, OpenNewProfileFromList, OpenProfileColours, OpenProfileDelete; состояние группы editingProfileId уехало в тип (internal поле EditingProfileId).
- Поверхность IProfileEditorEntryHost в том же файле, 10 членов, класс реализует явно по одной строке: EditorName (set), LoginDuoCreateMode (get), SelectedProfileId (get), ProfileById, Show, ProfilePalette (get, string[]), EditBack (set), EditBackCloses (get/set), EditorColorIndex (set), DeleteProfileId (set): все через ленивые виды profileEditor/profileDelete. Поверхность выбрана вместо делегатов: те же 10 членов дали бы 10 полей и 10 аргументов конструктора в двух файлах вместо 10 строк явной реализации и одного аргумента this.
- PreGameChrome.Profiles.cs (241 строк кода, было 273): IProfileEditorEntryHost в списке интерфейсов; 6 переходников с прежними именами, сигнатурами и доступностью (5 публичных и internal EditorStep); поле editingProfileId стало свойством-переходником private get/set (живёт в ProfileEditorEntry.EditingProfileId); ленивый экземпляр private ProfileEditorEntry profileEditorEntry => profileEditorEntryField ??= new ProfileEditorEntry(this); 10 строк явной реализации поверхности.
- Тест tests/DanceLab.View.Tests/ProfileEditorEntryTests.cs, 7 фактов на заглушке поверхности: правка выбранного игрока (возврат «Профиль», без закрытия, имя, идентификатор, показ «Изменить»); создание из списка (возврат «Кто играет», имя пусто); создание со входа (закрытие экранов); цвет из палитры даёт индекс пятна, чужой даёт 0; шаг редактора (DuoNew, Edit, New, NewFromList); удаление с выбранным (идентификатор и экран «Удалить»); удаление без выбранного (идентификатор не ставится, экран показан).
- Осталось в части (по плану следующего шага): ленивые экраны ProfilesListScreen/HistoryScreen/NextUpScreen/MeasuresScreen, ленивые виды ProfileEditorView/ProfileDeleteView и переходники к ним (RebuildProfileEdit, RebuildProfileColours, RebuildProfileDelete, ConfirmProfileDelete, CancelProfileDelete, SaveEditorFromBand, PickEditorColour, CancelEditor, UpdateSaveAvailability, ProfileCancelButtonElement).
- Правок чужих файлов нет; GetField("editingProfileId"): 0 вхождений; отступы: wsonly 0 (pairs 104, same 7, differs 11, unpaired 86); dead-скан: 3 unused forwarders, все чужие (Card.cs:188,190, MainWindow), строк задачи в списке нет.

## Неверно или неточно

- Первый прогон View без свойства NuitrackNet падал на сборке DanceLab.Capture.Nuitrack: это параметр copy_check (путь к nuitrack.net.dll), не чужая ошибка; при запуске названной в брифе команды всё собирается.
- Промежуточная ошибка сборки была моей: в новых файлах не хватало using DanceLab.Core.Flow (PreGameScreen); исправлено в этой же задаче.
- Норма «часть не длиннее 200 строк кода» для PreGameChrome.Profiles.cs не достигнута (241), но бриф сам ожидал 225-245 и называет, что остаётся на следующий шаг (ленивые экраны и виды).

## Пропущено

- Нет: все пункты частного брифа выполнены, проверка зелёная.

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка pr4): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2414 (2407 и 7 новых фактов), отказов 0.
- `ProfileEditorEntry.cs` прочитан (тела семи методов целиком; поверхность прочитана по явным реализациям класса в диффе части). Сверка строк (split_norm.cjs): 20 строк старого файла, которых нет в новых, это объявление класса (добавлена поверхность), заголовки семи методов и строки тел, где обращения к членам класса прошли через `host.`. Сверка отступов (pairs_norm.cjs): 0 пар, изменившихся только пробелами.
- Ожидание 225-245 строк кода: факт 241, в коридоре. Остаток: ленивые экраны, переходники к видам редактора и удаления, переходники библиотеки; следующий шаг части пойдёт после переводов внутри частей класса.
- Размер нового теста сверен (139 строк кода, в норме).
- Расход: 39 вызовов, около 1,90 миллиона токенов.
