# K16-r1: стержень журнала проверок и помощники интерфейса прогона pregame

Задача R1 цепочки К16 (нарезка водителей регрессий). Копия: `C:\work\dancelab-wt\k16r1`, ветка k16r1.
Источник: `tools/player_trial/Regression/PreGameRegression.cs`, метод `RunPreGameRegression` (строки 41–179, 2077–2081, 2739–2747, 3147–3186).

## Ход работы

- Снял снимок «до»: 494 строки с `Assert(`/`Say(` в PreGameRegression.cs (строк с Assert 453, с Say 41 — совпадает с брифом), счётчик строк кода 3078 (у arch-facts было 3077, разница в одну строку — финальный перевод строки; дельта до/после считается одним счётчиком).
- Точки вызова (файл .pm/analyze_r1_out.txt): Tr — 6 сценариных, InPlayArea — только внутри AssertLoginPanelsInArea (76–77), прямой вызов из сценария отсутствует → пересылка в корне не нужна, тело уезжает целиком (описано в отчёте); AssertLoginPanelsInArea — 223, 1798; AssertScreenFits — 26 вызовов; HasText/CountText — по 4 внешних вызова, декларации внутри try-блока истории → пересылки оставлены на прежних местах (та же область видимости); PagerState — 5 вызовов (Г8 + 3442, 3448); CardStatus — 13; TabSelected — 2157, 2161; HandlePreviewOffer — 2837, 2993.
- Захваченная `previewOfferSeen`: пишется внутри HandlePreviewOffer (158), читается-пишется сценарием на 2993 (`previewOfferSeen |= HandlePreviewOffer(...)`) и 2994. Пересылка не может писать в локальную переменную корня: состояние переезжает в поле `previewOfferSeen` класса PreGameUiChecks со свойством `PreviewOfferSeen`; в сценарии минимально меняются 2 строки (2993: `ui.PreviewOfferSeen |= HandlePreviewOffer(...)`, 2994: `Assert(ui.PreviewOfferSeen, ...)`) и удаляется декларация 149. Семантика идентична: метод ставил поле перед возвратом true.
- `journal` внутри RunPreGameRegression не переназначается (только читается) — захват в конструкторе RegressionChecks один раз эквивалентен прежнему чтению поля на каждом Assert.
- Члены окна, к которым обращаются перенесённые тела (все были private → становятся internal): preGame (MainWindow.cs:353), gestures (562), edgePager (573), stage (774), shell (783), track (844), CollectGestureTargets (MainWindow.Input.cs:392), FindButtonByText static (Regression/Drivers.cs:112). journal не меняется (уходит аргументом конструктора).
- Созданы RegressionChecks.cs и PreGameUiChecks.cs; в PreGameRegression.cs тела заменены однострочными пересылками (Say, Assert, Tr, AssertLoginPanelsInArea, AssertScreenFits, HandlePreviewOffer, TabSelected, PagerState, CardStatus, HasText, CountText); InPlayArea из корня удалена без пересылки (звала только AssertLoginPanelsInArea, которая уехала вместе с ней).
- Доказательство переноса (скрипты .pm/prove_r1.cjs, .pm/prove_calls_r1.cjs): снято строк кода тел 121 — дословно 85, после разрешённых замен 36, не найдено 0. Вызовов с литералами: Assert 452 до и 452 после, Say 39 до и 39 после; мультимножество (вид вызова + все строковые литералы аргумента с текстом) — 0 расхождений. Комментарии перенесённых помощников уехали вместе с телами.
- Строки кода (счётчик без пустых и комментариев): PreGameRegression.cs 3078 → 2969; RegressionChecks.cs 26; PreGameUiChecks.cs 135.
- Все 6 тронутых файлов: CRLF, UTF-8 без BOM, перевод строки в конце файла (проверено node-скриптом).
- Далее: сборка решения и тесты View/Core.


## Сделано

1. `tools/player_trial/Regression/RegressionChecks.cs` (новый, `internal sealed class RegressionChecks`): единственные на прогон `Say` и `Assert` (тела локальных функций строк 46–56 слово в слово; внутри класса `failures` → поле `Failures`), конструктор `(RegressionLog log, SessionJournal? journal)`, список отказов `Failures`.
2. `tools/player_trial/Regression/PreGameUiChecks.cs` (новый, `internal sealed class PreGameUiChecks`, конструктор `(MainWindow window, RegressionChecks checks, CultureInfo inv)`): десять помощников с телами слово в слово — `Tr`, `InPlayArea`, `AssertLoginPanelsInArea`, `AssertScreenFits`, `HandlePreviewOffer`, `TabSelected`, `PagerState`, `CardStatus`, `HasText`, `CountText`; захваченная `previewOfferSeen` — приватное поле со свойством `PreviewOfferSeen` (get/set); комментарии помощников переехали вместе с телами.
3. `tools/player_trial/Regression/PreGameRegression.cs`: после создания `log` создаются `checks` и `ui`; `var failures = checks.Failures;` (дальнейшие обращения к `failures` в сценарии не тронуты — строки 3777, 3808–3811 бывшие); `Say` и `Assert` — однострочные пересылки в `checks` (точки вызова не менялись); на месте девяти помощников — однострочные пересылки в `ui.<Имя>(…)` с прежними сигнатурами и на прежних местах (включая пересылки HasText/CountText внутри try-блока истории — та же область видимости); остальной сценарий не менялся.
4. `tools/player_trial/MainWindow.cs`, `MainWindow.Input.cs`, `Regression/Drivers.cs` — только смена видимости членов (перечень ниже).
5. Проверки прогоны скриптами в `.pm` копии: `analyze_r1.cjs` (снимок «до»), `prove_r1.cjs` (тела и строки), `prove_calls_r1.cjs` (вызовы и литералы); снимки `.pm/before_asserts.txt`.

## Таблица замен

| Замена | где | примечание |
|---|---|---|
| `Assert(` → `checks.Assert(` | тела в PreGameUiChecks | 6 вызовов |
| `Say(` → `checks.Say(` | тела в PreGameUiChecks | 3 вызова |
| `preGame.` → `window.preGame.` | InPlayArea, AssertLoginPanelsInArea, AssertScreenFits, HandlePreviewOffer, TabSelected, CardStatus | |
| `shell.` → `window.shell.` | AssertLoginPanelsInArea, AssertScreenFits, HandlePreviewOffer, PagerState | |
| `track` → `window.track` | Tr | |
| `stage` → `window.stage` | HandlePreviewOffer (вне литерала; текст `stage=` внутри строки сохранён) | |
| `edgePager.` / `gestures.` → `window.…` | PagerState | |
| `CollectGestureTargets(` → `window.CollectGestureTargets(` | AssertScreenFits | |
| `FindButtonByText(` → `MainWindow.FindButtonByText(` | HandlePreviewOffer (3), TabSelected (1) | метод статический: через экземпляр звать нельзя (CS0176), вызов по имени типа |
| `failures` → `Failures` | тело Assert в RegressionChecks | |
| `previewOfferSeen = true;` | без замены | поле класса |

Точки сценария, изменённые минимально (правило 3, пересылка не может писать в локальную корня): строка 2993 `previewOfferSeen |= HandlePreviewOffer("первый-старт");` → `ui.PreviewOfferSeen |= HandlePreviewOffer("первый-старт");`; строка 2994 `Assert(previewOfferSeen, …)` → `Assert(ui.PreviewOfferSeen, …)`; декларация 149 `bool previewOfferSeen = false;` удалена (поле в классе). Семантика та же: метод взводил флаг перед возвратом true; `|=` в 2993 сохранён.

Пересылка для `InPlayArea` в корне не заведена: вне AssertLoginPanelsInArea вызовов нет (сценарий её не зовёт), тело уехало вместе с единственным потребителем.

## Числа доказательства переноса

- Вызовы с литералами (скрипт .pm/prove_calls_r1.cjs, извлечение сбалансированных скобок, аргумент с текстом: у Assert второй, у Say первый): до — Assert 452, Say 39; после (три файла вместе) — Assert 452, Say 39; мультимножество «вид вызова + все строковые литералы» — 0 расхождений. Строчный счёт (как в брифе, строки с `Assert(`/`Say(`): до 453/41 по корню; после 494 строки по трём файлам: разница +2 — декларация `Assert` и метод `Say` класса RegressionChecks дают по дополнительной строке с токеном (тело Assert содержит вызов `Say`, пересылка в корне содержит `checks.Assert(`); вызовы при этом совпадают 1:1.
- Тела (скрипт .pm/prove_r1.cjs): снято 121 строка кода — дословно 85, после разрешённых замен 36, не найдено 0 (по телам: Say 1/1/0, Assert 9+1, Tr 0+1, InPlayArea 1+2, AssertLoginPanelsInArea 8+6, AssertScreenFits 15+9, HandlePreviewOffer 12+10, TabSelected 4+1, PagerState 0+5, CardStatus 0+1, HasText 17+0, CountText 18+0).
- Строки кода (без пустых и строк-комментариев): PreGameRegression.cs 3078 → 2969; RegressionChecks.cs 26; PreGameUiChecks.cs 135. Исходник «до» брался из `git show HEAD` (git только на чтение).

## Сборка и тесты

- `dotnet build DanceLab.sln -p:NuitrackNet=C:/work/dancelab/data/third_party/nuitrack-sdk/Nuitrack/lib/csharp/nuitrack.net.dll`: ошибок 0, предупреждений 0.
- `dotnet test tests/DanceLab.View.Tests -p:NuitrackNet=…`: не пройдено 0, пройдено 792, пропущено 0, всего 792 — как ожидалось.
- `dotnet test tests/DanceLab.Core.Tests -p:NuitrackNet=…`: не пройдено 0, пройдено 592, пропущено 2, всего 594 — общее число как ожидалось; 2 пропуска (среди них PointingRayTests.OwnerRecording_PointingRay_SolverConverges) — SKIP-сценарии по записи владельца, к правкам не относятся (правки только в tools/player_trial/Regression и поле видимости).
- Без `-p:NuitrackNet` тесты не собираются (Nuitrack-проект не находит nuitrack.net.dll) — свойство обязательно и для тестов.
- Живой прогон pregame с окном не выполнялся (запрещено брифом) — за ведущим после слияния.

## Строки кода до/после

| Файл | до | после |
|---|---|---|
| Regression/PreGameRegression.cs | 3078 (arch-facts: 3077) | 2969 |
| Regression/RegressionChecks.cs (новый) | — | 26 |
| Regression/PreGameUiChecks.cs (новый) | — | 135 |

Сырые строки PreGameRegression.cs: 3817 → 3681. Все шесть тронутых файлов: CRLF, UTF-8 без BOM, перевод строки в конце файла.

## Члены окна со сменой видимости

Все были `private`, стали `internal` (класс окна внутренний, наружу сборки ничего не выходит); помечены комментарием «internal: Regression/PreGameUiChecks (К16-b)»:

- `MainWindow.cs:353` `preGame` (readonly-поле PreGameChrome)
- `MainWindow.cs:562` `gestures` (readonly-поле GestureController)
- `MainWindow.cs:573` `edgePager` (readonly-поле EdgePager)
- `MainWindow.cs:774` `stage` (поле Stage)
- `MainWindow.cs:783` `shell` (readonly-поле Grid)
- `MainWindow.cs:844` `track` (поле CanonicalTrack?)
- `MainWindow.Input.cs:392` `CollectGestureTargets(DependencyObject)` (метод)
- `Regression/Drivers.cs:112` `FindButtonByText(DependencyObject, string)` (static-метод)

`journal` не менялся — уходит аргументом конструктора RegressionChecks (внутри прогона не переназначается, только читается).

## Не подтвердил

- Ожидание «PreGameRegression.cs 3077 → около 2870 строк кода»: фактически 2969 (−109 кодовых строк). Десять именованных помощников содержат 121 строку кода, из них 12 заменены пересылками в корне; ~200 строк дополнительного снижения из перечисленного в задании объёма не берутся. Возможная причина расхождения — в ожидание заложены и тела, уходящие в К16-c (ZoneAim и Setup*, 75 строк кода).
- RegressionChecks.cs 26 строк кода против «около 20» (поля + конструктор + два метода), PreGameUiChecks.cs 135 против «150–170» (снизу диапазона; потолок 200 не превышен).
- Порядок строк журнала подтверждён на уровне кода (сценарий не менялся, пересылки на прежних местах, тела слово в слово) и мультимножеством литералов; живая сверка строк лога/протокола возможна только прогоном с окном — за ведущим после слияния.

## Поправка после первого контура

Замечание 1 (правило «один писатель состояния»): изменяемые поля `stage` и `track` возвращены в `private`; вместо открытия на запись добавлены свойства только для чтения (рядом с полями):

- `internal Stage StageForChecks => stage;` — MainWindow.cs, после поля `stage`;
- `internal CanonicalTrack? TrackForChecks => track;` — MainWindow.cs, после поля `track`.

В PreGameUiChecks.cs заменены `window.stage` → `window.StageForChecks` (HandlePreviewOffer, 1 место) и `window.track` → `window.TrackForChecks` (Tr, 1 место); других обращений к ним в новом классе нет — поиск `window.stage`/`window.track` по `tools/player_trial/Regression/` даёт 0 вхождений. Тела с этими заменами пересняты скриптом доказательства (.pm/prove_r1.cjs с обновлённой таблицей замен): по-прежнему снято 121 — дословно/после замен/не найдено без «не найдено»; вызовы с литералами Assert 452, Say 39 — 0 расхождений.

Итоговый список членов окна со сменой видимости private → internal (после возврата `stage` и `track` в private): **шесть** — четыре readonly-поля и два метода; на запись не открыт ни один член (`stage` и `track` остались private и читаются через свойства `StageForChecks`/`TrackForChecks`). В замечании ведущего был итог «пять, а не восемь» — фактическое число шесть; расхождение зафиксировано, не скрывалось:

1. `preGame` (MainWindow.cs:353, readonly-поле)
2. `gestures` (MainWindow.cs:562, readonly-поле)
3. `edgePager` (MainWindow.cs:573, readonly-поле)
4. `shell` (MainWindow.cs:783, readonly-поле)
5. `CollectGestureTargets` (MainWindow.Input.cs:392, метод)
6. `FindButtonByText` (Regression/Drivers.cs:112, static-метод)

Замечание 2: этот отчёт переведён на концы строк CRLF, UTF-8 без BOM, перевод строки в конце файла.

Повторные проверки после поправки:

- `dotnet build DanceLab.sln -p:NuitrackNet=…`: ошибок 0, предупреждений 0.
- `dotnet test tests/DanceLab.View.Tests -p:NuitrackNet=…`: не пройдено 0, пройдено 792, пропущено 0, всего 792.
- `dotnet test tests/DanceLab.Core.Tests -p:NuitrackNet=…`: не пройдено 0, пройдено 592, пропущено 2, всего 594.
- Поиск `window.stage`, `window.track` по tools/player_trial/Regression/: 0 вхождений.


