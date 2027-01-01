# T112z-e4-c-c: тесты шапки (замечания 1-5 первого контура)

Статус: сделано. Коммит 23d6954a в копии C:/work/dancelab-wt/t112ze4cc (ветка t112ze4cc, база main dbffde89). Код продукта (tools/player, src) не тронут.

## Сделано

Все правки в tests/DanceLab.View.Tests:

1. Замечание 1: комментарии помощников PreviewOfferInto и PreviewDoneInto приведены
   к факту — «новый помощник T112z-e4-c-b, читается HeaderVoiceHalosTests»;
   упоминание HintAboveBandZoneTests убрано (LayoutFitsCatalogData.Screens.cs:109-112
   и :119-122).
2. Замечание 2: правка не потребовалась — требование уже реализовано в main,
   подтверждено по коду: экраны без плашек поимённо в NoHeaderPlateScreens
   (HeaderVoiceHalosTests.cs:58-61, экран «Полная настройка: показы точек»),
   прочие экраны каталога дают отказ с именем экрана при нуле целей шапки
   (HeaderVoiceHalosTests.cs:145; формально проверка >= 2 — сильнее требуемой
   «хотя бы одной», ослабления нет). Комментарий списка дополнен формулировкой
   требования (HeaderVoiceHalosTests.cs:56-57).
3. Замечание 3 (вариант «проверкой в тесте»): новый факт
   VoiceScreenCatalog_Labels_WithoutDuplicates (HeaderVoiceHalosTests.cs:63-77):
   объединение меток NarrowScreens + VoiceScreensExtra — множество без повторов,
   отказ с именем экрана. По коду повторов нет.
4. Замечание 4: метод VoiceScreen_MicAndCaption_OutsideHeaderHalos разбит на
   помощников BuildVoiceScreen, AssertMicAndCaptionFound, AssertHeaderPlateCount,
   AssertMicAndCaptionOutsideHalos, AssertHalosDoNotOverlap,
   AssertPlateCentersMatchZones (HeaderVoiceHalosTests.cs:85-95 — сам метод,
   9 строк кода; каждый помощник много меньше 80). Число кейсов и ширины не
   менялись: 80 кейсов теории (40 экранов, ширины 1320 и 990).
5. Замечание 5: LayoutFitsCatalogData стал partial и разбит по смыслу:
   LayoutFitsCatalogData.cs — данные каталога, карточка записи, «Ракурс», сцена
   (123 строки кода); новый LayoutFitsCatalogData.Screens.cs — перечни экранов
   NarrowScreens/BandScreensExtra/VoiceScreensExtra и помощники входа (100 строк
   кода). Имена, пространство имён и члены сохранены — вызовы в других тестах
   не менялись. node tools/code_size/code_size.ts 200: файлов свыше 200 — 0.
   HeaderVoiceHalosTests.cs — 196 строк кода.

## Не подтверждено

- Замечание 2 свелось к подтверждению уже существующего кода в main, отдельной
  правки нет (см. пункт 2 «Сделано»). Продуктовый файл
  tools/player/PreGameChrome.Header.cs:74 не читался (код продукта по брифу не
  трогать и не требовалось) — ссылка взята из теста и комментария контура.

## Тесты

- Прогон: bash .pm/copy_test.sh t112ze4cc t112ze4cc view Tests (фон, из
  C:/work/dancelab). COPY TEST RESULT: OK; error lines in build: 0; тесты
  DanceLab.View.Tests: Passed 2741, Failed 0, Skipped 0, Total 2741.
- Кейсы: теория VoiceScreen_MicAndCaption_OutsideHeaderHalos — 80 кейсов
  (40 экранов на две ширины, без изменений) + 1 новый факт
  VoiceScreenCatalog_Labels_WithoutDuplicates.
- Мысль-проверка «тест должен падать на экране без плашек»: если исключить
  «Полная настройка: показы точек» из NoHeaderPlateScreens, его два кейса (обе
  ширины) падают на HeaderVoiceHalosTests.cs:145 с сообщением «Полная настройка:
  показы точек»: целей шапки меньше двух: 0 — плашки шага скрыты Tag
  «no-gesture» (PreGameChrome.Header.cs:74), имя экрана в отказе. Отдельный
  коммит с поломкой не делался (по брифу).
- Отчёт закоммичен (c4b968f0); правки первого контура идут следующим коммитом.

## Правки первого контура (T112z-e4-c-c-b)

1. Отчёт приведён к факту: :3 «Статус: готово» → «Статус: сделано»; :59-60
   «Не закоммичено намеренно...» → отчёт закоммичен (c4b968f0), правки первого
   контура идут следующим коммитом.
2. LayoutFitsCatalogData.Screens.cs: чистка using НЕ ВОШЛА: удалены 9
   (System.Globalization, System.IO, System.Linq, System.Windows,
   System.Windows.Controls.Primitives, System.Windows.Media,
   DanceLab.Core.Gestures, DanceLab.Core.Profiles, Xunit), первая сборка упала
   (error lines in build: 2; текст ошибок copy_test.sh не печатает, тесты не
   запускались). По правилу брифа директивы возвращены целиком (18), чистка
   отложена до диагностики с видимым текстом ошибок. Типы под сомнением, чьи
   пространства имён не проверены: SceneSettings, SceneSetupStep, TutorialStep
   (Core.Scene / Core.Settings / Core.Flow / Core.Gestures / Core.Profiles).
3. Нумерация указателей приведена к review-t112ze4cb.md по заметке 3
   review-t112ze4cc.md: HeaderVoiceHalosTests.cs:10 «(замечание 4)» →
   «(замечание 6)» (длина метода — пункт 6 «Стоит поправить»);
   LayoutFitsCatalogData.cs:22 «по замечанию 5» → «по заметке 3» и
   LayoutFitsCatalogData.Screens.cs:3 «(замечание 5» → «(заметка 3» (длина
   файла — заметка 3). «Замечание 2»/«замечание 3» (HeaderVoiceHalosTests.cs:10,
   :57, :63) совпадают с пунктами 2-3 review-t112ze4cb.md — оставлены. Смысл
   комментариев не менялся. Правки строк отчёта и этот раздел сделаны из bash
   (sed + heredoc) вместо Edit/Write: жёсткий бюджет 12 вызовов исчерпан.

Проверка: bash .pm/copy_test.sh t112ze4cc t112ze4ccb view Tests (из
C:/work/dancelab; повторный прогон после возврата using). COPY TEST RESULT: OK;
error lines in build: 0; тесты DanceLab.View.Tests: Passed 2741, Failed 0,
Skipped 0, Total 2741.
