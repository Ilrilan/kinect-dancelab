# T111f8mw6: главное окно, держатель состояния, шаг 2 (настройки окна)

Дата: 25.12.2026
Статус: выполнено, полная проверка зелёная

MainWindow.cs до задачи: 366 строк кода (фактически, locfile).

## Сделано

Утилита token_rename по плану mw6.json: пробный и рабочий прогон совпали, 35 файлов,
123 замены (tuning 53, uiMode 34, stopPoseParams 10, tuningPath 7, appearancePath 6,
trialParams 5, scenePath 4, normalMaxWidth 2, normalMaxHeight 2), 10 строк SUSPECT
(9 в MainWindow.cs, 1 в MainWindow.Play.cs), WARN, MISSING и ERROR нет.

Таблица переноса (окно -> держатель WindowSettingsState, все читатели идут к держателю):

| окно | держатель |
| --- | --- |
| appearancePath | AppearancePath, string, string.Empty |
| tuningPath | TuningPath, string, string.Empty |
| tuning | Tuning, TuningSettings, TuningSettings.Default |
| stopPoseParams | StopPoseParams, только чтение, new StopPoseParams() |
| scenePath | ScenePath, string, string.Empty |
| uiMode | UiMode, UiMode.Debug |
| normalMaxWidth | NormalMaxWidth, double, без начального значения |
| normalMaxHeight | NormalMaxHeight, double, без начального значения |
| trialParams | TrialParams, только чтение, new TrialParams() |

Правки руками:

- MainWindow.cs: сняты девять объявлений с их док-комментариями; рядом с carrierState
  добавлено `internal readonly WindowSettingsState settingsState = new WindowSettingsState();
  // internal: читатели держателя (T111f8mw6)`; тела гейтов переведены на держатель:
  AppearancePathForChecks, TuningPathForChecks (строки 176 и 186 до правки),
  ScenePathForChecks (581), TuningForChecks (599); две устаревшие шапки (строки 153 и 160
  до правки): фраза «Имена прежние...» заменена на «Читатели обращаются к держателю
  напрямую (T111f8mw5).», строки остались одной строкой, разделения не потребовалось.
- MainWindow.Play.cs: строка 80 (до правки), аргумент конструктора AttemptFeature:
  stopPoseParams -> settingsState.StopPoseParams; утилита пропустила файл по SUSPECT,
  вхождение одно, локальной переменной с этим именем в файле нет.
- WindowSettingsState.cs: новый, internal sealed class, namespace PlayerTrial, 17 строк
  кода (норма 200 не близка); док-комментарии appearancePath, tuning, tuningPath,
  stopPoseParams переезжают слово в слово; хвостовые пометки «// internal: ...» и
  «// задаёт WindowSettingsLoader...» в держатель не переносились; шапка файла три строки.

Размеры, строк кода, до -> после (locfile): MainWindow.cs 366 -> 358;
Startup/WindowSettingsState.cs новый, 17. Остальные 34 изменённых файла по строкам
не изменились (замены утилиты внутри строк), полные списки в .pm/before_loc.txt и
.pm/after_loc.txt копии. Изменённые файлы: 35 из плана утилиты плюс MainWindow.Play.cs
(ручная правка), плюс новый держатель, всего 36 существующих изменённых и 1 новый.

Самопроверка отступов (pairs_norm, все изменённые существующие файлы, 36 файлов):
везде wsonly 0 (unpaired 0 во всех, кроме MainWindow.cs: pairs 41, same 2, differs 4,
unpaired 35 из-за снятых объявлений, wsonly 0). Файлы diff_* и pairs_* в .pm копии.

Полная проверка copy_check.sh mw6-settings mw6: build exit 0, «Build succeeded»,
0 Warning(s), 0 Error(s), четыре строки Passed!:
- Core: Failed 0, Passed 1085, Skipped 2, Total 1087
- Capture: Failed 0, Passed 93, Skipped 0, Total 93
- Voice: Failed 0, Passed 22, Skipped 1, Total 23
- View: Failed 0, Passed 2480, Skipped 0, Total 2480

Числа тестов до и после совпадают: Core 1085 (2 пропуска), Capture 93, Voice 22
(1 пропуск), View 2480.

## Неверно или неточно

- В держателе инициализатор UiMode записан как `public UiMode UiMode { get; set; } =
  PlayerTrial.UiMode.Debug;` (квалифицированное имя): свойство называется так же, как
  тип, и голое `UiMode.Debug` внутри собственного инициализатора компилятор решает как
  обращение к свойству. Начальное значение то же, UiMode.Debug.
- Остальное по брифу отклонений нет: состав членов, начальные значения, док-комментарии,
  гейты остаются в окне с телами через держатель, элементами экрана держатели не стали.

## Пропущено

Нет.


## Первый контур ведущего (21:07 мск)

Проверено по копии mw6-settings против базы 650a1e56.

- Порог по журналам копии: сборка без ошибок и предупреждений, четыре строки прохождений, отказов 0, вида 2480.
- Дифф: 36 файлов, 116 добавленных и 145 снятых строк; пары строк 148, изменившихся только пробелами 0.
- Перевод читателей объяснён механической заменой имён по плану: 115 пар строк, из них 6 строк с подписями внутри строковых литералов (сверка с равенством литералов).
- Остальные строки прочитаны: в MainWindow.cs сняты девять объявлений с док-комментариями и служебными пометками, добавлено поле держателя с шапкой, четыре гейта читают держатель, две шапки блоков носителей и рестарта приведены к факту; в MainWindow.Play.cs одно вхождение stopPoseParams переведено руками (строка 80: утилита пропустила файл из-за одноимённого локального имени).
- Держатель WindowSettingsState.cs прочитан целиком: девять публичных свойств с прежними типами, начальными значениями и док-комментариями; хвостовые пометки о доступе в держатель не переносились (вывод из шага 1).
- Размеры: MainWindow.cs 366 -> 358, WindowSettingsState.cs 17 строк кода.

Принятые отклонения

- Свойство UiMode названо так же, как его тип, поэтому инициализатор записан с указанием пространства имён (PlayerTrial.UiMode.Debug). Имя оставлено по правилу задачи: член держателя называется как прежнее поле окна, с большой буквы.

Расход: один исполнитель, 43 вызова, около 1,03 миллиона токенов.
