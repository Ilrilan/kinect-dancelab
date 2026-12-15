# T70: запуск из карточки, ступени окна, «К трекам», регрессия pregame (S66, S69)

- [x] A. GameChrome.BackClick
- [x] B. LoadRecord и ApplyStartup
- [x] C. StartFromCard, BackToLibrary, ступени
- [x] D. UpdateLive без записи
- [x] E. RunPreGameRegression
- [x] F. Program.cs
- [x] G. сборка и тесты (0 warn/0 err; View 56/56, Core 118/118)
- [x] H. прогоны регрессий (pregame PASS, ui PASS, media PASS)
- [x] I. снимки (game-start 1265x714, play-pause 1265x714, debug 1265x714)

Примечание: `ProfileStore` из брифа (S68) в кодовой базе не существует — в `ApplyStartup`
оставлено прежнее `DemoProfiles.Build(withDemo: true, demoCurrent: true)` для всех состояний
`library`/`record`.
