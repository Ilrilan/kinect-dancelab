# T111f8m: полосы игрового экрана — подвиды TopBand, BottomBand, ProgressTrack, ZoomControl

## Ход работы

- 21:53 старт: создан отчётный файл; прочитана спека specs/player/trial-architecture.md (T111f8, T111f8m), образец PauseCameraScreens.cs и его подключение в GameChrome.cs.
- 21:55 замер: GameChrome.cs — 1049 строк кода (совпадает с брифом); частичные файлы GameChrome.*.cs трогают имена полос только в комментариях — конфликтов выноса нет.
- 22:00 написаны подвиды: TopBand.cs, BottomBand.cs, ProgressTrack.cs, ZoomControl.cs; тела перенесены слово в слово; новые — только связь (конструктор BottomBand с подвидами дорожки/ползунка и Func-читателями состояния вида, SetPreviewStopVisible, внутренние свойства для тестов).
- 22:01 GameChrome.cs: поля полос удалены, конструктор строит подвиды (верхняя, нижняя, оверлей — порядок прежний; AttachNoButton остался на виде сразу после Build), BuildTop/BuildBottom удалены (226 строк), сеттеры и свойства полос — тонкие пересылки, события полос вид переподнимает; SetPreview остался у вида (плашка «Совпадение» — TopBand, «Показ» и кнопка остановки — вид/BottomBand); SetPauseMenu и SetFinalBandVisible зовут UpdateBottomVisibility(bottomBand.GameUiShown) — признак видимости переехал в BottomBand.
- 22:01 LOC: GameChrome.cs 1049 → 785; TopBand 123, BottomBand 127, ProgressTrack 76, ZoomControl 69 (все ≤ 200). Тесты: TopBandTests 86, BottomBandTests 126, ProgressTrackTests 48, ZoomControlTests 55, GameBandsWiringTests 62 LOC (все ≤ 150).
- 22:01 написаны тесты: TopBandTests (4 факта), BottomBandTests (4), ProgressTrackTests (3), ZoomControlTests (3), GameBandsWiringTests (1: вид повторно поднимает события обеих полос); CRLF во всех файлах проверен скриптом.
- 22:04 сборка: 0 ошибок, 0 предупреждений (после правки одного каста в тесте).
- 22:07 тесты решения одним вызовом: Core 567 пройдено / 2 пропущено (фикстурные, как и прежде) / 0 не пройдено; Capture 57/0; View 709/0 (было 694, +15 новых); Voice 9 пройдено / 1 пропущено / 0 не пройдено. Нестабильный GhostCanvasRootTests не падал — повтор не требовался.
- 22:08 механическая сверка тел скриптом (.pm/verify.cjs + .pm/presence.cjs): 338 строк эталона (тела полос из прежнего GameChrome.cs), 329 совпали слово в слово, 9 строк — осознанные отличия связи (список в «Итоге»); повторная сборка 0/0.

## Итог

Сделано. Вынос завершён: внешняя поверхность GameChrome не изменилась — окно, фичи, регрессии и существующие тесты зовут вид, как прежде. Сборка 0 ошибок / 0 предупреждений, все тесты решения зелёные.

### Изменения по файлам (строки кода без комментариев и пустых строк)

| Файл | Было | Стало |
|---|---|---|
| tools/player_trial/GameChrome.cs | 1049 | 785 |
| tools/player_trial/TopBand.cs | — | 123 |
| tools/player_trial/BottomBand.cs | — | 127 |
| tools/player_trial/ProgressTrack.cs | — | 76 |
| tools/player_trial/ZoomControl.cs | — | 69 |
| tests/DanceLab.View.Tests/TopBandTests.cs | — | 86 |
| tests/DanceLab.View.Tests/BottomBandTests.cs | — | 126 |
| tests/DanceLab.View.Tests/ProgressTrackTests.cs | — | 48 |
| tests/DanceLab.View.Tests/ZoomControlTests.cs | — | 55 |
| tests/DanceLab.View.Tests/GameBandsWiringTests.cs | — | 62 |

Ожидание брифа «GameChrome.cs 1049 → около 750»: факт 785 (излишек — блок подключения подвидов в конструкторе, ~25 строк, и сохранённые doc-комментарии публичной поверхности). Все новые файлы ≤ 200 строк кода, тесты ≤ 150.

### Бывший член вида — где теперь

| Было в GameChrome.cs | Где теперь | Поверхность вида |
|---|---|---|
| Поля _title, _camera, _scoreValue, _scoreDetail, _scorePlate, флаги _duoScreen, _previewOn | TopBand (приватные) | свойства TrackTextElement, CameraTextElement, ScorePlateElement — пересылки |
| BuildTop() (62) | TopBand.Build() | Top = topBand.Build(); AttachNoButton((Grid)Top) — вид |
| SetTrack (4), SetCamera (6), SetScore (14) | TopBand, слово в слово | SetTrack/SetCamera/SetScore — тонкие пересылки |
| UpdateScorePlate (4) | TopBand (приватный) | зовётся из topBand.SetDuoScreen / topBand.SetPreview |
| Событие DebugClick кнопки ⚙, BackClick кнопки «К трекам» | TopBand (события подвида) | вид переподнимает свои DebugClick/BackClick |
| Кнопки нижней строки: _playButton, рестарт, «Старт», _previewStopButton, _cameraButton, _speedSegments | BottomBand (приватные) | CameraButtonElement, PreviewStopButtonElement — пересылки |
| Часть BuildBottom(): левый стек и правый ряд (сегменты скорости, кнопка ракурса) | BottomBand.Build() | Bottom = bottomBand.Build() |
| SetPlaying (8), SetSpeed (7) | BottomBand, слово в слово | SetPlaying/SetSpeed — тонкие пересылки |
| UpdateBottomVisibility (7) + флаг _bottomGameUi | BottomBand (правило читает состояние вида функциями связи) | UpdateBottomVisibility — пересылка; SetPauseMenu и SetFinalBandVisible зовут с bottomBand.GameUiShown |
| Часть BuildBottom(): таймер и дорожка прогресса | ProgressTrack.Build(), полоса ставит корень в колонку 1 | SetTime — пересылка в progressTrack |
| SetTime (10), UpdateProgressFill (4), FormatClock (7, static) | ProgressTrack, слово в слово | SetTime — пересылка; FormatClock — internal static у подвида |
| Часть BuildBottom(): «Кадр», ползунок, значение | ZoomControl.Build(), полоса вставляет корень в правый ряд | SetZoom — пересылка в zoomControl |
| SetZoom (13), OnZoomValueChanged (8), флаг _zoomUpdateGuard | ZoomControl, слово в слово | SetZoom — пересылка |
| Кнопка «Остановить показ» в SetPreview | вид зовёт bottomBand.SetPreviewStopVisible(on) (новая однозадачная строка-метод подвида) | SetPreview остался у вида: плашка «Показ» и кнопка остановки пишутся им, плашка «Совпадение» — через topBand.SetPreview |

### Сверка тел (скрипт .pm/verify.cjs: эталонные строки из прежнего файла — упорядоченная подпоследовательность нового; непосчитавшиеся — повторная проверка наличия .pm/presence.cjs)

- Эталон: 338 строк (тела BuildTop, BuildBottom по частям, SetTrack/SetCamera/SetScore/SetDuoScreen/SetPreview/SetPlaying/SetSpeed/SetZoom/UpdateBottomVisibility/UpdateProgressFill/FormatClock/OnZoomValueChanged, поля и свойства полос, события).
- Слово в слово: 329 (297 в порядке следования + 33 при другом порядке — объявления полей и свойств в новых классах стоят до Build(), полный doc-комментарий остался и на виде, и у подвида).
- Отличия связи — 9 строк:
  1. `private FrameworkElement BuildTop()` → `public FrameworkElement Build()` (TopBand);
  2. то же для BuildBottom (BottomBand);
  3. `AttachNoButton(top);` — остался на виде: `AttachNoButton((Grid)Top);` в конструкторе сразу после Build (комментарий тот же);
  4. комментарий секции «Справа: …» дополнен «(подвид ZoomControl, T111f8m)»;
  5. комментарий секции «В центре: таймер и дорожка прогресса.» дополнен «(подвид ProgressTrack, T111f8m)»;
  6. `foreach (var (text, speed) in SpeedSteps)` → `GameChrome.SpeedSteps` (источник остался на виде);
  7. `private static string FormatClock` → `internal static` (тесты подвида);
  8. `Bottom.Visibility = gameUiShown && !_pauseMenuRequested && !_finalShown` → `root.Visibility = gameUiShown && !pauseMenuRequested() && !finalShown()` (состояние меню паузы и итогов подвид читает функциями связи, как PauseCameraScreens — действиями);
  9. doc «Идёт режим показа … ведёт надпись, кнопку и плашку» у TopBand сокращён до «ведёт плашку» — надпись и кнопка остались на виде.

### События и подписки вида

- Вид сохраняет все прежние события: PlayClick, RestartClick, AttemptClick, CameraMenuClick, DebugClick, BackClick, PreviewStopClick, SpeedSelected, ZoomSelected (+ все события оверлеев без изменений).
- Переподписка в конструкторе вида: topBand.DebugClick/BackClick, bottomBand.PlayClick/RestartClick/AttemptClick/CameraMenuClick/PreviewStopClick/SpeedSelected, zoomControl.ZoomSelected — каждая лямбда поднимает прежнее событие вида (SpeedSelected и ZoomSelected — с передачей значения).
- Порядок построения конструктора прежний: верхняя полоса, нижняя полоса, оверлей, screens.Attach(overlay) внутри BuildOverlay.
- Замечание к инвентаризации брифа: в списке событий BottomBand указан DebugClick — по коду отладочная кнопка «⚙» стоит в верхней полосе, поэтому DebugClick живёт в TopBand (в брифе там и перечислен). ProgressTrack событий не имеет (только подписка SizeChanged дорожки внутри подвида).

### Тесты (все без окна, STA через StaRunner — как PauseCameraScreensTests)

- TopBandTests — 4 факта: построение даёт элементы полосы (корень «no-gesture») + SetTrack/SetCamera оба формата; SetScore значение с пояснением и прочерк; плашка «Совпадение» прячется вдвоём и в показе; нажатия «К трекам» и «⚙» поднимают события подвида.
- BottomBandTests — 4 факта: построение даёт элементы, 4 сегмента по GameChrome.SpeedSteps, дорожка времени в колонке 1, «Остановить показ» скрыта; сеттеры (глиф и подсказка play-кнопки, выделение сегмента, видимость кнопки показа); правило UpdateBottomVisibility (4 состояния: игра, не игра, меню паузы, итоги); нажатия кнопок поднимают события подвида, сегмент «1×» даёт 1.0.
- ProgressTrackTests — 3 факта: построение даёт надпись, дорожку и заполнение; SetTime «1:15 / 2:05» и «--:--» при нулевой длительности; FormatClock на 0 / 75 / 3661.
- ZoomControlTests — 3 факта: построение (ползунок 1..3, шаг 0,1, текст «x1.0»); SetZoom пишет «x2.5» и не поднимает событие (защита); смена ползунка рукой поднимает ZoomSelected (1.5).
- GameBandsWiringTests — 1 факт: вид повторно поднимает события полос — нажатия 8 кнопок обеих полос через корни Top/Bottom доходят до подписчиков вида, SpeedSelected доходит со значением 1.0.
- Существующие LayoutBandTests, LayoutBandFixTests, LayoutBandFinalTests, NoButtonTests — без изменений, проходят.

### Сборка и тесты (копия C:/work/dancelab-wt/bands1)

- dotnet build DanceLab.sln: 0 ошибок, 0 предупреждений (прогон 22:04 и повтор 22:08).
- dotnet test DanceLab.sln одним вызовом (22:07, полный прогон): Core — не пройдено 0 (567 пройдено, 2 пропущено — фикстурные PointingRay/SceneHeight, как до задачи; всего 569); Capture — не пройдено 0 (57); View — не пройдено 0 (709; было 694 + 15 новых); Voice — не пройдено 0 (9 пройдено, 1 пропущено — без фикстур, как до задачи). GhostCanvasRootTests не падал.
- Первая полная прогонка (22:05) имела 1 отказ — мой новый TopBandTests (неверный каст теста StackPanel→Grid, ошибка в тесте, не в коде); исправлено, повторный полный прогон зелёный.
- Регрессии с окном не запускались (по брифу — их гоняет ведущий в основной папке).

### Отступления от проекта и что не получилось

- Новые члены связи, которых нет в перечне брифа (без них подвид не собрать): BottomBand.SetPreviewStopVisible(bool) — строка тела прежнего SetPreview; конструктор BottomBand(progressTrack, zoomControl, Func<bool> pauseMenuRequested, Func<bool> finalShown) — подключение по образцу действий PauseCameraScreens; BottomBand.GameUiShown (internal) — признак видимости переехал в подвид, вид перечитывает его в SetPauseMenu/SetFinalBandVisible (прежние строки `UpdateBottomVisibility(_bottomGameUi)` стали `UpdateBottomVisibility(bottomBand.GameUiShown)`); внутренние свойства тестов: TopBand.ScoreValueElement/ScoreDetailElement, ProgressTrack.TimeTextElement/TrackElement/FillElement, ZoomControl.SliderElement/ValueTextElement, BottomBand.PlayButtonElement/SpeedSegments.
- Обновление вызовов UpdateScorePlate: бриф — «вид зовёт её из SetDuoScreen и SetPreview»; фактически флаги _duoScreen/_previewOn и UpdateScorePlate переехали в TopBand вместе телом, поэтому вид зовёт topBand.SetDuoScreen(duoOn) (пересылка) и topBand.SetPreview(on) внутри своего SetPreview — вызов UpdateScorePlate происходит внутри подвида. Видимое поведение то же.
- Ожидание «GameChrome.cs ≈ 750 строк кода» не достигнуто точно: 785 (см. таблицу).
- «Подвиды ProgressTrack/ZoomControl — внутри нижней полосы»: сделано как подвиды, которых вид создаёт и передаёт в конструктор BottomBand; корни ставит полоса на прежние места.
- Не проверял: регрессии с окном и окно игры (запрещено брифом); работа FormatClock/UpdateProgressFill при живой разметке (ActualWidth) — только безоконные проверки.

## Поправки ведущего (21.12.2026, по отчёту критика партии 25 — critic-night25.md)

- Строка «Слово в слово: 329 (297 в порядке следования + 33 при другом порядке…)»: арифметика отчёта не сходится, 297 + 33 = 330; какое из чисел верно, не устанавливалось. Строгая сверка критика по удалённым строкам вида дала 10 несовпадающих экземпляров — те же десять, что в первом контуре ведущего.
- «BuildTop/BuildBottom удалены (226 строк)»: сырой замер критика — 224 (78 + 146, с комментариями и скобками); расхождение в пределах пустых строк-разделителей.
- Все 16 пунктов чек-листа ведущего подтверждены; прогоны с окном (76) — без отказов.
