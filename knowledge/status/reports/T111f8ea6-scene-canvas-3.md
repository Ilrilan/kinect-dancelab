# T111f8ea6: дробление tools/player_trial/SceneCanvas.cs (шаг 3, обработчики ввода)

Дата: 24.12.2026
Копия: C:/work/dancelab-wt/s33-scenecanvas (ветка s33-scenecanvas)
Исходный файл: tools/player_trial/SceneCanvas.cs, 227 строк кода (заявлено в брифе)

## Ход работы

- Шаг 0: читаю общий и частный брифы, файл отчёта создан.
- Шаг 1: SceneCanvas.cs прочитан целиком (227 строк кода), отчёты первых двух шагов прочитаны.

## Перечень сущностей SceneCanvas.cs (227 строк кода)

| N | Сущность | Члены (строки файла до правки) | LOC кода | Зависимости | Файл, тип |
|---|----------|-------------------------------|----------|-------------|-----------|
| 1 | Ввод вращения аксонометрии | OnKeyDown (256-283), OnMouseLeftButtonDown (285-297), OnMouseMove (299-311), OnMouseLeftButtonUp (313-328), поле axonDragOrigin (58) | 65 | флаг axon, RotateAxon, Focus, CaptureMouse, IsMouseCaptured, ReleaseMouseCapture, e.GetPosition | AxonViewInput.cs, internal sealed class AxonViewInput |
| - | Остаются в SceneCanvas.cs | статические кисти и EmptyUsers, поля сцены и вида (36-55), свойства HintFontSize/LabelFontSize/TrackerId (60-73), конструкторы (75-94), публичные методы SetAxonScene/RotateAxon/AxonViewYawDegrees/AxonViewPitchDegrees/AxonSummary/AxonDrawBounds/AxonLabelsClearOfDrawing/SetFloor/SetUsers (100-171), OnRender (173-204), DrawAxon (211-228), BuildAxonShapes (236-252), тонкие вызовы ввода (4 override) | 196 после правки | - | остаются: привязаны к WPF-рисованию и публичной поверхности |

- Примечание к брифу: «масштаб» аксонометрии в обработчиках ввода отсутствует, вращаются
  только азимут и наклон; масштаб рисунка считается в AxonGeometry.FitToCanvas от габаритов
  фигур и вводом не управляется.
- Контракт для вынесенного типа: вместо интерфейса узкая группа параметров конструктора
  (флаг аксонометрии, делегат RotateAxon, фокус, захват мыши, IsMouseCaptured, снятие
  захвата). Вариант с интерфейсом, реализованным холстом явными членами, дал бы ровно 200
  строк кода в SceneCanvas.cs без запаса; делегаты дают 196 и позволяют тестам без WPF
  (заглушка-записыватель, ни одного DispatcherObject).
- Изменение поведения: нет. e.Handled в тонких вызовах ставится, когда метод AxonViewInput
  вернул true; прежние условия раннего выхода дают false и Handled не трогают.

## Проверка copy_check.sh

- Прогон 1: build exit 1, 4 ошибки CS0119 в AxonViewInput.cs: имя метода Key совпало с типом
  enum System.Windows.Input.Key, в метках case Key.Left компилятор видел метод, а не тип.
  dotnet test --no-build прошёл по устаревшим бинарникам со старым числом View.Tests 1148,
  прогон не в счёт. Метод переименован в KeyDown (новая поверхность вынесенного типа,
  внешних читателей у имени нет), правки в трёх файлах задачи.
- Прогон 2 запущен.

## Размеры (locfile, строк кода)

| файл | до | после |
|------|----|-------|
| tools/player_trial/SceneCanvas.cs | 227 | 196 |
| tools/player_trial/AxonViewInput.cs | - | 89 |
| tests/DanceLab.View.Tests/AxonViewInputTests.cs | - | 93 |

- Остальные файлы шагов 1-2 не менялись (AxonSceneShapes 168, SceneViews 95, SceneTextStack 28).
- Новые тесты: tests/DanceLab.View.Tests/AxonViewInputTests.cs, 6 фактов, без окна и без STA
  (заглушка целей ввода; окно игры и WPF-визуалы не создаются).
- Число тестов View.Tests: до 1148, ожидание после 1154 (+6 новых фактов).

## Проверка copy_check.sh, прогон 2 (итоговый)

- build exit 0, ошибок 0 (grep error: 0), test exit 0. Строки Passed!:
  DanceLab.Core.Tests Passed 948 (Total 950, Skipped 2 прежние),
  DanceLab.Capture.Tests Passed 93 (Total 93),
  DanceLab.Voice.Tests Passed 22 (Total 23, Skipped 1 прежняя),
  DanceLab.View.Tests Passed 1209 (Total 1209, Failed 0).
- Точечный прогон фильтром AxonViewInputTests по собранной DLL: Passed 6, Total 6, все новые
  факты в прогоне. Финальные размеры: SceneCanvas 196, AxonViewInput 89, AxonViewInputTests 93.
- Число тестов View.Tests: 1203 до моих фактов, 1209 после, ровно +6. База 1148 из отчёта
  шага 2 устарела: ветка копии получила слияния других цепочек после шага 2 (Core.Tests
  922 → 948, View.Tests +55), прогон 1 со старым числом шёл по бинарникам сборки
  шага 2 и не в счёт.

## Подтверждено

- Из SceneCanvas.cs вынесен ввод вращения аксонометрии в AxonViewInput.cs (internal sealed,
  namespace PlayerTrial): OnKeyDown, OnMouseLeftButtonDown, OnMouseMove, OnMouseLeftButtonUp
  и поле axonDragOrigin (точка захвата). Код перенесён слово в слово, кроме разрешённых правок
  приватных членов (см. Неверно или неточно).
- В SceneCanvas.cs остались: состояние холста, публичные методы, OnRender, DrawAxon,
  BuildAxonShapes и 4 тонких вызова с установкой e.Handled на обработанном вводе.
- Цели ввода переданы конструктором явными параметрами: флаг аксонометрии, делегат RotateAxon,
  фокус, захват мыши, IsMouseCaptured, снятие захвата. Публичные и внутренние имена и
  сигнатуры SceneCanvas прежние, читатели (окно, фичи, регрессии, снимки) не менялись.
- Размеры: SceneCanvas 227 → 196 (лимит 200 выполнен), AxonViewInput 89, тест 93.
- Тесты: AxonViewInputTests, 6 фактов, без окна и STA; View.Tests 1203 → 1209 ровно +6,
  фильтр 6 из 6 passed. copy_check.sh прогон 2: build exit 0, ошибок 0, все 4 тестовых
  проекта зелёные (числа выше).

## Неверно или неточно

- Прогон 1: build exit 1, 4 ошибки CS0119: имя метода Key совпало с типом enum
  System.Windows.Input.Key, в метках case компилятор видел метод. Метод переименован в
  KeyDown (новое имя на поверхности вынесенного типа, внешних читателей не было),
  тесты прогона 1 шли по старым бинарникам и не в счёт.
- Отступления от переноса слово в слово: e.Handled заменён возвратом bool из методов
  KeyDown/Press/Drag/Release (true обрабатывается тонким вызовом); Focus, CaptureMouse и
  снятие захвата идут через лямбды и делегаты, потому что Focus и CaptureMouse возвращают
  bool и method group к Action не приводится; switch в KeyDown возвращает true вместо break.
- «Поворот и масштаб» из брифа: масштаба в обработчиках ввода нет, вращаются только азимут
  и наклон; масштаб рисунка считает AxonGeometry.FitToCanvas от габаритов фигур, вводом
  не управляется.
- Интерфейс-контракт на холсте не вводился: явная реализация интерфейса дала бы ровно 200
  строк кода в SceneCanvas.cs без запаса, выбран вариант с параметрами конструктора (196).

## Пропущено

- Нет: объём задачи выполнен, все затронутые файлы в пределах лимитов, проверки зелёные.

