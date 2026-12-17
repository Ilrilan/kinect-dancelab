# T103d2c — правки первого контура по T103d2b

Статус: в работе
Начало: 2026-12-17

## Задача
1. Снимок `profile-recommend`: прокрутка к разделу «Что потренировать дальше» после разметки.
2. Кнопки выбора танца в «Истории»: ширина по тексту (150..300), проверка в регрессии.
3. Снимок `profile-history`: прокрутка к строке роста и рисунку.
4. Неустановленная модель: строка примечания не пропадает; функция reason→note + регрессия.
5. Переснять снимки `profile-recommend.png`, `profile-history.png`.

## Ход работы
- [x] Прочитал отчёт T103d2b, спеку trial-history (разделы Contract 5-7), код
      MainWindow.cs / PreGameChrome.cs / GameChrome.cs / AdvisorClient.cs.
- [x] База до правок (дерево чистое на коммите T103d2b): dotnet build DanceLab.sln —
      0 предупреждений 0 ошибок; dotnet test DanceLab.sln — 305 из 305, не пройдено 0
      (View 56, Core 197, Capture 45, Voice 7) — совпадает с числами T103d2b.
- [x] PreGameChrome.cs: поле historyGrowthHead (строка роста последней сборки),
      список historyDanceButtons + getter HistoryDanceButtons (для регрессии ширины),
      метод HistoryGrowthIntoView (BringIntoView к строке роста); MakeHistorySection
      сбрасывает оба поля при сборке и заполняет список кнопок; MakeHistoryDanceButton —
      ширина по тексту (замер DesiredSize текста + 32, минимум 150, максимум 300;
      16 с боков — как у соседних кнопок экрана профиля: жанры/вкладки).
- [x] MainWindow.cs: ApplyStartup — прокрутка для profile-history и profile-recommend
      через Dispatcher.BeginInvoke(Loaded) после разметки (раньше RecommendIntoView
      срабатывал до окончательной высоты панели); ApplyGameStateForShot — новые случаи
      profile-recommend (RecommendIntoView) и profile-history (HistoryGrowthIntoView)
      прямо перед снимком, до задержки 600 мс; AdvisorOpenAndAsk — при !advisor.Installed
      запрос не посылается (строка «Модель не установлена…» остаётся); AdvisorAskAsync —
      путь неудачи зовёт SetAdvice(advisorFallback, AdvisorFailNote(answer.Reason));
      новая функция AdvisorFailNote: «Модель не установлена.» → «Модель не установлена:
      совет составлен по правилам.», прочая причина → пустая строка.
- [x] Регрессия pregame: два новых шага — после 9i проверка ширины всех кнопок выбора
      (ActualWidth >= DesiredSize текста, с числами в detail), после 9k проверка
      AdvisorFailNote на обеих причинах. Итого проверок 127 (было 125).
- [x] Правки завершены. Сборка после правок: dotnet build DanceLab.sln — 0
      предупреждений, 0 ошибок (первый прогон поймал CS4014 на Dispatcher.BeginInvoke
      в async-методе и CS0136 — конфликт имени danceButton в регрессии; исправлено).
- [x] Тесты после правок: dotnet test DanceLab.sln — 305 из 305, не пройдено 0
      (View 56, Core 197, Capture 45, Voice 7) — как до правок.
- [x] Регрессия pregame (машина свободна, build-server остановлен): проверки после
      последней строки «regress pregame: старт» — 127, PASS 127, FAIL 0, последняя
      строка «RESULT: PASS» (до правок 125). Новые шаги PASS: «кнопки выбора танцев
      не обрезают названия шириной» (самая длинная «Продвинутая связка 5 · Локинг»:
      кнопка 296.0, текст 263.4) и «примечание по причине отказа» (обе причины).
- [x] Снимки пересняты (окна по одному, из корня, build-server остановлен, --ui game):
      tools/player_trial/bin/x64/Debug/net48/player_trial.exe --game-state
      profile-recommend --ui game --no-sensor --shot
      data/preview/pre-game/profile-recommend.png — EXIT 0, 148749 байт;
      tools/player_trial/bin/x64/Debug/net48/player_trial.exe --game-state
      profile-history --ui game --no-sensor --shot
      data/preview/pre-game/profile-history.png — EXIT 0, 129489 байт.
      Снимки глазами не оценивал — их смотрит ведущий проекта.
- [x] git status --short: только MainWindow.cs, PreGameChrome.cs и этот файл статуса.

## Решения на своё усмотрение

1. Прокрутка к разделам сделана в двух местах (оба варианта названы в брифе): в
   ApplyStartup — через Dispatcher.BeginInvoke(DispatcherPriority.Loaded) после сборки
   панели (живой показ состояний без --shot), и в ApplyGameStateForShot перед снимком
   (гарантия для снимка: shell.UpdateLayout() + прокрутка, затем штатная задержка 600 мс
   до SavePng). Для profile-history прокрутка идёт к строке роста (historyGrowthHead,
   новый метод HistoryGrowthIntoView), рисунок итогов лежит сразу под строкой.
2. Ширина кнопок выбора: шаблоны GameStyle центрируют содержимое без отступов, поэтому
   ширина считается явным замером DesiredSize текста (FontSize 18 SemiBold) + 32
   (по 16 с боков — как отступы соседних кнопок экрана профиля: жанры, вкладки класса),
   зажим в [150, 300]. На демонстрационной истории ни одна кнопка до максимума не
   дошла (максимум 296.0 при тексте 263.4).
3. Запрос к модели при !advisor.Installed не посылается в AdvisorOpenAndAsk (после
   advisor.Open()): строка от RefreshRecommendations остаётся. Дополнительно путь
   неудачи AdvisorAskAsync теперь ставит примечание через AdvisorFailNote(answer.Reason):
   если отказ «Модель не установлена.» всё же пришёл через AskAsync, строка тоже
   остаётся; прочие причины — примечание снимается (как раньше). Путь «ответ не прошёл
   проверку» не менялся — это не отказ модели.

## Итог

Сделано: замечания первого контура T103d2b сняты — прокрутка к разделу «Что
потренировать дальше» и к строке роста/рисунку на снимках (диспетчер Loaded +
перед снимком), ширина кнопок выбора танцев по тексту (150..300, отступы 16 с боков),
при неустановленной модели строка «Модель не установлена: совет составлен по правилам.»
не пропадает (запрос не посылается; функция AdvisorFailNote), два новых шага регрессии
pregame, снимки profile-recommend.png и profile-history.png пересняты.

Числа: сборка 0/0; тесты 305 из 305 до и после правок (View 56, Core 197,
Capture 45, Voice 7); регрессия pregame 127 PASS, 0 FAIL, RESULT: PASS (было 125).

Не подтвердил: вид снимков не оценивал (их смотрит ведущий проекта); живой путь
«модель не установлена» в обычной игре не наблюдались — покрыт регрессионной
проверкой AdvisorFailNote и гейтом в AdvisorOpenAndAsk.

## Проблемы / не подтверждено

1. Вид обоих снимков не оценивал — по брифу их смотрит ведущий проекта.
2. Максимальный зажим ширины 300 не проверен реальным названием: на
   демонстрационной истории самая длинная кнопка 296.0 (текст 263.4) — до зажима
   не доходит; название с текстом шире 268 обрезалось бы по максимуму 300,
   таких названий в каталоге нет.

Статус: готово


