# T111f8sd6: дробление tools/player_trial/PauseCameraScreens.cs

Дата: 24.12.2026. Копия: `C:/work/dancelab-wt/s31-pausecamerascreens` (ветка `s31-pausecamerascreens`).

Примечание: в частном брифе указан путь копии `s30-pausecamerascreens`, такой папки нет
(в `s30` другая задача); фактическая копия под задачу — `s31-pausecamerascreens`, работаю в ней.

## Исходное состояние

Замер счётчиком: PauseCameraScreens.cs = 271 LOC (без комментариев), 459 строк всего.

## Перечень сущностей (по коду)

| Сущность | Обязанность | Члены (строки исходника) | LOC | Зависимости | Файл / тип |
|---|---|---|---|---|---|
| Визуальное дерево двух экранов | Построение затемнений, подложек PauseBandLayout, полос и индикаторов PageIndicator; присоединение к слою; размеры подложек; размеры и показ индикатора | MenuDimColor (24); cameraMenu, viewsMenu, cameraHost, viewsHost, cameraBand, viewsBand, cameraBandButtons, viewsBandButtons (55-73); pageIndicatorCamera, pageIndicatorViews (77-78); indicatorLayoutWidth/Height/Margin (82-84); конструктор (142-185); Attach (187-193); блок подложек из UpdatePauseCameraLayout (434-445); индикаторный блок (449-456); тело SetPageIndicator (350-355) | ~70 | PageIndicator, PauseBandLayout, StripMath, WPF | tools/player_trial/PauseScreensView.cs / internal sealed PauseScreensView |
| Состояние листания | Номер страницы, флаг «полоса листаемая», счёт страниц, границы листания, сброс на первую | cameraPage (88), cameraPaged (91), PagesCount (321-326), TurnPage, граничная часть (330-341), Page (343-344); присвоения cameraPage=0 (232) и cameraPaged= (289) | ~18 | CameraRowsBuilder.PerPage | tools/player_trial/PauseCameraPager.cs / internal sealed PauseCameraPager |

Остаётся в исходном файле PauseCameraScreens: публичные события (поверхность не меняется),
действия хозяина (hidePauseMenu/restorePauseMenu/updatePill), предметное состояние
(cameraPositions, cameraCurrent, viewCount, secondCamera, secondRowOpen, rowsBuilt,
windowWidth/Height, cameraCorner), операции Open/Close/CloseViewsToCamera/OpenViews/
OpenSecondRow/OpenMainRow/SetState, построение рядов (RebuildPauseCameraRows,
RebuildPauseViewsRow), оркестрация UpdatePauseCameraLayout, UpdatePauseIndicatorPresence.

Доступ снаружи не меняется: конструктор с именованными параметрами (hidePauseMenu,
restorePauseMenu, updatePill) зовут GameChrome.cs:305 и PauseCameraScreensTests.cs:41.

## Ход работы

- 24.12.2026: разбор, план сущностей.
- 24.12.2026: созданы PauseScreensView.cs, PauseCameraPager.cs; исходник переписан с
  делегацией (публичная/внутренняя поверхность и имена параметров конструктора прежние);
  тесты PauseCameraPagerTests.cs (8 фактов), PauseScreensViewTests.cs (5 фактов).
- 24.12.2026: первый исходник после выноса 214 LOC — выше лимита 200; в сущность
  PauseScreensView дополнительно вынесены политика присутствия индикатора
  (UpdateIndicatorPresence: видимость экрана, страница, число страниц на входе) и
  применение размеров дерева (ApplySizes). Итог 196 LOC.

Уточнение перечня сущностей: в PauseScreensView, кроме построения дерева, входят
SizeHosts (подложки), ApplySizes (шрифты направлений, полосы, индикатор),
LayoutIndicator/SetIndicator/UpdateIndicatorPresence (индикатор листания).

## Итог (Сделано)

| Файл | LOC до | LOC после |
|---|---|---|
| tools/player_trial/PauseCameraScreens.cs | 271 | 196 |
| tools/player_trial/PauseScreensView.cs (новый) | — | 109 |
| tools/player_trial/PauseCameraPager.cs (новый) | — | 30 |
| tests/DanceLab.View.Tests/PauseScreensViewTests.cs (новый) | — | 105 |
| tests/DanceLab.View.Tests/PauseCameraPagerTests.cs (новый) | — | 61 |

Тесты DanceLab.View.Tests: до 942, после 955, рост ровно на 13 новых фактов
(955 − 13 = 942; базовый прогон до правок не выполнялся, число до вычислено).

Проверка copy_check.sh (метка t111f8sd6): build exit 0, ошибок 0; строки Passed!:
- DanceLab.Core.Tests: Passed! Failed: 0, Passed: 922, Skipped: 2
- DanceLab.Capture.Tests: Passed! Failed: 0, Passed: 93, Skipped: 0
- DanceLab.Voice.Tests: Passed! Failed: 0, Passed: 22, Skipped: 1
- DanceLab.View.Tests: Passed! Failed: 0, Passed: 955, Skipped: 0

Поведение не менялось: код перенесён слово в слово, менялись только обращения к
приватным членам (через поля view/pager и параметры методов), using, шапки файлов.
Публичные и внутренние имена и сигнатуры PauseCameraScreens прежние (конструктор
с именованными параметрами hidePauseMenu/restorePauseMenu/updatePill зовут
GameChrome.cs:305 и прежние тесты). Новые типы internal, доступ тестам открыт
tools/player_trial/InternalsVisibleTo.cs.

## Неверно или неточно

- Путь копии в частном брифе (s30-pausecamerascreens) не существует; фактическая
  копия задачи — s31-pausecamerascreens (ветка s31-pausecamerascreens), в ней
  все правки. Отчёт создан здесь же.
- Базовое число тестов DanceLab.View.Tests (942) вычислено из итога и числа
  новых фактов, отдельный прогон до правок не делался.
- Первый вариант выноса дал 214 LOC в исходнике (выше 200); исправлено
  дополнительным выносом присутствия индикатора и размеров в PauseScreensView.

## Пропущено

нет

