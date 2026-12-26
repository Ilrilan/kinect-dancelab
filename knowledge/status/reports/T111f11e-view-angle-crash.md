# T111f11e: падение на голосовом «ракурс N» карточки записи и неточные комментарии

Дата: 2026-12-26

## Сделано

- Авария: `tools/player/MainWindow.Flow.Record.cs`, строка 183 — `Targets.Number(step)`
  заменён на `CameraCodes.CameraNumber(Targets.AfterColon(step))` (цель `Camera:cNN`,
  номер из кода камеры). Инициатор: голосовой «ракурс сзади» давал `FormatException`
  на `c05`.
- Другие новые действия строк 178-184 проверены по билдерам `Targets`
  (Targets.cs, Targets.PreGame.Record.cs): `RecordOpenType(n)` и `Speed(v)` дают
  числовые цели (`Record.OpenType:5`, `Speed:1.5`), `PauseViewsCount(2)` тоже
  числовая; `SpeedDown/Up/Normal` без аргумента. Расхождений, как у «ракурса N»,
  больше нет, дополнительных правок не потребовалось.
- Тест без окна: `tests/DanceLab.View.Tests/FlowPreGameActionsTests.Record.cs` —
  добавлена перегрузка `Execute(FlowActions actions, string target, string action)`
  (старый помощник в общем файле частичного класса не тронут) и факт
  `RecordViewAngle_AndOtherVoiceActions_ExecuteWithTargetArgument`: восемь вызовов
  через реестр, сверка записей заглушки `CardViewAngle:5`, `CardViewAngle:1`,
  `OpenRecordOfType:5`, `SetSpeed:1.5`, `SetViewsCount:2`, `StepSpeed:-1`,
  `StepSpeed:1`, `SetSpeed:1`.
- Комментарии (код не менялся):
  - `tools/player/PreGameChrome.Header.cs`: докстринг `VoiceBoxVisibility` переписан
    по образцу `VoiceButtonVisibility` (прячется только кнопка, блок остаётся).
  - `tests/DanceLab.View.Tests/LayoutBandTests.Helpers.cs`, строка 20 и
    `tests/DanceLab.View.Tests/LayoutFitsScreen.cs`, строка 26: «и кнопки без
    команды» заменено на «и некнопочные элементы с объявленной командой».
  - `tests/DanceLab.View.Tests/FlowSceneButtonsTests.cs`, шапка: оба предложения
    заменены на формулировки брифа (жест-действия и своего обработчика у кнопки
    с командой нет; кнопки полосы высоты объявляют команды с T111f5d2z2).

## Проверка

- `bash /c/work/dancelab/.pm/copy_test.sh f11e f11e1 view Tests`: сборка без
  ошибок и предупреждений (error lines 0), `Passed! - Failed: 0, Passed: 2508,
  Skipped: 0, Total: 2508`.
- `node .pm/locfile.cjs FlowPreGameActionsTests.Record.cs`: 67 строк кода (лимит 200).
- Первая сборка упала (CS0246 `FlowActions`): тип живёт в `DanceLab.Player`,
  добавлен `using DanceLab.Player;` в тестовый файл; после этого всё зелёное.
- `git status --short` (копия `C:/work/dancelab-wt/f11e`, ветка `f11e`), изменённые:
  - tools/player/MainWindow.Flow.Record.cs
  - tests/DanceLab.View.Tests/FlowPreGameActionsTests.Record.cs
  - tests/DanceLab.View.Tests/FlowSceneButtonsTests.cs
  - tests/DanceLab.View.Tests/LayoutBandTests.Helpers.cs
  - tests/DanceLab.View.Tests/LayoutFitsScreen.cs
  - tools/player/PreGameChrome.Header.cs
  - knowledge/status/reports/T111f11e-view-angle-crash.md (новый)

## Неверно или неточно

Не обнаружено; всё из брифа подтвердилось.

## Пропущено

Ничего: пункты 1-3 брифа выполнены полностью, окно игры не запускалось, коммитов
нет.

## Первый контур (ведущий, 26.12.2026 08:51)

Дифф прочитан целиком, шесть файлов: строка 183 `MainWindow.Flow.Record.cs` берёт номер положения из кода камеры помощником `CameraCodes.CameraNumber` (та же строка, тот же вызов узла `CardViewAngle`); новый факт исполняет через настоящий реестр восемь голосовых целей карточки записи и сверяет записи заглушки (на прежней строке 183 факт падал бы с тем же `FormatException`, что и прогон 176); три неточных комментария переписаны по брифу. Прогон всех тестов окна исполнителем: 2508 из 2508, сборка без предупреждений. Замечаний нет.

Причина аварии для записи: действие `Record.ViewAngle` читало аргумент как целое число (`Targets.Number`), а цель строки имеет вид `Camera:c05`; проверки задачи b проверяли наличие регистрации, а не исполнение действия с настоящей целью. Исполнитель: 24 вызова, около 4 минут.
