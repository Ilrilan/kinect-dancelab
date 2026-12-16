# T104 — стороны призрака цветом

статус: начато

Задача: спека `specs/player/trial-ghost-sides.md`, файл `tools/player_trial/GhostCanvas.cs`.
Цвета сторон капсул по Контракту спеки, центр эталона → фиолетовый, проверки и снимки по брифу.

## Ход

- Базовый прогон pregame до правок: 83 ASSERT PASS, 0 FAIL, `RESULT: PASS` (последний запуск в `data/preview/trial-regress-pregame.log`).
- Правки в GhostCanvas.cs: ReferenceColor → #B39DDB; GhostSkin дополнен вложенной SideSkin (перед/зад/ободок стороны) Left/Right; эталон — лево #64B5F6/#2B4C78, право #FFC85C/#5C4722, купол #7E6BB5, козырёк #9575CD; пользователь — лево #7CC0F4, зад и ободок прежние; Capsule берёт сторону по чётности индекса; комментарии обновлены со ссылкой на спеку.

## Итог

- Изменённые файлы: `tools/player_trial/GhostCanvas.cs` (только он из кода), `knowledge/status/reports/T104-ghost-sides.md` (статус). MainWindow.cs и Program.cs были изменены до начала задачи (другие задачи, не тронуты мной).
- Сборка: `dotnet build DanceLab.sln` — 0 ошибок, 0 предупреждений.
- Тесты `dotnet test DanceLab.sln`: Voice 7, Core 151, View 56, Capture 45 — все прошли, 0 не пройдено.
- Регрессии после правок: pregame 83 ASSERT PASS, 0 FAIL, `RESULT: PASS` (совпало с базой до правок); ui 30 ASSERT PASS, 0 FAIL; catalog 11 ASSERT PASS, 0 FAIL.
- Снимки сняты (не читались, по брифу): data/preview/pre-game/ghost-front.png (c05), ghost-side.png (c03), ghost-back.png (c01), ghost-record.png (record, gLO_sFM_cAll_d15_mLO1_ch16).
- Не подтвердил: ничего; все пункты брифа выполнены.
- Оценка того, что покажут окна, сделана по коду: у эталона капсулы лево — перед #64B5F6, зад/ободок #2B4C78, право — #FFC85C/#5C4722; центр (голова, торс, позвоночник, стрелка) #B39DDB, купол #7E6BB5, козырёк #9575CD, панели торса прежние #FFC85C/#22344A. У пользователя лево — перед #7CC0F4 при непрозрачности 0.75 поверх краски отклонений, право #FFB74D; зад #37474F и ободок #E0E0E0 без цвета стороны; купол/козырёк прежние.

статус: выполнено
