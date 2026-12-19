# T110y3a. Окно в рамке с полосой: «Записи», «История», «Что потренировать», «Мерки», обучение, предложение показа и «Показ закончен»; константы листания из ядра; голосовое листание

## Ход работы

- (см. метку) Чтение спеки и каркаса рамки (PreGameChrome, MainWindow, PageIndicator, StripMath, тесты LayoutBandTests/LayoutFitsTests).
- T110y3a: PreGameChrome — рамка переведена для Records, History, NextUp, Measures, Tutorial, PreviewOffer, PreviewDone (UseBandFrame в Show); HasPages/CanTurn*/TurnPage дополены экранами; SetPageIndicator — показ и на свёрнутой полосе, кольца ряда на высоте ряда карточек; новые помощники DetachFromParent, SetBandButtons, PlaceCardsRow/UpdateCardsRowGeometry; RebuildRecords (вкладки в полосе, ряд карточек по Row(5,paged)), RebuildHistory/RebuildNextUp (5 на страницу, без AddListPaging), RebuildMeasures (таблица в contentPanel), RebuildTutorial/PlaceTutorialBand (наставник и текст в contentPanel, «Пропустить»/«Нажмите жестом» в полосе), RebuildPreviewOffer/Done (вопрос/карточка в contentPanel, две кнопки полосой); ListRowsPerPage 8→5; PageText/PagePrevButton/PageNextButton убраны, добавлены RecordsPage/RecordsPageCount.
- T110y3a: далее MainWindow — константы листания из GestureTracker, UpdateEdgePager, голос PageNext/PagePrev, регрессии pregame/catalog, состояния records-page2/history-page2.
- T110y3a: MainWindow готово — локальные PageHoldSec/PageEdgeZone удалены (EdgePager на GestureTracker.PageHoldSec/PageEdgeZone); UpdateEdgePager листает Records/History/NextUp; в OnVoiceCommand добавлены PageNext/PagePrev (листаемые экраны до игры → preGame.TurnPage, пауза с открытым экраном положений → game.TurnPauseCameraPage, рука не нужна); регрессии pregame/catalog переведены на RecordsPage/RecordsPageCount/TurnPage, шаг «листание голосом» фикстурами «следующая/предыдущая страница» добавлен (с пропуском при отсутствии модели/фикстур), учебная кнопка проверяется в полосе 0,774-0,938 H, история проверяет страницу 1 из пяти и вторую страницу; Program.cs — состояния records-page2, history-page2 (+ демо-история для history-page2).
- T110y3a: тесты — новый файл tests/DanceLab.View.Tests/LayoutBandRecordsTests.cs (11 тестов: геометрия ряда карточек, вкладки в полосе, полоса без кнопок у «Истории»/«Что потренировать», кольца на высоте ряда, обучение, экраны показа, повторный вход); LayoutFitsTests приведён к рамке (листание рядов через TurnPage, пересчитаны числа целей). Прогон View.Tests: LayoutFitsTests 58/58, LayoutBandTests 14/14, LayoutBandRecordsTests 11/11. Осталось: сборка решения и все тесты решения.
- T110y3a (00:02): финал. Сборка решения: 0 ошибок, 0 предупреждений. Тесты решения: Core 377/377, Capture 55/55, View 242/242, Voice 9 пройдено + 1 пропущен (Fixtures_RecognizedAsTheirPhrases — в рабочей копии нет data/voice-fixtures, data/ не попадает в гит; пропуск был и до задачи). Листание у края ряда «Истории» добавлено в pregame-регрессию жестом демо-человека (правый край 0,449 H — страница 2, левый — страница 1). Фикстуры «следующая страница»/«предыдущая страница» в копии отсутствуют (data/ вне гита) — шаг голосового листания пропускается с записью в журнал; в основной папке выполнит ведущий. UpdateCardsRowGeometry пропускает карточки чужих экранов. Регрессии pregame/catalog и запуск окна запрещены брифом — прогонит ведущий.

- T110y3a (00:05): каталог-регрессия, шаг «сетка-записи»: целей 11 → 10 (шапка 2, вкладки 3, карточки 5; кнопок листания больше нет). Контрольная сборка решения 0 ошибок, повторный прогон тестов: Core 377, Capture 55, View 242 — зелёные.

## Итог

- Сделано: рамка «Кнопки снизу» для Records, History, NextUp, Measures, Tutorial, PreviewOffer, PreviewDone; листание у края и голосом для Records/History/NextUp; константы листания из GestureTracker; состояния снимков records-page2, history-page2; тесты без окна.
- Числа: было LayoutFitsTests 58, LayoutBandTests 14; стало + LayoutBandRecordsTests 11; решение 683 пройдено + 1 пропуск (Voice-фикстуры, вне задачи).
- Ведущему: прогнать регрессии pregame/catalog и снимки records-page2/history-page2 (окно в копии запускать нельзя); голосовое листание — при наличии фикстур в основной папке.




