# T111f8sl28: разбор tools/player_trial/PreGameChrome.SceneParams.cs на сущности

- Дата: 2026-12-25
- Статус: задача выполнена 25.12.2026
- Копия репозитория: C:/work/dancelab-wt/sl28-pgsceneparams

## План

1. Прочитать общий бриф `.pm/briefs/task-split-common.md` и частный бриф `.pm/briefs/split/T111f8sl28.md`.
2. Выполнить задачу по брифам в копии репозитория.
3. Отчёт в этом файле, финальный отчёт в чат.

## Прогресс

- 2026-12-25: файл статуса создан, читаю брифы.
- 2026-12-25: брифы прочитаны, исходник прочитан целиком (338 строк кода), отчёт sl22 изучен.
  Выясняю использование членов файла за его пределами и занятость имён новых типов.
- 2026-12-25: факты по использованию собраны: ApplySceneFieldColumns зовут SceneCheck (226) и
  PreGameChrome.cs (1303, 1304); StepOfDiagonal зовёт SceneSetup (252); FitSceneParamsFonts зовёт
  PreGameChrome.cs (1347); поля sceneParamsFontPx и sceneParamsEmptyText пишет PreGameChrome.cs
  (1309, 1348-1350); internal-команды и SetMeasuredSensorHeight зовут MainWindow.Flow.Scene.cs,
  SceneCheckFeature и тесты. Остальные члены используются только в самом файле.
- 2026-12-25: вынесены четыре сущности (код слово в слово, обёртки с прежними именами):
  SceneFieldColumns (Apply), SensorHeightRowTexts (RowTexts, BySensorHighlighted),
  SceneParamsKnown (HasData), SceneParamsTableContent (Build, BuildBlock). Написаны 4 файла
  тестов (3+7+4+5 фактов). Прогоняю dead_fwd2 и замер размеров.
- 2026-12-25: copy_check зелёный после трёх исправлений (см. «Неверно или неточно»), задача выполнена.

## Перечень сущностей (остаток после T111f8sl22, по порядку файла)

| Часть исходника (строки до правки) | Обязанность | LOC | Зависимости | Решение |
|---|---|---|---|---|
| ApplySceneFieldColumns (60-86) | колонки поля сцены в рамке по слотам StripMath | ~18 | StripMath, root, LayoutHeight | ВЫНЕСЕНО: SceneFieldColumns.Apply; обёртка осталась: зовут SceneCheck (226) и PreGameChrome.cs (1303, 1304) |
| RebuildSceneParams (93-169) | сборка экрана параметров сцены | ~70 | 13 членов состояния окна, SetBand, SetStatusLine, SceneSetupRequested, contentPanel | остаётся: оркестратор, не узкая поверхность; хвост постройки таблицы ВЫНЕСЕН в SceneParamsTableContent.Build |
| BuildSceneParamsBand (210-248) | обвязка полосы: поиск кнопок, подсветка | ~33 | SetBand, FindBandButton, поля, DiagonalSteps | остаётся: список кнопок уже вынесен (SceneParamsBandItems, sl22); осталось присоединение к окну |
| Шаги высоты сенсора: StepSensorHeight, SetMeasuredSensorHeight, ApplyHeightHighlight, RenderSensorHeightRow (252-308) | выбор высоты и тексты строки | ~30 | поля, SceneParamStepMath, WPF TextBlock | чистая часть ВЫНЕСЕНА: SensorHeightRowTexts; состояние и запись в WPF остались обёртками |
| SceneKnown (311-319) | есть ли данные сцены | ~9 | sceneData | ВЫНЕСЕНО: SceneParamsKnown.HasData; обёртка осталась |
| Шаги диагонали: StepOfDiagonal, ApplyDiagonalHighlight, SelectDiagonalStep (321-342) | выбор ступени диагонали и подсветка | ~13 | поля, TargetButtons | остаётся: чистый расчёт уже в SceneParamStepMath (sl22); осталось состояние и отметка кнопок; StepOfDiagonal зовёт SceneSetup (252) |
| internal-команды и HasSceneParamsChoice (346-383) | цели таблицы переходов | ~35 | поля | остаётся: имена и сигнатуры закреплены брифом |
| SceneParamRows, PointM, SceneParamsBlockWidth, FitSceneParamsFonts (386-468) | тонкие обёртки над вынесенным (sl22) | ~14 | SceneParamRowTexts, SceneParamsFontFit, root, ApplyTableFonts | остаётся: прежние имена и сигнатуры; FitSceneParamsFonts зовёт PreGameChrome.cs (1347) |
| BuildSceneParamsBlock (400-445) | WPF-блок таблицы + текст регрессии | ~42 | GameStyle, WPF, SensorHeightRowName | ВЫНЕСЕНО: SceneParamsTableContent (Build + BuildBlock); приватный метод удалён, звали только в файле |
| Блок полей после T111f8pg (470-491) | состояние экрана | ~15 | - | не трогается по брифу; sceneParamsFontPx и sceneParamsEmptyText пишет PreGameChrome.cs (1309, 1348-1350), sceneParamsTable читают PreGameChrome.cs, Navigation, ScreenPanelsVisibility |

## Сделано

Вынесены первые четыре изолированные сущности по порядку файла (лимит четырёх типов соблюдён),
код перенесён слово в слово; менялись только обращения к членам (параметры методов), строки
using и шапки новых файлов. Публичные и внутренние имена и сигнатуры PreGameChrome не менялись.

| Новый файл | Тип | Обязанность | Методы | LOC |
|---|---|---|---|---|
| tools/player_trial/SceneFieldColumns.cs | internal static class SceneFieldColumns | колонки поля экрана сцены в рамке по слотам ряда содержания StripMath | Apply | 33 |
| tools/player_trial/SensorHeightRowTexts.cs | internal static class SensorHeightRowTexts | тексты строки высоты сенсора («внесено руками»/«измерено») и признак подсветки «по сенсору» | RowTexts, BySensorHighlighted | 32 |
| tools/player_trial/SceneParamsKnown.cs | internal static class SceneParamsKnown | есть ли у сцены хоть одно измеренное или внесённое значение | HasData | 19 |
| tools/player_trial/SceneParamsTableContent.cs | internal static class SceneParamsTableContent | текст таблицы для регрессии, два блока по семь строк, ссылки на ячейки строки высоты сенсора | Build, BuildBlock | 75 |

Таблица размеров (строки кода, счётчиком проекта):

| Файл | До | После |
|---|---|---|
| tools/player_trial/PreGameChrome.SceneParams.cs | 338 | 247 |
| tools/player_trial/SceneFieldColumns.cs | - | 33 |
| tools/player_trial/SensorHeightRowTexts.cs | - | 32 |
| tools/player_trial/SceneParamsKnown.cs | - | 19 |
| tools/player_trial/SceneParamsTableContent.cs | - | 75 |
| tests/DanceLab.View.Tests/SceneFieldColumnsTests.cs | - | 56 |
| tests/DanceLab.View.Tests/SensorHeightRowTextsTests.cs | - | 59 |
| tests/DanceLab.View.Tests/SceneParamsKnownTests.cs | - | 36 |
| tests/DanceLab.View.Tests/SceneParamsTableContentTests.cs | - | 89 |

Новые тесты (xunit, без окна; WPF-часть через StaRunner): 3 + 7 + 4 + 5 = 19 фактов.
Прежние тесты не менялись. dead_fwd2 после выноса: classes 282; unused forwarders 0: 
пустых пересылок нет, удалять нечего.

Проверка copy_check (финальный прогон): build exit 0, test exit 0:

- `Passed!  - Failed:     0, Passed:  2019, Skipped:     0, Total:  2019 - DanceLab.View.Tests.dll (net48)`
- `Passed!  - Failed:     0, Passed:  1075, Skipped:     2, Total:  1077 - DanceLab.Core.Tests.dll (net48)`
- `Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93 - DanceLab.Capture.Tests.dll (net48)`
- `Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23 - DanceLab.Voice.Tests.dll (net48)`

Число тестов DanceLab.View.Tests: в копии до моих правок было 2000 (все правки в копии мои,
значит 2019 минус 19 новых фактов), стало 2019, дельта ровно 19. Для сравнения: sl22
фиксировал 1804 на своей копии, главная ушла вперёд с тех пор. В остальных проектах
мои правки тестов не затрагивали.

Исходный файл остался 247 строк кода (выше 200). Ответ на «необходимо ли?»: остаток не
выносится чистым переносом как изолированные сущности: RebuildSceneParams (~45): оркестратор
над 13 членами состояния окна плюс SetBand/SetStatusLine/SceneSetupRequested/contentPanel;
BuildSceneParamsBand (~33): обвязка полосы (SetBand, FindBandButton, поля); регрессионные
свойства и internal-команды (~47) закреплены брифом; тонкие обёртки и поля (~50) нужны другим
частям класса (SceneCheck, SceneSetup, PreGameChrome.cs, Navigation, ScreenPanelsVisibility).
Их вынос требует держателя состояния с ~15 зависимостями: это решение следующего шага цепочки,
перечень в таблице сущностей выше.

## Неверно или неточно

Четыре прогона copy_check, первые три с ошибками сборки, все в моих новых файлах:

1. CS0246 SceneSettings в SceneParamsKnown.cs: тип в DanceLab.Core.Scene
   (src/DanceLab.Core/Scene/SceneSettings.cs), а не в DanceLab.Core.Settings; using заменён
   в сущности и в тесте.
2. CS0103 StripMath в SceneFieldColumns.cs и в тестах: тип в DanceLab.Core.Gestures;
   using добавлен в сущность и в тест.
3. CS1503 в тесте (string.Split со строкой без перегрузки на net48) и xUnit2013
   (Assert.Equal(1, …Count) заменён на Assert.Single).

Четвёртый прогон полностью зелёный. Бюджет: около 33 вызовов инструментов, в пределах 70.

## Пропущено

Нет: четыре сущности вынесены, 19 фактов добавлены, сборка без ошибок и предупреждений,
все тесты зелёные. Остаток 247 строк кода описан таблицей сущностей для следующего шага
цепочки; кандидаты следующего шага: держатель состояния экрана (RebuildSceneParams +
BuildSceneParamsBand + ветка пустой сцены) или дальнейший разбор подсветки диагонали.

## Итог ведущего (первый контур)

Перенос подтверждён сверкой строк: из 466 непустых строк старого файла не найдено дословно 45, все объяснены: расчёт колонок поля, тексты строки высоты сенсора, признак данных сцены и постройка таблицы ушли параметрами в четыре новых класса (тела слово в слово, чтение полей класса заменено аргументами), два комментария в шапке дополнены. Порядок построения таблицы тот же: текст строки состояния, левый блок в колонку 0, правый в колонку 2; ссылка на тексты строки высоты берётся из того блока, где строка найдена. Поверхность класса прежняя. Числа тестов в копии: Core 1075 (2 пропуска), View 2019 (рост на 19: 3, 7, 4 и 5 фактов), Capture 93, Voice 22 (1 пропуск), отказов 0. Пустых пересылок нет. Остаток 247 строк кода (перестройка экрана, полоса, свойства регрессий, обёртки полей) описан в отчёте; добирается видами-частями.

Расход: один исполнитель, 47 вызовов, около 2,48 миллиона токенов, 30 минут.
