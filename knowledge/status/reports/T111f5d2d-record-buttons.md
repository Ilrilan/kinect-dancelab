# T111f5d2d, часть record: кнопки семейства подают команды напрямую

Копия: C:/work/dancelab-wt/s49-record, ветка s49-record. Дата: 24.12.2026.

## Подтверждено

Переведены только внутри-видовые переходы без событий. Таблица (кнопка, файл:строка,
цель, было, стало):

| Кнопка | Файл:строка | Цель | Было | Стало |
|---|---|---|---|---|
| «Ракурс ›» | PreGameChrome.Card.cs:252 | Record.Camera | Show(PreGameScreen.Camera) локальной функцией | BandItem Press, обработчик снят; Show зовёт регистрация RecordCamera |
| «Ракурсы ›» | PreGameChrome.Camera.cs:148 | Camera.Views | Show(PreGameScreen.Views) делегатом | BandItem Press, делегат снят; Show зовёт регистрация CameraViews |
| «Основной ›» | PreGameChrome.Camera.cs:149 | Camera.Main | вызов private BackToCameraMainRow | BandItem Press; возврат зовёт регистрация CameraMain (preGame.CameraRowBack, та же ветка: кнопка живёт только во втором ряду) |

Подписки: ни одна не снята, у каждого события остался подъём (проверка поиском по
ASCII-именам в tools/player_trial и tests/DanceLab.View.Tests). Методы-тела регистраций
T111f5d2a3 не менялись (git diff MainWindow.Flow.Record.cs: изменены только комментарии,
тела RegisterRecordFlowActions и IRecordFlowNode без изменений).

Новых фактов: 7 (tests/DanceLab.View.Tests/FlowRecordButtonsTests.cs, точечный прогон
7/7). Размеры файлов (строки кода, locfile.cjs): Card.cs 457 (было 461), Camera.cs 142
(было 132), CameraRowsBuilder.cs 157 (было 188), Styles.cs 305 (не правился),
MainWindow.Flow.Record.cs 81 (не вырос), тест 152.

Строки итогов проверки копии (bash /c/work/dancelab/.pm/copy_check.sh s49-record
f5d2drecord): build exit 0, ошибок 0; Core: Total 978, Failed 0 (Skipped 2, прежние);
Voice: Total 23, Failed 0 (Skipped 1); Capture: Total 93, Failed 0; View: Total 1243,
Failed 0 (1236 ожидаемых плюс 7 новых фактов); test exit 0.

Сопутствующее (файлы задачи): в CameraRowsBuilder.cs удалены действия-обёртки
BuildBandItems/BuildViewsItems (после перевода угловых кнопок звонящие клиенты передают
свои элементы, обёртки потеряли единственных вызывающих), ядра стали internal; вызов
карточки передаёт элементы напрямую, как BuildPauseBandItems (T111f5d2p).

## Неверно или неточно

1. Главное: перевод событийных кнопок уперся в противоречие брифа. Пункт 1 требует снять
обработчики (вместе с ними уходят подъёмы событий), пункт 2 требует снять подписки событий
без подъёмов, пункт 3 запрещает снимать объявления событий в PreGameChrome.cs (это делает
задача z). Но в Directory.Build.props стоит TreatWarningsAsErrors, и событие без
использования в своем типе дает ошибку CS0067. Проверено на полном переводе: сборка падала
с семью ошибками CS0067 (PreGameChrome.cs:906, 915, 918, 922, 925, 1010, 1014).
Разрешить в своих файлах нельзя: PreGameChrome.cs и Directory.Build.props не входят в
файлы задачи, держать мертвые подъёмы ради компилятора значит нарушить «поведение не
меняется» п.4 брифа. Поэтому переведены только три перехода без событий, а семь кнопок
оставлены как есть: «Старт» (StartRequested), «Посмотреть» (PreviewWatchSelected),
«Сразу танцевать» (PreviewDanceSelected), «Танцевать» (PreviewDoneDanceSelected),
«К трекам» (PreviewDoneLibrarySelected), «Один/Два ракурса» (ViewsCountSelected),
положения второго ряда (SecondViewSelected). Задача z (или решение ведущего) должна либо
снять эти объявления при переводе (образец: p снял события GameChrome.cs при переводе),
либо заранее отключить CS0067 для них, либо перевести их в z вместе со снятием.
2. TakeSelected не переведен и по второй причине: кнопки «‹»/«›» строятся SetContentRow
(ContentRows.cs:161-168), командные BandItem он не обрабатывает (ставит Click и
Gesture.SetAction только при Click != null), командная кнопка в ряду была бы мертва для
мыши и жеста; ContentRows.cs не входит в файлы задачи.
3. RecordOpened (карточка записи, PreGameChrome.Styles.cs:326-327) не переведен:
элемент Border, не кнопка. PointerInput видит только Button.Click (PointerInput.cs:37),
мышь потеряла бы путь; сбор целей жестов требует для некнопок Gesture.GetAction
(MainWindow.Input.cs:408), карточка выпала бы из целей кивка; регрессия жмет карточку
через GetAction (PreGameStylesRecordsRegression.cs:166, 236). Все три файла вне задачи.
4. Положения основного ряда «Ракурса» переведены быть не могут без смены поведения:
подъем ViewCameraSelected сопровождает Show(PreGameScreen.Record) (Camera.cs, выбор
закрывает экран, S146), а действие регистрации Camera.Pick: (node.PickCardView) только
запоминает ракурс (ViewsFeature.cs:736-740); регистрации T111f5d2a3 менять запрещено
п.4 брифа. Кнопка оставлена как есть, случай описан. Заметка для ведущего: в таблице
T111f5d2a2-record строка Camera.Pick: объявлена мостом «экран после: Camera», это
расходится с S146; при переводе кнопки потребуется добавить ShowScreen(Record) в тело
действия регистрации.
5. «Второй ›» на экране «Ракурсы эталона» (Camera.cs, OpenSecondRow + Show(Camera)) не
числится ни в списке брифа, ни в разделе 3 фактов, цели в таблице нет; оставлен действием.
6. Ожидаемые изменения пути нажатия для переведенных кнопок (санкционировано К3 и
фактами gesture-paths, выводы 3 и 6): жест по командной кнопке в отладочном оформлении
ничего не делает; строки журнала flow меняются, базели регрессий перезаписываются в z.
Прогон с окном своего набора (pregame и др.) после слияния по-прежнему нужен.

## Пропущено

Перевод семи событийных кнопок из списка брифа (п.1 противоречия, см. выше), карточки
записи и кнопок исполнений (п.2 и п.3 противоречий); остальное выполнено. Прогон с окном
(pregame/duo/ui/catalog) не запускался: не входит в проверку задачи (copy_check), идет
при слиянии у ведущего.
