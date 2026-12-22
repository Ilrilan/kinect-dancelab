# T111f8ai (шаг Л-2): строки узнавания, тексты панели входа вдвоём → DuoLoginText; правило ProfileMatcher.IsKnown

Статус: выполнено
Копия: C:\work\dancelab-wt\l2 (ветка l2, HEAD cd2001c), шаг Л-1 сделан (интерфейсы входа в папке Login/)
Дата: 2026-12-22

## Сделано

### 1. Ядро: правило «профиль узнан»
- src/DanceLab.Core/Profiles/ProfileMatcher.cs: после констант добавлен `public static bool IsKnown(ProfileMatch? match)` — `match != null && match.Profile != null && match.Similarity >= KnownAt`; XML-комментарий по заданию (S60–S62, T111f8ai).

### 2. DuoLoginText.cs: четыре статические функции и строки панели
- tools/player_trial/Login/DuoLoginText.cs: в конец класса добавлены SimilarityLine (place — пустая строка (соло) или «слева » / «справа »), RecognitionLine (решение узнавания — ProfileMatcher.IsKnown), константы NoSensorHeading, NoSensorNote, DuoHeading, AnswerHint (сняты из фичи дословно), PanelHeading, PanelNote, DuoOfferFor (четыре ветки; null — «ничего не менять»). Код и XML-комментарии — по заданию дословно.

### 3. Features/LoginFeature.cs (четыре места)
- StepRitual: отладочный вывод через `DuoLoginText.SimilarityLine(string.Empty, ritualMatch)`, журнал через `RecognitionLine("соло", ritualMatch)`; комментарий «сходство больше не на экране…» прежний; порядок «сначала отладочный вывод, потом журнал» сохранён.
- StepRitualDuo: `SimilarityLine(i == 0 ? "слева " : "справа ", duoRitualMatch[i])`, `RecognitionLine(i == 0 ? "слева" : "справа", duoRitualMatch[i])`; порядок и комментарий сохранены.
- UpdateDuoLoginPanel: объявление `string heading; string note;` и вся развилка заменены на `var noSensor = !ritualDemo && session == null;` + `preGame.SetRitualDuo(DuoLoginText.PanelHeading(noSensor), DuoLoginText.PanelNote(noSensor, duoRitualFinished[0] || duoRitualFinished[1]),` — остальные аргументы SetRitualDuo и дальнейший код метода прежние.
- ApplyLoginPeople: тело после охраны `if (preGame.LoginDuoMode)` заменено на `DuoLoginText.DuoOfferFor(people, soloDone, duoConfirmDeclined, remeasureProfileId == null)` + ранний возврат при null + сброс отказа при `people < 2` + `SetDuoJoinOffer(offer.Value.JoinOffer)` и `SetDuoConfirmOffer(offer.Value.ConfirmOffer)`; XML-комментарий метода прежний. Четыре ветки сверены со старым телом до правки: вызовы вида те же и в том же порядке (SetDuoJoinOffer → SetDuoConfirmOffer), значения совпадают; при «отказ уже был, счёт не окончен» вызовов нет — как раньше.

### 4. Два повтора условия «профиль есть и сходство не ниже порога»
- tools/player_trial/Login/LoginRitual.cs (строка 177): `newMatch.Profile != null && newMatch.Similarity >= ProfileMatcher.KnownAt` → `ProfileMatcher.IsKnown(newMatch)`.
- tools/player_trial/Login/DuoLogin.cs (строка 170): `matches[i].Profile != null && matches[i].Similarity >= ProfileMatcher.KnownAt` → `ProfileMatcher.IsKnown(matches[i])`.
- Прочие сравнения с KnownAt не тронуты: три сравнения одного сходства без проверки профиля в DuoLoginText.cs (DuoSlotButtonsFor, DuoPlaceKindFor, DuoLineText), сравнение с отдельной переменной в PreGameChrome.Login.cs, окна и регрессии.

### 5. Тесты
- tests/DanceLab.View.Tests/DuoLoginTextTests.cs: добавлены 7 фактов — SimilarityLine (соло и «слева »), RecognitionLine (узнан 0.87 / не узнан 0.30 / профиля нет; строки дословно, InvariantCulture — точка), PanelHeading (обе ветки), PanelNote (без сенсора; с сенсором до конца счёта — пустая строка; после — подсказка), DuoOfferFor (четыре ветки плюс значение noRemeasure в обе стороны).
- tests/DanceLab.Core.Tests/ProfileMatcherKnownTests.cs (новый, 50 строк, меньше 100): четыре факта — null ложь; профиль null при сходстве 0.9 ложь; профиль задан, сходство ровно KnownAt — истина; KnownAt − 0.01 — ложь. Профиль построен по образцу соседних тестов ядра (UserProfile.Create, как в ProfileTests.cs).
- Существующие факты LoginFeatureTests по ApplyLoginPeople не менялись (остались зелёными в прогоне).
- Поправка при сборке: 4 строки нового факта DuoOfferFor_FourBranches с `.Value` дали CS8629 (nullable включён, предупреждения = ошибки); исправлено null-forgiving `!` перед `.Value` — аналог подсказки задания про `null!`.
- Правки применялись скриптами .pm копии (.pm/apply.cjs, .pm/fix-tests.cjs): каждый якорь заменён ровно один раз; концы строк файлов CRLF сохранены.

## Прогнал (числа)
- Сборка: `dotnet build DanceLab.sln -p:NuitrackNet=C:/work/dancelab/data/third_party/nuitrack-sdk/Nuitrack/lib/csharp/nuitrack.net.dll` — до правок ошибок 0, предупреждений 0; после правок ошибок 0, предупреждений 0 (промежуточный прогон после правок: 4 ошибки CS8629 в новом тесте — устранены, финальный прогон чистый).
- Тесты до правок: DanceLab.View.Tests — не пройдено 0, пройдено 765, всего 765; DanceLab.Core.Tests — не пройдено 0, пройдено 588, пропущено 2, всего 590.
- Тесты после правок: DanceLab.View.Tests — не пройдено 0, пройдено 772 (+7), всего 772; DanceLab.Core.Tests — не пройдено 0, пройдено 592 (+4), пропущено 2, всего 594.
- Скрипт .pm/compare-strings.cjs: строки журнала и отладочного вывода построены старым и новым способом для трёх образцов (профиль есть и 0.87; профиль есть и 0.30; профиля нет) для соло и для места «слева» — все 12 пар совпали дословно (например «узнавание: соло профиль Гость сходство 0.87 → узнан», «сходство слева 0.30», «узнавание: слева профиль нет сходство 0.00 → не узнан»).
- Скрипт .pm/verify-files.cjs: все 7 новых/изменённых файлов проекта — CRLF, UTF-8 без BOM, с переводом строки в конце; этот отчёт — тоже CRLF.
- Строки кода: LoginFeature.cs 740 → 710 непустых (810 → 781 всего); DuoLoginText.cs 148 → 179 непустых (169 → 208 всего); ProfileMatcher.cs 130 → 137 всего (+7 строк IsKnown); ProfileMatcherKnownTests.cs 50 всего.

## Не подтвердил / проблемы
- Расхождений задания с кодом не найдено: все четыре ветки ApplyLoginPeople выразились через DuoOfferFor без изменения порядка и значений вызовов; строки журнала и отладочного вывода совпали дословно (скрипт выше).
- Запуск окна игры запрещён заданием — показ панели и строки входа подтверждены тестами View и скриптом дословного сравнения, живой прогон окна не выполнялся.
- В LoginFeature.cs остался using System.Globalization: CultureInfo после переноса строк больше не используется в файле. Чистка using вне перечня правок задания (шаг Л-1 делал её отдельной задачей), предупреждения сборка не даёт; оставлено как есть.
