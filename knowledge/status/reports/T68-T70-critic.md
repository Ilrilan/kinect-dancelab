# Критик: T68-T70 (библиотека, карточка записи, запуск из карточки)

- [x] 1. PreGameChrome: enum, Root, события, методы — PreGameChrome.cs:19-25 enum; Root:163; события 83-95; методы 166,203,213,276,222,288,234; лишних членов нет
- [x] 2. FilterRecords — PreGameChrome.cs:288-307, порядок каталога сохранён, фильтр 298
- [x] 3. PickPose — PreGameChrome.cs:234-258, порог 7 костей 237, смещения 0.1..5.0 вперёд потом назад 242-255, null 257
- [x] 4. Звёзды и столбики — PreGameChrome.cs:409,620 (Difficulty(Default)); 435-441 порядок темп/низкие/повороты/руки; 509 `reference > 0 ? Min(1, v/ref) : 1`; 449-457 прочерки
- [x] 5. DemoProfiles.Build — DemoProfiles.cs:30,37-39 значения и withDemo/demoCurrent
- [x] 6. GhostCanvas — дифф: ShowFloor=true и if(ShowFloor) DrawFloor; SetStaticView через RootOf, framed=true, UpdateCameraTarget, InvalidateVisual; ReferencePoseHeightM/WidthM; цель камеры TargetXm/Zm (SceneFollower.cs:180-182)
- [x] 7. GameChrome — дифф: event BackClick; MakeSecondaryButton("К трекам", 130) в rightStack между scorePlate и debugButton; больше ничего
- [x] 8. MainWindow ступени — дифф: enum Stage { PreGame, Play }; stage; ShowPreGame ставит stage; ApplyStage; SetUiMode: не игра — скрыть без смены ступени, игра — ApplyStage
- [x] 9. LoadRecord — дифф: полный сброс (media.Close … game.HideAllOverlays), загрузка по seq, в конце RestartFromZero() и UpdatePlayButton()
- [x] 10. ApplyStartup — дифф: playDirectly = Tour || (Regress!=null && !="pregame") || (GameState!=null && не library/record); ветка PreGame грузит каталог и демо-хранилище; pregame-регрессия; иначе LoadRecord(opts.Seq)
- [x] 11. StartFromCard/BackToLibrary/OpenRecord — дифф: WithSeq, LoadRecord, ShowPreGame(false), StartAttempt; пауза, HideAllOverlays, UpdatePlayButton, Show(Library), ShowPreGame(true); cardSeq=seq; события подключены
- [x] 12. UpdateLive — MainWindow.cs:1174 guard + ResetUserDisplay; track! остался только в TourZoomStepAsync:2804
- [x] 13. Program.cs — дифф: --game-state + library/record; --regress + pregame
- [x] 14. dotnet build DanceLab.sln — «Предупреждений: 0», «Ошибок: 0», exit 0
- [x] 15. dotnet test View.Tests: «не пройдено 0, пройдено 56»; Core.Tests: «не пройдено 0, пройдено 118»
- [ ] 16. pregame: RESULT: PASS (22 ASSERT PASS / 0 FAIL); media (повтор): RESULT: PASS; ui: RESULT: FAIL в двух моих прогонах (14 PASS / 16 FAIL, первое нажатие F4 не переключает) — у исполнителя в 15:22 был PASS
- [x] 17. Снимки — все 7 существуют, 31-329 КБ (>10 КБ), сигнатура 89504e47 (PNG)
- [x] 18. Область изменений — git status: только 6 файлов player_trial + отчёты T70-start-from-card.md и T68-T70-critic.md; T68/T69 и спека уже в коммитах
- [x] 19. Спека и код говорят одно — PreGameChrome.cs:478 (панель 860), 346-352+361 (сетка 4х2, кадрик 130x126), 491-493 (190/300/110), 416+419 (Старт/Назад 240), 627-633 (миниатюра библиотеки 96x120 на середине); ApplyStartup соответствует правилу пуска спеки

## Разбор менеджера (13:36 МСК)

Пункт 16: повтор `--regress ui` одним окном, без параллельных запусков (13:35): `RESULT: PASS`, все утверждения PASS. Сбой у критика вызван тем, что окна регрессий запускались перекрывающимися и первое окно потеряло фокус клавиатуры (F4 идёт через обработчик клавиш окна); правила прогона: регрессии запускать по одному окну и не трогать фокус. Код не менялся.
