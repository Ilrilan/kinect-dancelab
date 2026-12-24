# T111f8u3: разборка длинных файлов тестов по границам сущностей

Дата: 25.12.2026
Статус: готово, copy_check зелёный (1365 Passed в DanceLab.View.Tests)

Задача: чистый перенос тестов из FrameFollowerTests.cs (432 LOC), MediaFeatureTests.cs (399 LOC), HistoryFeatureTests.cs (396 LOC) в новые файлы по группам; текст и число тестов не меняются.

## Группы (диапазоны строк исходных файлов)

FrameFollowerTests.cs, 19 Fact, 0 Theory:
- CamTrack (сущность CamTrack: TryGetBox/TryGetNearest/TryGetRootNearest/TryGetMoment): 60-91, 118-176, 536-571; 4 Fact.
- Follower (FrameFollower: камера без данных, запасной вид, RootX и Cur-рамка текущего кадра): 93-116, 178-241, 262-275; 5 Fact.
- Zoom (план зума, слайдер, рамка и корень в окне на движущемся треке): 277-379, 417-446; 5 Fact.
- Tracking (пауза при разрыве кадров, Reset, LastTarget, отображение ScreenBox, интерполяция RootX): 381-415, 448-534, 573-596; 5 Fact.
- Helpers (константа Eps и построители Tick, SingleCam, RoundedTimesTrack, Cam, MovingTrack): 14-58, 243-260.

MediaFeatureTests.cs, 14 Fact, 0 Theory:
- VideoLayout (раскладка панелей видео и призрака): 255-284; 2 Fact.
- Preview (показ и его остановка кнопкой): 286-347; 3 Fact.
- SpeedSound (ступени скорости, каталог ступени, имя файла вариантов, подпись звука, снятие звука): 349-408, 477-490; 5 Fact.
- Music (поиск музыки записи и по строке каталога): 410-438; 2 Fact.
- HistoryRows (строки показа в историю, вдвоём и соль): 440-475; 2 Fact.
- Helpers (заглушки StubMediaView, StubMediaHost, StubMediaAttempt, StubMediaCard, StubMediaHistory, StubMediaLogin): 22-205.

HistoryFeatureTests.cs, 20 Fact, 0 Theory:
- AppendAttempt (запись попыток в файл истории): 225-342; 6 Fact; помощник Score (208) уехал с группой, им пользуется только она.
- EnsureHistory (чтение истории, смена владельца, демо-история, удаление файла): 344-430; 5 Fact.
- Recommendations (варианты по истории, название карточки, поля строки из каталога): 432-497; 4 Fact.
- Advisor (экраны до игры, запрос совета, примечание отказа модели, отладка): 499-562; 5 Fact.
- Helpers (заглушки StubHistoryView, StubHistoryHost, StubHistorySceneSetupActions, StubHistorySceneCheckActions, StubHistoryDuoRun, StubHistoryCard + построители Attempt, SetCurrentProfile): 24-173, 176-223 кроме 208.

## Решения по структуре

- Тестовые классы сохраняют имена и объявлены как public partial class, по части на файл; имена тестов, их текст и директивы using не изменились (тела извлечены sed по диапазонам строк).
- Заглушки (внутренние классы верхнего уровня) переехали в <ИсходноеИмя>.Helpers.cs; общие построители тоже. Помощник одной группы (Score) едет с группой.
- В MediaFeatureTests.Helpers.cs инфраструктура класса (поля, конструктор, Dispose, Run) не поместилась: файл был 204 строк кода при лимите 200, поэтому инфраструктура перенесена в MediaFeatureTests.VideoLayout.cs (тот файл 77 LOC, Helpers стал 165 LOC).

## Размеры новых файлов (locfile.cjs, строк кода)

FrameFollower: CamTrack 91, Follower 80, Zoom 118, Tracking 127, Helpers 56.
Media: VideoLayout 77, Preview 66, SpeedSound 80, Music 40, HistoryRows 47, Helpers 165.
History: AppendAttempt 107, EnsureHistory 78, Recommendations 63, Advisor 59, Helpers 153.
Все файлы не больше 200 строк кода.

## Сумма Fact и Theory

До: FrameFollowerTests 19 + MediaFeatureTests 14 + HistoryFeatureTests 20 = 53 Fact, 0 Theory.
После: те же 53 Fact, 0 Theory (проверено grep по новым файлам, по файлам выше).

## Прогон copy_check

bash /c/work/dancelab/.pm/copy_check.sh u3 T111f8u3: build exit 0 (ошибок и предупреждений нет, в проекте включён TreatWarningsAsErrors), test exit 0.

Строки Passed!:
- Passed!  - Failed:     0, Passed:  1365, Skipped:     0, Total:  1365, Duration: 14 s - DanceLab.View.Tests.dll (net48)
- Passed!  - Failed:     0, Passed:   994, Skipped:     2, Total:   996, Duration: 2 s - DanceLab.Core.Tests.dll (net48)
- Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93, Duration: 8 s - DanceLab.Capture.Tests.dll (net48)
- Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23, Duration: 195 ms - DanceLab.Voice.Tests.dll (net48)

В строке DanceLab.View.Tests ровно 1365 Passed, 0 Failed, как и требовалось.

Примечание: при первой сборке была ошибка CS1513 в MediaFeatureTests.VideoLayout.cs (потерялась закрывающая скобка метода из-за неверной границы диапазона), исправлена вставкой точного хвоста метода; тексты тестов сверены с хвостом оригинала.

## Отклонения от буквы брифа

- Помощники FrameFollower (Tick, SingleCam, RoundedTimesTrack, Cam, MovingTrack, Eps) остались приватными членами того же partial-класса в файле FrameFollowerTests.Helpers.cs, а не отдельным внутренним типом верхнего уровня: вынос в отдельный класс потребовал бы менять вызовы в текстах тестов (нарушение «слово в слово») или добавлять using static (нарушение «using прежние»). Цель брифа «все новые файлы их видят» достигнута через partial.
- В MediaFeatureTests.cs инфраструктура класса (поля, конструктор, Dispose, Run) лежит в MediaFeatureTests.VideoLayout.cs, а не в Helpers: Helpers со всеми заглушками и инфраструктурой был 204 строки кода при лимите 200; в перечень помощников брифа инфраструктура класса не входит. Заглушки в Helpers.cs остались внутренними типами верхнего уровня, как требует бриф.
- Исходные файлы удалены (тесты переехали полностью, в исходниках ничего не осталось).
