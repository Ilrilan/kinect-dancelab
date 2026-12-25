# T111f8sl23: tools/player_trial/Features/RecordCardFeature.cs

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/sl23-recordcard (ветка sl23-recordcard, от main)
Исполнитель: implementer (GLM-5.3-Flash)

## Разбор исходного файла

Было: 276 строк кода (locfile). Части, вынесенные в T111f8sl3 (RecordCardTakes, RecordCardStart,
RecordCardLoader, RecordCardTitles), уже лежат рядом; в файле остались обёртки с прежними
сигнатурами. Существующие файлы-соседи не меняю (запрет общего брифа): поэтому GameTrackTitle
остаётся обёрткой над готовым RecordCardTitles, а не «чистым расчётом», как предполагал ведущий.

| Сущность | Обязанность | Члены (диапазон строк) | Строк кода | Зависимости | Предлагаемый путь и тип |
|---|---|---|---|---|---|
| IRecordCardView | вид до игры | 44-50 | 6 | RecordEntry, PreGameScreen | Features/IRecordCardView.cs |
| IRecordCardGameView | игровой вид | 55-61 | 6 | | Features/IRecordCardGameView.cs |
| IRecordCardActions | узкая поверхность для чужих фич | 66-76 | 8 | RecordEntry | Features/IRecordCardActions.cs |
| IRecordCardHost | поверхность окна | 81-142 | 57 | многие типы ядра и WPF | Features/IRecordCardHost.cs |
| IRecordCardClock | часы окна | 146-150 | 3 | | Features/IRecordCardClock.cs |
| IRecordCardDuoRun | игрок пары | 155-166 | 7 | TrialScore | Features/IRecordCardDuoRun.cs |
| RecordCardSpeed (новый) | смена скорости: ограничение, текст, носители, часы, интервалы остановки, звук | OnSpeedChanged 359-400 | 42 | host, preGame, game, attempt, media | Features/RecordCardSpeed.cs |
| RecordCardTitleLookup (новый) | запись для заголовка: каталог окна, затем каталог игры (лениво один раз) | TitleEntry 338-352, поле gameCatalog 261 | 16 | catalog, RepoRoot, RecordCatalog.LoadGame | Features/RecordCardTitleLookup.cs |
| остальное в RecordCardFeature | конструктор, обёртки прежних сигнатур, SetStatus, OpenRecord, BackToLibrary | 196-257, 267-337 | ~150 | host, views, attempt, history, media, login, take/start/loader entities | tools/player_trial/Features/RecordCardFeature.cs |

Интерфейсы считаю переносом существующих типов (не новыми типами): сигнатуры не меняются,
только собственные файлы. Новых типов два: RecordCardSpeed, RecordCardTitleLookup.

## Сделано

База до правок: copy_check sl23before зелёный; DanceLab.View.Tests 1787 тестов
(Core.Tests 1065, Capture.Tests 93, Voice.Tests 22).

Новые файлы (все в tools/player_trial/Features/, типы internal, код перенесён слово в слово):
- IRecordCardView.cs, IRecordCardGameView.cs, IRecordCardActions.cs, IRecordCardHost.cs,
  IRecordCardClock.cs, IRecordCardDuoRun.cs: шесть интерфейсов фичи, сигнатуры без изменений.
- RecordCardSpeed.cs: OnSpeedChanged (ограничение 0.2..2.0, округление, текст x1.0,
  SpeedRatio обоих видов, резервные часы, часы хвоста музыки на паузе, сторож перезапуска,
  пересчёт интервалов позы, звук скорости). Поверхности: host, preGame, game,
  Func<IAttemptActions>, Func<IMediaActions> (resolving в момент вызова, как в конструкторе фичи).
- RecordCardTitleLookup.cs: TitleEntry и поле gameCatalog; каталог окна и корень репозитория
  приходят Func-ом (как каталог у RecordCardTakes).
- RecordCardFeature.cs переписан: прежние имена и сигнатуры остались обёртками
  (TitleEntry, OnSpeedChanged и остальные), однострочные переходники 249-258 не тронуты,
  список using не менялся; удалены только члены, переехавшие в новые типы.

Новые тесты (tests/DanceLab.View.Tests/):
- RecordCardSpeedTests.cs + RecordCardSpeedTests.Fakes.cs (заглушки по шаблону
  RecordCardFeatureTests.Stubs.cs, STA через StaRunner): 7 фактов.
- RecordCardTitleLookupTests.cs: 4 факта (без WPF).

## Проверка

- Ранняя сборка tests/DanceLab.View.Tests: одна ошибка CS0191 (readonly CatalogValue против
  сеттера интерфейса в новой заглушке), исправлена; пересборка exit 0 без ошибок и предупреждений.
- Полный copy_check sl23after: build exit 0 (предупреждения считаются ошибками), test exit 0.
  Строки Passed!:
  - `Passed!  - Failed: 0, Passed: 1065, Skipped: 2, Total: 1067 - DanceLab.Core.Tests.dll`
  - `Passed!  - Failed: 0, Passed: 93, Skipped: 0, Total: 93 - DanceLab.Capture.Tests.dll`
  - `Passed!  - Failed: 0, Passed: 22, Skipped: 1, Total: 23 - DanceLab.Voice.Tests.dll`
  - `Passed!  - Failed: 0, Passed: 1798, Skipped: 0, Total: 1798 - DanceLab.View.Tests.dll`
- Числа тестов DanceLab.View.Tests: до 1787, после 1798, рост +11 = 7 фактов
  (RecordCardSpeedTests) + 4 факта (RecordCardTitleLookupTests): ровно число новых фактов.
  Остальные проекты тестов: числа без изменений (1065, 93, 22).

## Неверно или неточно

- Ведущий предполагал «заголовок записи (RecordTitles: TitleEntry и GameTrackTitle, чистый
  расчёт)»: GameTrackTitle уже вынесен в RecordCardTitles (T111f8sl3), а TitleEntry не чистый
  расчёт (ленивое чтение каталога игры с диска). Существующие файлы соседей менять запрет
  общего брифа, поэтому вынесен только TitleEntry в RecordCardTitleLookup.
- Полный список using скопирован в новые файлы как есть (в том числе неиспользуемые):
  неиспользуемые using не дают предупреждений компилятора, это сводит риск к нулю.

## Размеры (locfile, строк кода без комментариев)

| Файл | Было | Стало |
|---|---|---|
| Features/RecordCardFeature.cs | 276 | 141 |
| Features/IRecordCardView.cs | новый | 37 |
| Features/IRecordCardGameView.cs | новый | 37 |
| Features/IRecordCardActions.cs | новый | 36 |
| Features/IRecordCardHost.cs | новый | 84 |
| Features/IRecordCardClock.cs | новый | 35 |
| Features/IRecordCardDuoRun.cs | новый | 38 |
| Features/RecordCardSpeed.cs | новый | 94 |
| Features/RecordCardTitleLookup.cs | новый | 31 |
| RecordCardSpeedTests.cs | новый | 109 |
| RecordCardSpeedTests.Fakes.cs | новый | 161 |
| RecordCardTitleLookupTests.cs | новый | 72 |

Все файлы не больше 200 строк кода; RecordCardFeature.cs в диапазоне 80-180.

## Пропущено

нет

## Итог ведущего (первый контур)

Перенос слово в слово подтверждён сверкой строк старого файла (276 строк кода) с восемью новыми: после снятия префиксов поверхностей не найдено пять строк, все они объяснены заменами: два поля часов (fallbackClock, musicTailClock) и их присваивание в конструкторе больше не нужны, так как смена скорости берёт часы у окна в момент вызова; поле каталога игры сменило модификатор с internal на private внутри нового типа. Поверхность окна IRecordCardHost не выросла: все члены, которые читает смена скорости, в ней уже были, файлы окна не менялись. Числа тестов в копии: Core 1065 (2 пропуска), View 1798, Capture 93, Voice 22 (1 пропуск), рост View ровно на 11 новых фактов.

Находка контура: после выноса метода OnSpeedChanged в RecordCardFeature остались две пересылки, которые больше никто не зовёт (RecomputeStopPoseIntervals и ApplySpeedSound, строки 129 и 130). Компилятор о неиспользуемых закрытых членах не предупреждает. Проверка написана (`.pm/dead_fwd2.cjs`, временный инструмент ведущего) и прогнана по всем файлам окна и фич в main: таких пустых пересылок 34 (AttemptFeature 7, SceneSetupFeature 2, части окна 25). Они снимаются отдельной задачей вычистки; в общий бриф разборок добавлен обязательный прогон этой проверки.

Хвост отчёта с пустыми заготовками разделов удалён ведущим. Расход: один исполнитель, 49 вызовов, около 2,63 миллиона токенов, 17 минут.
