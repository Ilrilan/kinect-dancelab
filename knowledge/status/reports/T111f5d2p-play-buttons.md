# T111f5d2p: кнопки игрового экрана подают команды напрямую

Статус: в работе.

## Подтверждено

- Вводы с объявленной командой (пункт 1 отчёта): PointerInput (Input/PointerInput.cs:35-52) слушает Click корня окна (AddHandler handledEventsToo, стр. 29); у кнопки с FlowDecl.Kind Press подаёт input.Press(FlowDecl.GetTarget, FlowSource.Pointer) (стр. 42-45), другой вид — input.Submit(new FlowCommand(kind, null, Pointer)) (стр. 46-49). GestureInput (Input/GestureInput.cs:73-94) на кивке по элементу с FlowDecl.Kind делает то же с источником Gesture (стр. 86-93); без объявления команды ничего не подаёт (мост: контроллер поднимает Click). После перевода кнопка отдаёт в таблицу ту же команду, что стояла в лямбде подписки окна; источник мыши тот же (Pointer), источник жеста — Gesture вместо прежнего Pointer (см. «Неверно или неточно»).
- Образец Band.SetBand (Band.cs:134-141): у item с Kind ставит FlowDecl.SetKind и FlowDecl.SetTarget, обработчик Click и Gesture.SetAction не ставит. Образец без цели: GameChrome.NoButton.cs:55 FlowDecl.SetKind(Cancel).
- Читатели снимаемых событий искал по ASCII-именам в tools/player_trial и tests/DanceLab.View.Tests. Вне перечисленных файлов кода-читателей нет; читатели-тесты: BottomBandTests.cs, GameBandsWiringTests.cs, TopBandTests.cs (события полос), LayoutBandTests.cs:622 и LayoutBandFixTests.cs:50 (проводка PauseViewsScreenClick -> OpenPauseViews). MainWindow.Input.cs:585 — только комментарий, не читатель.
- Мост жеста подтверждён (GestureController.cs:749-769): на элементе с FlowDecl.Kind контроллер поднимает Activated и не поднимает Click и не зовёт Gesture.GetAction; команда идёт через GestureInput.Activated.

Таблица перевода (элемент, объявление, статус):

| Элемент | Объявление | Статус |
|---|---|---|
| «⏸» плей/пауза (BottomBand.cs:101-105) | Press, Targets.PlayPause | сделано |
| «⟳» (BottomBand.cs:107-111) | Restart без цели | сделано |
| «Старт» (BottomBand.cs:113-116) | Start без цели | сделано |
| «Остановить показ» (BottomBand.cs:119-124) | Press, Targets.StopPreview | сделано |
| «◉», Tag no-gesture сохранён (BottomBand.cs:167-170) | Press, Targets.PauseCameraScreen | сделано |
| «К трекам» (TopBand.cs:126-132) | ToTracks без цели | сделано |
| итоги «Старт», «К трекам» (GameChrome.cs) | Retry, ToTracks без цели | сделано |
| меню паузы (GameChrome.cs) | Resume, Restart, Press(PauseCameraScreen), ToTracks | сделано |
| ряд положений (CameraRowsBuilder.BuildPauseBandItems) | Press PauseCamera("c"NN по "00") / PauseSecond(n) | сделано |
| «Ракурсы ›» / «Основной ›» (там же) | Press PauseViewsScreen / Press PauseMainRow | сделано |
| «Один/Два ракурса», «Второй ›» (BuildPauseViewsItems) | Press PauseViewsCount(1/2), Press PauseSecondRow | сделано |
| «⚙», сегменты скорости, «Кадр», затемнения | команды нет (пункт 2) | не тронуты, проверено тестом |

- События сняты: PlayClick, RestartClick, AttemptClick, CameraMenuClick, PreviewStopClick (BottomBand), BackClick (TopBand), FinalRetryClick/FinalCloseClick, PauseResumeClick/PauseRestartClick/PauseCameraClick/PauseBackClick, PauseCameraPicked/PauseSecondPicked/PauseViewsCountSelected, PauseViewsScreenClick/PauseSecondRowClick/PauseMainRowClick (GameChrome, PauseCameraScreens), их пересылки и лямбды окна. Остались: DebugClick, SpeedSelected, ZoomSelected, PauseScreensCloseClick, PauseViewsCloseClick. PlacePauseBand получил ветку команд по образцу Band.SetBand (PauseBandLayout.cs:75-90).
- Новые факты: 8 (tests/DanceLab.View.Tests/GameChromeCommandsTests.cs, файл 200 строк кода). Тесты-читатели переведены: BottomBandTests (г), TopBandTests (г), GameBandsWiringTests (а), LayoutBandTests (угол экрана положений), LayoutBandFixTests (там же).
- Проверка View-проекта: Passed 1211, Failed 0 (1203 старых + 8 новых).
- Проверка копии целиком (copy_check.sh s47-play f5d2p, текущее состояние): сборка решения без ошибок и предупреждений (nuitrack.net.dll по пути из скрипта; без -p:NuitrackNet сборка падает на DanceLab.Capture.Nuitrack — среда копии, не задача); тесты: Core 948 passed / 0 failed (950 total, 2 skipped), Capture 93/0, Voice 22 passed / 1 skipped (23 total), View 1211/0. Отказов 0, совпадает с ожиданием брифа.
- Изменённые рабочие файлы в норме 200 строк кода: BottomBand 129, TopBand 123, CameraRowsBuilder 188, PauseCameraScreens 182, PauseBandLayout 103, новый тест ровно 200. GameChrome.cs и MainWindow.cs разбираются отдельно по брифу.

## Неверно или неточно

- Смена источника для жеста: сегодня кивок по кнопке-цели без объявления (итоги, меню паузы, ряды ракурсов) идёт мостом контроллера в Click и подписку окна, и команда подаётся с источником Pointer; после перевода та же команда подаётся с источником Gesture (GestureInput.Activated). В отладочном оформлении жест по кнопке с командой больше не подаёт команду (прежде мост поднимал клик). Это не отклонение от брифа, а прописанное поведение контракта (T111f2c2, T111f5d2b и вопрос владельцу 1 в specs/player/trial-architecture.md:343, решён по умолчанию), записываю для сведений ПМ.
- Для кнопок-кнопок полос команда без цели (Submit) объявляется только видом (SetKind), как GameChrome.NoButton.cs; у BandItem-элементов ракурсов паузы все команды Press и несут цель — противоречия с брифом нет.
- Бриф говорит «5-10 фактов»: сделано 8 — в пределах.

## Пропущено

- Нет. Ограничение бюджета: голосовые и клавишные команды на эти цели не добавлял (вне объёма, вопрос владельцу 3 спеки); прогоны с окном (pregame, duo, ui) не запускал — их ведёт ПМ после влива, бриф требует только copy_check.
