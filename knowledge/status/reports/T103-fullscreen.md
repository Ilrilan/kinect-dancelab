# T103 — полный экран игрового режима

статус: завершено

Бриф: `C:\Users\ilril\AppData\Local\Temp\pg_longdance\t103_brief.md`
Спека: `specs/player/trial-fullscreen.md` (S1-S4, Контракт)
Файлы задачи: `tools/player_trial/MainWindow.cs`, `tools/player_trial/Program.cs`

## Ход работы

- (старт) Читаю спеку и исходный код, правки не начаты.
- Правки внесены (пункты 1-5 брифа):
  - `MainWindow.cs`: поля normalMaxWidth/normalMaxHeight, запоминание MaxWidth/MaxHeight в конструкторе,
    метод ApplyFullScreen(bool), F11 в PreviewKeyDown, полный экран в ApplyStartup (обычный запуск игры
    и --fullscreen перед обоими ShotIfRequested), две проверки F11 в RunPreGameRegression (раздел 8).
  - `Program.cs`: свойство Options.FullScreen, разбор --fullscreen, копия в WithSeq.
- `dotnet build DanceLab.sln`: 0 ошибок, 0 предупреждений.
- `dotnet test DanceLab.sln`: Voice 7, Core 151, View 56, Capture 45 — все проходят, 0 не пройдено.
- Регрессия pregame: 83 ASSERT PASS, 0 FAIL, RESULT: PASS; обе новые проверки F11 прошли
  (после первого F11 style=None/NoResize/Maximized; после второго SingleBorderWindow/CanResize/Normal,
  ширина содержимого 1265.3 против 1265.3).
- Регрессия catalog: 11 ASSERT PASS, 0 FAIL, RESULT: PASS.
- Регрессия ui: 30 ASSERT PASS, 0 FAIL, RESULT: PASS.
- Снимки сделаны (содержимое не читал, по брифу): data/preview/pre-game/fullscreen-library.png (125 КБ),
  data/preview/pre-game/fullscreen-game.png (345 КБ), код возврата обоих запусков 0.
- git status: изменены только разрешённые файлы MainWindow.cs и Program.cs.

## Итог

Всё по пунктам 1-6 брифа подтверждено, «не подтвердил» нет. Изменённые файлы:
`tools/player_trial/MainWindow.cs`, `tools/player_trial/Program.cs`. Статус файла спеки
`specs/player/trial-fullscreen.md` не менял (файлы спек править запрещено брифом).
