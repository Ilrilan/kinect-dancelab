# T111f8sd7: дробление tools/player_trial/Features/HistoryFeature.cs

Дата: 24.12.2026
Копия: C:/work/dancelab-wt/s34-historyfeature (ветка s34-historyfeature)
Ограничение: публичные и внутренние имена и сигнатуры исходного типа не меняются; новые типы internal.

## Разбор исходного файла

HistoryFeature.cs: 641 строка всего, 412 строк кода (счётчик locfile.cjs). В файле 4 типа:
интерфейсы IHistoryView, IHistoryHost, IHistoryActions и класс HistoryFeature (412 LOC без
учёта интерфейсов не делится: счётчик меряет файл целиком).

Внешние пользователи (grep по копии): MainWindow.cs (пересылки history/historyOwner/demoHistory,
строки 910-919), MainWindow.Advisor.cs (пересылки danceRefs/advisorEverOpened/advisorLast и
`HistoryFeature.AdvisorAskOutcome`, строки 20-45; вызовы AdvisorDebug, OnPreGameScreenShown,
AdvisorOnSectionShown, AdvisorOpenAndAsk, AdvisorFailNote, FindDanceRef), ProfilesFeature.cs
(.history, строка 106), tests/DanceLab.View.Tests/HistoryFeatureTests.cs (поля history,
historyOwner, demoHistory, advisorEverOpened + 20 фактов через методы фичи). Значит: эти поля
и все внутренние методы остаются в HistoryFeature с теми же именами и сигнатурами; выносятся
тела методов и закрытое состояние (приватные поля recommendations, recommendGen, advisorAskGen,
advisorFallback, danceRefsSource).

## Сущности

| Тип | Обязанность | Члены в исходнике (строки) | Код, строк | Зависимости | Новый файл |
|---|---|---|---|---|---|
| IHistoryView (internal interface, перенос без изменений) | показ фичи виду | SetRecommendations, SetAdvice, SetHistory, SetSceneCheckOverTolerance, RecommendVisible (21-35) | 7 | Recommendation, DanceRef, TrialAttempt (Core.Profiles) | Features/IHistoryView.cs |
| IHistoryHost (internal interface, перенос без изменений) | поверхность окна | 17 членов: AdvisorAutoEnabled, Advisor, Dispatcher, SayDebug, Catalog, ProfilesPath, Profiles, Track, UiMode, AttemptOpen, LastScore, CoverageSum, CoverageCount, DuoAttemptOn, DuoPlayers, Opts, SpeedFactor (37-77) | 18 | AdvisorClient, RecordEntry, Options, UiMode, IRecordCardDuoRun (PlayerTrial); CanonicalTrack, ProfileStoreState, TrialScore (Core) | Features/IHistoryHost.cs |
| IHistoryActions (internal interface, перенос без изменений) | узкая поверхность для чужих фич | EnsureHistory, DeleteHistoryFile, AppendAttemptsForAll, HistoryPath, CatalogHistoryFields (79-99) | 7 | нет | Features/IHistoryActions.cs |
| HistoryCatalogInfo (internal static class, новый) | отображение «строка каталога / имя seq» в поля строки истории и название танца | CatalogHistoryFields (293-323), DanceRefCardTitle (443-448) | 26 | RecordEntry, Regex | Features/HistoryCatalogInfo.cs |
| DanceRefCatalog (internal sealed class, новый) | кеш списка DanceRef каталога для правил рекомендаций | поля danceRefs/danceRefsSource (162-164), EnsureDanceRefs (416-439), FindDanceRef (451-467) | 29 | RecordEntry, DanceRef, HistoryCatalogInfo.CardTitle | Features/DanceRefCatalog.cs |
| NextUpAdvisor (internal sealed class, новый) | раздел «Что потренировать дальше»: пересчёт вариантов, запуск модели, применение ответа, отладка | поля recommendations/recommendGen (168-170), advisorAskGen (174), advisorFallback (180); AdvisorDebug (471-481), маршрут советчика из OnPreGameScreenShown (504-511), AdvisorOnSectionShown (516-524), AdvisorOpenAndAsk (530-563), AdvisorAskAsync (569-627), AdvisorFailNote (632-637) | 93 | IHistoryHost, IHistoryView, AdvisorClient, AdvisorPrompts, Recommendations, TrialHistory, PreGameScreen; общие поля владельца HistoryFeature: history, danceRefs, demoHistory, advisorEverOpened, advisorLast | Features/NextUpAdvisor.cs |

Отдельно: что остаётся в исходном файле HistoryFeature.cs.

- Поля, которые читают окно и тесты (имена и доступность прежние): history, historyOwner,
  demoHistory, danceRefs, advisorEverOpened, advisorLast; вложенный тип AdvisorAskOutcome
  (квалифицированное имя `HistoryFeature.AdvisorAskOutcome` зовёт MainWindow.Advisor.cs:45).
- Конструктор, явные реализации IHistoryActions, методы области истории с телами: HistoryPath,
  EnsureHistory, TrackDurationSec, DeleteHistoryFile, AppendAttempt (перегрузка), AppendAttempt
  (run), AppendAttemptsForAll, AppendAttemptCore.
- Часть OnPreGameScreenShown про чужие фичи (настройка сцены, быстрая проверка) — остаётся,
  маршрут советчика (строки 504-511) уходит в NextUpAdvisor.
- Делегаты с прежними сигнатурами: CatalogHistoryFields, RefreshRecommendations, EnsureDanceRefs,
  DanceRefCardTitle, FindDanceRef, AdvisorDebug, AdvisorOnSectionShown, AdvisorOpenAndAsk,
  AdvisorAskAsync, AdvisorFailNote.

Граница по владельцу у NextUpAdvisor: исход запроса модели пишется в поле владельца
`feature.advisorLast`, признак запуска — в `feature.advisorEverOpened` (их читают проверки
регрессии через окно); ссылка на владельца передаётся конструктором, тело слово в слово.

## Размеры до и после

| Файл | До | После |
|---|---|---|
| tools/player_trial/Features/HistoryFeature.cs | 412 | 195 |
| tools/player_trial/Features/IHistoryView.cs | новый | 13 |
| tools/player_trial/Features/IHistoryHost.cs | новый | 26 |
| tools/player_trial/Features/IHistoryActions.cs | новый | 11 |
| tools/player_trial/Features/HistoryCatalogInfo.cs | новый | 41 |
| tools/player_trial/Features/DanceRefCatalog.cs | новый | 48 |
| tools/player_trial/Features/NextUpAdvisor.cs | новый | 158 |
| tests/DanceLab.View.Tests/HistoryCatalogInfoTests.cs | новый | 71 |
| tests/DanceLab.View.Tests/DanceRefCatalogTests.cs | новый | 60 |
| tests/DanceLab.View.Tests/NextUpAdvisorTests.cs | новый | 112 |

Код фичи: 412 в одном файле → 492 в семи (прирост 80 строк кода: делегаты, шапки файлов,
поля и конструктор NextUpAdvisor). Каждый файл в пределах 150-200 строк кода; длиннейший метод
новых файлов — NextUpAdvisor.AdvisorAskAsync, 46 строк кода (правило «метод не длиннее 80»).

## Проверка

Команда: `bash /c/work/dancelab/.pm/copy_check.sh s34-historyfeature t111f8sd7-history`.

- Сборка: `build exit 0`, строк с «error» в логе сборки: 0 (предупреждения считаются ошибками).
- Тесты: `test exit 0`, все проекты зелёные:
  - `Passed!  - Failed:     0, Passed:   922, Skipped:     2, Total:   924 - DanceLab.Core.Tests.dll`
  - `Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93 - DanceLab.Capture.Tests.dll`
  - `Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23 - DanceLab.Voice.Tests.dll`
  - `Passed!  - Failed:     0, Passed:   962, Skipped:     0, Total:   962 - DanceLab.View.Tests.dll`
- DanceLab.View.Tests: 20 новых фактов (HistoryCatalogInfoTests 7, DanceRefCatalogTests 6,
  NextUpAdvisorTests 7), итого 962; до правок 962 - 20 = 942 (число получено вычитанием,
  ветка до правок отдельно не прогонялась). Прежние тесты не менялись: 20 фактов
  HistoryFeatureTests идут через прежние члены фичи.

## Сделано

- HistoryFeature.cs (412 → 195 строк кода) разбит на семь файлов в tools/player_trial/Features/:
  класс HistoryFeature (история попыток: чтение, запись, удаление; поля, которые читают окно
  и тесты: history, historyOwner, demoHistory, danceRefs, advisorEverOpened, advisorLast;
  вложенный AdvisorAskOutcome), интерфейсы IHistoryView.cs, IHistoryHost.cs, IHistoryActions.cs
  (перенесены без изменений), HistoryCatalogInfo.cs (каталог → поля строки истории и название),
  DanceRefCatalog.cs (кеш DanceRef), NextUpAdvisor.cs (варианты «Что потренировать дальше»,
  запуск модели, применение ответа).
- Тела переехали слово в слово; менялись только обращения к членам (параметры конструктора/
  метода, внутренние члены владельца), usings и шапки файлов. Новые типы internal; публичные
  и внутренние имена и сигнатуры HistoryFeature прежние, внешние файлы не правились.
- Новые тесты: HistoryCatalogInfoTests.cs (7 фактов), DanceRefCatalogTests.cs (6),
  NextUpAdvisorTests.cs (7); всего 20, таблица размеров и числа тестов выше.

## Неверно или неточно

- Интерфейсы IHistoryView/IHistoryHost/IHistoryActions перенесены в свои файлы без тестов:
  это объявления без поведения; их поверхность покрыта существующими тестами через реализации
  (HistoryFeature, PreGameChrome, MainWindow). Отступление от «каждому новому типу — файл
  тестов»: проверять интерфейс без реализации нечем, а вакуумные факты не добавляют проверки.
- Тела перенесены слово в слово с оговоркой брифа: модификатор `async` у делегата
  HistoryFeature.AdvisorAskAsync убран (возвращаемый тип Task и поведение прежние).
- Часть OnPreGameScreenShown (три условия про чужие фичи) осталась в HistoryFeature, маршрут
  советчика (4 строки) переехал в NextUpAdvisor.OnPreGameScreen — тело одного метода разделено
  по владельцам состояния.
- Границы безоконной проверки не расширены (как в прежних тестах): AdvisorAskAsync,
  AdvisorOpenAndAsk после ранних возвратов и закрытие модели при уходе с «Что потренировать»
  требуют реального AdvisorClient (процесс/сеть) — не проверялись и раньше.
- Число тестов «до» (942) получено вычитанием новых фактов из итога, отдельный прогон ветки
  до правок не делался.

## Пропущено

нет
