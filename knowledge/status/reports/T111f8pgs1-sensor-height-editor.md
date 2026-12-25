# T111f8pgs1: вынос высоты сенсора из PreGameChrome.SceneParams.cs в SensorHeightEditor

Дата: 25.12.2026
Статус: готово, полная проверка копии зелёная.

## Сделано

Новый тип: `internal sealed class SensorHeightEditor` в `tools/player_trial/SensorHeightEditor.cs`
(99 код-строк); в классе `PreGameChrome` ленивый экземпляр
`private SensorHeightEditor sensorHeight => sensorHeightField ??= new SensorHeightEditor(
() => sceneData, () => selectedDiagonal, BuildSceneParamsBand, FindBandButton)` и поле
`sensorHeightField`. Тела перенесены слово в слово; в телах изменены только обращения к
членам: данные сцены приходят `Func<SceneSettings>` (ссылку меняет `SetScene` в другой
части), диагональ для `HasSceneParamsChoice`: `Func<double?>`, операции полосы: 
`Action BuildSceneParamsBand` и `Func<string, Button?> FindBandButton`. Способ выбран:
делегаты, а не интерфейс-поверхность, потому что группа не пишет ни одного оставшегося
в классе поля (все семь полей группы уехали вместе с ней); writes наоборот идут из класса
в тип, и их закрыли короткие свойства-переходники с прежними именами (интерфейс добавил
бы тип и явную реализацию, не убирая эти свойства). Конструктор класса не тронут;
`HeadAnswer = (null, null);` в `RebuildSceneParams` не тронута; другие части
`PreGameChrome.*.cs` не правлены.

Таблица членов (все объявлены в `tools/player_trial/PreGameChrome.SceneParams.cs`,
строки по версии до задачи):

| Член | Было | Кто читает/пишет вне группы | Что стало |
|---|---|---|---|
| `selectedSensorHeight` | поле :145 | пишет `RebuildSceneParams` (сброс) | уехал полем типа; в классе свойство-переходник `private double? … { set }` |
| `selectedHeightBySensor` | поле :148 | пишет `RebuildSceneParams` (сброс) | уехал; переходник `private bool … { set }` |
| `sceneParamsHeightBand` | поле :151 | пишет/читает `RebuildSceneParams`, читает `BuildSceneParamsBand` | уехал; переходник `private bool … { get; set }` |
| `measuredSensorHeightM` | поле :164 | читает `SceneParamRows` | уехал; переходник `private double … => …` (get) |
| `heightButtonTitles` | поле :167 | чистит/пишет `BuildSceneParamsBand`, чистит `RebuildSceneParams` | уехал; переходник `private List<string> … => …` (get) |
| `sensorHeightValueText` | поле :171 | пишет `RebuildSceneParams` (сброс и из контента) | уехал; переходник `private TextBlock? … { set }` |
| `sensorHeightMarkText` | поле :173 | пишет `RebuildSceneParams` | уехал; переходник `private TextBlock? … { set }` |
| `StepSensorHeight` | private :222 | зовут только `StepSensorHeightDown/Up` внутри группы | уехал целиком, переходник не нужен |
| `SetMeasuredSensorHeight` | public :233 | `SceneCheckFeature.cs:105,133` (через `ISceneCheckView`) | уехал; переходник `public void` с прежней сигнатурой |
| `ApplyHeightHighlight` | private :240 | зовёт `BuildSceneParamsBand` (остался в классе) | уехал; переходник `private void` |
| `RenderSensorHeightRow` | private :253 | внешних зовущих нет | уехал целиком |
| `OpenHeightBand` | internal :302 | `MainWindow.Flow.Scene.cs:252`, тесты | уехал; переходник `internal void` |
| `StepSensorHeightDown` | internal :309 | `MainWindow.Flow.Scene.cs:188,253` | уехал; переходник `internal void` |
| `StepSensorHeightUp` | internal :315 | `MainWindow.Flow.Scene.cs:189,254` | уехал; переходник `internal void` |
| `SelectHeightBySensor` | internal :321 | `MainWindow.Flow.Scene.cs:190,255` | уехал; переходник `internal void` |
| `ShowDiagonalBand` | internal :330 | `MainWindow.Flow.Scene.cs:191,256` | уехал; переходник `internal void` |
| `HeightBandOpen` | internal :160 | `MainWindow.Flow.Scene.cs:123` | уехал; переходник `internal bool` |
| `HasSceneParamsChoice` | internal :338 | `MainWindow.Flow.Scene.cs:237` | уехал; переходник `internal bool` |
| `SelectedSensorHeightStep` | public :47 | `SceneCheckFeature.cs:129`, тесты | уехал; переходник `public double?` |
| `SelectedSensorHeightBySensor` | public :49 | `SceneCheckFeature.cs:129`, тесты | уехал; переходник `public bool` |
| `HeightButtonTitles` | public :52 | тесты `SceneParamsHeightScreenTests` | уехал; переходник `public IReadOnlyList<string>` |

Снятые мёртвые члены: обёртка `PointM` (private static, :347): по `grep -rn -w "PointM"
tools tests --include=*.cs` читателей нет (только `SceneParamRowTexts.PointM` и его
тесты); объявление `SceneParamRowTexts.PointM` не тронуто. Других закрытых членов без
читателей после выноса не осталось (каждый переходник проверен поиском; сканер
dead_fwd2 против базы до задачи не добавил ни одной строки).

Рефлексия: `grep -rn "GetField(\"<имя>\")"` по всем семи именам полей в `tests tools`: 
совпадений нет; чужие тестовые файлы не правились.

Размеры: `PreGameChrome.SceneParams.cs` до 247 код-строк, после 189 (лимит 200);
новый тип 99 код-строк; тесты 98 код-строк.

Тесты: `tests/DanceLab.View.Tests/SensorHeightEditorTests.cs`, 6 фактов (выбор вручную;
«по сенсору» снимает внесённую ступень и обратно; границы 0,80-2,00 м при 150 шагах
вверх и вниз; измеренная высота переписывает строку: «1.05 м»/«измерено» и прочерк без
измерения; открытие/закрытие полосы ставят флаг и перестраивают полосу держателя;
`HasSceneParamsChoice` ложно, пока не выбраны диагональ и высота). STA (`StaRunner`)
только в факте с `TextBlock`.

Числа тестов: View до 2290 (вычислено: после 2296 минус 6 новых фактов), после 2296,
рост ровно на число новых фактов; Core 1088 (2 пропуска), Capture 93, Voice 22
(1 пропуск): совпало с ожиданиями брифа.

Строки `Passed!` проверки (`bash /c/work/dancelab/.pm/copy_check.sh pgs1-sensor pgs1`,
build exit 0, test exit 0):

- `Passed!  - Failed: 0, Passed: 22, Skipped: 1, Total: 23 - DanceLab.Voice.Tests.dll`
- `Passed!  - Failed: 0, Passed: 1088, Skipped: 2, Total: 1090 - DanceLab.Core.Tests.dll`
- `Passed!  - Failed: 0, Passed: 93, Skipped: 0, Total: 93 - DanceLab.Capture.Tests.dll`
- `Passed!  - Failed: 0, Passed: 2296, Skipped: 0, Total: 2296 - DanceLab.View.Tests.dll`

## Неверно или неточно

- Первая сборка копии упала (CS0246: `SceneSettings` not found): в новом файле и тестах
  указал `using DanceLab.Core.Settings`, а `SceneSettings` живёт в `DanceLab.Core.Scene`;
  исправлено usings, повторный полный прогон зелёный.
- При правках случайно вставил вторую копию обёртки `PointM` вместо её удаления;
  заметил сразу, обе копии убраны одним исправлением (в финальном файле обёртки нет).
- Часть после задачи 189 код-строк, а не ожидаемые брифом ~180; в лимит 200 уложился.
- Аксессоры свойств-переходников пришлось сжать в однострочники (первоначально 205
  код-строк), чтобы соблюсти лимит 200; стиль однострочных аксессоров в классе редкий.

## Пропущено

нет.

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка pgs1): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2296 (2290 и 6 новых фактов), отказов 0.
- `SensorHeightEditor.cs` прочитан целиком, добавленные строки диффа `PreGameChrome.SceneParams.cs` прочитаны: тела группы перенесены слово в слово; класс держит ленивый экземпляр, переходники методов и свойств-переходники полей с прежними именами и доступностью (сеттеры там, где поле пишет код класса).
- Выбор исполнителя принят: четыре замыкания вместо поверхности-интерфейса (группа не пишет ни одного поля, оставшегося в классе).
- Строка `HeadAnswer = (null, null);` в `RebuildSceneParams` не тронута, как требовал бриф: её снимает задача T111f4k3a.
- Мёртвая обёртка `PointM` снята: читателей нет.
- Размеры: `PreGameChrome.SceneParams.cs` 247 → 189 (минус 58), `SensorHeightEditor.cs` 99. Часть в норме.
- Расход: 39 вызовов, около 1,40 миллиона токенов (первый прогон падал на неверной директиве using, второй зелёный).
