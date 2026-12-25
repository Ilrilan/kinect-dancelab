# T111f8sl26: разбор tools/player_trial/PreGameChrome.Card.cs на сущности

Статус: в работе
Исполнитель: implementer (GLM-5.3-Flash)
Дата: 2026-12-25

## План
- Прочитать брифы: .pm/briefs/task-split-common.md и .pm/briefs/split/T111f8sl26.md
- Прочитать целевой файл целиком
- Разобрать на сущности по инструкции брифа
- Записать результат

## Ход работы

## Ход работы (продолжение)

- Брифы прочитаны (в копии их нет, читаны в основной папке, там не менялись). Исходный файл
  прочитан целиком: 387 строк кода. Это partial-класс PreGameChrome : IRecordCardView.
- База для сравнения: dotnet test DanceLab.View.Tests до правок, Passed! 1963. Первый запуск
  без -p:NuitrackNet упал на сборке DanceLab.Capture.Nuitrack (в копии нет
  data/third_party/nuitrack-sdk, copy_check.sh передаёт путь из основной папки); рабочая база
  снята с -p:NuitrackNet.
- Имена новых типов проверены поиском до создания: коллизий нет; SetBandItems (делегат) тоже.

## Перечень сущностей

| Сущность (обязанность) | Члены (строки файла) | Строк кода | Зависит от | Тип и файл | Решение |
|---|---|---|---|---|---|
| Полоса скорости карточки: ступени + «Ракурс ›» + «Старт», подсветка ступеней | фрагмент RebuildRecord 208-232, ApplySpeedHighlight 90-100 | ~30 | RecordSpeedSteps (часто класса), shownSpeed, SpeedSelected, bandButtons, TargetButtons, Targets/CommandKind | internal static class RecordSpeedBand, RecordSpeedBand.cs | выношу, тип 1 |
| Ряд целей над карточкой: «Один»/«Вдвоём» или «‹ N из M ›», состояние кнопок исполнений | фрагмент RebuildRecord 236-275, TakeLabel 279-289, ApplyTakeSteps 290-307 | ~55 | duoCardOn, playersCountShown, takes, takeCurrent, TakesOrder, RecordCardTexts, GameStyle, LayoutHeight | internal static class RecordCardRow, RecordCardRow.cs | выношу, тип 2 |
| Экраны показа: предложение и «Показ закончен» | RebuildPreviewOffer 308-335, RebuildPreviewDone 336-368 | ~38 | contentPanel, contentRow*, cardsRowElements, SetBand, LayoutHeight, GameStyle, Targets | internal static class PreviewScreens (+ делегат SetBandItems), PreviewScreens.cs | выношу, тип 3 |
| Карточка сведений записи и её геометрия | BuildRecordCard 416-459, UpdateRecordCardGeometry 460-486 | ~55 | recordCard, contentPanel, LayoutHeight, ContentFieldTop, contentRowElements, GameStyle | internal static class RecordInfoCard, RecordInfoCard.cs | выношу, тип 4 |
| Строка состояния карточки и «Ракурса» | UpdateRecordStatusLine 369-415 | ~40 | cameraPositions, shownView*, recordStatusText, statusHint, SetStatusLine, currentRecord, takes, takeCurrent |: | остаётся: пересчёт размеров и read-строки класса; кандидат следующего шага |
| Публичная поверхность и Set-методы | свойства 32-55, SetRecord 56-67, SetTakes 68-78, SetSpeed 79-89, SetCameraPositions 101-125, SetViewCamera 126-135, SetViewsState 136-159, ApplyViewCamera 160-178 | ~95 | поля класса, Targets/CommandKind |: | остаётся: публичная и внутренняя поверхность, менять нельзя |
| Обёртки к чужим типам первого шага | ViewCameraNumber 32, CompareTakes 181, RecordTitle/DanceTitle/MakeStars/FormatDuration 487-495 | 5 | ViewCameraLabels, TakesOrder, RecordCardTexts, RecordCardStars |: | остаётся: их читают другие части класса и тесты |

Четыре верхние сущности выношу (лимит задачи); «строка состояния»: кандидат следующего шага
цепочки. Методы RebuildRecord, RebuildPreviewOffer, RebuildPreviewDone, UpdateRecordStatusLine,
UpdateRecordCardGeometry остаются в классе обёртками с прежними сигнатурами: их зовут другие
части partial-класса (Navigation, Login, Profiles, Camera, конструктор PreGameChrome.cs).

## Правки

- Созданы типы (по одному на файл, internal, тела перенесены слово в слово):
  - tools/player_trial/RecordSpeedBand.cs: Items (элементы полосы: ступени + «Ракурс ›» +
    «Старт», тело из RebuildRecord), Highlight (тело ApplySpeedHighlight). Состояние класса
    (RecordSpeedSteps, shownSpeed, SpeedSelected) пришло параметрами.
  - tools/player_trial/RecordCardRow.cs: Build (элементы ряда целей из RebuildRecord,
    кортеж Items/PrevIndex/NextIndex как в CameraRowsBuilder), ApplySteps (тело
    ApplyTakeSteps), TakeLabel: приватный, тело прежнего TakeLabel.
  - tools/player_trial/PreviewScreens.cs: BuildOffer и BuildDone (тела RebuildPreviewOffer
    и RebuildPreviewDone); делегат SetBandItems(bool, params BandItem[]): чтобы вызовы
    SetBand с params переносятся слово в слово.
  - tools/player_trial/RecordInfoCard.cs: Card (сборка карточки сведений из BuildRecordCard),
    UpdateGeometry (тело UpdateRecordCardGeometry); поля recordCard/высота/верх поля: 
    параметрами.
- PreGameChrome.Card.cs: тела четырёх сущностей заменены на обёртки; методы ApplySpeedHighlight,
  TakeLabel, ApplyTakeSteps удалены (читались только внутри файла), SetSpeed зовёт
  RecordSpeedBand.Highlight, RebuildRecord: RecordSpeedBand.Items и RecordCardRow. Обёртки
  RebuildRecord, RebuildPreviewOffer, RebuildPreviewDone, BuildRecordCard,
  UpdateRecordCardGeometry, UpdateRecordStatusLine сохраняют имена и сигнатуры: их зовут
  PreGameChrome.Navigation.cs, Login.cs, Profiles.cs, Camera.cs и конструктор PreGameChrome.cs.
- Тесты: tests/DanceLab.View.Tests/RecordSpeedBandTests.cs (6 фактов), RecordCardRowTests.cs
  (5), PreviewScreensTests.cs (6), RecordInfoCardTests.cs (5); всего 22 новых факта, без окна
  (STA через StaRunner, как в RecordCardStarsTests).
- dead_fwd2.cjs назвал 3 строки: DanceTitle, MakeStars, FormatDuration. Все три оставлены:
  их читает PreGameChrome.Styles.cs (recordsCard = new RecordsCardFactory(FormatDuration,
  stars => MakeStars(stars)); DanceTitle(card.Takes[0])), то есть читатели за пределом файла
  (скрипт класс в других файлах не видит). Удалённых строк: 0.
- xUnit2013 (Assert.Equal(1, Count)) в RecordCardRowTests заменён на Assert.Single; сборка
  цепочки View.Tests после правок: 0 Warning(s), 0 Error(s).

## Размеры (счётчик locfile.cjs, строки кода без комментариев)

| Файл | До | После |
|---|---|---|
| tools/player_trial/PreGameChrome.Card.cs | 387 | 241 |
| tools/player_trial/RecordSpeedBand.cs |: | 34 |
| tools/player_trial/RecordCardRow.cs |: | 61 |
| tools/player_trial/PreviewScreens.cs |: | 67 |
| tools/player_trial/RecordInfoCard.cs |: | 58 |
| tests/DanceLab.View.Tests/RecordSpeedBandTests.cs |: | 76 |
| tests/DanceLab.View.Tests/RecordCardRowTests.cs |: | 90 |
| tests/DanceLab.View.Tests/PreviewScreensTests.cs |: | 115 |
| tests/DanceLab.View.Tests/RecordInfoCardTests.cs |: | 71 |

## Проверка

- Первый полный прогон copy_check (T111f8sl26): сборка без ошибок (build exit 0, ошибок 0),
  Core 1075, Capture 93, Voice 22 зелёные; View.Tests 1985 (1963 + 22 новых ровно), но Failed 2.
- Обе ошибки в моих новых тестах, код не правился:
  - Items_SpeedOffStepsSelectsNone: Assert.All ложился и на «Старт», который подсвечен всегда;
    теперь проверяются только четыре ступени, «Старт» отдельно.
  - Build_SingleTakeShowsTakeTitleOnly: при одном исполнении ряд целей не строится вовсе
    (пустой список, карточка внизу поля: так и в исходном RebuildRecord); тест переименован
    в Build_SingleTakeBuildsNoRow и проверяет пустой список.

- Второй полный прогон (T111f8sl26b): сборка без ошибок, View.Tests 1985 Passed! (0 Failed),
  Core 1075 Passed!, Voice 22 Passed!; Capture.Tests 92/93, Failed 1:
  CaptureSessionTests.SkeletonRunWritesFileWithFrames (фактических кадров 15 вместо ожидаемых).
  Код Capture задачей не правился; в первом прогоне тот же тест зелёный. Отдельный прогон
  проекта (dotnet test --no-build -p:Platform=x64): Passed! 93/93. Вывод: разовое падение
  теста по числу кадров под нагрузкой шести параллельных сборок, не от правок задачи.
  Третий полный прогон (T111f8sl26c) запущен для чистого итога.

- Третий полный прогон (T111f8sl26c), итог: сборка без ошибок и предупреждений (build exit 0,
  ошибок 0, test exit 0), все проекты зелёные:
  - Passed! 1075/1077 (skipped 2) DanceLab.Core.Tests
  - Passed! 93/93 DanceLab.Capture.Tests
  - Passed! 22/23 (skipped 1) DanceLab.Voice.Tests
  - Passed! 1985/1985 DanceLab.View.Tests
- Числа View.Tests: до 1963, после 1985: рост ровно на 22 новых факта (6+5+6+5).

## Ответ на вопрос «необходимо ли?» для остатка 241 > 200

Лимит задачи: четыре новых типа (мера ведущего 25.12.2026), все четыре заведены. Что осталось:
- строка состояния UpdateRecordStatusLine (~40 строк кода): единственный крупный выносимый
  остаток: кандидат следующего шага цепочки (после него файл примерно 200);
- публичная и внутренняя поверхность (~100): свойства для регрессий, Set-методы окна,
  ApplyViewCamera, CompareTakes и обёртки ViewCameraNumber, CompareTakes, RecordTitle,
  DanceTitle, MakeStars, FormatDuration: имена и сигнатуры менять нельзя (читают фичи,
  окно, регрессии и тесты);
- клей RebuildRecord (~35): очистка полей и раздача ссылок на семь полей класса: вынос
  требует пятого типа и переезда хранения состояния, за пределами лимита задачи;
- поля-состояние (~45) и обёртки-методы (~20): состояние класса, читается другими частями
  partial-класса через прежние имена.
Итого превышение 200 объясняется лимитом четырёх типов на задачу и закрытой поверхностью
класса; остаток планомерно уходит на следующем шаге цепочки.

## Таблица для следующего шага цепочки (пятый тип)

| Сущность | Члены | Строк кода | Зависит от | Предлагаемый тип |
|---|---|---|---|---|
| Строка состояния карточки и «Ракурса» | UpdateRecordStatusLine | ~40 | CurrentScreen, cameraPositions, shownViewCamera/GameForm/Count, shownSecondCamera, recordStatusText, statusHint, SetStatusLine, currentRecord, takes, takeCurrent, BuildRecordCard | internal static RecordStatusLines: чистый сбор текста (камера-ветка и запись-ветка), в классе: обёртка с прежним именем |

## Итог ведущего (первый контур)

Перенос подтверждён сверкой строк: из 521 непустой строки старого файла не найдено дословно 46, все объяснены заменой доступа к членам класса на параметры и результаты методов (кнопки скорости, ряд исполнений, текущее исполнение, элементы карточки сведений приходят параметрами, карточка сведений возвращается построителем и ставится обёрткой). Поверхность `PreGameChrome` прежняя: `RebuildRecord`, `RebuildPreviewOffer`, `RebuildPreviewDone`, `UpdateRecordStatusLine`, `BuildRecordCard`, `UpdateRecordCardGeometry` остались обёртками с прежними именами; три закрытые пересылки, которые сканер назвал неиспользуемыми, оставлены: их читает `PreGameChrome.Styles.cs`, то есть код за пределом файла. Другие существующие файлы не менялись. Числа тестов в копии: Core 1075 (2 пропуска), View 1985 (рост ровно на 22), Capture 93, Voice 22 (1 пропуск), отказов 0.

Наблюдение по среде: один раз упал тест `CaptureSessionTests.SkeletonRunWritesFileWithFrames` при шести параллельных сборках (по времени, не по коду; в повторных прогонах зелёный). Число параллельных исполнителей держится не выше восьми-девяти.

Остаток `PreGameChrome.Card.cs` 241 строка кода; следующий шаг цепочки (строка состояния записи) описан в отчёте.

Расход: один исполнитель, 69 вызовов, около 4,59 миллиона токенов, 27 минут.
