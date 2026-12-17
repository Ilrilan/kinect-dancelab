# T107a2 — дефект PickForRight (первый контур)

Дата: 17.12.2026, 22:59-23:04 МСК. Статус: завершено, принято первым контуром в 23:06 (сборка 0/0, тесты 347).

## Задача

`src/DanceLab.Core/Play/PlayerSlots.cs`: `PickForRight` выбирал тело с наименьшим X
среди свободных правее границы (через `IsBefore`), по контракту нужно с наибольшим X
(зеркально `PickForLeft`); комментарий у функции говорил «с наибольшим X», код делал
наоборот. Следствие: третий человек между игроками занимал правое место.

## Что изменено

- `src/DanceLab.Core/Play/PlayerSlots.cs`:
  - `PickForRight` — условие выбора заменено с `IsBefore(body, best)` на новый
    хелпер `IsAfter(body, best)`: берётся тело с наибольшим X среди свободных
    с `X > bound`; при равном X — тело с меньшим `Id`.
  - Новый приватный хелпер `IsAfter` — зеркало `IsBefore` («первый должен попасть
    на правое место: больший X, при равенстве — меньший Id»).
  - `PickForLeft` не менялся: наименьший X, при равенстве — меньший `Id`
    (`IsBefore` остался в употреблении: `PickForLeft` и правило «два ближайших
    по Z» при двух пустых местах). Мёртвого кода нет, публичный API не менялся.

## Новые тесты

`tests/DanceLab.Core.Tests/PlayerSlotsTests.cs`, 6 новых `[Fact]`, ожидания
буквальные:

1. `RightSlotEmpty_TwoFreeBodiesRightOfBound_TakesLargestX` — левое занято телом 1
   (X −0,5), правое пусто; свободные тела 3 (0,2) и 4 (0,6): правое занимает тело 4,
   тело 3 остаётся свободным.
2. `LeftSlotEmpty_TwoFreeBodiesLeftOfBound_TakesSmallestX` — зеркально: правое
   занято телом на 0,5; свободные на −0,2 и −0,6: левое занимает тело на −0,6.
3. `RightSlotEmpty_EqualXFreeBodiesRightOfBound_TakesSmallerId` — равный X (0,3)
   у двух свободных правее границы: берётся тело 3 (меньший Id).
4. `LeftSlotEmpty_EqualXFreeBodiesLeftOfBound_TakesSmallerId` — то же слева
   (равный X −0,3): берётся тело 3.
5. `RightSlotEmpty_OnlyFreeBodyLeftOfLeftPlayer_RightStaysEmpty` — единственное
   свободное тело на −0,9 при левом игроке на −0,5: правое место остаётся пустым
   (время потери сохраняется с первого кадра — 0,0).
6. `BothSlotsEmpty_SingleBodyExactlyAtZero_BothStayEmpty` — тело ровно на X 0:
   оба места пустые (зафиксировано текущее поведение: «левее нуля»/«правее нуля»
   — строгие неравенства).

## Проверки

- `dotnet build-server shutdown` — выполнено.
- `dotnet build DanceLab.sln` — сборка успешна: предупреждений 0, ошибок 0.
- `dotnet test DanceLab.sln` — все проекты прошли, не пройдено 0:
  - DanceLab.Core.Tests — 219 (до правки 213, +6 новых);
  - DanceLab.View.Tests — 76;
  - DanceLab.Capture.Tests — 45;
  - DanceLab.Voice.Tests — 7.
- `git status --short` — ровно три файла: `src/DanceLab.Core/Play/PlayerSlots.cs`,
  `tests/DanceLab.Core.Tests/PlayerSlotsTests.cs`,
  `knowledge/status/reports/T107a2-slots-right.md`.

## Не подтвердил / проблемы

- Не подтверждать нечего: дефект воспроизводился по коду (строка с `IsBefore`
  в `PickForRight`), после правки все новые тесты зелёные, регрессий нет.
  Спеку (`specs/player/trial-duel.md`) не правил, окно и слой вида не трогал,
  git-операций не выполнял.
