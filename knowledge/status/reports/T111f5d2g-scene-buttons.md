# T111f5d2g, часть scene: кнопки семейства подают команды напрямую

Задача: кнопки экранов сцены (быстрая проверка, параметры, полная настройка) переведены
с событий вида на команды таблицы (CommandKind.Press + цель из Targets.PreGame.Scene);
подъёмы событий и действия жеста с переведённых кнопок сняты (их вела Band.SetBand:
у кнопки с командой нет ни Click, ни Gesture.SetAction); заглушки тел окна заменены
вызовами методов вида; подписки окна остались (у всех событий есть подъёмы вне кнопок).

Статус: готово (ожидает приёмки).

## Подтверждено

Таблица переведённых кнопок («было» по фактам facts-t111f5d2-raise.md, разделы 1 и 3;
номера строк по состоянию после задачи):

| Кнопка | Файл:строка | Цель | Было | Стало |
|---|---|---|---|---|
| «Настроить сцену» вопроса проверки | PreGameChrome.SceneCheck.cs:274 | SceneSetup.Requested | событие SceneSetupRequested + Click и жест | Press, ведёт таблица |
| «Позже» вопроса проверки | PreGameChrome.SceneCheck.cs:275 | SceneCheck.Skipped | событие SceneCheckSkipped + Click и жест | Press, ведёт таблица |
| «Позже» обычной проверки | PreGameChrome.SceneCheck.cs:284 | SceneCheck.Skipped | событие SceneCheckSkipped + Click и жест | Press, ведёт таблица |
| «Настроить сцену» без сцены | PreGameChrome.SceneParams.cs:137 | SceneSetup.Requested | событие SceneSetupRequested + Click и жест | Press, ведёт таблица |
| Ступени «43» «50» «55» «65» параметров | PreGameChrome.SceneParams.cs:248 | SceneParams.DiagonalStep:ступень | локальный выбор (Pick, без события) | Press, выбор делает окно |
| «Дальше ›» диагонали настройки | PreGameChrome.SceneSetup.cs:297 | SceneSetup.Next | событие SceneSetupNext + Click и жест | Press, ведёт таблица |
| Ступени «43» «50» «55» «65» настройки | PreGameChrome.SceneSetup.cs:289 | SceneSetup.DiagonalStep:ступень | локальный выбор (Pick, без события) | Press, выбор делает окно |
| «Готов» готовности | PreGameChrome.SceneSetup.cs:319 | SceneSetup.Ready | событие SceneSetupReady + Click и жест | Press, ведёт таблица |
| «Повторить показ» | PreGameChrome.SceneSetup.cs:331 | SceneSetup.Retry | событие SceneSetupRetry + Click и жест | Press, ведёт таблица |
| «Повторить настройку» | PreGameChrome.SceneSetup.cs:349 | SceneSetup.Restart | событие SceneSetupRestart + Click и жест | Press, ведёт таблица |
| «Сохранить как есть» | PreGameChrome.SceneSetup.cs:350 | SceneSetup.Keep | событие SceneSetupKeep + Click и жест | Press, ведёт таблица |
| «Готов» итога | PreGameChrome.SceneSetup.cs:362 | SceneSetup.Finish | событие SceneSetupFinishRequested + Click и жест | Press, ведёт таблица |

Всего переведено 18 кнопок полос (12 строк таблицы выше: ступени по четыре кнопки на
строитель). Кивки и покачивания вопросов (HeadAnswer в SceneCheck.cs:280, SceneParams.cs:141,
SceneSetup.cs:308, 320, 332, 351, 364) не тронуты и продолжают поднимать события.

Переходы внутри вида: тело локального выбора перенесено в методы вида
PreGameChrome.SelectDiagonalStep(double) (SceneParams.cs:414) и
PreGameChrome.SelectSetupDiagonalStep(double) (SceneSetup.cs:391); тело «Высота сенсора ›»
в PreGameChrome.OpenHeightBand() (SceneParams.cs:424). Окно зовёт их из тел действий
(MainWindow.Flow.Scene.cs:116, 118-124, 126-132): разбор аргумента после двоеточия
(TryParse по инвариантной культуре) стоит в окне, виду передаётся ступень числом.

Подписки окна: не снята ни одна, все десять остались (MainWindow.Flow.Scene.cs:39-57).
Причина: у каждого события остался хотя бы один подъём вне переведённых кнопок: у
SceneCheckSkipped, SceneSetupRequested, SceneSetupNext, SceneSetupReady, SceneSetupRetry,
SceneSetupRestart, SceneSetupKeep, SceneSetupFinishRequested это кивки и покачивания
HeadAnswer; у SceneParamsRequested и Scene3dRequested пункты меню (PreGameChrome.Menu.cs:48, 49,
другая задача); у SceneParamsSaveRequested кнопка «Сохранить» (оставлена действием, см. ниже).
Подписка на Scene3dRequested осталась, событие осталось (снимает z). Объявления событий в
PreGameChrome.cs:1141-1187 не тронуты (снимает z).

Новые факты: 7 в tests/DanceLab.View.Tests/FlowSceneButtonsTests.cs (без окна, STA): две
кнопки вопроса проверки, мышиный путь одной команды через PointerInput, подъёмы HeadAnswer,
кнопка без сцены, ступени и «Сохранить»/«Высота сенсора ›», ступени и «Дальше ›» настройки,
полосы шагов настройки. Регистрации T111f5d2a3 не менялись: по git diff в
MainWindow.Flow.Scene.cs правки только в шапке-комментарии и трёх телах заглушек, строки
actions.Register не тронуты.

Размеры (строки кода без комментариев и пустых строк): PreGameChrome.SceneCheck.cs 223
(была 223), PreGameChrome.SceneParams.cs 481 (была 482), PreGameChrome.SceneSetup.cs 393
(была 394), MainWindow.Flow.Scene.cs 102 (норма 200), FlowSceneButtonsTests.cs 171 (новый).
Файлы сверх нормы стали короче.

Проверка копии (bash /c/work/dancelab/.pm/copy_check.sh s49-scene f5d2gscene, финальный
прогон после ужимания): сборка exit 0; Core 978, отказов 0; Capture 93, отказов 0;
Voice 23, отказов 0; View 1243 (1236 базовых + 7 новых), отказов 0.

## Неверно или неточно

- Бриф ссылается на раздел «Неверно или неточно» отчёта
  knowledge/status/reports/T111f5d2a3-integration.md: такого раздела в отчёте нет (статус
  «в работе», единственный заголовок файла). Заглушки тел сцены найдены по коду
  (MainWindow.Flow.Scene.cs до правки, строки 113-115: три Show того же экрана) и по
  сообщению коммита 6b824c1.
- Кнопка «Сохранить» «Параметров сцены» (SceneParams.cs:268-277) не переведена: у неё было
  побочное действие, поднимала событие только при выбранной ступени (тело Save). Команда
  выполнялась бы безусловно; по правилу брифа о смене поведения оставлена как есть и
  описана здесь. Кнопка и подписка preGame.SceneParamsSaveRequested работают по-старому;
  действие таблицы SceneParams.Save зарегистрировано и ждёт перевода (z или решение ПМ).
- Кнопка «Высота сенсора ›» (SceneParams.cs:253) не переведена: существующий безоконный
  тест SceneParamsHeightScreenTests жмёт её и «Сохранить» подъёмом Click (ClickBandButton,
  строки 113-118; нажатия на 224, 230, 259), файл теста вне списка файлов задачи, перевод
  дал бы отказ: без окна и PointerInput команда с Click не приходит. Тело кнопки оставлено,
  но перенесено в общий метод OpenHeightBand: кнопка и будущее действие таблицы зовут одно
  тело, двойного исполнения нет. При переводе кнопки тесту нужен путь через PointerInput,
  как в GameChromeCommandsTests (факт «з»), или прямое обращение к OpenHeightBand.
- Промежуточное состояние исполнителя зафиксировано ведущим коммитом a668a31 в копии
  s49-scene (пульс 20:40); финальные правки после него: ужимание тел до нормы строк
  (разбор ступени перенесён в окно, у кнопки «Высота сенсора ›» и действия общее тело).

## Пропущено

- Перевод двух кнопок «Сохранить» и «Высота сенсора ›» (причины в разделе выше); пункты
  меню сцены (PreGameChrome.Menu.cs:47-49) и подъёмы кивком и покачиванием не тронуты
  по брифу (другая задача и правило о подъёмах вне файлов задачи).
- Прогон с окном (прегон pregame с журналом) не запускался: в брифе он не указан,
  проверка копии ограничена сборкой и тестами решения.
