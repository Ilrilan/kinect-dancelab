# T111f8pr3: профили, шаг 3 (содержание экранов профилей)

Дата: 25.12.2026. Копия: C:/work/dancelab-wt/pr3-content (ветка pr3-content).

## Сделано

Новый тип `ProfileContentBuilder` (internal sealed) в `tools/player_trial/ProfileContentBuilder.cs`
с поверхностью `IProfileContentHost` в том же файле; `PreGameChrome` реализует её явно
(по строке на член, образец IPreGameCardHost из T111f8pgc1). Шесть тел перенесены слово
в слово, с док-комментариями; внутри тел изменились только обращения к чужим членам
(через `host.`). Способ передачи выбран поверхность, а не делегаты: у группы 12 чужих
членов; поверхность даёт по одной строке явной реализации на член и один параметр
конструктора `new ProfileContentBuilder(this)`, при делегатах было бы 12 параметров
конструктора и больше строк в классе.

Таблица членов (объявление: tools/player_trial/PreGameChrome.Profiles.cs):

- RebuildProfile (был private): тело уехало в тип (public); читают вне группы: словарь
  экранов PreGameChrome.Navigation.cs, делегат конструктора ProfilesLibrary. В классе
  переходник `private void RebuildProfile() => profileContent.RebuildProfile();`
- BuildProfileCard (был private): тело уехало в тип (private); читателей вне группы нет
  (зовёт только RebuildProfile). Переходник не нужен, из класса снят вместе с пустой
  ссылкой на себя в док-комментарии.
- ProfileById (был private): тело уехало в тип (public); читают: OpenProfileEditor,
  PreGameChrome.Navigation.cs (строка 125), делегаты ProfileEditorView, ProfileDeleteView,
  MeasuresScreen, ProfilesLibrary. Переходник `private UserProfile? ProfileById(string id)`.
- BuildEditorContent (был private): тело уехало в тип (public); читает ProfileEditorView
  (делегат конструктора). Переходник `private void BuildEditorContent(UserProfile? profile)`.
- MakeRowCard(text, tooltip) (был private): тело уехало в тип (public); читают ленивые
  экраны HistoryScreen и NextUpScreen (делегаты конструкторов в этой же части, аргументы
  переправлены на переходники). Переходник `private Button`.
- MakeRowCard(text, tooltip, target) (был private): то же. Переходник `private Button`.
- поле profileCard (Border?): по поиску `grep -rn -w "profileCard"` читает и пишет только
  BuildProfileCard, чужих читателей нет, уехало полем типа; из класса снято.
- поле editorNameField (TextBox?): осталось полем класса (пишут вне группы); тип читает
  через поверхность (EditorNameField, только get).

Члены поверхности IProfileContentHost (что пришло из класса):

- ContentPanel (Panel, get): contentPanel
- ContentRowElements (List<FrameworkElement?>, get): contentRowElements
- ContentRowButtons (List<Button>, get): contentRowButtons
- ContentRowLabel (TextBlock?, set): contentRowLabel (запись)
- SelectedProfileId (string?, get): selectedProfileId (чтение)
- ProfileState (ProfileStoreState, get): profileState (чтение)
- ProfileStatusText (string, get+set): profileStatusText: тело пишет сводку и тут же
  читает её для SetStatusLine, поэтому get оставлен, чтобы не менять тело сверх обращений
- SetStatusLine(string)
- SetBand(bool, params BandItem[])
- LayoutHeight (double, get)
- EditorNameField (TextBox?, get)
- ColorBrush(string) (Brush): статический помощник класса; чтобы тело осталось слово
  в слово (`ColorBrush(...)` стал `host.ColorBrush(...)`), без подмены на прямую ссылку
  на PlayerCardFactory

В классе: ленивый экземпляр `private ProfileContentBuilder profileContent =>
profileContentField ??= new ProfileContentBuilder(this);`, явная реализация
IProfileContentHost (12 строк), класс объявлен как `: ..., IProfileContentHost`.
Конструктор класса (другой файл) не тронут. Тестовый файл ищет по полям рефлексией:
`GetField("profileCard")` и остальные пять имён: 0 вхождений, правок чужих тестов
не потребовалось. Члены без читателей после выноса: только BuildProfileCard (снят,
поиск выше); других не осталось.

Размеры (node locfile.cjs):

- PreGameChrome.Profiles.cs: 384 до, 273 после (норма не больше 200 не достигнута
  этим шагом по плану: осталось открыть экраны редактора и ленивые экраны, их выносят
  следующие шаги; бриф ждал 265-285)
- ProfileContentBuilder.cs: 162 (норма до 200)
- tests/DanceLab.View.Tests/ProfileContentBuilderTests.cs: 129, 7 фактов (без окна,
  STA через StaRunner, заглушка поверхности)

Тесты вида DanceLab.View.Tests: до 2382, после 2389, разность ровно 7 (число фактов).
Остальные проекты не менялись: Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск).

Самопроверка отступов изменённого существующего файла (pairs_norm):
`pairs 177, same 8, wsonly 0, differs 12, unpaired 157` (PreGameChrome.Profiles.cs);
wsonly 0, отступы не тронуты. Новые файлы записаны целиком одним Write.

Полная проверка `bash /c/work/dancelab/.pm/copy_check.sh pr3-content pr3`:
сборка без ошибок и предупреждений (build exit 0, error 0), четыре строки Passed!:
- Core: Passed! Failed: 0, Passed: 1085, Skipped: 2
- Capture: Passed! Failed: 0, Passed: 93, Skipped: 0
- Voice: Passed! Failed: 0, Passed: 22, Skipped: 1
- View: Passed! Failed: 0, Passed: 2389, Skipped: 0
отказов 0.

Проверка остатка dead_fwd2: две пометки unused в PreGameChrome.Card.cs (MakeStars,
FormatDuration): чужие строки другой задачи, строки этой задачи не названы.

## Неверно или неточно

- Бриф ждал для PreGameChrome.Profiles.cs около 265-285 строк кода, фактически 273,
  в ожидаемом диапазоне, расхождений нет. Замечание по существу: диапазон из брифа
  сходится, но уложиться в 200 этот шаг и не должен был (см. план следующих шагов).
- Частный бриф называл MakeRowCard переданными делегатами «ленивым экранам» с правкой
  аргументов: подтверждено, оба места (HistoryList, NextUpList) передают переходники,
  правки аргументов не потребовалось (имена и сигнатуры прежние).
- В брифе поверхность описана как «текст сводки профиля (запись)»: телу нужен и чтение
  (сводка читается тут же для SetStatusLine), поэтому член сделан get+set; отклонение
  от буквы брифа ради дословности тела.

## Пропущено

Нет: все пункты частного и общего брифа выполнены (бюджет: около 33 вызовов инструментов
из 80, меньше часа).

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка pr3): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2389 (2382 и 7 новых фактов), отказов 0.
- `ProfileContentBuilder.cs` прочитан целиком. Сверка строк (split_norm.cjs): 32 строки старого файла, которых нет в новых, это объявление класса (добавлена поверхность), заголовки шести методов (стали переходниками или методами типа) и строки тел, где обращения к членам класса прошли через `host.`. Сверка отступов (pairs_norm.cjs): 0 пар, изменившихся только пробелами.
- Отступления исполнителя приняты: `ProfileStatusText` в поверхности с чтением и записью (тело читает сводку сразу после записи, для строки состояния); кисть цвета профиля прошла поверхностью, а не прямым вызовом (в классе осталась обёртка над PlayerCardFactory).
- Ожидание брифа 265-285 строк кода: факт 273, в коридоре.
- Размер нового теста сверен (129 строк кода, в норме; урок задачи T111f8tf2).
- Расход: 46 вызовов, около 2,08 миллиона токенов.
