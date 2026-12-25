# T111f4k1: клетки-мосты пути входа вдвоём заменяются строками с условиями

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/k1-bridges (ветка k1-bridges)

## Ход работы

- [x] Прочитаны брифы (общий и частный)
- [x] Правки ядра: PlayerFlow.PreGame.Login.cs (клетки вдвоём строки экрана заменены
  StepCell со списками вариантов duoPlayEnter и duoSoloEnter, общими со строкой шага Duo;
  комментарий над строкой экрана поправлен), PlayerFlow.PreGame.cs (метод BridgeCell снят),
  PlayerFlow.PreGame.Record.cs (строка 6: упоминание BridgeCell заменено на «строки с
  условиями, T111f4h, T111f4k1»). Шапка Login.cs (мосты Confirm и Cancel) не тронута (T111f4k2).
- [x] Правки тестов: PlayerFlowTableSnapshot.cs (список PathBridges и struct PathBridge
  сняты, строка Login снимка 227/15 -> 293/37: +66 вариантов и +22 многовариантных ключа,
  по расчёту: строка экрана и 10 шагов-копий дают по +6 вариантов на ключ, шаг Duo не меняется),
  PlayerFlowTableSnapshotTests.cs (факт BridgeCells_MatchSnapshotLists_BothWays переписан в
  LegacyRows_MatchSnapshotList_BothWays, лишний помощник Join по парам снят),
  PlayerFlowPreGameBridgeTests.cs (сняты факты PathBridges_MarkedOneUnconditionalVariantToSameScreen,
  OtherSameScreenCells_NotMarked, WholeTable_MarkedRows_AreBridgesPlusLegacy и поля
  PathBridges/IsListedBridge; добавлены факты (а) LoginRow_DuoPlay_FourGuardedVariants,
  (б) LoginRow_DuoSoloPrefix_FourGuardedVariants, (в) LoginRow_MatchesDuoStepCells_VariantByVariant,
  (г) MarkedRows_OnlyLoginLegacyHeadYesAndNo; факты CameraPick_LeadsToRecord_NotBridge,
  LegacyRows_CarryBridge, OtherPreGameRows_NoBridge остались). Итого в Core: снято 3 факта,
  добавлено 4, ожидается 1087 - 3 + 4 = 1088.
- [x] Прогон copy_check: `bash /c/work/dancelab/.pm/copy_check.sh k1-bridges k1`, сборка и
  тесты без ошибок и предупреждений, четыре строки `Passed!`:
  Core 1088 (2 пропуска), Capture 93, Voice 22 (1 пропуск), View 2225.

## Сделано

- `src/DanceLab.Core/Flow/PlayerFlow.PreGame.Login.cs`: строка экрана Login, клетки
  `Press DuoPlay` и `Press DuoSoloPrefix` заменены с BridgeCell на StepCell со списками
  вариантов; списки вынесены в локальные переменные `duoPlayEnter` (AfterLogin(DuoPlay))
  и `duoSoloEnter` (DuoSoloTutorialDue, DuoSoloSceneCheckNoScreen, DuoSoloSceneCheckWanted,
  без условия) и используются и в строке экрана, и в строке шага Duo (клетки шага не
  дублируются). Комментарий над строкой экрана поправлен: клетки вдвоём ведут строками
  с условиями.
- `src/DanceLab.Core/Flow/PlayerFlow.PreGame.cs`: метод BridgeCell снят (поиск по
  src/tools/tests: кодовых вызовов не осталось, только исторические комментарии).
- `src/DanceLab.Core/Flow/PlayerFlow.PreGame.Record.cs`: строка 6 больше не ссылается
  на BridgeCell: «строка ведёт строками с условиями (T111f4h, T111f4k1)».
- Шапка PlayerFlow.PreGame.Login.cs (мосты Confirm и Cancel) не тронута, их снимает
  T111f4k2; FlowEdge.Bridge, пометка Legacy в помощнике Row и сверка FlowCoordinator
  не тронуты (по брифу).
- Тесты: `tests/DanceLab.Core.Tests/PlayerFlowTableSnapshot.cs`: список PathBridges и
  struct PathBridge сняты, строка снимка Login 227/15 -> 293/37 (+66 вариантов, +22
  многовариантных ключа: строка экрана и 10 шагов-копий, шаг Duo не меняется);
  `PlayerFlowTableSnapshotTests.cs`: факт BridgeCells_MatchSnapshotLists_BothWays
  переписан под Legacy-список как LegacyRows_MatchSnapshotList_BothWays;
  `PlayerFlowPreGameBridgeTests.cs`: сняты 3 факта (PathBridges_Marked…,
  OtherSameScreenCells_NotMarked, WholeTable_MarkedRows_…), добавлены 4 факта (а)-(г).
- Числа тестов: Core до 1087 (2 пропуска), после 1088 (2 пропуска) = 1087 - 3 снятых
  + 4 добавленных; Capture 93, Voice 22 (1 пропуск), View 2225 без изменений.

## Неверно или неточно

- Бриф не упоминал пересчёт чисел Variants в снимке (строка Login): без правки
  227/15 -> 293/37 факт Variants_MatchTable_ByGroupsAndSum падает, так как клетки с
  1 варианта стали 4-вариантными на строке экрана и на 10 шагах-копиях. Правка в
  пределах перечисленного файла, расчёт дельты подтверждён прогоном (1088, 0 отказов).
- У оставшегося факта OtherPreGameRows_NoBridge (не менялся) в комментарии осталась
  ссылка на снятый факт 2: бриф требует оставшиеся верные факты не трогать, логика
  факта верна.

## Пропущено

- нет

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка k1): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2225 без изменений, отказов 0; Core 1088 (1087, снято 3 факта, добавлено 4).
- Дифф ядра прочитан целиком: две клетки-моста заменены клетками шага Duo (списки вариантов общие, порядок вариантов прежний), `BridgeCell` снят, комментарий шапки семейства Login оставлен для следующей задачи.
- Отступление исполнителя принято: пересчитана строка Login снимка таблицы (227 вариантов и 15 многовариантных ключей стали 293 и 37), иначе падал факт сводки снимка.
- Поведение: путь после «Играть вдвоём» и «Войти одному» на строке экрана теперь выбирают условия строки до действия, сверка исхода выполняется; прежде экран решало действие без сверки. Проверяется прогонами с окном (наборы «экраны до игры» и «вдвоём») после слияния.
