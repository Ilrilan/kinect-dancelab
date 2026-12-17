# T103d2d: снимки profile-recommend / profile-history показывают раздел целиком

Статус: сделано (2026-12-17)

## Бриф (кратко)

- `PreGameChrome.RecommendIntoView()`: прокрутка по последнему элементу раздела
  «Что потренировать дальше» (примечание, иначе текст пояснения), низ последнего
  элемента — к низу видимой части `detailsScroll`.
- `PreGameChrome.HistoryGrowthIntoView()`: прокрутка по рисунку итогов
  (последний элемент блока роста).
- Регрессия `pregame`: проверки границ (элементы целиком внутри видимой части
  контейнера) для обоих скроллов.
- Переснять `data/preview/pre-game/profile-recommend.png` и
  `data/preview/pre-game/profile-history.png`.
- Проверки: build 0/0, тесты (было 305), регрессия pregame (было 127 PASS).

## Ход работы

- [старт] читаю PreGameChrome.cs, MainWindow.cs, отчёты T103d2c/T103d2b, спеку
  trial-history раздел 7.
- Код готов: PreGameChrome.cs — поля historyGrowthTail, RecommendTail,
  ScrollBottomIntoView (TransformToAncestor к содержимому detailsScroll,
  ScrollToVerticalOffset = низ элемента - ViewportHeight), оба метода
  IntoView переведены на него; у сборки раздела сбрасываются adviceMainText /
  adviceNoteText / historyGrowthTail. Свойства для регрессии:
  DetailsScrollElement, HistoryGrowthElement, HistoryChartElement,
  RecommendHeadElement, RecommendTailElement. MainWindow.cs: шаг 9j2 в
  регрессии pregame — границы элементов против границ detailsScroll.
- Сборка DanceLab.sln: 0 предупреждений, 0 ошибок.
- Тесты: 305 (Core 197, View 56, Capture 45, Voice 7), 0 не пройдено.
- Регрессия pregame: 129 PASS, 0 FAIL, RESULT: PASS (было 127; +2 новые
  проверки). Числа новых проверок (координаты относительно корня экранов):
  видимая часть 165.3…613.3; строка роста 475.4…495.3, рисунок 503.3…613.3;
  заголовок раздела 381.5…405.4, пояснение 573.4…613.3.
- Снимки пересняты: profile-recommend.png и profile-history.png (обе программы
  завершились с кодом 0; глазами не смотрел — смотрит ведущий проекта).

## Решения на своё усмотрение

- Прокрутка сделана расчётом через `TransformToAncestor` от элемента к
  содержимому `detailsScroll` + `ScrollToVerticalOffset(низ - ViewportHeight)`
  (вариант из брифа), не `BringIntoView`: смещение применяется синхронно
  следующим проходом разметки, проверке регрессии достаточно
  `shell.UpdateLayout()`.
- `RecommendTail` (примечание, иначе текст пояснения) берётся на момент вызова,
  скрытое примечание пропускается; элементы чужой сборки панели отсекаются
  проверкой `IsDescendantOf` содержимого контейнера — прокрутки не будет.
- `HistoryGrowthIntoView` при отсутствии рисунка (танец без блока роста)
  откатывается к строке роста, как в T103d2c.
- При сборке раздела рекомендаций ссылки adviceMainText / adviceNoteText
  сбрасываются в null: без вариантов раздела тексты пояснения нет.
- В проверках регрессии допуск 1 пиксель на округление границы.

