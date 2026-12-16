# T89 — игровые значения и пояснения по словарю

статус: выполнено

## Ход работы

- Читаю бриф и исходники: specs/player/trial-labels.md (разделы 3-6), TrackStats.cs,
  DifficultyScaleTests.cs, MainWindow.cs (GameTrackTitle ~1970, SetUiMode ~2746, LoadRecord ~1117,
  PopulateAngles ~2953, ShowFinalOverlay ~2915, StepRitual ~2644, регрессии), GameChrome.cs
  (SetCamera ~677, ShowFinal ~800), PreGameChrome.cs (UpdateLoginState ~735, SetVoice ~1031,
  MeasuresText ~1301, карточка записи ~1623, карточка библиотеки ~1795).
- Выяснил: в регрессиях и снимках нет ни одной проверки, сравнивающей тексты из п.9 брифа
  («Не узнал», «Сходство», «без оценки» и т.д.) — записать как «не подтвердил».
- Граничные литералы теста проверены двойной точностью (Python, IEEE 754): все 16 значений
  (ref·0,49 / ·0,5 / ·0,89 / ·0,9 для четырёх показателей) дают нужный уровень.
- Дальше: правки ядра (MetricLevel, Ratio, Level) и тестов, затем окно и снимки.

## Сделано в коде (ход)

- TrackStats.cs: enum MetricLevel; DifficultyScale.Ratio и Level; дробь вынесена в приватную
  Fraction (Score пользуется ею, поведение то же); Ratio: NaN — 0, неположительное опорное — 1,
  null/metric вне 0..3 — исключения.
- DifficultyScaleTests.cs: 5 новых фактов (16 литералов по 4 показателям, зажим, неположительное
  опорное, NaN, исключения), прежние не тронуты.
- MainWindow.cs: GameTrackTitle(seq, gameForm) — игра «Локинг · базовая связка 5», чужой формат
  как есть; LoadRecord ставит форму текущего режима; SetUiMode обновляет заголовок, ракурс и
  подписи кольца; AngleButtonLabel (игра — «05», отладка — «c05»); SwitchAngle и PopulateAngles
  передают форму в game.SetCamera; ShowFinalOverlay — игровые тексты без сенсора (итог 32), фраза
  сходства в saySink («сходство N» 0.00) в StepRitual; saySink подставляется в pregame-регрессии;
  строка статуса без видео в игре — «Видео танцора недоступно: показан только призрак.»;
  комментарии 487, 680-681, 2661, 2704-2705, 2869 переведены.
- GameChrome.cs: SetCamera(camera, gameForm) — «Ракурс 5» / «Ракурс c05»; ShowFinal получил
  bigFontSize (по умолчанию 88) для длинного пояснения без сенсора.
- Дальше: PreGameChrome (вход, карточки, голос, мерки), комментарии, сборка, тесты, регрессии, снимки.

## Проверки

- dotnet build DanceLab.sln: 0 ошибок, 0 предупреждений (2026-12-16).
- dotnet test DanceLab.sln: Voice 7, Core 151 (146 + 5 новых), View 56, Capture 45 — все прошли.
- Регресс pregame: после последней строки «regress pregame: старт» ASSERT PASS 74, FAIL 0, RESULT: PASS;
  в лог попали 5 строк «сходство N» (0..1, два знака) от saySink.
- Регресс ui: ASSERT PASS 30, FAIL 0, RESULT: PASS.
- Регресс media: ASSERT PASS 12, FAIL 0, RESULT: PASS.
- Снимки: 20 состояний пересняты в data/preview/pre-game/ (login, login-new, login-known,
  login-count, login-timeout, login-remeasure, profile, library, record, tutorial-point,
  tutorial-dwell, tutorial-nod, tutorial-shake, gesture-point, gesture-dwell, gesture-pause,
  voice-heard, game-start, play-pause, final), все запуски exit 0; снимки не читались (бриф).

## Итог (2026-12-16)

- Пункты 1-8 брифа сделаны. Изменённые файлы: src/DanceLab.Core/Canonical/TrackStats.cs,
  tests/DanceLab.Core.Tests/DifficultyScaleTests.cs, tools/player_trial/MainWindow.cs,
  tools/player_trial/GameChrome.cs, tools/player_trial/PreGameChrome.cs (+ файл статуса).
- П.9 не подтвердил: проверок регрессии и снимков, сравнивающих тексты «Не узнал», «Сходство»,
  «без оценки», «Сенсор не видел танцора», «образцов», «нет модели», «рад/с», «об/мин», в коде нет
  (поиском по всему tools/ и tests/) — сравнивать нечего, число проверок не менялось.
- Отступления от буквы брифа, по необходимости:
  - GameChrome.ShowFinal получил необязательный параметр bigFontSize (по умолчанию 88): крупный
    текст «Подключите сенсор, чтобы получить оценку» при 88 не влезает в окно (максимум 1320 px),
    в игре без сенсора итог рисуется размером 32.
  - Строка «сходство N» в журнал окна: общего Say у окна нет (Say — локальные функции регрессий),
    добавлен делегат MainWindow.saySink; в StepRitual на итог ритуала (одно место, одна строка,
    0..1 с двумя знаками); pregame-регрессия подставляет свой Say, строки идут в её лог
    (в прогоне их 5); в обычных прогонах журнала нет, строка не пишется.
  - Подписи кнопок кольца в игре — «05» (буквально «числа без буквы c»), на верхней полосе —
    «Ракурс 5» (без нуля).
  - Комментарии переведены не только из списка п.8, но и там, где они описывали изменённые тексты
    (PreGameChrome 744 «Не узнал», doc-комментарии MeasuresText, SetVoice, ShowFinalOverlay,
    класса окна 145-149, SetUiMode).
- Числа: сборка 0/0; тесты Voice 7, Core 151, View 56, Capture 45 — все прошли; pregame 74/74,
  ui 30, media 12, RESULT: PASS во всех; 20 снимков exit 0.
