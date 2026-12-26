# T111f11c: виды, кнопки скорости с командой, индикатор микрофона

Дата: 2026-12-26

## Сделано

- `tools/player/PreGameChrome.Navigation.cs`: индикатор микрофона (VoiceButton и VoiceBox) виден на всех экранах до игры, кроме Login и Menu (S3, T111f11c).
- `tools/player/RecordSpeedBand.cs`: ступени скорости объявляют команду Press с целью Targets.Speed(ступень), подсветка прежняя; колбэк speedSelected и локальная Pick сняты; шапка и докстринги переписаны.
- `tools/player/PreGameChrome.Card.cs`: вызов Items без третьего аргумента; событие SpeedSelected снято.
- `tools/player/MainWindow.Flow.Record.cs`: подписка SpeedSelected снята; комментарий в шапке переписан (осталась подписка ViewCameraSelected, скорость идёт командой таблицы). Подписка была в строке 106, не 90, как в брифе.
- `tools/player/Band.cs`, `tools/player/ContentRows.cs`, `tools/player/PauseBandLayout.cs`: запасные ветки Click/Gesture.SetAction сняты, комментарии дополнены.
- `tools/player/Gesture.cs` удалён целиком; чтения сняты в `tools/player/Features/GestureTargetScanner.cs` (строка 108) и `tools/player/GestureController.cs` (докстринг Activate переписан, ветка Gesture.GetAction снята, мост Click кнопки остался).
- `tools/player/BottomBand.cs`: сегменты скорости объявляют FlowDecl Press с целью Targets.Speed; событие SpeedSelected снято; шапка переписана.
- `tools/player/GameChrome.cs`: событие SpeedSelected снято (ZoomSelected остался), подписка BottomBand снята, комментарий про пять подписок поправлен на четыре, докстринги поправлены.
- `tools/player/Startup/WindowViewParts.cs`: подписка game.SpeedSelected снята; комментарий дополнен (кнопки скорости объявляют команды сами).
- `tools/player/BandItem.cs` не менялся: в tools/player остались вызовы с null-обработчиком (RecordCardRow.cs:38, 51, 52, 54) — по пункту 8 брифа конструкторы с Action и свойство Click оставлены.
- Тесты: RecordSpeedBandTests (ступени несут Press и Speed:<ступень>, Click пуст; «Ракурс ›» и «Старт» прежние), RecordCardCommandTests (новый факт Card_SpeedSteps_DeclarePressSpeedCommands на построенной карточке), BottomBandTests и GameBandsWiringTests (сегменты несут Press Speed:0.5/1.0/1.5/2.0 в порядке GameChrome.SpeedSteps, ZoomSelected не тронут), BandCommandTests (факт «элемент без команды не получает ни обработчика, ни действия жеста»), SettingsSwitchesScreenTests.Voice (новый факт: кнопка микрофона видна на всех экранах из Enum.GetValues(PreGameScreen), кроме Login и Menu), LayoutFitsTargets (чтение Gesture.Action снято). В 11 файлах Flow*-тестов и RecordCardCommandTests сняты строки Assert.Null(Gesture.GetAction(...)) — механическое удаление сделано sed, а не Edit (единообразные строки, экономия бюджета).
- Сверка целей жеста: ступени скорости (карточка и нижняя полоса) выведены из перечня исключений (GestureTargetsTree.cs: RecordSpeedExceptions больше не применяется; GestureTargetsHaveCommandsTests.cs: сегменты проверяются как цели с командой; GameChromeCommandsTests.cs: EventElements_DeclareNoCommand проверяет сегменты как команду Press Speed:<ступень>).
- Прогоны: f11c1 view Band — Passed! Failed: 0, Passed: 129; f11c2 view Voice — Passed! Failed: 0, Passed: 83; f11c3 view DanceLab — Passed! Failed: 0, Passed: 2507, Total: 2507 (было 2502 плюс новые факты a, b, c). Сборка без ошибок и предупреждений во всех трёх.
- Остаток SpeedSelected в Regression/Shots: не проверен поиском — ниже в «Пропущено».
- Размеры: все изменённые файлы кода в пределах 200 строк кода, кроме одного (см. «Неверно»).
- git status --short: изменённые — 9 тестовых файлов (BandCommandTests, BottomBandTests, GameBandsWiringTests, GameChromeCommandsTests, GestureTargetsHaveCommandsTests, GestureTargetsTree, RecordCardCommandTests, RecordSpeedBandTests, SettingsSwitchesScreenTests.Voice); файл отчёта новый. Изменения tools/player (включая удаление Gesture.cs) в git status не показаны — см. «Неверно».

## Неверно или неточно

- `tests/DanceLab.View.Tests/GameChromeCommandsTests.cs` — 201 строка кода, на 1 больше лимита 200 (заготовленное сжатие — indexer вместо ToList — не применено: бюджет вызовов исчерпан).
- git status в копии показывает только 9 тестовых файлов; правки tools/player на диске есть (сборка и тесты их видят: прогоны зелёные на новом поведении), но в статусе не отображаются. Причина не выяснена (возможно, assume-unchanged/игнор для tools/player в этом worktree) — требует проверки ведущим перед коммитом.
- Бриф называл подписку SpeedSelected в MainWindow.Flow.Record.cs строкой 90 — фактически строка 106 (снято по факту).
- В PreGameChrome.Card.cs комментарий про «подписку скорости» в начале файла не найден (grep «подписк» — 0 вхождений); такой комментарий был в MainWindow.Flow.Record.cs и переписан там.
- В 11 тестовых файлах остались устаревшие упоминания Gesture.SetAction/GetAction в комментариях-докстрингах (BandCommandTests.cs:3, FlowSceneButtonsTests.cs:6, FlowRecordButtonsTests.cs:3, RecordCardCommandTests.cs:3, SettingsSwitchesScreenTests.Pages.cs:35, Band.cs:95 и другие) — не правились ради бюджета; на компиляцию не влияют.
- В GestureTargetsTree.cs метод RecordSpeedExceptions остался в файле, но больше не вызывается (заменён на пустой перечень с комментарием T111f11c); его докстринг и сообщение проверки «в обратную сторону» упоминают ступени скорости — устарели.
- Доступа к видимости VoiceBox (блок индикатора) у PreGameChrome нет (есть только VoiceButtonVisibility), поэтому новый факт в SettingsSwitchesScreenTests.Voice проверяет кнопку микрофона; блок VoiceBox в шапке включается тем же вычислением voiceScreen, но отдельной проверки не имеет.

## Пропущено

- Поиск остатков `SpeedSelected` в папках `Regression` и `Shots` не сделан (бюджет вызовов): в tools/player и tests вне этих папок остатков нет (проверено grep — 0 вхождений).
- Остатки `Gesture.GetAction`/`Gesture.SetAction` вне Regression/Shots: только в комментариях (см. «Неверно»); в коде — 0.
- Повторный прогон f11c3 после правки-comment-фактов был выполнен (2507 Passed), но строка-лимит GameChromeCommandsTests и возможный git-статус tools/player остались без финальной сверки.

## Первый контур (ведущий, 26.12.2026 08:23)

Дифф кода против 38de5e3a прочитан целиком, тринадцать файлов: условие видимости кнопки и блока микрофона в `PreGameChrome.Navigation.cs`; ступени скорости карточки (`RecordSpeedBand.Items`) и нижней полосы (`BottomBand`) объявляют команду `Press` с целью `Speed:<ступень>` через `FlowDecl`; события `SpeedSelected` сняты с карточки, нижней полосы и `GameChrome` вместе с подписками в `MainWindow.Flow.Record.cs` и `WindowViewParts.cs`; запасные ветки Click и Gesture.SetAction сняты в `Band`, `ContentRows`, `PauseBandLayout`; `Gesture.cs` удалён, `GestureTargetScanner` пускает кнопку с командой, `GestureController.Activate` для кнопки без команды поднимает Click. Всё соответствует контракту спеки изменения (S4, S5) и брифу. Замечаний по логике нет.

Дифф тестов прочитан целиком: старые тесты, допускавшие кнопки скорости без команды, перевёрнуты на команду `Press` с целью `Speed:<ступень>`; добавлен факт видимости кнопки микрофона по всем экранам до игры, кроме входа и главного меню; 31 строка `Assert.Null(Gesture.GetAction(...))` снята в одиннадцати файлах. Прогоны: полоса 129 из 129, микрофон 83 из 83, все тесты окна 2507 из 2507, сборка без предупреждений. Кодировки изменённых файлов проверены скриптом: аномалий нет.

Остатки на правочную задачу T111f11c2 (решение ведущего по ходу первого контура):

1. `GameChromeCommandsTests.cs` насчитывает 201 строку кода, предел 200.
2. После снятия веток у `BandItem` остались свойство `Click` и два конструктора с обработчиком, которого больше никто не присоединяет (`Band.SetBand` его не читает); вызывающие эти конструкторы места передают null (`RecordCardRow.cs` и другие).
3. Устаревшие упоминания снятого `Gesture.SetAction` и «моста Click/Action» в комментариях: `Band.cs` (строки 95 и 96), `Input/GestureInput.cs` (72), `GestureController.cs` (361), шапки восьми файлов тестов (`FlowLoginButtonsTests`, `FlowProfilesButtonsTests`, `FlowRecordButtonsTests`, `LayoutBandTests.Helpers`, `LayoutFitsScreen`, `FlowSceneButtonsTests`, `RecordCardCommandTests`, `SettingsSwitchesScreenTests.Pages`) и `BandCommandTests.cs` (строка 3).
4. Мёртвый метод `RecordSpeedExceptions` в `GestureTargetsTree.cs` (132).
5. Факта видимости блока индикатора микрофона (`VoiceBox`) нет: у `PreGameChrome` есть доступ только к кнопке.
