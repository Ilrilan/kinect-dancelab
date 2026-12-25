# T111f8pgc1: вынос состояния карточки записи из PreGameChrome.Card.cs в RecordCardState

Дата: 25.12.2026. Исполнитель: implementer. Часть: `tools/player_trial/PreGameChrome.Card.cs` (241 строк кода до задачи).

## Что сделано

Новый тип `internal sealed class RecordCardState` в `tools/player_trial/RecordCardState.cs` (180 строк кода):
перенесены слово в слово методы SetRecord, SetTakes, SetSpeed, SetCameraPositions, SetViewCamera,
SetViewsState, ApplyViewCamera, UpdateRecordStatusLine с док-комментариями и десять полей группы
(currentRecord, takes, takeCurrent, shownSpeed, cameraPositions, shownViewCamera, shownViewAvailable,
shownViewGameForm, shownSecondCamera, recordStatusText) с их док-комментариями (180 строк кода).

Способ для чужих членов: маленький интерфейс-поверхность `IPreGameCardHost` в том же файле,
PreGameChrome реализует явно (образец ILoginRitualCount, T111f8lf1). Выбран интерфейс, а не делегаты,
потому что группа пишет состояние, которое остаётся в классе (shownViewCount, secondRowOpen), а 13
делегатов в ленивом свойстве дали бы больше строк, чем 13 явных реализаций по одной строке.

## Таблица членов

| Член | Где объявлен | Кто читает/пишет вне группы | Судьба |
|---|---|---|---|
| SetRecord(RecordEntry) | Card, public | RecordCardFeature.cs:157 (через IRecordCardView) | тело уехало, переходник public |
| SetTakes(IReadOnlyList, RecordEntry) | Card, public | RecordCardFeature.cs:158 | тело уехало, переходник public |
| SetSpeed(double) | Card, public | RecordCardFeature.cs:160, RecordCardSpeed.cs:94 | тело уехало, переходник public |
| SetCameraPositions(IReadOnlyList<int>) | Card, public | CardViewController.cs:93 (через IViewsPreGameView), тесты | тело уехало, переходник public |
| SetViewCamera(string, int, bool) | Card, public | CardViewController.cs:94, 180 | тело уехало, переходник public |
| SetViewsState(int, string) | Card, public | MainWindow.Startup.cs:226, CardViewController.cs:95, тесты | тело уехало, переходник public |
| ApplyViewCamera() | Card, private | только SetViewCamera | уехал без переходника (других читателей нет) |
| UpdateRecordStatusLine() | Card, private | PreGameChrome.Camera.cs (5 вызовов), Navigation.cs:178 | тело уехало, переходник private |
| currentRecord | поле Card | Styles.cs:243 (часть «Стиль»), RebuildRecord | поле типа, переходник get `private RecordEntry? currentRecord` |
| takes | поле Card | RebuildRecord, TakesCount | поле типа, переходник get |
| takeCurrent | поле Card | RebuildRecord | поле типа, переходник get |
| shownSpeed | поле Card | RebuildRecord | поле типа, переходник get |
| cameraPositions | поле Card | PreGameChrome.Camera.cs:73, 130, CameraButtonCount/CameraPositions | поле типа, переходник get |
| shownViewCamera | поле Card | PreGameChrome.Camera.cs:123 | поле типа, переходник get |
| shownSecondCamera | поле Card | PreGameChrome.Camera.cs:123 | поле типа, переходник get |
| shownViewAvailable | поле Card | читателей вне группы нет | поле типа без переходника |
| shownViewGameForm | поле Card | читателей вне группы нет | поле типа без переходника |
| recordStatusText | поле Card | Navigation.cs:184 пишет пустую, проверки читают | поле типа, переходник get+set |

Поверхность IPreGameCardHost (13 членов): CurrentScreen (get), ShownViewCount (get+set: пишет
SetViewsState, читают подсветка и строка состояния), SecondRowOpen (get+set: пишет SetViewsState,
читает подсветка), CameraButtons (get), RecordSpeedButtons (get), StatusHint (get), операции
RebuildRecord, RebuildCamera, RebuildViews, BuildCameraPositionRows, BuildRecordCard, SetBreadcrumbs,
SetStatusLine.

Осталось в классе, как в частном брифе: построение (RebuildRecord, RebuildPreviewOffer,
RebuildPreviewDone, BuildRecordCard, UpdateRecordCardGeometry, обёртки текстов и звёзд), поля
показа игроков (duoCardOn, playersCountShown, playersOneButton/playersTwoButton, cameraCardButton,
takePrevButton/takeNextButton, recordCard), событие SpeedSelected, LayoutHeight, статический
ViewCameraNumber (не тронут, его зовёт часть «Ракурс»).

## Рефлексия по полям

`GetField("…")` по именам группы (currentRecord, takes, takeCurrent, shownSpeed, cameraPositions,
shownViewCamera, shownViewAvailable, shownViewGameForm, shownSecondCamera, recordStatusText) в tests
и tools: 0 вхождений. FlowLoginSoloStepsTests ставит только sensorRunning, ritualState, ritualMatch,
remeasureMode. Правка чужих тестовых файлов не понадобилась.

## Размеры

- PreGameChrome.Card.cs: 241 строка кода до, 140 после (лимит 200 выполнен).
- RecordCardState.cs: 180 строк кода.
- RecordCardStateTests.cs: 141 строка кода, 7 фактов.

Если бы часть осталась длиннее 200, следующий вынос: построение ряда RebuildRecord (по разведке,
facts-pregame-logic-parts.md, раздел 3); не понадобилось.

## Тесты и проверка

Новый файл `tests/DanceLab.View.Tests/RecordCardStateTests.cs` (xunit, без окна, WPF-элементы в
StaRunner, как PausePillViewTests), 7 фактов: (1) SetRecord запоминает запись, зовёт RebuildRecord
и SetBreadcrumbs; (2) SetTakes запоминает список исполнений и текущее, на чужом экране перестроек
нет; (3) SetSpeed запоминает скорость и подсвечивает кнопку ступени; (4) SetCameraPositions
запоминает положения, пустой список даёт все девять, «Ракурс» перестраивается; (5) SetViewCamera
запоминает ракурс и число доступных; (6) SetViewsState сжимает число к 1-2, один ракурс закрывает
ряд второго вида, строка «Положений: …» на «Ракурсе»; (7) строка состояния карточки складывается
из записи, исполнения и ракурса, той же сборкой, что давал класс, сведения уходят в BuildRecordCard.

Прогон copy_check (числа тестов):
- DanceLab.Voice.Tests: Passed! 22, Skipped 1 (как ожидалось);
- DanceLab.Core.Tests: Passed! 1085, Skipped 2 (как ожидалось);
- DanceLab.Capture.Tests: Passed! 93 (как ожидалось);
- DanceLab.View.Tests: Passed! 2293, Skipped 0; до задачи в копии 2286, рост ровно на 7 новых фактов;
- build exit 0, test exit 0: сборка без ошибок и предупреждений.

Первые два прогона copy_check были красными по моим ошибкам, исправлены в этой же задаче:
1) в RecordCardState.cs не хватало using DanceLab.Core.Flow (PreGameScreen) и using System (Math),
   UpdateRecordStatusLine была private при вызове из переходника класса (стала internal);
2) в блоке переходников PreGameChrome.Card.cs был пропущен переходник shownViewCamera;
3) третий прогон: View-тестам не хватало using DanceLab.Core.Flow. Чужих ошибок сборки нет.

## Проверка остатка (dead_fwd2)

unused forwarders 3, все чужие и до задачи: Features/LoginFeature.cs:123, MainWindow.Duo.cs:71, :74.
В PreGameChrome и RecordCardState пометок unused нет; свои переходники все с читателями.

## Итог

Сделано: тип RecordCardState вынесен из PreGameChrome.Card.cs слово в слово (8 методов, 10 полей),
поверхность IPreGameCardHost с явной реализацией в классе, ленивое поле recordCardState (образец
DuoLayoutView), 8 переходников методов (ApplyViewCamera уехал без переходника), 8 переходников полей
(7 get и recordStatusText get+set). Строки кода: часть 241 до, 140 после; тип 180; тесты 141.
Мёртвых членов после выноса нет (dead_fwd2: 3 пометки, все чужие и до задачи). Тестов вида 2286 до,
2293 после (+7 фактов). Проверка: Passed! по всем четырём проектам (Voice 22/1 skip, Core 1085/2 skip,
Capture 93, View 2293), build exit 0. Таблицы членов и поверхности, история прогонов выше.

Неверно или неточно: три первых прогона copy_check были красными по моим недочётам (пропущенные
using, недоступность UpdateRecordStatusLine, пропущенный переходник shownViewCamera); все исправлены,
финальный прогон зелёный. Ожидание брифа «часть после задачи около 150-170 строк кода»: фактически 140.

Пропущено: нет.

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка pgc1): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2293 (2286 и 7 новых фактов), отказов 0.
- `RecordCardState.cs` прочитан целиком; добавленные и удалённые строки диффа части сверены: восемь тел перенесены слово в слово (обращения к чужим членам класса прошли через `host.`), начальные значения десяти полей прежние.
- Отступления исполнителя приняты: `UpdateRecordStatusLine` в типе внутренняя (в классе осталась закрытой через переходник); `ApplyViewCamera` переехала без переходника (читателей в классе не осталось, сборка это подтверждает).
- Ожидание брифа 150-170 строк кода выше факта (140): оценка ведущего неточная, предел 200 выполнен.
- Расход: 58 вызовов, около 3,10 миллиона токенов (три первых прогона красные по мелким недочётам: пропущенные using, закрытый метод, пропущенный переходник).
