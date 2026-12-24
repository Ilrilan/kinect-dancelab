# T111f5d2g, часть scene: кнопки семейства подают команды напрямую

Задача: кнопки экранов сцены (быстрая проверка, параметры, полная настройка) переведены
с событий вида на команды таблицы (CommandKind.Press + цель из Targets.PreGame.Scene);
подъёмы событий и действия жеста с переведённых кнопок сняты (их вела Band.SetBand:
у кнопки с командой нет ни Click, ни Gesture.SetAction); заглушки тел окна заменены
вызовами методов вида. Первая правка перевела 18 кнопок; вторая правка (по поручению
ведущего) перевела оставшиеся две кнопки параметров сцены («Высота сенсора ›» и
«Сохранить»), сняла подписку на SceneParamsSaveRequested и перевела нажатия читателя
SceneParamsHeightScreenTests на новый путь.

Статус: готово (обе правки, ожидает приёмки).

## Подтверждено

Таблица переведённых кнопок первой правки («было» по фактам facts-t111f5d2-raise.md,
разделы 1 и 3; номера строк по состоянию после второй правки):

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

Продолжение (вторая правка, таблица «кнопка, цель, было, стало»):

| Кнопка | Цель | Было | Стало |
|---|---|---|---|
| «Высота сенсора ›» (PreGameChrome.SceneParams.cs:253) | SceneParams.Height | действие OpenHeightBand по Click и жесту (первая правка; до неё кнопка события не поднимала) | Press, ведёт таблица; действие зовёт PreGameChrome.OpenHeightBand (SceneParams.cs:420) |
| «Сохранить» (PreGameChrome.SceneParams.cs:257) | SceneParams.Save | событие SceneParamsSaveRequested, но только при выбранной ступени + Click и жест | Press, ведёт таблица; прежнее условие перенесено в узел окна |

Условие «Сохранить»: вид сообщает выбор внутренним свойством HasSceneParamsChoice
(PreGameChrome.SceneParams.cs:416: выбрана диагональ, или ступень высоты, или «по сенсору»);
узел окна перед сохранением читает его, без выбора ничего не делает
(MainWindow.Flow.Scene.cs:112, реализация ISceneFlowNode.ApplySceneParamsSave). Фича
SceneCheckFeature.ApplySceneParamsSave и сама ничего не пишет без выбора
(Features/SceneCheckFeature.cs:299-303), видимого поведения нет.

Подписки окна: подписка SceneParamsSaveRequested снята (MainWindow.Flow.Scene.cs:46-49,
комментарий на месте), подъёмов события не осталось: поиск по ASCII-имени в
tools/player_trial и tests/DanceLab.View.Tests даёт подъёмов 0, упоминания только
объявление PreGameChrome.cs:1149 (живёт до задачи z), комментарий окна и держатель поля
в виде. Остальные десять подписок на месте: у их событий остались подъёмы вне
переведённых кнопок (кивки и покачивания HeadAnswer, пункты меню другой задачи).
Объявления событий в PreGameChrome.cs не тронуты (снимает z). Кивки и покачивания
вопросов не тронуты (SceneCheck.cs:280, SceneParams.cs:141, SceneSetup.cs:308, 320, 332,
351, 364).

Читатели-тесты: SceneParamsHeightScreenTests.cs (добавлен ведущим в файлы задачи):
число фактов прежнее, 3; нажатия «Высота сенсора ›» переведены на preGame.OpenHeightBand
(то же действие, которое теперь исполняет таблица) с проверкой наличия кнопки в полосе
(факты HeightSteps_OneCentimetreFromMeasured_ClampedAndCommittedBySave и
HeightSteps_BySensor_ResetsSelection); нажатия «Сохранить» переведены на проверки
HasSceneParamsChoice (false без выбора, true с выбором) и наличия кнопки; счётчик
подъёмов события снят (подъёмов нет); нажатия оставшихся действий («± 1 см», «по сенсору»,
«‹ Диагональ») остались подъёмом Click. Суть проверок сохранена: перестройка полосы,
границы 0,80-2,00 м, строка высоты, сброс «по сенсору», возврат к диагонали.
FlowSceneButtonsTests.cs (7 фактов, число прежнее): факт (д) теперь проверяет, что
«Сохранить» и «Высота сенсора ›» объявляют Press тех же целей без действия жеста, а
полоса высоты осталась действиями. Объявления команд обеих кнопок проверены также там
(чтение FlowDecl.GetKind и GetTarget, как их читает PointerInput).

Новые факты второй правки: ни одного добавлено, число фактов обоих файлов прежнее
(7 и 3), переведены существующие проверки.

Размеры (строки кода без комментариев и пустых строк): PreGameChrome.SceneCheck.cs 223
(была 223), PreGameChrome.SceneParams.cs 477 (была 482 до задачи), PreGameChrome.SceneSetup.cs
393 (была 394), MainWindow.Flow.Scene.cs 108 (норма 200), FlowSceneButtonsTests.cs 172
(новый, первая правка), SceneParamsHeightScreenTests.cs 244 (была 245). Файлы сверх нормы
стали короче.

Проверка копии: bash /c/work/dancelab/.pm/copy_check.sh s49-scene f5d2g2 (финальная,
после обеих правок): сборка exit 0, ошибок 0; Core 978, отказов 0; Capture 93, отказов 0;
Voice 23, отказов 0; View 1243, отказов 0. Промежуточные прогоны первой правки
(copy_check s49-scene f5d2gscene) те же числа по составу: View 1243 = 1236 базовых + 7
фактов FlowSceneButtonsTests, отказов 0.

## Неверно или неточно

- Бриф первой правки ссылался на раздел «Неверно или неточно» отчёта
  knowledge/status/reports/T111f5d2a3-integration.md: такого раздела в отчёте нет (статус
  «в работе», единственный заголовок файла). Заглушки тел сцены найдены по коду
  (MainWindow.Flow.Scene.cs до правки, строки 113-115: три Show того же экрана) и по
  сообщению коммита 6b824c1.
- Снятие подписки SceneParamsSaveRequested падало сборкой: у события не осталось ни
  подъёмов, ни использований, и CS0067 «событие никогда не используется» становится
  ошибкой (TreatWarningsAsErrors в Directory.Build.props), а объявление в
  PreGameChrome.cs:1149 вне файлов задачи и по брифу не трогается. Обход: поле события
  читается из объявляющего класса держателем SceneParamsSaveRequestedKeep
  (PreGameChrome.SceneParams.cs:424, значение свойства никто не читает); снимается в z
  вместе с объявлением. Подписка окна снята.
- В первой правке «Сохранить» и «Высота сенсора ›» оставались действиями: у «Сохранить»
  было побочное условие подъёма, а существующий безоконный тест жмёл обе кнопки подъёмом
  Click, файл теста был тогда вне файлов задачи. Во второй правке тест добавлен в файлы
  задачи ведущим, обе кнопки переведены, история оставлена здесь для сверки.
- Смена поведения в пределах прежнего: команда «Сохранить» доходит до узла всегда, тогда
  как событие поднималось только при выборе; узел читает HasSceneParamsChoice и без
  выбора не сохраняет, фича дополнительно ничего не пишет без выбора. Других смен
  поведения не найдено.

## Пропущено

- Пункты меню сцены (PreGameChrome.Menu.cs:47-49) и подъёмы кивком и покачиванием не
  тронуты по брифу (другая задача и правило о подъёмах вне файлов задачи). Держатель
  поля события и объявление SceneParamsSaveRequested снимаются задачей z.
- Прогон с окном (прегон pregame с журналом) не запускался: в брифе он не указан,
  проверка копии ограничена сборкой и тестами решения.
