# T111f8aj (s3): водители снимков настройки сцены → SceneSetupDriver (шаг С-3)

Статус: завершено, сборка и тесты зелёные.

- Копия: `C:\work\dancelab-wt\s3`, ветка s3, HEAD c1cca35 (подтверждён).
- Задание: `.pm/task.md`.

## Сделано по разделам

1. Новый `tools/player_trial/SceneSetup/ISceneSetupDriverHost.cs` — 10 членов из брифа
   дословно; using-и подтверждены по фиче (`System.Collections.Generic`,
   `System.Windows.Controls`, `DanceLab.Core.Reconstruction`, `DanceLab.Core.Scene`;
   SceneSetupStage/SceneSetupPlace — в namespace PlayerTrial, using не нужен). 20 строк кода.
2. Новый `tools/player_trial/Regression/SceneSetupDriver.cs` — internal static, 4 метода
   (DrivePass, DemoShiftM, DrivePlaceWait, DriveLowShot), тела по таблице замен,
   XML-комментарии дословно. 65 строк кода.
3. `Features/SceneSetupFeature.cs`: сняты 4 метода с XML-комментариями (86 исходных строк,
   80 строк кода); класс объявлен `: ISceneSetupActions, ISceneSetupDriverHost`; после блока
   ISceneSetupActions добавлены 10 явных реализаций (текст из брифа). Строки кода 551 → 503
   (ожидание «около 500» — сошлось).
4. `MainWindow.SceneSetup.cs`: обе пересылки заменены по брифу (DemoShiftM и DriveLowShot с
   `sceneSetupFeature` как владельцем). Прочие строки файла не тронуты.
5. Тесты: новый `tests/DanceLab.View.Tests/SceneSetupDriverTests.cs` — FakeDriverHost,
   5 фактов (DemoShiftM ±0,60/0; DrivePlaceWait вне шага места — 0 тиков и позы нет; на шаге
   места — поза и ровно 33 тика; DrivePass вне Points — 0 тиков; DrivePass на Points с одной
   целью — 181 тик, поза ставилась и снята, в конце null). 98 строк кода (лимит 150).
   Факты с настоящим Grid обёрнуты в `StaRunner.Run` (конвенция проекта, WPF требует STA —
   первый прогон без обёртки дал 4 падения «Вызывающим потоком должен быть STA»).
   `SceneSetupFeatureTests.cs`: 3 вызова `feature.SceneSetupDemoShiftM(...)` →
   `SceneSetupDriver.DemoShiftM(...)`, утверждения не менялись (501 → 501 строк кода).

## Проверки

- Скрипт сверки переноса (`.pm/check.cjs`, тела снятых методов против драйвера):
  снято 80 — дословно 50 — после замен 26 — не найдено 4.
  «Не найдено» — только четыре строки подписей: у всех четырёх сменились видимость
  (internal → public static) и параметры (у трёх добавлен `ISceneSetupDriverHost o`,
  у DriveSceneSetupPass ещё и первый параметр). Брифе́вское ожидание «не найдено 0, кроме
  подписи DriveSceneSetupPass» не выполняется для остальных трёх подписей по той же причине
  (раздел 2 брифа сам задаёт новые подписи); тела сошлись полностью.
- Кодировки: все 6 новых/изменённых файлов — CRLF без одиночных LF, UTF-8 без BOM,
  перевод строки в конце.
- Пункт брифа 3.4 (пересылки без читателей): после снятия методов мёртвых пересылок нет —
  `shell` в фиче читается единственным местом: явной реализацией
  `ISceneSetupDriverHost.Shell` (по брифу не снимать); остальные пересылки читают методы
  тика и шагов, не тронутые С-3.
- Shell делит на ширину? Нет: тела делят только на `GestureDemo.Scene.WidthM` (константа) и
  на 2; `ActualWidth`/`ActualHeight` только умножаются — настоящий Grid с нулевыми размерами
  в фактах безопасен.

## Числа сборки и тестов

- До: сборка решения — ошибок 0, предупреждений 0; View 793 passed / 0 failed;
  Core 592 passed / 0 failed (2 skipped). Тест-проекты собираются отдельно от решения
  (в `bin` после `dotnet build DanceLab.sln` их DLL не было) — собраны явно, тоже 0/0.
- После: сборка решения — ошибок 0, предупреждений 0 (финальный прогон после всех правок);
  тест-проекты View и Core — сборка 0/0; View 798 passed / 0 failed (793 + 5 новых фактов);
  Core 592 passed / 0 failed (2 skipped) — как до правок.
- Строки кода (метрика С-2: непустые строки без строк-комментариев):
  `SceneSetupFeature.cs` 551 → 503 (ожидалось «около 500»), `SceneSetupDriver.cs` 65,
  `ISceneSetupDriverHost.cs` 20, `SceneSetupDriverTests.cs` 98 (лимит 150),
  `SceneSetupFeatureTests.cs` 501 → 501. Снято исходных строк фичи: 86.

## Не подтвердил / проблемы

- Метрика брифа «строки кода» уточнена по коммиту С-2 (c1cca35): непустые строки без
  строк-комментариев (`//`). Формула сошлась на четырёх файлах С-2 (551/42/54/45).
- Ожидание сверки «не найдено 0, кроме подписи DriveSceneSetupPass» не подтвердилось:
  не найдено все 4 подписи (видимость и параметры по разделу 2 брифа); тела — 0 потерь.
- `dotnet test --no-build` после сборки решения падал («test source file ... not found»):
  DLL тест-проектов не собираются `dotnet build DanceLab.sln` (проекты в sln есть);
  тест-проекты собирались явно перед прогоном. Не разобрался, почему sln их не строит —
  вне задачи, поведение существующее.
- Замечание (вне границ брифа, не менялось): шапка `SceneSetupFeatureTests.cs` (строки
  8-9) всё ещё говорит, что драйверы снимков «без окна не проверяются» — после С-3 они
  проверяются в `SceneSetupDriverTests.cs`. Бриф ограничил правки файла вызовами,
  комментарий оставлен как есть.
